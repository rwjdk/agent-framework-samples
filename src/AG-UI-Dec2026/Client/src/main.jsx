import React, { useEffect, useRef, useState } from "react";
import { createRoot } from "react-dom/client";
import { HttpAgent } from "@ag-ui/client";
import "./style.css";

function createAgent() {
  return new HttpAgent({ url: "/api/chat", threadId: crypto.randomUUID() });
}

function Chat() {
  const [agent, setAgent] = useState(createAgent);
  const [messages, setMessages] = useState([]);
  const [draft, setDraft] = useState("");
  const [running, setRunning] = useState(false);
  const [error, setError] = useState("");
  const transcript = useRef(null);

  useEffect(() => {
    transcript.current.scrollTop = transcript.current.scrollHeight;
  }, [messages, running]);

  async function send(event) {
    event.preventDefault();
    const content = draft.trim();
    if (!content || running) return;

    const history = [...agent.messages];
    agent.addMessage({ id: crypto.randomUUID(), role: "user", content });
    setMessages([...agent.messages]);
    setDraft("");
    setError("");
    setRunning(true);

    let failure;
    try {
      await agent.runAgent({}, {
        onMessagesChanged: ({ messages }) => setMessages([...messages]),
        onRunErrorEvent: ({ event }) => { failure = event.message; },
      });
    } catch (error) {
      failure ??= error.message || "The chat request failed.";
    } finally {
      if (failure) {
        agent.setMessages(history);
        setMessages(history);
        setDraft(content);
        setError(failure);
      }
      setRunning(false);
    }
  }

  function reset() {
    setAgent(createAgent());
    setMessages([]);
    setDraft("");
    setError("");
  }

  return (
    <main className="chat">
      <header>
        <h1>AG-UI-Dec2026</h1>
        <button type="button" onClick={reset} disabled={running}>New chat</button>
      </header>
      <section ref={transcript} className="transcript" aria-label="Conversation" role="log">
        {messages.length === 0 && <p className="empty">Send a message to start the chat.</p>}
        {messages.map(({ id, role, content }) => (
          <article key={id} className={role === "user" ? "message user" : "message"}>
            <strong>{role === "user" ? "You" : "Assistant"}</strong>
            <p>{content}</p>
          </article>
        ))}
        {running && messages.at(-1)?.role === "user" && <p className="status">Waiting for a reply…</p>}
      </section>
      {error && <p role="alert" className="error">{error}</p>}
      <form onSubmit={send}>
        <input aria-label="Message" placeholder="Type a message" value={draft}
          onChange={(event) => setDraft(event.target.value)} readOnly={running} />
        <button type="submit" disabled={running || !draft.trim()}>Send</button>
      </form>
    </main>
  );
}

createRoot(document.getElementById("root")).render(<Chat />);

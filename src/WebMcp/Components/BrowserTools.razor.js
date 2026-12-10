export async function register(anchor, definitions, callback) {
    const modelContext = document.modelContext;
    if (!modelContext || !anchor?.isConnected) {
        return;
    }

    const registration = new AbortController();
    const observer = new MutationObserver(() => {
        if (!anchor.isConnected) {
            registration.abort();
            observer.disconnect();
        }
    });
    observer.observe(document.body, { childList: true, subtree: true });

    try {
        await Promise.all(definitions.map(({ name, description, annotations, inputSchema }) =>
            modelContext.registerTool({
                name,
                description,
                annotations,
                inputSchema: inputSchema ?? { type: "object", properties: {}, additionalProperties: false },
                execute: input => callback.invokeMethodAsync("Execute", name, input ?? {})
            }, { signal: registration.signal })));
    } catch (error) {
        if (!registration.signal.aborted) {
            console.error("WebMCP tool registration failed.", error);
        }
        registration.abort();
        observer.disconnect();
    }
}

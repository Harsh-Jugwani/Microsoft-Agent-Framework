"use client";
import { CopilotChat } from "@copilotkit/react-ui";

export default function Page() {
  return (
    <main style={{ height: "100vh" }}>
      <CopilotChat labels={{ title: "Feature Planning Agent", initial: "Hi! Ask me anything."}} />
    </main>
  );
}
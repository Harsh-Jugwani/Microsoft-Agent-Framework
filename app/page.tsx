"use client";
import {
  CopilotChat,
  useRenderTool,
  useFrontendTool,
  useConfigureSuggestions,
} from "@copilotkit/react-core/v2";
import { z } from "zod";
import { useState } from "react";
import { imageConfigDefault } from "next/dist/shared/lib/image-config";

export default function Page() {
  const [bgColor, setBgColor] = useState("#ffffff");

  // Backend tool rendering — name must match the C# tool's registered Name
  useRenderTool({
    name: "get_weather",
    parameters: z.object({ location: z.string() }),
    render: ({ status, parameters }) => (
      <p className="text-gray-500 mt-2">
        {status !== "complete" && "Calling weather API..."}
        {status === "complete" && `Called the weather API for ${parameters.location}.`}
      </p>
    ),
  });

  // Frontend tool — runs in the browser
  useFrontendTool({
    name: "change_background_color",
    description:
      "Change the background color of the page. Call this whenever the user asks to change the theme, background, or page color.",
    parameters: z.object({
      color: z.string().describe("A valid CSS color — hex code, rgb(), or a named color like 'lightblue'"),
    }),
    handler: async ({ color }) => {
      setBgColor(color);
      return `Background changed to ${color}`;
    },
  });

  // Static suggestion chips — exactly your snippet
  useConfigureSuggestions({
    suggestions: [
      { title: "Change background", message: "Change the background to something new." },
      { title: "Generate sonnet", message: "Write a short sonnet about AI." },
    ],
    available: "always",
  });

  return (
    <main style={{ height: "100vh", backgroundColor: bgColor, transition: "background-color 0.3s" }}>
      <CopilotChat  labels={{ chatInputPlaceholder:  "Hi! Ask me anything.", modalHeaderTitle : "Feature Planning Agent" }} />
    </main>
  );
}
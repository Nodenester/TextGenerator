# TextGenerator (Cowriter)

> **Archived** — This project is no longer maintained. Preserved for reference.

A Chrome browser extension built with Blazor WebAssembly that uses the OpenAI Completions API (Curie model) to generate text. The extension injects into web pages and offers AI-powered writing assistance through a popup interface.

## Overview

- Browser extension (Manifest V3) built entirely in C# using Blazor WebAssembly
- Calls OpenAI's legacy Completions API (`/v1/completions`) with the Curie model
- Uses [Blazor.BrowserExtension](https://github.com/nickofc/Blazor.BrowserExtension) to run .NET in the browser as a Chrome extension
- Includes HtmlAgilityPack for HTML parsing and SharpNL for NLP utilities

## Tech Stack

- **C# / .NET 7** — Blazor WebAssembly
- **Blazor.BrowserExtension** — Chrome extension framework for Blazor
- **OpenAI API** — Curie completions (legacy)
- **HtmlAgilityPack** — HTML parsing
- **SharpNL** — Natural language processing

## Timeline

- **March 2022** — Initial project scaffolding and extension setup
- **January 2023** — Added OpenAI API integration, last active development

## Setup

1. Replace `YOUR_OPENAI_API_KEY` in `TextGenerator/Api's/OpenAi/OpenAiReq.cs` with a valid key
2. Build with `dotnet build`
3. Load the `bin/Debug/net7.0/browserextension/` folder as an unpacked Chrome extension

## License

MIT License

Copyright (c) 2022-2023

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

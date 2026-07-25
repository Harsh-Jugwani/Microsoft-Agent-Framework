# Microsoft Agent Framework

Hands-on projects and examples built with the Microsoft Agent Framework.

This repository demonstrates progressive learning of the Microsoft Agent Framework through multiple branches, each introducing new concepts and capabilities.

---

## 📚 Repository Structure

The repository is organized into branches, each building upon previous concepts:

### **Master Branch**
The main branch serves as the entry point with a menu-driven sample runner. It demonstrates the foundational setup and orchestration of various sample implementations.

---

## 🌿 Branch Overview

### 1. **feature/CustomMemory**
**Focus:** Memory Management in Agents

This branch demonstrates how to implement and manage custom memory systems in agents.

**Key Concepts:**
- **Agent State Management:** Learn how to maintain conversation history and agent state
- **Custom Memory Implementation:** Build memory systems tailored to specific use cases
- **Feature Planning with Memory:** Extends the basic agent with persistent context awareness

**Sample Implementation:**
- `FeaturePlanningCopilot.Run()` - Basic agent without memory
- `FeaturePlanningWithMemory.RunAsync()` - Agent with custom memory capabilities

**Use Cases:**
- Maintaining conversation context across multiple interactions
- Building agents that remember previous feature planning decisions
- Implementing memory persistence for long-running agents

---

### 2. **feature/Tools**
**Focus:** Tool Integration and Function Calling

This branch extends agent capabilities by integrating external tools and function calling mechanisms.

**Key Concepts:**
- **Tool Definition:** Define and register tools that agents can use
- **Function Calling:** Enable agents to invoke external functions/APIs
- **Tool Orchestration:** Manage and coordinate multiple tools within an agent
- **Error Handling:** Handle tool invocation errors gracefully

**Sample Implementation:**
- `FeaturePlanningWithTools.RunAsync()` - Agent with integrated tools
- Tools enable agents to fetch data, perform calculations, or interact with external systems

**Use Cases:**
- Agents that can query databases or APIs
- Feature planning with real-time data integration
- Agents that can perform calculations or data transformations
- Integration with external services for enhanced decision-making

---

### 3. **feature/Mcp**
**Focus:** Model Context Protocol (MCP) Integration

This branch explores integration with external protocols and services, specifically demonstrating Model Context Protocol for enhanced capabilities.

**Key Concepts:**
- **Model Context Protocol:** Understand MCP for structured communication with external systems
- **GitHub Integration:** Connect agents with GitHub repositories through MCP
- **Protocol-Based Communication:** Learn how agents communicate with external services
- **Dynamic Data Retrieval:** Agents can access and utilize remote data sources

**Sample Implementation:**
- `FeaturePlanningWithMCP.RunAsync()` - Agent using MCP protocol
- GitHub integration for accessing repository data, issues, and pull requests

**Use Cases:**
- Agents that interact with GitHub repositories
- Accessing real-time repository metrics and statistics
- Intelligent feature planning based on GitHub data
- Automated workflow orchestration using repository information

---

### 4. **feature/Workflow**
**Focus:** Multi-Agent Workflows and Orchestration

This branch demonstrates how to build complex workflows with multiple agents working together in a coordinated manner.

**Key Concepts:**
- **Workflow Design:** Design sophisticated agent workflows with multiple steps
- **Multi-Agent Orchestration:** Coordinate multiple agents working toward a common goal
- **Agent Roles:** Define specific roles and responsibilities for different agents
- **Feature Design Team:** Implement a team of specialized agents for feature design

**Sample Implementation:**
- `FeatureWorkflow.ExecuteAsync()` - Complex multi-agent workflow
- Mock and real implementations for testing and production use

**Use Cases:**
- Feature Design Team with multiple specialized agents:
  - **Product Manager Agent:** Understands business requirements
  - **Technical Architect Agent:** Designs technical solutions
  - **Developer Agent:** Plans implementation details
  - **QA Agent:** Considers testing and edge cases
- Collaborative decision-making across multiple agent perspectives
- Complex business process automation

---

## 🏗️ Architecture Progression

The framework demonstrates an evolutionary architecture:

```
Master Branch (Entry Point)
         ↓
    ┌────┴────┬────────┬──────────┐
    ↓         ↓        ↓          ↓
 Memory    Tools      MCP     Workflow
 (State)  (Functions)(Protocol)(Teams)
    ↓         ↓        ↓          ↓
    └────┬────┴────┬───┴──────┬───┘
         ↓         ↓          ↓
    Individual   Integrated  Collaborative
    Agents      Capabilities  Systems
```

---

## 🎯 Learning Path

Follow this recommended progression to understand the framework:

1. **Start with Master/CustomMemory:** Understand basic agent concepts and memory management
2. **Move to Tools:** Learn how to extend agents with external capabilities
3. **Explore MCP:** Understand protocol-based integrations
4. **Master Workflow:** Build complex multi-agent systems

---

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 or higher
- Microsoft Agent Framework SDK
- (For MCP branch) GitHub API credentials

### Running the Project

1. Clone the repository
   ```bash
   git clone https://github.com/Harsh-Jugwani/Microsoft-Agent-Framework.git
   cd Microsoft-Agent-Framework
   ```

2. Build the project
   ```bash
   dotnet build
   ```

3. Run the application
   ```bash
   dotnet run
   ```

4. Select a sample from the interactive menu to explore different concepts

---

## 📖 Key Concepts Explained

### Agent
An autonomous entity that can:
- Process inputs and generate responses
- Maintain context and state
- Use tools and external services
- Collaborate with other agents

### Memory
The mechanism by which agents:
- Store conversation history
- Maintain context between interactions
- Learn from previous interactions
- Make informed decisions based on past data

### Tools
External capabilities that agents can leverage:
- APIs and web services
- Databases and data stores
- Calculation engines
- Custom business logic

### Model Context Protocol (MCP)
A standardized protocol for:
- Structured communication with external systems
- Dynamic capability discovery
- Context sharing between systems
- Enhanced interoperability

### Workflow
A coordinated sequence of agent actions:
- Defines execution order and dependencies
- Manages communication between agents
- Handles resource allocation
- Monitors and logs execution

---

## 📁 Project Structure

Each branch follows a consistent structure:
```
├── Program.cs                  # Entry point and sample runner
├── Samples/
│   ├── FeaturePlanningCopilot.cs
│   ├── FeaturePlanningWithMemory.cs
│   ├── FeaturePlanningWithTools.cs
│   ├── FeaturePlanningWithMCP.cs
│   └── FeatureWorkflow.cs
├── Models/                     # Shared data models
├── Services/                   # Support services
└── Configuration/              # Settings and configuration
```

---

## 🔧 Configuration

Each branch may require specific configuration:

- **Memory Branch:** Configure memory storage and persistence
- **Tools Branch:** Register and configure available tools
- **MCP Branch:** Set up MCP endpoints and protocol handlers
- **Workflow Branch:** Define workflow orchestration rules

Refer to individual branch documentation for specific configuration details.

---

## 🤝 Contributing

Contributions are welcome! When adding new features:

1. Create a feature branch from the appropriate base branch
2. Document your concepts clearly
3. Add sample implementations
4. Update this README with new concepts and use cases

---

## 📝 License

This project is part of the Microsoft Agent Framework learning series. Please check the LICENSE file for details.

---

## 🔗 Related Resources

- [Microsoft Agent Framework Documentation](https://learn.microsoft.com/)
- [Model Context Protocol Specification](https://modelcontextprotocol.io/)
- [.NET Documentation](https://docs.microsoft.com/dotnet/)

---

## 📞 Questions & Support

For questions about specific branches or concepts:
- Check the branch-specific documentation
- Review sample implementations
- Explore the code comments for detailed explanations

---

**Happy Learning! 🚀**

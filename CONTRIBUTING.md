# Contributing to CMoney

Thank you for your interest in contributing to CMoney! This document provides guidelines and information for contributors.

## 🤝 How to Contribute

### Reporting Issues

Before creating an issue, please:
1. Check if the issue already exists
2. Use the issue templates provided
3. Provide detailed information about the problem
4. Include steps to reproduce the issue

### Suggesting Enhancements

We welcome feature suggestions! Please:
1. Check if the feature has been requested before
2. Provide a clear description of the proposed feature
3. Explain why this feature would be beneficial
4. Consider the impact on existing functionality

### Code Contributions

#### Getting Started

1. **Fork the repository**
   ```bash
   git clone https://github.com/yourusername/cmoney.git
   cd cmoney
   ```

2. **Create a feature branch**
   ```bash
   git checkout -b feature/your-feature-name
   ```

3. **Set up development environment**
   ```bash
   cd CMoney
   dotnet restore
   dotnet build
   ```

#### Development Guidelines

##### Code Style
- Follow C# coding conventions
- Use meaningful variable and method names
- Add XML documentation for public APIs
- Keep methods focused and single-purpose

##### Testing
- Write unit tests for new features
- Ensure all existing tests pass
- Aim for high code coverage
- Test edge cases and error conditions

##### Database Changes
- Create migrations for schema changes
- Test migrations on sample data
- Consider backward compatibility
- Update seed data if necessary

##### UI/UX Guidelines
- Follow responsive design principles
- Ensure accessibility compliance
- Test on multiple browsers
- Maintain consistent styling

#### Pull Request Process

1. **Update documentation** for any new features
2. **Add tests** for new functionality
3. **Update CHANGELOG.md** with your changes
4. **Ensure all checks pass** (build, tests, linting)
5. **Request review** from maintainers

#### Commit Message Format

Use conventional commits format:
```
type(scope): description

[optional body]

[optional footer]
```

Types:
- `feat`: New feature
- `fix`: Bug fix
- `docs`: Documentation changes
- `style`: Code style changes
- `refactor`: Code refactoring
- `test`: Adding or updating tests
- `chore`: Maintenance tasks

Examples:
```
feat(transactions): add bulk import functionality
fix(auth): resolve login redirect issue
docs(readme): update installation instructions
```

## 🏗️ Project Structure

```
CMoney/
├── Components/          # Blazor components
│   ├── Layout/         # Layout components
│   └── Pages/          # Page components
├── Controllers/        # MVC controllers
├── Data/              # Database context and models
├── Models/            # Domain models
├── Repositories/      # Data access layer
├── Services/          # Business logic layer
├── Areas/            # Identity pages
├── wwwroot/          # Static files
└── Tests/            # Unit and integration tests
```

## 🧪 Testing

### Running Tests
```bash
# Run all tests
dotnet test

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test project
dotnet test Tests/CMoney.Tests/
```

### Test Categories
- **Unit Tests**: Test individual components in isolation
- **Integration Tests**: Test component interactions
- **End-to-End Tests**: Test complete user workflows

## 📝 Documentation

### Code Documentation
- Use XML documentation comments for public APIs
- Include parameter descriptions and return values
- Provide usage examples where helpful

### README Updates
- Update installation instructions for new dependencies
- Add new features to the features list
- Update configuration examples

## 🐛 Bug Reports

When reporting bugs, please include:

1. **Environment Information**
   - OS and version
   - .NET version
   - Browser (for UI issues)
   - Database version

2. **Steps to Reproduce**
   - Clear, numbered steps
   - Expected vs actual behavior
   - Screenshots if applicable

3. **Additional Context**
   - Error messages or logs
   - Related issues
   - Workarounds if any

## 💡 Feature Requests

When suggesting features:

1. **Problem Description**
   - What problem does this solve?
   - Who would benefit from this feature?

2. **Proposed Solution**
   - How should this work?
   - Any design considerations?

3. **Alternatives Considered**
   - What other approaches were considered?
   - Why is this the best solution?

## 🔍 Code Review Process

### For Contributors
- Address all review feedback
- Keep PRs focused and small
- Respond to comments promptly
- Update PR description if needed

### For Reviewers
- Be constructive and respectful
- Focus on code quality and functionality
- Test the changes locally when possible
- Provide clear feedback and suggestions

## 📋 Development Checklist

Before submitting a PR:

- [ ] Code follows project conventions
- [ ] All tests pass
- [ ] New features have tests
- [ ] Documentation is updated
- [ ] No breaking changes (or properly documented)
- [ ] Performance impact considered
- [ ] Security implications reviewed
- [ ] CHANGELOG.md updated

## 🚀 Release Process

1. **Version Bumping**
   - Update version numbers
   - Update CHANGELOG.md
   - Create release notes

2. **Testing**
   - Run full test suite
   - Test on multiple environments
   - Verify database migrations

3. **Deployment**
   - Tag the release
   - Update documentation
   - Announce the release

## 📞 Getting Help

- **GitHub Issues**: For bugs and feature requests
- **Discussions**: For questions and general discussion
- **Email**: For security issues (use private channels)

## 📜 Code of Conduct

### Our Pledge

We are committed to providing a welcoming and inclusive environment for all contributors.

### Expected Behavior

- Use welcoming and inclusive language
- Be respectful of differing viewpoints
- Accept constructive criticism gracefully
- Focus on what's best for the community

### Unacceptable Behavior

- Harassment or discrimination
- Trolling or inflammatory comments
- Personal attacks or political discussions
- Spam or off-topic content

## 📄 License

By contributing to CMoney, you agree that your contributions will be licensed under the MIT License.

---

Thank you for contributing to CMoney! 🎉

using SnekGeneratorKit.Generators;

namespace GeneratorIntegrationTests;

public abstract record PlayerInput;

[SingleConcept]
public sealed partial record InvalidInput : PlayerInput;

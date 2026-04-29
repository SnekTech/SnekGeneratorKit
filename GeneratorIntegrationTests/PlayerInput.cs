using SnekGeneratorKit.Generators;

namespace GeneratorIntegrationTests;

abstract record PlayerInput;

[SingleConcept]
sealed partial record InvalidInput : PlayerInput;

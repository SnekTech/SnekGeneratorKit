namespace GeneratorIntegrationTests;

public class UnitTest1
{
    [Fact]
    public void AlwaysGetTheSameInstance()
    {
        var invalidInput1 = InvalidInput.Instance;
        var invalidInput2 = InvalidInput.Instance;
        
        Assert.Equal(invalidInput1, invalidInput2);
    }
}
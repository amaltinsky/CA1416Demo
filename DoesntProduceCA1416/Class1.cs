using System.Security.Cryptography;

namespace DoesntProduceCA1416;

public class Class1
{
    public void Foo()
    {
        using var windowsOnly = CngKey.Create(CngAlgorithm.ECDiffieHellman);
    }
}
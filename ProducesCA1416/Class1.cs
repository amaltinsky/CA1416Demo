using System.Security.Cryptography;

namespace ProducesCA1416;

public class Class1
{
    public void Foo()
    {
        using var windowsOnly = CngKey.Create(CngAlgorithm.ECDiffieHellman);
    }
}
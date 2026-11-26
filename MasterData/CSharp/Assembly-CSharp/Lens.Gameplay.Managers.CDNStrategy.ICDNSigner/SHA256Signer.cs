using System.Security.Cryptography;
using System.Text;
using Lens.Framework.Core;

namespace Lens.Gameplay.Managers.CDNStrategy.ICDNSigner;

public class SHA256Signer : Singleton<SHA256Signer>, ICdnSigner
{
	public string CreateSign(string post_data, string secret)
	{
		string s = post_data + secret;
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		using SHA256 sHA = SHA256.Create();
		byte[] array = sHA.ComputeHash(bytes);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("X2"));
		}
		return stringBuilder.ToString().ToLower();
	}
}

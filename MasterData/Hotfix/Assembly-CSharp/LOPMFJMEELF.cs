using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using CommonFrameWork;

public class LOPMFJMEELF
{
	private const string DAFOGFIDKMF = "OqAOXl9zI1uYTOgwFLm5XzBBzNMSV3sg";

	private const string HPFAACONOFN = "5X6HJcBa9twTUApO";

	private const string OMBFHMDLEJP = "0123456789ABCDEF";

	private const string MMNPCGCNNGG = "o9adH6^oB$16r6CT";

	private const string FOFHNOBIOPJ = "9e338784-d27c-4b11-a165-643007d498e2";

	private const string HMFHHKPHPJN = "c2945421-da4b-42ff-af88-e7154d22a87d";

	private static byte[] IFKLFDPGBCN(string PCMJCELOHGN, byte[] OMLJOLDNBOE, byte[] NGJEIFAIGOL, CipherMode GDOKHMHOCKH = CipherMode.CBC)
	{
		if (PCMJCELOHGN == null || PCMJCELOHGN.Length <= 0)
		{
			throw new ArgumentNullException("plainText");
		}
		if (OMLJOLDNBOE == null || OMLJOLDNBOE.Length == 0)
		{
			throw new ArgumentNullException("Key");
		}
		if (NGJEIFAIGOL == null || NGJEIFAIGOL.Length == 0)
		{
			throw new ArgumentNullException("IV");
		}
		using Aes aes = Aes.Create();
		aes.Key = OMLJOLDNBOE;
		aes.IV = NGJEIFAIGOL;
		aes.Mode = GDOKHMHOCKH;
		ICryptoTransform transform = aes.CreateEncryptor(aes.Key, aes.IV);
		using MemoryStream memoryStream = new MemoryStream();
		using CryptoStream stream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
		using (StreamWriter streamWriter = new StreamWriter(stream))
		{
			streamWriter.Write(PCMJCELOHGN);
		}
		return memoryStream.ToArray();
	}

	public static string JEDJFHCAEMB(string HDJGHIGNODI)
	{
		string text = Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString();
		string text2 = string.Empty;
		string text3 = (KBEBLHEANKM.OKNPILEHHAG() ? "9e338784-d27c-4b11-a165-643007d498e2" : "c2945421-da4b-42ff-af88-e7154d22a87d");
		string[] array = HDJGHIGNODI.Split('?');
		if (array.Length >= 2)
		{
			string[] array2 = array[1].Split('=');
			if (array2.Length >= 2)
			{
				text2 = array2[1];
			}
		}
		return array[0] + "?sojumpparm=" + text + "&parmsign=" + GOJNBHIDNMB(text2 + text + text3);
	}

	public LOPMFJMEELF()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static string GOJNBHIDNMB(string DMLAAAJAFLL)
	{
		using SHA1 sHA = SHA1.Create();
		byte[] bytes = Encoding.UTF8.GetBytes(DMLAAAJAFLL);
		byte[] array = sHA.ComputeHash(bytes);
		StringBuilder stringBuilder = new StringBuilder();
		byte[] array2 = array;
		foreach (byte b in array2)
		{
			stringBuilder.AppendFormat("{0:x2}", b);
		}
		return stringBuilder.ToString();
	}

	public static string CGGGOHOJPGL(string DMLAAAJAFLL)
	{
		byte[] array = IFKLFDPGBCN(DMLAAAJAFLL, Encoding.ASCII.GetBytes("OqAOXl9zI1uYTOgwFLm5XzBBzNMSV3sg"), Encoding.ASCII.GetBytes("5X6HJcBa9twTUApO"));
		return BitConverter.ToString(array, 0, array.Length);
	}

	public static string PMPPMDLOMOA(string EFBNCCHMFCE)
	{
		StringBuilder stringBuilder = new StringBuilder();
		byte[] bytes = Encoding.UTF8.GetBytes(EFBNCCHMFCE);
		for (int i = 0; i < bytes.Length; i++)
		{
			stringBuilder.Append("%" + Convert.ToString(bytes[i], 16));
		}
		return stringBuilder.ToString();
	}

	public static string AEGLHJHNINN(string MBJBNNADIMN)
	{
		byte[] bytes = Encoding.UTF8.GetBytes("o9adH6^oB$16r6CT");
		byte[] bytes2 = Encoding.UTF8.GetBytes("o9adH6^oB$16r6CT");
		byte[] bytes3 = Encoding.UTF8.GetBytes(MBJBNNADIMN);
		ICryptoTransform cryptoTransform = new RijndaelManaged
		{
			Padding = PaddingMode.PKCS7,
			Mode = CipherMode.CBC,
			Key = bytes,
			IV = bytes2
		}.CreateEncryptor(bytes, bytes2);
		byte[] inArray = cryptoTransform.TransformFinalBlock(bytes3, 0, bytes3.Length);
		cryptoTransform.Dispose();
		return Convert.ToBase64String(inArray);
	}

	public static string EDODLGNHGPF(string DMLAAAJAFLL)
	{
		byte[] array = new byte[DMLAAAJAFLL.Length / 2];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (byte)("0123456789ABCDEF".IndexOf(DMLAAAJAFLL.get_Chars(i * 2)) * 16 + "0123456789ABCDEF".IndexOf(DMLAAAJAFLL.get_Chars(i * 2 + 1)));
		}
		return HIKJFEHDBBF(array, Encoding.ASCII.GetBytes("OqAOXl9zI1uYTOgwFLm5XzBBzNMSV3sg"), Encoding.ASCII.GetBytes("5X6HJcBa9twTUApO"));
	}

	public static bool LABKLALAFLF(string FMBBPDFFBOA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private static string HIKJFEHDBBF(byte[] AFFLNNBLODK, byte[] OMLJOLDNBOE, byte[] NGJEIFAIGOL, CipherMode GDOKHMHOCKH = CipherMode.CBC)
	{
		if (AFFLNNBLODK == null || AFFLNNBLODK.Length == 0)
		{
			throw new ArgumentNullException("cipherText");
		}
		if (OMLJOLDNBOE == null || OMLJOLDNBOE.Length == 0)
		{
			throw new ArgumentNullException("Key");
		}
		if (NGJEIFAIGOL == null || NGJEIFAIGOL.Length == 0)
		{
			throw new ArgumentNullException("IV");
		}
		string text = null;
		using Aes aes = Aes.Create();
		aes.Key = OMLJOLDNBOE;
		aes.IV = NGJEIFAIGOL;
		aes.Mode = GDOKHMHOCKH;
		ICryptoTransform transform = aes.CreateDecryptor(aes.Key, aes.IV);
		using MemoryStream stream = new MemoryStream(AFFLNNBLODK);
		using CryptoStream stream2 = new CryptoStream(stream, transform, CryptoStreamMode.Read);
		using StreamReader streamReader = new StreamReader(stream2);
		return streamReader.ReadToEnd();
	}
}

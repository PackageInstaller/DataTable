using System;
using System.IO;
using System.Reflection;
using System.Text;
using Google.Protobuf;

public class JGJHCLEHMAE
{
	private static readonly byte[] FAKDBNJGMNA = Encoding.UTF8.GetBytes("sayhellotomylittlefried");

	private static readonly OMBKKHMNMFL IEJDKJNJKBK = new OMBKKHMNMFL();

	public static string CPGPOPAENFH<T>(T DKMPBDOFJNA) where T : IMessage, new()
	{
		byte[] bytes = Encoding.UTF8.GetBytes(typeof(T).FullName);
		int num = bytes.Length;
		int num2 = DKMPBDOFJNA.CalculateSize();
		int num3 = 2 + num + num2;
		OMBKKHMNMFL.NLLGPMMPKKH nLLGPMMPKKH = IEJDKJNJKBK.OMNGILHGJBB(num3);
		nLLGPMMPKKH.MDOEPDEILIN[0] = (byte)(num & 0xFF);
		nLLGPMMPKKH.MDOEPDEILIN[1] = (byte)(num >> 8);
		Array.Copy(bytes, 0, nLLGPMMPKKH.MDOEPDEILIN, 2, num);
		using (MemoryStream output = new MemoryStream(nLLGPMMPKKH.MDOEPDEILIN, 2 + num, num2))
		{
			DKMPBDOFJNA.WriteTo(output);
		}
		for (int i = 0; i < num3; i++)
		{
			nLLGPMMPKKH.MDOEPDEILIN[i] ^= FAKDBNJGMNA[i % FAKDBNJGMNA.Length];
		}
		try
		{
			string text = Convert.ToBase64String(nLLGPMMPKKH.MDOEPDEILIN, 0, num3);
			return "[NBCOPPB]" + text + "[/NBCOPPB]";
		}
		catch (Exception ex)
		{
			NKPCJIMOOLG.HCACLDKOOCC(ex.ToString());
			return string.Empty;
		}
		finally
		{
			IEJDKJNJKBK.CPNFABMHKPK(nLLGPMMPKKH);
		}
	}

	private static Type DDGGCGGMJEE(string JMEANDNHGMI)
	{
		Type type = Type.GetType(JMEANDNHGMI);
		if (type != null)
		{
			return type;
		}
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		for (int i = 0; i < assemblies.Length; i++)
		{
			type = assemblies[i].GetType(JMEANDNHGMI);
			if (type != null)
			{
				return type;
			}
		}
		throw new InvalidOperationException("Cannot resolve type '" + JMEANDNHGMI + "'.");
	}

	public JGJHCLEHMAE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}

	public static T BIEPKLJPILC<T>(string FLEAGEJNCKJ) where T : IMessage, new()
	{
		byte[] array = Convert.FromBase64String(FLEAGEJNCKJ);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] ^= FAKDBNJGMNA[i % FAKDBNJGMNA.Length];
		}
		int num = array[0] | (array[1] << 8);
		int num2 = 2 + num;
		T result = new T();
		result.MergeFrom(new CodedInputStream(array, num2, array.Length - num2));
		return result;
	}

	public static IMessage GCOFAHPBIIL(string FLEAGEJNCKJ)
	{
		byte[] array = Convert.FromBase64String(FLEAGEJNCKJ);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] ^= FAKDBNJGMNA[i % FAKDBNJGMNA.Length];
		}
		int num = array[0] | (array[1] << 8);
		string jMEANDNHGMI = Encoding.UTF8.GetString(array, 2, num);
		int num2 = 2 + num;
		IMessage message = (IMessage)Activator.CreateInstance(DDGGCGGMJEE(jMEANDNHGMI));
		message.MergeFrom(new CodedInputStream(array, num2, array.Length - num2));
		return message;
	}
}

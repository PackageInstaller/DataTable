using System;
using System.IO;
using Google.Protobuf;

public static class PKDDGJNMOMK
{
	private static readonly MemoryStream HLOPGPCBEHM = new MemoryStream();

	private static readonly MemoryStream PAFJOHLHLKI = new MemoryStream();

	private static readonly CodedOutputStream KIHFICAHOJI = new CodedOutputStream(PAFJOHLHLKI, leaveOpen: true);

	private const ushort JBEFGPHLFEE = 5;

	private const ushort MBHNDPDGCGB = 7;

	private const ushort HCDGIGOMLAN = 9;

	public static T BECFBAKNBKA<T>(byte[] HPGDCKOAEJL, int MKEMAJFGGCH, int CCFNJIAIHMB) where T : IMessage, new()
	{
		T val = new T();
		val.MergeFrom(HPGDCKOAEJL, MKEMAJFGGCH, CCFNJIAIHMB);
		return val;
	}

	public static void KFHFGALLIDK(ushort EOEOODJGNGC, DJNHOCIIBMF HBCFHOLICIK, IMessage DKMPBDOFJNA, string ABLNKNNADME, MemoryStream MLJAAIOBKGA)
	{
		lock (HLOPGPCBEHM)
		{
			int num = DKMPBDOFJNA.CalculateSize();
			KIHFICAHOJI.Flush();
			PAFJOHLHLKI.SetLength(0L);
			DKMPBDOFJNA.WriteTo(KIHFICAHOJI);
			bool flag = !string.IsNullOrEmpty(ABLNKNNADME);
			KIHFICAHOJI.Flush();
			HLOPGPCBEHM.SetLength(9 + num);
			byte[] buffer = HLOPGPCBEHM.GetBuffer();
			CKIBIDBOEMG(EOEOODJGNGC, buffer, 0);
			CLNKDGHHHDO((byte)(flag ? 1u : 0u), buffer, 2);
			CKIBIDBOEMG((ushort)(9 + num - 5), buffer, 3);
			CKIBIDBOEMG((ushort)HBCFHOLICIK.KGGCAEPMFHB(), buffer, 5);
			CKIBIDBOEMG((ushort)num, buffer, 7);
			Array.Copy(PAFJOHLHLKI.GetBuffer(), 0L, buffer, 9L, PAFJOHLHLKI.Length);
			if (flag)
			{
				int length = ABLNKNNADME.Length;
				for (int i = 0; i < num + 4; i++)
				{
					buffer[5 + i] = (byte)(buffer[5 + i] ^ ABLNKNNADME.get_Chars(i % length));
				}
			}
			MLJAAIOBKGA.Write(buffer, 0, (int)HLOPGPCBEHM.Length);
		}
	}

	private static void CKIBIDBOEMG(ushort NECKPKCEBJM, byte[] CBGJPGEAHKH, int MKEMAJFGGCH)
	{
		CLNKDGHHHDO((byte)(NECKPKCEBJM & 0xFF), CBGJPGEAHKH, MKEMAJFGGCH);
		CLNKDGHHHDO((byte)((NECKPKCEBJM >> 8) & 0xFF), CBGJPGEAHKH, MKEMAJFGGCH + 1);
	}

	public static void KFHFGALLIDK(ushort EOEOODJGNGC, DJNHOCIIBMF HBCFHOLICIK, IMessage DKMPBDOFJNA, string ABLNKNNADME, out byte[] EJAPKFKLGAL, out int MKEMAJFGGCH, out int CCFNJIAIHMB)
	{
		lock (HLOPGPCBEHM)
		{
			int num = DKMPBDOFJNA.CalculateSize();
			KIHFICAHOJI.Flush();
			PAFJOHLHLKI.SetLength(0L);
			DKMPBDOFJNA.WriteTo(KIHFICAHOJI);
			bool flag = !string.IsNullOrEmpty(ABLNKNNADME);
			KIHFICAHOJI.Flush();
			HLOPGPCBEHM.SetLength(9 + num);
			byte[] buffer = HLOPGPCBEHM.GetBuffer();
			CKIBIDBOEMG(EOEOODJGNGC, buffer, 0);
			CLNKDGHHHDO((byte)(flag ? 1u : 0u), buffer, 2);
			CKIBIDBOEMG((ushort)(9 + num - 5), buffer, 3);
			CKIBIDBOEMG((ushort)HBCFHOLICIK.KGGCAEPMFHB(), buffer, 5);
			CKIBIDBOEMG((ushort)num, buffer, 7);
			Array.Copy(PAFJOHLHLKI.GetBuffer(), 0L, buffer, 9L, PAFJOHLHLKI.Length);
			if (flag)
			{
				int length = ABLNKNNADME.Length;
				for (int i = 0; i < num + 4; i++)
				{
					buffer[5 + i] = (byte)(buffer[5 + i] ^ ABLNKNNADME.get_Chars(i % length));
				}
			}
			CCFNJIAIHMB = (int)HLOPGPCBEHM.Length;
			EJAPKFKLGAL = new byte[CCFNJIAIHMB];
			Array.Copy(buffer, EJAPKFKLGAL, CCFNJIAIHMB);
			MKEMAJFGGCH = 0;
		}
	}

	private static void CLNKDGHHHDO(byte FMDHHEJLPML, byte[] CBGJPGEAHKH, int MKEMAJFGGCH)
	{
		CBGJPGEAHKH[MKEMAJFGGCH] = FMDHHEJLPML;
	}

	public static void KFHFGALLIDK<T>(T DKMPBDOFJNA, string ABLNKNNADME, out byte[] EJAPKFKLGAL, out int MKEMAJFGGCH, out int CCFNJIAIHMB) where T : IMessage, DJNHOCIIBMF
	{
		KFHFGALLIDK(0, DKMPBDOFJNA, DKMPBDOFJNA, ABLNKNNADME, out EJAPKFKLGAL, out MKEMAJFGGCH, out CCFNJIAIHMB);
	}
}

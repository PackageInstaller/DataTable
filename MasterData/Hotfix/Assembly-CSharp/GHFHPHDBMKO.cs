using System;
using System.Collections.Generic;
using System.IO;
using GF2.BattleRecorder;
using Google.Protobuf;
using ProtoCsmsg;

public class GHFHPHDBMKO : ENDPDEKKAJM, GBGKODMIKAO
{
	public const string JJMMOIIJAAE = "BattleArchive";

	public const string NHCHFBAEKDM = "last_battle.rec";

	public const string GOPOKNCHIMN = "last_stageOther.rec";

	private static readonly byte[] KKOIAGHGMNK = new byte[23]
	{
		69, 45, 89, 51, 47, 23, 3, 15, 6, 7,
		1, 3, 9, 48, 32, 54, 7, 43, 98, 43,
		23, 9, 45
	};

	private static readonly byte[] CEHGPDPBKAF = new byte[6] { 1, 6, 9, 89, 231, 250 };

	private static readonly byte[] CMCPOHLPJPP = new byte[4] { 26, 95, 97, 36 };

	private string OHLLGCNKNDB;

	private FEKDHKPJCEE CFBODECJMIH;

	private static readonly object IALHMJEHMNC = new object();

	[ThreadStatic]
	private static MemoryStream JEDKIBHEDGG;

	public bool FMPELFEGOKJ(out StageOther AKBBDBGCBGD)
	{
		return DDGABEDHLCP(Path.Combine(OHLLGCNKNDB, "BattleArchive"), out AKBBDBGCBGD);
	}

	public bool IHBPANNGGEF(out NBCRecorder JEBLCNHOKLF)
	{
		return IHBPANNGGEF(Path.Combine(OHLLGCNKNDB, "BattleArchive"), out JEBLCNHOKLF);
	}

	public List<EGBMAKFBMOC> OEHKOOGHDGG()
	{
		return CFBODECJMIH.OEHKOOGHDGG();
	}

	public List<EGBMAKFBMOC> BAMJPNGNDAI(string NGBDKLHFGID)
	{
		return CFBODECJMIH.BAMJPNGNDAI(NGBDKLHFGID);
	}

	public static bool DDGABEDHLCP(string NGBDKLHFGID, out StageOther AKBBDBGCBGD)
	{
		AKBBDBGCBGD = null;
		byte[] buffer;
		long length;
		lock (IALHMJEHMNC)
		{
			try
			{
				string path = Path.Combine(NGBDKLHFGID, "last_stageOther.rec");
				if (!File.Exists(path))
				{
					return false;
				}
				using FileStream fileStream = new FileStream(path, FileMode.Open);
				MemoryStream memoryStream = LFEDNAIPONG();
				fileStream.CopyTo(memoryStream);
				buffer = memoryStream.GetBuffer();
				length = memoryStream.Length;
			}
			catch (Exception)
			{
				return false;
			}
		}
		try
		{
			long num = KKOIAGHGMNK.Length;
			for (int i = CEHGPDPBKAF.Length; i < length; i++)
			{
				buffer[i] ^= KKOIAGHGMNK[i % num];
			}
			for (int j = 1; j <= CMCPOHLPJPP.Length; j++)
			{
				if (buffer[length - j] != CMCPOHLPJPP[CMCPOHLPJPP.Length - j])
				{
					return false;
				}
			}
			AKBBDBGCBGD = StageOther.Parser.ParseFrom(buffer, CEHGPDPBKAF.Length, (int)(length - CEHGPDPBKAF.Length - CMCPOHLPJPP.Length));
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public byte[] AHHOGMIBCHM(long FLCBJKHHBKN, int BKMCHIMOCBC, byte[] LAICDIHEFJL, byte[] IJHNAFJDKKD)
	{
		return CFBODECJMIH.AHHOGMIBCHM(FLCBJKHHBKN, BKMCHIMOCBC, LAICDIHEFJL, IJHNAFJDKKD);
	}

	public void IKNMEMBFMPN(NBCRecorder JEBLCNHOKLF)
	{
		MemoryStream memoryStream = LFEDNAIPONG();
		memoryStream.Write(CEHGPDPBKAF, 0, CEHGPDPBKAF.Length);
		JEBLCNHOKLF.WriteTo(memoryStream);
		memoryStream.Write(CMCPOHLPJPP, 0, CMCPOHLPJPP.Length);
		byte[] buffer = memoryStream.GetBuffer();
		long length = memoryStream.Length;
		long num = KKOIAGHGMNK.Length;
		for (int i = CEHGPDPBKAF.Length; i < length; i++)
		{
			buffer[i] ^= KKOIAGHGMNK[i % num];
		}
		lock (IALHMJEHMNC)
		{
			string text = Path.Combine(OHLLGCNKNDB, "BattleArchive");
			string path = Path.Combine(text, "last_battle.rec");
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			using FileStream fileStream = new FileStream(path, FileMode.CreateNew);
			fileStream.Write(buffer, 0, (int)length);
		}
	}

	public void LFCDJMJJNBF(List<EGBMAKFBMOC> EPJDHCJCAKG)
	{
		CFBODECJMIH.FCHOFKPIBOE(EPJDHCJCAKG);
	}

	public GHFHPHDBMKO(string FKJAIBBLNCA)
	{
		OHLLGCNKNDB = FKJAIBBLNCA;
		CFBODECJMIH = new FEKDHKPJCEE();
		CFBODECJMIH.LPGHBBNLIFA(OHLLGCNKNDB);
	}

	public bool KHKKDBDAEGM(out NBCRecorder JEBLCNHOKLF)
	{
		return IHBPANNGGEF(out JEBLCNHOKLF);
	}

	public void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
	}

	public void HONMOCKKOCA(StageOther AKBBDBGCBGD)
	{
		if (AKBBDBGCBGD == null)
		{
			return;
		}
		MemoryStream memoryStream = LFEDNAIPONG();
		memoryStream.Write(CEHGPDPBKAF, 0, CEHGPDPBKAF.Length);
		AKBBDBGCBGD.WriteTo(memoryStream);
		memoryStream.Write(CMCPOHLPJPP, 0, CMCPOHLPJPP.Length);
		byte[] buffer = memoryStream.GetBuffer();
		long length = memoryStream.Length;
		long num = KKOIAGHGMNK.Length;
		for (int i = CEHGPDPBKAF.Length; i < length; i++)
		{
			buffer[i] ^= KKOIAGHGMNK[i % num];
		}
		lock (IALHMJEHMNC)
		{
			string text = Path.Combine(OHLLGCNKNDB, "BattleArchive");
			string path = Path.Combine(text, "last_stageOther.rec");
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			using FileStream fileStream = new FileStream(path, FileMode.CreateNew);
			fileStream.Write(buffer, 0, (int)length);
		}
	}

	public byte[] DEMOBFIGDKM(long FLCBJKHHBKN, int BKMCHIMOCBC, byte[] LAICDIHEFJL, byte[] IJHNAFJDKKD)
	{
		return CFBODECJMIH.DEMOBFIGDKM(FLCBJKHHBKN, BKMCHIMOCBC, LAICDIHEFJL, IJHNAFJDKKD);
	}

	public static bool IHBPANNGGEF(string NGBDKLHFGID, out NBCRecorder JEBLCNHOKLF)
	{
		JEBLCNHOKLF = null;
		byte[] buffer;
		long length;
		lock (IALHMJEHMNC)
		{
			try
			{
				string path = Path.Combine(NGBDKLHFGID, "last_battle.rec");
				if (!File.Exists(path))
				{
					return false;
				}
				using FileStream fileStream = new FileStream(path, FileMode.Open);
				MemoryStream memoryStream = LFEDNAIPONG();
				fileStream.CopyTo(memoryStream);
				buffer = memoryStream.GetBuffer();
				length = memoryStream.Length;
			}
			catch (Exception)
			{
				return false;
			}
		}
		try
		{
			long num = KKOIAGHGMNK.Length;
			for (int i = CEHGPDPBKAF.Length; i < length; i++)
			{
				buffer[i] ^= KKOIAGHGMNK[i % num];
			}
			for (int j = 1; j <= CMCPOHLPJPP.Length; j++)
			{
				if (buffer[length - j] != CMCPOHLPJPP[CMCPOHLPJPP.Length - j])
				{
					return false;
				}
			}
			JEBLCNHOKLF = NBCRecorder.Parser.ParseFrom(buffer, CEHGPDPBKAF.Length, (int)(length - CEHGPDPBKAF.Length - CMCPOHLPJPP.Length));
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public void HPAIBCEGLKE(List<EGBMAKFBMOC> EPJDHCJCAKG)
	{
		CFBODECJMIH.HPAIBCEGLKE(EPJDHCJCAKG);
	}

	public List<EGBMAKFBMOC> BAMJPNGNDAI()
	{
		return CFBODECJMIH.BAMJPNGNDAI();
	}

	public void Release()
	{
		CFBODECJMIH?.GCOIBHGFMOC();
		CFBODECJMIH = null;
	}

	private static MemoryStream LFEDNAIPONG()
	{
		MemoryStream memoryStream = JEDKIBHEDGG;
		if (memoryStream == null)
		{
			memoryStream = (JEDKIBHEDGG = new MemoryStream(4096));
		}
		memoryStream.SetLength(0L);
		return memoryStream;
	}

	public void FNNENEGFAPK(ENDPDEKKAJM DEGKOOMMKHI)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}

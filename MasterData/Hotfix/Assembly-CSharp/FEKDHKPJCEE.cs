using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;

public class FEKDHKPJCEE
{
	public const string CJDMNFBPFGK = "snapshot_catalog.data";

	public const string IPMFNPHOFEL = "snapshot_content.data";

	public const string IKJLKOPDBFK = "other_snapshot_catalog.data";

	public const string FGGLPMJACAF = "other_snapshot_content.data";

	private string OHLLGCNKNDB;

	private static readonly object CHFOCPNBMDD = new object();

	private List<EGBMAKFBMOC> CJFAICDDLLI(string NGBDKLHFGID, string OICLNGFHCKK)
	{
		lock (CHFOCPNBMDD)
		{
			List<EGBMAKFBMOC> list = new List<EGBMAKFBMOC>();
			string path = Path.Combine(NGBDKLHFGID, OICLNGFHCKK);
			if (!File.Exists(path))
			{
				return list;
			}
			using (BinaryReader binaryReader = new BinaryReader(File.Open(path, FileMode.Open)))
			{
				int num = binaryReader.ReadInt32();
				for (int i = 0; i < num; i++)
				{
					int jFDBEBMJNEE = binaryReader.ReadInt32();
					long mGCHOMNCHKJ = binaryReader.ReadInt64();
					int hOLGLJJKALN = binaryReader.ReadInt32();
					uint oGMMFJMFBMM = binaryReader.ReadUInt32();
					byte[] lAICDIHEFJL = binaryReader.ReadBytes(16);
					long bMEPAGMGAEN = binaryReader.ReadInt64();
					int bKMCHIMOCBC = binaryReader.ReadInt32();
					bool hEBMKJGHALO = binaryReader.ReadBoolean();
					EGBMAKFBMOC eGBMAKFBMOC = new EGBMAKFBMOC();
					eGBMAKFBMOC.GKILCGJJCEM(jFDBEBMJNEE, mGCHOMNCHKJ, hOLGLJJKALN, oGMMFJMFBMM, bMEPAGMGAEN, bKMCHIMOCBC, lAICDIHEFJL, hEBMKJGHALO);
					list.Add(eGBMAKFBMOC);
				}
			}
			return list;
		}
	}

	private void OINEACBEEMP(string FBIHLBMACFJ, List<EGBMAKFBMOC> EPJDHCJCAKG)
	{
		if (File.Exists(FBIHLBMACFJ))
		{
			File.Delete(FBIHLBMACFJ);
		}
		using BinaryWriter binaryWriter = new BinaryWriter(File.Open(FBIHLBMACFJ, FileMode.CreateNew));
		binaryWriter.Write(EPJDHCJCAKG.Count);
		int i = 0;
		for (int count = EPJDHCJCAKG.Count; i < count; i++)
		{
			EGBMAKFBMOC eGBMAKFBMOC = EPJDHCJCAKG.get_Item(i);
			if (eGBMAKFBMOC != null)
			{
				if (eGBMAKFBMOC.NFLNAENJKDC != null)
				{
					using MD5 mD = MD5.Create();
					byte[] lAICDIHEFJL = mD.ComputeHash(eGBMAKFBMOC.NFLNAENJKDC, 0, eGBMAKFBMOC.GCOFACOCFFC);
					eGBMAKFBMOC.ODDGKAHJONC(lAICDIHEFJL);
				}
				if (eGBMAKFBMOC.EJKGELKHBJN == null)
				{
					NKPCJIMOOLG.HCACLDKOOCC($"SaveSnapshotCatalog Index = [{i}], Buffer && BufferMD5 == null");
					break;
				}
				binaryWriter.Write(eGBMAKFBMOC.JGHOMMNALCB);
				binaryWriter.Write(eGBMAKFBMOC.IEBJBCIMBDM);
				binaryWriter.Write(eGBMAKFBMOC.KKKCENBMFKI);
				binaryWriter.Write(eGBMAKFBMOC.OKDJILPKGKL);
				binaryWriter.Write(eGBMAKFBMOC.EJKGELKHBJN);
				binaryWriter.Write(eGBMAKFBMOC.HCOMAIPCFGN);
				binaryWriter.Write(eGBMAKFBMOC.GCOFACOCFFC);
				binaryWriter.Write(eGBMAKFBMOC.LBBBCCGAFGH);
			}
			else
			{
				NKPCJIMOOLG.HCACLDKOOCC($"SaveSnapshotCatalog List[{i}] == null");
			}
		}
	}

	public List<EGBMAKFBMOC> BAMJPNGNDAI()
	{
		string nGBDKLHFGID = Path.Combine(OHLLGCNKNDB, "BattleArchive");
		return BAMJPNGNDAI(nGBDKLHFGID);
	}

	public List<EGBMAKFBMOC> OEHKOOGHDGG()
	{
		string nGBDKLHFGID = Path.Combine(OHLLGCNKNDB, "BattleArchive");
		return OEHKOOGHDGG(nGBDKLHFGID);
	}

	public void FCHOFKPIBOE(List<EGBMAKFBMOC> EPJDHCJCAKG)
	{
		lock (CHFOCPNBMDD)
		{
			string text = Path.Combine(OHLLGCNKNDB, "BattleArchive");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			OINEACBEEMP(Path.Combine(text, "other_snapshot_catalog.data"), EPJDHCJCAKG);
			ICAFIBMCJHJ(Path.Combine(text, "other_snapshot_content.data"), EPJDHCJCAKG);
		}
	}

	private bool EBPGIJFHIEL(byte[] ACCGGGPIHAM, byte[] FMDHHEJLPML)
	{
		if (ACCGGGPIHAM == null || FMDHHEJLPML == null)
		{
			return false;
		}
		if (ACCGGGPIHAM.Length != FMDHHEJLPML.Length)
		{
			return false;
		}
		for (int i = 0; i < ACCGGGPIHAM.Length; i++)
		{
			if (ACCGGGPIHAM[i] != FMDHHEJLPML[i])
			{
				return false;
			}
		}
		return true;
	}

	public List<EGBMAKFBMOC> OEHKOOGHDGG(string NGBDKLHFGID)
	{
		return CJFAICDDLLI(NGBDKLHFGID, "other_snapshot_catalog.data");
	}

	private void ICAFIBMCJHJ(string FBIHLBMACFJ, List<EGBMAKFBMOC> EPJDHCJCAKG)
	{
		if (EPJDHCJCAKG.Count <= 1 && File.Exists(FBIHLBMACFJ))
		{
			File.Delete(FBIHLBMACFJ);
		}
		using FileStream fileStream = new FileStream(FBIHLBMACFJ, FileMode.OpenOrCreate, FileAccess.ReadWrite);
		int i = 0;
		for (int count = EPJDHCJCAKG.Count; i < count; i++)
		{
			EGBMAKFBMOC eGBMAKFBMOC = EPJDHCJCAKG.get_Item(i);
			if (eGBMAKFBMOC != null && eGBMAKFBMOC.NFLNAENJKDC != null)
			{
				fileStream.Seek(eGBMAKFBMOC.HCOMAIPCFGN, SeekOrigin.Begin);
				fileStream.Write(eGBMAKFBMOC.NFLNAENJKDC, 0, eGBMAKFBMOC.GCOFACOCFFC);
				eGBMAKFBMOC.MEFMKEFJBKF();
			}
		}
	}

	public List<EGBMAKFBMOC> BAMJPNGNDAI(string NGBDKLHFGID)
	{
		return CJFAICDDLLI(NGBDKLHFGID, "snapshot_catalog.data");
	}

	public void GCOIBHGFMOC()
	{
	}

	public FEKDHKPJCEE()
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

	public byte[] DEMOBFIGDKM(long FLCBJKHHBKN, int BKMCHIMOCBC, byte[] LAICDIHEFJL, byte[] IJHNAFJDKKD)
	{
		return JONHFPCLHFB(FLCBJKHHBKN, BKMCHIMOCBC, LAICDIHEFJL, IJHNAFJDKKD, "snapshot_content.data");
	}

	public byte[] AHHOGMIBCHM(long FLCBJKHHBKN, int BKMCHIMOCBC, byte[] LAICDIHEFJL, byte[] IJHNAFJDKKD)
	{
		return JONHFPCLHFB(FLCBJKHHBKN, BKMCHIMOCBC, LAICDIHEFJL, IJHNAFJDKKD, "other_snapshot_content.data");
	}

	private byte[] JONHFPCLHFB(long FLCBJKHHBKN, int BKMCHIMOCBC, byte[] LAICDIHEFJL, byte[] IJHNAFJDKKD, string OICLNGFHCKK)
	{
		lock (CHFOCPNBMDD)
		{
			string path = Path.Combine(OHLLGCNKNDB, "BattleArchive", OICLNGFHCKK);
			if (!File.Exists(path))
			{
				return null;
			}
			byte[] array = null;
			using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read))
			{
				using BinaryReader binaryReader = new BinaryReader(fileStream);
				if (FLCBJKHHBKN >= 0 && FLCBJKHHBKN + BKMCHIMOCBC <= binaryReader.BaseStream.Length)
				{
					fileStream.Seek(FLCBJKHHBKN, SeekOrigin.Begin);
					if (IJHNAFJDKKD != null && IJHNAFJDKKD.Length > BKMCHIMOCBC)
					{
						binaryReader.Read(IJHNAFJDKKD, 0, BKMCHIMOCBC);
						array = IJHNAFJDKKD;
					}
					else
					{
						array = binaryReader.ReadBytes(BKMCHIMOCBC);
					}
					using MD5 mD = MD5.Create();
					byte[] fMDHHEJLPML = mD.ComputeHash(array, 0, BKMCHIMOCBC);
					if (!EBPGIJFHIEL(LAICDIHEFJL, fMDHHEJLPML))
					{
						NKPCJIMOOLG.HCACLDKOOCC("LoadBuffer Compare MD5 Failed");
						return null;
					}
				}
			}
			return array;
		}
	}

	public void LPGHBBNLIFA(string FKJAIBBLNCA)
	{
		OHLLGCNKNDB = FKJAIBBLNCA;
	}

	public void HPAIBCEGLKE(List<EGBMAKFBMOC> EPJDHCJCAKG)
	{
		lock (CHFOCPNBMDD)
		{
			string text = Path.Combine(OHLLGCNKNDB, "BattleArchive");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			OINEACBEEMP(Path.Combine(text, "snapshot_catalog.data"), EPJDHCJCAKG);
			ICAFIBMCJHJ(Path.Combine(text, "snapshot_content.data"), EPJDHCJCAKG);
		}
	}
}

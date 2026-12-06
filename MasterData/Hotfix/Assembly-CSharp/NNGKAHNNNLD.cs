using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public sealed class NNGKAHNNNLD
{
	public struct DFOHLNEHPGE
	{
		public int MDLJCPCEJCM;

		public int DMDHHKAKIGL;

		public int COLOCCLHHHO;
	}

	public struct PDMMJFLGCHA
	{
		public bool LOILLEENKPO;

		public float KLCPEBDGJAM;

		public Vector3 EDMLKCMJGCP;

		public bool PONPNCPPAJO(PDMMJFLGCHA FAGMGGJEEDO)
		{
			if (LOILLEENKPO == FAGMGGJEEDO.LOILLEENKPO)
			{
				if (LOILLEENKPO)
				{
					if (KLCPEBDGJAM.Equals(FAGMGGJEEDO.KLCPEBDGJAM))
					{
						return EDMLKCMJGCP.Equals(FAGMGGJEEDO.EDMLKCMJGCP);
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	public const int IAFJDOGNNLM = 3;

	public const int GDBLABODAHL = 16;

	public const int NFHPBINDJBO = 256;

	public const float CMFDKDHLEBL = 0.5f;

	public const float CBHFDPHNOCL = 0f;

	public const float AEPBCJNGFNB = 100f;

	public const int BBCCOJDJPKA = 8192;

	public const int COHMGEKOKLH = 1000000;

	public const int LKIHKAJCBDK = 67108864;

	public const int HOFFGMFCLDI = 4;

	private const int CJPLCPBCDAD = 826820167;

	[CompilerGenerated]
	private string PCFMAPMNPDH__BackingField;

	[CompilerGenerated]
	private string DMAIPKMNHAO__BackingField;

	[CompilerGenerated]
	private string DLDHDJDGAEF__BackingField;

	[CompilerGenerated]
	private float HPLMCMAAOLF__BackingField;

	[CompilerGenerated]
	private float IIMFKICOCOG__BackingField;

	[CompilerGenerated]
	private float EECLOKELOBN__BackingField;

	[CompilerGenerated]
	private float NCFKOEPCACM__BackingField;

	[CompilerGenerated]
	private int FJJJJNMBCFH__BackingField;

	[CompilerGenerated]
	private int GIHKBFGGLDJ__BackingField;

	[CompilerGenerated]
	private int JDKPCNDJNKG__BackingField;

	private byte[] EJAPKFKLGAL;

	private int ABBJACHPKOH;

	private int GLMABDFMLHP;

	private int MMBBNKLCFNN;

	private int JIDNGGGPJJM;

	private Dictionary<long, int> MBKMMPBKNPP;

	public string OAMIGAHCEPF
	{
		[CompilerGenerated]
		get
		{
			return PCFMAPMNPDH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PCFMAPMNPDH__BackingField = value;
		}
	}

	public string CJBPBGBJABA
	{
		[CompilerGenerated]
		get
		{
			return DMAIPKMNHAO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DMAIPKMNHAO__BackingField = value;
		}
	}

	public string JFDEPGDBLKN
	{
		[CompilerGenerated]
		get
		{
			return DLDHDJDGAEF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DLDHDJDGAEF__BackingField = value;
		}
	}

	public float PBMLHHOLDDJ
	{
		[CompilerGenerated]
		get
		{
			return HPLMCMAAOLF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HPLMCMAAOLF__BackingField = value;
		}
	}

	public float GFACGEDMOCL
	{
		[CompilerGenerated]
		get
		{
			return IIMFKICOCOG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IIMFKICOCOG__BackingField = value;
		}
	}

	public float NDDLNFLBFNA
	{
		[CompilerGenerated]
		get
		{
			return EECLOKELOBN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EECLOKELOBN__BackingField = value;
		}
	}

	public float GENFIDJHNHH
	{
		[CompilerGenerated]
		get
		{
			return NCFKOEPCACM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NCFKOEPCACM__BackingField = value;
		}
	}

	public int LFNLBFOGHNM
	{
		[CompilerGenerated]
		get
		{
			return FJJJJNMBCFH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FJJJJNMBCFH__BackingField = value;
		}
	}

	public int MJDLPBBENFJ
	{
		[CompilerGenerated]
		get
		{
			return GIHKBFGGLDJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GIHKBFGGLDJ__BackingField = value;
		}
	}

	public int DODDFCDCHBK
	{
		[CompilerGenerated]
		get
		{
			return JDKPCNDJNKG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JDKPCNDJNKG__BackingField = value;
		}
	}

	public long INACMLPMKBB => (long)LFNLBFOGHNM * 44L + ((long)MJDLPBBENFJ + 1L) * 4 + (long)DODDFCDCHBK * 4L;

	public long BHCCABADAKI => (EJAPKFKLGAL != null) ? EJAPKFKLGAL.Length : 0;

	public long ELGAAAKOBFM => BHCCABADAKI + (long)LFNLBFOGHNM * 64L + (long)(OAMIGAHCEPF.Length + CJBPBGBJABA.Length + JFDEPGDBLKN.Length) * 2L + 256;

	private int LCCPFCDPIDC(int JFDBEBMJNEE)
	{
		int num = JIDNGGGPJJM + JFDBEBMJNEE * 4;
		return EJAPKFKLGAL[num] | (EJAPKFKLGAL[num + 1] << 8);
	}

	public bool FGJKGEJOKPD(int MDLJCPCEJCM, int DMDHHKAKIGL, out int CONEILLICCH, out int JCECOLIPJCB)
	{
		CONEILLICCH = (JCECOLIPJCB = 0);
		int num = LHMLLPNMHED(MDLJCPCEJCM, 16);
		int num2 = LHMLLPNMHED(DMDHHKAKIGL, 16);
		if (!MBKMMPBKNPP.TryGetValue(OMLJOLDNBOE(num, num2), out var value))
		{
			return false;
		}
		int num3 = (DMDHHKAKIGL - num2 * 16) * 16 + MDLJCPCEJCM - num * 16;
		int num4 = num3 >> 5;
		int num5 = num3 & 0x1F;
		int num6 = GLMABDFMLHP + value * 32;
		uint num7 = OJPFEJIEPBN(num6 + num4 * 4);
		uint num8 = (uint)(1 << num5);
		if ((num7 & num8) == 0)
		{
			return false;
		}
		int num9 = FDDDOJBPILC(num7 & (num8 - 1));
		for (int i = 0; i < num4; i++)
		{
			num9 += FDDDOJBPILC(OJPFEJIEPBN(num6 + i * 4));
		}
		int num10 = OBPCKNCFAGJ(ABBJACHPKOH + value * 12 + 8) + num9;
		CONEILLICCH = OBPCKNCFAGJ(MMBBNKLCFNN + num10 * 4);
		JCECOLIPJCB = OBPCKNCFAGJ(MMBBNKLCFNN + (num10 + 1) * 4);
		return true;
	}

	private float EIDIBPDDAPG(int JFDBEBMJNEE)
	{
		return (float)((double)PBMLHHOLDDJ + (double)LCCPFCDPIDC(JFDBEBMJNEE) / (double)GFACGEDMOCL);
	}

	public static ushort NKDDEOBNDNN(Vector3 EDMLKCMJGCP)
	{
		if (!INHPOOJPCNB(EDMLKCMJGCP.x) || !INHPOOJPCNB(EDMLKCMJGCP.y) || !INHPOOJPCNB(EDMLKCMJGCP.z) || EDMLKCMJGCP.y <= 0f || EDMLKCMJGCP.sqrMagnitude < 1E-06f || Mathf.Abs(EDMLKCMJGCP.sqrMagnitude - 1f) > 0.01f)
		{
			throw new InvalidDataException("Invalid upward surface Normal.");
		}
		EDMLKCMJGCP.Normalize();
		float num = 1f / (Mathf.Abs(EDMLKCMJGCP.x) + Mathf.Abs(EDMLKCMJGCP.y) + Mathf.Abs(EDMLKCMJGCP.z));
		float num2 = EDMLKCMJGCP.x * num;
		float num3 = EDMLKCMJGCP.z * num;
		int num4 = (int)Math.Floor(((double)num2 * 0.5 + 0.5) * 255.0 + 0.5);
		int num5 = (int)Math.Floor(((double)num3 * 0.5 + 0.5) * 255.0 + 0.5);
		return (ushort)(num4 | (num5 << 8));
	}

	public static NNGKAHNNNLD EDODLGNHGPF(byte[] CBGJPGEAHKH, string ALLPIJAAKPC, Action<string, int, int> DEFOAMHMDLH = null)
	{
		if (CBGJPGEAHKH != null && CBGJPGEAHKH.Length >= 8 && BitConverter.ToInt32(CBGJPGEAHKH, 0) == 826820167 && BitConverter.ToInt32(CBGJPGEAHKH, 4) != 3)
		{
			throw new InvalidDataException("Unsupported heightfield version. Re-bake the Scene heightfield with version 3.");
		}
		if (CBGJPGEAHKH == null || CBGJPGEAHKH.Length < 96 || CBGJPGEAHKH.Length > 67108864)
		{
			throw new InvalidDataException("Invalid heightfield file length.");
		}
		using (SHA256 sHA = SHA256.Create())
		{
			byte[] array = sHA.ComputeHash(CBGJPGEAHKH, 0, CBGJPGEAHKH.Length - 32);
			for (int i = 0; i < 32; i++)
			{
				if (array[i] != CBGJPGEAHKH[CBGJPGEAHKH.Length - 32 + i])
				{
					throw new InvalidDataException("Heightfield checksum mismatch.");
				}
			}
		}
		using MemoryStream memoryStream = new MemoryStream(CBGJPGEAHKH, 0, CBGJPGEAHKH.Length - 32, writable: false);
		using BinaryReader binaryReader = new BinaryReader(memoryStream, Encoding.UTF8);
		if (binaryReader.ReadInt32() != 826820167 || binaryReader.ReadInt32() != 3 || binaryReader.ReadSingle() != 0.5f || binaryReader.ReadSingle() != 0f || binaryReader.ReadInt32() != 16)
		{
			throw new InvalidDataException("Unsupported heightfield version or sampling grid. Re-bake the Scene heightfield with version 3.");
		}
		NNGKAHNNNLD nNGKAHNNNLD = new NNGKAHNNNLD
		{
			EJAPKFKLGAL = CBGJPGEAHKH,
			OAMIGAHCEPF = FOOBNEKMGOP(binaryReader),
			CJBPBGBJABA = FOOBNEKMGOP(binaryReader),
			JFDEPGDBLKN = FOOBNEKMGOP(binaryReader),
			PBMLHHOLDDJ = binaryReader.ReadSingle(),
			GFACGEDMOCL = binaryReader.ReadSingle(),
			NDDLNFLBFNA = binaryReader.ReadSingle(),
			GENFIDJHNHH = binaryReader.ReadSingle(),
			LFNLBFOGHNM = IPDKKDPPKMG(binaryReader, 8192),
			MJDLPBBENFJ = IPDKKDPPKMG(binaryReader, 2097152),
			DODDFCDCHBK = IPDKKDPPKMG(binaryReader, 1000000)
		};
		if (nNGKAHNNNLD.OAMIGAHCEPF != BGLAGFPJCIB(ALLPIJAAKPC))
		{
			throw new InvalidDataException("Heightfield Scene identity mismatch.");
		}
		if (binaryReader.ReadInt64() != nNGKAHNNNLD.INACMLPMKBB || nNGKAHNNNLD.INACMLPMKBB != memoryStream.Length - memoryStream.Position)
		{
			throw new InvalidDataException("Heightfield payload length mismatch.");
		}
		nNGKAHNNNLD.ABBJACHPKOH = (int)memoryStream.Position;
		nNGKAHNNNLD.GLMABDFMLHP = nNGKAHNNNLD.ABBJACHPKOH + nNGKAHNNNLD.LFNLBFOGHNM * 12;
		nNGKAHNNNLD.MMBBNKLCFNN = nNGKAHNNNLD.GLMABDFMLHP + nNGKAHNNNLD.LFNLBFOGHNM * 32;
		nNGKAHNNNLD.JIDNGGGPJJM = nNGKAHNNNLD.MMBBNKLCFNN + (nNGKAHNNNLD.MJDLPBBENFJ + 1) * 4;
		nNGKAHNNNLD.DPDOMOFBFAB(DEFOAMHMDLH);
		return nNGKAHNNNLD;
	}

	public int GEAKNOBMICB(int MDLJCPCEJCM, int DMDHHKAKIGL, float IPMJDLGHFKD, float ECFPBBKADOG, float GKMAKFGNCGJ, int IMJEPJKHLDA, bool OKDABHFINID, float FHHCMHPDHKJ, float KBNMCGEJAHA)
	{
		if (IMJEPJKHLDA != -1)
		{
			return -1;
		}
		return GEAKNOBMICB(MDLJCPCEJCM, DMDHHKAKIGL, IPMJDLGHFKD, ECFPBBKADOG, GKMAKFGNCGJ, OKDABHFINID, FHHCMHPDHKJ, KBNMCGEJAHA);
	}

	private int OBPCKNCFAGJ(int MKEMAJFGGCH)
	{
		return (int)OJPFEJIEPBN(MKEMAJFGGCH);
	}

	public static ushort FBKGJNFMDGA(float KLCPEBDGJAM, float NGBGECOAPNL, float NLEPJEHDPIN)
	{
		if (!INHPOOJPCNB(KLCPEBDGJAM) || !INHPOOJPCNB(NGBGECOAPNL) || !INHPOOJPCNB(NLEPJEHDPIN) || NLEPJEHDPIN <= 0f)
		{
			throw new InvalidDataException("Invalid height quantization parameters.");
		}
		double num = ((double)KLCPEBDGJAM - (double)NGBGECOAPNL) * (double)NLEPJEHDPIN;
		if (num < 0.0 || num > 65535.0)
		{
			throw new InvalidDataException("Height range exceeds ushort capacity. Reduce heightScale and re-bake; no precision was changed automatically.");
		}
		return (ushort)Math.Floor(num + 0.5);
	}

	public static NNGKAHNNNLD CPHAJOBJLKL(string JJHIEGJDPCP, string FODFCDFMHCG, string DMONKEBEGBO, float NGBGECOAPNL, float KNANNLAAHBJ, float NLEPJEHDPIN, DFOHLNEHPGE[] CMBBDEAEFEH, byte[] NPBCDCMIMAP, int[] BAEFHEELICO, byte[] AKPDMDMOEBL, Action<string, int, int> DEFOAMHMDLH = null)
	{
		if (CMBBDEAEFEH == null || NPBCDCMIMAP == null || BAEFHEELICO == null || AKPDMDMOEBL == null || NPBCDCMIMAP.Length != CMBBDEAEFEH.Length * 32 || AKPDMDMOEBL.Length % 4 != 0)
		{
			throw new InvalidDataException("Invalid packed writer tables.");
		}
		long num = (long)CMBBDEAEFEH.Length * 44L + (long)BAEFHEELICO.Length * 4L + AKPDMDMOEBL.Length + 12416;
		if (num > 67108864)
		{
			throw new InvalidDataException("Heightfield file exceeds 64 MiB.");
		}
		using MemoryStream memoryStream = new MemoryStream((int)num);
		using BinaryWriter binaryWriter = new BinaryWriter(memoryStream, Encoding.UTF8, leaveOpen: true);
		binaryWriter.Write(826820167);
		binaryWriter.Write(3);
		binaryWriter.Write(0.5f);
		binaryWriter.Write(0f);
		binaryWriter.Write(16);
		APOMGADGAOA(binaryWriter, JJHIEGJDPCP);
		APOMGADGAOA(binaryWriter, FODFCDFMHCG);
		APOMGADGAOA(binaryWriter, DMONKEBEGBO);
		binaryWriter.Write(NGBGECOAPNL);
		binaryWriter.Write(NLEPJEHDPIN);
		binaryWriter.Write(NGBGECOAPNL);
		binaryWriter.Write(KNANNLAAHBJ);
		binaryWriter.Write(CMBBDEAEFEH.Length);
		binaryWriter.Write(BAEFHEELICO.Length - 1);
		binaryWriter.Write(AKPDMDMOEBL.Length / 4);
		binaryWriter.Write((long)CMBBDEAEFEH.Length * 44L + (long)BAEFHEELICO.Length * 4L + AKPDMDMOEBL.Length);
		for (int i = 0; i < CMBBDEAEFEH.Length; i++)
		{
			DFOHLNEHPGE dFOHLNEHPGE = CMBBDEAEFEH[i];
			binaryWriter.Write(dFOHLNEHPGE.MDLJCPCEJCM);
			binaryWriter.Write(dFOHLNEHPGE.DMDHHKAKIGL);
			binaryWriter.Write(dFOHLNEHPGE.COLOCCLHHHO);
		}
		binaryWriter.Write(NPBCDCMIMAP);
		foreach (int value in BAEFHEELICO)
		{
			binaryWriter.Write(value);
		}
		binaryWriter.Write(AKPDMDMOEBL);
		binaryWriter.Flush();
		using (SHA256 sHA = SHA256.Create())
		{
			binaryWriter.Write(sHA.ComputeHash(memoryStream.GetBuffer(), 0, (int)memoryStream.Length));
		}
		binaryWriter.Flush();
		return EDODLGNHGPF(memoryStream.ToArray(), JJHIEGJDPCP, DEFOAMHMDLH);
	}

	public static string BGLAGFPJCIB(string IGCJFEMAFAG)
	{
		if (string.IsNullOrWhiteSpace(IGCJFEMAFAG))
		{
			throw new ArgumentException("A Scene name is required.");
		}
		string text = IGCJFEMAFAG.Trim();
		string[] array = new string[3] { "_EDIT", "_GFPC", "_GFMB" };
		foreach (string text2 in array)
		{
			if (text.EndsWith(text2, StringComparison.Ordinal))
			{
				text = text.Substring(0, text.Length - text2.Length);
				break;
			}
		}
		if (text.Length == 0 || text.Length > 128 || text == "." || text == "..")
		{
			throw new ArgumentException("Invalid Scene key.");
		}
		string text3 = text;
		for (int i = 0; i < text3.Length; i++)
		{
			char c = text3.get_Chars(i);
			if (!char.IsLetterOrDigit(c) && c != '_' && c != '-')
			{
				throw new ArgumentException("Invalid Scene key character.");
			}
		}
		return text;
	}

	public PDMMJFLGCHA EHMPPDHGAEJ(float JAGEDBIJEOJ, float IAPJHHPIOKF, float IPMJDLGHFKD, float ECFPBBKADOG, float GKMAKFGNCGJ, bool OKDABHFINID, float FHHCMHPDHKJ, float KBNMCGEJAHA, out bool NNGMBKLMHNC)
	{
		NNGMBKLMHNC = false;
		if (!KDCOPNOLBGO(JAGEDBIJEOJ, out var JFDBEBMJNEE, out var MMGCMMPAOLN) || !KDCOPNOLBGO(IAPJHHPIOKF, out var JFDBEBMJNEE2, out var MMGCMMPAOLN2))
		{
			return default;
		}
		NNGMBKLMHNC = MMGCMMPAOLN != 0f || MMGCMMPAOLN2 != 0f;
		PDMMJFLGCHA result = new PDMMJFLGCHA
		{
			LOILLEENKPO = true
		};
		for (int i = 0; i <= ((MMGCMMPAOLN2 != 0f) ? 1 : 0); i++)
		{
			for (int j = 0; j <= ((MMGCMMPAOLN != 0f) ? 1 : 0); j++)
			{
				int num = GEAKNOBMICB(JFDBEBMJNEE + j, JFDBEBMJNEE2 + i, IPMJDLGHFKD, ECFPBBKADOG, GKMAKFGNCGJ, OKDABHFINID, FHHCMHPDHKJ, KBNMCGEJAHA);
				if (num < 0)
				{
					return default;
				}
				if (!NNGMBKLMHNC)
				{
					return new PDMMJFLGCHA
					{
						LOILLEENKPO = true,
						KLCPEBDGJAM = EIDIBPDDAPG(num),
						EDMLKCMJGCP = FKEOEKIOIKN(num)
					};
				}
				float num2 = ((j == 0) ? (1f - MMGCMMPAOLN) : MMGCMMPAOLN) * ((i == 0) ? (1f - MMGCMMPAOLN2) : MMGCMMPAOLN2);
				result.KLCPEBDGJAM += EIDIBPDDAPG(num) * num2;
				result.EDMLKCMJGCP += FKEOEKIOIKN(num) * num2;
			}
		}
		result.EDMLKCMJGCP = ((result.EDMLKCMJGCP.sqrMagnitude > 1E-06f) ? result.EDMLKCMJGCP.normalized : Vector3.up);
		if (!INHPOOJPCNB(result.KLCPEBDGJAM))
		{
			return default;
		}
		return result;
	}

	public void HBDMGAFFDDD()
	{
		if (MBKMMPBKNPP == null)
		{
			Dictionary<long, int> dictionary = new Dictionary<long, int>(LFNLBFOGHNM);
			for (int i = 0; i < LFNLBFOGHNM; i++)
			{
				dictionary.Add(OMLJOLDNBOE(OBPCKNCFAGJ(ABBJACHPKOH + i * 12), OBPCKNCFAGJ(ABBJACHPKOH + i * 12 + 4)), i);
			}
			MBKMMPBKNPP = dictionary;
		}
	}

	public PDMMJFLGCHA EHMPPDHGAEJ(float JAGEDBIJEOJ, float IAPJHHPIOKF, float IPMJDLGHFKD, float ECFPBBKADOG, float GKMAKFGNCGJ, int IMJEPJKHLDA, bool OKDABHFINID, float FHHCMHPDHKJ, float KBNMCGEJAHA, out bool NNGMBKLMHNC)
	{
		NNGMBKLMHNC = false;
		if (IMJEPJKHLDA != -1)
		{
			return default;
		}
		return EHMPPDHGAEJ(JAGEDBIJEOJ, IAPJHHPIOKF, IPMJDLGHFKD, ECFPBBKADOG, GKMAKFGNCGJ, OKDABHFINID, FHHCMHPDHKJ, KBNMCGEJAHA, out NNGMBKLMHNC);
	}

	public int GEAKNOBMICB(int MDLJCPCEJCM, int DMDHHKAKIGL, float IPMJDLGHFKD, float ECFPBBKADOG, float GKMAKFGNCGJ, bool OKDABHFINID, float FHHCMHPDHKJ, float KBNMCGEJAHA)
	{
		if (!INHPOOJPCNB(IPMJDLGHFKD) || !INHPOOJPCNB(ECFPBBKADOG) || !INHPOOJPCNB(GKMAKFGNCGJ) || ECFPBBKADOG < 0f || GKMAKFGNCGJ < 0f || (OKDABHFINID && (!INHPOOJPCNB(FHHCMHPDHKJ) || !INHPOOJPCNB(KBNMCGEJAHA) || KBNMCGEJAHA < 0f)) || !FGJKGEJOKPD(MDLJCPCEJCM, DMDHHKAKIGL, out var CONEILLICCH, out var JCECOLIPJCB))
		{
			return -1;
		}
		double num = (double)IPMJDLGHFKD - (double)GKMAKFGNCGJ;
		double num2 = (double)IPMJDLGHFKD + (double)ECFPBBKADOG;
		double num3 = double.PositiveInfinity;
		int result = -1;
		for (int i = CONEILLICCH; i < JCECOLIPJCB; i++)
		{
			float num4 = EIDIBPDDAPG(i);
			if ((double)num4 > num2)
			{
				break;
			}
			if (!((double)num4 < num) && (!OKDABHFINID || !(Math.Abs((double)num4 - (double)FHHCMHPDHKJ) > (double)KBNMCGEJAHA)))
			{
				double num5 = Math.Abs((double)num4 - (double)IPMJDLGHFKD);
				if (!(num5 >= num3))
				{
					result = i;
					num3 = num5;
				}
			}
		}
		return result;
	}

	public byte[] CGGGOHOJPGL(Action<string, int, int> DEFOAMHMDLH = null)
	{
		DPDOMOFBFAB(DEFOAMHMDLH);
		return EJAPKFKLGAL;
	}

	private static void APOMGADGAOA(BinaryWriter AIHOMIDFEJF, string IMBDBDFDNLH)
	{
		if (string.IsNullOrEmpty(IMBDBDFDNLH))
		{
			throw new InvalidDataException("Empty heightfield metadata.");
		}
		byte[] bytes = Encoding.UTF8.GetBytes(IMBDBDFDNLH);
		if (bytes.Length > 4096)
		{
			throw new InvalidDataException("Invalid heightfield string length.");
		}
		AIHOMIDFEJF.Write(bytes.Length);
		AIHOMIDFEJF.Write(bytes);
	}

	public static Vector3 AMAJFOKHFKN(byte ACCGGGPIHAM, byte FMDHHEJLPML)
	{
		float num = (float)(int)ACCGGGPIHAM * (2f / 255f) - 1f;
		float num2 = (float)(int)FMDHHEJLPML * (2f / 255f) - 1f;
		float num3 = 1f - Mathf.Abs(num) - Mathf.Abs(num2);
		if (num3 < 0f)
		{
			float num4 = num;
			num = (1f - Mathf.Abs(num2)) * MINEBGHIHKO(num4);
			num2 = (1f - Mathf.Abs(num4)) * MINEBGHIHKO(num2);
		}
		return new Vector3(num, Mathf.Max(0f, num3), num2).normalized;
	}

	private static string FOOBNEKMGOP(BinaryReader HGFPPIHHEPK)
	{
		int num = IPDKKDPPKMG(HGFPPIHHEPK, 4096);
		if (num > HGFPPIHHEPK.BaseStream.Length - HGFPPIHHEPK.BaseStream.Position)
		{
			throw new InvalidDataException("Truncated heightfield string.");
		}
		return new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true).GetString(HGFPPIHHEPK.ReadBytes(num));
	}

	public void DPDOMOFBFAB(Action<string, int, int> DEFOAMHMDLH = null)
	{
		if (OAMIGAHCEPF != BGLAGFPJCIB(OAMIGAHCEPF) || string.IsNullOrEmpty(CJBPBGBJABA) || string.IsNullOrEmpty(JFDEPGDBLKN) || !INHPOOJPCNB(PBMLHHOLDDJ) || !INHPOOJPCNB(GFACGEDMOCL) || GFACGEDMOCL <= 0f || !INHPOOJPCNB(NDDLNFLBFNA) || !INHPOOJPCNB(GENFIDJHNHH) || PBMLHHOLDDJ != NDDLNFLBFNA || GENFIDJHNHH < NDDLNFLBFNA || ((double)GENFIDJHNHH - (double)PBMLHHOLDDJ) * (double)GFACGEDMOCL > 65535.0)
		{
			throw new InvalidDataException("Invalid heightfield metadata or quantization range.");
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < LFNLBFOGHNM; i++)
		{
			int num4 = ABBJACHPKOH + i * 12;
			int num5 = OBPCKNCFAGJ(num4);
			int num6 = OBPCKNCFAGJ(num4 + 4);
			if (Math.Abs((long)num5) > 100000 || Math.Abs((long)num6) > 100000 || OBPCKNCFAGJ(num4 + 8) != num3 || (i > 0 && (num6 < num2 || (num6 == num2 && num5 <= num))))
			{
				throw new InvalidDataException("Invalid heightfield Tile directory.");
			}
			int num7 = 0;
			for (int j = 0; j < 8; j++)
			{
				num7 += FDDDOJBPILC(OJPFEJIEPBN(GLMABDFMLHP + i * 32 + j * 4));
			}
			if (num7 == 0)
			{
				throw new InvalidDataException("Empty heightfield Tile.");
			}
			num3 += num7;
			num = num5;
			num2 = num6;
		}
		if (num3 != MJDLPBBENFJ || OBPCKNCFAGJ(MMBBNKLCFNN) != 0 || OBPCKNCFAGJ(MMBBNKLCFNN + num3 * 4) != DODDFCDCHBK)
		{
			throw new InvalidDataException("Invalid heightfield Column endpoints.");
		}
		int num8 = 65535;
		int num9 = 0;
		for (int k = 0; k < num3; k++)
		{
			if ((k & 0xFFF) == 0)
			{
				DEFOAMHMDLH?.Invoke("校验高度场", k, num3);
			}
			int num10 = OBPCKNCFAGJ(MMBBNKLCFNN + k * 4);
			int num11 = OBPCKNCFAGJ(MMBBNKLCFNN + (k + 1) * 4);
			if (num10 < 0 || num10 >= num11 || num11 > DODDFCDCHBK)
			{
				throw new InvalidDataException("Invalid occupied Column range.");
			}
			for (int l = num10; l < num11; l++)
			{
				num8 = Math.Min(num8, LCCPFCDPIDC(l));
				num9 = Math.Max(num9, LCCPFCDPIDC(l));
				if (!INHPOOJPCNB(EIDIBPDDAPG(l)) || (l > num10 && LCCPFCDPIDC(l - 1) > LCCPFCDPIDC(l)))
				{
					throw new InvalidDataException("Invalid packed Layer order.");
				}
				int num12 = JIDNGGGPJJM + l * 4;
				float f = (float)(int)EJAPKFKLGAL[num12 + 2] * (2f / 255f) - 1f;
				float f2 = (float)(int)EJAPKFKLGAL[num12 + 3] * (2f / 255f) - 1f;
				if (Mathf.Abs(f) + Mathf.Abs(f2) > 1.01f)
				{
					throw new InvalidDataException("Invalid upward packed Normal.");
				}
			}
		}
		if (num8 != 0 || num9 != FBKGJNFMDGA(GENFIDJHNHH, PBMLHHOLDDJ, GFACGEDMOCL))
		{
			throw new InvalidDataException("Packed Height endpoints do not match sampled min/max metadata.");
		}
		HBDMGAFFDDD();
	}

	private static bool KDCOPNOLBGO(float OKEJNPGHLKM, out int JFDBEBMJNEE, out float MMGCMMPAOLN)
	{
		JFDBEBMJNEE = 0;
		MMGCMMPAOLN = 0f;
		double num = (double)OKEJNPGHLKM / 0.5 - 0.0;
		if (!INHPOOJPCNB(OKEJNPGHLKM) || Math.Abs(num) > 1600015.0)
		{
			return false;
		}
		double num2 = Math.Round(num);
		if (Math.Abs(num - num2) <= 1E-05)
		{
			num = num2;
		}
		JFDBEBMJNEE = (int)Math.Floor(num);
		MMGCMMPAOLN = (float)(num - (double)JFDBEBMJNEE);
		return true;
	}

	private static int FDDDOJBPILC(uint NECKPKCEBJM)
	{
		NECKPKCEBJM -= (NECKPKCEBJM >> 1) & 0x55555555;
		NECKPKCEBJM = (NECKPKCEBJM & 0x33333333) + ((NECKPKCEBJM >> 2) & 0x33333333);
		return (int)(((NECKPKCEBJM + (NECKPKCEBJM >> 4)) & 0xF0F0F0F) * 16843009 >> 24);
	}

	public static string BELCOBHJFPH(string IGCJFEMAFAG)
	{
		string text = BGLAGFPJCIB(IGCJFEMAFAG);
		return "Assets/ArtsResource/Scene/ES/" + text + "/Common/" + text + "_GroundEffectHeightfield.bytes";
	}

	public static long OMLJOLDNBOE(int MDLJCPCEJCM, int DMDHHKAKIGL)
	{
		return ((long)MDLJCPCEJCM << 32) | (uint)DMDHHKAKIGL;
	}

	public NNGKAHNNNLD()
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

	private Vector3 FKEOEKIOIKN(int JFDBEBMJNEE)
	{
		int num = JIDNGGGPJJM + JFDBEBMJNEE * 4;
		return AMAJFOKHFKN(EJAPKFKLGAL[num + 2], EJAPKFKLGAL[num + 3]);
	}

	private static float MINEBGHIHKO(float NECKPKCEBJM)
	{
		return (!(NECKPKCEBJM < 0f)) ? 1 : (-1);
	}

	public static bool INHPOOJPCNB(float NECKPKCEBJM)
	{
		if (!float.IsNaN(NECKPKCEBJM))
		{
			return !float.IsInfinity(NECKPKCEBJM);
		}
		return false;
	}

	private static int IPDKKDPPKMG(BinaryReader HGFPPIHHEPK, int ADMFKLMEHJJ)
	{
		int num = HGFPPIHHEPK.ReadInt32();
		if (num <= 0 || num > ADMFKLMEHJJ)
		{
			throw new InvalidDataException("Heightfield table capacity exceeded.");
		}
		return num;
	}

	private uint OJPFEJIEPBN(int MKEMAJFGGCH)
	{
		return (uint)(EJAPKFKLGAL[MKEMAJFGGCH] | (EJAPKFKLGAL[MKEMAJFGGCH + 1] << 8) | (EJAPKFKLGAL[MKEMAJFGGCH + 2] << 16) | (EJAPKFKLGAL[MKEMAJFGGCH + 3] << 24));
	}

	public static int LHMLLPNMHED(int IMBDBDFDNLH, int GMNLBOLANCJ)
	{
		int num = IMBDBDFDNLH / GMNLBOLANCJ;
		if (IMBDBDFDNLH % GMNLBOLANCJ >= 0)
		{
			return num;
		}
		return num - 1;
	}
}

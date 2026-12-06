using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class IBPDGJENPAO : NNADPDJJFJG
{
	public class JAEFEOEILGL
	{
		private string LCHEENAAGGA;

		private float NGIIIJKBPKB = 1f;

		public string OBMPCABEPHF
		{
			get
			{
				return LCHEENAAGGA;
			}
			set
			{
				LCHEENAAGGA = value;
			}
		}

		public float EHMDIDANIGG
		{
			get
			{
				return NGIIIJKBPKB;
			}
			set
			{
				NGIIIJKBPKB = value;
			}
		}
	}

	public class ELEBAJJHPHA : global::OCKAAAOJGID<IBPDGJENPAO>
	{
		public ELEBAJJHPHA()
			: base(4)
		{
		}
	}

	[CompilerGenerated]
	private sealed class FOBOAMGPJIN
	{
		public string tag;

		internal bool FPKDIECAPCJ(JAEFEOEILGL x)
		{
			return x.OBMPCABEPHF == tag;
		}

		public FOBOAMGPJIN()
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
	}

	[CompilerGenerated]
	private sealed class KHONGNPCDGG
	{
		public string characterLabel;

		internal bool ECIAIDOIFNI(JAEFEOEILGL x)
		{
			return x.OBMPCABEPHF == characterLabel;
		}

		public KHONGNPCDGG()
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
	}

	public const string AMANPHAGJAC = "Bgm";

	public const string DFJJEFPOAIA = "Ambience";

	public const string PEEDIPEFBHL = "Voice";

	public const string GBCPIKBJNMN = "Se";

	[SerializeField]
	[Range(0f, 1f)]
	private float masterVolume = 1f;

	[SerializeField]
	[Range(0f, 1f)]
	private float videoVolume = 1f;

	[SerializeField]
	private List<JAEFEOEILGL> taggedMasterVolumes = new List<JAEFEOEILGL>();

	public const string FGJADBIPPKL = "Others";

	private float EDFINNHKGDH = 0.5f;

	private float ADFBPFMEEFC = 0.1f;

	private float CEADKMKLCFP = 0.2f;

	private float DPJJGIHGHNA = 0.05f;

	private float ACGEPPBPAPB;

	private float GFCHBDBPLCK = 1f;

	[CompilerGenerated]
	private string OCOCJEBJLLG__BackingField;

	private PGMCLBPANJK DOIAGIOHHLM = PGMCLBPANJK.Replay;

	private PGMCLBPANJK JFOPOFDEOJB = PGMCLBPANJK.NotPlaySame;

	[SerializeField]
	private ELEBAJJHPHA onCreateSoundSystem = new ELEBAJJHPHA();

	private LKALIAGIFDE HLIPHBIPNJE;

	public float IPJIKGHPDKK
	{
		get
		{
			return masterVolume;
		}
		set
		{
			masterVolume = value;
		}
	}

	public float PLGFHHNCICL
	{
		get
		{
			return videoVolume;
		}
		set
		{
			videoVolume = value;
		}
	}

	public float GHAMIEBONEH
	{
		get
		{
			return BJFDOJOFELG.LNNPDPEIKBE("Bgm");
		}
		set
		{
			BJFDOJOFELG.DKINKHBIMJB("Bgm", value);
		}
	}

	public float OAJELCGKMLO
	{
		get
		{
			return BJFDOJOFELG.LNNPDPEIKBE("Ambience");
		}
		set
		{
			BJFDOJOFELG.DKINKHBIMJB("Ambience", value);
		}
	}

	public float IEGCKKOFBMJ
	{
		get
		{
			return BJFDOJOFELG.LNNPDPEIKBE("Voice");
		}
		set
		{
			BJFDOJOFELG.DKINKHBIMJB("Voice", value);
		}
	}

	public float AICEEICIHIC
	{
		get
		{
			return BJFDOJOFELG.LNNPDPEIKBE("Se");
		}
		set
		{
			BJFDOJOFELG.DKINKHBIMJB("Se", value);
		}
	}

	public List<JAEFEOEILGL> IAONNNANLOC => taggedMasterVolumes;

	public bool BPEGIEDJJFP
	{
		get
		{
			return BJFDOJOFELG.AFBBIMHJJCF("Voice");
		}
		set
		{
			BJFDOJOFELG.CHBOHNLGCLH("Voice", value);
		}
	}

	public float EAHELMADKNF
	{
		get
		{
			return EDFINNHKGDH;
		}
		set
		{
			EDFINNHKGDH = value;
		}
	}

	public float AIPPAENEMDO
	{
		get
		{
			return ADFBPFMEEFC;
		}
		set
		{
			ADFBPFMEEFC = value;
		}
	}

	public float LHOOMAOCKKK
	{
		get
		{
			return CEADKMKLCFP;
		}
		set
		{
			HJIGDNMNFEK(ref CEADKMKLCFP, value);
		}
	}

	public float CHGIPKLGPHE
	{
		get
		{
			return DPJJGIHGHNA;
		}
		set
		{
			HJIGDNMNFEK(ref DPJJGIHGHNA, value);
		}
	}

	public float BCBAKHADJOH
	{
		get
		{
			return ACGEPPBPAPB;
		}
		set
		{
			HJIGDNMNFEK(ref ACGEPPBPAPB, value);
		}
	}

	public float NDBKBHDBKGD
	{
		get
		{
			return GFCHBDBPLCK;
		}
		set
		{
			HJIGDNMNFEK(ref GFCHBDBPLCK, value);
		}
	}

	public string CIODJMPAJBJ
	{
		[CompilerGenerated]
		get
		{
			return OCOCJEBJLLG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OCOCJEBJLLG__BackingField = value;
		}
	}

	public PGMCLBPANJK FPGGAMANJPI
	{
		get
		{
			return DOIAGIOHHLM;
		}
		set
		{
			DOIAGIOHHLM = value;
		}
	}

	public PGMCLBPANJK CEEBPFKPALJ
	{
		get
		{
			return JFOPOFDEOJB;
		}
		set
		{
			JFOPOFDEOJB = value;
		}
	}

	public ELEBAJJHPHA NDAHIGHLEHF
	{
		get
		{
			return onCreateSoundSystem;
		}
		set
		{
			onCreateSoundSystem = value;
		}
	}

	public LKALIAGIFDE BJFDOJOFELG
	{
		get
		{
			if (HLIPHBIPNJE == null)
			{
				NDAHIGHLEHF.KPOBJBNKLJP(this);
				if (HLIPHBIPNJE == null)
				{
					HLIPHBIPNJE = new KGFKFIJOIJO();
				}
				List<string> gAIJLAECPEJ = new List<string>(new string[2] { "Bgm", "Ambience" });
				HLIPHBIPNJE.LPGHBBNLIFA(this, gAIJLAECPEJ);
			}
			return HLIPHBIPNJE;
		}
		set
		{
			HLIPHBIPNJE = value;
		}
	}

	public LDGCKGJGEMN GJPOOLIACPO => BJFDOJOFELG as LDGCKGJGEMN;

	public bool CEGLHPJPGDC => BJFDOJOFELG.CEGLHPJPGDC;

	public string BLFEEBACAFL
	{
		get
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	public void KENEHFECNLE(string[] FDHAKJMAHMA)
	{
		KENEHFECNLE(FDHAKJMAHMA, LHOOMAOCKKK, BCBAKHADJOH);
	}

	public void DMLEOFBFDDO(float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		BJFDOJOFELG.DMLEOFBFDDO(CCKHCDELPPB, LDFDKFBCNIF);
	}

	internal bool MELOPCDJOJL(string DCILFHENEEI)
	{
		return true;
	}

	public float FMJJOHHFOOK(string MHCLLDKNEPE)
	{
		return BJFDOJOFELG.FMJJOHHFOOK(MHCLLDKNEPE);
	}

	internal bool HFPDBGLJOMM(string MHCLLDKNEPE, string NKBLLIDEIHL)
	{
		return BJFDOJOFELG.HFPDBGLJOMM(MHCLLDKNEPE, NKBLLIDEIHL);
	}

	public void BDMJNEDNEBM(string DCILFHENEEI)
	{
		BDMJNEDNEBM(DCILFHENEEI, ABIFNFEAIOP: false);
	}

	public void ENBDEHJKFGM()
	{
		ENBDEHJKFGM(CHGIPKLGPHE, BCBAKHADJOH);
	}

	public void HHBIKEHCDKD()
	{
		HHBIKEHCDKD(LHOOMAOCKKK, BCBAKHADJOH);
	}

	public void BDMJNEDNEBM(string DCILFHENEEI, AudioClip LPGLJLFKGKP, bool ABIFNFEAIOP, float GHPNFLGBKDD, float MKNABCFNJPM)
	{
		BDMJNEDNEBM(DCILFHENEEI, new ADODONOFJMM(DCILFHENEEI, FPGGAMANJPI, NDBKBHDBKGD, ABIFNFEAIOP), GHPNFLGBKDD, MKNABCFNJPM, null);
	}

	public bool FEKHFHKPLBO(string NKBLLIDEIHL)
	{
		if (BJFDOJOFELG == null)
		{
			return false;
		}
		return BJFDOJOFELG.GCKEKIHDCJN("Ambience", NKBLLIDEIHL);
	}

	protected override void PLLKFFFOLML(bool BKKFILIGFIP)
	{
	}

	public void IHGOGNLIAJL(float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		BJFDOJOFELG.JPBLGBOBBFJ("Ambience", CCKHCDELPPB, LDFDKFBCNIF);
	}

	public bool ADJHLIINAOE()
	{
		if (GJPOOLIACPO == null)
		{
			return false;
		}
		return GJPOOLIACPO.GCKEKIHDCJN("Bgm");
	}

	public void BDMJNEDNEBM(string DCILFHENEEI, float GHPNFLGBKDD, float MKNABCFNJPM)
	{
		BDMJNEDNEBM(DCILFHENEEI, NDBKBHDBKGD, ABIFNFEAIOP: false, GHPNFLGBKDD, MKNABCFNJPM, null);
	}

	public void NIFKNICFMKK(string DCILFHENEEI, float LDFDKFBCNIF)
	{
		NIFKNICFMKK(DCILFHENEEI, CHGIPKLGPHE);
	}

	public void FLJKKDKPDPB(string MHCLLDKNEPE, float NGIIIJKBPKB, float CCKHCDELPPB = 0f, float LDFDKFBCNIF = 0f)
	{
		BJFDOJOFELG.FLJKKDKPDPB(MHCLLDKNEPE, NGIIIJKBPKB, CCKHCDELPPB, LDFDKFBCNIF);
	}

	public bool CDOCKMELIGI()
	{
		if (GJPOOLIACPO == null)
		{
			return false;
		}
		return GJPOOLIACPO.GCKEKIHDCJN("Se");
	}

	public void NIFKNICFMKK(string DCILFHENEEI, float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		BJFDOJOFELG.OFCHJEBIIKP("Voice", DCILFHENEEI, CCKHCDELPPB, LDFDKFBCNIF);
	}

	public void OIJCHNIKNPC(float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		BJFDOJOFELG.JPBLGBOBBFJ("Bgm", CCKHCDELPPB, LDFDKFBCNIF);
	}

	public void ENBDEHJKFGM(float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		BJFDOJOFELG.KIANKENPLNH("Voice", CCKHCDELPPB, LDFDKFBCNIF);
	}

	private new void OONPKLNIDAK()
	{
	}

	public void NIFKNICFMKK(float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		BJFDOJOFELG.JPBLGBOBBFJ("Voice", CCKHCDELPPB, LDFDKFBCNIF);
	}

	public void BDMJNEDNEBM(string DCILFHENEEI, float NGIIIJKBPKB, bool ABIFNFEAIOP, float GHPNFLGBKDD, float MKNABCFNJPM, Action NBMEINEPCOJ)
	{
		BDMJNEDNEBM(DCILFHENEEI, new ADODONOFJMM(DCILFHENEEI, FPGGAMANJPI, NGIIIJKBPKB, ABIFNFEAIOP), GHPNFLGBKDD, MKNABCFNJPM, NBMEINEPCOJ);
	}

	internal void DMMOAJKCDHA(string MHCLLDKNEPE, string NKBLLIDEIHL)
	{
		BJFDOJOFELG.DMMOAJKCDHA(MHCLLDKNEPE, NKBLLIDEIHL);
	}

	public void DMLEOFBFDDO()
	{
		DMLEOFBFDDO(LHOOMAOCKKK, BCBAKHADJOH);
	}

	public void IFFMKFNOMLO(string[] FDHAKJMAHMA)
	{
		foreach (string mHCLLDKNEPE in FDHAKJMAHMA)
		{
			BJFDOJOFELG.EEPKLDJGCIO(mHCLLDKNEPE);
		}
	}

	internal float AECFCIFKLAG()
	{
		return IHPEGGJMDAO(CIODJMPAJBJ);
	}

	public void BDMJNEDNEBM(string DCILFHENEEI, AudioClip LPGLJLFKGKP, bool ABIFNFEAIOP)
	{
		BDMJNEDNEBM(DCILFHENEEI, LPGLJLFKGKP, ABIFNFEAIOP, 0f, CHGIPKLGPHE);
	}

	public void OIJCHNIKNPC()
	{
		OIJCHNIKNPC(LHOOMAOCKKK, BCBAKHADJOH);
	}

	public void KCDNMDINHBM(string[] FDHAKJMAHMA)
	{
		foreach (string mHCLLDKNEPE in FDHAKJMAHMA)
		{
			BJFDOJOFELG.CDCMPFFIDFL(mHCLLDKNEPE);
		}
	}

	public void BDMJNEDNEBM(string DCILFHENEEI, ADODONOFJMM DMLAAAJAFLL, float GHPNFLGBKDD, float MKNABCFNJPM, Action NBMEINEPCOJ)
	{
		KHONGNPCDGG CS_0024_003C_003E8__locals5 = new KHONGNPCDGG();
		CS_0024_003C_003E8__locals5.characterLabel = DCILFHENEEI;
		CIODJMPAJBJ = CS_0024_003C_003E8__locals5.characterLabel;
		DMLAAAJAFLL.OBMPCABEPHF = (IAONNNANLOC.Exists((JAEFEOEILGL x) => x.OBMPCABEPHF == CS_0024_003C_003E8__locals5.characterLabel) ? CS_0024_003C_003E8__locals5.characterLabel : "Others");
		BJFDOJOFELG.PADJHECFOCO("Voice", CS_0024_003C_003E8__locals5.characterLabel, DMLAAAJAFLL, GHPNFLGBKDD, MKNABCFNJPM, NBMEINEPCOJ);
	}

	private bool HJIGDNMNFEK(ref float NGIIIJKBPKB, float IMBDBDFDNLH)
	{
		if (Mathf.Approximately(NGIIIJKBPKB, IMBDBDFDNLH))
		{
			return false;
		}
		NGIIIJKBPKB = IMBDBDFDNLH;
		return true;
	}

	public void NIFKNICFMKK()
	{
		NIFKNICFMKK(CHGIPKLGPHE, BCBAKHADJOH);
	}

	internal bool MELOPCDJOJL()
	{
		return MELOPCDJOJL(CIODJMPAJBJ);
	}

	internal bool AKNCNKBEOHM(string DCILFHENEEI)
	{
		if (DCILFHENEEI == null)
		{
			return false;
		}
		return BJFDOJOFELG.GCKEKIHDCJN("Voice", DCILFHENEEI);
	}

	public void HHBIKEHCDKD(float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		BJFDOJOFELG.HHBIKEHCDKD(CCKHCDELPPB, LDFDKFBCNIF);
	}

	public bool AKNCNKBEOHM()
	{
		return AKNCNKBEOHM(CIODJMPAJBJ);
	}

	public void KENEHFECNLE(string[] FDHAKJMAHMA, float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		foreach (string mHCLLDKNEPE in FDHAKJMAHMA)
		{
			BJFDOJOFELG.JPBLGBOBBFJ(mHCLLDKNEPE, CCKHCDELPPB, LDFDKFBCNIF);
		}
	}

	public void BDMJNEDNEBM(string DCILFHENEEI, bool ABIFNFEAIOP)
	{
		BDMJNEDNEBM(DCILFHENEEI, NDBKBHDBKGD, ABIFNFEAIOP, 0f, CHGIPKLGPHE, null);
	}

	public void HGIFIPEGKDL(string LCHEENAAGGA, float OOHHEKBBNGN)
	{
		FOBOAMGPJIN CS_0024_003C_003E8__locals3 = new FOBOAMGPJIN();
		CS_0024_003C_003E8__locals3.tag = LCHEENAAGGA;
		JAEFEOEILGL jAEFEOEILGL = IAONNNANLOC.Find((JAEFEOEILGL x) => x.OBMPCABEPHF == CS_0024_003C_003E8__locals3.tag);
		if (jAEFEOEILGL == null)
		{
			IAONNNANLOC.Add(new JAEFEOEILGL
			{
				OBMPCABEPHF = CS_0024_003C_003E8__locals3.tag,
				EHMDIDANIGG = OOHHEKBBNGN
			});
		}
		else
		{
			jAEFEOEILGL.EHMDIDANIGG = OOHHEKBBNGN;
		}
	}

	internal float IHPEGGJMDAO(string DCILFHENEEI)
	{
		return BJFDOJOFELG.DELKICJBCGD("Voice", DCILFHENEEI);
	}

	public void DCPCDDGKBOP(float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		BJFDOJOFELG.JPBLGBOBBFJ("Se", CCKHCDELPPB, LDFDKFBCNIF);
	}

	public bool CDOCKMELIGI(string NKBLLIDEIHL)
	{
		return BJFDOJOFELG.GCKEKIHDCJN("Se", NKBLLIDEIHL);
	}

	public void BEFNMNLMCHN(string NKBLLIDEIHL, float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		BJFDOJOFELG.OFCHJEBIIKP("Se", NKBLLIDEIHL, CCKHCDELPPB, LDFDKFBCNIF);
	}

	public void BDMJNEDNEBM(string DCILFHENEEI, float NGIIIJKBPKB, bool ABIFNFEAIOP)
	{
		BDMJNEDNEBM(DCILFHENEEI, NGIIIJKBPKB, ABIFNFEAIOP, 0f, CHGIPKLGPHE, null);
	}
}

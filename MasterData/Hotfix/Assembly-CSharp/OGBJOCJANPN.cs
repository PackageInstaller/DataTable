using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OGBJOCJANPN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	internal sealed class ELNCHKNMMED
	{
		public readonly string GOLAOIABNFD;

		public readonly List<HMNNDEOKFCD> DIKIAIPKKEG;

		public ELNCHKNMMED(List<HMNNDEOKFCD> EJPEBFLLLEB)
		{
			DIKIAIPKKEG = EJPEBFLLLEB ?? new List<HMNNDEOKFCD>();
		}
	}

	[CompilerGenerated]
	private sealed class GHKBMBLKPGH
	{
		public int index;

		public OGBJOCJANPN _003C_003E4__this;

		internal void JOPPMAAJAAG()
		{
			_003C_003E4__this.HNFDMIENHJF(index);
		}

		public GHKBMBLKPGH()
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

	private const int LCFIMAFIBCC = 3;

	private const float FAAHCANOPCM = 1f;

	private ELNCHKNMMED LOCOPFKAMLB;

	private int FJJIFKAHPJI;

	private float PHJAOCGAFEB;

	private readonly List<HMNNDEOKFCD> KCAOAKECFGI = new List<HMNNDEOKFCD>();

	private readonly List<HMNNDEOKFCD> FFEINNOMFED = new List<HMNNDEOKFCD>();

	private readonly List<EACEOONKENO> HJNKBGHMGHC = new List<EACEOONKENO>();

	private readonly List<HMNNDEOKFCD> JFHEBLBEAMC = new List<HMNNDEOKFCD>();

	private APKDFHKGHHC PLJOOIHIJJM;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform DDKJEHBNIIB;

	private Animator KNLOEPNJDIK;

	private RectTransform DHHDLIMMEOJ;

	private Text MDPHBEDHNFI;

	private Text FJEAONFIMDO;

	private RectTransform PEJKICLDGMI;

	private RectTransform NKIDIPJKIOE;

	private ScrollListChild AEBJHLDGDGB;

	private ScrollListChild IILBHPMNMGE;

	private ScrollListChild DPPNIKDCHPB;

	private ScrollRect EMEFIJFHKEM;

	private AutoScrollFade EAONBNLKJOD;

	private AutoScrollFade KONHJCLFOPI;

	private Button GDAFPBPJKPG;

	private Button DFKHKPJCBEP;

	private void PKBKGFGNFBL(ELNCHKNMMED BLBAOLKJKLI)
	{
		LOCOPFKAMLB = BLBAOLKJKLI ?? new ELNCHKNMMED(new List<HMNNDEOKFCD>());
		FJJIFKAHPJI = 0;
		PHJAOCGAFEB = 0f;
		NEAAMKHHLGI();
		CPJBEGADIPP(DMPECDGMLNL: true);
	}

	private Transform DAGMNNBILJO()
	{
		return DPPNIKDCHPB?.DADLGCOOECC();
	}

	internal void BFGDLCJNHGK(ELNCHKNMMED BLBAOLKJKLI)
	{
		PKBKGFGNFBL(BLBAOLKJKLI);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (LOCOPFKAMLB != null)
		{
			PHJAOCGAFEB += Time.unscaledDeltaTime;
			if (!(PHJAOCGAFEB < 1f))
			{
				PHJAOCGAFEB = 0f;
				DBBPPHOCLEC(DMPECDGMLNL: false);
			}
		}
	}

	private void ENFELJCACKG()
	{
		PMNDGJJMIOH pMNDGJJMIOH = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK;
		pMNDGJJMIOH?.JFCDJJLOEBD.BKLNOBHICGJ(MMOONCONMHG);
		BDMOFCOLOIL(pMNDGJJMIOH?.AGKLHECLKBL?.NPNJFEFMCEN);
	}

	private void FGPJIJEKCDC()
	{
		(DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK)?.JFCDJJLOEBD.MODICEEOPPK(MMOONCONMHG);
		BDMOFCOLOIL(null);
	}

	private int MAOFHDLANDM()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	private static void EKFGCOMCEML(List<HMNNDEOKFCD> IMJEPJKHLDA, List<HMNNDEOKFCD> DCPJCKFKKAP)
	{
		DCPJCKFKKAP.Clear();
		if (IMJEPJKHLDA == null)
		{
			return;
		}
		for (int i = 0; i < IMJEPJKHLDA.Count; i++)
		{
			HMNNDEOKFCD hMNNDEOKFCD = IMJEPJKHLDA.get_Item(i);
			if (IFJFKGAGLNC.HHFCLFHKGIM(hMNNDEOKFCD))
			{
				DCPJCKFKKAP.Add(hMNNDEOKFCD);
			}
		}
		DCPJCKFKKAP.Sort(FDEEMDLGJLL);
	}

	private bool KHBCKDFNOHE()
	{
		if (KCAOAKECFGI.Count != JFHEBLBEAMC.Count || HJNKBGHMGHC.Count != KCAOAKECFGI.Count)
		{
			return false;
		}
		for (int i = 0; i < KCAOAKECFGI.Count; i++)
		{
			if (KCAOAKECFGI.get_Item(i) != JFHEBLBEAMC.get_Item(i))
			{
				return false;
			}
		}
		return true;
	}

	private unsafe static int MNCGHPDMMNH(HMNNDEOKFCD OCHPJOOGPJG)
	{
		//IL_0028: Invalid comparison between Unknown and F8
		//IL_0008: Invalid comparison between Unknown and F4
		//IL_0011: Expected F4, but got I4
		//IL_000c->IL003d: Incompatible stack heights: 0 vs 1
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (!((float)/*Error near IL_000a: Stack underflow*/ <= (float)/*Error near IL_0008: Stack underflow*/))
			{
				if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
				{
					if (5 == 0)
					{
						*(float*)(nint)/*Error near IL_0011: Stack underflow*/ = 8f;
						((long[])/*Error near IL_0012: Stack underflow*/)[/*Error near IL_0012: Stack underflow*/] = (long)/*Error near IL_0012: Stack underflow*/;
						/*Error near IL_0012: Invalid branch target*/;
					}
					if (/*Error near IL_0046: Stack underflow*/ <= /*Error near IL_0046: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0048: Stack underflow*/ > /*Error near IL_0048: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_004b: Stack underflow*/ >= /*Error near IL_004b: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 33;
					return 4;
				}
			}
			else
			{
				_ = 2;
			}
			/*Error near IL_003d: Invalid field token*/;
		}
		if ((double)/*Error near IL_002d: Stack underflow*/ <= 4.81584401278086E-38)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0032: Stack underflow*/ <= /*Error near IL_0032: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0034: Stack underflow*/ <= /*Error near IL_0034: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0034: Invalid branch target*/;
	}

	private Transform EKNAFAHKAEO()
	{
		return AEBJHLDGDGB?.DADLGCOOECC();
	}

	internal void HBNJLAPFDEG()
	{
		NEAAMKHHLGI();
		CPJBEGADIPP(DMPECDGMLNL: false);
	}

	private void HNFDMIENHJF(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < MAOFHDLANDM() && JFDBEBMJNEE != FJJIFKAHPJI)
		{
			FJJIFKAHPJI = JFDBEBMJNEE;
			AGJAEHJDOFL();
		}
	}

	private void DBBPPHOCLEC(bool DMPECDGMLNL)
	{
		EKFGCOMCEML(LOCOPFKAMLB.DIKIAIPKKEG, KCAOAKECFGI);
		FFEINNOMFED.Clear();
		if (!DMPECDGMLNL && KHBCKDFNOHE())
		{
			for (int i = 0; i < HJNKBGHMGHC.Count; i++)
			{
				HJNKBGHMGHC.get_Item(i).MJKNGBADIBK(KCAOAKECFGI.get_Item(i));
			}
			return;
		}
		IILBHPMNMGE?.PNIJEOPHBEE();
		DPPNIKDCHPB?.PNIJEOPHBEE();
		HJNKBGHMGHC.Clear();
		bool flag = KCAOAKECFGI.Count > 0;
		bool flag2 = FFEINNOMFED.Count > 0;
		LGHIAJGLFPP(PEJKICLDGMI, IILBHPMNMGE, flag);
		LGHIAJGLFPP(NKIDIPJKIOE, DPPNIKDCHPB, flag2);
		FJEAONFIMDO.KJKHOEOBEPE(!flag && !flag2);
		for (int j = 0; j < KCAOAKECFGI.Count; j++)
		{
			Transform transform = PIALFOHMCNE();
			if (transform == null)
			{
				break;
			}
			EACEOONKENO eACEOONKENO = new EACEOONKENO(transform);
			eACEOONKENO.PKBKGFGNFBL(KCAOAKECFGI.get_Item(j));
			HJNKBGHMGHC.Add(eACEOONKENO);
		}
		for (int k = 0; k < FFEINNOMFED.Count; k++)
		{
			Transform transform2 = DAGMNNBILJO();
			if (transform2 == null)
			{
				break;
			}
			new EACEOONKENO(transform2).PKBKGFGNFBL(FFEINNOMFED.get_Item(k));
		}
		JFHEBLBEAMC.Clear();
		JFHEBLBEAMC.AddRange(KCAOAKECFGI);
		if (DMPECDGMLNL && EMEFIJFHKEM != null)
		{
			EMEFIJFHKEM.verticalNormalizedPosition = 1f;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PEFEECLIDJG();
		ENFELJCACKG();
		PKBKGFGNFBL(MMCIMBBDCPD.CEGOMBCLFEM as ELNCHKNMMED);
	}

	private static void LGHIAJGLFPP(RectTransform NLNIODAMACF, ScrollListChild JPFCMHEDDEJ, bool ECACABAAFDJ)
	{
		if (NLNIODAMACF != null)
		{
			NLNIODAMACF.KJKHOEOBEPE(ECACABAAFDJ);
		}
		else if (JPFCMHEDDEJ != null)
		{
			JPFCMHEDDEJ.transform.KJKHOEOBEPE(ECACABAAFDJ);
		}
	}

	private void CPJBEGADIPP(bool DMPECDGMLNL)
	{
		if (LOCOPFKAMLB != null)
		{
			AGJAEHJDOFL();
			DBBPPHOCLEC(DMPECDGMLNL);
		}
	}

	private void BDMOFCOLOIL(APKDFHKGHHC AOOCEFJGDFA)
	{
		if (PLJOOIHIJJM != AOOCEFJGDFA)
		{
			if (PLJOOIHIJJM != null)
			{
				PLJOOIHIJJM.ENDBPGGKNJL.MODICEEOPPK(GOALOOMDCJA);
				PLJOOIHIJJM.OENGHHJDOAL.MODICEEOPPK(GOALOOMDCJA);
				PLJOOIHIJJM.FKFCIJFOAFO.MODICEEOPPK(GOALOOMDCJA);
			}
			PLJOOIHIJJM = AOOCEFJGDFA;
			if (PLJOOIHIJJM != null)
			{
				PLJOOIHIJJM.ENDBPGGKNJL.BKLNOBHICGJ(GOALOOMDCJA);
				PLJOOIHIJJM.OENGHHJDOAL.BKLNOBHICGJ(GOALOOMDCJA);
				PLJOOIHIJJM.FKFCIJFOAFO.BKLNOBHICGJ(GOALOOMDCJA);
			}
		}
	}

	private void GOALOOMDCJA(HMNNDEOKFCD OCHPJOOGPJG)
	{
		if (LOCOPFKAMLB != null)
		{
			NEAAMKHHLGI();
			DBBPPHOCLEC(DMPECDGMLNL: false);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		DHHDLIMMEOJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dialog");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		FJEAONFIMDO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_None");
		PEJKICLDGMI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChr");
		NKIDIPJKIOE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTeam");
		AEBJHLDGDGB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TabRoot");
		IILBHPMNMGE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ChrBuffContent");
		DPPNIKDCHPB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TeamBuffContent");
		EMEFIJFHKEM = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_List");
		EAONBNLKJOD = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mAni_ChrScrollFade");
		KONHJCLFOPI = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mAni_TeamScrollFade");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
	}

	private void AGJAEHJDOFL()
	{
		AEBJHLDGDGB.KJKHOEOBEPE(JLDANEKNAAH: false);
		AEBJHLDGDGB?.PNIJEOPHBEE();
		for (int i = 0; i < MAOFHDLANDM(); i++)
		{
			GHKBMBLKPGH CS_0024_003C_003E8__locals5 = new GHKBMBLKPGH();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			CS_0024_003C_003E8__locals5.index = i;
			Transform transform = EKNAFAHKAEO();
			if (!(transform == null))
			{
				PMOLKAOHHAF pMOLKAOHHAF = new PMOLKAOHHAF(transform);
				pMOLKAOHHAF.OCJHPGDFPFE(CS_0024_003C_003E8__locals5.index == FJJIFKAHPJI);
				pMOLKAOHHAF.JMBIMIDECAE(() =>
				{
					CS_0024_003C_003E8__locals5._003C_003E4__this.HNFDMIENHJF(CS_0024_003C_003E8__locals5.index);
				});
			}
		}
	}

	protected override void FALCDMCOLAO()
	{
		AJADEGGCNOK();
		FGPJIJEKCDC();
		JMHMNOIALJB();
		LOCOPFKAMLB = null;
		base.FALCDMCOLAO();
	}

	private static int FDEEMDLGJLL(HMNNDEOKFCD MDANKFBCFDK, HMNNDEOKFCD KOKKONFAHHP)
	{
		int num = MNCGHPDMMNH(MDANKFBCFDK).CompareTo(MNCGHPDMMNH(KOKKONFAHHP));
		if (num != 0)
		{
			return num;
		}
		return MDANKFBCFDK.MCECGOJNAPA.CompareTo(KOKKONFAHHP.MCECGOJNAPA);
	}

	private void AJADEGGCNOK()
	{
		if (GDAFPBPJKPG != null)
		{
			GDAFPBPJKPG.onClick.RemoveListener(OBBAHOMKLNP);
		}
		if (DFKHKPJCBEP != null)
		{
			DFKHKPJCBEP.onClick.RemoveListener(OBBAHOMKLNP);
		}
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
	}

	private void NEAAMKHHLGI()
	{
		if (LOCOPFKAMLB != null)
		{
			IFJFKGAGLNC.KHHAIAPMDAF(LOCOPFKAMLB.DIKIAIPKKEG, PLJOOIHIJJM);
		}
	}

	public OGBJOCJANPN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void PEFEECLIDJG()
	{
		if (GDAFPBPJKPG != null)
		{
			GDAFPBPJKPG.onClick.AddListener(OBBAHOMKLNP);
		}
		if (DFKHKPJCBEP != null)
		{
			DFKHKPJCBEP.onClick.AddListener(OBBAHOMKLNP);
		}
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, OBBAHOMKLNP);
	}

	private void JMHMNOIALJB()
	{
		AEBJHLDGDGB?.PNIJEOPHBEE();
		IILBHPMNMGE?.PNIJEOPHBEE();
		DPPNIKDCHPB?.PNIJEOPHBEE();
		KCAOAKECFGI.Clear();
		FFEINNOMFED.Clear();
		HJNKBGHMGHC.Clear();
		JFHEBLBEAMC.Clear();
	}

	private Transform PIALFOHMCNE()
	{
		return IILBHPMNMGE?.DADLGCOOECC();
	}

	private void MMOONCONMHG(NOIBENINIII LHNLBNABPBD)
	{
		BDMOFCOLOIL(LHNLBNABPBD?.NPNJFEFMCEN);
		GOALOOMDCJA(null);
	}
}

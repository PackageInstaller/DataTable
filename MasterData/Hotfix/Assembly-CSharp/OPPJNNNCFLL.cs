using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OPPJNNNCFLL : LCJIEFKDFPH
{
	public Transform KMJIHGABOMM;

	private HNOIJIAPLAD JPAPDACHEFJ;

	private PCOILLAMMGA KKKDEAEIBIK;

	private FJCGPAFIHFP IDOGHHILKMH;

	private IILCJCLDEJN NLAKDMGIHLJ;

	private uint COLBJAMECCN;

	private AJKNCHEJGEA HAGHOLAOMMF;

	[CompilerGenerated]
	private int OEGDEEDDGKL__BackingField;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform DKCCNFIDEFK;

	private Text GAFCHFDFMPP;

	private Text BLDLFJGOHMH;

	private Animator BDHIFGCLDFF;

	private Animator HAJHGJGJCOF;

	private LocalizedText HGBENADCCAO;

	private LocalizedText POKDDANGCIP;

	private RectTransform NGLEBGOEGEP;

	private RectTransform DPBAFHFLKCB;

	public int ANCNGGINLPC
	{
		[CompilerGenerated]
		get
		{
			return OEGDEEDDGKL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OEGDEEDDGKL__BackingField = value;
		}
	}

	public override void MHEEICBDOEE()
	{
		if (HAGHOLAOMMF != null)
		{
			HAGHOLAOMMF.OFCHJEBIIKP();
		}
		if (KMJIHGABOMM != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(KMJIHGABOMM.gameObject);
		}
	}

	public OPPJNNNCFLL(Transform NMMILDIJDLE)
	{
		KMJIHGABOMM = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/Settlement/SettlementUniteMultiTeamInfoItem.prefab").transform;
		KMJIHGABOMM.SetParent(NMMILDIJDLE, worldPositionStays: false);
		CABFAEFNFJI(KMJIHGABOMM);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void NLAJPEPBMEL()
	{
		if (ANCNGGINLPC == 0)
		{
			DPBAFHFLKCB.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		DPBAFHFLKCB.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		int num = OMIKHEMCJAN();
		bool active = num > COLBJAMECCN;
		DKCCNFIDEFK.gameObject.SetActive(active);
		GAFCHFDFMPP.text = num.ToString();
		BLDLFJGOHMH.text = Mathf.Max((int)COLBJAMECCN, num).ToString();
	}

	private int OMIKHEMCJAN()
	{
		if (KKKDEAEIBIK == null || KKKDEAEIBIK.HANLLKICLBO == null || KKKDEAEIBIK.HANLLKICLBO.Unite == null || KKKDEAEIBIK.HANLLKICLBO.Unite.AGLJALFIIIG == null)
		{
			return 0;
		}
		int num = 0;
		RepeatedField<MFMNNPAKPGG> repeatedField = KKKDEAEIBIK.HANLLKICLBO.Unite.AGLJALFIIIG;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			MFMNNPAKPGG mFMNNPAKPGG = repeatedField[i];
			if (mFMNNPAKPGG == null)
			{
				continue;
			}
			for (int j = 0; j < mFMNNPAKPGG.FLAMOBEPOGN.Count; j++)
			{
				JCCMMKKEOCC dataById = LKPKEOCIFAI.DFOKJLDEGBM.GetDataById(mFMNNPAKPGG.FLAMOBEPOGN[j]);
				if (dataById != null)
				{
					num += (int)dataById.CBLHHMLLKCE;
				}
			}
		}
		return num;
	}

	private RepeatedField<EGHEMKJJCAM> BGDKBHCFACH()
	{
		if (KKKDEAEIBIK == null || KKKDEAEIBIK.HANLLKICLBO == null || KKKDEAEIBIK.HANLLKICLBO.Unite == null)
		{
			return null;
		}
		return KKKDEAEIBIK.HANLLKICLBO.Unite.BJJGALGICKD;
	}

	private IILCJCLDEJN IEALFKLHOEJ(FJCGPAFIHFP AMMIMNMLBLG, HNOIJIAPLAD PLIAKPIMEOB)
	{
		if (AMMIMNMLBLG == null)
		{
			return null;
		}
		foreach (uint item in AMMIMNMLBLG.LFDIBLKCBNJ)
		{
			IILCJCLDEJN dataById = LKPKEOCIFAI.DJHHOPIHPFD.GetDataById(item);
			if (dataById != null && (dataById.MKFKIGOPDGB == PLIAKPIMEOB.BJHIGAPDGBP || dataById.KKOJIKIGGNO == PLIAKPIMEOB.BJHIGAPDGBP))
			{
				return dataById;
			}
		}
		return null;
	}

	public override void PKBKGFGNFBL(HNOIJIAPLAD PLIAKPIMEOB, PCOILLAMMGA OONDKLOOFHB)
	{
		JPAPDACHEFJ = PLIAKPIMEOB;
		KKKDEAEIBIK = OONDKLOOFHB;
		COLBJAMECCN = (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB as BOMIGPKFMMI)?.AFLAEPOKDGH ?? 0;
		IDOGHHILKMH = DICKHKCHJFH();
		NLAKDMGIHLJ = IEALFKLHOEJ(IDOGHHILKMH, PLIAKPIMEOB);
		ANCNGGINLPC = DDAJNCNNPMK(NLAKDMGIHLJ, PLIAKPIMEOB);
		NLAJPEPBMEL();
		HAGHOLAOMMF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			MKPFOKIFNKP();
		});
	}

	private int DDAJNCNNPMK(IILCJCLDEJN GIFBOJLAMLE, HNOIJIAPLAD PLIAKPIMEOB)
	{
		if (GIFBOJLAMLE != null && GIFBOJLAMLE.KKOJIKIGGNO != 0 && PLIAKPIMEOB.BJHIGAPDGBP == GIFBOJLAMLE.KKOJIKIGGNO)
		{
			return 1;
		}
		return 0;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DKCCNFIDEFK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("m_TranNewRecord");
		GAFCHFDFMPP = EBPOFLJGDIC.GMBACJEEACH<Text>("m_TxtNewRecordScore");
		BLDLFJGOHMH = EBPOFLJGDIC.GMBACJEEACH<Text>("m_TxtTatalScore");
		BDHIFGCLDFF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_GrpTeam1");
		HAJHGJGJCOF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_GrpTeam2");
		HGBENADCCAO = EBPOFLJGDIC.GMBACJEEACH<LocalizedText>("mLocalizedText_Text");
		POKDDANGCIP = EBPOFLJGDIC.GMBACJEEACH<LocalizedText>("mLocalizedText_Text_Point");
		NGLEBGOEGEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTeamNum1");
		DPBAFHFLKCB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Target1");
	}

	private void MKPFOKIFNKP()
	{
		if (ANCNGGINLPC == 0)
		{
			if (BDHIFGCLDFF != null)
			{
				BDHIFGCLDFF.SetInteger("Mode", 1);
			}
			if (HAJHGJGJCOF != null)
			{
				HAJHGJGJCOF.SetInteger("Mode", 0);
			}
		}
		else
		{
			if (BDHIFGCLDFF != null)
			{
				BDHIFGCLDFF.SetInteger("Mode", 2);
			}
			if (HAJHGJGJCOF != null)
			{
				HAJHGJGJCOF.SetInteger("Mode", 1);
			}
		}
	}

	private FJCGPAFIHFP DICKHKCHJFH()
	{
		IMHOCDOPHBO lOADBBADNNB = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB;
		if (lOADBBADNNB.DMLAAAJAFLL.JOKJKBCBJAG("ExpandMissionID") == null)
		{
			return null;
		}
		uint num = (uint)lOADBBADNNB.DMLAAAJAFLL.JOKJKBCBJAG("ExpandMissionID");
		if (Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN.TryGetValue(num, out var value) && value != null)
		{
			return LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(value.PHFCPKNENHD);
		}
		return LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(num);
	}

	[CompilerGenerated]
	private void BPHKIAHFDOA(object BPHHALPPCME)
	{
		MKPFOKIFNKP();
	}
}

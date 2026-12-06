using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IHDLCDDOLIH : LCJIEFKDFPH
{
	[CompilerGenerated]
	private sealed class POCBFLMOLNI
	{
		public IHDLCDDOLIH _003C_003E4__this;

		public uint curPoint;

		public uint historyRecordScore;

		public uint historyRank;

		public IBMJMCGFLHG curMultiWaveGradeShowData;

		public IBMJMCGFLHG historyMultiWaveGradeShowData;

		internal void PAFDINKFOHP(float value)
		{
			_003C_003E4__this.MJMIPKLNPOA.text = Mathf.CeilToInt(value).ToString();
		}

		internal void NNPGPJGHMOD()
		{
			_003C_003E4__this.BPGKNCHLJLN(curPoint, historyRecordScore, historyRank, curMultiWaveGradeShowData, historyMultiWaveGradeShowData);
		}

		internal void MANIOJMCLAP()
		{
			DOTween.To((float value) =>
			{
				_003C_003E4__this.MJMIPKLNPOA.text = Mathf.CeilToInt(value).ToString();
			}, 0f, curPoint, 1f).OnComplete(() =>
			{
				_003C_003E4__this.BPGKNCHLJLN(curPoint, historyRecordScore, historyRank, curMultiWaveGradeShowData, historyMultiWaveGradeShowData);
			});
		}

		internal void AHJGIHDPLNG(object o)
		{
			MANIOJMCLAP();
		}

		public POCBFLMOLNI()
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

	public Transform DINGIBIDNNF;

	public Transform KMJIHGABOMM;

	private uint PDABEPJMMEJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild JDDFHDLEILD;

	private RectTransform NFKIDPLLFGA;

	private RectTransform GFKAKJMGIHB;

	private RectTransform NPALDGJJAIH;

	private Text MJMIPKLNPOA;

	private Text MGPNNPOCFOE;

	private Image DJCFAFCKOAF;

	private Text CBGLBBDEMPA;

	private Animator KBEOCCMKMHF;

	private RectTransform BFOOKOHMLPL;

	public new Transform HHACCHJFOGN => JDDFHDLEILD.transform;

	public new Transform IHOIBCLNMCD => NFKIDPLLFGA.transform;

	public new Transform MNCKFADLBHH => GFKAKJMGIHB.transform;

	public new Transform OEABMBOGEFB => BFOOKOHMLPL.transform;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public IHDLCDDOLIH(Transform NMMILDIJDLE, int FHHHHHIMABG = 0)
	{
		KMJIHGABOMM = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/Settlement/SettlementMultiDefenseInfoItem.prefab").transform;
		KMJIHGABOMM.SetParent(NMMILDIJDLE, worldPositionStays: false);
		DINGIBIDNNF = NMMILDIJDLE;
		CABFAEFNFJI(KMJIHGABOMM);
	}

	public override void MHEEICBDOEE()
	{
		if (KMJIHGABOMM != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(KMJIHGABOMM.gameObject);
		}
	}

	private void BPGKNCHLJLN(uint LGIPMLAJBOC, uint GOAKNDJOFCJ, uint HCOLLLCGMPO, IBMJMCGFLHG PMEGABEPHOJ, IBMJMCGFLHG ILCBNPOBMMH)
	{
		CBGLBBDEMPA.KJKHOEOBEPE(JLDANEKNAAH: false);
		NPALDGJJAIH.gameObject.SetActive(LGIPMLAJBOC > GOAKNDJOFCJ);
		if (HCOLLLCGMPO < PDABEPJMMEJ)
		{
			CFDBIGKMHIE(PMEGABEPHOJ);
			KBEOCCMKMHF.SetTrigger("Icon_Switch");
		}
		else
		{
			CFDBIGKMHIE(ILCBNPOBMMH);
		}
	}

	public override void PKBKGFGNFBL(HNOIJIAPLAD PLIAKPIMEOB, PCOILLAMMGA OONDKLOOFHB)
	{
		POCBFLMOLNI CS_0024_003C_003E8__locals15 = new POCBFLMOLNI();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		if (OONDKLOOFHB.HANLLKICLBO == null)
		{
			return;
		}
		_ = OONDKLOOFHB.HANLLKICLBO.Score.FHIJJKLFAHG;
		uint iHCHOJFOAAJ = OONDKLOOFHB.HANLLKICLBO.Score.NDCNCJIHOED;
		FPNOAJFOKGN fPNOAJFOKGN = Singleton<MBFIJOJKPEA>.Instance.ENFPOONEKIF(iHCHOJFOAAJ);
		if (fPNOAJFOKGN != null)
		{
			CS_0024_003C_003E8__locals15.curPoint = OONDKLOOFHB.HANLLKICLBO.Score.FMGBEOFMIDM;
			CS_0024_003C_003E8__locals15.curMultiWaveGradeShowData = fPNOAJFOKGN.GGOGHBGMHEJ(CS_0024_003C_003E8__locals15.curPoint);
			CS_0024_003C_003E8__locals15.historyRecordScore = Singleton<MBFIJOJKPEA>.Instance.IBNMMGALMII(iHCHOJFOAAJ);
			CS_0024_003C_003E8__locals15.historyMultiWaveGradeShowData = fPNOAJFOKGN.GGOGHBGMHEJ(CS_0024_003C_003E8__locals15.historyRecordScore);
			PDABEPJMMEJ = ((CS_0024_003C_003E8__locals15.curMultiWaveGradeShowData != null) ? CS_0024_003C_003E8__locals15.curMultiWaveGradeShowData.OCIDOHDCKOC : 0u);
			CS_0024_003C_003E8__locals15.historyRank = ((CS_0024_003C_003E8__locals15.historyMultiWaveGradeShowData != null) ? CS_0024_003C_003E8__locals15.historyMultiWaveGradeShowData.OCIDOHDCKOC : 0u);
			NPALDGJJAIH.gameObject.SetActive(value: false);
			CBGLBBDEMPA.text = "";
			CBGLBBDEMPA.KJKHOEOBEPE(JLDANEKNAAH: false);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object o) =>
			{
				CS_0024_003C_003E8__locals15.MANIOJMCLAP();
			});
			MGPNNPOCFOE.text = CS_0024_003C_003E8__locals15.historyRecordScore.ToString();
			CFDBIGKMHIE(CS_0024_003C_003E8__locals15.historyMultiWaveGradeShowData);
		}
	}

	private void CFDBIGKMHIE(IBMJMCGFLHG KKHJPINKIOB)
	{
		if (KKHJPINKIOB == null)
		{
			APCFNMEIDEM.CMDNNHGIKIB(DJCFAFCKOAF, 0u);
			return;
		}
		uint jJDBINEHHEK = ((KKHJPINKIOB.HBAJGBJBAAD == 0) ? 1u : KKHJPINKIOB.HBAJGBJBAAD);
		APCFNMEIDEM.CMDNNHGIKIB(DJCFAFCKOAF, jJDBINEHHEK);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JDDFHDLEILD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_Content");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		GFKAKJMGIHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardRoot");
		NPALDGJJAIH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NewRecord");
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
		MGPNNPOCFOE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score1");
		DJCFAFCKOAF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Rank");
		CBGLBBDEMPA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Rated");
		KBEOCCMKMHF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_SettlementGoldInfoItem");
		BFOOKOHMLPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpItem");
	}
}

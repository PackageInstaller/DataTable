using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AGJPCNGKHEC : LCJIEFKDFPH
{
	[CompilerGenerated]
	private sealed class BIGDABPJADJ
	{
		public AGJPCNGKHEC _003C_003E4__this;

		public uint score;

		public bool isNewHighScore;

		internal void IONALCKIEOG(float value)
		{
			_003C_003E4__this.MMJOGJJOJLB.text = Mathf.CeilToInt(value).ToString();
		}

		internal void AHJGIHDPLNG()
		{
			_003C_003E4__this.MMJOGJJOJLB.text = score.ToString();
			_003C_003E4__this.NPALDGJJAIH.KJKHOEOBEPE(isNewHighScore);
		}

		public BIGDABPJADJ()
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

	private Tweener CNPANDPECGB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild JDDFHDLEILD;

	private RectTransform NFKIDPLLFGA;

	private RectTransform GFKAKJMGIHB;

	private Image DGBEFCDFOGJ;

	private Text LKEEKNOCICG;

	private Text MMJOGJJOJLB;

	private RectTransform NPALDGJJAIH;

	private Text HCDLHEDIEJA;

	public AGJPCNGKHEC(Transform NMMILDIJDLE)
	{
		Transform transform = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/Settlement/SettlementWorldBossInfoItem.prefab").transform;
		transform.SetParent(NMMILDIJDLE, worldPositionStays: false);
		CABFAEFNFJI(transform);
		HHACCHJFOGN = JDDFHDLEILD.transform;
		IHOIBCLNMCD = NFKIDPLLFGA;
		MNCKFADLBHH = GFKAKJMGIHB;
	}

	public override void PKBKGFGNFBL(HNOIJIAPLAD PLIAKPIMEOB, PCOILLAMMGA OONDKLOOFHB)
	{
		BIGDABPJADJ CS_0024_003C_003E8__locals11 = new BIGDABPJADJ();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		uint bBADBPKMNDA = OONDKLOOFHB.HANLLKICLBO.WorldBoss.KPHCPDGPJBC;
		CS_0024_003C_003E8__locals11.score = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.INKNNNMLPBK.EFFKJEBPFLI;
		uint num = Singleton<BNDNAEHHCIL>.Instance.ILBMLBJFBIM(bBADBPKMNDA);
		CS_0024_003C_003E8__locals11.isNewHighScore = CS_0024_003C_003E8__locals11.score >= num && Singleton<BNDNAEHHCIL>.Instance.GKPAKOFCMBC(bBADBPKMNDA);
		Singleton<BNDNAEHHCIL>.Instance.BIGALOPOCEP(bBADBPKMNDA);
		LIHCODLJIHA lIHCODLJIHA = HFKAEGCLGKO.FGDKENFKNHM(bBADBPKMNDA, CS_0024_003C_003E8__locals11.score);
		LKEEKNOCICG.text = lIHCODLJIHA.ODABMLGKIBL.EFBNCCHMFCE;
		DGBEFCDFOGJ.sprite = APCFNMEIDEM.OOIALDOLBOF(lIHCODLJIHA.CFIICNKCDFJ);
		HCDLHEDIEJA.text = num.ToString();
		CNPANDPECGB = DOTween.To((float value) =>
		{
			CS_0024_003C_003E8__locals11._003C_003E4__this.MMJOGJJOJLB.text = Mathf.CeilToInt(value).ToString();
		}, 0f, CS_0024_003C_003E8__locals11.score, 1f).OnComplete(() =>
		{
			CS_0024_003C_003E8__locals11._003C_003E4__this.MMJOGJJOJLB.text = CS_0024_003C_003E8__locals11.score.ToString();
			CS_0024_003C_003E8__locals11._003C_003E4__this.NPALDGJJAIH.KJKHOEOBEPE(CS_0024_003C_003E8__locals11.isNewHighScore);
		});
	}

	public override void MHEEICBDOEE()
	{
		if (CNPANDPECGB != null)
		{
			CNPANDPECGB.Kill();
			CNPANDPECGB = null;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JDDFHDLEILD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_Content");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		GFKAKJMGIHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardRoot");
		DGBEFCDFOGJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_MissionGrade");
		LKEEKNOCICG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MissonGrade");
		MMJOGJJOJLB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MissionScore");
		NPALDGJJAIH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NewRecord");
		HCDLHEDIEJA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_HistoryScore");
	}
}

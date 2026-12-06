using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LBABDJGODFP
{
	[CompilerGenerated]
	private sealed class JALGKHLBCPH
	{
		public LBABDJGODFP _003C_003E4__this;

		public int dailyId;

		public AINEJLDIPDC dailyData;

		internal void CDDGCJGGKGM(object o)
		{
			_003C_003E4__this.OKJOONGOFJI.SetBool(EGMHDMLMOCD, dailyId == dailyData.BJHIGAPDGBP);
		}

		public JALGKHLBCPH()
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

	private static readonly int EGMHDMLMOCD = Animator.StringToHash("Arrow");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LJALMBECKPO;

	private Text DCLHIBHKHKB;

	private Text PKFKHBDEMNG;

	private Text NILJOMJJKHL;

	private Animator OKJOONGOFJI;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void GCFMNEDNOCH(AINEJLDIPDC CKJGEHFDJBN)
	{
		JALGKHLBCPH CS_0024_003C_003E8__locals10 = new JALGKHLBCPH();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.dailyData = CKJGEHFDJBN;
		LJALMBECKPO.text = HOMJKCMHFCE.OEFJKLGKDEC((int)(800767 + CS_0024_003C_003E8__locals10.dailyData.NPFIMMGKEMM));
		DCLHIBHKHKB.text = CS_0024_003C_003E8__locals10.dailyData.GEKCIAINONG.EFBNCCHMFCE;
		GCLFLPCPADC(CS_0024_003C_003E8__locals10.dailyData.NLFIDFJFIHP, PKFKHBDEMNG, LAHLKBJBPNN: false);
		GCLFLPCPADC(CS_0024_003C_003E8__locals10.dailyData.JFBIHLDPBLD, NILJOMJJKHL, LAHLKBJBPNN: true);
		int num = (int)NJLJGIPKOMP.EFLDOLLGCDG();
		CS_0024_003C_003E8__locals10.dailyId = ((num == 0) ? 7 : num);
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(2, (object o) =>
		{
			CS_0024_003C_003E8__locals10._003C_003E4__this.OKJOONGOFJI.SetBool(EGMHDMLMOCD, CS_0024_003C_003E8__locals10.dailyId == CS_0024_003C_003E8__locals10.dailyData.BJHIGAPDGBP);
		});
	}

	public LBABDJGODFP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	private void GCLFLPCPADC(uint NPBJLGBGOEB, Text EFAOABPGIJN, bool LAHLKBJBPNN)
	{
		AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(NPBJLGBGOEB);
		string format = HOMJKCMHFCE.OEFJKLGKDEC(LAHLKBJBPNN ? 800778 : 800777);
		if (dataById != null)
		{
			EFAOABPGIJN.text = string.Format(format, dataById.JNKJGPLPKNN.EFBNCCHMFCE);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LJALMBECKPO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Week");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		PKFKHBDEMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_1");
		NILJOMJJKHL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_2");
		OKJOONGOFJI = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_LobbyCookSideDishItem");
	}
}

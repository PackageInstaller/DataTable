using System.Runtime.CompilerServices;
using CommonFrameWork;
using MiniGames.TpsShoot;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AJNPPMLNMFF
{
	[CompilerGenerated]
	private sealed class AABMCFBAJGH
	{
		public AJNPPMLNMFF _003C_003E4__this;

		public MGNGELDIAPD.FDNBMIPBPGF skill;

		public AABMCFBAJGH()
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

		internal void BHOEFINMDBE(object o)
		{
			_003C_003E4__this.LDIMAGLOLCN.text = skill.NDPOONIEMHK.DGHIOOJCBNJ.EFBNCCHMFCE;
			_003C_003E4__this.IJGAICFJAOB = true;
			_003C_003E4__this.MGDKBABICII = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
			_003C_003E4__this.AGHHMENBCAK(IDJOLHPECMD: false);
			_003C_003E4__this.AGHHMENBCAK(IDJOLHPECMD: true);
			_003C_003E4__this.AAFMJAEOFDF = null;
		}
	}

	private bool IJGAICFJAOB;

	private float MGDKBABICII;

	private float NIIFDJDJMNP = 2f;

	private float NEBCDGGKCNO = 2f;

	private AJKNCHEJGEA AAFMJAEOFDF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	public void Update()
	{
		if (IJGAICFJAOB && MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - MGDKBABICII >= NIIFDJDJMNP)
		{
			IJGAICFJAOB = false;
			AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
	}

	public void LECBFKLDBMA(ADMJFBJEAGF NNMDCBMDMAA)
	{
		switch (NNMDCBMDMAA)
		{
		case ADMJFBJEAGF.Elite:
			LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(420007);
			break;
		case ADMJFBJEAGF.Boss:
			LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(410027);
			break;
		}
		IJGAICFJAOB = true;
		MGDKBABICII = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
		AGHHMENBCAK(IDJOLHPECMD: false);
		AGHHMENBCAK(IDJOLHPECMD: true);
	}

	public AJNPPMLNMFF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void FIIHOCEFODB(MGNGELDIAPD.FDNBMIPBPGF PAICNDDONKG)
	{
		AABMCFBAJGH CS_0024_003C_003E8__locals10 = new AABMCFBAJGH();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.skill = PAICNDDONKG;
		if (!MFOJJCADFLK.FNGCCMMKDEK(CS_0024_003C_003E8__locals10.skill.NDPOONIEMHK.DGHIOOJCBNJ.EFBNCCHMFCE))
		{
			AAFMJAEOFDF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(NEBCDGGKCNO, (object o) =>
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.LDIMAGLOLCN.text = CS_0024_003C_003E8__locals10.skill.NDPOONIEMHK.DGHIOOJCBNJ.EFBNCCHMFCE;
				CS_0024_003C_003E8__locals10._003C_003E4__this.IJGAICFJAOB = true;
				CS_0024_003C_003E8__locals10._003C_003E4__this.MGDKBABICII = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
				CS_0024_003C_003E8__locals10._003C_003E4__this.AGHHMENBCAK(IDJOLHPECMD: false);
				CS_0024_003C_003E8__locals10._003C_003E4__this.AGHHMENBCAK(IDJOLHPECMD: true);
				CS_0024_003C_003E8__locals10._003C_003E4__this.AAFMJAEOFDF = null;
			});
		}
	}

	public void MHEEICBDOEE()
	{
		AAFMJAEOFDF?.OFCHJEBIIKP();
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IIOABMACGMK.gameObject);
	}
}

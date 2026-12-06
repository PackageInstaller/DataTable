using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AFDJEPOIILA
{
	private MEGDEMDPCHF DEKHIPADMHF;

	private bool PFJJHJIIMBK;

	private bool PPOEICIJMLJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private GFButton IFFAAEKOKFA;

	private RectTransform HCCCMKBBEIF;

	private Animator BICDAJHNBKF;

	private RectTransform GMJGMENDLDL;

	private RectTransform INNLEBADHIO;

	private RectTransform FADLIAOMDFA;

	public void INIBNMJPIEG()
	{
		Singleton<MAIACLPCDLN>.Instance.GFIEPNANIBC(() =>
		{
			IMGHLAAAHKD();
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		IFFAAEKOKFA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ControlRoomMainRewardItem");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		BICDAJHNBKF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ControlRoomMainRewardItem");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		INNLEBADHIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Recive");
		FADLIAOMDFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward");
	}

	[CompilerGenerated]
	private void MDIBIBJLFGF()
	{
		IMGHLAAAHKD();
	}

	public void IMGHLAAAHKD()
	{
		PFJJHJIIMBK = Singleton<MAIACLPCDLN>.Instance.PANCNLGENJB.Contains(DEKHIPADMHF.IHCHOJFOAAJ);
		PPOEICIJMLJ = !Singleton<MAIACLPCDLN>.Instance.PANCNLGENJB.Contains(DEKHIPADMHF.IHCHOJFOAAJ) && Singleton<MAIACLPCDLN>.Instance.ANAJPKPGNII >= DEKHIPADMHF.KHBEHFPCPBH;
		HCCCMKBBEIF.transform.parent.KJKHOEOBEPE(PPOEICIJMLJ);
		INNLEBADHIO.KJKHOEOBEPE(PPOEICIJMLJ);
		FADLIAOMDFA.KJKHOEOBEPE(!PPOEICIJMLJ);
		GMJGMENDLDL.KJKHOEOBEPE(PFJJHJIIMBK);
	}

	[CompilerGenerated]
	private void LKCIJPGHNAO()
	{
		if (PPOEICIJMLJ)
		{
			INIBNMJPIEG();
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlRoomRewardDialog);
		}
	}

	public AFDJEPOIILA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void LJNPNPDMCBE(int LMOJOLOLOCJ)
	{
		DEKHIPADMHF = LKPKEOCIFAI.OFJCGHAMNCD.GetDataByIndex(LMOJOLOLOCJ);
		ALECGJNLLNK.text = DEKHIPADMHF.KHBEHFPCPBH.ToString();
		IFFAAEKOKFA.ABKMCKCGHPF(() =>
		{
			if (PPOEICIJMLJ)
			{
				INIBNMJPIEG();
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlRoomRewardDialog);
			}
		});
	}

	public void MHEEICBDOEE()
	{
	}
}

using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CFNIDHGNAPI
{
	public int JFDBEBMJNEE;

	public KGMCKCGNLHH BGMIMEHDPNK;

	private float FMKCIFKKBCA = 3f;

	private float EPAFFJJOKAA = 1f;

	private AJKNCHEJGEA FLJLLILPOHI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text IOJBJAMMPDH;

	private Animator JEHMEDOLNCA;

	private Text HJPLKGDMCBN;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void AKPGFBCHOBE()
	{
		if (BGMIMEHDPNK.PFHPKCEANMK == KGMCKCGNLHH.LJHICHKABBF.InProgress)
		{
			JEHMEDOLNCA.SetInteger("Switch", 1);
		}
		else
		{
			JEHMEDOLNCA.SetInteger("Switch", 4);
		}
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(EPAFFJJOKAA, (object BPHHALPPCME) =>
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
		});
	}

	public void MHEEICBDOEE()
	{
	}

	public CFNIDHGNAPI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		JEHMEDOLNCA.keepAnimatorControllerStateOnDisable = true;
	}

	public void JNPEHNHCKML()
	{
		FLJLLILPOHI?.OFCHJEBIIKP();
		JEHMEDOLNCA.SetInteger("Switch", 2);
		IOJBJAMMPDH.text = BGMIMEHDPNK.CNLMPCFIHMD.JOGGGNAOGMD.EFBNCCHMFCE + "(1/1)";
	}

	public void LDKMJFKNNHG()
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		FLJLLILPOHI?.OFCHJEBIIKP();
		if (BGMIMEHDPNK.PFHPKCEANMK == KGMCKCGNLHH.LJHICHKABBF.InProgress)
		{
			JEHMEDOLNCA.SetInteger("Switch", 1);
		}
		else
		{
			JEHMEDOLNCA.SetInteger("Switch", 4);
		}
		FLJLLILPOHI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(FMKCIFKKBCA, (object BPHHALPPCME) =>
		{
			JEHMEDOLNCA.SetInteger("Switch", 5);
		});
	}

	public void MEGBENKDIPG(string EFBNCCHMFCE)
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		JFDBEBMJNEE = 0;
		IOJBJAMMPDH.text = EFBNCCHMFCE;
		JEHMEDOLNCA.SetInteger("Switch", 0);
	}

	public void PKBKGFGNFBL(int OGDJMLEPNMA, KGMCKCGNLHH DMLAAAJAFLL)
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		JFDBEBMJNEE = OGDJMLEPNMA;
		BGMIMEHDPNK = DMLAAAJAFLL;
		string text = BGMIMEHDPNK.CNLMPCFIHMD.JOGGGNAOGMD.EFBNCCHMFCE + "(0/1)";
		if (BGMIMEHDPNK.PFHPKCEANMK == KGMCKCGNLHH.LJHICHKABBF.Completed)
		{
			text = BGMIMEHDPNK.CNLMPCFIHMD.JOGGGNAOGMD.EFBNCCHMFCE + "(1/1)";
		}
		IOJBJAMMPDH.text = text;
		CCCEDIBMMAM();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IOJBJAMMPDH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Target");
		JEHMEDOLNCA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_LobbyMainQuestItem");
		HJPLKGDMCBN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TargetNun");
	}

	[CompilerGenerated]
	private void CGEKKFKEAMJ(object BPHHALPPCME)
	{
		JEHMEDOLNCA.SetInteger("Switch", 5);
	}

	private void CCCEDIBMMAM()
	{
		FLJLLILPOHI?.OFCHJEBIIKP();
		if (BGMIMEHDPNK.PFHPKCEANMK == KGMCKCGNLHH.LJHICHKABBF.InProgress)
		{
			JEHMEDOLNCA.SetInteger("Switch", 0);
		}
		else
		{
			JEHMEDOLNCA.SetInteger("Switch", 3);
		}
	}

	[CompilerGenerated]
	private void CFLIDKIACAJ(object BPHHALPPCME)
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
	}
}

using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HDCAPEDCBCO
{
	public int COACHGFPJNP;

	public HDBDOJNLIMC BNNMMNGIJHF;

	private Action<HDCAPEDCBCO> BBOLIGLOAOC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Text LDIMAGLOLCN;

	private Animator KNLOEPNJDIK;

	public void NKKEJDKGIKJ(bool BBIDFCCAKMM)
	{
		FFMKONOGMHJ.interactable = !BBIDFCCAKMM;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public HDCAPEDCBCO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			BBOLIGLOAOC?.Invoke(this);
		});
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, HDBDOJNLIMC DMLAAAJAFLL, Action<HDCAPEDCBCO> JJKNCOLEFOO = null)
	{
		COACHGFPJNP = JFDBEBMJNEE;
		BNNMMNGIJHF = DMLAAAJAFLL;
		BBOLIGLOAOC = JJKNCOLEFOO;
		LDIMAGLOLCN.text = (JFDBEBMJNEE + 1).ToString();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	[CompilerGenerated]
	private void OGAPKIAGEHM(GameObject PJIBLJBPEAO)
	{
		BBOLIGLOAOC?.Invoke(this);
	}
}

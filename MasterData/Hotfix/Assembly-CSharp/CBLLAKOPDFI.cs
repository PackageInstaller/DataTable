using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CBLLAKOPDFI
{
	private const string INADMLDBJNF = "LvUp";

	private string AKKCDFMEINA = string.Empty;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BFHMNOFIMMK;

	private Text OENFDEDINON;

	private Text KBAMJELDNKL;

	private Text ICLEAFNFECN;

	private RectTransform ILEALPJDFJJ;

	private RectTransform DDBLLOFGCNN;

	private Animator KNLOEPNJDIK;

	private RectTransform OKDDFIBONLK;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void PKBKGFGNFBL(string MNCLPFDDMCC, string HPIJOGCMPPH, string KONABJEOPHJ, bool JLMAJEAHKPC = false)
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		AKKCDFMEINA = KONABJEOPHJ ?? string.Empty;
		if (BFHMNOFIMMK != null)
		{
			BFHMNOFIMMK.text = MNCLPFDDMCC ?? string.Empty;
		}
		if (OENFDEDINON != null)
		{
			OENFDEDINON.text = AKKCDFMEINA;
		}
		if (KBAMJELDNKL != null)
		{
			KBAMJELDNKL.text = HPIJOGCMPPH ?? string.Empty;
		}
		if (ICLEAFNFECN != null)
		{
			ICLEAFNFECN.text = AKKCDFMEINA;
		}
		DDBLLOFGCNN.KJKHOEOBEPE(JLDANEKNAAH: true);
		ILEALPJDFJJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		OKDDFIBONLK.KJKHOEOBEPE(JLMAJEAHKPC);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BFHMNOFIMMK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AttrName");
		OENFDEDINON = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AttrNum");
		KBAMJELDNKL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AttrNumBefore");
		ICLEAFNFECN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AttrNumNow");
		ILEALPJDFJJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NowRoot");
		DDBLLOFGCNN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DiffRoot");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		OKDDFIBONLK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNew");
	}

	public CBLLAKOPDFI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void HFJGLEJPHJJ(string CKDEHPPKOEB)
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		if (BFHMNOFIMMK != null)
		{
			BFHMNOFIMMK.text = CKDEHPPKOEB ?? string.Empty;
		}
		OENFDEDINON.KJKHOEOBEPE(JLDANEKNAAH: false);
		DDBLLOFGCNN.KJKHOEOBEPE(JLDANEKNAAH: false);
		ILEALPJDFJJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		OKDDFIBONLK.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void LOMGOKAOOAP()
	{
		if (KBAMJELDNKL != null)
		{
			KBAMJELDNKL.text = AKKCDFMEINA;
		}
		if (KNLOEPNJDIK != null)
		{
			KNLOEPNJDIK.SetTrigger("LvUp");
		}
	}
}

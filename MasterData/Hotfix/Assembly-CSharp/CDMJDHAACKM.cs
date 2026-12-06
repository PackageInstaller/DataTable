using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CDMJDHAACKM
{
	private string JPCDKDEOKMG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform NGAHDLCHJLE;

	private Text DLOHGCHCJOH;

	private RectTransform GKDDENBLEGI;

	private Animator FPJBHKNEMLA;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public CDMJDHAACKM(Transform NMMILDIJDLE, Transform IIFNEBFEMAN)
	{
		Transform transform = Object.Instantiate(IIFNEBFEMAN);
		MHCKECCEIAH.CDGBJPIFIIN(transform.gameObject, NMMILDIJDLE.gameObject);
		CABFAEFNFJI(transform.transform);
	}

	public void PJDBBMAMNGH()
	{
		FPJBHKNEMLA.SetBool("Unlock", value: false);
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		DLOHGCHCJOH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Condition");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
		FPJBHKNEMLA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Bought");
	}

	public void NBKPHEGNEPB()
	{
		FPJBHKNEMLA.SetBool("Unlock", value: true);
	}

	public void PKBKGFGNFBL(string DMLAAAJAFLL)
	{
		JPCDKDEOKMG = DMLAAAJAFLL;
		DLOHGCHCJOH.text = DMLAAAJAFLL;
	}
}

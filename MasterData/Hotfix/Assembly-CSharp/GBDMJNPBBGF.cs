using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GBDMJNPBBGF
{
	private AJKNCHEJGEA FOLFLMMLNFF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator BNEHKMEKHLM;

	private Text DLOHGCHCJOH;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		FOLFLMMLNFF?.OFCHJEBIIKP();
		FOLFLMMLNFF = null;
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void PKBKGFGNFBL(string EKHANDCOENP, bool OGLKPEKPCIA)
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		if (DLOHGCHCJOH != null)
		{
			DLOHGCHCJOH.text = EKHANDCOENP ?? string.Empty;
		}
		FOLFLMMLNFF?.OFCHJEBIIKP();
		if (BNEHKMEKHLM == null)
		{
			return;
		}
		BNEHKMEKHLM.SetBool("Finish", value: false);
		if (OGLKPEKPCIA)
		{
			return;
		}
		FOLFLMMLNFF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
		{
			if (BNEHKMEKHLM != null)
			{
				BNEHKMEKHLM.SetBool("Finish", value: true);
			}
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BNEHKMEKHLM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ESScienceInfoConditionItem");
		DLOHGCHCJOH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Condition");
	}

	[CompilerGenerated]
	private void MMHEJMKPDCF(object BPHHALPPCME)
	{
		if (BNEHKMEKHLM != null)
		{
			BNEHKMEKHLM.SetBool("Finish", value: true);
		}
	}

	public GBDMJNPBBGF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}

using UnityEngine;
using UnityEngine.UI;

public sealed class OBELMCGMMJB
{
	private readonly Animator OKFLJFIDGIM;

	private readonly GFButton CAAHHOLMCNP;

	private bool MPEAJNCECLH;

	private bool OPEFIFPGAJK;

	private int BBGANAKDMAE = -1;

	private bool NHMPIIKEFJK;

	private bool AELAADIFMCI;

	private void ILIGPCIKDAD()
	{
		MPEAJNCECLH = true;
		MHLHDILIDJJ();
	}

	private string IJFOJAKHPEN()
	{
		if (CAAHHOLMCNP == null || CAAHHOLMCNP.transition != Selectable.Transition.Animation)
		{
			return null;
		}
		AnimationTriggers animationTriggers = CAAHHOLMCNP.animationTriggers;
		if (!CAAHHOLMCNP.IsInteractable())
		{
			return animationTriggers.disabledTrigger;
		}
		if (OPEFIFPGAJK)
		{
			return animationTriggers.pressedTrigger;
		}
		if (OMNKJEGBDFA.IHODFFPEPLG && MPEAJNCECLH)
		{
			return animationTriggers.highlightedTrigger;
		}
		return animationTriggers.normalTrigger;
	}

	private void NLKENMHHMMI()
	{
		OPEFIFPGAJK = false;
		MHLHDILIDJJ();
	}

	public void CIAEDPEJOJI(string LOFOELMBDBM)
	{
		if (!(OKFLJFIDGIM == null))
		{
			PADJHECFOCO();
			int num = Animator.StringToHash(LOFOELMBDBM);
			OKFLJFIDGIM.ResetTrigger(num);
			OKFLJFIDGIM.SetTrigger(num);
		}
	}

	private void PADJHECFOCO()
	{
		if (!(OKFLJFIDGIM == null))
		{
			NHMPIIKEFJK = true;
			if (OKFLJFIDGIM.gameObject.activeInHierarchy)
			{
				OKFLJFIDGIM.enabled = true;
				BBGANAKDMAE = Time.frameCount;
			}
		}
	}

	public void OKLKJLAPMGP()
	{
		if (OKFLJFIDGIM == null)
		{
			return;
		}
		if (!OKFLJFIDGIM.gameObject.activeInHierarchy)
		{
			AELAADIFMCI = false;
			OKFLJFIDGIM.enabled = false;
			MPEAJNCECLH = (OPEFIFPGAJK = false);
			return;
		}
		if (!AELAADIFMCI)
		{
			AELAADIFMCI = true;
			if (NHMPIIKEFJK)
			{
				PADJHECFOCO();
			}
			MHLHDILIDJJ();
		}
		if (!OMNKJEGBDFA.IHODFFPEPLG)
		{
			MPEAJNCECLH = false;
		}
		bool flag = (OMNKJEGBDFA.IHODFFPEPLG ? Input.GetMouseButton(0) : (Input.touchCount > 0));
		if (OPEFIFPGAJK && !flag)
		{
			OPEFIFPGAJK = false;
			MHLHDILIDJJ();
		}
		if (Input.mousePresent && OMNKJEGBDFA.MCNIPAJHLGL == null)
		{
			DMKKGOCHEAO();
		}
		if (KLPFEBAJFNI() || !OKFLJFIDGIM.enabled || BBGANAKDMAE == Time.frameCount)
		{
			return;
		}
		for (int i = 0; i < OKFLJFIDGIM.layerCount; i++)
		{
			if (OKFLJFIDGIM.IsInTransition(i))
			{
				return;
			}
			AnimatorStateInfo currentAnimatorStateInfo = OKFLJFIDGIM.GetCurrentAnimatorStateInfo(i);
			if (!currentAnimatorStateInfo.loop && currentAnimatorStateInfo.length > 0f && currentAnimatorStateInfo.normalizedTime < 1f)
			{
				return;
			}
		}
		NHMPIIKEFJK = false;
		OKFLJFIDGIM.enabled = false;
	}

	public OBELMCGMMJB(Animator JODIKCJCEIP, GFButton IGFOELMFLOP)
	{
		OKFLJFIDGIM = JODIKCJCEIP;
		CAAHHOLMCNP = IGFOELMFLOP;
		if (!(OKFLJFIDGIM == null))
		{
			OKFLJFIDGIM.keepAnimatorControllerStateOnDisable = true;
			OKFLJFIDGIM.enabled = false;
			if (!(CAAHHOLMCNP == null))
			{
				CAAHHOLMCNP.KNAIEHMMJBM.AddListener(ILIGPCIKDAD);
				CAAHHOLMCNP.JMEGNLBOCJG.AddListener(DAJMBBGLOEN);
				CAAHHOLMCNP.FEKHJKFFPAE.AddListener(JCFOHGPFPIK);
				CAAHHOLMCNP.HGLPLLCIFCM.AddListener(NLKENMHHMMI);
			}
		}
	}

	private void DMKKGOCHEAO()
	{
		if (CAAHHOLMCNP == null)
		{
			return;
		}
		RectTransform rectTransform = CAAHHOLMCNP.transform as RectTransform;
		if (!(rectTransform == null))
		{
			Canvas componentInParent = rectTransform.GetComponentInParent<Canvas>();
			Camera cam = ((componentInParent != null && componentInParent.renderMode != RenderMode.ScreenSpaceOverlay) ? componentInParent.worldCamera : null);
			bool flag = RectTransformUtility.RectangleContainsScreenPoint(rectTransform, Input.mousePosition, cam);
			bool flag2 = false;
			if (flag != MPEAJNCECLH)
			{
				MPEAJNCECLH = flag;
				flag2 = true;
			}
			if (OPEFIFPGAJK && !Input.GetMouseButton(0))
			{
				OPEFIFPGAJK = false;
				flag2 = true;
			}
			if (flag2)
			{
				MHLHDILIDJJ();
			}
		}
	}

	public void AJCJJBBPHFH(string LOFOELMBDBM, int IMBDBDFDNLH)
	{
		if (!(OKFLJFIDGIM == null))
		{
			PADJHECFOCO();
			OKFLJFIDGIM.SetInteger(LOFOELMBDBM, IMBDBDFDNLH);
		}
	}

	private bool KLPFEBAJFNI()
	{
		if (CAAHHOLMCNP == null || BBGANAKDMAE == Time.frameCount)
		{
			return false;
		}
		if (OKFLJFIDGIM.IsInTransition(0))
		{
			return false;
		}
		AnimatorStateInfo currentAnimatorStateInfo = OKFLJFIDGIM.GetCurrentAnimatorStateInfo(0);
		if (OKFLJFIDGIM.enabled && !currentAnimatorStateInfo.loop && currentAnimatorStateInfo.length > 0f && currentAnimatorStateInfo.normalizedTime < 1f)
		{
			return false;
		}
		AnimationTriggers animationTriggers = CAAHHOLMCNP.animationTriggers;
		if (!currentAnimatorStateInfo.IsName(animationTriggers.normalTrigger) && !currentAnimatorStateInfo.IsName(animationTriggers.highlightedTrigger) && !currentAnimatorStateInfo.IsName(animationTriggers.pressedTrigger) && !currentAnimatorStateInfo.IsName(animationTriggers.disabledTrigger))
		{
			return false;
		}
		string text = IJFOJAKHPEN();
		if (string.IsNullOrEmpty(text) || currentAnimatorStateInfo.IsName(text))
		{
			return false;
		}
		MHLHDILIDJJ();
		return true;
	}

	private void MHLHDILIDJJ()
	{
		if (OKFLJFIDGIM == null || !OKFLJFIDGIM.gameObject.activeInHierarchy || CAAHHOLMCNP == null || !CAAHHOLMCNP.gameObject.activeInHierarchy || CAAHHOLMCNP.transition != Selectable.Transition.Animation)
		{
			return;
		}
		AnimationTriggers animationTriggers = CAAHHOLMCNP.animationTriggers;
		OKFLJFIDGIM.ResetTrigger(animationTriggers.normalTrigger);
		OKFLJFIDGIM.ResetTrigger(animationTriggers.highlightedTrigger);
		OKFLJFIDGIM.ResetTrigger(animationTriggers.pressedTrigger);
		OKFLJFIDGIM.ResetTrigger(animationTriggers.disabledTrigger);
		string lOFOELMBDBM;
		if (CAAHHOLMCNP.IsInteractable())
		{
			if (OPEFIFPGAJK)
			{
				lOFOELMBDBM = animationTriggers.pressedTrigger;
			}
			else
			{
				lOFOELMBDBM = ((OMNKJEGBDFA.IHODFFPEPLG && MPEAJNCECLH) ? animationTriggers.highlightedTrigger : animationTriggers.normalTrigger);
			}
		}
		else
		{
			lOFOELMBDBM = animationTriggers.disabledTrigger;
		}
		CIAEDPEJOJI(lOFOELMBDBM);
	}

	private void DAJMBBGLOEN()
	{
		MPEAJNCECLH = false;
		MHLHDILIDJJ();
	}

	private void JCFOHGPFPIK()
	{
		OPEFIFPGAJK = true;
		MHLHDILIDJJ();
	}
}

using System;
using UnityEngine;
using UnityEngine.UI;

public sealed class MNMCECOGPCE : IDisposable
{
	private readonly Animator OKFLJFIDGIM;

	private readonly GFButton CAAHHOLMCNP;

	private readonly JJDOKEJBKHO PEIMNEINELE;

	private readonly bool EFBLHFLIBJJ;

	private bool? EGINNJHLBFJ;

	private int JIIFOENEPND = -1;

	private int BBGANAKDMAE;

	private bool BGCPIBCJAOO;

	private bool NHMPIIKEFJK;

	private bool MPEAJNCECLH;

	private bool OPEFIFPGAJK;

	public MNMCECOGPCE(Animator JODIKCJCEIP, JJDOKEJBKHO LBAGFFMFJLC)
	{
		OKFLJFIDGIM = JODIKCJCEIP;
		PEIMNEINELE = LBAGFFMFJLC;
		if (OKFLJFIDGIM == null)
		{
			return;
		}
		if (LBAGFFMFJLC == null)
		{
			BGCPIBCJAOO = true;
			return;
		}
		EFBLHFLIBJJ = JODIKCJCEIP.keepAnimatorControllerStateOnDisable;
		JODIKCJCEIP.keepAnimatorControllerStateOnDisable = true;
		JODIKCJCEIP.enabled = false;
		BGCPIBCJAOO = LBAGFFMFJLC.FHPKCCCJPNL && JODIKCJCEIP.gameObject.activeInHierarchy;
		LBAGFFMFJLC.OLIHJDOLLAA += ONEFPBBAOPP;
		CAAHHOLMCNP = JODIKCJCEIP.GetComponent<GFButton>();
		if (!(CAAHHOLMCNP == null))
		{
			CAAHHOLMCNP.KNAIEHMMJBM.AddListener(ILIGPCIKDAD);
			CAAHHOLMCNP.JMEGNLBOCJG.AddListener(DAJMBBGLOEN);
			CAAHHOLMCNP.FEKHJKFFPAE.AddListener(JCFOHGPFPIK);
			CAAHHOLMCNP.HGLPLLCIFCM.AddListener(NLKENMHHMMI);
		}
	}

	private void JCFOHGPFPIK()
	{
		OPEFIFPGAJK = true;
		MHLHDILIDJJ();
	}

	private void ILIGPCIKDAD()
	{
		MPEAJNCECLH = true;
		MHLHDILIDJJ();
	}

	public void ANNBDKEDBMP(bool DADGANHGOFN)
	{
		if (EGINNJHLBFJ != DADGANHGOFN)
		{
			EGINNJHLBFJ = DADGANHGOFN;
			PADJHECFOCO();
		}
	}

	public void CAIFAIKBAAN(int DCNCKLOKFJM)
	{
		if (JIIFOENEPND != DCNCKLOKFJM)
		{
			JIIFOENEPND = DCNCKLOKFJM;
			PADJHECFOCO();
		}
	}

	private void DAJMBBGLOEN()
	{
		MPEAJNCECLH = false;
		MHLHDILIDJJ();
	}

	private void MHLHDILIDJJ()
	{
		if (!BGCPIBCJAOO || CAAHHOLMCNP == null || !CAAHHOLMCNP.gameObject.activeInHierarchy || CAAHHOLMCNP.transition != Selectable.Transition.Animation)
		{
			return;
		}
		AnimationTriggers animationTriggers = CAAHHOLMCNP.animationTriggers;
		OKFLJFIDGIM.ResetTrigger(animationTriggers.normalTrigger);
		OKFLJFIDGIM.ResetTrigger(animationTriggers.highlightedTrigger);
		OKFLJFIDGIM.ResetTrigger(animationTriggers.pressedTrigger);
		OKFLJFIDGIM.ResetTrigger(animationTriggers.disabledTrigger);
		string name;
		if (CAAHHOLMCNP.IsInteractable())
		{
			if (OPEFIFPGAJK)
			{
				name = animationTriggers.pressedTrigger;
			}
			else
			{
				name = (MPEAJNCECLH ? animationTriggers.highlightedTrigger : animationTriggers.normalTrigger);
			}
		}
		else
		{
			name = animationTriggers.disabledTrigger;
		}
		JIAGOAIIOPK(Animator.StringToHash(name));
	}

	private void PADJHECFOCO()
	{
		NHMPIIKEFJK = true;
		if (BGCPIBCJAOO && !(OKFLJFIDGIM == null) && OKFLJFIDGIM.gameObject.activeInHierarchy)
		{
			OKFLJFIDGIM.enabled = true;
			if (EGINNJHLBFJ.HasValue)
			{
				OKFLJFIDGIM.SetBool("Finding", EGINNJHLBFJ.Value);
			}
			if (JIIFOENEPND >= 0)
			{
				OKFLJFIDGIM.SetInteger("State", JIIFOENEPND);
			}
			BBGANAKDMAE = Time.frameCount;
		}
	}

	private void ONEFPBBAOPP(bool KGLHBNLBMMA)
	{
		if (OKFLJFIDGIM == null)
		{
			return;
		}
		KGLHBNLBMMA &= OKFLJFIDGIM.gameObject.activeInHierarchy;
		if (!KGLHBNLBMMA)
		{
			BGCPIBCJAOO = false;
			OKFLJFIDGIM.enabled = false;
			MPEAJNCECLH = (OPEFIFPGAJK = false);
			return;
		}
		if (!BGCPIBCJAOO)
		{
			BGCPIBCJAOO = true;
			if (NHMPIIKEFJK)
			{
				PADJHECFOCO();
			}
			MHLHDILIDJJ();
		}
		if (!OKFLJFIDGIM.enabled || BBGANAKDMAE == Time.frameCount || EGINNJHLBFJ == true)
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

	public void JIAGOAIIOPK(int MGECHKNIMJO)
	{
		if (!BGCPIBCJAOO && PEIMNEINELE != null)
		{
			ONEFPBBAOPP(PEIMNEINELE.FHPKCCCJPNL);
		}
		if (BGCPIBCJAOO && !(OKFLJFIDGIM == null) && OKFLJFIDGIM.gameObject.activeInHierarchy)
		{
			PADJHECFOCO();
			OKFLJFIDGIM.ResetTrigger(MGECHKNIMJO);
			OKFLJFIDGIM.SetTrigger(MGECHKNIMJO);
		}
	}

	private void NLKENMHHMMI()
	{
		OPEFIFPGAJK = false;
		MHLHDILIDJJ();
	}

	public void Dispose()
	{
		if (PEIMNEINELE != null)
		{
			PEIMNEINELE.OLIHJDOLLAA -= ONEFPBBAOPP;
			if (CAAHHOLMCNP != null)
			{
				CAAHHOLMCNP.KNAIEHMMJBM.RemoveListener(ILIGPCIKDAD);
				CAAHHOLMCNP.JMEGNLBOCJG.RemoveListener(DAJMBBGLOEN);
				CAAHHOLMCNP.FEKHJKFFPAE.RemoveListener(JCFOHGPFPIK);
				CAAHHOLMCNP.HGLPLLCIFCM.RemoveListener(NLKENMHHMMI);
			}
			if (OKFLJFIDGIM != null)
			{
				OKFLJFIDGIM.keepAnimatorControllerStateOnDisable = EFBLHFLIBJJ;
				OKFLJFIDGIM.enabled = true;
			}
		}
	}
}

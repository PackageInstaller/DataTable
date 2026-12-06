using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class CMNMBFLLOEL
{
	private AJKNCHEJGEA DEPDHNIBCJB;

	private GameObject EANLGNOHIBE;

	private float BKMHLPOANJK;

	private List<Animator> IEFPCPICEKM;

	private bool KIJFKAENPHC;

	private bool LKACAAALLGO;

	private bool LEKPCBNDJFK = true;

	private bool KKBKCJDHNJN = true;

	private Vector3 CCOEBBGIBBA;

	private Vector3 MDNLNCAMBIL = new Vector3(0f, 10000f, 0f);

	private static readonly int JFDGPGHLCKL = Animator.StringToHash("FadeOut");

	public const string CLDOFOIGOBJ = "FadeOut";

	private Canvas GICPCKJGGMF;

	private List<Button> PMNLLIPDMBG;

	private bool LDEJEPLDEOG;

	public CMNMBFLLOEL(GameObject IIHMKDNGOAA, bool BNNFHJFCMOF, bool BLHHNLLNNJG = false, bool FHIGAIJOCBB = true, bool GDJPBAJDFAJ = true, bool PEBMGEOMOIK = true)
	{
		EANLGNOHIBE = IIHMKDNGOAA.gameObject;
		KIJFKAENPHC = BLHHNLLNNJG;
		GICPCKJGGMF = IIHMKDNGOAA.GetComponent<Canvas>();
		LEKPCBNDJFK = FHIGAIJOCBB;
		KKBKCJDHNJN = GDJPBAJDFAJ;
		LDEJEPLDEOG = PEBMGEOMOIK;
		if (!KKBKCJDHNJN)
		{
			CCOEBBGIBBA = EANLGNOHIBE.transform.localPosition;
		}
		if (BNNFHJFCMOF)
		{
			_ = GICPCKJGGMF == null;
		}
		LDNBEOPGFEJ();
	}

	private void MIOIAJNHIOC()
	{
		if (IEFPCPICEKM == null)
		{
			return;
		}
		foreach (Animator item in IEFPCPICEKM)
		{
			if (item != null)
			{
				item.Update(item.GetCurrentAnimatorStateInfo(0).length);
			}
		}
	}

	public void FJCKNDEFDKB(bool KMNHBLOOCJD = true)
	{
		if (!LKACAAALLGO)
		{
			return;
		}
		if (DEPDHNIBCJB != null && !DEPDHNIBCJB.LLLONELJNAG)
		{
			DEPDHNIBCJB.OFCHJEBIIKP();
			if (GICPCKJGGMF == null)
			{
				EANLGNOHIBE.SetActive(value: false);
			}
			else
			{
				EGBBAIJPPBN();
			}
		}
		DEPDHNIBCJB = null;
		FAFDHOKMGEM(ECACABAAFDJ: true, KMNHBLOOCJD);
		if (!KMNHBLOOCJD)
		{
			MIOIAJNHIOC();
		}
	}

	private void EGBBAIJPPBN()
	{
		foreach (Animator item in IEFPCPICEKM)
		{
			if (LEKPCBNDJFK && item != null)
			{
				item.Rebind();
			}
		}
		foreach (Button item2 in PMNLLIPDMBG)
		{
			if (!(item2.animator == null))
			{
				if (!item2.IsInteractable())
				{
					item2.animator.NPLHKJDDACM(item2.animationTriggers.disabledTrigger, BOAGOHBBDAA: false);
				}
				else
				{
					item2.animator.NPLHKJDDACM(item2.animationTriggers.normalTrigger, BOAGOHBBDAA: false);
				}
			}
		}
	}

	public void LDNBEOPGFEJ()
	{
		AniTime[] componentsInChildren = EANLGNOHIBE.GetComponentsInChildren<AniTime>();
		Animator[] componentsInChildren2 = EANLGNOHIBE.GetComponentsInChildren<Animator>();
		IEFPCPICEKM = new List<Animator>(componentsInChildren2.Length);
		Animator[] array = componentsInChildren2;
		foreach (Animator animator in array)
		{
			if (animator.GOAJKKDBDLI(JFDGPGHLCKL))
			{
				IEFPCPICEKM.Add(animator);
			}
		}
		if (componentsInChildren != null && componentsInChildren.Length != 0)
		{
			AniTime[] array2 = componentsInChildren;
			foreach (AniTime aniTime in array2)
			{
				if (BKMHLPOANJK < aniTime.m_FadeOutTime)
				{
					BKMHLPOANJK = aniTime.m_FadeOutTime;
				}
			}
		}
		if (IEFPCPICEKM.Count == 0 && LDEJEPLDEOG)
		{
			BKMHLPOANJK = 0f;
		}
		LKACAAALLGO = EANLGNOHIBE != null;
		Button[] componentsInChildren3 = EANLGNOHIBE.GetComponentsInChildren<Button>();
		PMNLLIPDMBG = new List<Button>();
		Button[] array3 = componentsInChildren3;
		foreach (Button button in array3)
		{
			if (button.transition == Selectable.Transition.Animation)
			{
				PMNLLIPDMBG.Add(button);
			}
		}
	}

	private void IGBJEECECJE(object BPNAMLNEDMJ)
	{
		if (LKACAAALLGO)
		{
			FAFDHOKMGEM(ECACABAAFDJ: false);
		}
		DEPDHNIBCJB = null;
	}

	[MethodImpl((MethodImplOptions)256)]
	private void FAFDHOKMGEM(bool ECACABAAFDJ, bool BJOHBFDONAO = true)
	{
		if (EANLGNOHIBE == null)
		{
			return;
		}
		if (GICPCKJGGMF == null)
		{
			EANLGNOHIBE.SetActive(ECACABAAFDJ);
			if (ECACABAAFDJ & BJOHBFDONAO)
			{
				EGBBAIJPPBN();
			}
			return;
		}
		if (ECACABAAFDJ && !EANLGNOHIBE.activeSelf)
		{
			EANLGNOHIBE.SetActive(value: true);
		}
		if (KKBKCJDHNJN)
		{
			if (GICPCKJGGMF.enabled != ECACABAAFDJ)
			{
				GICPCKJGGMF.enabled = ECACABAAFDJ;
				if (ECACABAAFDJ)
				{
					EGBBAIJPPBN();
				}
			}
		}
		else if (ECACABAAFDJ)
		{
			EANLGNOHIBE.transform.localPosition = CCOEBBGIBBA;
		}
		else
		{
			EANLGNOHIBE.transform.localPosition = MDNLNCAMBIL;
		}
	}

	public void AKPGFBCHOBE(bool GJNONNLBMBE = false)
	{
		if ((BKMHLPOANJK < Mathf.Epsilon) | GJNONNLBMBE)
		{
			FAFDHOKMGEM(ECACABAAFDJ: false);
		}
		else
		{
			if (DEPDHNIBCJB != null && !DEPDHNIBCJB.LLLONELJNAG)
			{
				return;
			}
			foreach (Animator item in IEFPCPICEKM)
			{
				if (item != null)
				{
					item.NPLHKJDDACM(JFDGPGHLCKL, BOAGOHBBDAA: false);
				}
			}
			DEPDHNIBCJB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(BKMHLPOANJK, IGBJEECECJE);
		}
	}
}

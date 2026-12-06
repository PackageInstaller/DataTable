using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class IBPODOFHMKP : global::PHFIDOOFFHI<Selectable>
{
	public override Selectable CBNKHOOLFGH(Selectable IEELGIJIDAL, EBBDKPOGBDM LOILLEENKPO = null)
	{
		if (IEELGIJIDAL.navigation.mode == Navigation.Mode.Explicit)
		{
			return IEELGIJIDAL.navigation.selectOnLeft;
		}
		if ((IEELGIJIDAL.navigation.mode & Navigation.Mode.Vertical) != 0)
		{
			if ((IEELGIJIDAL.navigation.mode & Navigation.Mode.Explicit) != 0 && CIOHBKBLNPK(IEELGIJIDAL.navigation.selectOnLeft))
			{
				return IEELGIJIDAL.navigation.selectOnLeft;
			}
			return JICBBPKPFFC(IEELGIJIDAL, IEELGIJIDAL.transform.rotation * Vector3.left, LOILLEENKPO);
		}
		return null;
	}

	public override Selectable JICBBPKPFFC(Selectable IEELGIJIDAL, Vector3 ACCPPFCJFKG, EBBDKPOGBDM LOILLEENKPO = null)
	{
		ACCPPFCJFKG = ACCPPFCJFKG.normalized;
		Vector3 vector = Quaternion.Inverse(IEELGIJIDAL.transform.rotation) * ACCPPFCJFKG;
		Vector3 vector2 = IEELGIJIDAL.transform.TransformPoint(global::PHFIDOOFFHI<Selectable>.HPHANFBAIKM(IEELGIJIDAL.transform as RectTransform, vector));
		float num = float.NegativeInfinity;
		Selectable result = null;
		for (int i = 0; i < Selectable.allSelectableCount; i++)
		{
			Selectable selectable = HOKJLPADDBM.LJONJKIOOFP.DLHNFMKFHBC()[i];
			if (selectable == IEELGIJIDAL || !selectable.BAJNGKONOKI() || selectable.navigation.mode == Navigation.Mode.None || (LOILLEENKPO != null && !LOILLEENKPO(selectable)))
			{
				continue;
			}
			RectTransform rectTransform = selectable.transform as RectTransform;
			Vector3 position = ((rectTransform != null) ? ((Vector3)rectTransform.rect.center) : Vector3.zero);
			Vector3 rhs = selectable.transform.TransformPoint(position) - vector2;
			float num2 = Vector3.Dot(ACCPPFCJFKG, rhs);
			if (!(num2 <= 0f))
			{
				float num3 = num2 / rhs.sqrMagnitude;
				if (num3 > num)
				{
					num = num3;
					result = selectable;
				}
			}
		}
		return result;
	}

	public override void IGHBHNGFACP(Selectable IEELGIJIDAL)
	{
		if (!(IEELGIJIDAL == null) && GamepadInputModule.LKCODMINMBB == BPJEGEMLOPH.SimulateSelectable)
		{
			if (IEELGIJIDAL.enabled)
			{
				IEELGIJIDAL.OnPointerExit(HOKJLPADDBM.GBJOEDOMCAO());
			}
			else if (IEELGIJIDAL is GFButton gFButton)
			{
				gFButton.MKMPBNJLFBB(BBIDFCCAKMM: false);
			}
			else
			{
				IEELGIJIDAL.OnPointerExit(HOKJLPADDBM.GBJOEDOMCAO());
			}
		}
	}

	public override Selectable MEJOJOBEFIF(Selectable IEELGIJIDAL, EBBDKPOGBDM LOILLEENKPO = null)
	{
		if (IEELGIJIDAL.navigation.mode == Navigation.Mode.Explicit)
		{
			return IEELGIJIDAL.navigation.selectOnDown;
		}
		if ((IEELGIJIDAL.navigation.mode & Navigation.Mode.Vertical) != 0)
		{
			if ((IEELGIJIDAL.navigation.mode & Navigation.Mode.Explicit) != 0 && CIOHBKBLNPK(IEELGIJIDAL.navigation.selectOnDown))
			{
				return IEELGIJIDAL.navigation.selectOnDown;
			}
			return JICBBPKPFFC(IEELGIJIDAL, IEELGIJIDAL.transform.rotation * Vector3.down, LOILLEENKPO);
		}
		return null;
	}

	public override void MADLFDAGOMO(Selectable IEELGIJIDAL)
	{
		if (IEELGIJIDAL is GFButton gFButton)
		{
			gFButton.MADLFDAGOMO(HOKJLPADDBM.GBJOEDOMCAO());
		}
		else if (IEELGIJIDAL is Toggle toggle)
		{
			if (IEELGIJIDAL is GFToggle)
			{
				toggle.OnPointerClick(HOKJLPADDBM.GBJOEDOMCAO());
			}
			else
			{
				toggle.OnSubmit(HOKJLPADDBM.GBJOEDOMCAO());
			}
		}
		else if (IEELGIJIDAL is InputField inputField)
		{
			PointerEventData pointerEventData = HOKJLPADDBM.GBJOEDOMCAO();
			pointerEventData.button = PointerEventData.InputButton.Left;
			inputField.OnPointerDown(pointerEventData);
			inputField.ActivateInputField();
			inputField.Select();
			inputField.ForceLabelUpdate();
		}
		else if (IEELGIJIDAL is ISubmitHandler submitHandler)
		{
			submitHandler.OnSubmit(HOKJLPADDBM.GBJOEDOMCAO());
		}
		else if (IEELGIJIDAL is IPointerClickHandler pointerClickHandler)
		{
			pointerClickHandler.OnPointerClick(HOKJLPADDBM.GBJOEDOMCAO());
		}
		else
		{
			IEELGIJIDAL.OnPointerDown(HOKJLPADDBM.GBJOEDOMCAO());
		}
	}

	public override Selectable OHHCJBMNMNM(Selectable IEELGIJIDAL, EBBDKPOGBDM LOILLEENKPO = null)
	{
		if (IEELGIJIDAL.navigation.mode == Navigation.Mode.Explicit)
		{
			return IEELGIJIDAL.navigation.selectOnUp;
		}
		if ((IEELGIJIDAL.navigation.mode & Navigation.Mode.Vertical) != 0)
		{
			if ((IEELGIJIDAL.navigation.mode & Navigation.Mode.Explicit) != 0 && CIOHBKBLNPK(IEELGIJIDAL.navigation.selectOnUp))
			{
				return IEELGIJIDAL.navigation.selectOnUp;
			}
			return JICBBPKPFFC(IEELGIJIDAL, IEELGIJIDAL.transform.rotation * Vector3.up, LOILLEENKPO);
		}
		return null;
	}

	public override bool IFGBNHPDIAO(Selectable IEELGIJIDAL)
	{
		return IEELGIJIDAL.navigation.mode == Navigation.Mode.Explicit;
	}

	private static bool FCFOCKKOFFP(Selectable DPGOLINEFNJ)
	{
		if (HOKJLPADDBM.FBOEBPJGJEM)
		{
			return DPGOLINEFNJ.transition == Selectable.Transition.Animation;
		}
		return false;
	}

	public override NavigableGridBase OJIFOKNDGKL(Selectable IEELGIJIDAL)
	{
		return IEELGIJIDAL.transform.GetComponentInParent<NavigableGridBase>();
	}

	public override Selectable KDDFAMFAILM(Selectable IEELGIJIDAL, EBBDKPOGBDM LOILLEENKPO = null)
	{
		if (IEELGIJIDAL.navigation.mode == Navigation.Mode.Explicit)
		{
			return IEELGIJIDAL.navigation.selectOnRight;
		}
		if ((IEELGIJIDAL.navigation.mode & Navigation.Mode.Vertical) != 0)
		{
			if ((IEELGIJIDAL.navigation.mode & Navigation.Mode.Explicit) != 0 && CIOHBKBLNPK(IEELGIJIDAL.navigation.selectOnRight))
			{
				return IEELGIJIDAL.navigation.selectOnRight;
			}
			return JICBBPKPFFC(IEELGIJIDAL, IEELGIJIDAL.transform.rotation * Vector3.right, LOILLEENKPO);
		}
		return null;
	}

	private bool CIOHBKBLNPK(Selectable DPGOLINEFNJ, EBBDKPOGBDM LOILLEENKPO = null)
	{
		if (DPGOLINEFNJ == null)
		{
			return false;
		}
		if (!DPGOLINEFNJ.BAJNGKONOKI() || DPGOLINEFNJ.navigation.mode == Navigation.Mode.None)
		{
			return false;
		}
		if (LOILLEENKPO != null && !LOILLEENKPO(DPGOLINEFNJ))
		{
			return false;
		}
		return true;
	}

	public override bool BAJNGKONOKI(Selectable IEELGIJIDAL)
	{
		if (JMPMDLNJKKJ(IEELGIJIDAL))
		{
			return IEELGIJIDAL.navigation.mode != Navigation.Mode.None;
		}
		return false;
	}

	public override void MLOGMAKDOEA(Selectable IEELGIJIDAL)
	{
		if (GamepadInputModule.LKCODMINMBB == BPJEGEMLOPH.SimulateCursor)
		{
			ClickResponseComponent componentInChildren = IEELGIJIDAL.transform.GetComponentInChildren<ClickResponseComponent>(includeInactive: true);
			if (componentInChildren != null)
			{
				HOKJLPADDBM.EMDDJJHHCEM(HOKJLPADDBM.NIKHJKOPHEJ.WorldToScreenPoint(componentInChildren.transform.position));
				return;
			}
			RectTransform rectTransform = IEELGIJIDAL.transform as RectTransform;
			if ((bool)rectTransform)
			{
				HOKJLPADDBM.EMDDJJHHCEM(HOKJLPADDBM.NIKHJKOPHEJ.WorldToScreenPoint(HHOCJFLHOLM.CMNGLGKFGCG(rectTransform)));
			}
		}
		else if (IEELGIJIDAL.enabled)
		{
			PointerEventData eventData = HOKJLPADDBM.GBJOEDOMCAO();
			IEELGIJIDAL.OnPointerEnter(eventData);
		}
		else if (IEELGIJIDAL is GFButton gFButton)
		{
			gFButton.MKMPBNJLFBB(BBIDFCCAKMM: true);
		}
		else
		{
			PointerEventData eventData2 = HOKJLPADDBM.GBJOEDOMCAO();
			IEELGIJIDAL.OnPointerEnter(eventData2);
		}
	}

	public override bool JMPMDLNJKKJ(Selectable IEELGIJIDAL)
	{
		return IEELGIJIDAL.IsActive();
	}

	public override Graphic GPKBLIIDJNC(Selectable IEELGIJIDAL)
	{
		if (IEELGIJIDAL == null)
		{
			return null;
		}
		if (IEELGIJIDAL.targetGraphic != null)
		{
			return IEELGIJIDAL.targetGraphic;
		}
		return IEELGIJIDAL.GetComponentInChildren<Graphic>();
	}
}

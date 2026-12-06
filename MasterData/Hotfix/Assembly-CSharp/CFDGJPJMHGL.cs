using System.Collections.Generic;
using DarkSpace;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CFDGJPJMHGL
{
	public static bool OLCCEBBHMFP(Vector2 OPADFCOKLIM, int MOOIAKONNFG, GraphicRaycaster ILEIMGNMGCK, LDDPMEJCKEG BEPJBEFEPJG, ref List<RaycastResult> JNPKKNPHAOK, ref RaycastHit[] FAGPDKMAFEB, out NBMHLPPGPAM.LNIPJBKNPOM MCDILAKLOIG)
	{
		bool result = false;
		MCDILAKLOIG = null;
		JNPKKNPHAOK.Clear();
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = OPADFCOKLIM;
		if (ILEIMGNMGCK != null)
		{
			ILEIMGNMGCK.Raycast(pointerEventData, JNPKKNPHAOK);
			if (JNPKKNPHAOK.Count > 0)
			{
				foreach (RaycastResult item in JNPKKNPHAOK)
				{
					if (item.gameObject.GetComponent<ClickResponseComponent>() != null)
					{
						return result;
					}
				}
			}
		}
		Ray ray = NKKIJGDCLGA.NKAPEHMHMDB.ScreenPointToRay(Input.mousePosition);
		int num = Physics.RaycastNonAlloc(ray, FAGPDKMAFEB, 100f, MOOIAKONNFG);
		float num2 = float.MaxValue;
		for (int i = 0; i < num; i++)
		{
			RaycastHit raycastHit = FAGPDKMAFEB[i];
			NBMHLPPGPAM.LNIPJBKNPOM component = raycastHit.collider.transform.GetComponent<NBMHLPPGPAM.LNIPJBKNPOM>();
			if (component.JAKIDGJEENN(BEPJBEFEPJG))
			{
				float num3 = Vector3.SqrMagnitude(ray.origin - raycastHit.point);
				if (num2 > num3)
				{
					num2 = num3;
					MCDILAKLOIG = component;
					result = true;
				}
			}
		}
		return result;
	}

	public CFDGJPJMHGL()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static bool AHLECPNCFJJ(Vector2 OPADFCOKLIM, int MOOIAKONNFG, GraphicRaycaster ILEIMGNMGCK, ref List<RaycastResult> JNPKKNPHAOK, out DzEntityMono DKCCIKDMMLJ)
	{
		DKCCIKDMMLJ = null;
		JNPKKNPHAOK.Clear();
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = OPADFCOKLIM;
		if (ILEIMGNMGCK != null)
		{
			ILEIMGNMGCK.Raycast(pointerEventData, JNPKKNPHAOK);
			if (JNPKKNPHAOK.Count > 0)
			{
				foreach (RaycastResult item in JNPKKNPHAOK)
				{
					if (item.gameObject.GetComponent<ClickResponseComponent>() != null)
					{
						return false;
					}
				}
			}
		}
		if (Physics.Raycast(NKKIJGDCLGA.NKAPEHMHMDB.ScreenPointToRay(Input.mousePosition), out var hitInfo, 100f, MOOIAKONNFG))
		{
			DKCCIKDMMLJ = hitInfo.collider.transform.parent.GetComponent<DzEntityMono>();
			if (DKCCIKDMMLJ != null)
			{
				return true;
			}
		}
		return false;
	}
}

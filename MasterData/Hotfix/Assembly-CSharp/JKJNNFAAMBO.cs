using UnityEngine;
using UnityEngine.UI;

public class JKJNNFAAMBO
{
	public GameObject IGEKHBAALOP;

	public RectTransform CIKOMNEDFOD;

	public Text AGMHAEHFNFB;

	public Image CCPLPOLKEIL;

	public RectTransform LALDKNKNJEA;

	public JKJNNFAAMBO()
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

	public virtual bool EMFPPBHFCIN(Vector2 ENACNMMAJHA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void IHFGDHGIMHD(GameObject MPKNKOHEBDC)
	{
		IGEKHBAALOP.gameObject.SetActive(value: true);
	}

	public virtual void GGMBBFPLMHH()
	{
		AGMHAEHFNFB.text = string.Empty;
	}

	public virtual void HMNPJGGCJKO(GameObject MPKNKOHEBDC)
	{
		IGEKHBAALOP.gameObject.SetActive(value: false);
	}

	public virtual void LAEFAGMFMJP(Vector2 ENACNMMAJHA)
	{
	}

	public void CDGBJPIFIIN(RectTransform FCCAIMEGIKH)
	{
		CIKOMNEDFOD = FCCAIMEGIKH;
	}

	public virtual void LPGHBBNLIFA(GameObject NDENGPPDCPL, object NEEBPPIPBBP)
	{
		if (NDENGPPDCPL == null)
		{
			Debug.LogError("Tips预设为空！");
			return;
		}
		IGEKHBAALOP = NDENGPPDCPL;
		IGEKHBAALOP.transform.SetParent(CIKOMNEDFOD);
		AGMHAEHFNFB = NDENGPPDCPL.transform.Find("Text").GetComponent<Text>();
		CCPLPOLKEIL = NDENGPPDCPL.GetComponent<Image>();
		LALDKNKNJEA = NDENGPPDCPL.GetComponent<RectTransform>();
		if (CIKOMNEDFOD.gameObject.GetComponent<EventTriggerListener>() != null)
		{
			CIKOMNEDFOD.gameObject.GetComponent<EventTriggerListener>().onDown = IHFGDHGIMHD;
			CIKOMNEDFOD.gameObject.GetComponent<EventTriggerListener>().onUp = HMNPJGGCJKO;
		}
		else
		{
			EventTriggerListener.GMBACJEEACH(CIKOMNEDFOD.gameObject).onDown = IHFGDHGIMHD;
			EventTriggerListener.GMBACJEEACH(CIKOMNEDFOD.gameObject).onUp = HMNPJGGCJKO;
		}
		GGMBBFPLMHH();
		HMNPJGGCJKO(null);
	}
}

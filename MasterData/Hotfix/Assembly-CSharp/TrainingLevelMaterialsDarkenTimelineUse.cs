using System;
using TrainingMaterialSet;
using UnityEngine;

public class TrainingLevelMaterialsDarkenTimelineUse : MonoBehaviour
{
	public bool enableChange;

	[Range(0f, 5f)]
	public float lerp;

	private TrainingLevelMaterialsDarken HGIOPFFBJPD;

	private void Update()
	{
		IPOBLLIMGPJ();
		if (HGIOPFFBJPD != null && Math.Abs(lerp - HGIOPFFBJPD.lerp) > 0.001f)
		{
			HGIOPFFBJPD.lerp = Mathf.Clamp01(lerp);
			HGIOPFFBJPD.MHNKOHJPJHE();
		}
	}

	private void Start()
	{
		IPOBLLIMGPJ();
	}

	public TrainingLevelMaterialsDarkenTimelineUse()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void IPOBLLIMGPJ()
	{
		if (HGIOPFFBJPD == null)
		{
			GameObject gameObject = GameObject.Find("_ArtNode");
			if ((bool)gameObject)
			{
				HGIOPFFBJPD = gameObject.GetComponent<TrainingLevelMaterialsDarken>();
			}
		}
	}

	public void MGCNEONMHEN()
	{
		if (HGIOPFFBJPD != null)
		{
			lerp = 0f;
			HGIOPFFBJPD.lerp = 0f;
			HGIOPFFBJPD.MHNKOHJPJHE();
		}
	}
}

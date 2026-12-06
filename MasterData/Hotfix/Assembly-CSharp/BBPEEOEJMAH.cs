using AVG3D.Common;
using AVG3DSystem;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class BBPEEOEJMAH : MHBKGGJEDMD
{
	private AVG3DCommand_CameraDepthOfField FMNFIFNJAIH;

	private float DELPHAGNFMK;

	private float AOLIBHCPIKL;

	private float LPEMKPECLGF;

	public BBPEEOEJMAH(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			FMNFIFNJAIH = KILDIENPFIK as AVG3DCommand_CameraDepthOfField;
			DELPHAGNFMK = FMNFIFNJAIH.focusDistance;
			AOLIBHCPIKL = FMNFIFNJAIH.focalLength;
			LPEMKPECLGF = FMNFIFNJAIH.aperture;
		}
	}

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		GameObject gameObject = GameObject.Find("_LightSetting/_PostEffect");
		if (!(gameObject == null))
		{
			Volume component = gameObject.GetComponent<Volume>();
			if (!(component == null) && component.profile.TryGet<DepthOfField>(out var component2))
			{
				component2.active = true;
				component2.mode.Override(DepthOfFieldMode.Bokeh);
				component2.focusDistance.Override(DELPHAGNFMK);
				component2.focalLength.Override(AOLIBHCPIKL);
				component2.aperture.Override(LPEMKPECLGF);
			}
		}
	}

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0004: Stack underflow*/^ 5;
		/*Error near IL_0004: Not a type handle*/;
	}
}

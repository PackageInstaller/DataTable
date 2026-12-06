using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace PostEffectAnimationNameSpace;

[ExecuteInEditMode]
[RequireComponent(typeof(Volume))]
[AddComponentMenu("PostEffectAnimation/ComicRadialLineAnimation")]
public class ComicRadialLineAnimation : MonoBehaviour
{
	private Volume NGIIIJKBPKB;

	private ComicRadialLine GFDKNOCMFDN;

	[SerializeField]
	public ComicRadialLineSetting comicRadialLineSetting;

	public ComicRadialLineAnimation()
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

	private void CFADBJHHBDK()
	{
		if ((bool)GFDKNOCMFDN && comicRadialLineSetting.isActive.value)
		{
			GFDKNOCMFDN.active = comicRadialLineSetting.isActive.value;
			GFDKNOCMFDN.centerU.Override(comicRadialLineSetting.centerU);
			GFDKNOCMFDN.centerV.Override(comicRadialLineSetting.centerV);
			GFDKNOCMFDN.lineTilingU.Override(comicRadialLineSetting.lineTilingU);
			GFDKNOCMFDN.lineTilingV.Override(comicRadialLineSetting.lineTilingV);
			GFDKNOCMFDN.lineUVScale.Override(comicRadialLineSetting.lineUVScale);
			GFDKNOCMFDN.lineFalloff.Override(comicRadialLineSetting.lineFalloff);
			GFDKNOCMFDN.lineColorScale.Override(comicRadialLineSetting.lineColorScale);
			GFDKNOCMFDN.LineIntensity.Override(comicRadialLineSetting.LineIntensity);
			GFDKNOCMFDN.DesaturateMin.Override(comicRadialLineSetting.DesaturateMin);
			GFDKNOCMFDN.DesaturateMax.Override(comicRadialLineSetting.DesaturateMax);
			GFDKNOCMFDN.DesaturateIntensity.Override(comicRadialLineSetting.DesaturateIntensity);
			if (comicRadialLineSetting.color1.isEnabled)
			{
				GFDKNOCMFDN.color1.Override(comicRadialLineSetting.color1.value);
			}
			if (comicRadialLineSetting.color2.isEnabled)
			{
				GFDKNOCMFDN.color2.Override(comicRadialLineSetting.color2.value);
			}
		}
	}

	private void Update()
	{
		CFADBJHHBDK();
	}

	private void OnEnable()
	{
		NGIIIJKBPKB = GetComponent<Volume>();
		if (Application.isPlaying)
		{
			NGIIIJKBPKB.profile.TryGet<ComicRadialLine>(out GFDKNOCMFDN);
		}
		else
		{
			NGIIIJKBPKB.sharedProfile.TryGet<ComicRadialLine>(out GFDKNOCMFDN);
		}
	}
}

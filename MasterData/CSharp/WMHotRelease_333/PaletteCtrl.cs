using Game.Render.PostProcessing;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class PaletteCtrl : HotBehaviour
{
	private CustomColorGrading _colorGrading;

	private Color darkYellow = new Color(1f, 0.95f, 0.38f);

	public void SetPalleteType(PaletteType type)
	{
		if (_colorGrading == null)
		{
			PostProcessProfile profile = UIRootCtrl.inst.uiCamera.GetComponent<PostProcessVolume>().profile;
			_colorGrading = profile.GetSetting<CustomColorGrading>();
			if (_colorGrading == null)
			{
				_colorGrading = profile.AddSettings<CustomColorGrading>();
				_colorGrading.Brightness.overrideState = true;
				_colorGrading.TintColor.overrideState = true;
				_colorGrading.Contrast.overrideState = true;
				_colorGrading.Saturation.overrideState = true;
			}
		}
		switch (type)
		{
		case PaletteType.GrayAndDrak:
			SetGrayAndDrak();
			break;
		case PaletteType.GrayOnly:
			SetGrayOnly();
			break;
		case PaletteType.GrayAndYellow:
			SetGrayAndYellow();
			break;
		default:
			Close();
			break;
		}
	}

	public void Close()
	{
		if (_colorGrading != null)
		{
			_colorGrading.enabled.value = false;
		}
	}

	private void SetGrayOnly()
	{
		_colorGrading.enabled.value = true;
		_colorGrading.Brightness.value = 1f;
		_colorGrading.Saturation.value = 0f;
		_colorGrading.Contrast.value = 1f;
		_colorGrading.TintColor.value = Color.white;
	}

	private void SetGrayAndDrak()
	{
		_colorGrading.enabled.value = true;
		_colorGrading.Brightness.value = 0.6f;
		_colorGrading.Saturation.value = 0f;
		_colorGrading.Contrast.value = 1f;
		_colorGrading.TintColor.value = Color.white;
	}

	private void SetGrayAndYellow()
	{
		_colorGrading.enabled.value = true;
		_colorGrading.Brightness.value = 1f;
		_colorGrading.Saturation.value = 0f;
		_colorGrading.Contrast.value = 1f;
		_colorGrading.TintColor.value = darkYellow;
	}
}

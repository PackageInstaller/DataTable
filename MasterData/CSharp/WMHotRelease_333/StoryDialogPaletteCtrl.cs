using UiParticles;
using UnityEngine;
using UnityEngine.UI;

public class StoryDialogPaletteCtrl : HotBehaviour
{
	private RawImage _leftRole;

	private RawImage _midRole;

	private RawImage _rightRole;

	private RawImage _bg;

	private PaletteType _lastPaletteType;

	private bool _isFirstPalette;

	private global::UiParticles.UiParticles[] _lastUiParticles;

	private Color darkYellow = new Color(1f, 0.95f, 0.38f);

	public void SetEffectPaletteType(PaletteType type, global::UiParticles.UiParticles[] uiParticles)
	{
		if (_lastPaletteType == type)
		{
			return;
		}
		if (type != PaletteType.None)
		{
			for (int i = 0; i < uiParticles.Length; i++)
			{
				Material material = ((!_isFirstPalette) ? uiParticles[i].material : new Material(uiParticles[i].material));
				uiParticles[i].material = material;
				SetMaterialParams(material, type);
			}
			_isFirstPalette = false;
		}
		else
		{
			for (int j = 0; j < uiParticles.Length; j++)
			{
				DisablePalette(uiParticles[j].material);
			}
		}
		_lastPaletteType = type;
		_lastUiParticles = uiParticles;
	}

	public void Init(RawImage bg, RawImage leftRole, RawImage midRole, RawImage rightRole)
	{
		_bg = bg;
		Material material = (bg.material = new Material(bg.material));
		material.SetFloat("_DistortionStrength", 0f);
		_leftRole = leftRole;
		_midRole = midRole;
		_rightRole = rightRole;
	}

	public void SetBGPaletteType(PaletteType type)
	{
		if ((bool)_bg)
		{
			SetMaterialParams(_bg.material, type);
		}
	}

	public void SetRolePaletteType(PaletteType type)
	{
		SetRoleMatParam(_leftRole, type);
		SetRoleMatParam(_midRole, type);
		SetRoleMatParam(_rightRole, type);
	}

	private void SetRoleMatParam(RawImage role, PaletteType type)
	{
		if ((bool)role)
		{
			if (role.material.name == "Default UI Material")
			{
				Material material = new Material(WMResources.Load<Shader>("Shaders/P05/UI/UIPalette.shader"));
				role.material = material;
			}
			SetMaterialParams(role.material, type);
		}
	}

	public void ResetEffectRecord()
	{
		_lastPaletteType = PaletteType.None;
		_isFirstPalette = true;
	}

	public void DisablePalette(Material mat)
	{
		mat.DisableKeyword("_COLOR_MAP");
	}

	public void CloseAll()
	{
		if ((bool)_bg)
		{
			DisablePalette(_bg.material);
		}
		if ((bool)_leftRole)
		{
			DisablePalette(_leftRole.material);
		}
		if ((bool)_midRole)
		{
			DisablePalette(_midRole.material);
		}
		if ((bool)_rightRole)
		{
			DisablePalette(_rightRole.material);
		}
	}

	private void SetMaterialParams(Material mat, PaletteType type)
	{
		switch (type)
		{
		case PaletteType.GrayAndDrak:
			SetGrayAndDrak(mat);
			break;
		case PaletteType.GrayOnly:
			SetGrayOnly(mat);
			break;
		case PaletteType.GrayAndYellow:
			SetGrayAndYellow(mat);
			break;
		default:
			DisablePalette(mat);
			break;
		}
	}

	private void SetGrayOnly(Material mat)
	{
		mat.SetFloat("_CM_Brightness", 1f);
		mat.SetFloat("_CM_Saturation", 0f);
		mat.SetFloat("_CM_Contrast", 1f);
		mat.SetColor("_CM_Tint", Color.white);
		mat.EnableKeyword("_COLOR_MAP");
	}

	private void SetGrayAndDrak(Material mat)
	{
		mat.SetFloat("_CM_Brightness", 0.6f);
		mat.SetFloat("_CM_Saturation", 0f);
		mat.SetFloat("_CM_Contrast", 1f);
		mat.SetColor("_CM_Tint", Color.white);
		mat.EnableKeyword("_COLOR_MAP");
	}

	private void SetGrayAndYellow(Material mat)
	{
		mat.SetFloat("_CM_Brightness", 1f);
		mat.SetFloat("_CM_Saturation", 0f);
		mat.SetFloat("_CM_Contrast", 1f);
		mat.SetColor("_CM_Tint", darkYellow);
		mat.EnableKeyword("_COLOR_MAP");
	}
}

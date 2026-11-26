using System.Collections.Generic;
using Lens.Gameplay.Managers.CostumeChangeManager;
using UnityEngine;

[ExecuteInEditMode]
public class CharacterFakeLightDir : MonoBehaviour
{
	public enum EFakeLightMode
	{
		Add,
		Mul
	}

	public bool isGlobal = true;

	private bool oldGlobalSetting;

	public List<GameObject> characterList = new List<GameObject>();

	public Color lightColor = Color.black;

	public EFakeLightMode fakeLightMode;

	private EFakeLightMode lastFakeLightMode;

	private int _FakeLightDir = Shader.PropertyToID("_FakeLightDir");

	private int _FakeLightColor = Shader.PropertyToID("_FakeLightColor");

	private int _UseFakeLightDir = Shader.PropertyToID("_UseFakeLightDir");

	private int _UseFakeLightColor = Shader.PropertyToID("_UseFakeLightColor");

	private int _FakeLightMode = Shader.PropertyToID("_FakeLightMode");

	private void OnValidate()
	{
		if (fakeLightMode != lastFakeLightMode)
		{
			lastFakeLightMode = fakeLightMode;
			if (fakeLightMode == EFakeLightMode.Add)
			{
				lightColor = Color.black;
			}
			else
			{
				lightColor = Color.white;
			}
		}
	}

	private void OnEnable()
	{
		oldGlobalSetting = isGlobal;
	}

	private void LateUpdate()
	{
		SetFakeLight();
	}

	private void SetFakeLight()
	{
		if (oldGlobalSetting != isGlobal)
		{
			SetGlobalProperty(isGlobal);
			oldGlobalSetting = isGlobal;
		}
		else if (isGlobal)
		{
			SetGlobalProperty(enable: true);
		}
		else
		{
			SetCharacterFakeLight(flag: true);
		}
	}

	private void OnDisable()
	{
		SetGlobalProperty(enable: false);
		SetCharacterFakeLight(flag: false);
	}

	public void SetCharacterList(params GameObject[] characters)
	{
		characterList.Clear();
		characterList.AddRange(characters);
	}

	private void SetCharacterFakeLight(bool flag)
	{
		foreach (GameObject character in characterList)
		{
			if (!(character == null))
			{
				SetLocalFakeLight(character, flag);
			}
		}
	}

	private void SetLocalFakeLight(GameObject gameObject, bool flag)
	{
		BiologyAvatar component = gameObject.GetComponent<BiologyAvatar>();
		if (component == null)
		{
			return;
		}
		AvatarSerializeData data = component.data;
		if (data == null)
		{
			return;
		}
		foreach (AvatarPart value in data.part.avatarPartMap.Values)
		{
			if (value == null)
			{
				continue;
			}
			foreach (RendererData renderer in value.renderers)
			{
				if (flag)
				{
					SetLocalFakeLightOn(renderer);
				}
				else
				{
					SetLocalFakeLightOff(renderer);
				}
			}
		}
	}

	private void SetLocalFakeLightOn(RendererData rendererData)
	{
		if (rendererData != null)
		{
			rendererData.SetInt(_UseFakeLightDir, 1);
			rendererData.SetInt(_UseFakeLightColor, 1);
			rendererData.SetVector(_FakeLightDir, -transform.forward);
			rendererData.SetColor(_FakeLightColor, lightColor);
			rendererData.SetInt(_FakeLightMode, (int)fakeLightMode);
		}
	}

	private void SetLocalFakeLightOff(RendererData rendererData)
	{
		if (rendererData != null)
		{
			rendererData.SetInt(_UseFakeLightDir, 0);
			rendererData.SetInt(_UseFakeLightColor, 0);
		}
	}

	private void SetGlobalProperty(bool enable)
	{
		if (enable)
		{
			Shader.SetGlobalInt(_UseFakeLightDir, 1);
			Shader.SetGlobalInt(_UseFakeLightColor, 1);
			Shader.SetGlobalVector(_FakeLightDir, -transform.forward);
			Shader.SetGlobalColor(_FakeLightColor, lightColor);
			Shader.SetGlobalInt(_FakeLightMode, (int)fakeLightMode);
		}
		else
		{
			Shader.SetGlobalInt(_UseFakeLightDir, 0);
			Shader.SetGlobalInt(_UseFakeLightColor, 0);
		}
	}
}

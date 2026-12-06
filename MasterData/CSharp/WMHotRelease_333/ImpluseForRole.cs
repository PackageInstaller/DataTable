using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ImpluseForRole
{
	public enum ImpulseType
	{
		None,
		OnlyOpen,
		OnlyClose,
		Both
	}

	private const string MatPath = "Materials_UI/ImpluseForRoleV2";

	private Dictionary<RawImage, Material> _matRecord = new Dictionary<RawImage, Material>();

	private const float clipStartForRole = 0.5f;

	private const float clipStartForNoise = 0.5f;

	private const float clipEndForRole = 0f;

	private const float clipDuration = 0.5f;

	private const float noiseExtraDuration = 0.05f;

	public void AddImpluseForRole(RawImage img, GameObject noise, ImpulseType open)
	{
		if (_matRecord.ContainsKey(img))
		{
			ShowImpluseOpen(noise, _matRecord.get_Item(img), open);
			noise.SetActive(value: true);
			return;
		}
		Material material = (img.material = new Material(WMResources.Load<Material>("Materials_UI/ImpluseForRoleV2")));
		_matRecord.set_Item(img, material);
		RawImage component = noise.GetComponent<RawImage>();
		Material material3 = new Material(component.material);
		component.material = material3;
		noise.SetActive(value: true);
		ShowImpluseOpen(noise, material, open);
	}

	private void ShowImpluseOpen(GameObject noise, Material roleMat, ImpulseType open)
	{
		Material noiseMat = noise.GetComponent<RawImage>().material;
		float num = noiseMat.GetFloat("_Edge");
		if (open == ImpulseType.Both || open == ImpulseType.OnlyOpen)
		{
			noiseMat.SetFloat("_ClipWidth", 0.5f);
			float edgeWidth = noiseMat.GetFloat("_LightEdge");
			roleMat.SetFloat("_ClipWidth", 0.5f);
			roleMat.EnableKeyword("_DISTORTION");
			roleMat.DOFloat(0f, "_ClipWidth", 0.5f).OnComplete(() =>
			{
				roleMat.DisableKeyword("_DISTORTION");
			});
			noiseMat.DOFloat(num / 3f, "_ClipWidth", 0.5f).OnComplete(() =>
			{
				noiseMat.DOFloat(0f - edgeWidth, "_ClipWidth", 0.05f);
			});
		}
		else
		{
			noiseMat.SetFloat("_ClipWidth", num / 3f);
			roleMat.SetFloat("_ClipWidth", 0f);
		}
	}

	public void ShowImpluseClose(RawImage closeImg, GameObject noise)
	{
		Material noiseMat = noise.GetComponent<RawImage>().material;
		float num = noiseMat.GetFloat("_LightEdge");
		noiseMat.SetFloat("_ClipWidth", 0f - num);
		float num2 = noiseMat.GetFloat("_Edge");
		noiseMat.DOFloat(num2 / 3f, "_ClipWidth", 0.05f).OnComplete(() =>
		{
			noiseMat.DOFloat(0.5f, "_ClipWidth", 0.5f);
			Material roleMat = closeImg.material;
			roleMat.SetFloat("_ClipWidth", 0f);
			roleMat.EnableKeyword("_DISTORTION");
			roleMat.DOFloat(0.5f, "_ClipWidth", 0.5f).OnComplete(() =>
			{
				roleMat.DisableKeyword("_DISTORTION");
			});
		});
	}

	public void RemoveImpluse(RawImage img, GameObject noise)
	{
		if (_matRecord.ContainsKey(img))
		{
			Object.DestroyImmediate(_matRecord.get_Item(img));
			_matRecord.Remove(img);
			noise.SetActive(value: false);
		}
	}
}

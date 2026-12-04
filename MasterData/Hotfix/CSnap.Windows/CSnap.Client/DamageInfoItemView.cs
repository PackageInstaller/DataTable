using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class DamageInfoItemView : AUIItemView
{
	[SerializeField]
	public RectTransform rectTrans;

	[SerializeField]
	public Animation anim;

	[SerializeField]
	public UITextMeshPro text;

	[SerializeField]
	public Image icon;

	public void PlayAnim(string animName)
	{
		anim?.Play(animName);
	}

	public void SetDamageType(FCreateDamageTextInfo info)
	{
		if (info.IsZeroDamage)
		{
			text.SetText(45005uL);
			icon.gameObject.SetActive(value: false);
			ColorUtility.TryParseHtmlString("#c7e9ed", out var color);
			text.color = color;
			text.fontSize = 30f;
		}
		else if (info.IsLargeDistanceAttenuation)
		{
			text.SetText(45006uL);
			icon.gameObject.SetActive(value: false);
			ColorUtility.TryParseHtmlString("#c7e9ed", out var color2);
			text.color = color2;
			text.fontSize = 30f;
		}
		else if (info.IsLowFinalDamageMultiplier)
		{
			text.SetText(45007uL);
			icon.gameObject.SetActive(value: false);
			ColorUtility.TryParseHtmlString("#c7e9ed", out var color3);
			text.color = color3;
			text.fontSize = 30f;
		}
		else if (info.IsAbsorb)
		{
			text.SetText(45008uL);
			icon.gameObject.SetActive(value: false);
			ColorUtility.TryParseHtmlString("#c7e9ed", out var color4);
			text.color = color4;
			text.fontSize = 30f;
		}
		else if (info.IsCritical)
		{
			text.SetText(45001uL);
			UIUtils.SetImageAsync(809, icon);
			icon.gameObject.SetActive(value: true);
			ColorUtility.TryParseHtmlString("#ff5959", out var color5);
			text.color = color5;
			text.fontSize = 48f;
		}
		else if (info.HasArmorPiercing)
		{
			text.SetText(45002uL);
			UIUtils.SetImageAsync(810, icon);
			icon.gameObject.SetActive(value: true);
			ColorUtility.TryParseHtmlString("#ff5959", out var color6);
			text.color = color6;
			text.fontSize = 48f;
		}
		else if (info.IsPartBreak)
		{
			text.SetText(45000uL);
			UIUtils.SetImageAsync(808, icon);
			icon.gameObject.SetActive(value: false);
			ColorUtility.TryParseHtmlString("#ff5959", out var color7);
			text.color = color7;
			text.fontSize = 48f;
		}
		else if (info.IsDamageCorrectCoeHigh)
		{
			text.SetText(45003uL);
			icon.gameObject.SetActive(value: false);
			ColorUtility.TryParseHtmlString("#f2e279", out var color8);
			text.color = color8;
			text.fontSize = 40f;
		}
		else if (info.IsAlreadyPenetrated)
		{
			text.SetText(45004uL);
			icon.gameObject.SetActive(value: false);
			ColorUtility.TryParseHtmlString("#f2e279", out var color9);
			text.color = color9;
			text.fontSize = 40f;
		}
	}

	public void OnRelease()
	{
		gameObject.SetActive(value: false);
		rectTrans.localPosition = Vector3.zero;
		rectTrans.localRotation = Quaternion.identity;
		rectTrans.localScale = Vector3.one;
		anim?.Stop();
		text.text = string.Empty;
		text.rectTransform.localPosition = Vector3.zero;
		text.rectTransform.localRotation = Quaternion.identity;
		text.rectTransform.localScale = Vector3.one;
	}
}

using CSnap.Gameplay;
using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class DamageTextItemView : AUIItemView
{
	[SerializeField]
	public RectTransform rectTrans;

	[SerializeField]
	public Animation anim;

	[SerializeField]
	public UITextMeshPro text;

	[SerializeField]
	public Image icon;

	public Vector2 TextDeltaSize { get; private set; }

	public void PlayAnim(string animName)
	{
		anim.Play(animName);
	}

	public void SetDamage(int damageNum)
	{
		string text = IntToStringCache.ToStringCached(damageNum);
		this.text.SetText(text);
		TextDeltaSize = this.text.rectTransform.sizeDelta;
	}

	public void SetDamageType(EDamageTextType dmgType)
	{
		switch (dmgType)
		{
		case EDamageTextType.Critical:
		{
			icon.gameObject.SetActive(value: true);
			ColorUtility.TryParseHtmlString("#ff5959", out var color3);
			icon.color = color3;
			UIUtils.SetImageAsync(809, icon);
			text.color = color3;
			text.fontSize = 48f;
			break;
		}
		case EDamageTextType.HardState:
		{
			icon.gameObject.SetActive(value: false);
			ColorUtility.TryParseHtmlString("#f2e279", out var color2);
			text.color = color2;
			text.fontSize = 40f;
			break;
		}
		default:
		{
			icon.gameObject.SetActive(value: false);
			ColorUtility.TryParseHtmlString("#c7e9ed", out var color);
			text.color = color;
			text.fontSize = 30f;
			break;
		}
		}
	}

	public void OnRelease()
	{
		gameObject.SetActive(value: false);
		rectTrans.localPosition = Vector3.zero;
		rectTrans.localRotation = Quaternion.identity;
		rectTrans.localScale = Vector3.one;
		anim.Stop();
		text.text = string.Empty;
		TextDeltaSize = Vector2.zero;
		text.rectTransform.localPosition = Vector3.zero;
		text.rectTransform.localRotation = Quaternion.identity;
		text.rectTransform.localScale = Vector3.one;
	}
}

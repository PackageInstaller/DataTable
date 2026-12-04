using CSnap.Setting;
using UnityEngine;

namespace CSnap.Client;

public class UILimitLanguageText : UILanguageText
{
	public enum eLimitType
	{
		None,
		OnlyShowInTarge,
		OnlyHideInTarget
	}

	[Header("文本限制类型")]
	[SerializeField]
	private eLimitType limitType;

	[SerializeField]
	private string targetLan = "en";

	public override void SetText()
	{
		if (ShowOrHideTxt(RuntimeSetting<LocalizationSetting>.inst.languageSelectType) && LocalizationManager.Instance.TryGetLanguage(textId, out var value))
		{
			SetText(value);
		}
	}

	public bool ShowOrHideTxt(string curLan)
	{
		bool flag = true;
		switch (limitType)
		{
		case eLimitType.OnlyShowInTarge:
			flag = curLan.Equals(targetLan);
			break;
		case eLimitType.OnlyHideInTarget:
			flag = !curLan.Equals(targetLan);
			break;
		}
		if (flag)
		{
			transform.localScale = Vector3.one;
		}
		else
		{
			transform.localScale = Vector3.zero;
		}
		return flag;
	}
}

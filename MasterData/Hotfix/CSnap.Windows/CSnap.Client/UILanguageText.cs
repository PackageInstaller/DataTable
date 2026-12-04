using System;
using CSnap.Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class UILanguageText : UIComponentBase
{
	[Header("语言表ID")]
	public ulong textId;

	[Space(10f)]
	[Header("自动调整字体设置")]
	[SerializeField]
	private bool autoAdjustEnable;

	private float defaultFontSize;

	private float defaultMinFontSize;

	private float defaultMaxFontSize;

	private float defaultLineSpacing;

	private bool defaultAutoSizing;

	private int uiChineseEnglishFontSizeDifference;

	private int uiChineseRussianFontSizeDifference;

	private int uiChineseLineSpacingDifference;

	private int uiEnglishLineSpacingDifference;

	private int uiRussianLineSpacingDifference;

	private UITextMeshPro tmpTxt;

	private bool isInitialized;

	private Action _switchLanguageAction;

	public UILanguageText()
	{
		_switchLanguageAction = SwitchLanguage;
	}

	public override void Init()
	{
		if (textId == 0)
		{
			return;
		}
		SetText();
		if (autoAdjustEnable && TryGetComponent<UITextMeshPro>(out var component))
		{
			if (!isInitialized)
			{
				tmpTxt = component;
				defaultFontSize = tmpTxt.fontSize;
				defaultMinFontSize = tmpTxt.fontSizeMin;
				defaultMaxFontSize = tmpTxt.fontSizeMax;
				defaultLineSpacing = tmpTxt.lineSpacing;
				defaultAutoSizing = tmpTxt.enableAutoSizing;
				TbGameConst tbGameConst = PbConfigManager.GetTables().TbGameConst;
				uiChineseEnglishFontSizeDifference = tbGameConst.Get(10031).IntData;
				uiChineseRussianFontSizeDifference = tbGameConst.Get(10032).IntData;
				uiChineseLineSpacingDifference = tbGameConst.Get(10033).IntData;
				uiEnglishLineSpacingDifference = tbGameConst.Get(10034).IntData;
				uiRussianLineSpacingDifference = tbGameConst.Get(10035).IntData;
				isInitialized = true;
			}
			AdjustTextSettings();
		}
	}

	private void AdjustTextSettings()
	{
		float num = 0f;
		float num2 = 0f;
		switch (RuntimeSetting<LocalizationSetting>.inst.languageSelectType)
		{
		case "en":
			num = uiChineseEnglishFontSizeDifference;
			num2 = uiEnglishLineSpacingDifference;
			break;
		case "ru":
			num = uiChineseRussianFontSizeDifference;
			num2 = uiRussianLineSpacingDifference;
			break;
		}
		if (defaultAutoSizing)
		{
			tmpTxt.fontSizeMin = defaultMinFontSize + num;
			tmpTxt.fontSizeMax = defaultMaxFontSize + num;
		}
		else
		{
			tmpTxt.fontSize = defaultFontSize + num;
		}
		tmpTxt.lineSpacing = defaultLineSpacing + num2;
	}

	public virtual void SetText()
	{
		if (LocalizationManager.Instance.TryGetLanguage(textId, out var value))
		{
			SetText(value);
		}
	}

	public virtual void SetText(string txt)
	{
		Text component2;
		if (TryGetComponent<TextMeshProUGUI>(out var component))
		{
			component.text = txt;
		}
		else if (TryGetComponent<Text>(out component2))
		{
			component2.text = txt;
		}
	}

	public override void OnOpen()
	{
		Signals.Get<LanguageSwitchSignal>().AddListener(_switchLanguageAction);
		if (_window.IsLanguageDirty)
		{
			SwitchLanguage();
		}
	}

	public override void OnClose()
	{
		Signals.Get<LanguageSwitchSignal>().RemoveListener(_switchLanguageAction);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		Signals.Get<LanguageSwitchSignal>().RemoveListener(_switchLanguageAction);
	}

	public void SwitchLanguage()
	{
		Init();
	}

	public new void Refresh()
	{
		if (textId != 0)
		{
			SetText();
		}
	}
}

using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/ADV/UiMessageWindowTMP")]
public class AdvUguiMessageWindowTMP : AdvUguiMessageWindow
{
	public enum ShowType
	{
		Normal,
		CG
	}

	[SerializeField]
	private TextMeshProNovelText textPro;

	[SerializeField]
	private TextMeshProNovelText nameTextPro;

	[SerializeField]
	private ShowType showType;

	private UguiTextFadeTMP fadeTMP;

	public TextMeshProNovelText TextPro => textPro;

	public TextMeshProNovelText NameTextPro => nameTextPro;

	public override void OnInit(AdvMessageWindowManager windowManager)
	{
		if ((bool)TextPro)
		{
			defaultTextColor = TextPro.Color;
		}
		if ((bool)NameTextPro)
		{
			defaultNameTextColor = NameTextPro.Color;
		}
		Clear();
	}

	protected override void SkipFade(AdvPage page)
	{
		if (!TextPro)
		{
			return;
		}
		if (fadeTMP == null)
		{
			fadeTMP = TextPro.gameObject.GetComponent<UguiTextFadeTMP>();
		}
		if (fadeTMP != null && page.IsInputSendMessage())
		{
			TextPro.ClearDelay();
			TextPro.ForceUpdate();
			if ((bool)NameTextPro)
			{
				NameTextPro.ClearDelay();
				NameTextPro.ForceUpdate();
			}
			fadeTMP.HBBBCLOIDPP();
		}
	}

	protected override void Clear()
	{
		if ((bool)TextPro)
		{
			TextPro.Clear();
		}
		if ((bool)NameTextPro)
		{
			NameTextPro.Clear();
		}
		if ((bool)iconWaitInput)
		{
			iconWaitInput.SetActive(value: false);
		}
		if ((bool)iconBrPage)
		{
			iconBrPage.SetActive(value: false);
		}
		if (!gameObject.name.Equals(AdvMessageWindowManager.defaultWindowName) && rootChildren != null && rootChildren.activeInHierarchy)
		{
			rootChildren.GetComponent<UIFadeOutHelper>().NLDOADIGHNG(UIFadeOutHelper.FadeOut, () =>
			{
				rootChildren.SetActive(value: false);
			});
		}
		bottomObj?.SetActive(value: false);
		lastStatus = false;
		Engine.Page.OnEndText.RemoveListener(SkipFade);
	}

	public override void OnTextChanged(AdvMessageWindow window, float textFadeTime = 0f)
	{
		if ((bool)TextPro)
		{
			ShowType showType = this.showType;
			if (showType != ShowType.Normal && showType == ShowType.CG)
			{
				if ((bool)GameRoot.Instance)
				{
					if (string.IsNullOrEmpty(window.NameText))
					{
						TextPro.SetDelayNovelTextData(window.Text, textFadeTime);
					}
					else
					{
						DMKMMCGGAKC languageType = GameRoot.Instance.LanguageType;
						if ((uint)languageType <= 1u)
						{
							TextPro.SetDelayNovelTextData(new TextData(window.NameText + "：" + window.Text.OriginalText), textFadeTime);
						}
						else
						{
							TextPro.SetDelayNovelTextData(new TextData(window.NameText + ":" + window.Text.OriginalText), textFadeTime);
						}
					}
				}
			}
			else
			{
				TextPro.SetDelayNovelTextData(window.Text, textFadeTime);
			}
		}
		if ((bool)NameTextPro)
		{
			NameTextPro.SetDelayText((window.NameText == "###") ? "" : window.NameText, textFadeTime);
		}
		if ((bool)nameMask)
		{
			nameMask.SetActive(window.NameText == "###");
		}
		ReadColorMode readColorMode = base.readColorMode;
		if (readColorMode != ReadColorMode.None && readColorMode == ReadColorMode.Change)
		{
			if ((bool)TextPro)
			{
				TextPro.Color = (Engine.Page.CheckReadPage() ? readColor : defaultTextColor);
			}
			if ((bool)NameTextPro)
			{
				NameTextPro.Color = (Engine.Page.CheckReadPage() ? readColor : defaultNameTextColor);
			}
		}
		LinkIcon();
	}

	protected override void UpdateCurrent()
	{
		if (IsCurrent && Engine.UiManager.Status == AdvUiManager.UiStatus.Default)
		{
			_ = Engine.UiManager.IsShowingMessageWindow;
			LinkIcon();
		}
	}

	protected override void LinkIconSub(GameObject icon, bool isActive)
	{
		if (icon == null)
		{
			return;
		}
		if (!Engine.UiManager.IsShowingMessageWindow)
		{
			icon.SetActive(value: false);
			return;
		}
		icon.SetActive(!Engine.Config.IsAutoBrPage & isActive);
		if (isActive && isLinkPositionIconBrPage)
		{
			icon.transform.localPosition = TextPro.CurrentEndPosition;
		}
	}

	public override string StartCheckCaracterCount()
	{
		if (TextPro == null)
		{
			return "";
		}
		return TextPro.TextMeshPro.text;
	}

	public override void OnChangeActive(bool isActive, bool needHideDefaultTop = false)
	{
		base.OnChangeActive(isActive, needHideDefaultTop);
		if (TextPro != null && TextPro.gameObject.activeInHierarchy)
		{
			TextPro.SetText("");
			TextPro.ForceUpdate(ignoreActiveState: true);
		}
		if (NameTextPro != null && NameTextPro.gameObject.activeInHierarchy)
		{
			NameTextPro.SetText("");
			NameTextPro.ForceUpdate(ignoreActiveState: true);
		}
	}

	public override bool TryCheckCaracterCount(string text, out int count, out string errorString)
	{
		if (TextPro == null)
		{
			errorString = "TextMeshPro has not been added.";
			count = 0;
			return true;
		}
		return TextPro.TryCheckCaracterCount(text, out count, out errorString);
	}

	public override void EndCheckCaracterCount(string text)
	{
		if (!(TextPro == null))
		{
			TextPro.TextMeshPro.text = text;
		}
	}

	public override void OnReset()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAC*/;
	}

	public override void Pause()
	{
		if (fadeTMP != null)
		{
			fadeTMP.FANBMNGPLKC = true;
		}
		if (GamepadInput != null)
		{
			GamepadInput.ShowButtons(show: false);
		}
	}

	public override void Resume()
	{
		if (fadeTMP != null)
		{
			fadeTMP.FANBMNGPLKC = false;
		}
		if (GamepadInput != null)
		{
			GamepadInput.ShowButtons(show: true);
		}
	}
}

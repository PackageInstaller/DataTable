using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/ADV/TMP/UiBacklog")]
[RequireComponent(typeof(Button))]
public class AdvUguiBacklogTMP : AdvUguiBacklog
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public AdvUguiBacklogTMP _003C_003E4__this;

		public AdvBacklog data;

		public _003C_003Ec__DisplayClass4_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003CInit_003Eb__1(UguiNovelTextHitArea x)
		{
			_003C_003E4__this.OnClickHitArea(x, _003C_003E4__this.OnClicked);
		}

		internal void _003CInit_003Eb__0()
		{
			_003C_003E4__this.OnClicked(data.MainVoiceFileName);
		}
	}

	public TextMeshProNovelText textMeshProLogText;

	public TextMeshProNovelText textMeshProCharacterName;

	private TMP_Text TextMeshPro => textMeshProLogText.TextMeshPro;

	public override void Init(AdvBacklog data)
	{
		_003C_003Ec__DisplayClass4_0 CS_0024_003C_003E8__locals19 = new _003C_003Ec__DisplayClass4_0();
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		CS_0024_003C_003E8__locals19.data = data;
		base.data = CS_0024_003C_003E8__locals19.data;
		if (isMultiTextInPage)
		{
			float height = TextMeshPro.rectTransform.rect.height;
			textMeshProLogText.SetText(CS_0024_003C_003E8__locals19.data.Text);
			textMeshProLogText.ForceUpdate();
			float preferredHeight = TextMeshPro.preferredHeight;
			TextMeshPro.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, preferredHeight);
			float height2 = (transform as RectTransform).rect.height;
			float num = textMeshProLogText.transform.lossyScale.y / transform.lossyScale.y;
			height2 += (preferredHeight - height) * num;
			(transform as RectTransform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height2);
		}
		else if (Singleton<AccountNetCmdHandler>.Instance.IsLogin())
		{
			textMeshProLogText.SetText(CS_0024_003C_003E8__locals19.data.Text.Replace(AdvEngine.NameStrForReplace, Singleton<AccountNetCmdHandler>.Instance.GetName()).Replace("|", "\n"));
		}
		else
		{
			textMeshProLogText.SetText(CS_0024_003C_003E8__locals19.data.Text.Replace(AdvEngine.NameStrForReplace, LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(AdvEngineController.CommanderHintID).EIMFKKINHMG.EFBNCCHMFCE).Replace("|", "\n"));
		}
		if (Singleton<AccountNetCmdHandler>.Instance.IsLogin())
		{
			textMeshProCharacterName.SetText(CS_0024_003C_003E8__locals19.data.MainCharacterNameText.Replace("{}", Singleton<AccountNetCmdHandler>.Instance.GetName()));
		}
		else
		{
			textMeshProCharacterName.SetText(CS_0024_003C_003E8__locals19.data.MainCharacterNameText.Replace("{}", LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(AdvEngineController.CommanderHintID).EIMFKKINHMG.EFBNCCHMFCE));
		}
		nameMask.gameObject.SetActive(CS_0024_003C_003E8__locals19.data.MainCharacterNameText.Equals(EGEKMMDHLGO.BHOLBPINDDN));
		textMeshProCharacterName.gameObject.SetActive(!CS_0024_003C_003E8__locals19.data.MainCharacterNameText.Equals(EGEKMMDHLGO.BHOLBPINDDN));
		if (imgBg != null)
		{
			if (string.IsNullOrEmpty(CS_0024_003C_003E8__locals19.data.MainCharacterNameText) || CS_0024_003C_003E8__locals19.data.MainCharacterNameText.Equals(EGEKMMDHLGO.BHOLBPINDDN))
			{
				imgBg.SetActive(value: false);
			}
			else
			{
				imgBg.SetActive(value: true);
			}
		}
		int countVoice = CS_0024_003C_003E8__locals19.data.CountVoice;
		if (countVoice <= 0)
		{
			soundIcon.SetActive(value: false);
			Button.interactable = false;
		}
		else
		{
			soundIcon.SetActive(value: true);
			Button.interactable = true;
			SoundAnimator.ResetTrigger("Play");
			SoundAnimator.enabled = false;
			if (countVoice >= 2 || isMultiTextInPage)
			{
				UguiNovelTextEventTrigger uguiNovelTextEventTrigger = LHNGKALMHLN.FPDNHHIDDEA<UguiNovelTextEventTrigger>(text.gameObject);
				uguiNovelTextEventTrigger.OnClick = new OnClickLinkEvent();
				uguiNovelTextEventTrigger.OnClick.AddListener((UguiNovelTextHitArea x) =>
				{
					CS_0024_003C_003E8__locals19._003C_003E4__this.OnClickHitArea(x, CS_0024_003C_003E8__locals19._003C_003E4__this.OnClicked);
				});
			}
			else
			{
				Button.onClick = new Button.ButtonClickedEvent();
				Button.onClick.AddListener(() =>
				{
					CS_0024_003C_003E8__locals19._003C_003E4__this.OnClicked(CS_0024_003C_003E8__locals19.data.MainVoiceFileName);
				});
			}
		}
		if (SelectionTag != null)
		{
			SelectionTag?.SetActive(CS_0024_003C_003E8__locals19.data.SelectionTag);
		}
		if (CS_0024_003C_003E8__locals19.data.NeedAni)
		{
			TypingEffect();
		}
	}

	protected override void TypingEffect()
	{
		TextMeshPro.text = " ";
		tween = TextMeshPro.DOText(data.Text, 2.5f).SetLoops(-1).SetEase(Ease.Linear)
			.SetAutoKill(autoKillOnCompletion: true);
	}
}

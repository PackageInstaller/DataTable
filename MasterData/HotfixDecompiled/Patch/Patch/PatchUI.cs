namespace Patch
{
	public class PatchUI : MonoBehaviour
	{
		[SerializeField]
		public GameObject messageBox;

		[SerializeField]
		public Button leftButton;

		[SerializeField]
		public Button middleButton;

		[SerializeField]
		public Button rightButton;

		[SerializeField]
		public TextMeshProUGUI titleText;

		[SerializeField]
		public TextMeshProUGUI messageText;

		[SerializeField]
		public TextMeshProUGUI leftText;

		[SerializeField]
		public TextMeshProUGUI middleText;

		[SerializeField]
		public TextMeshProUGUI rightText;

		[SerializeField]
		public Slider progress;

		[SerializeField]
		public TextMeshProUGUI progressText;

		[SerializeField]
		public TextMeshProUGUI tipText;

		[SerializeField]
		public TextMeshProUGUI verText;

		[HideInInspector]
		public bool isBeforeLoginNoticeHadShow;

		public static Action<NoticeDefineType, System.Action> onNeedToShowNotice;

		private bool messageAlignmentOverridden;

		private HorizontalAlignmentOptions savedMessageAlignment;

		private static readonly string[] PercentTextCache = BuildPercentTextCache();

		private int lastShownPercent = -1;

		private bool lastShowPercentFlag = true;

		public PatchManager Mgr { get; set; }

		public void Init(PatchManager mgrInstance)
		{
			if (WrappersManagerImpl.IsPatched(441))
			{
				WrappersManagerImpl.GetPatch(441).__Gen_Wrap_3(this, mgrInstance);
				return;
			}
			Mgr = mgrInstance;
			messageBox = transform.FindChildByName("MessageBox").gameObject;
			messageText = transform.FindChildByName("MessageBox/MessageText").GetComponent<TextMeshProUGUI>();
			titleText = transform.FindChildByName("MessageBox/TitleText").GetComponent<TextMeshProUGUI>();
			leftButton = transform.FindChildByName("MessageBox/LeftButton").GetComponent<Button>();
			leftText = leftButton.GetComponentInChildren<TextMeshProUGUI>();
			middleButton = transform.FindChildByName("MessageBox/MiddleButton").GetComponent<Button>();
			middleText = middleButton.GetComponentInChildren<TextMeshProUGUI>();
			rightButton = transform.FindChildByName("MessageBox/RightButton").GetComponent<Button>();
			rightText = rightButton.GetComponentInChildren<TextMeshProUGUI>();
			progress = transform.FindChildByName("Progress").GetComponent<Slider>();
			progressText = transform.FindChildByName("Progress/ProgressText").GetComponent<TextMeshProUGUI>();
			tipText = transform.FindChildByName("TipText").GetComponent<TextMeshProUGUI>();
			verText = transform.FindChildByName("TxtGameVer").GetComponent<TextMeshProUGUI>();
			setTips("");
			messageBox.SetActive(value: false);
		}

		public void OnClose()
		{
			if (WrappersManagerImpl.IsPatched(323))
			{
				WrappersManagerImpl.GetPatch(323).__Gen_Wrap_4(this);
				return;
			}
			leftButton.onClick.RemoveAllListeners();
			middleButton.onClick.RemoveAllListeners();
			rightButton.onClick.RemoveAllListeners();
			BindMessageLink(null);
			RestoreMessageAlignment();
			messageBox.SetActive(value: false);
		}

		public void SetMessageHorizontalAlignment(HorizontalAlignmentOptions alignment)
		{
			if (WrappersManagerImpl.IsPatched(324))
			{
				WrappersManagerImpl.GetPatch(324).__Gen_Wrap_87(this, alignment);
			}
			else if (!(messageText == null))
			{
				if (!messageAlignmentOverridden)
				{
					savedMessageAlignment = messageText.horizontalAlignment;
					messageAlignmentOverridden = true;
				}
				messageText.horizontalAlignment = alignment;
			}
		}

		public void RestoreMessageAlignment()
		{
			if (WrappersManagerImpl.IsPatched(316))
			{
				WrappersManagerImpl.GetPatch(316).__Gen_Wrap_4(this);
			}
			else if (!(messageText == null) && messageAlignmentOverridden)
			{
				messageText.horizontalAlignment = savedMessageAlignment;
				messageAlignmentOverridden = false;
			}
		}

		public void SetVersionText()
		{
			if (WrappersManagerImpl.IsPatched(350))
			{
				WrappersManagerImpl.GetPatch(350).__Gen_Wrap_4(this);
			}
			else if (verText != null)
			{
				verText.text = VersionManager.Instance.GetVersionTxt();
			}
		}

		[IDTag(2)]
		public void ShowTipMessage(string title, string msg, UnityAction leftCallBack = null, UnityAction rightCallBack = null, string leftBtnLabel = "确定", string rightBtnLabel = "取消")
		{
			if (WrappersManagerImpl.IsPatched(397))
			{
				WrappersManagerImpl.GetPatch(397).__Gen_Wrap_97(this, title, msg, leftCallBack, rightCallBack, leftBtnLabel, rightBtnLabel);
				return;
			}
			ShowTipMessage(title, msg, new ButtonInfo[2]
			{
				new ButtonInfo(leftBtnLabel, leftCallBack),
				new ButtonInfo(rightBtnLabel, rightCallBack)
			});
		}

		[IDTag(1)]
		public void ShowTipMessage(string title, string msg, UnityAction callback = null, string btnLabel = "确定")
		{
			if (WrappersManagerImpl.IsPatched(314))
			{
				WrappersManagerImpl.GetPatch(314).__Gen_Wrap_65(this, title, msg, callback, btnLabel);
				return;
			}
			ShowTipMessage(title, msg, new ButtonInfo[1]
			{
				new ButtonInfo(btnLabel, callback)
			});
		}

		[IDTag(0)]
		public void ShowTipMessage(string title, string msg, ButtonInfo[] buttons = null)
		{
			if (WrappersManagerImpl.IsPatched(315))
			{
				WrappersManagerImpl.GetPatch(315).__Gen_Wrap_21(this, title, msg, buttons);
				return;
			}
			messageBox.SetActive(value: true);
			titleText.text = title;
			RestoreMessageAlignment();
			messageText.text = msg;
			ButtonInfo[] array = buttons ?? DefaultButton();
			leftButton.onClick.RemoveAllListeners();
			middleButton.onClick.RemoveAllListeners();
			rightButton.onClick.RemoveAllListeners();
			BindMessageLink(null);
			leftButton.gameObject.SetActive(value: false);
			middleButton.gameObject.SetActive(value: false);
			rightButton.gameObject.SetActive(value: false);
			if (array.Length == 1)
			{
				BindTipButton(middleButton, middleText, array[0]);
			}
			else if (array.Length == 2)
			{
				BindTipButton(leftButton, leftText, array[0]);
				BindTipButton(rightButton, rightText, array[1]);
			}
			messageBox.SetActive(value: true);
		}

		private void BindTipButton(Button button, TextMeshProUGUI label, ButtonInfo info)
		{
			if (WrappersManagerImpl.IsPatched(322))
			{
				WrappersManagerImpl.GetPatch(322).__Gen_Wrap_21(this, button, label, info);
				return;
			}
			button.gameObject.SetActive(value: true);
			label.text = info.Label;
			if (info.Callback != null)
			{
				button.onClick.AddListener(info.Callback);
			}
			if (info.CloseOnClick)
			{
				button.onClick.AddListener(OnClose);
			}
			button.GetComponent<Image>().color = info.Color;
		}

		private ButtonInfo[] DefaultButton()
		{
			if (WrappersManagerImpl.IsPatched(317))
			{
				return WrappersManagerImpl.GetPatch(317).__Gen_Wrap_86(this);
			}
			return new ButtonInfo[1]
			{
				new ButtonInfo("确定", () =>
				{
				})
			};
		}

		public void OnNeedShowNoticeTip(NoticeDefineType type, System.Action action = null, bool force = false)
		{
			if (WrappersManagerImpl.IsPatched(574))
			{
				WrappersManagerImpl.GetPatch(574).__Gen_Wrap_127(this, type, action, force);
				return;
			}
			if (NoticeDefineType.BeforeLogin == type)
			{
				if (isBeforeLoginNoticeHadShow && !force)
				{
					action?.Invoke();
					return;
				}
				isBeforeLoginNoticeHadShow = true;
			}
			onNeedToShowNotice?.Invoke(type, action);
		}

		public void onNotifyFreeDiskNotEnough(long FreeDiskSpace, long updateResouceSizeMB)
		{
			if (WrappersManagerImpl.IsPatched(705))
			{
				WrappersManagerImpl.GetPatch(705).__Gen_Wrap_143(this, FreeDiskSpace, updateResouceSizeMB);
			}
			else
			{
				UnityEngine.Debug.Log($"[VGameDolphin] cur FreeDisk:{FreeDiskSpace}MB updateNeed {updateResouceSizeMB}MB");
			}
		}

		private static string[] BuildPercentTextCache()
		{
			if (WrappersManagerImpl.IsPatched(706))
			{
				return WrappersManagerImpl.GetPatch(706).__Gen_Wrap_55();
			}
			string[] array = new string[101];
			for (int i = 0; i <= 100; i++)
			{
				array[i] = i + "%";
			}
			return array;
		}

		public void setPercent(float percent, bool showPercent = true)
		{
			if (WrappersManagerImpl.IsPatched(440))
			{
				WrappersManagerImpl.GetPatch(440).__Gen_Wrap_105(this, percent, showPercent);
			}
			else
			{
				if (progress == null)
				{
					return;
				}
				progress.value = percent;
				if (!progress.gameObject.activeSelf)
				{
					progress.gameObject.SetActive(value: true);
				}
				if (!(progressText == null))
				{
					int num = Mathf.Clamp((int)(percent * 100f), 0, 100);
					if (num != lastShownPercent || showPercent != lastShowPercentFlag)
					{
						lastShownPercent = num;
						lastShowPercentFlag = showPercent;
						progressText.text = (showPercent ? PercentTextCache[num] : string.Empty);
					}
				}
			}
		}

		public void setTips(string tips)
		{
			if (WrappersManagerImpl.IsPatched(436))
			{
				WrappersManagerImpl.GetPatch(436).__Gen_Wrap_3(this, tips);
			}
			else if (tipText != null)
			{
				if (!tipText.gameObject.activeSelf)
				{
					tipText.gameObject.SetActive(value: true);
				}
				if (tipText.text != tips)
				{
					tipText.text = tips;
				}
			}
		}

		public void showTip(bool enable)
		{
			if (WrappersManagerImpl.IsPatched(438))
			{
				WrappersManagerImpl.GetPatch(438).__Gen_Wrap_103(this, enable);
			}
			else if (tipText != null)
			{
				tipText.gameObject.SetActive(enable);
			}
		}

		public void BindMessageLink(Action<string> onLink)
		{
			if (WrappersManagerImpl.IsPatched(321))
			{
				WrappersManagerImpl.GetPatch(321).__Gen_Wrap_3(this, onLink);
			}
			else
			{
				if (messageText == null)
				{
					return;
				}
				PatchMessageLinkClick patchMessageLinkClick = messageText.GetComponent<PatchMessageLinkClick>();
				if (onLink == null)
				{
					messageText.raycastTarget = false;
					if (patchMessageLinkClick != null)
					{
						patchMessageLinkClick.OnLink = null;
					}
					return;
				}
				messageText.richText = true;
				messageText.raycastTarget = true;
				if (patchMessageLinkClick == null)
				{
					patchMessageLinkClick = messageText.gameObject.AddComponent<PatchMessageLinkClick>();
				}
				patchMessageLinkClick.OnLink = onLink;
			}
		}
	}
}

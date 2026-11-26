using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Modules.AzurSystem;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using BestHTTP.Extensions;
using DG.Tweening;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageRollingDisplay")]
public class PageRollingDisplay : Page
{
	protected const string TEXT_CONTENT = "text_content";

	protected const string CLOSE_BTN = "closeBtn";

	protected const string NOW_SORT_ORDER = "nowSortOrder";

	protected LTextMeshProUGUIBinderWrap<string> m_textContent;

	protected LButtonBinderWrap<UnityAction> m_closeBtn;

	protected CanvasBinderWrapInt m_nowSortOrder;

	private object m_shortcutConfig = new object();

	protected const string TEXT_COMPONENT = "text_Component ";

	protected const string SWITCH_ANIMATION = "switchAnimation";

	protected const string TEXT_CONTENTSIZE = "text_contentsize";

	protected const string TEXT_POS = "text_pos";

	protected LTextMeshProUGUI m_textComponent;

	protected Animation m_switchAnimation;

	protected RectTransform m_textContentsize;

	protected RectTransform m_textPos;

	private const float MarqueeMoveSpeed = 56f;

	private const float MarqueeEdgePadding = 20f;

	private const int MarqueeSortingOrder = 990;

	private const int MarqueeConfirmSortingOrder = 1000;

	private readonly List<KeyValuePair<string, string>> _replaceTable = new List<KeyValuePair<string, string>>
	{
		new KeyValuePair<string, string>("&lt;", "<"),
		new KeyValuePair<string, string>("&gt;", ">"),
		new KeyValuePair<string, string>("&#34;", "\""),
		new KeyValuePair<string, string>("<br>", "\n"),
		new KeyValuePair<string, string>("style=\"\">", "style=\"\"/>")
	};

	private Tweener _moveTween;

	private bool _isActive;

	private bool _isMarqueePaused;

	private MarqueeData _currentMarquee;

	private int _cdnRequestVersion;

	private TimerComponent m_timer;

	private AnnouncementStore m_announcementStore;

	public override void BindComponent()
	{
		base.BindComponent();
		m_textComponent = bind.GetComponent<LTextMeshProUGUI>("text_Component ");
		m_switchAnimation = bind.GetComponent<Animation>("switchAnimation");
		m_textContentsize = bind.GetComponent<RectTransform>("text_contentsize");
		m_textPos = bind.GetComponent<RectTransform>("text_pos");
		m_textContent = new LTextMeshProUGUIBinderWrap<string>("text_content", bind);
		m_closeBtn = new LButtonBinderWrap<UnityAction>("closeBtn", bind);
		m_nowSortOrder = new CanvasBinderWrapInt("nowSortOrder", bind);
	}

	public override void Created()
	{
		_moveTween = null;
		_isActive = false;
		_isMarqueePaused = false;
		_currentMarquee = null;
		_cdnRequestVersion = 0;
		m_closeBtn.Add = OnCloseBtnClick;
		m_timer = AddComponent<TimerComponent>();
		m_announcementStore = Singleton<AnnouncementManager>.Instance.GetAnnouncementStore();
	}

	private void OnCloseBtnClick()
	{
		if (_currentMarquee != null && m_announcementStore.CanDismissCurrentMarquee())
		{
			GameUtil.ShowCommonTip(new PageCommonTipParams
			{
				txtContent = TDWordsTable.GetData("notice_ announcement_marquee_close").words.value,
				confirmCallback = () =>
				{
					SafeKillTween();
					GetTime();
					m_announcementStore.DismissCurrentMarquee();
				},
				cancelCallback = () =>
				{
					m_nowSortOrder.Value = 990;
					GetTime();
				},
				closeCallback = () =>
				{
					m_nowSortOrder.Value = 990;
					GetTime();
				},
				overrideSortingOrder = 1000
			});
		}
	}

	private void GetCdnContent(string url, int requestVersion, bool isRetry = false)
	{
		CDNManager.GetObject(url, (byte[] tex) =>
		{
			if (IsCdnRequestActive(url, requestVersion))
			{
				if (tex == null || tex.Length == 0)
				{
					ApplyMarqueeContent(_currentMarquee.GetTitle());
				}
				else
				{
					List<Html2UnityRichApi.HtmlToUnityRichData> list = Html2UnityRichApi.ToUnityRichText(FormatSrcString(Encoding.UTF8.GetString(tex)));
					if (list == null || list.Count == 0)
					{
						ApplyMarqueeContent(_currentMarquee.GetTitle());
					}
					else
					{
						string text = string.Empty;
						foreach (Html2UnityRichApi.HtmlToUnityRichData item in list)
						{
							text += Html2UnityRichApi.ReplaceStartEnBlank(item.text);
						}
						ApplyMarqueeContent((text ?? string.Empty).Replace("\n", " ").Replace("<br>", " "));
					}
				}
			}
		}, (string failedReason) =>
		{
			if (IsCdnRequestActive(url, requestVersion))
			{
				if (!isRetry)
				{
					Timer.Add(new TimerData(TimeSpan.FromMilliseconds(1.0), null, (DateTime now, object context) =>
					{
						if (IsCdnRequestActive(url, requestVersion))
						{
							GetCdnContent(url, requestVersion, isRetry: true);
						}
						return false;
					}));
				}
				else
				{
					Debug.LogError("跑马灯cdn下载失败.FailedReason: " + failedReason);
					ApplyMarqueeContent(_currentMarquee.GetTitle());
				}
			}
		});
	}

	private void ApplyMarqueeContent(string content)
	{
		if (!string.IsNullOrEmpty(content))
		{
			m_textContent.Value = content;
			string text = ((m_textComponent == null) ? null : m_textComponent.text);
			TMP_FontAsset tMP_FontAsset = ((m_textComponent == null) ? null : m_textComponent.font);
			MJLog.LogImportant("[临时公告诊断][跑马灯显示][id:{0}][文本:{1}][字体:{2}]", _currentMarquee?.id ?? 0, (text != null && text.Length > 128) ? text.Substring(0, 128) : text, (tMP_FontAsset == null) ? "<null>" : tMP_FontAsset.name, ELogModule.Announcement);
			if (!string.IsNullOrEmpty(m_textContent.Value))
			{
				StartMarqueeAnimation();
			}
		}
	}

	private bool IsCdnRequestActive(string url, int requestVersion)
	{
		if (_isActive && requestVersion == _cdnRequestVersion && _currentMarquee != null)
		{
			return string.Equals(_currentMarquee.GetContent(), url, StringComparison.Ordinal);
		}
		return false;
	}

	private string FormatSrcString(string data)
	{
		if (string.IsNullOrEmpty(data))
		{
			return null;
		}
		foreach (KeyValuePair<string, string> item in _replaceTable)
		{
			data = data.Replace(item.Key, item.Value);
		}
		return data;
	}

	private void StartMarqueeAnimation()
	{
		if (!TryGetMarqueeRange(out var startX, out var endX))
		{
			return;
		}
		Vector3 localPosition = m_textPos.localPosition;
		m_textPos.localPosition = new Vector3(startX, localPosition.y, localPosition.z);
		SafeKillTween();
		_moveTween = m_textPos.DOLocalMoveX(endX, 56f).SetSpeedBased().SetEase(Ease.Linear)
			.OnComplete(() =>
			{
				if (_isActive)
				{
					StartMarqueeAnimation();
				}
			});
		if (_isMarqueePaused)
		{
			_moveTween.Pause();
		}
	}

	private bool TryGetMarqueeRange(out float startX, out float endX)
	{
		startX = 0f;
		endX = 0f;
		if (m_textComponent == null || m_textContentsize == null || m_textPos == null)
		{
			return false;
		}
		RectTransform rectTransform = m_textPos.parent as RectTransform;
		if (rectTransform == null)
		{
			return false;
		}
		m_textComponent.ForceMeshUpdate();
		Bounds textBounds = m_textComponent.textBounds;
		if (textBounds.size.x <= 0f)
		{
			return false;
		}
		float y = textBounds.center.y;
		float x = rectTransform.InverseTransformPoint(m_textContentsize.TransformPoint(new Vector3(textBounds.min.x, y, 0f))).x;
		float x2 = rectTransform.InverseTransformPoint(m_textContentsize.TransformPoint(new Vector3(textBounds.max.x, y, 0f))).x;
		float x3 = m_textPos.localPosition.x;
		float num = x - x3;
		float num2 = x2 - x3;
		startX = rectTransform.rect.xMax + 20f - num;
		endX = rectTransform.rect.xMin - 20f - num2;
		return endX < startX;
	}

	private void SafeKillTween()
	{
		if (_moveTween != null && _moveTween.IsActive())
		{
			_moveTween.Kill();
			_moveTween = null;
		}
	}

	private void GetTime()
	{
		if (_currentMarquee != null && m_announcementStore.IsCurrentMarqueeExpired())
		{
			string value = TDWordsTable.GetData("tips_common_refresh").words.value;
			AzurWorld.PriorityQueueManager.AddNormalMsg(value);
		}
	}

	private void UpdateMarqueeFunc(EAnnouncementStoreEvent id, VarList args)
	{
		UpdateMarquee();
	}

	private void UpdateMarquee()
	{
		_cdnRequestVersion++;
		_currentMarquee = m_announcementStore.GetCurrentMarquee();
		if (_currentMarquee == null)
		{
			UIManager.Close("pageRollingDisplay");
			return;
		}
		AnnouncementRespondMetaData dataByLanguage = _currentMarquee.GetDataByLanguage();
		if (dataByLanguage == null)
		{
			Debug.LogError("跑马灯 - 无当前对应语言的数据");
			UIManager.Close("pageRollingDisplay");
			return;
		}
		SafeKillTween();
		if (string.IsNullOrEmpty(dataByLanguage.title))
		{
			m_textContent.Value = string.Empty;
		}
		else
		{
			ApplyMarqueeContent(dataByLanguage.title);
		}
		GetCdnContent(_currentMarquee.GetContent(), _cdnRequestVersion);
	}

	public void OpenMy()
	{
		UIManager.Open("pageRollingDisplay");
	}

	public override void OnOpen()
	{
		base.OnOpen();
		_isActive = true;
		_isMarqueePaused = false;
		m_nowSortOrder.Value = 990;
		EventAdapter<EAnnouncementStoreEvent>.instance.RegisterEvent(EAnnouncementStoreEvent.marqueeDataUpdated, UpdateMarqueeFunc);
		UpdateMarquee();
		InputManager.AddLeftInsertKeyListener(EInputKeyType.EGamepadUI_L3_Long, OnCloseBtnShort);
		LButton lButton = m_closeBtn.bindData.obj as LButton;
		RectTransform rectTransform = ((lButton != null) ? (lButton.transform as RectTransform) : null);
		if (rectTransform == null)
		{
			Debug.LogError($"[PageRollingDisplay] L3_Long shortcut closeBtnRect is null, closeBtn obtained={lButton != null}");
		}
		else
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", m_shortcutConfig, "GamepadUI_L3_Long", 6, rectTransform, new Vector3(-10f, 0f, 0f), 1f);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		_isMarqueePaused = false;
		_moveTween?.Play();
	}

	public override void OnHide()
	{
		base.OnHide();
		_isMarqueePaused = true;
		_moveTween?.Pause();
	}

	public override void OnClose()
	{
		base.OnClose();
		EventAdapter<EAnnouncementStoreEvent>.instance.UnregisterEvent(EAnnouncementStoreEvent.marqueeDataUpdated, UpdateMarqueeFunc);
		SafeKillTween();
		_isActive = false;
		_isMarqueePaused = false;
		_cdnRequestVersion++;
		m_announcementStore.OnMarqueePageClosed();
		InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EGamepadUI_L3_Long, OnCloseBtnShort);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", m_shortcutConfig);
	}

	private void OnCloseBtnShort(bool isDown)
	{
		if (isDown)
		{
			OnCloseBtnClick();
		}
	}
}

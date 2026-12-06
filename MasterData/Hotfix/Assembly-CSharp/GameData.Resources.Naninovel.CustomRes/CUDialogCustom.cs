using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using DG.Tweening;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using Naninovel;
using Naninovel.UI;
using UnityEngine;
using UnityEngine.UI;

namespace GameData.Resources.Naninovel.CustomRes;

public class CUDialogCustom : MonoBehaviour
{
	private static readonly string _PATH_ICON_BG = "Naninovel/Backgrounds/CharacterIcon/";

	private static readonly int _LEFT_NAME_PANEL = -390;

	private static readonly int _RIGHT_NAME_PANEL = 360;

	private static readonly int _LEFT_ICON = -313;

	[Header("通用组件")]
	public RevealableUIText uiRevealableUIText_dialogue;

	public RevealableTextPrinterPanel uiTextPanel;

	public RectTransform uiTrans_dialog;

	public RectTransform uiTrans_name;

	public RectTransform uiTrans_namePanel;

	public CanvasGroup uiCavas_printer;

	[Header("文字背景")]
	public GameObject uiObj_talkBg;

	public GameObject uiObj_asideBg;

	[Header("头像")]
	public Image uiImage_icon;

	[Header("多项按钮")]
	public RectTransform uiTrans_btns;

	[Header("名字")]
	public Text uiText_name;

	public Text uiText_nameReplace;

	public Image uiImage_nameIconBg;

	[Header("最前方遮罩")]
	public Image uiImage_mostFrontMask;

	[Header("笔记按钮")]
	public GameObject uiObj_bookBtn;

	private string _authorName;

	private int _dialogueType;

	private string _rawName;

	private bool _isNameAndIcon;

	private List<GameData_Book> _dataBooks = new List<GameData_Book>();

	private int _dungeonId;

	private List<int> _nowGets = new List<int>();

	private bool _setPLayerEmo;

	private string _emoName = "";

	public string authorName
	{
		get
		{
			return _authorName;
		}
		set
		{
			ChangeAuthorName(value);
		}
	}

	private void Awake()
	{
		SetDialogueType(4);
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__setAllCharacterShow>(sig_setAllCharacterShow);
		Singleton<SignalManager>.Get().Subscribe<Signal_Play__RefreshDialogueBook>(CallBack_SetBookBtn);
		if (MonoSingleton<VGMain>.Valid())
		{
			_ = MonoSingleton<VGMain>.Get().HasBangs;
		}
		else
			_ = 0;
		SetMostFrontMask(show: false);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__setAllCharacterShow>(sig_setAllCharacterShow);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Play__RefreshDialogueBook>(CallBack_SetBookBtn);
	}

	private void CallBack_SetBookBtn(int dungeonid)
	{
		if (dungeonid != -1)
		{
			_dungeonId = dungeonid;
			_nowGets.Clear();
		}
		RefreshBookPools();
	}

	private void RefreshBookPools()
	{
		_dataBooks = DataMisc.GetBooksUntilNow(_dungeonId, _nowGets);
		if (_dataBooks == null || _dataBooks.Count == 0)
		{
			GLMisc.SetActive(uiObj_bookBtn, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_bookBtn, in_enable: true);
		}
	}

	public void CB_OpenBookNode()
	{
		IUIManager service = Engine.GetService<IUIManager>();
		service.GetUI<IPauseUI>()?.Hide();
		service.GetUI<ICUBookUI>()?.Show();
		Singleton<SignalManager>.Get().Find<Signal_Play__EnterBookPoolMode>()?.Invoke(_dataBooks);
	}

	public void SetDialogueType(int inType)
	{
		_dialogueType = inType;
		SetDialogueImage((DialogueType)inType);
	}

	private void SetDialogueImage(DialogueType dialogueType)
	{
		GLMisc.SetActive(uiObj_talkBg, dialogueType != DialogueType.NoName);
		GLMisc.SetActive(uiObj_asideBg, dialogueType == DialogueType.NoName);
		uiTrans_dialog.GetChild(0).GetComponent<RectTransform>().anchoredPosition = new Vector2(860f, -50f);
		switch (dialogueType)
		{
		case DialogueType.NameAndIconLeft:
			_isNameAndIcon = true;
			uiTrans_namePanel.anchoredPosition = new Vector2(_LEFT_NAME_PANEL, 35f);
			uiImage_icon.GetComponent<RectTransform>().anchoredPosition = new Vector2(_LEFT_ICON, 75f);
			break;
		case DialogueType.NameAndIconRight:
			_isNameAndIcon = true;
			uiTrans_namePanel.anchoredPosition = new Vector2(_RIGHT_NAME_PANEL, 35f);
			uiImage_icon.GetComponent<RectTransform>().anchoredPosition = new Vector2(-_LEFT_ICON, 75f);
			break;
		default:
			uiTrans_namePanel.anchoredPosition = new Vector2(_LEFT_NAME_PANEL, 35f);
			if (dialogueType == DialogueType.NoName)
			{
				uiTrans_dialog.GetChild(0).GetComponent<RectTransform>().anchoredPosition = new Vector2(860f, 0f);
			}
			_isNameAndIcon = false;
			GLMisc.SetActive(uiImage_icon, in_enable: false);
			break;
		}
		uiCavas_printer.alpha = 0f;
	}

	public void ChangeAuthorName(string inName)
	{
		if (inName == null)
		{
			inName = "";
		}
		string text = "";
		if (!_authorName.IsNullOrEmpty())
		{
			text = _authorName;
		}
		uiCavas_printer.alpha = 1f;
		if (_isNameAndIcon)
		{
			GLMisc.SetActive(uiImage_icon, in_enable: true);
			string pATH_ICON_BG = _PATH_ICON_BG;
			string text2 = inName;
			if (GLMisc.GetPlayerName() == inName)
			{
				text2 = ((GLMisc.GetPlayerSex() == 1) ? "男玩家" : "女玩家");
			}
			pATH_ICON_BG += text2;
			if (_setPLayerEmo)
			{
				pATH_ICON_BG = pATH_ICON_BG + "_" + _emoName;
			}
			Sprite sprite = null;
			if (!text2.IsNullOrEmpty())
			{
				sprite = Singleton<AssetsManager>.Get().Load<Sprite>(pATH_ICON_BG);
			}
			if (sprite == null)
			{
				GLMisc.SetActive(uiImage_icon, in_enable: false);
			}
			else
			{
				uiImage_icon.sprite = sprite;
			}
		}
		_authorName = inName ?? "";
		StartCoroutine("WaitUntilFunc");
		if (inName.IsNullOrEmpty() || text != inName)
		{
			Singleton<SignalManager>.Get().Find<Signal_Scenario__stopTalk>()?.Invoke(_authorName);
		}
		if (!cuManualSetName.CharacterNameFrom.IsNullOrEmpty() && cuManualSetName.CharacterNameFrom == inName)
		{
			uiText_name.color = new Color(uiText_name.color.r, uiText_name.color.g, uiText_name.color.b, 0f);
			uiText_nameReplace.color = new Color(uiText_name.color.r, uiText_name.color.g, uiText_name.color.b, 1f);
			uiText_nameReplace.text = cuManualSetName.CharacterNameTo;
		}
		else
		{
			uiText_name.color = new Color(uiText_name.color.r, uiText_name.color.g, uiText_name.color.b, 1f);
			uiText_nameReplace.color = new Color(uiText_name.color.r, uiText_name.color.g, uiText_name.color.b, 0f);
		}
		uiImage_nameIconBg.color = NaniCharacterColor.GetColor(inName);
	}

	private IEnumerator WaitUntilFunc()
	{
		TextGenerator midClass = uiRevealableUIText_dialogue.cachedTextGenerator;
		Type type = midClass.GetType();
		FieldInfo fieldInfo = type.GetField("m_LastString", BindingFlags.Instance | BindingFlags.NonPublic);
		yield return new WaitUntil(() => string.CompareOrdinal((string)fieldInfo?.GetValue(midClass), uiRevealableUIText_dialogue.text) == 0);
		DelayDone();
	}

	private void DelayDone()
	{
		if (_rawName != null)
		{
			uiTrans_name.GetComponent<Text>().text = _rawName;
		}
	}

	public void SetRawName(string rawName)
	{
		_rawName = rawName;
	}

	public string GetRawName()
	{
		return _rawName ?? _rawName;
	}

	public void SetRawNameNull()
	{
		_rawName = null;
	}

	public void EnterGamingMode(int gameIndex)
	{
		Singleton<SignalManager>.Get().Find<Signal_Play__EnterCUGaming>()?.Invoke(gameIndex);
		IUIManager service = Engine.GetService<IUIManager>();
		service.GetUI<IPauseUI>()?.Hide();
		service.GetUI<ICUGamingUI>()?.Show();
		Engine.GetService<IScriptPlayer>().SetWaitingForInputEnabled(enabled: true);
	}

	public void EnterPhoneMode(int phoneIndex)
	{
		Singleton<SignalManager>.Get().Find<Signal_Play__EnterCUPhone>()?.Invoke(phoneIndex);
		IUIManager service = Engine.GetService<IUIManager>();
		service.GetUI<IPauseUI>()?.Hide();
		service.GetUI<ICUPhoneUI>()?.Show();
	}

	public void EnterBookMode(int bookId)
	{
		_nowGets.Add(bookId);
		Singleton<SignalManager>.Get().Find<Signal_Play__EnterCUBook>()?.Invoke(bookId);
		IUIManager service = Engine.GetService<IUIManager>();
		service.GetUI<IPauseUI>()?.Hide();
		service.GetUI<ICUBookUI>()?.Show();
	}

	public void SetPlayerEmotion(bool openEmo, string emoName)
	{
		_setPLayerEmo = openEmo;
		if (!string.IsNullOrEmpty(emoName))
		{
			_emoName = emoName;
		}
	}

	public void SetMostFrontMask(bool show, float fadeTime = 0f)
	{
		if (show)
		{
			GLMisc.SetActive(uiImage_mostFrontMask, in_enable: true);
		}
		Color endValue = (show ? new Color(0f, 0f, 0f, 140f / 255f) : new Color(0f, 0f, 0f, 0f));
		DOTween.To(() => uiImage_mostFrontMask.color, (Color a) =>
		{
			uiImage_mostFrontMask.color = a;
		}, endValue, fadeTime).OnComplete(() =>
		{
			GLMisc.SetActive(uiImage_mostFrontMask, show);
		});
	}

	private void sig_setAllCharacterShow(bool in_show)
	{
		uiImage_icon.color = new Color(uiImage_icon.color.r, uiImage_icon.color.g, uiImage_icon.color.b, in_show ? 1f : 0f);
	}

	public void OnClickHideUI()
	{
		ICameraManager cameraManager = Engine.GetService<ICameraManager>();
		IUIManager service = Engine.GetService<IUIManager>();
		if (cameraManager != null && !(cameraManager.UICamera == null) && service != null)
		{
			int cullingMask = cameraManager.UICamera.cullingMask;
			cameraManager.UICamera.cullingMask = LayerMask.GetMask("Nothing");
			service.GetUI<IClickThroughPanel>()?.Show(true, () =>
			{
				cameraManager.UICamera.cullingMask = cullingMask;
			}, "Submit", "ToggleUI");
		}
	}
}

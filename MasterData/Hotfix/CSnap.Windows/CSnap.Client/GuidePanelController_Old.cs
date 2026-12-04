#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Main.Client;
using Model;
using UnityEngine;
using cfg.client;

namespace CSnap.Client;

public class GuidePanelController_Old : APanelController
{
	[SerializeField]
	private Color m_InBattleTitleColor;

	[SerializeField]
	private Color m_InBattleDesColor;

	[SerializeField]
	private Color m_InLobbyTitleColor;

	[SerializeField]
	private Color m_InLobbyDesColor;

	private MonoGuidePanelController_Old monoData;

	private List<InfoHintWindow> _guideList = new List<InfoHintWindow>();

	private List<GameObject> _dotList = new List<GameObject>();

	private int _guideId;

	private string guideReadKey;

	private bool hasRead;

	private bool InBattle
	{
		get
		{
			int currentState = Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState();
			if (currentState != 3 && currentState != 1)
			{
				return currentState != 2;
			}
			return false;
		}
	}

	protected override void OnOpen()
	{
		Signals.Get<InfoHintGuideSignal>().AddListener(ApplyData);
		if (Data == null)
		{
			UIUtils.SetActive(monoData.btnClose.gameObject, flag: true);
			CSnapLogInstance.Publish("[GuidePanelController] Wait InfoHintGuideSignal Data");
		}
		else
		{
			int infoHintId = ((InfoHintGuide)Data).infoHintId;
			ApplyData(infoHintId);
		}
	}

	protected override void OnClose()
	{
		Signals.Get<InfoHintGuideSignal>().RemoveListener(ApplyData);
		_guideList.Clear();
		Signals.Get<InGameTipsSignal>().Dispatch(E_INGAME_TIPS_TYPE.Play);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void OnBtnBgClick()
	{
		OnBtnRightClick();
	}

	private void OnBtnCloseClick()
	{
		SetGuideRead();
		CloseUI();
	}

	private void OnBtnLeftClick()
	{
		_guideId--;
		if (_guideId < 0)
		{
			_guideId = 0;
		}
		RefreshUI();
	}

	private void OnBtnRightClick()
	{
		_guideId++;
		if (_guideId > _guideList.Count - 1)
		{
			_guideId = _guideList.Count - 1;
		}
		RefreshUI();
	}

	protected void ApplyData(int infoHintId)
	{
		InfoHintWindow infoHintWindow = PbConfigManager.GetTables().TbInfoHintWindow.Get(infoHintId);
		if (infoHintWindow == null)
		{
			UIUtils.SetActive(monoData.btnClose.gameObject, flag: true);
			CSnapLogInstance.Error("出现了意外情况， TbInfo is null");
			return;
		}
		bool inBattle = InBattle;
		monoData.transLobbyBg.gameObject.SetActive(!inBattle);
		monoData.transBattleBg.gameObject.SetActive(inBattle);
		monoData.imgLineLeft.gameObject.SetActive(!inBattle);
		monoData.imgLineRight.gameObject.SetActive(!inBattle);
		monoData.txtDes.color = (inBattle ? m_InBattleDesColor : m_InLobbyDesColor);
		monoData.txtTitle.color = (inBattle ? m_InBattleTitleColor : m_InLobbyTitleColor);
		_guideList.Clear();
		_guideList.Add(infoHintWindow);
		int num = _guideList.get_Item(_guideList.Count - 1).Next;
		int num2 = 0;
		while (num > 0)
		{
			InfoHintWindow infoHintWindow2 = PbConfigManager.GetTables().TbInfoHintWindow.Get(num);
			if (infoHintWindow2 != null)
			{
				_guideList.Add(infoHintWindow2);
				num = _guideList.get_Item(_guideList.Count - 1).Next;
			}
			else
			{
				num = -1;
			}
			num2++;
			if (num2 > 100)
			{
				break;
			}
		}
		_guideId = 0;
		hasRead = HasGuideRead();
		InitDotList();
		RefreshUI();
	}

	private void InitDotList()
	{
		_dotList.Clear();
		monoData.listDot.Clear();
		for (int i = 0; i < _guideList.Count; i++)
		{
			_dotList.Add(monoData.listDot.AddListItem());
		}
	}

	private void RefreshUI()
	{
		bool flag = _guideId == 0;
		bool flag2 = _guideId == _guideList.Count - 1;
		UIUtils.SetActive(monoData.btnLeft.gameObject, !flag);
		UIUtils.SetActive(monoData.btnRight.gameObject, !flag2);
		if (!hasRead & flag2)
		{
			SetGuideRead();
		}
		hasRead = HasGuideRead();
		UIUtils.SetActive(monoData.btnClose.gameObject, hasRead | flag2);
		InfoHintWindow infoHintWindow = _guideList.get_Item(_guideId);
		UIUtils.SetImageAsync(infoHintWindow.Icon, monoData.rawimgIcon);
		monoData.txtTitle.SetText((uint)infoHintWindow.Tittle.Value);
		monoData.txtDes.SetText((uint)infoHintWindow.Content.Value);
		RectTransform component = monoData.txtDes.GetComponent<RectTransform>();
		component.anchoredPosition = new Vector2(component.anchoredPosition.x, 0f);
		for (int i = 0; i < _dotList.Count; i++)
		{
			UIUtils.SetActive(_dotList.get_Item(i).transform.GetChild(1).gameObject, i == _guideId);
		}
	}

	private string GetGuideReadKey()
	{
		if (_guideList == null || _guideList.Count <= 0)
		{
			return "";
		}
		uint? num = ModelFacade4All.GetModel<ModelPlayer>()?.UserData.userId;
		return $"GuideRead{num}{_guideList.get_Item(0).Id}";
	}

	private void SetGuideRead()
	{
		guideReadKey = GetGuideReadKey();
		if (!string.IsNullOrEmpty(guideReadKey) && !hasRead)
		{
			PlayerPrefsManager.SetInt(guideReadKey, 1);
		}
	}

	private bool HasGuideRead()
	{
		guideReadKey = GetGuideReadKey();
		if (!string.IsNullOrEmpty(guideReadKey))
		{
			return PlayerPrefsManager.GetInt(guideReadKey, 0) == 1;
		}
		return false;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoGuidePanelController_Old>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBgLeft.onClick.AddListener(OnBtnLeftClick);
		monoData.btnBgRight.onClick.AddListener(OnBtnRightClick);
		monoData.btnClose.onClick.AddListener(OnBtnCloseClick);
		monoData.btnLeft.onClick.AddListener(OnBtnLeftClick);
		monoData.btnRight.onClick.AddListener(OnBtnRightClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBgLeft.onClick.RemoveListener(OnBtnLeftClick);
		monoData.btnBgRight.onClick.RemoveListener(OnBtnRightClick);
		monoData.btnClose.onClick.RemoveListener(OnBtnCloseClick);
		monoData.btnLeft.onClick.RemoveListener(OnBtnLeftClick);
		monoData.btnRight.onClick.RemoveListener(OnBtnRightClick);
	}
}

using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using NetProtocol.Enum;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIHeadSetting : UIBaseWindow
{
	private enum CurSelectionType
	{
		None,
		HeadIcon,
		HeadFrame
	}

	protected class UIB_UIHeadSetting
	{
		public ExToggle tgHead { get; protected set; }

		public ExToggle tgHeadFrame { get; protected set; }

		public ExLoopVerticalScrollRect headIconList { get; protected set; }

		public ExLoopVerticalScrollRect headFrameList { get; protected set; }

		public ExImage imgCurHeadIcon { get; protected set; }

		public RectTransform curFrameNode { get; protected set; }

		public ExText textCurName { get; protected set; }

		public ExText textCurDesc { get; protected set; }

		public ExText textCurGainWay { get; protected set; }

		public ExButton btnUse { get; protected set; }

		public GameObject viewUsing { get; protected set; }

		public GameObject viewUnlock { get; protected set; }

		public ExButtonBack button_Close { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExToggle>("tgHead", out var value);
			tgHead = value;
			__binding.TryGetVariableValue<ExToggle>("tgHeadFrame", out var value2);
			tgHeadFrame = value2;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("headIconList", out var value3);
			headIconList = value3;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("headFrameList", out var value4);
			headFrameList = value4;
			__binding.TryGetVariableValue<ExImage>("imgCurHeadIcon", out var value5);
			imgCurHeadIcon = value5;
			__binding.TryGetVariableValue<RectTransform>("curFrameNode", out var value6);
			curFrameNode = value6;
			__binding.TryGetVariableValue<ExText>("textCurName", out var value7);
			textCurName = value7;
			__binding.TryGetVariableValue<ExText>("textCurDesc", out var value8);
			textCurDesc = value8;
			__binding.TryGetVariableValue<ExText>("textCurGainWay", out var value9);
			textCurGainWay = value9;
			__binding.TryGetVariableValue<ExButton>("btnUse", out var value10);
			btnUse = value10;
			__binding.TryGetVariableValue<GameObject>("viewUsing", out var value11);
			viewUsing = value11;
			__binding.TryGetVariableValue<GameObject>("viewUnlock", out var value12);
			viewUnlock = value12;
			__binding.TryGetVariableValue<ExButtonBack>("button_Close", out var value13);
			button_Close = value13;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIHeadSetting",
		layer = EUILayer.Normal
	};

	private LoopScrollAdapter<UIN_HeadSettingHeadCell> _headIconList;

	private LoopScrollAdapter<UIN_HeadSettingFrameCell> _headFrameList;

	private List<CfgPlayerAvatar> _showHeadIconDataList = new List<CfgPlayerAvatar>();

	private List<CfgPlayerAvatarFrame> _showHeadFrameDataList = new List<CfgPlayerAvatarFrame>();

	private Comparison<CfgPlayerAvatar> _headIconComparasion = HeadIconComparasion;

	private Comparison<CfgPlayerAvatarFrame> _headFrameComparasion = HeadFrameComparasion;

	private GameObject _curFrameObj;

	private int _frameCid;

	private int _headIconCid;

	private CurSelectionType _curType;

	private int _curIndex;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIHeadSetting ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIHeadSetting();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_headIconList = InitLoopScroll<UIN_HeadSettingHeadCell>(ui.headIconList, OnUpdateHeadCell);
		_headIconList.InitSelector(OnSelectHeadIcon);
		_headFrameList = InitLoopScroll<UIN_HeadSettingFrameCell>(ui.headFrameList, OnUpdateHeadFrameCell);
		_headFrameList.InitSelector(OnSelectHeadFrame);
	}

	protected override void OnShow(UIBaseData data)
	{
		if (ui.tgHead.isOn)
		{
			OnTgHeadValueChanged(isOn: true);
		}
		else
		{
			ui.tgHead.isOn = true;
		}
	}

	protected override void OnHide()
	{
		ClearCurFrame();
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.tgHead.onValueChanged.AddListener(OnTgHeadValueChanged);
		ui.tgHeadFrame.onValueChanged.AddListener(OnTgHeadFrameValueChanged);
		ui.btnUse.onClick.AddListener(OnClickBtnUse);
		ui.button_Close.AddClickEvent(OnBtnClose);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<PlayerInfoKey>(MsgEventType.PlayerInfoChanged, OnPlayerInfoChanged);
	}

	protected override void OnDispose()
	{
	}

	private void OnTgHeadValueChanged(bool isOn)
	{
		if (!isOn)
		{
			return;
		}
		_headFrameList.RefillCells(0);
		PlayerData playerData = GameDataCenter.PlayerData;
		_showHeadIconDataList.Clear();
		for (int i = 0; i < TableCenter.playerAvatar.DataList.Count; i++)
		{
			CfgPlayerAvatar cfgPlayerAvatar = TableCenter.playerAvatar.DataList.get_Item(i);
			if (cfgPlayerAvatar.IsLockShow || Singleton<PlayerModule>.Instance.PlayerAvatarIsUnlock(cfgPlayerAvatar.Id))
			{
				_showHeadIconDataList.Add(cfgPlayerAvatar);
			}
		}
		_showHeadIconDataList.Sort(_headIconComparasion);
		int defaultSelect = -1;
		for (int j = 0; j < _showHeadIconDataList.Count; j++)
		{
			if (_showHeadIconDataList.get_Item(j).Id == playerData.avatar)
			{
				defaultSelect = j;
			}
		}
		_headIconList.RefillCells(_showHeadIconDataList.Count, defaultSelect);
	}

	private static int HeadIconComparasion(CfgPlayerAvatar cfg1, CfgPlayerAvatar cfg2)
	{
		int num = ((!Singleton<PlayerModule>.Instance.PlayerAvatarIsUnlock(cfg1.Id)) ? 1 : (-1));
		int num2 = ((!Singleton<PlayerModule>.Instance.PlayerAvatarIsUnlock(cfg2.Id)) ? 1 : (-1));
		return num - num2;
	}

	private void OnTgHeadFrameValueChanged(bool isOn)
	{
		if (!isOn)
		{
			return;
		}
		_headIconList.RefillCells(0);
		PlayerData playerData = GameDataCenter.PlayerData;
		_showHeadFrameDataList.Clear();
		for (int i = 0; i < TableCenter.playerAvatarFrame.DataList.Count; i++)
		{
			CfgPlayerAvatarFrame cfgPlayerAvatarFrame = TableCenter.playerAvatarFrame.DataList.get_Item(i);
			if (cfgPlayerAvatarFrame.IsLockShow || playerData.unlockAvatarFrames.Contains(cfgPlayerAvatarFrame.Id))
			{
				_showHeadFrameDataList.Add(cfgPlayerAvatarFrame);
			}
		}
		_showHeadFrameDataList.Sort(_headFrameComparasion);
		int defaultSelect = -1;
		for (int j = 0; j < _showHeadFrameDataList.Count; j++)
		{
			if (_showHeadFrameDataList.get_Item(j).Id == playerData.avatarFrame)
			{
				defaultSelect = j;
			}
		}
		_headFrameList.RefillCells(_showHeadFrameDataList.Count, defaultSelect);
	}

	private static int HeadFrameComparasion(CfgPlayerAvatarFrame cfg1, CfgPlayerAvatarFrame cfg2)
	{
		int num = ((!GameDataCenter.PlayerData.unlockAvatarFrames.Contains(cfg1.Id)) ? 1 : (-1));
		int num2 = ((!GameDataCenter.PlayerData.unlockAvatarFrames.Contains(cfg2.Id)) ? 1 : (-1));
		return num - num2;
	}

	private void OnUpdateHeadCell(UIN_HeadSettingHeadCell cell, int index)
	{
		cell.Show(_showHeadIconDataList.get_Item(index));
	}

	private void OnUpdateHeadFrameCell(UIN_HeadSettingFrameCell cell, int index)
	{
		cell.Show(_showHeadFrameDataList.get_Item(index));
	}

	private void OnSelectHeadIcon(int index, UIN_HeadSettingHeadCell node, bool isOn)
	{
		if (isOn)
		{
			SwitchCurTo(CurSelectionType.HeadIcon);
			_curIndex = index;
			CfgPlayerAvatar cfgPlayerAvatar = _showHeadIconDataList.get_Item(index);
			SetHeadIcon(cfgPlayerAvatar);
			ui.textCurName.text = cfgPlayerAvatar.Name;
			ui.textCurDesc.text = cfgPlayerAvatar.Desc;
			ui.textCurGainWay.text = cfgPlayerAvatar.LockDescribtion;
			RefreshRightBottomState();
		}
	}

	private void SetHeadIcon(CfgPlayerAvatar cfgPlayerAvatar)
	{
		_headIconCid = cfgPlayerAvatar.Id;
		SetImageSprite(ui.imgCurHeadIcon, cfgPlayerAvatar.Url_fullPath);
	}

	private void SwitchCurTo(CurSelectionType type)
	{
		_curType = type;
		switch (type)
		{
		case CurSelectionType.HeadIcon:
		{
			CfgPlayerAvatarFrame cfgPlayerAvatarFrame = TableCenter.playerAvatarFrame.Get(GameDataCenter.PlayerData.avatarFrame);
			SetFrame(cfgPlayerAvatarFrame, null);
			break;
		}
		case CurSelectionType.HeadFrame:
		{
			CfgPlayerAvatar headIcon = TableCenter.playerAvatar.Get(GameDataCenter.PlayerData.avatar);
			SetHeadIcon(headIcon);
			break;
		}
		}
	}

	private void OnSelectHeadFrame(int index, UIN_HeadSettingFrameCell node, bool isOn)
	{
		if (isOn)
		{
			SwitchCurTo(CurSelectionType.HeadFrame);
			_curIndex = index;
			CfgPlayerAvatarFrame cfgPlayerAvatarFrame = _showHeadFrameDataList.get_Item(index);
			ui.textCurName.text = cfgPlayerAvatarFrame.Name;
			ui.textCurDesc.text = cfgPlayerAvatarFrame.Desc;
			ui.textCurGainWay.text = cfgPlayerAvatarFrame.LockDesc;
			if (_frameCid != cfgPlayerAvatarFrame.Id)
			{
				SetFrame(cfgPlayerAvatarFrame, node?.frameObj);
			}
			RefreshRightBottomState();
		}
	}

	private void SetFrame(CfgPlayerAvatarFrame cfgPlayerAvatarFrame, GameObject srcGo)
	{
		ClearCurFrame();
		_frameCid = cfgPlayerAvatarFrame.Id;
		if (srcGo != null)
		{
			_curFrameObj = UnityExtension.Instantiate(srcGo, ui.curFrameNode);
			return;
		}
		string prefab_fullPath = cfgPlayerAvatarFrame.Prefab_fullPath;
		GameObject original = resLoader.LoadABAsset<GameObject>(prefab_fullPath);
		_curFrameObj = UnityEngine.Object.Instantiate(original);
		_curFrameObj.transform.SetParent(ui.curFrameNode, worldPositionStays: false);
	}

	private void OnPlayerInfoChanged(PlayerInfoKey key)
	{
		if ((key == PlayerInfoKey.Avatar && _curType == CurSelectionType.HeadIcon) || (key == PlayerInfoKey.AvatarFrame && _curType == CurSelectionType.HeadFrame))
		{
			RefreshRightBottomState();
		}
	}

	private void RefreshRightBottomState()
	{
		if (_curType == CurSelectionType.HeadIcon)
		{
			CfgPlayerAvatar cfgPlayerAvatar = _showHeadIconDataList.get_Item(_curIndex);
			bool flag = Singleton<PlayerModule>.Instance.PlayerAvatarIsUnlock(cfgPlayerAvatar.Id);
			ui.btnUse.gameObject.SetActive(flag && cfgPlayerAvatar.Id != GameDataCenter.PlayerData.avatar);
			ui.viewUsing.SetActive(cfgPlayerAvatar.Id == GameDataCenter.PlayerData.avatar);
			ui.viewUnlock.SetActive(!flag);
		}
		else if (_curType == CurSelectionType.HeadFrame)
		{
			CfgPlayerAvatarFrame cfgPlayerAvatarFrame = _showHeadFrameDataList.get_Item(_curIndex);
			bool flag2 = GameDataCenter.PlayerData.unlockAvatarFrames.Contains(cfgPlayerAvatarFrame.Id);
			ui.btnUse.gameObject.SetActive(flag2 && cfgPlayerAvatarFrame.Id != GameDataCenter.PlayerData.avatarFrame);
			ui.viewUsing.SetActive(cfgPlayerAvatarFrame.Id == GameDataCenter.PlayerData.avatarFrame);
			ui.viewUnlock.SetActive(!flag2);
		}
	}

	private void ClearCurFrame()
	{
		if (_curFrameObj != null)
		{
			UnityEngine.Object.Destroy(_curFrameObj);
			_curFrameObj = null;
		}
		_frameCid = 0;
	}

	private void OnClickBtnUse()
	{
		if (_curType == CurSelectionType.HeadIcon)
		{
			SendSetAvatar(_headIconCid).Forget();
		}
		else
		{
			SendSetAvatarFrame(_frameCid).Forget();
		}
	}

	private async UniTaskVoid SendSetAvatar(int cid)
	{
		if (cid == 0)
		{
			LogGame.LogError("设置头像错误，cid == 0");
		}
		else if ((await PlayerModule.NetCore.CS_setAvatar(cid)).IsSuccess)
		{
			ui.btnUse.gameObject.SetActive(value: false);
		}
	}

	private async UniTaskVoid SendSetAvatarFrame(int cid)
	{
		if (cid == 0)
		{
			LogGame.LogError("设置头像框错误，cid == 0");
		}
		else if ((await PlayerModule.NetCore.CS_setAvatarFrame(cid)).IsSuccess)
		{
			ui.btnUse.gameObject.SetActive(value: false);
		}
	}

	private void OnBtnClose()
	{
		Close();
	}
}

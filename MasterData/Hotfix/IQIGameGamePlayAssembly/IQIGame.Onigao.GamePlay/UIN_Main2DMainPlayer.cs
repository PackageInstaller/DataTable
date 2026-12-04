using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using NetProtocol.Enum;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_Main2DMainPlayer : UIBaseNode
{
	protected class UIB_UIN_Main2DMainPlayer
	{
		public GameObject commonPlayerHead { get; protected set; }

		public ExText text_Name { get; protected set; }

		public ExText text_Lv { get; protected set; }

		public ExButton btnPlayerSetting { get; protected set; }

		public ExButton button_Terminology { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("commonPlayerHead", out var value);
			commonPlayerHead = value;
			__binding.TryGetVariableValue<ExText>("text_Name", out var value2);
			text_Name = value2;
			__binding.TryGetVariableValue<ExText>("text_Lv", out var value3);
			text_Lv = value3;
			__binding.TryGetVariableValue<ExButton>("btnPlayerSetting", out var value4);
			btnPlayerSetting = value4;
			__binding.TryGetVariableValue<ExButton>("button_Terminology", out var value5);
			button_Terminology = value5;
		}
	}

	private UIN_CommonPlayerHead commonPlayerHead;

	protected UIB_UIN_Main2DMainPlayer ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_Main2DMainPlayer();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		commonPlayerHead = InitChildNode<UIN_CommonPlayerHead>(ui.commonPlayerHead);
	}

	protected override void OnShow()
	{
		RefreshView();
		commonPlayerHead.Show();
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnPlayerSetting.AddClickEvent(OnClickBtnPlayerSetting);
		ui.button_Terminology.AddClickEvent(OnBtnTerminology);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<PlayerInfoKey>(MsgEventType.PlayerInfoChanged, OnPlayerInfoChanged);
		uiMsgDispatcher.AddListener<int>(MsgEventType.FunctionOpen, CheckFuncOpen);
	}

	protected override void OnDispose()
	{
	}

	private void RefreshView()
	{
		commonPlayerHead.SetData(GameDataCenter.PlayerData.avatar, GameDataCenter.PlayerData.avatarFrame, GameDataCenter.PlayerData.level);
		commonPlayerHead.ShowLevel(show: false);
		ui.text_Name.text = GameDataCenter.PlayerData.playerName;
		ui.text_Lv.text = GameDataCenter.PlayerData.level.ToString();
		RefreshTerminologyState();
	}

	private void CheckFuncOpen(int functionType)
	{
		if (functionType == 10037)
		{
			RefreshTerminologyState();
		}
	}

	private void OnPlayerInfoChanged(PlayerInfoKey key)
	{
		RefreshView();
	}

	private void OnClickBtnPlayerSetting()
	{
		OpenUI<UIPlayerProfileSetting>();
	}

	private void RefreshTerminologyState()
	{
		ui.button_Terminology.SetActive(Singleton<FunctionModule>.Instance.CheckIsOpen(10037));
	}

	private void OnBtnTerminology()
	{
		if (Singleton<FunctionModule>.Instance.CheckIsOpen(10037))
		{
			OpenUI<UITerminologyArchives>();
		}
	}
}

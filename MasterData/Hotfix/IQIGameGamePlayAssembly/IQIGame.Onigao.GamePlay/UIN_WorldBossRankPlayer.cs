using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_WorldBossRankPlayer : UIBaseNode
{
	protected class UIB_UIN_WorldBossRankPlayer
	{
		public ExButton button_Sort { get; protected set; }

		public GameObject commonPlayerHead { get; protected set; }

		public GameObject tpye_Num { get; protected set; }

		public GameObject tpye_Percent { get; protected set; }

		public GameObject tpye_NoRank { get; protected set; }

		public ExImage image_Num { get; protected set; }

		public ExImage image_Level { get; protected set; }

		public ExText text_Num { get; protected set; }

		public ExText text_Percent { get; protected set; }

		public ExRawImage image_BG { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("button_Sort", out var value);
			button_Sort = value;
			__binding.TryGetVariableValue<GameObject>("commonPlayerHead", out var value2);
			commonPlayerHead = value2;
			__binding.TryGetVariableValue<GameObject>("tpye_Num", out var value3);
			tpye_Num = value3;
			__binding.TryGetVariableValue<GameObject>("tpye_Percent", out var value4);
			tpye_Percent = value4;
			__binding.TryGetVariableValue<GameObject>("tpye_NoRank", out var value5);
			tpye_NoRank = value5;
			__binding.TryGetVariableValue<ExImage>("image_Num", out var value6);
			image_Num = value6;
			__binding.TryGetVariableValue<ExImage>("image_Level", out var value7);
			image_Level = value7;
			__binding.TryGetVariableValue<ExText>("text_Num", out var value8);
			text_Num = value8;
			__binding.TryGetVariableValue<ExText>("text_Percent", out var value9);
			text_Percent = value9;
			__binding.TryGetVariableValue<ExRawImage>("image_BG", out var value10);
			image_BG = value10;
		}
	}

	private CNetCentralRank.GetRankResultData _rankData;

	private int _operationEventCfgId;

	private UIN_CommonPlayerHead _playerItem;

	protected UIB_UIN_WorldBossRankPlayer ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_WorldBossRankPlayer();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_playerItem = InitChildNode<UIN_CommonPlayerHead>(ui.commonPlayerHead);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.button_Sort.onClick.AddListener(OnClickSort);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(CNetCentralRank.GetRankResultData getRankData, int operationEventCfgId)
	{
		Show();
		_rankData = getRankData;
		_operationEventCfgId = operationEventCfgId;
		RefreshView();
	}

	private void RefreshView()
	{
		SetRawImageTexture(ui.image_BG, APIUIWorldBossMain.GetWorldBossRankBgPath(_rankData.myRanking, _rankData.rankType));
		ui.tpye_Num.SetActive(_rankData.rankType == 1);
		bool active = _rankData.myRanking > 0 && _rankData.rankType == 1;
		string worldBossRankIconPath = APIUIWorldBossRank.GetWorldBossRankIconPath(_rankData.myRanking, _rankData.rankType);
		ui.text_Num.text = _rankData.myRanking.ToString();
		if (!string.IsNullOrEmpty(worldBossRankIconPath))
		{
			ui.image_Num.SetActive(active);
			SetImageSprite(ui.image_Num, worldBossRankIconPath);
			ui.text_Num.text = "";
		}
		else
		{
			ui.image_Num.SetActive(isActive: false);
		}
		ui.tpye_Percent.SetActive(_rankData.rankType == 2);
		if (_rankData.rankType == 2)
		{
			if (!string.IsNullOrEmpty(worldBossRankIconPath))
			{
				SetImageSprite(ui.image_Level, worldBossRankIconPath);
			}
			ui.text_Percent.text = _rankData.myRanking.ToString();
		}
		ui.tpye_NoRank.SetActive(_rankData.myRanking == -1);
		_playerItem.SetData(GameDataCenter.PlayerData.avatar, GameDataCenter.PlayerData.avatarFrame, GameDataCenter.PlayerData.level);
		_playerItem.Show();
	}

	private void OnClickSort()
	{
		OpenUI<UIWorldBossRank>(UD_WorldBossRank.Create(_operationEventCfgId));
	}
}

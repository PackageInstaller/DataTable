using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_WorldBossRankPlayerInfo : UIBaseNode
{
	protected class UIB_UIN_WorldBossRankPlayerInfo
	{
		public ExImage image_BG { get; protected set; }

		public GameObject type_Num { get; protected set; }

		public GameObject type_Percent { get; protected set; }

		public GameObject type_NoRank { get; protected set; }

		public GameObject commonPlayerHead { get; protected set; }

		public ExText text_Name { get; protected set; }

		public ExText text_Lv { get; protected set; }

		public ExText text_Score { get; protected set; }

		public GameObject haveRank { get; protected set; }

		public GameObject rank_None { get; protected set; }

		public ExText text_Num { get; protected set; }

		public ExImage image_Percent { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("image_BG", out var value);
			image_BG = value;
			__binding.TryGetVariableValue<GameObject>("type_Num", out var value2);
			type_Num = value2;
			__binding.TryGetVariableValue<GameObject>("type_Percent", out var value3);
			type_Percent = value3;
			__binding.TryGetVariableValue<GameObject>("type_NoRank", out var value4);
			type_NoRank = value4;
			__binding.TryGetVariableValue<GameObject>("commonPlayerHead", out var value5);
			commonPlayerHead = value5;
			__binding.TryGetVariableValue<ExText>("text_Name", out var value6);
			text_Name = value6;
			__binding.TryGetVariableValue<ExText>("text_Lv", out var value7);
			text_Lv = value7;
			__binding.TryGetVariableValue<ExText>("text_Score", out var value8);
			text_Score = value8;
			__binding.TryGetVariableValue<GameObject>("haveRank", out var value9);
			haveRank = value9;
			__binding.TryGetVariableValue<GameObject>("rank_None", out var value10);
			rank_None = value10;
			__binding.TryGetVariableValue<ExText>("text_Num", out var value11);
			text_Num = value11;
			__binding.TryGetVariableValue<ExImage>("image_Percent", out var value12);
			image_Percent = value12;
		}
	}

	private UIN_CommonPlayerHead _playerHead;

	protected UIB_UIN_WorldBossRankPlayerInfo ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_WorldBossRankPlayerInfo();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_playerHead = InitChildNode<UIN_CommonPlayerHead>(ui.commonPlayerHead);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(CNetCentralRank.GetRankResultData rankData)
	{
		Show();
		bool flag = rankData.myRanking > 0;
		ui.haveRank.SetActive(flag);
		ui.rank_None.SetActive(!flag);
		RefreshRank(rankData, flag);
		RefreshPlayer(rankData);
	}

	private void RefreshRank(CNetCentralRank.GetRankResultData rankData, bool haveRank)
	{
		ui.image_BG.SetActive(haveRank);
		if (haveRank)
		{
			SetImageSprite(ui.image_BG, APIUIWorldBossRank.GetWorldBossRankBgPath(rankData.myRanking, rankData.rankType));
		}
		ui.type_Num.SetActive(haveRank && rankData.rankType == 1);
		ui.type_Percent.SetActive(haveRank && rankData.rankType == 2);
		ui.type_NoRank.SetActive(!haveRank);
		string worldBossRankIconPath = APIUIWorldBossRank.GetWorldBossRankIconPath(rankData.myRanking, rankData.rankType);
		ui.text_Num.text = rankData.myRanking.ToString();
		if (!string.IsNullOrEmpty(worldBossRankIconPath))
		{
			SetImageSprite(ui.image_Percent, worldBossRankIconPath);
		}
	}

	private void RefreshPlayer(CNetCentralRank.GetRankResultData rankData)
	{
		PlayerData playerData = GameDataCenter.PlayerData;
		_playerHead.SetData(playerData.avatar, playerData.avatarFrame, playerData.level);
		_playerHead.Show();
		ui.text_Name.text = playerData.playerName;
		if (!string.IsNullOrEmpty(rankData.customData))
		{
			string[] array = rankData.customData.Split(",");
			ui.text_Lv.text = array[0].ToString();
			ui.text_Score.text = array[1].ToString();
		}
	}
}

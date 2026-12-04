using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_WorldBossRank : UIBaseNode
{
	protected class UIB_UIN_WorldBossRank
	{
		public ExImage image_BG { get; protected set; }

		public GameObject type_Num { get; protected set; }

		public GameObject commonPlayerHead { get; protected set; }

		public ExText text_Name { get; protected set; }

		public ExText text_Lv { get; protected set; }

		public ExText text_Score { get; protected set; }

		public ExText text_Num { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("image_BG", out var value);
			image_BG = value;
			__binding.TryGetVariableValue<GameObject>("type_Num", out var value2);
			type_Num = value2;
			__binding.TryGetVariableValue<GameObject>("commonPlayerHead", out var value3);
			commonPlayerHead = value3;
			__binding.TryGetVariableValue<ExText>("text_Name", out var value4);
			text_Name = value4;
			__binding.TryGetVariableValue<ExText>("text_Lv", out var value5);
			text_Lv = value5;
			__binding.TryGetVariableValue<ExText>("text_Score", out var value6);
			text_Score = value6;
			__binding.TryGetVariableValue<ExText>("text_Num", out var value7);
			text_Num = value7;
		}
	}

	private UIN_CommonPlayerHead _playerHead;

	protected UIB_UIN_WorldBossRank ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_WorldBossRank();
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

	public void Show(RankingPOD rankingPOD, int ranking)
	{
		Show();
		RefreshRank(ranking);
		RefreshPlayer(rankingPOD);
	}

	private void RefreshRank(int ranking)
	{
		ui.text_Num.text = ranking.ToString();
		SetImageSprite(ui.image_BG, APIUIWorldBossRank.GetWorldBossRankBgPath(ranking, 1));
	}

	private void RefreshPlayer(RankingPOD rankingPOD)
	{
		if (rankingPOD == null)
		{
			_playerHead.Hide();
			ui.text_Name.text = string.Empty;
			ui.text_Lv.text = string.Empty;
			ui.text_Score.text = "0";
			return;
		}
		_playerHead.SetData(rankingPOD.avatar, rankingPOD.avatarFrame, rankingPOD.level);
		_playerHead.Show();
		ui.text_Name.text = rankingPOD.playerName;
		if (!string.IsNullOrEmpty(rankingPOD.customData))
		{
			string[] array = rankingPOD.customData.Split(",");
			ui.text_Lv.text = APIUIWorldBossRank.ShowWorldBossLV(array[0]);
			ui.text_Score.text = array[1].ToString();
		}
	}
}

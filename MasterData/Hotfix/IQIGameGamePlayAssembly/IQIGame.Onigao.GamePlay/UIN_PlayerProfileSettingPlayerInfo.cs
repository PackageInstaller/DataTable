using System;
using System.Globalization;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PlayerProfileSettingPlayerInfo : UIBaseNode
{
	protected class UIB_UIN_PlayerProfileSettingPlayerInfo
	{
		public ExText txtPlayerName { get; protected set; }

		public ExText txtPlayerLv { get; protected set; }

		public ExText txtPlayerExp { get; protected set; }

		public ExImage imgExpBar { get; protected set; }

		public ExText textBirthday { get; protected set; }

		public ExButton btnBirthday { get; protected set; }

		public ExText textPlayerUID { get; protected set; }

		public ExButton button_CopyPlayerUID { get; protected set; }

		public ExText textCollectHeros { get; protected set; }

		public ExText textReportTime { get; protected set; }

		public ExText textWorldBossRank { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("txtPlayerName", out var value);
			txtPlayerName = value;
			__binding.TryGetVariableValue<ExText>("txtPlayerLv", out var value2);
			txtPlayerLv = value2;
			__binding.TryGetVariableValue<ExText>("txtPlayerExp", out var value3);
			txtPlayerExp = value3;
			__binding.TryGetVariableValue<ExImage>("imgExpBar", out var value4);
			imgExpBar = value4;
			__binding.TryGetVariableValue<ExText>("textBirthday", out var value5);
			textBirthday = value5;
			__binding.TryGetVariableValue<ExButton>("btnBirthday", out var value6);
			btnBirthday = value6;
			__binding.TryGetVariableValue<ExText>("textPlayerUID", out var value7);
			textPlayerUID = value7;
			__binding.TryGetVariableValue<ExButton>("button_CopyPlayerUID", out var value8);
			button_CopyPlayerUID = value8;
			__binding.TryGetVariableValue<ExText>("textCollectHeros", out var value9);
			textCollectHeros = value9;
			__binding.TryGetVariableValue<ExText>("textReportTime", out var value10);
			textReportTime = value10;
			__binding.TryGetVariableValue<ExText>("textWorldBossRank", out var value11);
			textWorldBossRank = value11;
		}
	}

	protected UIB_UIN_PlayerProfileSettingPlayerInfo ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PlayerProfileSettingPlayerInfo();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnBirthday.onClick.AddListener(OnClickBtnBirthday);
		ui.button_CopyPlayerUID.onClick.AddListener(OnClickCopyPlayerUID);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void SetNameText(string name)
	{
		ui.txtPlayerName.text = name;
	}

	public void Refresh()
	{
		PlayerData playerData = GameDataCenter.PlayerData;
		ui.txtPlayerName.text = playerData.playerName;
		ui.txtPlayerLv.text = APIUIPlayerProfileSetting.GetPlayerLvText(playerData.level);
		int num = 0;
		if (TableCenter.playerLevel.levelMap.TryGetValue(playerData.level, out var value))
		{
			num = TableCenter.playerLevel.Get(value).Experience;
		}
		else
		{
			LogGame.LogError($"玩家等级{playerData.level}在PlayerLevel表里找不到");
		}
		ui.txtPlayerExp.text = APIUIPlayerProfileSetting.GetPlayerExpText(playerData.exp, num);
		ui.imgExpBar.fillAmount = (float)playerData.exp / (float)num;
		ui.textPlayerUID.text = playerData.guid.ToString();
		DateTime dateTime = Singleton<GameServerModule>.Instance.GetDateTime(GameDataCenter.PlayerData.createTime);
		ui.textReportTime.text = APIUIPlayerProfileSetting.ShowCreateTime(dateTime);
		ui.textWorldBossRank.text = APIUIPlayerProfileSetting.ShowWorldBossHighRank(GameDataCenter.PlayerData.worldBossHighRankType, GameDataCenter.PlayerData.worldBossHighRank);
		ui.textCollectHeros.text = APIUIPlayerProfileSetting.GetCollectHeros(Singleton<HeroModule>.Instance.ownHeroCount, Singleton<HeroModule>.Instance.openHeroCount);
		RefreshBirthday();
	}

	private void RefreshBirthday()
	{
		if (GameDataCenter.PlayerData.birthday == 0)
		{
			ui.textBirthday.text = APIUIPlayerProfileSetting.NoSetBirthTime();
			return;
		}
		DateTime birthDayDate = DateTime.ParseExact(GameDataCenter.PlayerData.birthday.ToString(), "yyyyMMdd", CultureInfo.InvariantCulture);
		ui.textBirthday.text = APIUIPlayerProfileSetting.ShowBirthTime(birthDayDate);
	}

	private void OnClickBtnBirthday()
	{
		if (GameDataCenter.PlayerData.birthdayChangeTime.Year == Singleton<GameServerModule>.Instance.ServerTime.Year)
		{
			NoticeModule.ShowNoticeNoCall(20105);
		}
		else
		{
			TrySetBirthday().Forget();
		}
	}

	private void OnClickCopyPlayerUID()
	{
		PlayerData playerData = GameDataCenter.PlayerData;
		if (playerData != null)
		{
			GUIUtility.systemCopyBuffer = playerData.guid.ToString();
			NoticeModule.ShowNotice(APIUIPlayerProfileSetting.Notice_CoptyGuid);
		}
	}

	private async UniTaskVoid TrySetBirthday()
	{
		await ManagerCenter.UI.ShowWindowAsync<UISetDate>(UD_SetDate.Create(GameDataCenter.PlayerData.birthday));
		IQIGame.Onigao.Game.UIInteractResult<int> uIInteractResult = await ManagerCenter.UI.GetInteractTaskUI<UISetDate>().AwaitOperation();
		if (uIInteractResult.type == IQIGame.Onigao.Game.UIInteractResultType.Success)
		{
			int value = uIInteractResult.value;
			if (await Singleton<PlayerModule>.Instance.CSSetBirthday(value))
			{
				RefreshBirthday();
			}
		}
	}
}

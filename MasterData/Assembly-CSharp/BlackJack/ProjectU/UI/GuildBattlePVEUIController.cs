using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattlePVEUIController : GuildBattleLevelBaseUIController
{
	[AutoBind("./Detail/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleButton;

	[AutoBind("./Detail/SweepButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sweepButton;

	[AutoBind("./Detail/SweepButton/ItemGroup/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_sweepCoinImage;

	[AutoBind("./Detail/SweepButton/ItemGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sweepCoinTxt;

	[AutoBind("./PlayerCurrency/Money/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_sweepCoinMoneyImage;

	[AutoBind("./PlayerCurrency/Money/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sweepCoinMoneyTxt;

	[AutoBind("./PlayerCurrency/Money", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sweepCoinBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_sweepCoinBtn.OnClick.AddListener(() =>
		{
			ConfigDataItemInfo sweepCoinIconItemCnf = GuildBattleUtil.GetSweepCoinIconItemCnf();
			CommonItemIconUIController.ShowDefaultItemClickDesc(sweepCoinIconItemCnf.ItemType, sweepCoinIconItemCnf.ID, gameObject);
		});
	}

	public void UpdatePveInfo(int p1, int p2)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return;
		}
		ConfigDataGuildBattlePveLevelInfo configDataGuildBattlePveLevelInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelInfo(p2);
		m_descText.text = ConfigDataUtils._0024Shb(configDataGuildBattlePveLevelInfo.DescStrKey);
		bool flag = gamePlayer._0024Ace(p1, out var _, out var _, out var _);
		m_sweepButton.GetComponent<CommonUIStateController>().SetToUIStateExtra(flag ? "Normal" : "Grey");
		m_sweepCoinImage.sprite = AssetUtility.GetSprite(GuildBattleUtil.GetSweepCoinIconPath());
		m_sweepCoinMoneyImage.sprite = m_sweepCoinImage.sprite;
		m_sweepCoinTxt.text = configDataGuildBattlePveLevelInfo.SweepCoin.ToString();
		int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_GuildBattleMaxSweepStorageCount);
		m_sweepCoinMoneyTxt.text = gamePlayer._0024tyd() + "/" + num;
		HashSet<int> hashSet = gamePlayer._0024uyd(p2);
		bool flag2 = GuildBattleMainUIUtil.isBattle();
		foreach (GuildBattleGoalUIController goal in m_goalList)
		{
			int achievementId = goal.AchievementId;
			goal.m_sweepTrans.SetActiveSafely(flag2 && hashSet.Contains(achievementId));
		}
	}
}

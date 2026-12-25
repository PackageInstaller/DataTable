using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultCtriditionStyleUICtrl : BattleResultProcessUIController
{
	private bool m_canStart;

	[AutoBind("./DeFenGroup/LevelTitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_scoreText;

	[AutoBind("./BoCiGroup/LevelTitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_completeText;

	[AutoBind("./TansuodengjiGroup/LevelTitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	[AutoBind("./DengJiGroup/LevelTitleText/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_weaponText;

	[AutoBind("./DengJiGroup/LevelTitleText1/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_advanceWeaponText;

	[AutoBind("./DengJiGroup/LevelTitleText2/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_miBaoText;

	public override bool canStart => m_canStart;

	protected override void OnStartProcess()
	{
		End();
	}

	public void UpdateView(BattleResultDataCollection p1)
	{
		m_canStart = true;
		CTriditionalStyleStatisticsInfo cTriditionalStyleStatisticsInfo = Singleton<BattleManager>.Instance.mainBattle._0024iDd().m_cTriditionalStyleStatisticsInfo;
		if (cTriditionalStyleStatisticsInfo != null)
		{
			m_scoreText.SetTextSafely(cTriditionalStyleStatisticsInfo.TotalScore);
			m_completeText.SetTextSafely(cTriditionalStyleStatisticsInfo.TotalWave);
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_OldRegionTip2);
			format = string.Format(format, cTriditionalStyleStatisticsInfo.ExploreLevel);
			m_levelText.SetTextSafely(format);
			m_weaponText.SetTextSafely(cTriditionalStyleStatisticsInfo.WeaponBufNum);
			m_advanceWeaponText.SetTextSafely(cTriditionalStyleStatisticsInfo.HighLevelBufNum);
			m_miBaoText.SetTextSafely(cTriditionalStyleStatisticsInfo.SecretItemBufNum);
		}
	}
}

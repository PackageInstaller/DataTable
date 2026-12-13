using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultBossChallengeChinaStyleUICtrl : BattleResultProcessUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainState;

	[AutoBind("./Damage/ScoreAddText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_damageText;

	[AutoBind("./FinalTitleText/FinalScoreText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_finalScoreText;

	private bool m_canStart;

	public override bool canStart => m_canStart;

	protected override void OnStartProcess()
	{
		End();
	}

	public void PlayShow()
	{
		m_mainState.SetToUIStateExtra("Show");
	}

	public void UpdateView(BattleResultDataCollection _1)
	{
		m_canStart = true;
		int num = _1.statInfo._0024mEb(GameStaticVar.gamePlayer._0024PeD());
		m_damageText.SetTextSafely(SoulAbyssUtility.GetFormatDamageNum(num));
		_1.GetIntParam("levelId", out var _2);
		ConfigDataBossChallengeLevelInfo configDataBossChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeLevelInfo(_2);
		int num2 = (int)((float)configDataBossChallengeLevelInfo.BaseScore + (float)(num * configDataBossChallengeLevelInfo.BaseScorePara) * 1f / 10000f);
		m_finalScoreText.SetTextSafely(num2);
	}
}

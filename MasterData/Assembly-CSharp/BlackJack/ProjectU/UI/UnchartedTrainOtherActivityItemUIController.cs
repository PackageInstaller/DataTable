using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class UnchartedTrainOtherActivityItemUIController : UnchartedTrainItemUIController
{
	private UnchartedOtherActivityButtonConfig m_config;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_config = GetComponent<UnchartedOtherActivityButtonConfig>();
	}

	public override void UpdateView(ConfigDataSecretsInfo _1)
	{
		m_isUnlocked = false;
		if (m_config != null)
		{
			m_isUnlocked = GameStaticVar.gamePlayer._0024bUD(m_config.gameFuncType, out m_errorCode);
		}
		m_highLightStateCtrl.SetToUIStateExtra("Hide");
		m_greyStateCtrl.SetToUIStateExtra(m_isUnlocked ? "Normal" : "Grey", true);
		UpdateRewardCountText();
	}

	protected override void OnBtnClicked()
	{
		if (!m_isUnlocked)
		{
			GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_None;
			if (m_config != null)
			{
				gameFunctionType = m_config.gameFuncType;
			}
			CommonUtility.ShoGameFunctionOpenMessage(gameFunctionType);
		}
		else if (m_config != null && actionOnOtherActivityBtnClicked != null)
		{
			actionOnOtherActivityBtnClicked(m_config.gameFuncType);
		}
	}

	public override bool CheckActive()
	{
		if (m_config != null)
		{
			return m_config.CheckActive();
		}
		return false;
	}

	public override bool CheckTopType(SecretsTopType _1)
	{
		if (m_config != null && _1 == SecretsTopType.SecretsTopType_DailyLimit)
		{
			return true;
		}
		return false;
	}

	public override void UpdateRedMark()
	{
		bool flag = false;
		if (m_config != null)
		{
			flag = UnchartedUIUtility.NeedShowRedMarkByGameFunction(m_config.gameFuncType);
		}
		m_redMark.SetActiveSafely(flag);
	}
}

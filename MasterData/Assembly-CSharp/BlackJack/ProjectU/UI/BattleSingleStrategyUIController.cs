using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleSingleStrategyUIController : UIControllerBase
{
	[AutoBind("./TopicText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_strategyTitle;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_strategyDesc;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_strategyDesc.OnLinkClick.AddListener(OnContentLinkTextClick);
	}

	public void FillInfo(int _1)
	{
		ConfigDataStrategyContent configDataStrategyContent = ConfigDataLoader.Instance.GetConfigDataStrategyContent(_1);
		if (configDataStrategyContent == null)
		{
			m_strategyTitle.SetTextSafely(string.Empty);
			m_strategyDesc.SetContentText(string.Empty);
		}
		else
		{
			m_strategyTitle.SetTextSafely(configDataStrategyContent.Title);
			m_strategyDesc.SetContentText(configDataStrategyContent.Desc);
		}
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		UIUtility.OnContentLinkTextClick(_1, _1, m_strategyDesc.gameObject);
	}
}

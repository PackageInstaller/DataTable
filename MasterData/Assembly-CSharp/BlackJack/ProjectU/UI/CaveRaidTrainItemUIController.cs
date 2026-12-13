using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CaveRaidTrainItemUIController : UnchartedTrainItemUIController
{
	[AutoBind("./ExploreState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_exploreState;

	public override void UpdateView(ConfigDataSecretsInfo _1)
	{
		base.UpdateView(_1);
		UpdateState();
	}

	public void UpdateState()
	{
		MountainSeasonState mountainSeasonState = GameStaticVar.gamePlayer._0024Myd();
		string text = string.Empty;
		switch (mountainSeasonState)
		{
		case MountainSeasonState.NotStart:
			text = "Count";
			break;
		case MountainSeasonState.Working:
			text = "Exploring";
			break;
		case MountainSeasonState.Completed:
			text = "Complete";
			break;
		}
		m_exploreState.SetToUIStateExtra(text);
	}

	public override void UpdateDaily()
	{
		base.UpdateDaily();
		UpdateState();
	}
}

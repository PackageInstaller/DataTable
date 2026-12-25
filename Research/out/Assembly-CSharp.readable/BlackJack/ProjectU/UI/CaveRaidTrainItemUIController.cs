using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CaveRaidTrainItemUIController : UnchartedTrainItemUIController
{
	[AutoBind("./ExploreState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_exploreState;

	public override void UpdateView(ConfigDataSecretsInfo p1)
	{
		base.UpdateView(p1);
		UpdateState();
	}

	public void UpdateState()
	{
		MountainSeasonState mountainSeasonState = GameStaticVar.gamePlayer._0024Ozd();
		string p = string.Empty;
		switch (mountainSeasonState)
		{
		case MountainSeasonState.NotStart:
			p = "Count";
			break;
		case MountainSeasonState.Working:
			p = "Exploring";
			break;
		case MountainSeasonState.Completed:
			p = "Complete";
			break;
		}
		m_exploreState.SetToUIStateExtra(p);
	}

	public override void UpdateDaily()
	{
		base.UpdateDaily();
		UpdateState();
	}
}

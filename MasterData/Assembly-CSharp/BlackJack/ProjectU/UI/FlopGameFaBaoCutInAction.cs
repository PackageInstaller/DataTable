using BlackJack.ConfigData;
using BlackJack.ProjectU.Tick;

namespace BlackJack.ProjectU.UI;

public class FlopGameFaBaoCutInAction : FlopGameCommonAction
{
	protected override void OnStart()
	{
		ConfigDataTearlessGateFaBaoFacultyInfo classParam = GetClassParam<ConfigDataTearlessGateFaBaoFacultyInfo>("ConfigDataTearlessGateFaBaoFacultyInfo");
		GameTask.ShowFaBaoCutIn(classParam, null);
		Singleton<TimerManager>.Instance.Start(1f, End);
	}
}

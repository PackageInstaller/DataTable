using BlackJack.BJFramework.Runtime.Prefab;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DailyMissionItemUIController : MissionItemUIController
{
	[AutoBind("./BGImages/TitleImage1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_noviceTxt;

	protected override void FillProgressInfo(float _1, float _1, bool _1, bool _1)
	{
		base.FillProgressInfo(_1, _1, _1, _1);
		m_noviceTxt.text = $"活跃:{((m_missionInfo.PostEventList.Count > 0) ? m_missionInfo.PostEventList.get_Item(0).P1 : 0)}";
	}
}

using BlackJack.BJFramework.Runtime.Prefab;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DailyMissionItemUIController : MissionItemUIController
{
	[AutoBind("./BGImages/TitleImage1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_noviceTxt;

	protected override void FillProgressInfo(float p1, float p2, bool p3, bool p4)
	{
		base.FillProgressInfo(p1, p2, p3, p4);
		m_noviceTxt.text = $"活跃:{((m_missionInfo.PostEventList.Count > 0) ? m_missionInfo.PostEventList.get_Item(0).P1 : 0)}";
	}
}

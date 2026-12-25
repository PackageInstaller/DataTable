using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class WorldShortStateBtn : MonoBehaviour
{
	public enum WorldShortStateEnum
	{
		None,
		Activity,
		SpringFestival
	}

	private WorldShortStateEnum m_shortStateEnum;

	public void SetShortStateEnum(WorldShortStateEnum p1)
	{
		m_shortStateEnum = p1;
	}

	private void OnEnable()
	{
		UpdateState();
	}

	private void UpdateState()
	{
		CommonUIStateController component = gameObject.GetComponent<CommonUIStateController>();
		if (!(component == null) && m_shortStateEnum != WorldShortStateEnum.None && m_shortStateEnum == WorldShortStateEnum.SpringFestival)
		{
			bool flag = FestivalUtility.CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestival, p2: false) && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SpringFestival, p2: false);
			if (component.GetUIStateDescByName("SpringFest") != null)
			{
				component.SetToUIStateExtra(flag ? "SpringFest" : "Normal");
			}
		}
	}
}

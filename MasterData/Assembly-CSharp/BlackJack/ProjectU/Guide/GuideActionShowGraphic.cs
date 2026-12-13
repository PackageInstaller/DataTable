using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ShowGraphic)]
public class GuideActionShowGraphic : GuideAction
{
	private List<int> m_idList = new List<int>();

	protected override List<int> CreateEnableInputList()
	{
		return new List<int> { 0 };
	}

	protected override void OnHandle()
	{
		Debug.Log("StartGuide: ShowGraphic");
		m_idList.Clear();
		if (paramCount == 0)
		{
			End();
			return;
		}
		for (int i = 0; i < paramCount; i++)
		{
			m_idList.Add(GetParam<int>(i));
		}
		Singleton<EventManager>.Instance._0024qNb(EventID.GuideGraphicShowEnd, OnGraphicShowEnd);
		Singleton<EventManager>.Instance._0024VNb(EventID.GuideGraphicShow, m_idList);
	}

	private void OnGraphicShowEnd()
	{
		End();
	}

	protected override void OnEnd()
	{
		base.OnEnd();
		Singleton<EventManager>.Instance._0024SNb(EventID.GuideGraphicShowEnd, OnGraphicShowEnd);
	}
}

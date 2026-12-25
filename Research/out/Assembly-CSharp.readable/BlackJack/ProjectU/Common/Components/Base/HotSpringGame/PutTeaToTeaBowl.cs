using System;

namespace BlackJack.ProjectU.Common.Components.Base.HotSpringGame;

[Serializable]
public class PutTeaToTeaBowl : Command
{
	public TeaCup.TeaType m_teaType;

	public override void _0024RoE(GameInstance p1)
	{
		if (!p1.m_gameContext.m_enableTeaWish)
		{
			DebugUtility._0024WDb("未开启茶类愿望");
			return;
		}
		p1.m_gameContext.m_hotSpringTeaBowl._0024uXc(new TeaCup
		{
			m_teaType = m_teaType,
			m_state = TeaCup.State.Init
		});
		p1._0024xxc(p1._0024Vxc<TeaBurnStartEvent>());
	}
}

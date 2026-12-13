using System;

namespace BlackJack.ProjectU.Common.Components.Base.HotSpringGame;

[Serializable]
public class PutTeaToTeaBowl : Command
{
	public TeaCup.TeaType m_teaType;

	public override void _0024anE(GameInstance _1)
	{
		if (!_1.m_gameContext.m_enableTeaWish)
		{
			DebugUtility._0024rdb("未开启茶类愿望");
			return;
		}
		_1.m_gameContext.m_hotSpringTeaBowl._0024zWc(new TeaCup
		{
			m_teaType = m_teaType,
			m_state = TeaCup.State.Init
		});
		_1._0024cWc(_1._0024AWc<TeaBurnStartEvent>());
	}
}

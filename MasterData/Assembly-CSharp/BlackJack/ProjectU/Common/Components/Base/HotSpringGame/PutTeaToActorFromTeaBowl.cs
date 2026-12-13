using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.HotSpringGame;

public class PutTeaToActorFromTeaBowl : Command
{
	public int m_charId;

	public override void _0024JFE(GameInstance _1)
	{
		if (!_1.m_gameContext.m_enableTeaWish)
		{
			DebugUtility._0024Pdb("未开启茶类愿望");
			return;
		}
		TeaCup teaCup = _1.m_gameContext.m_hotSpringTeaBowl._0024CSc();
		if (teaCup == null)
		{
			DebugUtility._0024Pdb("没有茶可以取");
			return;
		}
		HotSpringActor hotSpringActor = _1._0024rsc(m_charId);
		if (hotSpringActor == null)
		{
			DebugUtility._0024Pdb("角色不存在 charId:{0}", m_charId);
		}
		else if (!hotSpringActor.m_currentWishData.HasValue)
		{
			DebugUtility._0024Pdb("角色当前没有愿望");
		}
		else if (hotSpringActor.m_currentWishData.Value.m_wishType != HotSpringGameWishType.HotSpringGameWishType_Tea || hotSpringActor.m_currentWishData.Value.m_teaType != teaCup.m_teaType)
		{
			AngerEvent angerEvent = _1._0024Esc<AngerEvent>();
			angerEvent.m_charId = m_charId;
			_1._0024gsc(angerEvent);
		}
		else
		{
			hotSpringActor._0024xsc();
		}
	}
}

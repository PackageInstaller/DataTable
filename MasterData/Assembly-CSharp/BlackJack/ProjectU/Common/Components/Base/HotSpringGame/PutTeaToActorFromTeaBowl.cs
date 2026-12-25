using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.HotSpringGame;

public class PutTeaToActorFromTeaBowl : Command
{
	public int m_charId;

	public override void _0024RoE(GameInstance p1)
	{
		if (!p1.m_gameContext.m_enableTeaWish)
		{
			DebugUtility._0024WDb("未开启茶类愿望");
			return;
		}
		TeaCup teaCup = p1.m_gameContext.m_hotSpringTeaBowl._0024TXc();
		if (teaCup == null)
		{
			DebugUtility._0024WDb("没有茶可以取");
			return;
		}
		HotSpringActor hotSpringActor = p1._0024iXc(m_charId);
		if (hotSpringActor == null)
		{
			DebugUtility._0024WDb("角色不存在 charId:{0}", m_charId);
		}
		else if (!hotSpringActor.m_currentWishData.HasValue)
		{
			DebugUtility._0024WDb("角色当前没有愿望");
		}
		else if (hotSpringActor.m_currentWishData.Value.m_wishType != HotSpringGameWishType.HotSpringGameWishType_Tea || hotSpringActor.m_currentWishData.Value.m_teaType != teaCup.m_teaType)
		{
			AngerEvent angerEvent = p1._0024Vxc<AngerEvent>();
			angerEvent.m_charId = m_charId;
			p1._0024xxc(angerEvent);
		}
		else
		{
			hotSpringActor._0024oXc();
		}
	}
}

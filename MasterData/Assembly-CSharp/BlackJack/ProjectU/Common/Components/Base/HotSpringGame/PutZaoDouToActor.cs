using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.HotSpringGame;

public class PutZaoDouToActor : Command
{
	public int m_charId;

	public override void _0024anE(GameInstance _1)
	{
		HotSpringActor hotSpringActor = _1._0024nWc(m_charId);
		if (hotSpringActor == null)
		{
			DebugUtility._0024rdb("角色不存在 charId:{0}", m_charId);
		}
		else if (!hotSpringActor.m_currentWishData.HasValue)
		{
			DebugUtility._0024rdb("角色当前没有愿望");
		}
		else if (hotSpringActor.m_currentWishData.Value.m_wishType != HotSpringGameWishType.HotSpringGameWishType_ZaoDou)
		{
			AngerEvent angerEvent = _1._0024AWc<AngerEvent>();
			angerEvent.m_charId = m_charId;
			_1._0024cWc(angerEvent);
		}
		else
		{
			hotSpringActor._0024tWc();
		}
	}
}

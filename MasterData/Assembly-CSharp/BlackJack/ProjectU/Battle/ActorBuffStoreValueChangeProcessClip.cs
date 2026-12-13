using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ActorBuffStoreValueChangeProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		ActionProcessActorBuffStoreValueChange process = m_actionProcess as ActionProcessActorBuffStoreValueChange;
		if (process != null && process.m_owner != null)
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(process.m_owner._0024AFC());
			if (actor != null)
			{
				Buf buf = actor.Bufs.Find((Buf buf2) => buf2.BufInstanceId == process.m_bufInstanceId);
				if (buf != null)
				{
					BuffStoreValue storeValue = buf.StoreValue;
					storeValue.m_isStoreValue = true;
					storeValue.m_storeValue1 = process.m_storeValue1;
					storeValue.m_storeValue2 = process.m_storeValue2;
					storeValue.m_storeValue3 = process.m_storeValue3;
					storeValue.m_storeValue4 = process.m_storeValue4;
					storeValue.m_storeValue5 = process.m_storeValue5;
					buf.StoreValue = storeValue;
				}
			}
		}
		End();
	}
}

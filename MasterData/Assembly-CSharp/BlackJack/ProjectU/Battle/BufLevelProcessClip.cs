using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class BufLevelProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessBufLevel actionProcessBufLevel))
		{
			End();
			return;
		}
		int num = actionProcessBufLevel.m_owner._0024wgC();
		BattleActorInfoManager.Instance.AttachActorBuf(num, actionProcessBufLevel.m_bufInstanceId, actionProcessBufLevel.m_bufId, actionProcessBufLevel.m_bufLevel, actionProcessBufLevel.m_lifeTime);
		Singleton<EventManager>.Instance._0024BOb(EventID.UIAttachActorBuf, num);
		Singleton<EventManager>.Instance._0024cOb(EventID.SceneUpdateActorBufLevel, num, actionProcessBufLevel.m_bufInstanceId);
		End();
	}
}

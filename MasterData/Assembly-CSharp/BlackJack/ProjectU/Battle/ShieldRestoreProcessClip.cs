using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class ShieldRestoreProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		int num = m_actionProcess.m_owner._0024AFC();
		int num2 = ((BattleActorChar)m_actionProcess.m_owner)._0024XjC();
		Debug.LogError($"[Tip] 护甲充能, ActorId: {num}");
		BattleActorInfoManager.Instance.UpdateActorHp(num, 0, num2);
		ActorDamageParam actorDamageParam = new ActorDamageParam
		{
			m_actorId = num,
			m_value = num2,
			m_isDamage = false,
			m_restraint = 0,
			m_isCritical = false,
			m_shieldRestore = true
		};
		Singleton<EventManager>.Instance._0024VNb(EventID.SceneBloodValueChange, actorDamageParam);
		End();
	}
}

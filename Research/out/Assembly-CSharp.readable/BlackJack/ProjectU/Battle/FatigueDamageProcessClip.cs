using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class FatigueDamageProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (isInstant)
		{
			End();
			return;
		}
		ActionProcessSouShenFatigueDamage process = m_actionProcess as ActionProcessSouShenFatigueDamage;
		if (process == null)
		{
			End();
		}
		else if (process.m_controllerId != BattleStaticVar.hostTeamControllerId)
		{
			BattleCardShowUITask.StartTask(new CardRecord
			{
				Type = RecordType.RecordType_FatigueDamage,
				ControllerId = process.m_controllerId,
				P1 = process.m_factor
			}, () =>
			{
				AfterCardShow(process);
			});
		}
		else
		{
			FatigueDamageUITask.StartUITask(() =>
			{
				AfterCardShow(process);
			}, process.m_factor);
		}
	}

	private void AfterCardShow(ActionProcessSouShenFatigueDamage p1)
	{
		BattleActorInfo refinerActorInfo = BattleActorInfoManager.Instance.GetRefinerActorInfo(p1.m_controllerId);
		if (refinerActorInfo == null)
		{
			DelayEnd(0.1f);
			return;
		}
		MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(refinerActorInfo.RawLocation, p2: true, p3: false, () =>
		{
			DelayEnd(0.1f);
		});
	}
}

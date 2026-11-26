using Azur.Gameplay.Log;
using Gameplay.Modules.HomeDorm;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.DormProcess;

public class DormProcessCharacterWipeMixer : PlayableBehaviour
{
	public int lastInputIndex = -1;

	public HomeDormWipePlayCtrl control { get; private set; }

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (control == null)
		{
			HomeDormWipePlayCtrl homeDormWipePlayCtrl = (control = AzurWorld.HomeDormPlayMgr.GetAddDormPlayCtrl(typeof(HomeDormWipePlayCtrl)) as HomeDormWipePlayCtrl);
		}
		if (control == null)
		{
			MJLog.LogError("[擦拭玩法] 没有成功创建或获取 HomeDormWipePlayCtrl", ELogModule.Home);
			return;
		}
		int num = -1;
		for (int i = 0; i < playable.GetInputCount(); i++)
		{
			if (!Mathf.Approximately(playable.GetInputWeight(i), 0f))
			{
				num = i;
			}
		}
		if (lastInputIndex == -1 && num >= 0)
		{
			DormProcessCharacterWipeBehaviour behaviour = ((ScriptPlayable<DormProcessCharacterWipeBehaviour>)playable.GetInput(num)).GetBehaviour();
			DormProcessCharacterActor dormProcessCharacterActor = playerData as DormProcessCharacterActor;
			if (dormProcessCharacterActor == null)
			{
				MJLog.LogError("宿舍擦拭玩法 actor获取失败", ELogModule.Home);
				return;
			}
			control.OnCharacterWipeBehaviourStartInput(behaviour.config, dormProcessCharacterActor);
		}
		lastInputIndex = num;
	}
}

using Azur.Gameplay.Log;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.DormProcess;

public class DormProcessCharacterAddWetnessMixer : PlayableBehaviour
{
	public int lastInputIndex = -1;

	public HomeDormRole homeDormRole { get; private set; }

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (this.homeDormRole == null)
		{
			HomeDormRole homeDormRole = (this.homeDormRole = AzurWorld.HomeDormMgr.OnGetDormRole());
		}
		if (this.homeDormRole == null)
		{
			MJLog.LogError("宿舍擦拭玩法 DormProcessCharacterAddWetnessMixer 获取homeDormRole失败", ELogModule.Home);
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
			DormProcessCharacterAddWetnessBehaviour behaviour = ((ScriptPlayable<DormProcessCharacterAddWetnessBehaviour>)playable.GetInput(num)).GetBehaviour();
			AddHomeDormRoleWetness(behaviour.config.addWetnessValue);
		}
		lastInputIndex = num;
	}

	private void AddHomeDormRoleWetness(float addWetnessValue)
	{
		float num = homeDormRole.GetWetness() + addWetnessValue;
		num = ((num > 1f) ? 1f : num);
		homeDormRole.SetWetness(num);
	}
}

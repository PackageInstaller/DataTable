using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Gameplay.Modules.ScreenGuide;

public class ScreenGuidePetCatchItem : ScreenGuideBaseItem
{
	public ScreenGuidePetCatchItemInfo info;

	public override EScreenGuideLogicType logicType => EScreenGuideLogicType.PetCatchTarget;

	public int EntityId => info.entityId;

	protected override void InitArgs(VarList args)
	{
		if (args != null && args.count < 6)
		{
			MJLog.LogError("[ScreenGuidePetCatchItem][InitArgs] 参数不足，缺少抓宠目标追踪参数，当前参数长度：{0}", args.count, ELogModule.ScreenGuide);
			return;
		}
		int index = 0;
		info = new ScreenGuidePetCatchItemInfo
		{
			entityId = args.GetInt(index++),
			hitPoint = args.GetV3(index++),
			offsetY = args.GetFloat(index++),
			success = args.GetBool(index++),
			initCount = args.GetInt(index++),
			maxJumpTimes = args.GetInt(index)
		};
		TryGetGuidePos(out var _);
	}

	public override bool TryGetGuidePos(out Vector3 guidePos)
	{
		guidePos = info.hitPoint + Vector3.up * info.offsetY;
		return true;
	}

	public override void OnReset()
	{
		base.OnReset();
		info = default;
	}
}

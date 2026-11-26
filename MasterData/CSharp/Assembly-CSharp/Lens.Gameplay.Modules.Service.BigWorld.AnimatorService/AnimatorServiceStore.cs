using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.Service.BigWorld.AnimatorService;

public class AnimatorServiceStore : BaseStore
{
	private Dictionary<ulong, AnimatorInfo> m_AnimatorInfos = new Dictionary<ulong, AnimatorInfo>();

	private Dictionary<ulong, Dictionary<int, FsmParamChange>> m_Params = new Dictionary<ulong, Dictionary<int, FsmParamChange>>();

	public override void Initialize()
	{
	}

	public override void Clear()
	{
		m_AnimatorInfos.Clear();
		m_Params.Clear();
	}

	public void StoreAnimatorInfo(AnimatorInfo animatorInfo)
	{
		m_AnimatorInfos.set_Item(animatorInfo.targetId, animatorInfo);
		(EntityManager.GetAliveEntityByUUID(animatorInfo.targetId)?.GetEntity<AliveEntity>())?.animatorNetWork?.OnAnimClipSync(animatorInfo);
	}

	public void StoreParamChange(FsmParamChange paramChange)
	{
		if (!m_Params.TryGetValue(paramChange.targetId, out var value))
		{
			value = AzurCollectionPool<Dictionary<int, FsmParamChange>, KeyValuePair<int, FsmParamChange>>.Get();
			m_Params.set_Item(paramChange.targetId, value);
		}
		value.set_Item((int)paramChange.paramNameIndex, paramChange);
		(EntityManager.GetAliveEntityByUUID(paramChange.targetId)?.GetEntity<AliveEntity>())?.animatorNetWork?.OnAnimParamSync(paramChange);
	}

	public void GetAnimatorShot(ulong uuid)
	{
	}
}

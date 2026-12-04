using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class ApplyHealInfo : IResetable
{
	public uint TargetEntityId;

	public uint CasterEntityId;

	public FHealNum HealNum;

	public EHealWay HealWay;

	public uint OriginalSenderId;

	public FHealNum RealHealNum;

	private GamePlayTagContainerCfg HealTag;

	public bool IsOverHealToArmor;

	public BDSource BDSource;

	public void SetGamePlayTagContainer(World world, List<int> tags)
	{
		HealTag = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		HealTag.Initialize(tags.Count);
		HealTag.AddTagListToContainer(world, tags);
	}

	public GamePlayTagContainerCfg GetGamePlayTagContainer()
	{
		return HealTag;
	}

	public void Reset()
	{
		TargetEntityId = 0u;
		CasterEntityId = 0u;
		HealNum = default;
		HealWay = EHealWay.Default;
		OriginalSenderId = 0u;
		RealHealNum = default;
		CommonObjectPool.Instance().RecycleToPool(ref HealTag);
		HealTag = null;
		IsOverHealToArmor = false;
		BDSource = default;
	}
}

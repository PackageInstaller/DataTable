using System;
using System.Collections.Generic;
using System.ComponentModel;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class HeroReboundBehaviorData : SkillBehaviorData, IElementSkillBehaviourData
{
	public enum ReboundType
	{
		[Description("普通反制")]
		Normal = 0,
		[Description("连续反制")]
		Consecutive = 1,
		[Description("子弹反制")]
		Bullet = 2,
		[Description("无")]
		None = 4
	}

	[Serializable]
	public class ReboundConfig
	{
		public List<TElementParams> injectToTargetElements = new List<TElementParams>();

		public List<TElementParams> injectToSelfElements = new List<TElementParams>();

		public int skillId;

		public int subSkillIndex;

		public bool enableTrackGroupWhitelist;

		public int whitelistTrackGroups;

		public int priority;
	}

	public ReboundConfig normalReboundConfig = new ReboundConfig();

	public ReboundConfig consecutiveReboundConfig = new ReboundConfig();

	public ReboundConfig bulletReboundConfig = new ReboundConfig();

	public int supportedReboundTypes;

	public bool IgnoreReboundMark;

	public ReboundConfig ignoreReboundMarkConfig = new ReboundConfig();

	public override Type runtimeType => typeof(HeroReboundBehavior);

	public override bool runOnRemote => false;

	public bool IsReboundTypeSupported(ReboundType type)
	{
		if (IgnoreReboundMark)
		{
			return true;
		}
		return (supportedReboundTypes & (1 << (int)type)) != 0;
	}

	public ReboundConfig GetReboundConfig(ReboundType type)
	{
		if (IgnoreReboundMark)
		{
			return ignoreReboundMarkConfig;
		}
		return type switch
		{
			ReboundType.Normal => normalReboundConfig, 
			ReboundType.Consecutive => consecutiveReboundConfig, 
			ReboundType.Bullet => bulletReboundConfig, 
			_ => null, 
		};
	}

	public void CollectReferencedElements(HashSet<TElementParams> referencedElements)
	{
		if (IgnoreReboundMark && ignoreReboundMarkConfig != null)
		{
			foreach (TElementParams injectToTargetElement in ignoreReboundMarkConfig.injectToTargetElements)
			{
				injectToTargetElement?.CollectReferencedElements(referencedElements);
			}
			{
				foreach (TElementParams injectToSelfElement in ignoreReboundMarkConfig.injectToSelfElements)
				{
					injectToSelfElement?.CollectReferencedElements(referencedElements);
				}
				return;
			}
		}
		if (IsReboundTypeSupported(ReboundType.Normal) && normalReboundConfig != null)
		{
			foreach (TElementParams injectToTargetElement2 in normalReboundConfig.injectToTargetElements)
			{
				injectToTargetElement2?.CollectReferencedElements(referencedElements);
			}
			foreach (TElementParams injectToSelfElement2 in normalReboundConfig.injectToSelfElements)
			{
				injectToSelfElement2?.CollectReferencedElements(referencedElements);
			}
		}
		if (IsReboundTypeSupported(ReboundType.Consecutive) && consecutiveReboundConfig != null)
		{
			foreach (TElementParams injectToTargetElement3 in consecutiveReboundConfig.injectToTargetElements)
			{
				injectToTargetElement3?.CollectReferencedElements(referencedElements);
			}
			foreach (TElementParams injectToSelfElement3 in consecutiveReboundConfig.injectToSelfElements)
			{
				injectToSelfElement3?.CollectReferencedElements(referencedElements);
			}
		}
		if (!IsReboundTypeSupported(ReboundType.Bullet) || bulletReboundConfig == null)
		{
			return;
		}
		foreach (TElementParams injectToTargetElement4 in bulletReboundConfig.injectToTargetElements)
		{
			injectToTargetElement4?.CollectReferencedElements(referencedElements);
		}
		foreach (TElementParams injectToSelfElement4 in bulletReboundConfig.injectToSelfElements)
		{
			injectToSelfElement4?.CollectReferencedElements(referencedElements);
		}
	}

	public List<TElementParams> GetDirectlyUsedElements()
	{
		List<TElementParams> list = new List<TElementParams>();
		if (IgnoreReboundMark && ignoreReboundMarkConfig != null)
		{
			list.AddRange(ignoreReboundMarkConfig.injectToTargetElements);
			list.AddRange(ignoreReboundMarkConfig.injectToSelfElements);
		}
		else
		{
			if (IsReboundTypeSupported(ReboundType.Normal) && normalReboundConfig != null)
			{
				list.AddRange(normalReboundConfig.injectToTargetElements);
				list.AddRange(normalReboundConfig.injectToSelfElements);
			}
			if (IsReboundTypeSupported(ReboundType.Consecutive) && consecutiveReboundConfig != null)
			{
				list.AddRange(consecutiveReboundConfig.injectToTargetElements);
				list.AddRange(consecutiveReboundConfig.injectToSelfElements);
			}
			if (IsReboundTypeSupported(ReboundType.Bullet) && bulletReboundConfig != null)
			{
				list.AddRange(bulletReboundConfig.injectToTargetElements);
				list.AddRange(bulletReboundConfig.injectToSelfElements);
			}
		}
		return list;
	}
}

using System;
using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[BuffType(EBuffTypeEnum.ExtraPropertyChange)]
public class ExtraPropertyChangeBuff : BuffBase
{
	[Serializable]
	public struct ExtraPropertyModifier : IResetable
	{
		private GamePlayTagContainerCfg extraPropertyTags;

		public EGamePlayTagMatchType matchType;

		public EModifyType modifyType;

		public float modifyNum;

		public float ApplyPropertyModifer(World world, GamePlayTagContainerCfg buffTag, float value, int stack)
		{
			float result = value;
			if (buffTag != null && !buffTag.HasTagByMatchType(world, extraPropertyTags, matchType))
			{
				return result;
			}
			if (modifyType == EModifyType.Add)
			{
				result = value + modifyNum * (float)stack;
			}
			else if (modifyType == EModifyType.Multiplication)
			{
				result = value * modifyNum * (float)stack;
			}
			return result;
		}

		public ExtraPropertyModifier(World world, float _modifyNum, EModifyType _modifyType, EGamePlayTagMatchType _matchType, List<int> tags)
		{
			modifyNum = _modifyNum;
			modifyType = _modifyType;
			matchType = _matchType;
			extraPropertyTags = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
			extraPropertyTags.Initialize(tags.Count);
			extraPropertyTags.AddTagListToContainer(world, tags);
		}

		public void Reset()
		{
			CommonObjectPool.Instance().RecycleToPool(ref extraPropertyTags);
			extraPropertyTags = null;
		}
	}

	private ExtraPropertyModifier? extraPropertyModifier;

	public override void OnCreate()
	{
	}

	protected override void OnExecute()
	{
		if (AttchWorld != null)
		{
			EModifyType modifyType = ((buffModel.buffCfg.LogicParamB.Count > 0) ? ((EModifyType)buffModel.buffCfg.LogicParamB[0]) : EModifyType.Add);
			float modifyNum = ((buffModel.buffCfg.EffectParamA.Count > 0) ? ((float)buffModel.buffCfg.EffectParamA[0] / 1000f) : 0f);
			EGamePlayTagMatchType matchType = ((buffModel.buffCfg.LogicParamC.Count > 0) ? ((EGamePlayTagMatchType)buffModel.buffCfg.LogicParamC[0]) : EGamePlayTagMatchType.HasAny);
			extraPropertyModifier = new ExtraPropertyModifier(AttchWorld, modifyNum, modifyType, matchType, buffModel.buffCfg.LogicParamA);
			carrierEntity.GetComponent<BuffComponent>().AppendBuffData.ExtraPropertyChangeList.Add(buffID);
			(carrierEntity?.GetComponent<PropertyComponent, Game>())?.SetAllPropertyCacheDirty(AttchWorld, ignoreEvent: true);
		}
	}

	public float ApplyModifier(World world, GamePlayTagContainerCfg buffTag, float value)
	{
		float num = value;
		if (extraPropertyModifier.HasValue)
		{
			num = extraPropertyModifier.Value.ApplyPropertyModifer(world, buffTag, num, stack);
		}
		return num;
	}

	public override void OnRemove()
	{
		base.OnRemove();
		carrierEntity.GetComponent<BuffComponent>().AppendBuffData.ExtraPropertyChangeList.Remove(buffID);
		(carrierEntity?.GetComponent<PropertyComponent, Game>())?.SetAllPropertyCacheDirty(AttchWorld, ignoreEvent: true);
	}

	protected override void OnClientReconnected(in FBuffForceRepInfo _)
	{
		OnExecute();
	}

	public override void Reset()
	{
		base.Reset();
		extraPropertyModifier = null;
	}
}

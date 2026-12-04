using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public abstract class ConditionCheckBase : IConditionCheckBase, IResetable
{
	public enum EConditionCheckConfigType
	{
		ConditionCheck,
		PassiveSkill
	}

	public struct ConditionCheckInitParam
	{
		public int Id;

		public int Source;

		public int Type;

		public int CheckLogic;

		public List<int> ParamA;

		public List<int> ParamB;

		public EConditionCheckConfigType ConfigType;
	}

	protected int source;

	public void Init(World world, ConditionCheck config)
	{
		source = config.Source;
		OnInit(world, new ConditionCheckInitParam
		{
			Id = config.Id,
			Source = config.Source,
			Type = config.Type,
			CheckLogic = config.CheckLogic,
			ParamA = config.ParamA,
			ParamB = config.ParamB,
			ConfigType = EConditionCheckConfigType.ConditionCheck
		});
	}

	public void InitFromPassiveSkill(World world, ConditionCheckInitParam initParam)
	{
		source = initParam.Source;
		OnInit(world, initParam);
	}

	protected abstract void OnInit(World world, ConditionCheckInitParam initParam);

	public bool CheckCondition(World world, ConditionCheckContext context, int depth)
	{
		uint targetId = GetTargetId(world, source, context.SelfId, context.OpponentId, context.CasterId);
		if (targetId == 0 || world.GetEntity(targetId) == null)
		{
			return false;
		}
		return OnCheckCondition(world, targetId, context, depth + 1);
	}

	protected static uint GetTargetId(World world, int source, uint selfId, uint opponentId, uint casterId)
	{
		return source switch
		{
			0 => selfId, 
			1 => opponentId, 
			2 => casterId, 
			3 => GetAbilityTargetEntityId(world, selfId), 
			_ => selfId, 
		};
	}

	private static uint GetAbilityTargetEntityId(World world, uint entityId)
	{
		Entity entity = world.GetEntity(entityId);
		return ((entity == null) ? ((uint?)null) : entity.GetComponent<PlayerAimViewComponent>()?.AbilityTargetEntityId).GetValueOrDefault();
	}

	protected abstract bool OnCheckCondition(World world, uint targetId, ConditionCheckContext context, int depth);

	public void Reset()
	{
		source = 0;
		OnReset();
	}

	protected abstract void OnReset();
}

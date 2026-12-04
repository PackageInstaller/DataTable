using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class TotemComponent : TComponent
{
	private Totem totem;

	private SkillEffective_Totem_ConfigData _config;

	private SkillEffectiveContext _context;

	public void Initialize(SkillEffective_Totem_ConfigData totemConfig, SkillEffectiveContext context)
	{
		_config = totemConfig;
		_context = ClassPool<SkillEffectiveContext>.Get();
		_context.skill = context.skill;
		_context.part = context.part;
		_context.param = context.param;
	}

	public bool TryActive(SkillEffective_Totem_ConfigData.EActiveType activeType, TotemResponse totemResp, out SkillEffectiveResponse resp)
	{
		resp = ClassPool.Get<SkillEffectiveResponse>();
		resp.effectiveType = 24;
		resp.pod = totemResp;
		if ((_config.activeType & activeType) == 0)
		{
			if (activeType != SkillEffective_Totem_ConfigData.EActiveType.Now)
			{
				ClassPool.Put(resp);
				resp = null;
			}
			return false;
		}
		List<int> list = ListPool<int>.Get();
		int num = 0;
		try
		{
			BattleCollisionController collisionCtrl = totem.battle.playCtrl.collisionCtrl;
			num = collisionCtrl.AddTempCollider(CollisionUtil.GetCirclePrefab(new LFloat(isUseRawVal: true, _config.range)), totem.pos, LFloat.zero);
			if (num != 0)
			{
				collisionCtrl.CheckCollision(num, list, TargetCondition);
			}
			for (int i = 0; i < list.Count; i++)
			{
				Unit unit = totem.battle.playCtrl.unitCtrl.GetUnit(list.get_Item(i));
				if (unit != null)
				{
					totemResp.packageResp.Add(SkillEffective_Package.PackageOnExecute(_config.actions, unit, ref _context, 0) as SkillEffectivePackageResponse);
				}
			}
		}
		finally
		{
			if (num != 0)
			{
				totem.battle.playCtrl.collisionCtrl.RemoveCollider(num);
			}
			ListPool<int>.Put(list);
		}
		return true;
	}

	protected override void OnDispose()
	{
		if (_context != null)
		{
			ClassPool<SkillEffectiveContext>.Put(_context);
			_context = null;
		}
	}

	public override void OnCreate(TEntity entity)
	{
		totem = entity as Totem;
	}

	private bool TargetCondition(int unitGuid)
	{
		Unit unit = totem?.battle?.playCtrl?.unitCtrl?.GetUnit(unitGuid);
		if (unit == null || unit.IsDead(waitDead: true) || unit.IsTotem())
		{
			return false;
		}
		_ = unit.teamIndex;
		ETargetRelation eTargetRelation = BattleUtil.CheckRelation(totem, unit);
		if ((_config.targetRelation & eTargetRelation) != 0)
		{
			return true;
		}
		return false;
	}
}

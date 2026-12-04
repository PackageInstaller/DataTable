using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class BuffHandler : IReusableClass
{
	public int buffID;

	public int guid;

	public CfgBuff config;

	public EBuffAddType addType;

	public List<BuffEffectData> effectives = new List<BuffEffectData>();

	public BuffComponent maker;

	public BuffComponent target;

	public int timeDuration;

	public int timeStart;

	public int maxStack;

	public int dotFormula;

	public EDamageType dotDamageType = EDamageType.Default;

	public int dotType;

	public EBuffDotTriggerType triggerType;

	private int _dotCache;

	public int gourp;

	private readonly List<List<BuffEffectContext>> context = new List<List<BuffEffectContext>>();

	public int stack { get; private set; }

	public uint MaxStore => 20u;

	public void OnEnable(int nStack)
	{
	}

	public void OnDisable(int oldGuid)
	{
		while (context.Count > 0)
		{
			List<BuffEffectContext> list = context.get_Item(0);
			context.RemoveAt(0);
			for (int i = 0; i < list.Count; i++)
			{
				BuffEffectContext buffEffectContext = list.get_Item(i);
				if (buffEffectContext != null)
				{
					list.set_Item(i, (BuffEffectContext)null);
					effectives.get_Item(i).effective.DeActive(buffEffectContext, effectives.get_Item(i));
					ClassPool.Put(buffEffectContext);
				}
			}
			ListPool<BuffEffectContext>.Put(list);
		}
		RemoveMaker(oldGuid);
		target?.buffList.Remove(this);
		target = null;
	}

	public void OnRoundEnd(int nRoundNum)
	{
		if (target != null)
		{
			if (timeDuration > 0 && nRoundNum - timeStart >= timeDuration - 1)
			{
				target.Destroy(this);
			}
			else if (target != null)
			{
				BattleUpdateResultContrller resultCtrl = target.unit.battle.playCtrl.resultCtrl;
				BattleUpdatePOD rPOD = BattleUpdateFactory.CreateBuffChange(this, 2, target.unit.guid);
				resultCtrl.Add(rPOD);
			}
		}
	}

	public void OnDot(EBuffDotTriggerType rTriggerType, bool notify = true)
	{
		try
		{
			if (dotFormula <= 0 || (rTriggerType != EBuffDotTriggerType.All && rTriggerType != triggerType))
			{
				return;
			}
			BattleUpdateResultContrller resultCtrl = target.unit.battle.playCtrl.resultCtrl;
			Unit unit = target.unit;
			Unit unit2 = maker?.unit;
			int nTarget = unit.guid;
			BattleUpdatePOD rPOD;
			if (dotType == 0)
			{
				int num = guid;
				bool crit = false;
				LFloat damage = CalculateDot(unit2, unit);
				DamageResponse damageResponse = DamageController.TakeDamageWithoutFormula(unit2, unit, EDamageFrom.Buff, hit: true, crit, damage, dotDamageType, buffID, isSkill: false, checkDead: false);
				rPOD = BattleUpdateFactory.CreateUnitBuffDamage(nTarget, damageResponse);
				if (notify)
				{
					BuffHandler arg = ((guid == num) ? this : null);
					unit.battle.playCtrl.triggerCtrl.Broadcast(EBattleTriggerType.Battle_BuffDamage, damageResponse, arg);
				}
			}
			else
			{
				CureResponse rCure = DamageController.TakeCureWithoutFormula(unit2, unit, CalculateDot(unit2, unit), crit: false, buffID);
				rPOD = BattleUpdateFactory.CreateUnitBuffCure(nTarget, rCure);
			}
			resultCtrl.Add(rPOD);
		}
		catch (Exception arg2)
		{
			LogicLog.LogError($"[{buffID}]执行Dot报错{arg2},\n需要检查是否是在释放者死亡移除自己后执行又在dot时使用了释放者，此时会忽略本段伤害");
		}
	}

	private LFloat CalculateDot(Unit makerUnit, Unit targetUnit)
	{
		return Formula.Calculate<LFloat, int, int>(dotFormula, makerUnit, targetUnit, _dotCache, stack);
	}

	public void AddStack(int nStackCount = 1, int param = 0)
	{
		if (guid == 0 || target == null)
		{
			return;
		}
		if (maxStack > 0)
		{
			int num = 0;
			foreach (BuffHandler buff in target.buffList)
			{
				if (buff.guid != 0 && buff.buffID == buffID)
				{
					num += buff.stack;
				}
			}
			nStackCount = Math.Max(0, Math.Min(nStackCount, maxStack - num));
		}
		bool flag = stack == 0;
		int num2 = guid;
		int realRound = target.unit.battle.playCtrl.realRound;
		for (int i = 0; i < nStackCount; i++)
		{
			List<BuffEffectContext> list = ListPool<BuffEffectContext>.Get();
			context.Add(list);
			for (int j = 0; j < effectives.Count; j++)
			{
				BuffEffectData buffEffectData = effectives.get_Item(j);
				BuffEffectContext buffEffectContext = ClassPool.Get<BuffEffectContext>();
				buffEffectContext.buff = this;
				list.Add(buffEffectContext);
				buffEffectData.effective.Active(buffEffectContext, buffEffectData, param);
				if (num2 != guid)
				{
					return;
				}
			}
		}
		stack += nStackCount;
		if ((addType != EBuffAddType.AddWithTime) | flag)
		{
			timeStart = realRound;
			RefreshDotCache();
		}
	}

	public bool RemoveStack(int stackCount = 1)
	{
		if (guid == 0)
		{
			return false;
		}
		if (stack <= stackCount || stackCount < 0)
		{
			target.Destroy(this);
			return false;
		}
		if (stackCount == 0)
		{
			return false;
		}
		int num = guid;
		stack -= stackCount;
		for (int i = 0; i < stackCount; i++)
		{
			List<BuffEffectContext> list = context.get_Item(0);
			if (list.Count != effectives.Count)
			{
				LogicLog.LogError("战斗BuffHandler.RemoveStack: rContextList.Count != rList.Count");
			}
			for (int j = 0; j < list.Count; j++)
			{
				BuffEffectContext buffEffectContext = list.get_Item(j);
				if (buffEffectContext != null)
				{
					list.set_Item(j, (BuffEffectContext)null);
					BuffEffectData buffEffectData = effectives.get_Item(j);
					buffEffectData.effective.DeActive(buffEffectContext, buffEffectData);
					ClassPool.Put(buffEffectContext);
					if (num != guid)
					{
						return false;
					}
				}
			}
			context.RemoveAt(0);
			ListPool<BuffEffectContext>.Put(list);
		}
		if (addType != EBuffAddType.AddWithTime)
		{
			RefreshDotCache();
		}
		return true;
	}

	private void RefreshDotCache()
	{
		if (config.DotCache > 0 && maker?.unit != null)
		{
			if (config.DotType == 1)
			{
				_dotCache = Formula.Calculate<LFloat>(config.DotCache, maker.unit, target.unit).ToInt();
				return;
			}
			DamageDynamicInfo damageAdditionInfo = DamageController.GetDamageAdditionInfo(maker.unit, target.unit, EDamageFrom.Buff, dotDamageType, 0, 0);
			_dotCache = Formula.CalculateDamage<LFloat>(config.DotCache, maker.unit, target.unit, null, damageAdditionInfo).ToInt();
		}
	}

	public void SetMaker(BuffComponent maker)
	{
		if (guid != 0)
		{
			RemoveMaker();
			if (maker != null)
			{
				this.maker = maker;
				maker.makerBuffGuids.set_Item(guid, this);
			}
		}
	}

	public void RemoveMaker(int oldGuid = 0)
	{
		if (maker != null)
		{
			maker.makerBuffGuids.Remove((oldGuid != 0) ? oldGuid : guid);
			maker = null;
		}
	}

	public void OnReset()
	{
		int oldGuid = guid;
		guid = 0;
		if (target != null)
		{
			OnDisable(oldGuid);
		}
		RemoveMaker(oldGuid);
		context.Clear();
		for (int i = 0; i < effectives.Count; i++)
		{
			ClassPool.Put(effectives.get_Item(i));
		}
		effectives.Clear();
		maker = null;
		target = null;
		timeDuration = 0;
		timeStart = 0;
		stack = 0;
		maxStack = 0;
		addType = EBuffAddType.Add;
		dotFormula = 0;
		dotDamageType = EDamageType.Default;
		dotType = 0;
		triggerType = EBuffDotTriggerType.RoundStart;
		_dotCache = 0;
		gourp = 0;
		config = null;
		buffID = 0;
	}
}

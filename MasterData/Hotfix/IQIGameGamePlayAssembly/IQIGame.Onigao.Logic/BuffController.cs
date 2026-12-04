using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public static class BuffController
{
	public static BuffHandler Add(BuffComponent maker, BuffComponent target, int buffID, int stack = 1, int param = 0)
	{
		if (stack <= 0 || buffID == 0)
		{
			return null;
		}
		CfgBuff cfgBuff = TableCenter.buff.Get(buffID);
		if (cfgBuff == null)
		{
			return null;
		}
		for (int i = 0; i < cfgBuff.Tag.Count; i++)
		{
			target.TryIgnore(cfgBuff.Tag.get_Item(i), ref stack);
			if (stack <= 0)
			{
				return null;
			}
		}
		BuffHandler buffHandler = null;
		EBuffAddType addType = (EBuffAddType)cfgBuff.AddType;
		if (addType == EBuffAddType.Exclusive || addType == EBuffAddType.Replace)
		{
			BuffHandler buffHandler2 = null;
			for (int j = 0; j < target.buffList.Count; j++)
			{
				BuffHandler buffHandler3 = target.buffList.get_Item(j);
				if (buffHandler3.guid != 0 && buffHandler3.config.Type != 0 && buffHandler3.config.Type == cfgBuff.Type)
				{
					buffHandler2 = buffHandler3;
					break;
				}
			}
			if (buffHandler2 != null)
			{
				if ((buffHandler2.config.TypePriiority != cfgBuff.TypePriiority || addType != EBuffAddType.Replace) && buffHandler2.config.TypePriiority <= cfgBuff.TypePriiority)
				{
					return null;
				}
				target.Destroy(buffHandler2);
			}
		}
		int realRound = target.unit.battle.playCtrl.realRound;
		int num = 0;
		foreach (BuffHandler buff in target.buffList)
		{
			if (buff.guid != 0 && buff.buffID == buffID)
			{
				if (addType != EBuffAddType.AddWithTime)
				{
					buffHandler = buff;
					break;
				}
				num += buff.stack;
				if (buffHandler == null && buff.maker == maker && buff.timeStart == realRound && buff.timeDuration == cfgBuff.Duration)
				{
					buffHandler = buff;
				}
			}
		}
		if (addType == EBuffAddType.AddWithTime && cfgBuff.MaxNum > 0)
		{
			stack = Math.Min(stack, cfgBuff.MaxNum - num);
			if (stack <= 0)
			{
				return null;
			}
		}
		if (buffHandler == null)
		{
			buffHandler = BuffFactory.CreateBuff(maker, target, buffID);
			if (buffHandler == null)
			{
				return null;
			}
			buffHandler.target.buffList.Add(buffHandler);
			buffHandler.SetMaker(maker);
			buffHandler.OnEnable(stack);
		}
		if (buffHandler.maker != maker)
		{
			buffHandler.SetMaker(maker);
		}
		int guid = buffHandler.guid;
		target.unit.battle.playCtrl.triggerCtrl.Broadcast(EBattleTriggerType.Battle_AddBuff, buffHandler, guid);
		if (buffHandler.guid != guid)
		{
			return null;
		}
		int buffID2 = buffHandler.buffID;
		int arg = buffHandler.maker?.unit.guid ?? 0;
		int guid2 = buffHandler.target.unit.guid;
		buffHandler.AddStack(stack, param);
		target.unit.battle.playCtrl.triggerCtrl.Broadcast(EBattleTriggerType.Battle_AddBuffAfter, buffID2, arg, guid2, guid);
		if (buffHandler.guid != guid)
		{
			return null;
		}
		if (buffHandler.stack == 0)
		{
			target.Destroy(buffHandler);
			return null;
		}
		BattleUpdateResultContrller resultCtrl = target.unit.battle.playCtrl.resultCtrl;
		BattleUpdatePOD rPOD = BattleUpdateFactory.CreateBuffChange(buffHandler, 0, target.unit.guid);
		resultCtrl.Add(rPOD);
		if (buffHandler.timeDuration == 0)
		{
			buffHandler.target.Destroy(buffHandler);
			return null;
		}
		return buffHandler;
	}

	public static void Remove(this BuffComponent rTarget, int nBuffID, int nStack = 1)
	{
		if (nStack == 0)
		{
			return;
		}
		List<(int, int)> list = ListPool<(int, int)>.Get();
		try
		{
			int num = nStack;
			foreach (BuffHandler buff2 in rTarget.buffList)
			{
				if (buff2.guid == 0 || buff2.buffID != nBuffID)
				{
					continue;
				}
				if (nStack < 0)
				{
					list.Add((buff2.guid, -1));
					continue;
				}
				if (num <= 0)
				{
					break;
				}
				int num2 = Math.Min(buff2.stack, num);
				list.Add((buff2.guid, num2));
				num -= num2;
			}
			foreach (var item in list)
			{
				if (rTarget.TryGet(item.Item1, out var buff))
				{
					if (item.Item2 < 0 || (item.Item2 == 0 && buff.stack == 0))
					{
						rTarget.Destroy(buff);
					}
					else if (item.Item2 > 0)
					{
						rTarget.Remove(buff, item.Item2);
					}
				}
			}
		}
		finally
		{
			ListPool<(int, int)>.Put(list);
		}
	}

	public static void Remove(this BuffComponent rTarget, BuffHandler rBuff, int nStack = 1)
	{
		if (rBuff != null && rBuff.guid != 0 && rBuff.target == rTarget && rTarget.buffList.Contains(rBuff) && rBuff.RemoveStack(nStack))
		{
			BattleUpdateResultContrller resultCtrl = rTarget.unit.battle.playCtrl.resultCtrl;
			BattleUpdatePOD rPOD = BattleUpdateFactory.CreateBuffChange(rBuff, 1, rTarget.unit.guid);
			resultCtrl.Add(rPOD);
			rTarget.unit.battle.playCtrl.triggerCtrl.Broadcast(EBattleTriggerType.Battle_RemoveBuff, rBuff, rBuff.guid);
		}
	}

	public static void Destroy(this BuffComponent target, BuffHandler handler)
	{
		if (handler != null && handler.guid != 0 && handler.target == target && target.buffList.Contains(handler))
		{
			BattleUpdateResultContrller resultCtrl = target.unit.battle.playCtrl.resultCtrl;
			BattleUpdatePOD rPOD = BattleUpdateFactory.CreateBuffChange(handler, 3, target.unit.guid);
			int buffID = handler.buffID;
			int arg = handler.maker?.unit.guid ?? 0;
			int guid = target.unit.guid;
			int guid2 = handler.guid;
			handler.guid = 0;
			resultCtrl.Add(rPOD);
			handler.OnDisable(guid2);
			target.unit.battle.playCtrl.triggerCtrl.Broadcast(EBattleTriggerType.Battle_DestroyBuff, buffID, arg, guid);
			ClassPool.Put(handler);
		}
	}

	public static void ModifyBuffState(this BuffComponent rTarget, EBuffCustomState rState, BuffComponent maker, bool bAdd = true)
	{
		rTarget.buffState.TryGetValue(rState, out var value);
		value = Math.Max(0, value + (bAdd ? 1 : (-1)));
		rTarget.buffState.set_Item(rState, value);
		CustomPropertyComponent component = rTarget.unit.GetComponent<CustomPropertyComponent>(ETComponentType.CustomPropertyComponent);
		if (component != null)
		{
			switch (rState)
			{
			case EBuffCustomState.Ice:
				component.ModifyIntProperty(ECustomProperty.ForbidTurn, bAdd);
				component.ModifyIntProperty(ECustomProperty.ForbidTriggerSkill, bAdd);
				break;
			case EBuffCustomState.Slience:
				component.ModifyIntProperty(ECustomProperty.ForbidTriggerSkill, bAdd);
				component.ModifyIntProperty(ECustomProperty.ForbidSkill, bAdd);
				break;
			case EBuffCustomState.Disorder:
				component.ModifyIntProperty(ECustomProperty.Disorder, bAdd);
				break;
			case EBuffCustomState.Jibe:
				component.ModifyIntProperty(ECustomProperty.Jibe, bAdd);
				break;
			case EBuffCustomState.JibeMaker:
				component.ModifyIntProperty(ECustomProperty.JibeMaker, bAdd);
				break;
			case EBuffCustomState.GodMode:
				component.ModifyIntProperty(ECustomProperty.ForbidSkillDamage, bAdd);
				component.ModifyIntProperty(ECustomProperty.ForbidBuffDamage, bAdd);
				break;
			case EBuffCustomState.Ghost:
				component.ModifyIntProperty(ECustomProperty.ForbidSelect, bAdd);
				rTarget.unit.SetObstructEnabled(component.GetProperty<int>(ECustomProperty.ForbidSelect) <= 0);
				break;
			}
			if (bAdd && component.GetProperty<bool>(ECustomProperty.Charge))
			{
				rTarget.unit.GetComponent<ChargeComponent>(ETComponentType.ChargeComponent).ChargeStop();
			}
		}
	}
}

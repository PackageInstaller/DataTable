using System.Collections.Generic;
using System.Linq;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class BuffComponent : TComponent
{
	public class BuffIgnore : IReusableClass
	{
		public int tag;

		public int lastIgnoreCount;

		public int usedIgnoreCount;

		public uint MaxStore => 3u;

		public void OnReset()
		{
			tag = 0;
			lastIgnoreCount = 0;
			usedIgnoreCount = 0;
		}
	}

	public class SkillAsType : IReusableClass
	{
		public ESkillType oldType;

		public Dictionary<ESkillType, int> asType = new Dictionary<ESkillType, int>();

		public uint MaxStore => 5u;

		public void OnReset()
		{
			oldType = ESkillType.None;
			asType.Clear();
		}
	}

	public Unit unit;

	public readonly List<BuffHandler> buffList = new List<BuffHandler>();

	public readonly Dictionary<int, BuffHandler> makerBuffGuids = new Dictionary<int, BuffHandler>();

	public readonly Dictionary<EBuffCustomState, int> buffState = new Dictionary<EBuffCustomState, int>();

	public readonly Dictionary<int, int> replaceSkill = new Dictionary<int, int>();

	public readonly Dictionary<ESkillType, SkillAsType> skillAsType = new Dictionary<ESkillType, SkillAsType>();

	public ShieldController shield;

	public readonly Dictionary<int, BuffIgnore> ignore = new Dictionary<int, BuffIgnore>();

	public bool TryGet(int guid, out BuffHandler buff)
	{
		buff = null;
		if (guid == 0)
		{
			return false;
		}
		foreach (BuffHandler buff2 in buffList)
		{
			if (buff2.guid == guid && buff2.target == this)
			{
				buff = buff2;
				return true;
			}
		}
		return false;
	}

	private bool IsMakerBindingValid(BuffHandler handler, int expectedGuid)
	{
		if (expectedGuid != 0 && handler.guid == expectedGuid && handler.maker == this && handler.target != null && handler.target.TryGet(expectedGuid, out var buff) && buff == handler)
		{
			return true;
		}
		makerBuffGuids.Remove(expectedGuid);
		return false;
	}

	protected override void OnDispose()
	{
		List<int> list = ListPool<int>.Get();
		List<KeyValuePair<int, BuffHandler>> list2 = ListPool<KeyValuePair<int, BuffHandler>>.Get();
		try
		{
			foreach (BuffHandler buff2 in buffList)
			{
				list.Add(buff2.guid);
			}
			foreach (int item in list)
			{
				if (TryGet(item, out var buff))
				{
					this.Destroy(buff);
				}
			}
			list2.AddRange(makerBuffGuids);
			foreach (KeyValuePair<int, BuffHandler> item2 in list2)
			{
				if (IsMakerBindingValid(item2.Value, item2.Key))
				{
					item2.Value.RemoveMaker();
					unit.battle.playCtrl.resultCtrl.Add(BattleUpdateFactory.CreateBuffChange(item2.Value, 2, item2.Value.target.unit.guid));
				}
			}
		}
		finally
		{
			ListPool<int>.Put(list);
			ListPool<KeyValuePair<int, BuffHandler>>.Put(list2);
		}
		buffList.Clear();
		makerBuffGuids.Clear();
	}

	public override void OnCreate(TEntity entity)
	{
		unit = entity as Unit;
		shield = new ShieldController(this);
	}

	public void OnRoundEnd()
	{
		List<int> list = ListPool<int>.Get();
		try
		{
			foreach (BuffHandler buff2 in buffList)
			{
				list.Add(buff2.guid);
			}
			foreach (int item in list)
			{
				if (TryGet(item, out var buff))
				{
					buff.OnRoundEnd(unit.battle.playCtrl.realRound);
				}
			}
		}
		finally
		{
			ListPool<int>.Put(list);
		}
	}

	public void OnDot(EBuffDotTriggerType rTriggerType)
	{
		List<BuffHandler> list = ListPool<BuffHandler>.Get();
		list.AddRange(buffList);
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i).OnDot(rTriggerType);
			if (unit.IsDead(waitDead: true))
			{
				break;
			}
		}
		ListPool<BuffHandler>.Put(list);
	}

	public void OnDead()
	{
		DeadComponent component = unit.GetComponent<DeadComponent>(ETComponentType.DeadComponent);
		List<int> list = ListPool<int>.Get();
		List<KeyValuePair<int, BuffHandler>> list2 = ListPool<KeyValuePair<int, BuffHandler>>.Get();
		try
		{
			foreach (BuffHandler buff2 in buffList)
			{
				list.Add(buff2.guid);
			}
			foreach (int item in list)
			{
				if (TryGet(item, out var buff) && (!buff.config.DeathPersist || !component.fakeDead))
				{
					this.Destroy(buff);
				}
			}
			list2.AddRange(makerBuffGuids);
			foreach (KeyValuePair<int, BuffHandler> item2 in list2)
			{
				if (!IsMakerBindingValid(item2.Value, item2.Key))
				{
					continue;
				}
				BuffHandler value = item2.Value;
				if (value.config.DeadDispel != 1)
				{
					if (!component.fakeDead)
					{
						value.RemoveMaker();
						unit.battle.playCtrl.resultCtrl.Add(BattleUpdateFactory.CreateBuffChange(value, 2, value.target.unit.guid));
					}
				}
				else
				{
					value.target.Destroy(value);
				}
			}
		}
		finally
		{
			ListPool<int>.Put(list);
			ListPool<KeyValuePair<int, BuffHandler>>.Put(list2);
		}
	}

	public void Relive()
	{
	}

	public bool ContainsTag(int tag)
	{
		for (int i = 0; i < buffList.Count; i++)
		{
			if (buffList.get_Item(i).config.Tag.Contains(tag))
			{
				return true;
			}
		}
		return false;
	}

	public bool Contains(int buffId)
	{
		for (int i = 0; i < buffList.Count; i++)
		{
			if (buffList.get_Item(i).buffID == buffId)
			{
				return true;
			}
		}
		return false;
	}

	public void AddIgnore(int tag, int count)
	{
		if (ignore.TryGetValue(tag, out var value))
		{
			value.lastIgnoreCount += count;
			return;
		}
		value = ClassPool.Get<BuffIgnore>();
		value.tag = tag;
		value.lastIgnoreCount = count;
		value.usedIgnoreCount = 0;
		ignore.Add(tag, value);
	}

	public void TryIgnore(int tag, ref int stack)
	{
		if (ignore.TryGetValue(tag, out var value))
		{
			if (value.lastIgnoreCount >= stack)
			{
				value.lastIgnoreCount -= stack;
				value.usedIgnoreCount += stack;
				stack = 0;
			}
			else
			{
				stack -= value.lastIgnoreCount;
				value.usedIgnoreCount += value.lastIgnoreCount;
				value.lastIgnoreCount = 0;
			}
		}
	}

	public void RemoveIgnore(int tag, int count)
	{
		if (ignore.TryGetValue(tag, out var value))
		{
			if (value.usedIgnoreCount >= count)
			{
				value.usedIgnoreCount -= count;
			}
			else
			{
				value.lastIgnoreCount -= count - value.usedIgnoreCount;
				value.usedIgnoreCount = 0;
			}
			if (value.lastIgnoreCount <= 0)
			{
				ClassPool.Put(value);
				ignore.Remove(tag);
			}
		}
	}

	public void AddSkillAsType(ESkillType oldType, ESkillType newType)
	{
		if (!skillAsType.TryGetValue(oldType, out var value))
		{
			value = ClassPool.Get<SkillAsType>();
			value.oldType = oldType;
			skillAsType.set_Item(oldType, value);
		}
		if (!value.asType.TryAdd(newType, 1))
		{
			value.asType.get_Item(newType)++;
		}
	}

	public void RemoveSkillAsType(ESkillType oldType, ESkillType newType)
	{
		if (skillAsType.TryGetValue(oldType, out var value) && value.asType.TryGetValue(newType, out var value2))
		{
			if (value2 > 1)
			{
				value.asType.get_Item(newType)--;
			}
			else
			{
				value.asType.Remove(newType);
			}
			if (value.asType.Count <= 0)
			{
				skillAsType.Remove(oldType);
				ClassPool.Put(value);
			}
		}
	}

	public ESkillType GetSkillAsType(ESkillType oldType)
	{
		ESkillType eSkillType = oldType;
		if (skillAsType.TryGetValue(oldType, out var value))
		{
			foreach (KeyValuePair<ESkillType, int> item in value.asType)
			{
				if (item.Value > 0)
				{
					eSkillType |= item.Key;
				}
			}
		}
		return eSkillType;
	}
}

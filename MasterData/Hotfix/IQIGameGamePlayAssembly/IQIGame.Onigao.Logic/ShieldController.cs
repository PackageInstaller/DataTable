using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class ShieldController
{
	private class Shield : IReusableClass
	{
		public uint guid;

		public int shield;

		public int buffGuid;

		public uint MaxStore => 3u;

		public void OnReset()
		{
			guid = 0u;
			shield = 0;
			buffGuid = 0;
		}
	}

	public BuffComponent buffComp;

	private int _curShield;

	private List<Shield> _shields = new List<Shield>();

	private Dictionary<uint, Shield> _shieldDict = new Dictionary<uint, Shield>();

	private uint _shieldID = 1u;

	public int curShield
	{
		get
		{
			return _curShield;
		}
		private set
		{
			if (_curShield != value)
			{
				_curShield = value;
				BattleUpdateResultContrller resultCtrl = buffComp.unit.battle.playCtrl.resultCtrl;
				BattleUpdatePOD rPOD = BattleUpdateFactory.CreateUnitShield(buffComp.unit.guid, curShield);
				resultCtrl.Add(rPOD);
			}
		}
	}

	public ShieldController(BuffComponent rTarget)
	{
		buffComp = rTarget;
	}

	public uint AddShield(int nShield, BuffHandler buff)
	{
		Shield shield = ClassPool.Get<Shield>();
		shield.guid = ++_shieldID;
		shield.buffGuid = buff.guid;
		shield.shield = nShield;
		curShield += nShield;
		_shields.Add(shield);
		_shieldDict.TryAdd(shield.guid, shield);
		return shield.guid;
	}

	public void RemoveShield(uint uid)
	{
		if (_shieldDict.TryGetValue(uid, out var value))
		{
			if (value.shield > 0)
			{
				curShield -= value.shield;
			}
			_shieldDict.Remove(uid);
			_shields.Remove(value);
			ClassPool.Put(value);
		}
	}

	public int Damage(int nDamage)
	{
		int num = nDamage;
		if (nDamage >= curShield)
		{
			int num2 = curShield;
			curShield = 0;
			for (int num3 = _shields.Count - 1; num3 >= 0; num3--)
			{
				_shields.get_Item(num3).shield = 0;
			}
			return nDamage - num2;
		}
		for (int i = 0; i < _shields.Count; i++)
		{
			Shield shield = _shields.get_Item(i);
			if (shield.shield > nDamage)
			{
				shield.shield -= nDamage;
				nDamage = 0;
				break;
			}
			nDamage -= shield.shield;
			shield.shield = 0;
		}
		curShield -= num - nDamage;
		return 0;
	}

	public void ClearUselessShield()
	{
		HashSet<int> hashSet = HashSetPool<int>.Get();
		try
		{
			for (int num = _shields.Count - 1; num >= 0; num--)
			{
				Shield shield = _shields.get_Item(num);
				if (shield.shield <= 0)
				{
					if (shield.buffGuid != 0)
					{
						hashSet.Add(shield.buffGuid);
					}
					RemoveShield(shield.guid);
				}
			}
			for (int num2 = _shields.Count - 1; num2 >= 0; num2--)
			{
				Shield shield2 = _shields.get_Item(num2);
				if (shield2.shield > 0 && shield2.buffGuid != 0)
				{
					hashSet.Remove(shield2.buffGuid);
				}
			}
			foreach (int item in hashSet)
			{
				if (buffComp.TryGet(item, out var buff))
				{
					buffComp.Destroy(buff);
				}
			}
		}
		finally
		{
			HashSetPool<int>.Put(hashSet);
		}
	}
}

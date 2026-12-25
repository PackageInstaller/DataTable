using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class PropertiesCalculater : IPropertiesGet, IPropertiesCalculater, IPropertiesProvider, IPooledPropertiesCalculater
{
	public abstract class AbstractPropertiesCalculaterPool : IPropertiesCalculaterPool
	{
		public abstract PropertiesCalculaterType _0024MqC();

		public abstract bool _0024nqC();

		public abstract IPooledPropertiesCalculater _0024NqC();

		protected abstract IPooledPropertiesCalculater _0024sqC();

		public virtual void _0024oqC(IPooledPropertiesCalculater p1)
		{
		}

		public abstract void _0024OqC();
	}

	public abstract class AbstractPropertiesCalculaterPoolBase : AbstractPropertiesCalculaterPool
	{
		private Queue<IPooledPropertiesCalculater> _0024Al = new Queue<IPooledPropertiesCalculater>();

		private List<IPooledPropertiesCalculater> _0024bl = new List<IPooledPropertiesCalculater>();

		public AbstractPropertiesCalculaterPoolBase()
		{
			_0024Al = new Queue<IPooledPropertiesCalculater>(100);
			_0024bl = new List<IPooledPropertiesCalculater>(100);
		}

		public override bool _0024nqC()
		{
			return false;
		}

		public override IPooledPropertiesCalculater _0024NqC()
		{
			Queue<IPooledPropertiesCalculater> queue = _0024Al;
			if (queue.Count > 0)
			{
				IPooledPropertiesCalculater pooledPropertiesCalculater = queue.Dequeue();
				_0024bl.Add(pooledPropertiesCalculater);
				return pooledPropertiesCalculater;
			}
			IPooledPropertiesCalculater pooledPropertiesCalculater2 = _0024sqC();
			_0024bl.Add(pooledPropertiesCalculater2);
			return pooledPropertiesCalculater2;
		}

		public override void _0024oqC(IPooledPropertiesCalculater p1)
		{
			_0024bl.Remove(p1);
			p1._0024mqC();
			_0024Al.Enqueue(p1);
		}

		public override void _0024OqC()
		{
			foreach (IPooledPropertiesCalculater item in _0024bl)
			{
				item._0024mqC();
				_0024Al.Enqueue(item);
			}
			_0024bl.Clear();
		}
	}

	public class PropertiesCalculaterPoolNormal : AbstractPropertiesCalculaterPoolBase
	{
		public override PropertiesCalculaterType _0024MqC()
		{
			return PropertiesCalculaterType.PropertiesCalculaterType_Noramal;
		}

		protected override IPooledPropertiesCalculater _0024sqC()
		{
			return new PropertiesCalculater();
		}
	}

	public class PropertiesCalculaterPoolTiny : AbstractPropertiesCalculaterPoolBase
	{
		public override PropertiesCalculaterType _0024MqC()
		{
			return PropertiesCalculaterType.PropertiesCalculaterType_Tiny;
		}

		protected override IPooledPropertiesCalculater _0024sqC()
		{
			return new PropertiesCalculaterTiny();
		}
	}

	public class PropertiesCalculaterPoolNoCache : AbstractPropertiesCalculaterPoolBase
	{
		public override PropertiesCalculaterType _0024MqC()
		{
			return PropertiesCalculaterType.PropertiesCalculaterType_NoCache;
		}

		protected override IPooledPropertiesCalculater _0024sqC()
		{
			return new PropertiesCalculaterNoCache();
		}
	}

	public abstract class AbstractPropertiesCalculaterPoolFakeBase : AbstractPropertiesCalculaterPool
	{
		public override bool _0024nqC()
		{
			return true;
		}

		public override IPooledPropertiesCalculater _0024NqC()
		{
			return _0024sqC();
		}

		public override void _0024OqC()
		{
		}
	}

	public class PropertiesCalculaterPoolFakeNormal : AbstractPropertiesCalculaterPoolFakeBase
	{
		public override PropertiesCalculaterType _0024MqC()
		{
			return PropertiesCalculaterType.PropertiesCalculaterType_Noramal;
		}

		protected override IPooledPropertiesCalculater _0024sqC()
		{
			return new PropertiesCalculater();
		}
	}

	public class PropertiesCalculaterPoolFakeTiny : AbstractPropertiesCalculaterPoolFakeBase
	{
		public override PropertiesCalculaterType _0024MqC()
		{
			return PropertiesCalculaterType.PropertiesCalculaterType_Tiny;
		}

		protected override IPooledPropertiesCalculater _0024sqC()
		{
			return new PropertiesCalculaterTiny();
		}
	}

	public class PropertiesCalculaterPoolFakeNoCache : AbstractPropertiesCalculaterPoolFakeBase
	{
		public override PropertiesCalculaterType _0024MqC()
		{
			return PropertiesCalculaterType.PropertiesCalculaterType_NoCache;
		}

		protected override IPooledPropertiesCalculater _0024sqC()
		{
			return new PropertiesCalculaterNoCache();
		}
	}

	private byte[] _0024ZK;

	[CompilerGenerated]
	private Action<int> _0024al;

	protected int m_propertiesGroupDirtyMask;

	protected List<IPropertiesProvider> m_providerSet = new List<IPropertiesProvider>();

	protected Fix64?[] m_propertiesValueCacheList;

	public event Action<int> EventOnPropertiesGroupDirty
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024al;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024al, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024al;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024al, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected PropertiesCalculater()
	{
		_0024pqC();
	}

	protected virtual void _0024pqC()
	{
		m_propertiesValueCacheList = new Fix64?[PropertiesHelper.Instance.PropertiesCount];
		_0024ZK = new byte[PropertiesHelper.Instance.PropertiesCount];
		Array.Clear(_0024ZK, 0, _0024ZK.Length);
	}

	public virtual PropertiesCalculaterType _0024LqC()
	{
		return PropertiesCalculaterType.PropertiesCalculaterType_Noramal;
	}

	public virtual void _0024mqC()
	{
		if (m_propertiesValueCacheList != null)
		{
			Array.Clear(m_propertiesValueCacheList, 0, m_propertiesValueCacheList.Length);
		}
		if (_0024ZK != null)
		{
			Array.Clear(_0024ZK, 0, _0024ZK.Length);
		}
		m_providerSet.Clear();
		_0024al = null;
	}

	public Fix64 _0024Mw(PropertiesId p1, PropertieDependency p2 = null)
	{
		return _0024LGC(p1);
	}

	public virtual Fix64 _0024LGC(PropertiesId p1, PropertieDependency p2 = null)
	{
		ConfigDataPropertiesInfo propertiesInfoById = PropertiesHelper.Instance.GetPropertiesInfoById(p1);
		if (propertiesInfoById == null)
		{
			return Fix64.Zero;
		}
		if (!propertiesInfoById.PropertyActivate)
		{
			switch (propertiesInfoById.Algorithm)
			{
			case PropertiesALG.PropertiesALG_Add:
			case PropertiesALG.PropertiesALG_Min:
			case PropertiesALG.PropertiesALG_Max:
				return Fix64.Zero;
			case PropertiesALG.PropertiesALG_OneAddMulti:
			case PropertiesALG.PropertiesALG_OneSubMulti:
				return Fix64.One;
			}
		}
		if (propertiesInfoById.Group == 2)
		{
			return _0024qw(propertiesInfoById, p2);
		}
		Fix64? fix = m_propertiesValueCacheList[(int)p1];
		if (!_0024QqC())
		{
			if (fix.HasValue)
			{
				return fix.Value;
			}
		}
		else if (_0024qqC(propertiesInfoById.Group))
		{
			_0024rqC(propertiesInfoById.Group);
		}
		else if (fix.HasValue)
		{
			return fix.Value;
		}
		Fix64 fix2 = _0024qw(propertiesInfoById, p2);
		m_propertiesValueCacheList[propertiesInfoById.ID] = fix2;
		return fix2;
	}

	public void _0024nw(IPropertiesProvider p1)
	{
		if (!m_providerSet.Contains(p1))
		{
			m_providerSet.Add(p1);
			p1._0024GoC((int p2) =>
			{
				_0024PqC(p2);
			});
			_0024PqC();
		}
	}

	public void _0024Nw(IPropertiesProvider p1)
	{
		if (m_providerSet.Contains(p1))
		{
			p1._0024hoC((int p2) =>
			{
				_0024PqC(p2);
			});
			m_providerSet.Remove(p1);
			_0024PqC();
		}
	}

	public void _0024ow()
	{
		foreach (IPropertiesProvider item in m_providerSet)
		{
			item._0024hoC((int p1) =>
			{
				_0024PqC(p1);
			});
		}
		m_providerSet.Clear();
		_0024PqC();
	}

	public virtual void _0024PqC(int p1 = 0)
	{
		for (int i = p1; i < PropertiesHelper.Instance.GroupCount; i++)
		{
			m_propertiesGroupDirtyMask |= 1 << i;
		}
		if (_0024al != null)
		{
			_0024al(p1);
		}
	}

	public void _0024Ow(uint p1)
	{
		if (p1 == 0)
		{
			return;
		}
		for (int i = 0; i <= 2; i++)
		{
			if ((p1 & (uint)(1 << i)) != 0)
			{
				_0024PqC(i);
				break;
			}
		}
	}

	private bool _0024pw(ConfigDataPropertiesInfo p1)
	{
		if (_0024ZK[p1.ID] != 0)
		{
			return false;
		}
		_0024ZK[p1.ID] = 1;
		return true;
	}

	private void _0024Pw(ConfigDataPropertiesInfo p1)
	{
		_0024ZK[p1.ID] = 0;
	}

	protected Fix64 _0024qw(ConfigDataPropertiesInfo p1, PropertieDependency p2 = null)
	{
		Fix64 result = Fix64.Zero;
		if (!_0024pw(p1))
		{
			_0024Pw(p1);
			DebugUtility._0024WDb($"Property {p1.ID} Has Loop Dependency");
			Fix64? fix = m_propertiesValueCacheList[p1.ID];
			if (fix.HasValue)
			{
				return fix.Value;
			}
			return Fix64.Zero;
		}
		Fix64 p3;
		switch (p1.Algorithm)
		{
		case PropertiesALG.PropertiesALG_Add:
			foreach (IPropertiesProvider item in m_providerSet)
			{
				if (item._0024CoC(p1.Group) && item._0024eoC((PropertiesId)p1.ID, out p3))
				{
					result += p3;
				}
			}
			break;
		case PropertiesALG.PropertiesALG_Min:
		{
			result = Fix64.MaxValue;
			bool flag3 = false;
			foreach (IPropertiesProvider item2 in m_providerSet)
			{
				if (item2._0024CoC(p1.Group) && item2._0024EoC((PropertiesId)p1.ID, out p3))
				{
					result = ((result < p3) ? result : p3);
					flag3 = true;
				}
			}
			result = (flag3 ? result : Fix64.Zero);
			break;
		}
		case PropertiesALG.PropertiesALG_Max:
		{
			result = Fix64.MinValue;
			bool flag4 = false;
			foreach (IPropertiesProvider item3 in m_providerSet)
			{
				if (item3._0024CoC(p1.Group) && item3._0024foC((PropertiesId)p1.ID, out p3))
				{
					result = ((result > p3) ? result : p3);
					flag4 = true;
				}
			}
			result = (flag4 ? result : Fix64.Zero);
			break;
		}
		case PropertiesALG.PropertiesALG_OneAddMulti:
		{
			result = Fix64.One;
			bool flag2 = false;
			foreach (IPropertiesProvider item4 in m_providerSet)
			{
				if (item4._0024CoC(p1.Group) && item4._0024FoC((PropertiesId)p1.ID, out p3))
				{
					result *= p3;
					flag2 = true;
				}
			}
			result = (flag2 ? result : Fix64.One);
			break;
		}
		case PropertiesALG.PropertiesALG_OneSubMulti:
		{
			result = Fix64.One;
			bool flag = false;
			foreach (IPropertiesProvider item5 in m_providerSet)
			{
				if (item5._0024CoC(p1.Group) && item5._0024goC((PropertiesId)p1.ID, out p3))
				{
					result *= p3;
					flag = true;
				}
			}
			result = (flag ? result : Fix64.One);
			break;
		}
		case PropertiesALG.PropertiesALG_Custom:
			result = _0024RqC((PropertiesId)p1.ID, p2);
			break;
		}
		_0024Pw(p1);
		return result;
	}

	protected virtual bool _0024qqC(int p1)
	{
		return (m_propertiesGroupDirtyMask & (1 << p1)) != 0;
	}

	protected virtual bool _0024QqC()
	{
		return m_propertiesGroupDirtyMask != 0;
	}

	protected virtual void _0024rqC(int p1)
	{
		ConfigDataPropertiesInfo[][] propertiesListForGroups = PropertiesHelper.Instance.PropertiesListForGroups;
		if (propertiesListForGroups.Length > p1 && propertiesListForGroups[p1] != null)
		{
			for (int i = 0; i < propertiesListForGroups[p1].Length; i++)
			{
				m_propertiesValueCacheList[propertiesListForGroups[p1][i].ID] = null;
			}
			m_propertiesGroupDirtyMask ^= 1 << p1;
		}
	}

	public static ConfigDataPropertiesInfo _0024Qw(PropertiesId p1)
	{
		if ((int)p1 < PropertiesHelper.Instance.PropertiesCount)
		{
			return PropertiesHelper.Instance.PropertiesInfos[(int)p1];
		}
		return null;
	}

	public static int _0024rw(PropertiesId p1)
	{
		return 1 << PropertiesHelper.Instance.PropertiesInfos[(int)p1].Group;
	}

	public static int _0024Rw(PropertiesId p1)
	{
		return PropertiesHelper.Instance.PropertiesInfos[(int)p1].Group;
	}

	protected void _0024sw(int p1)
	{
		_0024PqC(p1);
	}

	public bool _0024CoC(int p1)
	{
		foreach (IPropertiesProvider item in m_providerSet)
		{
			if (item._0024CoC(p1))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024doC(PropertiesId p1)
	{
		foreach (IPropertiesProvider item in m_providerSet)
		{
			if (item._0024doC(p1))
			{
				return true;
			}
		}
		return false;
	}

	public int _0024DoC()
	{
		int num = 0;
		foreach (IPropertiesProvider item in m_providerSet)
		{
			num |= item._0024DoC();
		}
		return num;
	}

	public bool _0024eoC(PropertiesId p1, out Fix64 p2)
	{
		bool result = false;
		p2 = Fix64.Zero;
		foreach (IPropertiesProvider item in m_providerSet)
		{
			if (item._0024eoC(p1, out var p3))
			{
				p2 += p3;
				result = true;
			}
		}
		return result;
	}

	public bool _0024EoC(PropertiesId p1, out Fix64 p2)
	{
		p2 = Fix64.MaxValue;
		bool flag = false;
		foreach (IPropertiesProvider item in m_providerSet)
		{
			if (item._0024EoC(p1, out var p3))
			{
				p2 = ((p2 < p3) ? p2 : p3);
				flag = true;
			}
		}
		p2 = (flag ? p2 : Fix64.Zero);
		return flag;
	}

	public bool _0024foC(PropertiesId p1, out Fix64 p2)
	{
		p2 = Fix64.MinValue;
		bool flag = false;
		foreach (IPropertiesProvider item in m_providerSet)
		{
			if (item._0024EoC(p1, out var p3))
			{
				p2 = ((p2 > p3) ? p2 : p3);
				flag = true;
			}
		}
		p2 = (flag ? p2 : Fix64.Zero);
		return flag;
	}

	public bool _0024FoC(PropertiesId p1, out Fix64 p2)
	{
		p2 = Fix64.One;
		bool result = false;
		foreach (IPropertiesProvider item in m_providerSet)
		{
			if (item._0024FoC(p1, out var p3))
			{
				p2 *= p3;
				result = true;
			}
		}
		return result;
	}

	public bool _0024goC(PropertiesId p1, out Fix64 p2)
	{
		p2 = Fix64.One;
		bool result = false;
		foreach (IPropertiesProvider item in m_providerSet)
		{
			if (item._0024goC(p1, out var p3))
			{
				p2 *= p3;
				result = true;
			}
		}
		return result;
	}

	public void _0024GoC(Action<int> p1)
	{
		EventOnPropertiesGroupDirty += p1;
	}

	public void _0024hoC(Action<int> p1)
	{
		EventOnPropertiesGroupDirty -= p1;
	}

	public string _0024Sw(PropertiesId p1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (IPropertiesProvider item in m_providerSet)
		{
			Fix64 p2 = Fix64.Zero;
			if (item._0024eoC(p1, out p2))
			{
				stringBuilder.AppendLine($"propertiesId:{p1} value:{p2}, provider:{item.GetType()}");
			}
		}
		return stringBuilder.ToString();
	}

	protected virtual Fix64 _0024RqC(PropertiesId p1, PropertieDependency p2 = null)
	{
		Fix64 result = Fix64.Zero;
		switch (p1)
		{
		case PropertiesId.PropertiesId_HpMax_F:
			result = Formula._0024xf(_0024Mw(PropertiesId.PropertiesId_HpBaseMax, p2), _0024Mw(PropertiesId.PropertiesId_HpMaxGrowth, p2), _0024Mw(PropertiesId.PropertiesId_Level, p2), _0024Mw(PropertiesId.PropertiesId_HpMaxWeaponBase_S, p2), _0024Mw(PropertiesId.PropertiesId_HpMaxWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_AddParamWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_HpBaseMaxMult_S, p2), _0024Mw(PropertiesId.PropertiesId_HpAdditional_S, p2), _0024Mw(PropertiesId.PropertiesId_HpMaxMult_S, p2), _0024Mw(PropertiesId.PropertiesId_HpMaxMult_D, p2), _0024Mw(PropertiesId.PropertiesId_HpAdditional_D, p2));
			break;
		case PropertiesId.PropertiesId_MovePointMax_F:
			result = Formula._0024Xf(_0024Mw(PropertiesId.PropertiesId_MovePointBaseMax, p2), _0024Mw(PropertiesId.PropertiesId_MovePointAddMax_S, p2), _0024Mw(PropertiesId.PropertiesId_MovePointAddMax_D, p2), _0024Mw(PropertiesId.PropertiesId_MovePointAddMax_NC, p2));
			break;
		case PropertiesId.PropertiesId_PhysicDefend_F:
			result = Formula._0024yf(_0024Mw(PropertiesId.PropertiesId_PhysicDefendBase, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDefendGrowth, p2), _0024Mw(PropertiesId.PropertiesId_Level, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDefendWeaponBase_S, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDefendWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_AddParamWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDefendBaseMult_S, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDefendAdditional_S, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDefendAdditional_D, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDefendAdditional_NC, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDefendAura_NC, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDefendMult_S, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDefendMult_D, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDefendMult_NC, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDefendMultLevel2_NC, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDefendAdditionalLevel2_NC, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDefendAdditionalLevel3_NC, p2));
			break;
		case PropertiesId.PropertiesId_MagicDefend_F:
			result = Formula._0024zf(_0024Mw(PropertiesId.PropertiesId_MagicDefendBase, p2), _0024Mw(PropertiesId.PropertiesId_MagicDefendGrowth, p2), _0024Mw(PropertiesId.PropertiesId_Level, p2), _0024Mw(PropertiesId.PropertiesId_MagicDefendWeaponBase_S, p2), _0024Mw(PropertiesId.PropertiesId_MagicDefendWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_AddParamWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_MagicDefendBaseMult_S), _0024Mw(PropertiesId.PropertiesId_MagicDefendAdditional_S), _0024Mw(PropertiesId.PropertiesId_MagicDefendAdditional_D, p2), _0024Mw(PropertiesId.PropertiesId_MagicDefendAdditional_NC, p2), _0024Mw(PropertiesId.PropertiesId_MagicDefendAura_NC, p2), _0024Mw(PropertiesId.PropertiesId_MagicDefendMult_S, p2), _0024Mw(PropertiesId.PropertiesId_MagicDefendMult_D, p2), _0024Mw(PropertiesId.PropertiesId_MagicDefendMult_NC, p2), _0024Mw(PropertiesId.PropertiesId_MagicDefendMultLevel2_NC, p2), _0024Mw(PropertiesId.PropertiesId_MagicDefendAdditionalLevel2_NC, p2), _0024Mw(PropertiesId.PropertiesId_MagicDefendAdditionalLevel3_NC, p2));
			break;
		case PropertiesId.PropertiesId_Attack_F:
			result = Formula._0024aF(_0024Mw(PropertiesId.PropertiesId_AttackBase, p2), _0024Mw(PropertiesId.PropertiesId_AttackGrowth, p2), _0024Mw(PropertiesId.PropertiesId_Level, p2), _0024Mw(PropertiesId.PropertiesId_AttackWeaponBase_S, p2), _0024Mw(PropertiesId.PropertiesId_AttackWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_AddParamWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_AttackBaseMult_S, p2), _0024Mw(PropertiesId.PropertiesId_AttackAdditional_S, p2), _0024Mw(PropertiesId.PropertiesId_AttackAdditional_D, p2), _0024Mw(PropertiesId.PropertiesId_AttackAdditional_NC, p2), _0024Mw(PropertiesId.PropertiesId_AttackAura_NC, p2), _0024Mw(PropertiesId.PropertiesId_AttackMult_S, p2), _0024Mw(PropertiesId.PropertiesId_AttackMult_D, p2), _0024Mw(PropertiesId.PropertiesId_AttackMult_NC, p2), _0024Mw(PropertiesId.PropertiesId_AttackMultLevel2_NC, p2), _0024Mw(PropertiesId.PropertiesId_AttackAdditionalLevel2_NC, p2), _0024Mw(PropertiesId.PropertiesId_AttackAdditionalLevel3_NC, p2));
			break;
		case PropertiesId.PropertiesId_Spirit_F:
			result = Formula._0024bF(_0024Mw(PropertiesId.PropertiesId_SpiritBase, p2), _0024Mw(PropertiesId.PropertiesId_SpiritGrowth, p2), _0024Mw(PropertiesId.PropertiesId_Level, p2), _0024Mw(PropertiesId.PropertiesId_SpiritWeaponBase_S, p2), _0024Mw(PropertiesId.PropertiesId_SpiritWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_AddParamWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_SpiritBaseMult_S, p2), _0024Mw(PropertiesId.PropertiesId_SpiritAdditional_S, p2), _0024Mw(PropertiesId.PropertiesId_SpiritAdditional_D, p2), _0024Mw(PropertiesId.PropertiesId_SpiritAdditional_NC, p2), _0024Mw(PropertiesId.PropertiesId_SpiritAura_NC, p2), _0024Mw(PropertiesId.PropertiesId_SpiritMult_S, p2), _0024Mw(PropertiesId.PropertiesId_SpiritMult_D, p2), _0024Mw(PropertiesId.PropertiesId_SpiritMult_NC, p2), _0024Mw(PropertiesId.PropertiesId_SpiritMultLevel2_NC, p2), _0024Mw(PropertiesId.PropertiesId_SpiritAdditionalLevel2_NC, p2), _0024Mw(PropertiesId.PropertiesId_SpiritAdditionalLevel3_NC, p2));
			break;
		case PropertiesId.PropertiesId_Speed_F:
			result = Formula._0024cF(_0024Mw(PropertiesId.PropertiesId_SpeedBase, p2), _0024Mw(PropertiesId.PropertiesId_SpeedAdditional_S, p2), _0024Mw(PropertiesId.PropertiesId_SpeedAdditional_D, p2), _0024Mw(PropertiesId.PropertiesId_SpeedAdditional_NC, p2), _0024Mw(PropertiesId.PropertiesId_SpeedMult_S, p2), _0024Mw(PropertiesId.PropertiesId_SpeedMult_D, p2), _0024Mw(PropertiesId.PropertiesId_SpeedMult_NC, p2));
			break;
		case PropertiesId.PropertiesId_PhysicDamageAdd_F:
			result = Formula._0024CF(_0024Mw(PropertiesId.PropertiesId_PhysicDamageAdditionalAddLevel2_NC, p2), _0024Mw(PropertiesId.PropertiesId_TotalDamageAdd_D, p2), _0024Mw(PropertiesId.PropertiesId_TotalDamageAdd_NC, p2), _0024Mw(PropertiesId.PropertiesId_TotalDamageAddLevel2_NC, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDamageAdd_AdditionalLevel3_NC, p2));
			break;
		case PropertiesId.PropertiesId_MagicDamageAdd_F:
			result = Formula._0024dF(_0024Mw(PropertiesId.PropertiesId_MagicDamageAdditionalAddLevel2_NC, p2), _0024Mw(PropertiesId.PropertiesId_TotalDamageAdd_D, p2), _0024Mw(PropertiesId.PropertiesId_TotalDamageAdd_NC, p2), _0024Mw(PropertiesId.PropertiesId_TotalDamageAddLevel2_NC, p2), _0024Mw(PropertiesId.PropertiesId_MagicDamageAdd_AdditionalLevel3_NC, p2));
			break;
		case PropertiesId.PropertiesId_HealAdd_F:
			result = Formula._0024eF(_0024Mw(PropertiesId.PropertiesId_HealAdd_D, p2), _0024Mw(PropertiesId.PropertiesId_HealAdd_NC, p2), _0024Mw(PropertiesId.PropertiesId_HealAddLevel2_NC, p2));
			break;
		case PropertiesId.PropertiesId_ShieldHealAdd_F:
			result = Formula._0024EF(_0024Mw(PropertiesId.PropertiesId_ShieldHealAdd_NC, p2));
			break;
		case PropertiesId.PropertiesId_PhysicDamageSub_F:
			result = Formula._0024fF(_0024Mw(PropertiesId.PropertiesId_PhysicDamageAdditionalSub_D, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDamageAdditionalSub_NC, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDamageAdditionalSubLevel2_NC, p2), _0024Mw(PropertiesId.PropertiesId_TotalDamageSub_D, p2), _0024Mw(PropertiesId.PropertiesId_TotalDamageSub_NC, p2), _0024Mw(PropertiesId.PropertiesId_TotalDamageSubLevel2_NC, p2));
			break;
		case PropertiesId.PropertiesId_MagicDamageSub_F:
			result = Formula._0024FF(_0024Mw(PropertiesId.PropertiesId_MagicDamageAdditionalSub_D, p2), _0024Mw(PropertiesId.PropertiesId_MagicDamageAdditionalSub_NC, p2), _0024Mw(PropertiesId.PropertiesId_MagicDamageAdditionalSubLevel2_NC, p2), _0024Mw(PropertiesId.PropertiesId_TotalDamageSub_D, p2), _0024Mw(PropertiesId.PropertiesId_TotalDamageSub_NC, p2), _0024Mw(PropertiesId.PropertiesId_TotalDamageSubLevel2_NC, p2));
			break;
		case PropertiesId.PropertiesId_BeHealSub_F:
			result = Formula._0024hF(_0024Mw(PropertiesId.PropertiesId_BeHealSub_S, p2), _0024Mw(PropertiesId.PropertiesId_BeHealSub_D, p2), _0024Mw(PropertiesId.PropertiesId_BeHealSub_NC, p2), _0024Mw(PropertiesId.PropertiesId_BeHealSubLevel2_NC, p2));
			break;
		case PropertiesId.PropertiesId_Vampire_F:
			result = Formula._0024HF(_0024Mw(PropertiesId.PropertiesId_Vampire_S, p2), _0024Mw(PropertiesId.PropertiesId_Vampire_D, p2), _0024Mw(PropertiesId.PropertiesId_Vampire_NC, p2));
			break;
		case PropertiesId.PropertiesId_HealByVampire_F:
			result = Formula._0024iF(_0024Mw(PropertiesId.PropertiesId_HealByVampireAdditional_D, p2), _0024Mw(PropertiesId.PropertiesId_HealByVampireAdditional_NC, p2), _0024Mw(PropertiesId.PropertiesId_SkillHealByVampire, p2));
			break;
		case PropertiesId.PropertiesId_FightbackAttackDamageMult_F:
			result = Formula._0024IF(_0024Mw(PropertiesId.PropertiesId_FightbackAttackDamageMult_S, p2), _0024Mw(PropertiesId.PropertiesId_FightbackAttackDamageMult_D, p2), _0024Mw(PropertiesId.PropertiesId_FightbackAttackDamageMult_NC, p2), _0024Mw(PropertiesId.PropertiesId_FightbackAttackDamageMultLevel2_NC, p2), _0024Mw(PropertiesId.PropertiesId_FightbackAttackBaseDamageMult_S, p2), _0024Mw(PropertiesId.PropertiesId_FightbackAttackBaseDamageMult_D, p2), _0024Mw(PropertiesId.PropertiesId_FightbackAttackBaseDamageMult_NC, p2), _0024Mw(PropertiesId.PropertiesId_FightbackAttackBaseDamageMultLevel2_NC, p2));
			break;
		case PropertiesId.PropertiesId_DoubleHitAttackDamageMult_F:
			result = Formula._0024jF(_0024Mw(PropertiesId.PropertiesId_DoubleHitAttackDamageMult_S, p2), _0024Mw(PropertiesId.PropertiesId_DoubleHitAttackDamageMult_D, p2), _0024Mw(PropertiesId.PropertiesId_DoubleHitAttackDamageMult_NC, p2), _0024Mw(PropertiesId.PropertiesId_DoubleHitAttackDamageMultLevel2_NC, p2), _0024Mw(PropertiesId.PropertiesId_DoubleHitAttackBaseDamageMult_S, p2), _0024Mw(PropertiesId.PropertiesId_DoubleHitAttackBaseDamageMult_D, p2), _0024Mw(PropertiesId.PropertiesId_DoubleHitAttackBaseDamageMult_NC, p2), _0024Mw(PropertiesId.PropertiesId_DoubleHitAttackBaseDamageMultLevel2_NC, p2));
			break;
		case PropertiesId.PropertiesId_ChaseHitAttackDamageMult_F:
			result = Formula._0024JF(_0024Mw(PropertiesId.PropertiesId_ChaseHitAttackDamageMult_S, p2), _0024Mw(PropertiesId.PropertiesId_ChaseHitAttackDamageMult_D, p2), _0024Mw(PropertiesId.PropertiesId_ChaseHitAttackDamageMult_NC, p2), _0024Mw(PropertiesId.PropertiesId_ChaseHitAttackDamageMultLevel2_NC, p2), _0024Mw(PropertiesId.PropertiesId_ChaseHitAttackBaseDamageMult_S, p2), _0024Mw(PropertiesId.PropertiesId_ChaseHitAttackBaseDamageMult_D, p2), _0024Mw(PropertiesId.PropertiesId_ChaseHitAttackBaseDamageMult_NC, p2), _0024Mw(PropertiesId.PropertiesId_ChaseHitAttackBaseDamageMultLevel2_NC, p2));
			break;
		case PropertiesId.PropertiesId_DamageFeedback_F:
			result = Formula._0024kF(_0024Mw(PropertiesId.PropertiesId_DamageFeedback_S, p2), _0024Mw(PropertiesId.PropertiesId_DamageFeedback_D, p2), _0024Mw(PropertiesId.PropertiesId_DamageFeedback_NC, p2));
			break;
		case PropertiesId.PropertiesId_DodgeRate_F:
			result = Formula._0024KF(_0024Mw(PropertiesId.PropertiesId_DodgeRateAdditional_S, p2), _0024Mw(PropertiesId.PropertiesId_DodgeRateAdditional_D, p2), _0024Mw(PropertiesId.PropertiesId_DodgeRateAdditional_NC, p2), _0024Mw(PropertiesId.PropertiesId_DodgeRateAdditionalLevel2_NC, p2));
			break;
		case PropertiesId.PropertiesId_CriticalRate_F:
			result = Formula._0024lF(_0024Mw(PropertiesId.PropertiesId_CriticalRateBase_S, p2), _0024Mw(PropertiesId.PropertiesId_CriticalRateWeaponBase_S, p2), _0024Mw(PropertiesId.PropertiesId_CriticalRateGrowth_S, p2), _0024Mw(PropertiesId.PropertiesId_Level, p2), _0024Mw(PropertiesId.PropertiesId_CriticalRateBaseMult_S, p2), _0024Mw(PropertiesId.PropertiesId_CriticalRateAdditional_S, p2), _0024Mw(PropertiesId.PropertiesId_CriticalRateAdditional_D, p2), _0024Mw(PropertiesId.PropertiesId_CriticalRateMult_S, p2), _0024Mw(PropertiesId.PropertiesId_CriticalRateMult_D, p2), _0024Mw(PropertiesId.PropertiesId_CriticalRateMult_NC, p2), _0024Mw(PropertiesId.PropertiesId_CriticalRateMult2_NC, p2));
			break;
		case PropertiesId.PropertiesId_RealCriticalRate_F:
			result = Formula._0024mF(_0024RqC(PropertiesId.PropertiesId_CriticalRate_F, p2), _0024Mw(PropertiesId.PropertiesId_CriticalRateAdditional_NC, p2), _0024Mw(PropertiesId.PropertiesId_CriticalRateAdditionalLevel2_NC, p2), _0024Mw(PropertiesId.PropertiesId_RealCriticalRate_D, p2), _0024Mw(PropertiesId.PropertiesId_SkillCriticalRate, p2));
			break;
		case PropertiesId.PropertiesId_CriticalRateSub_F:
			result = Formula._0024MF(_0024Mw(PropertiesId.PropertiesId_CriticalRateSub_NC, p2), _0024Mw(PropertiesId.PropertiesId_CriticalRateSub_S, p2), _0024Mw(PropertiesId.PropertiesId_CriticalRateSub_D, p2));
			break;
		case PropertiesId.PropertiesId_CriticalAdd_F:
			result = Formula._0024nF(_0024Mw(PropertiesId.PropertiesId_CriticalBaseAdd, p2), _0024Mw(PropertiesId.PropertiesId_CriticalAddAdditional_S, p2), _0024Mw(PropertiesId.PropertiesId_CriticalAddAdditional_D, p2), _0024Mw(PropertiesId.PropertiesId_CriticalAddAdditional_NC, p2), _0024Mw(PropertiesId.PropertiesId_SkillCriticalAdd, p2), _0024Mw(PropertiesId.PropertiesId_CriticalAddAdditionalLevel2_NC, p2));
			break;
		case PropertiesId.PropertiesId_CriticalAddSub_F:
			result = Formula._0024NF(_0024Mw(PropertiesId.PropertiesId_CriticalAddSub_NC, p2), _0024Mw(PropertiesId.PropertiesId_CriticalAddSub_S, p2), _0024Mw(PropertiesId.PropertiesId_CriticalAddSub_D, p2));
			break;
		case PropertiesId.PropertiesId_PhysicDefendBreakThrough_F:
			result = Formula._0024oF(_0024Mw(PropertiesId.PropertiesId_PhysicDefendBreakThroughAdditional_S, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDefendBreakThroughAdditional_D, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDefendBreakThroughAdditional_NC, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDefendBreakThroughAdditionalLevel2_NC, p2), _0024Mw(PropertiesId.PropertiesId_SkillPhysicDefendBreakThrough, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDefendBreakThrough_AdditionalLevel3_NC, p2));
			break;
		case PropertiesId.PropertiesId_MagicDefendBreakThrough_F:
			result = Formula._0024OF(_0024Mw(PropertiesId.PropertiesId_MagicDefendBreakThroughAdditional_S, p2), _0024Mw(PropertiesId.PropertiesId_MagicDefendBreakThroughAdditional_D, p2), _0024Mw(PropertiesId.PropertiesId_MagicDefendBreakThroughAdditional_NC, p2), _0024Mw(PropertiesId.PropertiesId_MagicDefendBreakThroughAdditionalLevel2_NC, p2), _0024Mw(PropertiesId.PropertiesId_SkillMagicDefendBreakThrough, p2), _0024Mw(PropertiesId.PropertiesId_MagicDefendBreakThrough_AdditionalLevel3_NC, p2));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Ice2Fire_F:
			result = Formula._0024PF(_0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Ice2Fire_S, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Ice2Fire_D, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Ice2Fire_NC, p2));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Electricity2Ice_F:
			result = Formula._0024PF(_0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Electricity2Ice_S, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Electricity2Ice_D, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Electricity2Ice_NC, p2));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Fire2Electricity_F:
			result = Formula._0024PF(_0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Fire2Electricity_S, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Fire2Electricity_D, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Fire2Electricity_NC, p2));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Light2Shadow_F:
			result = Formula._0024PF(_0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Light2Shadow_S, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Light2Shadow_D, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Light2Shadow_NC, p2));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Shadow2Light_F:
			result = Formula._0024PF(_0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Shadow2Light_S, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Shadow2Light_D, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Shadow2Light_NC, p2));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Dusk2Light_F:
			result = Formula._0024PF(_0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Dusk2Light_S, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Dusk2Light_D, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Dusk2Light_NC, p2));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Shadow2Dusk_F:
			result = Formula._0024PF(_0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Shadow2Dusk_S, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Shadow2Dusk_D, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Shadow2Dusk_NC, p2));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Fire2Demon_F:
			result = Formula._0024PF(_0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Fire2Demon_S, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Fire2Demon_D, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Fire2Demon_NC, p2));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Ice2Demon_F:
			result = Formula._0024PF(_0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Ice2Demon_S, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Ice2Demon_D, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Ice2Demon_NC, p2));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Electricity2Demon_F:
			result = Formula._0024PF(_0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Electricity2Demon_S, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Electricity2Demon_D, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Electricity2Demon_NC, p2));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Light2God_F:
			result = Formula._0024PF(_0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Light2God_S, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Light2God_D, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Light2God_NC, p2));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Shadow2God_F:
			result = Formula._0024PF(_0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Shadow2God_S, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Shadow2God_D, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Shadow2God_NC, p2));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Dusk2God_F:
			result = Formula._0024PF(_0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Dusk2God_S, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Dusk2God_D, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Dusk2God_NC, p2));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_God2Fire_F:
			result = Formula._0024PF(_0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_God2Fire_S, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_God2Fire_D, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_God2Fire_NC, p2));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_God2Ice_F:
			result = Formula._0024PF(_0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_God2Ice_S, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_God2Ice_D, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_God2Ice_NC, p2));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_God2Electricity_F:
			result = Formula._0024PF(_0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_God2Electricity_S, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_God2Electricity_D, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_God2Electricity_NC, p2));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Demon2Light_F:
			result = Formula._0024PF(_0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Demon2Light_S, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Demon2Light_D, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Demon2Light_NC, p2));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Demon2Shadow_F:
			result = Formula._0024PF(_0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Demon2Shadow_S, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Demon2Shadow_D, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Demon2Shadow_NC, p2));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Demon2Dusk_F:
			result = Formula._0024PF(_0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Demon2Dusk_S, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Demon2Dusk_D, p2), _0024Mw(PropertiesId.PropertiesId_ActorSignEnhance_Demon2Dusk_NC, p2));
			break;
		case PropertiesId.PropertiesId_OugiPowerPointInit_F:
			result = Formula._0024xF(_0024Mw(PropertiesId.PropertiesId_OugiPowerPointInitAdditional_S, p2));
			break;
		case PropertiesId.PropertiesId_OugiPowerPointMax_F:
			result = Formula._0024XF(_0024Mw(PropertiesId.PropertiesId_OugiPowerPointMaxBase, p2), _0024Mw(PropertiesId.PropertiesId_OugiPowerPointMaxAdditional_S, p2));
			break;
		case PropertiesId.PropertiesId_OugiPowerPointAddOnBattleTurnEnd_F:
			result = Formula._0024yF(_0024Mw(PropertiesId.PropertiesId_OugiPowerPointAddOnBattleTurnEndBase, p2), _0024Mw(PropertiesId.PropertiesId_OugiPowerPointAddOnBattleTurnEndAdditional_S, p2), _0024Mw(PropertiesId.PropertiesId_OugiPowerPointAddOnBattleTurnEndAdditional_D, p2));
			break;
		case PropertiesId.PropertiesId_FireDamageAdditionalSub_F:
			result = Formula._0024gF(_0024Mw(PropertiesId.PropertiesId_FireDamageAdditionalSub_S, p2), _0024Mw(PropertiesId.PropertiesId_FireDamageAdditionalSub_D, p2), _0024Mw(PropertiesId.PropertiesId_FireDamageAdditionalSub_NC, p2));
			break;
		case PropertiesId.PropertiesId_IceDamageAdditionalSub_F:
			result = Formula._0024gF(_0024Mw(PropertiesId.PropertiesId_IceDamageAdditionalSub_S, p2), _0024Mw(PropertiesId.PropertiesId_IceDamageAdditionalSub_D, p2), _0024Mw(PropertiesId.PropertiesId_IceDamageAdditionalSub_NC, p2));
			break;
		case PropertiesId.PropertiesId_ElectricityDamageAdditionalSub_F:
			result = Formula._0024gF(_0024Mw(PropertiesId.PropertiesId_ElectricityDamageAdditionalSub_S, p2), _0024Mw(PropertiesId.PropertiesId_ElectricityDamageAdditionalSub_D, p2), _0024Mw(PropertiesId.PropertiesId_ElectricityDamageAdditionalSub_NC, p2));
			break;
		case PropertiesId.PropertiesId_LightDamageAdditionalSub_F:
			result = Formula._0024gF(_0024Mw(PropertiesId.PropertiesId_LightDamageAdditionalSub_S, p2), _0024Mw(PropertiesId.PropertiesId_LightDamageAdditionalSub_D, p2), _0024Mw(PropertiesId.PropertiesId_LightDamageAdditionalSub_NC, p2));
			break;
		case PropertiesId.PropertiesId_ShadowDamageAdditionalSub_F:
			result = Formula._0024gF(_0024Mw(PropertiesId.PropertiesId_ShadowDamageAdditionalSub_S, p2), _0024Mw(PropertiesId.PropertiesId_ShadowDamageAdditionalSub_D, p2), _0024Mw(PropertiesId.PropertiesId_ShadowDamageAdditionalSub_NC, p2));
			break;
		case PropertiesId.PropertiesId_DuskDamageAdditionalSub_F:
			result = Formula._0024gF(_0024Mw(PropertiesId.PropertiesId_DuskDamageAdditionalSub_S, p2), _0024Mw(PropertiesId.PropertiesId_DuskDamageAdditionalSub_D, p2), _0024Mw(PropertiesId.PropertiesId_DuskDamageAdditionalSub_NC, p2));
			break;
		case PropertiesId.PropertiesId_GodDamageAdditionalSub_F:
			result = Formula._0024gF(_0024Mw(PropertiesId.PropertiesId_GodDamageAdditionalSub_S, p2), _0024Mw(PropertiesId.PropertiesId_GodDamageAdditionalSub_D, p2), _0024Mw(PropertiesId.PropertiesId_GodDamageAdditionalSub_NC, p2));
			break;
		case PropertiesId.PropertiesId_DemonDamageAdditionalSub_F:
			result = Formula._0024gF(_0024Mw(PropertiesId.PropertiesId_DemonDamageAdditionalSub_S, p2), _0024Mw(PropertiesId.PropertiesId_DemonDamageAdditionalSub_D, p2), _0024Mw(PropertiesId.PropertiesId_DemonDamageAdditionalSub_NC, p2));
			break;
		case PropertiesId.PropertiesId_HpMaxWhite_F:
			result = Formula._0024zF(_0024Mw(PropertiesId.PropertiesId_HpBaseMax, p2), _0024Mw(PropertiesId.PropertiesId_HpMaxGrowth, p2), _0024Mw(PropertiesId.PropertiesId_Level, p2), _0024Mw(PropertiesId.PropertiesId_HpMaxWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_AddParamWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_HpBaseMaxMult_S, p2));
			break;
		case PropertiesId.PropertiesId_PhysicDefendWhite_F:
			result = Formula._0024ZF(_0024Mw(PropertiesId.PropertiesId_PhysicDefendBase, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDefendGrowth, p2), _0024Mw(PropertiesId.PropertiesId_Level, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDefendWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_AddParamWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDefendBaseMult_S, p2));
			break;
		case PropertiesId.PropertiesId_MagicDefendWhite_F:
			result = Formula._0024ag(_0024Mw(PropertiesId.PropertiesId_MagicDefendBase, p2), _0024Mw(PropertiesId.PropertiesId_MagicDefendGrowth, p2), _0024Mw(PropertiesId.PropertiesId_Level, p2), _0024Mw(PropertiesId.PropertiesId_MagicDefendWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_AddParamWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_MagicDefendBaseMult_S, p2));
			break;
		case PropertiesId.PropertiesId_AttackWhite_F:
			result = Formula._0024Ag(_0024Mw(PropertiesId.PropertiesId_AttackBase, p2), _0024Mw(PropertiesId.PropertiesId_AttackGrowth, p2), _0024Mw(PropertiesId.PropertiesId_Level, p2), _0024Mw(PropertiesId.PropertiesId_AttackWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_AddParamWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_AttackBaseMult_S, p2));
			break;
		case PropertiesId.PropertiesId_SpiritWhite_F:
			result = Formula._0024bg(_0024Mw(PropertiesId.PropertiesId_SpiritBase, p2), _0024Mw(PropertiesId.PropertiesId_SpiritGrowth, p2), _0024Mw(PropertiesId.PropertiesId_Level, p2), _0024Mw(PropertiesId.PropertiesId_SpiritWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_AddParamWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_SpiritBaseMult_S, p2));
			break;
		case PropertiesId.PropertiesId_CriticalRateWhite_F:
			result = Formula._0024Bg(_0024Mw(PropertiesId.PropertiesId_CriticalRateBase_S, p2), _0024Mw(PropertiesId.PropertiesId_CriticalRateGrowth_S, p2), _0024Mw(PropertiesId.PropertiesId_Level, p2), _0024Mw(PropertiesId.PropertiesId_CriticalRateBaseMult_S, p2));
			break;
		case PropertiesId.PropertiesId_HpMaxWeapon_F:
			result = Formula._0024fg(_0024Mw(PropertiesId.PropertiesId_HpMaxWeaponBase_S, p2), _0024Mw(PropertiesId.PropertiesId_HpMaxWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_AddParamWeapon_S, p2));
			break;
		case PropertiesId.PropertiesId_PhysicDefendWeapon_F:
			result = Formula._0024Fg(_0024Mw(PropertiesId.PropertiesId_PhysicDefendWeaponBase_S, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDefendWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_AddParamWeapon_S, p2));
			break;
		case PropertiesId.PropertiesId_MagicDefendWeapon_F:
			result = Formula._0024gg(_0024Mw(PropertiesId.PropertiesId_MagicDefendWeaponBase_S, p2), _0024Mw(PropertiesId.PropertiesId_PhysicDefendWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_AddParamWeapon_S, p2));
			break;
		case PropertiesId.PropertiesId_AttackWeapon_F:
			result = Formula._0024Gg(_0024Mw(PropertiesId.PropertiesId_AttackWeaponBase_S, p2), _0024Mw(PropertiesId.PropertiesId_AttackWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_AddParamWeapon_S, p2));
			break;
		case PropertiesId.PropertiesId_SpiritWeapon_F:
			result = Formula._0024hg(_0024Mw(PropertiesId.PropertiesId_SpiritWeaponBase_S, p2), _0024Mw(PropertiesId.PropertiesId_SpiritWeapon_S, p2), _0024Mw(PropertiesId.PropertiesId_AddParamWeapon_S, p2));
			break;
		case PropertiesId.PropertiesId_CriticalRateWeapon_F:
			result = Formula._0024Hg(_0024Mw(PropertiesId.PropertiesId_CriticalRateWeaponBase_S, p2));
			break;
		case PropertiesId.PropertiesId_ShieldHpMax_F:
			result = Formula._0024YF(_0024Mw(PropertiesId.PropertiesId_ShieldHpBaseMax, p2), _0024Mw(PropertiesId.PropertiesId_ShieldHpMaxGrowth, p2), _0024Mw(PropertiesId.PropertiesId_Level, p2), _0024RqC(PropertiesId.PropertiesId_HpMax_F, p2), _0024Mw(PropertiesId.PropertiesId_ShieldHpAddByHpMaxPercent, p2));
			break;
		case PropertiesId.PropertiesId_HpMultDamageSub_F:
			result = Formula._0024RF(_0024Mw(PropertiesId.PropertiesId_HpMultDamageSub_S, p2), _0024Mw(PropertiesId.PropertiesId_HpMultDamageSub_D, p2));
			break;
		case PropertiesId.PropertiesId_TearlessGateDamageCount_F:
			result = Formula._0024jg(_0024Mw(PropertiesId.PropertiesId_TearlessGateDamageCount, p2), _0024Mw(PropertiesId.PropertiesId_TearlessGateDamageCountAdd_NC, p2));
			break;
		case PropertiesId.PropertiesId_TearlessGateDamageCritical_F:
			result = Formula._0024Jg(_0024Mw(PropertiesId.PropertiesId_TearlessGateDamageCritical, p2), _0024Mw(PropertiesId.PropertiesId_TearlessGateDamageCriticalAdd_NC, p2));
			break;
		case PropertiesId.PropertiesId_TearlessGateCriticalDamageMultiplier_F:
			result = Formula._0024kg(_0024Mw(PropertiesId.PropertiesId_TearlessGateCriticalDamageMultiplier, p2), _0024Mw(PropertiesId.PropertiesId_TearlessGateCriticalDamageMultiplierAdd_NC, p2));
			break;
		case PropertiesId.PropertiesId_TearlessGateDamageProbability_F:
			result = Formula._0024Kg(_0024Mw(PropertiesId.PropertiesId_TearlessGateDamageProbability, p2), _0024Mw(PropertiesId.PropertiesId_TearlessGateDamageProbabilityAdd_NC, p2));
			break;
		case PropertiesId.PropertiesId_FaBaoEnergyInit_F:
			result = _0024Mw(PropertiesId.PropertiesId_FaBaoEnergyInit_NC, p2);
			break;
		case PropertiesId.PropertiesId_FaBaoEnergyRestore_F:
			result = _0024Mw(PropertiesId.PropertiesId_FaBaoEnergyRestore_NC, p2);
			break;
		}
		return result;
	}
}

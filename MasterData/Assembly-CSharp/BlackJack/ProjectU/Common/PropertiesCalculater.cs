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
		public abstract PropertiesCalculaterType _0024opC();

		public abstract bool _0024OpC();

		public abstract IPooledPropertiesCalculater _0024ppC();

		protected abstract IPooledPropertiesCalculater _0024TpC();

		public virtual void _0024PpC(IPooledPropertiesCalculater _1)
		{
		}

		public abstract void _0024qpC();
	}

	public abstract class AbstractPropertiesCalculaterPoolBase : AbstractPropertiesCalculaterPool
	{
		private Queue<IPooledPropertiesCalculater> _0024al = new Queue<IPooledPropertiesCalculater>();

		private List<IPooledPropertiesCalculater> _0024Al = new List<IPooledPropertiesCalculater>();

		public AbstractPropertiesCalculaterPoolBase()
		{
			_0024al = new Queue<IPooledPropertiesCalculater>(100);
			_0024Al = new List<IPooledPropertiesCalculater>(100);
		}

		public override bool _0024OpC()
		{
			return false;
		}

		public override IPooledPropertiesCalculater _0024ppC()
		{
			Queue<IPooledPropertiesCalculater> queue = _0024al;
			if (queue.Count > 0)
			{
				IPooledPropertiesCalculater pooledPropertiesCalculater = queue.Dequeue();
				_0024Al.Add(pooledPropertiesCalculater);
				return pooledPropertiesCalculater;
			}
			IPooledPropertiesCalculater pooledPropertiesCalculater2 = _0024TpC();
			_0024Al.Add(pooledPropertiesCalculater2);
			return pooledPropertiesCalculater2;
		}

		public override void _0024PpC(IPooledPropertiesCalculater _1)
		{
			_0024Al.Remove(_1);
			_1._0024NpC();
			_0024al.Enqueue(_1);
		}

		public override void _0024qpC()
		{
			foreach (IPooledPropertiesCalculater item in _0024Al)
			{
				item._0024NpC();
				_0024al.Enqueue(item);
			}
			_0024Al.Clear();
		}
	}

	public class PropertiesCalculaterPoolNormal : AbstractPropertiesCalculaterPoolBase
	{
		public override PropertiesCalculaterType _0024opC()
		{
			return PropertiesCalculaterType.PropertiesCalculaterType_Noramal;
		}

		protected override IPooledPropertiesCalculater _0024TpC()
		{
			return new PropertiesCalculater();
		}
	}

	public class PropertiesCalculaterPoolTiny : AbstractPropertiesCalculaterPoolBase
	{
		public override PropertiesCalculaterType _0024opC()
		{
			return PropertiesCalculaterType.PropertiesCalculaterType_Tiny;
		}

		protected override IPooledPropertiesCalculater _0024TpC()
		{
			return new PropertiesCalculaterTiny();
		}
	}

	public class PropertiesCalculaterPoolNoCache : AbstractPropertiesCalculaterPoolBase
	{
		public override PropertiesCalculaterType _0024opC()
		{
			return PropertiesCalculaterType.PropertiesCalculaterType_NoCache;
		}

		protected override IPooledPropertiesCalculater _0024TpC()
		{
			return new PropertiesCalculaterNoCache();
		}
	}

	public abstract class AbstractPropertiesCalculaterPoolFakeBase : AbstractPropertiesCalculaterPool
	{
		public override bool _0024OpC()
		{
			return true;
		}

		public override IPooledPropertiesCalculater _0024ppC()
		{
			return _0024TpC();
		}

		public override void _0024qpC()
		{
		}
	}

	public class PropertiesCalculaterPoolFakeNormal : AbstractPropertiesCalculaterPoolFakeBase
	{
		public override PropertiesCalculaterType _0024opC()
		{
			return PropertiesCalculaterType.PropertiesCalculaterType_Noramal;
		}

		protected override IPooledPropertiesCalculater _0024TpC()
		{
			return new PropertiesCalculater();
		}
	}

	public class PropertiesCalculaterPoolFakeTiny : AbstractPropertiesCalculaterPoolFakeBase
	{
		public override PropertiesCalculaterType _0024opC()
		{
			return PropertiesCalculaterType.PropertiesCalculaterType_Tiny;
		}

		protected override IPooledPropertiesCalculater _0024TpC()
		{
			return new PropertiesCalculaterTiny();
		}
	}

	public class PropertiesCalculaterPoolFakeNoCache : AbstractPropertiesCalculaterPoolFakeBase
	{
		public override PropertiesCalculaterType _0024opC()
		{
			return PropertiesCalculaterType.PropertiesCalculaterType_NoCache;
		}

		protected override IPooledPropertiesCalculater _0024TpC()
		{
			return new PropertiesCalculaterNoCache();
		}
	}

	private byte[] _0024zK;

	[CompilerGenerated]
	private Action<int> _0024ZK;

	protected int m_propertiesGroupDirtyMask;

	protected List<IPropertiesProvider> m_providerSet = new List<IPropertiesProvider>();

	protected Fix64?[] m_propertiesValueCacheList;

	public event Action<int> EventOnPropertiesGroupDirty
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024ZK;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024ZK, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024ZK;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024ZK, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected PropertiesCalculater()
	{
		_0024QpC();
	}

	protected virtual void _0024QpC()
	{
		m_propertiesValueCacheList = new Fix64?[PropertiesHelper.Instance.PropertiesCount];
		_0024zK = new byte[PropertiesHelper.Instance.PropertiesCount];
		Array.Clear(_0024zK, 0, _0024zK.Length);
	}

	public virtual PropertiesCalculaterType _0024npC()
	{
		return PropertiesCalculaterType.PropertiesCalculaterType_Noramal;
	}

	public virtual void _0024NpC()
	{
		if (m_propertiesValueCacheList != null)
		{
			Array.Clear(m_propertiesValueCacheList, 0, m_propertiesValueCacheList.Length);
		}
		if (_0024zK != null)
		{
			Array.Clear(_0024zK, 0, _0024zK.Length);
		}
		m_providerSet.Clear();
		_0024ZK = null;
	}

	public Fix64 _0024lw(PropertiesId _1, PropertieDependency _1 = null)
	{
		return _0024qFC(_1);
	}

	public virtual Fix64 _0024qFC(PropertiesId _1, PropertieDependency _1 = null)
	{
		ConfigDataPropertiesInfo propertiesInfoById = PropertiesHelper.Instance.GetPropertiesInfoById(_1);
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
			return _0024Ow(propertiesInfoById, _1);
		}
		Fix64? fix = m_propertiesValueCacheList[(int)_1];
		if (!_0024spC())
		{
			if (fix.HasValue)
			{
				return fix.Value;
			}
		}
		else if (_0024RpC(propertiesInfoById.Group))
		{
			_0024SpC(propertiesInfoById.Group);
		}
		else if (fix.HasValue)
		{
			return fix.Value;
		}
		Fix64 fix2 = _0024Ow(propertiesInfoById, _1);
		m_propertiesValueCacheList[propertiesInfoById.ID] = fix2;
		return fix2;
	}

	public void _0024Lw(IPropertiesProvider _1)
	{
		if (!m_providerSet.Contains(_1))
		{
			m_providerSet.Add(_1);
			_1._0024inC((int num) =>
			{
				_0024rpC(num);
			});
			_0024rpC();
		}
	}

	public void _0024mw(IPropertiesProvider _1)
	{
		if (m_providerSet.Contains(_1))
		{
			_1._0024InC((int num) =>
			{
				_0024rpC(num);
			});
			m_providerSet.Remove(_1);
			_0024rpC();
		}
	}

	public void _0024Mw()
	{
		foreach (IPropertiesProvider item in m_providerSet)
		{
			item._0024InC((int num) =>
			{
				_0024rpC(num);
			});
		}
		m_providerSet.Clear();
		_0024rpC();
	}

	public virtual void _0024rpC(int _1 = 0)
	{
		for (int i = _1; i < PropertiesHelper.Instance.GroupCount; i++)
		{
			m_propertiesGroupDirtyMask |= 1 << i;
		}
		if (_0024ZK != null)
		{
			_0024ZK(_1);
		}
	}

	public void _0024nw(uint _1)
	{
		if (_1 == 0)
		{
			return;
		}
		for (int i = 0; i <= 2; i++)
		{
			if ((_1 & (uint)(1 << i)) != 0)
			{
				_0024rpC(i);
				break;
			}
		}
	}

	private bool _0024Nw(ConfigDataPropertiesInfo _1)
	{
		if (_0024zK[_1.ID] != 0)
		{
			return false;
		}
		_0024zK[_1.ID] = 1;
		return true;
	}

	private void _0024ow(ConfigDataPropertiesInfo _1)
	{
		_0024zK[_1.ID] = 0;
	}

	protected Fix64 _0024Ow(ConfigDataPropertiesInfo _1, PropertieDependency _1 = null)
	{
		Fix64 result = Fix64.Zero;
		if (!_0024Nw(_1))
		{
			_0024ow(_1);
			DebugUtility._0024rdb($"Property {_1.ID} Has Loop Dependency");
			Fix64? fix = m_propertiesValueCacheList[_1.ID];
			if (fix.HasValue)
			{
				return fix.Value;
			}
			return Fix64.Zero;
		}
		Fix64 _2;
		switch (_1.Algorithm)
		{
		case PropertiesALG.PropertiesALG_Add:
			foreach (IPropertiesProvider item in m_providerSet)
			{
				if (item._0024enC(_1.Group) && item._0024FnC((PropertiesId)_1.ID, out _2))
				{
					result += _2;
				}
			}
			break;
		case PropertiesALG.PropertiesALG_Min:
		{
			result = Fix64.MaxValue;
			bool flag3 = false;
			foreach (IPropertiesProvider item2 in m_providerSet)
			{
				if (item2._0024enC(_1.Group) && item2._0024gnC((PropertiesId)_1.ID, out _2))
				{
					result = ((result < _2) ? result : _2);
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
				if (item3._0024enC(_1.Group) && item3._0024GnC((PropertiesId)_1.ID, out _2))
				{
					result = ((result > _2) ? result : _2);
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
				if (item4._0024enC(_1.Group) && item4._0024hnC((PropertiesId)_1.ID, out _2))
				{
					result *= _2;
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
				if (item5._0024enC(_1.Group) && item5._0024HnC((PropertiesId)_1.ID, out _2))
				{
					result *= _2;
					flag = true;
				}
			}
			result = (flag ? result : Fix64.One);
			break;
		}
		case PropertiesALG.PropertiesALG_Custom:
			result = _0024tpC((PropertiesId)_1.ID, _1);
			break;
		}
		_0024ow(_1);
		return result;
	}

	protected virtual bool _0024RpC(int _1)
	{
		return (m_propertiesGroupDirtyMask & (1 << _1)) != 0;
	}

	protected virtual bool _0024spC()
	{
		return m_propertiesGroupDirtyMask != 0;
	}

	protected virtual void _0024SpC(int _1)
	{
		ConfigDataPropertiesInfo[][] propertiesListForGroups = PropertiesHelper.Instance.PropertiesListForGroups;
		if (propertiesListForGroups.Length > _1 && propertiesListForGroups[_1] != null)
		{
			for (int i = 0; i < propertiesListForGroups[_1].Length; i++)
			{
				m_propertiesValueCacheList[propertiesListForGroups[_1][i].ID] = null;
			}
			m_propertiesGroupDirtyMask ^= 1 << _1;
		}
	}

	public static ConfigDataPropertiesInfo _0024pw(PropertiesId _1)
	{
		if ((int)_1 < PropertiesHelper.Instance.PropertiesCount)
		{
			return PropertiesHelper.Instance.PropertiesInfos[(int)_1];
		}
		return null;
	}

	public static int _0024Pw(PropertiesId _1)
	{
		return 1 << PropertiesHelper.Instance.PropertiesInfos[(int)_1].Group;
	}

	public static int _0024qw(PropertiesId _1)
	{
		return PropertiesHelper.Instance.PropertiesInfos[(int)_1].Group;
	}

	protected void _0024Qw(int _1)
	{
		_0024rpC(_1);
	}

	public bool _0024enC(int _1)
	{
		foreach (IPropertiesProvider item in m_providerSet)
		{
			if (item._0024enC(_1))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024EnC(PropertiesId _1)
	{
		foreach (IPropertiesProvider item in m_providerSet)
		{
			if (item._0024EnC(_1))
			{
				return true;
			}
		}
		return false;
	}

	public int _0024fnC()
	{
		int num = 0;
		foreach (IPropertiesProvider item in m_providerSet)
		{
			num |= item._0024fnC();
		}
		return num;
	}

	public bool _0024FnC(PropertiesId _1, out Fix64 _1)
	{
		bool result = false;
		_1 = Fix64.Zero;
		foreach (IPropertiesProvider item in m_providerSet)
		{
			if (item._0024FnC(_1, out var _2))
			{
				_1 += _2;
				result = true;
			}
		}
		return result;
	}

	public bool _0024gnC(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.MaxValue;
		bool flag = false;
		foreach (IPropertiesProvider item in m_providerSet)
		{
			if (item._0024gnC(_1, out var _2))
			{
				_1 = ((_1 < _2) ? _1 : _2);
				flag = true;
			}
		}
		_1 = (flag ? _1 : Fix64.Zero);
		return flag;
	}

	public bool _0024GnC(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.MinValue;
		bool flag = false;
		foreach (IPropertiesProvider item in m_providerSet)
		{
			if (item._0024gnC(_1, out var _2))
			{
				_1 = ((_1 > _2) ? _1 : _2);
				flag = true;
			}
		}
		_1 = (flag ? _1 : Fix64.Zero);
		return flag;
	}

	public bool _0024hnC(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.One;
		bool result = false;
		foreach (IPropertiesProvider item in m_providerSet)
		{
			if (item._0024hnC(_1, out var _2))
			{
				_1 *= _2;
				result = true;
			}
		}
		return result;
	}

	public bool _0024HnC(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.One;
		bool result = false;
		foreach (IPropertiesProvider item in m_providerSet)
		{
			if (item._0024HnC(_1, out var _2))
			{
				_1 *= _2;
				result = true;
			}
		}
		return result;
	}

	public void _0024inC(Action<int> _1)
	{
		EventOnPropertiesGroupDirty += _1;
	}

	public void _0024InC(Action<int> _1)
	{
		EventOnPropertiesGroupDirty -= _1;
	}

	public string _0024rw(PropertiesId _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (IPropertiesProvider item in m_providerSet)
		{
			Fix64 _2 = Fix64.Zero;
			if (item._0024FnC(_1, out _2))
			{
				stringBuilder.AppendLine($"propertiesId:{_1} value:{_2}, provider:{item.GetType()}");
			}
		}
		return stringBuilder.ToString();
	}

	protected virtual Fix64 _0024tpC(PropertiesId _1, PropertieDependency _1 = null)
	{
		Fix64 result = Fix64.Zero;
		switch (_1)
		{
		case PropertiesId.PropertiesId_HpMax_F:
			result = Formula._0024xf(_0024lw(PropertiesId.PropertiesId_HpBaseMax, _1), _0024lw(PropertiesId.PropertiesId_HpMaxGrowth, _1), _0024lw(PropertiesId.PropertiesId_Level, _1), _0024lw(PropertiesId.PropertiesId_HpMaxWeaponBase_S, _1), _0024lw(PropertiesId.PropertiesId_HpMaxWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_AddParamWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_HpBaseMaxMult_S, _1), _0024lw(PropertiesId.PropertiesId_HpAdditional_S, _1), _0024lw(PropertiesId.PropertiesId_HpMaxMult_S, _1), _0024lw(PropertiesId.PropertiesId_HpMaxMult_D, _1), _0024lw(PropertiesId.PropertiesId_HpAdditional_D, _1));
			break;
		case PropertiesId.PropertiesId_MovePointMax_F:
			result = Formula._0024Xf(_0024lw(PropertiesId.PropertiesId_MovePointBaseMax, _1), _0024lw(PropertiesId.PropertiesId_MovePointAddMax_S, _1), _0024lw(PropertiesId.PropertiesId_MovePointAddMax_D, _1), _0024lw(PropertiesId.PropertiesId_MovePointAddMax_NC, _1));
			break;
		case PropertiesId.PropertiesId_PhysicDefend_F:
			result = Formula._0024yf(_0024lw(PropertiesId.PropertiesId_PhysicDefendBase, _1), _0024lw(PropertiesId.PropertiesId_PhysicDefendGrowth, _1), _0024lw(PropertiesId.PropertiesId_Level, _1), _0024lw(PropertiesId.PropertiesId_PhysicDefendWeaponBase_S, _1), _0024lw(PropertiesId.PropertiesId_PhysicDefendWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_AddParamWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_PhysicDefendBaseMult_S, _1), _0024lw(PropertiesId.PropertiesId_PhysicDefendAdditional_S, _1), _0024lw(PropertiesId.PropertiesId_PhysicDefendAdditional_D, _1), _0024lw(PropertiesId.PropertiesId_PhysicDefendAdditional_NC, _1), _0024lw(PropertiesId.PropertiesId_PhysicDefendAura_NC, _1), _0024lw(PropertiesId.PropertiesId_PhysicDefendMult_S, _1), _0024lw(PropertiesId.PropertiesId_PhysicDefendMult_D, _1), _0024lw(PropertiesId.PropertiesId_PhysicDefendMult_NC, _1), _0024lw(PropertiesId.PropertiesId_PhysicDefendMultLevel2_NC, _1), _0024lw(PropertiesId.PropertiesId_PhysicDefendAdditionalLevel2_NC, _1), _0024lw(PropertiesId.PropertiesId_PhysicDefendAdditionalLevel3_NC, _1));
			break;
		case PropertiesId.PropertiesId_MagicDefend_F:
			result = Formula._0024zf(_0024lw(PropertiesId.PropertiesId_MagicDefendBase, _1), _0024lw(PropertiesId.PropertiesId_MagicDefendGrowth, _1), _0024lw(PropertiesId.PropertiesId_Level, _1), _0024lw(PropertiesId.PropertiesId_MagicDefendWeaponBase_S, _1), _0024lw(PropertiesId.PropertiesId_MagicDefendWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_AddParamWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_MagicDefendBaseMult_S), _0024lw(PropertiesId.PropertiesId_MagicDefendAdditional_S), _0024lw(PropertiesId.PropertiesId_MagicDefendAdditional_D, _1), _0024lw(PropertiesId.PropertiesId_MagicDefendAdditional_NC, _1), _0024lw(PropertiesId.PropertiesId_MagicDefendAura_NC, _1), _0024lw(PropertiesId.PropertiesId_MagicDefendMult_S, _1), _0024lw(PropertiesId.PropertiesId_MagicDefendMult_D, _1), _0024lw(PropertiesId.PropertiesId_MagicDefendMult_NC, _1), _0024lw(PropertiesId.PropertiesId_MagicDefendMultLevel2_NC, _1), _0024lw(PropertiesId.PropertiesId_MagicDefendAdditionalLevel2_NC, _1), _0024lw(PropertiesId.PropertiesId_MagicDefendAdditionalLevel3_NC, _1));
			break;
		case PropertiesId.PropertiesId_Attack_F:
			result = Formula._0024aF(_0024lw(PropertiesId.PropertiesId_AttackBase, _1), _0024lw(PropertiesId.PropertiesId_AttackGrowth, _1), _0024lw(PropertiesId.PropertiesId_Level, _1), _0024lw(PropertiesId.PropertiesId_AttackWeaponBase_S, _1), _0024lw(PropertiesId.PropertiesId_AttackWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_AddParamWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_AttackBaseMult_S, _1), _0024lw(PropertiesId.PropertiesId_AttackAdditional_S, _1), _0024lw(PropertiesId.PropertiesId_AttackAdditional_D, _1), _0024lw(PropertiesId.PropertiesId_AttackAdditional_NC, _1), _0024lw(PropertiesId.PropertiesId_AttackAura_NC, _1), _0024lw(PropertiesId.PropertiesId_AttackMult_S, _1), _0024lw(PropertiesId.PropertiesId_AttackMult_D, _1), _0024lw(PropertiesId.PropertiesId_AttackMult_NC, _1), _0024lw(PropertiesId.PropertiesId_AttackMultLevel2_NC, _1), _0024lw(PropertiesId.PropertiesId_AttackAdditionalLevel2_NC, _1), _0024lw(PropertiesId.PropertiesId_AttackAdditionalLevel3_NC, _1));
			break;
		case PropertiesId.PropertiesId_Spirit_F:
			result = Formula._0024bF(_0024lw(PropertiesId.PropertiesId_SpiritBase, _1), _0024lw(PropertiesId.PropertiesId_SpiritGrowth, _1), _0024lw(PropertiesId.PropertiesId_Level, _1), _0024lw(PropertiesId.PropertiesId_SpiritWeaponBase_S, _1), _0024lw(PropertiesId.PropertiesId_SpiritWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_AddParamWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_SpiritBaseMult_S, _1), _0024lw(PropertiesId.PropertiesId_SpiritAdditional_S, _1), _0024lw(PropertiesId.PropertiesId_SpiritAdditional_D, _1), _0024lw(PropertiesId.PropertiesId_SpiritAdditional_NC, _1), _0024lw(PropertiesId.PropertiesId_SpiritAura_NC, _1), _0024lw(PropertiesId.PropertiesId_SpiritMult_S, _1), _0024lw(PropertiesId.PropertiesId_SpiritMult_D, _1), _0024lw(PropertiesId.PropertiesId_SpiritMult_NC, _1), _0024lw(PropertiesId.PropertiesId_SpiritMultLevel2_NC, _1), _0024lw(PropertiesId.PropertiesId_SpiritAdditionalLevel2_NC, _1), _0024lw(PropertiesId.PropertiesId_SpiritAdditionalLevel3_NC, _1));
			break;
		case PropertiesId.PropertiesId_Speed_F:
			result = Formula._0024cF(_0024lw(PropertiesId.PropertiesId_SpeedBase, _1), _0024lw(PropertiesId.PropertiesId_SpeedAdditional_S, _1), _0024lw(PropertiesId.PropertiesId_SpeedAdditional_D, _1), _0024lw(PropertiesId.PropertiesId_SpeedAdditional_NC, _1), _0024lw(PropertiesId.PropertiesId_SpeedMult_S, _1), _0024lw(PropertiesId.PropertiesId_SpeedMult_D, _1), _0024lw(PropertiesId.PropertiesId_SpeedMult_NC, _1));
			break;
		case PropertiesId.PropertiesId_PhysicDamageAdd_F:
			result = Formula._0024CF(_0024lw(PropertiesId.PropertiesId_PhysicDamageAdditionalAddLevel2_NC, _1), _0024lw(PropertiesId.PropertiesId_TotalDamageAdd_D, _1), _0024lw(PropertiesId.PropertiesId_TotalDamageAdd_NC, _1), _0024lw(PropertiesId.PropertiesId_TotalDamageAddLevel2_NC, _1), _0024lw(PropertiesId.PropertiesId_PhysicDamageAdd_AdditionalLevel3_NC, _1));
			break;
		case PropertiesId.PropertiesId_MagicDamageAdd_F:
			result = Formula._0024dF(_0024lw(PropertiesId.PropertiesId_MagicDamageAdditionalAddLevel2_NC, _1), _0024lw(PropertiesId.PropertiesId_TotalDamageAdd_D, _1), _0024lw(PropertiesId.PropertiesId_TotalDamageAdd_NC, _1), _0024lw(PropertiesId.PropertiesId_TotalDamageAddLevel2_NC, _1), _0024lw(PropertiesId.PropertiesId_MagicDamageAdd_AdditionalLevel3_NC, _1));
			break;
		case PropertiesId.PropertiesId_HealAdd_F:
			result = Formula._0024eF(_0024lw(PropertiesId.PropertiesId_HealAdd_D, _1), _0024lw(PropertiesId.PropertiesId_HealAdd_NC, _1), _0024lw(PropertiesId.PropertiesId_HealAddLevel2_NC, _1));
			break;
		case PropertiesId.PropertiesId_ShieldHealAdd_F:
			result = Formula._0024EF(_0024lw(PropertiesId.PropertiesId_ShieldHealAdd_NC, _1));
			break;
		case PropertiesId.PropertiesId_PhysicDamageSub_F:
			result = Formula._0024fF(_0024lw(PropertiesId.PropertiesId_PhysicDamageAdditionalSub_D, _1), _0024lw(PropertiesId.PropertiesId_PhysicDamageAdditionalSub_NC, _1), _0024lw(PropertiesId.PropertiesId_PhysicDamageAdditionalSubLevel2_NC, _1), _0024lw(PropertiesId.PropertiesId_TotalDamageSub_D, _1), _0024lw(PropertiesId.PropertiesId_TotalDamageSub_NC, _1), _0024lw(PropertiesId.PropertiesId_TotalDamageSubLevel2_NC, _1));
			break;
		case PropertiesId.PropertiesId_MagicDamageSub_F:
			result = Formula._0024FF(_0024lw(PropertiesId.PropertiesId_MagicDamageAdditionalSub_D, _1), _0024lw(PropertiesId.PropertiesId_MagicDamageAdditionalSub_NC, _1), _0024lw(PropertiesId.PropertiesId_MagicDamageAdditionalSubLevel2_NC, _1), _0024lw(PropertiesId.PropertiesId_TotalDamageSub_D, _1), _0024lw(PropertiesId.PropertiesId_TotalDamageSub_NC, _1), _0024lw(PropertiesId.PropertiesId_TotalDamageSubLevel2_NC, _1));
			break;
		case PropertiesId.PropertiesId_BeHealSub_F:
			result = Formula._0024hF(_0024lw(PropertiesId.PropertiesId_BeHealSub_S, _1), _0024lw(PropertiesId.PropertiesId_BeHealSub_D, _1), _0024lw(PropertiesId.PropertiesId_BeHealSub_NC, _1), _0024lw(PropertiesId.PropertiesId_BeHealSubLevel2_NC, _1));
			break;
		case PropertiesId.PropertiesId_Vampire_F:
			result = Formula._0024HF(_0024lw(PropertiesId.PropertiesId_Vampire_S, _1), _0024lw(PropertiesId.PropertiesId_Vampire_D, _1), _0024lw(PropertiesId.PropertiesId_Vampire_NC, _1));
			break;
		case PropertiesId.PropertiesId_HealByVampire_F:
			result = Formula._0024iF(_0024lw(PropertiesId.PropertiesId_HealByVampireAdditional_D, _1), _0024lw(PropertiesId.PropertiesId_HealByVampireAdditional_NC, _1), _0024lw(PropertiesId.PropertiesId_SkillHealByVampire, _1));
			break;
		case PropertiesId.PropertiesId_FightbackAttackDamageMult_F:
			result = Formula._0024IF(_0024lw(PropertiesId.PropertiesId_FightbackAttackDamageMult_S, _1), _0024lw(PropertiesId.PropertiesId_FightbackAttackDamageMult_D, _1), _0024lw(PropertiesId.PropertiesId_FightbackAttackDamageMult_NC, _1), _0024lw(PropertiesId.PropertiesId_FightbackAttackDamageMultLevel2_NC, _1), _0024lw(PropertiesId.PropertiesId_FightbackAttackBaseDamageMult_S, _1), _0024lw(PropertiesId.PropertiesId_FightbackAttackBaseDamageMult_D, _1), _0024lw(PropertiesId.PropertiesId_FightbackAttackBaseDamageMult_NC, _1), _0024lw(PropertiesId.PropertiesId_FightbackAttackBaseDamageMultLevel2_NC, _1));
			break;
		case PropertiesId.PropertiesId_DoubleHitAttackDamageMult_F:
			result = Formula._0024jF(_0024lw(PropertiesId.PropertiesId_DoubleHitAttackDamageMult_S, _1), _0024lw(PropertiesId.PropertiesId_DoubleHitAttackDamageMult_D, _1), _0024lw(PropertiesId.PropertiesId_DoubleHitAttackDamageMult_NC, _1), _0024lw(PropertiesId.PropertiesId_DoubleHitAttackDamageMultLevel2_NC, _1), _0024lw(PropertiesId.PropertiesId_DoubleHitAttackBaseDamageMult_S, _1), _0024lw(PropertiesId.PropertiesId_DoubleHitAttackBaseDamageMult_D, _1), _0024lw(PropertiesId.PropertiesId_DoubleHitAttackBaseDamageMult_NC, _1), _0024lw(PropertiesId.PropertiesId_DoubleHitAttackBaseDamageMultLevel2_NC, _1));
			break;
		case PropertiesId.PropertiesId_ChaseHitAttackDamageMult_F:
			result = Formula._0024JF(_0024lw(PropertiesId.PropertiesId_ChaseHitAttackDamageMult_S, _1), _0024lw(PropertiesId.PropertiesId_ChaseHitAttackDamageMult_D, _1), _0024lw(PropertiesId.PropertiesId_ChaseHitAttackDamageMult_NC, _1), _0024lw(PropertiesId.PropertiesId_ChaseHitAttackDamageMultLevel2_NC, _1), _0024lw(PropertiesId.PropertiesId_ChaseHitAttackBaseDamageMult_S, _1), _0024lw(PropertiesId.PropertiesId_ChaseHitAttackBaseDamageMult_D, _1), _0024lw(PropertiesId.PropertiesId_ChaseHitAttackBaseDamageMult_NC, _1), _0024lw(PropertiesId.PropertiesId_ChaseHitAttackBaseDamageMultLevel2_NC, _1));
			break;
		case PropertiesId.PropertiesId_DamageFeedback_F:
			result = Formula._0024kF(_0024lw(PropertiesId.PropertiesId_DamageFeedback_S, _1), _0024lw(PropertiesId.PropertiesId_DamageFeedback_D, _1), _0024lw(PropertiesId.PropertiesId_DamageFeedback_NC, _1));
			break;
		case PropertiesId.PropertiesId_DodgeRate_F:
			result = Formula._0024KF(_0024lw(PropertiesId.PropertiesId_DodgeRateAdditional_S, _1), _0024lw(PropertiesId.PropertiesId_DodgeRateAdditional_D, _1), _0024lw(PropertiesId.PropertiesId_DodgeRateAdditional_NC, _1), _0024lw(PropertiesId.PropertiesId_DodgeRateAdditionalLevel2_NC, _1));
			break;
		case PropertiesId.PropertiesId_CriticalRate_F:
			result = Formula._0024lF(_0024lw(PropertiesId.PropertiesId_CriticalRateBase_S, _1), _0024lw(PropertiesId.PropertiesId_CriticalRateWeaponBase_S, _1), _0024lw(PropertiesId.PropertiesId_CriticalRateGrowth_S, _1), _0024lw(PropertiesId.PropertiesId_Level, _1), _0024lw(PropertiesId.PropertiesId_CriticalRateBaseMult_S, _1), _0024lw(PropertiesId.PropertiesId_CriticalRateAdditional_S, _1), _0024lw(PropertiesId.PropertiesId_CriticalRateAdditional_D, _1), _0024lw(PropertiesId.PropertiesId_CriticalRateMult_S, _1), _0024lw(PropertiesId.PropertiesId_CriticalRateMult_D, _1), _0024lw(PropertiesId.PropertiesId_CriticalRateMult_NC, _1), _0024lw(PropertiesId.PropertiesId_CriticalRateMult2_NC, _1));
			break;
		case PropertiesId.PropertiesId_RealCriticalRate_F:
			result = Formula._0024mF(_0024tpC(PropertiesId.PropertiesId_CriticalRate_F, _1), _0024lw(PropertiesId.PropertiesId_CriticalRateAdditional_NC, _1), _0024lw(PropertiesId.PropertiesId_CriticalRateAdditionalLevel2_NC, _1), _0024lw(PropertiesId.PropertiesId_RealCriticalRate_D, _1), _0024lw(PropertiesId.PropertiesId_SkillCriticalRate, _1));
			break;
		case PropertiesId.PropertiesId_CriticalRateSub_F:
			result = Formula._0024MF(_0024lw(PropertiesId.PropertiesId_CriticalRateSub_NC, _1), _0024lw(PropertiesId.PropertiesId_CriticalRateSub_S, _1), _0024lw(PropertiesId.PropertiesId_CriticalRateSub_D, _1));
			break;
		case PropertiesId.PropertiesId_CriticalAdd_F:
			result = Formula._0024nF(_0024lw(PropertiesId.PropertiesId_CriticalBaseAdd, _1), _0024lw(PropertiesId.PropertiesId_CriticalAddAdditional_S, _1), _0024lw(PropertiesId.PropertiesId_CriticalAddAdditional_D, _1), _0024lw(PropertiesId.PropertiesId_CriticalAddAdditional_NC, _1), _0024lw(PropertiesId.PropertiesId_SkillCriticalAdd, _1), _0024lw(PropertiesId.PropertiesId_CriticalAddAdditionalLevel2_NC, _1));
			break;
		case PropertiesId.PropertiesId_CriticalAddSub_F:
			result = Formula._0024NF(_0024lw(PropertiesId.PropertiesId_CriticalAddSub_NC, _1), _0024lw(PropertiesId.PropertiesId_CriticalAddSub_S, _1), _0024lw(PropertiesId.PropertiesId_CriticalAddSub_D, _1));
			break;
		case PropertiesId.PropertiesId_PhysicDefendBreakThrough_F:
			result = Formula._0024oF(_0024lw(PropertiesId.PropertiesId_PhysicDefendBreakThroughAdditional_S, _1), _0024lw(PropertiesId.PropertiesId_PhysicDefendBreakThroughAdditional_D, _1), _0024lw(PropertiesId.PropertiesId_PhysicDefendBreakThroughAdditional_NC, _1), _0024lw(PropertiesId.PropertiesId_PhysicDefendBreakThroughAdditionalLevel2_NC, _1), _0024lw(PropertiesId.PropertiesId_SkillPhysicDefendBreakThrough, _1), _0024lw(PropertiesId.PropertiesId_PhysicDefendBreakThrough_AdditionalLevel3_NC, _1));
			break;
		case PropertiesId.PropertiesId_MagicDefendBreakThrough_F:
			result = Formula._0024OF(_0024lw(PropertiesId.PropertiesId_MagicDefendBreakThroughAdditional_S, _1), _0024lw(PropertiesId.PropertiesId_MagicDefendBreakThroughAdditional_D, _1), _0024lw(PropertiesId.PropertiesId_MagicDefendBreakThroughAdditional_NC, _1), _0024lw(PropertiesId.PropertiesId_MagicDefendBreakThroughAdditionalLevel2_NC, _1), _0024lw(PropertiesId.PropertiesId_SkillMagicDefendBreakThrough, _1), _0024lw(PropertiesId.PropertiesId_MagicDefendBreakThrough_AdditionalLevel3_NC, _1));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Ice2Fire_F:
			result = Formula._0024PF(_0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Ice2Fire_S, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Ice2Fire_D, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Ice2Fire_NC, _1));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Electricity2Ice_F:
			result = Formula._0024PF(_0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Electricity2Ice_S, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Electricity2Ice_D, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Electricity2Ice_NC, _1));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Fire2Electricity_F:
			result = Formula._0024PF(_0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Fire2Electricity_S, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Fire2Electricity_D, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Fire2Electricity_NC, _1));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Light2Shadow_F:
			result = Formula._0024PF(_0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Light2Shadow_S, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Light2Shadow_D, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Light2Shadow_NC, _1));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Shadow2Light_F:
			result = Formula._0024PF(_0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Shadow2Light_S, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Shadow2Light_D, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Shadow2Light_NC, _1));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Dusk2Light_F:
			result = Formula._0024PF(_0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Dusk2Light_S, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Dusk2Light_D, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Dusk2Light_NC, _1));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Shadow2Dusk_F:
			result = Formula._0024PF(_0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Shadow2Dusk_S, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Shadow2Dusk_D, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Shadow2Dusk_NC, _1));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Fire2Demon_F:
			result = Formula._0024PF(_0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Fire2Demon_S, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Fire2Demon_D, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Fire2Demon_NC, _1));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Ice2Demon_F:
			result = Formula._0024PF(_0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Ice2Demon_S, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Ice2Demon_D, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Ice2Demon_NC, _1));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Electricity2Demon_F:
			result = Formula._0024PF(_0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Electricity2Demon_S, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Electricity2Demon_D, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Electricity2Demon_NC, _1));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Light2God_F:
			result = Formula._0024PF(_0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Light2God_S, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Light2God_D, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Light2God_NC, _1));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Shadow2God_F:
			result = Formula._0024PF(_0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Shadow2God_S, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Shadow2God_D, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Shadow2God_NC, _1));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Dusk2God_F:
			result = Formula._0024PF(_0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Dusk2God_S, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Dusk2God_D, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Dusk2God_NC, _1));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_God2Fire_F:
			result = Formula._0024PF(_0024lw(PropertiesId.PropertiesId_ActorSignEnhance_God2Fire_S, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_God2Fire_D, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_God2Fire_NC, _1));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_God2Ice_F:
			result = Formula._0024PF(_0024lw(PropertiesId.PropertiesId_ActorSignEnhance_God2Ice_S, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_God2Ice_D, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_God2Ice_NC, _1));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_God2Electricity_F:
			result = Formula._0024PF(_0024lw(PropertiesId.PropertiesId_ActorSignEnhance_God2Electricity_S, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_God2Electricity_D, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_God2Electricity_NC, _1));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Demon2Light_F:
			result = Formula._0024PF(_0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Demon2Light_S, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Demon2Light_D, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Demon2Light_NC, _1));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Demon2Shadow_F:
			result = Formula._0024PF(_0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Demon2Shadow_S, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Demon2Shadow_D, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Demon2Shadow_NC, _1));
			break;
		case PropertiesId.PropertiesId_ActorSignEnhance_Demon2Dusk_F:
			result = Formula._0024PF(_0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Demon2Dusk_S, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Demon2Dusk_D, _1), _0024lw(PropertiesId.PropertiesId_ActorSignEnhance_Demon2Dusk_NC, _1));
			break;
		case PropertiesId.PropertiesId_OugiPowerPointInit_F:
			result = Formula._0024xF(_0024lw(PropertiesId.PropertiesId_OugiPowerPointInitAdditional_S, _1));
			break;
		case PropertiesId.PropertiesId_OugiPowerPointMax_F:
			result = Formula._0024XF(_0024lw(PropertiesId.PropertiesId_OugiPowerPointMaxBase, _1), _0024lw(PropertiesId.PropertiesId_OugiPowerPointMaxAdditional_S, _1));
			break;
		case PropertiesId.PropertiesId_OugiPowerPointAddOnBattleTurnEnd_F:
			result = Formula._0024yF(_0024lw(PropertiesId.PropertiesId_OugiPowerPointAddOnBattleTurnEndBase, _1), _0024lw(PropertiesId.PropertiesId_OugiPowerPointAddOnBattleTurnEndAdditional_S, _1), _0024lw(PropertiesId.PropertiesId_OugiPowerPointAddOnBattleTurnEndAdditional_D, _1));
			break;
		case PropertiesId.PropertiesId_FireDamageAdditionalSub_F:
			result = Formula._0024gF(_0024lw(PropertiesId.PropertiesId_FireDamageAdditionalSub_S, _1), _0024lw(PropertiesId.PropertiesId_FireDamageAdditionalSub_D, _1), _0024lw(PropertiesId.PropertiesId_FireDamageAdditionalSub_NC, _1));
			break;
		case PropertiesId.PropertiesId_IceDamageAdditionalSub_F:
			result = Formula._0024gF(_0024lw(PropertiesId.PropertiesId_IceDamageAdditionalSub_S, _1), _0024lw(PropertiesId.PropertiesId_IceDamageAdditionalSub_D, _1), _0024lw(PropertiesId.PropertiesId_IceDamageAdditionalSub_NC, _1));
			break;
		case PropertiesId.PropertiesId_ElectricityDamageAdditionalSub_F:
			result = Formula._0024gF(_0024lw(PropertiesId.PropertiesId_ElectricityDamageAdditionalSub_S, _1), _0024lw(PropertiesId.PropertiesId_ElectricityDamageAdditionalSub_D, _1), _0024lw(PropertiesId.PropertiesId_ElectricityDamageAdditionalSub_NC, _1));
			break;
		case PropertiesId.PropertiesId_LightDamageAdditionalSub_F:
			result = Formula._0024gF(_0024lw(PropertiesId.PropertiesId_LightDamageAdditionalSub_S, _1), _0024lw(PropertiesId.PropertiesId_LightDamageAdditionalSub_D, _1), _0024lw(PropertiesId.PropertiesId_LightDamageAdditionalSub_NC, _1));
			break;
		case PropertiesId.PropertiesId_ShadowDamageAdditionalSub_F:
			result = Formula._0024gF(_0024lw(PropertiesId.PropertiesId_ShadowDamageAdditionalSub_S, _1), _0024lw(PropertiesId.PropertiesId_ShadowDamageAdditionalSub_D, _1), _0024lw(PropertiesId.PropertiesId_ShadowDamageAdditionalSub_NC, _1));
			break;
		case PropertiesId.PropertiesId_DuskDamageAdditionalSub_F:
			result = Formula._0024gF(_0024lw(PropertiesId.PropertiesId_DuskDamageAdditionalSub_S, _1), _0024lw(PropertiesId.PropertiesId_DuskDamageAdditionalSub_D, _1), _0024lw(PropertiesId.PropertiesId_DuskDamageAdditionalSub_NC, _1));
			break;
		case PropertiesId.PropertiesId_GodDamageAdditionalSub_F:
			result = Formula._0024gF(_0024lw(PropertiesId.PropertiesId_GodDamageAdditionalSub_S, _1), _0024lw(PropertiesId.PropertiesId_GodDamageAdditionalSub_D, _1), _0024lw(PropertiesId.PropertiesId_GodDamageAdditionalSub_NC, _1));
			break;
		case PropertiesId.PropertiesId_DemonDamageAdditionalSub_F:
			result = Formula._0024gF(_0024lw(PropertiesId.PropertiesId_DemonDamageAdditionalSub_S, _1), _0024lw(PropertiesId.PropertiesId_DemonDamageAdditionalSub_D, _1), _0024lw(PropertiesId.PropertiesId_DemonDamageAdditionalSub_NC, _1));
			break;
		case PropertiesId.PropertiesId_HpMaxWhite_F:
			result = Formula._0024zF(_0024lw(PropertiesId.PropertiesId_HpBaseMax, _1), _0024lw(PropertiesId.PropertiesId_HpMaxGrowth, _1), _0024lw(PropertiesId.PropertiesId_Level, _1), _0024lw(PropertiesId.PropertiesId_HpMaxWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_AddParamWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_HpBaseMaxMult_S, _1));
			break;
		case PropertiesId.PropertiesId_PhysicDefendWhite_F:
			result = Formula._0024ZF(_0024lw(PropertiesId.PropertiesId_PhysicDefendBase, _1), _0024lw(PropertiesId.PropertiesId_PhysicDefendGrowth, _1), _0024lw(PropertiesId.PropertiesId_Level, _1), _0024lw(PropertiesId.PropertiesId_PhysicDefendWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_AddParamWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_PhysicDefendBaseMult_S, _1));
			break;
		case PropertiesId.PropertiesId_MagicDefendWhite_F:
			result = Formula._0024ag(_0024lw(PropertiesId.PropertiesId_MagicDefendBase, _1), _0024lw(PropertiesId.PropertiesId_MagicDefendGrowth, _1), _0024lw(PropertiesId.PropertiesId_Level, _1), _0024lw(PropertiesId.PropertiesId_MagicDefendWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_AddParamWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_MagicDefendBaseMult_S, _1));
			break;
		case PropertiesId.PropertiesId_AttackWhite_F:
			result = Formula._0024Ag(_0024lw(PropertiesId.PropertiesId_AttackBase, _1), _0024lw(PropertiesId.PropertiesId_AttackGrowth, _1), _0024lw(PropertiesId.PropertiesId_Level, _1), _0024lw(PropertiesId.PropertiesId_AttackWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_AddParamWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_AttackBaseMult_S, _1));
			break;
		case PropertiesId.PropertiesId_SpiritWhite_F:
			result = Formula._0024bg(_0024lw(PropertiesId.PropertiesId_SpiritBase, _1), _0024lw(PropertiesId.PropertiesId_SpiritGrowth, _1), _0024lw(PropertiesId.PropertiesId_Level, _1), _0024lw(PropertiesId.PropertiesId_SpiritWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_AddParamWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_SpiritBaseMult_S, _1));
			break;
		case PropertiesId.PropertiesId_CriticalRateWhite_F:
			result = Formula._0024Bg(_0024lw(PropertiesId.PropertiesId_CriticalRateBase_S, _1), _0024lw(PropertiesId.PropertiesId_CriticalRateGrowth_S, _1), _0024lw(PropertiesId.PropertiesId_Level, _1), _0024lw(PropertiesId.PropertiesId_CriticalRateBaseMult_S, _1));
			break;
		case PropertiesId.PropertiesId_HpMaxWeapon_F:
			result = Formula._0024fg(_0024lw(PropertiesId.PropertiesId_HpMaxWeaponBase_S, _1), _0024lw(PropertiesId.PropertiesId_HpMaxWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_AddParamWeapon_S, _1));
			break;
		case PropertiesId.PropertiesId_PhysicDefendWeapon_F:
			result = Formula._0024Fg(_0024lw(PropertiesId.PropertiesId_PhysicDefendWeaponBase_S, _1), _0024lw(PropertiesId.PropertiesId_PhysicDefendWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_AddParamWeapon_S, _1));
			break;
		case PropertiesId.PropertiesId_MagicDefendWeapon_F:
			result = Formula._0024gg(_0024lw(PropertiesId.PropertiesId_MagicDefendWeaponBase_S, _1), _0024lw(PropertiesId.PropertiesId_PhysicDefendWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_AddParamWeapon_S, _1));
			break;
		case PropertiesId.PropertiesId_AttackWeapon_F:
			result = Formula._0024Gg(_0024lw(PropertiesId.PropertiesId_AttackWeaponBase_S, _1), _0024lw(PropertiesId.PropertiesId_AttackWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_AddParamWeapon_S, _1));
			break;
		case PropertiesId.PropertiesId_SpiritWeapon_F:
			result = Formula._0024hg(_0024lw(PropertiesId.PropertiesId_SpiritWeaponBase_S, _1), _0024lw(PropertiesId.PropertiesId_SpiritWeapon_S, _1), _0024lw(PropertiesId.PropertiesId_AddParamWeapon_S, _1));
			break;
		case PropertiesId.PropertiesId_CriticalRateWeapon_F:
			result = Formula._0024Hg(_0024lw(PropertiesId.PropertiesId_CriticalRateWeaponBase_S, _1));
			break;
		case PropertiesId.PropertiesId_ShieldHpMax_F:
			result = Formula._0024YF(_0024lw(PropertiesId.PropertiesId_ShieldHpBaseMax, _1), _0024lw(PropertiesId.PropertiesId_ShieldHpMaxGrowth, _1), _0024lw(PropertiesId.PropertiesId_Level, _1), _0024tpC(PropertiesId.PropertiesId_HpMax_F, _1), _0024lw(PropertiesId.PropertiesId_ShieldHpAddByHpMaxPercent, _1));
			break;
		case PropertiesId.PropertiesId_HpMultDamageSub_F:
			result = Formula._0024RF(_0024lw(PropertiesId.PropertiesId_HpMultDamageSub_S, _1), _0024lw(PropertiesId.PropertiesId_HpMultDamageSub_D, _1));
			break;
		case PropertiesId.PropertiesId_TearlessGateDamageCount_F:
			result = Formula._0024jg(_0024lw(PropertiesId.PropertiesId_TearlessGateDamageCount, _1), _0024lw(PropertiesId.PropertiesId_TearlessGateDamageCountAdd_NC, _1));
			break;
		case PropertiesId.PropertiesId_TearlessGateDamageCritical_F:
			result = Formula._0024Jg(_0024lw(PropertiesId.PropertiesId_TearlessGateDamageCritical, _1), _0024lw(PropertiesId.PropertiesId_TearlessGateDamageCriticalAdd_NC, _1));
			break;
		case PropertiesId.PropertiesId_TearlessGateCriticalDamageMultiplier_F:
			result = Formula._0024kg(_0024lw(PropertiesId.PropertiesId_TearlessGateCriticalDamageMultiplier, _1), _0024lw(PropertiesId.PropertiesId_TearlessGateCriticalDamageMultiplierAdd_NC, _1));
			break;
		case PropertiesId.PropertiesId_TearlessGateDamageProbability_F:
			result = Formula._0024Kg(_0024lw(PropertiesId.PropertiesId_TearlessGateDamageProbability, _1), _0024lw(PropertiesId.PropertiesId_TearlessGateDamageProbabilityAdd_NC, _1));
			break;
		case PropertiesId.PropertiesId_FaBaoEnergyInit_F:
			result = _0024lw(PropertiesId.PropertiesId_FaBaoEnergyInit_NC, _1);
			break;
		case PropertiesId.PropertiesId_FaBaoEnergyRestore_F:
			result = _0024lw(PropertiesId.PropertiesId_FaBaoEnergyRestore_NC, _1);
			break;
		}
		return result;
	}
}

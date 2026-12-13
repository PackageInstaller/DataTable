using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class PropertiesCalculaterNoCache : PropertiesCalculaterTiny
{
	private readonly HashSet<PropertiesId> _0024Bl = new HashSet<PropertiesId>(EqualityComparer.m_propertiesIdComparer);

	protected override void _0024QpC()
	{
	}

	public override Fix64 _0024qFC(PropertiesId _1, PropertieDependency _1 = null)
	{
		if (_0024Bl.Contains(_1))
		{
			DebugUtility._0024rdb($"CalcPropertiesById Property {_1} Has Loop Dependency");
			return Fix64.Zero;
		}
		_0024Bl.Add(_1);
		ConfigDataPropertiesInfo configDataPropertiesInfo = PropertiesHelper.Instance.PropertiesInfos[(int)_1];
		if (configDataPropertiesInfo == null)
		{
			_0024Bl.Remove(_1);
			return Fix64.Zero;
		}
		if (!configDataPropertiesInfo.PropertyActivate)
		{
			switch (configDataPropertiesInfo.Algorithm)
			{
			case PropertiesALG.PropertiesALG_Add:
			case PropertiesALG.PropertiesALG_Min:
			case PropertiesALG.PropertiesALG_Max:
				_0024Bl.Remove(_1);
				return Fix64.Zero;
			case PropertiesALG.PropertiesALG_OneAddMulti:
			case PropertiesALG.PropertiesALG_OneSubMulti:
				_0024Bl.Remove(_1);
				return Fix64.One;
			}
		}
		Fix64 result = Fix64.Zero;
		try
		{
			result = ((_1 != null && _1.TraceDetail) ? _0024Sw(configDataPropertiesInfo, _1) : _0024Sw(configDataPropertiesInfo, null));
		}
		catch (Exception)
		{
		}
		finally
		{
			_0024Bl.Remove(_1);
		}
		return result;
	}

	protected Fix64 _0024Sw(ConfigDataPropertiesInfo _1, PropertieDependency _1)
	{
		Fix64 result = Fix64.Zero;
		Fix64 _2 = Fix64.Zero;
		switch (_1.Algorithm)
		{
		case PropertiesALG.PropertiesALG_Add:
			foreach (IPropertiesProvider item in m_providerSet)
			{
				if (item._0024enC(_1.Group) && item._0024FnC(_1.PropertiesId, out _2))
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
				if (item2._0024enC(_1.Group) && item2._0024gnC(_1.PropertiesId, out _2))
				{
					result = Formula._0024QF(result, _2);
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
				if (item3._0024enC(_1.Group) && item3._0024GnC(_1.PropertiesId, out _2))
				{
					result = Formula._0024qF(result, _2);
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
				if (item4._0024enC(_1.Group) && item4._0024hnC(_1.PropertiesId, out _2))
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
				if (item5._0024enC(_1.Group) && item5._0024HnC(_1.PropertiesId, out _2))
				{
					result *= _2;
					flag = true;
				}
			}
			result = (flag ? result : (result = Fix64.One));
			break;
		}
		case PropertiesALG.PropertiesALG_Custom:
			result = _0024tpC(_1.PropertiesId, _1);
			break;
		}
		return result;
	}

	protected sealed override bool _0024RpC(int _1)
	{
		return true;
	}

	protected sealed override bool _0024spC()
	{
		return true;
	}
}

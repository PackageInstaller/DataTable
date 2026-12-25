using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class PropertiesCalculaterNoCache : PropertiesCalculaterTiny
{
	private readonly HashSet<PropertiesId> _0024cl = new HashSet<PropertiesId>(EqualityComparer.m_propertiesIdComparer);

	protected override void _0024pqC()
	{
	}

	public override Fix64 _0024LGC(PropertiesId p1, PropertieDependency p2 = null)
	{
		if (_0024cl.Contains(p1))
		{
			DebugUtility._0024WDb($"CalcPropertiesById Property {p1} Has Loop Dependency");
			return Fix64.Zero;
		}
		_0024cl.Add(p1);
		ConfigDataPropertiesInfo configDataPropertiesInfo = PropertiesHelper.Instance.PropertiesInfos[(int)p1];
		if (configDataPropertiesInfo == null)
		{
			_0024cl.Remove(p1);
			return Fix64.Zero;
		}
		if (!configDataPropertiesInfo.PropertyActivate)
		{
			switch (configDataPropertiesInfo.Algorithm)
			{
			case PropertiesALG.PropertiesALG_Add:
			case PropertiesALG.PropertiesALG_Min:
			case PropertiesALG.PropertiesALG_Max:
				_0024cl.Remove(p1);
				return Fix64.Zero;
			case PropertiesALG.PropertiesALG_OneAddMulti:
			case PropertiesALG.PropertiesALG_OneSubMulti:
				_0024cl.Remove(p1);
				return Fix64.One;
			}
		}
		Fix64 result = Fix64.Zero;
		try
		{
			result = ((p2 != null && p2.TraceDetail) ? _0024uw(configDataPropertiesInfo, p2) : _0024uw(configDataPropertiesInfo, null));
		}
		catch (Exception)
		{
		}
		finally
		{
			_0024cl.Remove(p1);
		}
		return result;
	}

	protected Fix64 _0024uw(ConfigDataPropertiesInfo p1, PropertieDependency p2)
	{
		Fix64 result = Fix64.Zero;
		Fix64 p3 = Fix64.Zero;
		switch (p1.Algorithm)
		{
		case PropertiesALG.PropertiesALG_Add:
			foreach (IPropertiesProvider item in m_providerSet)
			{
				if (item._0024CoC(p1.Group) && item._0024eoC(p1.PropertiesId, out p3))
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
				if (item2._0024CoC(p1.Group) && item2._0024EoC(p1.PropertiesId, out p3))
				{
					result = Formula._0024QF(result, p3);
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
				if (item3._0024CoC(p1.Group) && item3._0024foC(p1.PropertiesId, out p3))
				{
					result = Formula._0024qF(result, p3);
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
				if (item4._0024CoC(p1.Group) && item4._0024FoC(p1.PropertiesId, out p3))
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
				if (item5._0024CoC(p1.Group) && item5._0024goC(p1.PropertiesId, out p3))
				{
					result *= p3;
					flag = true;
				}
			}
			result = (flag ? result : (result = Fix64.One));
			break;
		}
		case PropertiesALG.PropertiesALG_Custom:
			result = _0024RqC(p1.PropertiesId, p2);
			break;
		}
		return result;
	}

	protected sealed override bool _0024qqC(int p1)
	{
		return true;
	}

	protected sealed override bool _0024QqC()
	{
		return true;
	}
}

using System;
using BlackJack.ConfigData;
using UnityEngine;

public class FestivalSubEntryParam : MonoBehaviour, IFestivalSubEntryParam, IEquatable<IFestivalSubEntryParam>
{
	[SerializeField]
	protected GameFunctionEnumClass GameFunc;

	[SerializeField]
	protected OperationalActivityTypeEnumClass Activity;

	[SerializeField]
	protected int m_version;

	public GameFunctionType FuncType => GameFunc.Value;

	public OperationalActivityType ActivityType => Activity.Value;

	public int Version => m_version;

	public bool Equals(IFestivalSubEntryParam p1)
	{
		if (GameFunc.Value == p1.FuncType && Activity.Value == p1.ActivityType)
		{
			return m_version == p1.Version;
		}
		return false;
	}
}

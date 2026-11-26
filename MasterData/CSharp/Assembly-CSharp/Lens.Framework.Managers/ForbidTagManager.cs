using System.Collections.Generic;
using Lens.Framework.Core;

namespace Lens.Framework.Managers;

public class ForbidTagManager : Singleton<ForbidTagManager>
{
	public interface IForbidTagUnit
	{
		EForbidType ForbidType { get; set; }

		bool CheckForbid(EForbidTagType tagType);

		void ForbidCall(EForbidTagType tagType);
	}

	public enum EForbidType
	{
		None,
		Test,
		AirShip
	}

	public enum EForbidTagType
	{
		None,
		Test1,
		KeyCodeQ,
		KeyCodeE,
		KeyCodeR
	}

	private readonly Dictionary<IForbidTagUnit, List<EForbidTagType>> m_forbidRegister = new Dictionary<IForbidTagUnit, List<EForbidTagType>>();

	public void RegisterForbidTag(IForbidTagUnit forbidden, EForbidTagType tagType)
	{
		if (m_forbidRegister.TryGetValue(forbidden, out var value))
		{
			if (!value.Contains(tagType))
			{
				value.Add(tagType);
			}
		}
		else
		{
			m_forbidRegister.Add(forbidden, new List<EForbidTagType> { tagType });
		}
	}

	public void UnRegisterForbidTag(IForbidTagUnit forbidden, EForbidTagType tagType = EForbidTagType.None)
	{
		if (m_forbidRegister.TryGetValue(forbidden, out var value))
		{
			if (tagType == EForbidTagType.None)
			{
				m_forbidRegister.Remove(forbidden);
			}
			else if (value.Contains(tagType))
			{
				value.Remove(tagType);
			}
		}
	}

	public bool CheckForbidden(EForbidType type, EForbidTagType tagType, bool triggerCall = true)
	{
		foreach (KeyValuePair<IForbidTagUnit, List<EForbidTagType>> item in m_forbidRegister)
		{
			if (item.Key.ForbidType == type)
			{
				bool flag = item.Key.CheckForbid(tagType);
				if (flag & triggerCall)
				{
					item.Key.ForbidCall(tagType);
				}
				return flag;
			}
		}
		return false;
	}

	public IForbidTagUnit GetForbidden(EForbidType type)
	{
		foreach (KeyValuePair<IForbidTagUnit, List<EForbidTagType>> item in m_forbidRegister)
		{
			if (item.Key.ForbidType == type)
			{
				return item.Key;
			}
		}
		return null;
	}

	public void TriggerForbidden(EForbidType type, EForbidTagType tagType)
	{
		foreach (KeyValuePair<IForbidTagUnit, List<EForbidTagType>> item in m_forbidRegister)
		{
			if (item.Key.ForbidType == type)
			{
				item.Key.ForbidCall(tagType);
			}
		}
	}
}

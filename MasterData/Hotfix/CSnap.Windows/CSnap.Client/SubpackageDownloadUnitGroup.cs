using System.Collections.Generic;
using Sirenix.Utilities;

namespace CSnap.Client;

public class SubpackageDownloadUnitGroup
{
	private string _unitName;

	private HashSet<string> _tags;

	private List<SubpackageDownloadUnit> _units;

	public string UnitName => _unitName;

	public SubpackageDownloadUnitGroup(string name, List<SubpackageDownloadUnit> units)
	{
		_unitName = name;
		_units = units;
	}

	public void Pause()
	{
		if (_units == null)
		{
			return;
		}
		foreach (SubpackageDownloadUnit unit in _units)
		{
			SubpackageDownloadUnitManager.Instance.Pause(unit.UnitName);
		}
	}

	public float GetDownloadedSize()
	{
		float num = 0f;
		if (_units != null)
		{
			foreach (SubpackageDownloadUnit unit in _units)
			{
				num += unit.GetDownloadedSize();
			}
		}
		return num;
	}

	public float GetTotalSize()
	{
		float num = 0f;
		if (_units != null)
		{
			foreach (SubpackageDownloadUnit unit in _units)
			{
				num += unit.GetTotalSize();
			}
		}
		return num;
	}

	public SubpackageDownloadUnitState GetSubpackageDownloadUnitState()
	{
		if (_units != null)
		{
			SubpackageDownloadUnitState subpackageDownloadUnitState = SubpackageDownloadUnitState.None;
			bool flag = true;
			bool flag2 = true;
			bool flag3 = false;
			foreach (SubpackageDownloadUnit unit in _units)
			{
				subpackageDownloadUnitState = SubpackageDownloadUnitManager.Instance.GetTempDownloadState(unit.UnitName);
				switch (subpackageDownloadUnitState)
				{
				case SubpackageDownloadUnitState.Start:
					return SubpackageDownloadUnitState.Start;
				default:
					flag = false;
					break;
				case SubpackageDownloadUnitState.Done:
					break;
				}
				if (subpackageDownloadUnitState != SubpackageDownloadUnitState.None)
				{
					flag2 = false;
				}
				if (subpackageDownloadUnitState == SubpackageDownloadUnitState.Pause)
				{
					flag3 = true;
				}
			}
			if (flag)
			{
				return SubpackageDownloadUnitState.Done;
			}
			if (flag2)
			{
				return SubpackageDownloadUnitState.None;
			}
			if (flag3)
			{
				return SubpackageDownloadUnitState.Pause;
			}
			return SubpackageDownloadUnitState.None;
		}
		return SubpackageDownloadUnitState.None;
	}

	public HashSet<string> GetTags()
	{
		if (_tags == null)
		{
			_tags = new HashSet<string>();
		}
		if (_units != null)
		{
			foreach (SubpackageDownloadUnit unit in _units)
			{
				_tags.AddRange(unit.GetTags());
			}
		}
		return _tags;
	}

	public List<SubpackageDownloadUnit> GetDownloadUnits()
	{
		return _units;
	}

	public bool IsInDownloadQueue()
	{
		foreach (SubpackageDownloadUnit unit in _units)
		{
			if (SubpackageDownloadUnitManager.Instance.IsInDownloadQueue(unit.UnitName))
			{
				return true;
			}
		}
		return false;
	}
}

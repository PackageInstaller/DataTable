using System.Collections.Generic;
using CSnap.Core;

namespace Model;

public class RedDotManager : MonoSingleton<RedDotManager>
{
	private struct MultiRedDotUnit(eRedDotUnit unit, int param)
	{
		public eRedDotUnit unit = unit;

		public int param = param;
	}

	private Dictionary<eRedDotUnit, int> _redDotUnitBindDic = new Dictionary<eRedDotUnit, int>();

	private HashSet<string> _dirtyRedDotNode = new HashSet<string>();

	private HashSet<eRedDotUnit> _dirtyRedDotUnits = new HashSet<eRedDotUnit>();

	private HashSet<MultiRedDotUnit> _dirtyMultiRedDotUnits = new HashSet<MultiRedDotUnit>();

	private ModelRedDot _modelRedDot;

	protected override void Init()
	{
		base.Init();
		_modelRedDot = ModelFacade4All.GetModel<ModelRedDot>();
	}

	protected override void Dispose()
	{
		_redDotUnitBindDic.Clear();
		_dirtyRedDotNode.Clear();
		_redDotUnitBindDic.Clear();
		_dirtyMultiRedDotUnits.Clear();
		_modelRedDot = null;
	}

	private void LateUpdate()
	{
		if (_modelRedDot == null || (_dirtyRedDotUnits.Count == 0 && _dirtyMultiRedDotUnits.Count == 0))
		{
			return;
		}
		foreach (string item in _dirtyRedDotNode)
		{
			_modelRedDot.CheckDirtyRedDotUnit(item);
		}
		foreach (eRedDotUnit dirtyRedDotUnit in _dirtyRedDotUnits)
		{
			_modelRedDot.CheckDirtyRedDotUnit(dirtyRedDotUnit, 0);
		}
		_dirtyRedDotUnits.Clear();
		foreach (MultiRedDotUnit dirtyMultiRedDotUnit in _dirtyMultiRedDotUnits)
		{
			_modelRedDot.CheckDirtyRedDotUnit(dirtyMultiRedDotUnit.unit, dirtyMultiRedDotUnit.param);
		}
		_dirtyMultiRedDotUnits.Clear();
	}

	public void MarkRedDotNodeDirty(string redDotName)
	{
	}

	public void MarkRedDotUnitDirty(eRedDotUnit redDotUnit, int param = 0)
	{
		if (param == 0)
		{
			_dirtyRedDotUnits.Add(redDotUnit);
		}
		else
		{
			_dirtyMultiRedDotUnits.Add(new MultiRedDotUnit(redDotUnit, param));
		}
	}
}

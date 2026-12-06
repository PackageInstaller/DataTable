using System.Collections.Generic;
using UnityEngine;

public class UnitAnchors
{
	private BaseUnitView _view;

	private Transform _spineTs;

	private Dictionary<string, Transform> _record;

	public UnitAnchors(BaseUnitView view, Transform spineTs)
	{
		_record = new Dictionary<string, Transform>();
		_view = view;
		_spineTs = spineTs;
	}

	public Transform GetAnchor(string anchorName)
	{
		if (_record.ContainsKey(anchorName))
		{
			return _record.get_Item(anchorName);
		}
		Transform anchorByName = EffectAnchorUtils.GetAnchorByName(anchorName, _spineTs, no2Null: true);
		_record.Add(anchorName, anchorByName);
		return anchorByName;
	}

	public Vector3 GetGridPos()
	{
		GridVector pos = _view.model.pos;
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(pos);
		if (byPos != null)
		{
			Vector3 position = byPos.gameObject.transform.position;
			return new Vector3(position.x, byPos.height, position.z);
		}
		return _view.transformPos;
	}

	public void Clear()
	{
		_record.Clear();
	}
}

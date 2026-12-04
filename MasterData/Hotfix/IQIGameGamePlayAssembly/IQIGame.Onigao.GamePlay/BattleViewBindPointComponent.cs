using System.Collections.Generic;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BattleViewBindPointComponent : BaseEntityBindPointComponent
{
	private readonly Dictionary<int, Transform> _bindPointDic = new Dictionary<int, Transform>();

	private string _curRoleAssetName;

	private Transform _modelRoot;

	private UnitView unit;

	private GameObject _modelRootPoint;

	private GameObject modelRootPoint
	{
		get
		{
			if (_modelRootPoint == null)
			{
				UnitViewComponent component = unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
				if (component != null && (bool)component.gameObject)
				{
					_modelRootPoint = component.gameObject;
					_modelRoot = _modelRootPoint.transform.Find("model/Root");
				}
				TotemViewComponent component2 = unit.GetComponent<TotemViewComponent>(ETComponentType.TotemViewComponent);
				if (component2 != null)
				{
					_modelRootPoint = component2.gameObject;
				}
			}
			return _modelRootPoint;
		}
	}

	public override void OnCreate(TEntity entity)
	{
		unit = entity as UnitView;
	}

	public override Transform GetBindPoint(int pointId)
	{
		switch (pointId)
		{
		case 0:
			if ((bool)modelRootPoint && !_modelRoot)
			{
				return modelRootPoint.transform;
			}
			return _modelRoot;
		case -1:
			return ManagerCenter.UI.MainCamera.transform;
		default:
		{
			if (_bindPointDic.TryGetValue(pointId, out var value))
			{
				return value;
			}
			if ((bool)modelRootPoint)
			{
				value = BindPointUtil.GetBindPoint(pointId, modelRootPoint.transform);
				_bindPointDic.set_Item(pointId, value);
			}
			return value;
		}
		}
	}

	public void Refresh()
	{
		UnitViewComponent component = unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		if (component != null)
		{
			string resPath = component.curRes.resPath;
			if (!string.IsNullOrEmpty(resPath) && _curRoleAssetName != resPath)
			{
				_curRoleAssetName = resPath;
				_bindPointDic.Clear();
			}
		}
		_modelRootPoint = null;
	}

	protected override void OnDispose()
	{
		_bindPointDic.Clear();
		_curRoleAssetName = string.Empty;
		_modelRoot = null;
	}

	public override void OnReset()
	{
		base.OnReset();
		_bindPointDic.Clear();
		_curRoleAssetName = null;
		_modelRoot = null;
		unit = null;
		_modelRootPoint = null;
	}
}

using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class EntityBindPointComponent : BaseEntityBindPointComponent
{
	private Dictionary<int, Transform> _bindPointDic;

	public Transform bindPointRoot { get; private set; }

	public override uint MaxStore => 100u;

	public override void OnCreate(TEntity entity)
	{
		base.OnCreate(entity);
		_bindPointDic = new Dictionary<int, Transform>();
	}

	private void SetBindRoot(Transform trans)
	{
		bindPointRoot = trans;
	}

	public override void OnComponentEvent<T>(TComponentEvent eventType, T arg)
	{
		switch (eventType)
		{
		case TComponentEvent.OnEntityObjectLoaded:
			if (_entity.transform != null && !_entity.transform.isValueNull)
			{
				SetBindRoot(_entity.transform);
			}
			break;
		case TComponentEvent.OnEntityObjectVisible:
			if (_entity.transform != null && !_entity.transform.isValueNull)
			{
				SetBindRoot(_entity.transform);
			}
			break;
		case TComponentEvent.OnEntityObjectHided:
			_bindPointDic.Clear();
			break;
		case TComponentEvent.OnEntityObjectInvisible:
			SetBindRoot(null);
			break;
		case TComponentEvent.OnEntityObjectStartHide:
			break;
		}
	}

	public override Transform GetBindPoint(int pointId)
	{
		if ((object)bindPointRoot == null)
		{
			LogGame.LogError($"bindPointRoot 未初始化，entity mcid：{_entity.mcid}");
			return null;
		}
		if (_bindPointDic.TryGetValue(pointId, out var value))
		{
			return value;
		}
		value = BindPointUtil.GetBindPoint(pointId, bindPointRoot);
		_bindPointDic.set_Item(pointId, value);
		return value;
	}

	public override void OnPoolReset()
	{
		_bindPointDic?.Clear();
		_bindPointDic = null;
		bindPointRoot = null;
	}
}

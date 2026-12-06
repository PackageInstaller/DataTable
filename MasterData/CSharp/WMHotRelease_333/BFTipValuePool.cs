using System.Collections.Generic;
using UnityEngine;

public class BFTipValuePool
{
	private Queue<DamageValueCtrl> _valueQueue = new Queue<DamageValueCtrl>();

	private Transform _parent;

	public static BFTipValuePool inst => BattleUI.inst.tipValuePool;

	public BFTipValuePool()
	{
		_parent = BattleUI.inst.mapUIAnchor_damageValue;
	}

	public void PreLoad(int count)
	{
		while (count > 0)
		{
			LoadValue();
			count--;
		}
	}

	private void LoadValue()
	{
		GameObject go = LogicUtils.AddGameObjectChild(_parent, "UIPrefabsInMap/InMap/DamageValue", -1, string.Empty);
		DamageValueCtrl hotComponent = go.GetHotComponent<DamageValueCtrl>();
		hotComponent.Init();
		hotComponent.transform.localPosition = Define.HIDE_POS;
		_valueQueue.Enqueue(hotComponent);
	}

	public DamageValueCtrl GetValueTip()
	{
		if (_valueQueue.Count == 0)
		{
			LoadValue();
		}
		return _valueQueue.Dequeue();
	}

	public static void RecycleValueTip(DamageValueCtrl value)
	{
		if (BattleUI.inst == null)
		{
			Object.Destroy(value.gameObject);
			return;
		}
		value.transform.localPosition = Define.HIDE_POS;
		inst._valueQueue.Enqueue(value);
	}

	public void Clear()
	{
		_valueQueue.Clear();
	}
}

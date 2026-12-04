using System.Collections.Generic;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BattleUnitEntityView : Entity
{
	private readonly List<Transform> _hideTrans = new List<Transform>();

	public override void OnPutBackToPool()
	{
		if (_hideTrans.Count > 0)
		{
			Show();
		}
		base.OnPutBackToPool();
	}

	public void Hide()
	{
		foreach (Transform item in base.transform)
		{
			if (item.gameObject.activeSelf && item.name != "DontHide")
			{
				_hideTrans.Add(item);
				item.gameObject.SetActive(value: false);
			}
		}
	}

	public void Show()
	{
		foreach (Transform hideTran in _hideTrans)
		{
			if ((bool)hideTran && hideTran.parent == transform)
			{
				hideTran.gameObject.SetActive(value: true);
			}
		}
		_hideTrans.Clear();
	}

	public void Put()
	{
		ManagerCenter.Entity.HideEntity(this);
	}

	public override void OnReset()
	{
		_hideTrans.Clear();
		base.OnReset();
	}
}

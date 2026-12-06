using System.Collections.Generic;
using UnityEngine;

public class BattleGridEffectPreviewCtrl : HotBehaviour
{
	public GameObject itemAnchor;

	private GridVector _lastPos = GridVector.INVALID;

	private Queue<BuffInfoItemCtrl> _itemPool = new Queue<BuffInfoItemCtrl>();

	private List<BuffInfoItemCtrl> _showItems = new List<BuffInfoItemCtrl>();

	private bool _isHide;

	public static BattleGridEffectPreviewCtrl Create(Transform parent)
	{
		BattleGridEffectPreviewCtrl battleGridEffectPreviewCtrl = LogicUtils.AddChild<BattleGridEffectPreviewCtrl>(parent, "ScenePrefabs/Battle/BattleUI/BattleGridEffectPreview", -1, string.Empty);
		(battleGridEffectPreviewCtrl.transform as RectTransform).anchoredPosition3D = new Vector3(-270f, -428f, 0f);
		battleGridEffectPreviewCtrl.Init();
		return battleGridEffectPreviewCtrl;
	}

	private void Init()
	{
		BattleEventSystem.Inst.AddEventListener(104, OnClickGrid, this);
		BattleEventSystem.Inst.AddEventListener(10, OnBattleTurnBegin, this);
		BattleEventSystem.Inst.AddEventListener(15, OnUnitActEnd, this);
		gameObject.SetActive(value: false);
	}

	private void OnDestroy()
	{
		if (BattleEventSystem.Inst != null)
		{
			BattleEventSystem.Inst.RemoveEventListener(104, OnClickGrid, this);
			BattleEventSystem.Inst.RemoveEventListener(10, OnBattleTurnBegin, this);
			BattleEventSystem.Inst.RemoveEventListener(15, OnUnitActEnd, this);
		}
	}

	private void OnClickGrid(int id, IParam param)
	{
		ClickGridParam clickGridParam = param as ClickGridParam;
		GridVector grid = clickGridParam.grid;
		if (_lastPos == grid)
		{
			return;
		}
		Hide();
		_lastPos = grid;
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(grid);
		if (byPos != null)
		{
			List<BaseSkillStatus> allStatus = byPos.BuffContainer.GetAllStatus();
			if (allStatus.Count != 0)
			{
				Show(allStatus);
			}
		}
	}

	private void Show(List<BaseSkillStatus> buffList)
	{
		_isHide = false;
		bool flag = false;
		for (int i = 0; i < buffList.Count; i++)
		{
			BaseSkillStatus baseSkillStatus = buffList.get_Item(i);
			if (baseSkillStatus.statusInfo != null && !string.IsNullOrEmpty(baseSkillStatus.statusInfo.Desc))
			{
				if (!flag)
				{
					flag = true;
					gameObject.SetActive(value: true);
				}
				BuffInfoItemCtrl oneItem = GetOneItem();
				oneItem.gameObject.SetActive(value: true);
				oneItem.Init(baseSkillStatus);
				_showItems.Add(oneItem);
			}
		}
	}

	private BuffInfoItemCtrl GetOneItem()
	{
		if (_itemPool.Count > 0)
		{
			return _itemPool.Dequeue();
		}
		return BuffInfoItemCtrl.Show(itemAnchor);
	}

	private void Hide()
	{
		if (!_isHide)
		{
			_isHide = true;
			gameObject.SetActive(value: false);
			while (_showItems.Count > 0)
			{
				BuffInfoItemCtrl buffInfoItemCtrl = _showItems.get_Item(0);
				buffInfoItemCtrl.gameObject.SetActive(value: false);
				_itemPool.Enqueue(buffInfoItemCtrl);
				_showItems.RemoveAt(0);
			}
		}
	}

	private void OnBattleTurnBegin(int id, IParam param)
	{
		Hide();
	}

	private void OnUnitActEnd(int id, IParam param)
	{
		Hide();
	}
}

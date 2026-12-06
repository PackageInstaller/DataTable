using System.Collections.Generic;
using UnityEngine;

public class BattleSummonBlockData : BattlePerformData
{
	private int _cardId;

	private GridVector _pos = GridVector.zero;

	private MapPointBlockData _blockData = new MapPointBlockData();

	private BlockUnitCtrl _tempUnit;

	private MapGridItemCtrl _gridItemCtrl;

	private Dictionary<string, string> _dxEffectParam;

	public void Init(int cardId, GridVector pos, Dictionary<string, string> dxEffectParam)
	{
		_pos.x = pos.x;
		_pos.y = pos.y;
		_cardId = cardId;
		_dxEffectParam = dxEffectParam;
		_gridItemCtrl = MapGridLayout.inst.GetByPos(pos);
	}

	public override void PreExcute()
	{
		base.PreExcute();
		BlockUnitStaticModel blockUnitStaticModel = new BlockUnitStaticModel(_cardId);
		int unitDynamicId = UnitManager.CreateNewDynamicId();
		UnitInfo info = UnitInfo.CreateFromBlockUnit(blockUnitStaticModel, _pos, unitDynamicId);
		BlockUnitModel blockUnitModel = new BlockUnitModel(_blockData, unitDynamicId, info);
		blockUnitModel.SetMarkId(_blockData.markId);
		UnitManager.Inst.AddUnitModel(blockUnitModel);
		string battleModel = blockUnitStaticModel.battleModel;
		GameObject gameObject;
		try
		{
			gameObject = Common.CreateObj<GameObject>(battleModel);
		}
		catch
		{
			gameObject = Common.CreateObj<GameObject>("Battle/Characters2D/MON0001.prefab");
		}
		if (blockUnitModel.isRotateByCamera)
		{
			GameObject gameObject2 = new GameObject("collider");
			gameObject2.transform.SetParent(gameObject.transform);
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.AddComponent<BoxCollider>();
		}
		else if (gameObject.GetComponent<BoxCollider>() == null)
		{
			BoxCollider componentInChildren = gameObject.GetComponentInChildren<BoxCollider>();
			BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
			if (componentInChildren != null)
			{
				boxCollider.size = componentInChildren.size;
				boxCollider.center = componentInChildren.center;
				Object.Destroy(componentInChildren);
			}
		}
		_tempUnit = gameObject.RequireHotComponent<BlockUnitCtrl>();
		_tempUnit.Init(MapCtrl.inst.DynamicObjsAnchor, blockUnitModel);
		UnitManager.Inst.AddUnitCtrl(_tempUnit);
		gameObject.SetActive(value: false);
		_gridItemCtrl.RegisterCannotDestroyBlock(_tempUnit);
		ElementsClickFeedBack.inst.AddBlock(_tempUnit);
	}

	public override void OnPerform()
	{
		_tempUnit.model.OnEnterBattle();
		_tempUnit.view.OnEnterBattle(() =>
		{
			_tempUnit.gameObject.SetActive(value: true);
		});
		if (_dxEffectParam == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> item in _dxEffectParam)
		{
			_gridItemCtrl.data.AddEffect(item.Key, item.Value);
		}
		_gridItemCtrl.GridSkillStart(new PerformData());
	}

	public override void Undo()
	{
		base.Undo();
		ElementsClickFeedBack.inst.RemvoeBlock(_tempUnit);
		_tempUnit.Remove(needDestroy: true);
		_gridItemCtrl.UnRegisterCannotDestroyBlock();
	}

	public override void Clear()
	{
		base.Clear();
		_pos.x = 0;
		_pos.y = 0;
		_cardId = -1;
		_tempUnit = null;
	}

	public BlockUnitCtrl GetSummonUnit()
	{
		return _tempUnit;
	}
}

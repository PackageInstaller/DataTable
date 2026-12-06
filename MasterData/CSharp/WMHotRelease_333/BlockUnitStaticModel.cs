using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BlockUnitStaticModel
{
	private string _battleModel;

	public WMInt CardId { get; protected set; }

	public string Name { get; protected set; }

	public WMInt Hp { get; protected set; }

	public ArmyType armyType { get; protected set; }

	public string headPath { get; protected set; }

	public string battleModel
	{
		[CompilerGenerated]
		get
		{
			return _battleModel;
		}
	}

	public string finalPath { get; protected set; }

	public bool canClick { get; protected set; }

	public bool needHideWhenStart { get; protected set; }

	public bool isVisibleInFOW { get; protected set; }

	public bool needCameraFocusWhenTrigger { get; protected set; }

	public bool needFocusEffectRotate { get; protected set; }

	public bool isRotateByCamera { get; protected set; }

	public bool showInBattle { get; protected set; }

	public List<ElementBrokenData> brokenDatas { get; protected set; }

	public GridMobilityCostData gridMobilityCostData { get; protected set; }

	public BattleEdit_ElementData elementData { get; protected set; }

	public string extraEffectPath { get; protected set; }

	public List<string> dxEffectAfterBroken { get; protected set; }

	public BlockUnitStaticModel(int cardId)
	{
		if (!MapGridElementsData.inst.IsEnable(cardId.ToString()))
		{
			Debug.LogError("没有此障碍物ID：" + cardId + "  障碍物id应该大于" + 100000);
			return;
		}
		elementData = MapGridElementsData.inst.GetById(cardId.ToString());
		CardId = cardId;
		Name = elementData.GetName();
		Hp = elementData.hp;
		armyType = elementData.armyType;
		canClick = elementData.canClick;
		needHideWhenStart = elementData.needHideWhenStart;
		isVisibleInFOW = elementData.isVisibleInFOW;
		showInBattle = elementData.showInBattle;
		_battleModel = elementData.originModel;
		needCameraFocusWhenTrigger = elementData.needCameraFocusWhenTrigger;
		needFocusEffectRotate = elementData.needFocusEffectRotate;
		isRotateByCamera = elementData.isRotateByCamera;
		headPath = elementData.headPath;
		finalPath = elementData.finalBrokenModel;
		brokenDatas = elementData.brokenDatas;
		gridMobilityCostData = elementData.gridMobilityCostData;
		extraEffectPath = elementData.extraEffect;
		dxEffectAfterBroken = elementData.dxAfterBroken;
	}
}

using System;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class AttributeComponent : TComponent
{
	public AttributeProperty attr;

	public Unit unit { get; private set; }

	protected override void OnDispose()
	{
	}

	public override void OnCreate(TEntity entity)
	{
		unit = entity as Unit;
		attr = new AttributeProperty();
	}

	public void Initialize(int[] attrValue)
	{
		attr.Initialize(attrValue, unit.lv, unit.guid);
		if (unit.battle.enterPOD.initAttrbute)
		{
			Set(EAttributeType.Hp, attr.Get(EAttributeType.MaxHp).ToInt(), EAttributeAddType.Add);
			Set(EAttributeType.SP, attr.Get(EAttributeType.InitSP).ToInt(), EAttributeAddType.Add);
		}
	}

	public LFloat Get(EAttributeType rType)
	{
		return attr.Get(rType);
	}

	public void Set(EAttributeType rType, int nValue, EAttributeAddType rAddType = EAttributeAddType.Base)
	{
		if (unit.battle != null)
		{
			BattleUpdateResultContrller resultCtrl = unit.battle.playCtrl.resultCtrl;
			BattleUpdatePOD rPOD = BattleUpdateFactory.CreateAttrChange(rType, rAddType, nValue, bAdd: false, unit.guid);
			resultCtrl.Add(rPOD);
		}
		attr.Set(rType, nValue, rAddType);
	}

	public void Add(EAttributeType rType, int nValue, EAttributeAddType rAddType = EAttributeAddType.Add)
	{
		if (unit.battle != null)
		{
			BattleUpdateResultContrller resultCtrl = unit.battle.playCtrl.resultCtrl;
			BattleUpdatePOD rPOD = BattleUpdateFactory.CreateAttrChange(rType, rAddType, nValue, bAdd: true, unit.guid);
			resultCtrl.Add(rPOD);
		}
		switch (rAddType)
		{
		case EAttributeAddType.Add:
			attr.Add(rType, nValue);
			break;
		case EAttributeAddType.Percent:
			attr.AddPercent(rType, nValue);
			break;
		}
	}

	public int GetPanel(EAttributeType rType)
	{
		return attr.GetAttributeDetail(rType).Item1;
	}

	public void RecoverSP(int nValue)
	{
		int num = Get(EAttributeType.SP).ToInt();
		int max = Get(EAttributeType.MaxSP).ToInt();
		int nValue2 = Math.Clamp(num + nValue, 0, max) - num;
		Add(EAttributeType.SP, nValue2);
	}
}

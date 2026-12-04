using System.Collections.Generic;
using LFloatMath.Math;

namespace IQIGame.Onigao.GamePlay;

public class AttributeViewComponent : TComponent
{
	public AttributeProperty attr;

	public UnitView unit { get; private set; }

	protected override void OnDispose()
	{
	}

	public void Initialize(List<int> rAttr)
	{
		attr.Initialize(rAttr, unit.lv, unit.guid);
	}

	public override void OnCreate(TEntity entity)
	{
		unit = entity as UnitView;
		attr = new AttributeProperty();
	}

	public LFloat Get(EAttributeType rType)
	{
		return attr.Get(rType);
	}

	public void Set(EAttributeType rType, int nValue, EAttributeAddType rAddType = EAttributeAddType.Base)
	{
		attr.Set(rType, nValue, rAddType);
	}

	public void Add(EAttributeType rType, int nValue, EAttributeAddType rAddType = EAttributeAddType.Add)
	{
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
}

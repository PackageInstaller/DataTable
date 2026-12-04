using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_Cub : TargetSelect
{
	private LFloat _width;

	private LFloat _length;

	private bool _back;

	public override ETargetSelectType selectType => ETargetSelectType.Cub;

	public override bool selectByUnit => false;

	protected override void OnInitialize(SkillCustomConfig customConfig)
	{
		base.OnInitialize(customConfig);
		if (customConfig is TargetSelect_Cub_ConfigData targetSelect_Cub_ConfigData)
		{
			_width = new LFloat(isUseRawVal: true, targetSelect_Cub_ConfigData.width);
			_length = new LFloat(isUseRawVal: true, targetSelect_Cub_ConfigData.length);
			_back = targetSelect_Cub_ConfigData.back;
			centerRange = LFloat.zero;
			selectRange = _length;
		}
	}

	protected override void OnInitialize(IReadOnlyList<int> rTabConfig)
	{
		base.OnInitialize(rTabConfig);
		if (rTabConfig.Count > 1)
		{
			_width = new LFloat(isUseRawVal: true, rTabConfig.get_Item(0));
			_length = new LFloat(isUseRawVal: true, rTabConfig.get_Item(1));
			_back = rTabConfig.Count > 2 && rTabConfig.get_Item(2) == 1;
			centerRange = LFloat.zero;
			selectRange = _length;
		}
	}

	public override void OnFilter(SelectParam input, LVector2 selfPos, List<IUnit> targets, CollisionQuery collision = null)
	{
		LVector2 position = selfPos;
		LVector2 lVector = input.aspect.normalized * ((!_back) ? 1 : (-1));
		position += _length / 2 * lVector;
		LFloat deg = LMath.AngleIntUp(lVector);
		CollisionCheck(CollisionUtil.GetCubePrefab(_width / 2, _length / 2, LVector2.up), position, deg, targets, collision);
	}

	public override void OnReset()
	{
		base.OnReset();
		_width = LFloat.zero;
		_length = LFloat.zero;
		_back = false;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}

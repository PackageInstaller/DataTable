using IQIGame.Onigao.Logic;
using LFloatMath.Math;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class TargetSelectIndicatorUtility
{
	public static bool SupportsPreview(TargetSelectConfig config)
	{
		if (config == null)
		{
			return false;
		}
		switch ((ETargetSelectType)config.type)
		{
		case ETargetSelectType.Self:
			return true;
		case ETargetSelectType.InputUnit:
			return config.customConfig is TargetSelect_InputUnit_ConfigData;
		case ETargetSelectType.Circle:
			return config.customConfig is TargetSelect_Circle_ConfigData;
		case ETargetSelectType.SelfCircle:
			return config.customConfig is TargetSelect_SelfCircle_ConfigData;
		case ETargetSelectType.Fan:
			return config.customConfig is TargetSelect_Fan_ConfigData;
		case ETargetSelectType.FanRing:
			return config.customConfig is TargetSelect_FanRing_ConfigData;
		case ETargetSelectType.Cub:
			return config.customConfig is TargetSelect_Cub_ConfigData;
		case ETargetSelectType.Or:
			if (!(config.customConfig is TargetSelect_Or_ConfigData targetSelect_Or_ConfigData) || targetSelect_Or_ConfigData.children.Count == 0)
			{
				return false;
			}
			foreach (TargetSelectConfig child in targetSelect_Or_ConfigData.children)
			{
				if (!SupportsPreview(child))
				{
					return false;
				}
			}
			return true;
		default:
			return false;
		}
	}

	public static void GetPreviewPose(TargetSelectConfig select, Vector3 source, Vector3 input, Vector3 direction, out Vector3 position, out Vector3 forward)
	{
		direction.y = 0f;
		forward = ((direction.sqrMagnitude > 1E-06f) ? direction.normalized : Vector3.forward);
		Vector3 vector = input - source;
		vector.y = 0f;
		position = source + Vector3.ClampMagnitude(vector, GetCenterRange(select));
		if (select.customConfig is TargetSelect_Cub_ConfigData { back: not false })
		{
			forward = -forward;
		}
	}

	public static float GetCenterRange(TargetSelectConfig select)
	{
		SkillCustomConfig skillCustomConfig = select?.customConfig;
		if (!(skillCustomConfig is TargetSelect_Circle_ConfigData targetSelect_Circle_ConfigData))
		{
			if (!(skillCustomConfig is TargetSelect_Fan_ConfigData targetSelect_Fan_ConfigData))
			{
				if (skillCustomConfig is TargetSelect_FanRing_ConfigData targetSelect_FanRing_ConfigData)
				{
					return new LFloat(isUseRawVal: true, targetSelect_FanRing_ConfigData.centerRange).ToFloat();
				}
				return 0f;
			}
			return new LFloat(isUseRawVal: true, targetSelect_Fan_ConfigData.centerRange).ToFloat();
		}
		return new LFloat(isUseRawVal: true, targetSelect_Circle_ConfigData.centerRange).ToFloat();
	}

	public static bool Configure(BattleSceneEntityView indicatorEntity, TargetSelectConfig select, UnitView sourceUnit)
	{
		if (indicatorEntity?.gameObject == null || select == null)
		{
			return false;
		}
		switch ((ETargetSelectType)select.type)
		{
		case ETargetSelectType.Circle:
		{
			ExCircleRegion component6 = indicatorEntity.gameObject.GetComponent<ExCircleRegion>();
			if (component6 == null || !(select.customConfig is TargetSelect_Circle_ConfigData targetSelect_Circle_ConfigData))
			{
				return false;
			}
			indicatorEntity.comp = component6;
			component6.Radius = new LFloat(isUseRawVal: true, targetSelect_Circle_ConfigData.radius).ToFloat();
			return true;
		}
		case ETargetSelectType.SelfCircle:
		{
			ExCircleRegion component4 = indicatorEntity.gameObject.GetComponent<ExCircleRegion>();
			if (component4 == null || !(select.customConfig is TargetSelect_SelfCircle_ConfigData targetSelect_SelfCircle_ConfigData))
			{
				return false;
			}
			indicatorEntity.comp = component4;
			component4.Radius = new LFloat(isUseRawVal: true, targetSelect_SelfCircle_ConfigData.radius).ToFloat();
			return true;
		}
		case ETargetSelectType.Fan:
		{
			ExArcRegion component3 = indicatorEntity.gameObject.GetComponent<ExArcRegion>();
			if (component3 == null || !(select.customConfig is TargetSelect_Fan_ConfigData targetSelect_Fan_ConfigData))
			{
				return false;
			}
			indicatorEntity.comp = component3;
			component3.InnerRadius = 0f;
			component3.Radius = new LFloat(isUseRawVal: true, targetSelect_Fan_ConfigData.radius).ToFloat();
			component3.Arc = new LFloat(isUseRawVal: true, targetSelect_Fan_ConfigData.angle).ToFloat();
			return true;
		}
		case ETargetSelectType.FanRing:
		{
			ExArcRegion component5 = indicatorEntity.gameObject.GetComponent<ExArcRegion>();
			if (component5 == null || !(select.customConfig is TargetSelect_FanRing_ConfigData targetSelect_FanRing_ConfigData))
			{
				return false;
			}
			indicatorEntity.comp = component5;
			component5.InnerRadius = new LFloat(isUseRawVal: true, targetSelect_FanRing_ConfigData.innerRadius).ToFloat();
			component5.Radius = new LFloat(isUseRawVal: true, targetSelect_FanRing_ConfigData.outerRadius).ToFloat();
			component5.Arc = new LFloat(isUseRawVal: true, targetSelect_FanRing_ConfigData.angle).ToFloat();
			return true;
		}
		case ETargetSelectType.Cub:
		{
			ExLineRegion component7 = indicatorEntity.gameObject.GetComponent<ExLineRegion>();
			if (component7 == null || !(select.customConfig is TargetSelect_Cub_ConfigData targetSelect_Cub_ConfigData))
			{
				return false;
			}
			indicatorEntity.comp = component7;
			component7.Width = new LFloat(isUseRawVal: true, targetSelect_Cub_ConfigData.width).ToFloat();
			component7.Length = new LFloat(isUseRawVal: true, targetSelect_Cub_ConfigData.length).ToFloat();
			return true;
		}
		case ETargetSelectType.InputUnit:
		{
			ExLineToUnitRegion component = indicatorEntity.gameObject.GetComponent<ExLineToUnitRegion>();
			if (component == null || !(select.customConfig is TargetSelect_InputUnit_ConfigData config) || sourceUnit == null)
			{
				return false;
			}
			indicatorEntity.comp = component;
			BattleViewBindPointComponent component2 = sourceUnit.GetComponent<BattleViewBindPointComponent>(ETComponentType.BattleViewBindPointComponent);
			component.Initialize(component2.GetBindPoint(1), config);
			return true;
		}
		default:
			return false;
		}
	}
}

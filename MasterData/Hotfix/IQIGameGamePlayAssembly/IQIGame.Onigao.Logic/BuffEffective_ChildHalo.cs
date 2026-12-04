using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class BuffEffective_ChildHalo : BuffEffective
{
	private class ConfigData : BuffEffectiveConfig
	{
		public bool valid;

		public ETargetRelation targetRelation;

		public int buffId;

		public ECollisionType shapeType;

		public LFloat param1;

		public LFloat param2;

		public LFloat param3;

		public LFloat param4;

		public override void OnReset()
		{
			base.OnReset();
			valid = false;
			targetRelation = ETargetRelation.None;
			buffId = 0;
			shapeType = ECollisionType.None;
			param1 = LFloat.zero;
			param2 = LFloat.zero;
			param3 = LFloat.zero;
			param4 = LFloat.zero;
		}
	}

	protected override void OnInitProperty(BuffEffectData data, BuffComponent target)
	{
		base.OnInitProperty(data, target);
		ConfigData configData = ClassPool.Get<ConfigData>();
		if (data.param.Count < 4)
		{
			LogGame.LogError($"子光环buff[{data.id}]参数错误，至少需要目标关系、光环buffID、形状类型和形状参数");
			data.userData = configData;
			return;
		}
		configData.targetRelation = ((data.param.get_Item(0) == 1) ? ETargetRelation.OurSide : ETargetRelation.Enemy);
		configData.buffId = data.param.get_Item(1);
		configData.shapeType = (ECollisionType)data.param.get_Item(2);
		switch (configData.shapeType)
		{
		case ECollisionType.Circle:
			configData.valid = TryParseCircle(data, configData);
			break;
		case ECollisionType.Cube:
			configData.valid = TryParseCube(data, configData);
			break;
		case ECollisionType.Fan:
			configData.valid = TryParseFan(data, configData);
			break;
		case ECollisionType.FanRing:
			configData.valid = TryParseFanRing(data, configData);
			break;
		default:
			LogGame.LogError($"子光环buff[{data.id}]形状类型[{configData.shapeType}]不支持");
			break;
		}
		data.userData = configData;
	}

	protected override void OnActive(BuffEffectContext context, BuffEffectData configData, int runtimeParam)
	{
		base.OnActive(context, configData, runtimeParam);
		if (!(configData.userData is ConfigData { valid: not false } configData2))
		{
			return;
		}
		BuffComponent target = context.buff.target;
		if (target != null)
		{
			HaloComponent component = target.unit.GetComponent<HaloComponent>(ETComponentType.HaloComponent);
			int mainHaloId;
			int childHaloId;
			if (component == null)
			{
				LogGame.LogError($"子光环buff[{configData.id}]添加失败，Buff[{context.buff.buffID}]中不存在主光环");
			}
			else if (component.TryAddChildHalo(context.buff.guid, configData2.targetRelation, configData2.buffId, configData2.shapeType, configData2.param1, configData2.param2, configData2.param3, configData2.param4, out mainHaloId, out childHaloId))
			{
				context.result = (mainHaloId, childHaloId);
			}
			else
			{
				LogGame.LogError($"子光环buff[{configData.id}]添加失败，Buff[{context.buff.buffID}]中不存在位于其之前的主光环");
			}
		}
	}

	protected override void OnDeActive(BuffEffectContext context, BuffEffectData configData)
	{
		base.OnDeActive(context, configData);
		if (context.result is (int, int) tuple)
		{
			context.result = null;
			(context.buff.target?.unit.GetComponent<HaloComponent>(ETComponentType.HaloComponent))?.RemoveChildHalo(tuple.Item1, tuple.Item2);
		}
	}

	private bool TryParseCircle(BuffEffectData data, ConfigData config)
	{
		if (data.param.Count != 4)
		{
			LogGame.LogError($"圆形子光环buff[{data.id}]参数错误，需要4个参数：目标关系、光环buffID、形状类型、半径");
			return false;
		}
		if (data.param.get_Item(3) < 0)
		{
			LogGame.LogError($"圆形子光环buff[{data.id}]半径不能小于0");
			return false;
		}
		config.param1 = new LFloat(isUseRawVal: true, data.param.get_Item(3));
		return true;
	}

	private bool TryParseCube(BuffEffectData data, ConfigData config)
	{
		if (data.param.Count != 6)
		{
			LogGame.LogError($"矩形子光环buff[{data.id}]参数错误，需要6个参数：目标关系、光环buffID、形状类型、半宽、半高、局部角度");
			return false;
		}
		if (data.param.get_Item(3) < 0 || data.param.get_Item(4) < 0)
		{
			LogGame.LogError($"矩形子光环buff[{data.id}]半宽和半高不能小于0");
			return false;
		}
		config.param1 = new LFloat(isUseRawVal: true, data.param.get_Item(3));
		config.param2 = new LFloat(isUseRawVal: true, data.param.get_Item(4));
		config.param3 = new LFloat(isUseRawVal: true, data.param.get_Item(5));
		return true;
	}

	private bool TryParseFan(BuffEffectData data, ConfigData config)
	{
		if (data.param.Count != 6)
		{
			LogGame.LogError($"扇形子光环buff[{data.id}]参数错误，需要6个参数：目标关系、光环buffID、形状类型、半径、中心角度、展开角度");
			return false;
		}
		int num = data.param.get_Item(3);
		int num2 = data.param.get_Item(4);
		int num3 = data.param.get_Item(5);
		if (num < 0 || num3 <= 0 || num3 > 360)
		{
			LogGame.LogError($"扇形子光环buff[{data.id}]半径或展开角度配置错误");
			return false;
		}
		config.param1 = new LFloat(isUseRawVal: true, num);
		config.param2 = new LFloat(isUseRawVal: true, (long)num2 * 10000L);
		config.param3 = new LFloat(isUseRawVal: true, (long)num3 * 10000L);
		return true;
	}

	private bool TryParseFanRing(BuffEffectData data, ConfigData config)
	{
		if (data.param.Count != 7)
		{
			LogGame.LogError($"环形扇区子光环buff[{data.id}]参数错误，需要7个参数：目标关系、光环buffID、形状类型、内半径、外半径、中心角度、展开角度");
			return false;
		}
		int num = data.param.get_Item(3);
		int num2 = data.param.get_Item(4);
		int num3 = data.param.get_Item(5);
		int num4 = data.param.get_Item(6);
		if (num < 0 || num2 < num || num4 <= 0 || num4 > 360)
		{
			LogGame.LogError($"环形扇区子光环buff[{data.id}]半径或展开角度配置错误");
			return false;
		}
		config.param1 = new LFloat(isUseRawVal: true, num);
		config.param2 = new LFloat(isUseRawVal: true, num2);
		config.param3 = new LFloat(isUseRawVal: true, (long)num3 * 10000L);
		config.param4 = new LFloat(isUseRawVal: true, (long)num4 * 10000L);
		return true;
	}
}

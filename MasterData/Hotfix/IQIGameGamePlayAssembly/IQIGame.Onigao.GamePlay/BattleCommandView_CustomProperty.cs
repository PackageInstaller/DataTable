using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_CustomProperty : BaseBattleCommandView<BattleCommand_CustomProperty>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.CustomProperty;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		if (unit == null)
		{
			return;
		}
		await base.OnPlayUpdate(unit);
		CustomPropertyViewComponent component = unit.GetComponent<CustomPropertyViewComponent>(ETComponentType.CustomPropertyViewComponent);
		if (component != null && command.key > 0)
		{
			ETAnyType valueType = (ETAnyType)command.valueType;
			ECustomProperty key = (ECustomProperty)command.key;
			switch (valueType)
			{
			case ETAnyType.Bool:
				component.SetProperty(key, TAnyHelper.GetAny(command.value, defaultValue: false), valueType);
				break;
			case ETAnyType.LFloat:
				component.SetProperty(key, TAnyHelper.GetAny(command.value, 0f), valueType);
				break;
			case ETAnyType.Int32:
				component.SetProperty(key, TAnyHelper.GetAny(command.value, 0), valueType);
				break;
			case ETAnyType.Int64:
				component.SetProperty(key, TAnyHelper.GetAny(command.value, 0L), valueType);
				break;
			case ETAnyType.String:
				component.SetProperty(key, TAnyHelper.GetAny<string>(command.value), valueType);
				break;
			case ETAnyType.Vector2:
				component.SetProperty(key, TAnyHelper.GetAny<LVector2>(command.value), valueType);
				break;
			case ETAnyType.Vector3:
				component.SetProperty(key, TAnyHelper.GetAny<LVector3>(command.value), valueType);
				break;
			}
		}
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}

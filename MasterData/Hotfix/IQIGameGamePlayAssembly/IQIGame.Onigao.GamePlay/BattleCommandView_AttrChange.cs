using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_AttrChange : BaseBattleCommandView<BattleCommand_AttrChange>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.AttrChange;

	public override uint MaxStore => 30u;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		if (unit != null)
		{
			await base.OnPlayUpdate(unit);
			AttributeViewComponent component = unit.GetComponent<AttributeViewComponent>(ETComponentType.AttributeViewComponent);
			EAttributeType attrType = (EAttributeType)command.attrType;
			EAttributeAddType addType = (EAttributeAddType)command.addType;
			if (command.add)
			{
				component.Add(attrType, command.value, addType);
			}
			else
			{
				component.Set(attrType, command.value, addType);
			}
			MsgDispatcher.Broadcast(MsgEventType.BattleView_AttrChnage, unit, attrType);
		}
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}

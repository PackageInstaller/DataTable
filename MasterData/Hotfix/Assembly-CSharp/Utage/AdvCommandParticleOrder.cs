using LogEngine;

namespace Utage;

internal class AdvCommandParticleOrder : AdvCommandWithDelayBase
{
	protected string _label;

	protected int _sortingOrder;

	public AdvCommandParticleOrder(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row)
	{
		_label = ParseCell<string>(AdvColumnName.Arg1);
		_sortingOrder = ParseCell<int>(AdvColumnName.Arg2);
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		AdvGraphicObject advGraphicObject = engine.GraphicManager.FindObject(_label);
		if (advGraphicObject != null)
		{
			AdvGraphicObjectParticle advGraphicObjectParticle = advGraphicObject.TargetObject as AdvGraphicObjectParticle;
			if (advGraphicObjectParticle != null)
			{
				advGraphicObjectParticle.SetForceSortingOrder(_sortingOrder);
			}
		}
		else
		{
			LoggerHelper.Error(ToErrorString("Particle object with label '" + _label + "' not found."));
		}
		OnComplete(thread);
	}

	public override void DoCommand(AdvEngine engine)
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: ldarg 2 (out-of-bounds)*/;
			return;
		}
		if (/*Error near IL_001f: Stack underflow*/ != /*Error near IL_001f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected override void OnSkip(AdvEngine engine)
	{
	}
}

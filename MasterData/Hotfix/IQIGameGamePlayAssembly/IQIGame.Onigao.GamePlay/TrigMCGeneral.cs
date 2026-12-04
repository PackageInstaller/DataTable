using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class TrigMCGeneral : BaseNonLevelServiceTrigger
{
	public override bool OnTrigger(object dynamicObjParam, TrigValueTypeParam dynamicValueTypePram)
	{
		return true;
	}

	protected override void OnPoolReset()
	{
	}
}

using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class TrigEnterOrLeaveSpeRoom : BaseServiceTrigger
{
	private bool isOut;

	public override void Init(BaseServiceTriggerConfig paramConfig)
	{
		base.Init(paramConfig);
		TrigParamSwitchPhysicalArea trigParamSwitchPhysicalArea = _paramConfig as TrigParamSwitchPhysicalArea;
		if (trigParamSwitchPhysicalArea == null || (trigParamSwitchPhysicalArea.type != 1 && trigParamSwitchPhysicalArea.type != 2))
		{
			LogicLog.LogError(string.Format("触发器[{0}]参数错误。type: {1}", "TrigEnterOrLeaveSpeRoom", trigParamSwitchPhysicalArea.type));
		}
		else
		{
			isOut = trigParamSwitchPhysicalArea.isOut;
		}
	}

	public override bool OnTrigger(LevelPlayer player, object objParam, TrigValueTypeParam valueTypePram)
	{
		if (valueTypePram.param1 == 1 == isOut)
		{
			return base.OnTrigger(player, objParam, valueTypePram);
		}
		return false;
	}

	public override void OnReset()
	{
		base.OnReset();
		isOut = false;
	}
}

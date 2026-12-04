using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class TrigEnterOrLeaveArea : BaseServiceTrigger
{
	private bool _isRequireEnter;

	public override void Init(BaseServiceTriggerConfig paramConfig)
	{
		base.Init(paramConfig);
		if (!(_paramConfig is TrigParamEnterOrLeaveArea trigParamEnterOrLeaveArea))
		{
			LogicLog.LogError("触发器[TrigEnterOrLeaveArea]参数错误。");
		}
		else
		{
			_isRequireEnter = trigParamEnterOrLeaveArea.isRequireEnter;
		}
	}

	public override bool OnTrigger(LevelPlayer player, object dynamicParam, TrigValueTypeParam dynamicValueTypePram)
	{
		bool flag = dynamicValueTypePram.param1 == 1;
		if ((flag && _isRequireEnter) || (!flag && !_isRequireEnter))
		{
			return base.OnTrigger(player, dynamicParam, dynamicValueTypePram);
		}
		return false;
	}

	public override void OnReset()
	{
		base.OnReset();
		_isRequireEnter = false;
	}
}

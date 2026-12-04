using System;

namespace IQIGame.Onigao.GamePlay;

public class IntListGuideTriggerParam : BaseGuideTriggerParam
{
	public const int DefaultIntParamValue = 0;

	private int param1;

	private int param2;

	private int param3;

	private int param4;

	public IntListGuideTriggerParam Init(int param1, int param2)
	{
		this.param1 = param1;
		this.param2 = param2;
		return this;
	}

	public IntListGuideTriggerParam Init(int param1, int param2, int param3)
	{
		this.param1 = param1;
		this.param2 = param2;
		this.param3 = param3;
		return this;
	}

	public IntListGuideTriggerParam Init(int param1, int param2, int param3, int param4)
	{
		this.param1 = param1;
		this.param2 = param2;
		this.param3 = param3;
		this.param4 = param4;
		return this;
	}

	public override bool Equals(object otherObj)
	{
		IntListGuideTriggerParam intListGuideTriggerParam = (IntListGuideTriggerParam)otherObj;
		if (param1 == intListGuideTriggerParam.param1 && param2 == intListGuideTriggerParam.param2 && param3 == intListGuideTriggerParam.param3)
		{
			return param4 == intListGuideTriggerParam.param4;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(param1, param2, param3, param4);
	}

	public override void OnReset()
	{
		param1 = 0;
		param2 = 0;
		param3 = 0;
		param4 = 0;
	}

	public override string ToString()
	{
		return $"{param1}|{param2}|{param3}|{param4}";
	}
}

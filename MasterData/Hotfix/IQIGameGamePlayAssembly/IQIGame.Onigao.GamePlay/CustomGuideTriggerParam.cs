using System;

namespace IQIGame.Onigao.GamePlay;

public class CustomGuideTriggerParam : BaseGuideTriggerParam
{
	public const int DefaultIntParamValue = 0;

	private GuideTriggerOperationType operationType;

	private int param1;

	private int param2;

	private int param3;

	private int param4;

	public CustomGuideTriggerParam Init(GuideTriggerOperationType operationType, int param1)
	{
		this.operationType = operationType;
		this.param1 = param1;
		return this;
	}

	public CustomGuideTriggerParam Init(GuideTriggerOperationType operationName, int param1, int param2)
	{
		operationType = operationName;
		this.param1 = param1;
		this.param2 = param2;
		return this;
	}

	public CustomGuideTriggerParam Init(GuideTriggerOperationType operationName, int param1, int param2, int param3)
	{
		operationType = operationName;
		this.param1 = param1;
		this.param2 = param2;
		this.param3 = param3;
		return this;
	}

	public CustomGuideTriggerParam Init(GuideTriggerOperationType operationName, int param1, int param2, int param3, int param4)
	{
		operationType = operationName;
		this.param1 = param1;
		this.param2 = param2;
		this.param3 = param3;
		this.param4 = param4;
		return this;
	}

	public override bool Equals(object otherObj)
	{
		CustomGuideTriggerParam customGuideTriggerParam = (CustomGuideTriggerParam)otherObj;
		if (operationType == customGuideTriggerParam.operationType && param1 == customGuideTriggerParam.param1 && param2 == customGuideTriggerParam.param2 && param3 == customGuideTriggerParam.param3)
		{
			return param4 == customGuideTriggerParam.param4;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(operationType, param1, param2, param3, param4);
	}

	public override void OnReset()
	{
		operationType = GuideTriggerOperationType.None;
		param1 = 0;
		param2 = 0;
		param3 = 0;
		param4 = 0;
	}

	public override string ToString()
	{
		return $"{operationType}_{param1}_{param2}_{param3}_{param4}";
	}
}

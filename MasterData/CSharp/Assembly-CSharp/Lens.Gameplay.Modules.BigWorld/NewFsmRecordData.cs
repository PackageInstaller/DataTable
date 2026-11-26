using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public struct NewFsmRecordData
{
	public enum EFsmRecordType
	{
		Enter,
		Exit,
		Transition,
		ParameterChange,
		AnimationParameterChange
	}

	public int frame;

	public EFsmRecordType recordType;

	public List<Fsm.ParameterData> parameterDataList;

	public EAnimatorControllerParameterType parameterType;

	public string parameterName;

	public string dataJson;

	public float floatValue;

	public int intValue;

	public string timeStr;

	public bool boolValue;

	public string stackTrace;

	public string sourceState;

	public string targetState;

	public static string GetTimeStr()
	{
		DateTime now = DateTime.Now;
		return $"{now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}:{now.Millisecond:D3}";
	}
}

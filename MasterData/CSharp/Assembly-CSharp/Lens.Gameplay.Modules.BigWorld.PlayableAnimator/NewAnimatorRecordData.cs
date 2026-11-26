using System;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public struct NewAnimatorRecordData
{
	public int frame;

	public EAnimatorRecordType recordType;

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

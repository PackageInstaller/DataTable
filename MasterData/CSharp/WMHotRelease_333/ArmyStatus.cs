using System;
using System.Text;

[Serializable]
public class ArmyStatus : WMStringBasedSerialize
{
	public string globalId;

	public int casterDynamicId;

	public int skillId;

	public string affectParam;

	public bool dontRequest;

	public AttributeType attriType;

	public DamageType damageType;

	public int duration;

	public int everyInterval;

	public string effectPath;

	public string desc;

	protected override void OnStreaming()
	{
		Stream(ref globalId);
		Stream(ref casterDynamicId);
		Stream(ref skillId);
		Stream(ref affectParam);
		Stream(ref dontRequest);
		StreamEnum(ref attriType);
		StreamEnum(ref damageType);
		Stream(ref duration);
		Stream(ref everyInterval);
		Stream(ref desc);
	}

	public string GenDebugMsg()
	{
		StringBuilder stringBuilder = new StringBuilder(64);
		stringBuilder.AppendLine("globalId:" + globalId);
		stringBuilder.AppendLine("bid:" + casterDynamicId);
		stringBuilder.AppendLine("affectParam:" + affectParam);
		stringBuilder.AppendLine("dontRequest:" + dontRequest);
		stringBuilder.AppendLine("attriType:" + attriType);
		stringBuilder.AppendLine("damageType:" + damageType);
		stringBuilder.AppendLine("duration:" + duration);
		stringBuilder.AppendLine("isEverySecond:" + everyInterval);
		stringBuilder.AppendLine("desc:" + desc);
		return stringBuilder.ToString();
	}
}

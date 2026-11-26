using System;

[Serializable]
[ConfigPrefix("trigger_")]
public class TriggerConfig : RailConfigBase
{
	public float Radius = 2f;
}

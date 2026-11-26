using System;

[Serializable]
public struct DnaDef
{
	public string Name;

	public int val;

	public float Value
	{
		get
		{
			return (float)val / 10000f;
		}
		set
		{
			val = Convert.ToInt16(value * 10000f);
		}
	}

	public DnaDef(string name, float value)
	{
		Name = name;
		val = Convert.ToInt16(value * 10000f);
	}

	public DnaDef(string name, int value)
	{
		Name = name;
		val = value;
	}
}

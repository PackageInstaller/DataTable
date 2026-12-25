using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Scene;

[Serializable]
public class ActorMorphCustomInfo
{
	public enum EPart
	{
		LeftEye,
		RightEye,
		Mouth
	}

	[Serializable]
	public class ActorMorphCustomValue
	{
		public string name = string.Empty;

		public float min;

		public float max = 100f;
	}

	public bool useName;

	public bool useLimit;

	public bool useValueList;

	public string name = string.Empty;

	public float min;

	public float max = 100f;

	public List<ActorMorphCustomValue> valueList = new List<ActorMorphCustomValue>();
}

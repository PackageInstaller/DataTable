using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class LightSetting : FunctionSetting
{
	[SerializeField]
	public int perTickCount = 10;

	public override string title => "Light";
}

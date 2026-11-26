using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class FogTheme : FunctionTheme
{
	[SerializeField]
	public FogInput m_input = new FogInput();

	[SerializeField]
	private FogOutput m_output = new FogOutput();

	public override FunctionInput input => m_input;

	public override FunctionOutput output => m_output;
}

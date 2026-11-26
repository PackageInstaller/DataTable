using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class ExponentialHeightFogTheme : FunctionTheme
{
	[SerializeField]
	public ExponentialHeightFogInput m_input = new ExponentialHeightFogInput();

	[SerializeField]
	private ExponentialHeightFogOutput m_output = new ExponentialHeightFogOutput();

	public override FunctionInput input => m_input;

	public override FunctionOutput output => m_output;
}

using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class RainTheme : FunctionTheme
{
	[SerializeField]
	public RainInput m_input = new RainInput();

	[SerializeField]
	private RainOutput m_output = new RainOutput();

	public override FunctionInput input => m_input;

	public override FunctionOutput output => m_output;
}

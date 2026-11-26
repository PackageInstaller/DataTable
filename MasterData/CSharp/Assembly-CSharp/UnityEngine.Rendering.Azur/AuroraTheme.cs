using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class AuroraTheme : FunctionTheme
{
	[SerializeField]
	public AuroraInput m_input = new AuroraInput();

	[SerializeField]
	private AuroraOutput m_output = new AuroraOutput();

	public override FunctionInput input => m_input;

	public override FunctionOutput output => m_output;
}

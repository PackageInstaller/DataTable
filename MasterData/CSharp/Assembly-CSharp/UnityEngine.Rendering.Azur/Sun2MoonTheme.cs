using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class Sun2MoonTheme : FunctionTheme
{
	[SerializeField]
	public Sun2MoonInput m_input = new Sun2MoonInput();

	[SerializeField]
	private Sun2MoonOutput m_output = new Sun2MoonOutput();

	public override FunctionInput input => m_input;

	public override FunctionOutput output => m_output;
}

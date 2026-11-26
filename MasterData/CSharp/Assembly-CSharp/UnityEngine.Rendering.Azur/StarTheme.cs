using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class StarTheme : FunctionTheme
{
	[SerializeField]
	public StarInput m_input = new StarInput();

	[SerializeField]
	private StarOutput m_output = new StarOutput();

	public override FunctionInput input => m_input;

	public override FunctionOutput output => m_output;
}

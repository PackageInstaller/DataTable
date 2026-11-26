using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class AOTheme : FunctionTheme
{
	[SerializeField]
	public AOInput m_input = new AOInput();

	[SerializeField]
	private AOOutput m_output = new AOOutput();

	public override FunctionInput input => m_input;

	public override FunctionOutput output => m_output;
}

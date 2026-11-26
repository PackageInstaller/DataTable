using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class GlobalElementTheme : FunctionTheme
{
	[SerializeField]
	public GlobalElementInput m_input = new GlobalElementInput();

	[SerializeField]
	private GlobalElementOutput m_output = new GlobalElementOutput();

	public override FunctionInput input => m_input;

	public override FunctionOutput output => m_output;
}

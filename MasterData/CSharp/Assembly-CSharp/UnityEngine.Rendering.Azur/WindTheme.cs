using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class WindTheme : FunctionTheme
{
	[SerializeField]
	public WindInput m_input = new WindInput();

	[SerializeField]
	private WindOutput m_output = new WindOutput();

	public override FunctionInput input => m_input;

	public override FunctionOutput output => m_output;
}

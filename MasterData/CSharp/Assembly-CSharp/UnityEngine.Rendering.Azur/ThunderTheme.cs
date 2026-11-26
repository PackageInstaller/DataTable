using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class ThunderTheme : FunctionTheme
{
	[SerializeField]
	public ThunderInput m_input = new ThunderInput();

	[SerializeField]
	private ThunderOutput m_output = new ThunderOutput();

	public override FunctionInput input => m_input;

	public override FunctionOutput output => m_output;
}

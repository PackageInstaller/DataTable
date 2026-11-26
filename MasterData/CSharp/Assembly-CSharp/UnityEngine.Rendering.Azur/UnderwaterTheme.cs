using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class UnderwaterTheme : FunctionTheme
{
	[SerializeField]
	public UnderwaterInput m_input = new UnderwaterInput();

	[SerializeField]
	private UnderwaterOutput m_output = new UnderwaterOutput();

	public override FunctionInput input => m_input;

	public override FunctionOutput output => m_output;
}

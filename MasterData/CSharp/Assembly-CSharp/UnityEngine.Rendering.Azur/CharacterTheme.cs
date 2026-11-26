using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class CharacterTheme : FunctionTheme
{
	[SerializeField]
	public CharacterInput m_input = new CharacterInput();

	[SerializeField]
	private CharacterOutput m_output = new CharacterOutput();

	public override FunctionInput input => m_input;

	public override FunctionOutput output => m_output;
}

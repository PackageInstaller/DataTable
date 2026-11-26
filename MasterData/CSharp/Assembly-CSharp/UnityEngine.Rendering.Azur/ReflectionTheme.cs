using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class ReflectionTheme : FunctionTheme
{
	[SerializeField]
	private ReflectionInput m_input = new ReflectionInput();

	[SerializeField]
	private ReflectionOutput m_output = new ReflectionOutput();

	public override FunctionInput input => m_input;

	public override FunctionOutput output => m_output;
}

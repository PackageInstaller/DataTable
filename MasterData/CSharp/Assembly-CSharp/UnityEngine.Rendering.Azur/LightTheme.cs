using System;
using UnityEngine.Rendering.Azur.Weather;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class LightTheme : FunctionTheme
{
	[SerializeField]
	public LightInput m_input = new LightInput();

	[SerializeField]
	public LightOutput m_output = new LightOutput();

	public override FunctionInput input => m_input;

	public override FunctionOutput output => m_output;
}

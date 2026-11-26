using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class SkyboxTheme : FunctionTheme
{
	[SerializeField]
	public SkyboxInput m_input = new SkyboxInput();

	[SerializeField]
	private SkyboxOutput m_output = new SkyboxOutput();

	public override FunctionInput input => m_input;

	public override FunctionOutput output => m_output;
}

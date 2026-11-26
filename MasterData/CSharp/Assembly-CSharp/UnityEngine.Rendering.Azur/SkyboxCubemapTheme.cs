using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class SkyboxCubemapTheme : FunctionTheme
{
	[SerializeField]
	public SkyboxCubemapInput m_input = new SkyboxCubemapInput();

	[SerializeField]
	private SkyboxCubemapOutput m_output = new SkyboxCubemapOutput();

	public override FunctionInput input => m_input;

	public override FunctionOutput output => m_output;
}

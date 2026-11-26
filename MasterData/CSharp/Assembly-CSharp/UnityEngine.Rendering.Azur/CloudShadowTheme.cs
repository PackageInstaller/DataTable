using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class CloudShadowTheme : FunctionTheme
{
	[SerializeField]
	public CloudShadowInput m_input = new CloudShadowInput();

	[SerializeField]
	private CloudShadowOutput m_output = new CloudShadowOutput();

	public override FunctionInput input => m_input;

	public override FunctionOutput output => m_output;
}

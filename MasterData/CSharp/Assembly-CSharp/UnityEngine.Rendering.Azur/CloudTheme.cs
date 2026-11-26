using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class CloudTheme : FunctionTheme
{
	[SerializeField]
	public CloudInput m_input = new CloudInput();

	[SerializeField]
	private CloudOutput m_output = new CloudOutput();

	public override FunctionInput input => m_input;

	public override FunctionOutput output => m_output;
}

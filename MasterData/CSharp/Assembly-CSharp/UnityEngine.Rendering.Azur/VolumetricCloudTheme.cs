using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class VolumetricCloudTheme : FunctionTheme
{
	[SerializeField]
	public VolumetricCloudInput m_input = new VolumetricCloudInput();

	[SerializeField]
	private VolumetricCloudOutput m_output = new VolumetricCloudOutput();

	public override FunctionInput input => m_input;

	public override FunctionOutput output => m_output;
}

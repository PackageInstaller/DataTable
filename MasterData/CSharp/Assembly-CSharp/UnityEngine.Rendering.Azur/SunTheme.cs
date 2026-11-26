using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class SunTheme : FunctionTheme
{
	[Tooltip("太阳-光源")]
	[SerializeField]
	public SunInput m_input = new SunInput();

	[Tooltip("太阳-光源")]
	[SerializeField]
	public SunOutput m_output = new SunOutput();

	public override FunctionInput input => m_input;

	public override FunctionOutput output => m_output;
}

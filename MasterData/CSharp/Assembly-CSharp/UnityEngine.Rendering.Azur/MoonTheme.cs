using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class MoonTheme : FunctionTheme
{
	[Tooltip("月亮-光源")]
	[SerializeField]
	public MoonInput m_input = new MoonInput();

	[Tooltip("月亮-光源")]
	[SerializeField]
	private MoonOutput m_output = new MoonOutput();

	public override FunctionInput input => m_input;

	public override FunctionOutput output => m_output;
}

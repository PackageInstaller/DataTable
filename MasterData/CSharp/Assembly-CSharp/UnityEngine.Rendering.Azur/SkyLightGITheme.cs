using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class SkyLightGITheme : FunctionTheme
{
	[SerializeField]
	public SkyLightGIInput m_input = new SkyLightGIInput();

	[SerializeField]
	private SkyLightGIOutput m_output = new SkyLightGIOutput();

	public override FunctionInput input => m_input;

	public override FunctionOutput output => m_output;
}

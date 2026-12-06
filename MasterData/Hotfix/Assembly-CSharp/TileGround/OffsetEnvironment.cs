using UnityEngine;

namespace TileGround;

[DisallowMultipleComponent]
public class OffsetEnvironment : MonoBehaviour
{
	[JDIMOFDFJIA]
	[SerializeField]
	private LightProbes _sourceLightProbes;

	[JDIMOFDFJIA]
	public LightProbes offsetLightProbes;

	public Vector3 offset;

	private void Start()
	{
		AKBDMPKJIAA();
	}

	public LightProbes NJLDJCIMICF()
	{
		if (_sourceLightProbes == null)
		{
			_sourceLightProbes = LightmapSettings.lightProbes;
		}
		return _sourceLightProbes;
	}

	private void KAGBOIGDBMG()
	{
		if (offsetLightProbes != null)
		{
			LightmapSettings.lightProbes = offsetLightProbes;
		}
	}

	public OffsetEnvironment()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void OnDestroy()
	{
	}

	public void AKBDMPKJIAA()
	{
		KAGBOIGDBMG();
	}
}

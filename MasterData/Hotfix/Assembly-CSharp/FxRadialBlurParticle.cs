using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(ParticleSystem))]
[ExecuteAlways]
public class FxRadialBlurParticle : MonoBehaviour
{
	private void OnBecameVisible()
	{
		TransparentPostVFXRendererFeature.RadialBlurRendererCounter.Increase(this);
	}

	private void OnBecameInvisible()
	{
		TransparentPostVFXRendererFeature.RadialBlurRendererCounter.Decrease(this);
	}

	public FxRadialBlurParticle()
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
}

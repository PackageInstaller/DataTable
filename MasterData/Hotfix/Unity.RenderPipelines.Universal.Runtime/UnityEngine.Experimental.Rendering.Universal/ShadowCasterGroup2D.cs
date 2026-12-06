using System.Collections.Generic;

namespace UnityEngine.Experimental.Rendering.Universal;

public abstract class ShadowCasterGroup2D : MonoBehaviour
{
	[SerializeField]
	internal int m_ShadowGroup;

	private List<ShadowCaster2D> m_ShadowCasters;

	public List<ShadowCaster2D> GetShadowCasters()
	{
		return m_ShadowCasters;
	}

	public int GetShadowGroup()
	{
		return m_ShadowGroup;
	}

	public void RegisterShadowCaster2D(ShadowCaster2D shadowCaster2D)
	{
		if (m_ShadowCasters == null)
		{
			m_ShadowCasters = new List<ShadowCaster2D>();
		}
		m_ShadowCasters.Add(shadowCaster2D);
	}

	public void UnregisterShadowCaster2D(ShadowCaster2D shadowCaster2D)
	{
		if (m_ShadowCasters != null)
		{
			m_ShadowCasters.Remove(shadowCaster2D);
		}
	}

	protected ShadowCasterGroup2D()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0002: ldarg 3 (out-of-bounds)*/)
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

using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.Universal;

[ExcludeFromPreset]
[MovedFrom("UnityEngine.Rendering.LWRP")]
public abstract class ScriptableRendererFeature : ScriptableObject
{
	[SerializeField]
	[HideInInspector]
	public int groupId;

	[SerializeField]
	[HideInInspector]
	private bool m_Active = true;

	[SerializeField]
	[HideInInspector]
	private ScriptableRenderPass m_MainRenderPass;

	public bool isActive => m_Active;

	public ScriptableRenderPass MainRenderPass
	{
		get
		{
			return m_MainRenderPass;
		}
		set
		{
			m_MainRenderPass = value;
		}
	}

	public abstract void Create();

	public abstract void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData);

	private void OnEnable()
	{
		//IL_0003: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ <= checked((long)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void OnValidate()
	{
		//IL_0003: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ <= checked((long)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void SetActive(bool active)
	{
		m_Active = active;
	}
}

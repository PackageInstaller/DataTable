using UnityEngine;

[ExecuteInEditMode]
public class LightmapRendererSerialized : MonoBehaviour
{
	[SerializeField]
	private LightmapRendererInfo[] m_RendererInfo;

	[SerializeField]
	private int m_SceneHashKeySerialized;

	public LightmapApplyMode ApplyLightmapMode = LightmapApplyMode.BOTH_STATIC_LIGHTMAP;

	private void Start()
	{
		ApplyLightmapRenderersData();
	}

	[ContextMenu("ApplyLightmapRenderersData")]
	public void ApplyLightmapRenderersData()
	{
		if (m_RendererInfo == null || m_RendererInfo.Length == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < m_RendererInfo.Length; i++)
		{
			if (!(null == m_RendererInfo[i].renderer))
			{
				num2++;
				if (ApplyLightmapMode == LightmapApplyMode.STATIC_LIGHTMAP_INDEX || ApplyLightmapMode == LightmapApplyMode.BOTH_STATIC_LIGHTMAP)
				{
					m_RendererInfo[i].renderer.lightmapIndex = m_RendererInfo[i].lightmapIndex + num;
				}
				if (ApplyLightmapMode == LightmapApplyMode.STATIC_LIGHTMAP_ST || (ApplyLightmapMode == LightmapApplyMode.BOTH_STATIC_LIGHTMAP && !m_RendererInfo[i].renderer.isPartOfStaticBatch))
				{
					m_RendererInfo[i].renderer.lightmapScaleOffset = m_RendererInfo[i].lightmapOffsetScale;
				}
			}
		}
		DebugRendererLightmapData();
	}

	[ContextMenu("ClearLightmapRenderersIndex")]
	private void ClearLightmapRenderersIndex()
	{
		if (m_RendererInfo == null || m_RendererInfo.Length == 0)
		{
			return;
		}
		for (int i = 0; i < m_RendererInfo.Length; i++)
		{
			if (!(null == m_RendererInfo[i].renderer) && (ApplyLightmapMode == LightmapApplyMode.STATIC_LIGHTMAP_INDEX || ApplyLightmapMode == LightmapApplyMode.BOTH_STATIC_LIGHTMAP))
			{
				m_RendererInfo[i].renderer.lightmapIndex = -1;
			}
		}
		DebugRendererLightmapData();
	}

	[ContextMenu("RandomLightmapRenderersScaleOffset")]
	private void RandomLightmapRenderersScaleOffset()
	{
		if (m_RendererInfo == null || m_RendererInfo.Length == 0)
		{
			return;
		}
		for (int i = 0; i < m_RendererInfo.Length; i++)
		{
			if (!(null == m_RendererInfo[i].renderer) && (ApplyLightmapMode == LightmapApplyMode.STATIC_LIGHTMAP_ST || ApplyLightmapMode == LightmapApplyMode.BOTH_STATIC_LIGHTMAP))
			{
				m_RendererInfo[i].renderer.lightmapScaleOffset = new Vector4(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f));
			}
		}
		DebugRendererLightmapData();
	}

	[ContextMenu("ClearLightmapRenderersScaleOffset")]
	private void ClearLightmapRenderersScaleOffset()
	{
		if (m_RendererInfo == null || m_RendererInfo.Length == 0)
		{
			return;
		}
		for (int i = 0; i < m_RendererInfo.Length; i++)
		{
			if (!(null == m_RendererInfo[i].renderer) && (ApplyLightmapMode == LightmapApplyMode.STATIC_LIGHTMAP_ST || ApplyLightmapMode == LightmapApplyMode.BOTH_STATIC_LIGHTMAP))
			{
				m_RendererInfo[i].renderer.lightmapScaleOffset = Vector4.zero;
			}
		}
		DebugRendererLightmapData();
	}

	[ContextMenu("DebugRendererLightmapData")]
	private void DebugRendererLightmapData()
	{
	}
}

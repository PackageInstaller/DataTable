using UnityEngine;

namespace Lens.RenderPipeline;

[ExecuteInEditMode]
[RequireComponent(typeof(LODGroup))]
public class TransferLightmapInfo : MonoBehaviour
{
	private LODGroup m_lodGroup;

	private void OnEnable()
	{
		m_lodGroup = gameObject.GetComponent<LODGroup>();
		LightmapInfoTransfer();
	}

	private void LightmapInfoTransfer()
	{
		LOD[] lODs = m_lodGroup.GetLODs();
		for (int i = 1; i < lODs.Length; i++)
		{
			for (int j = 0; j < lODs[i].renderers.Length; j++)
			{
				lODs[i].renderers[j].lightProbeUsage = lODs[0].renderers[j].lightProbeUsage;
				lODs[i].renderers[j].lightmapIndex = lODs[0].renderers[j].lightmapIndex;
				lODs[i].renderers[j].lightmapScaleOffset = lODs[0].renderers[j].lightmapScaleOffset;
			}
		}
	}
}

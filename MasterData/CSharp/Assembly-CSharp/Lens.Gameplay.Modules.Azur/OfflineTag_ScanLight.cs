using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class OfflineTag_ScanLight : MonoBehaviour, IOfflineTag
{
	[SerializeField]
	private bool m_IsEnabled = true;

	public List<OfflineTag_ScanLigtData> scanLightDatas;

	public void SetEnabled(bool isEnabled)
	{
		m_IsEnabled = isEnabled;
	}

	public bool IsEnabled()
	{
		return m_IsEnabled;
	}

	public void InitCollectData()
	{
		if (scanLightDatas != null && scanLightDatas.Count > 0)
		{
			return;
		}
		scanLightDatas = new List<OfflineTag_ScanLigtData>();
		LODGroup[] componentsInChildren = GetComponentsInChildren<LODGroup>();
		foreach (LODGroup lODGroup in componentsInChildren)
		{
			if (lODGroup == null || lODGroup.lodCount <= 0)
			{
				continue;
			}
			LOD[] lODs = lODGroup.GetLODs();
			bool flag = true;
			bool flag2 = false;
			for (int j = 0; j < lODs.Length; j++)
			{
				Renderer[] renderers = lODs[j].renderers;
				foreach (Renderer renderer in renderers)
				{
					if ((bool)renderer)
					{
						flag = renderer.name.Contains("_lod") || renderer.name.Contains("_mlod");
					}
					else
					{
						flag2 = true;
					}
					if (!flag | flag2)
					{
						break;
					}
				}
				if (!flag | flag2)
				{
					break;
				}
			}
			if (!(!flag | flag2))
			{
				scanLightDatas.Add(new OfflineTag_ScanLigtData
				{
					lodGroup = lODGroup,
					isExportWithScanLight = false
				});
			}
		}
	}

	public bool ShouldExportScanLight(LODGroup lodGroup)
	{
		foreach (OfflineTag_ScanLigtData scanLightData in scanLightDatas)
		{
			if (scanLightData.lodGroup == lodGroup)
			{
				return scanLightData.isExportWithScanLight;
			}
		}
		return false;
	}

	public void SetExportScanLight(LODGroup lodGroup, bool isExportWithScanLight)
	{
		foreach (OfflineTag_ScanLigtData scanLightData in scanLightDatas)
		{
			if (scanLightData.lodGroup == lodGroup)
			{
				scanLightData.isExportWithScanLight = isExportWithScanLight;
				break;
			}
		}
	}
}

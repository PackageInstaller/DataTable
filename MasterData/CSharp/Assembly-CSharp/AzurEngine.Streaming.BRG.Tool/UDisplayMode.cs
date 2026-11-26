using UnityEngine;
using UnityEngine.Rendering.Azur;
using YooAsset;

namespace AzurEngine.Streaming.BRG.Tool;

public class UDisplayMode : MonoBehaviour
{
	private bool _openDisplayModePanel;

	private InstantiateHandle _handle;

	private static GameObject _GbufferObj;

	public void OpenDisplayModePanel(bool openDisplayModePanel)
	{
		_openDisplayModePanel = false;
	}

	private void OnDisable()
	{
		if ((bool)_GbufferObj)
		{
			_handle?.Release();
		}
	}

	private static void DisplayMode()
	{
		GUILayout.Label("检查");
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("UV", GUILayout.Height(30f)))
		{
			SetVolumeDebug(GbufferChannel.UV);
		}
		if (GUILayout.Button("对象法线", GUILayout.Height(30f)))
		{
			SetVolumeDebug(GbufferChannel.Normal);
		}
		if (GUILayout.Button("世界法线", GUILayout.Height(30f)))
		{
			SetVolumeDebug(GbufferChannel.WorldNormal);
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("固有色", GUILayout.Height(30f)))
		{
			SetVolumeDebug(GbufferChannel.Albedo);
		}
		if (GUILayout.Button("金属度", GUILayout.Height(30f)))
		{
			SetVolumeDebug(GbufferChannel.Metallic);
		}
		if (GUILayout.Button("光滑度", GUILayout.Height(30f)))
		{
			SetVolumeDebug(GbufferChannel.Smoothness);
		}
		if (GUILayout.Button("自发光", GUILayout.Height(30f)))
		{
			SetVolumeDebug(GbufferChannel.Emissive);
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("贴图AO", GUILayout.Height(30f)))
		{
			SetVolumeDebug(GbufferChannel.AO);
		}
		if (GUILayout.Button("屏幕空间AO", GUILayout.Height(30f)))
		{
			SetVolumeDebug(GbufferChannel.GTAO);
		}
		if (GUILayout.Button("投影", GUILayout.Height(30f)))
		{
			SetVolumeDebug(GbufferChannel.Shadow);
		}
		if (GUILayout.Button("深度", GUILayout.Height(30f)))
		{
			SetVolumeDebug(GbufferChannel.Depth);
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Diffuse Gi", GUILayout.Height(30f)))
		{
			SetVolumeDebug(GbufferChannel.SkyLightDiffuseGI);
		}
		if (GUILayout.Button("Specular Gi", GUILayout.Height(30f)))
		{
			SetVolumeDebug(GbufferChannel.SpecularGi);
		}
		GUILayout.EndHorizontal();
		if (GUILayout.Button("正常显示", GUILayout.Height(25f)))
		{
			SetVolumeDebug(GbufferChannel.Disable);
		}
		GUILayout.Space(20f);
		GUILayout.Label("性能标准检测");
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("纹素密度", GUILayout.Height(30f)))
		{
			SetVolumeDebug(GbufferChannel.TexelDensity);
		}
		if (GUILayout.Button("MipMap", GUILayout.Height(30f)))
		{
			SetVolumeDebug(GbufferChannel.MipMapCheck);
		}
		if (GUILayout.Button("顶点密度", GUILayout.Height(30f)))
		{
			SetVolumeDebug(GbufferChannel.VertexDensityGS);
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("QuadOverdraw", GUILayout.Height(30f)))
		{
			SetVolumeDebug(GbufferChannel.QuadOverdrawCheck);
		}
		if (GUILayout.Button("PixelOverdraw", GUILayout.Height(30f)))
		{
			SetVolumeDebug(GbufferChannel.PixelOverdrawCheck);
		}
		GUILayout.EndHorizontal();
	}

	private void OnGUI()
	{
		if (_openDisplayModePanel && (bool)_GbufferObj)
		{
			GUILayout.Space(500f);
			DisplayMode();
		}
	}

	private static void SetVolumeDebug(GbufferChannel id, bool ClearScene = true)
	{
		_GbufferObj.GetComponent<Volume>().Profile.TryGet<LookdevGbufferDebug>(out var component);
		component.channel.value = id;
		DensityColorBar densityColorBar = _GbufferObj.GetComponent<DensityColorBar>();
		if (densityColorBar == null)
		{
			densityColorBar = _GbufferObj.AddComponent<DensityColorBar>();
		}
		densityColorBar.Init(id);
	}
}

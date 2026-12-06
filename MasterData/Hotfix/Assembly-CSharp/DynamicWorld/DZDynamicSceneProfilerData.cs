using System;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DynamicWorld;

[Serializable]
public class DZDynamicSceneProfilerData
{
	public Vector3 gridPos;

	public int triangles;

	public int drawCalls;

	public int setPassCalls;

	public int usedTextureCount;

	public float usedTextureMemorySize;

	public Vector3 eulerAngels;

	public float cameraDistance;

	public bool inBattleField;

	public Rect battleField;

	public float cullingDistance;

	[HideInInspector]
	public bool isPC;

	[HideInInspector]
	public DzDynamicProfilerMapData mapData;

	public DZDynamicSceneProfilerData()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void LAOHAIGECEA()
	{
		if (Application.isPlaying)
		{
			string path = DzDynamicAutoProfiler.GGPNPIPIGGG(mapData.structScene, isPC, DIPIEKBMGJE: true);
			if (!File.Exists(path))
			{
				Debug.LogError("灯光场景不存在");
				return;
			}
			if (SceneManager.GetActiveScene().name.ToLower() == Path.GetFileNameWithoutExtension(path).ToLower())
			{
				if (DzDynamicLoaderDebug._ins != null)
				{
					DzDynamicLoaderDebug._ins.JMFMDKAKCKL(this);
				}
				return;
			}
			DzDynamicAutoProfiler.MJPBOOOOMBN(mapData, isPC, () =>
			{
				if (DzDynamicLoaderDebug._ins != null)
				{
					DzDynamicLoaderDebug._ins.JMFMDKAKCKL(this);
				}
			});
		}
		else
		{
			Debug.LogError("请先运行动态加载场景！");
		}
	}

	[CompilerGenerated]
	private void KCAFIDKMGGC()
	{
		if (DzDynamicLoaderDebug._ins != null)
		{
			DzDynamicLoaderDebug._ins.JMFMDKAKCKL(this);
		}
	}
}

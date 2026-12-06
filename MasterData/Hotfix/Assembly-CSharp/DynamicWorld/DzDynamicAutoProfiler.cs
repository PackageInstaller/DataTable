using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

namespace DynamicWorld;

public class DzDynamicAutoProfiler : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class BBMKKABILLD : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DzDynamicAutoProfiler _003C_003E4__this;

		public string savePath;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Read out of bounds.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public BBMKKABILLD(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			DzDynamicAutoProfiler dzDynamicAutoProfiler = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(5f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (DzDynamicLoaderDebug._ins != null)
				{
					DzDynamicLoaderDebug._ins.ILIFGLNPOJF(dzDynamicAutoProfiler.maxTriangles, dzDynamicAutoProfiler.maxDrawCalls, dzDynamicAutoProfiler.maxSetPassCalls, dzDynamicAutoProfiler.maxUsedTextureCount, dzDynamicAutoProfiler.maxUsedTextureMemorySize, dzDynamicAutoProfiler.profilingInterval, savePath, dzDynamicAutoProfiler.autoProfilingMapDataList.get_Item(dzDynamicAutoProfiler.LOBGPMPOAIG), dzDynamicAutoProfiler.onlyStructScene);
				}
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class FMKEGGPCLJL
	{
		public DzDynamicProfilerMapData mapData;

		public DzDynamicAutoProfiler _003C_003E4__this;

		internal void OOBFEMMOGIM()
		{
			DzDynamicLoaderDebug ins = DzDynamicLoaderDebug._ins;
			if (ins != null)
			{
				ins.overrideCullingDistance = true;
				ref float cullingDistance = ref ins.cullingDistance;
				float num;
				if (_003C_003E4__this.useGlobalCullingDistance)
				{
					num = _003C_003E4__this.globalCullingDistance;
				}
				else
				{
					num = (_003C_003E4__this.isPC ? 35f : 18f);
				}
				cullingDistance = num;
				ins.overrideSceneObjectLoadingDistance = _003C_003E4__this.overrideSceneObjectLoadingDistance;
				ins.error = _003C_003E4__this.error;
			}
			string arg = (_003C_003E4__this.isPC ? "GFPC" : "GFMB");
			_003C_003E4__this.StartCoroutine(_003C_003E4__this.GFPPCOJLNLO(string.Format(_003C_003E4__this.savePathFormat, mapData.id, arg)));
		}

		public FMKEGGPCLJL()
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
	}

	[CompilerGenerated]
	private sealed class BJNOAHPELOK
	{
		public DzDynamicProfilerMapData mapData;

		public bool isPC;

		public Action callback;

		public BJNOAHPELOK()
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

		internal void FGMDEEDBIKI(object o)
		{
			List<string> list = new List<string>();
			List<Vector3> list2 = new List<Vector3>();
			List<Vector2Int> list3 = new List<Vector2Int>();
			list.Add(GBECLJIAAIP(mapData.structScene, isPC));
			list2.Add(Vector3.zero);
			list3.Add(Vector2Int.zero);
			for (int i = 0; i < mapData.areaScenes.Count; i++)
			{
				list.Add(GBECLJIAAIP(mapData.areaScenes.get_Item(i), isPC));
				list2.Add(mapData.areaScenePositions.get_Item(i) / 100f);
				list3.Add(Vector2Int.zero);
			}
			DzDynamicLoaderDebug dzDynamicLoaderDebug = new GameObject("Dynamic World Loader").AddComponent<DzDynamicLoaderDebug>();
			dzDynamicLoaderDebug.testLoading = true;
			dzDynamicLoaderDebug.needResSysUpdate = false;
			dzDynamicLoaderDebug.useCameraRaycastPosition = true;
			dzDynamicLoaderDebug.testSubSceneDataPathArr = list.ToArray();
			dzDynamicLoaderDebug.testSubSceneDataStartPosArr = list2.ToArray();
			dzDynamicLoaderDebug.testSubSceneDataStartGridIdArr = list3.ToArray();
			GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>("Assets/Editor/DarkZoneLevelTools/DarkSingleTest/DarkSingleTest.prefab");
			if (gameObject != null)
			{
				UnityEngine.Object.Instantiate(gameObject);
			}
			callback?.Invoke();
		}
	}

	public List<DzDynamicProfilerMapData> autoProfilingMapDataList;

	public int maxTriangles;

	public int maxDrawCalls;

	public int maxSetPassCalls;

	public int maxUsedTextureCount;

	public float maxUsedTextureMemorySize;

	public float profilingInterval;

	public bool isPC;

	public string savePathFormat;

	public bool onlyStructScene;

	[FormerlySerializedAs("overrideCullingDistance")]
	public bool useGlobalCullingDistance;

	public float globalCullingDistance;

	public bool overrideSceneObjectLoadingDistance;

	public float error = 1.1f;

	private static DzDynamicAutoProfiler HIBKCGELMJI;

	private int LOBGPMPOAIG;

	private bool HGENCIELMOC;

	private const string NPKENGILFNK = "Assets/ArtsResource/Scene";

	public static DzDynamicAutoProfiler IMEHFOJFKKB => HIBKCGELMJI;

	private void OnEnable()
	{
		Singleton<AHLDGDCHIPA>.Instance.LPGHBBNLIFA();
	}

	private void Awake()
	{
		HIBKCGELMJI = this;
		UnityEngine.Object.DontDestroyOnLoad(this);
	}

	public static bool MJPBOOOOMBN(DzDynamicProfilerMapData KGKDMPAAENL, bool IHODFFPEPLG, Action JJKNCOLEFOO)
	{
		BJNOAHPELOK CS_0024_003C_003E8__locals12 = new BJNOAHPELOK();
		CS_0024_003C_003E8__locals12.mapData = KGKDMPAAENL;
		CS_0024_003C_003E8__locals12.isPC = IHODFFPEPLG;
		CS_0024_003C_003E8__locals12.callback = JJKNCOLEFOO;
		string text = GGPNPIPIGGG(CS_0024_003C_003E8__locals12.mapData.structScene, CS_0024_003C_003E8__locals12.isPC, DIPIEKBMGJE: true);
		if (!File.Exists(text))
		{
			UnityEngine.Debug.LogError("灯光场景不存在");
			return false;
		}
		Singleton<AHLDGDCHIPA>.Instance.IGPEACJJBBH(text, LoadSceneMode.Single, null, null, (object o) =>
		{
			List<string> list = new List<string>();
			List<Vector3> list2 = new List<Vector3>();
			List<Vector2Int> list3 = new List<Vector2Int>();
			list.Add(GBECLJIAAIP(CS_0024_003C_003E8__locals12.mapData.structScene, CS_0024_003C_003E8__locals12.isPC));
			list2.Add(Vector3.zero);
			list3.Add(Vector2Int.zero);
			for (int i = 0; i < CS_0024_003C_003E8__locals12.mapData.areaScenes.Count; i++)
			{
				list.Add(GBECLJIAAIP(CS_0024_003C_003E8__locals12.mapData.areaScenes.get_Item(i), CS_0024_003C_003E8__locals12.isPC));
				list2.Add(CS_0024_003C_003E8__locals12.mapData.areaScenePositions.get_Item(i) / 100f);
				list3.Add(Vector2Int.zero);
			}
			DzDynamicLoaderDebug dzDynamicLoaderDebug = new GameObject("Dynamic World Loader").AddComponent<DzDynamicLoaderDebug>();
			dzDynamicLoaderDebug.testLoading = true;
			dzDynamicLoaderDebug.needResSysUpdate = false;
			dzDynamicLoaderDebug.useCameraRaycastPosition = true;
			dzDynamicLoaderDebug.testSubSceneDataPathArr = list.ToArray();
			dzDynamicLoaderDebug.testSubSceneDataStartPosArr = list2.ToArray();
			dzDynamicLoaderDebug.testSubSceneDataStartGridIdArr = list3.ToArray();
			GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>("Assets/Editor/DarkZoneLevelTools/DarkSingleTest/DarkSingleTest.prefab");
			if (gameObject != null)
			{
				UnityEngine.Object.Instantiate(gameObject);
			}
			CS_0024_003C_003E8__locals12.callback?.Invoke();
		});
		return true;
	}

	public static string GBECLJIAAIP(string KBHLJDGLNMJ, bool IHODFFPEPLG)
	{
		string path = "Assets/ArtsResource/Scene" + KBHLJDGLNMJ;
		string directoryName = Path.GetDirectoryName(path);
		string fileName = Path.GetFileName(path);
		path = ((!IHODFFPEPLG) ? (directoryName + "/Common/" + fileName + "_GFMB_SubSceneDataV1_Runtime.asset") : (directoryName + "/Common/" + fileName + "_GFPC_SubSceneDataV1_Runtime.asset"));
		return path.Replace('\\', '/');
	}

	private void OnDestroy()
	{
		HIBKCGELMJI = null;
	}

	public void ILIFGLNPOJF()
	{
		if (!HGENCIELMOC && autoProfilingMapDataList != null && autoProfilingMapDataList.Count > 0)
		{
			HGENCIELMOC = true;
			LOBGPMPOAIG = 0;
			BGDEGDNBJGG();
		}
	}

	public void IKPCGODMAHG()
	{
		if (HGENCIELMOC)
		{
			LOBGPMPOAIG++;
			BGDEGDNBJGG();
		}
	}

	[IteratorStateMachine(typeof(BBMKKABILLD))]
	private IEnumerator GFPPCOJLNLO(string FKJAIBBLNCA)
	{
		//yield-return decompiler failed: Could not find currentField
		return new BBMKKABILLD(0)
		{
			_003C_003E4__this = this,
			savePath = FKJAIBBLNCA
		};
	}

	private void BGDEGDNBJGG()
	{
		if (LOBGPMPOAIG + 1 <= autoProfilingMapDataList.Count)
		{
			FMKEGGPCLJL CS_0024_003C_003E8__locals13 = new FMKEGGPCLJL();
			CS_0024_003C_003E8__locals13._003C_003E4__this = this;
			CS_0024_003C_003E8__locals13.mapData = autoProfilingMapDataList.get_Item(LOBGPMPOAIG);
			if (!MJPBOOOOMBN(CS_0024_003C_003E8__locals13.mapData, isPC, () =>
			{
				DzDynamicLoaderDebug ins = DzDynamicLoaderDebug._ins;
				if (ins != null)
				{
					ins.overrideCullingDistance = true;
					ins.cullingDistance = (CS_0024_003C_003E8__locals13._003C_003E4__this.useGlobalCullingDistance ? CS_0024_003C_003E8__locals13._003C_003E4__this.globalCullingDistance : (CS_0024_003C_003E8__locals13._003C_003E4__this.isPC ? 35f : 18f));
					ins.overrideSceneObjectLoadingDistance = CS_0024_003C_003E8__locals13._003C_003E4__this.overrideSceneObjectLoadingDistance;
					ins.error = CS_0024_003C_003E8__locals13._003C_003E4__this.error;
				}
				string arg = (CS_0024_003C_003E8__locals13._003C_003E4__this.isPC ? "GFPC" : "GFMB");
				CS_0024_003C_003E8__locals13._003C_003E4__this.StartCoroutine(CS_0024_003C_003E8__locals13._003C_003E4__this.GFPPCOJLNLO(string.Format(CS_0024_003C_003E8__locals13._003C_003E4__this.savePathFormat, CS_0024_003C_003E8__locals13.mapData.id, arg)));
			}))
			{
				IKPCGODMAHG();
			}
		}
		else
		{
			HGENCIELMOC = false;
			LOBGPMPOAIG = 0;
		}
	}

	private void Update()
	{
		Singleton<AHLDGDCHIPA>.Instance.HIMGLOBHPPI();
	}

	public static string GGPNPIPIGGG(string KBHLJDGLNMJ, bool IHODFFPEPLG, bool DIPIEKBMGJE = false)
	{
		string text = "Assets/ArtsResource/Scene" + KBHLJDGLNMJ;
		if (DIPIEKBMGJE)
		{
			text += "_Running";
		}
		if (IHODFFPEPLG)
		{
			return text + "_GFPC.unity";
		}
		return text + "_GFMB.unity";
	}
}

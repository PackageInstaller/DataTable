using System.Diagnostics;
using Battle.BattleDebug;
using CommonFrameWork;
using MICASDK;
using UnityEngine;

public class ResUpdateConfig : MonoBehaviour
{
	private static ResUpdateConfig HIBKCGELMJI;

	[Tooltip("*****AB类型:*****\n1.PC. \n2.Android. \n3.IPhone")]
	public E_UseAssetBundleType UseAssetBundleType;

	[Tooltip("*****资源加载方式:*****\n1.使用本地资源. \n2.使用下载的热更包.")]
	public HEJCIMGNHCH updateSource;

	[Tooltip("*****本地AB包根路径*****")]
	[HideInInspector]
	public string localAssetBundleBasePath = FFHMEDHDOCG.MKPLGHLIBOA;

	[HideInInspector]
	public int localABIndex;

	public static ResUpdateConfig Instance
	{
		get
		{
			if (HIBKCGELMJI == null)
			{
				HIBKCGELMJI = GameObject.Find("_GameRoot").AddComponent<ResUpdateConfig>();
			}
			return HIBKCGELMJI;
		}
	}

	public bool UseAB
	{
		get
		{
			if (!EJIPMOPEBLB && !GCHENPEGCJB)
			{
				return MBFBHEIKDCF;
			}
			return true;
		}
	}

	public bool GCHENPEGCJB
	{
		get
		{
			if (updateSource != HEJCIMGNHCH.E_Remote_AssetBundle)
			{
				return updateSource == HEJCIMGNHCH.E_Mix_Local_First;
			}
			return true;
		}
	}

	public bool EJIPMOPEBLB
	{
		get
		{
			if (updateSource != HEJCIMGNHCH.E_Local_AssetBundle)
			{
				return updateSource == HEJCIMGNHCH.E_Mix_Local_First;
			}
			return true;
		}
	}

	public bool MBFBHEIKDCF
	{
		get
		{
			if (updateSource != HEJCIMGNHCH.E_Addressable_SimulateAB && updateSource != HEJCIMGNHCH.E_Addressable_LocalAB)
			{
				return updateSource == HEJCIMGNHCH.E_Addressable_RemoteAB;
			}
			return true;
		}
	}

	public bool KDABLLJNGIN => updateSource == HEJCIMGNHCH.E_Resource_Folder;

	public ResUpdateConfig()
	{
		HIBKCGELMJI = this;
	}

	public static void KABAOIOKHNN()
	{
	}

	public void Awake()
	{
		ENJNGKEBADG();
	}

	[Conditional("UNITY_EDITOR")]
	private static void HBBOBFOPKAE()
	{
		GameObject gameObject = new GameObject("ResourceManagerDebugEditorOnly");
		Object.DontDestroyOnLoad(gameObject);
		DebugView.DBHKJCPNMLM(gameObject.transform, "ResourceManager", Singleton<AHLDGDCHIPA>.Instance, typeof(AHLDGDCHIPA));
	}

	public void ENJNGKEBADG()
	{
		switch (E_UseAssetBundleType.WIN)
		{
		case E_UseAssetBundleType.WIN:
			if (MBFBHEIKDCF)
			{
				FFHMEDHDOCG.MKPLGHLIBOA = "AssetBundles_Windows/";
				FFHMEDHDOCG.EGOJKKECPAL = "ClientRes_Windows/";
			}
			else
			{
				FFHMEDHDOCG.MKPLGHLIBOA = "AssetBundles_WinEditor/";
			}
			break;
		case E_UseAssetBundleType.ANDROID:
			FFHMEDHDOCG.MKPLGHLIBOA = "AssetBundles_Android/";
			FFHMEDHDOCG.EGOJKKECPAL = "ClientRes_Android/";
			break;
		case E_UseAssetBundleType.IPHONE:
			FFHMEDHDOCG.MKPLGHLIBOA = "AssetBundles_IOS/";
			FFHMEDHDOCG.EGOJKKECPAL = "ClientRes_iOS/";
			break;
		case E_UseAssetBundleType.SWITCH:
			FFHMEDHDOCG.MKPLGHLIBOA = "AssetBundles_Switch/";
			FFHMEDHDOCG.EGOJKKECPAL = "ClientRes_Switch/";
			break;
		}
	}

	public static string OHANFMNNFOF(uint PFJNKBMHGEP)
	{
		return PFJNKBMHGEP + "-";
	}
}

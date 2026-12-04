using System;
using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

[DisallowMultipleComponent]
public class FrameworkEntry : MonoBehaviour
{
	[SerializeField]
	private int m_FrameRate = 60;

	[SerializeField]
	private float m_GlobalTimeScale = 1f;

	[SerializeField]
	private bool m_RunInBackground;

	private static Dictionary<Type, FrameMonoModule> s_TypeMonoMapField;

	private static List<FrameMonoModule> s_OrderedModuleListField;

	public static FrameworkEntry Instance { get; private set; }

	public float GlobalTimeScale
	{
		get
		{
			return m_GlobalTimeScale;
		}
		set
		{
			Time.timeScale = (m_GlobalTimeScale = value);
		}
	}

	public bool RunInBackground
	{
		get
		{
			return m_RunInBackground;
		}
		set
		{
			Application.runInBackground = (m_RunInBackground = value);
		}
	}

	private static Dictionary<Type, FrameMonoModule> s_TypeMonoMap
	{
		get
		{
			if (s_TypeMonoMapField == null)
			{
				s_TypeMonoMapField = new Dictionary<Type, FrameMonoModule>();
			}
			return s_TypeMonoMapField;
		}
	}

	private static List<FrameMonoModule> s_OrderedModuleList
	{
		get
		{
			if (s_OrderedModuleListField == null)
			{
				s_OrderedModuleListField = new List<FrameMonoModule>();
			}
			return s_OrderedModuleListField;
		}
	}

	public static MonoDriver MonoDriver { get; private set; }

	public static NetworkManager Network { get; private set; }

	public static ObjectPoolManager ObjectPoolMgr { get; private set; }

	public static ResManager Res { get; private set; }

	public static ProjectSettingManager ProjectSetting { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	public void Init()
	{
		InitMgrRefs();
		InitAllModules();
		OnInit();
	}

	private void InitAllModules()
	{
		foreach (FrameMonoModule s_OrderedModule in s_OrderedModuleList)
		{
			s_OrderedModule.Init();
		}
	}

	private void OnInit()
	{
		MonoDriver.onApplicationQuitEvent += OnAppQuit;
		Application.lowMemory += OnLowMemory;
		Singleton<ProcedureFSM>.Instance.ActivateUpdate();
		Application.targetFrameRate = m_FrameRate;
		Application.runInBackground = false;
		GlobalTimeScale = 1f;
	}

	public void EnterGame()
	{
		foreach (FrameMonoModule s_OrderedModule in s_OrderedModuleList)
		{
			s_OrderedModule.EnterGame();
		}
	}

	private void OnAppQuit()
	{
		MonoDriver.onApplicationQuitEvent -= OnAppQuit;
	}

	private void OnDestroy()
	{
		Application.lowMemory -= OnLowMemory;
		Shutdown();
	}

	private void OnLowMemory()
	{
		ObjectPoolMgr.ForceReleaseAll();
		ClassPool.ClearAll();
		PODPool.ClearAll();
		ConcurrentClassPool.ClearAll();
		GC.Collect();
		Resources.UnloadUnusedAssets();
	}

	private void Shutdown()
	{
		for (int num = s_OrderedModuleList.Count - 1; num >= 0; num--)
		{
			s_OrderedModuleList[num].Shutdown();
		}
	}

	public static void RegisterModule(FrameMonoModule module)
	{
		Type type = module.GetType();
		if (s_TypeMonoMap.ContainsKey(type))
		{
			throw new Exception("GameEntry Register Module Error.Module[" + type.FullName + "] is already existed.");
		}
		s_OrderedModuleList.Add(module);
		s_TypeMonoMap[type] = module;
	}

	public static T GetModule<T>() where T : FrameMonoModule
	{
		FrameMonoModule value = null;
		if (s_TypeMonoMap.TryGetValue(typeof(T), out value))
		{
			return (T)value;
		}
		throw new Exception("GameEntry Get Module Error. Module [" + typeof(T).FullName + "] is not existed.");
	}

	private void InitMgrRefs()
	{
		MonoDriver = GetModule<MonoDriver>();
		Network = GetModule<NetworkManager>();
		ObjectPoolMgr = GetModule<ObjectPoolManager>();
		Res = GetModule<ResManager>();
		ProjectSetting = GetModule<ProjectSettingManager>();
	}
}

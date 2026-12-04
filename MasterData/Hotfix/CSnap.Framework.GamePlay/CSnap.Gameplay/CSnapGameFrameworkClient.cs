#define LOG_PUBLISH
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using CSnap.Core;
using CSnap.Util;
using UnityEngine;

namespace CSnap.Gameplay;

public class CSnapGameFrameworkClient : MonoBehaviour
{
	private Type EntryType;

	private Type SpecifyGameType;

	[HideInInspector]
	public string SpecifyEntryTypeStr = "";

	[HideInInspector]
	public string SpecifyGameTypeStr = "";

	public bool clientLoadAdditiveScene;

	private ClientEntryBase m_ClientEntry;

	private float m_LastUpdateTime;

	private bool hasTest;

	public virtual void Start()
	{
		StartCoroutine(OnStart());
	}

	private IEnumerator OnStart()
	{
		yield return new WaitForEndOfFrame();
		CSnapLogInstance.Publish("CSnapGameFrameworkClient   OnStart ");
		if (!string.IsNullOrEmpty(DSConnectionBlackBoard.SpecifyEntryTypeStr))
		{
			SpecifyEntryTypeStr = DSConnectionBlackBoard.SpecifyEntryTypeStr;
		}
		if (!string.IsNullOrEmpty(DSConnectionBlackBoard.SpecifyGameTypeStr))
		{
			SpecifyGameTypeStr = DSConnectionBlackBoard.SpecifyGameTypeStr;
		}
		World.RegisterNativeOSFunction(AndroidSysUtils.SetThreadName, AndroidSysUtils.GetThreadId);
		(EntryType, SpecifyGameType) = FindEntryType();
		ConfigCSnap();
		XSingleton<CSnapLogInstance>.Instance.Startup();
		CreateGameEntry();
		m_ClientEntry?.Start(clientLoadAdditiveScene, DSConnectionBlackBoard.PlayerId, DSConnectionBlackBoard.ServerIp, DSConnectionBlackBoard.ServerPort, DSConnectionBlackBoard.IsTestAsOBPlayer);
		m_LastUpdateTime = Time.realtimeSinceStartup;
		DSConnectionBlackBoard.Reset();
	}

	private void ConfigCSnap()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("CSnapConfig-Client");
		if (textAsset != null)
		{
			CSnapConfigManager.SetCSnapConfigData(textAsset.text, SpecifyGameType);
		}
	}

	private void OnDestroy()
	{
		Debug.LogWarning("CSnapFrameworkClient OnDestroy");
		ShutdownGameFrameWork();
	}

	private void ShutdownGameFrameWork()
	{
		m_ClientEntry.Shutdown();
	}

	public virtual void Update()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float deltaTime = realtimeSinceStartup - m_LastUpdateTime;
		m_LastUpdateTime = realtimeSinceStartup;
		m_ClientEntry?.Update(deltaTime);
	}

	private ClientEntryBase CreateGameEntry()
	{
		m_ClientEntry = (ClientEntryBase)Activator.CreateInstance(EntryType);
		return m_ClientEntry;
	}

	private void OnApplicationPause(bool pauseStatus)
	{
		Log.Publish($"Application pause {pauseStatus}");
	}

	private (Type, Type) FindEntryType()
	{
		Type type = null;
		Type archeType = typeof(ClientEntryBase);
		Type item = (from p in AppDomain.CurrentDomain.GetAssemblies().SelectMany((Assembly s) => s.GetTypes())
			where p.IsClass && p.IsPublic && !p.IsAbstract && archeType.IsAssignableFrom(p)
			select p).ToList().Find((Type t) => t.Name == SpecifyEntryTypeStr);
		archeType = typeof(BaseGame);
		type = (from p in AppDomain.CurrentDomain.GetAssemblies().SelectMany((Assembly s) => s.GetTypes())
			where p.IsClass && p.IsPublic && !p.IsAbstract && archeType.IsAssignableFrom(p)
			select p).ToList().Find((Type t) => t.Name == SpecifyGameTypeStr);
		return (item, type);
	}

	public void SetSystemEnable(string systemName, bool enable)
	{
		if (m_ClientEntry == null || m_ClientEntry.GetWorld().AllSystemGroup.Count <= 0)
		{
			return;
		}
		foreach (SystemBase system in m_ClientEntry.GetWorld().AllSystemGroup.get_Item(0).Systems)
		{
			if (system.GetType().Name == systemName)
			{
				system.SetEnable(enable);
				Debug.Log($"{systemName} set enable = {enable}");
			}
		}
	}

	private void StartGame()
	{
		if (!string.IsNullOrEmpty(DSConnectionBlackBoard.SpecifyEntryTypeStr))
		{
			SpecifyEntryTypeStr = DSConnectionBlackBoard.SpecifyEntryTypeStr;
		}
		if (!string.IsNullOrEmpty(DSConnectionBlackBoard.SpecifyGameTypeStr))
		{
			SpecifyGameTypeStr = DSConnectionBlackBoard.SpecifyGameTypeStr;
		}
		(EntryType, SpecifyGameType) = FindEntryType();
		ConfigCSnap();
		XSingleton<CSnapLogInstance>.Instance.Startup();
		CreateGameEntry();
		Debug.Log($"[CSnapGameFrameworkClient]  CreateGameEntry  {DSConnectionBlackBoard.CurrentGameEntryType.ToString()} , EntryType {EntryType},SpecifyGameType {SpecifyGameType.ToString()}");
		m_ClientEntry?.Start(clientLoadAdditiveScene, DSConnectionBlackBoard.PlayerId, DSConnectionBlackBoard.ServerIp, DSConnectionBlackBoard.ServerPort);
		m_LastUpdateTime = Time.realtimeSinceStartup;
		DSConnectionBlackBoard.Reset();
	}
}

using System;
using System.Collections.Generic;
using System.Text;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.HotUpdate;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class DevelopSettingModule : Singleton<DevelopSettingModule>
{
	public enum DevelopSettingType
	{
		DebugWindow = 1,
		GmDebug,
		Inspector,
		UnityDebugLevel,
		SkipFight,
		CloseGuide,
		JumpPrologue,
		OpenFunctionTest,
		OpenTestPackMode,
		UIMapAllActive,
		SmartThermal
	}

	private Dictionary<int, bool> developData;

	private Dictionary<int, bool> developDefaultData = new Dictionary<int, bool>();

	private PlayerPreferenceString playerPrefsDevelopData { get; } = new PlayerPreferenceString("Game_DevelopSetting", string.Empty);

	private DevelopSettingModule()
	{
	}

	public void Initialize()
	{
		InitializeData();
		OnInitialized();
	}

	private void InitializeData()
	{
		if (!string.IsNullOrEmpty(playerPrefsDevelopData.Value))
		{
			try
			{
				developData = JsonHelper.DeserializeJson<Dictionary<int, bool>>(playerPrefsDevelopData.Value);
			}
			catch (Exception e)
			{
				LogGame.LogException(e);
				developData = new Dictionary<int, bool>(8);
				OnDataChanged();
			}
		}
		else
		{
			developData = new Dictionary<int, bool>(8);
		}
		foreach (CfgDevelopSetting data in TableCenter.developSetting.DataList)
		{
			DevelopSettingType type = (DevelopSettingType)data.Type;
			if (!developData.TryGetValue((int)type, out var _))
			{
				developDefaultData.set_Item((int)type, data.Default && Debug.isDebugBuild);
			}
		}
	}

	private void OnInitialized()
	{
		DevelopSettingType[] array = (DevelopSettingType[])Enum.GetValues(typeof(DevelopSettingType));
		foreach (DevelopSettingType type in array)
		{
			GetAction(type)?.Invoke(GetIsOn(type));
		}
	}

	public void Save(int type, bool isOn)
	{
		Save((DevelopSettingType)type, isOn);
	}

	public void Save(DevelopSettingType type, bool isOn)
	{
		if (type == DevelopSettingType.SmartThermal)
		{
			ManagerCenter.Render.SetSmartThermalPreference(isOn);
			return;
		}
		bool flag = GetIsOn(type) != isOn;
		developData.set_Item((int)type, isOn);
		if (flag)
		{
			OnDataChanged();
			GetAction(type)?.Invoke(isOn);
		}
	}

	private void OnDataChanged()
	{
		playerPrefsDevelopData.Value = JsonHelper.SerializeObject(developData);
	}

	public bool GetIsOn(int type)
	{
		return GetIsOn((DevelopSettingType)type);
	}

	public bool GetIsOn(DevelopSettingType type)
	{
		if (type == DevelopSettingType.SmartThermal)
		{
			return ManagerCenter.Render.SmartThermalPreferred;
		}
		if (developData.TryGetValue((int)type, out var value))
		{
			return value;
		}
		if (!developDefaultData.TryGetValue((int)type, out value))
		{
			return false;
		}
		return value;
	}

	public Action<bool> GetAction(DevelopSettingType type)
	{
		return type switch
		{
			DevelopSettingType.DebugWindow => (Action<bool>)SetDebugWindow, 
			DevelopSettingType.GmDebug => SetGmDebug, 
			DevelopSettingType.Inspector => SetInspector, 
			DevelopSettingType.UnityDebugLevel => SetUnityDebugLevel, 
			DevelopSettingType.OpenTestPackMode => SetTestPackMode, 
			_ => null, 
		};
	}

	private void SetDebugWindow(bool isOn)
	{
		SetChildActive("Debuger", isOn);
	}

	private void SetChildActive(string childName, bool isOn)
	{
		GameObject gameObject = GameObject.Find("/GameLaunch");
		if (gameObject == null)
		{
			Debug.LogError("DevelopSettingModule is Not Find GameLaunch");
			return;
		}
		ManagerCenter componentInChildren = gameObject.GetComponentInChildren<ManagerCenter>(includeInactive: true);
		if (componentInChildren == null)
		{
			Debug.LogError("DevelopSettingModule is Not Find ManagerCenter");
		}
		else
		{
			(componentInChildren.transform.Find(childName)?.gameObject)?.SetActive(isOn);
		}
	}

	private string GetHierarchyPath(Transform transform, string head)
	{
		if (transform == null)
		{
			return head;
		}
		Transform[] componentsInParent = transform.GetComponentsInParent<Transform>(includeInactive: true);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(head);
		Transform[] array = componentsInParent;
		foreach (Transform transform2 in array)
		{
			stringBuilder.Append("/").Append(transform2.name);
		}
		string result = stringBuilder.ToString();
		stringBuilder.Clear();
		return result;
	}

	private void SetGmDebug(bool isOn)
	{
		SetChildActive("GM", isOn);
	}

	private void SetInspector(bool isOn)
	{
		SetChildActive("InspectorCanvas", isOn);
	}

	private void SetUnityDebugLevel(bool isOn)
	{
		LogType filterLogType = (isOn ? LogType.Log : LogType.Warning);
		Debug.unityLogger.filterLogType = filterLogType;
	}

	private void SetTestPackMode(bool isOn)
	{
		PatchLogicUtility.playerPrefsTestPackMode.Value = isOn;
	}
}

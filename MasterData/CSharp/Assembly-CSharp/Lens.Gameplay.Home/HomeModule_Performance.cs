using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeModule_Performance : BaseHomeModule
{
	public IReadOnlyList<int> MemoryLevelList = new List<int> { 4, 8, 12, 16, 24 };

	private bool m_isPc;

	private int m_systemMemorySize;

	private int m_setPassLimit;

	private string m_lastWarningTimeKey;

	private float m_decorateBuildSetPassConfig;

	private float m_normalBuildSetPassConfig;

	private float m_cropBuildSetPassConfig;

	private float m_npcSetPassConfig;

	private float m_workKiboSetPassConfig;

	private float m_hangKiboSetPassConfig;

	private bool m_isPlayerActivelyChangeSetPass;

	private int m_decorateBuildNum;

	private int m_normalBuildNum;

	private int m_cropBuildNum;

	private int m_npcNum;

	private int m_workKiboNum;

	private int m_hangKiboNum;

	private float m_oldSetPass;

	private float m_curSetPass;

	private float m_buildGroupSetPass;

	private float m_npcGroupSetPass;

	private float m_kiboGroupSetPass;

	private HomeStore m_homeStore;

	private HomeModule_Dorm m_homeModuleDorm;

	private HomeModule_Pet m_homeModulePet;

	private PetStore m_petStore;

	protected override string MODULE_NAME => "Performance";

	protected override void OnInitialize()
	{
		m_isPc = AppConfigManager.IsPcPlatformForUI;
		_ = m_isPc;
		m_systemMemorySize = SystemInfo.systemMemorySize / 1000;
		IReadOnlyList<int> listVal = TDGameTable.GetData("HOME_PERFORMANCE_SETPASS_LIMIT_1_MOBILE").listVal;
		if (listVal.Count < 5)
		{
			MJLog.LogError("[家园性能] 设备内存大小 -> setPassCall 配置数量错误", ELogModule.Home);
			return;
		}
		bool flag = false;
		for (int i = 0; i < MemoryLevelList.Count; i++)
		{
			if (m_systemMemorySize <= MemoryLevelList.get_Item(i))
			{
				m_setPassLimit = listVal.get_Item(i);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			m_setPassLimit = int.MaxValue;
		}
		m_decorateBuildSetPassConfig = TDGameTable.GetData("HOME_PERFORMANCE_SETPASS_1_MOBILE").floatVal;
		m_normalBuildSetPassConfig = TDGameTable.GetData("HOME_PERFORMANCE_SETPASS_2_MOBILE").floatVal;
		m_cropBuildSetPassConfig = TDGameTable.GetData("HOME_PERFORMANCE_SETPASS_3_MOBILE").floatVal;
		m_npcSetPassConfig = TDGameTable.GetData("HOME_PERFORMANCE_SETPASS_6_MOBILE").floatVal;
		m_workKiboSetPassConfig = TDGameTable.GetData("HOME_PERFORMANCE_SETPASS_7_MOBILE").floatVal;
		m_hangKiboSetPassConfig = TDGameTable.GetData("HOME_PERFORMANCE_SETPASS_8_MOBILE").floatVal;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[家园性能] \n");
		stringBuilder.Append($"单个装饰建筑setPass 配置: {m_decorateBuildSetPassConfig} \n");
		stringBuilder.Append($"单个普通建筑setPass 配置: {m_normalBuildSetPassConfig} \n");
		stringBuilder.Append($"单个田地建筑setPass 配置: {m_cropBuildSetPassConfig} \n");
		stringBuilder.Append($"单个npc SetPass 配置: {m_npcSetPassConfig} \n");
		stringBuilder.Append($"单个工作奇波 setPass 配置: {m_workKiboSetPassConfig} \n");
		stringBuilder.Append($"单个闲逛奇波 setPass 配置: {m_hangKiboSetPassConfig} \n");
		m_lastWarningTimeKey = $"{AzurWorld.playerMgr.myPlayerId}_homePerformanceWarningTimeKey";
	}

	protected override void OnEnterHomeScene()
	{
		_ = m_isPc;
		RegisterHomeSceneSetPassChangeEvent();
		RefreshCurBuildGroupSetPass();
		RefreshCurNpcGroupSetPass();
		RefreshCurKiboGroupSetPass();
		RefreshCurSetPass();
	}

	protected override void OnExitHomeScene()
	{
		_ = m_isPc;
		UnregisterHomeSceneSetPassChangeEvents();
	}

	protected override void OnDispose()
	{
		MemoryLevelList = null;
		m_homeStore = null;
		m_homeModuleDorm = null;
		m_homeModulePet = null;
		m_petStore = null;
	}

	private void RegisterHomeSceneSetPassChangeEvent()
	{
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeBuildSync, OnHomeBuildSync);
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.RefreshAllHomeStrollRole, OnRefreshAllHomeStrollRole);
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.RefreshAllHomePet, OnRefreshAllHomePet);
	}

	private void UnregisterHomeSceneSetPassChangeEvents()
	{
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeBuildSync, OnHomeBuildSync);
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.RefreshAllHomeStrollRole, OnRefreshAllHomeStrollRole);
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.RefreshAllHomePet, OnRefreshAllHomePet);
	}

	private void OnHomeBuildSync(EHomeStoreEvent eHomeStoreEvent, VarList varList)
	{
		RefreshCurBuildGroupSetPass();
		RefreshCurSetPass();
		if (m_isPlayerActivelyChangeSetPass)
		{
			InspectHomeSetPass();
			m_isPlayerActivelyChangeSetPass = false;
		}
	}

	private void OnRefreshAllHomeStrollRole(EHomeEvents eHomeEvents, VarList varList)
	{
		RefreshCurNpcGroupSetPass();
		RefreshCurSetPass();
		if (m_isPlayerActivelyChangeSetPass)
		{
			InspectHomeSetPass();
			m_isPlayerActivelyChangeSetPass = false;
		}
	}

	private void OnRefreshAllHomePet(EHomeEvents eHomeEvents, VarList varList)
	{
		RefreshCurKiboGroupSetPass();
		RefreshCurSetPass();
		if (m_isPlayerActivelyChangeSetPass)
		{
			InspectHomeSetPass();
			m_isPlayerActivelyChangeSetPass = false;
		}
	}

	private void RefreshCurBuildGroupSetPass()
	{
		if (m_homeStore == null)
		{
			m_homeStore = StoreManager.GetStore<HomeStore>();
		}
		Dictionary<uint, HomeBuildData> buildDatas = m_homeStore.GetBuildDatas();
		m_decorateBuildNum = 0;
		m_normalBuildNum = 0;
		m_cropBuildNum = 0;
		m_buildGroupSetPass = 0f;
		foreach (KeyValuePair<uint, HomeBuildData> item in buildDatas)
		{
			HomeBuildData value = item.Value;
			if (value.GetBuildType() == WorldMapBuildType.WmbtDecorate)
			{
				m_decorateBuildNum++;
			}
			else if (value.IsFieldBuild())
			{
				m_cropBuildNum++;
			}
			else
			{
				m_normalBuildNum++;
			}
		}
		m_buildGroupSetPass = (float)m_decorateBuildNum * m_decorateBuildSetPassConfig + (float)m_cropBuildNum * m_cropBuildSetPassConfig + (float)m_normalBuildNum * m_normalBuildSetPassConfig;
	}

	private void RefreshCurNpcGroupSetPass()
	{
		if (m_homeModuleDorm == null)
		{
			m_homeModuleDorm = AzurWorld.HomeMgr.DormModule;
		}
		Dictionary<int, WorldNpc> homeStrollRoleDic = m_homeModuleDorm.HomeStrollRoleDic;
		m_npcNum = homeStrollRoleDic.Count;
		m_npcGroupSetPass = (float)m_npcNum * m_npcSetPassConfig;
	}

	private void RefreshCurKiboGroupSetPass()
	{
		if (m_homeModulePet == null)
		{
			m_homeModulePet = AzurWorld.HomeMgr.PetModule;
		}
		if (m_petStore == null)
		{
			m_petStore = StoreManager.GetStore<PetStore>();
		}
		m_workKiboNum = 0;
		m_hangKiboNum = 0;
		foreach (KeyValuePair<ulong, HomePet> homePet in m_homeModulePet.homePets)
		{
			ulong key = homePet.Key;
			PetData pet = m_petStore.GetPet(key);
			if (pet != null)
			{
				if (pet.IsHomePetEntityWorkingInBuilding())
				{
					m_workKiboNum++;
				}
				else
				{
					m_hangKiboNum++;
				}
			}
		}
		m_kiboGroupSetPass = (float)m_workKiboNum * m_workKiboSetPassConfig + (float)m_hangKiboNum * m_hangKiboSetPassConfig;
	}

	private void RefreshCurSetPass()
	{
		m_oldSetPass = m_curSetPass;
		m_curSetPass = m_buildGroupSetPass + m_npcGroupSetPass + m_kiboGroupSetPass;
	}

	private void InspectHomeSetPass()
	{
		LogAllSetPassInfo();
		TryShowHomePerformanceOverLimitWarning();
	}

	private void LogAllSetPassInfo()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[家园性能]\n");
		stringBuilder.Append($"当前装饰建筑数量:{m_decorateBuildNum}-SetPass:{(float)m_decorateBuildNum * m_decorateBuildSetPassConfig}," + $"普通建筑数量:{m_normalBuildNum}-SetPass:{(float)m_normalBuildNum * m_normalBuildSetPassConfig}," + $"田地建筑数量:{m_cropBuildNum}-SetPass:{(float)m_cropBuildNum * m_cropBuildSetPassConfig}。" + $"建筑组setPass:{m_buildGroupSetPass}。\n" + "\n");
		stringBuilder.Append($"当前NPC数量:{m_npcNum}-SetPass:{(float)m_npcNum * m_npcSetPassConfig}。" + $"NPC组SetPass:{m_npcGroupSetPass}。\n" + "\n");
		stringBuilder.Append($"当前工作奇波数量:{m_workKiboNum}-SetPass:{(float)m_workKiboNum * m_workKiboSetPassConfig}," + $"闲逛奇波数量:{m_hangKiboNum}-SetPass:{(float)m_hangKiboNum * m_hangKiboSetPassConfig}。" + $"奇波组SetPass:{m_kiboGroupSetPass}。\n" + "\n");
		stringBuilder.Append($"总SetPass:{m_curSetPass}。");
	}

	private void TryShowHomePerformanceOverLimitWarning()
	{
		if (!(m_curSetPass <= m_oldSetPass) && !(m_curSetPass <= (float)m_setPassLimit))
		{
			double timestamp = PlayerPrefsUtility.GetFloat(m_lastWarningTimeKey, 0f, forceNoEncrypt: true);
			double nowServer = TimeUtility.NowServer;
			if (!TimeUtility.IsSameDay(timestamp, nowServer))
			{
				PlayerPrefsUtility.SetFloat(m_lastWarningTimeKey, (float)nowServer, forceNoEncrypt: true);
				PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
				pageCommonTipParams.txtContent = TDWordsTable.Get("ui_home_lagprompt_text");
				pageCommonTipParams.txtTitle = TDWordsTable.Get("ui_home_lagprompt_window");
				pageCommonTipParams.hideCancel = true;
				GameUtil.ShowCommonTip(pageCommonTipParams);
			}
		}
	}

	public void SetIsPlayerActivelyChangeSetPass()
	{
		m_isPlayerActivelyChangeSetPass = true;
	}
}

using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.Internal;
using UnityEngine.Rendering.Azur.Quality;

namespace Azur.Gameplay.World.Proxy;

public class HomeDormProxy : SceneProxy, IProxyPrepare
{
	private bool m_IsOver;

	private int m_loadCount;

	private int m_loadedCount;

	private bool m_isSetCms;

	private bool m_lastHizEnable = true;

	private int m_lastShadowQuality = -1;

	private DungeonAOIRangeGetter m_DugeonAOIRangeGetter = new DungeonAOIRangeGetter();

	protected override void OnCreate()
	{
		base.OnCreate();
	}

	protected override void OnStart()
	{
		base.OnStart();
		m_lastHizEnable = HizFeature.enable;
		if (!AppConfigManager.IsMobilePlatform)
		{
			HizFeature.enable = false;
		}
		m_lastShadowQuality = (int)AzurPipelineQualityIDs.ShadowCasterSetting.Quality;
		int quality = Mathf.Max(m_lastShadowQuality, 3);
		AzurPipelineQualityIDs.ShadowCasterSetting.ChangeQuality((EAzurQuality)quality);
		AzurWorld.HomeDormMgr.OnEnterDorm();
	}

	public void PrepareProxy()
	{
		m_DugeonAOIRangeGetter.InitDungeonParam();
		AzurWorld.AOI.RangeGetter = m_DugeonAOIRangeGetter;
		m_loadedCount = 0;
		m_loadCount = AzurWorld.HomeDormMgr.OnInitDorm();
	}

	public float GetPrepareProgress()
	{
		if (m_loadedCount >= m_loadCount)
		{
			return 1f;
		}
		m_loadedCount = AzurWorld.HomeDormMgr.OnGetLoadCount();
		return (float)m_loadedCount / (float)m_loadCount;
	}

	public bool ProxyPrepared()
	{
		return m_loadedCount >= m_loadCount;
	}

	protected override void OnDispose(VarList varList)
	{
		base.OnDispose(varList);
		AzurWorld.AOI.RangeGetter = null;
		AzurWorld.HomeDormMgr.OnExitDorm();
		AzurWorld.HomeMgr.DormModule.OnExitDorm();
		HizFeature.enable = m_lastHizEnable;
		AzurPipelineQualityIDs.ShadowCasterSetting.ChangeQuality((EAzurQuality)m_lastShadowQuality);
		m_IsOver = false;
		m_isSetCms = false;
	}

	protected override void OnScenePrepared(VarList args)
	{
		base.OnScenePrepared(args);
	}

	private void DisableAsm()
	{
		QualityAgent<AzurShadowASMSettings> aSM = AzurPipelineQualityIDs.ASM;
		if (aSM != null && aSM.GetBoolValue("AsmEnable"))
		{
			aSM.OverrideValue("AsmEnable", newValue: false);
			m_isSetCms = true;
		}
	}

	private void RestoreAsm()
	{
		QualityAgent<AzurShadowASMSettings> aSM = AzurPipelineQualityIDs.ASM;
		if (aSM != null && !aSM.GetBoolValue("AsmEnable") && m_isSetCms)
		{
			aSM.OverrideValue("AsmEnable", newValue: true);
		}
	}
}

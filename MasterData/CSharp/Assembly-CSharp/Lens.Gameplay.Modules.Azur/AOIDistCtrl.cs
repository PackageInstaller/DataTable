using Lens.Framework.Managers;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.Quality;

namespace Lens.Gameplay.Modules.Azur;

public class AOIDistCtrl
{
	private AOIDistConfig m_MobileConfig;

	private AOIDistConfig m_PCConfig;

	private AOIDistConfig m_PCFlyConfig;

	public void Init()
	{
		m_MobileConfig = AOIDistConfig.LoadMobile();
		m_PCConfig = AOIDistConfig.LoadPC();
		m_PCFlyConfig = AOIDistConfig.LoadPCFly();
	}

	public void ApplyByQuality(DefAOIRangeGetter defGetter)
	{
		if (defGetter != null)
		{
			AOIDistConfig config = (IsMobile() ? m_MobileConfig : m_PCConfig);
			ApplyConfig(config, SelectDefaultQuality(), defGetter);
		}
	}

	public void ApplyFlyParam(DefAOIRangeGetter rangeGetter)
	{
		if (rangeGetter != null)
		{
			ApplyConfig(m_PCFlyConfig, SelectQualityByAzurQuality(), rangeGetter);
		}
	}

	private void ApplyConfig(AOIDistConfig config, EAOIDistQuality quality, DefAOIRangeGetter getter)
	{
		if (config != null)
		{
			ApplyRangeData(config, quality, getter);
			if (config.HasLODLv)
			{
				ApplyLODLvData(config, quality, getter);
			}
		}
	}

	private static void ApplyRangeData(AOIDistConfig config, EAOIDistQuality quality, DefAOIRangeGetter getter)
	{
		AOIQualityData qualityData = getter.GetQualityData();
		int visibleRange = qualityData.visibleRange;
		int invisibleHeight = qualityData.invisibleHeight;
		for (EAOICheckType eAOICheckType = EAOICheckType.ImportantMonster; eAOICheckType < EAOICheckType.Max; eAOICheckType++)
		{
			int num = (int)(eAOICheckType - 1);
			if ((uint)num < 15u)
			{
				int num2 = config.GetRange(quality, num);
				int num3 = config.GetHeight(quality, num);
				if (num2 == -1)
				{
					num2 = visibleRange;
				}
				if (num3 == -1)
				{
					num3 = invisibleHeight;
				}
				getter.SetSingleQualityData(eAOICheckType, new SingleQualityData
				{
					range = num2,
					height = num3
				});
				continue;
			}
			break;
		}
	}

	private static void ApplyLODLvData(AOIDistConfig config, EAOIDistQuality quality, DefAOIRangeGetter getter)
	{
		config.GetLODLv(quality, out var kiboMonsterLODLv, out var worldItemLODLv, out var humanoidNPCLODLv);
		getter.SetLODLvData(kiboMonsterLODLv, worldItemLODLv, humanoidNPCLODLv);
	}

	private EAOIDistQuality SelectDefaultQuality()
	{
		QualityAgent<AOIQualityAgent> aOI = AzurQualityIDs.AOI;
		if (IsMobile())
		{
			if (aOI == null)
			{
				return EAOIDistQuality.Low;
			}
			return aOI.Data.AOIMoblieLevel;
		}
		return SelectQualityByAzurQuality();
	}

	private EAOIDistQuality SelectQualityByAzurQuality()
	{
		return MapAzurQualityToTableQuality(AzurQualityIDs.AOI?.Quality ?? EAzurQuality.Low);
	}

	private static bool IsMobile()
	{
		return AppConfigManager.IsMobilePlatform;
	}

	private static EAOIDistQuality MapAzurQualityToTableQuality(EAzurQuality q)
	{
		return q switch
		{
			EAzurQuality.Middle => EAOIDistQuality.Mid, 
			EAzurQuality.Ultra => EAOIDistQuality.Best, 
			EAzurQuality.High => EAOIDistQuality.High, 
			EAzurQuality.Low => EAOIDistQuality.Low, 
			_ => EAOIDistQuality.Low, 
		};
	}
}

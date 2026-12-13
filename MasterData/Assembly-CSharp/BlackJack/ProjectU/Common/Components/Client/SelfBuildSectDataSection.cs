using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class SelfBuildSectDataSection : SelfBuildSectDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		SelfBuildSectDataSectionNtf selfBuildSectDataSectionNtf = _1 as SelfBuildSectDataSectionNtf;
		_0024jcb((ushort)selfBuildSectDataSectionNtf.Version, (ushort)selfBuildSectDataSectionNtf.Version);
		ServerSeasonId = selfBuildSectDataSectionNtf.ServerSeasonId;
		ServerSeasonStage = (SBSectSeasonStage)selfBuildSectDataSectionNtf.ServerSeasonStage;
		Force = selfBuildSectDataSectionNtf.Force;
		IsServerInited = selfBuildSectDataSectionNtf.IsServerInited;
		SBSectInited = selfBuildSectDataSectionNtf.SBSectInited;
		foreach (ProSBSectCharacterInfo sectChar in selfBuildSectDataSectionNtf.SectCharList)
		{
			SBSectCharacterInfo sBSectCharacterInfo = PBTransformer._0024LDB(sectChar);
			_0024bRc(sBSectCharacterInfo);
		}
		HomeStyleId = selfBuildSectDataSectionNtf.HomeStyleId;
		if (selfBuildSectDataSectionNtf.HomeStyleIds.Count > 0)
		{
			HomeStyleIds.AddRange(selfBuildSectDataSectionNtf.HomeStyleIds);
		}
		PlaqueStyleId = selfBuildSectDataSectionNtf.PlaqueStyleId;
		if (selfBuildSectDataSectionNtf.PlaqueStyleIds.Count > 0)
		{
			PlaqueStyleIds.AddRange(selfBuildSectDataSectionNtf.PlaqueStyleIds);
		}
		if (selfBuildSectDataSectionNtf.ShiFuInfos.Count > 0)
		{
			foreach (ProDictionary shiFuInfo in selfBuildSectDataSectionNtf.ShiFuInfos)
			{
				ShiFuInfos.set_Item(shiFuInfo.Key, shiFuInfo.Value);
			}
		}
		if (selfBuildSectDataSectionNtf.TuDiInfos.Count > 0)
		{
			foreach (ProDictionary tuDiInfo in selfBuildSectDataSectionNtf.TuDiInfos)
			{
				TuDiInfos.set_Item(tuDiInfo.Key, tuDiInfo.Value);
			}
		}
		ShiTuRelationIsReady = selfBuildSectDataSectionNtf.ShiTuRelationIsReady;
		if (selfBuildSectDataSectionNtf.CustomizedActorInfo != null)
		{
			CustomizedActorInfo = PBTransformer._0024KDB(selfBuildSectDataSectionNtf.CustomizedActorInfo);
		}
		if (selfBuildSectDataSectionNtf.CurSeasonInfo != null)
		{
			SeasonInfo = PBTransformer._0024nDB(selfBuildSectDataSectionNtf.CurSeasonInfo);
		}
		ReputationClaimedLevel = selfBuildSectDataSectionNtf.ReputationClaimedLevel;
		foreach (ProSBSectOrganSurgeryInfo organSurgeryInfo in selfBuildSectDataSectionNtf.OrganSurgeryInfos)
		{
			m_organSurgeryInfos.Add(PBTransformer._0024AeB(organSurgeryInfo));
		}
		foreach (ProSBSectOrganInfo organInfo in selfBuildSectDataSectionNtf.OrganInfos)
		{
			m_organInfos.Add(PBTransformer._0024BeB(organInfo));
		}
		if (selfBuildSectDataSectionNtf.HuanShouCommonInfo != null)
		{
			HuanShouCommonInfo = PBTransformer._0024neB(selfBuildSectDataSectionNtf.HuanShouCommonInfo);
		}
	}
}

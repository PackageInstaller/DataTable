using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.UI;

public class AppointUnitInfo
{
	public class AppointLevelInfo
	{
		public int m_level;

		public int m_levelId;

		public int m_sectionId;

		public int m_isComplete;
	}

	public ConfigDataAppointInfo m_config;

	public bool m_isComplete;

	public int m_energyCost;

	public bool m_isOpen;

	public List<AppointLevelInfo> m_unlockInfos = new List<AppointLevelInfo>();

	public AppointUnitInfo(ConfigDataAppointInfo _1)
	{
		m_config = _1;
		m_isComplete = false;
		Init();
	}

	private void Init()
	{
		GameFunctionType functionType = m_config.FunctionType;
		RepeatedField<int> relatedLevelIdList = m_config.RelatedLevelIdList;
		m_isComplete = false;
		m_isOpen = false;
		if (!UIUtility.CheckFunctionOpen(functionType, _1: false))
		{
			return;
		}
		CommonUtility.GetFunctionInfo(functionType);
		m_energyCost = m_config.EnergyCost;
		if (m_config.RelatedLevelIdList.Count == 0)
		{
			int  = 0;
			m_isComplete = GameStaticVar.gamePlayer._0024aPD(m_config.UnlockCond, out );
			m_isOpen = m_isComplete;
			return;
		}
		foreach (int item2 in relatedLevelIdList)
		{
			bool flag = false;
			switch (functionType)
			{
			case GameFunctionType.GameFunctionType_SpiritLight:
			case GameFunctionType.GameFunctionType_CreateLife:
			case GameFunctionType.GameFunctionType_ExpInstance:
			{
				SecretsCopyType secretsCopyType = SecretsCopyTypeExtensions._0024oKb(functionType);
				flag = GameStaticVar.gamePlayer._0024YXD(secretsCopyType, item2);
				bool flag2 = GameStaticVar.gamePlayer._0024WXD(secretsCopyType, item2);
				if (flag)
				{
					m_isComplete = true;
				}
				if (flag2 | flag)
				{
					m_isOpen = true;
				}
				break;
			}
			case GameFunctionType.GameFunctionType_Rift:
			{
				ConfigDataRiftLevelInfo configDataRiftLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftLevelInfo(item2);
				if (configDataRiftLevelInfo == null)
				{
					Debug.LogError("in AppointUnitInfo, get conf error !!!");
					break;
				}
				ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(configDataRiftLevelInfo.SectionId);
				RiftChapterBehavieInfo riftChapterBehavieInfo = GameStaticVar.gamePlayer._0024RZd(configDataRiftSectionInfo.ChapterInfo.ID);
				RiftSectionBehavieInfo riftSectionInfo = RiftUtils.GetRiftSectionInfo(configDataRiftSectionInfo.ID, riftChapterBehavieInfo);
				flag = riftSectionInfo.m_isCompleted;
				bool isUnlock = riftSectionInfo.m_isUnlock;
				if (flag)
				{
					m_isComplete = true;
				}
				if (isUnlock | flag)
				{
					m_isOpen = true;
				}
				AppointLevelInfo item = new AppointLevelInfo
				{
					m_level = configDataRiftLevelInfo.DefaultNpcLevel,
					m_levelId = item2,
					m_sectionId = configDataRiftSectionInfo.ID
				};
				m_unlockInfos.Add(item);
				break;
			}
			}
		}
	}
}

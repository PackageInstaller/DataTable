using Assets.Scripts.Gameplay.UI;
using Lens.Framework;
using Protocal.Cs;
using UnityEngine.Rendering;

namespace Azur.Gameplay.Dungeon;

public class MultiplePlayingManagerData : PlayingMangerData
{
	private MultiplePlayingData m_CurrentPlayingData;

	public override void ConvertServerData(object data)
	{
		if (data is SCMultiCampaignInfoSync info)
		{
			ConvertServerDataList(info);
		}
		if (data is MultiCampaignInfo info2)
		{
			ConvertServerData(info2);
		}
	}

	public void ConvertServerData(int sceneId, int dungeonId, int teamMemberCount)
	{
		if (m_PlayingDataDict == null)
		{
			m_PlayingDataDict = DictionaryPool<int, PlayingData>.Get();
		}
		if (!m_PlayingDataDict.TryGetValue(dungeonId, out var value))
		{
			value = ClassManager.Get<MultiplePlayingData>();
			m_PlayingDataDict.Add(dungeonId, value);
		}
		if (value.CheckCurrentData())
		{
			m_CurrentPlayingData = value as MultiplePlayingData;
			m_CurrentPlayingData.ConvertServerData(sceneId, dungeonId, teamMemberCount);
		}
	}

	private void ConvertServerDataList(SCMultiCampaignInfoSync info)
	{
		UIUtils.Print(info);
		for (int i = 0; i < info.camps.Count; i++)
		{
			ConvertServerData(info.camps.get_Item(i));
		}
	}

	private void ConvertServerData(MultiCampaignInfo info)
	{
		UIUtils.Print(info);
		if (m_PlayingDataDict == null)
		{
			m_PlayingDataDict = DictionaryPool<int, PlayingData>.Get();
		}
		if (!m_PlayingDataDict.TryGetValue((int)info.dungeonId, out var value))
		{
			value = ClassManager.Get<MultiplePlayingData>();
			m_PlayingDataDict.Add((int)info.dungeonId, value);
		}
		value.ConvertServerData(info);
		if (value.CheckCurrentData())
		{
			m_CurrentPlayingData = value as MultiplePlayingData;
		}
		if (value is MultiplePlayingData multiplePlayingData)
		{
			if (multiplePlayingData.GetServerStage == MultiCampaignStatus.McstQuit)
			{
				SwitchStage(EPlayingManagerStage.EQuit);
			}
			if (multiplePlayingData.GetServerStage == MultiCampaignStatus.McstWin)
			{
				SwitchStage(EPlayingManagerStage.EWin);
			}
			if (multiplePlayingData.GetServerStage == MultiCampaignStatus.McstStart)
			{
				SwitchStage(EPlayingManagerStage.ERunning);
			}
			if (multiplePlayingData.GetServerStage == MultiCampaignStatus.McstLose)
			{
				SwitchStage(EPlayingManagerStage.ELose);
			}
		}
	}

	protected override PlayingData OnGetCurrentPlayingData()
	{
		return m_CurrentPlayingData;
	}

	protected override void OnDispose()
	{
		m_CurrentPlayingData = null;
	}
}

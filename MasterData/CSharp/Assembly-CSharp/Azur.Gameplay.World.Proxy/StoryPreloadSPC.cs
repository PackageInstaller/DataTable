using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.World.Proxy;

public class StoryPreloadSPC : SProxyComponent
{
	private bool m_IsLoadDone = true;

	private const float DEFAULT_MAX_LOADING_TIME = 6f;

	private float m_MaxLoadingTime = 6f;

	private float m_StartPreloadTime = -1f;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		OnReset();
	}

	public void StartPreload(List<int> storyId)
	{
		OnReset();
		m_IsLoadDone = false;
		CalcMaxLoadingTime();
		AzurWorld.StoryMgr.PreloadStory(storyId, PreloadEndCallback);
		m_StartPreloadTime = Time.time;
	}

	public bool IsLoadDone()
	{
		if (m_StartPreloadTime >= 0f)
		{
			float num = Time.time - m_StartPreloadTime;
			if (num >= m_MaxLoadingTime)
			{
				MJLog.LogError("副本预加载超时了，先不卡loading，已等待{0}秒", num, ELogModule.Dungeon);
				m_IsLoadDone = true;
				return true;
			}
		}
		return m_IsLoadDone;
	}

	public float GetProgress()
	{
		return m_IsLoadDone ? 1 : 0;
	}

	private void PreloadEndCallback(bool isSuccess)
	{
		m_IsLoadDone = true;
	}

	private void CalcMaxLoadingTime()
	{
		float maxLoadingTime = TDGameTable.QueryInt(ConstType.DUNGEON_LOADINGTIME_LIMIT, 6);
		int dungeonID = AzurWorld.DungeonMgr.DungeonID;
		if (dungeonID > 0)
		{
			TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(dungeonID);
			if (data != null && data.loadingTimeLimit > 0)
			{
				maxLoadingTime = data.loadingTimeLimit;
			}
		}
		m_MaxLoadingTime = maxLoadingTime;
	}

	private void OnReset()
	{
		m_IsLoadDone = true;
		m_StartPreloadTime = -1f;
		m_MaxLoadingTime = 6f;
		AzurWorld.StoryMgr.ClearPreloadStory();
	}
}

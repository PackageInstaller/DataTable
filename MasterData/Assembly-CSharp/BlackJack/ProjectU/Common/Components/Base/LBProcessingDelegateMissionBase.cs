using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBProcessingDelegateMissionBase : ILBProcessingDelegateMissionBase
{
	protected ProcessingDelegateMissionInfo m_readOnlyInfo;

	protected ConfigDataDelegateMissionInfo m_configInfo;

	public LBProcessingDelegateMissionBase(ProcessingDelegateMissionInfo _1)
	{
		m_readOnlyInfo = _1;
		m_configInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1.m_id);
	}

	public int _0024uqD()
	{
		return m_readOnlyInfo.m_id;
	}

	public ConfigDataDelegateMissionInfo _0024UqD()
	{
		return m_configInfo;
	}

	public List<int> _0024vqD()
	{
		return m_readOnlyInfo.m_characters;
	}

	public DateTime _0024VqD()
	{
		return m_readOnlyInfo.m_endTime;
	}

	public DateTime _0024wqD()
	{
		return m_readOnlyInfo.m_startTime;
	}

	public int _0024WqD()
	{
		return (int)((_0024VqD().Ticks - _0024wqD().Ticks) / 600000000);
	}

	public int _0024xqD(DateTime _1)
	{
		return (int)((_0024VqD().Ticks - _1.Ticks) / 10000000);
	}

	public bool _0024XqD()
	{
		return m_readOnlyInfo.m_isCompleted;
	}

	public bool _0024ZqD()
	{
		return m_readOnlyInfo.m_isPendingTransformed;
	}

	public int _0024yqD()
	{
		if (m_readOnlyInfo.m_characters.Count > 0)
		{
			return m_readOnlyInfo.m_characters.get_Item(0);
		}
		return 0;
	}

	public DelegateMissionGuildSharedInfo _0024YqD()
	{
		return m_readOnlyInfo.m_guildSharedInfo;
	}

	public DelegateMissionGuildCooperateInfo _0024zqD()
	{
		return m_readOnlyInfo.m_guildCooperateInfo;
	}
}

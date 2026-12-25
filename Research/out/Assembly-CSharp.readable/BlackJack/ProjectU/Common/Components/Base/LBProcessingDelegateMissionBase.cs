using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBProcessingDelegateMissionBase : ILBProcessingDelegateMissionBase
{
	protected ProcessingDelegateMissionInfo m_readOnlyInfo;

	protected ConfigDataDelegateMissionInfo m_configInfo;

	public LBProcessingDelegateMissionBase(ProcessingDelegateMissionInfo p1)
	{
		m_readOnlyInfo = p1;
		m_configInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1.m_id);
	}

	public int _0024wrD()
	{
		return m_readOnlyInfo.m_id;
	}

	public ConfigDataDelegateMissionInfo _0024WrD()
	{
		return m_configInfo;
	}

	public List<int> _0024xrD()
	{
		return m_readOnlyInfo.m_characters;
	}

	public DateTime _0024XrD()
	{
		return m_readOnlyInfo.m_endTime;
	}

	public DateTime _0024yrD()
	{
		return m_readOnlyInfo.m_startTime;
	}

	public int _0024YrD()
	{
		return (int)((_0024XrD().Ticks - _0024yrD().Ticks) / 600000000);
	}

	public int _0024zrD(DateTime p1)
	{
		return (int)((_0024XrD().Ticks - p1.Ticks) / 10000000);
	}

	public bool _0024ZrD()
	{
		return m_readOnlyInfo.m_isCompleted;
	}

	public bool _0024BRD()
	{
		return m_readOnlyInfo.m_isPendingTransformed;
	}

	public int _0024aRD()
	{
		if (m_readOnlyInfo.m_characters.Count > 0)
		{
			return m_readOnlyInfo.m_characters.get_Item(0);
		}
		return 0;
	}

	public DelegateMissionGuildSharedInfo _0024ARD()
	{
		return m_readOnlyInfo.m_guildSharedInfo;
	}

	public DelegateMissionGuildCooperateInfo _0024bRD()
	{
		return m_readOnlyInfo.m_guildCooperateInfo;
	}
}

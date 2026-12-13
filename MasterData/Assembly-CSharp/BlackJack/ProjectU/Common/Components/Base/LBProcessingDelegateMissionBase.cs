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

	public int _0024elD()
	{
		return m_readOnlyInfo.m_id;
	}

	public ConfigDataDelegateMissionInfo _0024ElD()
	{
		return m_configInfo;
	}

	public List<int> _0024flD()
	{
		return m_readOnlyInfo.m_characters;
	}

	public DateTime _0024FlD()
	{
		return m_readOnlyInfo.m_endTime;
	}

	public DateTime _0024glD()
	{
		return m_readOnlyInfo.m_startTime;
	}

	public int _0024GlD()
	{
		return (int)((_0024FlD().Ticks - _0024glD().Ticks) / 600000000);
	}

	public int _0024hlD(DateTime _1)
	{
		return (int)((_0024FlD().Ticks - _1.Ticks) / 10000000);
	}

	public bool _0024HlD()
	{
		return m_readOnlyInfo.m_isCompleted;
	}

	public bool _0024JlD()
	{
		return m_readOnlyInfo.m_isPendingTransformed;
	}

	public int _0024ilD()
	{
		if (m_readOnlyInfo.m_characters.Count > 0)
		{
			return m_readOnlyInfo.m_characters.get_Item(0);
		}
		return 0;
	}

	public DelegateMissionGuildSharedInfo _0024IlD()
	{
		return m_readOnlyInfo.m_guildSharedInfo;
	}

	public DelegateMissionGuildCooperateInfo _0024jlD()
	{
		return m_readOnlyInfo.m_guildCooperateInfo;
	}
}

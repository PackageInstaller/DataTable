using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class RankSubsectionItemPOD : IPOD
{
	public static readonly Func<RankSubsectionItemPOD> FACTORY = () => new RankSubsectionItemPOD();

	public static Func<RankSubsectionItemPOD> DynamicFactory = FACTORY;

	public long score;

	public int percentRank;

	private List<long> m_pids;

	public List<long> pids
	{
		get
		{
			if (m_pids == null)
			{
				m_pids = new List<long>();
			}
			return m_pids;
		}
		private set
		{
			m_pids = value;
		}
	}

	public List<long> unsafe_pids
	{
		get
		{
			return m_pids;
		}
		set
		{
			m_pids = value;
		}
	}

	public RankSubsectionItemPOD()
	{
	}

	public RankSubsectionItemPOD(long score, int percentRank, List<long> pids)
	{
		this.score = score;
		this.percentRank = percentRank;
		m_pids = pids;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(score);
		_out.Write_int(percentRank);
		_out.Write_list_long(m_pids);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		score = _in.Read_long();
		if (_in.HasRemaining())
		{
			percentRank = _in.Read_int();
			if (_in.HasRemaining())
			{
				m_pids = _in.Read_list_long();
			}
		}
	}

	public RankSubsectionItemPOD Clone()
	{
		RankSubsectionItemPOD rankSubsectionItemPOD = DynamicFactory();
		rankSubsectionItemPOD.score = score;
		rankSubsectionItemPOD.percentRank = percentRank;
		if (m_pids != null)
		{
			rankSubsectionItemPOD.m_pids = new List<long>(m_pids);
		}
		return rankSubsectionItemPOD;
	}

	public void Clear()
	{
		score = 0L;
		percentRank = 0;
		m_pids = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RankSubsectionItemPOD [");
		stringBuilder.Append("score=");
		stringBuilder.Append(score);
		stringBuilder.Append(", percentRank=");
		stringBuilder.Append(percentRank);
		stringBuilder.Append(", pids=");
		stringBuilder.Append(ListExtensions.ToString(m_pids));
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class CentralVoteDataPOD : IPOD
{
	public static readonly Func<CentralVoteDataPOD> FACTORY = () => new CentralVoteDataPOD();

	public static Func<CentralVoteDataPOD> DynamicFactory = FACTORY;

	private Dictionary<int, int> m_votes;

	public Dictionary<int, int> votes
	{
		get
		{
			if (m_votes == null)
			{
				m_votes = new Dictionary<int, int>();
			}
			return m_votes;
		}
		private set
		{
			m_votes = value;
		}
	}

	public Dictionary<int, int> unsafe_votes
	{
		get
		{
			return m_votes;
		}
		set
		{
			m_votes = value;
		}
	}

	public CentralVoteDataPOD()
	{
	}

	public CentralVoteDataPOD(Dictionary<int, int> votes)
	{
		m_votes = votes;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_map_int_int(m_votes);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			m_votes = _in.Read_map_int_int();
		}
	}

	public CentralVoteDataPOD Clone()
	{
		CentralVoteDataPOD centralVoteDataPOD = DynamicFactory();
		if (m_votes != null)
		{
			centralVoteDataPOD.m_votes = new Dictionary<int, int>(m_votes);
		}
		return centralVoteDataPOD;
	}

	public void Clear()
	{
		m_votes = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CentralVoteDataPOD [");
		stringBuilder.Append("votes=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_votes));
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

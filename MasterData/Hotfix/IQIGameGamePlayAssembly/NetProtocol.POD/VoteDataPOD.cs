using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class VoteDataPOD : IPOD
{
	public static readonly Func<VoteDataPOD> FACTORY = () => new VoteDataPOD();

	public static Func<VoteDataPOD> DynamicFactory = FACTORY;

	private Dictionary<int, int> m_myVotes;

	public Dictionary<int, int> myVotes
	{
		get
		{
			if (m_myVotes == null)
			{
				m_myVotes = new Dictionary<int, int>();
			}
			return m_myVotes;
		}
		private set
		{
			m_myVotes = value;
		}
	}

	public Dictionary<int, int> unsafe_myVotes
	{
		get
		{
			return m_myVotes;
		}
		set
		{
			m_myVotes = value;
		}
	}

	public VoteDataPOD()
	{
	}

	public VoteDataPOD(Dictionary<int, int> myVotes)
	{
		m_myVotes = myVotes;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_map_int_int(m_myVotes);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			m_myVotes = _in.Read_map_int_int();
		}
	}

	public VoteDataPOD Clone()
	{
		VoteDataPOD voteDataPOD = DynamicFactory();
		if (m_myVotes != null)
		{
			voteDataPOD.m_myVotes = new Dictionary<int, int>(m_myVotes);
		}
		return voteDataPOD;
	}

	public void Clear()
	{
		m_myVotes = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("VoteDataPOD [");
		stringBuilder.Append("myVotes=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_myVotes));
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

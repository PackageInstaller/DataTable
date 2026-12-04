using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class DailyResetPOD : IPOD
{
	public static readonly Func<DailyResetPOD> FACTORY = () => new DailyResetPOD();

	public static Func<DailyResetPOD> DynamicFactory = FACTORY;

	private Dictionary<int, int> m_exchangeRecords;

	public Dictionary<int, int> exchangeRecords
	{
		get
		{
			if (m_exchangeRecords == null)
			{
				m_exchangeRecords = new Dictionary<int, int>();
			}
			return m_exchangeRecords;
		}
		private set
		{
			m_exchangeRecords = value;
		}
	}

	public Dictionary<int, int> unsafe_exchangeRecords
	{
		get
		{
			return m_exchangeRecords;
		}
		set
		{
			m_exchangeRecords = value;
		}
	}

	public DailyResetPOD()
	{
	}

	public DailyResetPOD(Dictionary<int, int> exchangeRecords)
	{
		m_exchangeRecords = exchangeRecords;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_map_int_int(m_exchangeRecords);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			m_exchangeRecords = _in.Read_map_int_int();
		}
	}

	public DailyResetPOD Clone()
	{
		DailyResetPOD dailyResetPOD = DynamicFactory();
		if (m_exchangeRecords != null)
		{
			dailyResetPOD.m_exchangeRecords = new Dictionary<int, int>(m_exchangeRecords);
		}
		return dailyResetPOD;
	}

	public void Clear()
	{
		m_exchangeRecords = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("DailyResetPOD [");
		stringBuilder.Append("exchangeRecords=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_exchangeRecords));
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

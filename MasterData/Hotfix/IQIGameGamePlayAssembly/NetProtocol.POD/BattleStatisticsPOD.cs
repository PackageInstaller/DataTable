using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class BattleStatisticsPOD : IPOD
{
	public static readonly Func<BattleStatisticsPOD> FACTORY = () => new BattleStatisticsPOD();

	public static Func<BattleStatisticsPOD> DynamicFactory = FACTORY;

	private List<BattleStatisticsUnitPOD> m_units;

	private List<int> m_allMonsterTeam;

	public int bossTotalHp;

	public int bossLastHp;

	public List<BattleStatisticsUnitPOD> units
	{
		get
		{
			if (m_units == null)
			{
				m_units = new List<BattleStatisticsUnitPOD>();
			}
			return m_units;
		}
		private set
		{
			m_units = value;
		}
	}

	public List<BattleStatisticsUnitPOD> unsafe_units
	{
		get
		{
			return m_units;
		}
		set
		{
			m_units = value;
		}
	}

	public List<int> allMonsterTeam
	{
		get
		{
			if (m_allMonsterTeam == null)
			{
				m_allMonsterTeam = new List<int>();
			}
			return m_allMonsterTeam;
		}
		private set
		{
			m_allMonsterTeam = value;
		}
	}

	public List<int> unsafe_allMonsterTeam
	{
		get
		{
			return m_allMonsterTeam;
		}
		set
		{
			m_allMonsterTeam = value;
		}
	}

	public BattleStatisticsPOD()
	{
	}

	public BattleStatisticsPOD(List<BattleStatisticsUnitPOD> units, List<int> allMonsterTeam, int bossTotalHp, int bossLastHp)
	{
		m_units = units;
		m_allMonsterTeam = allMonsterTeam;
		this.bossTotalHp = bossTotalHp;
		this.bossLastHp = bossLastHp;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_list_pod(m_units);
		_out.Write_list_int(m_allMonsterTeam);
		_out.Write_int(bossTotalHp);
		_out.Write_int(bossLastHp);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		m_units = _in.Read_list_pod(BattleStatisticsUnitPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		m_allMonsterTeam = _in.Read_list_int();
		if (_in.HasRemaining())
		{
			bossTotalHp = _in.Read_int();
			if (_in.HasRemaining())
			{
				bossLastHp = _in.Read_int();
			}
		}
	}

	public BattleStatisticsPOD Clone()
	{
		BattleStatisticsPOD battleStatisticsPOD = DynamicFactory();
		if (m_units != null)
		{
			battleStatisticsPOD.m_units = m_units.ConvertAll((BattleStatisticsUnitPOD o) => o?.Clone());
		}
		if (m_allMonsterTeam != null)
		{
			battleStatisticsPOD.m_allMonsterTeam = new List<int>(m_allMonsterTeam);
		}
		battleStatisticsPOD.bossTotalHp = bossTotalHp;
		battleStatisticsPOD.bossLastHp = bossLastHp;
		return battleStatisticsPOD;
	}

	public void Clear()
	{
		m_units = null;
		m_allMonsterTeam = null;
		bossTotalHp = 0;
		bossLastHp = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BattleStatisticsPOD [");
		stringBuilder.Append("units=");
		stringBuilder.Append(ListExtensions.ToString(m_units));
		stringBuilder.Append(", allMonsterTeam=");
		stringBuilder.Append(ListExtensions.ToString(m_allMonsterTeam));
		stringBuilder.Append(", bossTotalHp=");
		stringBuilder.Append(bossTotalHp);
		stringBuilder.Append(", bossLastHp=");
		stringBuilder.Append(bossLastHp);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class BattleTeamPOD : IPOD
{
	public static readonly Func<BattleTeamPOD> FACTORY = () => new BattleTeamPOD();

	public static Func<BattleTeamPOD> DynamicFactory = FACTORY;

	public byte teamIndex;

	private List<BattleUnitPOD> m_units;

	public BattleUnitPOD substitute;

	public int monsterTeamID;

	public List<BattleUnitPOD> units
	{
		get
		{
			if (m_units == null)
			{
				m_units = new List<BattleUnitPOD>();
			}
			return m_units;
		}
		private set
		{
			m_units = value;
		}
	}

	public List<BattleUnitPOD> unsafe_units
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

	public BattleTeamPOD()
	{
	}

	public BattleTeamPOD(byte teamIndex, List<BattleUnitPOD> units, BattleUnitPOD substitute, int monsterTeamID)
	{
		this.teamIndex = teamIndex;
		m_units = units;
		this.substitute = substitute;
		this.monsterTeamID = monsterTeamID;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_ubyte(teamIndex);
		_out.Write_list_pod(m_units);
		_out.Write_pod(substitute);
		_out.Write_int(monsterTeamID);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		teamIndex = _in.Read_ubyte();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_units = _in.Read_list_pod(BattleUnitPOD.DynamicFactory);
		if (_in.HasRemaining())
		{
			substitute = _in.Read_pod(BattleUnitPOD.DynamicFactory);
			if (_in.HasRemaining())
			{
				monsterTeamID = _in.Read_int();
			}
		}
	}

	public BattleTeamPOD Clone()
	{
		BattleTeamPOD battleTeamPOD = DynamicFactory();
		battleTeamPOD.teamIndex = teamIndex;
		if (m_units != null)
		{
			battleTeamPOD.m_units = m_units.ConvertAll((BattleUnitPOD o) => o?.Clone());
		}
		if (substitute != null)
		{
			battleTeamPOD.substitute = substitute.Clone();
		}
		battleTeamPOD.monsterTeamID = monsterTeamID;
		return battleTeamPOD;
	}

	public void Clear()
	{
		teamIndex = 0;
		m_units = null;
		substitute = null;
		monsterTeamID = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BattleTeamPOD [");
		stringBuilder.Append("teamIndex=");
		stringBuilder.Append(teamIndex);
		stringBuilder.Append(", units=");
		stringBuilder.Append(ListExtensions.ToString(m_units));
		stringBuilder.Append(", substitute=");
		stringBuilder.Append(substitute);
		stringBuilder.Append(", monsterTeamID=");
		stringBuilder.Append(monsterTeamID);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class BattleTeamViewPOD : IPOD
{
	public static readonly Func<BattleTeamViewPOD> FACTORY = () => new BattleTeamViewPOD();

	public static Func<BattleTeamViewPOD> DynamicFactory = FACTORY;

	public byte teamIndex;

	private List<BattleUnitViewPOD> m_units;

	public BattleUnitPOD substitute;

	public List<BattleUnitViewPOD> units
	{
		get
		{
			if (m_units == null)
			{
				m_units = new List<BattleUnitViewPOD>();
			}
			return m_units;
		}
		private set
		{
			m_units = value;
		}
	}

	public List<BattleUnitViewPOD> unsafe_units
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

	public BattleTeamViewPOD()
	{
	}

	public BattleTeamViewPOD(byte teamIndex, List<BattleUnitViewPOD> units, BattleUnitPOD substitute)
	{
		this.teamIndex = teamIndex;
		m_units = units;
		this.substitute = substitute;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_ubyte(teamIndex);
		_out.Write_list_pod(m_units);
		_out.Write_pod(substitute);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		teamIndex = _in.Read_ubyte();
		if (_in.HasRemaining())
		{
			m_units = _in.Read_list_pod(BattleUnitViewPOD.DynamicFactory);
			if (_in.HasRemaining())
			{
				substitute = _in.Read_pod(BattleUnitPOD.DynamicFactory);
			}
		}
	}

	public BattleTeamViewPOD Clone()
	{
		BattleTeamViewPOD battleTeamViewPOD = DynamicFactory();
		battleTeamViewPOD.teamIndex = teamIndex;
		if (m_units != null)
		{
			battleTeamViewPOD.m_units = m_units.ConvertAll((BattleUnitViewPOD o) => o?.Clone());
		}
		if (substitute != null)
		{
			battleTeamViewPOD.substitute = substitute.Clone();
		}
		return battleTeamViewPOD;
	}

	public void Clear()
	{
		teamIndex = 0;
		m_units = null;
		substitute = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BattleTeamViewPOD [");
		stringBuilder.Append("teamIndex=");
		stringBuilder.Append(teamIndex);
		stringBuilder.Append(", units=");
		stringBuilder.Append(ListExtensions.ToString(m_units));
		stringBuilder.Append(", substitute=");
		stringBuilder.Append(substitute);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

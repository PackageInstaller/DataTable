using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;
using NetProtocol.Enum;

namespace NetProtocol.POD;

public class BattleEnterPOD : IPOD
{
	public static readonly Func<BattleEnterPOD> FACTORY = () => new BattleEnterPOD();

	public static Func<BattleEnterPOD> DynamicFactory = FACTORY;

	public bool isLocal;

	public BattleType battleType;

	public long battleId;

	private List<BattleTeamViewPOD> m_teams;

	public int battleScene;

	public int randomSeed;

	public BattleUnitViewPOD subsitute;

	public int maxRound;

	public int successId;

	public int monsterTeamGroup;

	public BattleTeamId strikeTeam;

	public List<BattleTeamViewPOD> teams
	{
		get
		{
			if (m_teams == null)
			{
				m_teams = new List<BattleTeamViewPOD>();
			}
			return m_teams;
		}
		private set
		{
			m_teams = value;
		}
	}

	public List<BattleTeamViewPOD> unsafe_teams
	{
		get
		{
			return m_teams;
		}
		set
		{
			m_teams = value;
		}
	}

	public BattleEnterPOD()
	{
	}

	public BattleEnterPOD(bool isLocal, BattleType battleType, long battleId, List<BattleTeamViewPOD> teams, int battleScene, int randomSeed, BattleUnitViewPOD subsitute, int maxRound, int successId, int monsterTeamGroup, BattleTeamId strikeTeam)
	{
		this.isLocal = isLocal;
		this.battleType = battleType;
		this.battleId = battleId;
		m_teams = teams;
		this.battleScene = battleScene;
		this.randomSeed = randomSeed;
		this.subsitute = subsitute;
		this.maxRound = maxRound;
		this.successId = successId;
		this.monsterTeamGroup = monsterTeamGroup;
		this.strikeTeam = strikeTeam;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_boolean(isLocal);
		_out.Write_byte((sbyte)battleType);
		_out.Write_long(battleId);
		_out.Write_list_pod(m_teams);
		_out.Write_int(battleScene);
		_out.Write_int(randomSeed);
		_out.Write_pod(subsitute);
		_out.Write_int(maxRound);
		_out.Write_int(successId);
		_out.Write_int(monsterTeamGroup);
		_out.Write_byte((sbyte)strikeTeam);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		isLocal = _in.Read_boolean();
		if (!_in.HasRemaining())
		{
			return;
		}
		battleType = (BattleType)_in.Read_byte();
		if (!_in.HasRemaining())
		{
			return;
		}
		battleId = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_teams = _in.Read_list_pod(BattleTeamViewPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		battleScene = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		randomSeed = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		subsitute = _in.Read_pod(BattleUnitViewPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		maxRound = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		successId = _in.Read_int();
		if (_in.HasRemaining())
		{
			monsterTeamGroup = _in.Read_int();
			if (_in.HasRemaining())
			{
				strikeTeam = (BattleTeamId)_in.Read_byte();
			}
		}
	}

	public BattleEnterPOD Clone()
	{
		BattleEnterPOD battleEnterPOD = DynamicFactory();
		battleEnterPOD.isLocal = isLocal;
		battleEnterPOD.battleType = battleType;
		battleEnterPOD.battleId = battleId;
		if (m_teams != null)
		{
			battleEnterPOD.m_teams = m_teams.ConvertAll((BattleTeamViewPOD o) => o?.Clone());
		}
		battleEnterPOD.battleScene = battleScene;
		battleEnterPOD.randomSeed = randomSeed;
		if (subsitute != null)
		{
			battleEnterPOD.subsitute = subsitute.Clone();
		}
		battleEnterPOD.maxRound = maxRound;
		battleEnterPOD.successId = successId;
		battleEnterPOD.monsterTeamGroup = monsterTeamGroup;
		battleEnterPOD.strikeTeam = strikeTeam;
		return battleEnterPOD;
	}

	public void Clear()
	{
		isLocal = false;
		battleType = BattleType.Fake;
		battleId = 0L;
		m_teams = null;
		battleScene = 0;
		randomSeed = 0;
		subsitute = null;
		maxRound = 0;
		successId = 0;
		monsterTeamGroup = 0;
		strikeTeam = BattleTeamId.Red;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BattleEnterPOD [");
		stringBuilder.Append("isLocal=");
		stringBuilder.Append(isLocal);
		stringBuilder.Append(", battleType=");
		stringBuilder.Append(battleType);
		stringBuilder.Append(", battleId=");
		stringBuilder.Append(battleId);
		stringBuilder.Append(", teams=");
		stringBuilder.Append(ListExtensions.ToString(m_teams));
		stringBuilder.Append(", battleScene=");
		stringBuilder.Append(battleScene);
		stringBuilder.Append(", randomSeed=");
		stringBuilder.Append(randomSeed);
		stringBuilder.Append(", subsitute=");
		stringBuilder.Append(subsitute);
		stringBuilder.Append(", maxRound=");
		stringBuilder.Append(maxRound);
		stringBuilder.Append(", successId=");
		stringBuilder.Append(successId);
		stringBuilder.Append(", monsterTeamGroup=");
		stringBuilder.Append(monsterTeamGroup);
		stringBuilder.Append(", strikeTeam=");
		stringBuilder.Append(strikeTeam);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

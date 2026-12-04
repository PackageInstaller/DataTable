using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;
using NetProtocol.Enum;

namespace NetProtocol.POD;

public class CreateBattlePOD : IPOD
{
	public static readonly Func<CreateBattlePOD> FACTORY = () => new CreateBattlePOD();

	public static Func<CreateBattlePOD> DynamicFactory = FACTORY;

	public bool isLocal;

	public bool initAttrbute;

	public BattleType battleType;

	public long id;

	public int randomSeed;

	public long hostPlayerId;

	public BattleTeamId strikeTeam;

	private List<BattleTeamPOD> m_redTeams;

	private List<BattleTeamPOD> m_blueTeams;

	public int battleScene;

	public int levelCid;

	private List<long> m_allPlayers;

	public int maxRound;

	public int successId;

	public int monsterTeamGroupCid;

	public List<BattleTeamPOD> redTeams
	{
		get
		{
			if (m_redTeams == null)
			{
				m_redTeams = new List<BattleTeamPOD>();
			}
			return m_redTeams;
		}
		private set
		{
			m_redTeams = value;
		}
	}

	public List<BattleTeamPOD> unsafe_redTeams
	{
		get
		{
			return m_redTeams;
		}
		set
		{
			m_redTeams = value;
		}
	}

	public List<BattleTeamPOD> blueTeams
	{
		get
		{
			if (m_blueTeams == null)
			{
				m_blueTeams = new List<BattleTeamPOD>();
			}
			return m_blueTeams;
		}
		private set
		{
			m_blueTeams = value;
		}
	}

	public List<BattleTeamPOD> unsafe_blueTeams
	{
		get
		{
			return m_blueTeams;
		}
		set
		{
			m_blueTeams = value;
		}
	}

	public List<long> allPlayers
	{
		get
		{
			if (m_allPlayers == null)
			{
				m_allPlayers = new List<long>();
			}
			return m_allPlayers;
		}
		private set
		{
			m_allPlayers = value;
		}
	}

	public List<long> unsafe_allPlayers
	{
		get
		{
			return m_allPlayers;
		}
		set
		{
			m_allPlayers = value;
		}
	}

	public CreateBattlePOD()
	{
	}

	public CreateBattlePOD(bool isLocal, bool initAttrbute, BattleType battleType, long id, int randomSeed, long hostPlayerId, BattleTeamId strikeTeam, List<BattleTeamPOD> redTeams, List<BattleTeamPOD> blueTeams, int battleScene, int levelCid, List<long> allPlayers, int maxRound, int successId, int monsterTeamGroupCid)
	{
		this.isLocal = isLocal;
		this.initAttrbute = initAttrbute;
		this.battleType = battleType;
		this.id = id;
		this.randomSeed = randomSeed;
		this.hostPlayerId = hostPlayerId;
		this.strikeTeam = strikeTeam;
		m_redTeams = redTeams;
		m_blueTeams = blueTeams;
		this.battleScene = battleScene;
		this.levelCid = levelCid;
		m_allPlayers = allPlayers;
		this.maxRound = maxRound;
		this.successId = successId;
		this.monsterTeamGroupCid = monsterTeamGroupCid;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_boolean(isLocal);
		_out.Write_boolean(initAttrbute);
		_out.Write_byte((sbyte)battleType);
		_out.Write_long(id);
		_out.Write_int(randomSeed);
		_out.Write_long(hostPlayerId);
		_out.Write_byte((sbyte)strikeTeam);
		_out.Write_list_pod(m_redTeams);
		_out.Write_list_pod(m_blueTeams);
		_out.Write_int(battleScene);
		_out.Write_int(levelCid);
		_out.Write_list_long(m_allPlayers);
		_out.Write_int(maxRound);
		_out.Write_int(successId);
		_out.Write_int(monsterTeamGroupCid);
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
		initAttrbute = _in.Read_boolean();
		if (!_in.HasRemaining())
		{
			return;
		}
		battleType = (BattleType)_in.Read_byte();
		if (!_in.HasRemaining())
		{
			return;
		}
		id = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		randomSeed = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		hostPlayerId = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		strikeTeam = (BattleTeamId)_in.Read_byte();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_redTeams = _in.Read_list_pod(BattleTeamPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		m_blueTeams = _in.Read_list_pod(BattleTeamPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		battleScene = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		levelCid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_allPlayers = _in.Read_list_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		maxRound = _in.Read_int();
		if (_in.HasRemaining())
		{
			successId = _in.Read_int();
			if (_in.HasRemaining())
			{
				monsterTeamGroupCid = _in.Read_int();
			}
		}
	}

	public CreateBattlePOD Clone()
	{
		CreateBattlePOD createBattlePOD = DynamicFactory();
		createBattlePOD.isLocal = isLocal;
		createBattlePOD.initAttrbute = initAttrbute;
		createBattlePOD.battleType = battleType;
		createBattlePOD.id = id;
		createBattlePOD.randomSeed = randomSeed;
		createBattlePOD.hostPlayerId = hostPlayerId;
		createBattlePOD.strikeTeam = strikeTeam;
		if (m_redTeams != null)
		{
			createBattlePOD.m_redTeams = m_redTeams.ConvertAll((BattleTeamPOD o) => o?.Clone());
		}
		if (m_blueTeams != null)
		{
			createBattlePOD.m_blueTeams = m_blueTeams.ConvertAll((BattleTeamPOD o) => o?.Clone());
		}
		createBattlePOD.battleScene = battleScene;
		createBattlePOD.levelCid = levelCid;
		if (m_allPlayers != null)
		{
			createBattlePOD.m_allPlayers = new List<long>(m_allPlayers);
		}
		createBattlePOD.maxRound = maxRound;
		createBattlePOD.successId = successId;
		createBattlePOD.monsterTeamGroupCid = monsterTeamGroupCid;
		return createBattlePOD;
	}

	public void Clear()
	{
		isLocal = false;
		initAttrbute = false;
		battleType = BattleType.Fake;
		id = 0L;
		randomSeed = 0;
		hostPlayerId = 0L;
		strikeTeam = BattleTeamId.Red;
		m_redTeams = null;
		m_blueTeams = null;
		battleScene = 0;
		levelCid = 0;
		m_allPlayers = null;
		maxRound = 0;
		successId = 0;
		monsterTeamGroupCid = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CreateBattlePOD [");
		stringBuilder.Append("isLocal=");
		stringBuilder.Append(isLocal);
		stringBuilder.Append(", initAttrbute=");
		stringBuilder.Append(initAttrbute);
		stringBuilder.Append(", battleType=");
		stringBuilder.Append(battleType);
		stringBuilder.Append(", id=");
		stringBuilder.Append(id);
		stringBuilder.Append(", randomSeed=");
		stringBuilder.Append(randomSeed);
		stringBuilder.Append(", hostPlayerId=");
		stringBuilder.Append(hostPlayerId);
		stringBuilder.Append(", strikeTeam=");
		stringBuilder.Append(strikeTeam);
		stringBuilder.Append(", redTeams=");
		stringBuilder.Append(ListExtensions.ToString(m_redTeams));
		stringBuilder.Append(", blueTeams=");
		stringBuilder.Append(ListExtensions.ToString(m_blueTeams));
		stringBuilder.Append(", battleScene=");
		stringBuilder.Append(battleScene);
		stringBuilder.Append(", levelCid=");
		stringBuilder.Append(levelCid);
		stringBuilder.Append(", allPlayers=");
		stringBuilder.Append(ListExtensions.ToString(m_allPlayers));
		stringBuilder.Append(", maxRound=");
		stringBuilder.Append(maxRound);
		stringBuilder.Append(", successId=");
		stringBuilder.Append(successId);
		stringBuilder.Append(", monsterTeamGroupCid=");
		stringBuilder.Append(monsterTeamGroupCid);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

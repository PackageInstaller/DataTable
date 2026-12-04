using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;
using NetProtocol.Enum;

namespace NetProtocol.POD;

public class LogicPlayerPOD : IPOD
{
	public static readonly Func<LogicPlayerPOD> FACTORY = () => new LogicPlayerPOD();

	public static Func<LogicPlayerPOD> DynamicFactory = FACTORY;

	public string token;

	public string gameServerId;

	public ConnectLogicReason reason;

	public long pid;

	public string name;

	public int level;

	public int exp;

	public int avatar;

	public int avatarFrame;

	private Dictionary<int, int> m_playerParams;

	private Dictionary<int, int> m_basicItems;

	private List<ItemPOD> m_items;

	private Dictionary<int, long> m_itemCdInfo;

	private Dictionary<int, int> m_itemDebts;

	private List<HeroPOD> m_heroes;

	public FormationPOD formation;

	public GameEnterLevelPOD enterLevelPOD;

	public GameEnterBattlePOD enterBattlePOD;

	private List<QuestPOD> m_currentQuests;

	private Dictionary<int, int> m_committedQuests;

	private List<int> m_givenUpQuests;

	private List<int> m_trackQuestCids;

	public long quickBarItemId;

	private List<PetPOD> m_pets;

	public int mainCityHour;

	private List<int> m_functionTypeList;

	public int registerTime;

	public Dictionary<int, int> playerParams
	{
		get
		{
			if (m_playerParams == null)
			{
				m_playerParams = new Dictionary<int, int>();
			}
			return m_playerParams;
		}
		private set
		{
			m_playerParams = value;
		}
	}

	public Dictionary<int, int> unsafe_playerParams
	{
		get
		{
			return m_playerParams;
		}
		set
		{
			m_playerParams = value;
		}
	}

	public Dictionary<int, int> basicItems
	{
		get
		{
			if (m_basicItems == null)
			{
				m_basicItems = new Dictionary<int, int>();
			}
			return m_basicItems;
		}
		private set
		{
			m_basicItems = value;
		}
	}

	public Dictionary<int, int> unsafe_basicItems
	{
		get
		{
			return m_basicItems;
		}
		set
		{
			m_basicItems = value;
		}
	}

	public List<ItemPOD> items
	{
		get
		{
			if (m_items == null)
			{
				m_items = new List<ItemPOD>();
			}
			return m_items;
		}
		private set
		{
			m_items = value;
		}
	}

	public List<ItemPOD> unsafe_items
	{
		get
		{
			return m_items;
		}
		set
		{
			m_items = value;
		}
	}

	public Dictionary<int, long> itemCdInfo
	{
		get
		{
			if (m_itemCdInfo == null)
			{
				m_itemCdInfo = new Dictionary<int, long>();
			}
			return m_itemCdInfo;
		}
		private set
		{
			m_itemCdInfo = value;
		}
	}

	public Dictionary<int, long> unsafe_itemCdInfo
	{
		get
		{
			return m_itemCdInfo;
		}
		set
		{
			m_itemCdInfo = value;
		}
	}

	public Dictionary<int, int> itemDebts
	{
		get
		{
			if (m_itemDebts == null)
			{
				m_itemDebts = new Dictionary<int, int>();
			}
			return m_itemDebts;
		}
		private set
		{
			m_itemDebts = value;
		}
	}

	public Dictionary<int, int> unsafe_itemDebts
	{
		get
		{
			return m_itemDebts;
		}
		set
		{
			m_itemDebts = value;
		}
	}

	public List<HeroPOD> heroes
	{
		get
		{
			if (m_heroes == null)
			{
				m_heroes = new List<HeroPOD>();
			}
			return m_heroes;
		}
		private set
		{
			m_heroes = value;
		}
	}

	public List<HeroPOD> unsafe_heroes
	{
		get
		{
			return m_heroes;
		}
		set
		{
			m_heroes = value;
		}
	}

	public List<QuestPOD> currentQuests
	{
		get
		{
			if (m_currentQuests == null)
			{
				m_currentQuests = new List<QuestPOD>();
			}
			return m_currentQuests;
		}
		private set
		{
			m_currentQuests = value;
		}
	}

	public List<QuestPOD> unsafe_currentQuests
	{
		get
		{
			return m_currentQuests;
		}
		set
		{
			m_currentQuests = value;
		}
	}

	public Dictionary<int, int> committedQuests
	{
		get
		{
			if (m_committedQuests == null)
			{
				m_committedQuests = new Dictionary<int, int>();
			}
			return m_committedQuests;
		}
		private set
		{
			m_committedQuests = value;
		}
	}

	public Dictionary<int, int> unsafe_committedQuests
	{
		get
		{
			return m_committedQuests;
		}
		set
		{
			m_committedQuests = value;
		}
	}

	public List<int> givenUpQuests
	{
		get
		{
			if (m_givenUpQuests == null)
			{
				m_givenUpQuests = new List<int>();
			}
			return m_givenUpQuests;
		}
		private set
		{
			m_givenUpQuests = value;
		}
	}

	public List<int> unsafe_givenUpQuests
	{
		get
		{
			return m_givenUpQuests;
		}
		set
		{
			m_givenUpQuests = value;
		}
	}

	public List<int> trackQuestCids
	{
		get
		{
			if (m_trackQuestCids == null)
			{
				m_trackQuestCids = new List<int>();
			}
			return m_trackQuestCids;
		}
		private set
		{
			m_trackQuestCids = value;
		}
	}

	public List<int> unsafe_trackQuestCids
	{
		get
		{
			return m_trackQuestCids;
		}
		set
		{
			m_trackQuestCids = value;
		}
	}

	public List<PetPOD> pets
	{
		get
		{
			if (m_pets == null)
			{
				m_pets = new List<PetPOD>();
			}
			return m_pets;
		}
		private set
		{
			m_pets = value;
		}
	}

	public List<PetPOD> unsafe_pets
	{
		get
		{
			return m_pets;
		}
		set
		{
			m_pets = value;
		}
	}

	public List<int> functionTypeList
	{
		get
		{
			if (m_functionTypeList == null)
			{
				m_functionTypeList = new List<int>();
			}
			return m_functionTypeList;
		}
		private set
		{
			m_functionTypeList = value;
		}
	}

	public List<int> unsafe_functionTypeList
	{
		get
		{
			return m_functionTypeList;
		}
		set
		{
			m_functionTypeList = value;
		}
	}

	public LogicPlayerPOD()
	{
	}

	public LogicPlayerPOD(string token, string gameServerId, ConnectLogicReason reason, long pid, string name, int level, int exp, int avatar, int avatarFrame, Dictionary<int, int> playerParams, Dictionary<int, int> basicItems, List<ItemPOD> items, Dictionary<int, long> itemCdInfo, Dictionary<int, int> itemDebts, List<HeroPOD> heroes, FormationPOD formation, GameEnterLevelPOD enterLevelPOD, GameEnterBattlePOD enterBattlePOD, List<QuestPOD> currentQuests, Dictionary<int, int> committedQuests, List<int> givenUpQuests, List<int> trackQuestCids, long quickBarItemId, List<PetPOD> pets, int mainCityHour, List<int> functionTypeList, int registerTime)
	{
		this.token = token;
		this.gameServerId = gameServerId;
		this.reason = reason;
		this.pid = pid;
		this.name = name;
		this.level = level;
		this.exp = exp;
		this.avatar = avatar;
		this.avatarFrame = avatarFrame;
		m_playerParams = playerParams;
		m_basicItems = basicItems;
		m_items = items;
		m_itemCdInfo = itemCdInfo;
		m_itemDebts = itemDebts;
		m_heroes = heroes;
		this.formation = formation;
		this.enterLevelPOD = enterLevelPOD;
		this.enterBattlePOD = enterBattlePOD;
		m_currentQuests = currentQuests;
		m_committedQuests = committedQuests;
		m_givenUpQuests = givenUpQuests;
		m_trackQuestCids = trackQuestCids;
		this.quickBarItemId = quickBarItemId;
		m_pets = pets;
		this.mainCityHour = mainCityHour;
		m_functionTypeList = functionTypeList;
		this.registerTime = registerTime;
	}

	public void Serial(SOutputStream _out)
	{
		if (token != null)
		{
			_out.WriteByte(1);
			_out.Write_string(token);
		}
		if (gameServerId != null)
		{
			_out.WriteByte(2);
			_out.Write_string(gameServerId);
		}
		if (reason != ConnectLogicReason.None)
		{
			_out.WriteByte(3);
			_out.Write_byte((sbyte)reason);
		}
		if (pid != 0L)
		{
			_out.WriteByte(4);
			_out.Write_long(pid);
		}
		if (name != null)
		{
			_out.WriteByte(5);
			_out.Write_string(name);
		}
		if (level != 0)
		{
			_out.WriteByte(6);
			_out.Write_int(level);
		}
		if (exp != 0)
		{
			_out.WriteByte(7);
			_out.Write_int(exp);
		}
		if (avatar != 0)
		{
			_out.WriteByte(8);
			_out.Write_int(avatar);
		}
		if (avatarFrame != 0)
		{
			_out.WriteByte(9);
			_out.Write_int(avatarFrame);
		}
		if (m_playerParams != null)
		{
			_out.WriteByte(10);
			_out.Write_map_int_int(m_playerParams);
		}
		if (m_basicItems != null)
		{
			_out.WriteByte(11);
			_out.Write_map_int_int(m_basicItems);
		}
		if (m_items != null)
		{
			_out.WriteByte(12);
			_out.Write_list_pod(m_items);
		}
		if (m_itemCdInfo != null)
		{
			_out.WriteByte(13);
			_out.Write_map_int_long(m_itemCdInfo);
		}
		if (m_itemDebts != null)
		{
			_out.WriteByte(14);
			_out.Write_map_int_int(m_itemDebts);
		}
		if (m_heroes != null)
		{
			_out.WriteByte(15);
			_out.Write_list_pod(m_heroes);
		}
		if (formation != null)
		{
			_out.WriteByte(16);
			_out.Write_pod(formation);
		}
		if (enterLevelPOD != null)
		{
			_out.WriteByte(17);
			_out.Write_pod(enterLevelPOD);
		}
		if (enterBattlePOD != null)
		{
			_out.WriteByte(18);
			_out.Write_pod(enterBattlePOD);
		}
		if (m_currentQuests != null)
		{
			_out.WriteByte(19);
			_out.Write_list_pod(m_currentQuests);
		}
		if (m_committedQuests != null)
		{
			_out.WriteByte(20);
			_out.Write_map_int_int(m_committedQuests);
		}
		if (m_givenUpQuests != null)
		{
			_out.WriteByte(21);
			_out.Write_list_int(m_givenUpQuests);
		}
		if (m_trackQuestCids != null)
		{
			_out.WriteByte(22);
			_out.Write_list_int(m_trackQuestCids);
		}
		if (quickBarItemId != 0L)
		{
			_out.WriteByte(23);
			_out.Write_long(quickBarItemId);
		}
		if (m_pets != null)
		{
			_out.WriteByte(24);
			_out.Write_list_pod(m_pets);
		}
		if (mainCityHour != 0)
		{
			_out.WriteByte(26);
			_out.Write_int(mainCityHour);
		}
		if (m_functionTypeList != null)
		{
			_out.WriteByte(27);
			_out.Write_list_int(m_functionTypeList);
		}
		if (registerTime != 0)
		{
			_out.WriteByte(28);
			_out.Write_int(registerTime);
		}
	}

	public void UnSerial(SInputStream _in)
	{
		while (_in.HasRemaining())
		{
			switch ((int)_in.ReadByte())
			{
			case 1:
				token = _in.Read_string();
				break;
			case 2:
				gameServerId = _in.Read_string();
				break;
			case 3:
				reason = (ConnectLogicReason)_in.Read_byte();
				break;
			case 4:
				pid = _in.Read_long();
				break;
			case 5:
				name = _in.Read_string();
				break;
			case 6:
				level = _in.Read_int();
				break;
			case 7:
				exp = _in.Read_int();
				break;
			case 8:
				avatar = _in.Read_int();
				break;
			case 9:
				avatarFrame = _in.Read_int();
				break;
			case 10:
				m_playerParams = _in.Read_map_int_int();
				break;
			case 11:
				m_basicItems = _in.Read_map_int_int();
				break;
			case 12:
				m_items = _in.Read_list_pod(ItemPOD.DynamicFactory);
				break;
			case 13:
				m_itemCdInfo = _in.Read_map_int_long();
				break;
			case 14:
				m_itemDebts = _in.Read_map_int_int();
				break;
			case 15:
				m_heroes = _in.Read_list_pod(HeroPOD.DynamicFactory);
				break;
			case 16:
				formation = _in.Read_pod(FormationPOD.DynamicFactory);
				break;
			case 17:
				enterLevelPOD = _in.Read_pod(GameEnterLevelPOD.DynamicFactory);
				break;
			case 18:
				enterBattlePOD = _in.Read_pod(GameEnterBattlePOD.DynamicFactory);
				break;
			case 19:
				m_currentQuests = _in.Read_list_pod(QuestPOD.DynamicFactory);
				break;
			case 20:
				m_committedQuests = _in.Read_map_int_int();
				break;
			case 21:
				m_givenUpQuests = _in.Read_list_int();
				break;
			case 22:
				m_trackQuestCids = _in.Read_list_int();
				break;
			case 23:
				quickBarItemId = _in.Read_long();
				break;
			case 24:
				m_pets = _in.Read_list_pod(PetPOD.DynamicFactory);
				break;
			case 26:
				mainCityHour = _in.Read_int();
				break;
			case 27:
				m_functionTypeList = _in.Read_list_int();
				break;
			case 28:
				registerTime = _in.Read_int();
				break;
			default:
				_in.SkipBinary();
				break;
			}
		}
	}

	public LogicPlayerPOD Clone()
	{
		LogicPlayerPOD logicPlayerPOD = DynamicFactory();
		logicPlayerPOD.token = token;
		logicPlayerPOD.gameServerId = gameServerId;
		logicPlayerPOD.reason = reason;
		logicPlayerPOD.pid = pid;
		logicPlayerPOD.name = name;
		logicPlayerPOD.level = level;
		logicPlayerPOD.exp = exp;
		logicPlayerPOD.avatar = avatar;
		logicPlayerPOD.avatarFrame = avatarFrame;
		if (m_playerParams != null)
		{
			logicPlayerPOD.m_playerParams = new Dictionary<int, int>(m_playerParams);
		}
		if (m_basicItems != null)
		{
			logicPlayerPOD.m_basicItems = new Dictionary<int, int>(m_basicItems);
		}
		if (m_items != null)
		{
			logicPlayerPOD.m_items = m_items.ConvertAll((ItemPOD o) => o?.Clone());
		}
		if (m_itemCdInfo != null)
		{
			logicPlayerPOD.m_itemCdInfo = new Dictionary<int, long>(m_itemCdInfo);
		}
		if (m_itemDebts != null)
		{
			logicPlayerPOD.m_itemDebts = new Dictionary<int, int>(m_itemDebts);
		}
		if (m_heroes != null)
		{
			logicPlayerPOD.m_heroes = m_heroes.ConvertAll((HeroPOD o) => o?.Clone());
		}
		if (formation != null)
		{
			logicPlayerPOD.formation = formation.Clone();
		}
		if (enterLevelPOD != null)
		{
			logicPlayerPOD.enterLevelPOD = enterLevelPOD.Clone();
		}
		if (enterBattlePOD != null)
		{
			logicPlayerPOD.enterBattlePOD = enterBattlePOD.Clone();
		}
		if (m_currentQuests != null)
		{
			logicPlayerPOD.m_currentQuests = m_currentQuests.ConvertAll((QuestPOD o) => o?.Clone());
		}
		if (m_committedQuests != null)
		{
			logicPlayerPOD.m_committedQuests = new Dictionary<int, int>(m_committedQuests);
		}
		if (m_givenUpQuests != null)
		{
			logicPlayerPOD.m_givenUpQuests = new List<int>(m_givenUpQuests);
		}
		if (m_trackQuestCids != null)
		{
			logicPlayerPOD.m_trackQuestCids = new List<int>(m_trackQuestCids);
		}
		logicPlayerPOD.quickBarItemId = quickBarItemId;
		if (m_pets != null)
		{
			logicPlayerPOD.m_pets = m_pets.ConvertAll((PetPOD o) => o?.Clone());
		}
		logicPlayerPOD.mainCityHour = mainCityHour;
		if (m_functionTypeList != null)
		{
			logicPlayerPOD.m_functionTypeList = new List<int>(m_functionTypeList);
		}
		logicPlayerPOD.registerTime = registerTime;
		return logicPlayerPOD;
	}

	public void Clear()
	{
		token = null;
		gameServerId = null;
		reason = ConnectLogicReason.None;
		pid = 0L;
		name = null;
		level = 0;
		exp = 0;
		avatar = 0;
		avatarFrame = 0;
		m_playerParams = null;
		m_basicItems = null;
		m_items = null;
		m_itemCdInfo = null;
		m_itemDebts = null;
		m_heroes = null;
		formation = null;
		enterLevelPOD = null;
		enterBattlePOD = null;
		m_currentQuests = null;
		m_committedQuests = null;
		m_givenUpQuests = null;
		m_trackQuestCids = null;
		quickBarItemId = 0L;
		m_pets = null;
		mainCityHour = 0;
		m_functionTypeList = null;
		registerTime = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LogicPlayerPOD [");
		stringBuilder.Append("token=");
		stringBuilder.Append(token);
		stringBuilder.Append(", gameServerId=");
		stringBuilder.Append(gameServerId);
		stringBuilder.Append(", reason=");
		stringBuilder.Append(reason);
		stringBuilder.Append(", pid=");
		stringBuilder.Append(pid);
		stringBuilder.Append(", name=");
		stringBuilder.Append(name);
		stringBuilder.Append(", level=");
		stringBuilder.Append(level);
		stringBuilder.Append(", exp=");
		stringBuilder.Append(exp);
		stringBuilder.Append(", avatar=");
		stringBuilder.Append(avatar);
		stringBuilder.Append(", avatarFrame=");
		stringBuilder.Append(avatarFrame);
		stringBuilder.Append(", playerParams=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_playerParams));
		stringBuilder.Append(", basicItems=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_basicItems));
		stringBuilder.Append(", items=");
		stringBuilder.Append(ListExtensions.ToString(m_items));
		stringBuilder.Append(", itemCdInfo=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_itemCdInfo));
		stringBuilder.Append(", itemDebts=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_itemDebts));
		stringBuilder.Append(", heroes=");
		stringBuilder.Append(ListExtensions.ToString(m_heroes));
		stringBuilder.Append(", formation=");
		stringBuilder.Append(formation);
		stringBuilder.Append(", enterLevelPOD=");
		stringBuilder.Append(enterLevelPOD);
		stringBuilder.Append(", enterBattlePOD=");
		stringBuilder.Append(enterBattlePOD);
		stringBuilder.Append(", currentQuests=");
		stringBuilder.Append(ListExtensions.ToString(m_currentQuests));
		stringBuilder.Append(", committedQuests=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_committedQuests));
		stringBuilder.Append(", givenUpQuests=");
		stringBuilder.Append(ListExtensions.ToString(m_givenUpQuests));
		stringBuilder.Append(", trackQuestCids=");
		stringBuilder.Append(ListExtensions.ToString(m_trackQuestCids));
		stringBuilder.Append(", quickBarItemId=");
		stringBuilder.Append(quickBarItemId);
		stringBuilder.Append(", pets=");
		stringBuilder.Append(ListExtensions.ToString(m_pets));
		stringBuilder.Append(", mainCityHour=");
		stringBuilder.Append(mainCityHour);
		stringBuilder.Append(", functionTypeList=");
		stringBuilder.Append(ListExtensions.ToString(m_functionTypeList));
		stringBuilder.Append(", registerTime=");
		stringBuilder.Append(registerTime);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

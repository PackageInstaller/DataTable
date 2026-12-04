using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;
using NetProtocol.Enum;

namespace NetProtocol.POD;

public class DataSyncEventPOD : IPOD
{
	public static readonly Func<DataSyncEventPOD> FACTORY = () => new DataSyncEventPOD();

	public static Func<DataSyncEventPOD> DynamicFactory = FACTORY;

	public string gameServerId;

	public string logicServerId;

	public DataSyncType type;

	public long pid;

	public long levelId;

	private List<ItemPOD> m_items;

	private List<CostItemPOD> m_costItems;

	private List<HeroPOD> m_heroes;

	public FormationPOD formation;

	public UpdatePlayerInfoPOD playerUpdates;

	private List<QuestPOD> m_quests;

	public int reason;

	public int reasonArg;

	private List<int> m_intParams;

	private List<long> m_longParams;

	private Dictionary<int, int> m_dicParams;

	private Dictionary<int, long> m_dicIntLongParams;

	public PetPOD pet;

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

	public List<CostItemPOD> costItems
	{
		get
		{
			if (m_costItems == null)
			{
				m_costItems = new List<CostItemPOD>();
			}
			return m_costItems;
		}
		private set
		{
			m_costItems = value;
		}
	}

	public List<CostItemPOD> unsafe_costItems
	{
		get
		{
			return m_costItems;
		}
		set
		{
			m_costItems = value;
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

	public List<QuestPOD> quests
	{
		get
		{
			if (m_quests == null)
			{
				m_quests = new List<QuestPOD>();
			}
			return m_quests;
		}
		private set
		{
			m_quests = value;
		}
	}

	public List<QuestPOD> unsafe_quests
	{
		get
		{
			return m_quests;
		}
		set
		{
			m_quests = value;
		}
	}

	public List<int> intParams
	{
		get
		{
			if (m_intParams == null)
			{
				m_intParams = new List<int>();
			}
			return m_intParams;
		}
		private set
		{
			m_intParams = value;
		}
	}

	public List<int> unsafe_intParams
	{
		get
		{
			return m_intParams;
		}
		set
		{
			m_intParams = value;
		}
	}

	public List<long> longParams
	{
		get
		{
			if (m_longParams == null)
			{
				m_longParams = new List<long>();
			}
			return m_longParams;
		}
		private set
		{
			m_longParams = value;
		}
	}

	public List<long> unsafe_longParams
	{
		get
		{
			return m_longParams;
		}
		set
		{
			m_longParams = value;
		}
	}

	public Dictionary<int, int> dicParams
	{
		get
		{
			if (m_dicParams == null)
			{
				m_dicParams = new Dictionary<int, int>();
			}
			return m_dicParams;
		}
		private set
		{
			m_dicParams = value;
		}
	}

	public Dictionary<int, int> unsafe_dicParams
	{
		get
		{
			return m_dicParams;
		}
		set
		{
			m_dicParams = value;
		}
	}

	public Dictionary<int, long> dicIntLongParams
	{
		get
		{
			if (m_dicIntLongParams == null)
			{
				m_dicIntLongParams = new Dictionary<int, long>();
			}
			return m_dicIntLongParams;
		}
		private set
		{
			m_dicIntLongParams = value;
		}
	}

	public Dictionary<int, long> unsafe_dicIntLongParams
	{
		get
		{
			return m_dicIntLongParams;
		}
		set
		{
			m_dicIntLongParams = value;
		}
	}

	public DataSyncEventPOD()
	{
	}

	public DataSyncEventPOD(string gameServerId, string logicServerId, DataSyncType type, long pid, long levelId, List<ItemPOD> items, List<CostItemPOD> costItems, List<HeroPOD> heroes, FormationPOD formation, UpdatePlayerInfoPOD playerUpdates, List<QuestPOD> quests, int reason, int reasonArg, List<int> intParams, List<long> longParams, Dictionary<int, int> dicParams, Dictionary<int, long> dicIntLongParams, PetPOD pet)
	{
		this.gameServerId = gameServerId;
		this.logicServerId = logicServerId;
		this.type = type;
		this.pid = pid;
		this.levelId = levelId;
		m_items = items;
		m_costItems = costItems;
		m_heroes = heroes;
		this.formation = formation;
		this.playerUpdates = playerUpdates;
		m_quests = quests;
		this.reason = reason;
		this.reasonArg = reasonArg;
		m_intParams = intParams;
		m_longParams = longParams;
		m_dicParams = dicParams;
		m_dicIntLongParams = dicIntLongParams;
		this.pet = pet;
	}

	public void Serial(SOutputStream _out)
	{
		if (gameServerId != null)
		{
			_out.WriteByte(1);
			_out.Write_string(gameServerId);
		}
		if (logicServerId != null)
		{
			_out.WriteByte(2);
			_out.Write_string(logicServerId);
		}
		if (type != 0)
		{
			_out.WriteByte(3);
			_out.Write_byte((sbyte)type);
		}
		if (pid != 0L)
		{
			_out.WriteByte(4);
			_out.Write_long(pid);
		}
		if (levelId != 0L)
		{
			_out.WriteByte(18);
			_out.Write_long(levelId);
		}
		if (m_items != null)
		{
			_out.WriteByte(5);
			_out.Write_list_pod(m_items);
		}
		if (m_costItems != null)
		{
			_out.WriteByte(6);
			_out.Write_list_pod(m_costItems);
		}
		if (m_heroes != null)
		{
			_out.WriteByte(7);
			_out.Write_list_pod(m_heroes);
		}
		if (formation != null)
		{
			_out.WriteByte(8);
			_out.Write_pod(formation);
		}
		if (playerUpdates != null)
		{
			_out.WriteByte(9);
			_out.Write_pod(playerUpdates);
		}
		if (m_quests != null)
		{
			_out.WriteByte(10);
			_out.Write_list_pod(m_quests);
		}
		if (reason != 0)
		{
			_out.WriteByte(11);
			_out.Write_int(reason);
		}
		if (reasonArg != 0)
		{
			_out.WriteByte(12);
			_out.Write_int(reasonArg);
		}
		if (m_intParams != null)
		{
			_out.WriteByte(13);
			_out.Write_list_int(m_intParams);
		}
		if (m_longParams != null)
		{
			_out.WriteByte(14);
			_out.Write_list_long(m_longParams);
		}
		if (m_dicParams != null)
		{
			_out.WriteByte(15);
			_out.Write_map_int_int(m_dicParams);
		}
		if (m_dicIntLongParams != null)
		{
			_out.WriteByte(16);
			_out.Write_map_int_long(m_dicIntLongParams);
		}
		if (pet != null)
		{
			_out.WriteByte(17);
			_out.Write_pod(pet);
		}
	}

	public void UnSerial(SInputStream _in)
	{
		while (_in.HasRemaining())
		{
			switch ((int)_in.ReadByte())
			{
			case 1:
				gameServerId = _in.Read_string();
				break;
			case 2:
				logicServerId = _in.Read_string();
				break;
			case 3:
				type = (DataSyncType)_in.Read_byte();
				break;
			case 4:
				pid = _in.Read_long();
				break;
			case 18:
				levelId = _in.Read_long();
				break;
			case 5:
				m_items = _in.Read_list_pod(ItemPOD.DynamicFactory);
				break;
			case 6:
				m_costItems = _in.Read_list_pod(CostItemPOD.DynamicFactory);
				break;
			case 7:
				m_heroes = _in.Read_list_pod(HeroPOD.DynamicFactory);
				break;
			case 8:
				formation = _in.Read_pod(FormationPOD.DynamicFactory);
				break;
			case 9:
				playerUpdates = _in.Read_pod(UpdatePlayerInfoPOD.DynamicFactory);
				break;
			case 10:
				m_quests = _in.Read_list_pod(QuestPOD.DynamicFactory);
				break;
			case 11:
				reason = _in.Read_int();
				break;
			case 12:
				reasonArg = _in.Read_int();
				break;
			case 13:
				m_intParams = _in.Read_list_int();
				break;
			case 14:
				m_longParams = _in.Read_list_long();
				break;
			case 15:
				m_dicParams = _in.Read_map_int_int();
				break;
			case 16:
				m_dicIntLongParams = _in.Read_map_int_long();
				break;
			case 17:
				pet = _in.Read_pod(PetPOD.DynamicFactory);
				break;
			default:
				_in.SkipBinary();
				break;
			}
		}
	}

	public DataSyncEventPOD Clone()
	{
		DataSyncEventPOD dataSyncEventPOD = DynamicFactory();
		dataSyncEventPOD.gameServerId = gameServerId;
		dataSyncEventPOD.logicServerId = logicServerId;
		dataSyncEventPOD.type = type;
		dataSyncEventPOD.pid = pid;
		dataSyncEventPOD.levelId = levelId;
		if (m_items != null)
		{
			dataSyncEventPOD.m_items = m_items.ConvertAll((ItemPOD o) => o?.Clone());
		}
		if (m_costItems != null)
		{
			dataSyncEventPOD.m_costItems = m_costItems.ConvertAll((CostItemPOD o) => o?.Clone());
		}
		if (m_heroes != null)
		{
			dataSyncEventPOD.m_heroes = m_heroes.ConvertAll((HeroPOD o) => o?.Clone());
		}
		if (formation != null)
		{
			dataSyncEventPOD.formation = formation.Clone();
		}
		if (playerUpdates != null)
		{
			dataSyncEventPOD.playerUpdates = playerUpdates.Clone();
		}
		if (m_quests != null)
		{
			dataSyncEventPOD.m_quests = m_quests.ConvertAll((QuestPOD o) => o?.Clone());
		}
		dataSyncEventPOD.reason = reason;
		dataSyncEventPOD.reasonArg = reasonArg;
		if (m_intParams != null)
		{
			dataSyncEventPOD.m_intParams = new List<int>(m_intParams);
		}
		if (m_longParams != null)
		{
			dataSyncEventPOD.m_longParams = new List<long>(m_longParams);
		}
		if (m_dicParams != null)
		{
			dataSyncEventPOD.m_dicParams = new Dictionary<int, int>(m_dicParams);
		}
		if (m_dicIntLongParams != null)
		{
			dataSyncEventPOD.m_dicIntLongParams = new Dictionary<int, long>(m_dicIntLongParams);
		}
		if (pet != null)
		{
			dataSyncEventPOD.pet = pet.Clone();
		}
		return dataSyncEventPOD;
	}

	public void Clear()
	{
		gameServerId = null;
		logicServerId = null;
		type = (DataSyncType)0;
		pid = 0L;
		levelId = 0L;
		m_items = null;
		m_costItems = null;
		m_heroes = null;
		formation = null;
		playerUpdates = null;
		m_quests = null;
		reason = 0;
		reasonArg = 0;
		m_intParams = null;
		m_longParams = null;
		m_dicParams = null;
		m_dicIntLongParams = null;
		pet = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("DataSyncEventPOD [");
		stringBuilder.Append("gameServerId=");
		stringBuilder.Append(gameServerId);
		stringBuilder.Append(", logicServerId=");
		stringBuilder.Append(logicServerId);
		stringBuilder.Append(", type=");
		stringBuilder.Append(type);
		stringBuilder.Append(", pid=");
		stringBuilder.Append(pid);
		stringBuilder.Append(", levelId=");
		stringBuilder.Append(levelId);
		stringBuilder.Append(", items=");
		stringBuilder.Append(ListExtensions.ToString(m_items));
		stringBuilder.Append(", costItems=");
		stringBuilder.Append(ListExtensions.ToString(m_costItems));
		stringBuilder.Append(", heroes=");
		stringBuilder.Append(ListExtensions.ToString(m_heroes));
		stringBuilder.Append(", formation=");
		stringBuilder.Append(formation);
		stringBuilder.Append(", playerUpdates=");
		stringBuilder.Append(playerUpdates);
		stringBuilder.Append(", quests=");
		stringBuilder.Append(ListExtensions.ToString(m_quests));
		stringBuilder.Append(", reason=");
		stringBuilder.Append(reason);
		stringBuilder.Append(", reasonArg=");
		stringBuilder.Append(reasonArg);
		stringBuilder.Append(", intParams=");
		stringBuilder.Append(ListExtensions.ToString(m_intParams));
		stringBuilder.Append(", longParams=");
		stringBuilder.Append(ListExtensions.ToString(m_longParams));
		stringBuilder.Append(", dicParams=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_dicParams));
		stringBuilder.Append(", dicIntLongParams=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_dicIntLongParams));
		stringBuilder.Append(", pet=");
		stringBuilder.Append(pet);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

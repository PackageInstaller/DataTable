using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class LevelSavePOD : IPOD
{
	public static readonly Func<LevelSavePOD> FACTORY = () => new LevelSavePOD();

	public static Func<LevelSavePOD> DynamicFactory = FACTORY;

	public int idGenerator;

	public long randomSeed;

	public int levelFrame;

	private Dictionary<long, LevelPlayerSavePOD> m_playerSaves;

	private Dictionary<int, LevelRegionSavePOD> m_regionSaves;

	private Dictionary<int, int> m_levelParams;

	public int timeHour;

	public int cid;

	public long hostPlayerId;

	public long id;

	public int saveVersion;

	public Dictionary<long, LevelPlayerSavePOD> playerSaves
	{
		get
		{
			if (m_playerSaves == null)
			{
				m_playerSaves = new Dictionary<long, LevelPlayerSavePOD>();
			}
			return m_playerSaves;
		}
		private set
		{
			m_playerSaves = value;
		}
	}

	public Dictionary<long, LevelPlayerSavePOD> unsafe_playerSaves
	{
		get
		{
			return m_playerSaves;
		}
		set
		{
			m_playerSaves = value;
		}
	}

	public Dictionary<int, LevelRegionSavePOD> regionSaves
	{
		get
		{
			if (m_regionSaves == null)
			{
				m_regionSaves = new Dictionary<int, LevelRegionSavePOD>();
			}
			return m_regionSaves;
		}
		private set
		{
			m_regionSaves = value;
		}
	}

	public Dictionary<int, LevelRegionSavePOD> unsafe_regionSaves
	{
		get
		{
			return m_regionSaves;
		}
		set
		{
			m_regionSaves = value;
		}
	}

	public Dictionary<int, int> levelParams
	{
		get
		{
			if (m_levelParams == null)
			{
				m_levelParams = new Dictionary<int, int>();
			}
			return m_levelParams;
		}
		private set
		{
			m_levelParams = value;
		}
	}

	public Dictionary<int, int> unsafe_levelParams
	{
		get
		{
			return m_levelParams;
		}
		set
		{
			m_levelParams = value;
		}
	}

	public LevelSavePOD()
	{
	}

	public LevelSavePOD(int idGenerator, long randomSeed, int levelFrame, Dictionary<long, LevelPlayerSavePOD> playerSaves, Dictionary<int, LevelRegionSavePOD> regionSaves, Dictionary<int, int> levelParams, int timeHour, int cid, long hostPlayerId, long id, int saveVersion)
	{
		this.idGenerator = idGenerator;
		this.randomSeed = randomSeed;
		this.levelFrame = levelFrame;
		m_playerSaves = playerSaves;
		m_regionSaves = regionSaves;
		m_levelParams = levelParams;
		this.timeHour = timeHour;
		this.cid = cid;
		this.hostPlayerId = hostPlayerId;
		this.id = id;
		this.saveVersion = saveVersion;
	}

	public void Serial(SOutputStream _out)
	{
		if (idGenerator != 0)
		{
			_out.WriteByte(1);
			_out.Write_int(idGenerator);
		}
		if (randomSeed != 0L)
		{
			_out.WriteByte(2);
			_out.Write_long(randomSeed);
		}
		if (levelFrame != 0)
		{
			_out.WriteByte(3);
			_out.Write_int(levelFrame);
		}
		if (m_playerSaves != null)
		{
			_out.WriteByte(4);
			_out.Write_map_long_pod(m_playerSaves);
		}
		if (m_regionSaves != null)
		{
			_out.WriteByte(5);
			_out.Write_map_int_pod(m_regionSaves);
		}
		if (m_levelParams != null)
		{
			_out.WriteByte(6);
			_out.Write_map_int_int(m_levelParams);
		}
		if (timeHour != 0)
		{
			_out.WriteByte(8);
			_out.Write_int(timeHour);
		}
		if (cid != 0)
		{
			_out.WriteByte(9);
			_out.Write_int(cid);
		}
		if (hostPlayerId != 0L)
		{
			_out.WriteByte(10);
			_out.Write_long(hostPlayerId);
		}
		if (id != 0L)
		{
			_out.WriteByte(11);
			_out.Write_long(id);
		}
		if (saveVersion != 0)
		{
			_out.WriteByte(12);
			_out.Write_int(saveVersion);
		}
	}

	public void UnSerial(SInputStream _in)
	{
		while (_in.HasRemaining())
		{
			switch ((int)_in.ReadByte())
			{
			case 1:
				idGenerator = _in.Read_int();
				break;
			case 2:
				randomSeed = _in.Read_long();
				break;
			case 3:
				levelFrame = _in.Read_int();
				break;
			case 4:
				m_playerSaves = _in.Read_map_long_pod(LevelPlayerSavePOD.DynamicFactory);
				break;
			case 5:
				m_regionSaves = _in.Read_map_int_pod(LevelRegionSavePOD.DynamicFactory);
				break;
			case 6:
				m_levelParams = _in.Read_map_int_int();
				break;
			case 8:
				timeHour = _in.Read_int();
				break;
			case 9:
				cid = _in.Read_int();
				break;
			case 10:
				hostPlayerId = _in.Read_long();
				break;
			case 11:
				id = _in.Read_long();
				break;
			case 12:
				saveVersion = _in.Read_int();
				break;
			default:
				_in.SkipBinary();
				break;
			}
		}
	}

	public LevelSavePOD Clone()
	{
		LevelSavePOD o = DynamicFactory();
		o.idGenerator = idGenerator;
		o.randomSeed = randomSeed;
		o.levelFrame = levelFrame;
		if (m_playerSaves != null)
		{
			o.m_playerSaves = new Dictionary<long, LevelPlayerSavePOD>();
			m_playerSaves.ToList().ForEach((KeyValuePair<long, LevelPlayerSavePOD> kv) =>
			{
				o.m_playerSaves.Add(kv.Key, kv.Value?.Clone());
			});
		}
		if (m_regionSaves != null)
		{
			o.m_regionSaves = new Dictionary<int, LevelRegionSavePOD>();
			m_regionSaves.ToList().ForEach((KeyValuePair<int, LevelRegionSavePOD> kv) =>
			{
				o.m_regionSaves.Add(kv.Key, kv.Value?.Clone());
			});
		}
		if (m_levelParams != null)
		{
			o.m_levelParams = new Dictionary<int, int>(m_levelParams);
		}
		o.timeHour = timeHour;
		o.cid = cid;
		o.hostPlayerId = hostPlayerId;
		o.id = id;
		o.saveVersion = saveVersion;
		return o;
	}

	public void Clear()
	{
		idGenerator = 0;
		randomSeed = 0L;
		levelFrame = 0;
		m_playerSaves = null;
		m_regionSaves = null;
		m_levelParams = null;
		timeHour = 0;
		cid = 0;
		hostPlayerId = 0L;
		id = 0L;
		saveVersion = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LevelSavePOD [");
		stringBuilder.Append("idGenerator=");
		stringBuilder.Append(idGenerator);
		stringBuilder.Append(", randomSeed=");
		stringBuilder.Append(randomSeed);
		stringBuilder.Append(", levelFrame=");
		stringBuilder.Append(levelFrame);
		stringBuilder.Append(", playerSaves=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_playerSaves));
		stringBuilder.Append(", regionSaves=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_regionSaves));
		stringBuilder.Append(", levelParams=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_levelParams));
		stringBuilder.Append(", timeHour=");
		stringBuilder.Append(timeHour);
		stringBuilder.Append(", cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append(", hostPlayerId=");
		stringBuilder.Append(hostPlayerId);
		stringBuilder.Append(", id=");
		stringBuilder.Append(id);
		stringBuilder.Append(", saveVersion=");
		stringBuilder.Append(saveVersion);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

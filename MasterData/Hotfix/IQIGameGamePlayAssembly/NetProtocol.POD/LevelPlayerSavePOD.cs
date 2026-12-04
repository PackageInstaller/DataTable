using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class LevelPlayerSavePOD : IPOD
{
	public static readonly Func<LevelPlayerSavePOD> FACTORY = () => new LevelPlayerSavePOD();

	public static Func<LevelPlayerSavePOD> DynamicFactory = FACTORY;

	public long pid;

	public int regionCid;

	private List<LevelBuffPOD> m_buffs;

	public int customCameraCid;

	public LevelEntityPOD heroEntity;

	public bool isQuickBarDisabled;

	private Dictionary<long, int> m_heroHpMap;

	private Dictionary<long, int> m_heroSpMap;

	private Dictionary<int, int> m_checkPointIds;

	public int followerId;

	public List<LevelBuffPOD> buffs
	{
		get
		{
			if (m_buffs == null)
			{
				m_buffs = new List<LevelBuffPOD>();
			}
			return m_buffs;
		}
		private set
		{
			m_buffs = value;
		}
	}

	public List<LevelBuffPOD> unsafe_buffs
	{
		get
		{
			return m_buffs;
		}
		set
		{
			m_buffs = value;
		}
	}

	public Dictionary<long, int> heroHpMap
	{
		get
		{
			if (m_heroHpMap == null)
			{
				m_heroHpMap = new Dictionary<long, int>();
			}
			return m_heroHpMap;
		}
		private set
		{
			m_heroHpMap = value;
		}
	}

	public Dictionary<long, int> unsafe_heroHpMap
	{
		get
		{
			return m_heroHpMap;
		}
		set
		{
			m_heroHpMap = value;
		}
	}

	public Dictionary<long, int> heroSpMap
	{
		get
		{
			if (m_heroSpMap == null)
			{
				m_heroSpMap = new Dictionary<long, int>();
			}
			return m_heroSpMap;
		}
		private set
		{
			m_heroSpMap = value;
		}
	}

	public Dictionary<long, int> unsafe_heroSpMap
	{
		get
		{
			return m_heroSpMap;
		}
		set
		{
			m_heroSpMap = value;
		}
	}

	public Dictionary<int, int> checkPointIds
	{
		get
		{
			if (m_checkPointIds == null)
			{
				m_checkPointIds = new Dictionary<int, int>();
			}
			return m_checkPointIds;
		}
		private set
		{
			m_checkPointIds = value;
		}
	}

	public Dictionary<int, int> unsafe_checkPointIds
	{
		get
		{
			return m_checkPointIds;
		}
		set
		{
			m_checkPointIds = value;
		}
	}

	public LevelPlayerSavePOD()
	{
	}

	public LevelPlayerSavePOD(long pid, int regionCid, List<LevelBuffPOD> buffs, int customCameraCid, LevelEntityPOD heroEntity, bool isQuickBarDisabled, Dictionary<long, int> heroHpMap, Dictionary<long, int> heroSpMap, Dictionary<int, int> checkPointIds, int followerId)
	{
		this.pid = pid;
		this.regionCid = regionCid;
		m_buffs = buffs;
		this.customCameraCid = customCameraCid;
		this.heroEntity = heroEntity;
		this.isQuickBarDisabled = isQuickBarDisabled;
		m_heroHpMap = heroHpMap;
		m_heroSpMap = heroSpMap;
		m_checkPointIds = checkPointIds;
		this.followerId = followerId;
	}

	public void Serial(SOutputStream _out)
	{
		if (pid != 0L)
		{
			_out.WriteByte(1);
			_out.Write_long(pid);
		}
		if (regionCid != 0)
		{
			_out.WriteByte(2);
			_out.Write_int(regionCid);
		}
		if (m_buffs != null)
		{
			_out.WriteByte(4);
			_out.Write_list_pod(m_buffs);
		}
		if (customCameraCid != 0)
		{
			_out.WriteByte(6);
			_out.Write_int(customCameraCid);
		}
		if (heroEntity != null)
		{
			_out.WriteByte(7);
			_out.Write_pod(heroEntity);
		}
		if (isQuickBarDisabled)
		{
			_out.WriteByte(8);
			_out.Write_boolean(isQuickBarDisabled);
		}
		if (m_heroHpMap != null)
		{
			_out.WriteByte(9);
			_out.Write_map_long_int(m_heroHpMap);
		}
		if (m_heroSpMap != null)
		{
			_out.WriteByte(10);
			_out.Write_map_long_int(m_heroSpMap);
		}
		if (m_checkPointIds != null)
		{
			_out.WriteByte(11);
			_out.Write_map_int_int(m_checkPointIds);
		}
		if (followerId != 0)
		{
			_out.WriteByte(12);
			_out.Write_int(followerId);
		}
	}

	public void UnSerial(SInputStream _in)
	{
		while (_in.HasRemaining())
		{
			switch ((int)_in.ReadByte())
			{
			case 1:
				pid = _in.Read_long();
				break;
			case 2:
				regionCid = _in.Read_int();
				break;
			case 4:
				m_buffs = _in.Read_list_pod(LevelBuffPOD.DynamicFactory);
				break;
			case 6:
				customCameraCid = _in.Read_int();
				break;
			case 7:
				heroEntity = _in.Read_pod(LevelEntityPOD.DynamicFactory);
				break;
			case 8:
				isQuickBarDisabled = _in.Read_boolean();
				break;
			case 9:
				m_heroHpMap = _in.Read_map_long_int();
				break;
			case 10:
				m_heroSpMap = _in.Read_map_long_int();
				break;
			case 11:
				m_checkPointIds = _in.Read_map_int_int();
				break;
			case 12:
				followerId = _in.Read_int();
				break;
			default:
				_in.SkipBinary();
				break;
			}
		}
	}

	public LevelPlayerSavePOD Clone()
	{
		LevelPlayerSavePOD levelPlayerSavePOD = DynamicFactory();
		levelPlayerSavePOD.pid = pid;
		levelPlayerSavePOD.regionCid = regionCid;
		if (m_buffs != null)
		{
			levelPlayerSavePOD.m_buffs = m_buffs.ConvertAll((LevelBuffPOD o) => o?.Clone());
		}
		levelPlayerSavePOD.customCameraCid = customCameraCid;
		if (heroEntity != null)
		{
			levelPlayerSavePOD.heroEntity = heroEntity.Clone();
		}
		levelPlayerSavePOD.isQuickBarDisabled = isQuickBarDisabled;
		if (m_heroHpMap != null)
		{
			levelPlayerSavePOD.m_heroHpMap = new Dictionary<long, int>(m_heroHpMap);
		}
		if (m_heroSpMap != null)
		{
			levelPlayerSavePOD.m_heroSpMap = new Dictionary<long, int>(m_heroSpMap);
		}
		if (m_checkPointIds != null)
		{
			levelPlayerSavePOD.m_checkPointIds = new Dictionary<int, int>(m_checkPointIds);
		}
		levelPlayerSavePOD.followerId = followerId;
		return levelPlayerSavePOD;
	}

	public void Clear()
	{
		pid = 0L;
		regionCid = 0;
		m_buffs = null;
		customCameraCid = 0;
		heroEntity = null;
		isQuickBarDisabled = false;
		m_heroHpMap = null;
		m_heroSpMap = null;
		m_checkPointIds = null;
		followerId = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LevelPlayerSavePOD [");
		stringBuilder.Append("pid=");
		stringBuilder.Append(pid);
		stringBuilder.Append(", regionCid=");
		stringBuilder.Append(regionCid);
		stringBuilder.Append(", buffs=");
		stringBuilder.Append(ListExtensions.ToString(m_buffs));
		stringBuilder.Append(", customCameraCid=");
		stringBuilder.Append(customCameraCid);
		stringBuilder.Append(", heroEntity=");
		stringBuilder.Append(heroEntity);
		stringBuilder.Append(", isQuickBarDisabled=");
		stringBuilder.Append(isQuickBarDisabled);
		stringBuilder.Append(", heroHpMap=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_heroHpMap));
		stringBuilder.Append(", heroSpMap=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_heroSpMap));
		stringBuilder.Append(", checkPointIds=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_checkPointIds));
		stringBuilder.Append(", followerId=");
		stringBuilder.Append(followerId);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

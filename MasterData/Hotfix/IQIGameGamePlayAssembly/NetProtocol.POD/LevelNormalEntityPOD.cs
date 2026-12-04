using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class LevelNormalEntityPOD : IPOD
{
	public static readonly Func<LevelNormalEntityPOD> FACTORY = () => new LevelNormalEntityPOD();

	public static Func<LevelNormalEntityPOD> DynamicFactory = FACTORY;

	public int mcid;

	private List<ushort> m_tags;

	public bool isObstacleActive;

	public int execCount;

	private List<int> m_services;

	public byte interactType;

	private List<bool> m_elevatorFloorActive;

	public bool isCheckPointActive;

	private List<LevelBuffPOD> m_buffs;

	public int routineActCid;

	private List<int> m_areaEffectCids;

	public int bindEffectRes;

	public int effectBindPoint;

	public int loopAudio;

	public int curAnimationCid;

	public int customEntityCid;

	public string behavScriptName;

	private Dictionary<long, bool> m_serviceUnitEnabled;

	public int customMapUIEntityCid;

	public List<ushort> tags
	{
		get
		{
			if (m_tags == null)
			{
				m_tags = new List<ushort>();
			}
			return m_tags;
		}
		private set
		{
			m_tags = value;
		}
	}

	public List<ushort> unsafe_tags
	{
		get
		{
			return m_tags;
		}
		set
		{
			m_tags = value;
		}
	}

	public List<int> services
	{
		get
		{
			if (m_services == null)
			{
				m_services = new List<int>();
			}
			return m_services;
		}
		private set
		{
			m_services = value;
		}
	}

	public List<int> unsafe_services
	{
		get
		{
			return m_services;
		}
		set
		{
			m_services = value;
		}
	}

	public List<bool> elevatorFloorActive
	{
		get
		{
			if (m_elevatorFloorActive == null)
			{
				m_elevatorFloorActive = new List<bool>();
			}
			return m_elevatorFloorActive;
		}
		private set
		{
			m_elevatorFloorActive = value;
		}
	}

	public List<bool> unsafe_elevatorFloorActive
	{
		get
		{
			return m_elevatorFloorActive;
		}
		set
		{
			m_elevatorFloorActive = value;
		}
	}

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

	public List<int> areaEffectCids
	{
		get
		{
			if (m_areaEffectCids == null)
			{
				m_areaEffectCids = new List<int>();
			}
			return m_areaEffectCids;
		}
		private set
		{
			m_areaEffectCids = value;
		}
	}

	public List<int> unsafe_areaEffectCids
	{
		get
		{
			return m_areaEffectCids;
		}
		set
		{
			m_areaEffectCids = value;
		}
	}

	public Dictionary<long, bool> serviceUnitEnabled
	{
		get
		{
			if (m_serviceUnitEnabled == null)
			{
				m_serviceUnitEnabled = new Dictionary<long, bool>();
			}
			return m_serviceUnitEnabled;
		}
		private set
		{
			m_serviceUnitEnabled = value;
		}
	}

	public Dictionary<long, bool> unsafe_serviceUnitEnabled
	{
		get
		{
			return m_serviceUnitEnabled;
		}
		set
		{
			m_serviceUnitEnabled = value;
		}
	}

	public LevelNormalEntityPOD()
	{
	}

	public LevelNormalEntityPOD(int mcid, List<ushort> tags, bool isObstacleActive, int execCount, List<int> services, byte interactType, List<bool> elevatorFloorActive, bool isCheckPointActive, List<LevelBuffPOD> buffs, int routineActCid, List<int> areaEffectCids, int bindEffectRes, int effectBindPoint, int loopAudio, int curAnimationCid, int customEntityCid, string behavScriptName, Dictionary<long, bool> serviceUnitEnabled, int customMapUIEntityCid)
	{
		this.mcid = mcid;
		m_tags = tags;
		this.isObstacleActive = isObstacleActive;
		this.execCount = execCount;
		m_services = services;
		this.interactType = interactType;
		m_elevatorFloorActive = elevatorFloorActive;
		this.isCheckPointActive = isCheckPointActive;
		m_buffs = buffs;
		this.routineActCid = routineActCid;
		m_areaEffectCids = areaEffectCids;
		this.bindEffectRes = bindEffectRes;
		this.effectBindPoint = effectBindPoint;
		this.loopAudio = loopAudio;
		this.curAnimationCid = curAnimationCid;
		this.customEntityCid = customEntityCid;
		this.behavScriptName = behavScriptName;
		m_serviceUnitEnabled = serviceUnitEnabled;
		this.customMapUIEntityCid = customMapUIEntityCid;
	}

	public void Serial(SOutputStream _out)
	{
		if (mcid != 0)
		{
			_out.WriteByte(1);
			_out.Write_int(mcid);
		}
		if (m_tags != null)
		{
			_out.WriteByte(2);
			_out.Write_list_ushort(m_tags);
		}
		if (isObstacleActive)
		{
			_out.WriteByte(3);
			_out.Write_boolean(isObstacleActive);
		}
		if (execCount != 0)
		{
			_out.WriteByte(4);
			_out.Write_int(execCount);
		}
		if (m_services != null)
		{
			_out.WriteByte(5);
			_out.Write_list_int(m_services);
		}
		if (interactType != 0)
		{
			_out.WriteByte(6);
			_out.Write_ubyte(interactType);
		}
		if (m_elevatorFloorActive != null)
		{
			_out.WriteByte(7);
			_out.Write_list_boolean(m_elevatorFloorActive);
		}
		if (isCheckPointActive)
		{
			_out.WriteByte(8);
			_out.Write_boolean(isCheckPointActive);
		}
		if (m_buffs != null)
		{
			_out.WriteByte(9);
			_out.Write_list_pod(m_buffs);
		}
		if (routineActCid != 0)
		{
			_out.WriteByte(10);
			_out.Write_int(routineActCid);
		}
		if (m_areaEffectCids != null)
		{
			_out.WriteByte(11);
			_out.Write_list_int(m_areaEffectCids);
		}
		if (bindEffectRes != 0)
		{
			_out.WriteByte(12);
			_out.Write_int(bindEffectRes);
		}
		if (effectBindPoint != 0)
		{
			_out.WriteByte(13);
			_out.Write_int(effectBindPoint);
		}
		if (loopAudio != 0)
		{
			_out.WriteByte(14);
			_out.Write_int(loopAudio);
		}
		if (curAnimationCid != 0)
		{
			_out.WriteByte(15);
			_out.Write_int(curAnimationCid);
		}
		if (customEntityCid != 0)
		{
			_out.WriteByte(16);
			_out.Write_int(customEntityCid);
		}
		if (behavScriptName != null)
		{
			_out.WriteByte(17);
			_out.Write_string(behavScriptName);
		}
		if (m_serviceUnitEnabled != null)
		{
			_out.WriteByte(18);
			_out.Write_map_long_boolean(m_serviceUnitEnabled);
		}
		if (customMapUIEntityCid != 0)
		{
			_out.WriteByte(19);
			_out.Write_int(customMapUIEntityCid);
		}
	}

	public void UnSerial(SInputStream _in)
	{
		while (_in.HasRemaining())
		{
			switch ((int)_in.ReadByte())
			{
			case 1:
				mcid = _in.Read_int();
				break;
			case 2:
				m_tags = _in.Read_list_ushort();
				break;
			case 3:
				isObstacleActive = _in.Read_boolean();
				break;
			case 4:
				execCount = _in.Read_int();
				break;
			case 5:
				m_services = _in.Read_list_int();
				break;
			case 6:
				interactType = _in.Read_ubyte();
				break;
			case 7:
				m_elevatorFloorActive = _in.Read_list_boolean();
				break;
			case 8:
				isCheckPointActive = _in.Read_boolean();
				break;
			case 9:
				m_buffs = _in.Read_list_pod(LevelBuffPOD.DynamicFactory);
				break;
			case 10:
				routineActCid = _in.Read_int();
				break;
			case 11:
				m_areaEffectCids = _in.Read_list_int();
				break;
			case 12:
				bindEffectRes = _in.Read_int();
				break;
			case 13:
				effectBindPoint = _in.Read_int();
				break;
			case 14:
				loopAudio = _in.Read_int();
				break;
			case 15:
				curAnimationCid = _in.Read_int();
				break;
			case 16:
				customEntityCid = _in.Read_int();
				break;
			case 17:
				behavScriptName = _in.Read_string();
				break;
			case 18:
				m_serviceUnitEnabled = _in.Read_map_long_boolean();
				break;
			case 19:
				customMapUIEntityCid = _in.Read_int();
				break;
			default:
				_in.SkipBinary();
				break;
			}
		}
	}

	public LevelNormalEntityPOD Clone()
	{
		LevelNormalEntityPOD levelNormalEntityPOD = DynamicFactory();
		levelNormalEntityPOD.mcid = mcid;
		if (m_tags != null)
		{
			levelNormalEntityPOD.m_tags = new List<ushort>(m_tags);
		}
		levelNormalEntityPOD.isObstacleActive = isObstacleActive;
		levelNormalEntityPOD.execCount = execCount;
		if (m_services != null)
		{
			levelNormalEntityPOD.m_services = new List<int>(m_services);
		}
		levelNormalEntityPOD.interactType = interactType;
		if (m_elevatorFloorActive != null)
		{
			levelNormalEntityPOD.m_elevatorFloorActive = new List<bool>(m_elevatorFloorActive);
		}
		levelNormalEntityPOD.isCheckPointActive = isCheckPointActive;
		if (m_buffs != null)
		{
			levelNormalEntityPOD.m_buffs = m_buffs.ConvertAll((LevelBuffPOD o) => o?.Clone());
		}
		levelNormalEntityPOD.routineActCid = routineActCid;
		if (m_areaEffectCids != null)
		{
			levelNormalEntityPOD.m_areaEffectCids = new List<int>(m_areaEffectCids);
		}
		levelNormalEntityPOD.bindEffectRes = bindEffectRes;
		levelNormalEntityPOD.effectBindPoint = effectBindPoint;
		levelNormalEntityPOD.loopAudio = loopAudio;
		levelNormalEntityPOD.curAnimationCid = curAnimationCid;
		levelNormalEntityPOD.customEntityCid = customEntityCid;
		levelNormalEntityPOD.behavScriptName = behavScriptName;
		if (m_serviceUnitEnabled != null)
		{
			levelNormalEntityPOD.m_serviceUnitEnabled = new Dictionary<long, bool>(m_serviceUnitEnabled);
		}
		levelNormalEntityPOD.customMapUIEntityCid = customMapUIEntityCid;
		return levelNormalEntityPOD;
	}

	public void Clear()
	{
		mcid = 0;
		m_tags = null;
		isObstacleActive = false;
		execCount = 0;
		m_services = null;
		interactType = 0;
		m_elevatorFloorActive = null;
		isCheckPointActive = false;
		m_buffs = null;
		routineActCid = 0;
		m_areaEffectCids = null;
		bindEffectRes = 0;
		effectBindPoint = 0;
		loopAudio = 0;
		curAnimationCid = 0;
		customEntityCid = 0;
		behavScriptName = null;
		m_serviceUnitEnabled = null;
		customMapUIEntityCid = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LevelNormalEntityPOD [");
		stringBuilder.Append("mcid=");
		stringBuilder.Append(mcid);
		stringBuilder.Append(", tags=");
		stringBuilder.Append(ListExtensions.ToString(m_tags));
		stringBuilder.Append(", isObstacleActive=");
		stringBuilder.Append(isObstacleActive);
		stringBuilder.Append(", execCount=");
		stringBuilder.Append(execCount);
		stringBuilder.Append(", services=");
		stringBuilder.Append(ListExtensions.ToString(m_services));
		stringBuilder.Append(", interactType=");
		stringBuilder.Append(interactType);
		stringBuilder.Append(", elevatorFloorActive=");
		stringBuilder.Append(ListExtensions.ToString(m_elevatorFloorActive));
		stringBuilder.Append(", isCheckPointActive=");
		stringBuilder.Append(isCheckPointActive);
		stringBuilder.Append(", buffs=");
		stringBuilder.Append(ListExtensions.ToString(m_buffs));
		stringBuilder.Append(", routineActCid=");
		stringBuilder.Append(routineActCid);
		stringBuilder.Append(", areaEffectCids=");
		stringBuilder.Append(ListExtensions.ToString(m_areaEffectCids));
		stringBuilder.Append(", bindEffectRes=");
		stringBuilder.Append(bindEffectRes);
		stringBuilder.Append(", effectBindPoint=");
		stringBuilder.Append(effectBindPoint);
		stringBuilder.Append(", loopAudio=");
		stringBuilder.Append(loopAudio);
		stringBuilder.Append(", curAnimationCid=");
		stringBuilder.Append(curAnimationCid);
		stringBuilder.Append(", customEntityCid=");
		stringBuilder.Append(customEntityCid);
		stringBuilder.Append(", behavScriptName=");
		stringBuilder.Append(behavScriptName);
		stringBuilder.Append(", serviceUnitEnabled=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_serviceUnitEnabled));
		stringBuilder.Append(", customMapUIEntityCid=");
		stringBuilder.Append(customMapUIEntityCid);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class LevelRegionSavePOD : IPOD
{
	public static readonly Func<LevelRegionSavePOD> FACTORY = () => new LevelRegionSavePOD();

	public static Func<LevelRegionSavePOD> DynamicFactory = FACTORY;

	private List<LevelEntityPOD> m_modifiedEntities;

	private List<int> m_effectCids;

	public int customBgmCid;

	private Dictionary<int, int> m_customWeathers;

	public int customSceneId;

	public List<LevelEntityPOD> modifiedEntities
	{
		get
		{
			if (m_modifiedEntities == null)
			{
				m_modifiedEntities = new List<LevelEntityPOD>();
			}
			return m_modifiedEntities;
		}
		private set
		{
			m_modifiedEntities = value;
		}
	}

	public List<LevelEntityPOD> unsafe_modifiedEntities
	{
		get
		{
			return m_modifiedEntities;
		}
		set
		{
			m_modifiedEntities = value;
		}
	}

	public List<int> effectCids
	{
		get
		{
			if (m_effectCids == null)
			{
				m_effectCids = new List<int>();
			}
			return m_effectCids;
		}
		private set
		{
			m_effectCids = value;
		}
	}

	public List<int> unsafe_effectCids
	{
		get
		{
			return m_effectCids;
		}
		set
		{
			m_effectCids = value;
		}
	}

	public Dictionary<int, int> customWeathers
	{
		get
		{
			if (m_customWeathers == null)
			{
				m_customWeathers = new Dictionary<int, int>();
			}
			return m_customWeathers;
		}
		private set
		{
			m_customWeathers = value;
		}
	}

	public Dictionary<int, int> unsafe_customWeathers
	{
		get
		{
			return m_customWeathers;
		}
		set
		{
			m_customWeathers = value;
		}
	}

	public LevelRegionSavePOD()
	{
	}

	public LevelRegionSavePOD(List<LevelEntityPOD> modifiedEntities, List<int> effectCids, int customBgmCid, Dictionary<int, int> customWeathers, int customSceneId)
	{
		m_modifiedEntities = modifiedEntities;
		m_effectCids = effectCids;
		this.customBgmCid = customBgmCid;
		m_customWeathers = customWeathers;
		this.customSceneId = customSceneId;
	}

	public void Serial(SOutputStream _out)
	{
		if (m_modifiedEntities != null)
		{
			_out.WriteByte(1);
			_out.Write_list_pod(m_modifiedEntities);
		}
		if (m_effectCids != null)
		{
			_out.WriteByte(2);
			_out.Write_list_int(m_effectCids);
		}
		if (customBgmCid != 0)
		{
			_out.WriteByte(3);
			_out.Write_int(customBgmCid);
		}
		if (m_customWeathers != null)
		{
			_out.WriteByte(4);
			_out.Write_map_int_int(m_customWeathers);
		}
		if (customSceneId != 0)
		{
			_out.WriteByte(5);
			_out.Write_int(customSceneId);
		}
	}

	public void UnSerial(SInputStream _in)
	{
		while (_in.HasRemaining())
		{
			switch ((int)_in.ReadByte())
			{
			case 1:
				m_modifiedEntities = _in.Read_list_pod(LevelEntityPOD.DynamicFactory);
				break;
			case 2:
				m_effectCids = _in.Read_list_int();
				break;
			case 3:
				customBgmCid = _in.Read_int();
				break;
			case 4:
				m_customWeathers = _in.Read_map_int_int();
				break;
			case 5:
				customSceneId = _in.Read_int();
				break;
			default:
				_in.SkipBinary();
				break;
			}
		}
	}

	public LevelRegionSavePOD Clone()
	{
		LevelRegionSavePOD levelRegionSavePOD = DynamicFactory();
		if (m_modifiedEntities != null)
		{
			levelRegionSavePOD.m_modifiedEntities = m_modifiedEntities.ConvertAll((LevelEntityPOD o) => o?.Clone());
		}
		if (m_effectCids != null)
		{
			levelRegionSavePOD.m_effectCids = new List<int>(m_effectCids);
		}
		levelRegionSavePOD.customBgmCid = customBgmCid;
		if (m_customWeathers != null)
		{
			levelRegionSavePOD.m_customWeathers = new Dictionary<int, int>(m_customWeathers);
		}
		levelRegionSavePOD.customSceneId = customSceneId;
		return levelRegionSavePOD;
	}

	public void Clear()
	{
		m_modifiedEntities = null;
		m_effectCids = null;
		customBgmCid = 0;
		m_customWeathers = null;
		customSceneId = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LevelRegionSavePOD [");
		stringBuilder.Append("modifiedEntities=");
		stringBuilder.Append(ListExtensions.ToString(m_modifiedEntities));
		stringBuilder.Append(", effectCids=");
		stringBuilder.Append(ListExtensions.ToString(m_effectCids));
		stringBuilder.Append(", customBgmCid=");
		stringBuilder.Append(customBgmCid);
		stringBuilder.Append(", customWeathers=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_customWeathers));
		stringBuilder.Append(", customSceneId=");
		stringBuilder.Append(customSceneId);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

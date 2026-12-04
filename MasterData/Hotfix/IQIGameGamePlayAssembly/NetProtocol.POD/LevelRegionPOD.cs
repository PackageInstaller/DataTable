using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class LevelRegionPOD : IPOD
{
	public static readonly Func<LevelRegionPOD> FACTORY = () => new LevelRegionPOD();

	public static Func<LevelRegionPOD> DynamicFactory = FACTORY;

	public int cid;

	private List<LevelEntityPOD> m_entities;

	private List<int> m_effectCids;

	public int customBgmCid;

	private Dictionary<int, int> m_customWeathers;

	public int customSceneId;

	public List<LevelEntityPOD> entities
	{
		get
		{
			if (m_entities == null)
			{
				m_entities = new List<LevelEntityPOD>();
			}
			return m_entities;
		}
		private set
		{
			m_entities = value;
		}
	}

	public List<LevelEntityPOD> unsafe_entities
	{
		get
		{
			return m_entities;
		}
		set
		{
			m_entities = value;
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

	public LevelRegionPOD()
	{
	}

	public LevelRegionPOD(int cid, List<LevelEntityPOD> entities, List<int> effectCids, int customBgmCid, Dictionary<int, int> customWeathers, int customSceneId)
	{
		this.cid = cid;
		m_entities = entities;
		m_effectCids = effectCids;
		this.customBgmCid = customBgmCid;
		m_customWeathers = customWeathers;
		this.customSceneId = customSceneId;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(cid);
		_out.Write_list_pod(m_entities);
		_out.Write_list_int(m_effectCids);
		_out.Write_int(customBgmCid);
		_out.Write_map_int_int(m_customWeathers);
		_out.Write_int(customSceneId);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		cid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_entities = _in.Read_list_pod(LevelEntityPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		m_effectCids = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		customBgmCid = _in.Read_int();
		if (_in.HasRemaining())
		{
			m_customWeathers = _in.Read_map_int_int();
			if (_in.HasRemaining())
			{
				customSceneId = _in.Read_int();
			}
		}
	}

	public LevelRegionPOD Clone()
	{
		LevelRegionPOD levelRegionPOD = DynamicFactory();
		levelRegionPOD.cid = cid;
		if (m_entities != null)
		{
			levelRegionPOD.m_entities = m_entities.ConvertAll((LevelEntityPOD o) => o?.Clone());
		}
		if (m_effectCids != null)
		{
			levelRegionPOD.m_effectCids = new List<int>(m_effectCids);
		}
		levelRegionPOD.customBgmCid = customBgmCid;
		if (m_customWeathers != null)
		{
			levelRegionPOD.m_customWeathers = new Dictionary<int, int>(m_customWeathers);
		}
		levelRegionPOD.customSceneId = customSceneId;
		return levelRegionPOD;
	}

	public void Clear()
	{
		cid = 0;
		m_entities = null;
		m_effectCids = null;
		customBgmCid = 0;
		m_customWeathers = null;
		customSceneId = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LevelRegionPOD [");
		stringBuilder.Append("cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append(", entities=");
		stringBuilder.Append(ListExtensions.ToString(m_entities));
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

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class HomePOD : IPOD
{
	public static readonly Func<HomePOD> FACTORY = () => new HomePOD();

	public static Func<HomePOD> DynamicFactory = FACTORY;

	public int lastUpdateTime;

	private Dictionary<int, HomeEntityPOD> m_entitys;

	private Dictionary<int, HomeNPCPOD> m_npcList;

	private Dictionary<int, int> m_floorList;

	public Dictionary<int, HomeEntityPOD> entitys
	{
		get
		{
			if (m_entitys == null)
			{
				m_entitys = new Dictionary<int, HomeEntityPOD>();
			}
			return m_entitys;
		}
		private set
		{
			m_entitys = value;
		}
	}

	public Dictionary<int, HomeEntityPOD> unsafe_entitys
	{
		get
		{
			return m_entitys;
		}
		set
		{
			m_entitys = value;
		}
	}

	public Dictionary<int, HomeNPCPOD> npcList
	{
		get
		{
			if (m_npcList == null)
			{
				m_npcList = new Dictionary<int, HomeNPCPOD>();
			}
			return m_npcList;
		}
		private set
		{
			m_npcList = value;
		}
	}

	public Dictionary<int, HomeNPCPOD> unsafe_npcList
	{
		get
		{
			return m_npcList;
		}
		set
		{
			m_npcList = value;
		}
	}

	public Dictionary<int, int> floorList
	{
		get
		{
			if (m_floorList == null)
			{
				m_floorList = new Dictionary<int, int>();
			}
			return m_floorList;
		}
		private set
		{
			m_floorList = value;
		}
	}

	public Dictionary<int, int> unsafe_floorList
	{
		get
		{
			return m_floorList;
		}
		set
		{
			m_floorList = value;
		}
	}

	public HomePOD()
	{
	}

	public HomePOD(int lastUpdateTime, Dictionary<int, HomeEntityPOD> entitys, Dictionary<int, HomeNPCPOD> npcList, Dictionary<int, int> floorList)
	{
		this.lastUpdateTime = lastUpdateTime;
		m_entitys = entitys;
		m_npcList = npcList;
		m_floorList = floorList;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(lastUpdateTime);
		_out.Write_map_int_pod(m_entitys);
		_out.Write_map_int_pod(m_npcList);
		_out.Write_map_int_int(m_floorList);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		lastUpdateTime = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_entitys = _in.Read_map_int_pod(HomeEntityPOD.DynamicFactory);
		if (_in.HasRemaining())
		{
			m_npcList = _in.Read_map_int_pod(HomeNPCPOD.DynamicFactory);
			if (_in.HasRemaining())
			{
				m_floorList = _in.Read_map_int_int();
			}
		}
	}

	public HomePOD Clone()
	{
		HomePOD o = DynamicFactory();
		o.lastUpdateTime = lastUpdateTime;
		if (m_entitys != null)
		{
			o.m_entitys = new Dictionary<int, HomeEntityPOD>();
			m_entitys.ToList().ForEach((KeyValuePair<int, HomeEntityPOD> kv) =>
			{
				o.m_entitys.Add(kv.Key, kv.Value?.Clone());
			});
		}
		if (m_npcList != null)
		{
			o.m_npcList = new Dictionary<int, HomeNPCPOD>();
			m_npcList.ToList().ForEach((KeyValuePair<int, HomeNPCPOD> kv) =>
			{
				o.m_npcList.Add(kv.Key, kv.Value?.Clone());
			});
		}
		if (m_floorList != null)
		{
			o.m_floorList = new Dictionary<int, int>(m_floorList);
		}
		return o;
	}

	public void Clear()
	{
		lastUpdateTime = 0;
		m_entitys = null;
		m_npcList = null;
		m_floorList = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("HomePOD [");
		stringBuilder.Append("lastUpdateTime=");
		stringBuilder.Append(lastUpdateTime);
		stringBuilder.Append(", entitys=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_entitys));
		stringBuilder.Append(", npcList=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_npcList));
		stringBuilder.Append(", floorList=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_floorList));
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

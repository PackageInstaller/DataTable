using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class TestPOD1 : IPOD
{
	public static readonly Func<TestPOD1> FACTORY = () => new TestPOD1();

	public static Func<TestPOD1> DynamicFactory = FACTORY;

	private List<string> m_sList;

	private List<int> m_iList;

	private List<float> m_fList;

	private List<double> m_dList;

	private List<long> m_lList;

	private List<bool> m_bList;

	private Dictionary<int, string> m_isMap;

	private Dictionary<int, int> m_iiMap;

	private Dictionary<int, float> m_ifMap;

	private Dictionary<int, double> m_idMap;

	private Dictionary<int, long> m_ilMap;

	private Dictionary<int, bool> m_ibMap;

	private Dictionary<string, int> m_siMap;

	private Dictionary<float, int> m_fiMap;

	private Dictionary<double, int> m_diMap;

	private Dictionary<long, int> m_liMap;

	private Dictionary<bool, int> m_biMap;

	public TestPOD2 pod2;

	private List<TestPOD2> m_pod2List;

	private Dictionary<TestPOD2, int> m_pod2iMap;

	private Dictionary<int, TestPOD2> m_ipod2Map;

	public List<string> sList
	{
		get
		{
			if (m_sList == null)
			{
				m_sList = new List<string>();
			}
			return m_sList;
		}
		private set
		{
			m_sList = value;
		}
	}

	public List<string> unsafe_sList
	{
		get
		{
			return m_sList;
		}
		set
		{
			m_sList = value;
		}
	}

	public List<int> iList
	{
		get
		{
			if (m_iList == null)
			{
				m_iList = new List<int>();
			}
			return m_iList;
		}
		private set
		{
			m_iList = value;
		}
	}

	public List<int> unsafe_iList
	{
		get
		{
			return m_iList;
		}
		set
		{
			m_iList = value;
		}
	}

	public List<float> fList
	{
		get
		{
			if (m_fList == null)
			{
				m_fList = new List<float>();
			}
			return m_fList;
		}
		private set
		{
			m_fList = value;
		}
	}

	public List<float> unsafe_fList
	{
		get
		{
			return m_fList;
		}
		set
		{
			m_fList = value;
		}
	}

	public List<double> dList
	{
		get
		{
			if (m_dList == null)
			{
				m_dList = new List<double>();
			}
			return m_dList;
		}
		private set
		{
			m_dList = value;
		}
	}

	public List<double> unsafe_dList
	{
		get
		{
			return m_dList;
		}
		set
		{
			m_dList = value;
		}
	}

	public List<long> lList
	{
		get
		{
			if (m_lList == null)
			{
				m_lList = new List<long>();
			}
			return m_lList;
		}
		private set
		{
			m_lList = value;
		}
	}

	public List<long> unsafe_lList
	{
		get
		{
			return m_lList;
		}
		set
		{
			m_lList = value;
		}
	}

	public List<bool> bList
	{
		get
		{
			if (m_bList == null)
			{
				m_bList = new List<bool>();
			}
			return m_bList;
		}
		private set
		{
			m_bList = value;
		}
	}

	public List<bool> unsafe_bList
	{
		get
		{
			return m_bList;
		}
		set
		{
			m_bList = value;
		}
	}

	public Dictionary<int, string> isMap
	{
		get
		{
			if (m_isMap == null)
			{
				m_isMap = new Dictionary<int, string>();
			}
			return m_isMap;
		}
		private set
		{
			m_isMap = value;
		}
	}

	public Dictionary<int, string> unsafe_isMap
	{
		get
		{
			return m_isMap;
		}
		set
		{
			m_isMap = value;
		}
	}

	public Dictionary<int, int> iiMap
	{
		get
		{
			if (m_iiMap == null)
			{
				m_iiMap = new Dictionary<int, int>();
			}
			return m_iiMap;
		}
		private set
		{
			m_iiMap = value;
		}
	}

	public Dictionary<int, int> unsafe_iiMap
	{
		get
		{
			return m_iiMap;
		}
		set
		{
			m_iiMap = value;
		}
	}

	public Dictionary<int, float> ifMap
	{
		get
		{
			if (m_ifMap == null)
			{
				m_ifMap = new Dictionary<int, float>();
			}
			return m_ifMap;
		}
		private set
		{
			m_ifMap = value;
		}
	}

	public Dictionary<int, float> unsafe_ifMap
	{
		get
		{
			return m_ifMap;
		}
		set
		{
			m_ifMap = value;
		}
	}

	public Dictionary<int, double> idMap
	{
		get
		{
			if (m_idMap == null)
			{
				m_idMap = new Dictionary<int, double>();
			}
			return m_idMap;
		}
		private set
		{
			m_idMap = value;
		}
	}

	public Dictionary<int, double> unsafe_idMap
	{
		get
		{
			return m_idMap;
		}
		set
		{
			m_idMap = value;
		}
	}

	public Dictionary<int, long> ilMap
	{
		get
		{
			if (m_ilMap == null)
			{
				m_ilMap = new Dictionary<int, long>();
			}
			return m_ilMap;
		}
		private set
		{
			m_ilMap = value;
		}
	}

	public Dictionary<int, long> unsafe_ilMap
	{
		get
		{
			return m_ilMap;
		}
		set
		{
			m_ilMap = value;
		}
	}

	public Dictionary<int, bool> ibMap
	{
		get
		{
			if (m_ibMap == null)
			{
				m_ibMap = new Dictionary<int, bool>();
			}
			return m_ibMap;
		}
		private set
		{
			m_ibMap = value;
		}
	}

	public Dictionary<int, bool> unsafe_ibMap
	{
		get
		{
			return m_ibMap;
		}
		set
		{
			m_ibMap = value;
		}
	}

	public Dictionary<string, int> siMap
	{
		get
		{
			if (m_siMap == null)
			{
				m_siMap = new Dictionary<string, int>();
			}
			return m_siMap;
		}
		private set
		{
			m_siMap = value;
		}
	}

	public Dictionary<string, int> unsafe_siMap
	{
		get
		{
			return m_siMap;
		}
		set
		{
			m_siMap = value;
		}
	}

	public Dictionary<float, int> fiMap
	{
		get
		{
			if (m_fiMap == null)
			{
				m_fiMap = new Dictionary<float, int>();
			}
			return m_fiMap;
		}
		private set
		{
			m_fiMap = value;
		}
	}

	public Dictionary<float, int> unsafe_fiMap
	{
		get
		{
			return m_fiMap;
		}
		set
		{
			m_fiMap = value;
		}
	}

	public Dictionary<double, int> diMap
	{
		get
		{
			if (m_diMap == null)
			{
				m_diMap = new Dictionary<double, int>();
			}
			return m_diMap;
		}
		private set
		{
			m_diMap = value;
		}
	}

	public Dictionary<double, int> unsafe_diMap
	{
		get
		{
			return m_diMap;
		}
		set
		{
			m_diMap = value;
		}
	}

	public Dictionary<long, int> liMap
	{
		get
		{
			if (m_liMap == null)
			{
				m_liMap = new Dictionary<long, int>();
			}
			return m_liMap;
		}
		private set
		{
			m_liMap = value;
		}
	}

	public Dictionary<long, int> unsafe_liMap
	{
		get
		{
			return m_liMap;
		}
		set
		{
			m_liMap = value;
		}
	}

	public Dictionary<bool, int> biMap
	{
		get
		{
			if (m_biMap == null)
			{
				m_biMap = new Dictionary<bool, int>();
			}
			return m_biMap;
		}
		private set
		{
			m_biMap = value;
		}
	}

	public Dictionary<bool, int> unsafe_biMap
	{
		get
		{
			return m_biMap;
		}
		set
		{
			m_biMap = value;
		}
	}

	public List<TestPOD2> pod2List
	{
		get
		{
			if (m_pod2List == null)
			{
				m_pod2List = new List<TestPOD2>();
			}
			return m_pod2List;
		}
		private set
		{
			m_pod2List = value;
		}
	}

	public List<TestPOD2> unsafe_pod2List
	{
		get
		{
			return m_pod2List;
		}
		set
		{
			m_pod2List = value;
		}
	}

	public Dictionary<TestPOD2, int> pod2iMap
	{
		get
		{
			if (m_pod2iMap == null)
			{
				m_pod2iMap = new Dictionary<TestPOD2, int>();
			}
			return m_pod2iMap;
		}
		private set
		{
			m_pod2iMap = value;
		}
	}

	public Dictionary<TestPOD2, int> unsafe_pod2iMap
	{
		get
		{
			return m_pod2iMap;
		}
		set
		{
			m_pod2iMap = value;
		}
	}

	public Dictionary<int, TestPOD2> ipod2Map
	{
		get
		{
			if (m_ipod2Map == null)
			{
				m_ipod2Map = new Dictionary<int, TestPOD2>();
			}
			return m_ipod2Map;
		}
		private set
		{
			m_ipod2Map = value;
		}
	}

	public Dictionary<int, TestPOD2> unsafe_ipod2Map
	{
		get
		{
			return m_ipod2Map;
		}
		set
		{
			m_ipod2Map = value;
		}
	}

	public TestPOD1()
	{
	}

	public TestPOD1(List<string> sList, List<int> iList, List<float> fList, List<double> dList, List<long> lList, List<bool> bList, Dictionary<int, string> isMap, Dictionary<int, int> iiMap, Dictionary<int, float> ifMap, Dictionary<int, double> idMap, Dictionary<int, long> ilMap, Dictionary<int, bool> ibMap, Dictionary<string, int> siMap, Dictionary<float, int> fiMap, Dictionary<double, int> diMap, Dictionary<long, int> liMap, Dictionary<bool, int> biMap, TestPOD2 pod2, List<TestPOD2> pod2List, Dictionary<TestPOD2, int> pod2iMap, Dictionary<int, TestPOD2> ipod2Map)
	{
		m_sList = sList;
		m_iList = iList;
		m_fList = fList;
		m_dList = dList;
		m_lList = lList;
		m_bList = bList;
		m_isMap = isMap;
		m_iiMap = iiMap;
		m_ifMap = ifMap;
		m_idMap = idMap;
		m_ilMap = ilMap;
		m_ibMap = ibMap;
		m_siMap = siMap;
		m_fiMap = fiMap;
		m_diMap = diMap;
		m_liMap = liMap;
		m_biMap = biMap;
		this.pod2 = pod2;
		m_pod2List = pod2List;
		m_pod2iMap = pod2iMap;
		m_ipod2Map = ipod2Map;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_list_string(m_sList);
		_out.Write_list_int(m_iList);
		_out.Write_list_float(m_fList);
		_out.Write_list_double(m_dList);
		_out.Write_list_long(m_lList);
		_out.Write_list_boolean(m_bList);
		_out.Write_map_int_string(m_isMap);
		_out.Write_map_int_int(m_iiMap);
		_out.Write_map_int_float(m_ifMap);
		_out.Write_map_int_double(m_idMap);
		_out.Write_map_int_long(m_ilMap);
		_out.Write_map_int_boolean(m_ibMap);
		_out.Write_map_string_int(m_siMap);
		_out.Write_map_float_int(m_fiMap);
		_out.Write_map_double_int(m_diMap);
		_out.Write_map_long_int(m_liMap);
		_out.Write_map_boolean_int(m_biMap);
		_out.Write_pod(pod2);
		_out.Write_list_pod(m_pod2List);
		_out.Write_map_pod_int(m_pod2iMap);
		_out.Write_map_int_pod(m_ipod2Map);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		m_sList = _in.Read_list_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_iList = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_fList = _in.Read_list_float();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_dList = _in.Read_list_double();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_lList = _in.Read_list_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_bList = _in.Read_list_boolean();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_isMap = _in.Read_map_int_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_iiMap = _in.Read_map_int_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_ifMap = _in.Read_map_int_float();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_idMap = _in.Read_map_int_double();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_ilMap = _in.Read_map_int_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_ibMap = _in.Read_map_int_boolean();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_siMap = _in.Read_map_string_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_fiMap = _in.Read_map_float_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_diMap = _in.Read_map_double_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_liMap = _in.Read_map_long_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_biMap = _in.Read_map_boolean_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		pod2 = _in.Read_pod(TestPOD2.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		m_pod2List = _in.Read_list_pod(TestPOD2.DynamicFactory);
		if (_in.HasRemaining())
		{
			m_pod2iMap = _in.Read_map_pod_int(TestPOD2.DynamicFactory);
			if (_in.HasRemaining())
			{
				m_ipod2Map = _in.Read_map_int_pod(TestPOD2.DynamicFactory);
			}
		}
	}

	public TestPOD1 Clone()
	{
		TestPOD1 o = DynamicFactory();
		if (m_sList != null)
		{
			o.m_sList = new List<string>(m_sList);
		}
		if (m_iList != null)
		{
			o.m_iList = new List<int>(m_iList);
		}
		if (m_fList != null)
		{
			o.m_fList = new List<float>(m_fList);
		}
		if (m_dList != null)
		{
			o.m_dList = new List<double>(m_dList);
		}
		if (m_lList != null)
		{
			o.m_lList = new List<long>(m_lList);
		}
		if (m_bList != null)
		{
			o.m_bList = new List<bool>(m_bList);
		}
		if (m_isMap != null)
		{
			o.m_isMap = new Dictionary<int, string>(m_isMap);
		}
		if (m_iiMap != null)
		{
			o.m_iiMap = new Dictionary<int, int>(m_iiMap);
		}
		if (m_ifMap != null)
		{
			o.m_ifMap = new Dictionary<int, float>(m_ifMap);
		}
		if (m_idMap != null)
		{
			o.m_idMap = new Dictionary<int, double>(m_idMap);
		}
		if (m_ilMap != null)
		{
			o.m_ilMap = new Dictionary<int, long>(m_ilMap);
		}
		if (m_ibMap != null)
		{
			o.m_ibMap = new Dictionary<int, bool>(m_ibMap);
		}
		if (m_siMap != null)
		{
			o.m_siMap = new Dictionary<string, int>(m_siMap);
		}
		if (m_fiMap != null)
		{
			o.m_fiMap = new Dictionary<float, int>(m_fiMap);
		}
		if (m_diMap != null)
		{
			o.m_diMap = new Dictionary<double, int>(m_diMap);
		}
		if (m_liMap != null)
		{
			o.m_liMap = new Dictionary<long, int>(m_liMap);
		}
		if (m_biMap != null)
		{
			o.m_biMap = new Dictionary<bool, int>(m_biMap);
		}
		if (pod2 != null)
		{
			o.pod2 = pod2.Clone();
		}
		if (m_pod2List != null)
		{
			o.m_pod2List = m_pod2List.ConvertAll((TestPOD2 testPOD) => testPOD?.Clone());
		}
		if (m_pod2iMap != null)
		{
			o.m_pod2iMap = new Dictionary<TestPOD2, int>();
			m_pod2iMap.ToList().ForEach((KeyValuePair<TestPOD2, int> kv) =>
			{
				o.m_pod2iMap.Add(kv.Key?.Clone(), kv.Value);
			});
		}
		if (m_ipod2Map != null)
		{
			o.m_ipod2Map = new Dictionary<int, TestPOD2>();
			m_ipod2Map.ToList().ForEach((KeyValuePair<int, TestPOD2> kv) =>
			{
				o.m_ipod2Map.Add(kv.Key, kv.Value?.Clone());
			});
		}
		return o;
	}

	public void Clear()
	{
		m_sList = null;
		m_iList = null;
		m_fList = null;
		m_dList = null;
		m_lList = null;
		m_bList = null;
		m_isMap = null;
		m_iiMap = null;
		m_ifMap = null;
		m_idMap = null;
		m_ilMap = null;
		m_ibMap = null;
		m_siMap = null;
		m_fiMap = null;
		m_diMap = null;
		m_liMap = null;
		m_biMap = null;
		pod2 = null;
		m_pod2List = null;
		m_pod2iMap = null;
		m_ipod2Map = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TestPOD1 [");
		stringBuilder.Append("sList=");
		stringBuilder.Append(ListExtensions.ToString(m_sList));
		stringBuilder.Append(", iList=");
		stringBuilder.Append(ListExtensions.ToString(m_iList));
		stringBuilder.Append(", fList=");
		stringBuilder.Append(ListExtensions.ToString(m_fList));
		stringBuilder.Append(", dList=");
		stringBuilder.Append(ListExtensions.ToString(m_dList));
		stringBuilder.Append(", lList=");
		stringBuilder.Append(ListExtensions.ToString(m_lList));
		stringBuilder.Append(", bList=");
		stringBuilder.Append(ListExtensions.ToString(m_bList));
		stringBuilder.Append(", isMap=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_isMap));
		stringBuilder.Append(", iiMap=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_iiMap));
		stringBuilder.Append(", ifMap=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_ifMap));
		stringBuilder.Append(", idMap=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_idMap));
		stringBuilder.Append(", ilMap=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_ilMap));
		stringBuilder.Append(", ibMap=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_ibMap));
		stringBuilder.Append(", siMap=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_siMap));
		stringBuilder.Append(", fiMap=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_fiMap));
		stringBuilder.Append(", diMap=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_diMap));
		stringBuilder.Append(", liMap=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_liMap));
		stringBuilder.Append(", biMap=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_biMap));
		stringBuilder.Append(", pod2=");
		stringBuilder.Append(pod2);
		stringBuilder.Append(", pod2List=");
		stringBuilder.Append(ListExtensions.ToString(m_pod2List));
		stringBuilder.Append(", pod2iMap=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_pod2iMap));
		stringBuilder.Append(", ipod2Map=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_ipod2Map));
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

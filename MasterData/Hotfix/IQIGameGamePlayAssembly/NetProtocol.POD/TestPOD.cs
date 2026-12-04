using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class TestPOD : IPOD
{
	public static readonly Func<TestPOD> FACTORY = () => new TestPOD();

	public static Func<TestPOD> DynamicFactory = FACTORY;

	private List<TestPOD1> m_pod1List;

	private Dictionary<TestPOD1, int> m_pod1iMap;

	private Dictionary<int, TestPOD1> m_ipod1Map;

	private Dictionary<TestPOD1, TestPOD2> m_pod1pod2Map;

	public uint a1;

	public ushort a2;

	public byte a3;

	public TestPOD1 pod1;

	private Dictionary<uint, TestPOD1> m_a4;

	private Dictionary<TestPOD1, uint> m_a5;

	private Dictionary<ushort, TestPOD1> m_a6;

	private Dictionary<TestPOD1, ushort> m_a7;

	private Dictionary<byte, TestPOD1> m_a8;

	private Dictionary<TestPOD1, byte> m_a9;

	private List<uint> m_a10;

	private List<ushort> m_a11;

	private List<byte> m_a12;

	public byte[] a13;

	private List<byte[]> m_a14;

	private Dictionary<int, byte[]> m_a15;

	public sbyte a16;

	private Dictionary<sbyte, int> m_a17;

	private Dictionary<int, sbyte> m_a18;

	public List<TestPOD1> pod1List
	{
		get
		{
			if (m_pod1List == null)
			{
				m_pod1List = new List<TestPOD1>();
			}
			return m_pod1List;
		}
		private set
		{
			m_pod1List = value;
		}
	}

	public List<TestPOD1> unsafe_pod1List
	{
		get
		{
			return m_pod1List;
		}
		set
		{
			m_pod1List = value;
		}
	}

	public Dictionary<TestPOD1, int> pod1iMap
	{
		get
		{
			if (m_pod1iMap == null)
			{
				m_pod1iMap = new Dictionary<TestPOD1, int>();
			}
			return m_pod1iMap;
		}
		private set
		{
			m_pod1iMap = value;
		}
	}

	public Dictionary<TestPOD1, int> unsafe_pod1iMap
	{
		get
		{
			return m_pod1iMap;
		}
		set
		{
			m_pod1iMap = value;
		}
	}

	public Dictionary<int, TestPOD1> ipod1Map
	{
		get
		{
			if (m_ipod1Map == null)
			{
				m_ipod1Map = new Dictionary<int, TestPOD1>();
			}
			return m_ipod1Map;
		}
		private set
		{
			m_ipod1Map = value;
		}
	}

	public Dictionary<int, TestPOD1> unsafe_ipod1Map
	{
		get
		{
			return m_ipod1Map;
		}
		set
		{
			m_ipod1Map = value;
		}
	}

	public Dictionary<TestPOD1, TestPOD2> pod1pod2Map
	{
		get
		{
			if (m_pod1pod2Map == null)
			{
				m_pod1pod2Map = new Dictionary<TestPOD1, TestPOD2>();
			}
			return m_pod1pod2Map;
		}
		private set
		{
			m_pod1pod2Map = value;
		}
	}

	public Dictionary<TestPOD1, TestPOD2> unsafe_pod1pod2Map
	{
		get
		{
			return m_pod1pod2Map;
		}
		set
		{
			m_pod1pod2Map = value;
		}
	}

	public Dictionary<uint, TestPOD1> a4
	{
		get
		{
			if (m_a4 == null)
			{
				m_a4 = new Dictionary<uint, TestPOD1>();
			}
			return m_a4;
		}
		private set
		{
			m_a4 = value;
		}
	}

	public Dictionary<uint, TestPOD1> unsafe_a4
	{
		get
		{
			return m_a4;
		}
		set
		{
			m_a4 = value;
		}
	}

	public Dictionary<TestPOD1, uint> a5
	{
		get
		{
			if (m_a5 == null)
			{
				m_a5 = new Dictionary<TestPOD1, uint>();
			}
			return m_a5;
		}
		private set
		{
			m_a5 = value;
		}
	}

	public Dictionary<TestPOD1, uint> unsafe_a5
	{
		get
		{
			return m_a5;
		}
		set
		{
			m_a5 = value;
		}
	}

	public Dictionary<ushort, TestPOD1> a6
	{
		get
		{
			if (m_a6 == null)
			{
				m_a6 = new Dictionary<ushort, TestPOD1>();
			}
			return m_a6;
		}
		private set
		{
			m_a6 = value;
		}
	}

	public Dictionary<ushort, TestPOD1> unsafe_a6
	{
		get
		{
			return m_a6;
		}
		set
		{
			m_a6 = value;
		}
	}

	public Dictionary<TestPOD1, ushort> a7
	{
		get
		{
			if (m_a7 == null)
			{
				m_a7 = new Dictionary<TestPOD1, ushort>();
			}
			return m_a7;
		}
		private set
		{
			m_a7 = value;
		}
	}

	public Dictionary<TestPOD1, ushort> unsafe_a7
	{
		get
		{
			return m_a7;
		}
		set
		{
			m_a7 = value;
		}
	}

	public Dictionary<byte, TestPOD1> a8
	{
		get
		{
			if (m_a8 == null)
			{
				m_a8 = new Dictionary<byte, TestPOD1>();
			}
			return m_a8;
		}
		private set
		{
			m_a8 = value;
		}
	}

	public Dictionary<byte, TestPOD1> unsafe_a8
	{
		get
		{
			return m_a8;
		}
		set
		{
			m_a8 = value;
		}
	}

	public Dictionary<TestPOD1, byte> a9
	{
		get
		{
			if (m_a9 == null)
			{
				m_a9 = new Dictionary<TestPOD1, byte>();
			}
			return m_a9;
		}
		private set
		{
			m_a9 = value;
		}
	}

	public Dictionary<TestPOD1, byte> unsafe_a9
	{
		get
		{
			return m_a9;
		}
		set
		{
			m_a9 = value;
		}
	}

	public List<uint> a10
	{
		get
		{
			if (m_a10 == null)
			{
				m_a10 = new List<uint>();
			}
			return m_a10;
		}
		private set
		{
			m_a10 = value;
		}
	}

	public List<uint> unsafe_a10
	{
		get
		{
			return m_a10;
		}
		set
		{
			m_a10 = value;
		}
	}

	public List<ushort> a11
	{
		get
		{
			if (m_a11 == null)
			{
				m_a11 = new List<ushort>();
			}
			return m_a11;
		}
		private set
		{
			m_a11 = value;
		}
	}

	public List<ushort> unsafe_a11
	{
		get
		{
			return m_a11;
		}
		set
		{
			m_a11 = value;
		}
	}

	public List<byte> a12
	{
		get
		{
			if (m_a12 == null)
			{
				m_a12 = new List<byte>();
			}
			return m_a12;
		}
		private set
		{
			m_a12 = value;
		}
	}

	public List<byte> unsafe_a12
	{
		get
		{
			return m_a12;
		}
		set
		{
			m_a12 = value;
		}
	}

	public List<byte[]> a14
	{
		get
		{
			if (m_a14 == null)
			{
				m_a14 = new List<byte[]>();
			}
			return m_a14;
		}
		private set
		{
			m_a14 = value;
		}
	}

	public List<byte[]> unsafe_a14
	{
		get
		{
			return m_a14;
		}
		set
		{
			m_a14 = value;
		}
	}

	public Dictionary<int, byte[]> a15
	{
		get
		{
			if (m_a15 == null)
			{
				m_a15 = new Dictionary<int, byte[]>();
			}
			return m_a15;
		}
		private set
		{
			m_a15 = value;
		}
	}

	public Dictionary<int, byte[]> unsafe_a15
	{
		get
		{
			return m_a15;
		}
		set
		{
			m_a15 = value;
		}
	}

	public Dictionary<sbyte, int> a17
	{
		get
		{
			if (m_a17 == null)
			{
				m_a17 = new Dictionary<sbyte, int>();
			}
			return m_a17;
		}
		private set
		{
			m_a17 = value;
		}
	}

	public Dictionary<sbyte, int> unsafe_a17
	{
		get
		{
			return m_a17;
		}
		set
		{
			m_a17 = value;
		}
	}

	public Dictionary<int, sbyte> a18
	{
		get
		{
			if (m_a18 == null)
			{
				m_a18 = new Dictionary<int, sbyte>();
			}
			return m_a18;
		}
		private set
		{
			m_a18 = value;
		}
	}

	public Dictionary<int, sbyte> unsafe_a18
	{
		get
		{
			return m_a18;
		}
		set
		{
			m_a18 = value;
		}
	}

	public TestPOD()
	{
	}

	public TestPOD(List<TestPOD1> pod1List, Dictionary<TestPOD1, int> pod1iMap, Dictionary<int, TestPOD1> ipod1Map, Dictionary<TestPOD1, TestPOD2> pod1pod2Map, uint a1, ushort a2, byte a3, TestPOD1 pod1, Dictionary<uint, TestPOD1> a4, Dictionary<TestPOD1, uint> a5, Dictionary<ushort, TestPOD1> a6, Dictionary<TestPOD1, ushort> a7, Dictionary<byte, TestPOD1> a8, Dictionary<TestPOD1, byte> a9, List<uint> a10, List<ushort> a11, List<byte> a12, byte[] a13, List<byte[]> a14, Dictionary<int, byte[]> a15, sbyte a16, Dictionary<sbyte, int> a17, Dictionary<int, sbyte> a18)
	{
		m_pod1List = pod1List;
		m_pod1iMap = pod1iMap;
		m_ipod1Map = ipod1Map;
		m_pod1pod2Map = pod1pod2Map;
		this.a1 = a1;
		this.a2 = a2;
		this.a3 = a3;
		this.pod1 = pod1;
		m_a4 = a4;
		m_a5 = a5;
		m_a6 = a6;
		m_a7 = a7;
		m_a8 = a8;
		m_a9 = a9;
		m_a10 = a10;
		m_a11 = a11;
		m_a12 = a12;
		this.a13 = a13;
		m_a14 = a14;
		m_a15 = a15;
		this.a16 = a16;
		m_a17 = a17;
		m_a18 = a18;
	}

	public void Serial(SOutputStream _out)
	{
		if (m_pod1List != null)
		{
			_out.WriteByte(2);
			_out.Write_list_pod(m_pod1List);
		}
		if (m_pod1iMap != null)
		{
			_out.WriteByte(3);
			_out.Write_map_pod_int(m_pod1iMap);
		}
		if (m_ipod1Map != null)
		{
			_out.WriteByte(4);
			_out.Write_map_int_pod(m_ipod1Map);
		}
		if (m_pod1pod2Map != null)
		{
			_out.WriteByte(5);
			_out.Write_map_pod_pod(m_pod1pod2Map);
		}
		if (a1 != 0)
		{
			_out.WriteByte(6);
			_out.Write_uint(a1);
		}
		if (a2 != 0)
		{
			_out.WriteByte(7);
			_out.Write_ushort(a2);
		}
		if (a3 != 0)
		{
			_out.WriteByte(8);
			_out.Write_ubyte(a3);
		}
		if (pod1 != null)
		{
			_out.WriteByte(1);
			_out.Write_pod(pod1);
		}
		if (m_a4 != null)
		{
			_out.WriteByte(9);
			_out.Write_map_uint_pod(m_a4);
		}
		if (m_a5 != null)
		{
			_out.WriteByte(10);
			_out.Write_map_pod_uint(m_a5);
		}
		if (m_a6 != null)
		{
			_out.WriteByte(11);
			_out.Write_map_ushort_pod(m_a6);
		}
		if (m_a7 != null)
		{
			_out.WriteByte(12);
			_out.Write_map_pod_ushort(m_a7);
		}
		if (m_a8 != null)
		{
			_out.WriteByte(13);
			_out.Write_map_ubyte_pod(m_a8);
		}
		if (m_a9 != null)
		{
			_out.WriteByte(14);
			_out.Write_map_pod_ubyte(m_a9);
		}
		if (m_a10 != null)
		{
			_out.WriteByte(15);
			_out.Write_list_uint(m_a10);
		}
		if (m_a11 != null)
		{
			_out.WriteByte(16);
			_out.Write_list_ushort(m_a11);
		}
		if (m_a12 != null)
		{
			_out.WriteByte(17);
			_out.Write_list_ubyte(m_a12);
		}
		if (a13 != null)
		{
			_out.WriteByte(18);
			_out.Write_bytes(a13);
		}
		if (m_a14 != null)
		{
			_out.WriteByte(19);
			_out.Write_list_bytes(m_a14);
		}
		if (m_a15 != null)
		{
			_out.WriteByte(20);
			_out.Write_map_int_bytes(m_a15);
		}
		if (a16 != 0)
		{
			_out.WriteByte(21);
			_out.Write_byte(a16);
		}
		if (m_a17 != null)
		{
			_out.WriteByte(123);
			_out.Write_map_byte_int(m_a17);
		}
		if (m_a18 != null)
		{
			_out.WriteByte(124);
			_out.Write_map_int_byte(m_a18);
		}
	}

	public void UnSerial(SInputStream _in)
	{
		while (_in.HasRemaining())
		{
			switch ((int)_in.ReadByte())
			{
			case 2:
				m_pod1List = _in.Read_list_pod(TestPOD1.DynamicFactory);
				break;
			case 3:
				m_pod1iMap = _in.Read_map_pod_int(TestPOD1.DynamicFactory);
				break;
			case 4:
				m_ipod1Map = _in.Read_map_int_pod(TestPOD1.DynamicFactory);
				break;
			case 5:
				m_pod1pod2Map = _in.Read_map_pod_pod(TestPOD1.DynamicFactory, TestPOD2.DynamicFactory);
				break;
			case 6:
				a1 = _in.Read_uint();
				break;
			case 7:
				a2 = _in.Read_ushort();
				break;
			case 8:
				a3 = _in.Read_ubyte();
				break;
			case 1:
				pod1 = _in.Read_pod(TestPOD1.DynamicFactory);
				break;
			case 9:
				m_a4 = _in.Read_map_uint_pod(TestPOD1.DynamicFactory);
				break;
			case 10:
				m_a5 = _in.Read_map_pod_uint(TestPOD1.DynamicFactory);
				break;
			case 11:
				m_a6 = _in.Read_map_ushort_pod(TestPOD1.DynamicFactory);
				break;
			case 12:
				m_a7 = _in.Read_map_pod_ushort(TestPOD1.DynamicFactory);
				break;
			case 13:
				m_a8 = _in.Read_map_ubyte_pod(TestPOD1.DynamicFactory);
				break;
			case 14:
				m_a9 = _in.Read_map_pod_ubyte(TestPOD1.DynamicFactory);
				break;
			case 15:
				m_a10 = _in.Read_list_uint();
				break;
			case 16:
				m_a11 = _in.Read_list_ushort();
				break;
			case 17:
				m_a12 = _in.Read_list_ubyte();
				break;
			case 18:
				a13 = _in.Read_bytes();
				break;
			case 19:
				m_a14 = _in.Read_list_bytes();
				break;
			case 20:
				m_a15 = _in.Read_map_int_bytes();
				break;
			case 21:
				a16 = _in.Read_byte();
				break;
			case 123:
				m_a17 = _in.Read_map_byte_int();
				break;
			case 124:
				m_a18 = _in.Read_map_int_byte();
				break;
			default:
				_in.SkipBinary();
				break;
			}
		}
	}

	public TestPOD Clone()
	{
		TestPOD o = DynamicFactory();
		if (m_pod1List != null)
		{
			o.m_pod1List = m_pod1List.ConvertAll((TestPOD1 testPOD) => testPOD?.Clone());
		}
		if (m_pod1iMap != null)
		{
			o.m_pod1iMap = new Dictionary<TestPOD1, int>();
			m_pod1iMap.ToList().ForEach((KeyValuePair<TestPOD1, int> kv) =>
			{
				o.m_pod1iMap.Add(kv.Key?.Clone(), kv.Value);
			});
		}
		if (m_ipod1Map != null)
		{
			o.m_ipod1Map = new Dictionary<int, TestPOD1>();
			m_ipod1Map.ToList().ForEach((KeyValuePair<int, TestPOD1> kv) =>
			{
				o.m_ipod1Map.Add(kv.Key, kv.Value?.Clone());
			});
		}
		if (m_pod1pod2Map != null)
		{
			o.m_pod1pod2Map = new Dictionary<TestPOD1, TestPOD2>();
			m_pod1pod2Map.ToList().ForEach((KeyValuePair<TestPOD1, TestPOD2> kv) =>
			{
				o.m_pod1pod2Map.Add(kv.Key?.Clone(), kv.Value?.Clone());
			});
		}
		o.a1 = a1;
		o.a2 = a2;
		o.a3 = a3;
		if (pod1 != null)
		{
			o.pod1 = pod1.Clone();
		}
		if (m_a4 != null)
		{
			o.m_a4 = new Dictionary<uint, TestPOD1>();
			m_a4.ToList().ForEach((KeyValuePair<uint, TestPOD1> kv) =>
			{
				o.m_a4.Add(kv.Key, kv.Value?.Clone());
			});
		}
		if (m_a5 != null)
		{
			o.m_a5 = new Dictionary<TestPOD1, uint>();
			m_a5.ToList().ForEach((KeyValuePair<TestPOD1, uint> kv) =>
			{
				o.m_a5.Add(kv.Key?.Clone(), kv.Value);
			});
		}
		if (m_a6 != null)
		{
			o.m_a6 = new Dictionary<ushort, TestPOD1>();
			m_a6.ToList().ForEach((KeyValuePair<ushort, TestPOD1> kv) =>
			{
				o.m_a6.Add(kv.Key, kv.Value?.Clone());
			});
		}
		if (m_a7 != null)
		{
			o.m_a7 = new Dictionary<TestPOD1, ushort>();
			m_a7.ToList().ForEach((KeyValuePair<TestPOD1, ushort> kv) =>
			{
				o.m_a7.Add(kv.Key?.Clone(), kv.Value);
			});
		}
		if (m_a8 != null)
		{
			o.m_a8 = new Dictionary<byte, TestPOD1>();
			m_a8.ToList().ForEach((KeyValuePair<byte, TestPOD1> kv) =>
			{
				o.m_a8.Add(kv.Key, kv.Value?.Clone());
			});
		}
		if (m_a9 != null)
		{
			o.m_a9 = new Dictionary<TestPOD1, byte>();
			m_a9.ToList().ForEach((KeyValuePair<TestPOD1, byte> kv) =>
			{
				o.m_a9.Add(kv.Key?.Clone(), kv.Value);
			});
		}
		if (m_a10 != null)
		{
			o.m_a10 = new List<uint>(m_a10);
		}
		if (m_a11 != null)
		{
			o.m_a11 = new List<ushort>(m_a11);
		}
		if (m_a12 != null)
		{
			o.m_a12 = new List<byte>(m_a12);
		}
		if (a13 != null)
		{
			o.a13 = (byte[])a13.Clone();
		}
		if (m_a14 != null)
		{
			o.m_a14 = m_a14.ConvertAll((byte[] array) => (byte[])array?.Clone());
		}
		if (m_a15 != null)
		{
			o.m_a15 = new Dictionary<int, byte[]>();
			m_a15.ToList().ForEach((KeyValuePair<int, byte[]> kv) =>
			{
				o.m_a15.Add(kv.Key, (byte[])kv.Value?.Clone());
			});
		}
		o.a16 = a16;
		if (m_a17 != null)
		{
			o.m_a17 = new Dictionary<sbyte, int>(m_a17);
		}
		if (m_a18 != null)
		{
			o.m_a18 = new Dictionary<int, sbyte>(m_a18);
		}
		return o;
	}

	public void Clear()
	{
		m_pod1List = null;
		m_pod1iMap = null;
		m_ipod1Map = null;
		m_pod1pod2Map = null;
		a1 = 0u;
		a2 = 0;
		a3 = 0;
		pod1 = null;
		m_a4 = null;
		m_a5 = null;
		m_a6 = null;
		m_a7 = null;
		m_a8 = null;
		m_a9 = null;
		m_a10 = null;
		m_a11 = null;
		m_a12 = null;
		a13 = null;
		m_a14 = null;
		m_a15 = null;
		a16 = 0;
		m_a17 = null;
		m_a18 = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TestPOD [");
		stringBuilder.Append("pod1List=");
		stringBuilder.Append(ListExtensions.ToString(m_pod1List));
		stringBuilder.Append(", pod1iMap=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_pod1iMap));
		stringBuilder.Append(", ipod1Map=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_ipod1Map));
		stringBuilder.Append(", pod1pod2Map=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_pod1pod2Map));
		stringBuilder.Append(", a1=");
		stringBuilder.Append(a1);
		stringBuilder.Append(", a2=");
		stringBuilder.Append(a2);
		stringBuilder.Append(", a3=");
		stringBuilder.Append(a3);
		stringBuilder.Append(", pod1=");
		stringBuilder.Append(pod1);
		stringBuilder.Append(", a4=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_a4));
		stringBuilder.Append(", a5=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_a5));
		stringBuilder.Append(", a6=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_a6));
		stringBuilder.Append(", a7=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_a7));
		stringBuilder.Append(", a8=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_a8));
		stringBuilder.Append(", a9=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_a9));
		stringBuilder.Append(", a10=");
		stringBuilder.Append(ListExtensions.ToString(m_a10));
		stringBuilder.Append(", a11=");
		stringBuilder.Append(ListExtensions.ToString(m_a11));
		stringBuilder.Append(", a12=");
		stringBuilder.Append(ListExtensions.ToString(m_a12));
		stringBuilder.Append(", a13=");
		stringBuilder.Append(a13);
		stringBuilder.Append(", a14=");
		stringBuilder.Append(ListExtensions.ToString(m_a14));
		stringBuilder.Append(", a15=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_a15));
		stringBuilder.Append(", a16=");
		stringBuilder.Append(a16);
		stringBuilder.Append(", a17=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_a17));
		stringBuilder.Append(", a18=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_a18));
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

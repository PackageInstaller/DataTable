using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security;
using System.Text;
using MiniXml;
using UnityEngine;

namespace behaviac;

public class AgentMeta
{
	private class TypeCreator
	{
		public delegate ICustomizedProperty PropertyCreator(uint p1, string p2, string p3);

		public delegate ICustomizedProperty ArrayItemPropertyCreator(uint p1, string p2);

		public delegate IInstanceMember InstancePropertyCreator(string p1, IInstanceMember p2, uint p3);

		public delegate IInstanceMember InstanceConstCreator(string p1, string p2);

		public delegate ICustomizedProperty CustomizedPropertyCreator(uint p1, string p2, string p3);

		public delegate ICustomizedProperty CustomizedArrayItemPropertyCreator(uint p1, string p2);

		private PropertyCreator _0024fe;

		private ArrayItemPropertyCreator _0024Fe;

		private InstancePropertyCreator _0024ge;

		private InstanceConstCreator _0024Ge;

		private CustomizedPropertyCreator _0024he;

		private CustomizedArrayItemPropertyCreator _0024He;

		public TypeCreator(PropertyCreator p1, ArrayItemPropertyCreator p2, InstancePropertyCreator p3, InstanceConstCreator p4, CustomizedPropertyCreator p5, CustomizedArrayItemPropertyCreator p6)
		{
			_0024fe = p1;
			_0024Fe = p2;
			_0024ge = p3;
			_0024Ge = p4;
			_0024he = p5;
			_0024He = p6;
		}

		public ICustomizedProperty _0024bc(uint p1, string p2, string p3)
		{
			return _0024fe(p1, p2, p3);
		}

		public ICustomizedProperty _0024Bc(uint p1, string p2)
		{
			return _0024Fe(p1, p2);
		}

		public IInstanceMember _0024cc(string p1, IInstanceMember p2, uint p3)
		{
			return _0024ge(p1, p2, p3);
		}

		public IInstanceMember _0024Cc(string p1, string p2)
		{
			return _0024Ge(p1, p2);
		}

		public ICustomizedProperty _0024dc(uint p1, string p2, string p3)
		{
			return _0024he(p1, p2, p3);
		}

		public ICustomizedProperty _0024Dc(uint p1, string p2)
		{
			return _0024He(p1, p2);
		}
	}

	private Dictionary<uint, IProperty> _0024ZD = new Dictionary<uint, IProperty>();

	private Dictionary<uint, ICustomizedProperty> _0024ae = new Dictionary<uint, ICustomizedProperty>();

	private Dictionary<uint, ICustomizedProperty> _0024Ae = new Dictionary<uint, ICustomizedProperty>();

	private Dictionary<uint, IInstantiatedVariable> _0024be;

	private Dictionary<uint, IMethod> _0024Be = new Dictionary<uint, IMethod>();

	private static Dictionary<uint, AgentMeta> _0024ce = new Dictionary<uint, AgentMeta>();

	private static Dictionary<string, TypeCreator> _0024Ce = new Dictionary<string, TypeCreator>();

	private static Dictionary<string, Type> _0024de = new Dictionary<string, Type>();

	private static uint _0024De = 0u;

	private uint _0024ee;

	private static BehaviorLoader _0024Ee;

	public static uint TotalSignature
	{
		get
		{
			return _0024De;
		}
		set
		{
			_0024De = value;
		}
	}

	public uint Signature => _0024ee;

	public static Dictionary<uint, AgentMeta> _AgentMetas_ => _0024ce;

	public static BehaviorLoader _BehaviorLoader_
	{
		set
		{
			_0024Ee = value;
		}
	}

	public AgentMeta(uint p1 = 0u)
	{
		_0024ee = p1;
	}

	public static void _0024EB()
	{
		_0024TB();
		Type type = Type.GetType("behaviac.BehaviorLoaderImplement");
		if (type == null)
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				type = assemblies[i].GetType("behaviac.BehaviorLoaderImplement");
				if (type != null)
				{
					break;
				}
			}
		}
		if (type != null)
		{
			_0024Ee = (BehaviorLoader)Activator.CreateInstance(type);
			_0024Ee._0024Bzc();
		}
		_0024XB();
	}

	public static void _0024fB()
	{
		_0024uB();
		if (_0024Ee != null)
		{
			_0024Ee._0024czc();
		}
		_0024ce.Clear();
		_0024Ce.Clear();
	}

	public static Type _0024FB(string p1)
	{
		if (_0024de.ContainsKey(p1))
		{
			return _0024de.get_Item(p1);
		}
		return null;
	}

	public static AgentMeta _0024gB(uint p1)
	{
		if (_0024ce.ContainsKey(p1))
		{
			return _0024ce.get_Item(p1);
		}
		return null;
	}

	public Dictionary<uint, IInstantiatedVariable> _0024GB()
	{
		Dictionary<uint, IInstantiatedVariable> dictionary = new Dictionary<uint, IInstantiatedVariable>();
		Dictionary<uint, ICustomizedProperty>.KeyCollection.Enumerator enumerator = _0024ae.Keys.GetEnumerator();
		while (enumerator.MoveNext())
		{
			uint current = enumerator.Current;
			ICustomizedProperty customizedProperty = _0024ae.get_Item(current);
			dictionary.set_Item(current, customizedProperty._0024Qzc());
		}
		if (_0024be == null)
		{
			_0024be = new Dictionary<uint, IInstantiatedVariable>();
			Dictionary<uint, ICustomizedProperty>.KeyCollection.Enumerator enumerator2 = _0024Ae.Keys.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				uint current2 = enumerator2.Current;
				ICustomizedProperty customizedProperty2 = _0024Ae.get_Item(current2);
				_0024be.set_Item(current2, customizedProperty2._0024Qzc());
			}
		}
		Dictionary<uint, IInstantiatedVariable>.KeyCollection.Enumerator enumerator3 = _0024be.Keys.GetEnumerator();
		while (enumerator3.MoveNext())
		{
			uint current3 = enumerator3.Current;
			IInstantiatedVariable value = _0024be.get_Item(current3);
			dictionary.set_Item(current3, value);
		}
		return dictionary;
	}

	public void _0024hB(uint p1, IProperty p2)
	{
		_0024ZD.set_Item(p1, p2);
	}

	public void _0024HB(uint p1, ICustomizedProperty p2)
	{
		_0024ae.set_Item(p1, p2);
	}

	public void _0024iB(uint p1, ICustomizedProperty p2)
	{
		_0024Ae.set_Item(p1, p2);
	}

	public void _0024IB(uint p1, IMethod p2)
	{
		_0024Be.set_Item(p1, p2);
	}

	public IProperty _0024jB(uint p1)
	{
		if (_0024Ae.ContainsKey(p1))
		{
			return _0024Ae.get_Item(p1);
		}
		if (_0024ae.ContainsKey(p1))
		{
			return _0024ae.get_Item(p1);
		}
		if (_0024ZD.ContainsKey(p1))
		{
			return _0024ZD.get_Item(p1);
		}
		return null;
	}

	public IProperty _0024JB(uint p1)
	{
		if (_0024ZD.ContainsKey(p1))
		{
			return _0024ZD.get_Item(p1);
		}
		return null;
	}

	public Dictionary<uint, IProperty> _0024kB()
	{
		return _0024ZD;
	}

	public IMethod _0024KB(uint p1)
	{
		if (_0024Be.ContainsKey(p1))
		{
			return _0024Be.get_Item(p1);
		}
		return null;
	}

	public static string _0024lB(string p1)
	{
		p1 = p1.Replace("*", "");
		return p1;
	}

	public static ICustomizedProperty _0024LB(string p1, uint p2, string p3, string p4)
	{
		p1 = _0024lB(p1);
		if (_0024Ce.ContainsKey(p1))
		{
			return _0024Ce.get_Item(p1)._0024bc(p2, p3, p4);
		}
		return null;
	}

	public static ICustomizedProperty _0024mB(string p1, uint p2, string p3)
	{
		p1 = _0024lB(p1);
		if (_0024Ce.ContainsKey(p1))
		{
			return _0024Ce.get_Item(p1)._0024Bc(p2, p3);
		}
		return null;
	}

	public static IInstanceMember _0024MB(string p1, string p2, IInstanceMember p3, uint p4)
	{
		p1 = _0024lB(p1);
		if (_0024Ce.ContainsKey(p1))
		{
			return _0024Ce.get_Item(p1)._0024cc(p2, p3, p4);
		}
		return null;
	}

	public static IInstanceMember _0024nB(string p1, string p2)
	{
		p1 = _0024lB(p1);
		if (_0024Ce.ContainsKey(p1))
		{
			return _0024Ce.get_Item(p1)._0024Cc(p1, p2);
		}
		return null;
	}

	public static ICustomizedProperty _0024NB(string p1, uint p2, string p3, string p4)
	{
		p1 = _0024lB(p1);
		if (_0024Ce.ContainsKey(p1))
		{
			return _0024Ce.get_Item(p1)._0024dc(p2, p3, p4);
		}
		return null;
	}

	public static ICustomizedProperty _0024oB(string p1, uint p2, string p3)
	{
		p1 = _0024lB(p1);
		if (_0024Ce.ContainsKey(p1))
		{
			return _0024Ce.get_Item(p1)._0024Dc(p2, p3);
		}
		return null;
	}

	public static object _0024OB(string p1, string p2)
	{
		bool p3 = false;
		Type type = Utils._0024kC(p1, ref p3);
		if (p3 || !Utils._0024pC(type))
		{
			if (!string.IsNullOrEmpty(p2))
			{
				return StringUtils._0024yC(type, p2, p3);
			}
			if (type == typeof(string))
			{
				return string.Empty;
			}
		}
		return null;
	}

	public static string _0024pB(string p1, ref string p2, ref string p3)
	{
		int num = p1.IndexOf('.');
		if (num != -1)
		{
			p2 = p1.Substring(0, num).Replace("::", ".");
			string text = p1.Substring(num + 1);
			int num2 = text.LastIndexOf(':');
			p3 = text.Substring(0, num2 - 1).Replace("::", ".");
			return text.Substring(num2 + 1);
		}
		return p1;
	}

	public static ICustomizedProperty _0024PB<T>(uint p1, string p2, string p3)
	{
		return new CCustomizedProperty<T>(p1, p2, p3);
	}

	public static ICustomizedProperty _0024qB<T>(uint p1, string p2)
	{
		return new CCustomizedArrayItemProperty<T>(p1, p2);
	}

	public static IInstanceMember _0024QB<T>(string p1, IInstanceMember p2, uint p3)
	{
		return new CInstanceCustomizedProperty<T>(p1, p2, p3);
	}

	public static IInstanceMember _0024rB<T>(string p1, string p2)
	{
		return new CInstanceConst<T>(p1, p2);
	}

	public static ICustomizedProperty _0024RB<T>(uint p1, string p2, string p3)
	{
		return new CCustomizedProperty<T>(p1, p2, p3);
	}

	public static ICustomizedProperty _0024sB<T>(uint p1, string p2)
	{
		return new CCustomizedArrayItemProperty<T>(p1, p2);
	}

	public static bool _0024SB<T>(string p1)
	{
		p1 = p1.Replace("::", ".");
		TypeCreator value = new TypeCreator((uint p2, string p3, string p4) => new CCustomizedProperty<T>(p2, p3, p4), (uint p2, string p3) => new CCustomizedArrayItemProperty<T>(p2, p3), (string p2, IInstanceMember p3, uint p4) => new CInstanceCustomizedProperty<T>(p2, p3, p4), (string p2, string p3) => new CInstanceConst<T>(p2, p3), (uint p2, string p3, string p4) => new CCustomizedProperty<T>(p2, p3, p4), (uint p2, string p3) => new CCustomizedArrayItemProperty<T>(p2, p3));
		_0024Ce.set_Item(p1, value);
		string key = $"vector<{p1}>";
		TypeCreator value2 = new TypeCreator(_0024PB<List<T>>, _0024qB<List<T>>, _0024QB<List<T>>, _0024rB<List<T>>, _0024RB<List<T>>, _0024sB<List<T>>);
		_0024Ce.set_Item(key, value2);
		_0024de.set_Item(p1, typeof(T));
		_0024de.set_Item(key, typeof(List<T>));
		return true;
	}

	public static void _0024tB<T>(string p1)
	{
		p1 = p1.Replace("::", ".");
		string key = $"vector<{p1}>";
		_0024de.Remove(p1);
		_0024de.Remove(key);
		_0024Ce.Remove(p1);
		_0024Ce.Remove(key);
	}

	private static void _0024TB()
	{
		_0024SB<bool>("bool");
		_0024SB<bool>("Boolean");
		_0024SB<byte>("byte");
		_0024SB<byte>("ubyte");
		_0024SB<byte>("Byte");
		_0024SB<char>("char");
		_0024SB<char>("Char");
		_0024SB<decimal>("decimal");
		_0024SB<decimal>("Decimal");
		_0024SB<double>("double");
		_0024SB<double>("Double");
		_0024SB<float>("float");
		_0024SB<int>("int");
		_0024SB<short>("Int16");
		_0024SB<int>("Int32");
		_0024SB<long>("Int64");
		_0024SB<long>("long");
		_0024SB<long>("llong");
		_0024SB<sbyte>("sbyte");
		_0024SB<sbyte>("SByte");
		_0024SB<short>("short");
		_0024SB<ushort>("ushort");
		_0024SB<uint>("uint");
		_0024SB<ushort>("UInt16");
		_0024SB<uint>("UInt32");
		_0024SB<ulong>("UInt64");
		_0024SB<ulong>("ulong");
		_0024SB<ulong>("ullong");
		_0024SB<float>("Single");
		_0024SB<string>("string");
		_0024SB<string>("String");
		_0024SB<object>("object");
		_0024SB<GameObject>("UnityEngine.GameObject");
		_0024SB<Vector2>("UnityEngine.Vector2");
		_0024SB<Vector3>("UnityEngine.Vector3");
		_0024SB<Vector4>("UnityEngine.Vector4");
		_0024SB<Agent>("behaviac.Agent");
		_0024SB<EBTStatus>("behaviac.EBTStatus");
	}

	private static void _0024uB()
	{
		_0024tB<bool>("bool");
		_0024tB<bool>("Boolean");
		_0024tB<byte>("byte");
		_0024tB<byte>("ubyte");
		_0024tB<byte>("Byte");
		_0024tB<char>("char");
		_0024tB<char>("Char");
		_0024tB<decimal>("decimal");
		_0024tB<decimal>("Decimal");
		_0024tB<double>("double");
		_0024tB<double>("Double");
		_0024tB<float>("float");
		_0024tB<float>("Single");
		_0024tB<int>("int");
		_0024tB<short>("Int16");
		_0024tB<int>("Int32");
		_0024tB<long>("Int64");
		_0024tB<long>("long");
		_0024tB<long>("llong");
		_0024tB<sbyte>("sbyte");
		_0024tB<sbyte>("SByte");
		_0024tB<short>("short");
		_0024tB<ushort>("ushort");
		_0024tB<uint>("uint");
		_0024tB<ushort>("UInt16");
		_0024tB<uint>("UInt32");
		_0024tB<ulong>("UInt64");
		_0024tB<ulong>("ulong");
		_0024tB<ulong>("ullong");
		_0024tB<string>("string");
		_0024tB<string>("String");
		_0024tB<object>("object");
		_0024tB<GameObject>("UnityEngine.GameObject");
		_0024tB<Vector2>("UnityEngine.Vector2");
		_0024tB<Vector3>("UnityEngine.Vector3");
		_0024tB<Vector4>("UnityEngine.Vector4");
		_0024tB<Agent>("behaviac.Agent");
		_0024tB<EBTStatus>("behaviac.EBTStatus");
	}

	public static IInstanceMember _0024UB<T>(string p1)
	{
		try
		{
			if (string.IsNullOrEmpty(p1))
			{
				return null;
			}
			List<string> list = StringUtils._0024Ad(ref p1);
			if (list.Count == 1)
			{
				return _0024nB(Utils._0024lC(typeof(T)), list.get_Item(0));
			}
			return _0024vB(p1);
		}
		catch (Exception)
		{
		}
		return null;
	}

	public static IInstanceMember _0024vB(string p1, List<string> p2 = null)
	{
		try
		{
			if (string.IsNullOrEmpty(p1))
			{
				return null;
			}
			if (p2 == null)
			{
				p2 = StringUtils._0024Ad(ref p1);
			}
			string p3 = "";
			if (p2.get_Item(0) == "const")
			{
				string text = p1.Substring(6);
				int num = StringUtils._0024ZC(text, ' ', ref p3);
				p3 = p3.Replace("::", ".");
				string p4 = text.Substring(num + 1);
				return _0024nB(p3, p4);
			}
			string text2 = "";
			string text3 = "";
			if (p2.get_Item(0) == "static")
			{
				p3 = p2.get_Item(1);
				text2 = p2.get_Item(2);
				if (p2.Count == 4)
				{
					text3 = p2.get_Item(3);
				}
			}
			else
			{
				p3 = p2.get_Item(0);
				text2 = p2.get_Item(1);
				if (p2.Count == 3)
				{
					text3 = p2.get_Item(2);
				}
			}
			string text4 = "";
			IInstanceMember instanceMember = null;
			if (!string.IsNullOrEmpty(text3))
			{
				text4 = "[]";
				instanceMember = _0024UB<int>(text3);
			}
			p3 = p3.Replace("::", ".");
			text2 = text2.Replace("::", ".");
			string[] array = text2.Split('.');
			string text5 = array[0];
			string text6 = array[array.Length - 1];
			string text7 = array[1];
			for (int i = 2; i < array.Length - 1; i++)
			{
				text7 = text7 + "." + array[i];
			}
			AgentMeta agentMeta = _0024gB(Utils._0024fC(text7));
			uint num2 = Utils._0024fC(text6 + text4);
			if (agentMeta != null)
			{
				IProperty property = agentMeta._0024jB(num2);
				if (property != null)
				{
					return property._0024Nzc(text5, instanceMember);
				}
			}
			return _0024MB(p3, text5, instanceMember, num2);
		}
		catch (Exception)
		{
		}
		return null;
	}

	public static IMethod _0024VB(string p1, ref string p2)
	{
		if (string.IsNullOrEmpty(p1) || (p1.get_Chars(0) == '"' && p1.get_Chars(1) == '"'))
		{
			return null;
		}
		string p3 = null;
		string p4 = null;
		int startIndex = _0024WB(p1, ref p3, ref p4, ref p2);
		uint p5 = Utils._0024fC(p4);
		uint p6 = Utils._0024fC(p2);
		AgentMeta agentMeta = _0024gB(p5);
		if (agentMeta != null)
		{
			IMethod method = agentMeta._0024KB(p6);
			if (method != null)
			{
				method = method._0024Czc();
				string text = p1.Substring(startIndex);
				List<string> list = new List<string>();
				int length = text.Length;
				list = _0024xB(text.Substring(1, length - 2));
				method._0024dzc(p3, list.ToArray());
			}
			return method;
		}
		return null;
	}

	public static IMethod _0024wB(string p1)
	{
		string p2 = "";
		return _0024VB(p1, ref p2);
	}

	private static int _0024WB(string p1, ref string p2, ref string p3, ref string p4)
	{
		int num = p1.IndexOf('.');
		p2 = p1.Substring(0, num);
		int num2 = num + 1;
		int num3 = p1.IndexOf('(', num2);
		int num4 = p1.LastIndexOf(':', num3);
		num4++;
		int length = num3 - num4;
		p4 = p1.Substring(num4, length);
		int length2 = num4 - 2 - num2;
		p3 = p1.Substring(num2, length2).Replace("::", ".");
		return num3;
	}

	private static List<string> _0024xB(string p1)
	{
		p1 = StringUtils._0024ad(p1);
		int length = p1.Length;
		int num = 0;
		int i = 0;
		int num2 = 0;
		List<string> list = new List<string>();
		for (; i < length; i++)
		{
			if (p1.get_Chars(i) == '"')
			{
				num2++;
				if ((num2 & 1) == 0)
				{
					num2 -= 2;
				}
			}
			else if (num2 == 0 && p1.get_Chars(i) == ',')
			{
				int length2 = i - num;
				string item = p1.Substring(num, length2);
				list.Add(item);
				num = i + 1;
			}
		}
		int num3 = i - num;
		if (num3 > 0)
		{
			string item2 = p1.Substring(num, num3);
			list.Add(item2);
		}
		return list;
	}

	private static void _0024XB()
	{
		string text = "";
		List<byte[]> list = null;
		try
		{
			string p = ((Workspace.Instance.FileFormat == Workspace.EFileFormat.EFF_bson) ? ".bson" : ".xml");
			text = Path.Combine(Workspace.Instance.FilePath, "meta");
			text = text.Replace('\\', '/');
			if (!string.IsNullOrEmpty(Workspace.Instance.MetaFile))
			{
				string path = Path.Combine(text, Workspace.Instance.MetaFile);
				path = Path.ChangeExtension(path, ".meta");
				path = path.Replace('\\', '/');
				byte[] p2 = FileManager.Instance._0024Ezc(path, p);
				if (Workspace.Instance.FileFormat == Workspace.EFileFormat.EFF_bson)
				{
					_0024ZB(p2);
				}
				else
				{
					_0024zB(p2);
				}
				return;
			}
			list = FileManager.Instance._0024Fzc(text, p);
			foreach (byte[] item in list)
			{
				if (Workspace.Instance.FileFormat == Workspace.EFileFormat.EFF_bson)
				{
					_0024ZB(item);
				}
				else
				{
					_0024zB(item);
				}
			}
		}
		catch (Exception ex)
		{
			int num = list?.Count ?? 0;
			Debug._0024tC($"Load Meta Error: there are {num} meta fiels in {text}" + ex.Message + ex.StackTrace);
		}
	}

	private static void _0024yB(AgentMeta p1, string p2, string p3, string p4, bool p5)
	{
		p3 = p3.Replace("::", ".");
		uint num = Utils._0024fC(p2);
		IProperty property = p1._0024jB(num);
		ICustomizedProperty customizedProperty = _0024NB(p3, num, p2, p4);
		if (property != null && customizedProperty != null)
		{
			object obj = customizedProperty._0024Mzc(null);
			object obj2 = property._0024Mzc(null);
			if (obj != null && obj2 != null && obj.GetType() == obj2.GetType())
			{
				return;
			}
			Debug._0024tC($"The type of '{p2}' has been modified to {p3}, which would bring the unpredictable consequences.");
		}
		if (p5)
		{
			p1._0024iB(num, customizedProperty);
		}
		else
		{
			p1._0024HB(num, customizedProperty);
		}
		if (Utils._0024MC(_0024FB(p3)))
		{
			int length = "vector<".Length;
			p3 = p3.Substring(length, p3.Length - length - 1);
			ICustomizedProperty p6 = _0024oB(p3, num, p2);
			num = Utils._0024fC(p2 + "[]");
			if (p5)
			{
				p1._0024iB(num, p6);
			}
			else
			{
				p1._0024HB(num, p6);
			}
		}
	}

	private static bool _0024YB(string p1)
	{
		if (p1 != TotalSignature.ToString())
		{
			Debug._0024tC("[meta] The types/AgentProperties.cs should be exported from the behaviac designer, and then integrated into your project!\n");
			return false;
		}
		return true;
	}

	private static bool _0024zB(byte[] p1)
	{
		try
		{
			string p2 = Encoding.UTF8.GetString(p1);
			SecurityParser securityParser = new SecurityParser();
			securityParser.LoadXml(p2);
			SecurityElement securityElement = securityParser.ToXml();
			if (securityElement.Children == null || (securityElement.Tag != "agents" && securityElement.Children.Count != 1))
			{
				return false;
			}
			securityElement.Attribute("version");
			_0024YB(securityElement.Attribute("signature"));
			foreach (SecurityElement child in securityElement.Children)
			{
				if (!(child.Tag == "agent") || child.Children == null)
				{
					continue;
				}
				uint num = Utils._0024fC(child.Attribute("type").Replace("::", "."));
				AgentMeta agentMeta = _0024gB(num);
				if (agentMeta == null)
				{
					agentMeta = new AgentMeta();
					_0024ce.set_Item(num, agentMeta);
				}
				if (child.Attribute("signature") == agentMeta.Signature.ToString())
				{
					continue;
				}
				foreach (SecurityElement child2 in child.Children)
				{
					if (!(child2.Tag == "properties") || child2.Children == null)
					{
						continue;
					}
					foreach (SecurityElement child3 in child2.Children)
					{
						if (child3.Tag == "property")
						{
							string text = child3.Attribute("member");
							if (string.IsNullOrEmpty(text) || !(text == "true"))
							{
								string p3 = child3.Attribute("name");
								string p4 = child3.Attribute("type").Replace("::", ".");
								string p5 = child3.Attribute("defaultvalue");
								string text2 = child3.Attribute("static");
								bool p6 = !string.IsNullOrEmpty(text2) && text2 == "true";
								_0024yB(agentMeta, p3, p4, p5, p6);
							}
						}
					}
				}
			}
			return true;
		}
		catch (Exception)
		{
		}
		return false;
	}

	private static bool _0024ZB(byte[] p1)
	{
		try
		{
			BsonDeserizer bsonDeserizer = new BsonDeserizer();
			if (bsonDeserizer._0024Jd(p1))
			{
				BsonDeserizer.BsonTypes bsonTypes = bsonDeserizer._0024Ld();
				if (bsonTypes == BsonDeserizer.BsonTypes.BT_AgentsElement)
				{
					bsonDeserizer._0024Kd();
					int p2 = int.Parse(bsonDeserizer._0024od());
					_0024YB(bsonDeserizer._0024od());
					bsonTypes = bsonDeserizer._0024Ld();
					while (true)
					{
						switch (bsonTypes)
						{
						case BsonDeserizer.BsonTypes.BT_AgentElement:
							_0024ac(p2, bsonDeserizer);
							break;
						case BsonDeserizer.BsonTypes.BT_None:
							bsonDeserizer._0024ld(p1: false);
							return true;
						}
						bsonTypes = bsonDeserizer._0024Ld();
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	private static bool _0024ac(int p1, BsonDeserizer p2)
	{
		try
		{
			p2._0024Kd();
			string text = p2._0024od().Replace("::", ".");
			p2._0024od();
			uint num = Utils._0024fC(text);
			AgentMeta agentMeta = _0024gB(num);
			if (agentMeta == null)
			{
				agentMeta = new AgentMeta();
				_0024ce.set_Item(num, agentMeta);
			}
			bool flag = false;
			if (p2._0024od() != agentMeta.Signature.ToString())
			{
				flag = true;
			}
			BsonDeserizer.BsonTypes bsonTypes = p2._0024Ld();
			while (true)
			{
				switch (bsonTypes)
				{
				case BsonDeserizer.BsonTypes.BT_PropertiesElement:
					p2._0024Kd();
					bsonTypes = p2._0024Ld();
					while (true)
					{
						switch (bsonTypes)
						{
						case BsonDeserizer.BsonTypes.BT_PropertyElement:
						{
							p2._0024Kd();
							string p3 = p2._0024od();
							string p4 = p2._0024od();
							string text2 = p2._0024od();
							bool num2 = !string.IsNullOrEmpty(text2) && text2 == "true";
							string text3 = p2._0024od();
							bool p5 = !string.IsNullOrEmpty(text3) && text3 == "true";
							if (!num2)
							{
								string p6 = p2._0024od();
								if (flag)
								{
									_0024yB(agentMeta, p3, p4, p6, p5);
								}
							}
							else
							{
								p2._0024od();
							}
							p2._0024ld(p1: true);
							goto IL_011f;
						}
						default:
							goto IL_011f;
						case BsonDeserizer.BsonTypes.BT_None:
							break;
						}
						break;
						IL_011f:
						bsonTypes = p2._0024Ld();
					}
					p2._0024ld(p1: false);
					break;
				case BsonDeserizer.BsonTypes.BT_MethodsElement:
					_0024Ac(p2, text, bsonTypes);
					break;
				case BsonDeserizer.BsonTypes.BT_None:
					p2._0024ld(p1: false);
					return true;
				}
				bsonTypes = p2._0024Ld();
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	private static void _0024Ac(BsonDeserizer p1, string p2, BsonDeserizer.BsonTypes p3)
	{
		p1._0024Kd();
		for (p3 = p1._0024Ld(); p3 == BsonDeserizer.BsonTypes.BT_MethodElement; p3 = p1._0024Ld())
		{
			p1._0024Kd();
			p1._0024od();
			p1._0024od();
			for (p3 = p1._0024Ld(); p3 == BsonDeserizer.BsonTypes.BT_ParameterElement; p3 = p1._0024Ld())
			{
				p1._0024Kd();
				p1._0024od();
				p1._0024od();
				p1._0024ld(p1: true);
			}
			p1._0024ld(p1: false);
		}
		p1._0024ld(p1: false);
	}
}

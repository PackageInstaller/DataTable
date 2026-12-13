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
		public delegate ICustomizedProperty PropertyCreator(uint _1, string _1, string _1);

		public delegate ICustomizedProperty ArrayItemPropertyCreator(uint _1, string _1);

		public delegate IInstanceMember InstancePropertyCreator(string _1, IInstanceMember _1, uint _1);

		public delegate IInstanceMember InstanceConstCreator(string _1, string _1);

		public delegate ICustomizedProperty CustomizedPropertyCreator(uint _1, string _1, string _1);

		public delegate ICustomizedProperty CustomizedArrayItemPropertyCreator(uint _1, string _1);

		private PropertyCreator _0024fe;

		private ArrayItemPropertyCreator _0024Fe;

		private InstancePropertyCreator _0024ge;

		private InstanceConstCreator _0024Ge;

		private CustomizedPropertyCreator _0024he;

		private CustomizedArrayItemPropertyCreator _0024He;

		public TypeCreator(PropertyCreator _1, ArrayItemPropertyCreator _1, InstancePropertyCreator _1, InstanceConstCreator _1, CustomizedPropertyCreator _1, CustomizedArrayItemPropertyCreator _1)
		{
			_0024fe = _1;
			_0024Fe = _1;
			_0024ge = _1;
			_0024Ge = _1;
			_0024he = _1;
			_0024He = _1;
		}

		public ICustomizedProperty _0024bc(uint _1, string _1, string _1)
		{
			return _0024fe(_1, _1, _1);
		}

		public ICustomizedProperty _0024Bc(uint _1, string _1)
		{
			return _0024Fe(_1, _1);
		}

		public IInstanceMember _0024cc(string _1, IInstanceMember _1, uint _1)
		{
			return _0024ge(_1, _1, _1);
		}

		public IInstanceMember _0024Cc(string _1, string _1)
		{
			return _0024Ge(_1, _1);
		}

		public ICustomizedProperty _0024dc(uint _1, string _1, string _1)
		{
			return _0024he(_1, _1, _1);
		}

		public ICustomizedProperty _0024Dc(uint _1, string _1)
		{
			return _0024He(_1, _1);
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

	public AgentMeta(uint _1 = 0u)
	{
		_0024ee = _1;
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
			_0024Ee._0024Gyc();
		}
		_0024XB();
	}

	public static void _0024fB()
	{
		_0024uB();
		if (_0024Ee != null)
		{
			_0024Ee._0024hyc();
		}
		_0024ce.Clear();
		_0024Ce.Clear();
	}

	public static Type _0024FB(string _1)
	{
		if (_0024de.ContainsKey(_1))
		{
			return _0024de.get_Item(_1);
		}
		return null;
	}

	public static AgentMeta _0024gB(uint _1)
	{
		if (_0024ce.ContainsKey(_1))
		{
			return _0024ce.get_Item(_1);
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
			dictionary.set_Item(current, customizedProperty._0024Vyc());
		}
		if (_0024be == null)
		{
			_0024be = new Dictionary<uint, IInstantiatedVariable>();
			Dictionary<uint, ICustomizedProperty>.KeyCollection.Enumerator enumerator2 = _0024Ae.Keys.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				uint current2 = enumerator2.Current;
				ICustomizedProperty customizedProperty2 = _0024Ae.get_Item(current2);
				_0024be.set_Item(current2, customizedProperty2._0024Vyc());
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

	public void _0024hB(uint _1, IProperty _1)
	{
		_0024ZD.set_Item(_1, _1);
	}

	public void _0024HB(uint _1, ICustomizedProperty _1)
	{
		_0024ae.set_Item(_1, _1);
	}

	public void _0024iB(uint _1, ICustomizedProperty _1)
	{
		_0024Ae.set_Item(_1, _1);
	}

	public void _0024IB(uint _1, IMethod _1)
	{
		_0024Be.set_Item(_1, _1);
	}

	public IProperty _0024jB(uint _1)
	{
		if (_0024Ae.ContainsKey(_1))
		{
			return _0024Ae.get_Item(_1);
		}
		if (_0024ae.ContainsKey(_1))
		{
			return _0024ae.get_Item(_1);
		}
		if (_0024ZD.ContainsKey(_1))
		{
			return _0024ZD.get_Item(_1);
		}
		return null;
	}

	public IProperty _0024JB(uint _1)
	{
		if (_0024ZD.ContainsKey(_1))
		{
			return _0024ZD.get_Item(_1);
		}
		return null;
	}

	public Dictionary<uint, IProperty> _0024kB()
	{
		return _0024ZD;
	}

	public IMethod _0024KB(uint _1)
	{
		if (_0024Be.ContainsKey(_1))
		{
			return _0024Be.get_Item(_1);
		}
		return null;
	}

	public static string _0024lB(string _1)
	{
		_1 = _1.Replace("*", "");
		return _1;
	}

	public static ICustomizedProperty _0024LB(string _1, uint _1, string _1, string _1)
	{
		_1 = _0024lB(_1);
		if (_0024Ce.ContainsKey(_1))
		{
			return _0024Ce.get_Item(_1)._0024bc(_1, _1, _1);
		}
		return null;
	}

	public static ICustomizedProperty _0024mB(string _1, uint _1, string _1)
	{
		_1 = _0024lB(_1);
		if (_0024Ce.ContainsKey(_1))
		{
			return _0024Ce.get_Item(_1)._0024Bc(_1, _1);
		}
		return null;
	}

	public static IInstanceMember _0024MB(string _1, string _1, IInstanceMember _1, uint _1)
	{
		_1 = _0024lB(_1);
		if (_0024Ce.ContainsKey(_1))
		{
			return _0024Ce.get_Item(_1)._0024cc(_1, _1, _1);
		}
		return null;
	}

	public static IInstanceMember _0024nB(string _1, string _1)
	{
		_1 = _0024lB(_1);
		if (_0024Ce.ContainsKey(_1))
		{
			return _0024Ce.get_Item(_1)._0024Cc(_1, _1);
		}
		return null;
	}

	public static ICustomizedProperty _0024NB(string _1, uint _1, string _1, string _1)
	{
		_1 = _0024lB(_1);
		if (_0024Ce.ContainsKey(_1))
		{
			return _0024Ce.get_Item(_1)._0024dc(_1, _1, _1);
		}
		return null;
	}

	public static ICustomizedProperty _0024oB(string _1, uint _1, string _1)
	{
		_1 = _0024lB(_1);
		if (_0024Ce.ContainsKey(_1))
		{
			return _0024Ce.get_Item(_1)._0024Dc(_1, _1);
		}
		return null;
	}

	public static object _0024OB(string _1, string _1)
	{
		bool _2 = false;
		Type type = Utils._0024kC(_1, ref _2);
		if (_2 || !Utils._0024pC(type))
		{
			if (!string.IsNullOrEmpty(_1))
			{
				return StringUtils._0024yC(type, _1, _2);
			}
			if (type == typeof(string))
			{
				return string.Empty;
			}
		}
		return null;
	}

	public static string _0024pB(string _1, ref string _1, ref string _1)
	{
		int num = _1.IndexOf('.');
		if (num != -1)
		{
			_1 = _1.Substring(0, num).Replace("::", ".");
			string text = _1.Substring(num + 1);
			int num2 = text.LastIndexOf(':');
			_1 = text.Substring(0, num2 - 1).Replace("::", ".");
			return text.Substring(num2 + 1);
		}
		return _1;
	}

	public static ICustomizedProperty _0024PB<T>(uint _1, string _1, string _1)
	{
		return new CCustomizedProperty<T>(_1, _1, _1);
	}

	public static ICustomizedProperty _0024qB<T>(uint _1, string _1)
	{
		return new CCustomizedArrayItemProperty<T>(_1, _1);
	}

	public static IInstanceMember _0024QB<T>(string _1, IInstanceMember _1, uint _1)
	{
		return new CInstanceCustomizedProperty<T>(_1, _1, _1);
	}

	public static IInstanceMember _0024rB<T>(string _1, string _1)
	{
		return new CInstanceConst<T>(_1, _1);
	}

	public static ICustomizedProperty _0024RB<T>(uint _1, string _1, string _1)
	{
		return new CCustomizedProperty<T>(_1, _1, _1);
	}

	public static ICustomizedProperty _0024sB<T>(uint _1, string _1)
	{
		return new CCustomizedArrayItemProperty<T>(_1, _1);
	}

	public static bool _0024SB<T>(string _1)
	{
		_1 = _1.Replace("::", ".");
		TypeCreator value = new TypeCreator((uint num, string text, string text2) => new CCustomizedProperty<T>(num, text, text2), (uint num, string text) => new CCustomizedArrayItemProperty<T>(num, text), (string text, IInstanceMember instanceMember, uint num) => new CInstanceCustomizedProperty<T>(text, instanceMember, num), (string text, string text2) => new CInstanceConst<T>(text, text2), (uint num, string text, string text2) => new CCustomizedProperty<T>(num, text, text2), (uint num, string text) => new CCustomizedArrayItemProperty<T>(num, text));
		_0024Ce.set_Item(_1, value);
		string key = $"vector<{_1}>";
		TypeCreator value2 = new TypeCreator(_0024PB<List<T>>, _0024qB<List<T>>, _0024QB<List<T>>, _0024rB<List<T>>, _0024RB<List<T>>, _0024sB<List<T>>);
		_0024Ce.set_Item(key, value2);
		_0024de.set_Item(_1, typeof(T));
		_0024de.set_Item(key, typeof(List<T>));
		return true;
	}

	public static void _0024tB<T>(string _1)
	{
		_1 = _1.Replace("::", ".");
		string key = $"vector<{_1}>";
		_0024de.Remove(_1);
		_0024de.Remove(key);
		_0024Ce.Remove(_1);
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

	public static IInstanceMember _0024UB<T>(string _1)
	{
		try
		{
			if (string.IsNullOrEmpty(_1))
			{
				return null;
			}
			List<string> list = StringUtils._0024Ad(ref _1);
			if (list.Count == 1)
			{
				return _0024nB(Utils._0024lC(typeof(T)), list.get_Item(0));
			}
			return _0024vB(_1);
		}
		catch (Exception)
		{
		}
		return null;
	}

	public static IInstanceMember _0024vB(string _1, List<string> _1 = null)
	{
		try
		{
			if (string.IsNullOrEmpty(_1))
			{
				return null;
			}
			if (_1 == null)
			{
				_1 = StringUtils._0024Ad(ref _1);
			}
			string _2 = "";
			if (_1.get_Item(0) == "const")
			{
				string text = _1.Substring(6);
				int num = StringUtils._0024ZC(text, ' ', ref _2);
				_2 = _2.Replace("::", ".");
				string text2 = text.Substring(num + 1);
				return _0024nB(_2, text2);
			}
			string text3 = "";
			string text4 = "";
			if (_1.get_Item(0) == "static")
			{
				_2 = _1.get_Item(1);
				text3 = _1.get_Item(2);
				if (_1.Count == 4)
				{
					text4 = _1.get_Item(3);
				}
			}
			else
			{
				_2 = _1.get_Item(0);
				text3 = _1.get_Item(1);
				if (_1.Count == 3)
				{
					text4 = _1.get_Item(2);
				}
			}
			string text5 = "";
			IInstanceMember instanceMember = null;
			if (!string.IsNullOrEmpty(text4))
			{
				text5 = "[]";
				instanceMember = _0024UB<int>(text4);
			}
			_2 = _2.Replace("::", ".");
			text3 = text3.Replace("::", ".");
			string[] array = text3.Split('.');
			string text6 = array[0];
			string text7 = array[array.Length - 1];
			string text8 = array[1];
			for (int i = 2; i < array.Length - 1; i++)
			{
				text8 = text8 + "." + array[i];
			}
			AgentMeta agentMeta = _0024gB(Utils._0024fC(text8));
			uint num2 = Utils._0024fC(text7 + text5);
			if (agentMeta != null)
			{
				IProperty property = agentMeta._0024jB(num2);
				if (property != null)
				{
					return property._0024Syc(text6, instanceMember);
				}
			}
			return _0024MB(_2, text6, instanceMember, num2);
		}
		catch (Exception)
		{
		}
		return null;
	}

	public static IMethod _0024VB(string _1, ref string _1)
	{
		if (string.IsNullOrEmpty(_1) || (_1.get_Chars(0) == '"' && _1.get_Chars(1) == '"'))
		{
			return null;
		}
		string _2 = null;
		string _3 = null;
		int startIndex = _0024WB(_1, ref _2, ref _3, ref _1);
		uint num = Utils._0024fC(_3);
		uint num2 = Utils._0024fC(_1);
		AgentMeta agentMeta = _0024gB(num);
		if (agentMeta != null)
		{
			IMethod method = agentMeta._0024KB(num2);
			if (method != null)
			{
				method = method._0024Hyc();
				string text = _1.Substring(startIndex);
				List<string> list = new List<string>();
				int length = text.Length;
				list = _0024xB(text.Substring(1, length - 2));
				method._0024iyc(_2, list.ToArray());
			}
			return method;
		}
		return null;
	}

	public static IMethod _0024wB(string _1)
	{
		string _2 = "";
		return _0024VB(_1, ref _2);
	}

	private static int _0024WB(string _1, ref string _1, ref string _1, ref string _1)
	{
		int num = _1.IndexOf('.');
		_1 = _1.Substring(0, num);
		int num2 = num + 1;
		int num3 = _1.IndexOf('(', num2);
		int num4 = _1.LastIndexOf(':', num3);
		num4++;
		int length = num3 - num4;
		_1 = _1.Substring(num4, length);
		int length2 = num4 - 2 - num2;
		_1 = _1.Substring(num2, length2).Replace("::", ".");
		return num3;
	}

	private static List<string> _0024xB(string _1)
	{
		_1 = StringUtils._0024ad(_1);
		int length = _1.Length;
		int num = 0;
		int i = 0;
		int num2 = 0;
		List<string> list = new List<string>();
		for (; i < length; i++)
		{
			if (_1.get_Chars(i) == '"')
			{
				num2++;
				if ((num2 & 1) == 0)
				{
					num2 -= 2;
				}
			}
			else if (num2 == 0 && _1.get_Chars(i) == ',')
			{
				int length2 = i - num;
				string item = _1.Substring(num, length2);
				list.Add(item);
				num = i + 1;
			}
		}
		int num3 = i - num;
		if (num3 > 0)
		{
			string item2 = _1.Substring(num, num3);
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
			string text2 = ((Workspace.Instance.FileFormat == Workspace.EFileFormat.EFF_bson) ? ".bson" : ".xml");
			text = Path.Combine(Workspace.Instance.FilePath, "meta");
			text = text.Replace('\\', '/');
			if (!string.IsNullOrEmpty(Workspace.Instance.MetaFile))
			{
				string path = Path.Combine(text, Workspace.Instance.MetaFile);
				path = Path.ChangeExtension(path, ".meta");
				path = path.Replace('\\', '/');
				byte[] array = FileManager.Instance._0024Jyc(path, text2);
				if (Workspace.Instance.FileFormat == Workspace.EFileFormat.EFF_bson)
				{
					_0024ZB(array);
				}
				else
				{
					_0024zB(array);
				}
				return;
			}
			list = FileManager.Instance._0024Kyc(text, text2);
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

	private static void _0024yB(AgentMeta _1, string _1, string _1, string _1, bool _1)
	{
		_1 = _1.Replace("::", ".");
		uint num = Utils._0024fC(_1);
		IProperty property = _1._0024jB(num);
		ICustomizedProperty customizedProperty = _0024NB(_1, num, _1, _1);
		if (property != null && customizedProperty != null)
		{
			object obj = customizedProperty._0024Ryc(null);
			object obj2 = property._0024Ryc(null);
			if (obj != null && obj2 != null && obj.GetType() == obj2.GetType())
			{
				return;
			}
			Debug._0024tC($"The type of '{_1}' has been modified to {_1}, which would bring the unpredictable consequences.");
		}
		if (_1)
		{
			_1._0024iB(num, customizedProperty);
		}
		else
		{
			_1._0024HB(num, customizedProperty);
		}
		if (Utils._0024MC(_0024FB(_1)))
		{
			int length = "vector<".Length;
			_1 = _1.Substring(length, _1.Length - length - 1);
			ICustomizedProperty customizedProperty2 = _0024oB(_1, num, _1);
			num = Utils._0024fC(_1 + "[]");
			if (_1)
			{
				_1._0024iB(num, customizedProperty2);
			}
			else
			{
				_1._0024HB(num, customizedProperty2);
			}
		}
	}

	private static bool _0024YB(string _1)
	{
		if (_1 != TotalSignature.ToString())
		{
			Debug._0024tC("[meta] The types/AgentProperties.cs should be exported from the behaviac designer, and then integrated into your project!\n");
			return false;
		}
		return true;
	}

	private static bool _0024zB(byte[] _1)
	{
		try
		{
			string text = Encoding.UTF8.GetString(_1);
			SecurityParser securityParser = new SecurityParser();
			securityParser.LoadXml(text);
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
							string text2 = child3.Attribute("member");
							if (string.IsNullOrEmpty(text2) || !(text2 == "true"))
							{
								string text3 = child3.Attribute("name");
								string text4 = child3.Attribute("type").Replace("::", ".");
								string text5 = child3.Attribute("defaultvalue");
								string text6 = child3.Attribute("static");
								bool flag = !string.IsNullOrEmpty(text6) && text6 == "true";
								_0024yB(agentMeta, text3, text4, text5, flag);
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

	private static bool _0024ZB(byte[] _1)
	{
		try
		{
			BsonDeserizer bsonDeserizer = new BsonDeserizer();
			if (bsonDeserizer._0024Jd(_1))
			{
				BsonDeserizer.BsonTypes bsonTypes = bsonDeserizer._0024Ld();
				if (bsonTypes == BsonDeserizer.BsonTypes.BT_AgentsElement)
				{
					bsonDeserizer._0024Kd();
					int num = int.Parse(bsonDeserizer._0024od());
					_0024YB(bsonDeserizer._0024od());
					bsonTypes = bsonDeserizer._0024Ld();
					while (true)
					{
						switch (bsonTypes)
						{
						case BsonDeserizer.BsonTypes.BT_AgentElement:
							_0024ac(num, bsonDeserizer);
							break;
						case BsonDeserizer.BsonTypes.BT_None:
							bsonDeserizer._0024ld(_1: false);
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

	private static bool _0024ac(int _1, BsonDeserizer _1)
	{
		try
		{
			_1._0024Kd();
			string text = _1._0024od().Replace("::", ".");
			_1._0024od();
			uint num = Utils._0024fC(text);
			AgentMeta agentMeta = _0024gB(num);
			if (agentMeta == null)
			{
				agentMeta = new AgentMeta();
				_0024ce.set_Item(num, agentMeta);
			}
			bool flag = false;
			if (_1._0024od() != agentMeta.Signature.ToString())
			{
				flag = true;
			}
			BsonDeserizer.BsonTypes bsonTypes = _1._0024Ld();
			while (true)
			{
				switch (bsonTypes)
				{
				case BsonDeserizer.BsonTypes.BT_PropertiesElement:
					_1._0024Kd();
					bsonTypes = _1._0024Ld();
					while (true)
					{
						switch (bsonTypes)
						{
						case BsonDeserizer.BsonTypes.BT_PropertyElement:
						{
							_1._0024Kd();
							string text2 = _1._0024od();
							string text3 = _1._0024od();
							string text4 = _1._0024od();
							bool num2 = !string.IsNullOrEmpty(text4) && text4 == "true";
							string text5 = _1._0024od();
							bool flag2 = !string.IsNullOrEmpty(text5) && text5 == "true";
							if (!num2)
							{
								string text6 = _1._0024od();
								if (flag)
								{
									_0024yB(agentMeta, text2, text3, text6, flag2);
								}
							}
							else
							{
								_1._0024od();
							}
							_1._0024ld(_1: true);
							goto IL_011f;
						}
						default:
							goto IL_011f;
						case BsonDeserizer.BsonTypes.BT_None:
							break;
						}
						break;
						IL_011f:
						bsonTypes = _1._0024Ld();
					}
					_1._0024ld(_1: false);
					break;
				case BsonDeserizer.BsonTypes.BT_MethodsElement:
					_0024Ac(_1, text, bsonTypes);
					break;
				case BsonDeserizer.BsonTypes.BT_None:
					_1._0024ld(_1: false);
					return true;
				}
				bsonTypes = _1._0024Ld();
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	private static void _0024Ac(BsonDeserizer _1, string _1, BsonDeserizer.BsonTypes _1)
	{
		_1._0024Kd();
		for (_1 = _1._0024Ld(); _1 == BsonDeserizer.BsonTypes.BT_MethodElement; _1 = _1._0024Ld())
		{
			_1._0024Kd();
			_1._0024od();
			_1._0024od();
			for (_1 = _1._0024Ld(); _1 == BsonDeserizer.BsonTypes.BT_ParameterElement; _1 = _1._0024Ld())
			{
				_1._0024Kd();
				_1._0024od();
				_1._0024od();
				_1._0024ld(_1: true);
			}
			_1._0024ld(_1: false);
		}
		_1._0024ld(_1: false);
	}
}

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
		public delegate ICustomizedProperty PropertyCreator(uint propId, string propName, string valueStr);

		public delegate ICustomizedProperty ArrayItemPropertyCreator(uint parentId, string parentName);

		public delegate IInstanceMember InstancePropertyCreator(string instance, IInstanceMember indexMember, uint id);

		public delegate IInstanceMember InstanceConstCreator(string typeName, string valueStr);

		public delegate ICustomizedProperty CustomizedPropertyCreator(uint id, string name, string valueStr);

		public delegate ICustomizedProperty CustomizedArrayItemPropertyCreator(uint id, string name);

		private PropertyCreator _propertyCreator;

		private ArrayItemPropertyCreator _arrayItemPropertyCreator;

		private InstancePropertyCreator _instancePropertyCreator;

		private InstanceConstCreator _instanceConstCreator;

		private CustomizedPropertyCreator _customizedPropertyCreator;

		private CustomizedArrayItemPropertyCreator _customizedArrayItemPropertyCreator;

		public TypeCreator(PropertyCreator propCreator, ArrayItemPropertyCreator arrayItemPropCreator, InstancePropertyCreator instancePropertyCreator, InstanceConstCreator instanceConstCreator, CustomizedPropertyCreator customizedPropertyCreator, CustomizedArrayItemPropertyCreator customizedArrayItemPropertyCreator)
		{
			_propertyCreator = propCreator;
			_arrayItemPropertyCreator = arrayItemPropCreator;
			_instancePropertyCreator = instancePropertyCreator;
			_instanceConstCreator = instanceConstCreator;
			_customizedPropertyCreator = customizedPropertyCreator;
			_customizedArrayItemPropertyCreator = customizedArrayItemPropertyCreator;
		}

		public ICustomizedProperty CreateProperty(uint propId, string propName, string valueStr)
		{
			return _propertyCreator(propId, propName, valueStr);
		}

		public ICustomizedProperty CreateArrayItemProperty(uint parentId, string parentName)
		{
			return _arrayItemPropertyCreator(parentId, parentName);
		}

		public IInstanceMember CreateInstanceProperty(string instance, IInstanceMember indexMember, uint id)
		{
			return _instancePropertyCreator(instance, indexMember, id);
		}

		public IInstanceMember CreateInstanceConst(string typeName, string valueStr)
		{
			return _instanceConstCreator(typeName, valueStr);
		}

		public ICustomizedProperty CreateCustomizedProperty(uint id, string name, string valueStr)
		{
			return _customizedPropertyCreator(id, name, valueStr);
		}

		public ICustomizedProperty CreateCustomizedArrayItemProperty(uint id, string name)
		{
			return _customizedArrayItemPropertyCreator(id, name);
		}
	}

	private Dictionary<uint, IProperty> _memberProperties = new Dictionary<uint, IProperty>();

	private Dictionary<uint, ICustomizedProperty> _customizedProperties = new Dictionary<uint, ICustomizedProperty>();

	private Dictionary<uint, ICustomizedProperty> _customizedStaticProperties = new Dictionary<uint, ICustomizedProperty>();

	private Dictionary<uint, IInstantiatedVariable> _customizedStaticVars;

	private Dictionary<uint, IMethod> _methods = new Dictionary<uint, IMethod>();

	private static Dictionary<uint, AgentMeta> _agentMetas = new Dictionary<uint, AgentMeta>();

	private static Dictionary<string, TypeCreator> _Creators = new Dictionary<string, TypeCreator>();

	private static Dictionary<string, Type> _typesRegistered = new Dictionary<string, Type>();

	private static uint _totalSignature = 0u;

	private uint _signature;

	private static BehaviorLoader _behaviorLoader;

	public static uint TotalSignature
	{
		get
		{
			return _totalSignature;
		}
		set
		{
			_totalSignature = value;
		}
	}

	public uint Signature => _signature;

	public static Dictionary<uint, AgentMeta> _AgentMetas_ => _agentMetas;

	public static BehaviorLoader _BehaviorLoader_
	{
		set
		{
			_behaviorLoader = value;
		}
	}

	public AgentMeta(uint signature = 0u)
	{
		_signature = signature;
	}

	public static void Register()
	{
		RegisterBasicTypes();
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
			_behaviorLoader = (BehaviorLoader)Activator.CreateInstance(type);
			_behaviorLoader.Load();
		}
		LoadAllMetaFiles();
	}

	public static void UnRegister()
	{
		UnRegisterBasicTypes();
		if (_behaviorLoader != null)
		{
			_behaviorLoader.UnLoad();
		}
		_agentMetas.Clear();
		_Creators.Clear();
	}

	public static Type GetTypeFromName(string typeName)
	{
		if (_typesRegistered.ContainsKey(typeName))
		{
			return _typesRegistered.get_Item(typeName);
		}
		return null;
	}

	public static AgentMeta GetMeta(uint classId)
	{
		if (_agentMetas.ContainsKey(classId))
		{
			return _agentMetas.get_Item(classId);
		}
		return null;
	}

	public Dictionary<uint, IInstantiatedVariable> InstantiateCustomizedProperties()
	{
		Dictionary<uint, IInstantiatedVariable> dictionary = new Dictionary<uint, IInstantiatedVariable>();
		Dictionary<uint, ICustomizedProperty>.KeyCollection.Enumerator enumerator = _customizedProperties.Keys.GetEnumerator();
		while (enumerator.MoveNext())
		{
			uint current = enumerator.Current;
			ICustomizedProperty customizedProperty = _customizedProperties.get_Item(current);
			dictionary.set_Item(current, customizedProperty.Instantiate());
		}
		if (_customizedStaticVars == null)
		{
			_customizedStaticVars = new Dictionary<uint, IInstantiatedVariable>();
			Dictionary<uint, ICustomizedProperty>.KeyCollection.Enumerator enumerator2 = _customizedStaticProperties.Keys.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				uint current2 = enumerator2.Current;
				ICustomizedProperty customizedProperty2 = _customizedStaticProperties.get_Item(current2);
				_customizedStaticVars.set_Item(current2, customizedProperty2.Instantiate());
			}
		}
		Dictionary<uint, IInstantiatedVariable>.KeyCollection.Enumerator enumerator3 = _customizedStaticVars.Keys.GetEnumerator();
		while (enumerator3.MoveNext())
		{
			uint current3 = enumerator3.Current;
			IInstantiatedVariable value = _customizedStaticVars.get_Item(current3);
			dictionary.set_Item(current3, value);
		}
		return dictionary;
	}

	public void RegisterMemberProperty(uint propId, IProperty property)
	{
		_memberProperties.set_Item(propId, property);
	}

	public void RegisterCustomizedProperty(uint propId, ICustomizedProperty property)
	{
		_customizedProperties.set_Item(propId, property);
	}

	public void RegisterStaticCustomizedProperty(uint propId, ICustomizedProperty property)
	{
		_customizedStaticProperties.set_Item(propId, property);
	}

	public void RegisterMethod(uint methodId, IMethod method)
	{
		_methods.set_Item(methodId, method);
	}

	public IProperty GetProperty(uint propId)
	{
		if (_customizedStaticProperties.ContainsKey(propId))
		{
			return _customizedStaticProperties.get_Item(propId);
		}
		if (_customizedProperties.ContainsKey(propId))
		{
			return _customizedProperties.get_Item(propId);
		}
		if (_memberProperties.ContainsKey(propId))
		{
			return _memberProperties.get_Item(propId);
		}
		return null;
	}

	public IProperty GetMemberProperty(uint propId)
	{
		if (_memberProperties.ContainsKey(propId))
		{
			return _memberProperties.get_Item(propId);
		}
		return null;
	}

	public Dictionary<uint, IProperty> GetMemberProperties()
	{
		return _memberProperties;
	}

	public IMethod GetMethod(uint methodId)
	{
		if (_methods.ContainsKey(methodId))
		{
			return _methods.get_Item(methodId);
		}
		return null;
	}

	public static string GetTypeName(string typeName)
	{
		typeName = typeName.Replace("*", "");
		return typeName;
	}

	public static ICustomizedProperty CreateProperty(string typeName, uint propId, string propName, string valueStr)
	{
		typeName = GetTypeName(typeName);
		if (_Creators.ContainsKey(typeName))
		{
			return _Creators.get_Item(typeName).CreateProperty(propId, propName, valueStr);
		}
		return null;
	}

	public static ICustomizedProperty CreateArrayItemProperty(string typeName, uint parentId, string parentName)
	{
		typeName = GetTypeName(typeName);
		if (_Creators.ContainsKey(typeName))
		{
			return _Creators.get_Item(typeName).CreateArrayItemProperty(parentId, parentName);
		}
		return null;
	}

	public static IInstanceMember CreateInstanceProperty(string typeName, string instance, IInstanceMember indexMember, uint varId)
	{
		typeName = GetTypeName(typeName);
		if (_Creators.ContainsKey(typeName))
		{
			return _Creators.get_Item(typeName).CreateInstanceProperty(instance, indexMember, varId);
		}
		return null;
	}

	public static IInstanceMember CreateInstanceConst(string typeName, string valueStr)
	{
		typeName = GetTypeName(typeName);
		if (_Creators.ContainsKey(typeName))
		{
			return _Creators.get_Item(typeName).CreateInstanceConst(typeName, valueStr);
		}
		return null;
	}

	public static ICustomizedProperty CreateCustomizedProperty(string typeName, uint id, string name, string valueStr)
	{
		typeName = GetTypeName(typeName);
		if (_Creators.ContainsKey(typeName))
		{
			return _Creators.get_Item(typeName).CreateCustomizedProperty(id, name, valueStr);
		}
		return null;
	}

	public static ICustomizedProperty CreateCustomizedArrayItemProperty(string typeName, uint id, string name)
	{
		typeName = GetTypeName(typeName);
		if (_Creators.ContainsKey(typeName))
		{
			return _Creators.get_Item(typeName).CreateCustomizedArrayItemProperty(id, name);
		}
		return null;
	}

	public static object ParseTypeValue(string typeName, string valueStr)
	{
		bool bIsArrayType = false;
		Type typeFromName = Utils.GetTypeFromName(typeName, ref bIsArrayType);
		if (bIsArrayType || !Utils.IsRefNullType(typeFromName))
		{
			if (!string.IsNullOrEmpty(valueStr))
			{
				return StringUtils.FromString(typeFromName, valueStr, bIsArrayType);
			}
			if (typeFromName == typeof(string))
			{
				return string.Empty;
			}
		}
		return null;
	}

	public static string ParseInstanceNameProperty(string fullName, ref string instanceName, ref string agentType)
	{
		int num = fullName.IndexOf('.');
		if (num != -1)
		{
			instanceName = fullName.Substring(0, num).Replace("::", ".");
			string text = fullName.Substring(num + 1);
			int num2 = text.LastIndexOf(':');
			agentType = text.Substring(0, num2 - 1).Replace("::", ".");
			return text.Substring(num2 + 1);
		}
		return fullName;
	}

	public static ICustomizedProperty CreatorProperty<T>(uint propId, string propName, string valueStr)
	{
		return new CCustomizedProperty<T>(propId, propName, valueStr);
	}

	public static ICustomizedProperty CreatorArrayItemProperty<T>(uint parentId, string parentName)
	{
		return new CCustomizedArrayItemProperty<T>(parentId, parentName);
	}

	public static IInstanceMember CreatorInstanceProperty<T>(string instance, IInstanceMember indexMember, uint varId)
	{
		return new CInstanceCustomizedProperty<T>(instance, indexMember, varId);
	}

	public static IInstanceMember CreatorInstanceConst<T>(string typeName, string valueStr)
	{
		return new CInstanceConst<T>(typeName, valueStr);
	}

	public static ICustomizedProperty CreateCustomizedProperty<T>(uint id, string name, string valueStr)
	{
		return new CCustomizedProperty<T>(id, name, valueStr);
	}

	public static ICustomizedProperty CreateCustomizedArrayItemProperty<T>(uint id, string name)
	{
		return new CCustomizedArrayItemProperty<T>(id, name);
	}

	public static bool Register<T>(string typeName)
	{
		typeName = typeName.Replace("::", ".");
		TypeCreator value = new TypeCreator(CreatorProperty<T>, CreatorArrayItemProperty<T>, CreatorInstanceProperty<T>, CreatorInstanceConst<T>, CreateCustomizedProperty<T>, CreateCustomizedArrayItemProperty<T>);
		_Creators.set_Item(typeName, value);
		string key = $"vector<{typeName}>";
		TypeCreator value2 = new TypeCreator(CreatorProperty<List<T>>, CreatorArrayItemProperty<List<T>>, CreatorInstanceProperty<List<T>>, CreatorInstanceConst<List<T>>, CreateCustomizedProperty<List<T>>, CreateCustomizedArrayItemProperty<List<T>>);
		_Creators.set_Item(key, value2);
		_typesRegistered.set_Item(typeName, typeof(T));
		_typesRegistered.set_Item(key, typeof(List<T>));
		return true;
	}

	public static void UnRegister<T>(string typeName)
	{
		typeName = typeName.Replace("::", ".");
		string key = $"vector<{typeName}>";
		_typesRegistered.Remove(typeName);
		_typesRegistered.Remove(key);
		_Creators.Remove(typeName);
		_Creators.Remove(key);
	}

	private static void RegisterBasicTypes()
	{
		Register<bool>("bool");
		Register<bool>("Boolean");
		Register<byte>("byte");
		Register<byte>("ubyte");
		Register<byte>("Byte");
		Register<char>("char");
		Register<char>("Char");
		Register<decimal>("decimal");
		Register<decimal>("Decimal");
		Register<double>("double");
		Register<double>("Double");
		Register<float>("float");
		Register<int>("int");
		Register<short>("Int16");
		Register<int>("Int32");
		Register<long>("Int64");
		Register<long>("long");
		Register<long>("llong");
		Register<sbyte>("sbyte");
		Register<sbyte>("SByte");
		Register<short>("short");
		Register<ushort>("ushort");
		Register<uint>("uint");
		Register<ushort>("UInt16");
		Register<uint>("UInt32");
		Register<ulong>("UInt64");
		Register<ulong>("ulong");
		Register<ulong>("ullong");
		Register<float>("Single");
		Register<string>("string");
		Register<string>("String");
		Register<object>("object");
		Register<GameObject>("UnityEngine.GameObject");
		Register<Vector2>("UnityEngine.Vector2");
		Register<Vector3>("UnityEngine.Vector3");
		Register<Vector4>("UnityEngine.Vector4");
		Register<Agent>("behaviac.Agent");
		Register<EBTStatus>("behaviac.EBTStatus");
	}

	private static void UnRegisterBasicTypes()
	{
		UnRegister<bool>("bool");
		UnRegister<bool>("Boolean");
		UnRegister<byte>("byte");
		UnRegister<byte>("ubyte");
		UnRegister<byte>("Byte");
		UnRegister<char>("char");
		UnRegister<char>("Char");
		UnRegister<decimal>("decimal");
		UnRegister<decimal>("Decimal");
		UnRegister<double>("double");
		UnRegister<double>("Double");
		UnRegister<float>("float");
		UnRegister<float>("Single");
		UnRegister<int>("int");
		UnRegister<short>("Int16");
		UnRegister<int>("Int32");
		UnRegister<long>("Int64");
		UnRegister<long>("long");
		UnRegister<long>("llong");
		UnRegister<sbyte>("sbyte");
		UnRegister<sbyte>("SByte");
		UnRegister<short>("short");
		UnRegister<ushort>("ushort");
		UnRegister<uint>("uint");
		UnRegister<ushort>("UInt16");
		UnRegister<uint>("UInt32");
		UnRegister<ulong>("UInt64");
		UnRegister<ulong>("ulong");
		UnRegister<ulong>("ullong");
		UnRegister<string>("string");
		UnRegister<string>("String");
		UnRegister<object>("object");
		UnRegister<GameObject>("UnityEngine.GameObject");
		UnRegister<Vector2>("UnityEngine.Vector2");
		UnRegister<Vector3>("UnityEngine.Vector3");
		UnRegister<Vector4>("UnityEngine.Vector4");
		UnRegister<Agent>("behaviac.Agent");
		UnRegister<EBTStatus>("behaviac.EBTStatus");
	}

	public static IInstanceMember ParseProperty<T>(string value)
	{
		try
		{
			if (string.IsNullOrEmpty(value))
			{
				return null;
			}
			List<string> list = StringUtils.SplitTokens(ref value);
			if (list.Count == 1)
			{
				return CreateInstanceConst(Utils.GetNativeTypeName(typeof(T)), list.get_Item(0));
			}
			return ParseProperty(value);
		}
		catch (Exception)
		{
		}
		return null;
	}

	public static IInstanceMember ParseProperty(string value, List<string> tokens = null)
	{
		try
		{
			if (string.IsNullOrEmpty(value))
			{
				return null;
			}
			if (tokens == null)
			{
				tokens = StringUtils.SplitTokens(ref value);
			}
			string token = "";
			if (tokens.get_Item(0) == "const")
			{
				string text = value.Substring(6);
				int num = StringUtils.FirstToken(text, ' ', ref token);
				token = token.Replace("::", ".");
				string valueStr = text.Substring(num + 1);
				return CreateInstanceConst(token, valueStr);
			}
			string text2 = "";
			string value2 = "";
			if (tokens.get_Item(0) == "static")
			{
				token = tokens.get_Item(1);
				text2 = tokens.get_Item(2);
				if (tokens.Count == 4)
				{
					value2 = tokens.get_Item(3);
				}
			}
			else
			{
				token = tokens.get_Item(0);
				text2 = tokens.get_Item(1);
				if (tokens.Count == 3)
				{
					value2 = tokens.get_Item(2);
				}
			}
			string text3 = "";
			IInstanceMember indexMember = null;
			if (!string.IsNullOrEmpty(value2))
			{
				text3 = "[]";
				indexMember = ParseProperty<int>(value2);
			}
			token = token.Replace("::", ".");
			text2 = text2.Replace("::", ".");
			string[] array = text2.Split('.');
			string instance = array[0];
			string text4 = array[array.Length - 1];
			string text5 = array[1];
			for (int i = 2; i < array.Length - 1; i++)
			{
				text5 = text5 + "." + array[i];
			}
			AgentMeta meta = GetMeta(Utils.MakeVariableId(text5));
			uint num2 = Utils.MakeVariableId(text4 + text3);
			if (meta != null)
			{
				IProperty property = meta.GetProperty(num2);
				if (property != null)
				{
					return property.CreateInstance(instance, indexMember);
				}
			}
			return CreateInstanceProperty(token, instance, indexMember, num2);
		}
		catch (Exception)
		{
		}
		return null;
	}

	public static IMethod ParseMethod(string valueStr, ref string methodName)
	{
		if (string.IsNullOrEmpty(valueStr) || (valueStr.get_Chars(0) == '"' && valueStr.get_Chars(1) == '"'))
		{
			return null;
		}
		string agentIntanceName = null;
		string agentClassName = null;
		int startIndex = ParseMethodNames(valueStr, ref agentIntanceName, ref agentClassName, ref methodName);
		uint classId = Utils.MakeVariableId(agentClassName);
		uint methodId = Utils.MakeVariableId(methodName);
		AgentMeta meta = GetMeta(classId);
		if (meta != null)
		{
			IMethod method = meta.GetMethod(methodId);
			if (method != null)
			{
				method = method.Clone();
				string text = valueStr.Substring(startIndex);
				List<string> list = new List<string>();
				int length = text.Length;
				list = ParseForParams(text.Substring(1, length - 2));
				method.Load(agentIntanceName, list.ToArray());
			}
			return method;
		}
		return null;
	}

	public static IMethod ParseMethod(string valueStr)
	{
		string methodName = "";
		return ParseMethod(valueStr, ref methodName);
	}

	private static int ParseMethodNames(string fullName, ref string agentIntanceName, ref string agentClassName, ref string methodName)
	{
		int num = fullName.IndexOf('.');
		agentIntanceName = fullName.Substring(0, num);
		int num2 = num + 1;
		int num3 = fullName.IndexOf('(', num2);
		int num4 = fullName.LastIndexOf(':', num3);
		num4++;
		int length = num3 - num4;
		methodName = fullName.Substring(num4, length);
		int length2 = num4 - 2 - num2;
		agentClassName = fullName.Substring(num2, length2).Replace("::", ".");
		return num3;
	}

	private static List<string> ParseForParams(string tsrc)
	{
		tsrc = StringUtils.RemoveQuot(tsrc);
		int length = tsrc.Length;
		int num = 0;
		int i = 0;
		int num2 = 0;
		List<string> list = new List<string>();
		for (; i < length; i++)
		{
			if (tsrc.get_Chars(i) == '"')
			{
				num2++;
				if ((num2 & 1) == 0)
				{
					num2 -= 2;
				}
			}
			else if (num2 == 0 && tsrc.get_Chars(i) == ',')
			{
				int length2 = i - num;
				string item = tsrc.Substring(num, length2);
				list.Add(item);
				num = i + 1;
			}
		}
		int num3 = i - num;
		if (num3 > 0)
		{
			string item2 = tsrc.Substring(num, num3);
			list.Add(item2);
		}
		return list;
	}

	private static void LoadAllMetaFiles()
	{
		string text = "";
		List<byte[]> list = null;
		try
		{
			string ext = ((Workspace.Instance.FileFormat == Workspace.EFileFormat.EFF_bson) ? ".bson" : ".xml");
			text = Path.Combine(Workspace.Instance.FilePath, "meta");
			text = text.Replace('\\', '/');
			if (!string.IsNullOrEmpty(Workspace.Instance.MetaFile))
			{
				string path = Path.Combine(text, Workspace.Instance.MetaFile);
				path = Path.ChangeExtension(path, ".meta");
				byte[] pBuffer = FileManager.Instance.FileOpen(path, ext);
				if (Workspace.Instance.FileFormat == Workspace.EFileFormat.EFF_bson)
				{
					load_bson(pBuffer);
				}
				else
				{
					load_xml(pBuffer);
				}
				return;
			}
			list = FileManager.Instance.DirOpen(text, ext);
			foreach (byte[] item in list)
			{
				if (Workspace.Instance.FileFormat == Workspace.EFileFormat.EFF_bson)
				{
					load_bson(item);
				}
				else
				{
					load_xml(item);
				}
			}
		}
		catch (Exception)
		{
			int num = list?.Count ?? 0;
			_ = $"Load Meta Error: there are {num} meta fiels in {text}";
		}
	}

	private static void registerCustomizedProperty(AgentMeta meta, string propName, string typeName, string valueStr, bool isStatic)
	{
		typeName = typeName.Replace("::", ".");
		uint num = Utils.MakeVariableId(propName);
		IProperty property = meta.GetProperty(num);
		ICustomizedProperty customizedProperty = CreateCustomizedProperty(typeName, num, propName, valueStr);
		if (property != null && customizedProperty != null)
		{
			object valueObject = customizedProperty.GetValueObject(null);
			object valueObject2 = property.GetValueObject(null);
			if (valueObject != null && valueObject2 != null && valueObject.GetType() == valueObject2.GetType())
			{
				return;
			}
			_ = $"The type of '{propName}' has been modified to {typeName}, which would bring the unpredictable consequences.";
		}
		if (isStatic)
		{
			meta.RegisterStaticCustomizedProperty(num, customizedProperty);
		}
		else
		{
			meta.RegisterCustomizedProperty(num, customizedProperty);
		}
		if (Utils.IsArrayType(GetTypeFromName(typeName)))
		{
			int length = "vector<".Length;
			typeName = typeName.Substring(length, typeName.Length - length - 1);
			ICustomizedProperty property2 = CreateCustomizedArrayItemProperty(typeName, num, propName);
			num = Utils.MakeVariableId(propName + "[]");
			if (isStatic)
			{
				meta.RegisterStaticCustomizedProperty(num, property2);
			}
			else
			{
				meta.RegisterCustomizedProperty(num, property2);
			}
		}
	}

	private static bool checkSignature(string signatureStr)
	{
		if (signatureStr != TotalSignature.ToString())
		{
			return false;
		}
		return true;
	}

	private static bool load_xml(byte[] pBuffer)
	{
		try
		{
			string xml = Encoding.UTF8.GetString(pBuffer);
			SecurityParser securityParser = new SecurityParser();
			securityParser.LoadXml(xml);
			SecurityElement securityElement = securityParser.ToXml();
			if (securityElement.Children == null || (securityElement.Tag != "agents" && securityElement.Children.Count != 1))
			{
				return false;
			}
			securityElement.Attribute("version");
			checkSignature(securityElement.Attribute("signature"));
			foreach (SecurityElement child in securityElement.Children)
			{
				if (!(child.Tag == "agent") || child.Children == null)
				{
					continue;
				}
				uint num = Utils.MakeVariableId(child.Attribute("type").Replace("::", "."));
				AgentMeta agentMeta = GetMeta(num);
				if (agentMeta == null)
				{
					agentMeta = new AgentMeta();
					_agentMetas.set_Item(num, agentMeta);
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
								string propName = child3.Attribute("name");
								string typeName = child3.Attribute("type").Replace("::", ".");
								string valueStr = child3.Attribute("defaultvalue");
								string text2 = child3.Attribute("static");
								bool isStatic = !string.IsNullOrEmpty(text2) && text2 == "true";
								registerCustomizedProperty(agentMeta, propName, typeName, valueStr, isStatic);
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

	private static bool load_bson(byte[] pBuffer)
	{
		try
		{
			BsonDeserizer bsonDeserizer = new BsonDeserizer();
			if (bsonDeserizer.Init(pBuffer))
			{
				BsonDeserizer.BsonTypes bsonTypes = bsonDeserizer.ReadType();
				if (bsonTypes == BsonDeserizer.BsonTypes.BT_AgentsElement)
				{
					bsonDeserizer.OpenDocument();
					int version = int.Parse(bsonDeserizer.ReadString());
					checkSignature(bsonDeserizer.ReadString());
					bsonTypes = bsonDeserizer.ReadType();
					while (true)
					{
						switch (bsonTypes)
						{
						case BsonDeserizer.BsonTypes.BT_AgentElement:
							load_agent(version, bsonDeserizer);
							break;
						case BsonDeserizer.BsonTypes.BT_None:
							bsonDeserizer.CloseDocument(bEatEod: false);
							return true;
						}
						bsonTypes = bsonDeserizer.ReadType();
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	private static bool load_agent(int version, BsonDeserizer d)
	{
		try
		{
			d.OpenDocument();
			string text = d.ReadString().Replace("::", ".");
			d.ReadString();
			uint num = Utils.MakeVariableId(text);
			AgentMeta agentMeta = GetMeta(num);
			if (agentMeta == null)
			{
				agentMeta = new AgentMeta();
				_agentMetas.set_Item(num, agentMeta);
			}
			bool flag = false;
			if (d.ReadString() != agentMeta.Signature.ToString())
			{
				flag = true;
			}
			BsonDeserizer.BsonTypes bsonTypes = d.ReadType();
			while (true)
			{
				switch (bsonTypes)
				{
				case BsonDeserizer.BsonTypes.BT_PropertiesElement:
					d.OpenDocument();
					bsonTypes = d.ReadType();
					while (true)
					{
						switch (bsonTypes)
						{
						case BsonDeserizer.BsonTypes.BT_PropertyElement:
						{
							d.OpenDocument();
							string propName = d.ReadString();
							string typeName = d.ReadString();
							string text2 = d.ReadString();
							bool num2 = !string.IsNullOrEmpty(text2) && text2 == "true";
							string text3 = d.ReadString();
							bool isStatic = !string.IsNullOrEmpty(text3) && text3 == "true";
							if (!num2)
							{
								string valueStr = d.ReadString();
								if (flag)
								{
									registerCustomizedProperty(agentMeta, propName, typeName, valueStr, isStatic);
								}
							}
							else
							{
								d.ReadString();
							}
							d.CloseDocument(bEatEod: true);
							goto IL_011f;
						}
						default:
							goto IL_011f;
						case BsonDeserizer.BsonTypes.BT_None:
							break;
						}
						break;
						IL_011f:
						bsonTypes = d.ReadType();
					}
					d.CloseDocument(bEatEod: false);
					break;
				case BsonDeserizer.BsonTypes.BT_MethodsElement:
					load_methods(d, text, bsonTypes);
					break;
				case BsonDeserizer.BsonTypes.BT_None:
					d.CloseDocument(bEatEod: false);
					return true;
				}
				bsonTypes = d.ReadType();
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	private static void load_methods(BsonDeserizer d, string agentType, BsonDeserizer.BsonTypes type)
	{
		d.OpenDocument();
		for (type = d.ReadType(); type == BsonDeserizer.BsonTypes.BT_MethodElement; type = d.ReadType())
		{
			d.OpenDocument();
			d.ReadString();
			d.ReadString();
			for (type = d.ReadType(); type == BsonDeserizer.BsonTypes.BT_ParameterElement; type = d.ReadType())
			{
				d.OpenDocument();
				d.ReadString();
				d.ReadString();
				d.CloseDocument(bEatEod: true);
			}
			d.CloseDocument(bEatEod: false);
		}
		d.CloseDocument(bEatEod: false);
	}
}

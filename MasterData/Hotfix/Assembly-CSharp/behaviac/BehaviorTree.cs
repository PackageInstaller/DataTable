using System;
using System.Collections.Generic;
using System.Security;
using System.Text;
using MiniXml;

namespace behaviac;

public class BehaviorTree : BehaviorNode
{
	private const int SupportedVersion = 5;

	private Dictionary<uint, ICustomizedProperty> m_localProps;

	protected string m_name;

	private bool m_bIsFSM;

	public Dictionary<uint, ICustomizedProperty> LocalProps => m_localProps;

	public bool IsFSM
	{
		get
		{
			return m_bIsFSM;
		}
		set
		{
			m_bIsFSM = value;
		}
	}

	public void AddPar(string agentType, string typeName, string name, string valueStr)
	{
		AddLocal(agentType, typeName, name, valueStr);
	}

	public void AddLocal(string agentType, string typeName, string name, string valueStr)
	{
		if (m_localProps == null)
		{
			m_localProps = new Dictionary<uint, ICustomizedProperty>();
		}
		uint num = Utils.MakeVariableId(name);
		ICustomizedProperty value = AgentMeta.CreateProperty(typeName, num, name, valueStr);
		m_localProps.set_Item(num, value);
		Type elementTypeFromName = Utils.GetElementTypeFromName(typeName);
		if (elementTypeFromName != null)
		{
			typeName = Utils.GetNativeTypeName(elementTypeFromName);
			value = AgentMeta.CreateArrayItemProperty(typeName, num, name);
			num = Utils.MakeVariableId(name + "[]");
			m_localProps.set_Item(num, value);
		}
	}

	public void InstantiatePars(Dictionary<uint, IInstantiatedVariable> vars)
	{
		if (m_localProps == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, ICustomizedProperty> localProp in m_localProps)
		{
			vars.set_Item(localProp.Key, localProp.Value.Instantiate());
		}
	}

	public void UnInstantiatePars(Dictionary<uint, IInstantiatedVariable> vars)
	{
		if (m_localProps == null)
		{
			return;
		}
		foreach (uint key in m_localProps.Keys)
		{
			vars.Remove(key);
		}
	}

	protected override void load_local(int version, string agentType, SecurityElement node)
	{
		if (!(node.Tag != "par"))
		{
			string name = node.Attribute("name");
			string typeName = node.Attribute("type").Replace("::", ".");
			string valueStr = node.Attribute("value");
			AddLocal(agentType, typeName, name, valueStr);
		}
	}

	protected override void load_local(int version, string agentType, BsonDeserizer d)
	{
		d.OpenDocument();
		string name = d.ReadString();
		string typeName = d.ReadString().Replace("::", ".");
		string valueStr = d.ReadString();
		AddLocal(agentType, typeName, name, valueStr);
		d.CloseDocument(bEatEod: true);
	}

	public bool load_xml(byte[] pBuffer)
	{
		try
		{
			string xml = Encoding.UTF8.GetString(pBuffer);
			SecurityParser securityParser = new SecurityParser();
			securityParser.LoadXml(xml);
			SecurityElement securityElement = securityParser.ToXml();
			if (securityElement.Tag != "behavior" && (securityElement.Children == null || securityElement.Children.Count != 1))
			{
				return false;
			}
			m_name = securityElement.Attribute("name");
			string agentType = securityElement.Attribute("agenttype").Replace("::", ".");
			string text = securityElement.Attribute("fsm");
			int version = int.Parse(securityElement.Attribute("version"));
			_ = 5;
			SetClassNameString("BehaviorTree");
			SetId(-1);
			if (!string.IsNullOrEmpty(text) && text == "true")
			{
				m_bIsFSM = true;
			}
			load_properties_pars_attachments_children(bNode: true, version, agentType, securityElement);
			return true;
		}
		catch (Exception)
		{
		}
		return false;
	}

	public bool load_bson(byte[] pBuffer)
	{
		try
		{
			BsonDeserizer bsonDeserizer = new BsonDeserizer();
			if (bsonDeserizer.Init(pBuffer) && bsonDeserizer.ReadType() == BsonDeserizer.BsonTypes.BT_BehaviorElement)
			{
				bsonDeserizer.OpenDocument();
				m_name = bsonDeserizer.ReadString();
				string agentType = bsonDeserizer.ReadString().Replace("::", ".");
				bool bIsFSM = bsonDeserizer.ReadBool();
				int version = Convert.ToInt32(bsonDeserizer.ReadString());
				_ = 5;
				SetClassNameString("BehaviorTree");
				SetId(-1);
				m_bIsFSM = bIsFSM;
				load_properties_pars_attachments_children(version, agentType, bsonDeserizer, bIsTransition: false);
				bsonDeserizer.CloseDocument(bEatEod: false);
				return true;
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	public string GetName()
	{
		return m_name;
	}

	public void SetName(string name)
	{
		m_name = name;
	}

	protected override BehaviorTask createTask()
	{
		return new BehaviorTreeTask();
	}
}

using System;
using System.Collections.Generic;
using System.Security;
using System.Text;
using MiniXml;

namespace behaviac;

public class BehaviorTree : BehaviorNode
{
	private const int _0024ze = 5;

	private Dictionary<uint, ICustomizedProperty> _0024Ze;

	protected string m_name;

	private bool _0024aE;

	public Dictionary<uint, ICustomizedProperty> LocalProps => _0024Ze;

	public bool IsFSM
	{
		get
		{
			return _0024aE;
		}
		set
		{
			_0024aE = value;
		}
	}

	public void _0024fD(string _1, string _1, string _1, string _1)
	{
		_0024FD(_1, _1, _1, _1);
	}

	public void _0024FD(string _1, string _1, string _1, string _1)
	{
		if (_0024Ze == null)
		{
			_0024Ze = new Dictionary<uint, ICustomizedProperty>();
		}
		uint num = Utils._0024fC(_1);
		ICustomizedProperty value = AgentMeta._0024LB(_1, num, _1, _1);
		_0024Ze.set_Item(num, value);
		Type type = Utils._0024jC(_1);
		if (type != null)
		{
			_1 = Utils._0024lC(type);
			value = AgentMeta._0024mB(_1, num, _1);
			num = Utils._0024fC(_1 + "[]");
			_0024Ze.set_Item(num, value);
		}
	}

	public void _0024gD(Dictionary<uint, IInstantiatedVariable> _1)
	{
		if (_0024Ze != null)
		{
			Dictionary<uint, ICustomizedProperty>.KeyCollection.Enumerator enumerator = _0024Ze.Keys.GetEnumerator();
			while (enumerator.MoveNext())
			{
				uint current = enumerator.Current;
				_1.set_Item(current, _0024Ze.get_Item(current)._0024Vyc());
			}
		}
	}

	public void _0024GD(Dictionary<uint, IInstantiatedVariable> _1)
	{
		if (_0024Ze != null)
		{
			Dictionary<uint, ICustomizedProperty>.KeyCollection.Enumerator enumerator = _0024Ze.Keys.GetEnumerator();
			while (enumerator.MoveNext())
			{
				uint current = enumerator.Current;
				_1.Remove(current);
			}
		}
	}

	protected override void _0024OYc(int _1, string _1, SecurityElement _1)
	{
		if (!(_1.Tag != "par"))
		{
			string text = _1.Attribute("name");
			string text2 = _1.Attribute("type").Replace("::", ".");
			string text3 = _1.Attribute("value");
			_0024FD(_1, text2, text, text3);
		}
	}

	protected override void _0024pYc(int _1, string _1, BsonDeserizer _1)
	{
		_1._0024Kd();
		string text = _1._0024od();
		string text2 = _1._0024od().Replace("::", ".");
		string text3 = _1._0024od();
		_0024FD(_1, text2, text, text3);
		_1._0024ld(_1: true);
	}

	public bool _0024hD(byte[] _1)
	{
		try
		{
			string text = Encoding.UTF8.GetString(_1);
			SecurityParser securityParser = new SecurityParser();
			securityParser.LoadXml(text);
			SecurityElement securityElement = securityParser.ToXml();
			if (securityElement.Tag != "behavior" && (securityElement.Children == null || securityElement.Children.Count != 1))
			{
				return false;
			}
			m_name = securityElement.Attribute("name");
			string text2 = securityElement.Attribute("agenttype").Replace("::", ".");
			string text3 = securityElement.Attribute("fsm");
			int num = int.Parse(securityElement.Attribute("version"));
			if (num != 5)
			{
				Debug._0024TC($"'{m_name}' Version({num}), while Version({5}) is supported, please update runtime or rexport data using the latest designer");
			}
			_0024aD("BehaviorTree");
			_0024BD(-1);
			if (!string.IsNullOrEmpty(text3) && text3 == "true")
			{
				_0024aE = true;
			}
			_0024td(_1: true, num, text2, securityElement);
			return true;
		}
		catch (Exception)
		{
		}
		return false;
	}

	public bool _0024HD(byte[] _1)
	{
		try
		{
			BsonDeserizer bsonDeserizer = new BsonDeserizer();
			if (bsonDeserizer._0024Jd(_1) && bsonDeserizer._0024Ld() == BsonDeserizer.BsonTypes.BT_BehaviorElement)
			{
				bsonDeserizer._0024Kd();
				m_name = bsonDeserizer._0024od();
				string text = bsonDeserizer._0024od().Replace("::", ".");
				bool flag = bsonDeserizer._0024Nd();
				int num = Convert.ToInt32(bsonDeserizer._0024od());
				if (num != 5)
				{
					Debug._0024TC($"'{m_name}' Version({num}), while Version({5}) is supported, please update runtime or rexport data using the latest designer");
				}
				_0024aD("BehaviorTree");
				_0024BD(-1);
				_0024aE = flag;
				_0024Xd(num, text, bsonDeserizer, _1: false);
				bsonDeserizer._0024ld(_1: false);
				return true;
			}
		}
		catch (Exception ex)
		{
			Debug._0024TC($"load_bson failed: {ex.ToString()} Length={_1.Length}");
		}
		return false;
	}

	public string _0024iD()
	{
		return m_name;
	}

	public void _0024ID(string _1)
	{
		m_name = _1;
	}

	protected override BehaviorTask _0024MYc()
	{
		return new BehaviorTreeTask();
	}
}

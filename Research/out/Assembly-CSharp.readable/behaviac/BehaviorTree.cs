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

	public void _0024fD(string p1, string p2, string p3, string p4)
	{
		_0024FD(p1, p2, p3, p4);
	}

	public void _0024FD(string p1, string p2, string p3, string p4)
	{
		if (_0024Ze == null)
		{
			_0024Ze = new Dictionary<uint, ICustomizedProperty>();
		}
		uint num = Utils._0024fC(p3);
		ICustomizedProperty value = AgentMeta._0024LB(p2, num, p3, p4);
		_0024Ze.set_Item(num, value);
		Type type = Utils._0024jC(p2);
		if (type != null)
		{
			p2 = Utils._0024lC(type);
			value = AgentMeta._0024mB(p2, num, p3);
			num = Utils._0024fC(p3 + "[]");
			_0024Ze.set_Item(num, value);
		}
	}

	public void _0024gD(Dictionary<uint, IInstantiatedVariable> p1)
	{
		if (_0024Ze != null)
		{
			Dictionary<uint, ICustomizedProperty>.KeyCollection.Enumerator enumerator = _0024Ze.Keys.GetEnumerator();
			while (enumerator.MoveNext())
			{
				uint current = enumerator.Current;
				p1.set_Item(current, _0024Ze.get_Item(current)._0024Qzc());
			}
		}
	}

	public void _0024GD(Dictionary<uint, IInstantiatedVariable> p1)
	{
		if (_0024Ze != null)
		{
			Dictionary<uint, ICustomizedProperty>.KeyCollection.Enumerator enumerator = _0024Ze.Keys.GetEnumerator();
			while (enumerator.MoveNext())
			{
				uint current = enumerator.Current;
				p1.Remove(current);
			}
		}
	}

	protected override void _0024JZc(int p1, string p2, SecurityElement p3)
	{
		if (!(p3.Tag != "par"))
		{
			string p4 = p3.Attribute("name");
			string p5 = p3.Attribute("type").Replace("::", ".");
			string p6 = p3.Attribute("value");
			_0024FD(p2, p5, p4, p6);
		}
	}

	protected override void _0024kZc(int p1, string p2, BsonDeserizer p3)
	{
		p3._0024Kd();
		string p4 = p3._0024od();
		string p5 = p3._0024od().Replace("::", ".");
		string p6 = p3._0024od();
		_0024FD(p2, p5, p4, p6);
		p3._0024ld(p1: true);
	}

	public bool _0024hD(byte[] p1)
	{
		try
		{
			string p2 = Encoding.UTF8.GetString(p1);
			SecurityParser securityParser = new SecurityParser();
			securityParser.LoadXml(p2);
			SecurityElement securityElement = securityParser.ToXml();
			if (securityElement.Tag != "behavior" && (securityElement.Children == null || securityElement.Children.Count != 1))
			{
				return false;
			}
			m_name = securityElement.Attribute("name");
			string p3 = securityElement.Attribute("agenttype").Replace("::", ".");
			string text = securityElement.Attribute("fsm");
			int num = int.Parse(securityElement.Attribute("version"));
			if (num != 5)
			{
				Debug._0024TC($"'{m_name}' Version({num}), while Version({5}) is supported, please update runtime or rexport data using the latest designer");
			}
			_0024aD("BehaviorTree");
			_0024BD(-1);
			if (!string.IsNullOrEmpty(text) && text == "true")
			{
				_0024aE = true;
			}
			_0024td(p1: true, num, p3, securityElement);
			return true;
		}
		catch (Exception)
		{
		}
		return false;
	}

	public bool _0024HD(byte[] p1)
	{
		try
		{
			BsonDeserizer bsonDeserizer = new BsonDeserizer();
			if (bsonDeserizer._0024Jd(p1) && bsonDeserizer._0024Ld() == BsonDeserizer.BsonTypes.BT_BehaviorElement)
			{
				bsonDeserizer._0024Kd();
				m_name = bsonDeserizer._0024od();
				string p2 = bsonDeserizer._0024od().Replace("::", ".");
				bool flag = bsonDeserizer._0024Nd();
				int num = Convert.ToInt32(bsonDeserizer._0024od());
				if (num != 5)
				{
					Debug._0024TC($"'{m_name}' Version({num}), while Version({5}) is supported, please update runtime or rexport data using the latest designer");
				}
				_0024aD("BehaviorTree");
				_0024BD(-1);
				_0024aE = flag;
				_0024Xd(num, p2, bsonDeserizer, p4: false);
				bsonDeserizer._0024ld(p1: false);
				return true;
			}
		}
		catch (Exception ex)
		{
			Debug._0024TC($"load_bson failed: {ex.ToString()} Length={p1.Length}");
		}
		return false;
	}

	public string _0024iD()
	{
		return m_name;
	}

	public void _0024ID(string p1)
	{
		m_name = p1;
	}

	protected override BehaviorTask _0024HZc()
	{
		return new BehaviorTreeTask();
	}
}

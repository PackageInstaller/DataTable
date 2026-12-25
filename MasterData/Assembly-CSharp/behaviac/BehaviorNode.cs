using System;
using System.Collections;
using System.Collections.Generic;
using System.Security;

namespace behaviac;

public abstract class BehaviorNode
{
	private string _0024ue;

	private int _0024Ue;

	protected List<BehaviorNode> m_events;

	private List<Precondition> _0024ve;

	private List<Effector> _0024Ve;

	protected bool m_loadAttachment;

	private byte _0024we;

	private byte _0024We;

	private byte _0024xe;

	private byte _0024Xe;

	private byte _0024ye;

	private byte _0024Ye;

	protected BehaviorNode m_parent;

	protected List<BehaviorNode> m_children;

	protected BehaviorNode m_customCondition;

	protected bool m_bHasEvents;

	public BehaviorNode Parent => m_parent;

	public int PreconditionsCount
	{
		get
		{
			if (_0024ve != null)
			{
				return _0024ve.Count;
			}
			return 0;
		}
	}

	public BehaviorTask _0024pd()
	{
		BehaviorTask behaviorTask = _0024HZc();
		behaviorTask._0024NZc(this);
		return behaviorTask;
	}

	public bool _0024Pd()
	{
		return m_bHasEvents;
	}

	public void _0024qd(bool p1)
	{
		m_bHasEvents = p1;
	}

	public int _0024Qd()
	{
		if (m_children != null)
		{
			return m_children.Count;
		}
		return 0;
	}

	public BehaviorNode _0024rd(int p1)
	{
		if (m_children != null && p1 < m_children.Count)
		{
			return m_children.get_Item(p1);
		}
		return null;
	}

	public BehaviorNode _0024Rd(int p1)
	{
		if (m_children != null && m_children.Count > 0)
		{
			for (int i = 0; i < m_children.Count; i++)
			{
				BehaviorNode behaviorNode = m_children.get_Item(i);
				if (behaviorNode._0024bD() == p1)
				{
					return behaviorNode;
				}
			}
		}
		return null;
	}

	public void _0024sd()
	{
		if (m_events != null)
		{
			m_events.Clear();
			m_events = null;
		}
		if (_0024ve != null)
		{
			_0024ve.Clear();
			_0024ve = null;
		}
		if (_0024Ve != null)
		{
			_0024Ve.Clear();
			_0024Ve = null;
		}
		if (m_children != null)
		{
			m_children.Clear();
			m_children = null;
		}
	}

	public virtual bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		return true;
	}

	public virtual bool _0024jZc()
	{
		return false;
	}

	protected static BehaviorNode _0024Sd(string p1)
	{
		return Workspace.Instance._0024yE(p1);
	}

	protected virtual void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		string p4 = _0024AD().Replace(".", "::");
		Workspace.Instance._0024CE(p4, p3);
	}

	protected virtual void _0024JZc(int p1, string p2, SecurityElement p3)
	{
	}

	protected void _0024td(bool p1, int p2, string p3, SecurityElement p4)
	{
		bool flag = _0024Pd();
		if (p4.Children != null)
		{
			List<property_t> p5 = new List<property_t>();
			foreach (SecurityElement child in p4.Children)
			{
				if (_0024Ud(ref p5, child, p2, p3))
				{
					continue;
				}
				if (p1)
				{
					if (child.Tag == "attachment")
					{
						flag = _0024ud(p2, p3, flag, child);
					}
					else if (child.Tag == "custom")
					{
						SecurityElement p6 = (SecurityElement)child.Children.get_Item(0);
						BehaviorNode customCondition = _0024vd(p3, p6, p2);
						m_customCondition = customCondition;
					}
					else if (child.Tag == "node")
					{
						BehaviorNode behaviorNode = _0024vd(p3, child, p2);
						flag |= behaviorNode.m_bHasEvents;
						_0024lZc(behaviorNode);
					}
				}
				else if (child.Tag == "attachment")
				{
					flag = _0024ud(p2, p3, flag, child);
				}
			}
			if (p5.Count > 0)
			{
				_0024gZc(p2, p3, p5);
			}
		}
		m_bHasEvents |= flag;
	}

	private void _0024Td(int p1, string p2, bool p3, SecurityElement p4)
	{
		m_loadAttachment = true;
		_0024td(p1: false, p1, p2, p4);
		m_loadAttachment = false;
	}

	private bool _0024ud(int p1, string p2, bool p3, SecurityElement p4)
	{
		try
		{
			string text = p4.Attribute("class");
			if (text == null)
			{
				_0024Td(p1, p2, p3, p4);
				return true;
			}
			BehaviorNode behaviorNode = _0024Sd(text);
			if (behaviorNode != null)
			{
				behaviorNode._0024aD(text);
				string value = p4.Attribute("id");
				behaviorNode._0024BD(Convert.ToInt32(value));
				bool p5 = false;
				bool p6 = false;
				bool p7 = false;
				switch (p4.Attribute("flag"))
				{
				case "precondition":
					p5 = true;
					break;
				case "effector":
					p6 = true;
					break;
				case "transition":
					p7 = true;
					break;
				}
				behaviorNode._0024td(p1: false, p1, p2, p4);
				_0024KZc(behaviorNode, p5, p6, p7);
				p3 |= behaviorNode is Event;
			}
			return p3;
		}
		catch (Exception)
		{
			return p3;
		}
	}

	private bool _0024Ud(ref List<property_t> p1, SecurityElement p2, int p3, string p4)
	{
		try
		{
			if (p2.Tag == "property")
			{
				{
					IEnumerator enumerator = p2.Attributes.Keys.GetEnumerator();
					try
					{
						if (enumerator.MoveNext())
						{
							string text = (string)enumerator.Current;
							string p5 = (string)p2.Attributes.get_Item((object)text);
							property_t item = new property_t(text, p5);
							p1.Add(item);
						}
					}
					finally
					{
						IDisposable disposable = enumerator as IDisposable;
						if (disposable != null)
						{
							disposable.Dispose();
						}
					}
				}
				return true;
			}
			if (p2.Tag == "pars")
			{
				if (p2.Children != null)
				{
					foreach (SecurityElement child in p2.Children)
					{
						if (child.Tag == "par")
						{
							_0024JZc(p3, p4, child);
						}
					}
				}
				return true;
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	protected static BehaviorNode _0024vd(string p1, SecurityElement p2, int p3)
	{
		string p4 = p2.Attribute("class");
		BehaviorNode behaviorNode = _0024Sd(p4);
		if (behaviorNode != null)
		{
			behaviorNode._0024aD(p4);
			string value = p2.Attribute("id");
			behaviorNode._0024BD(Convert.ToInt32(value));
			behaviorNode._0024td(p1: true, p3, p1, p2);
		}
		return behaviorNode;
	}

	protected void _0024Vd(int p1, string p2, BsonDeserizer p3)
	{
		p3._0024Kd();
		List<property_t> list = new List<property_t>();
		for (BsonDeserizer.BsonTypes bsonTypes = p3._0024Ld(); bsonTypes == BsonDeserizer.BsonTypes.BT_String; bsonTypes = p3._0024Ld())
		{
			string p4 = p3._0024od();
			string p5 = p3._0024od();
			list.Add(new property_t(p4, p5));
		}
		if (list.Count > 0)
		{
			_0024gZc(p1, p2, list);
		}
		p3._0024ld(p1: false);
	}

	protected void _0024wd(int p1, string p2, BsonDeserizer p3)
	{
		p3._0024Kd();
		for (BsonDeserizer.BsonTypes bsonTypes = p3._0024Ld(); bsonTypes == BsonDeserizer.BsonTypes.BT_ParElement; bsonTypes = p3._0024Ld())
		{
			_0024kZc(p1, p2, p3);
		}
		p3._0024ld(p1: false);
	}

	protected void _0024Wd(int p1, string p2, BsonDeserizer p3)
	{
		p3._0024Kd();
		BehaviorNode behaviorNode = _0024yd(p2, p3, p1);
		bool bHasEvents = behaviorNode.m_bHasEvents;
		_0024lZc(behaviorNode);
		m_bHasEvents |= bHasEvents;
		p3._0024ld(p1: false);
	}

	protected void _0024xd(int p1, string p2, BsonDeserizer p3)
	{
		p3._0024Kd();
		p3._0024Ld();
		p3._0024Kd();
		BehaviorNode customCondition = _0024yd(p2, p3, p1);
		m_customCondition = customCondition;
		p3._0024ld(p1: false);
		p3._0024ld(p1: false);
		p3._0024Ld();
	}

	protected void _0024Xd(int p1, string p2, BsonDeserizer p3, bool p4)
	{
		BsonDeserizer.BsonTypes bsonTypes = p3._0024Ld();
		while (true)
		{
			switch (bsonTypes)
			{
			case BsonDeserizer.BsonTypes.BT_PropertiesElement:
				try
				{
					_0024Vd(p1, p2, p3);
				}
				catch (Exception)
				{
				}
				break;
			case BsonDeserizer.BsonTypes.BT_ParsElement:
				_0024wd(p1, p2, p3);
				break;
			case BsonDeserizer.BsonTypes.BT_AttachmentsElement:
				_0024Yd(p1, p2, p3, p4);
				m_bHasEvents |= _0024Pd();
				break;
			case BsonDeserizer.BsonTypes.BT_Custom:
				_0024xd(p1, p2, p3);
				break;
			case BsonDeserizer.BsonTypes.BT_NodeElement:
				_0024Wd(p1, p2, p3);
				break;
			case BsonDeserizer.BsonTypes.BT_None:
				return;
			}
			bsonTypes = p3._0024Ld();
		}
	}

	protected BehaviorNode _0024yd(string p1, BsonDeserizer p2, int p3)
	{
		string p4 = p2._0024od();
		BehaviorNode behaviorNode = _0024Sd(p4);
		if (behaviorNode != null)
		{
			behaviorNode._0024aD(p4);
			string value = p2._0024od();
			behaviorNode._0024BD(Convert.ToInt32(value));
			behaviorNode._0024Xd(p3, p1, p2, p4: false);
		}
		return behaviorNode;
	}

	protected virtual void _0024kZc(int p1, string p2, BsonDeserizer p3)
	{
	}

	protected void _0024Yd(int p1, string p2, BsonDeserizer p3, bool p4)
	{
		p3._0024Kd();
		BsonDeserizer.BsonTypes bsonTypes;
		for (bsonTypes = p3._0024Ld(); bsonTypes == BsonDeserizer.BsonTypes.BT_AttachmentElement; bsonTypes = p3._0024Ld())
		{
			p3._0024Kd();
			if (p4)
			{
				m_loadAttachment = true;
				_0024Xd(p1, p2, p3, p4: false);
				m_loadAttachment = false;
			}
			else
			{
				string p5 = p3._0024od();
				BehaviorNode behaviorNode = _0024Sd(p5);
				if (behaviorNode != null)
				{
					behaviorNode._0024aD(p5);
					string value = p3._0024od();
					behaviorNode._0024BD(Convert.ToInt32(value));
					bool p6 = p3._0024Nd();
					bool p7 = p3._0024Nd();
					bool p8 = p3._0024Nd();
					behaviorNode._0024Xd(p1, p2, p3, p8);
					_0024KZc(behaviorNode, p6, p7, p8);
					m_bHasEvents |= behaviorNode is Event;
				}
			}
			p3._0024ld(p1: false);
		}
		if (bsonTypes != BsonDeserizer.BsonTypes.BT_None)
		{
			switch (bsonTypes)
			{
			case BsonDeserizer.BsonTypes.BT_ParsElement:
				_0024wd(p1, p2, p3);
				break;
			case BsonDeserizer.BsonTypes.BT_AttachmentsElement:
				_0024Yd(p1, p2, p3, p4);
				m_bHasEvents |= _0024Pd();
				break;
			}
			bsonTypes = p3._0024Ld();
		}
		p3._0024ld(p1: false);
	}

	protected BehaviorNode _0024zd(int p1, string p2, BsonDeserizer p3)
	{
		p3._0024Kd();
		p3._0024Ld();
		p3._0024Kd();
		BehaviorNode result = _0024yd(p2, p3, p1);
		p3._0024ld(p1: false);
		p3._0024Ld();
		p3._0024ld(p1: false);
		return result;
	}

	public void _0024Zd(BehaviorNode p1, bool p2, bool p3)
	{
		_0024KZc(p1, p2, p3, p4: false);
	}

	public virtual void _0024KZc(BehaviorNode p1, bool p2, bool p3, bool p4)
	{
		if (p2)
		{
			if (_0024ve == null)
			{
				_0024ve = new List<Precondition>();
			}
			Precondition precondition = p1 as Precondition;
			_0024ve.Add(precondition);
			switch (precondition.Phase)
			{
			case Precondition.EPhase.E_ENTER:
				_0024we++;
				break;
			case Precondition.EPhase.E_UPDATE:
				_0024We++;
				break;
			case Precondition.EPhase.E_BOTH:
				_0024xe++;
				break;
			}
		}
		else if (p3)
		{
			if (_0024Ve == null)
			{
				_0024Ve = new List<Effector>();
			}
			Effector effector = p1 as Effector;
			_0024Ve.Add(effector);
			switch (effector.Phase)
			{
			case Effector.EPhase.E_SUCCESS:
				_0024Xe++;
				break;
			case Effector.EPhase.E_FAILURE:
				_0024ye++;
				break;
			case Effector.EPhase.E_BOTH:
				_0024Ye++;
				break;
			}
		}
		else
		{
			if (m_events == null)
			{
				m_events = new List<BehaviorNode>();
			}
			m_events.Add(p1);
		}
	}

	public virtual void _0024lZc(BehaviorNode p1)
	{
		p1.m_parent = this;
		if (m_children == null)
		{
			m_children = new List<BehaviorNode>();
		}
		m_children.Add(p1);
	}

	protected virtual EBTStatus _0024LZc(Agent p1, EBTStatus p2)
	{
		return EBTStatus.BT_FAILURE;
	}

	public void _0024aD(string p1)
	{
		_0024ue = p1;
	}

	public string _0024AD()
	{
		return _0024ue;
	}

	public int _0024bD()
	{
		return _0024Ue;
	}

	public void _0024BD(int p1)
	{
		_0024Ue = p1;
	}

	public string _0024cD()
	{
		return "";
	}

	public bool _0024CD(Agent p1, bool p2)
	{
		Precondition.EPhase ePhase = (p2 ? Precondition.EPhase.E_UPDATE : Precondition.EPhase.E_ENTER);
		if (_0024ve == null || _0024ve.Count == 0)
		{
			return true;
		}
		if (_0024xe == 0)
		{
			if (ePhase == Precondition.EPhase.E_ENTER && _0024we == 0)
			{
				return true;
			}
			if (ePhase == Precondition.EPhase.E_UPDATE && _0024We == 0)
			{
				return true;
			}
		}
		bool p3 = true;
		bool p4 = false;
		for (int i = 0; i < _0024ve.Count; i++)
		{
			Precondition precondition = _0024ve.get_Item(i);
			if (precondition != null)
			{
				Precondition.EPhase phase = precondition.Phase;
				if (ePhase == Precondition.EPhase.E_BOTH || phase == Precondition.EPhase.E_BOTH || phase == ePhase)
				{
					bool p5 = precondition._0024GZc(p1);
					_0024dD(ref p3, ref p4, precondition, p5);
				}
			}
		}
		return p4;
	}

	private static void _0024dD(ref bool p1, ref bool p2, Precondition p3, bool p4)
	{
		if (p1)
		{
			p1 = false;
			p2 = p4;
		}
		else if (p3.IsAnd)
		{
			p2 &= p4;
		}
		else
		{
			p2 |= p4;
		}
	}

	public virtual void _0024mZc(Agent p1, Effector.EPhase p2)
	{
		if (_0024Ve == null || _0024Ve.Count == 0 || (_0024Ye == 0 && ((p2 == Effector.EPhase.E_SUCCESS && _0024Xe == 0) || (p2 == Effector.EPhase.E_FAILURE && _0024ye == 0))))
		{
			return;
		}
		for (int i = 0; i < _0024Ve.Count; i++)
		{
			Effector effector = _0024Ve.get_Item(i);
			if (effector != null)
			{
				Effector.EPhase phase = effector.Phase;
				if (p2 == Effector.EPhase.E_BOTH || phase == Effector.EPhase.E_BOTH || phase == p2)
				{
					effector._0024GZc(p1);
				}
			}
		}
	}

	public bool _0024DD(string p1, Agent p2, Dictionary<uint, IInstantiatedVariable> p3)
	{
		if (m_events != null)
		{
			for (int i = 0; i < m_events.Count; i++)
			{
				if (!(m_events.get_Item(i) is Event obj) || string.IsNullOrEmpty(p1))
				{
					continue;
				}
				string text = obj._0024Hd();
				if (!string.IsNullOrEmpty(text) && text == p1)
				{
					obj._0024jd(p2, p3);
					if (obj._0024id())
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	public virtual bool _0024GZc(Agent p1)
	{
		return false;
	}

	protected bool _0024eD(Agent p1)
	{
		if (m_customCondition != null)
		{
			return m_customCondition._0024GZc(p1);
		}
		return false;
	}

	public void _0024ED(BehaviorNode p1)
	{
		m_customCondition = p1;
	}

	protected abstract BehaviorTask _0024HZc();

	public virtual bool _0024MZc(Agent p1)
	{
		return false;
	}

	public virtual bool _0024nZc(Agent p1)
	{
		return false;
	}
}

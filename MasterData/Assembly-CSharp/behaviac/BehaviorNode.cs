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
		BehaviorTask behaviorTask = _0024Quc();
		behaviorTask._0024Wuc(this);
		return behaviorTask;
	}

	public bool _0024Pd()
	{
		return m_bHasEvents;
	}

	public void _0024qd(bool _1)
	{
		m_bHasEvents = _1;
	}

	public int _0024Qd()
	{
		if (m_children != null)
		{
			return m_children.Count;
		}
		return 0;
	}

	public BehaviorNode _0024rd(int _1)
	{
		if (m_children != null && _1 < m_children.Count)
		{
			return m_children.get_Item(_1);
		}
		return null;
	}

	public BehaviorNode _0024Rd(int _1)
	{
		if (m_children != null && m_children.Count > 0)
		{
			for (int i = 0; i < m_children.Count; i++)
			{
				BehaviorNode behaviorNode = m_children.get_Item(i);
				if (behaviorNode._0024bD() == _1)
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

	public virtual bool _0024Ruc(Agent _1, BehaviorTask _1)
	{
		return true;
	}

	public virtual bool _0024suc()
	{
		return false;
	}

	protected static BehaviorNode _0024Sd(string _1)
	{
		return Workspace.Instance._0024XE(_1);
	}

	protected virtual void _0024puc(int _1, string _1, List<property_t> _1)
	{
		string text = _0024AD().Replace(".", "::");
		Workspace.Instance._0024CE(text, _1);
	}

	protected virtual void _0024Suc(int _1, string _1, SecurityElement _1)
	{
	}

	protected void _0024td(bool _1, int _1, string _1, SecurityElement _1)
	{
		bool flag = _0024Pd();
		if (_1.Children != null)
		{
			List<property_t> _2 = new List<property_t>();
			foreach (SecurityElement child in _1.Children)
			{
				if (_0024Ud(ref _2, child, _1, _1))
				{
					continue;
				}
				if (_1)
				{
					if (child.Tag == "attachment")
					{
						flag = _0024ud(_1, _1, flag, child);
					}
					else if (child.Tag == "custom")
					{
						SecurityElement securityElement2 = (SecurityElement)child.Children.get_Item(0);
						BehaviorNode customCondition = _0024vd(_1, securityElement2, _1);
						m_customCondition = customCondition;
					}
					else if (child.Tag == "node")
					{
						BehaviorNode behaviorNode = _0024vd(_1, child, _1);
						flag |= behaviorNode.m_bHasEvents;
						_0024uuc(behaviorNode);
					}
				}
				else if (child.Tag == "attachment")
				{
					flag = _0024ud(_1, _1, flag, child);
				}
			}
			if (_2.Count > 0)
			{
				_0024puc(_1, _1, _2);
			}
		}
		m_bHasEvents |= flag;
	}

	private void _0024Td(int _1, string _1, bool _1, SecurityElement _1)
	{
		m_loadAttachment = true;
		_0024td(_1: false, _1, _1, _1);
		m_loadAttachment = false;
	}

	private bool _0024ud(int _1, string _1, bool _1, SecurityElement _1)
	{
		try
		{
			string text = _1.Attribute("class");
			if (text == null)
			{
				_0024Td(_1, _1, _1, _1);
				return true;
			}
			BehaviorNode behaviorNode = _0024Sd(text);
			if (behaviorNode != null)
			{
				behaviorNode._0024aD(text);
				string value = _1.Attribute("id");
				behaviorNode._0024BD(Convert.ToInt32(value));
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				switch (_1.Attribute("flag"))
				{
				case "precondition":
					flag = true;
					break;
				case "effector":
					flag2 = true;
					break;
				case "transition":
					flag3 = true;
					break;
				}
				behaviorNode._0024td(_1: false, _1, _1, _1);
				_0024Tuc(behaviorNode, flag, flag2, flag3);
				_1 |= behaviorNode is Event;
			}
			return _1;
		}
		catch (Exception)
		{
			return _1;
		}
	}

	private bool _0024Ud(ref List<property_t> _1, SecurityElement _1, int _1, string _1)
	{
		try
		{
			if (_1.Tag == "property")
			{
				{
					IEnumerator enumerator = _1.Attributes.Keys.GetEnumerator();
					try
					{
						if (enumerator.MoveNext())
						{
							string text = (string)enumerator.Current;
							string text2 = (string)_1.Attributes.get_Item((object)text);
							property_t item = new property_t(text, text2);
							_1.Add(item);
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
			if (_1.Tag == "pars")
			{
				if (_1.Children != null)
				{
					foreach (SecurityElement child in _1.Children)
					{
						if (child.Tag == "par")
						{
							_0024Suc(_1, _1, child);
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

	protected static BehaviorNode _0024vd(string _1, SecurityElement _1, int _1)
	{
		string text = _1.Attribute("class");
		BehaviorNode behaviorNode = _0024Sd(text);
		if (behaviorNode != null)
		{
			behaviorNode._0024aD(text);
			string value = _1.Attribute("id");
			behaviorNode._0024BD(Convert.ToInt32(value));
			behaviorNode._0024td(_1: true, _1, _1, _1);
		}
		return behaviorNode;
	}

	protected void _0024Vd(int _1, string _1, BsonDeserizer _1)
	{
		_1._0024Kd();
		List<property_t> list = new List<property_t>();
		for (BsonDeserizer.BsonTypes bsonTypes = _1._0024Ld(); bsonTypes == BsonDeserizer.BsonTypes.BT_String; bsonTypes = _1._0024Ld())
		{
			string text = _1._0024od();
			string text2 = _1._0024od();
			list.Add(new property_t(text, text2));
		}
		if (list.Count > 0)
		{
			_0024puc(_1, _1, list);
		}
		_1._0024ld(_1: false);
	}

	protected void _0024wd(int _1, string _1, BsonDeserizer _1)
	{
		_1._0024Kd();
		for (BsonDeserizer.BsonTypes bsonTypes = _1._0024Ld(); bsonTypes == BsonDeserizer.BsonTypes.BT_ParElement; bsonTypes = _1._0024Ld())
		{
			_0024tuc(_1, _1, _1);
		}
		_1._0024ld(_1: false);
	}

	protected void _0024Wd(int _1, string _1, BsonDeserizer _1)
	{
		_1._0024Kd();
		BehaviorNode behaviorNode = _0024yd(_1, _1, _1);
		bool bHasEvents = behaviorNode.m_bHasEvents;
		_0024uuc(behaviorNode);
		m_bHasEvents |= bHasEvents;
		_1._0024ld(_1: false);
	}

	protected void _0024xd(int _1, string _1, BsonDeserizer _1)
	{
		_1._0024Kd();
		_1._0024Ld();
		_1._0024Kd();
		BehaviorNode customCondition = _0024yd(_1, _1, _1);
		m_customCondition = customCondition;
		_1._0024ld(_1: false);
		_1._0024ld(_1: false);
		_1._0024Ld();
	}

	protected void _0024Xd(int _1, string _1, BsonDeserizer _1, bool _1)
	{
		BsonDeserizer.BsonTypes bsonTypes = _1._0024Ld();
		while (true)
		{
			switch (bsonTypes)
			{
			case BsonDeserizer.BsonTypes.BT_PropertiesElement:
				try
				{
					_0024Vd(_1, _1, _1);
				}
				catch (Exception)
				{
				}
				break;
			case BsonDeserizer.BsonTypes.BT_ParsElement:
				_0024wd(_1, _1, _1);
				break;
			case BsonDeserizer.BsonTypes.BT_AttachmentsElement:
				_0024Yd(_1, _1, _1, _1);
				m_bHasEvents |= _0024Pd();
				break;
			case BsonDeserizer.BsonTypes.BT_Custom:
				_0024xd(_1, _1, _1);
				break;
			case BsonDeserizer.BsonTypes.BT_NodeElement:
				_0024Wd(_1, _1, _1);
				break;
			case BsonDeserizer.BsonTypes.BT_None:
				return;
			}
			bsonTypes = _1._0024Ld();
		}
	}

	protected BehaviorNode _0024yd(string _1, BsonDeserizer _1, int _1)
	{
		string text = _1._0024od();
		BehaviorNode behaviorNode = _0024Sd(text);
		if (behaviorNode != null)
		{
			behaviorNode._0024aD(text);
			string value = _1._0024od();
			behaviorNode._0024BD(Convert.ToInt32(value));
			behaviorNode._0024Xd(_1, _1, _1, _1: false);
		}
		return behaviorNode;
	}

	protected virtual void _0024tuc(int _1, string _1, BsonDeserizer _1)
	{
	}

	protected void _0024Yd(int _1, string _1, BsonDeserizer _1, bool _1)
	{
		_1._0024Kd();
		BsonDeserizer.BsonTypes bsonTypes;
		for (bsonTypes = _1._0024Ld(); bsonTypes == BsonDeserizer.BsonTypes.BT_AttachmentElement; bsonTypes = _1._0024Ld())
		{
			_1._0024Kd();
			if (_1)
			{
				m_loadAttachment = true;
				_0024Xd(_1, _1, _1, _1: false);
				m_loadAttachment = false;
			}
			else
			{
				string text = _1._0024od();
				BehaviorNode behaviorNode = _0024Sd(text);
				if (behaviorNode != null)
				{
					behaviorNode._0024aD(text);
					string value = _1._0024od();
					behaviorNode._0024BD(Convert.ToInt32(value));
					bool flag = _1._0024Nd();
					bool flag2 = _1._0024Nd();
					bool flag3 = _1._0024Nd();
					behaviorNode._0024Xd(_1, _1, _1, flag3);
					_0024Tuc(behaviorNode, flag, flag2, flag3);
					m_bHasEvents |= behaviorNode is Event;
				}
			}
			_1._0024ld(_1: false);
		}
		if (bsonTypes != BsonDeserizer.BsonTypes.BT_None)
		{
			switch (bsonTypes)
			{
			case BsonDeserizer.BsonTypes.BT_ParsElement:
				_0024wd(_1, _1, _1);
				break;
			case BsonDeserizer.BsonTypes.BT_AttachmentsElement:
				_0024Yd(_1, _1, _1, _1);
				m_bHasEvents |= _0024Pd();
				break;
			}
			bsonTypes = _1._0024Ld();
		}
		_1._0024ld(_1: false);
	}

	protected BehaviorNode _0024zd(int _1, string _1, BsonDeserizer _1)
	{
		_1._0024Kd();
		_1._0024Ld();
		_1._0024Kd();
		BehaviorNode result = _0024yd(_1, _1, _1);
		_1._0024ld(_1: false);
		_1._0024Ld();
		_1._0024ld(_1: false);
		return result;
	}

	public void _0024Zd(BehaviorNode _1, bool _1, bool _1)
	{
		_0024Tuc(_1, _1, _1, _1: false);
	}

	public virtual void _0024Tuc(BehaviorNode _1, bool _1, bool _1, bool _1)
	{
		if (_1)
		{
			if (_0024ve == null)
			{
				_0024ve = new List<Precondition>();
			}
			Precondition precondition = _1 as Precondition;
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
		else if (_1)
		{
			if (_0024Ve == null)
			{
				_0024Ve = new List<Effector>();
			}
			Effector effector = _1 as Effector;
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
			m_events.Add(_1);
		}
	}

	public virtual void _0024uuc(BehaviorNode _1)
	{
		_1.m_parent = this;
		if (m_children == null)
		{
			m_children = new List<BehaviorNode>();
		}
		m_children.Add(_1);
	}

	protected virtual EBTStatus _0024Uuc(Agent _1, EBTStatus _1)
	{
		return EBTStatus.BT_FAILURE;
	}

	public void _0024aD(string _1)
	{
		_0024ue = _1;
	}

	public string _0024AD()
	{
		return _0024ue;
	}

	public int _0024bD()
	{
		return _0024Ue;
	}

	public void _0024BD(int _1)
	{
		_0024Ue = _1;
	}

	public string _0024cD()
	{
		return "";
	}

	public bool _0024CD(Agent _1, bool _1)
	{
		Precondition.EPhase ePhase = (_1 ? Precondition.EPhase.E_UPDATE : Precondition.EPhase.E_ENTER);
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
		bool _2 = true;
		bool _3 = false;
		for (int i = 0; i < _0024ve.Count; i++)
		{
			Precondition precondition = _0024ve.get_Item(i);
			if (precondition != null)
			{
				Precondition.EPhase phase = precondition.Phase;
				if (ePhase == Precondition.EPhase.E_BOTH || phase == Precondition.EPhase.E_BOTH || phase == ePhase)
				{
					bool flag = precondition._0024Puc(_1);
					_0024dD(ref _2, ref _3, precondition, flag);
				}
			}
		}
		return _3;
	}

	private static void _0024dD(ref bool _1, ref bool _1, Precondition _1, bool _1)
	{
		if (_1)
		{
			_1 = false;
			_1 = _1;
		}
		else if (_1.IsAnd)
		{
			_1 &= _1;
		}
		else
		{
			_1 |= _1;
		}
	}

	public virtual void _0024vuc(Agent _1, Effector.EPhase _1)
	{
		if (_0024Ve == null || _0024Ve.Count == 0 || (_0024Ye == 0 && ((_1 == Effector.EPhase.E_SUCCESS && _0024Xe == 0) || (_1 == Effector.EPhase.E_FAILURE && _0024ye == 0))))
		{
			return;
		}
		for (int i = 0; i < _0024Ve.Count; i++)
		{
			Effector effector = _0024Ve.get_Item(i);
			if (effector != null)
			{
				Effector.EPhase phase = effector.Phase;
				if (_1 == Effector.EPhase.E_BOTH || phase == Effector.EPhase.E_BOTH || phase == _1)
				{
					effector._0024Puc(_1);
				}
			}
		}
	}

	public bool _0024DD(string _1, Agent _1, Dictionary<uint, IInstantiatedVariable> _1)
	{
		if (m_events != null)
		{
			for (int i = 0; i < m_events.Count; i++)
			{
				if (!(m_events.get_Item(i) is Event obj) || string.IsNullOrEmpty(_1))
				{
					continue;
				}
				string text = obj._0024Hd();
				if (!string.IsNullOrEmpty(text) && text == _1)
				{
					obj._0024jd(_1, _1);
					if (obj._0024id())
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	public virtual bool _0024Puc(Agent _1)
	{
		return false;
	}

	protected bool _0024eD(Agent _1)
	{
		if (m_customCondition != null)
		{
			return m_customCondition._0024Puc(_1);
		}
		return false;
	}

	public void _0024ED(BehaviorNode _1)
	{
		m_customCondition = _1;
	}

	protected abstract BehaviorTask _0024Quc();

	public virtual bool _0024Vuc(Agent _1)
	{
		return false;
	}

	public virtual bool _0024wuc(Agent _1)
	{
		return false;
	}
}

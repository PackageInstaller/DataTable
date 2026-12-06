using System;
using System.Collections;
using System.Collections.Generic;
using System.Security;

namespace behaviac;

public abstract class BehaviorNode
{
	private string m_className;

	private int m_id;

	protected List<BehaviorNode> m_events;

	private List<Precondition> m_preconditions;

	private List<Effector> m_effectors;

	protected bool m_loadAttachment;

	private byte m_enter_precond;

	private byte m_update_precond;

	private byte m_both_precond;

	private byte m_success_effectors;

	private byte m_failure_effectors;

	private byte m_both_effectors;

	protected BehaviorNode m_parent;

	protected List<BehaviorNode> m_children;

	protected BehaviorNode m_customCondition;

	protected bool m_bHasEvents;

	public BehaviorNode Parent => m_parent;

	public int PreconditionsCount
	{
		get
		{
			if (m_preconditions != null)
			{
				return m_preconditions.Count;
			}
			return 0;
		}
	}

	public BehaviorTask CreateAndInitTask()
	{
		BehaviorTask behaviorTask = createTask();
		behaviorTask.Init(this);
		return behaviorTask;
	}

	public bool HasEvents()
	{
		return m_bHasEvents;
	}

	public void SetHasEvents(bool hasEvents)
	{
		m_bHasEvents = hasEvents;
	}

	public int GetChildrenCount()
	{
		if (m_children != null)
		{
			return m_children.Count;
		}
		return 0;
	}

	public BehaviorNode GetChild(int index)
	{
		if (m_children != null && index < m_children.Count)
		{
			return m_children.get_Item(index);
		}
		return null;
	}

	public BehaviorNode GetChildById(int nodeId)
	{
		if (m_children != null && m_children.Count > 0)
		{
			for (int i = 0; i < m_children.Count; i++)
			{
				BehaviorNode behaviorNode = m_children.get_Item(i);
				if (behaviorNode.GetId() == nodeId)
				{
					return behaviorNode;
				}
			}
		}
		return null;
	}

	public void Clear()
	{
		if (m_events != null)
		{
			m_events.Clear();
			m_events = null;
		}
		if (m_preconditions != null)
		{
			m_preconditions.Clear();
			m_preconditions = null;
		}
		if (m_effectors != null)
		{
			m_effectors.Clear();
			m_effectors = null;
		}
		if (m_children != null)
		{
			m_children.Clear();
			m_children = null;
		}
	}

	public virtual bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		return true;
	}

	public virtual bool IsManagingChildrenAsSubTrees()
	{
		return false;
	}

	protected static BehaviorNode Create(string className)
	{
		return Workspace.Instance.CreateBehaviorNode(className);
	}

	protected virtual void load(int version, string agentType, List<property_t> properties)
	{
		string nodeType = GetClassNameString().Replace(".", "::");
		Workspace.Instance.OnBehaviorNodeLoaded(nodeType, properties);
	}

	protected virtual void load_local(int version, string agentType, SecurityElement node)
	{
	}

	protected void load_properties_pars_attachments_children(bool bNode, int version, string agentType, SecurityElement node)
	{
		bool flag = HasEvents();
		if (node.Children != null)
		{
			List<property_t> properties = new List<property_t>();
			foreach (SecurityElement child in node.Children)
			{
				if (load_property_pars(ref properties, child, version, agentType))
				{
					continue;
				}
				if (bNode)
				{
					if (child.Tag == "attachment")
					{
						flag = load_attachment(version, agentType, flag, child);
					}
					else if (child.Tag == "custom")
					{
						SecurityElement node2 = (SecurityElement)child.Children.get_Item(0);
						BehaviorNode customCondition = load(agentType, node2, version);
						m_customCondition = customCondition;
					}
					else if (child.Tag == "node")
					{
						BehaviorNode behaviorNode = load(agentType, child, version);
						flag |= behaviorNode.m_bHasEvents;
						AddChild(behaviorNode);
					}
				}
				else if (child.Tag == "attachment")
				{
					flag = load_attachment(version, agentType, flag, child);
				}
			}
			if (properties.Count > 0)
			{
				load(version, agentType, properties);
			}
		}
		m_bHasEvents |= flag;
	}

	private void load_attachment_transition_effectors(int version, string agentType, bool bHasEvents, SecurityElement c)
	{
		m_loadAttachment = true;
		load_properties_pars_attachments_children(bNode: false, version, agentType, c);
		m_loadAttachment = false;
	}

	private bool load_attachment(int version, string agentType, bool bHasEvents, SecurityElement c)
	{
		try
		{
			string text = c.Attribute("class");
			if (text == null)
			{
				load_attachment_transition_effectors(version, agentType, bHasEvents, c);
				return true;
			}
			BehaviorNode behaviorNode = Create(text);
			if (behaviorNode != null)
			{
				behaviorNode.SetClassNameString(text);
				string value = c.Attribute("id");
				behaviorNode.SetId(Convert.ToInt32(value));
				bool bIsPrecondition = false;
				bool bIsEffector = false;
				bool bIsTransition = false;
				switch (c.Attribute("flag"))
				{
				case "precondition":
					bIsPrecondition = true;
					break;
				case "effector":
					bIsEffector = true;
					break;
				case "transition":
					bIsTransition = true;
					break;
				}
				behaviorNode.load_properties_pars_attachments_children(bNode: false, version, agentType, c);
				Attach(behaviorNode, bIsPrecondition, bIsEffector, bIsTransition);
				bHasEvents |= behaviorNode is Event;
			}
			return bHasEvents;
		}
		catch (Exception)
		{
			return bHasEvents;
		}
	}

	private bool load_property_pars(ref List<property_t> properties, SecurityElement c, int version, string agentType)
	{
		try
		{
			if (c.Tag == "property")
			{
				{
					IEnumerator enumerator = c.Attributes.Keys.GetEnumerator();
					try
					{
						if (enumerator.MoveNext())
						{
							string text = (string)enumerator.Current;
							string v = (string)c.Attributes.get_Item((object)text);
							property_t item = new property_t(text, v);
							properties.Add(item);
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
			if (c.Tag == "pars")
			{
				if (c.Children != null)
				{
					foreach (SecurityElement child in c.Children)
					{
						if (child.Tag == "par")
						{
							load_local(version, agentType, child);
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

	protected static BehaviorNode load(string agentType, SecurityElement node, int version)
	{
		string text = node.Attribute("class");
		BehaviorNode behaviorNode = Create(text);
		if (behaviorNode != null)
		{
			behaviorNode.SetClassNameString(text);
			string value = node.Attribute("id");
			behaviorNode.SetId(Convert.ToInt32(value));
			behaviorNode.load_properties_pars_attachments_children(bNode: true, version, agentType, node);
		}
		return behaviorNode;
	}

	protected void load_properties(int version, string agentType, BsonDeserizer d)
	{
		d.OpenDocument();
		List<property_t> list = new List<property_t>();
		for (BsonDeserizer.BsonTypes bsonTypes = d.ReadType(); bsonTypes == BsonDeserizer.BsonTypes.BT_String; bsonTypes = d.ReadType())
		{
			string n = d.ReadString();
			string v = d.ReadString();
			list.Add(new property_t(n, v));
		}
		if (list.Count > 0)
		{
			load(version, agentType, list);
		}
		d.CloseDocument(bEatEod: false);
	}

	protected void load_locals(int version, string agentType, BsonDeserizer d)
	{
		d.OpenDocument();
		for (BsonDeserizer.BsonTypes bsonTypes = d.ReadType(); bsonTypes == BsonDeserizer.BsonTypes.BT_ParElement; bsonTypes = d.ReadType())
		{
			load_local(version, agentType, d);
		}
		d.CloseDocument(bEatEod: false);
	}

	protected void load_children(int version, string agentType, BsonDeserizer d)
	{
		d.OpenDocument();
		BehaviorNode behaviorNode = load(agentType, d, version);
		bool bHasEvents = behaviorNode.m_bHasEvents;
		AddChild(behaviorNode);
		m_bHasEvents |= bHasEvents;
		d.CloseDocument(bEatEod: false);
	}

	protected void load_custom(int version, string agentType, BsonDeserizer d)
	{
		d.OpenDocument();
		d.ReadType();
		d.OpenDocument();
		BehaviorNode customCondition = load(agentType, d, version);
		m_customCondition = customCondition;
		d.CloseDocument(bEatEod: false);
		d.CloseDocument(bEatEod: false);
		d.ReadType();
	}

	protected void load_properties_pars_attachments_children(int version, string agentType, BsonDeserizer d, bool bIsTransition)
	{
		BsonDeserizer.BsonTypes bsonTypes = d.ReadType();
		while (true)
		{
			switch (bsonTypes)
			{
			case BsonDeserizer.BsonTypes.BT_PropertiesElement:
				try
				{
					load_properties(version, agentType, d);
				}
				catch (Exception)
				{
				}
				break;
			case BsonDeserizer.BsonTypes.BT_ParsElement:
				load_locals(version, agentType, d);
				break;
			case BsonDeserizer.BsonTypes.BT_AttachmentsElement:
				load_attachments(version, agentType, d, bIsTransition);
				m_bHasEvents |= HasEvents();
				break;
			case BsonDeserizer.BsonTypes.BT_Custom:
				load_custom(version, agentType, d);
				break;
			case BsonDeserizer.BsonTypes.BT_NodeElement:
				load_children(version, agentType, d);
				break;
			case BsonDeserizer.BsonTypes.BT_None:
				return;
			}
			bsonTypes = d.ReadType();
		}
	}

	protected BehaviorNode load(string agentType, BsonDeserizer d, int version)
	{
		string text = d.ReadString();
		BehaviorNode behaviorNode = Create(text);
		if (behaviorNode != null)
		{
			behaviorNode.SetClassNameString(text);
			string value = d.ReadString();
			behaviorNode.SetId(Convert.ToInt32(value));
			behaviorNode.load_properties_pars_attachments_children(version, agentType, d, bIsTransition: false);
		}
		return behaviorNode;
	}

	protected virtual void load_local(int version, string agentType, BsonDeserizer d)
	{
	}

	protected void load_attachments(int version, string agentType, BsonDeserizer d, bool bIsTransition)
	{
		d.OpenDocument();
		BsonDeserizer.BsonTypes bsonTypes;
		for (bsonTypes = d.ReadType(); bsonTypes == BsonDeserizer.BsonTypes.BT_AttachmentElement; bsonTypes = d.ReadType())
		{
			d.OpenDocument();
			if (bIsTransition)
			{
				m_loadAttachment = true;
				load_properties_pars_attachments_children(version, agentType, d, bIsTransition: false);
				m_loadAttachment = false;
			}
			else
			{
				string text = d.ReadString();
				BehaviorNode behaviorNode = Create(text);
				if (behaviorNode != null)
				{
					behaviorNode.SetClassNameString(text);
					string value = d.ReadString();
					behaviorNode.SetId(Convert.ToInt32(value));
					bool bIsPrecondition = d.ReadBool();
					bool bIsEffector = d.ReadBool();
					bool bIsTransition2 = d.ReadBool();
					behaviorNode.load_properties_pars_attachments_children(version, agentType, d, bIsTransition2);
					Attach(behaviorNode, bIsPrecondition, bIsEffector, bIsTransition2);
					m_bHasEvents |= behaviorNode is Event;
				}
			}
			d.CloseDocument(bEatEod: false);
		}
		if (bsonTypes != BsonDeserizer.BsonTypes.BT_None)
		{
			switch (bsonTypes)
			{
			case BsonDeserizer.BsonTypes.BT_ParsElement:
				load_locals(version, agentType, d);
				break;
			case BsonDeserizer.BsonTypes.BT_AttachmentsElement:
				load_attachments(version, agentType, d, bIsTransition);
				m_bHasEvents |= HasEvents();
				break;
			}
			bsonTypes = d.ReadType();
		}
		d.CloseDocument(bEatEod: false);
	}

	protected BehaviorNode load_node(int version, string agentType, BsonDeserizer d)
	{
		d.OpenDocument();
		d.ReadType();
		d.OpenDocument();
		BehaviorNode result = load(agentType, d, version);
		d.CloseDocument(bEatEod: false);
		d.ReadType();
		d.CloseDocument(bEatEod: false);
		return result;
	}

	public void Attach(BehaviorNode pAttachment, bool bIsPrecondition, bool bIsEffector)
	{
		Attach(pAttachment, bIsPrecondition, bIsEffector, bIsTransition: false);
	}

	public virtual void Attach(BehaviorNode pAttachment, bool bIsPrecondition, bool bIsEffector, bool bIsTransition)
	{
		if (bIsPrecondition)
		{
			if (m_preconditions == null)
			{
				m_preconditions = new List<Precondition>();
			}
			Precondition precondition = pAttachment as Precondition;
			m_preconditions.Add(precondition);
			switch (precondition.Phase)
			{
			case Precondition.EPhase.E_ENTER:
				m_enter_precond++;
				break;
			case Precondition.EPhase.E_UPDATE:
				m_update_precond++;
				break;
			case Precondition.EPhase.E_BOTH:
				m_both_precond++;
				break;
			}
		}
		else if (bIsEffector)
		{
			if (m_effectors == null)
			{
				m_effectors = new List<Effector>();
			}
			Effector effector = pAttachment as Effector;
			m_effectors.Add(effector);
			switch (effector.Phase)
			{
			case Effector.EPhase.E_SUCCESS:
				m_success_effectors++;
				break;
			case Effector.EPhase.E_FAILURE:
				m_failure_effectors++;
				break;
			case Effector.EPhase.E_BOTH:
				m_both_effectors++;
				break;
			}
		}
		else
		{
			if (m_events == null)
			{
				m_events = new List<BehaviorNode>();
			}
			m_events.Add(pAttachment);
		}
	}

	public virtual void AddChild(BehaviorNode pChild)
	{
		pChild.m_parent = this;
		if (m_children == null)
		{
			m_children = new List<BehaviorNode>();
		}
		m_children.Add(pChild);
	}

	protected virtual EBTStatus update_impl(Agent pAgent, EBTStatus childStatus)
	{
		return EBTStatus.BT_FAILURE;
	}

	public void SetClassNameString(string className)
	{
		m_className = className;
	}

	public string GetClassNameString()
	{
		return m_className;
	}

	public int GetId()
	{
		return m_id;
	}

	public void SetId(int id)
	{
		m_id = id;
	}

	public string GetPath()
	{
		return "";
	}

	public bool CheckPreconditions(Agent pAgent, bool bIsAlive)
	{
		Precondition.EPhase ePhase = (bIsAlive ? Precondition.EPhase.E_UPDATE : Precondition.EPhase.E_ENTER);
		if (m_preconditions == null || m_preconditions.Count == 0)
		{
			return true;
		}
		if (m_both_precond == 0)
		{
			if (ePhase == Precondition.EPhase.E_ENTER && m_enter_precond == 0)
			{
				return true;
			}
			if (ePhase == Precondition.EPhase.E_UPDATE && m_update_precond == 0)
			{
				return true;
			}
		}
		bool firstValidPrecond = true;
		bool lastCombineValue = false;
		for (int i = 0; i < m_preconditions.Count; i++)
		{
			Precondition precondition = m_preconditions.get_Item(i);
			if (precondition != null)
			{
				Precondition.EPhase phase = precondition.Phase;
				if (ePhase == Precondition.EPhase.E_BOTH || phase == Precondition.EPhase.E_BOTH || phase == ePhase)
				{
					bool taskBoolean = precondition.Evaluate(pAgent);
					CombineResults(ref firstValidPrecond, ref lastCombineValue, precondition, taskBoolean);
				}
			}
		}
		return lastCombineValue;
	}

	private static void CombineResults(ref bool firstValidPrecond, ref bool lastCombineValue, Precondition pPrecond, bool taskBoolean)
	{
		if (firstValidPrecond)
		{
			firstValidPrecond = false;
			lastCombineValue = taskBoolean;
		}
		else if (pPrecond.IsAnd)
		{
			lastCombineValue &= taskBoolean;
		}
		else
		{
			lastCombineValue |= taskBoolean;
		}
	}

	public virtual void ApplyEffects(Agent pAgent, Effector.EPhase phase)
	{
		if (m_effectors == null || m_effectors.Count == 0 || (m_both_effectors == 0 && ((phase == Effector.EPhase.E_SUCCESS && m_success_effectors == 0) || (phase == Effector.EPhase.E_FAILURE && m_failure_effectors == 0))))
		{
			return;
		}
		for (int i = 0; i < m_effectors.Count; i++)
		{
			Effector effector = m_effectors.get_Item(i);
			if (effector != null)
			{
				Effector.EPhase phase2 = effector.Phase;
				if (phase == Effector.EPhase.E_BOTH || phase2 == Effector.EPhase.E_BOTH || phase2 == phase)
				{
					effector.Evaluate(pAgent);
				}
			}
		}
	}

	public bool CheckEvents(string eventName, Agent pAgent, Dictionary<uint, IInstantiatedVariable> eventParams)
	{
		if (m_events != null)
		{
			for (int i = 0; i < m_events.Count; i++)
			{
				if (!(m_events.get_Item(i) is Event obj) || string.IsNullOrEmpty(eventName))
				{
					continue;
				}
				string eventName2 = obj.GetEventName();
				if (!string.IsNullOrEmpty(eventName2) && eventName2 == eventName)
				{
					obj.switchTo(pAgent, eventParams);
					if (obj.TriggeredOnce())
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	public virtual bool Evaluate(Agent pAgent)
	{
		return false;
	}

	protected bool EvaluteCustomCondition(Agent pAgent)
	{
		if (m_customCondition != null)
		{
			return m_customCondition.Evaluate(pAgent);
		}
		return false;
	}

	public void SetCustomCondition(BehaviorNode node)
	{
		m_customCondition = node;
	}

	protected abstract BehaviorTask createTask();

	public virtual bool enteraction_impl(Agent pAgent)
	{
		return false;
	}

	public virtual bool exitaction_impl(Agent pAgent)
	{
		return false;
	}
}

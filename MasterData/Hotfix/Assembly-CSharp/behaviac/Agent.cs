using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using UnityEngine;

namespace behaviac;

[TypeMetaInfo]
public class Agent : MonoBehaviour
{
	public class State_t
	{
		protected Variables m_vars = new Variables();

		protected BehaviorTreeTask m_bt;

		public Variables Vars => m_vars;

		public BehaviorTreeTask BT
		{
			get
			{
				return m_bt;
			}
			set
			{
				m_bt = value;
			}
		}

		public State_t(State_t c)
		{
			c.m_vars.CopyTo(null, m_vars);
			if (c.m_bt != null)
			{
				BehaviorNode node = c.m_bt.GetNode();
				if (node != null)
				{
					m_bt = (BehaviorTreeTask)node.CreateAndInitTask();
					c.m_bt.CopyTo(m_bt);
				}
			}
		}

		public bool SaveToFile(string fileName)
		{
			return false;
		}

		public bool LoadFromFile(string fileName)
		{
			return false;
		}
	}

	private class BehaviorTreeStackItem_t
	{
		public BehaviorTreeTask bt;

		public TriggerMode triggerMode;

		public bool triggerByEvent;

		public BehaviorTreeStackItem_t(BehaviorTreeTask bt_, TriggerMode tm, bool bByEvent)
		{
			bt = bt_;
			triggerMode = tm;
			triggerByEvent = bByEvent;
		}
	}

	internal struct AgentName_t
	{
		public string instantceName_;

		public string className_;

		public string displayName_;

		public string desc_;

		public string ClassName => className_;

		public AgentName_t(string instanceName, string className, string displayName, string desc)
		{
			instantceName_ = instanceName;
			className_ = className;
			if (!string.IsNullOrEmpty(displayName))
			{
				displayName_ = displayName;
			}
			else
			{
				displayName_ = instantceName_.Replace(".", "::");
			}
			if (!string.IsNullOrEmpty(desc))
			{
				desc_ = desc;
			}
			else
			{
				desc_ = displayName_;
			}
		}
	}

	[TypeConverter]
	public class StructConverter : TypeConverter
	{
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			if (sourceType == typeof(string))
			{
				return true;
			}
			return base.CanConvertFrom(context, sourceType);
		}

		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			_ = value is string;
			return base.ConvertFrom(context, culture, value);
		}

		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			_ = destinationType == typeof(string);
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}

	private List<BehaviorTreeTask> m_behaviorTreeTasks;

	private List<BehaviorTreeStackItem_t> m_btStack;

	private BehaviorTreeTask m_currentBT;

	private BehaviorTreeTask m_excutingTreeTask;

	private int m_id = -1;

	private bool m_bActive = true;

	private bool m_referencetree;

	public int m_priority;

	public int m_contextId;

	private static uint ms_idMask = uint.MaxValue;

	private uint m_idFlag = uint.MaxValue;

	private static int ms_agent_index;

	private static Dictionary<string, int> ms_agent_type_index;

	private static Dictionary<string, AgentName_t> ms_names;

	private Variables m_variables;

	private List<BehaviorTreeTask> BehaviorTreeTasks
	{
		get
		{
			if (m_behaviorTreeTasks == null)
			{
				m_behaviorTreeTasks = new List<BehaviorTreeTask>();
			}
			return m_behaviorTreeTasks;
		}
	}

	private List<BehaviorTreeStackItem_t> BTStack
	{
		get
		{
			if (m_btStack == null)
			{
				m_btStack = new List<BehaviorTreeStackItem_t>();
			}
			return m_btStack;
		}
	}

	public BehaviorTreeTask CurrentBT
	{
		get
		{
			return m_currentBT;
		}
		private set
		{
			m_currentBT = value;
			m_excutingTreeTask = m_currentBT;
		}
	}

	public BehaviorTreeTask ExcutingTreeTask
	{
		get
		{
			return m_excutingTreeTask;
		}
		set
		{
			m_excutingTreeTask = value;
		}
	}

	internal static Dictionary<string, AgentName_t> Names
	{
		get
		{
			if (ms_names == null)
			{
				ms_names = new Dictionary<string, AgentName_t>();
			}
			return ms_names;
		}
	}

	public Variables Variables
	{
		get
		{
			if (m_variables == null)
			{
				Dictionary<uint, IInstantiatedVariable> customizedVariables = GetCustomizedVariables();
				m_variables = new Variables(customizedVariables);
			}
			return m_variables;
		}
	}

	protected void Init()
	{
		Awake();
	}

	private void Awake()
	{
		Init_(m_contextId, this, m_priority);
	}

	private void OnDestroy()
	{
		Context.RemoveAgent(this);
		if (m_behaviorTreeTasks != null)
		{
			for (int i = 0; i < m_behaviorTreeTasks.Count; i++)
			{
				BehaviorTreeTask behaviorTreeTask = m_behaviorTreeTasks.get_Item(i);
				Workspace.Instance.DestroyBehaviorTreeTask(behaviorTreeTask, this);
			}
			m_behaviorTreeTasks.Clear();
			m_behaviorTreeTasks = null;
		}
	}

	public int GetId()
	{
		return m_id;
	}

	public int GetPriority()
	{
		return m_priority;
	}

	public string GetClassTypeName()
	{
		return GetType().FullName;
	}

	public bool IsMasked()
	{
		return (m_idFlag & IdMask()) != 0;
	}

	public void SetIdFlag(uint idMask)
	{
		m_idFlag = idMask;
	}

	public static bool IsDerived(Agent pAgent, string agentType)
	{
		bool result = false;
		Type type = pAgent.GetType();
		while (type != null)
		{
			if (type.FullName == agentType)
			{
				result = true;
				break;
			}
			type = type.BaseType;
		}
		return result;
	}

	public static void SetIdMask(uint idMask)
	{
		ms_idMask = idMask;
	}

	public static uint IdMask()
	{
		return ms_idMask;
	}

	public string GetName()
	{
		return name;
	}

	public void SetName(string instanceName)
	{
		if (string.IsNullOrEmpty(instanceName))
		{
			int num = 0;
			string fullName = GetType().FullName;
			string text = null;
			int num2 = fullName.LastIndexOf(':');
			text = ((num2 == -1) ? fullName : fullName.Substring(num2 + 1));
			if (ms_agent_type_index == null)
			{
				ms_agent_type_index = new Dictionary<string, int>();
			}
			if (!ms_agent_type_index.ContainsKey(fullName))
			{
				num = 0;
				ms_agent_type_index.set_Item(fullName, 1);
			}
			else
			{
				num = ms_agent_type_index.get_Item(fullName)++;
			}
			name += $"{text}_{num}_{m_id}";
		}
		else
		{
			name = instanceName;
		}
	}

	public int GetContextId()
	{
		return m_contextId;
	}

	public bool IsActive()
	{
		return m_bActive;
	}

	public void SetActive(bool bActive)
	{
		m_bActive = bActive;
	}

	public static bool RegisterInstanceName<TAGENT>(string agentInstanceName, string displayName, string desc) where TAGENT : Agent
	{
		string text = agentInstanceName;
		if (string.IsNullOrEmpty(text))
		{
			text = typeof(TAGENT).FullName;
		}
		if (!Names.ContainsKey(text))
		{
			string fullName = typeof(TAGENT).FullName;
			Names.set_Item(text, new AgentName_t(text, fullName, displayName, desc));
			return true;
		}
		return false;
	}

	public static bool RegisterInstanceName<TAGENT>(string agentInstanceName) where TAGENT : Agent
	{
		return RegisterInstanceName<TAGENT>(agentInstanceName, null, null);
	}

	public static bool RegisterInstanceName<TAGENT>() where TAGENT : Agent
	{
		return RegisterInstanceName<TAGENT>(null, null, null);
	}

	public static bool RegisterStaticClass(Type type, string displayName, string desc)
	{
		string fullName = type.FullName;
		if (!Names.ContainsKey(fullName))
		{
			Names.set_Item(fullName, new AgentName_t(fullName, fullName, displayName, desc));
			Utils.AddStaticClass(type);
			return true;
		}
		return false;
	}

	public static void UnRegisterInstanceName<TAGENT>(string agentInstanceName) where TAGENT : Agent
	{
		string text = agentInstanceName;
		if (string.IsNullOrEmpty(text))
		{
			text = typeof(TAGENT).FullName;
		}
		if (Names.ContainsKey(text))
		{
			Names.Remove(text);
		}
	}

	public static void UnRegisterInstanceName<TAGENT>() where TAGENT : Agent
	{
		UnRegisterInstanceName<TAGENT>(null);
	}

	public static bool IsNameRegistered(string agentInstanceName)
	{
		return Names.ContainsKey(agentInstanceName);
	}

	public static string GetRegisteredClassName(string agentInstanceName)
	{
		if (Names.ContainsKey(agentInstanceName))
		{
			return Names.get_Item(agentInstanceName).ClassName;
		}
		return null;
	}

	public static bool BindInstance(Agent pAgentInstance, string agentInstanceName, int contextId)
	{
		return Context.GetContext(contextId)?.BindInstance(pAgentInstance, agentInstanceName) ?? false;
	}

	public static bool BindInstance(Agent pAgentInstance, string agentInstanceName)
	{
		return BindInstance(pAgentInstance, agentInstanceName, 0);
	}

	public static bool BindInstance(Agent pAgentInstance)
	{
		return BindInstance(pAgentInstance, null, 0);
	}

	public static bool UnbindInstance(string agentInstanceName, int contextId)
	{
		return Context.GetContext(contextId)?.UnbindInstance(agentInstanceName) ?? false;
	}

	public static bool UnbindInstance(string agentInstanceName)
	{
		return UnbindInstance(agentInstanceName, 0);
	}

	public static bool UnbindInstance<T>()
	{
		return UnbindInstance(typeof(T).FullName);
	}

	public static Agent GetInstance(string agentInstanceName, int contextId)
	{
		return Context.GetContext(contextId)?.GetInstance(agentInstanceName);
	}

	public static Agent GetInstance(string agentInstanceName)
	{
		return GetInstance(agentInstanceName, 0);
	}

	public static TAGENT GetInstance<TAGENT>(string agentInstanceName, int contextId) where TAGENT : Agent, new()
	{
		string text = agentInstanceName;
		if (string.IsNullOrEmpty(text))
		{
			text = typeof(TAGENT).FullName;
		}
		return (TAGENT)GetInstance(text, contextId);
	}

	public static TAGENT GetInstance<TAGENT>(string agentInstanceName) where TAGENT : Agent, new()
	{
		return GetInstance<TAGENT>(agentInstanceName, 0);
	}

	public static TAGENT GetInstance<TAGENT>() where TAGENT : Agent, new()
	{
		return GetInstance<TAGENT>(null, 0);
	}

	private Dictionary<uint, IInstantiatedVariable> GetCustomizedVariables()
	{
		return AgentMeta.GetMeta(Utils.MakeVariableId(GetClassTypeName()))?.InstantiateCustomizedProperties();
	}

	internal IInstantiatedVariable GetInstantiatedVariable(uint varId)
	{
		if (ExcutingTreeTask != null && ExcutingTreeTask.LocalVars.ContainsKey(varId))
		{
			return ExcutingTreeTask.LocalVars.get_Item(varId);
		}
		return Variables.GetVariable(varId);
	}

	private IProperty GetProperty(uint propId)
	{
		AgentMeta meta = AgentMeta.GetMeta(Utils.MakeVariableId(GetClassTypeName()));
		if (meta != null)
		{
			IProperty property = meta.GetProperty(propId);
			if (property != null)
			{
				return property;
			}
		}
		return null;
	}

	internal bool GetVarValue<VariableType>(uint varId, out VariableType value)
	{
		IInstantiatedVariable instantiatedVariable = GetInstantiatedVariable(varId);
		if (instantiatedVariable != null)
		{
			if (!typeof(VariableType).IsValueType)
			{
				value = (VariableType)instantiatedVariable.GetValueObject(this);
				return true;
			}
			CVariable<VariableType> cVariable = (CVariable<VariableType>)instantiatedVariable;
			if (cVariable != null)
			{
				value = cVariable.GetValue(this);
				return true;
			}
		}
		value = default;
		return false;
	}

	private bool GetVarValue<VariableType>(uint varId, int index, out VariableType value)
	{
		IInstantiatedVariable instantiatedVariable = GetInstantiatedVariable(varId);
		if (instantiatedVariable != null)
		{
			CArrayItemVariable<VariableType> cArrayItemVariable = (CArrayItemVariable<VariableType>)instantiatedVariable;
			if (cArrayItemVariable != null)
			{
				value = cArrayItemVariable.GetValue(this, index);
				return true;
			}
		}
		value = default;
		return false;
	}

	internal bool SetVarValue<VariableType>(uint varId, VariableType value)
	{
		IInstantiatedVariable instantiatedVariable = GetInstantiatedVariable(varId);
		if (instantiatedVariable != null)
		{
			CVariable<VariableType> cVariable = (CVariable<VariableType>)instantiatedVariable;
			if (cVariable != null)
			{
				cVariable.SetValue(this, value);
				return true;
			}
		}
		return false;
	}

	private bool SetVarValue<VariableType>(uint varId, int index, VariableType value)
	{
		IInstantiatedVariable instantiatedVariable = GetInstantiatedVariable(varId);
		if (instantiatedVariable != null)
		{
			CArrayItemVariable<VariableType> cArrayItemVariable = (CArrayItemVariable<VariableType>)instantiatedVariable;
			if (cArrayItemVariable != null)
			{
				cArrayItemVariable.SetValue(this, value, index);
				return true;
			}
		}
		return false;
	}

	public bool IsValidVariable(string variableName)
	{
		uint num = Utils.MakeVariableId(variableName);
		if (GetInstantiatedVariable(num) != null)
		{
			return true;
		}
		return GetProperty(num) != null;
	}

	public VariableType GetVariable<VariableType>(string variableName)
	{
		uint variableId = Utils.MakeVariableId(variableName);
		return GetVariable<VariableType>(variableId);
	}

	internal VariableType GetVariable<VariableType>(uint variableId)
	{
		if (GetVarValue<VariableType>(variableId, out var value))
		{
			return value;
		}
		IProperty property = GetProperty(variableId);
		if (property != null)
		{
			if (!typeof(VariableType).IsValueType)
			{
				return (VariableType)property.GetValueObject(this);
			}
			CProperty<VariableType> cProperty = (CProperty<VariableType>)property;
			if (cProperty != null)
			{
				return cProperty.GetValue(this);
			}
		}
		return default;
	}

	internal VariableType GetVariable<VariableType>(uint variableId, int index)
	{
		if (GetVarValue<VariableType>(variableId, index, out var value))
		{
			return value;
		}
		IProperty property = GetProperty(variableId);
		if (property != null)
		{
			if (!typeof(VariableType).IsValueType)
			{
				return (VariableType)property.GetValueObject(this, index);
			}
			CProperty<VariableType> cProperty = (CProperty<VariableType>)property;
			if (cProperty != null)
			{
				return cProperty.GetValue(this, index);
			}
		}
		return default;
	}

	public void SetVariable<VariableType>(string variableName, VariableType value)
	{
		uint variableId = Utils.MakeVariableId(variableName);
		SetVariable(variableName, variableId, value);
	}

	public void SetVariable<VariableType>(string variableName, uint variableId, VariableType value)
	{
		if (variableId == 0)
		{
			variableId = Utils.MakeVariableId(variableName);
		}
		if (!SetVarValue(variableId, value))
		{
			IProperty property = GetProperty(variableId);
			if (property != null)
			{
				((CProperty<VariableType>)property)?.SetValue(this, value);
			}
		}
	}

	public void SetVariable<VariableType>(string variableName, uint variableId, VariableType value, int index)
	{
		if (variableId == 0)
		{
			variableId = Utils.MakeVariableId(variableName);
		}
		if (!SetVarValue(variableId, index, value))
		{
			IProperty property = GetProperty(variableId);
			if (property != null)
			{
				((CProperty<VariableType>)property)?.SetValue(this, value, index);
			}
		}
	}

	internal void SetVariableFromString(string variableName, string valueStr)
	{
		uint num = Utils.MakeVariableId(variableName);
		IInstantiatedVariable instantiatedVariable = GetInstantiatedVariable(num);
		if (instantiatedVariable != null)
		{
			instantiatedVariable.SetValueFromString(this, valueStr);
		}
		else
		{
			GetProperty(num)?.SetValueFromString(this, valueStr);
		}
	}

	public void LogVariables(bool bForce)
	{
	}

	public void LogRunningNodes()
	{
	}

	protected static void Init_(int contextId, Agent pAgent, int priority)
	{
		pAgent.m_contextId = contextId;
		pAgent.m_id = ms_agent_index++;
		pAgent.m_priority = priority;
		pAgent.SetName(pAgent.name);
		Context.AddAgent(pAgent);
	}

	public void btresetcurrrent()
	{
		if (m_currentBT != null)
		{
			m_currentBT.reset(this);
		}
	}

	public void btsetcurrent(string relativePath)
	{
		_btsetcurrent(relativePath, TriggerMode.TM_Transfer, bByEvent: false);
	}

	public void btreferencetree(string relativePath)
	{
		_btsetcurrent(relativePath, TriggerMode.TM_Return, bByEvent: false);
		m_referencetree = true;
	}

	public void bteventtree(Agent pAgent, string relativePath, TriggerMode triggerMode)
	{
		_btsetcurrent(relativePath, triggerMode, bByEvent: true);
	}

	private void _btsetcurrent(string relativePath, TriggerMode triggerMode, bool bByEvent)
	{
		if (string.IsNullOrEmpty(relativePath))
		{
			return;
		}
		if (!Workspace.Instance.Load(relativePath))
		{
			string.Concat(GetType().FullName + "::", name);
			return;
		}
		Workspace.Instance.RecordBTAgentMapping(relativePath, this);
		if (m_currentBT != null)
		{
			switch (triggerMode)
			{
			case TriggerMode.TM_Return:
			{
				BehaviorTreeStackItem_t item = new BehaviorTreeStackItem_t(m_currentBT, triggerMode, bByEvent);
				BTStack.Add(item);
				break;
			}
			case TriggerMode.TM_Transfer:
				if (m_currentBT.GetName() != relativePath)
				{
					m_currentBT.abort(this);
				}
				break;
			}
		}
		BehaviorTreeTask behaviorTreeTask = null;
		for (int i = 0; i < BehaviorTreeTasks.Count; i++)
		{
			BehaviorTreeTask behaviorTreeTask2 = BehaviorTreeTasks.get_Item(i);
			if (behaviorTreeTask2.GetName() == relativePath)
			{
				behaviorTreeTask = behaviorTreeTask2;
				break;
			}
		}
		bool flag = false;
		if (behaviorTreeTask != null && BTStack.Count > 0)
		{
			for (int j = 0; j < BTStack.Count; j++)
			{
				if (BTStack.get_Item(j).bt.GetName() == relativePath)
				{
					flag = true;
					break;
				}
			}
			if (behaviorTreeTask.GetStatus() != EBTStatus.BT_INVALID)
			{
				behaviorTreeTask.reset(this);
			}
		}
		if ((behaviorTreeTask == null) | flag)
		{
			behaviorTreeTask = Workspace.Instance.CreateBehaviorTreeTask(relativePath);
			BehaviorTreeTasks.Add(behaviorTreeTask);
		}
		CurrentBT = behaviorTreeTask;
	}

	private EBTStatus btexec_()
	{
		if (m_currentBT != null)
		{
			BehaviorTreeTask currentBT = m_currentBT;
			EBTStatus eBTStatus = m_currentBT.exec(this);
			while (eBTStatus != EBTStatus.BT_RUNNING && BTStack.Count > 0)
			{
				BehaviorTreeStackItem_t behaviorTreeStackItem_t = BTStack.get_Item(BTStack.Count - 1);
				CurrentBT = behaviorTreeStackItem_t.bt;
				BTStack.RemoveAt(BTStack.Count - 1);
				bool flag = false;
				if (behaviorTreeStackItem_t.triggerMode == TriggerMode.TM_Return)
				{
					if (!behaviorTreeStackItem_t.triggerByEvent)
					{
						if (m_currentBT != currentBT)
						{
							eBTStatus = m_currentBT.resume(this, eBTStatus);
						}
					}
					else
					{
						flag = true;
					}
				}
				else
				{
					flag = true;
				}
				if (flag)
				{
					currentBT = m_currentBT;
					eBTStatus = m_currentBT.exec(this);
					break;
				}
			}
			return eBTStatus;
		}
		return EBTStatus.BT_INVALID;
	}

	public void LogJumpTree(string newTree)
	{
	}

	public void LogReturnTree(string returnFromTree)
	{
	}

	public virtual EBTStatus btexec()
	{
		if (m_bActive)
		{
			EBTStatus eBTStatus = btexec_();
			while (m_referencetree && eBTStatus == EBTStatus.BT_RUNNING)
			{
				m_referencetree = false;
				eBTStatus = btexec_();
			}
			if (IsMasked())
			{
				LogVariables(bForce: false);
			}
			return eBTStatus;
		}
		return EBTStatus.BT_INVALID;
	}

	public bool btload(string relativePath, bool bForce)
	{
		bool flag = Workspace.Instance.Load(relativePath, bForce);
		if (flag)
		{
			Workspace.Instance.RecordBTAgentMapping(relativePath, this);
		}
		return flag;
	}

	public bool btload(string relativePath)
	{
		return btload(relativePath, bForce: false);
	}

	public void btunload(string relativePath)
	{
		if (m_currentBT != null && m_currentBT.GetName() == relativePath)
		{
			BehaviorTree bt = m_currentBT.GetNode() as BehaviorTree;
			btunload_pars(bt);
			CurrentBT = null;
		}
		for (int i = 0; i < BTStack.Count; i++)
		{
			BehaviorTreeStackItem_t behaviorTreeStackItem_t = BTStack.get_Item(i);
			if (behaviorTreeStackItem_t.bt.GetName() == relativePath)
			{
				BTStack.Remove(behaviorTreeStackItem_t);
				break;
			}
		}
		for (int j = 0; j < BehaviorTreeTasks.Count; j++)
		{
			BehaviorTreeTask behaviorTreeTask = BehaviorTreeTasks.get_Item(j);
			if (behaviorTreeTask.GetName() == relativePath)
			{
				Workspace.Instance.DestroyBehaviorTreeTask(behaviorTreeTask, this);
				BehaviorTreeTasks.Remove(behaviorTreeTask);
				break;
			}
		}
		Workspace.Instance.UnLoad(relativePath);
	}

	public virtual void bthotreloaded(BehaviorTree bt)
	{
		btunload_pars(bt);
	}

	public void btunloadall()
	{
		List<BehaviorTree> list = new List<BehaviorTree>();
		for (int i = 0; i < BehaviorTreeTasks.Count; i++)
		{
			BehaviorTreeTask behaviorTreeTask = BehaviorTreeTasks.get_Item(i);
			BehaviorTree behaviorTree = (BehaviorTree)behaviorTreeTask.GetNode();
			bool flag = false;
			for (int j = 0; j < list.Count; j++)
			{
				if (list.get_Item(j) == behaviorTree)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(behaviorTree);
			}
			Workspace.Instance.DestroyBehaviorTreeTask(behaviorTreeTask, this);
		}
		for (int k = 0; k < list.Count; k++)
		{
			BehaviorTree behaviorTree2 = list.get_Item(k);
			btunload_pars(behaviorTree2);
			Workspace.Instance.UnLoad(behaviorTree2.GetName());
		}
		BehaviorTreeTasks.Clear();
		CurrentBT = null;
		BTStack.Clear();
		Variables.Unload();
	}

	public void btreloadall()
	{
		CurrentBT = null;
		BTStack.Clear();
		if (m_behaviorTreeTasks != null)
		{
			List<string> list = new List<string>();
			for (int i = 0; i < m_behaviorTreeTasks.Count; i++)
			{
				string item = m_behaviorTreeTasks.get_Item(i).GetName();
				if (list.IndexOf(item) == -1)
				{
					list.Add(item);
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				string relativePath = list.get_Item(j);
				Workspace.Instance.Load(relativePath, bForce: true);
			}
			BehaviorTreeTasks.Clear();
		}
		Variables.Unload();
	}

	public bool btsave(State_t state)
	{
		Variables.CopyTo(null, state.Vars);
		if (m_currentBT != null)
		{
			Workspace.Instance.DestroyBehaviorTreeTask(state.BT, this);
			BehaviorNode node = m_currentBT.GetNode();
			if (node != null)
			{
				state.BT = (BehaviorTreeTask)node.CreateAndInitTask();
				m_currentBT.CopyTo(state.BT);
				return true;
			}
		}
		return false;
	}

	public bool btload(State_t state)
	{
		state.Vars.CopyTo(this, m_variables);
		if (state.BT != null)
		{
			if (m_currentBT != null)
			{
				for (int i = 0; i < m_behaviorTreeTasks.Count; i++)
				{
					BehaviorTreeTask behaviorTreeTask = m_behaviorTreeTasks.get_Item(i);
					if (behaviorTreeTask == m_currentBT)
					{
						Workspace.Instance.DestroyBehaviorTreeTask(behaviorTreeTask, this);
						m_behaviorTreeTasks.Remove(behaviorTreeTask);
						break;
					}
				}
			}
			BehaviorNode node = state.BT.GetNode();
			if (node != null)
			{
				m_currentBT = (BehaviorTreeTask)node.CreateAndInitTask();
				state.BT.CopyTo(m_currentBT);
				return true;
			}
		}
		return false;
	}

	private void btunload_pars(BehaviorTree bt)
	{
		if (bt.LocalProps != null)
		{
			bt.LocalProps.Clear();
		}
	}

	public void btonevent(string btEvent, Dictionary<uint, IInstantiatedVariable> eventParams)
	{
		if (m_currentBT == null)
		{
			return;
		}
		AgentMeta meta = AgentMeta.GetMeta(Utils.MakeVariableId(GetClassTypeName()));
		if (meta != null)
		{
			uint methodId = Utils.MakeVariableId(btEvent);
			if (meta.GetMethod(methodId) != null)
			{
				m_currentBT.onevent(this, btEvent, eventParams);
			}
		}
	}

	public void FireEvent(string eventName)
	{
		btonevent(eventName, null);
	}

	public void FireEvent<ParamType>(string eventName, ParamType param)
	{
		Dictionary<uint, IInstantiatedVariable> dictionary = new Dictionary<uint, IInstantiatedVariable>();
		string idstring = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		uint key = Utils.MakeVariableId(idstring);
		dictionary.set_Item(key, (IInstantiatedVariable)new CVariable<ParamType>(idstring, param));
		btonevent(eventName, dictionary);
	}

	public void FireEvent<ParamType1, ParamType2>(string eventName, ParamType1 param1, ParamType2 param2)
	{
		Dictionary<uint, IInstantiatedVariable> dictionary = new Dictionary<uint, IInstantiatedVariable>();
		string idstring = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		uint key = Utils.MakeVariableId(idstring);
		dictionary.set_Item(key, (IInstantiatedVariable)new CVariable<ParamType1>(idstring, param1));
		idstring = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		key = Utils.MakeVariableId(idstring);
		dictionary.set_Item(key, (IInstantiatedVariable)new CVariable<ParamType2>(idstring, param2));
		btonevent(eventName, dictionary);
	}

	public void FireEvent<ParamType1, ParamType2, ParamType3>(string eventName, ParamType1 param1, ParamType2 param2, ParamType3 param3)
	{
		Dictionary<uint, IInstantiatedVariable> dictionary = new Dictionary<uint, IInstantiatedVariable>();
		string idstring = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		uint key = Utils.MakeVariableId(idstring);
		dictionary.set_Item(key, (IInstantiatedVariable)new CVariable<ParamType1>(idstring, param1));
		idstring = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		key = Utils.MakeVariableId(idstring);
		dictionary.set_Item(key, (IInstantiatedVariable)new CVariable<ParamType2>(idstring, param2));
		idstring = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		key = Utils.MakeVariableId(idstring);
		dictionary.set_Item(key, (IInstantiatedVariable)new CVariable<ParamType3>(idstring, param3));
		btonevent(eventName, dictionary);
	}

	[MethodMetaInfo]
	public static void LogMessage(string message)
	{
		_ = Workspace.Instance.FrameSinceStartup;
	}

	[MethodMetaInfo]
	public static int VectorLength(IList vector)
	{
		return vector?.Count ?? 0;
	}

	[MethodMetaInfo]
	public static void VectorAdd(IList vector, object element)
	{
		vector?.Add(element);
	}

	[MethodMetaInfo]
	public static void VectorRemove(IList vector, object element)
	{
		vector?.Remove(element);
	}

	[MethodMetaInfo]
	public static bool VectorContains(IList vector, object element)
	{
		if (vector != null)
		{
			return vector.IndexOf(element) > -1;
		}
		return false;
	}

	[MethodMetaInfo]
	public static void VectorClear(IList vector)
	{
		vector?.Clear();
	}
}

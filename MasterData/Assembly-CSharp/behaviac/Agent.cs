using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;

namespace behaviac;

[TypeMetaInfo]
public class Agent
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

		public State_t(State_t p1)
		{
			p1.m_vars._0024ze(null, m_vars);
			if (p1.m_bt != null)
			{
				BehaviorNode behaviorNode = p1.m_bt._0024rD();
				if (behaviorNode != null)
				{
					m_bt = (BehaviorTreeTask)behaviorNode._0024pd();
					p1.m_bt._0024be(m_bt);
				}
			}
		}

		public bool SaveToFile(string p1)
		{
			return false;
		}

		public bool LoadFromFile(string p1)
		{
			return false;
		}
	}

	private class BehaviorTreeStackItem_t
	{
		public BehaviorTreeTask bt;

		public TriggerMode triggerMode;

		public bool triggerByEvent;

		public BehaviorTreeStackItem_t(BehaviorTreeTask p1, TriggerMode p2, bool p3)
		{
			bt = p1;
			triggerMode = p2;
			triggerByEvent = p3;
		}
	}

	internal struct AgentName_t
	{
		public string instantceName_;

		public string className_;

		public string displayName_;

		public string desc_;

		public string ClassName => className_;

		public AgentName_t(string p1, string p2, string p3, string p4)
		{
			instantceName_ = p1;
			className_ = p2;
			if (!string.IsNullOrEmpty(p3))
			{
				displayName_ = p3;
			}
			else
			{
				displayName_ = instantceName_.Replace(".", "::");
			}
			if (!string.IsNullOrEmpty(p4))
			{
				desc_ = p4;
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
		public override bool CanConvertFrom(ITypeDescriptorContext p1, Type p2)
		{
			if (p2 == typeof(string))
			{
				return true;
			}
			return base.CanConvertFrom(p1, p2);
		}

		public override object ConvertFrom(ITypeDescriptorContext p1, CultureInfo p2, object p3)
		{
			_ = p3 is string;
			return base.ConvertFrom(p1, p2, p3);
		}

		public override object ConvertTo(ITypeDescriptorContext p1, CultureInfo p2, object p3, Type p4)
		{
			_ = p4 == typeof(string);
			return base.ConvertTo(p1, p2, p3, p4);
		}
	}

	private string name;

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

	public BehaviorTreeTask CurrentTreeTask
	{
		get
		{
			return m_currentBT;
		}
		private set
		{
			m_currentBT = value;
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

	protected Agent(string p1)
	{
		name = p1;
		Init();
	}

	~Agent()
	{
		OnDestroy();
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
		if (m_behaviorTreeTasks != null)
		{
			for (int i = 0; i < m_behaviorTreeTasks.Count; i++)
			{
				BehaviorTreeTask p = m_behaviorTreeTasks.get_Item(i);
				Workspace.Instance._0024WE(p, this);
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

	public void SetIdFlag(uint p1)
	{
		m_idFlag = p1;
	}

	public static bool IsDerived(Agent p1, string p2)
	{
		bool result = false;
		Type type = p1.GetType();
		while (type != null)
		{
			if (type.FullName == p2)
			{
				result = true;
				break;
			}
			type = type.BaseType;
		}
		return result;
	}

	public static void SetIdMask(uint p1)
	{
		ms_idMask = p1;
	}

	public static uint IdMask()
	{
		return ms_idMask;
	}

	public string GetName()
	{
		return name;
	}

	public void SetName(string p1)
	{
		if (string.IsNullOrEmpty(p1))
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
			name = p1;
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

	public void SetActive(bool p1)
	{
		m_bActive = p1;
	}

	public static bool RegisterInstanceName<TAGENT>(string p1, string p2, string p3) where TAGENT : Agent
	{
		string text = p1;
		if (string.IsNullOrEmpty(text))
		{
			text = typeof(TAGENT).FullName;
		}
		if (!Names.ContainsKey(text))
		{
			string fullName = typeof(TAGENT).FullName;
			Names.set_Item(text, new AgentName_t(text, fullName, p2, p3));
			return true;
		}
		return false;
	}

	public static bool RegisterInstanceName<TAGENT>(string p1) where TAGENT : Agent
	{
		return RegisterInstanceName<TAGENT>(p1, null, null);
	}

	public static bool RegisterInstanceName<TAGENT>() where TAGENT : Agent
	{
		return RegisterInstanceName<TAGENT>(null, null, null);
	}

	public static bool RegisterStaticClass(Type p1, string p2, string p3)
	{
		string fullName = p1.FullName;
		if (!Names.ContainsKey(fullName))
		{
			Names.set_Item(fullName, new AgentName_t(fullName, fullName, p2, p3));
			Utils._0024dC(p1);
			return true;
		}
		return false;
	}

	public static void UnRegisterInstanceName<TAGENT>(string p1) where TAGENT : Agent
	{
		string text = p1;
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

	public static bool IsNameRegistered(string p1)
	{
		return Names.ContainsKey(p1);
	}

	public static string GetRegisteredClassName(string p1)
	{
		if (Names.ContainsKey(p1))
		{
			return Names.get_Item(p1).ClassName;
		}
		return null;
	}

	public static bool BindInstance(Agent p1, string p2, int p3)
	{
		return Context._0024Hb(p3)?._0024ob(p1, p2) ?? false;
	}

	public static bool BindInstance(Agent p1, string p2)
	{
		return BindInstance(p1, p2, 0);
	}

	public static bool BindInstance(Agent p1)
	{
		return BindInstance(p1, null, 0);
	}

	public static bool UnbindInstance(string p1, int p2)
	{
		return Context._0024Hb(p2)?._0024pb(p1) ?? false;
	}

	public static bool UnbindInstance(string p1)
	{
		return UnbindInstance(p1, 0);
	}

	public static bool UnbindInstance<T>()
	{
		return UnbindInstance(typeof(T).FullName);
	}

	public static Agent GetInstance(string p1, int p2)
	{
		return Context._0024Hb(p2)?._0024qb(p1);
	}

	public static Agent GetInstance(string p1)
	{
		return GetInstance(p1, 0);
	}

	public static TAGENT GetInstance<TAGENT>(string p1, int p2) where TAGENT : Agent, new()
	{
		string text = p1;
		if (string.IsNullOrEmpty(text))
		{
			text = typeof(TAGENT).FullName;
		}
		return (TAGENT)GetInstance(text, p2);
	}

	public static TAGENT GetInstance<TAGENT>(string p1) where TAGENT : Agent, new()
	{
		return GetInstance<TAGENT>(p1, 0);
	}

	public static TAGENT GetInstance<TAGENT>() where TAGENT : Agent, new()
	{
		return GetInstance<TAGENT>(null, 0);
	}

	private Dictionary<uint, IInstantiatedVariable> GetCustomizedVariables()
	{
		return AgentMeta._0024gB(Utils._0024fC(GetClassTypeName()))?._0024GB();
	}

	internal IInstantiatedVariable GetInstantiatedVariable(uint p1)
	{
		if (ExcutingTreeTask != null && ExcutingTreeTask.LocalVars.ContainsKey(p1))
		{
			return ExcutingTreeTask.LocalVars.get_Item(p1);
		}
		return Variables._0024daC(p1);
	}

	private IProperty GetProperty(uint p1)
	{
		AgentMeta agentMeta = AgentMeta._0024gB(Utils._0024fC(GetClassTypeName()));
		if (agentMeta != null)
		{
			IProperty property = agentMeta._0024jB(p1);
			if (property != null)
			{
				return property;
			}
		}
		return null;
	}

	internal bool GetVarValue<VariableType>(uint p1, out VariableType p2)
	{
		IInstantiatedVariable instantiatedVariable = GetInstantiatedVariable(p1);
		if (instantiatedVariable != null)
		{
			if (!typeof(VariableType).IsValueType)
			{
				p2 = (VariableType)instantiatedVariable._0024rzc(this);
				return true;
			}
			CVariable<VariableType> cVariable = (CVariable<VariableType>)instantiatedVariable;
			if (cVariable != null)
			{
				p2 = cVariable._0024cB(this);
				return true;
			}
		}
		p2 = default;
		return false;
	}

	private bool GetVarValue<VariableType>(uint p1, int p2, out VariableType p3)
	{
		IInstantiatedVariable instantiatedVariable = GetInstantiatedVariable(p1);
		if (instantiatedVariable != null)
		{
			CArrayItemVariable<VariableType> cArrayItemVariable = (CArrayItemVariable<VariableType>)instantiatedVariable;
			if (cArrayItemVariable != null)
			{
				p3 = cArrayItemVariable._0024dB(this, p2);
				return true;
			}
		}
		p3 = default;
		return false;
	}

	internal bool SetVarValue<VariableType>(uint p1, VariableType p2)
	{
		IInstantiatedVariable instantiatedVariable = GetInstantiatedVariable(p1);
		if (instantiatedVariable != null)
		{
			CVariable<VariableType> cVariable = (CVariable<VariableType>)instantiatedVariable;
			if (cVariable != null)
			{
				cVariable._0024CB(this, p2);
				return true;
			}
		}
		return false;
	}

	private bool SetVarValue<VariableType>(uint p1, int p2, VariableType p3)
	{
		IInstantiatedVariable instantiatedVariable = GetInstantiatedVariable(p1);
		if (instantiatedVariable != null)
		{
			CArrayItemVariable<VariableType> cArrayItemVariable = (CArrayItemVariable<VariableType>)instantiatedVariable;
			if (cArrayItemVariable != null)
			{
				cArrayItemVariable._0024DB(this, p3, p2);
				return true;
			}
		}
		return false;
	}

	public bool IsValidVariable(string p1)
	{
		uint p2 = Utils._0024fC(p1);
		if (GetInstantiatedVariable(p2) != null)
		{
			return true;
		}
		return GetProperty(p2) != null;
	}

	public VariableType GetVariable<VariableType>(string p1)
	{
		uint p2 = Utils._0024fC(p1);
		return GetVariable<VariableType>(p2);
	}

	internal VariableType GetVariable<VariableType>(uint p1)
	{
		if (GetVarValue<VariableType>(p1, out var p2))
		{
			return p2;
		}
		IProperty property = GetProperty(p1);
		if (property != null)
		{
			if (!typeof(VariableType).IsValueType)
			{
				return (VariableType)property._0024Mzc(this);
			}
			CProperty<VariableType> cProperty = (CProperty<VariableType>)property;
			if (cProperty != null)
			{
				return cProperty._0024Pzc(this);
			}
		}
		return default;
	}

	internal VariableType GetVariable<VariableType>(uint p1, int p2)
	{
		if (GetVarValue<VariableType>(p1, p2, out var p3))
		{
			return p3;
		}
		IProperty property = GetProperty(p1);
		if (property != null)
		{
			if (!typeof(VariableType).IsValueType)
			{
				return (VariableType)property._0024nzc(this, p2);
			}
			CProperty<VariableType> cProperty = (CProperty<VariableType>)property;
			if (cProperty != null)
			{
				return cProperty._0024qzc(this, p2);
			}
		}
		return default;
	}

	public void SetVariable<VariableType>(string p1, VariableType p2)
	{
		uint p3 = Utils._0024fC(p1);
		SetVariable(p1, p3, p2);
	}

	public void SetVariable<VariableType>(string p1, uint p2, VariableType p3)
	{
		if (p2 == 0)
		{
			p2 = Utils._0024fC(p1);
		}
		if (!SetVarValue(p2, p3))
		{
			IProperty property = GetProperty(p2);
			if (property != null)
			{
				((CProperty<VariableType>)property)?._0024Lzc(this, p3);
			}
		}
	}

	public void SetVariable<VariableType>(string p1, uint p2, VariableType p3, int p4)
	{
		if (p2 == 0)
		{
			p2 = Utils._0024fC(p1);
		}
		if (!SetVarValue(p2, p4, p3))
		{
			IProperty property = GetProperty(p2);
			if (property != null)
			{
				((CProperty<VariableType>)property)?._0024pzc(this, p3, p4);
			}
		}
	}

	internal void SetVariableFromString(string p1, string p2)
	{
		uint p3 = Utils._0024fC(p1);
		IInstantiatedVariable instantiatedVariable = GetInstantiatedVariable(p3);
		if (instantiatedVariable != null)
		{
			instantiatedVariable._0024szc(this, p2);
		}
		else
		{
			GetProperty(p3)?._0024mzc(this, p2);
		}
	}

	public void LogVariables(bool p1)
	{
	}

	public void LogRunningNodes()
	{
	}

	protected static void Init_(int p1, Agent p2, int p3)
	{
		p2.m_contextId = p1;
		p2.m_id = ms_agent_index++;
		p2.m_priority = p3;
		p2.SetName(p2.name);
	}

	public void btresetcurrrent()
	{
		if (m_currentBT != null)
		{
			m_currentBT._0024PD(this);
		}
	}

	public void btsetcurrent(string p1)
	{
		_btsetcurrent(p1, TriggerMode.TM_Transfer, p3: false);
	}

	public void btreferencetree(string p1)
	{
		_btsetcurrent(p1, TriggerMode.TM_Return, p3: false);
		m_referencetree = true;
	}

	public void bteventtree(Agent p1, string p2, TriggerMode p3)
	{
		_btsetcurrent(p2, p3, p3: true);
	}

	private void _btsetcurrent(string p1, TriggerMode p2, bool p3)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return;
		}
		if (!Workspace.Instance._0024UE(p1))
		{
			string.Concat(GetType().FullName + "::", name);
			return;
		}
		Workspace.Instance._0024QE(p1, this);
		if (m_currentBT != null)
		{
			switch (p2)
			{
			case TriggerMode.TM_Return:
			{
				BehaviorTreeStackItem_t item = new BehaviorTreeStackItem_t(m_currentBT, p2, p3);
				BTStack.Add(item);
				break;
			}
			case TriggerMode.TM_Transfer:
				if (m_currentBT._0024Ce() != p1)
				{
					m_currentBT._0024pD(this);
				}
				break;
			}
		}
		BehaviorTreeTask behaviorTreeTask = null;
		for (int i = 0; i < BehaviorTreeTasks.Count; i++)
		{
			BehaviorTreeTask behaviorTreeTask2 = BehaviorTreeTasks.get_Item(i);
			if (behaviorTreeTask2._0024Ce() == p1)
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
				if (BTStack.get_Item(j).bt._0024Ce() == p1)
				{
					flag = true;
					break;
				}
			}
			if (behaviorTreeTask._0024qD() != EBTStatus.BT_INVALID)
			{
				behaviorTreeTask._0024PD(this);
			}
		}
		if ((behaviorTreeTask == null) | flag)
		{
			behaviorTreeTask = Workspace.Instance._0024wE(p1);
			BehaviorTreeTasks.Add(behaviorTreeTask);
		}
		CurrentTreeTask = behaviorTreeTask;
	}

	private EBTStatus btexec_()
	{
		if (m_currentBT != null)
		{
			BehaviorTreeTask currentBT = m_currentBT;
			EBTStatus eBTStatus = m_currentBT._0024KD(this);
			while (eBTStatus != EBTStatus.BT_RUNNING && BTStack.Count > 0)
			{
				BehaviorTreeStackItem_t behaviorTreeStackItem_t = BTStack.get_Item(BTStack.Count - 1);
				CurrentTreeTask = behaviorTreeStackItem_t.bt;
				BTStack.RemoveAt(BTStack.Count - 1);
				bool flag = false;
				if (behaviorTreeStackItem_t.triggerMode == TriggerMode.TM_Return)
				{
					if (!behaviorTreeStackItem_t.triggerByEvent)
					{
						if (m_currentBT != currentBT)
						{
							eBTStatus = m_currentBT._0024De(this, eBTStatus);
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
					eBTStatus = m_currentBT._0024KD(this);
					break;
				}
			}
			if (eBTStatus != EBTStatus.BT_RUNNING)
			{
				ExcutingTreeTask = null;
			}
			return eBTStatus;
		}
		return EBTStatus.BT_INVALID;
	}

	public void LogJumpTree(string p1)
	{
	}

	public void LogReturnTree(string p1)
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
				LogVariables(p1: false);
			}
			return eBTStatus;
		}
		return EBTStatus.BT_INVALID;
	}

	public bool btload(string p1, bool p2)
	{
		bool flag = Workspace.Instance._0024TE(p1, p2);
		if (flag)
		{
			Workspace.Instance._0024QE(p1, this);
		}
		return flag;
	}

	public bool btload(string p1)
	{
		return btload(p1, p2: false);
	}

	public void btunload(string p1)
	{
		if (m_currentBT != null && m_currentBT._0024Ce() == p1)
		{
			BehaviorTree p2 = m_currentBT._0024rD() as BehaviorTree;
			btunload_pars(p2);
			CurrentTreeTask = null;
		}
		for (int i = 0; i < BTStack.Count; i++)
		{
			BehaviorTreeStackItem_t behaviorTreeStackItem_t = BTStack.get_Item(i);
			if (behaviorTreeStackItem_t.bt._0024Ce() == p1)
			{
				BTStack.Remove(behaviorTreeStackItem_t);
				break;
			}
		}
		for (int j = 0; j < BehaviorTreeTasks.Count; j++)
		{
			BehaviorTreeTask behaviorTreeTask = BehaviorTreeTasks.get_Item(j);
			if (behaviorTreeTask._0024Ce() == p1)
			{
				Workspace.Instance._0024WE(behaviorTreeTask, this);
				BehaviorTreeTasks.Remove(behaviorTreeTask);
				break;
			}
		}
		Workspace.Instance._0024rE(p1);
	}

	public virtual void bthotreloaded(BehaviorTree p1)
	{
		btunload_pars(p1);
	}

	public void btunloadall()
	{
		List<BehaviorTree> list = new List<BehaviorTree>();
		for (int i = 0; i < BehaviorTreeTasks.Count; i++)
		{
			BehaviorTreeTask behaviorTreeTask = BehaviorTreeTasks.get_Item(i);
			BehaviorTree behaviorTree = (BehaviorTree)behaviorTreeTask._0024rD();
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
			Workspace.Instance._0024WE(behaviorTreeTask, this);
		}
		for (int k = 0; k < list.Count; k++)
		{
			BehaviorTree behaviorTree2 = list.get_Item(k);
			btunload_pars(behaviorTree2);
			Workspace.Instance._0024rE(behaviorTree2._0024iD());
		}
		BehaviorTreeTasks.Clear();
		CurrentTreeTask = null;
		BTStack.Clear();
		Variables._0024Ye();
	}

	public void btreloadall()
	{
		CurrentTreeTask = null;
		BTStack.Clear();
		if (m_behaviorTreeTasks != null)
		{
			List<string> list = new List<string>();
			for (int i = 0; i < m_behaviorTreeTasks.Count; i++)
			{
				string item = m_behaviorTreeTasks.get_Item(i)._0024Ce();
				if (list.IndexOf(item) == -1)
				{
					list.Add(item);
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				string p = list.get_Item(j);
				Workspace.Instance._0024TE(p, p2: true);
			}
			BehaviorTreeTasks.Clear();
		}
		Variables._0024Ye();
	}

	public bool btsave(State_t p1)
	{
		Variables._0024ze(null, p1.Vars);
		if (m_currentBT != null)
		{
			Workspace.Instance._0024WE(p1.BT, this);
			BehaviorNode behaviorNode = m_currentBT._0024rD();
			if (behaviorNode != null)
			{
				p1.BT = (BehaviorTreeTask)behaviorNode._0024pd();
				m_currentBT._0024be(p1.BT);
				return true;
			}
		}
		return false;
	}

	public bool btload(State_t p1)
	{
		p1.Vars._0024ze(this, m_variables);
		if (p1.BT != null)
		{
			if (m_currentBT != null)
			{
				for (int i = 0; i < m_behaviorTreeTasks.Count; i++)
				{
					BehaviorTreeTask behaviorTreeTask = m_behaviorTreeTasks.get_Item(i);
					if (behaviorTreeTask == m_currentBT)
					{
						Workspace.Instance._0024WE(behaviorTreeTask, this);
						m_behaviorTreeTasks.Remove(behaviorTreeTask);
						break;
					}
				}
			}
			BehaviorNode behaviorNode = p1.BT._0024rD();
			if (behaviorNode != null)
			{
				m_currentBT = (BehaviorTreeTask)behaviorNode._0024pd();
				p1.BT._0024be(m_currentBT);
				return true;
			}
		}
		return false;
	}

	private void btunload_pars(BehaviorTree p1)
	{
		if (p1.LocalProps != null)
		{
			p1.LocalProps.Clear();
		}
	}

	public void btonevent(string p1, Dictionary<uint, IInstantiatedVariable> p2)
	{
		if (m_currentBT == null)
		{
			return;
		}
		AgentMeta agentMeta = AgentMeta._0024gB(Utils._0024fC(GetClassTypeName()));
		if (agentMeta != null)
		{
			uint p3 = Utils._0024fC(p1);
			if (agentMeta._0024KB(p3) != null)
			{
				m_currentBT._0024sZc(this, p1, p2);
			}
		}
	}

	public void FireEvent(string p1)
	{
		btonevent(p1, null);
	}

	public void FireEvent<ParamType>(string p1, ParamType p2)
	{
		Dictionary<uint, IInstantiatedVariable> dictionary = new Dictionary<uint, IInstantiatedVariable>();
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		uint key = Utils._0024fC(p3);
		dictionary.set_Item(key, (IInstantiatedVariable)new CVariable<ParamType>(p3, p2));
		btonevent(p1, dictionary);
	}

	public void FireEvent<ParamType1, ParamType2>(string p1, ParamType1 p2, ParamType2 p3)
	{
		Dictionary<uint, IInstantiatedVariable> dictionary = new Dictionary<uint, IInstantiatedVariable>();
		string p4 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		uint key = Utils._0024fC(p4);
		dictionary.set_Item(key, (IInstantiatedVariable)new CVariable<ParamType1>(p4, p2));
		p4 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		key = Utils._0024fC(p4);
		dictionary.set_Item(key, (IInstantiatedVariable)new CVariable<ParamType2>(p4, p3));
		btonevent(p1, dictionary);
	}

	public void FireEvent<ParamType1, ParamType2, ParamType3>(string p1, ParamType1 p2, ParamType2 p3, ParamType3 p4)
	{
		Dictionary<uint, IInstantiatedVariable> dictionary = new Dictionary<uint, IInstantiatedVariable>();
		string p5 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		uint key = Utils._0024fC(p5);
		dictionary.set_Item(key, (IInstantiatedVariable)new CVariable<ParamType1>(p5, p2));
		p5 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		key = Utils._0024fC(p5);
		dictionary.set_Item(key, (IInstantiatedVariable)new CVariable<ParamType2>(p5, p3));
		p5 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		key = Utils._0024fC(p5);
		dictionary.set_Item(key, (IInstantiatedVariable)new CVariable<ParamType3>(p5, p4));
		btonevent(p1, dictionary);
	}

	[MethodMetaInfo]
	public static void LogMessage(string p1)
	{
		_ = Workspace.Instance.FrameSinceStartup;
	}

	[MethodMetaInfo]
	public static int VectorLength(IList p1)
	{
		return p1?.Count ?? 0;
	}

	[MethodMetaInfo]
	public static void VectorAdd(IList p1, object p2)
	{
		p1?.Add(p2);
	}

	[MethodMetaInfo]
	public static void VectorRemove(IList p1, object p2)
	{
		p1?.Remove(p2);
	}

	[MethodMetaInfo]
	public static bool VectorContains(IList p1, object p2)
	{
		if (p1 != null)
		{
			return p1.IndexOf(p2) > -1;
		}
		return false;
	}

	[MethodMetaInfo]
	public static void VectorClear(IList p1)
	{
		p1?.Clear();
	}
}

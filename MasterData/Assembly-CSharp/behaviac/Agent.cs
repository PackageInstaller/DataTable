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

		public State_t(State_t _1)
		{
			_1.m_vars._0024ze(null, m_vars);
			if (_1.m_bt != null)
			{
				BehaviorNode behaviorNode = _1.m_bt._0024rD();
				if (behaviorNode != null)
				{
					m_bt = (BehaviorTreeTask)behaviorNode._0024pd();
					_1.m_bt._0024be(m_bt);
				}
			}
		}

		public bool SaveToFile(string _1)
		{
			return false;
		}

		public bool LoadFromFile(string _1)
		{
			return false;
		}
	}

	private class BehaviorTreeStackItem_t
	{
		public BehaviorTreeTask bt;

		public TriggerMode triggerMode;

		public bool triggerByEvent;

		public BehaviorTreeStackItem_t(BehaviorTreeTask _1, TriggerMode _1, bool _1)
		{
			bt = _1;
			triggerMode = _1;
			triggerByEvent = _1;
		}
	}

	internal struct AgentName_t
	{
		public string instantceName_;

		public string className_;

		public string displayName_;

		public string desc_;

		public string ClassName => className_;

		public AgentName_t(string _1, string _1, string _1, string _1)
		{
			instantceName_ = _1;
			className_ = _1;
			if (!string.IsNullOrEmpty(_1))
			{
				displayName_ = _1;
			}
			else
			{
				displayName_ = instantceName_.Replace(".", "::");
			}
			if (!string.IsNullOrEmpty(_1))
			{
				desc_ = _1;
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
		public override bool CanConvertFrom(ITypeDescriptorContext _1, Type _1)
		{
			if (_1 == typeof(string))
			{
				return true;
			}
			return base.CanConvertFrom(_1, _1);
		}

		public override object ConvertFrom(ITypeDescriptorContext _1, CultureInfo _1, object _1)
		{
			_ = _1 is string;
			return base.ConvertFrom(_1, _1, _1);
		}

		public override object ConvertTo(ITypeDescriptorContext _1, CultureInfo _1, object _1, Type _1)
		{
			_ = _1 == typeof(string);
			return base.ConvertTo(_1, _1, _1, _1);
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

	protected Agent(string _1)
	{
		name = _1;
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
				BehaviorTreeTask behaviorTreeTask = m_behaviorTreeTasks.get_Item(i);
				Workspace.Instance._0024WE(behaviorTreeTask, this);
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

	public void SetIdFlag(uint _1)
	{
		m_idFlag = _1;
	}

	public static bool IsDerived(Agent _1, string _1)
	{
		bool result = false;
		Type type = _1.GetType();
		while (type != null)
		{
			if (type.FullName == _1)
			{
				result = true;
				break;
			}
			type = type.BaseType;
		}
		return result;
	}

	public static void SetIdMask(uint _1)
	{
		ms_idMask = _1;
	}

	public static uint IdMask()
	{
		return ms_idMask;
	}

	public string GetName()
	{
		return name;
	}

	public void SetName(string _1)
	{
		if (string.IsNullOrEmpty(_1))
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
			name = _1;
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

	public void SetActive(bool _1)
	{
		m_bActive = _1;
	}

	public static bool RegisterInstanceName<TAGENT>(string _1, string _1, string _1) where TAGENT : Agent
	{
		string text = _1;
		if (string.IsNullOrEmpty(text))
		{
			text = typeof(TAGENT).FullName;
		}
		if (!Names.ContainsKey(text))
		{
			string fullName = typeof(TAGENT).FullName;
			Names.set_Item(text, new AgentName_t(text, fullName, _1, _1));
			return true;
		}
		return false;
	}

	public static bool RegisterInstanceName<TAGENT>(string _1) where TAGENT : Agent
	{
		return RegisterInstanceName<TAGENT>(_1, null, null);
	}

	public static bool RegisterInstanceName<TAGENT>() where TAGENT : Agent
	{
		return RegisterInstanceName<TAGENT>(null, null, null);
	}

	public static bool RegisterStaticClass(Type _1, string _1, string _1)
	{
		string fullName = _1.FullName;
		if (!Names.ContainsKey(fullName))
		{
			Names.set_Item(fullName, new AgentName_t(fullName, fullName, _1, _1));
			Utils._0024dC(_1);
			return true;
		}
		return false;
	}

	public static void UnRegisterInstanceName<TAGENT>(string _1) where TAGENT : Agent
	{
		string text = _1;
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

	public static bool IsNameRegistered(string _1)
	{
		return Names.ContainsKey(_1);
	}

	public static string GetRegisteredClassName(string _1)
	{
		if (Names.ContainsKey(_1))
		{
			return Names.get_Item(_1).ClassName;
		}
		return null;
	}

	public static bool BindInstance(Agent _1, string _1, int _1)
	{
		return Context._0024Hb(_1)?._0024ob(_1, _1) ?? false;
	}

	public static bool BindInstance(Agent _1, string _1)
	{
		return BindInstance(_1, _1, 0);
	}

	public static bool BindInstance(Agent _1)
	{
		return BindInstance(_1, null, 0);
	}

	public static bool UnbindInstance(string _1, int _1)
	{
		return Context._0024Hb(_1)?._0024pb(_1) ?? false;
	}

	public static bool UnbindInstance(string _1)
	{
		return UnbindInstance(_1, 0);
	}

	public static bool UnbindInstance<T>()
	{
		return UnbindInstance(typeof(T).FullName);
	}

	public static Agent GetInstance(string _1, int _1)
	{
		return Context._0024Hb(_1)?._0024qb(_1);
	}

	public static Agent GetInstance(string _1)
	{
		return GetInstance(_1, 0);
	}

	public static TAGENT GetInstance<TAGENT>(string _1, int _1) where TAGENT : Agent, new()
	{
		string text = _1;
		if (string.IsNullOrEmpty(text))
		{
			text = typeof(TAGENT).FullName;
		}
		return (TAGENT)GetInstance(text, _1);
	}

	public static TAGENT GetInstance<TAGENT>(string _1) where TAGENT : Agent, new()
	{
		return GetInstance<TAGENT>(_1, 0);
	}

	public static TAGENT GetInstance<TAGENT>() where TAGENT : Agent, new()
	{
		return GetInstance<TAGENT>(null, 0);
	}

	private Dictionary<uint, IInstantiatedVariable> GetCustomizedVariables()
	{
		return AgentMeta._0024gB(Utils._0024fC(GetClassTypeName()))?._0024GB();
	}

	internal IInstantiatedVariable GetInstantiatedVariable(uint _1)
	{
		if (ExcutingTreeTask != null && ExcutingTreeTask.LocalVars.ContainsKey(_1))
		{
			return ExcutingTreeTask.LocalVars.get_Item(_1);
		}
		return Variables._0024izc(_1);
	}

	private IProperty GetProperty(uint _1)
	{
		AgentMeta agentMeta = AgentMeta._0024gB(Utils._0024fC(GetClassTypeName()));
		if (agentMeta != null)
		{
			IProperty property = agentMeta._0024jB(_1);
			if (property != null)
			{
				return property;
			}
		}
		return null;
	}

	internal bool GetVarValue<VariableType>(uint _1, out VariableType _1)
	{
		IInstantiatedVariable instantiatedVariable = GetInstantiatedVariable(_1);
		if (instantiatedVariable != null)
		{
			if (!typeof(VariableType).IsValueType)
			{
				_1 = (VariableType)instantiatedVariable._0024wyc(this);
				return true;
			}
			CVariable<VariableType> cVariable = (CVariable<VariableType>)instantiatedVariable;
			if (cVariable != null)
			{
				_1 = cVariable._0024cB(this);
				return true;
			}
		}
		_1 = default;
		return false;
	}

	private bool GetVarValue<VariableType>(uint _1, int _1, out VariableType _1)
	{
		IInstantiatedVariable instantiatedVariable = GetInstantiatedVariable(_1);
		if (instantiatedVariable != null)
		{
			CArrayItemVariable<VariableType> cArrayItemVariable = (CArrayItemVariable<VariableType>)instantiatedVariable;
			if (cArrayItemVariable != null)
			{
				_1 = cArrayItemVariable._0024dB(this, _1);
				return true;
			}
		}
		_1 = default;
		return false;
	}

	internal bool SetVarValue<VariableType>(uint _1, VariableType _1)
	{
		IInstantiatedVariable instantiatedVariable = GetInstantiatedVariable(_1);
		if (instantiatedVariable != null)
		{
			CVariable<VariableType> cVariable = (CVariable<VariableType>)instantiatedVariable;
			if (cVariable != null)
			{
				cVariable._0024CB(this, _1);
				return true;
			}
		}
		return false;
	}

	private bool SetVarValue<VariableType>(uint _1, int _1, VariableType _1)
	{
		IInstantiatedVariable instantiatedVariable = GetInstantiatedVariable(_1);
		if (instantiatedVariable != null)
		{
			CArrayItemVariable<VariableType> cArrayItemVariable = (CArrayItemVariable<VariableType>)instantiatedVariable;
			if (cArrayItemVariable != null)
			{
				cArrayItemVariable._0024DB(this, _1, _1);
				return true;
			}
		}
		return false;
	}

	public bool IsValidVariable(string _1)
	{
		uint num = Utils._0024fC(_1);
		if (GetInstantiatedVariable(num) != null)
		{
			return true;
		}
		return GetProperty(num) != null;
	}

	public VariableType GetVariable<VariableType>(string _1)
	{
		uint num = Utils._0024fC(_1);
		return GetVariable<VariableType>(num);
	}

	internal VariableType GetVariable<VariableType>(uint _1)
	{
		if (GetVarValue<VariableType>(_1, out var _2))
		{
			return _2;
		}
		IProperty property = GetProperty(_1);
		if (property != null)
		{
			if (!typeof(VariableType).IsValueType)
			{
				return (VariableType)property._0024Ryc(this);
			}
			CProperty<VariableType> cProperty = (CProperty<VariableType>)property;
			if (cProperty != null)
			{
				return cProperty._0024Uyc(this);
			}
		}
		return default;
	}

	internal VariableType GetVariable<VariableType>(uint _1, int _1)
	{
		if (GetVarValue<VariableType>(_1, _1, out var _2))
		{
			return _2;
		}
		IProperty property = GetProperty(_1);
		if (property != null)
		{
			if (!typeof(VariableType).IsValueType)
			{
				return (VariableType)property._0024syc(this, _1);
			}
			CProperty<VariableType> cProperty = (CProperty<VariableType>)property;
			if (cProperty != null)
			{
				return cProperty._0024vyc(this, _1);
			}
		}
		return default;
	}

	public void SetVariable<VariableType>(string _1, VariableType _1)
	{
		uint num = Utils._0024fC(_1);
		SetVariable(_1, num, _1);
	}

	public void SetVariable<VariableType>(string _1, uint _1, VariableType _1)
	{
		if (_1 == 0)
		{
			_1 = Utils._0024fC(_1);
		}
		if (!SetVarValue(_1, _1))
		{
			IProperty property = GetProperty(_1);
			if (property != null)
			{
				((CProperty<VariableType>)property)?._0024Qyc(this, _1);
			}
		}
	}

	public void SetVariable<VariableType>(string _1, uint _1, VariableType _1, int _1)
	{
		if (_1 == 0)
		{
			_1 = Utils._0024fC(_1);
		}
		if (!SetVarValue(_1, _1, _1))
		{
			IProperty property = GetProperty(_1);
			if (property != null)
			{
				((CProperty<VariableType>)property)?._0024uyc(this, _1, _1);
			}
		}
	}

	internal void SetVariableFromString(string _1, string _1)
	{
		uint num = Utils._0024fC(_1);
		IInstantiatedVariable instantiatedVariable = GetInstantiatedVariable(num);
		if (instantiatedVariable != null)
		{
			instantiatedVariable._0024xyc(this, _1);
		}
		else
		{
			GetProperty(num)?._0024ryc(this, _1);
		}
	}

	public void LogVariables(bool _1)
	{
	}

	public void LogRunningNodes()
	{
	}

	protected static void Init_(int _1, Agent _1, int _1)
	{
		_1.m_contextId = _1;
		_1.m_id = ms_agent_index++;
		_1.m_priority = _1;
		_1.SetName(_1.name);
	}

	public void btresetcurrrent()
	{
		if (m_currentBT != null)
		{
			m_currentBT._0024PD(this);
		}
	}

	public void btsetcurrent(string _1)
	{
		_btsetcurrent(_1, TriggerMode.TM_Transfer, _1: false);
	}

	public void btreferencetree(string _1)
	{
		_btsetcurrent(_1, TriggerMode.TM_Return, _1: false);
		m_referencetree = true;
	}

	public void bteventtree(Agent _1, string _1, TriggerMode _1)
	{
		_btsetcurrent(_1, _1, _1: true);
	}

	private void _btsetcurrent(string _1, TriggerMode _1, bool _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return;
		}
		if (!Workspace.Instance._0024UE(_1))
		{
			string.Concat(GetType().FullName + "::", name);
			return;
		}
		Workspace.Instance._0024QE(_1, this);
		if (m_currentBT != null)
		{
			switch (_1)
			{
			case TriggerMode.TM_Return:
			{
				BehaviorTreeStackItem_t item = new BehaviorTreeStackItem_t(m_currentBT, _1, _1);
				BTStack.Add(item);
				break;
			}
			case TriggerMode.TM_Transfer:
				if (m_currentBT._0024Ce() != _1)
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
			if (behaviorTreeTask2._0024Ce() == _1)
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
				if (BTStack.get_Item(j).bt._0024Ce() == _1)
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
			behaviorTreeTask = Workspace.Instance._0024wE(_1);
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

	public void LogJumpTree(string _1)
	{
	}

	public void LogReturnTree(string _1)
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
				LogVariables(_1: false);
			}
			return eBTStatus;
		}
		return EBTStatus.BT_INVALID;
	}

	public bool btload(string _1, bool _1)
	{
		bool flag = Workspace.Instance._0024TE(_1, _1);
		if (flag)
		{
			Workspace.Instance._0024QE(_1, this);
		}
		return flag;
	}

	public bool btload(string _1)
	{
		return btload(_1, _1: false);
	}

	public void btunload(string _1)
	{
		if (m_currentBT != null && m_currentBT._0024Ce() == _1)
		{
			BehaviorTree behaviorTree = m_currentBT._0024rD() as BehaviorTree;
			btunload_pars(behaviorTree);
			CurrentTreeTask = null;
		}
		for (int i = 0; i < BTStack.Count; i++)
		{
			BehaviorTreeStackItem_t behaviorTreeStackItem_t = BTStack.get_Item(i);
			if (behaviorTreeStackItem_t.bt._0024Ce() == _1)
			{
				BTStack.Remove(behaviorTreeStackItem_t);
				break;
			}
		}
		for (int j = 0; j < BehaviorTreeTasks.Count; j++)
		{
			BehaviorTreeTask behaviorTreeTask = BehaviorTreeTasks.get_Item(j);
			if (behaviorTreeTask._0024Ce() == _1)
			{
				Workspace.Instance._0024WE(behaviorTreeTask, this);
				BehaviorTreeTasks.Remove(behaviorTreeTask);
				break;
			}
		}
		Workspace.Instance._0024rE(_1);
	}

	public virtual void bthotreloaded(BehaviorTree _1)
	{
		btunload_pars(_1);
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
				string text = list.get_Item(j);
				Workspace.Instance._0024TE(text, _1: true);
			}
			BehaviorTreeTasks.Clear();
		}
		Variables._0024Ye();
	}

	public bool btsave(State_t _1)
	{
		Variables._0024ze(null, _1.Vars);
		if (m_currentBT != null)
		{
			Workspace.Instance._0024WE(_1.BT, this);
			BehaviorNode behaviorNode = m_currentBT._0024rD();
			if (behaviorNode != null)
			{
				_1.BT = (BehaviorTreeTask)behaviorNode._0024pd();
				m_currentBT._0024be(_1.BT);
				return true;
			}
		}
		return false;
	}

	public bool btload(State_t _1)
	{
		_1.Vars._0024ze(this, m_variables);
		if (_1.BT != null)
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
			BehaviorNode behaviorNode = _1.BT._0024rD();
			if (behaviorNode != null)
			{
				m_currentBT = (BehaviorTreeTask)behaviorNode._0024pd();
				_1.BT._0024be(m_currentBT);
				return true;
			}
		}
		return false;
	}

	private void btunload_pars(BehaviorTree _1)
	{
		if (_1.LocalProps != null)
		{
			_1.LocalProps.Clear();
		}
	}

	public void btonevent(string _1, Dictionary<uint, IInstantiatedVariable> _1)
	{
		if (m_currentBT == null)
		{
			return;
		}
		AgentMeta agentMeta = AgentMeta._0024gB(Utils._0024fC(GetClassTypeName()));
		if (agentMeta != null)
		{
			uint num = Utils._0024fC(_1);
			if (agentMeta._0024KB(num) != null)
			{
				m_currentBT._0024xYc(this, _1, _1);
			}
		}
	}

	public void FireEvent(string _1)
	{
		btonevent(_1, null);
	}

	public void FireEvent<ParamType>(string _1, ParamType _1)
	{
		Dictionary<uint, IInstantiatedVariable> dictionary = new Dictionary<uint, IInstantiatedVariable>();
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		uint key = Utils._0024fC(text);
		dictionary.set_Item(key, (IInstantiatedVariable)new CVariable<ParamType>(text, _1));
		btonevent(_1, dictionary);
	}

	public void FireEvent<ParamType1, ParamType2>(string _1, ParamType1 _1, ParamType2 _1)
	{
		Dictionary<uint, IInstantiatedVariable> dictionary = new Dictionary<uint, IInstantiatedVariable>();
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		uint key = Utils._0024fC(text);
		dictionary.set_Item(key, (IInstantiatedVariable)new CVariable<ParamType1>(text, _1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		key = Utils._0024fC(text);
		dictionary.set_Item(key, (IInstantiatedVariable)new CVariable<ParamType2>(text, _1));
		btonevent(_1, dictionary);
	}

	public void FireEvent<ParamType1, ParamType2, ParamType3>(string _1, ParamType1 _1, ParamType2 _1, ParamType3 _1)
	{
		Dictionary<uint, IInstantiatedVariable> dictionary = new Dictionary<uint, IInstantiatedVariable>();
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		uint key = Utils._0024fC(text);
		dictionary.set_Item(key, (IInstantiatedVariable)new CVariable<ParamType1>(text, _1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		key = Utils._0024fC(text);
		dictionary.set_Item(key, (IInstantiatedVariable)new CVariable<ParamType2>(text, _1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		key = Utils._0024fC(text);
		dictionary.set_Item(key, (IInstantiatedVariable)new CVariable<ParamType3>(text, _1));
		btonevent(_1, dictionary);
	}

	[MethodMetaInfo]
	public static void LogMessage(string _1)
	{
		_ = Workspace.Instance.FrameSinceStartup;
	}

	[MethodMetaInfo]
	public static int VectorLength(IList _1)
	{
		return _1?.Count ?? 0;
	}

	[MethodMetaInfo]
	public static void VectorAdd(IList _1, object _1)
	{
		_1?.Add(_1);
	}

	[MethodMetaInfo]
	public static void VectorRemove(IList _1, object _1)
	{
		_1?.Remove(_1);
	}

	[MethodMetaInfo]
	public static bool VectorContains(IList _1, object _1)
	{
		if (_1 != null)
		{
			return _1.IndexOf(_1) > -1;
		}
		return false;
	}

	[MethodMetaInfo]
	public static void VectorClear(IList _1)
	{
		_1?.Clear();
	}
}

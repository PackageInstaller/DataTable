using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security;
using System.Text;
using System.Threading;
using MiniXml;
using UnityEngine;

namespace behaviac;

public class Workspace : IDisposable
{
	[Flags]
	public enum EFileFormat
	{
		EFF_xml = 1,
		EFF_bson = 2,
		EFF_cs = 4,
		EFF_default = EFF_xml | EFF_bson | EFF_cs
	}

	public delegate void BehaviorNodeLoader(string nodeType, List<property_t> properties);

	public delegate void DRespondToBreakHandler(string msg, string title);

	private class BreakpointInfo_t
	{
		public string btname;

		public ushort hit_config;

		public EActionResult action_result;

		public BreakpointInfo_t()
		{
			hit_config = 0;
			action_result = EActionResult.EAR_all;
		}
	}

	private class BTItem_t
	{
		public List<BehaviorTreeTask> bts = new List<BehaviorTreeTask>();

		public List<Agent> agents = new List<Agent>();
	}

	private static Workspace ms_instance;

	private EFileFormat fileFormat_ = EFileFormat.EFF_xml;

	private string m_filePath;

	private string m_metaFile;

	private int m_frameSinceStartup = -1;

	private bool _useIntValue;

	private double m_doubleValueSinceStartup = -1.0;

	private long m_intValueSinceStartup = -1L;

	private bool m_bRegistered;

	private bool m_bInited;

	private Dictionary<uint, BreakpointInfo_t> m_breakpoints = new Dictionary<uint, BreakpointInfo_t>();

	private Dictionary<CStringID, int> m_actions_count = new Dictionary<CStringID, int>();

	private int m_frame;

	private bool m_bExecAgents;

	private Dictionary<string, BehaviorTree> m_behaviortrees;

	private Dictionary<string, MethodInfo> m_btCreators;

	private Dictionary<string, BTItem_t> m_allBehaviorTreeTasks = new Dictionary<string, BTItem_t>();

	private Dictionary<string, Type> m_behaviorNodeTypes = new Dictionary<string, Type>();

	private Assembly m_callingAssembly;

	public static Workspace Instance
	{
		get
		{
			if (ms_instance == null)
			{
				new Workspace();
			}
			return ms_instance;
		}
	}

	public EFileFormat FileFormat
	{
		get
		{
			return fileFormat_;
		}
		set
		{
			fileFormat_ = value;
		}
	}

	public string FilePath
	{
		get
		{
			if (string.IsNullOrEmpty(m_filePath))
			{
				m_filePath = GetDefaultFilePath();
			}
			return m_filePath;
		}
		set
		{
			m_filePath = value;
		}
	}

	public string MetaFile
	{
		get
		{
			return m_metaFile;
		}
		set
		{
			m_metaFile = value;
		}
	}

	public virtual int FrameSinceStartup
	{
		get
		{
			if (m_frameSinceStartup >= 0)
			{
				return m_frameSinceStartup;
			}
			return Time.frameCount;
		}
		set
		{
			m_frameSinceStartup = value;
		}
	}

	public bool UseIntValue
	{
		get
		{
			return _useIntValue;
		}
		set
		{
			_useIntValue = value;
		}
	}

	public virtual double TimeSinceStartup
	{
		get
		{
			if (m_doubleValueSinceStartup >= 0.0)
			{
				return m_doubleValueSinceStartup * 0.001;
			}
			return Time.realtimeSinceStartup;
		}
		set
		{
			m_doubleValueSinceStartup = value * 1000.0;
		}
	}

	public virtual double DoubleValueSinceStartup
	{
		get
		{
			if (m_doubleValueSinceStartup >= 0.0)
			{
				return m_doubleValueSinceStartup;
			}
			return Time.realtimeSinceStartup * 1000f;
		}
		set
		{
			m_doubleValueSinceStartup = value;
		}
	}

	public virtual long IntValueSinceStartup
	{
		get
		{
			if (m_intValueSinceStartup >= 0)
			{
				return m_intValueSinceStartup;
			}
			return (long)(Time.realtimeSinceStartup * 1000f);
		}
		set
		{
			m_intValueSinceStartup = value;
		}
	}

	internal bool IsInited => m_bInited;

	public bool IsExecAgents
	{
		get
		{
			return m_bExecAgents;
		}
		set
		{
			m_bExecAgents = value;
		}
	}

	private Dictionary<string, BehaviorTree> BehaviorTrees
	{
		get
		{
			if (m_behaviortrees == null)
			{
				m_behaviortrees = new Dictionary<string, BehaviorTree>();
			}
			return m_behaviortrees;
		}
	}

	private Dictionary<string, MethodInfo> BTCreators
	{
		get
		{
			if (m_btCreators == null)
			{
				m_btCreators = new Dictionary<string, MethodInfo>();
			}
			return m_btCreators;
		}
	}

	private Assembly CallingAssembly
	{
		get
		{
			if (m_callingAssembly == null)
			{
				m_callingAssembly = Assembly.GetExecutingAssembly();
			}
			return m_callingAssembly;
		}
	}

	private event BehaviorNodeLoader BehaviorNodeLoaded;

	public event DRespondToBreakHandler RespondToBreakHandler;

	public Workspace()
	{
		ms_instance = this;
	}

	public void Dispose()
	{
		ms_instance = null;
	}

	private static string GetDefaultFilePath()
	{
		string text = "";
		string text2 = "/GameData/Resources/behaviac";
		if (Application.platform == RuntimePlatform.WindowsEditor)
		{
			return Application.dataPath + text2;
		}
		if (Application.platform == RuntimePlatform.WindowsPlayer)
		{
			return Application.dataPath + text2;
		}
		return "Assets" + text2;
	}

	public void OnBehaviorNodeLoaded(string nodeType, List<property_t> properties)
	{
		if (BehaviorNodeLoaded != null)
		{
			BehaviorNodeLoaded(nodeType, properties);
		}
	}

	public void RespondToBreak(string msg, string title)
	{
		if (RespondToBreakHandler != null)
		{
			RespondToBreakHandler(msg, title);
			return;
		}
		WaitforContinue();
		Thread.Sleep(500);
	}

	public bool TryInit()
	{
		if (m_bInited)
		{
			return true;
		}
		m_bInited = true;
		ComparerRegister.Init();
		ComputerRegister.Init();
		Instance.RegisterStuff();
		Config.LogInfo();
		if (string.IsNullOrEmpty(FilePath))
		{
			return false;
		}
		m_frameSinceStartup = -1;
		if (Config.IsSocketing)
		{
			bool isSocketBlocking = Config.IsSocketBlocking;
			ushort socketPort = Config.SocketPort;
			SocketUtils.SetupConnection(isSocketBlocking, socketPort);
		}
		return true;
	}

	public void Cleanup()
	{
		if (Config.IsSocketing)
		{
			SocketUtils.ShutdownConnection();
		}
		UnLoadAll();
		ComparerRegister.Cleanup();
		ComputerRegister.Cleanup();
		UnRegisterStuff();
		Context.Cleanup(-1);
		LogManager.Instance.Close();
		m_bInited = false;
	}

	internal void RegisterStuff()
	{
		if (!m_bRegistered)
		{
			m_bRegistered = true;
			AgentMeta.Register();
		}
	}

	private void UnRegisterStuff()
	{
		UnRegisterBehaviorNode();
		AgentMeta.UnRegister();
		m_bRegistered = false;
	}

	public void LogWorkspaceInfo()
	{
		string arg = Environment.OSVersion.Platform.ToString();
		string format = $"[platform] {arg}\n";
		LogManager.Instance.LogWorkspace(format);
		format = string.Format("[workspace] {0} \"{1}\"\n", FileFormat switch
		{
			EFileFormat.EFF_cs => (object)"cs", 
			EFileFormat.EFF_bson => "bson.bytes", 
			_ => "xml", 
		}, "");
		LogManager.Instance.LogWorkspace(format);
	}

	private bool LoadWorkspaceSetting(string file, string ext, ref string workspaceFile)
	{
		try
		{
			byte[] array = ReadFileToBuffer(file, ext);
			if (array != null)
			{
				string xml = Encoding.UTF8.GetString(array);
				SecurityParser securityParser = new SecurityParser();
				securityParser.LoadXml(xml);
				SecurityElement securityElement = securityParser.ToXml();
				if (securityElement.Tag == "workspace")
				{
					workspaceFile = securityElement.Attribute("path");
					return true;
				}
			}
		}
		catch (Exception ex)
		{
			_ = $"Load Workspace {file} Error : {ex.Message}";
		}
		return false;
	}

	public void SetAutoHotReload(bool enable)
	{
	}

	public bool GetAutoHotReload()
	{
		return false;
	}

	public void HotReload()
	{
	}

	private void ParseBreakpoint(string[] tokens)
	{
		BreakpointInfo_t breakpointInfo_t = new BreakpointInfo_t();
		bool flag = false;
		bool flag2 = false;
		if (tokens[1] == "add")
		{
			flag = true;
		}
		else if (tokens[1] == "remove")
		{
			flag2 = true;
		}
		breakpointInfo_t.btname = tokens[2];
		if (!(tokens[3] == "all"))
		{
			if (tokens[3] == "success")
			{
				breakpointInfo_t.action_result = EActionResult.EAR_success;
			}
			else if (tokens[3] == "failure")
			{
				breakpointInfo_t.action_result = EActionResult.EAR_failure;
			}
		}
		int num = tokens[4].IndexOf("Hit=");
		if (num != -1)
		{
			num = tokens[4].IndexOf('=');
			int num2 = -1;
			int num3 = tokens[4].IndexOf('\n');
			num2 = ((num3 == -1) ? (tokens[4].Length - num - 1) : (num3 - num - 1));
			string s = tokens[4].Substring(num + 1, num2);
			breakpointInfo_t.hit_config = ushort.Parse(s);
		}
		uint key = Utils.MakeVariableId(breakpointInfo_t.btname);
		if (flag)
		{
			m_breakpoints.set_Item(key, breakpointInfo_t);
		}
		else if (flag2)
		{
			m_breakpoints.Remove(key);
		}
	}

	private void ParseProfiling(string[] tokens)
	{
		if (tokens[1] == "true")
		{
			Config.IsProfiling = true;
		}
		else if (tokens[1] == "false")
		{
			Config.IsProfiling = false;
		}
	}

	private void ParseAppLogFilter(string[] tokens)
	{
	}

	private void ParseProperty(string[] tokens)
	{
	}

	protected void LogFrames()
	{
	}

	protected void WaitforContinue()
	{
	}

	protected bool HandleRequests()
	{
		return false;
	}

	public void DebugUpdate()
	{
		LogFrames();
		HandleRequests();
		if (Config.IsHotReload)
		{
			HotReload();
		}
	}

	public void Update()
	{
		DebugUpdate();
		if (m_bExecAgents)
		{
			Context.execAgents(-1);
		}
	}

	public void LogCurrentStates()
	{
		Context.LogCurrentStates(-1);
	}

	public bool CheckBreakpoint(Agent pAgent, BehaviorNode b, string action, EActionResult actionResult)
	{
		return false;
	}

	public bool CheckAppLogFilter(string filter)
	{
		return false;
	}

	public int UpdateActionCount(string actionString)
	{
		lock (m_actions_count)
		{
			int num = 1;
			CStringID key = new CStringID(actionString);
			if (!m_actions_count.ContainsKey(key))
			{
				m_actions_count.set_Item(key, num);
			}
			else
			{
				num = m_actions_count.get_Item(key);
				num++;
				m_actions_count.set_Item(key, num);
			}
			return num;
		}
	}

	public int GetActionCount(string actionString)
	{
		lock (m_actions_count)
		{
			int result = 0;
			CStringID key = new CStringID(actionString);
			if (m_actions_count.ContainsKey(key))
			{
				result = m_actions_count.get_Item(key);
			}
			return result;
		}
	}

	public void RecordBTAgentMapping(string relativePath, Agent agent)
	{
		if (m_allBehaviorTreeTasks == null)
		{
			m_allBehaviorTreeTasks = new Dictionary<string, BTItem_t>();
		}
		if (!m_allBehaviorTreeTasks.ContainsKey(relativePath))
		{
			m_allBehaviorTreeTasks.set_Item(relativePath, new BTItem_t());
		}
		BTItem_t bTItem_t = m_allBehaviorTreeTasks.get_Item(relativePath);
		if (bTItem_t.agents.IndexOf(agent) == -1)
		{
			bTItem_t.agents.Add(agent);
		}
	}

	public void UnLoad(string relativePath)
	{
		if (BehaviorTrees.ContainsKey(relativePath))
		{
			BehaviorTrees.Remove(relativePath);
		}
	}

	public void UnLoadAll()
	{
		m_allBehaviorTreeTasks.Clear();
		BehaviorTrees.Clear();
		BTCreators.Clear();
	}

	public byte[] ReadFileToBuffer(string file, string ext)
	{
		return FileManager.Instance.FileOpen(file, ext);
	}

	public void PopFileFromBuffer(string file, string ext, byte[] pBuffer)
	{
		FileManager.Instance.FileClose(file, ext, pBuffer);
	}

	private string getValidFilename(string filename)
	{
		filename = filename.Replace("/", "_");
		filename = filename.Replace("-", "_");
		return filename;
	}

	public bool Load(string relativePath, bool bForce)
	{
		TryInit();
		BehaviorTree behaviorTree = null;
		if (BehaviorTrees.ContainsKey(relativePath))
		{
			if (!bForce)
			{
				return true;
			}
			behaviorTree = BehaviorTrees.get_Item(relativePath);
		}
		string text = Path.Combine(FilePath, relativePath);
		text = text.Replace('\\', '/');
		string ext = "";
		EFileFormat f = FileFormat;
		HandleFileFormat(text, ref ext, ref f);
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		if (behaviorTree == null)
		{
			flag3 = true;
			behaviorTree = new BehaviorTree();
			BehaviorTrees.set_Item(relativePath, behaviorTree);
		}
		switch (f)
		{
		case EFileFormat.EFF_xml:
		case EFileFormat.EFF_bson:
		{
			byte[] array = ReadFileToBuffer(text, ext);
			if (array != null)
			{
				if (!flag3)
				{
					flag2 = true;
					behaviorTree.Clear();
				}
				flag = ((f != EFileFormat.EFF_xml) ? behaviorTree.load_bson(array) : behaviorTree.load_xml(array));
				PopFileFromBuffer(text, ext, array);
			}
			break;
		}
		case EFileFormat.EFF_cs:
			if (!flag3)
			{
				flag2 = true;
				behaviorTree.Clear();
			}
			try
			{
				MethodInfo methodInfo = null;
				if (BTCreators.ContainsKey(relativePath))
				{
					methodInfo = BTCreators.get_Item(relativePath);
				}
				else
				{
					Type type = Utils.GetType("behaviac.bt_" + getValidFilename(relativePath));
					if (type != null)
					{
						methodInfo = type.GetMethod("build_behavior_tree", BindingFlags.Static | BindingFlags.Public);
						if (methodInfo != null)
						{
							BTCreators.set_Item(relativePath, methodInfo);
						}
					}
				}
				if (methodInfo != null)
				{
					object[] parameters = new object[1] { behaviorTree };
					flag = (bool)methodInfo.Invoke(null, parameters);
				}
			}
			catch (Exception ex)
			{
				_ = $"The behavior {relativePath} failed to be loaded : {ex.Message}";
			}
			break;
		}
		if (flag)
		{
			if (flag3)
			{
			}
		}
		else if (flag3)
		{
			BehaviorTrees.Remove(relativePath);
		}
		else if (flag2)
		{
			BehaviorTrees.Remove(relativePath);
		}
		return flag;
	}

	public void HandleFileFormat(string fullPath, ref string ext, ref EFileFormat f)
	{
		if (f == EFileFormat.EFF_default)
		{
			ext = ".xml";
			if (FileManager.Instance.FileExist(fullPath, ext))
			{
				f = EFileFormat.EFF_xml;
				return;
			}
			ext = ".bson";
			if (FileManager.Instance.FileExist(fullPath, ext))
			{
				f = EFileFormat.EFF_bson;
			}
			else
			{
				f = EFileFormat.EFF_cs;
			}
		}
		else if (f == EFileFormat.EFF_xml || f == EFileFormat.EFF_cs)
		{
			ext = ".xml";
		}
		else if (f == EFileFormat.EFF_bson)
		{
			ext = ".bson";
		}
	}

	public bool Load(string relativePath)
	{
		return Load(relativePath, bForce: false);
	}

	public BehaviorTree LoadBehaviorTree(string relativePath)
	{
		if (BehaviorTrees.ContainsKey(relativePath))
		{
			return BehaviorTrees.get_Item(relativePath);
		}
		if (Load(relativePath, bForce: true))
		{
			return BehaviorTrees.get_Item(relativePath);
		}
		return null;
	}

	public bool IsValidPath(string relativePath)
	{
		if (relativePath.get_Chars(0) == '.' && (relativePath.get_Chars(1) == '/' || relativePath.get_Chars(1) == '\\'))
		{
			return false;
		}
		if (relativePath.get_Chars(0) == '/' || relativePath.get_Chars(0) == '\\')
		{
			return false;
		}
		return true;
	}

	public BehaviorTreeTask CreateBehaviorTreeTask(string relativePath)
	{
		BehaviorTree behaviorTree = null;
		if (BehaviorTrees.ContainsKey(relativePath))
		{
			behaviorTree = BehaviorTrees.get_Item(relativePath);
		}
		else if (Load(relativePath))
		{
			behaviorTree = BehaviorTrees.get_Item(relativePath);
		}
		if (behaviorTree != null)
		{
			BehaviorTreeTask behaviorTreeTask = behaviorTree.CreateAndInitTask() as BehaviorTreeTask;
			if (!m_allBehaviorTreeTasks.ContainsKey(relativePath))
			{
				m_allBehaviorTreeTasks.set_Item(relativePath, new BTItem_t());
			}
			BTItem_t bTItem_t = m_allBehaviorTreeTasks.get_Item(relativePath);
			if (!bTItem_t.bts.Contains(behaviorTreeTask))
			{
				bTItem_t.bts.Add(behaviorTreeTask);
			}
			return behaviorTreeTask;
		}
		return null;
	}

	public void DestroyBehaviorTreeTask(BehaviorTreeTask behaviorTreeTask, Agent agent)
	{
		if (behaviorTreeTask == null)
		{
			return;
		}
		if (m_allBehaviorTreeTasks.ContainsKey(behaviorTreeTask.GetName()))
		{
			BTItem_t bTItem_t = m_allBehaviorTreeTasks.get_Item(behaviorTreeTask.GetName());
			bTItem_t.bts.Remove(behaviorTreeTask);
			if ((object)agent != null)
			{
				bTItem_t.agents.Remove(agent);
			}
		}
		BehaviorTask.DestroyTask(behaviorTreeTask);
	}

	public Dictionary<string, BehaviorTree> GetBehaviorTrees()
	{
		return m_behaviortrees;
	}

	private void UnRegisterBehaviorNode()
	{
		m_behaviorNodeTypes.Clear();
	}

	public BehaviorNode CreateBehaviorNode(string className)
	{
		Type type = null;
		if (m_behaviorNodeTypes.ContainsKey(className))
		{
			type = m_behaviorNodeTypes.get_Item(className);
		}
		else
		{
			string name = "behaviac." + className.Replace("::", ".");
			type = CallingAssembly.GetType(name, throwOnError: false);
			if (type == null)
			{
				type = CallingAssembly.GetType(className, throwOnError: false);
			}
			if (type != null)
			{
				m_behaviorNodeTypes.set_Item(className, type);
			}
		}
		if (type != null)
		{
			return Activator.CreateInstance(type) as BehaviorNode;
		}
		return null;
	}

	public bool ExportMetas(string xmlMetaFilePath, bool onlyExportPublicMembers)
	{
		return false;
	}

	public bool ExportMetas(string exportPathRelativeToWorkspace)
	{
		return ExportMetas(exportPathRelativeToWorkspace, onlyExportPublicMembers: false);
	}
}

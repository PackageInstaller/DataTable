using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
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

	public delegate void BehaviorNodeLoader(string _1, List<property_t> _1);

	public delegate void DRespondToBreakHandler(string _1, string _1);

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

	private static Workspace m__0024VE;

	private EFileFormat m__0024wE = EFileFormat.EFF_xml;

	private string m__0024WE;

	private string m__0024xE;

	private int m__0024XE = -1;

	private bool m__0024yE;

	private double _0024YE = -1.0;

	private long m__0024zE = -1L;

	[CompilerGenerated]
	private BehaviorNodeLoader m__0024ZE;

	[CompilerGenerated]
	private DRespondToBreakHandler _0024af;

	private bool _0024Af;

	private bool _0024bf;

	private Dictionary<uint, BreakpointInfo_t> _0024Bf = new Dictionary<uint, BreakpointInfo_t>();

	private Dictionary<CStringID, int> _0024cf = new Dictionary<CStringID, int>();

	private bool _0024Cf;

	private Dictionary<string, BehaviorTree> _0024df;

	private Dictionary<string, MethodInfo> _0024Df;

	private Dictionary<string, BTItem_t> _0024ef = new Dictionary<string, BTItem_t>();

	private Dictionary<string, Type> _0024Ef = new Dictionary<string, Type>();

	private Assembly _0024ff;

	public static Workspace Instance
	{
		get
		{
			if (Workspace.m__0024VE == null)
			{
				new Workspace();
			}
			return Workspace.m__0024VE;
		}
	}

	public EFileFormat FileFormat
	{
		get
		{
			return this.m__0024wE;
		}
		set
		{
			this.m__0024wE = value;
		}
	}

	public string FilePath
	{
		get
		{
			if (string.IsNullOrEmpty(this.m__0024WE))
			{
				this.m__0024WE = _0024bE();
			}
			return this.m__0024WE;
		}
		set
		{
			this.m__0024WE = value;
		}
	}

	public string MetaFile
	{
		get
		{
			return this.m__0024xE;
		}
		set
		{
			this.m__0024xE = value;
		}
	}

	public virtual int FrameSinceStartup
	{
		get
		{
			if (this.m__0024XE >= 0)
			{
				return this.m__0024XE;
			}
			return Time.frameCount;
		}
		set
		{
			this.m__0024XE = value;
		}
	}

	public bool UseIntValue
	{
		get
		{
			return this.m__0024yE;
		}
		set
		{
			this.m__0024yE = value;
		}
	}

	public virtual double TimeSinceStartup
	{
		get
		{
			if (_0024YE >= 0.0)
			{
				return _0024YE * 0.001;
			}
			return Time.realtimeSinceStartup;
		}
		set
		{
			_0024YE = value * 1000.0;
		}
	}

	public virtual double DoubleValueSinceStartup
	{
		get
		{
			if (_0024YE >= 0.0)
			{
				return _0024YE;
			}
			return Time.realtimeSinceStartup * 1000f;
		}
		set
		{
			_0024YE = value;
		}
	}

	public virtual long IntValueSinceStartup
	{
		get
		{
			if (this.m__0024zE >= 0)
			{
				return this.m__0024zE;
			}
			return (long)(Time.realtimeSinceStartup * 1000f);
		}
		set
		{
			this.m__0024zE = value;
		}
	}

	public bool IsInited => _0024bf;

	public bool IsExecAgents
	{
		get
		{
			return _0024Cf;
		}
		set
		{
			_0024Cf = value;
		}
	}

	private Dictionary<string, BehaviorTree> _0024a
	{
		get
		{
			if (_0024df == null)
			{
				_0024df = new Dictionary<string, BehaviorTree>();
			}
			return _0024df;
		}
	}

	private Dictionary<string, MethodInfo> _0024A
	{
		get
		{
			if (_0024Df == null)
			{
				_0024Df = new Dictionary<string, MethodInfo>();
			}
			return _0024Df;
		}
	}

	private Assembly _0024b
	{
		get
		{
			if (_0024ff == null)
			{
				_0024ff = Assembly.GetCallingAssembly();
			}
			return _0024ff;
		}
	}

	private event BehaviorNodeLoader _0024B
	{
		[CompilerGenerated]
		add
		{
			BehaviorNodeLoader behaviorNodeLoader = this.m__0024ZE;
			BehaviorNodeLoader behaviorNodeLoader2;
			do
			{
				behaviorNodeLoader2 = behaviorNodeLoader;
				BehaviorNodeLoader value2 = (BehaviorNodeLoader)Delegate.Combine(behaviorNodeLoader2, value);
				behaviorNodeLoader = Interlocked.CompareExchange(ref this.m__0024ZE, value2, behaviorNodeLoader2);
			}
			while ((object)behaviorNodeLoader != behaviorNodeLoader2);
		}
		[CompilerGenerated]
		remove
		{
			BehaviorNodeLoader behaviorNodeLoader = this.m__0024ZE;
			BehaviorNodeLoader behaviorNodeLoader2;
			do
			{
				behaviorNodeLoader2 = behaviorNodeLoader;
				BehaviorNodeLoader value2 = (BehaviorNodeLoader)Delegate.Remove(behaviorNodeLoader2, value);
				behaviorNodeLoader = Interlocked.CompareExchange(ref this.m__0024ZE, value2, behaviorNodeLoader2);
			}
			while ((object)behaviorNodeLoader != behaviorNodeLoader2);
		}
	}

	public event DRespondToBreakHandler RespondToBreakHandler
	{
		[CompilerGenerated]
		add
		{
			DRespondToBreakHandler dRespondToBreakHandler = _0024af;
			DRespondToBreakHandler dRespondToBreakHandler2;
			do
			{
				dRespondToBreakHandler2 = dRespondToBreakHandler;
				DRespondToBreakHandler value2 = (DRespondToBreakHandler)Delegate.Combine(dRespondToBreakHandler2, value);
				dRespondToBreakHandler = Interlocked.CompareExchange(ref _0024af, value2, dRespondToBreakHandler2);
			}
			while ((object)dRespondToBreakHandler != dRespondToBreakHandler2);
		}
		[CompilerGenerated]
		remove
		{
			DRespondToBreakHandler dRespondToBreakHandler = _0024af;
			DRespondToBreakHandler dRespondToBreakHandler2;
			do
			{
				dRespondToBreakHandler2 = dRespondToBreakHandler;
				DRespondToBreakHandler value2 = (DRespondToBreakHandler)Delegate.Remove(dRespondToBreakHandler2, value);
				dRespondToBreakHandler = Interlocked.CompareExchange(ref _0024af, value2, dRespondToBreakHandler2);
			}
			while ((object)dRespondToBreakHandler != dRespondToBreakHandler2);
		}
	}

	public Workspace()
	{
		Workspace.m__0024VE = this;
	}

	public void Dispose()
	{
		Workspace.m__0024VE = null;
	}

	private static string _0024bE()
	{
		string text = "";
		string text2 = "/Resources/behaviac/exported";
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

	public void _0024CE(string _1, List<property_t> _1)
	{
		if (this.m__0024ZE != null)
		{
			this.m__0024ZE(_1, _1);
		}
	}

	[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "MessageBox")]
	private static extern int _0024dE(int _1, string _1, string _1, int _1);

	public void _0024DE(string _1, string _1)
	{
		if (_0024af != null)
		{
			_0024af(_1, _1);
			return;
		}
		_0024lE();
		Thread.Sleep(500);
	}

	public bool _0024eE()
	{
		if (_0024bf)
		{
			return true;
		}
		_0024bf = true;
		ComparerRegister._0024gc();
		ComputerRegister._0024jc();
		Instance._0024fE();
		Config._0024AE();
		if (string.IsNullOrEmpty(FilePath))
		{
			Debug._0024TC("No FilePath file is specified!");
			return false;
		}
		this.m__0024XE = -1;
		if (Config.IsSocketing)
		{
			bool isSocketBlocking = Config.IsSocketBlocking;
			ushort socketPort = Config.SocketPort;
			SocketUtils._0024cd(isSocketBlocking, socketPort);
		}
		return true;
	}

	public void _0024EE()
	{
		if (Config.IsSocketing)
		{
			SocketUtils._0024Cd();
		}
		_0024RE();
		ComparerRegister._0024Gc();
		ComputerRegister._0024Jc();
		_0024FE();
		Context._0024ib(-1);
		LogManager.Instance._0024aB();
		_0024bf = false;
	}

	internal void _0024fE()
	{
		if (!_0024Af)
		{
			_0024Af = true;
			AgentMeta._0024EB();
		}
	}

	private void _0024FE()
	{
		_0024XE();
		AgentMeta._0024fB();
		_0024Af = false;
	}

	public void _0024gE()
	{
		string arg = Environment.OSVersion.Platform.ToString();
		string text = $"[platform] {arg}\n";
		LogManager.Instance._0024Xb(text);
		text = string.Format("[workspace] {0} \"{1}\"\n", FileFormat switch
		{
			EFileFormat.EFF_cs => (object)"cs", 
			EFileFormat.EFF_bson => "bson.bytes", 
			_ => "xml", 
		}, "");
		LogManager.Instance._0024Xb(text);
	}

	private bool _0024GE(string _1, string _1, ref string _1)
	{
		try
		{
			byte[] array = _0024sE(_1, _1);
			if (array != null)
			{
				string text = Encoding.UTF8.GetString(array);
				SecurityParser securityParser = new SecurityParser();
				securityParser.LoadXml(text);
				SecurityElement securityElement = securityParser.ToXml();
				if (securityElement.Tag == "workspace")
				{
					_1 = securityElement.Attribute("path");
					return true;
				}
			}
		}
		catch (Exception ex)
		{
			Debug._0024TC($"Load Workspace {_1} Error : {ex.Message}");
		}
		return false;
	}

	public void _0024hE(bool _1)
	{
	}

	public bool _0024HE()
	{
		return false;
	}

	public void _0024iE()
	{
	}

	private void _0024IE(string[] _1)
	{
		BreakpointInfo_t breakpointInfo_t = new BreakpointInfo_t();
		bool flag = false;
		bool flag2 = false;
		if (_1[1] == "add")
		{
			flag = true;
		}
		else if (_1[1] == "remove")
		{
			flag2 = true;
		}
		breakpointInfo_t.btname = _1[2];
		if (!(_1[3] == "all"))
		{
			if (_1[3] == "success")
			{
				breakpointInfo_t.action_result = EActionResult.EAR_success;
			}
			else if (_1[3] == "failure")
			{
				breakpointInfo_t.action_result = EActionResult.EAR_failure;
			}
		}
		int num = _1[4].IndexOf("Hit=");
		if (num != -1)
		{
			num = _1[4].IndexOf('=');
			int num2 = -1;
			int num3 = _1[4].IndexOf('\n');
			num2 = ((num3 == -1) ? (_1[4].Length - num - 1) : (num3 - num - 1));
			string s = _1[4].Substring(num + 1, num2);
			breakpointInfo_t.hit_config = ushort.Parse(s);
		}
		uint key = Utils._0024fC(breakpointInfo_t.btname);
		if (flag)
		{
			_0024Bf.set_Item(key, breakpointInfo_t);
		}
		else if (flag2)
		{
			_0024Bf.Remove(key);
		}
	}

	private void _0024jE(string[] _1)
	{
		if (_1[1] == "true")
		{
			Config.IsProfiling = true;
		}
		else if (_1[1] == "false")
		{
			Config.IsProfiling = false;
		}
	}

	private void _0024JE(string[] _1)
	{
	}

	private void _0024kE(string[] _1)
	{
	}

	protected void _0024KE()
	{
	}

	protected void _0024lE()
	{
	}

	protected bool _0024LE()
	{
		return false;
	}

	public void _0024mE()
	{
		_0024KE();
		_0024LE();
		if (Config.IsHotReload)
		{
			_0024iE();
		}
	}

	public void _0024ME()
	{
		_0024mE();
		if (_0024Cf)
		{
			Context._0024lb(-1);
		}
	}

	public void _0024nE()
	{
		Context._0024Mb(-1);
	}

	public bool _0024NE(Agent _1, BehaviorNode _1, string _1, EActionResult _1)
	{
		return false;
	}

	public bool _0024oE(string _1)
	{
		return false;
	}

	public int _0024OE(string _1)
	{
		lock (_0024cf)
		{
			int num = 1;
			CStringID key = new CStringID(_1);
			if (!_0024cf.ContainsKey(key))
			{
				_0024cf.set_Item(key, num);
			}
			else
			{
				num = _0024cf.get_Item(key);
				num++;
				_0024cf.set_Item(key, num);
			}
			return num;
		}
	}

	public int _0024pE(string _1)
	{
		lock (_0024cf)
		{
			int result = 0;
			CStringID key = new CStringID(_1);
			if (_0024cf.ContainsKey(key))
			{
				result = _0024cf.get_Item(key);
			}
			return result;
		}
	}

	public void _0024QE(string _1, Agent _1)
	{
	}

	public void _0024rE(string _1)
	{
		if (_0024a.ContainsKey(_1))
		{
			_0024a.Remove(_1);
		}
	}

	public void _0024RE()
	{
		_0024a.Clear();
		_0024A.Clear();
	}

	public byte[] _0024sE(string _1, string _1)
	{
		return FileManager.Instance._0024Jyc(_1, _1);
	}

	public void _0024SE(string _1, string _1, byte[] _1)
	{
		FileManager.Instance._0024kyc(_1, _1, _1);
	}

	private string _0024tE(string _1)
	{
		_1 = _1.Replace("/", "_");
		_1 = _1.Replace("-", "_");
		return _1;
	}

	public bool _0024TE(string _1, bool _1)
	{
		_0024eE();
		BehaviorTree behaviorTree = null;
		if (_0024a.ContainsKey(_1))
		{
			if (!_1)
			{
				return true;
			}
			behaviorTree = _0024a.get_Item(_1);
		}
		string text = Path.Combine(FilePath, _1);
		text = text.Replace('\\', '/');
		string _2 = "";
		EFileFormat _3 = FileFormat;
		_0024uE(text, ref _2, ref _3);
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		if (behaviorTree == null)
		{
			flag3 = true;
			behaviorTree = new BehaviorTree();
			_0024a.set_Item(_1, behaviorTree);
		}
		switch (_3)
		{
		case EFileFormat.EFF_xml:
		case EFileFormat.EFF_bson:
		{
			byte[] array = _0024sE(text, _2);
			if (array != null)
			{
				if (!flag3)
				{
					flag2 = true;
					behaviorTree._0024sd();
				}
				flag = ((_3 != EFileFormat.EFF_xml) ? behaviorTree._0024HD(array) : behaviorTree._0024hD(array));
				_0024SE(text, _2, array);
			}
			else
			{
				Debug._0024TC($"'{text}' doesn't exist!, Please set Workspace.FilePath");
			}
			break;
		}
		case EFileFormat.EFF_cs:
			if (!flag3)
			{
				flag2 = true;
				behaviorTree._0024sd();
			}
			try
			{
				MethodInfo methodInfo = null;
				if (_0024A.ContainsKey(_1))
				{
					methodInfo = _0024A.get_Item(_1);
				}
				else
				{
					Type type = Utils._0024hC("behaviac.bt_" + _0024tE(_1));
					if (type != null)
					{
						methodInfo = type.GetMethod("build_behavior_tree", BindingFlags.Static | BindingFlags.Public);
						if (methodInfo != null)
						{
							_0024A.set_Item(_1, methodInfo);
						}
					}
				}
				if (methodInfo != null)
				{
					object[] parameters = new object[1] { behaviorTree };
					flag = (bool)methodInfo.Invoke(null, parameters);
				}
				else
				{
					Debug._0024TC("The generated_behaviors.cs file should be added into the app.");
				}
			}
			catch (Exception ex)
			{
				Debug._0024TC($"The behavior {_1} failed to be loaded : {ex.Message}");
			}
			break;
		}
		if (flag)
		{
			if (flag3)
			{
			}
		}
		else
		{
			if (flag3)
			{
				_0024a.Remove(_1);
			}
			else if (flag2)
			{
				_0024a.Remove(_1);
			}
			Debug._0024TC($"{text}.{_3} is not loaded!");
		}
		return flag;
	}

	public void _0024uE(string _1, ref string _1, ref EFileFormat _1)
	{
		if (_1 == EFileFormat.EFF_default)
		{
			_1 = ".xml";
			if (FileManager.Instance._0024lyc(_1, _1))
			{
				_1 = EFileFormat.EFF_xml;
				return;
			}
			_1 = ".bson";
			if (FileManager.Instance._0024lyc(_1, _1))
			{
				_1 = EFileFormat.EFF_bson;
			}
			else
			{
				_1 = EFileFormat.EFF_cs;
			}
		}
		else if (_1 == EFileFormat.EFF_xml || _1 == EFileFormat.EFF_cs)
		{
			_1 = ".xml";
		}
		else if (_1 == EFileFormat.EFF_bson)
		{
			_1 = ".bson";
		}
	}

	public bool _0024UE(string _1)
	{
		return _0024TE(_1, _1: false);
	}

	public BehaviorTree _0024vE(string _1)
	{
		if (_0024a.ContainsKey(_1))
		{
			return _0024a.get_Item(_1);
		}
		if (_0024TE(_1, _1: true))
		{
			return _0024a.get_Item(_1);
		}
		return null;
	}

	public bool _0024VE(string _1)
	{
		if (_1.get_Chars(0) == '.' && (_1.get_Chars(1) == '/' || _1.get_Chars(1) == '\\'))
		{
			return false;
		}
		if (_1.get_Chars(0) == '/' || _1.get_Chars(0) == '\\')
		{
			return false;
		}
		return true;
	}

	public BehaviorTreeTask _0024wE(string _1)
	{
		BehaviorTree behaviorTree = null;
		if (_0024a.ContainsKey(_1))
		{
			behaviorTree = _0024a.get_Item(_1);
		}
		else if (_0024UE(_1))
		{
			behaviorTree = _0024a.get_Item(_1);
		}
		if (behaviorTree != null)
		{
			return behaviorTree._0024pd() as BehaviorTreeTask;
		}
		return null;
	}

	public void _0024WE(BehaviorTreeTask _1, Agent _1)
	{
		if (_1 != null)
		{
			BehaviorTask._0024jD(_1);
		}
	}

	public Dictionary<string, BehaviorTree> _0024xE()
	{
		return _0024df;
	}

	private void _0024XE()
	{
		_0024Ef.Clear();
	}

	public BehaviorNode _0024yE(string _1)
	{
		Type type = null;
		if (_0024Ef.ContainsKey(_1))
		{
			type = _0024Ef.get_Item(_1);
		}
		else
		{
			string name = "behaviac." + _1.Replace("::", ".");
			type = _0024b.GetType(name, throwOnError: false);
			if (type == null)
			{
				type = _0024b.GetType(_1, throwOnError: false);
			}
			if (type != null)
			{
				_0024Ef.set_Item(_1, type);
			}
		}
		if (type != null)
		{
			return Activator.CreateInstance(type) as BehaviorNode;
		}
		return null;
	}

	public bool _0024zE(string _1, bool _1)
	{
		Debug._0024tC("deprecated, please remove calling of ExportMetas");
		return false;
	}

	public bool _0024ZE(string _1)
	{
		return _0024zE(_1, _1: false);
	}
}

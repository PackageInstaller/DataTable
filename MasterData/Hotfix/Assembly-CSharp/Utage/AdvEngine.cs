using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Utage;

[RequireComponent(typeof(AdvSaveManager))]
[RequireComponent(typeof(DontDestoryOnLoad))]
[RequireComponent(typeof(AdvConfig))]
[AddComponentMenu("Utage/ADV/AdvEngine")]
[RequireComponent(typeof(AdvScenarioPlayer))]
[RequireComponent(typeof(AdvPage))]
[RequireComponent(typeof(AdvMessageWindowManager))]
[RequireComponent(typeof(AdvSelectionManager))]
[RequireComponent(typeof(AdvSystemSaveData))]
[RequireComponent(typeof(AdvDataManager))]
[RequireComponent(typeof(AdvBacklogManager))]
public class AdvEngine : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CCoBootFromExportData_003Ed__102 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AdvEngine _003C_003E4__this;

		public AdvImportScenarios scenarios;

		public string resourceDir;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CCoBootFromExportData_003Ed__102(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			AdvEngine advEngine = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				advEngine.ClearSub(isStopSound: false);
				advEngine.isStarted = true;
				advEngine.isWaitBootLoading = true;
				advEngine.onPreInit.Invoke();
				goto IL_0066;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0066;
			case 2:
				_003C_003E1__state = -1;
				advEngine.DataManager.SettingDataManager.ImportedScenarios = scenarios;
				_003C_003E2__current = advEngine.CoBootInit(resourceDir);
				_003C_003E1__state = 3;
				return true;
			case 3:
				{
					_003C_003E1__state = -1;
					advEngine.isWaitBootLoading = false;
					return false;
				}
				IL_0066:
				if (!AssetFileManager.IsInitialized())
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass103_0
	{
		public string chapterAssetName;

		public _003C_003Ec__DisplayClass103_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal bool _003CExitsChapter_003Eb__0(AdvChapterData x)
		{
			return x.name == chapterAssetName;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass104_0
	{
		public string scenarioName;

		public Func<AdvImportScenarioSheet, bool> _003C_003E9__2;

		public Func<AdvImportBook, bool> _003C_003E9__1;

		public _003C_003Ec__DisplayClass104_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal bool _003CExitsScenario_003Eb__0(AdvChapterData c)
		{
			return c.DataList.Any((AdvImportBook d) => d.ImportGridList.Any((AdvImportScenarioSheet g) => g.Name.Contains(scenarioName)));
		}

		internal bool _003CExitsScenario_003Eb__1(AdvImportBook d)
		{
			return d.ImportGridList.Any((AdvImportScenarioSheet g) => g.Name.Contains(scenarioName));
		}

		internal bool _003CExitsScenario_003Eb__2(AdvImportScenarioSheet g)
		{
			return g.Name.Contains(scenarioName);
		}
	}

	[CompilerGenerated]
	private sealed class _003CLoadChapterAsync_003Ed__105 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string url;

		public AdvEngine _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CLoadChapterAsync_003Ed__105(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			AdvEngine advEngine = _003C_003E4__this;
			if (num != 0)
			{
				return false;
			}
			_003C_003E1__state = -1;
			AdvChapterData advChapterData = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AdvChapterData>(url);
			if (advChapterData == null)
			{
				UnityEngine.Debug.LogError(url + " is  not scenario file");
				return false;
			}
			if (advEngine.DataManager.SettingDataManager.ImportedScenarios == null)
			{
				advEngine.DataManager.SettingDataManager.ImportedScenarios = new AdvImportScenarios();
			}
			if (advEngine.DataManager.SettingDataManager.ImportedScenarios.TryAddChapter(advChapterData))
			{
				advEngine.DataManager.BootInitChapter(advChapterData);
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003CCoBootInit_003Ed__114 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AdvEngine _003C_003E4__this;

		public string rootDirResource;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 3.9127633E-23f;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 3.9127633E-23f;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CCoBootInit_003Ed__114(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			AdvEngine advEngine = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				advEngine.BootInitCustomCommand();
				advEngine.DataManager.BootInit(rootDirResource);
				advEngine.GraphicManager.BootInit(advEngine, advEngine.DataManager.SettingDataManager.LayerSetting);
				advEngine.Param.InitDefaultAll(advEngine.DataManager.SettingDataManager.DefaultParam);
				advEngine.InitCallback = true;
				AdvGraphicInfo.CallbackExpression = advEngine.Param.CalcExpressionBoolean;
				TextParser.CallbackCalcExpression = (Func<string, object>)Delegate.Combine(TextParser.CallbackCalcExpression, new Func<string, object>(advEngine.Param.CalcExpressionNotSetParam));
				iTweenData.CallbackGetValue = (Func<string, object>)Delegate.Combine(iTweenData.CallbackGetValue, new Func<string, object>(advEngine.Param.GetParameter));
				LanguageManagerBase.Instance.OnChangeLanugage = advEngine.ChangeLanguage;
				advEngine.SystemSaveData.Init(advEngine);
				advEngine.SaveManager.Init();
				advEngine.AutoChangeLanguageOnBoot();
				if (advEngine.bootAsync)
				{
					_003C_003E2__current = advEngine.StartCoroutine(advEngine.DataManager.CoBootInitScenariodData());
					_003C_003E1__state = 1;
					return true;
				}
				advEngine.DataManager.BootInitScenariodData();
				advEngine.DataManager.StartBackGroundDownloadResource();
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003CCoStartGameSub_003Ed__125 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AdvEngine _003C_003E4__this;

		public string scenarioLabel;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0003: Unknown opcode: 0xAA*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0003: Unknown opcode: 0xAA*/;
			}
		}

		[DebuggerHidden]
		public _003CCoStartGameSub_003Ed__125(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			AdvEngine advEngine = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (advEngine.IsWaitBootLoading)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			advEngine.Param.InitDefaultNormal(advEngine.DataManager.SettingDataManager.DefaultParam);
			advEngine.ClearOnStart();
			advEngine.StartScenario(scenarioLabel, 0);
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003CCoStartScenario_003Ed__131 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AdvEngine _003C_003E4__this;

		public string label;

		public int page;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				return (object)/*Error near IL_0003: Stack underflow*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				return (object)/*Error near IL_0003: Stack underflow*/;
			}
		}

		[DebuggerHidden]
		public _003CCoStartScenario_003Ed__131(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			AdvEngine advEngine = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				goto IL_0046;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0046;
			case 2:
				_003C_003E1__state = -1;
				goto IL_0067;
			case 3:
				{
					_003C_003E1__state = -1;
					break;
				}
				IL_0046:
				if (advEngine.IsWaitBootLoading)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_0067;
				IL_0067:
				if (advEngine.GraphicManager.IsLoading)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				break;
			}
			if (advEngine.SoundManager.IsLoading)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 3;
				return true;
			}
			if (advEngine.UiManager != null)
			{
				advEngine.UiManager.Open();
			}
			if (label.Length > 1 && label.get_Chars(0) == '*')
			{
				label = label.Substring(1);
			}
			advEngine.ScenarioPlayer.StartScenario(label, page);
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003CCoStartSaveData_003Ed__132 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AdvEngine _003C_003E4__this;

		public AdvSaveData saveData;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CCoStartSaveData_003Ed__132(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			AdvEngine advEngine = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				goto IL_004a;
			case 1:
				_003C_003E1__state = -1;
				goto IL_004a;
			case 2:
				_003C_003E1__state = -1;
				goto IL_006b;
			case 3:
				_003C_003E1__state = -1;
				goto IL_0091;
			case 4:
				{
					_003C_003E1__state = -1;
					return false;
				}
				IL_004a:
				if (advEngine.IsWaitBootLoading)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_006b;
				IL_006b:
				if (advEngine.GraphicManager.IsLoading)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				goto IL_0091;
				IL_0091:
				if (advEngine.SoundManager.IsLoading)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 3;
					return true;
				}
				if (advEngine.UiManager != null)
				{
					advEngine.UiManager.Open();
				}
				_003C_003E2__current = advEngine.ScenarioPlayer.CoStartSaveData(saveData);
				_003C_003E1__state = 4;
				return true;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	public static readonly string NameStrForReplace = "{}";

	private string startScenarioLabel = "Start";

	private AdvDataManager dataManager;

	private AdvScenarioPlayer scenarioPlayer;

	private AdvPage page;

	private AdvSelectionManager selectionManager;

	private AdvMessageWindowManager messageWindowManager;

	private AdvBacklogManager backlogManager;

	private AdvConfig config;

	private AdvSystemSaveData systemSaveData;

	private AdvSaveManager saveManager;

	[SerializeField]
	private AdvGraphicManager graphicManager;

	[SerializeField]
	private AdvEffectManager effectManager;

	[SerializeField]
	private AdvUiManager uiManager;

	[SerializeField]
	[FormerlySerializedAs("soundManger")]
	private SoundManager soundManager;

	[SerializeField]
	private CameraManager cameraManager;

	[SerializeField]
	private AdvTime time;

	private AdvParamManager param = new AdvParamManager();

	[SerializeField]
	private bool bootAsync;

	[SerializeField]
	private bool isStopSoundOnStart = true;

	[SerializeField]
	private bool isStopSoundOnEnd = true;

	[SerializeField]
	private bool isStopVoiceOnSoundStop = true;

	[SerializeField]
	private string languageKeyOfParam = "";

	[SerializeField]
	private string voiceLanguageKeyOfParam = "";

	private List<AdvCustomCommandManager> customCommandManagerList;

	public UnityEvent onPreInit;

	[SerializeField]
	private OpenDialogEvent onOpenDialog;

	[SerializeField]
	private AdvEvent onPageTextChange = new AdvEvent();

	public AdvEvent OnClear;

	[SerializeField]
	public AdvEvent onChangeLanguage = new AdvEvent();

	private bool isWaitBootLoading = true;

	private bool isStarted;

	private bool isSceneGallery;

	public string StartScenarioLabel
	{
		get
		{
			return startScenarioLabel;
		}
		set
		{
			startScenarioLabel = value;
		}
	}

	public AdvDataManager DataManager => LHNGKALMHLN.MCJFCCOOKJM(this, ref dataManager);

	public AdvScenarioPlayer ScenarioPlayer => LHNGKALMHLN.MCJFCCOOKJM(this, ref scenarioPlayer);

	public AdvPage Page => LHNGKALMHLN.MCJFCCOOKJM(this, ref page);

	public AdvSelectionManager SelectionManager => LHNGKALMHLN.MCJFCCOOKJM(this, ref selectionManager);

	public AdvMessageWindowManager MessageWindowManager => LHNGKALMHLN.EDMFCKNEDOJ(this, ref messageWindowManager);

	public AdvBacklogManager BacklogManager => LHNGKALMHLN.MCJFCCOOKJM(this, ref backlogManager);

	public AdvConfig Config => LHNGKALMHLN.MCJFCCOOKJM(this, ref config);

	public AdvSystemSaveData SystemSaveData => LHNGKALMHLN.MCJFCCOOKJM(this, ref systemSaveData);

	public AdvSaveManager SaveManager => LHNGKALMHLN.MCJFCCOOKJM(this, ref saveManager);

	public AdvGraphicManager GraphicManager
	{
		get
		{
			if (graphicManager == null)
			{
				graphicManager = LHNGKALMHLN.KJELOIAGBGA<AdvGraphicManager>(transform);
				graphicManager.transform.localPosition = new Vector3(0f, 0f, 20f);
			}
			return graphicManager;
		}
	}

	public AdvEffectManager EffectManager
	{
		get
		{
			if (effectManager == null)
			{
				effectManager = LHNGKALMHLN.KJELOIAGBGA<AdvEffectManager>(transform);
			}
			return effectManager;
		}
	}

	public AdvUiManager UiManager => LHNGKALMHLN.ENMIJANAJOB(this, ref uiManager);

	public SoundManager SoundManager => LHNGKALMHLN.ENMIJANAJOB(this, ref soundManager);

	public CameraManager CameraManager => LHNGKALMHLN.ENMIJANAJOB(this, ref cameraManager);

	public AdvTime Time => LHNGKALMHLN.EDMFCKNEDOJ(this, ref time);

	public AdvParamManager Param => param;

	public string LanguageKeyOfParam => languageKeyOfParam;

	public string VoiceLanguageKeyOfParam => voiceLanguageKeyOfParam;

	public List<AdvCustomCommandManager> CustomCommandManagerList
	{
		get
		{
			if (customCommandManagerList == null)
			{
				customCommandManagerList = new List<AdvCustomCommandManager>();
				GetComponentsInChildren(includeInactive: true, customCommandManagerList);
			}
			return customCommandManagerList;
		}
	}

	public OpenDialogEvent OnOpenDialog
	{
		get
		{
			if (onOpenDialog.GetPersistentEventCount() == 0 && SystemUi.GetInstance() != null)
			{
				onOpenDialog.AddListener(SystemUi.GetInstance().OpenDialog);
			}
			return onOpenDialog;
		}
		set
		{
			onOpenDialog = value;
		}
	}

	public AdvEvent OnPageTextChange => onPageTextChange;

	public AdvEvent OnChangeLanguage => onChangeLanguage;

	public bool IsWaitBootLoading => isWaitBootLoading;

	public bool IsStarted => isStarted;

	public bool IsSceneGallery => isSceneGallery;

	public bool IsLoading
	{
		get
		{
			if (IsWaitBootLoading)
			{
				return true;
			}
			if (GraphicManager.IsLoading)
			{
				return true;
			}
			return ScenarioPlayer.IsLoading;
		}
	}

	public bool IsEndScenario
	{
		get
		{
			if (ScenarioPlayer == null)
			{
				return false;
			}
			if (IsLoading)
			{
				return false;
			}
			return ScenarioPlayer.IsEndScenario;
		}
	}

	public bool IsPausingScenario => ScenarioPlayer.IsPausing;

	public bool IsEndOrPauseScenario
	{
		get
		{
			if (!IsEndScenario)
			{
				return IsPausingScenario;
			}
			return true;
		}
	}

	private bool InitCallback { get; set; }

	public void RenewDataManager()
	{
		UnityEngine.Object.Destroy(dataManager);
		dataManager = null;
		gameObject.AddComponent<AdvDataManager>();
	}

	private void OnDestroy()
	{
		if (InitCallback)
		{
			AdvGraphicInfo.CallbackExpression = null;
			TextParser.CallbackCalcExpression = (Func<string, object>)Delegate.Remove(TextParser.CallbackCalcExpression, new Func<string, object>(Param.CalcExpressionNotSetParam));
			iTweenData.CallbackGetValue = (Func<string, object>)Delegate.Remove(iTweenData.CallbackGetValue, new Func<string, object>(Param.GetParameter));
			LanguageManagerBase.Instance.OnChangeLanugage = null;
		}
	}

	public void BootFromExportData(AdvImportScenarios scenarios, string resourceDir)
	{
		gameObject.SetActive(value: true);
		StopAllCoroutines();
		StartCoroutine(CoBootFromExportData(scenarios, resourceDir));
	}

	[IteratorStateMachine(typeof(_003CCoBootFromExportData_003Ed__102))]
	private IEnumerator CoBootFromExportData(AdvImportScenarios scenarios, string resourceDir)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoBootFromExportData_003Ed__102(0)
		{
			_003C_003E4__this = this,
			scenarios = scenarios,
			resourceDir = resourceDir
		};
	}

	public bool ExitsChapter(string url)
	{
		_003C_003Ec__DisplayClass103_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass103_0();
		CS_0024_003C_003E8__locals2.chapterAssetName = FilePathUtil.GetFileNameWithoutExtension(url);
		return DataManager.SettingDataManager.ImportedScenarios.Chapters.Exists((AdvChapterData x) => x.name == CS_0024_003C_003E8__locals2.chapterAssetName);
	}

	public bool ExitsScenario(string scenarioName)
	{
		_003C_003Ec__DisplayClass104_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass104_0();
		CS_0024_003C_003E8__locals2.scenarioName = scenarioName;
		return DataManager.SettingDataManager.ImportedScenarios.Chapters.Exists((AdvChapterData c) => c.DataList.Any((AdvImportBook d) => d.ImportGridList.Any((AdvImportScenarioSheet g) => g.Name.Contains(CS_0024_003C_003E8__locals2.scenarioName))));
	}

	[IteratorStateMachine(typeof(_003CLoadChapterAsync_003Ed__105))]
	public IEnumerator LoadChapterAsync(string url)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CLoadChapterAsync_003Ed__105(0)
		{
			_003C_003E4__this = this,
			url = url
		};
	}

	private void AutoChangeLanguageOnBoot()
	{
		string text = (string.IsNullOrEmpty(LanguageKeyOfParam) ? "" : Param.GetParameterString(LanguageKeyOfParam));
		string text2 = (string.IsNullOrEmpty(VoiceLanguageKeyOfParam) ? "" : Param.GetParameterString(VoiceLanguageKeyOfParam));
		if (!string.IsNullOrEmpty(text))
		{
			LanguageManagerBase.Instance.CurrentLanguage = text;
		}
		else if (!string.IsNullOrEmpty(LanguageKeyOfParam))
		{
			Param.SetParameterString(LanguageKeyOfParam, LanguageManagerBase.Instance.CurrentLanguage);
		}
		if (!string.IsNullOrEmpty(text2))
		{
			LanguageManagerBase.Instance.VoiceLanguage = text2;
		}
	}

	private void ChangeLanguage()
	{
		if (!string.IsNullOrEmpty(LanguageKeyOfParam))
		{
			Param.SetParameterString(LanguageKeyOfParam, LanguageManagerBase.Instance.CurrentLanguage);
		}
		if (!string.IsNullOrEmpty(VoiceLanguageKeyOfParam))
		{
			Param.SetParameterString(VoiceLanguageKeyOfParam, LanguageManagerBase.Instance.VoiceLanguage);
		}
		Page.OnChangeLanguage();
		OnChangeLanguage.Invoke(this);
		ForEachCommand((AdvCommand x) =>
		{
			x.OnChangeLanguage(this);
		});
	}

	private void ForEachCommand(Action<AdvCommand> action)
	{
		foreach (KeyValuePair<string, AdvScenarioData> item in DataManager.ScenarioDataTbl)
		{
			foreach (KeyValuePair<string, AdvScenarioLabelData> scenarioLabel in item.Value.ScenarioLabels)
			{
				foreach (AdvScenarioPageData pageData in scenarioLabel.Value.PageDataList)
				{
					foreach (AdvCommand command in pageData.CommandList)
					{
						action(command);
					}
				}
			}
		}
	}

	public void ClearOnStart()
	{
		ClearSub(isStopSoundOnStart);
	}

	public void ClearOnEnd()
	{
		ClearSub(isStopSoundOnEnd);
	}

	private void ClearOnLaod()
	{
		ClearSub(isStopSound: true);
	}

	private void ClearSub(bool isStopSound)
	{
		Page.Clear();
		SelectionManager.Clear();
		BacklogManager.Clear();
		GraphicManager.Clear();
		GraphicManager.gameObject.SetActive(value: true);
		if (UiManager != null)
		{
			UiManager.Close();
		}
		ClearCustomCommand();
		ScenarioPlayer.Clear();
		if (isStopSound && SoundManager != null)
		{
			SoundManager.StopBgm();
			SoundManager.StopAmbience();
			SoundManager.StopAllLoop();
			SoundManager.StopSeAll(0f, 0f);
			if (isStopVoiceOnSoundStop)
			{
				SoundManager.StopVoice();
			}
		}
		if (MessageWindowManager == null)
		{
			UnityEngine.Debug.LogError("MessageWindowManager is Missing");
		}
		CameraManager.OnClear();
		SaveManager.GetSaveIoListCreateIfMissing(this).ForEach((IBinaryIO x) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF0*/;
		});
		SaveManager.CustomSaveDataIOList.ForEach((IBinaryIO x) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF0*/;
		});
		OnClear.Invoke(this);
	}

	public void EndScenario()
	{
		ScenarioPlayer.EndScenario();
		if (Config.ForceAutoBrPage)
		{
			Config.ForceAutoBrPage = false;
		}
	}

	[IteratorStateMachine(typeof(_003CCoBootInit_003Ed__114))]
	private IEnumerator CoBootInit(string rootDirResource)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoBootInit_003Ed__114(0)
		{
			_003C_003E4__this = this,
			rootDirResource = rootDirResource
		};
	}

	public void BootInitCustomCommand()
	{
		AdvCommandParser.OnCreateCustomCommandFromID = null;
		foreach (AdvCustomCommandManager customCommandManager in CustomCommandManagerList)
		{
			customCommandManager.OnBootInit();
		}
	}

	public void ClearCustomCommand()
	{
		foreach (AdvCustomCommandManager customCommandManager in CustomCommandManagerList)
		{
			customCommandManager.OnClear();
		}
	}

	public void WriteSystemData()
	{
		systemSaveData.Write();
	}

	public void WriteSaveData(AdvSaveData saveData)
	{
		SaveManager.WriteSaveData(this, saveData);
	}

	private void LoadSaveData(AdvSaveData saveData)
	{
		ClearOnLaod();
		StartCoroutine(CoStartSaveData(saveData));
	}

	public void QuickSave()
	{
		WriteSaveData(SaveManager.QuickSaveData);
	}

	public bool QuickLoad()
	{
		if (SaveManager.ReadQuickSaveData())
		{
			LoadSaveData(SaveManager.QuickSaveData);
			return true;
		}
		return false;
	}

	public void StartGame()
	{
		StartGame(StartScenarioLabel);
	}

	public void StartGame(string scenarioLabel)
	{
		isSceneGallery = false;
		StartGameSub(scenarioLabel);
	}

	private void StartGameSub(string scenarioLabel)
	{
		StartCoroutine(CoStartGameSub(scenarioLabel));
	}

	[IteratorStateMachine(typeof(_003CCoStartGameSub_003Ed__125))]
	private IEnumerator CoStartGameSub(string scenarioLabel)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoStartGameSub_003Ed__125(0)
		{
			_003C_003E4__this = this,
			scenarioLabel = scenarioLabel
		};
	}

	public void OpenLoadGame(AdvSaveData saveData)
	{
		isSceneGallery = false;
		LoadSaveData(saveData);
	}

	public void StartSceneGallery(string label)
	{
		isSceneGallery = true;
		StartGameSub(label);
	}

	public bool ResumeScenario()
	{
		if (!ScenarioPlayer.IsPausing)
		{
			return false;
		}
		ScenarioPlayer.Resume();
		return true;
	}

	public void JumpScenario(string label)
	{
		if (Config.ForceAutoBrPage)
		{
			Config.ForceAutoBrPage = false;
		}
		if (ScenarioPlayer.MainThread.IsPlaying)
		{
			if (ScenarioPlayer.IsPausing)
			{
				ScenarioPlayer.Resume();
			}
			ScenarioPlayer.MainThread.JumpManager.RegistoreLabel(label);
		}
		else
		{
			StartScenario(label, 0);
		}
	}

	public void StartScenario(string label, int page)
	{
		if (!ScenarioPlayer.MainThread.IsPlaying)
		{
			StartCoroutine(CoStartScenario(label, page));
		}
	}

	[IteratorStateMachine(typeof(_003CCoStartScenario_003Ed__131))]
	private IEnumerator CoStartScenario(string label, int page)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoStartScenario_003Ed__131(0)
		{
			_003C_003E4__this = this,
			label = label,
			page = page
		};
	}

	[IteratorStateMachine(typeof(_003CCoStartSaveData_003Ed__132))]
	private IEnumerator CoStartSaveData(AdvSaveData saveData)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoStartSaveData_003Ed__132(0)
		{
			_003C_003E4__this = this,
			saveData = saveData
		};
	}

	public HashSet<AssetFile> GetAllFileSet()
	{
		return DataManager.GetAllFileSet();
	}
}

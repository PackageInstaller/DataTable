using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/ADV/Internal/AdvScenarioThread")]
public class AdvScenarioThread : MonoBehaviour
{
	private class SubTreadSaveData
	{
		public string threadName;

		public SubTreadSaveData()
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
	}

	[CompilerGenerated]
	private sealed class _003CCoStartScenario_003Ed__62 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AdvScenarioThread _003C_003E4__this;

		public string label;

		public int page;

		public AdvCommand returnToCommand;

		public bool skipPageHeaer;

		private AdvScenarioLabelData _003CcurrentLabelData_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0006: Stack underflow*/ > checked((nint)(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/)))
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
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0006: Stack underflow*/ > checked((nint)(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/)))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CCoStartScenario_003Ed__62(int _003C_003E1__state)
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
			AdvScenarioThread advScenarioThread = _003C_003E4__this;
			AdvScenarioPageData pageData;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				advScenarioThread.IsPlaying = true;
				advScenarioThread.SkipPageHeaerOnSave = false;
				if (advScenarioThread.ScenarioPlayer.DebugOutputLog)
				{
					UnityEngine.Debug.Log("Jump : " + label + " :" + page);
				}
				goto IL_0098;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0098;
			case 2:
				_003C_003E1__state = -1;
				goto IL_00c5;
			case 3:
				{
					_003C_003E1__state = -1;
					goto IL_01be;
				}
				IL_0098:
				if (advScenarioThread.Engine.IsLoading)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				advScenarioThread.IsLoading = true;
				goto IL_00c5;
				IL_028c:
				if (_003CcurrentLabelData_003E5__2 != null)
				{
					advScenarioThread.ScenarioPlayer.UpdateSceneGallery(_003CcurrentLabelData_003E5__2.ScenarioLabel, advScenarioThread.Engine);
					pageData = _003CcurrentLabelData_003E5__2.GetPageData(page);
					goto IL_0252;
				}
				advScenarioThread.OnEndThread();
				return false;
				IL_00c5:
				if (!advScenarioThread.Engine.DataManager.IsLoadEndScenarioLabel(label))
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				advScenarioThread.IsLoading = false;
				advScenarioThread.ResetOnJump();
				if (page < 0)
				{
					page = 0;
				}
				advScenarioThread.LoadSubThreadSaveData();
				_003CcurrentLabelData_003E5__2 = advScenarioThread.Engine.DataManager.FindScenarioLabelData(label);
				goto IL_028c;
				IL_0252:
				if (pageData != null)
				{
					advScenarioThread.UpdatePreLoadFiles(_003CcurrentLabelData_003E5__2.ScenarioLabel, page);
					if (advScenarioThread.IsMainThread)
					{
						advScenarioThread.Engine.Page.BeginPage(pageData);
					}
					Coroutine coroutine = advScenarioThread.StartCoroutine(advScenarioThread.CoStartPage(_003CcurrentLabelData_003E5__2, pageData, returnToCommand, skipPageHeaer));
					if (coroutine != null)
					{
						_003C_003E2__current = coroutine;
						_003C_003E1__state = 3;
						return true;
					}
					goto IL_01be;
				}
				advScenarioThread.IfManager.OldSaveDataStart = false;
				_003CcurrentLabelData_003E5__2 = advScenarioThread.Engine.DataManager.NextScenarioLabelData(_003CcurrentLabelData_003E5__2.ScenarioLabel);
				page = 0;
				goto IL_028c;
				IL_01be:
				advScenarioThread.currentCommand = null;
				returnToCommand = null;
				skipPageHeaer = false;
				if (advScenarioThread.IsMainThread)
				{
					advScenarioThread.Engine.Page.EndPage();
				}
				if (advScenarioThread.IsBreakCommand)
				{
					if (advScenarioThread.IsMainThread && advScenarioThread.ScenarioPlayer.IsReservedEndScenario)
					{
						advScenarioThread.ScenarioPlayer.EndScenario();
						return false;
					}
					if (advScenarioThread.JumpManager.IsReserved)
					{
						advScenarioThread.JumpToReserved();
						return false;
					}
					advScenarioThread.OnEndThread();
					return false;
				}
				pageData = _003CcurrentLabelData_003E5__2.GetPageData(++page);
				goto IL_0252;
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
	private sealed class _003CCoStartPage_003Ed__64 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AdvScenarioPageData pageData;

		public bool skipPageHeaer;

		public AdvCommand returnToCommand;

		public AdvScenarioThread _003C_003E4__this;

		public AdvScenarioLabelData labelData;

		private int _003Cindex_003E5__2;

		private AdvCommand _003Ccommand_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xC0*/;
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
				/*Error near IL_0002: Unknown opcode: 0xC0*/;
			}
		}

		[DebuggerHidden]
		public _003CCoStartPage_003Ed__64(int _003C_003E1__state)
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
			AdvScenarioThread advScenarioThread = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (pageData.CheckSkipByLocalize())
				{
					return false;
				}
				_003Cindex_003E5__2 = (skipPageHeaer ? pageData.IndexTextTopCommand : 0);
				_003Ccommand_003E5__3 = pageData.GetCommand(_003Cindex_003E5__2);
				if (returnToCommand != null)
				{
					while (_003Ccommand_003E5__3 != returnToCommand)
					{
						_003Ccommand_003E5__3 = pageData.GetCommand(++_003Cindex_003E5__2);
					}
				}
				if (advScenarioThread.IfManager.OldSaveDataStart)
				{
					_003Cindex_003E5__2 = pageData.GetIfSkipCommandIndex(_003Cindex_003E5__2);
					_003Ccommand_003E5__3 = pageData.GetCommand(_003Cindex_003E5__2);
				}
				if (advScenarioThread.EnableSaveOnPageTop() && pageData.EnableSave)
				{
					advScenarioThread.SkipPageHeaerOnSave = false;
					advScenarioThread.Engine.SaveManager.UpdateAutoSaveData(advScenarioThread.Engine);
				}
				advScenarioThread.CheckSystemDataWriteIfChanged();
				goto IL_04c3;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0261;
			case 2:
				_003C_003E1__state = -1;
				goto IL_033c;
			case 3:
				{
					_003C_003E1__state = -1;
					goto IL_0349;
				}
				IL_0349:
				_003Ccommand_003E5__3.CurrentTread = advScenarioThread;
				advScenarioThread.ScenarioPlayer.OnUpdatePreWaitingCommand.Invoke(_003Ccommand_003E5__3);
				if (_003Ccommand_003E5__3.Wait(advScenarioThread.Engine))
				{
					if (advScenarioThread.ScenarioPlayer.DebugOutputWaiting)
					{
						UnityEngine.Debug.Log("Wait..." + _003Ccommand_003E5__3.GetType());
					}
					advScenarioThread.ScenarioPlayer.OnUpdateWaitingCommand.Invoke(_003Ccommand_003E5__3);
					_003Ccommand_003E5__3.CurrentTread = null;
					_003C_003E2__current = null;
					_003C_003E1__state = 3;
					return true;
				}
				_003Ccommand_003E5__3.CurrentTread = advScenarioThread;
				if (advScenarioThread.ScenarioPlayer.DebugOutputCommandEnd)
				{
					UnityEngine.Debug.Log(string.Concat("End :", _003Ccommand_003E5__3.GetType(), " ", labelData.ScenarioLabel, ":", pageData.PageNo));
				}
				advScenarioThread.ScenarioPlayer.OnEndCommand.Invoke(_003Ccommand_003E5__3);
				_003Ccommand_003E5__3.CurrentTread = null;
				advScenarioThread.Engine.UiManager.IsInputTrig = false;
				advScenarioThread.Engine.UiManager.IsInputTrigCustom = false;
				if (advScenarioThread.IsBreakCommand)
				{
					return false;
				}
				_003Ccommand_003E5__3 = pageData.GetCommand(++_003Cindex_003E5__2);
				goto IL_04c3;
				IL_0261:
				if (!_003Ccommand_003E5__3.IsLoadEnd())
				{
					advScenarioThread.IsLoading = true;
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				advScenarioThread.IsLoading = false;
				_003Ccommand_003E5__3.CurrentTread = advScenarioThread;
				if (advScenarioThread.ScenarioPlayer.DebugOutputLog)
				{
					UnityEngine.Debug.Log(string.Concat("Command : ", _003Ccommand_003E5__3.GetType(), " ", labelData.ScenarioLabel, ":", pageData.PageNo));
				}
				advScenarioThread.ScenarioPlayer.OnBeginCommand.Invoke(_003Ccommand_003E5__3);
				_003Ccommand_003E5__3.DoCommand(advScenarioThread.Engine);
				_003Ccommand_003E5__3.Unload();
				_003Ccommand_003E5__3.CurrentTread = null;
				goto IL_033c;
				IL_04c3:
				while (true)
				{
					if (_003Ccommand_003E5__3 != null)
					{
						if (_003Ccommand_003E5__3.IsEntityType)
						{
							_003Ccommand_003E5__3 = AdvEntityData.CreateEntityCommand(_003Ccommand_003E5__3, advScenarioThread.Engine, pageData);
						}
						if (!advScenarioThread.IfManager.CheckSkip(_003Ccommand_003E5__3))
						{
							break;
						}
						if (advScenarioThread.ScenarioPlayer.DebugOutputLog)
						{
							UnityEngine.Debug.Log(string.Concat("Command If Skip: ", _003Ccommand_003E5__3.GetType(), " ", labelData.ScenarioLabel, ":", pageData.PageNo));
						}
						_003Ccommand_003E5__3 = pageData.GetCommand(++_003Cindex_003E5__2);
						continue;
					}
					return false;
				}
				advScenarioThread.currentCommand = _003Ccommand_003E5__3;
				_003Ccommand_003E5__3.Load();
				if (advScenarioThread.EnableSaveTextTop() && pageData.EnableSaveTextTop(_003Ccommand_003E5__3))
				{
					advScenarioThread.SkipPageHeaerOnSave = true;
					advScenarioThread.Engine.SaveManager.UpdateAutoSaveData(advScenarioThread.Engine);
					advScenarioThread.CheckSystemDataWriteIfChanged();
				}
				goto IL_0261;
				IL_033c:
				if (advScenarioThread.ScenarioPlayer.IsPausing)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				goto IL_0349;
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

	[SerializeField]
	[NotEditable]
	private string threadName;

	private AdvIfManager ifManager = new AdvIfManager();

	private AdvJumpManager jumpManager = new AdvJumpManager();

	private AdvWaitManager waitManager = new AdvWaitManager();

	private List<AdvScenarioThread> subThreadList = new List<AdvScenarioThread>();

	private HashSet<AssetFile> preloadFileSet = new HashSet<AssetFile>();

	private AdvCommand currentCommand;

	private List<SubTreadSaveData> loadedSaveData = new List<SubTreadSaveData>();

	private const int Version = 0;

	public string ThreadName => threadName;

	public bool IsMainThread { get; private set; }

	public bool IsLoading { get; private set; }

	public bool IsLoadingDeep
	{
		get
		{
			if (IsLoading)
			{
				return true;
			}
			foreach (AdvScenarioThread subThread in SubThreadList)
			{
				if (subThread.IsLoading)
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool IsPlaying { get; set; }

	internal AdvIfManager IfManager => ifManager;

	internal AdvJumpManager JumpManager => jumpManager;

	internal AdvWaitManager WaitManager => waitManager;

	internal AdvScenarioThread ParenetThread { get; private set; }

	private List<AdvScenarioThread> SubThreadList => subThreadList;

	public AdvCommand CurrentCommand => currentCommand;

	internal bool SkipPageHeaerOnSave { get; private set; }

	internal AdvScenarioPlayer ScenarioPlayer { get; private set; }

	internal AdvEngine Engine => ScenarioPlayer.Engine;

	private string WaitingThreadName { get; set; }

	private bool IsBreakCommand
	{
		get
		{
			if (IsPlaying && !JumpManager.IsReserved)
			{
				if (IsMainThread)
				{
					return ScenarioPlayer.IsReservedEndScenario;
				}
				return false;
			}
			return true;
		}
	}

	public bool IsCurrentCommand(AdvCommand command)
	{
		if (command != null)
		{
			return currentCommand == command;
		}
		return false;
	}

	internal bool IsWaitingSubTread(string subThreadName)
	{
		return WaitingThreadName == subThreadName;
	}

	internal void SetWaitingSubTread(string subThreadName, bool waiting)
	{
		WaitingThreadName = (waiting ? subThreadName : "");
	}

	internal void Init(AdvScenarioPlayer scenarioPlayer, string name, AdvScenarioThread parent)
	{
		ScenarioPlayer = scenarioPlayer;
		threadName = name;
		ParenetThread = parent;
		IsMainThread = parent == null;
	}

	private void OnDestroy()
	{
		ClearPreload();
		CleaSubTreadList();
		if ((bool)ParenetThread)
		{
			ParenetThread.SubThreadList.Remove(this);
		}
	}

	internal void Clear()
	{
		IsPlaying = false;
		WaitingThreadName = "";
		loadedSaveData.Clear();
		CleaSubTreadList();
		ResetOnJump();
		WaitManager.Clear();
		jumpManager.Clear();
		StopAllCoroutines();
	}

	internal void Cancel()
	{
		Clear();
		UnityEngine.Object.Destroy(this);
	}

	private void ResetOnJump()
	{
		IsLoading = false;
		jumpManager.ClearOnJump();
		ifManager.ResetOnJump();
		ClearPreload();
	}

	internal void StartScenario(string label, int page, bool skipPageHeaer)
	{
		StartCoroutine(CoStartScenario(label, page, null, skipPageHeaer));
	}

	[IteratorStateMachine(typeof(_003CCoStartScenario_003Ed__62))]
	private IEnumerator CoStartScenario(string label, int page, AdvCommand returnToCommand, bool skipPageHeaer)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoStartScenario_003Ed__62(0)
		{
			_003C_003E4__this = this,
			label = label,
			page = page,
			returnToCommand = returnToCommand,
			skipPageHeaer = skipPageHeaer
		};
	}

	private void OnEndThread()
	{
		IsPlaying = false;
		if (IsMainThread)
		{
			ScenarioPlayer.EndScenario();
		}
		else
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	[IteratorStateMachine(typeof(_003CCoStartPage_003Ed__64))]
	private IEnumerator CoStartPage(AdvScenarioLabelData labelData, AdvScenarioPageData pageData, AdvCommand returnToCommand, bool skipPageHeaer)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoStartPage_003Ed__64(0)
		{
			_003C_003E4__this = this,
			labelData = labelData,
			pageData = pageData,
			returnToCommand = returnToCommand,
			skipPageHeaer = skipPageHeaer
		};
	}

	private void CheckSystemDataWriteIfChanged()
	{
		if (Engine.Param.HasChangedSystemParam)
		{
			Engine.Param.HasChangedSystemParam = false;
			Engine.SystemSaveData.Write();
		}
	}

	internal bool EnableSaveOnPageTop()
	{
		if (!IsMainThread)
		{
			return false;
		}
		if (Engine.IsSceneGallery)
		{
			return false;
		}
		switch (Engine.SaveManager.Type)
		{
		case AdvSaveManager.SaveType.Default:
			return true;
		case AdvSaveManager.SaveType.SavePoint:
			if (Engine.Page.PageNo == 0)
			{
				return Engine.Page.CurrentData.ScenarioLabelData.IsSavePoint;
			}
			return false;
		default:
			return false;
		}
	}

	internal bool EnableSaveTextTop()
	{
		if (!IsMainThread)
		{
			return false;
		}
		if (Engine.IsSceneGallery)
		{
			return false;
		}
		if (WaitManager.IsWaiting)
		{
			return false;
		}
		_ = SubThreadList.Count;
		_ = 0;
		return false;
	}

	private void JumpToReserved()
	{
		StopAllCoroutines();
		if (JumpManager.SubRoutineReturnInfo != null)
		{
			SubRoutineInfo subRoutineReturnInfo = JumpManager.SubRoutineReturnInfo;
			StartCoroutine(CoStartScenario(subRoutineReturnInfo.ReturnLabel, subRoutineReturnInfo.ReturnPageNo, subRoutineReturnInfo.ReturnCommand, skipPageHeaer: false));
		}
		else
		{
			StartCoroutine(CoStartScenario(JumpManager.Label, 0, null, skipPageHeaer: false));
		}
	}

	internal void StartSubThread(string label)
	{
		AdvScenarioThread advScenarioThread = gameObject.AddComponent<AdvScenarioThread>();
		advScenarioThread.Init(ScenarioPlayer, label, this);
		SubThreadList.Add(advScenarioThread);
		advScenarioThread.StartScenario(label, 0, skipPageHeaer: false);
	}

	internal bool IsPlayingSubThread(string name)
	{
		foreach (AdvScenarioThread subThread in SubThreadList)
		{
			if ((bool)subThread && subThread.ThreadName == name)
			{
				return subThread.IsPlaying;
			}
		}
		return false;
	}

	internal void CleaSubTreadList()
	{
		foreach (AdvScenarioThread subThread in SubThreadList)
		{
			UnityEngine.Object.Destroy(subThread);
		}
		SubThreadList.Clear();
	}

	internal void CancelSubThread(string name)
	{
		foreach (AdvScenarioThread subThread in SubThreadList)
		{
			if ((bool)subThread && subThread.ThreadName == name)
			{
				subThread.Cancel();
			}
		}
	}

	private void ClearPreload()
	{
		foreach (AssetFile item in preloadFileSet)
		{
			item.Unuse(this);
		}
		preloadFileSet.Clear();
	}

	private void UpdatePreLoadFiles(string scenarioLabel, int page)
	{
		HashSet<AssetFile> hashSet = preloadFileSet;
		preloadFileSet = Engine.DataManager.MakePreloadFileList(scenarioLabel, page, ScenarioPlayer.MaxFilePreload, ScenarioPlayer.PreloadDeep);
		if (preloadFileSet == null)
		{
			preloadFileSet = new HashSet<AssetFile>();
		}
		foreach (AssetFile item in preloadFileSet)
		{
			AssetFileManager.Preload(item, this);
		}
		foreach (AssetFile item2 in hashSet)
		{
			if (!preloadFileSet.Contains(item2))
			{
				item2.Unuse(this);
			}
		}
	}

	private void LoadSubThreadSaveData()
	{
		if (!IsMainThread || loadedSaveData.Count <= 0)
		{
			return;
		}
		if (!Engine.SaveManager.RestartSubThread)
		{
			loadedSaveData.Clear();
			return;
		}
		foreach (SubTreadSaveData loadedSaveDatum in loadedSaveData)
		{
			StartSubThread(loadedSaveDatum.threadName);
		}
		loadedSaveData.Clear();
	}

	internal void Write(BinaryWriter writer)
	{
		writer.Write(0);
		writer.Write(subThreadList.Count);
		foreach (AdvScenarioThread subThread in subThreadList)
		{
			writer.Write(subThread.ThreadName);
		}
	}

	internal void Read(AdvEngine engine, BinaryReader reader)
	{
		loadedSaveData.Clear();
		int num = reader.ReadInt32();
		if (num == 0)
		{
			int num2 = reader.ReadInt32();
			for (int i = 0; i < num2; i++)
			{
				string text = reader.ReadString();
				loadedSaveData.Add(new SubTreadSaveData
				{
					threadName = text
				});
			}
		}
		else
		{
			UnityEngine.Debug.LogError(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.UnknownVersion, num));
		}
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}
}

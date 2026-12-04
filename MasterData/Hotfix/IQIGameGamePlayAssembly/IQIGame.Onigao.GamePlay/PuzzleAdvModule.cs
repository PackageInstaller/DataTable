using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using Lean.Touch;
using NetProtocol.Client;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class PuzzleAdvModule : Singleton<PuzzleAdvModule>, CNetPuzzle, INetClientModule
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShow_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PuzzleAdvModule _003C_003E4__this;

		public int cid;

		private int _003Cversion_003E5__2;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			PuzzleAdvModule puzzleAdvModule = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_005a;
				}
				UniTask<bool> task = default;
				if (puzzleAdvModule._showTcs == null && !puzzleAdvModule._isCompleting)
				{
					puzzleAdvModule._showTcs = AutoResetUniTaskCompletionSource<bool>.Create();
					task = puzzleAdvModule._showTcs.Task;
					_003Cversion_003E5__2 = ++puzzleAdvModule._lifecycleVersion;
					goto IL_005a;
				}
				result = false;
				goto end_IL_000e;
				IL_005a:
				bool result2;
				try
				{
					UniTask<bool>.Awaiter awaiter;
					if (num != 0)
					{
						puzzleAdvModule.InitializeShow(cid, _003Cversion_003E5__2).Forget();
						awaiter = task.GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					result2 = awaiter.GetResult();
				}
				finally
				{
					if (num < 0 && _003Cversion_003E5__2 == puzzleAdvModule._lifecycleVersion)
					{
						puzzleAdvModule._showTcs = null;
						puzzleAdvModule.Dispose();
					}
				}
				result = result2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetBlurRT_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<RenderTexture> _003C_003Et__builder;

		public PuzzleAdvModule _003C_003E4__this;

		private int _003Cversion_003E5__2;

		private UniTask<RenderTexture>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			PuzzleAdvModule puzzleAdvModule = _003C_003E4__this;
			RenderTexture blurRt;
			try
			{
				UniTask<RenderTexture>.Awaiter awaiter;
				if (num != 0)
				{
					if (puzzleAdvModule._blurDirty && puzzleAdvModule._blurUseCount == 0)
					{
						puzzleAdvModule.ClearBlurRT();
					}
					if (!(puzzleAdvModule._blurRt == null))
					{
						goto IL_00c5;
					}
					_003Cversion_003E5__2 = puzzleAdvModule._lifecycleVersion;
					awaiter = RenderBlurUtil.GetBlurTexAsyncReadBack("PuzzleAdvShared", includeUI: true, 4).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RenderTexture result = awaiter.GetResult();
				if (_003Cversion_003E5__2 != puzzleAdvModule._lifecycleVersion)
				{
					throw new OperationCanceledException();
				}
				puzzleAdvModule._blurRt = result;
				goto IL_00c5;
				IL_00c5:
				blurRt = puzzleAdvModule._blurRt;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(blurRt);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowManual_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UIPuzzleAdvManual> _003C_003Et__builder;

		public PuzzleAdvModule _003C_003E4__this;

		public PuzzleAdvParts parts;

		public string prefab;

		public int cid;

		private int _003Cversion_003E5__2;

		private PuzzleAdvContext _003CmanualContext_003E5__3;

		private int _003CrequestVersion_003E5__4;

		private UIPuzzleAdvManual _003Cui_003E5__5;

		private RenderTexture _003CblurRt_003E5__6;

		private UniTask<RenderTexture>.Awaiter _003C_003Eu__1;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

		private UniTask.Awaiter _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			PuzzleAdvModule puzzleAdvModule = _003C_003E4__this;
			UIPuzzleAdvManual result3;
			try
			{
				if ((uint)num > 2u)
				{
					_003Cversion_003E5__2 = puzzleAdvModule._lifecycleVersion;
					_003CmanualContext_003E5__3 = puzzleAdvModule.context;
					if (_003CmanualContext_003E5__3 == null || puzzleAdvModule._isCompleting || puzzleAdvModule._curParts != parts)
					{
						throw new OperationCanceledException();
					}
					_003CrequestVersion_003E5__4 = ++puzzleAdvModule._manualRequestVersion;
					_003Cui_003E5__5 = null;
				}
				try
				{
					UniTask<RenderTexture>.Awaiter awaiter3;
					UniTask<bool>.Awaiter awaiter2;
					UniTask.Awaiter awaiter;
					bool result;
					RenderTexture result2;
					UniTask<bool> uniTask;
					switch (num)
					{
					default:
						awaiter3 = puzzleAdvModule.GetBlurRT().GetAwaiter();
						if (!awaiter3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
							return;
						}
						goto IL_00da;
					case 0:
						awaiter3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00da;
					case 1:
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_018a;
					case 2:
						{
							awaiter = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_018a:
						result = awaiter2.GetResult();
						puzzleAdvModule.ThrowIfShowExpired(_003Cversion_003E5__2);
						if (_003CrequestVersion_003E5__4 != puzzleAdvModule._manualRequestVersion || puzzleAdvModule._curParts != parts)
						{
							throw new OperationCanceledException();
						}
						if (!result || _003Cui_003E5__5 == null)
						{
							throw new InvalidOperationException("解谜机关窗口打开失败。");
						}
						puzzleAdvModule._manualUI = _003Cui_003E5__5;
						awaiter = _003Cui_003E5__5.Show(_003CmanualContext_003E5__3, prefab, cid, parts, _003CblurRt_003E5__6).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						break;
						IL_00da:
						result2 = awaiter3.GetResult();
						_003CblurRt_003E5__6 = result2;
						puzzleAdvModule.ThrowIfShowExpired(_003Cversion_003E5__2);
						if (_003CrequestVersion_003E5__4 != puzzleAdvModule._manualRequestVersion || puzzleAdvModule._curParts != parts)
						{
							throw new OperationCanceledException();
						}
						uniTask = ManagerCenter.UI.ShowWindowAsync<UIPuzzleAdvManual>();
						_003Cui_003E5__5 = ManagerCenter.UI.GetEntityUI<UIPuzzleAdvManual>();
						awaiter2 = uniTask.GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_018a;
					}
					awaiter.GetResult();
					puzzleAdvModule.ThrowIfShowExpired(_003Cversion_003E5__2);
					if (_003CrequestVersion_003E5__4 != puzzleAdvModule._manualRequestVersion || puzzleAdvModule._curParts != parts || puzzleAdvModule._manualUI != _003Cui_003E5__5)
					{
						throw new OperationCanceledException();
					}
					result3 = _003Cui_003E5__5;
				}
				catch
				{
					if (_003Cversion_003E5__2 == puzzleAdvModule._lifecycleVersion && _003CrequestVersion_003E5__4 == puzzleAdvModule._manualRequestVersion && puzzleAdvModule._curParts == parts)
					{
						puzzleAdvModule._manualRequestVersion++;
						puzzleAdvModule._curParts = null;
						puzzleAdvModule._manualUI = null;
						if (_003Cui_003E5__5 != null && ManagerCenter.UI.GetEntityUI<UIPuzzleAdvManual>() == _003Cui_003E5__5)
						{
							ManagerCenter.UI.CloseWindow(_003Cui_003E5__5);
						}
					}
					throw;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CmanualContext_003E5__3 = null;
				_003Cui_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CmanualContext_003E5__3 = null;
			_003Cui_003E5__5 = null;
			_003C_003Et__builder.SetResult(result3);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGotClue_003Ed__67 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PuzzleAdvModule _003C_003E4__this;

		public IReadOnlyList<int> clueCids;

		private int _003Cversion_003E5__2;

		private UniTaskCompletionSource _003Csource_003E5__3;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			PuzzleAdvModule puzzleAdvModule = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_00f9;
				}
				PuzzleAdvContext context = puzzleAdvModule.context;
				_003Cversion_003E5__2 = puzzleAdvModule._lifecycleVersion;
				puzzleAdvModule.ThrowIfShowExpired(_003Cversion_003E5__2);
				if (context == null)
				{
					throw new OperationCanceledException();
				}
				bool flag = false;
				for (int i = 0; i < clueCids.Count; i++)
				{
					int num2 = clueCids.get_Item(i);
					if (!context.clues.Contains(num2))
					{
						context.clues.Add(num2);
						puzzleAdvModule._clueQueue.Enqueue(num2);
						flag = true;
					}
				}
				if (!flag)
				{
					result = false;
				}
				else
				{
					if (puzzleAdvModule.GetNextClue() > 0 && puzzleAdvModule._clueTask == null)
					{
						puzzleAdvModule._clueTask = new UniTaskCompletionSource();
						ManagerCenter.UI.ShowWindow<UIPuzzleAdvClue>(UD_PuzzleAdvClue.Create(puzzleAdvModule._clueTask));
					}
					_003Csource_003E5__3 = puzzleAdvModule._clueTask;
					if (_003Csource_003E5__3 != null)
					{
						goto IL_00f9;
					}
					puzzleAdvModule.ThrowIfShowExpired(_003Cversion_003E5__2);
					result = true;
				}
				goto end_IL_000e;
				IL_00f9:
				try
				{
					UniTask.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = _003Csource_003E5__3.Task.GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					awaiter.GetResult();
					puzzleAdvModule.ThrowIfShowExpired(_003Cversion_003E5__2);
					result = true;
				}
				finally
				{
					if (num < 0 && puzzleAdvModule._clueTask == _003Csource_003E5__3)
					{
						puzzleAdvModule._clueTask = null;
						puzzleAdvModule._clueQueue.Clear();
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Csource_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Csource_003E5__3 = null;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private AutoResetUniTaskCompletionSource<bool> _showTcs;

	private UIPuzzleAdv _advUI;

	private UIPuzzleAdvManual _manualUI;

	private PuzzleAdvParts _curParts;

	private bool _initialized;

	private bool _isCompleting;

	private bool _localComplete;

	private bool _endReportStarted;

	private int _lifecycleVersion;

	private int _manualRequestVersion;

	private bool _processingParts;

	private bool _isSwitchingRoom;

	private int _pendingRoomCid;

	private readonly Queue<int> _clueQueue = new Queue<int>();

	private UniTaskCompletionSource _clueTask;

	private readonly Queue<(PuzzleAdvParts parts, bool refreshTips)> _closeQueue = new Queue<(PuzzleAdvParts, bool)>();

	private PuzzleAdvParts _pendingParts;

	private const string BlurRTName = "PuzzleAdvShared";

	private RenderTexture _blurRt;

	private int _blurUseCount;

	private bool _blurDirty;

	public static CNetPuzzle NetCore => Singleton<PuzzleAdvModule>.Instance;

	public PuzzleAdvEntity manualEntity => _manualUI?.entity;

	public PuzzleAdvContext context { get; private set; }

	public PuzzleBehaviorController curPartBehavior => _advUI?.entity?.controller;

	public int clueCount => _clueQueue.Count;

	public int currentClue => _clueQueue.Peek();

	public bool isInputBlocked
	{
		get
		{
			if (!_processingParts && _clueQueue.Count <= 0 && !_isCompleting)
			{
				return _advUI?.isTransitioning ?? false;
			}
			return true;
		}
	}

	private PuzzleAdvModule()
	{
	}

	private void Initialize()
	{
		if (!_initialized)
		{
			_initialized = true;
			ManagerCenter.MonoDriver.updateEvent += OnUpdate;
			LeanTouch.OnFingerTap += OnFingerTap;
			LeanTouch.OnGesture += OnGesture;
		}
	}

	public void Dispose()
	{
		if (_showTcs != null)
		{
			Complete(complete: false).Forget();
			return;
		}
		_lifecycleVersion++;
		_manualRequestVersion++;
		_isCompleting = true;
		PuzzleAdvContext puzzleAdvContext = context;
		context = null;
		_advUI = null;
		_manualUI = null;
		_curParts?.Release();
		_curParts = null;
		_pendingParts = null;
		_closeQueue.Clear();
		_pendingRoomCid = 0;
		_clueQueue.Clear();
		UniTaskCompletionSource clueTask = _clueTask;
		_clueTask = null;
		clueTask?.TrySetCanceled();
		_processingParts = false;
		_isSwitchingRoom = false;
		_initialized = false;
		ManagerCenter.MonoDriver.updateEvent -= OnUpdate;
		LeanTouch.OnFingerTap -= OnFingerTap;
		LeanTouch.OnGesture -= OnGesture;
		ManagerCenter.UI.CloseWindow<UIPuzzleAdvManual>();
		ManagerCenter.UI.CloseWindow<UIPuzzleAdvClue>();
		ManagerCenter.UI.CloseWindow<UIPuzzleAdvEnd>();
		ManagerCenter.UI.CloseWindow<UIPuzzleAdv>();
		ClearBlurRT();
		_blurUseCount = 0;
		puzzleAdvContext?.Dispose();
		_isCompleting = false;
		_localComplete = false;
		_endReportStarted = false;
	}

	[AsyncStateMachine(typeof(_003CShow_003Ed__40))]
	public UniTask<bool> Show(int cid)
	{
		_003CShow_003Ed__40 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.cid = cid;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private async UniTaskVoid InitializeShow(int cid, int version)
	{
		try
		{
			Initialize();
			CfgPuzzleAdv rPuzzleConfig = TableCenter.puzzleAdv.Get(cid);
			PuzzleAdvContext showContext = (context = new PuzzleAdvContext(cid));
			showContext.tips.AddRange(rPuzzleConfig.Tips);
			showContext.targetTips.AddRange(rPuzzleConfig.TargetTips);
			showContext.clues.AddRange(rPuzzleConfig.DefaultClue);
			for (int i = 0; i < rPuzzleConfig.BringInClues.Count; i++)
			{
				int num = rPuzzleConfig.BringInClues.get_Item(i);
				int item = TableCenter.puzzleAdvClue.Get(num).Item;
				if (Singleton<ItemModule>.Instance.GetNum(item) > 0)
				{
					showContext.clues.Add(num);
				}
			}
			if (rPuzzleConfig.BeginStory > 0)
			{
				await Singleton<StoryManager>.Instance.StartPlayStoryById(rPuzzleConfig.BeginStory);
				ThrowIfShowExpired(version);
			}
			UIPuzzleAdv uIPuzzleAdv = ManagerCenter.UI.GetEntityUI<UIPuzzleAdv>();
			if (uIPuzzleAdv == null)
			{
				bool flag;
				try
				{
					flag = await ManagerCenter.UI.ShowWindowAsync<UIPuzzleAdv>();
				}
				finally
				{
					if (version == _lifecycleVersion && !_isCompleting)
					{
						_advUI = ManagerCenter.UI.GetEntityUI<UIPuzzleAdv>();
					}
				}
				ThrowIfShowExpired(version);
				uIPuzzleAdv = _advUI;
				if (!flag || uIPuzzleAdv == null)
				{
					throw new InvalidOperationException($"解谜窗口打开失败: {cid}");
				}
			}
			_advUI = uIPuzzleAdv;
			uIPuzzleAdv.RegisterSwitchRoomBtn(SwitchRoomVisual);
			uIPuzzleAdv.RegisterPartClicked(OpenParts);
			for (int j = 0; j < rPuzzleConfig.AutoTrigger.Count; j++)
			{
				showContext.GetOrAddTriggerParts(rPuzzleConfig.AutoTrigger.get_Item(j));
			}
			showContext.SetRoom(rPuzzleConfig.BeginRoom);
			await uIPuzzleAdv.Show(showContext);
			ThrowIfShowExpired(version);
		}
		catch (OperationCanceledException)
		{
			if (version == _lifecycleVersion && !_isCompleting)
			{
				_showTcs?.TrySetResult(result: false);
			}
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
			if (version == _lifecycleVersion && !_isCompleting)
			{
				_showTcs?.TrySetResult(result: false);
			}
		}
	}

	private void ThrowIfShowExpired(int version)
	{
		if (version != _lifecycleVersion || _isCompleting)
		{
			throw new OperationCanceledException();
		}
	}

	private void ShowParts(int cid)
	{
		if (context != null && !_isCompleting && !_isSwitchingRoom)
		{
			ShowParts(context.GetOrAddParts(cid));
		}
	}

	public void ShowParts(PuzzleAdvParts parts)
	{
		if (parts.BelongsTo(context) && !_isCompleting && !_isSwitchingRoom)
		{
			if (string.IsNullOrEmpty(TableCenter.puzzleAdvParts.Get(parts.cid).Prefab))
			{
				parts.Open().Forget();
				return;
			}
			_pendingParts = parts;
			StartPartsQueue();
		}
	}

	public void CloseParts(int cid)
	{
		context?.FindParts(cid)?.Close();
	}

	public void EnqueueClose(PuzzleAdvParts parts, bool refreshTips = false)
	{
		if (parts.BelongsTo(context) && !_isCompleting && !_isSwitchingRoom)
		{
			_closeQueue.Enqueue((parts, refreshTips));
			StartPartsQueue();
		}
	}

	private void StartPartsQueue()
	{
		if (!_processingParts && context != null && !_isCompleting)
		{
			_processingParts = true;
			ProcessPartsQueue(context, _lifecycleVersion).Forget();
		}
	}

	private async UniTaskVoid ProcessPartsQueue(PuzzleAdvContext queueContext, int version)
	{
		_ = 4;
		try
		{
			await UniTask.Yield();
			while (version == _lifecycleVersion && !_isCompleting)
			{
				if (_clueQueue.Count > 0)
				{
					await UniTask.Yield();
					continue;
				}
				PuzzleAdvParts parts;
				if (_closeQueue.Count > 0)
				{
					(PuzzleAdvParts, bool) tuple = _closeQueue.Dequeue();
					parts = tuple.Item1;
					bool refreshTips = tuple.Item2 || (parts == _curParts && _manualUI != null);
					try
					{
						await parts.ExecuteClose();
					}
					catch (Exception ex)
					{
						if (!(ex is OperationCanceledException))
						{
							LogGame.LogException(ex);
						}
						if (version == _lifecycleVersion)
						{
							parts.Release();
							ReleasePartsDisplay(parts);
						}
					}
					if (refreshTips && version == _lifecycleVersion && !_isCompleting)
					{
						RefreshTips();
					}
					continue;
				}
				if (_pendingRoomCid > 0)
				{
					int pendingRoomCid = _pendingRoomCid;
					_pendingRoomCid = 0;
					_pendingParts = null;
					await ExecuteSwitchRoom(pendingRoomCid, queueContext, version);
					continue;
				}
				if (_pendingParts == null)
				{
					break;
				}
				if (_curParts != null)
				{
					_curParts.Close();
					continue;
				}
				parts = _pendingParts;
				_pendingParts = null;
				_curParts = parts;
				try
				{
					await parts.Open();
				}
				catch (OperationCanceledException)
				{
					if (version == _lifecycleVersion)
					{
						parts.Release();
						ReleasePartsDisplay(parts);
					}
				}
				catch (Exception e)
				{
					LogGame.LogException(e);
					if (version == _lifecycleVersion)
					{
						parts.Release();
						ReleasePartsDisplay(parts);
					}
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e2)
		{
			LogGame.LogException(e2);
		}
		finally
		{
			if (version == _lifecycleVersion)
			{
				_processingParts = false;
			}
		}
	}

	public void ReleasePartsDisplay(PuzzleAdvParts parts)
	{
		if (_curParts == parts)
		{
			_curParts = null;
			UIPuzzleAdvManual manualUI = _manualUI;
			_manualUI = null;
			_manualRequestVersion++;
			if (manualUI != null)
			{
				ManagerCenter.UI.CloseWindow(manualUI);
			}
		}
	}

	public void OnPartsCompleted(int nextRoom, int nextParts)
	{
		if (nextRoom == -1)
		{
			Complete(complete: true).Forget();
		}
		else if (nextRoom > 0)
		{
			SwitchRoom(nextRoom).Forget();
		}
		else if (nextParts > 0)
		{
			ShowParts(nextParts);
		}
	}

	public UniTask SwitchRoom(int roomCid)
	{
		if (context == null || _advUI == null || _isCompleting || _isSwitchingRoom)
		{
			return UniTask.CompletedTask;
		}
		_pendingRoomCid = roomCid;
		StartPartsQueue();
		return UniTask.CompletedTask;
	}

	private async UniTask ExecuteSwitchRoom(int roomCid, PuzzleAdvContext roomContext, int version)
	{
		_isSwitchingRoom = true;
		try
		{
			UIPuzzleAdv ui = _advUI;
			string showDescBeforeChangeRoom = roomContext.showDescBeforeChangeRoom;
			roomContext.showDescBeforeChangeRoom = string.Empty;
			if (!string.IsNullOrEmpty(showDescBeforeChangeRoom))
			{
				await ui.ShowSwitchDesc(showDescBeforeChangeRoom);
				ThrowIfShowExpired(version);
			}
			if (_curParts != null)
			{
				_curParts.Release();
				ReleasePartsDisplay(_curParts);
			}
			roomContext.ReleaseRoomParts();
			ThrowIfShowExpired(version);
			roomContext.SetRoom(roomCid);
			await ui.Show(roomContext);
			ThrowIfShowExpired(version);
			CfgPuzzleAdvRoom cfgPuzzleAdvRoom = TableCenter.puzzleAdvRoom.Get(roomContext.curRoom);
			if (cfgPuzzleAdvRoom.Story > 0)
			{
				await Singleton<StoryManager>.Instance.StartPlayStoryById(cfgPuzzleAdvRoom.Story);
				ThrowIfShowExpired(version);
			}
		}
		finally
		{
			if (version == _lifecycleVersion)
			{
				_isSwitchingRoom = false;
			}
		}
	}

	[AsyncStateMachine(typeof(_003CGetBlurRT_003Ed__53))]
	public UniTask<RenderTexture> GetBlurRT()
	{
		_003CGetBlurRT_003Ed__53 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<RenderTexture>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void InvalidateBlurRT()
	{
		_blurDirty = true;
		if (_blurUseCount <= 0)
		{
			ClearBlurRT();
		}
	}

	public void RetainBlurRT()
	{
		_blurUseCount++;
	}

	public void ReleaseBlurRT()
	{
		_blurUseCount--;
		if (_blurUseCount <= 0 && _blurDirty)
		{
			ClearBlurRT();
		}
	}

	private void ClearBlurRT()
	{
		_blurRt = null;
		_blurDirty = false;
		_blurUseCount = 0;
		RenderBlurUtil.ReleaseBlurRT("PuzzleAdvShared");
	}

	[AsyncStateMachine(typeof(_003CShowManual_003Ed__58))]
	public UniTask<UIPuzzleAdvManual> ShowManual(string prefab, int cid, PuzzleAdvParts parts)
	{
		_003CShowManual_003Ed__58 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<UIPuzzleAdvManual>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.prefab = prefab;
		stateMachine.cid = cid;
		stateMachine.parts = parts;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void OnManualHide()
	{
		PuzzleAdvParts curParts = _curParts;
		_manualRequestVersion++;
		_curParts = null;
		_manualUI = null;
		curParts?.Release();
		if (curParts != null && context != null && !_isCompleting && !_isSwitchingRoom)
		{
			EnqueueClose(curParts, refreshTips: true);
		}
	}

	private void RefreshTips()
	{
		PuzzleAdvContext puzzleAdvContext = context;
		if (puzzleAdvContext == null || _advUI == null || _isCompleting)
		{
			return;
		}
		for (int i = 0; i < puzzleAdvContext.tips.Count; i++)
		{
			CfgPuzzleAdvTip cfgPuzzleAdvTip = TableCenter.puzzleAdvTip.Get(puzzleAdvContext.tips.get_Item(i));
			bool flag = true;
			for (int j = 0; j < cfgPuzzleAdvTip.Clue.Count; j++)
			{
				if (!puzzleAdvContext.clues.Contains(cfgPuzzleAdvTip.Clue.get_Item(j)))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				int tips = puzzleAdvContext.tips.get_Item(i);
				puzzleAdvContext.tips.RemoveAt(i);
				_advUI.ShowTips(tips);
				break;
			}
		}
	}

	public async UniTaskVoid Complete(bool complete)
	{
		if (_showTcs == null)
		{
			return;
		}
		int version = _lifecycleVersion;
		if (!complete)
		{
			if (!_endReportStarted && context != null)
			{
				_endReportStarted = true;
				NetCore.CS_puzzleEnd(context.cid, _localComplete, new List<int>(context.clues)).Forget();
			}
			if (version == _lifecycleVersion)
			{
				_showTcs?.TrySetResult(_localComplete);
			}
		}
		else
		{
			if (_isCompleting || context == null)
			{
				return;
			}
			_isCompleting = true;
			_localComplete = true;
			int nCid = context.cid;
			List<int> clues = new List<int>(context.clues);
			try
			{
				if (_curParts != null)
				{
					_curParts.Release();
					ReleasePartsDisplay(_curParts);
				}
				RenderTexture blurRt = await GetBlurRT();
				if (version != _lifecycleVersion)
				{
					return;
				}
				CfgPuzzleAdv cfgPuzzleAdv = TableCenter.puzzleAdv.Get(nCid);
				if (cfgPuzzleAdv.EndStory > 0)
				{
					await Singleton<StoryManager>.Instance.StartPlayStoryById(cfgPuzzleAdv.EndStory);
					if (version != _lifecycleVersion)
					{
						return;
					}
				}
				_endReportStarted = true;
				CNetPuzzle.PuzzleEndResultData data = await NetCore.CS_puzzleEnd(nCid, complete: true, clues);
				if (version != _lifecycleVersion || !data.IsSuccess)
				{
					return;
				}
				UniTaskCompletionSource endSource = new UniTaskCompletionSource();
				UD_PuzzleAdvEndResult rEndUd = UD_PuzzleAdvEndResult.Create(nCid, data, endSource, blurRt);
				int dataVersion = rEndUd.leaseVersion;
				try
				{
					if (!(await ManagerCenter.UI.ShowWindowAsync<UIPuzzleAdvEnd>(rEndUd)) || version != _lifecycleVersion)
					{
						return;
					}
					await endSource.Task;
				}
				finally
				{
					rEndUd.ReleaseIfUnowned(dataVersion);
				}
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception e)
			{
				LogGame.LogException(e);
			}
			finally
			{
				if (version == _lifecycleVersion)
				{
					_showTcs?.TrySetResult(_localComplete);
				}
			}
		}
	}

	private void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		_curParts?.OnUpdate(deltaTime, unscaledDeltaTime);
	}

	private void OnFingerTap(LeanFinger finger)
	{
		if (!isInputBlocked)
		{
			_curParts?.OnFingerTap(finger);
		}
	}

	private void OnGesture(List<LeanFinger> fingers)
	{
		if (!isInputBlocked)
		{
			_curParts?.OnGesture(fingers);
		}
	}

	private void SwitchRoomVisual(int visualSubIndex)
	{
		if (context != null && !isInputBlocked)
		{
			context.curVisual += visualSubIndex;
			_advUI.Show(context).Forget();
		}
	}

	public void OpenParts(int partCid, PuzzlePartsBehaviorController item)
	{
		if (context == null || isInputBlocked)
		{
			return;
		}
		int version = _lifecycleVersion;
		if (TableCenter.puzzleAdvParts.Get(partCid).CloseTip)
		{
			int nCid = partCid;
			NoticeModule.ShowNotice(20114, () =>
			{
				if (version == _lifecycleVersion && !isInputBlocked)
				{
					ShowParts(nCid);
				}
			}, null, null);
		}
		else
		{
			ShowParts(partCid);
		}
	}

	[AsyncStateMachine(typeof(_003CGotClue_003Ed__67))]
	public UniTask<bool> GotClue(IReadOnlyList<int> clueCids)
	{
		_003CGotClue_003Ed__67 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.clueCids = clueCids;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public int GetNextClue()
	{
		while (_clueQueue.Count > 0)
		{
			int num = _clueQueue.Peek();
			if (!string.IsNullOrEmpty(TableCenter.puzzleAdvClue.Get(num).icon))
			{
				return num;
			}
			if (!CompleteShownClue())
			{
				return 0;
			}
		}
		return 0;
	}

	public bool CompleteShownClue()
	{
		if (context == null || _isCompleting || _clueQueue.Count == 0)
		{
			return false;
		}
		int lifecycleVersion = _lifecycleVersion;
		int clueCid = _clueQueue.Dequeue();
		context.OnGotClue(clueCid);
		if (lifecycleVersion == _lifecycleVersion)
		{
			return !_isCompleting;
		}
		return false;
	}

	public bool ExistClue(int clueCid)
	{
		return context.clues.Contains(clueCid);
	}

	public void RemoveClue(int clueCid)
	{
		context.clues.Remove(clueCid);
	}

	public void HideManual()
	{
		_manualUI?.Close();
	}

	public ISession GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}

	void CNetPuzzle.SC_notifyStartPuzzle(ISession session, int cid)
	{
		Show(cid).Forget();
	}
}

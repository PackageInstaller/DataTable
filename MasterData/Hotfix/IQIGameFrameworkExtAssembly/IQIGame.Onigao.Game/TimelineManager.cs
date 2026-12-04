using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

public class TimelineManager : FrameMonoModule
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGet_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<TimelineAssetInfo> _003C_003Et__builder;

		public TimelineManager _003C_003E4__this;

		public string entityAssetName;

		private TimelineAssetInfo _003CrAsset_003E5__2;

		private UniTask<EntityLoadState>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			TimelineManager timelineManager = _003C_003E4__this;
			TimelineAssetInfo result;
			try
			{
				UniTask<EntityLoadState>.Awaiter awaiter;
				if (num != 0)
				{
					_003CrAsset_003E5__2 = timelineManager._timelineGroup.Get(GenerateEntityID(), entityAssetName);
					awaiter = _003CrAsset_003E5__2.Load().GetAwaiter();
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
				if (awaiter.GetResult() == EntityLoadState.Error)
				{
					timelineManager._timelineGroup.HideAsset(_003CrAsset_003E5__2);
					result = null;
				}
				else
				{
					result = _003CrAsset_003E5__2;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrAsset_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrAsset_003E5__2 = null;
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

	private static int s_SerialAssetID;

	public int timelineEffectGroupID = 13;

	public float InstanceAutoReleaseInterval = 60f;

	public float InstanceExpireTime = 60f;

	public int SameResInstanceCapacity = 1;

	public int TotalInstanceCapacity = 100;

	private Dictionary<string, int> _audioSheet = new Dictionary<string, int>();

	public TimelineGroup _timelineGroup { get; private set; }

	protected override void OnInit()
	{
		_timelineGroup = new TimelineGroup(typeof(TimelineAssetInfo), InstanceAutoReleaseInterval, InstanceExpireTime, SameResInstanceCapacity, TotalInstanceCapacity);
		FrameworkEntry.MonoDriver.updateEvent += OnUpdate;
	}

	protected override void OnEnterGame()
	{
	}

	protected override void OnShutdown()
	{
		FrameworkEntry.MonoDriver.updateEvent -= OnUpdate;
		_timelineGroup?.Dispose();
		ManagerCenter.Entity.DisableGroup(timelineEffectGroupID);
	}

	private void OnUpdate(float deltaTime, float unScaledDeltaTime)
	{
		_timelineGroup?.OnUpdate(deltaTime, unScaledDeltaTime);
	}

	[AsyncStateMachine(typeof(_003CGet_003Ed__15))]
	public UniTask<TimelineAssetInfo> Get(string entityAssetName)
	{
		_003CGet_003Ed__15 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<TimelineAssetInfo>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.entityAssetName = entityAssetName;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void HideAsset(TimelineAssetInfo assetInfo)
	{
		if (assetInfo == null)
		{
			throw new FrameworkException("assetInfo is null.");
		}
		_timelineGroup.HideAsset(assetInfo);
	}

	public void HideAll()
	{
		_timelineGroup.HideAll();
	}

	private static int GenerateEntityID()
	{
		return ++s_SerialAssetID;
	}

	public void AddAudioSfxSheet(string cueSheet)
	{
		if (!string.IsNullOrEmpty(cueSheet))
		{
			if (_audioSheet.TryGetValue(cueSheet, out var value))
			{
				_audioSheet.set_Item(cueSheet, value + 1);
				return;
			}
			ManagerCenter.Audio.GetOrAddCueSheet(cueSheet, AudioSourceType.SfxSource);
			ManagerCenter.Audio.RetainCueSheet(cueSheet);
			_audioSheet.Add(cueSheet, 1);
		}
	}

	public void RemoveAudioSfxSheet(string cueSheet)
	{
		if (!string.IsNullOrEmpty(cueSheet) && _audioSheet.TryGetValue(cueSheet, out var value))
		{
			if (value > 1)
			{
				_audioSheet.set_Item(cueSheet, value - 1);
				return;
			}
			_audioSheet.Remove(cueSheet);
			ManagerCenter.Audio?.ReleaseCueSheet(cueSheet, removeWhenUnused: true);
		}
	}

	public void ClearAudioSheet()
	{
	}
}

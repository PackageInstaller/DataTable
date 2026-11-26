using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Lens.Framework.Core;
using Lens.Gameplay.Setting;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.Managers;

public class AppMessageFeedManager : Singleton<AppMessageFeedManager>
{
	[Flags]
	public enum OperatingMode
	{
		NoQueue = 0,
		Queue = 1,
		ClearOnForegrounding = 2,
		RescheduleAfterClearing = 4,
		QueueAndClear = Queue | ClearOnForegrounding,
		QueueClearAndReschedule = QueueAndClear | RescheduleAfterClearing
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CActiveRight_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public AppMessageFeedManager _003C_003E4__this;

		private void MoveNext()
		{
			AppMessageFeedManager appMessageFeedManager = _003C_003E4__this;
			bool result;
			try
			{
				appMessageFeedManager.InitPlatform();
				if (0 != 0)
				{
					appMessageFeedManager.Initialized = true;
					result = true;
				}
				else if (appMessageFeedManager.Initialized)
				{
					result = true;
				}
				else
				{
					appMessageFeedManager.Initialized = true;
					result = true;
				}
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

	private const string DefaultFilename = "notifications.bin";

	private static readonly TimeSpan MinimumNotificationTime = new TimeSpan(0, 0, 2);

	[SerializeField]
	[Tooltip("The operating mode for the notifications manager.")]
	private OperatingMode mode = OperatingMode.QueueClearAndReschedule;

	[SerializeField]
	[Tooltip("Check to make the notifications manager automatically set badge numbers so that they increment.\nSchedule notifications with no numbers manually set to make use of this feature.")]
	private bool autoBadging = true;

	private bool inForeground = true;

	public bool enableNightPublish = true;

	private bool m_hasStaminaFeedSent;

	private bool m_isStaminaFeed;

	private bool m_JumpToSystemSetting;

	private int m_systemSettingReturnVersion;

	private bool m_pushPageInForeground = true;

	public OperatingMode Mode => mode;

	public bool AutoBadging => autoBadging;

	public bool Initialized { get; private set; }

	private bool isStaminaFeed
	{
		get
		{
			if (false)
			{
				return m_isStaminaFeed;
			}
			return false;
		}
	}

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		InitPlatform();
	}

	public void InitPlatform()
	{
	}

	public override void Dispose()
	{
		base.Dispose();
	}

	[AsyncStateMachine(typeof(_003CActiveRight_003Ed__25))]
	public UniTask<bool> ActiveRight()
	{
		_003CActiveRight_003Ed__25 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public bool GetStaminaFeedNotificationActive()
	{
		return isStaminaFeed;
	}

	public void GetAppPushRight(out bool hasRequest, out bool initPermit)
	{
		initPermit = false;
		hasRequest = false;
		initPermit = false;
		hasRequest = true;
	}

	public void SetStaminaFeedDefaultLoginActive(bool isActive)
	{
		GetAppPushRight(out var _, out var initPermit);
		m_isStaminaFeed = isActive;
		if (initPermit)
		{
			Initialized = true;
			EventAdapter<EAppPushMessageEvent>.instance.Dispatch(EAppPushMessageEvent.RequestCompleted);
		}
		else
		{
			ActiveRight();
		}
	}

	public void SetStaminaFeedNotificationActive(bool isActive)
	{
		GetAppPushRight(out var hasRequest, out var initPermit);
		m_isStaminaFeed = isActive;
		if (initPermit)
		{
			Initialized = true;
			EventAdapter<EAppPushMessageEvent>.instance.Dispatch(EAppPushMessageEvent.RequestCompleted);
		}
		else if (hasRequest)
		{
			GameUtil.ShowCommonTip(new PageCommonTipParams
			{
				txtContent = TDWordsTable.GetValue("ui_message_push"),
				confirmCallback = OpenSystemSettingPanel
			});
		}
		else
		{
			ActiveRight();
		}
	}

	private bool RefreshStaminaFeedNotificationActive()
	{
		if (0 != 0)
		{
			Initialized = true;
		}
		return false;
	}

	private void SyncStaminaFeedSettingWithPermission(bool initPermit, bool syncGrantedFromSystem)
	{
		SettingItem_PhysicalPush settingData = GameSettingManager.GetSettingData<SettingItem_PhysicalPush>(SettingType.PhysicalPush);
		if (!initPermit)
		{
			m_isStaminaFeed = false;
			settingData?.SyncDeniedFromSystem();
		}
		else if (syncGrantedFromSystem && m_isStaminaFeed)
		{
			settingData?.SyncGrantedFromSystem();
		}
	}

	public void StaminaFeed()
	{
	}

	public void QiBoMealEmptyFeed()
	{
	}

	public void HandleFocusNotification(bool hasFocus)
	{
	}

	private void BeginSystemSettingReturnCheck()
	{
		CheckSystemSettingReturn(++m_systemSettingReturnVersion).Forget();
	}

	private async UniTaskVoid CheckSystemSettingReturn(int version)
	{
		for (int i = 0; i < 8; i++)
		{
			if (i > 0)
			{
				await UniTask.Delay(300, DelayType.UnscaledDeltaTime);
			}
			if (version != m_systemSettingReturnVersion || !m_JumpToSystemSetting || !m_pushPageInForeground)
			{
				return;
			}
			GetAppPushRight(out var _, out var initPermit);
			if (initPermit)
			{
				m_JumpToSystemSetting = false;
				SyncStaminaFeedSettingWithPermission(initPermit: true, syncGrantedFromSystem: true);
				Initialized = true;
				EventAdapter<EAppPushMessageEvent>.instance.Dispatch(EAppPushMessageEvent.RequestCompleted);
				return;
			}
		}
		if (version == m_systemSettingReturnVersion && m_JumpToSystemSetting && m_pushPageInForeground)
		{
			m_JumpToSystemSetting = false;
			SyncStaminaFeedSettingWithPermission(initPermit: false, syncGrantedFromSystem: true);
			EventAdapter<EAppPushMessageEvent>.instance.Dispatch(EAppPushMessageEvent.RequestCompleted);
		}
	}

	private void OpenSystemSettingPanel()
	{
		EventAdapter<EAppPushMessageEvent>.instance.Dispatch(EAppPushMessageEvent.RequestCompleted);
	}

	private void OnPermissionPollingResult(bool enabled)
	{
		if (m_JumpToSystemSetting)
		{
			m_JumpToSystemSetting = false;
			SyncStaminaFeedSettingWithPermission(enabled, syncGrantedFromSystem: true);
			RefreshStaminaFeedNotificationActive();
			EventAdapter<EAppPushMessageEvent>.instance.Dispatch(EAppPushMessageEvent.RequestCompleted);
		}
	}

	public int GetAndroidVersion()
	{
		return 0;
	}
}

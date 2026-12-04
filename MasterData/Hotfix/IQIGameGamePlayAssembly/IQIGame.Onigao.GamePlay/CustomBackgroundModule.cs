using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class CustomBackgroundModule : Singleton<CustomBackgroundModule>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendSetBg_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int cid;

		private UniTask<NetProtocol.Client.CNetPlayer.SetPhoneBackgroundResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				UniTask<NetProtocol.Client.CNetPlayer.SetPhoneBackgroundResultData>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = PlayerModule.NetCore.CS_setPhoneBackground(cid).GetAwaiter();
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
				if (awaiter.GetResult().IsSuccess)
				{
					GameDataCenter.PlayerData.phoneBackground = cid;
					MsgDispatcher.Broadcast(MsgEventType.CustomBgChanged);
					result = true;
				}
				else
				{
					result = false;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendSetSoulBg_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int cid;

		private UniTask<NetProtocol.Client.CNetSoul.SetSoulBackgroundResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				UniTask<NetProtocol.Client.CNetSoul.SetSoulBackgroundResultData>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = SoulModule.NetCore._CS_setSoulBackground(cid).GetAwaiter();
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
				if (awaiter.GetResult().IsSuccess)
				{
					GameDataCenter.PlayerData.soulBackground = cid;
					MsgDispatcher.Broadcast(MsgEventType.SoulBgChanged);
					result = true;
				}
				else
				{
					result = false;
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

	public int defaultBgCid { get; private set; }

	private CustomBackgroundModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		GameDataCenter.PlayerData.unlockCustomUIBG = playerPOD.unlockCustomUIBG;
		GameDataCenter.PlayerData.phoneBackground = ((playerPOD.phoneBackground > 0) ? playerPOD.phoneBackground : APIUIPlayerProfileSetting.Default_PhoneBackground);
		GameDataCenter.PlayerData.soulBackground = playerPOD.soulBackgroud;
		foreach (CfgCustomUIBG data in TableCenter.customUIBG.DataList)
		{
			if (data.IsUnlock)
			{
				defaultBgCid = data.Id;
				break;
			}
		}
		if (defaultBgCid == 0 && GameDataCenter.PlayerData.unlockCustomUIBG.Count > 0)
		{
			defaultBgCid = GameDataCenter.PlayerData.unlockCustomUIBG.get_Item(0);
		}
		if (defaultBgCid == 0)
		{
			LogGame.LogError("CustomBackgroundModule初始化出错，找不到任何默认解锁的背景");
		}
	}

	public void ClearModule()
	{
	}

	[AsyncStateMachine(typeof(_003CSendSetBg_003Ed__7))]
	public UniTask<bool> SendSetBg(int cid)
	{
		_003CSendSetBg_003Ed__7 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.cid = cid;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void OnNotifyUnlockBg(int cid)
	{
		GameDataCenter.PlayerData.unlockCustomUIBG.Add(cid);
	}

	[AsyncStateMachine(typeof(_003CSendSetSoulBg_003Ed__9))]
	public UniTask<bool> SendSetSoulBg(int cid)
	{
		_003CSendSetSoulBg_003Ed__9 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.cid = cid;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public bool IsUnlocked(int cid)
	{
		return IsUnlocked(TableCenter.customUIBG.Get(cid));
	}

	public bool IsUnlocked(CfgCustomUIBG cfgCustomUIBg)
	{
		if (!cfgCustomUIBg.IsUnlock)
		{
			return GameDataCenter.PlayerData.unlockCustomUIBG.Contains(cfgCustomUIBg.Id);
		}
		return true;
	}
}

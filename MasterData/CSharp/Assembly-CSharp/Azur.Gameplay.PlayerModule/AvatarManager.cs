using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Gameplay.Modules.Integrate.FriendManager;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public class AvatarManager : BasePlay
{
	private sealed class PendingOtherDataRequest
	{
		public readonly UniTaskCompletionSource<AvatarData> Source = new UniTaskCompletionSource<AvatarData>();

		public AvatarData PreviousAvatarData;

		public int TimerId;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitOtherData_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<AvatarData> _003C_003Et__builder;

		public AvatarManager _003C_003E4__this;

		public long playerId;

		public CancellationToken cancellationToken;

		private UniTask<AvatarData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			AvatarManager avatarManager = _003C_003E4__this;
			AvatarData result;
			try
			{
				PendingOtherDataRequest value = default;
				if (num != 0)
				{
					AvatarManager avatarManager2 = _003C_003E4__this;
					long playerId = this.playerId;
					if (!avatarManager.m_PendingOtherDataRequests.TryGetValue(playerId, out value))
					{
						value = new PendingOtherDataRequest
						{
							PreviousAvatarData = StoreManager.GetStore<FriendStore>().GetAvatarData(playerId)
						};
						avatarManager.m_PendingOtherDataRequests.Add(playerId, value);
						value.TimerId = TimerMgr.instance.Once((float _) =>
						{
							avatarManager2.CompleteOtherDataRequest(playerId, null);
						}, 5f, $"AvatarManager_GetOtherData_{playerId}");
						AzurWorld.IntegrateMgr.FriendModule.ReqPlayerInfoByType((uint)playerId, EReqPlayerBaseInfoSource.PlayerAvatar);
					}
				}
				try
				{
					UniTask<AvatarData>.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = value.Source.Task.AttachExternalCancellation(cancellationToken).GetAwaiter();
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
					result = awaiter.GetResult();
				}
				catch (OperationCanceledException)
				{
					result = null;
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

	private const float OtherDataRequestTimeout = 5f;

	private readonly Dictionary<long, PendingOtherDataRequest> m_PendingOtherDataRequests = new Dictionary<long, PendingOtherDataRequest>();

	private const int MIN_SIX_DIGIT = 1000000;

	private static float _lowerBound = 0.1f;

	private static float _upperBound = 0.7f;

	public static float MaxSilkVal = 20f;

	public static int DefaultSilkVal = 400000;

	public AvatarData GetSelfData()
	{
		AvatarData avatarData = null;
		if (AzurWorld.playerMgr.myPlayerData.avatarData.complexion > 0)
		{
			AzurWorld.playerMgr.myPlayerData.avatarData.GetAvatarData(ref avatarData);
		}
		return avatarData;
	}

	public UniTask<AvatarData> GetOtherData(long playerId, CancellationToken cancellationToken)
	{
		AvatarData avatarData = TryGetOtherData(playerId);
		if (avatarData != null)
		{
			return UniTask.FromResult(avatarData);
		}
		return WaitOtherData(playerId, cancellationToken);
	}

	public UniTask<AvatarData> ReqOtherData(long playerId, CancellationToken cancellationToken)
	{
		return WaitOtherData(playerId, cancellationToken);
	}

	public void GetOtherData(long playerId, Action<AvatarData> callback, CancellationToken cancellationToken)
	{
		if (callback != null)
		{
			WaitOtherData(playerId, callback, cancellationToken).Forget();
		}
	}

	public AvatarData GetDefaultData(int sex)
	{
		AvatarData avatarData = new AvatarData();
		avatarData.SetDefaultAvatarData(sex);
		return avatarData;
	}

	private AvatarData TryGetOtherData(long playerId)
	{
		if (playerId == AzurWorld.playerMgr.myPlayerId)
		{
			return GetSelfData()?.Freeze();
		}
		OtherPlayerData otherPlayerData = AzurWorld.playerMgr.GetPlayerData((uint)playerId) as OtherPlayerData;
		if (otherPlayerData?.avatarData != null && otherPlayerData.avatarData.Complexion > 0)
		{
			return otherPlayerData.avatarData.Freeze();
		}
		AvatarData avatarData = StoreManager.GetStore<FriendStore>()?.GetAvatarData(playerId);
		if (avatarData == null || avatarData.Complexion <= 0)
		{
			return null;
		}
		return avatarData.Freeze();
	}

	[AsyncStateMachine(typeof(_003CWaitOtherData_003Ed__9))]
	private UniTask<AvatarData> WaitOtherData(long playerId, CancellationToken cancellationToken)
	{
		_003CWaitOtherData_003Ed__9 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<AvatarData>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.playerId = playerId;
		stateMachine.cancellationToken = cancellationToken;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private async UniTaskVoid WaitOtherData(long playerId, Action<AvatarData> callback, CancellationToken cancellationToken)
	{
		AvatarData obj = await GetOtherData(playerId, cancellationToken);
		if (!cancellationToken.IsCancellationRequested)
		{
			callback(obj);
		}
	}

	private void OnPlayerAvatarDataSynced(EFriendStoreEvent eventId, VarList args)
	{
		string reqKeyByEType = AzurWorld.IntegrateMgr.FriendModule.GetReqKeyByEType(EReqPlayerBaseInfoSource.PlayerAvatar);
		bool flag = false;
		for (int i = 0; i < args.count; i++)
		{
			if (args.GetString(i) == reqKeyByEType)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		FriendStore store = StoreManager.GetStore<FriendStore>();
		foreach (long item in new List<long>(m_PendingOtherDataRequests.Keys))
		{
			if (m_PendingOtherDataRequests.TryGetValue(item, out var value))
			{
				AvatarData avatarData = store.GetAvatarData(item);
				if (avatarData != null && avatarData.Complexion > 0 && avatarData != value.PreviousAvatarData)
				{
					CompleteOtherDataRequest(item, avatarData.Freeze());
				}
			}
		}
	}

	private void CompleteOtherDataRequest(long playerId, AvatarData avatarData)
	{
		if (m_PendingOtherDataRequests.TryGetValue(playerId, out var value))
		{
			m_PendingOtherDataRequests.Remove(playerId);
			if (value.TimerId != 0)
			{
				TimerMgr.instance.Stop(value.TimerId);
			}
			value.Source.TrySetResult(avatarData);
		}
	}

	public AvatarController SetAvatar(IModel model, AvatarData avatarData, int heroConfigId, AnimatorControllerType animType = AnimatorControllerType.World)
	{
		BiologyAvatar biologyAvatar = model.Get<BiologyAvatar>();
		return ApplyAvatar(biologyAvatar, avatarData, heroConfigId, animType);
	}

	public AvatarController SetAvatarWithoutPlayableAnimator(IModel model, AvatarData avatarData, int heroConfigId, AnimatorControllerType animType = AnimatorControllerType.World)
	{
		BiologyAvatar biologyAvatar = model.Get<BiologyAvatar>();
		return ApplyAvatar(biologyAvatar, avatarData, heroConfigId, animType, null, skipPlayableAnimatorInitialization: true);
	}

	public AvatarController SetAvatarUIPreviewWithLoadStateNames(IModel model, AvatarData avatarData, int heroConfigId, string[] loadStateNames)
	{
		BiologyAvatar biologyAvatar = model.Get<BiologyAvatar>();
		return ApplyAvatar(biologyAvatar, avatarData, heroConfigId, AnimatorControllerType.UIPreview, loadStateNames);
	}

	public AvatarController SetAvatar(BiologyAvatar biologyAvatar, AvatarData avatarData, int heroConfigId, AnimatorControllerType animType = AnimatorControllerType.World)
	{
		return ApplyAvatar(biologyAvatar, avatarData, heroConfigId, animType);
	}

	public AvatarController SetAvatarWithoutClothes(IModel model, AvatarData avatarData, int heroConfigId, AnimatorControllerType animType = AnimatorControllerType.World)
	{
		BiologyAvatar biologyAvatar = model.Get<BiologyAvatar>();
		if (avatarData == null)
		{
			biologyAvatar.avatarController?.Clear();
			return biologyAvatar.avatarController;
		}
		AvatarController orCreateAvatarController = biologyAvatar.GetOrCreateAvatarController(heroConfigId);
		orCreateAvatarController.SetAvatarDataWithoutClothes(avatarData, animType);
		return orCreateAvatarController;
	}

	private AvatarController ApplyAvatar(BiologyAvatar biologyAvatar, AvatarData avatarData, int heroConfigId, AnimatorControllerType animType, string[] loadStateNames = null, bool skipPlayableAnimatorInitialization = false)
	{
		if (avatarData == null)
		{
			biologyAvatar.avatarController?.Clear();
			return biologyAvatar.avatarController;
		}
		AvatarController orCreateAvatarController = biologyAvatar.GetOrCreateAvatarController(heroConfigId);
		if (skipPlayableAnimatorInitialization)
		{
			orCreateAvatarController.SetDontRecreateAnimator(dontRecreateAnimator: true);
		}
		orCreateAvatarController.SetAvatarData(avatarData, animType, loadStateNames);
		return orCreateAvatarController;
	}

	public void ReleaseAvatarController(AvatarController ctrl)
	{
		ctrl?.Clear();
	}

	protected override void OnCreate()
	{
		EventAdapter<EFriendStoreEvent>.instance.Listen(EFriendStoreEvent.SyncReqPlayerBaseInfos, OnPlayerAvatarDataSynced);
	}

	protected override void OnDispose()
	{
		EventAdapter<EFriendStoreEvent>.instance.Cancel(EFriendStoreEvent.SyncReqPlayerBaseInfos, OnPlayerAvatarDataSynced);
		foreach (long item in new List<long>(m_PendingOtherDataRequests.Keys))
		{
			CompleteOtherDataRequest(item, null);
		}
	}

	public static int ColorStringToInt(string colorString)
	{
		if (string.IsNullOrEmpty(colorString))
		{
			MJLog.LogError("颜色字符串不能为空");
			return 0;
		}
		string text = (colorString.StartsWith("#") ? colorString.Substring(1) : colorString);
		if (text.Length != 6)
		{
			MJLog.LogError("颜色字符串格式错误，应为6位十六进制数");
			return 0;
		}
		try
		{
			return Convert.ToInt32(text, 16) + 1000000;
		}
		catch (Exception)
		{
			MJLog.LogError("无法解析颜色字符串: {0}", colorString);
			return 0;
		}
	}

	public static string ColorIntToString(int colorInt, bool includeHashPrefix = true)
	{
		int num = colorInt;
		if (colorInt >= 1000000 && colorInt <= 17777215)
		{
			int num2 = colorInt - 1000000;
			num = ((num2 < 0 || num2 > 16777215) ? 16777215 : num2);
		}
		else if (colorInt >= 0 && colorInt <= 16777215)
		{
			num = 16777215;
		}
		else
		{
			MJLog.LogError("颜色值超出有效范围: {0}", colorInt);
			num = 16777215;
		}
		string text = num.ToString("X6");
		if (!includeHashPrefix)
		{
			return text;
		}
		return "#" + text;
	}

	public static int RGBToInt(byte r, byte g, byte b)
	{
		int num = (r << 16) | (g << 8) | b;
		if (num < 1000000)
		{
			num += 1000000;
		}
		return num;
	}

	public static (byte r, byte g, byte b) IntToRGB(int colorInt)
	{
		int num = colorInt;
		if (colorInt >= 1000000 && colorInt <= 17777215)
		{
			int num2 = colorInt - 1000000;
			if (num2 >= 0 && num2 <= 16777215 && num2 < 1000000)
			{
				num = num2;
			}
			else if (colorInt <= 16777215)
			{
				num = colorInt;
			}
		}
		else if (colorInt >= 0 && colorInt <= 16777215)
		{
			num = colorInt;
		}
		else
		{
			MJLog.LogError("颜色值超出有效范围: {0}", colorInt);
			num = 16777215;
		}
		byte item = (byte)((num >> 16) & 0xFF);
		byte item2 = (byte)((num >> 8) & 0xFF);
		byte item3 = (byte)(num & 0xFF);
		return (r: item, g: item2, b: item3);
	}

	public static float SilkIntToFloat(int silkInt)
	{
		return math.clamp((float)silkInt / 1000000f, _lowerBound, _upperBound);
	}

	public static int SilkFloatToInt(float silkFloat)
	{
		return (int)Mathf.Round(silkFloat * 1000000f);
	}

	public static float SilkFloatToDenier(float silkFloat, int configId)
	{
		float num = Mathf.InverseLerp(_lowerBound, _upperBound, silkFloat);
		TDClothingStocking data = TDBaseTable<TDClothingStockingTable, TDClothingStocking, int>.GetData(configId);
		if (data == null || data.range.Count != 2)
		{
			return 0f;
		}
		float a = data.range.get_Item(0);
		float num2 = data.range.get_Item(1);
		if (num <= 0.5f)
		{
			return Mathf.Lerp(a, 1f, num * num2);
		}
		return Mathf.Lerp(1f, num2, (num - 0.5f) * num2);
	}

	public static float GetLowerBound()
	{
		return _lowerBound;
	}

	public static float GetUpperBound()
	{
		return _upperBound;
	}
}

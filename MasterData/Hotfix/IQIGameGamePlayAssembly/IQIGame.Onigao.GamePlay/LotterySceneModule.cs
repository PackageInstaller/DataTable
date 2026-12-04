using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using CriWare;
using CriWare.CriMana;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

public class LotterySceneModule : Singleton<LotterySceneModule>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAwaitRedraw_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<LotteryCardPOD>> _003C_003Et__builder;

		public List<LotteryCardPOD> results;

		public LotterySceneModule _003C_003E4__this;

		public int version;

		public int lotteryCid;

		public int drawCount;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask<IQIGame.Onigao.Game.UIInteractResult<bool>>.Awaiter _003C_003Eu__2;

		private UniTask<NoticeResultType>.Awaiter _003C_003Eu__3;

		private UniTask<List<LotteryCardPOD>>.Awaiter _003C_003Eu__4;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LotterySceneModule lotterySceneModule = _003C_003E4__this;
			List<LotteryCardPOD> result2;
			try
			{
				UniTask<bool>.Awaiter awaiter4;
				UniTask<IQIGame.Onigao.Game.UIInteractResult<bool>>.Awaiter awaiter3;
				UniTask<NoticeResultType>.Awaiter awaiter2;
				UniTask<List<LotteryCardPOD>>.Awaiter awaiter;
				List<LotteryCardPOD> result;
				bool result3;
				UILotteryRewardList interactTaskUI;
				IQIGame.Onigao.Game.UIInteractResult<bool> result4;
				switch (num)
				{
				default:
					awaiter4 = ManagerCenter.UI.ShowWindowAsync<UILotteryRewardList>(UD_LotteryRewardList.Create(results)).GetAwaiter();
					if (!awaiter4.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter4;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
						return;
					}
					goto IL_008c;
				case 0:
					awaiter4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008c;
				case 1:
					awaiter3 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012c;
				case 2:
					awaiter2 = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ee;
				case 3:
					{
						awaiter = _003C_003Eu__4;
						_003C_003Eu__4 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0263;
					}
					IL_0263:
					result = awaiter.GetResult();
					lotterySceneModule.ThrowIfInterrupted(version);
					if (result != null && result.Count != 0)
					{
						result2 = result;
						break;
					}
					goto IL_00ad;
					IL_008c:
					result3 = awaiter4.GetResult();
					lotterySceneModule.ThrowIfInterrupted(version);
					if (!result3)
					{
						lotterySceneModule.CancelPresentation();
						throw new OperationCanceledException();
					}
					goto IL_00ad;
					IL_01ee:
					awaiter2.GetResult();
					goto IL_00ad;
					IL_00ad:
					lotterySceneModule.ThrowIfInterrupted(version);
					interactTaskUI = ManagerCenter.UI.GetInteractTaskUI<UILotteryRewardList>();
					if (interactTaskUI == null)
					{
						lotterySceneModule.CancelPresentation();
						throw new OperationCanceledException();
					}
					awaiter3 = interactTaskUI.AwaitOperation().GetAwaiter();
					if (!awaiter3.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
						return;
					}
					goto IL_012c;
					IL_012c:
					result4 = awaiter3.GetResult();
					lotterySceneModule.ThrowIfInterrupted(version);
					if (result4.type != IQIGame.Onigao.Game.UIInteractResultType.Success)
					{
						lotterySceneModule.CancelPresentation();
						throw new OperationCanceledException();
					}
					if (!result4.value)
					{
						result2 = null;
						break;
					}
					if (!HasDrawCount(TableCenter.lottery.Get(lotteryCid), drawCount))
					{
						awaiter2 = NoticeModule.ShowNotice((drawCount == 1) ? 20124 : 20125).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_01ee;
					}
					awaiter = Singleton<LotteryModule>.Instance.Draw(lotteryCid, drawCount).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__4 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0263;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CPrepareRound_003Ed__71 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public List<LotteryCardPOD> results;

		public LotterySceneModule _003C_003E4__this;

		public int version;

		private int _003CmaxQuality_003E5__2;

		private int _003Ci_003E5__3;

		private LotteryCardPOD _003Cpod_003E5__4;

		private GameObject[] _003C_003E7__wrap4;

		private int _003C_003E7__wrap5;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LotterySceneModule lotterySceneModule = _003C_003E4__this;
			bool result2;
			try
			{
				UniTask<GameObject>.Awaiter awaiter;
				if (num != 0)
				{
					if (num != 1)
					{
						if (results.Count > 10)
						{
							throw new InvalidOperationException("抽奖结果超过场景挂点数量。");
						}
						lotterySceneModule._skipRequested = false;
						int num2 = 0;
						_003CmaxQuality_003E5__2 = GetQuality(results.get_Item(0));
						bool flag = TableCenter.lotteryCard.Get(results.get_Item(0).cardId).HeroId != 0;
						for (int i = 1; i < results.Count; i++)
						{
							int quality = GetQuality(results.get_Item(i));
							bool flag2 = TableCenter.lotteryCard.Get(results.get_Item(i).cardId).HeroId != 0;
							if (quality > _003CmaxQuality_003E5__2 || (((quality == _003CmaxQuality_003E5__2) & flag2) && !flag))
							{
								_003CmaxQuality_003E5__2 = quality;
								num2 = i;
								flag = flag2;
							}
						}
						lotterySceneModule._resultOrder[0] = num2;
						int num3 = 1;
						for (int j = 0; j < results.Count; j++)
						{
							if (j != num2)
							{
								lotterySceneModule._resultOrder[num3++] = j;
							}
						}
						_003Ci_003E5__3 = 0;
						goto IL_033d;
					}
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02f9;
				}
				awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0244;
				IL_02f9:
				GameObject gameObject = awaiter.GetResult();
				goto IL_0302;
				IL_033d:
				if (_003Ci_003E5__3 < results.Count)
				{
					_003Cpod_003E5__4 = results.get_Item(lotterySceneModule._resultOrder[_003Ci_003E5__3]);
					CfgLotteryCard cfgLotteryCard = TableCenter.lotteryCard.Get(_003Cpod_003E5__4.cardId);
					IReadOnlyList<string> resource = cfgLotteryCard.Resource;
					if (resource == null || resource.Count == 0 || !int.TryParse(resource.get_Item(UnityEngine.Random.Range(0, resource.Count)), out var result))
					{
						throw new InvalidOperationException("LotteryCard.Resource 无有效资源表 ID：" + cfgLotteryCard.Id);
					}
					_003C_003E7__wrap4 = lotterySceneModule._modelPrefabs;
					_003C_003E7__wrap5 = _003Ci_003E5__3;
					awaiter = lotterySceneModule.LoadResourcePrefab(result, version).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0244;
				}
				result2 = _003CmaxQuality_003E5__2 >= 5;
				goto end_IL_000e;
				IL_0302:
				_003C_003E7__wrap4[_003C_003E7__wrap5] = gameObject;
				_003C_003E7__wrap4 = null;
				lotterySceneModule.ThrowIfInterrupted(version);
				_003Cpod_003E5__4 = null;
				_003Ci_003E5__3++;
				goto IL_033d;
				IL_0244:
				gameObject = awaiter.GetResult();
				_003C_003E7__wrap4[_003C_003E7__wrap5] = gameObject;
				_003C_003E7__wrap4 = null;
				int modelEffectResourceId = APIUILottery.GetModelEffectResourceId(GetQuality(_003Cpod_003E5__4));
				_003C_003E7__wrap4 = lotterySceneModule._effectPrefabs;
				_003C_003E7__wrap5 = _003Ci_003E5__3;
				if (modelEffectResourceId == 0)
				{
					gameObject = null;
					goto IL_0302;
				}
				awaiter = lotterySceneModule.LoadResourcePrefab(modelEffectResourceId, version).GetAwaiter();
				if (!awaiter.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				goto IL_02f9;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CLoadResourcePrefab_003Ed__72 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

		public LotterySceneModule _003C_003E4__this;

		public int resourceId;

		public int version;

		private CfgResource _003Ccfg_003E5__2;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LotterySceneModule lotterySceneModule = _003C_003E4__this;
			GameObject result;
			try
			{
				UniTask<GameObject>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e6;
				}
				if (!lotterySceneModule._resourcePrefabs.TryGetValue(resourceId, out var value))
				{
					_003Ccfg_003E5__2 = TableCenter.resource.Get(resourceId);
					if (_003Ccfg_003E5__2 == null || string.IsNullOrEmpty(_003Ccfg_003E5__2.Url))
					{
						throw new InvalidOperationException("抽奖资源表配置缺失：" + resourceId);
					}
					awaiter = lotterySceneModule._resLoader.LoadABAssetAwait<GameObject>(_003Ccfg_003E5__2.Url).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00e6;
				}
				result = value;
				goto end_IL_000e;
				IL_00e6:
				value = awaiter.GetResult();
				lotterySceneModule.ThrowIfInterrupted(version);
				if (value == null)
				{
					throw new InvalidOperationException("抽奖预设加载失败：" + _003Ccfg_003E5__2.Url);
				}
				lotterySceneModule._resourcePrefabs.Add(resourceId, value);
				result = value;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccfg_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccfg_003E5__2 = null;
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
	private struct _003CWaitForSceneHud_003Ed__74 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IQIGame.Onigao.Game.UIInteractResult<int>> _003C_003Et__builder;

		public LotterySceneModule _003C_003E4__this;

		public int version;

		private UniTask<IQIGame.Onigao.Game.UIInteractResult<int>>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LotterySceneModule lotterySceneModule = _003C_003E4__this;
			IQIGame.Onigao.Game.UIInteractResult<int> result;
			try
			{
				UniTask<IQIGame.Onigao.Game.UIInteractResult<int>>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0098;
				}
				UILotterySceneHud interactTaskUI = ManagerCenter.UI.GetInteractTaskUI<UILotterySceneHud>();
				if (interactTaskUI != null)
				{
					awaiter = interactTaskUI.AwaitOperation().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0098;
				}
				lotterySceneModule.CancelPresentation();
				result = new IQIGame.Onigao.Game.UIInteractResult<int>
				{
					type = IQIGame.Onigao.Game.UIInteractResultType.BreakCancel
				};
				goto end_IL_000e;
				IL_0098:
				IQIGame.Onigao.Game.UIInteractResult<int> result2 = awaiter.GetResult();
				if (result2.type == IQIGame.Onigao.Game.UIInteractResultType.Success && result2.value == 0 && !lotterySceneModule._canceled && version == lotterySceneModule._playVersion)
				{
					lotterySceneModule.OnSkip();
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
	private struct _003CPlayOpening_003Ed__76 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public LotterySceneModule _003C_003E4__this;

		public bool hasGold;

		public bool firstRound;

		public int version;

		private UniTask<IQIGame.Onigao.Game.UIInteractResultType> _003Coperation_003E5__2;

		private bool _003CendStarted_003E5__3;

		private bool _003CroundReset_003E5__4;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

		private UniTask<IQIGame.Onigao.Game.UIInteractResultType>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LotterySceneModule lotterySceneModule = _003C_003E4__this;
			bool result2;
			try
			{
				if ((uint)num > 1u)
				{
					lotterySceneModule._openingPending = true;
				}
				try
				{
					UniTask<IQIGame.Onigao.Game.UIInteractResultType>.Awaiter awaiter;
					if (num != 0)
					{
						if (num != 1)
						{
							_003Coperation_003E5__2 = GameScenePlayUtil.PlayTempVideo(APIUILottery.GetOpeningVideoPath(hasGold));
							_003CendStarted_003E5__3 = !firstRound;
							_003CroundReset_003E5__4 = false;
							goto IL_018d;
						}
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01f4;
					}
					Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0186;
					IL_018d:
					if (_003Coperation_003E5__2.Status == UniTaskStatus.Pending)
					{
						if (lotterySceneModule._canceled || lotterySceneModule._skipRequested)
						{
							lotterySceneModule.CloseOpening();
						}
						else if (!_003CroundReset_003E5__4)
						{
							CriManaMovieControllerForUI criManaMovieControllerForUI = (ManagerCenter.UI.IsWindowShowing<UITempVideo>() ? ManagerCenter.UI.GetInteractTaskUI<UITempVideo>() : null)?.gameObject.GetComponentInChildren<CriManaMovieControllerForUI>(includeInactive: true);
							if (criManaMovieControllerForUI != null && criManaMovieControllerForUI.player != null && criManaMovieControllerForUI.player.status == Player.Status.Playing)
							{
								lotterySceneModule.CloseReward();
								lotterySceneModule.ClearRoundObjects(clearPrefabs: false);
								_003CroundReset_003E5__4 = true;
								if (!_003CendStarted_003E5__3)
								{
									lotterySceneModule._loadingEffect.curPlayStage = EffectControlBehaviour.EEffectStageType.End;
									_003CendStarted_003E5__3 = true;
								}
								SetSkipVisible(visible: true);
							}
						}
						if (((lotterySceneModule._loadingEffect != null) & _003CendStarted_003E5__3) && lotterySceneModule._loadingEffect.isEnd)
						{
							lotterySceneModule._loadingObject.SetActive(value: false);
						}
						awaiter2 = UniTask.Yield().GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_0186;
					}
					awaiter = _003Coperation_003E5__2.GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_01f4;
					IL_0186:
					awaiter2.GetResult();
					goto IL_018d;
					IL_01f4:
					IQIGame.Onigao.Game.UIInteractResultType result = awaiter.GetResult();
					lotterySceneModule.ThrowIfInterrupted(version);
					if (result == IQIGame.Onigao.Game.UIInteractResultType.BreakCancel && !lotterySceneModule._skipRequested)
					{
						lotterySceneModule.CancelPresentation();
						throw new OperationCanceledException();
					}
					if (!_003CroundReset_003E5__4)
					{
						lotterySceneModule.CloseReward();
						lotterySceneModule.ClearRoundObjects(clearPrefabs: false);
					}
					if (result == IQIGame.Onigao.Game.UIInteractResultType.Fail)
					{
						LogGame.LogWarning("抽奖 Opening 播放失败，直接展示本次已获得的奖励。");
					}
					if (lotterySceneModule._loadingObject != null)
					{
						lotterySceneModule._loadingObject.SetActive(value: false);
					}
					result2 = result != IQIGame.Onigao.Game.UIInteractResultType.Fail;
				}
				finally
				{
					if (num < 0)
					{
						lotterySceneModule._openingPending = false;
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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

	private const int MaxRewardCount = 10;

	private const string CameraRootName = "LotteryCamera";

	private const string DirectorRootName = "Timeline";

	private const string PointRootName = "Lottery_Point";

	private const string PointNamePrefix = "Lottery_Point";

	private const string GoldSceneEffectName = "FX_chouka_01";

	private const string NormalSceneEffectName = "FX_chouka_02";

	private const string GoldTrackName = "彩色";

	private const string NormalTrackName = "普通";

	private static readonly int MainTextureId = Shader.PropertyToID("_MainTex");

	public readonly LotterySceneLoader _sceneLoader = new LotterySceneLoader();

	private readonly Transform[] _points = new Transform[10];

	private readonly GameObject[] _models = new GameObject[10];

	private readonly GameObject[] _modelEffects = new GameObject[10];

	private readonly GameObject[] _modelPrefabs = new GameObject[10];

	private readonly GameObject[] _effectPrefabs = new GameObject[10];

	private readonly int[] _resultOrder = new int[10];

	private readonly uint[] _effectTimers = new uint[10];

	private readonly Dictionary<int, GameObject> _resourcePrefabs = new Dictionary<int, GameObject>();

	private readonly List<GameObject> _sceneRoots = new List<GameObject>(12);

	private readonly List<LoadingScreenShot> _screenshots = new List<LoadingScreenShot>(2);

	private readonly List<Animation> _animations = new List<Animation>(4);

	private readonly MaterialPropertyBlock _propertyBlock = new MaterialPropertyBlock();

	private readonly Func<UniTask> _prepareScene;

	private readonly Action _closeAllHandler;

	private ResLoader _resLoader;

	private Camera _camera;

	private bool _addedUICamera;

	private PlayableDirector _director;

	private TrackAsset _goldTrack;

	private TrackAsset _normalTrack;

	private bool _goldTrackWasMuted;

	private bool _normalTrackWasMuted;

	private GameObject _goldSceneEffect;

	private GameObject _normalSceneEffect;

	private GameObject _stagingRoot;

	private GameObject _loadingObject;

	private EffectControlBehaviour _loadingEffect;

	private GameObject _blackMask;

	private GameObject _blackLoop;

	private GameObject _blackEnd;

	private ISceneController _sourceSceneController;

	private int _playVersion;

	private int _roundVersion;

	private int _pendingModelEffects;

	private uint _sequenceTimer;

	private bool _canceled;

	private bool _skipRequested;

	private bool _openingPending;

	private bool _scenePrepared;

	private bool _baseSceneHidden;

	private bool _lotteryClosed;

	private bool _main2DClosed;

	private bool _completeOnLeave;

	public bool isInScene { get; private set; }

	public bool isPresenting { get; private set; }

	private LotterySceneModule()
	{
		_prepareScene = PrepareScene;
		_closeAllHandler = OnCloseAllWindow;
	}

	public async UniTask PlayPresentationAsync(List<LotteryCardPOD> results, int lotteryCid)
	{
		if (isPresenting || results == null || results.Count == 0)
		{
			return;
		}
		isPresenting = true;
		_canceled = false;
		_main2DClosed = false;
		_completeOnLeave = false;
		int version = ++_playVersion;
		int drawCount = results.Count;
		_sourceSceneController = GetCurrentSceneController();
		ManagerCenter.UI.onCloseAll += _closeAllHandler;
		try
		{
			_ = 10;
			try
			{
				_resLoader = ResLoader.Create();
				await PreparePresentationObjects(version);
				await ShowLoadingStart(version);
				ThrowIfInterrupted(version);
				_main2DClosed = ManagerCenter.UI.IsWindowShowing<UIMain2D>();
				if (_main2DClosed)
				{
					ManagerCenter.UI.CloseWindow<UIMain2D>();
				}
				_lotteryClosed = true;
				ManagerCenter.UI.CloseWindow<UILottery>();
				isInScene = true;
				await LoadLotteryScene(version);
				ThrowIfInterrupted(version);
				if (!_scenePrepared)
				{
					throw new InvalidOperationException("抽奖场景未完成初始化，不能开始演播。");
				}
				_baseSceneHidden = true;
				MsgDispatcher.Broadcast(MsgEventType.LotterySceneShow, arg1: true);
				bool firstRound = true;
				do
				{
					ThrowIfInterrupted(version);
					bool hasGold = await PrepareRound(results, version);
					await EnsureSceneHud(version);
					UniTask<IQIGame.Onigao.Game.UIInteractResult<int>> hudOperation = WaitForSceneHud(version);
					bool roundFinished = false;
					try
					{
						bool openingSucceeded = await PlayOpening(hasGold, firstRound, version);
						firstRound = false;
						ThrowIfInterrupted(version);
						if (openingSucceeded && !_skipRequested)
						{
							await PlaySceneResults(results.Count, hasGold, 6.5f, version);
						}
						ThrowIfInterrupted(version);
						await FinishRoundForResult(hasGold, version);
						if (!_skipRequested)
						{
							UILotterySceneHud interactTaskUI = ManagerCenter.UI.GetInteractTaskUI<UILotterySceneHud>();
							if (interactTaskUI == null)
							{
								CancelPresentation();
								throw new OperationCanceledException();
							}
							if (openingSucceeded)
							{
								interactTaskUI.SetConfirmVisible(visible: true);
							}
							else
							{
								interactTaskUI.CompleteForResult();
							}
						}
						roundFinished = true;
					}
					finally
					{
						if (!roundFinished)
						{
							ManagerCenter.UI.CloseWindow<UILotterySceneHud>();
						}
						IQIGame.Onigao.Game.UIInteractResult<int> uIInteractResult = await hudOperation;
						if (roundFinished && uIInteractResult.type != IQIGame.Onigao.Game.UIInteractResultType.Success)
						{
							CancelPresentation();
						}
					}
					ThrowIfInterrupted(version);
					results = await AwaitRedraw(results, lotteryCid, drawCount, version);
				}
				while (results != null);
				_completeOnLeave = true;
				await ReturnToLottery(lotteryCid, version);
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception e)
			{
				LogGame.LogException(e);
				if (!_canceled && _lotteryClosed)
				{
					_completeOnLeave = true;
				}
			}
		}
		finally
		{
			try
			{
				await UniTask.Yield();
				try
				{
					await CompletePresentation(lotteryCid);
				}
				finally
				{
					await CleanupPresentation();
				}
			}
			finally
			{
				try
				{
					NotifySceneLeft();
				}
				catch (Exception e2)
				{
					LogGame.LogException(e2);
				}
				_sourceSceneController = null;
				_completeOnLeave = false;
				ManagerCenter.UI.onCloseAll -= _closeAllHandler;
				isPresenting = false;
			}
		}
	}

	[AsyncStateMachine(typeof(_003CAwaitRedraw_003Ed__64))]
	private UniTask<List<LotteryCardPOD>> AwaitRedraw(List<LotteryCardPOD> results, int lotteryCid, int drawCount, int version)
	{
		_003CAwaitRedraw_003Ed__64 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<LotteryCardPOD>>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.results = results;
		stateMachine.lotteryCid = lotteryCid;
		stateMachine.drawCount = drawCount;
		stateMachine.version = version;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static bool HasDrawCount(CfgLottery cfg, int count)
	{
		List<LotteryData> lotterys = GameDataCenter.PlayerData.lotterys;
		for (int i = 0; i < lotterys.Count; i++)
		{
			if (lotterys.get_Item(i).lotteryCid == cfg.Id)
			{
				return cfg.DailyCount - lotterys.get_Item(i).todayCount >= count;
			}
		}
		return cfg.DailyCount >= count;
	}

	private async UniTask PreparePresentationObjects(int version)
	{
		_stagingRoot = new GameObject("LotteryPreparation");
		_stagingRoot.transform.SetParent(ManagerCenter.UI.transform, worldPositionStays: false);
		_stagingRoot.SetActive(value: false);
		string text = TableCenter.resource.Get(100064)?.Url;
		if (text == null)
		{
			throw new InvalidOperationException("抽奖 loading 预设加载失败。");
		}
		GameObject gameObject = await _resLoader.LoadABAssetAwait<GameObject>(text);
		ThrowIfInterrupted(version);
		if (gameObject == null)
		{
			throw new InvalidOperationException("抽奖 loading 预设加载失败。");
		}
		_loadingObject = UnityEngine.Object.Instantiate(gameObject, _stagingRoot.transform, worldPositionStays: false);
		_loadingObject.GetComponentsInChildren(includeInactive: true, _screenshots);
		for (int i = 0; i < _screenshots.Count; i++)
		{
			LoadingScreenShot loadingScreenShot = _screenshots.get_Item(i);
			loadingScreenShot.enabled = false;
			List<ParticleSystem> shotMartial = loadingScreenShot._shotMartial;
			if (shotMartial == null)
			{
				continue;
			}
			for (int j = 0; j < shotMartial.Count; j++)
			{
				if (!(shotMartial.get_Item(j) == null))
				{
					ParticleSystemRenderer component = shotMartial.get_Item(j).GetComponent<ParticleSystemRenderer>();
					if (!(component == null))
					{
						component.GetPropertyBlock(_propertyBlock);
						_propertyBlock.SetTexture(MainTextureId, Texture2D.blackTexture);
						component.SetPropertyBlock(_propertyBlock);
						_propertyBlock.Clear();
					}
				}
			}
		}
		_screenshots.Clear();
		_loadingEffect = _loadingObject.GetComponent<EffectControlBehaviour>();
		if (_loadingEffect == null || !_loadingEffect.threePart)
		{
			throw new InvalidOperationException("抽奖 loading 缺少三段式 EffectControlBehaviour。");
		}
		_loadingObject.SetActive(value: false);
		_loadingObject.transform.SetParent(ManagerCenter.UI.loadingEfxRoot, worldPositionStays: false);
		GameObject gameObject2 = null;
		if (_sourceSceneController is MainCitySceneCtrl mainCitySceneCtrl)
		{
			gameObject2 = mainCitySceneCtrl.GetFadeOutEfxPrefab();
		}
		else if (_sourceSceneController is LevelPlaySceneCtrl levelPlaySceneCtrl)
		{
			gameObject2 = levelPlaySceneCtrl.GetFadeOutEfxPrefab();
		}
		if (gameObject2 == null)
		{
			throw new InvalidOperationException("当前主城/关卡没有可用的抽奖返回黑屏资源。");
		}
		_blackMask = UnityEngine.Object.Instantiate(gameObject2);
		Canvas component2 = _blackMask.GetComponent<Canvas>();
		component2.sortingLayerName = EUILayer.Top.ToString();
		component2.sortingOrder = 32767;
		_blackLoop = _blackMask.transform.Find("Loop")?.gameObject;
		_blackEnd = _blackMask.transform.Find("End")?.gameObject;
		if (_blackLoop == null || _blackEnd == null)
		{
			throw new InvalidOperationException("抽奖返回黑屏缺少 Loop 或 End 节点。");
		}
		_blackLoop.SetActive(value: false);
		_blackEnd.SetActive(value: false);
		_blackMask.SetActive(value: false);
	}

	private async UniTask ShowLoadingStart(int version)
	{
		_loadingEffect.loop = true;
		_loadingObject.SetActive(value: true);
		_loadingEffect.PlayAutoUpdate(EffectControlBehaviour.EEffectStageType.Start);
		while (_loadingEffect.curPlayStage == EffectControlBehaviour.EEffectStageType.Start)
		{
			ThrowIfInterrupted(version);
			await UniTask.Yield();
		}
	}

	private UniTask PrepareScene()
	{
		if (_canceled)
		{
			return UniTask.CompletedTask;
		}
		Scene sceneByName = SceneManager.GetSceneByName(APIUILottery.GetSceneName());
		if (!sceneByName.IsValid() || !sceneByName.isLoaded)
		{
			throw new InvalidOperationException("抽奖场景没有加载成功。");
		}
		_sceneRoots.Clear();
		sceneByName.GetRootGameObjects(_sceneRoots);
		GameObject gameObject = FindSceneRoot("LotteryCamera");
		GameObject gameObject2 = FindSceneRoot("Timeline");
		GameObject gameObject3 = FindSceneRoot("Lottery_Point");
		if (gameObject == null || gameObject2 == null || gameObject3 == null)
		{
			throw new InvalidOperationException("抽奖场景缺少 LotteryCamera、Timeline 或 Lottery_Point。");
		}
		_camera = gameObject.GetComponentInChildren<Camera>(includeInactive: true);
		_director = gameObject2.GetComponentInChildren<PlayableDirector>(includeInactive: true);
		if (_camera == null || _director == null)
		{
			throw new InvalidOperationException("抽奖场景缺少 Camera 或 PlayableDirector。");
		}
		List<Camera> cameraStack = _camera.GetUniversalAdditionalCameraData().cameraStack;
		_addedUICamera = !cameraStack.Contains(ManagerCenter.UI.UICamera);
		if (_addedUICamera)
		{
			cameraStack.Add(ManagerCenter.UI.UICamera);
		}
		_director.Stop();
		_director.playOnAwake = false;
		_director.extrapolationMode = DirectorWrapMode.Hold;
		_goldSceneEffect = gameObject.transform.Find("FX_chouka_01")?.gameObject;
		_normalSceneEffect = gameObject.transform.Find("FX_chouka_02")?.gameObject;
		if (_goldSceneEffect == null || _normalSceneEffect == null)
		{
			throw new InvalidOperationException("LotteryCamera 缺少 FX_chouka_01 或 FX_chouka_02。");
		}
		_goldSceneEffect.SetActive(value: false);
		_normalSceneEffect.SetActive(value: false);
		for (int i = 0; i < 10; i++)
		{
			_points[i] = gameObject3.transform.Find("Lottery_Point" + (i + 1));
			if (_points[i] == null)
			{
				throw new InvalidOperationException("抽奖挂点缺失：" + "Lottery_Point" + (i + 1));
			}
		}
		foreach (TrackAsset rootTrack in ((_director.playableAsset as TimelineAsset) ?? throw new InvalidOperationException("抽奖 PlayableDirector 没有 TimelineAsset。")).GetRootTracks())
		{
			if (rootTrack.name == "彩色")
			{
				_goldTrack = rootTrack;
			}
			else if (rootTrack.name == "普通")
			{
				_normalTrack = rootTrack;
			}
		}
		if (_goldTrack == null || _normalTrack == null)
		{
			throw new InvalidOperationException("抽奖 Timeline 缺少彩色/普通分组。");
		}
		_goldTrackWasMuted = _goldTrack.muted;
		_normalTrackWasMuted = _normalTrack.muted;
		GameObject gameObject4 = FindSceneRoot("EventSystem");
		if (gameObject4 != null)
		{
			gameObject4.SetActive(value: false);
		}
		_scenePrepared = true;
		return UniTask.CompletedTask;
	}

	private GameObject FindSceneRoot(string rootName)
	{
		for (int i = 0; i < _sceneRoots.Count; i++)
		{
			if (_sceneRoots.get_Item(i).name == rootName)
			{
				return _sceneRoots.get_Item(i);
			}
		}
		return null;
	}

	private static int GetQuality(LotteryCardPOD pod)
	{
		CfgLotteryCard cfgLotteryCard = TableCenter.lotteryCard.Get(pod.cardId);
		if (cfgLotteryCard.HeroId == 0)
		{
			return TableCenter.item.Get(cfgLotteryCard.ItemId).Quality;
		}
		return TableCenter.hero.Get(cfgLotteryCard.HeroId).GetEquivalentQuality();
	}

	[AsyncStateMachine(typeof(_003CPrepareRound_003Ed__71))]
	private UniTask<bool> PrepareRound(List<LotteryCardPOD> results, int version)
	{
		_003CPrepareRound_003Ed__71 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.results = results;
		stateMachine.version = version;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadResourcePrefab_003Ed__72))]
	private UniTask<GameObject> LoadResourcePrefab(int resourceId, int version)
	{
		_003CLoadResourcePrefab_003Ed__72 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<GameObject>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.resourceId = resourceId;
		stateMachine.version = version;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private async UniTask EnsureSceneHud(int version)
	{
		ThrowIfInterrupted(version);
		if (!ManagerCenter.UI.IsWindowShowing<UILotterySceneHud>())
		{
			bool flag = await ManagerCenter.UI.ShowWindowAsync<UILotterySceneHud>();
			ThrowIfInterrupted(version);
			if (!flag)
			{
				CancelPresentation();
				throw new OperationCanceledException();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CWaitForSceneHud_003Ed__74))]
	private UniTask<IQIGame.Onigao.Game.UIInteractResult<int>> WaitForSceneHud(int version)
	{
		_003CWaitForSceneHud_003Ed__74 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<IQIGame.Onigao.Game.UIInteractResult<int>>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.version = version;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static void SetSkipVisible(bool visible)
	{
		ManagerCenter.UI.GetInteractTaskUI<UILotterySceneHud>()?.SetSkipVisible(visible);
	}

	[AsyncStateMachine(typeof(_003CPlayOpening_003Ed__76))]
	private UniTask<bool> PlayOpening(bool hasGold, bool firstRound, int version)
	{
		_003CPlayOpening_003Ed__76 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.hasGold = hasGold;
		stateMachine.firstRound = firstRound;
		stateMachine.version = version;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void ConfigureTimeline(bool hasGold)
	{
		_director.Stop();
		_goldTrack.muted = !hasGold;
		_normalTrack.muted = hasGold;
		_director.RebuildGraph();
		_director.time = 0.0;
		_director.Evaluate();
	}

	private async UniTask PlaySceneResults(int count, bool hasGold, float firstModelDelay, int version)
	{
		ConfigureTimeline(hasGold);
		_goldSceneEffect.SetActive(hasGold);
		_normalSceneEffect.SetActive(!hasGold);
		_director.Play();
		int round = _roundVersion;
		await WaitSequence(firstModelDelay, version);
		for (int i = 0; i < count; i++)
		{
			if (_skipRequested)
			{
				break;
			}
			ThrowIfInterrupted(version);
			GameObject gameObject = UnityEngine.Object.Instantiate(_modelPrefabs[i], _points[i], worldPositionStays: false);
			_models[i] = gameObject;
			gameObject.GetComponentsInChildren(includeInactive: true, _animations);
			for (int j = 0; j < _animations.Count; j++)
			{
				if (_animations.get_Item(j).clip != null)
				{
					_animations.get_Item(j).Play();
				}
			}
			_animations.Clear();
			_pendingModelEffects++;
			PlayModelEffectLater(i, version, round).Forget();
			if (i + 1 < count)
			{
				await WaitSequence(0.3f, version);
			}
		}
		while (!_skipRequested && (_pendingModelEffects > 0 || (_director != null && _director.time < _director.duration)))
		{
			ThrowIfInterrupted(version);
			await UniTask.Yield();
		}
	}

	private async UniTaskVoid PlayModelEffectLater(int index, int version, int round)
	{
		uint timer = 0u;
		try
		{
			timer = ManagerCenter.Timer.StartOneTimer(1f);
			_effectTimers[index] = timer;
			await timer.AwaitTimer();
			if (_effectTimers[index] == timer)
			{
				_effectTimers[index] = 0u;
			}
			if (_canceled || _skipRequested || version != _playVersion || round != _roundVersion)
			{
				return;
			}
			GameObject gameObject = _effectPrefabs[index];
			if (!(gameObject == null) && !(_models[index] == null))
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, _points[index], worldPositionStays: false);
				_modelEffects[index] = gameObject2;
				EffectControlBehaviour component = gameObject2.GetComponent<EffectControlBehaviour>();
				if (component != null)
				{
					component.PlayAutoUpdate(EffectControlBehaviour.EEffectStageType.All);
				}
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
			if (_effectTimers[index] == timer)
			{
				_effectTimers[index] = 0u;
			}
			_pendingModelEffects--;
		}
	}

	private async UniTask WaitSequence(float seconds, int version)
	{
		ThrowIfInterrupted(version);
		if (_skipRequested || seconds <= 0f)
		{
			return;
		}
		uint timer = (_sequenceTimer = ManagerCenter.Timer.StartOneTimer(seconds));
		try
		{
			await timer.AwaitTimer();
			ThrowIfInterrupted(version);
		}
		finally
		{
			if (_sequenceTimer == timer)
			{
				_sequenceTimer = 0u;
			}
		}
	}

	private async UniTask FinishRoundForResult(bool hasGold, int version)
	{
		SetSkipVisible(visible: false);
		StopRoundTimers(complete: true);
		while (_pendingModelEffects > 0)
		{
			ThrowIfInterrupted(version);
			await UniTask.Yield();
		}
		ThrowIfInterrupted(version);
		_goldSceneEffect.SetActive(value: false);
		_normalSceneEffect.SetActive(value: false);
		ConfigureTimeline(hasGold);
		_director.time = _director.duration;
		_director.Evaluate();
		_director.Pause();
	}

	private void OnSkip()
	{
		if (!_canceled && !_skipRequested)
		{
			_skipRequested = true;
			SetSkipVisible(visible: false);
			StopRoundTimers(complete: true);
			CloseOpening();
		}
	}

	private void StopRoundTimers(bool complete)
	{
		uint sequenceTimer = _sequenceTimer;
		_sequenceTimer = 0u;
		if (sequenceTimer != 0)
		{
			sequenceTimer.StopTimer(complete);
		}
		for (int i = 0; i < _effectTimers.Length; i++)
		{
			sequenceTimer = _effectTimers[i];
			_effectTimers[i] = 0u;
			if (sequenceTimer != 0)
			{
				sequenceTimer.StopTimer(complete);
			}
		}
	}

	private void OnCloseAllWindow()
	{
		_completeOnLeave = false;
		CancelPresentation();
	}

	private void CancelPresentation()
	{
		if (isPresenting && !_canceled)
		{
			_canceled = true;
			_playVersion++;
			if (_loadingObject != null)
			{
				_loadingObject.SetActive(value: false);
			}
			if (_blackMask != null)
			{
				_blackMask.SetActive(value: false);
			}
			StopRoundTimers(complete: false);
			ClosePresentationWindows();
			ManagerCenter.UI.CloseWindow<UIConfirmCost>();
			ManagerCenter.UI.CloseWindow<UIConfirmItem>();
			ManagerCenter.UI.CloseWindow<UIBuyPanel>();
			if (!_completeOnLeave)
			{
				ManagerCenter.UI.CloseWindow<UILottery>();
				ManagerCenter.UI.CloseWindow<UIMain2D>();
			}
		}
	}

	public async UniTask LeaveScene(bool completeLotteryFlow)
	{
		if (isPresenting)
		{
			if (!completeLotteryFlow || (!_canceled && !_completeOnLeave))
			{
				_completeOnLeave = completeLotteryFlow;
				CancelPresentation();
			}
			while (isPresenting)
			{
				await UniTask.Yield();
			}
		}
	}

	private async UniTask CompletePresentation(int lotteryCid)
	{
		if (!_completeOnLeave || !_lotteryClosed || !IsSourceSceneValid())
		{
			return;
		}
		_canceled = false;
		int playVersion = _playVersion;
		try
		{
			await ReturnToLottery(lotteryCid, playVersion);
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
	}

	private void NotifySceneLeft()
	{
		if (_baseSceneHidden)
		{
			_baseSceneHidden = false;
			if (IsSourceSceneValid())
			{
				MsgDispatcher.Broadcast(MsgEventType.LotterySceneShow, arg1: false);
			}
		}
	}

	private void ThrowIfInterrupted(int version)
	{
		if (_canceled || version != _playVersion || !IsSourceSceneValid())
		{
			throw new OperationCanceledException();
		}
	}

	private void CloseOpening()
	{
		if (_openingPending)
		{
			_openingPending = false;
			ManagerCenter.UI.CloseWindow<UITempVideo>();
		}
	}

	private void CloseReward()
	{
		ManagerCenter.UI.CloseWindow<UILotteryRewardList>();
	}

	private static ISceneController GetCurrentSceneController()
	{
		if (Singleton<GameplayAreaManager>.Instance.curAreaType == GameplayAreaType.MainCity)
		{
			return Singleton<MainCityModule>.Instance.mainController?.regionCtrl?.sceneCtrl;
		}
		if (Singleton<GameplayAreaManager>.Instance.curAreaType == GameplayAreaType.Level)
		{
			return Singleton<LevelPlayModule>.Instance.levelPlay?.regionCtrl?.sceneCtrl;
		}
		return null;
	}

	private bool IsSourceSceneValid()
	{
		if (_sourceSceneController is MainCitySceneCtrl mainCitySceneCtrl)
		{
			return mainCitySceneCtrl.regionCtrl.isValid;
		}
		if (_sourceSceneController is LevelPlaySceneCtrl levelPlaySceneCtrl)
		{
			return levelPlaySceneCtrl.regionCtrl.isValid;
		}
		return false;
	}

	private bool IsSourceSceneRestoring()
	{
		if (_sourceSceneController is MainCitySceneCtrl mainCitySceneCtrl)
		{
			return mainCitySceneCtrl.regionCtrl.isShowingSceneAndUI;
		}
		return ((LevelPlaySceneCtrl)_sourceSceneController).regionCtrl.isShowingSceneAndUI;
	}

	private async UniTask ReturnToLottery(int lotteryCid, int version)
	{
		ThrowIfInterrupted(version);
		_skipRequested = false;
		SetSkipVisible(visible: false);
		_blackEnd.SetActive(value: false);
		_blackLoop.SetActive(value: true);
		_blackMask.SetActive(value: true);
		CloseReward();
		if (_baseSceneHidden)
		{
			NotifySceneLeft();
			while (IsSourceSceneRestoring())
			{
				ThrowIfInterrupted(version);
				await UniTask.Yield();
			}
		}
		ThrowIfInterrupted(version);
		await UniTask.NextFrame();
		ThrowIfInterrupted(version);
		ClearRoundObjects();
		await UnloadLotteryScene();
		ThrowIfInterrupted(version);
		await UniTask.NextFrame();
		ThrowIfInterrupted(version);
		if (_main2DClosed && !ManagerCenter.UI.IsWindowShowing<UIMain2D>())
		{
			bool flag = await ManagerCenter.UI.ShowWindowAsync<UIMain2D>();
			ThrowIfInterrupted(version);
			if (!flag || !ManagerCenter.UI.IsWindowShowing<UIMain2D>())
			{
				throw new InvalidOperationException("恢复抽奖前的 UIMain2D 失败。");
			}
		}
		_main2DClosed = false;
		bool flag2 = await ManagerCenter.UI.ShowWindowAsync<UILottery>(UD_Lottery.Create(0, lotteryCid));
		ThrowIfInterrupted(version);
		if (!flag2 || !ManagerCenter.UI.IsWindowShowing<UILottery>())
		{
			throw new InvalidOperationException("返回抽奖界面失败。");
		}
		_lotteryClosed = false;
		_blackLoop.SetActive(value: false);
		_blackEnd.SetActive(value: true);
		await WaitSequence(0.5f, version);
		_blackMask.SetActive(value: false);
	}

	private async UniTask LoadLotteryScene(int version)
	{
		string sceneName = APIUILottery.GetSceneName();
		bool canvasesInitialized = false;
		Exception canvasInitializationError = null;
		SceneManager.sceneLoaded += OnSceneLoaded;
		try
		{
			_sceneLoader.AddAsyncPreload(_prepareScene);
			await ManagerCenter.Scene.LoadAbSceneAsync(sceneName, LoadSceneMode.Additive, _sceneLoader);
		}
		finally
		{
			SceneManager.sceneLoaded -= OnSceneLoaded;
		}
		if (canvasInitializationError != null)
		{
			throw new InvalidOperationException("抽奖场景 Canvas 初始化失败。", canvasInitializationError);
		}
		ThrowIfInterrupted(version);
		if (!canvasesInitialized)
		{
			throw new InvalidOperationException("抽奖场景加载未触发 Canvas 初始化，不能开始演播。");
		}
		void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			if (scene.name != sceneName || mode != LoadSceneMode.Additive)
			{
				return;
			}
			try
			{
				_sceneRoots.Clear();
				scene.GetRootGameObjects(_sceneRoots);
				InitializeSceneCanvases();
				canvasesInitialized = true;
			}
			catch (Exception ex)
			{
				canvasInitializationError = ex;
			}
		}
	}

	private void InitializeSceneCanvases()
	{
		Camera uICamera = ManagerCenter.UI.UICamera;
		List<Canvas> list = ListPool<Canvas>.Get();
		try
		{
			foreach (GameObject sceneRoot in _sceneRoots)
			{
				sceneRoot.GetComponentsInChildren(includeInactive: true, list);
				foreach (Canvas item in list)
				{
					item.worldCamera = uICamera;
				}
				list.Clear();
			}
		}
		finally
		{
			ListPool<Canvas>.Put(list);
		}
	}

	private void ClearRoundObjects(bool clearPrefabs = true)
	{
		_roundVersion++;
		StopRoundTimers(complete: true);
		if (_director != null)
		{
			_director.Stop();
		}
		if (_goldSceneEffect != null)
		{
			_goldSceneEffect.SetActive(value: false);
		}
		if (_normalSceneEffect != null)
		{
			_normalSceneEffect.SetActive(value: false);
		}
		for (int i = 0; i < 10; i++)
		{
			DestroyOwned(ref _modelEffects[i]);
			DestroyOwned(ref _models[i]);
			if (clearPrefabs)
			{
				_modelPrefabs[i] = null;
				_effectPrefabs[i] = null;
			}
		}
	}

	private async UniTask UnloadLotteryScene()
	{
		if (_scenePrepared)
		{
			if (_goldTrack != null)
			{
				_goldTrack.muted = _goldTrackWasMuted;
			}
			if (_normalTrack != null)
			{
				_normalTrack.muted = _normalTrackWasMuted;
			}
		}
		if (_camera != null && _addedUICamera)
		{
			_camera.GetUniversalAdditionalCameraData().cameraStack.Remove(ManagerCenter.UI.UICamera);
		}
		_addedUICamera = false;
		_camera = null;
		_director = null;
		_goldTrack = null;
		_normalTrack = null;
		_goldSceneEffect = null;
		_normalSceneEffect = null;
		Array.Clear(_points, 0, _points.Length);
		_sceneRoots.Clear();
		Scene sceneByName = SceneManager.GetSceneByName(APIUILottery.GetSceneName());
		if (isInScene && sceneByName.IsValid() && sceneByName.isLoaded)
		{
			AsyncOperation asyncOperation = ManagerCenter.Scene.UnloadSceneAsync(APIUILottery.GetSceneName());
			if (asyncOperation != null)
			{
				await asyncOperation;
			}
		}
		isInScene = false;
		_scenePrepared = false;
	}

	private void ClosePresentationWindows()
	{
		_openingPending = false;
		try
		{
			ManagerCenter.UI.CloseWindow<UITempVideo>();
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		try
		{
			CloseReward();
		}
		catch (Exception e2)
		{
			LogGame.LogException(e2);
		}
		try
		{
			ManagerCenter.UI.CloseWindow<UILotterySceneHud>();
		}
		catch (Exception e3)
		{
			LogGame.LogException(e3);
		}
	}

	private async UniTask CleanupPresentation()
	{
		ClosePresentationWindows();
		try
		{
			ClearRoundObjects();
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		while (_pendingModelEffects > 0)
		{
			await UniTask.Yield();
		}
		try
		{
			await UnloadLotteryScene();
		}
		catch (Exception e2)
		{
			LogGame.LogException(e2);
		}
		_loadingEffect = null;
		_blackLoop = null;
		_blackEnd = null;
		DestroyOwned(ref _loadingObject);
		DestroyOwned(ref _blackMask);
		DestroyOwned(ref _stagingRoot);
		_animations.Clear();
		_screenshots.Clear();
		_resourcePrefabs.Clear();
		_propertyBlock.Clear();
		await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
		ResLoader resLoader = _resLoader;
		_resLoader = null;
		resLoader?.Put2Pool();
		isInScene = false;
		_scenePrepared = false;
		_lotteryClosed = false;
		_main2DClosed = false;
		_openingPending = false;
		if (GameDataCenter.PlayerData != null && !ManagerCenter.UI.IsWindowShowing<UILottery>())
		{
			ManagerCenter.Audio.RemoveBgm(103);
		}
	}

	private static void DestroyOwned(ref GameObject value)
	{
		GameObject gameObject = value;
		value = null;
		if (!(gameObject == null))
		{
			gameObject.SetActive(value: false);
			UnityEngine.Object.Destroy(gameObject);
		}
	}
}

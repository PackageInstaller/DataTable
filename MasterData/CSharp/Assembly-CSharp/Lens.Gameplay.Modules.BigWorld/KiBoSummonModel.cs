using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;
using UnityEngine.Pool;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoSummonModel : IClass
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass23_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CCreateModel_003Eg__ProcessModelCreation_007C1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass23_0 _003C_003E4__this;

			private _003C_003Ec__DisplayClass23_1 _003C_003E8__1;

			private IModel _003Cmodel_003E5__2;

			private UniTask<IModel>.Awaiter _003C_003Eu__1;

			private UniTask.Awaiter _003C_003Eu__2;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass23_0 obj = _003C_003E4__this;
				bool result2;
				try
				{
					UniTask.Awaiter awaiter;
					UniTask<IModel>.Awaiter awaiter2;
					if (num != 0)
					{
						if (num == 1)
						{
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_03e3;
						}
						_003C_003E8__1 = new _003C_003Ec__DisplayClass23_1();
						_003C_003E8__1.CS_0024_003C_003E8__locals1 = obj;
						awaiter2 = ModelManager.Get(obj.unitConfig.GetModelPath(obj.color).GetHashCode(), null, Vector3.zero, Quaternion.identity).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					else
					{
						awaiter2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					IModel result = awaiter2.GetResult();
					_003Cmodel_003E5__2 = result;
					if (!obj._003C_003E4__this.IsCanceled(_003Cmodel_003E5__2, obj.opId))
					{
						AzurWorld.Instance.SetGameObjectAttachToNode(_003Cmodel_003E5__2.gameObject, "[Node-BattleField]");
						float val = 0.3f;
						RenderBevAgent renderBevAgent = _003Cmodel_003E5__2.agentProxy.Get<RenderBevAgent>();
						renderBevAgent.ApplyFade(val, ERenderLayer.KiboSummon);
						renderBevAgent.ApplyOutlineFade(val, ERenderLayer.KiboSummon);
						BiologyAvatar componentInChildren = _003Cmodel_003E5__2.gameObject.GetComponentInChildren<BiologyAvatar>(includeInactive: true);
						if (!componentInChildren)
						{
							MJLog.LogError("{0} missing BiologyAvatar: {1}", _003Cmodel_003E5__2.gameObject.name, obj.path);
						}
						else
						{
							componentInChildren.SetTheoryLodLv(PartAsset.LodLv.lod2, ELodLayer.Preview);
							componentInChildren.SetStarColor(obj.starColor);
						}
						List<IEffect> list = CollectionPool<List<IEffect>, IEffect>.Get();
						_003Cmodel_003E5__2.Gets(ref list);
						List<IEffect>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								enumerator.Current.Agent.SetAlpha(0.3f, EffectConst.Sign.KiboSummon);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						CollectionPool<List<IEffect>, IEffect>.Release(list);
						_003Cmodel_003E5__2.transform.localScale = new Vector3(obj.unitConfig.GetModelScale().get_Item(0), obj.unitConfig.GetModelScale().get_Item(1), obj.unitConfig.GetModelScale().get_Item(2));
						if (_003Cmodel_003E5__2.transform.TryGetComponent<ModelControl>(out var component))
						{
							ICollider collider = component;
							if (collider != null)
							{
								collider.GetAllCollider((Collider collider2) =>
								{
									collider2.enabled = false;
								});
								goto IL_029c;
							}
						}
						Collider[] componentsInChildren = _003Cmodel_003E5__2.transform.GetComponentsInChildren<Collider>();
						for (int num2 = 0; num2 < componentsInChildren.Length; num2++)
						{
							componentsInChildren[num2].enabled = false;
						}
						goto IL_029c;
					}
					result2 = false;
					goto end_IL_000e;
					IL_03e3:
					awaiter.GetResult();
					if (!obj._003C_003E4__this.IsCanceled(_003Cmodel_003E5__2, obj.opId))
					{
						obj._003C_003E4__this.m_Model = _003Cmodel_003E5__2;
						obj.cb?.Invoke(obj._003C_003E4__this, _003Cmodel_003E5__2, obj.opId);
						result2 = true;
					}
					else
					{
						result2 = false;
					}
					goto end_IL_000e;
					IL_029c:
					_003C_003E8__1.playableAnimator = _003Cmodel_003E5__2.Get<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator>();
					_003C_003E8__1.playableAnimator.SetOverrideTypeId(0);
					_003C_003E8__1.playableAnimator.cullingMode = AnimatorCullingMode.CullCompletely;
					_003C_003E8__1.playableAnimator.updateMode = Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.UpdateMode.Normal;
					string text = (AzurAssets.CheckLocationValid(obj.unitConfig.animatorConfig[7]) ? obj.unitConfig.animatorConfig[7] : obj.unitConfig.animatorConfig[1]);
					obj._003C_003E4__this.m_animatorHash = text.GetHashCode();
					_003C_003E8__1.animatorLoadCompleted = false;
					AnimatorControllerManager.StoreOne(obj._003C_003E4__this.m_entityHandleForMark, new PreloadAnimatorData(text, new PriorityData(StateModeTypeMask.KiboBattle3CGround)), () =>
					{
						if (null == _003C_003E8__1.playableAnimator)
						{
							_003C_003E8__1.animatorLoadCompleted = true;
						}
						else
						{
							_003C_003E8__1.playableAnimator.SetControllerHash(_003C_003E8__1.CS_0024_003C_003E8__locals1._003C_003E4__this.m_animatorHash);
							_003C_003E8__1.playableAnimator.defaultAnimatorController = AnimatorControllerManager.Get(_003C_003E8__1.CS_0024_003C_003E8__locals1._003C_003E4__this.m_animatorHash);
							_003C_003E8__1.playableAnimator.SetBool(AnimParamHash.InBattle, value: true);
							_003C_003E8__1.playableAnimator.Play("Engage_Idle");
							_003C_003E8__1.animatorLoadCompleted = true;
						}
					});
					awaiter = UniTask.WaitUntil(() => _003C_003E8__1.animatorLoadCompleted).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_03e3;
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003E8__1 = null;
					_003Cmodel_003E5__2 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Cmodel_003E5__2 = null;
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

		public TDUnit unitConfig;

		public int color;

		public KiBoSummonModel _003C_003E4__this;

		public int opId;

		public string path;

		public int starColor;

		public Action<KiBoSummonModel, IModel, int> cb;

		public Func<UniTaskVoid> _003C_003E9__2;

		internal void _003CCreateModel_003Eb__0()
		{
			UniTask.Void(async () =>
			{
				bool arg = await ProcessModelCreation();
				_003C_003E4__this.allEndAction?.Invoke(arg, _003C_003E4__this);
			});
			[AsyncStateMachine(typeof(_003C_003CCreateModel_003Eg__ProcessModelCreation_007C1_003Ed))]
			UniTask<bool> ProcessModelCreation()
			{
				_003C_003CCreateModel_003Eg__ProcessModelCreation_007C1_003Ed stateMachine = default;
				stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
				stateMachine._003C_003E4__this = this;
				stateMachine._003C_003E1__state = -1;
				stateMachine._003C_003Et__builder.Start(ref stateMachine);
				return stateMachine._003C_003Et__builder.Task;
			}
		}

		internal async UniTaskVoid _003CCreateModel_003Eb__2()
		{
			bool arg = await ProcessModelCreation();
			_003C_003E4__this.allEndAction?.Invoke(arg, _003C_003E4__this);
			[AsyncStateMachine(typeof(_003C_003CCreateModel_003Eg__ProcessModelCreation_007C1_003Ed))]
			UniTask<bool> ProcessModelCreation()
			{
				_003C_003CCreateModel_003Eg__ProcessModelCreation_007C1_003Ed stateMachine = default;
				stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
				stateMachine._003C_003E4__this = this;
				stateMachine._003C_003E1__state = -1;
				stateMachine._003C_003Et__builder.Start(ref stateMachine);
				return stateMachine._003C_003Et__builder.Task;
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass23_1
	{
		public Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator playableAnimator;

		public bool animatorLoadCompleted;

		public _003C_003Ec__DisplayClass23_0 CS_0024_003C_003E8__locals1;

		internal void _003CCreateModel_003Eb__4()
		{
			if (null == playableAnimator)
			{
				animatorLoadCompleted = true;
				return;
			}
			playableAnimator.SetControllerHash(CS_0024_003C_003E8__locals1._003C_003E4__this.m_animatorHash);
			playableAnimator.defaultAnimatorController = AnimatorControllerManager.Get(CS_0024_003C_003E8__locals1._003C_003E4__this.m_animatorHash);
			playableAnimator.SetBool(AnimParamHash.InBattle, value: true);
			playableAnimator.Play("Engage_Idle");
			animatorLoadCompleted = true;
		}

		internal bool _003CCreateModel_003Eb__5()
		{
			return animatorLoadCompleted;
		}
	}

	private IModel m_Model;

	private int m_ConfigId;

	private BiologyAvatar m_AlphaComp;

	private static int m_OperationId;

	private int m_CurOpId;

	public Action<bool, KiBoSummonModel> allEndAction;

	private long m_modelHash;

	private long m_animatorHash;

	private EntityHandle m_entityHandleForMark;

	public KiBoSummonSystem.KiboSummonState kiboSummonState;

	public KiBoSummonData kiboSummonData = new KiBoSummonData();

	public Vector3 summonPos;

	public Quaternion summonRot;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		m_OperationId++;
		CancelOrReleaseModel(m_Model, m_OperationId);
		m_CurOpId = 0;
		m_Model = null;
		m_ConfigId = 0;
		allEndAction = null;
		m_modelHash = 0L;
		m_animatorHash = 0L;
		m_entityHandleForMark = null;
		kiboSummonState = KiBoSummonSystem.KiboSummonState.Storyinterrupt;
		kiboSummonData.OnReset();
		summonPos = Vector3.zero;
		summonRot = Quaternion.identity;
	}

	public int GetCurOpId()
	{
		return m_CurOpId;
	}

	public void CreateModel(int configId, int color, int starColor, Action<KiBoSummonModel, IModel, int> cb)
	{
		_003C_003Ec__DisplayClass23_0 CS_0024_003C_003E8__locals15 = new _003C_003Ec__DisplayClass23_0();
		CS_0024_003C_003E8__locals15.color = color;
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		CS_0024_003C_003E8__locals15.starColor = starColor;
		CS_0024_003C_003E8__locals15.cb = cb;
		m_modelHash = 0L;
		m_animatorHash = 0L;
		m_ConfigId = configId;
		CS_0024_003C_003E8__locals15.opId = ++m_OperationId;
		m_CurOpId = CS_0024_003C_003E8__locals15.opId;
		CS_0024_003C_003E8__locals15.unitConfig = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(TDBaseTable<TDPetTable, TDPet, int>.GetData(configId).unitId);
		CS_0024_003C_003E8__locals15.path = CS_0024_003C_003E8__locals15.unitConfig.GetModelPath(CS_0024_003C_003E8__locals15.color);
		m_modelHash = CS_0024_003C_003E8__locals15.path.GetHashCode();
		m_entityHandleForMark = EntityManager.ControllingEntity.entity.BindHandle;
		ModelManager.StoreOne(m_entityHandleForMark, m_modelHash, 1, CS_0024_003C_003E8__locals15.path, () =>
		{
			UniTask.Void(async () =>
			{
				bool arg = await ProcessModelCreation();
				CS_0024_003C_003E8__locals15._003C_003E4__this.allEndAction?.Invoke(arg, CS_0024_003C_003E8__locals15._003C_003E4__this);
			});
		});
		[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass23_0._003C_003CCreateModel_003Eg__ProcessModelCreation_007C1_003Ed))]
		UniTask<bool> ProcessModelCreation()
		{
			_003C_003Ec__DisplayClass23_0._003C_003CCreateModel_003Eg__ProcessModelCreation_007C1_003Ed stateMachine = default;
			stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			stateMachine._003C_003E4__this = CS_0024_003C_003E8__locals15;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}
	}

	private bool IsCanceled(IModel model, int opId)
	{
		if (m_OperationId != opId)
		{
			CancelOrReleaseModel(model, opId);
			return true;
		}
		return false;
	}

	public bool FreeModel()
	{
		bool result = m_Model != null;
		m_OperationId++;
		CancelOrReleaseModel(m_Model, m_OperationId);
		m_Model = null;
		return result;
	}

	private void CancelOrReleaseModel(IModel model, int opId)
	{
		if (model == null)
		{
			return;
		}
		RenderBevAgent renderBevAgent = model.agentProxy.Get<RenderBevAgent>();
		renderBevAgent.CancelFade(ERenderLayer.KiboSummon);
		renderBevAgent.CancelOutlineFade(ERenderLayer.KiboSummon);
		List<IEffect> list = CollectionPool<List<IEffect>, IEffect>.Get();
		model.Gets(ref list);
		foreach (IEffect item in list)
		{
			item.Agent.SetAlpha(1f, EffectConst.Sign.KiboSummon);
		}
		CollectionPool<List<IEffect>, IEffect>.Release(list);
		AzurWorld.Instance.SetGameobjectDeattach(model.gameObject, "[Node-BattleField]");
		ModelManager.Free(model);
		EntityHandle entityHandleForMark = m_entityHandleForMark;
		if (entityHandleForMark != null && entityHandleForMark.entity != null)
		{
			int entityId = m_entityHandleForMark.entity.data.entityId;
			ModelManager.UnmarkReference(m_modelHash, entityId);
			AnimatorControllerManager.UnmarkReference(m_animatorHash, entityId);
		}
	}
}

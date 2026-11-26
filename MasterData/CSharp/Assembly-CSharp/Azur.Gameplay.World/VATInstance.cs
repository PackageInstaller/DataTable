using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Monitor;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.VATAnimator;
using Cinemachine.Utility;
using Cysharp.Text;
using GPUSkinInstancing;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Runtime.Collision;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using YooAsset;

namespace Azur.Gameplay.World;

public class VATInstance : WorldInstance, IWorldInstanceCollisionProbe, ICollisionProbeTrigger, ICollisionTrigger, ICollisionProbe, ICollisionComponent, IAvatar
{
	public uint InstantiateId;

	private Azur.Gameplay.World.VATAnimator.VATAnimator m_VATAnimator;

	private VATNPCAnimControllerV2 m_Animator;

	private VATRenderCtrl m_renderCtrl;

	private GPUSkinNPCController m_LodController;

	private float m_LodEvaluateTimer;

	private bool m_IsInited;

	private string m_DefaultIdleStateName = "Idle";

	private AsyncCapsulecastManager.CapsulecastResult m_lastGroundResult;

	private float m_characterHeight = 1.6f;

	private float m_characterRadius = 0.1f;

	private float m_footOffset = 0.02f;

	private string m_ModelAttributeCode;

	private bool m_CollisionProbeRegistered;

	private float m_ProbeRadius;

	private int m_AnimGroupLoadVersion;

	private int? m_LoadedAnimGroupStpId;

	private int m_LoadingAnimGroupStpId;

	private bool m_IsLoadingAnimGroup;

	private Action<bool> m_AnimGroupLoadResultCallback;

	private int m_CurrentUsingOpIndex;

	private List<AssetOperation> m_LoadingAnimGroupAssetOps;

	private Action m_ExternalAnimGroupLoadedCallback;

	private IAgentProxy m_agentProxy;

	private ShadowBevAgent m_shadowBevAgent;

	public int WorldId { get; private set; }

	public int WorldMapId { get; private set; }

	public int SpawnerId => spawnerId;

	public string AttachedNodeName { get; private set; }

	public VATNPCAnimControllerV2 Animator => m_Animator;

	public Azur.Gameplay.World.VATAnimator.VATAnimator VATAnimator => m_VATAnimator;

	public bool UsesVATAnimator => m_VATAnimator != null;

	public bool IsVisualReady
	{
		get
		{
			if (!(m_LodController == null))
			{
				return m_LodController.IsVisualReady;
			}
			return true;
		}
	}

	public string ModelAttributeCode => m_ModelAttributeCode;

	public bool m_Triggered { get; set; }

	public HashSet<ICollisionComponent> m_TriggerComparision { get; set; }

	public ECollisionMask kMask => ECollisionMask.NPC;

	public HashSet<ICollisionField> m_TriggeredFields { get; set; }

	public WorldInstance worldInstance => this;

	private AssetOperation m_UsingOp => m_LoadingAnimGroupAssetOps.get_Item(m_CurrentUsingOpIndex);

	private AssetOperation m_LoadingOp
	{
		get
		{
			return m_LoadingAnimGroupAssetOps.get_Item(1 - m_CurrentUsingOpIndex);
		}
		set
		{
			m_LoadingAnimGroupAssetOps.set_Item(1 - m_CurrentUsingOpIndex, value);
		}
	}

	public bool IsAnimGroupLoading => m_IsLoadingAnimGroup;

	public IAgentProxy agentProxy => m_agentProxy ?? (m_agentProxy = new AgentProxy(this));

	public ShadowBevAgent shadowBevAgent => m_shadowBevAgent ?? (m_shadowBevAgent = agentProxy.Get<ShadowBevAgent>());

	public event Action VisualReady;

	public void Init(in WorldInstanceCreationData creationData)
	{
		m_IsInited = false;
		m_VATAnimator = GetComponent<Azur.Gameplay.World.VATAnimator.VATAnimator>();
		m_Animator = GetComponent<VATNPCAnimControllerV2>();
		if (m_VATAnimator == null && m_Animator == null)
		{
			MJLog.LogError("VATNpcInit Failed, no VATAnimator or VATNPCAnimControllerV2 component on this gameObject", ELogModule.NPCMgr);
			return;
		}
		m_renderCtrl = ClassManager.Get<VATRenderCtrl>();
		m_renderCtrl.Init(this);
		WorldId = AzurWorld.Instance.CurWorldId;
		WorldMapId = creationData.guid;
		spawnerId = creationData.spawnerId;
		if (UsesVATAnimator)
		{
			m_VATAnimator.Init();
		}
		else
		{
			m_Animator.Init();
		}
		InitAnimGroupLoadingRelated();
		SetPosition(creationData.pos, isTeleport: true);
		SetRotation(creationData.rot);
		RegisterCollisionProbe();
		BindLodController();
		m_LodEvaluateTimer = (float)((uint)GetInstanceID() % 100u) * 0.01f * WorldNpcMgr.m_VATLodEvaluateInterval;
		InitShadow();
		m_IsInited = true;
		GameRuntimeStats.npcVATCount++;
	}

	public void SetAttributeCode(string unitAttributeCode)
	{
		m_ModelAttributeCode = unitAttributeCode;
	}

	protected override void OnDispose()
	{
		AsyncCapsulecastManager.RemoveEntityStatic(worldInstanceId);
		m_LodController?.ReleaseLodAssets(0f);
		UnbindLodController();
		VisualReady = null;
		if (m_renderCtrl != null)
		{
			ClassManager.Free(m_renderCtrl);
		}
		m_renderCtrl = null;
		UnregisterCollisionProbe();
		DetachFromNode();
		DisposeAnimGroupLoadingRelated();
		DisposeAgentProxy();
		GameRuntimeStats.npcVATCount--;
	}

	public override void UpdateInstance(float dt)
	{
		if (!UsesVATAnimator)
		{
			m_Animator?.UpdateController(dt);
		}
		else
		{
			m_VATAnimator?.Tick(dt);
		}
		m_renderCtrl?.Update(dt);
		UpdateDistanceLod(dt);
	}

	private void UpdateDistanceLod(float dt)
	{
		if (!(m_LodController == null))
		{
			m_LodEvaluateTimer -= dt;
			if (!(m_LodEvaluateTimer > 0f))
			{
				m_LodEvaluateTimer = WorldNpcMgr.m_VATLodEvaluateInterval;
				m_LodController.UpdateLodByDistance(AOIDist3D, WorldNpcMgr.m_VATLodSwitchDis, WorldNpcMgr.m_VATLodSwitchMargin);
			}
		}
	}

	public bool HasAnimation(string animName)
	{
		string resolvedStateName;
		if (UsesVATAnimator)
		{
			return TryResolveVATAnimatorStateName(animName, out resolvedStateName);
		}
		if (m_Animator != null)
		{
			return m_Animator.HasAnimState(animName);
		}
		return false;
	}

	protected override void OnViewActive()
	{
		base.OnViewActive();
		shadowBevAgent.EnableShadow(ViewActive, ShadowBevAgent.ELayer.Default);
	}

	private void OnEnable()
	{
		shadowBevAgent.EnableShadow(enable: true, ShadowBevAgent.ELayer.Default);
	}

	private void OnDisable()
	{
		shadowBevAgent.EnableShadow(enable: false, ShadowBevAgent.ELayer.Default);
	}

	public bool PlayAnimationFading(string currentAnim, float currentNormalizeTime, string nextAnim, float nextNormalizeTime, float fadeTime, Action completeCallback = null)
	{
		if (!m_IsInited)
		{
			completeCallback?.Invoke();
			return false;
		}
		if (UsesVATAnimator)
		{
			return PlayVATAnimatorState(nextAnim, fadeTime, nextNormalizeTime, useNormalizedTime: true, completeCallback);
		}
		m_Animator.PlayAnimFading(currentAnim, currentNormalizeTime, nextAnim, nextNormalizeTime, fadeTime, completeCallback);
		return true;
	}

	public bool PlayAnim(string animName, float crossFadeTime = 0.1f, Action completeCallback = null)
	{
		if (!m_IsInited)
		{
			completeCallback?.Invoke();
			return false;
		}
		if (UsesVATAnimator)
		{
			return PlayVATAnimatorState(animName, crossFadeTime, 0f, useNormalizedTime: false, completeCallback);
		}
		return m_Animator.PlayAnim(animName, crossFadeTime, 0f, completeCallback);
	}

	public bool PlayAnimAtNormalizedTime(string animName, float crossFadeTime = 0.1f, float atNormalizedTime = 0f, Action completeCallback = null)
	{
		if (!m_IsInited)
		{
			completeCallback?.Invoke();
			return false;
		}
		if (UsesVATAnimator)
		{
			return PlayVATAnimatorState(animName, crossFadeTime, atNormalizedTime, useNormalizedTime: true, completeCallback);
		}
		return m_Animator.PlayAnim(animName, crossFadeTime, atNormalizedTime, completeCallback);
	}

	public void AddStateExitListener(Action<string> listener)
	{
		if (listener != null)
		{
			if (UsesVATAnimator)
			{
				m_VATAnimator.AddStateExitListener(listener);
			}
			else if (m_Animator != null)
			{
				m_Animator.onAnimStateExit.Add(listener);
			}
		}
	}

	public void RemoveStateExitListener(Action<string> listener)
	{
		if (listener != null)
		{
			if (UsesVATAnimator)
			{
				m_VATAnimator.RemoveStateExitListener(listener);
			}
			else if (m_Animator != null)
			{
				m_Animator.onAnimStateExit.Remove(listener);
			}
		}
	}

	public void SetDefaultIdle(string defaultIdleAnimName)
	{
		m_DefaultIdleStateName = defaultIdleAnimName;
		if (!UsesVATAnimator)
		{
			m_Animator?.SetCurrentIdle(defaultIdleAnimName);
		}
	}

	public void PauseAnim()
	{
		if (UsesVATAnimator)
		{
			m_VATAnimator.Pause();
		}
		else
		{
			m_Animator?.PauseAnim();
		}
	}

	public void ResumeAnim()
	{
		if (UsesVATAnimator)
		{
			m_VATAnimator.Resume();
		}
		else
		{
			m_Animator?.ResumeAnim();
		}
	}

	public void GetCurrentAnimationInfo(out string animName, out float normalizedTime)
	{
		animName = string.Empty;
		normalizedTime = 0f;
		if (UsesVATAnimator)
		{
			m_VATAnimator.GetCurrentAnimatorStateInfo(out animName, out normalizedTime, out var _);
		}
		else
		{
			m_Animator?.GetCurrentAnimInfo(out animName, out normalizedTime);
		}
	}

	public bool TryGetAnimInfo(string animName, out float length)
	{
		length = 0f;
		if (UsesVATAnimator)
		{
			if (!TryResolveVATAnimatorStateName(animName, out var resolvedStateName))
			{
				return false;
			}
			float? animatorStateLength = m_VATAnimator.GetAnimatorStateLength(resolvedStateName);
			if (!animatorStateLength.HasValue)
			{
				return false;
			}
			length = animatorStateLength.Value;
			return true;
		}
		if (m_Animator != null)
		{
			return m_Animator.TryGetAnimInfo(animName, out length);
		}
		return false;
	}

	public void SetFakeMoveStateEnum(int moveStateEnum)
	{
		if (UsesVATAnimator)
		{
			string stateName = ((moveStateEnum > 0) ? "Walk" : m_DefaultIdleStateName);
			if (TryResolveVATAnimatorStateName(stateName, out var resolvedStateName))
			{
				string currentStateName = m_VATAnimator.GetCurrentStateName();
				if (!(currentStateName == resolvedStateName) && (!(currentStateName != "Idle") || !(currentStateName != "Walk") || !(currentStateName != "Run")))
				{
					m_VATAnimator.CrossFade(resolvedStateName, -1, 0f, 0.3f);
				}
			}
		}
		else
		{
			m_Animator?.SetFakeMoveStateEnum(moveStateEnum);
		}
	}

	public bool IsLoopState(string stateName)
	{
		if (UsesVATAnimator)
		{
			if (TryResolveVATAnimatorStateName(stateName, out var resolvedStateName))
			{
				return m_VATAnimator.IsLoopState(resolvedStateName);
			}
			return false;
		}
		if (!m_Animator)
		{
			return false;
		}
		return m_Animator.IsLoopState(stateName);
	}

	public void SetPosition(Vector3 pos, bool isTeleport = false)
	{
		Vector3 vector = pos - transform.position;
		if (vector.sqrMagnitude > m_characterRadius * m_characterRadius || (m_lastGroundResult.hitPoint - pos).ProjectOntoPlane(Vector3.up).sqrMagnitude > m_characterRadius * m_characterRadius)
		{
			if (!isTeleport)
			{
				float num = m_characterHeight * 0.5f;
				Vector3 vector2 = pos + num * Vector3.up;
				float y = vector.y;
				Vector3 point = vector2 - Vector3.up * (num - m_characterRadius);
				Vector3 vector3 = vector2 + Vector3.up * (num - m_characterRadius);
				if (y < 0f)
				{
					point.y += m_characterHeight;
					vector3.y -= y;
					if (point.y > vector3.y)
					{
						point.y = vector3.y;
					}
				}
				else
				{
					point = vector3;
				}
				RequestAsyncGroundCheck(pos, point, vector3, Vector3.down, 2f * m_characterHeight);
			}
			transform.position = pos;
		}
		else
		{
			if (vector.sqrMagnitude > 0.0001f && m_lastGroundResult.hitNormal.y < 0.9f)
			{
				Vector3 vector4 = Vector3.Cross(m_lastGroundResult.hitNormal, Vector3.Cross(vector.normalized, m_lastGroundResult.hitNormal));
				vector = vector.magnitude * vector4;
			}
			else
			{
				vector.y = 0f;
			}
			transform.position += vector;
		}
	}

	public void SetRotation(Quaternion rot)
	{
		transform.rotation = rot;
	}

	public void SetAttach2Node(string nodeName)
	{
		DetachFromNode();
		AzurWorld.Instance.SetWorldInstanceAttachToNode(this, nodeName);
	}

	private void DetachFromNode()
	{
		if (!string.IsNullOrEmpty(AttachedNodeName))
		{
			AzurWorld.Instance.SetWorldInstanceDetachFrom(this, AttachedNodeName);
		}
	}

	public float4 GetProbe()
	{
		return new float4(transform.position, m_ProbeRadius);
	}

	private void OnDestroy()
	{
		UnregisterCollisionProbe();
	}

	private void RegisterCollisionProbe()
	{
		if (!m_CollisionProbeRegistered)
		{
			m_CollisionProbeRegistered = true;
			m_ProbeRadius = GetCheckRadiusFromUnitCollider();
			this.Register();
		}
	}

	private void UnregisterCollisionProbe()
	{
		if (m_CollisionProbeRegistered)
		{
			m_CollisionProbeRegistered = false;
			this.UnRegister();
		}
	}

	private float GetCheckRadiusFromUnitCollider()
	{
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(SpawnerId);
		if (data == null)
		{
			return 0f;
		}
		TDUnit data2 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data.resourceId);
		if (data2 == null)
		{
			return 0f;
		}
		List<float> colliderList = TDBaseTable<TDUnitColliderRuntimeTable, TDUnitColliderRuntime, int>.GetData(data2.id).colliderList;
		if (colliderList != null && colliderList.Count == 4)
		{
			return Mathf.Min(colliderList.get_Item(2), colliderList.get_Item(3));
		}
		return 0.3f;
	}

	public void RequestGroundCheckAfterTeleport()
	{
		m_lastGroundResult = default;
		m_lastGroundResult.hitNormal = Vector3.up;
		Vector3 position = transform.position;
		Vector3 vector = position + Vector3.up * (m_characterHeight - m_characterRadius);
		RequestAsyncGroundCheck(position, vector, vector, Vector3.down, 2f * m_characterHeight);
	}

	private void RequestAsyncGroundCheck(Vector3 currentPosition, Vector3 point1, Vector3 point2, Vector3 sweepDirection, float castDist)
	{
		if (Singleton<AsyncCapsulecastManager>.isInstanced && CheckNeedGroundedByWorldNpcSettings())
		{
			AsyncCapsulecastManager.RequestGroundCheckVATStatic(worldInstanceId, currentPosition, point1, point2, sweepDirection, m_characterRadius, m_characterHeight, castDist);
		}
	}

	public void PredictGroundYAlongSlope(ref Vector3 newPos, Vector3 prevPos)
	{
		if (m_lastGroundResult.hasHit && !(m_lastGroundResult.hitNormal.y >= 0.9f))
		{
			Vector3 vector = newPos - prevPos;
			if (!(vector.sqrMagnitude < 0.0001f))
			{
				Vector3 vector2 = Vector3.Cross(m_lastGroundResult.hitNormal, Vector3.Cross(vector.normalized, m_lastGroundResult.hitNormal));
				newPos = prevPos + vector.magnitude * vector2;
			}
		}
	}

	public void UpdateGroundPos(AsyncCapsulecastManager.CapsulecastResult result)
	{
		if (!CheckNeedGroundedByWorldNpcSettings())
		{
			return;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr?.GetWorldUnit(worldUnitID);
		if (worldUnit == null)
		{
			return;
		}
		float y = result.hitPoint.y;
		Vector3 vector = worldUnit.logicPosition;
		Vector3 vector2 = vector - result.hitPoint;
		if (y - vector.y < 0.5f * m_characterHeight)
		{
			if (vector2.sqrMagnitude > 0.2f && m_lastGroundResult.hitNormal.y < 0.9f)
			{
				Vector3 vector3 = Vector3.Cross(m_lastGroundResult.hitNormal, Vector3.Cross(vector2.normalized, m_lastGroundResult.hitNormal));
				vector2 = vector2.magnitude * vector3;
				vector = result.hitPoint + vector2 + m_footOffset * Vector3.up;
			}
			else
			{
				vector.y = y + m_footOffset;
			}
			worldUnit.RecordGroundCorrection(vector);
			m_lastGroundResult = result;
		}
	}

	private bool CheckNeedGroundedByWorldNpcSettings()
	{
		STPStateComponent sTPStateComponent = AzurWorld.worldUnitMgr?.GetWorldUnit(worldUnitID)?.GetComponent<STPStateComponent>();
		if (sTPStateComponent == null)
		{
			return true;
		}
		return !sTPStateComponent.IsSitting;
	}

	private void InitAnimGroupLoadingRelated()
	{
		m_AnimGroupLoadVersion++;
		m_IsLoadingAnimGroup = false;
		m_ExternalAnimGroupLoadedCallback = null;
		m_AnimGroupLoadResultCallback = null;
		if (m_LoadingAnimGroupAssetOps != null)
		{
			m_LoadingOp.Dispose();
			m_LoadingOp = default;
			return;
		}
		m_LoadedAnimGroupStpId = null;
		m_CurrentUsingOpIndex = 0;
		m_LoadingAnimGroupAssetOps = new List<AssetOperation>(2);
		m_LoadingAnimGroupAssetOps.Add(default);
		m_LoadingAnimGroupAssetOps.Add(default);
	}

	private void DisposeAnimGroupLoadingRelated()
	{
		m_AnimGroupLoadVersion++;
		m_IsLoadingAnimGroup = false;
		m_LoadedAnimGroupStpId = null;
		m_ExternalAnimGroupLoadedCallback = null;
		m_AnimGroupLoadResultCallback = null;
		if (m_LoadingAnimGroupAssetOps != null)
		{
			m_LoadingAnimGroupAssetOps.get_Item(0).Dispose();
			m_LoadingAnimGroupAssetOps.get_Item(1).Dispose();
			m_LoadingAnimGroupAssetOps = null;
		}
	}

	public bool LoadAnimGroupAsset(int stpId, Action callback)
	{
		return LoadAnimGroupAssetInternal(stpId, callback, null);
	}

	public bool IsAnimGroupAssetLoaded(int stpId)
	{
		if (!UsesVATAnimator)
		{
			if (!m_IsLoadingAnimGroup)
			{
				return m_LoadedAnimGroupStpId == stpId;
			}
			return false;
		}
		return true;
	}

	public void EnsureAnimGroupAsset(int stpId, Action<bool> callback)
	{
		if (IsAnimGroupAssetLoaded(stpId))
		{
			callback?.Invoke(obj: true);
		}
		else if (m_IsLoadingAnimGroup && m_LoadingAnimGroupStpId == stpId)
		{
			m_AnimGroupLoadResultCallback = (Action<bool>)System.Delegate.Combine(m_AnimGroupLoadResultCallback, callback);
		}
		else
		{
			LoadAnimGroupAssetInternal(stpId, null, callback);
		}
	}

	private bool LoadAnimGroupAssetInternal(int stpId, Action callback, Action<bool> resultCallback)
	{
		if (UsesVATAnimator)
		{
			callback?.Invoke();
			resultCallback?.Invoke(obj: true);
			return true;
		}
		if (m_LoadingAnimGroupAssetOps == null)
		{
			resultCallback?.Invoke(obj: false);
			return false;
		}
		int requestVersion = ++m_AnimGroupLoadVersion;
		m_LoadingOp.Dispose();
		m_LoadingOp = default;
		m_IsLoadingAnimGroup = true;
		m_LoadingAnimGroupStpId = stpId;
		m_ExternalAnimGroupLoadedCallback = callback;
		m_AnimGroupLoadResultCallback = resultCallback;
		string animGroupAssetPath = GetAnimGroupAssetPath(stpId);
		bool flag = AssetManager.Instance.HasAsset(animGroupAssetPath);
		if (flag)
		{
			AssetOperation loadingOp = AssetManager.Instance.LoadAssetAsync<GPUSkinAnimGroupInfo>(animGroupAssetPath, EAssetOperationModule.World, (AssetOperation op) =>
			{
				OnAnimGroupLoaded(op, requestVersion);
			}, LoadPriority.High);
			if (requestVersion == m_AnimGroupLoadVersion && m_IsLoadingAnimGroup)
			{
				m_LoadingOp = loadingOp;
				return flag;
			}
			loadingOp.Dispose();
			return flag;
		}
		MJLog.LogError("VATInstance 加载AnimGroupAsset失败, 不存在的Asset: {0}", animGroupAssetPath, ELogModule.VAT);
		CompleteAnimGroupLoad(success: false);
		return flag;
	}

	private void CompleteAnimGroupLoad(bool success)
	{
		m_IsLoadingAnimGroup = false;
		Action externalAnimGroupLoadedCallback = m_ExternalAnimGroupLoadedCallback;
		Action<bool> animGroupLoadResultCallback = m_AnimGroupLoadResultCallback;
		m_ExternalAnimGroupLoadedCallback = null;
		m_AnimGroupLoadResultCallback = null;
		if (success)
		{
			externalAnimGroupLoadedCallback?.Invoke();
		}
		animGroupLoadResultCallback?.Invoke(success);
	}

	private string GetAnimGroupAssetPath(int stpId)
	{
		string arg = ((stpId == 0) ? "base" : ZString.Format("stp_{0}", stpId));
		return ZString.Format(AppConfigManager.IsMobilePlatform ? "World/VATNPCMobile/{0}/{1}/ast_gpuskin_anim_group.asset" : "World/VATNPC/{0}/{1}/ast_gpuskin_anim_group.asset", m_ModelAttributeCode, arg);
	}

	private void OnAnimGroupLoaded(AssetOperation op, int requestVersion)
	{
		if (m_LoadingAnimGroupAssetOps == null || requestVersion != m_AnimGroupLoadVersion)
		{
			op.Dispose();
			return;
		}
		GPUSkinAnimGroupInfo gPUSkinAnimGroupInfo = (op.Success ? op.GetAsset<GPUSkinAnimGroupInfo>() : null);
		if (gPUSkinAnimGroupInfo == null || m_Animator == null || !m_Animator.ReplaceAnimGroup(gPUSkinAnimGroupInfo))
		{
			MJLog.LogError("VATInstance: goName: {1} AnimGroupAsset加载或替换失败, Asset: {0}", op.addressKey, gameObject.name, ELogModule.VAT);
			op.Dispose();
			m_LoadingOp = default;
			CompleteAnimGroupLoad(success: false);
		}
		else
		{
			AssetOperation usingOp = m_UsingOp;
			m_CurrentUsingOpIndex = 1 - m_CurrentUsingOpIndex;
			m_LoadingOp = default;
			m_LoadedAnimGroupStpId = m_LoadingAnimGroupStpId;
			usingOp.Dispose();
			CompleteAnimGroupLoad(success: true);
		}
	}

	public void SetName()
	{
		gameObject.name = ZString.Format("{0}-{1}-{2}", WorldMapId, SpawnerId, worldInstanceId);
	}

	public void StartDissolve(DissolveArgs args)
	{
		m_renderCtrl?.StartDissolve(args);
	}

	public void StartFade(GraduallyFadeArgs args)
	{
		m_renderCtrl?.StartFade(args);
	}

	public float GetFadeVal()
	{
		return m_renderCtrl?.GetFadeVal() ?? 1f;
	}

	public void SetFade(float val)
	{
		m_renderCtrl?.SetFade(val);
	}

	private void BindLodController()
	{
		UnbindLodController();
		m_LodController = GetActiveGPUAnimControl();
		if (m_LodController != null)
		{
			m_LodController.LodVisualChanged += OnLodVisualChanged;
			m_LodController.VisualReady += OnLodVisualReady;
			m_renderCtrl?.RefreshMaterials(this);
		}
	}

	private void UnbindLodController()
	{
		if (m_LodController != null)
		{
			m_LodController.LodVisualChanged -= OnLodVisualChanged;
			m_LodController.VisualReady -= OnLodVisualReady;
		}
		m_LodController = null;
	}

	private void OnLodVisualReady()
	{
		VisualReady?.Invoke();
	}

	private void OnLodVisualChanged()
	{
		m_renderCtrl?.RefreshMaterials(this);
		InitShadow();
	}

	private void InitShadow()
	{
		try
		{
			GPUSkinNPCController activeGPUAnimControl = GetActiveGPUAnimControl();
			if (activeGPUAnimControl == null)
			{
				return;
			}
			IReadOnlyList<MeshRenderer> meshRenderers = activeGPUAnimControl.MeshRenderers;
			List<CharacterShadowFeature.RenderUnit> renderUnits = shadowBevAgent.param.renderUnits;
			renderUnits.Clear();
			Bounds characterBounds = default;
			int num = 0;
			for (int i = 0; i < meshRenderers.Count; i++)
			{
				MeshRenderer meshRenderer = meshRenderers.get_Item(i);
				if ((bool)meshRenderer && meshRenderer.enabled)
				{
					ShadowBevAgent.IngestRenderUnit(meshRenderer, renderUnits);
					if (num == 0)
					{
						characterBounds = meshRenderer.bounds;
					}
					else
					{
						characterBounds.Encapsulate(meshRenderer.bounds);
					}
					num++;
				}
			}
			if (num == 0)
			{
				shadowBevAgent.EnableShadow(enable: false, ShadowBevAgent.ELayer.Default);
				return;
			}
			shadowBevAgent.SetOffset(Vector3.zero).SetHalfLength(1.5f).SetCharacterBounds(characterBounds)
				.SetCanFrustumCull(value: true)
				.SetTarget(transform)
				.SetLodLevel(2);
			if (ViewActive)
			{
				shadowBevAgent.EnableShadow(enable: true, ShadowBevAgent.ELayer.Default);
			}
		}
		finally
		{
		}
	}

	public GPUSkinNPCController GetActiveGPUAnimControl()
	{
		if (UsesVATAnimator)
		{
			return m_VATAnimator.m_GPUAnimControl;
		}
		return m_Animator?.m_GPUAnimControl;
	}

	private bool PlayVATAnimatorState(string stateName, float crossFadeTime, float normalizedTime, bool useNormalizedTime, Action completeCallback)
	{
		if (m_VATAnimator == null || !TryResolveVATAnimatorStateName(stateName, out var resolvedStateName))
		{
			completeCallback?.Invoke();
			return false;
		}
		RegisterVATAnimatorCompleteCallback(resolvedStateName, completeCallback);
		if (crossFadeTime > 0f)
		{
			m_VATAnimator.CrossFade(resolvedStateName, -1, useNormalizedTime ? Mathf.Clamp01(normalizedTime) : 0f, crossFadeTime);
		}
		else
		{
			m_VATAnimator.Play(resolvedStateName, -1, useNormalizedTime ? Mathf.Clamp01(normalizedTime) : float.NegativeInfinity);
		}
		return true;
	}

	private void RegisterVATAnimatorCompleteCallback(string stateName, Action completeCallback)
	{
		if (completeCallback == null || m_VATAnimator == null)
		{
			return;
		}
		if (m_VATAnimator.IsLoopState(stateName))
		{
			completeCallback();
			return;
		}
		Action<string> onStateComplete = null;
		onStateComplete = (string completedStateName) =>
		{
			if (!(completedStateName != stateName))
			{
				m_VATAnimator.RemoveStateCompleteListener(onStateComplete);
				completeCallback();
			}
		};
		m_VATAnimator.AddStateCompleteListener(onStateComplete);
	}

	private bool TryResolveVATAnimatorStateName(string stateName, out string resolvedStateName)
	{
		resolvedStateName = string.Empty;
		if (m_VATAnimator == null || string.IsNullOrEmpty(stateName))
		{
			return false;
		}
		if (m_VATAnimator.HasState(stateName))
		{
			resolvedStateName = stateName;
			return true;
		}
		if (!TryGetVATAnimatorAliasStateName(stateName, out var aliasStateName) || !m_VATAnimator.HasState(aliasStateName))
		{
			return false;
		}
		resolvedStateName = aliasStateName;
		return true;
	}

	private static bool TryGetVATAnimatorAliasStateName(string stateName, out string aliasStateName)
	{
		aliasStateName = stateName switch
		{
			"story_idle" => "Idle", 
			"story_walk" => "Walk", 
			"story_run" => "Run", 
			"Idle" => "story_idle", 
			"Walk" => "story_walk", 
			"Run" => "story_run", 
			_ => string.Empty, 
		};
		return !string.IsNullOrEmpty(aliasStateName);
	}

	private void DisposeAgentProxy()
	{
		if (m_agentProxy != null)
		{
			m_agentProxy.RemoveAll();
		}
		m_agentProxy = null;
		m_shadowBevAgent = null;
	}
}

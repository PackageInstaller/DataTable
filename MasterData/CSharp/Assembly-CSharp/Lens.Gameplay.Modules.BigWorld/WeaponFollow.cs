using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldElapse;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class WeaponFollow : IClass
{
	public enum WeaponVisibleLayer
	{
		None = 0,
		EntityShow = 1,
		LogicControl = 2,
		WeaponDissolve = 4
	}

	private enum WeaponState
	{
		None,
		Show,
		Hide
	}

	private EntityHandle m_EntityHandle;

	private AliveData m_data;

	private RenderBevAgent m_renderBev;

	private ShadowBevAgent m_shadowBev;

	private IModel m_weapon;

	private WeaponDissolveControl m_weaponDissolve;

	private Transform[] m_weaponNode = new Transform[2];

	private Transform m_bindTargetTransform;

	private Transform m_dynamicBindTransform;

	private int m_weaponId;

	private int m_weaponIndex;

	private string m_useRoot;

	private string m_idleRoot;

	private string m_bindTarget;

	private List<Vector3> m_posOffset = new List<Vector3>
	{
		Vector3.zero,
		Vector3.zero
	};

	private List<Quaternion> m_rotOffset = new List<Quaternion>
	{
		Quaternion.identity,
		Quaternion.identity
	};

	private List<bool> m_follow = new List<bool> { false, false };

	private Vector3 m_scale = Vector3.one;

	private int m_currentWeaponNodeIndex;

	private Renderer[] m_weaponRenderers = new Renderer[0];

	private const string SHADOW_PASS_NAME = "ShadowCaster";

	private List<CharacterShadowFeature.RenderUnit> m_renderUnits;

	private float currentFade;

	private bool m_skipShadow;

	private int m_hiddenLayer = LayerMask.NameToLayer("Hidden");

	private int m_characterLayer = LayerMask.NameToLayer("Character");

	private int m_fxLayer = LayerMask.NameToLayer("Fx");

	private List<Transform> m_cachedTransforms = new List<Transform>();

	private List<int> m_cachedOriginalLayers = new List<int>();

	private List<Transform> m_cachedFxTransforms = new List<Transform>();

	private WeaponState m_lastWeaponState;

	private string m_lastState = "";

	private bool m_lockAnimator;

	private Dictionary<string, int> m_weaponStatesMap = new Dictionary<string, int>();

	private WeaponVisibleLayer m_visibleMask;

	private bool m_loaded;

	private int? otherLayer;

	private float m_globalTimeScale = 1f;

	private const float DEFAULT_ANIM_SPEED = 1f;

	private Action<ModelControl> loadCallback;

	private AliveEntity m_unit => m_EntityHandle.GetEntity<AliveEntity>();

	public Animator weaponAnimator { get; private set; }

	public string weaponAvatar { get; private set; }

	private bool m_dissolvePerformanceMode => EffectManager.isHighEffectPerfomance;

	private bool m_show => m_visibleMask == WeaponVisibleLayer.None;

	public int weaponId => m_weaponId;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		RestoreOriginalLayers();
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.HideWeapon, HideWeapon);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EPauseWorld, EPauseWorld);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EResumeWorld, EResumeWorld);
		m_unit.data.animator.stateNotify.Remove(OnAnimateChange);
		m_visibleMask = WeaponVisibleLayer.None;
		m_lastWeaponState = WeaponState.None;
		m_loaded = false;
		otherLayer = null;
		m_weaponStatesMap.Clear();
		for (int i = 0; i < m_weaponNode.Length; i++)
		{
			m_weaponNode[i] = null;
		}
		if (!string.IsNullOrEmpty(weaponAvatar) && m_EntityHandle != null)
		{
			ModelManager.UnmarkReference(weaponAvatar.GetHashCode(), m_EntityHandle.GetData<AliveData>().entityId);
			if (m_weapon != null)
			{
				ModelManager.Free(m_weapon);
			}
		}
		m_weaponNode = null;
		m_currentWeaponNodeIndex = -1;
		m_weapon = null;
		m_data = null;
		m_EntityHandle = null;
		weaponAvatar = "";
		currentFade = 0f;
		m_lockAnimator = false;
		if (!m_skipShadow && m_renderUnits != null)
		{
			m_shadowBev.RemoveRenderUnits(m_renderUnits);
		}
		m_renderBev = null;
		m_shadowBev = null;
		if (m_renderUnits != null)
		{
			AzurCollectionPool<List<CharacterShadowFeature.RenderUnit>, CharacterShadowFeature.RenderUnit>.Release(m_renderUnits);
			m_renderUnits = null;
		}
		m_bindTarget = null;
		m_bindTargetTransform = null;
		m_dynamicBindTransform = null;
		m_cachedTransforms.Clear();
		m_cachedOriginalLayers.Clear();
		m_cachedFxTransforms.Clear();
	}

	private void HideWeapon(BaseTriggerParams baseTriggerParams)
	{
		if (baseTriggerParams is TransmitTriggerParams transmitTriggerParams && transmitTriggerParams.entityID == m_data.entityId)
		{
			SetWeaponActiveState(operateShow: false);
		}
	}

	public int GetWeaponIndex()
	{
		return m_weaponIndex;
	}

	public void Initialize(EntityHandle unit, int weaponId, int weaponIndex, string weaponAvatar, Action<ModelControl> callback = null, bool followSkillState = true, string bindTarget = null)
	{
		this.weaponAvatar = weaponAvatar;
		m_weaponIndex = weaponIndex;
		m_loaded = false;
		m_posOffset.Clear();
		m_rotOffset.Clear();
		m_follow.Clear();
		m_scale = Vector3.one;
		m_posOffset.Add(Vector3.zero);
		m_posOffset.Add(Vector3.zero);
		m_rotOffset.Add(Quaternion.identity);
		m_rotOffset.Add(Quaternion.identity);
		m_follow.Add(item: false);
		m_follow.Add(item: false);
		m_EntityHandle = unit;
		m_data = unit.GetEntity<AliveEntity>().data;
		m_skipShadow = AppConfigManager.IsMobilePlatform && m_EntityHandle.GetEntity<NpcEntity>() != null;
		m_weaponNode = new Transform[2];
		m_weaponId = weaponId;
		m_lastWeaponState = WeaponState.None;
		m_lockAnimator = false;
		m_bindTarget = bindTarget;
		loadCallback = callback;
		if ((m_unit.handler != null) & followSkillState)
		{
			m_unit.data.animator.stateNotify.Add(OnAnimateChange);
		}
		WeaponPositionParsedData weaponPositionData = BattleConfigManager.GetWeaponPositionData();
		TDWeaponPosition data = TDBaseTable<TDWeaponPositionTable, TDWeaponPosition, int>.GetData(0);
		MyDictionary<string, int> state = weaponPositionData.GetState(0);
		InitByWeaponConfig(weaponIndex, data, state);
		TDWeaponPosition data2 = TDBaseTable<TDWeaponPositionTable, TDWeaponPosition, int>.GetData(weaponId);
		MyDictionary<string, int> state2 = weaponPositionData.GetState(weaponId);
		InitByWeaponConfig(weaponIndex, data2, state2);
		if (m_unit.model != null)
		{
			InitWeapon(m_unit.model);
			if (!string.IsNullOrEmpty(m_bindTarget))
			{
				m_bindTargetTransform = m_unit.model.GetTransform(m_bindTarget);
			}
		}
		m_lastState = m_unit.data.currentAnimationType;
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EPauseWorld, EPauseWorld);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EResumeWorld, EResumeWorld);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.HideWeapon, HideWeapon);
	}

	private void EResumeWorld(EWorldEvent id, VarList args)
	{
		if (!AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.Animator) && weaponAnimator != null)
		{
			weaponAnimator.speed = 1f;
		}
	}

	private void EPauseWorld(EWorldEvent id, VarList args)
	{
		if (AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.Animator) && (m_unit == null || m_unit.data == null || !m_unit.data.IsIgnorePause) && weaponAnimator != null)
		{
			weaponAnimator.speed = 0f;
		}
	}

	private void InitByWeaponConfig(int weaponIndex, TDWeaponPosition config, MyDictionary<string, int> stateMap)
	{
		if (!(config == null))
		{
			int startIndex = weaponIndex * 2;
			InitializeStateMap(stateMap);
			InitializeWeaponSlots(config, startIndex);
			InitializePositionOffsets(config, startIndex);
			InitializeRotationOffsets(config, startIndex);
			InitializeScale(config);
			InitializeFollowFlags(config, startIndex);
		}
	}

	public void UpdateTimeScale(float timeScale)
	{
		if (m_globalTimeScale != timeScale)
		{
			m_globalTimeScale = timeScale;
			if (weaponAnimator != null && !AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.Animator))
			{
				weaponAnimator.speed = 1f * timeScale;
			}
		}
	}

	private void InitializeStateMap(MyDictionary<string, int> stateMap)
	{
		stateMap?.ForEach((string i, int i1) =>
		{
			m_weaponStatesMap.set_Item(i, i1);
		});
	}

	private void RecheckIsValidStateMap(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator anim, Dictionary<string, int> stateMap)
	{
		if (anim == null || stateMap == null)
		{
			return;
		}
		List<string> list = AzurCollectionPool<List<string>, string>.Get();
		foreach (string key in stateMap.Keys)
		{
			bool flag = false;
			for (int i = 0; i < anim.runtimeAnimatorController.layersCount; i++)
			{
				if (anim.HasState(key, i))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(key);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			stateMap.Remove(list.get_Item(j));
		}
		list.Clear();
		AzurCollectionPool<List<string>, string>.Release(list);
	}

	private void InitializeWeaponSlots(TDWeaponPosition dic, int startIndex)
	{
		List<string> slot = dic.GetSlot();
		if (slot.Count > startIndex + 1)
		{
			m_idleRoot = slot.get_Item(startIndex);
			m_useRoot = slot.get_Item(startIndex + 1);
		}
	}

	private void InitializePositionOffsets(TDWeaponPosition dic, int startIndex)
	{
		List<List<float>> slotPos = dic.GetSlotPos();
		if (slotPos.Count > startIndex + 1)
		{
			m_posOffset.set_Item(0, new Vector3(slotPos.get_Item(startIndex).get_Item(0), slotPos.get_Item(startIndex).get_Item(1), slotPos.get_Item(startIndex).get_Item(2)));
			m_posOffset.set_Item(1, new Vector3(slotPos.get_Item(startIndex + 1).get_Item(0), slotPos.get_Item(startIndex + 1).get_Item(1), slotPos.get_Item(startIndex + 1).get_Item(2)));
		}
	}

	private void InitializeRotationOffsets(TDWeaponPosition dic, int startIndex)
	{
		List<List<float>> slotRotate = dic.GetSlotRotate();
		if (slotRotate.Count > startIndex + 1)
		{
			m_rotOffset.set_Item(0, Quaternion.Euler(new Vector3(slotRotate.get_Item(startIndex).get_Item(0), slotRotate.get_Item(startIndex).get_Item(1), slotRotate.get_Item(startIndex).get_Item(2))));
			m_rotOffset.set_Item(1, Quaternion.Euler(new Vector3(slotRotate.get_Item(startIndex + 1).get_Item(0), slotRotate.get_Item(startIndex + 1).get_Item(1), slotRotate.get_Item(startIndex + 1).get_Item(2))));
		}
	}

	private void InitializeScale(TDWeaponPosition dic)
	{
		if (dic.scale > 0f)
		{
			m_scale = new Vector3(dic.scale, dic.scale, dic.scale);
		}
	}

	private void InitializeFollowFlags(TDWeaponPosition dic, int startIndex)
	{
		List<string> slotFollow = dic.GetSlotFollow();
		if (slotFollow.Count > startIndex + 1)
		{
			bool result = false;
			bool.TryParse(slotFollow.get_Item(startIndex), out result);
			m_follow.set_Item(0, result);
			bool.TryParse(slotFollow.get_Item(startIndex + 1), out result);
			m_follow.set_Item(1, result);
		}
	}

	private void InitWeapon(IModel model)
	{
		m_renderBev = model.agentProxy.Get<RenderBevAgent>();
		m_shadowBev = model.agentProxy.Get<ShadowBevAgent>();
		m_weaponNode[0] = model.GetTransform(m_idleRoot);
		if (!(m_weaponNode[0] == null))
		{
			m_weaponNode[1] = model.GetTransform(m_useRoot);
			_ = m_weaponNode[1] == null;
			string path = weaponAvatar;
			int loadEntityId = m_EntityHandle.entity.data.entityId;
			ModelManager.StoreOne(m_EntityHandle, path.GetHashCode(), 1, path, () =>
			{
				OnModelLoaded(path, loadEntityId);
			});
		}
	}

	private void OnModelLoaded(string loadPath, int loadEntityId)
	{
		UniTask.Void(async () =>
		{
			if (m_EntityHandle != null && m_data != null && m_data.entityId == loadEntityId)
			{
				IModel model = await ModelManager.Get(loadPath.GetHashCode(), null, Vector3.zero, Quaternion.identity);
				if (model != null && !(model.transform == null))
				{
					if (m_EntityHandle == null || m_data == null || m_data.entityId != loadEntityId)
					{
						ModelManager.Free(model);
						ModelManager.UnmarkReference(loadPath.GetHashCode(), loadEntityId);
					}
					else
					{
						m_weapon = model;
						if (m_weapon.Get<Animator>() == null)
						{
							ModelManager.Free(m_weapon);
							m_weapon = null;
						}
						else
						{
							if (m_renderUnits == null)
							{
								m_renderUnits = AzurCollectionPool<List<CharacterShadowFeature.RenderUnit>, CharacterShadowFeature.RenderUnit>.Get();
							}
							else
							{
								m_renderUnits.Clear();
							}
							m_weaponRenderers = m_weapon.transform.GetComponentsInChildren<Renderer>(includeInactive: true);
							for (int i = 0; i < m_weaponRenderers.Length; i++)
							{
								Renderer renderer = m_weaponRenderers[i];
								EffectUtility.EnableFadeOnKeyword(renderer.MaterialGet("WeaponFollow"), enable: true);
								if (!m_skipShadow)
								{
									Material sharedMaterial = renderer.sharedMaterial;
									int num = sharedMaterial.FindPass("ShadowCaster");
									if (num >= 0 && renderer is SkinnedMeshRenderer)
									{
										CharacterShadowFeature.RenderUnit item = new CharacterShadowFeature.RenderUnit
										{
											material = sharedMaterial,
											renderer = renderer,
											passIdx = num,
											subMesh = 0
										};
										m_renderUnits.Add(item);
									}
								}
							}
							m_weaponDissolve = m_weapon.Get<WeaponDissolveControl>();
							weaponAnimator = m_weapon.Get<Animator>();
							if (m_weaponDissolve != null)
							{
								if (!m_weaponDissolve.weapon.activeSelf)
								{
									m_weaponDissolve.weapon.SetActive(value: true);
								}
								m_weaponDissolve.SetShowWeaponCallback(DissolveShowWeapon);
								m_weaponDissolve.SetHideWeaponCallback(DissolveHideWeapon);
								m_weaponDissolve.weaponRenderer.enabled = false;
							}
							m_weapon.transform.localScale = m_scale;
							RefreshWeaponPosition();
							m_loaded = true;
							string name = m_data.animator.GetCurrentAnimatorStateInfo(0).name;
							int showWeaponPos = GetShowWeaponPos(name);
							if (showWeaponPos != 0)
							{
								m_visibleMask &= (WeaponVisibleLayer)(-3);
							}
							else
							{
								m_visibleMask |= WeaponVisibleLayer.LogicControl;
							}
							CacheTransformsAndLayers(m_weapon.transform);
							if (!m_data.controlProperty.show)
							{
								m_visibleMask |= WeaponVisibleLayer.EntityShow;
							}
							RefreshWeaponShow(!m_show);
							SetFade(1f);
							m_lastState = name;
							m_currentWeaponNodeIndex = showWeaponPos - 1;
							loadCallback?.Invoke(m_weapon as ModelControl);
							if (m_currentWeaponNodeIndex >= 0)
							{
								if (m_follow.get_Item(m_currentWeaponNodeIndex))
								{
									m_weapon.transform.SetParent(null);
								}
								else
								{
									Transform parent = ((m_dynamicBindTransform != null) ? m_dynamicBindTransform : ((m_bindTargetTransform != null) ? m_bindTargetTransform : m_weaponNode[m_currentWeaponNodeIndex]));
									m_weapon.transform.SetParent(parent);
								}
								m_weapon.transform.localScale = m_scale;
								RefreshWeaponPosition(sync: true);
							}
						}
					}
				}
			}
		});
	}

	private void DissolveHideWeapon()
	{
		RefreshWeaponShow(hide: true);
	}

	private void DissolveShowWeapon()
	{
		RefreshWeaponShow(hide: false);
	}

	public void OnUpdate()
	{
		if (!m_loaded || m_currentWeaponNodeIndex < 0)
		{
			return;
		}
		if (m_weaponNode == null)
		{
			if (m_unit.model != null)
			{
				InitWeapon(m_unit.model);
			}
		}
		else if (m_follow.get_Item(m_currentWeaponNodeIndex))
		{
			RefreshWeaponPosition();
		}
		if (m_lastWeaponState == WeaponState.Show && m_renderBev != null)
		{
			float fadeVal = m_renderBev.GetFadeVal();
			if (!Mathf.Approximately(currentFade, fadeVal))
			{
				SetFade(fadeVal);
			}
		}
		UpdateTimeScale(m_data.timeScale);
	}

	public void OnAnimateChange(int layer, StateNotifyType notifyType, string stateName)
	{
		if (!m_loaded || notifyType != StateNotifyType.Enter || weaponAnimator == null)
		{
			return;
		}
		string lastState = m_lastState;
		int showWeaponPos = GetShowWeaponPos(stateName);
		WeaponState weaponState = ((showWeaponPos != 0) ? WeaponState.Show : WeaponState.Hide);
		if ((m_visibleMask & WeaponVisibleLayer.LogicControl) != 0 != (weaponState == WeaponState.Hide))
		{
			SetWeaponActiveState(showWeaponPos != 0);
		}
		if (!(lastState == stateName))
		{
			if (weaponState == WeaponState.Show && weaponAnimator.runtimeAnimatorController != null && !m_lockAnimator && weaponAnimator.HasState(0, Animator.StringToHash(stateName)))
			{
				PlayWeaponAnimation(stateName);
			}
			m_lastState = lastState;
		}
	}

	public void PlayWeaponAnimation(string stateName)
	{
		if (!(weaponAnimator == null))
		{
			weaponAnimator.speed = 1f * m_globalTimeScale;
			weaponAnimator?.PlayInFixedTime(stateName, -1, 0f);
		}
	}

	public void SetWeaponActiveState(bool operateShow, bool hideEffect = false, WeaponVisibleLayer visibleLayer = WeaponVisibleLayer.LogicControl)
	{
		if (m_weapon == null)
		{
			return;
		}
		bool show = m_show;
		if (operateShow)
		{
			m_visibleMask &= ~visibleLayer;
		}
		else
		{
			m_visibleMask |= visibleLayer;
		}
		if (m_show == show)
		{
			if (m_weaponDissolve == null || m_weaponDissolve.animator == null || !m_weaponDissolve.animator.isPlaying)
			{
				RefreshWeaponShow(!m_show);
			}
			return;
		}
		m_currentWeaponNodeIndex = (m_show ? 1 : 0);
		WeaponState weaponState = (m_show ? WeaponState.Show : WeaponState.Hide);
		if (m_show && m_renderBev != null)
		{
			float fadeVal = m_renderBev.GetFadeVal();
			if (!Mathf.Approximately(currentFade, fadeVal))
			{
				SetFade(fadeVal);
			}
		}
		if (m_renderBev != null)
		{
			if (m_skipShadow)
			{
				m_shadowBev.RefreshRenderUnits();
			}
			else if (m_renderUnits != null)
			{
				if (m_show)
				{
					m_shadowBev.RefreshRenderUnits(m_renderUnits);
				}
				else
				{
					m_shadowBev.RemoveRenderUnits(m_renderUnits);
				}
			}
		}
		if (m_show && m_currentWeaponNodeIndex >= 0)
		{
			if (m_follow.get_Item(m_currentWeaponNodeIndex))
			{
				m_weapon.transform.SetParent(null);
				m_weapon.transform.localScale = m_scale;
			}
			else
			{
				Transform transform;
				if (m_dynamicBindTransform != null)
				{
					transform = m_dynamicBindTransform;
				}
				else
				{
					transform = ((m_bindTargetTransform != null) ? m_bindTargetTransform : m_weaponNode[m_currentWeaponNodeIndex]);
				}
				m_weapon.transform.SetParent(transform);
				m_weapon.transform.localScale = transform.localScale.x / transform.lossyScale.x * m_scale;
			}
			RefreshWeaponPosition(sync: true);
		}
		if (m_weaponDissolve != null && !hideEffect && !m_dissolvePerformanceMode)
		{
			RefreshWeaponShow(hide: false);
			if (m_lastWeaponState != weaponState)
			{
				if (m_show)
				{
					m_weaponDissolve.StartToAppear();
				}
				else
				{
					m_weaponDissolve.StartToDisappear();
				}
			}
		}
		else
		{
			if (m_weaponDissolve != null && !m_dissolvePerformanceMode)
			{
				m_weaponDissolve.animator.Play(0, 1f);
				m_weaponDissolve.StopAll();
			}
			RefreshWeaponShow(!m_show);
		}
		m_lastWeaponState = weaponState;
		if (!m_show)
		{
			m_weapon.transform.SetParent(null);
			m_weapon.transform.localScale = m_scale;
		}
	}

	public void OtherChangeLayer(int layer)
	{
		otherLayer = layer;
		RefreshWeaponShow(!m_show);
	}

	public void ClearOtherChangeLayer()
	{
		otherLayer = null;
		RefreshWeaponShow(!m_show);
	}

	private void RefreshWeaponShow(bool hide)
	{
		int targetLayer = ((!otherLayer.HasValue) ? m_characterLayer : otherLayer.Value);
		if (hide)
		{
			targetLayer = m_hiddenLayer;
		}
		ChangeLayer(targetLayer);
	}

	private void ChangeLayer(int targetLayer)
	{
		for (int i = 0; i < m_cachedTransforms.Count; i++)
		{
			if (m_cachedTransforms.get_Item(i) != null)
			{
				m_cachedTransforms.get_Item(i).gameObject.layer = targetLayer;
			}
		}
		for (int j = 0; j < m_cachedFxTransforms.Count; j++)
		{
			if (m_cachedFxTransforms.get_Item(j) != null)
			{
				if (targetLayer == m_hiddenLayer)
				{
					m_cachedFxTransforms.get_Item(j).gameObject.layer = m_hiddenLayer;
				}
				else
				{
					m_cachedFxTransforms.get_Item(j).gameObject.layer = m_fxLayer;
				}
			}
		}
		if (m_weaponDissolve != null)
		{
			m_weaponDissolve.weaponRenderer.gameObject.layer = (m_dissolvePerformanceMode ? m_hiddenLayer : targetLayer);
		}
	}

	public void RestoreOriginalLayers()
	{
		for (int i = 0; i < m_cachedTransforms.Count; i++)
		{
			if (m_cachedTransforms.get_Item(i) != null && i < m_cachedOriginalLayers.Count)
			{
				m_cachedTransforms.get_Item(i).gameObject.layer = m_cachedOriginalLayers.get_Item(i);
			}
		}
		if (m_weaponDissolve != null && m_weaponDissolve != null)
		{
			m_weaponDissolve.weaponRenderer.gameObject.layer = m_characterLayer;
		}
	}

	private void CacheTransformsAndLayers(Transform root)
	{
		if (!(root == null))
		{
			m_cachedTransforms.Clear();
			m_cachedOriginalLayers.Clear();
			CacheTransformsAndLayersRecursive(root);
		}
	}

	private void CacheTransformsAndLayersRecursive(Transform transform)
	{
		if (!(m_weaponDissolve != null) || !(transform == m_weaponDissolve.transform))
		{
			if (transform.gameObject.layer != m_fxLayer)
			{
				m_cachedTransforms.Add(transform);
				m_cachedOriginalLayers.Add(transform.gameObject.layer);
			}
			else
			{
				m_cachedFxTransforms.Add(transform);
			}
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				CacheTransformsAndLayersRecursive(child);
			}
		}
	}

	public void RefreshWeaponPosition(bool sync = false)
	{
		if (m_currentWeaponNodeIndex < 0 || !m_show)
		{
			return;
		}
		if (m_follow.get_Item(m_currentWeaponNodeIndex))
		{
			Vector3 point = m_posOffset.get_Item(m_currentWeaponNodeIndex);
			Quaternion quaternion = m_rotOffset.get_Item(m_currentWeaponNodeIndex);
			Matrix4x4 localToWorldMatrix = m_weaponNode[m_currentWeaponNodeIndex].localToWorldMatrix;
			Vector3 vector = localToWorldMatrix.MultiplyPoint3x4(point);
			Quaternion rotation = localToWorldMatrix.rotation * quaternion;
			m_weapon.transform.rotation = rotation;
			if (sync)
			{
				m_weapon.transform.position = vector;
				return;
			}
			Vector3 position = m_weapon.transform.position;
			if (position != vector)
			{
				m_weapon.transform.position = Vector3.Lerp(position, vector, 0.33f);
			}
		}
		else
		{
			m_weapon.transform.localPosition = m_posOffset.get_Item(m_currentWeaponNodeIndex);
			m_weapon.transform.localRotation = m_rotOffset.get_Item(m_currentWeaponNodeIndex);
		}
	}

	private int GetShowWeaponPos(string type)
	{
		int value = 0;
		if (string.IsNullOrEmpty(type))
		{
			return 0;
		}
		m_weaponStatesMap.TryGetValue(type, out value);
		return value;
	}

	public void SetFade(float fade, bool force = false)
	{
		if (m_weaponRenderers == null)
		{
			return;
		}
		int num = 0;
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null)
		{
			num = controllingEntity.GetEntity<AliveEntity>().data.entityId;
		}
		if (m_data.skillSyncInfo.curSkillId > 0 && m_data.entityId != num && !force)
		{
			fade = 1f;
		}
		for (int i = 0; i < m_weaponRenderers.Length; i++)
		{
			Renderer renderer = m_weaponRenderers[i];
			if ((bool)renderer)
			{
				currentFade = fade;
				EffectUtility.SetFadeClip(renderer.MaterialGet("WeaponFollow"), fade, withFadeOn: false);
			}
		}
		m_data.weaponProperty.SetFadeValue(fade);
	}

	public void LockWeaponAnimation(bool flag)
	{
		m_lockAnimator = flag;
	}

	public void ChangeWeaponBindPoint(bool reset, string bindPoint)
	{
		if (m_weapon != null)
		{
			if (reset)
			{
				m_dynamicBindTransform = null;
				m_weapon.transform.SetParent((m_bindTargetTransform != null) ? m_bindTargetTransform : m_weaponNode[m_currentWeaponNodeIndex]);
			}
			else
			{
				m_dynamicBindTransform = m_unit.model.GetTransform(bindPoint);
				m_weapon.transform.SetParent(m_dynamicBindTransform);
			}
			m_weapon.transform.localScale = m_scale;
			RefreshWeaponPosition(sync: true);
		}
	}
}

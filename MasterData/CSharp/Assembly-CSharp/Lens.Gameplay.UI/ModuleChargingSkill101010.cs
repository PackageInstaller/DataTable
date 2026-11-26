using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleChargingSkill101010 : ModuleChargingSkillBase, IUpdateSystem
{
	private const string ANIM = "anim";

	private const string MESH_RENDER_JINDU = "meshRender_jindu";

	private const string MESH_RENDER_GUANG = "meshRender_guang";

	private const string IMAGE_GLOW = "Image_glow";

	private const string RECT_ROOT = "rect_root";

	private Animator m_anim;

	private MeshRenderer m_meshRenderJindu;

	private MeshRenderer m_meshRenderGuang;

	private LImage m_imageGlow;

	private RectTransform m_rectRoot;

	private const int _heroEntityHandleId = 101010;

	private const int _accElementId = 101010115;

	private const int _accImmuneElementId = 101010208;

	private const int _burstElementId = 101010129;

	private float _easingVal = 0.2f;

	private Material m_materialJinduInstance;

	private Material m_materialGuangInstance;

	private TimerComponent _timer;

	private float m_startTime;

	private float m_endTime;

	private bool m_isPlayIn;

	private bool m_notInBattle = true;

	private bool m_isBurst;

	private int m_lastLayerNum;

	private int m_monitorId;

	private int m_entityId;

	private ElementEventHandler m_cachedElementEventHandler;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animator>("anim");
		m_meshRenderJindu = bind.GetComponent<MeshRenderer>("meshRender_jindu");
		m_meshRenderGuang = bind.GetComponent<MeshRenderer>("meshRender_guang");
		m_imageGlow = bind.GetComponent<LImage>("Image_glow");
		m_rectRoot = bind.GetComponent<RectTransform>("rect_root");
	}

	public override void OnOpen()
	{
		if (SetHero(101010) != null)
		{
			RegisterListener();
			AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
			if (_heroEntityHandle?.GetEntity<HeroEntity>() != null)
			{
				bool flag = BattleManager.IsInBattle(_heroEntityHandle);
				m_notInBattle = !flag;
				m_rectRoot.localScale = (flag ? Vector3.one : Vector3.zero);
				SyncVisualFromElements();
			}
		}
	}

	public override void Created()
	{
		InitializeMaterialInstances();
		_timer = AddComponent<TimerComponent>();
	}

	public override void OnClose()
	{
		UnregisterListener();
		if (_timer != null && _timer.FindTimer("ExitFight"))
		{
			_timer.RemoveTimer("ExitFight");
		}
		ClearAnim();
		m_startTime = 0f;
		m_endTime = 0f;
		m_isBurst = false;
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
	}

	public override void Destroy()
	{
		CleanupMaterialInstances();
		base.Destroy();
	}

	private void OnPlayerFightStateChange(EPlayerEvent id, VarList args = null)
	{
		EPlayerFightState ePlayerFightState = (EPlayerFightState)args.GetInt(0);
		OnRemoveExitFightTimer();
		m_notInBattle = ePlayerFightState != EPlayerFightState.Fighting;
		if (ePlayerFightState == EPlayerFightState.Fighting)
		{
			ResetAnim();
		}
		else
		{
			OnExitFightTime();
		}
	}

	private void SyncVisualFromElements()
	{
		if (_heroEntityHandle?.GetEntity<HeroEntity>() == null)
		{
			return;
		}
		ClearAnim();
		HeroEntity entity = _heroEntityHandle.GetEntity<HeroEntity>();
		BaseElement existElement = entity.data.elementProperty.GetExistElement(101010129);
		if (existElement != null)
		{
			m_isPlayIn = false;
			m_endTime = existElement.endTime;
			m_startTime = existElement.beginLocalTime;
			PlayBurstAnim();
			return;
		}
		m_isBurst = false;
		m_startTime = 0f;
		m_endTime = 0f;
		if (m_anim != null && m_anim.isActiveAndEnabled)
		{
			m_anim.speed = 1f;
		}
		if (entity.data.elementProperty.GetExistElement(101010208) != null)
		{
			RefreshAccImmuneElement();
		}
		else
		{
			RefreshAccElement();
		}
	}

	private void OnExitFightTime()
	{
		_timer.AddTimerOnce("ExitFight", (float _) =>
		{
			if (!m_isBurst)
			{
				m_rectRoot.localScale = Vector3.zero;
			}
		}, 3f);
	}

	private void OnRemoveExitFightTimer()
	{
		m_rectRoot.localScale = Vector3.one;
		if (_timer.FindTimer("ExitFight"))
		{
			_timer.RemoveTimer("ExitFight");
		}
	}

	private void InitializeMaterialInstances()
	{
		if (m_meshRenderJindu != null && m_meshRenderJindu.MaterialGet("ModuleChargingSkill101010") != null)
		{
			m_materialJinduInstance = AssetManager.Instance.NewMaterial("ModuleChargingSkill101010 Jindu", m_meshRenderJindu.MaterialGet("ModuleChargingSkill101010"));
			m_meshRenderJindu.material = m_materialJinduInstance;
		}
		if (m_meshRenderGuang != null && m_meshRenderGuang.MaterialGet("ModuleChargingSkill101010") != null)
		{
			m_materialGuangInstance = AssetManager.Instance.NewMaterial("ModuleChargingSkill101010 Guang", m_meshRenderGuang.MaterialGet("ModuleChargingSkill101010"));
			m_meshRenderGuang.material = m_materialGuangInstance;
		}
	}

	private void CleanupMaterialInstances()
	{
		if (m_meshRenderJindu != null)
		{
			m_meshRenderJindu.MaterialDestroy();
		}
		if (m_materialJinduInstance != null)
		{
			AssetManager.Instance.DestroyNewAsset(m_materialJinduInstance);
			m_materialJinduInstance = null;
		}
		if (m_meshRenderGuang != null)
		{
			m_meshRenderGuang.MaterialDestroy();
		}
		if (m_materialGuangInstance != null)
		{
			AssetManager.Instance.DestroyNewAsset(m_materialGuangInstance);
			m_materialGuangInstance = null;
		}
	}

	public override void PreClose(Action<bool> callback)
	{
		callback(obj: true);
	}

	public override void OnShow()
	{
		if (_heroEntityHandle?.GetEntity<HeroEntity>() == null)
		{
			UnregisterListener();
			_heroEntityHandle = EntityManager.GetHeroByConfigId(101010);
			if (_heroEntityHandle?.GetEntity<HeroEntity>() == null)
			{
				return;
			}
			RegisterListener();
		}
		SyncVisualFromElements();
	}

	public override void OnHide()
	{
		ClearAnim();
	}

	protected override void RegisterListener()
	{
		if (_heroEntityHandle?.GetEntity<HeroEntity>() != null)
		{
			m_entityId = _heroEntityHandle.entity.data.entityId;
			m_monitorId = ElementMonitorManager.RegisterCheck(m_entityId, OnElementCheck, OnElementAdd, OnElementRemove);
			_heroEntityHandle?.GetEntity<HeroEntity>().handler.elementEventHandler.RegisterElementEventHandler(OnElementChange);
		}
	}

	protected override void UnregisterListener()
	{
		if (m_monitorId != 0)
		{
			ElementMonitorManager.UnRegisterCheck(m_entityId, m_monitorId);
		}
		m_monitorId = 0;
		m_entityId = 0;
		if (_heroEntityHandle?.GetEntity<HeroEntity>() != null)
		{
			_heroEntityHandle?.GetEntity<HeroEntity>().handler.elementEventHandler.UnRegisterElementEventHandle(OnElementChange);
		}
	}

	public override void RefreshUI(bool changeHero, int newEntityId = 0)
	{
		if (changeHero)
		{
			UnregisterListener();
		}
		base.RefreshUI(changeHero, newEntityId);
		if (_heroEntityHandle?.GetEntity<HeroEntity>() == null)
		{
			return;
		}
		if (changeHero)
		{
			RegisterListener();
		}
		OnShow();
		if (changeHero && m_notInBattle && !m_isBurst && m_rectRoot.localScale != Vector3.zero)
		{
			m_rectRoot.localScale = Vector3.zero;
			if (_timer.FindTimer("ExitFight"))
			{
				_timer.RemoveTimer("ExitFight");
			}
		}
	}

	private void OnElementChange(ElementEventInfo ele)
	{
		if (ele.configId == 101010115)
		{
			RefreshAccElement();
		}
		else if (ele.configId == 101010208)
		{
			RefreshAccImmuneElement();
		}
	}

	private bool OnElementCheck(ElementSnapshot ele)
	{
		if (ele.elementId != 101010115 && ele.elementId != 101010129)
		{
			return ele.elementId == 101010208;
		}
		return true;
	}

	private void OnElementAdd(ElementSnapshot ele)
	{
		if (ele.elementId == 101010115)
		{
			RefreshAccElement();
		}
		else if (ele.elementId == 101010129)
		{
			StartBurstAnim(ele);
		}
		else if (ele.elementId == 101010208)
		{
			RefreshAccImmuneElement();
		}
	}

	private void OnElementRemove(ElementSnapshot ele)
	{
		if (ele.elementId == 101010115)
		{
			RefreshAccElement();
		}
		else if (ele.elementId == 101010129)
		{
			m_startTime = 0f;
			m_endTime = 0f;
			ResetAnim();
			if (m_notInBattle)
			{
				OnRemoveExitFightTimer();
				OnExitFightTime();
			}
		}
		else if (ele.elementId == 101010208)
		{
			RefreshAccImmuneElement();
		}
	}

	private void RefreshAccImmuneElement()
	{
		if (_heroEntityHandle?.GetEntity<HeroEntity>() != null)
		{
			if (_heroEntityHandle?.GetEntity<HeroEntity>().data.elementProperty.GetExistElement(101010129) != null)
			{
				RefreshLayerNumber(100);
			}
			else
			{
				RefreshLayerNumber((_heroEntityHandle?.GetEntity<HeroEntity>().data.elementProperty.GetExistElement(101010208))?.numberLayers ?? 0);
			}
		}
	}

	private void RefreshAccElement()
	{
		if (_heroEntityHandle?.GetEntity<HeroEntity>() != null)
		{
			if (_heroEntityHandle?.GetEntity<HeroEntity>().data.elementProperty.GetExistElement(101010129) != null)
			{
				RefreshLayerNumber(100);
			}
			else
			{
				RefreshLayerNumber((_heroEntityHandle?.GetEntity<HeroEntity>().data.elementProperty.GetExistElement(101010115))?.numberLayers ?? 0);
			}
		}
	}

	private void RefreshLayerNumber(int layerNum)
	{
		if (m_startTime > 0f || m_isPlayIn)
		{
			return;
		}
		float num = (float)layerNum / 100f;
		if (m_notInBattle && m_lastLayerNum != layerNum)
		{
			OnRemoveExitFightTimer();
			OnExitFightTime();
		}
		if (!(m_materialJinduInstance == null) && !(m_materialGuangInstance == null))
		{
			m_materialJinduInstance.SetTextureOffset("_MaskTex", new Vector2(0f, math.clamp(1f - num, 0.08f, 0.96f)));
			float valueToClamp = ((layerNum == 0) ? 1f : (0.4f - num * 1.15f));
			m_materialGuangInstance.SetTextureOffset("_MainTex", new Vector2(0f, math.clamp(valueToClamp, -0.65f, 0.5f)));
			float a = ((layerNum == 0) ? 0f : 0.2f);
			if (num <= 0.25f)
			{
				a = num * 4f * 0.2f;
			}
			Color color = m_imageGlow.color;
			color.a = a;
			m_imageGlow.color = color;
			m_lastLayerNum = layerNum;
		}
	}

	private void StartBurstAnim(ElementSnapshot ele)
	{
		RefreshLayerNumber(0);
		m_isPlayIn = false;
		m_endTime = ele.endTime;
		m_startTime = ele.startTime;
		PlayBurstAnim();
	}

	private void PlayBurstAnim()
	{
		float num = m_endTime - m_startTime;
		float num2 = m_endTime - TimeManager.localTime;
		if ((double)num2 < 0.001 || (double)num < 0.001)
		{
			m_isBurst = false;
			ResetAnim();
			return;
		}
		m_isBurst = true;
		float num3 = 1f - num2 / num;
		float num4 = 7.22f;
		float num5 = 1.06f / num4;
		if (num3 < num5)
		{
			float valueToClamp = num3 / num5;
			if (m_anim.isActiveAndEnabled)
			{
				m_anim.Play("anim_101010_energybarfilled", -1, math.clamp(valueToClamp, 0.01f, 0.99f));
			}
		}
		else
		{
			float valueToClamp2 = (num3 - num5) / (1f - num5);
			if (m_anim.isActiveAndEnabled)
			{
				m_anim.Play("anim_101010_shanzi_out", -1, math.clamp(valueToClamp2, 0.01f, 0.99f));
			}
		}
		m_anim.speed = 0f;
	}

	private void ResetAnim()
	{
		if (m_isBurst)
		{
			m_isBurst = false;
			m_anim.speed = 1f;
			return;
		}
		m_isPlayIn = false;
		m_startTime = 0f;
		m_endTime = 0f;
		PlayAnim_In((float t) =>
		{
			RefreshAccElement();
		});
	}

	private void ClearAnim()
	{
		m_isPlayIn = false;
		if (_timer.FindTimer("PlayAnim_In"))
		{
			_timer.RemoveTimer("PlayAnim_In");
		}
	}

	private void PlayAnim_In(OnTimer callback)
	{
		if (!m_isPlayIn)
		{
			if (m_anim.isActiveAndEnabled)
			{
				m_anim.Play("anim_101010_shanzi_in");
				m_anim.speed = 1f;
			}
			m_isPlayIn = true;
			if (callback != null)
			{
				m_isPlayIn = false;
				_timer.AddTimerOnce("PlayAnim_In", callback, 0.667f);
			}
		}
	}

	public void OnUpdate(float time)
	{
		if (m_startTime > 0f)
		{
			PlayBurstAnim();
		}
		HeroEntity heroEntity = _heroEntityHandle?.GetEntity<HeroEntity>();
		if (heroEntity != null)
		{
			Camera mainCamera = CameraManager.mainCamera;
			if ((bool)mainCamera)
			{
				Vector3 vector = mainCamera.WorldToViewportPoint(heroEntity.characterMovement.collider.bounds.center);
				vector.z = 0f;
				vector.x = Mathf.Clamp(vector.x, 0.2f, 0.8f);
				vector.y = Mathf.Clamp(vector.y, 0.2f, 0.8f);
				Vector3 anchoredPosition3D = m_rectRoot.anchoredPosition3D;
				anchoredPosition3D.x = Mathf.Lerp(anchoredPosition3D.x, (vector.x - 0.5f) * 1500f, _easingVal);
				anchoredPosition3D.y = Mathf.Lerp(anchoredPosition3D.y, (vector.y - 0.5f) * 844f, _easingVal);
				m_rectRoot.anchoredPosition3D = anchoredPosition3D;
			}
		}
	}
}

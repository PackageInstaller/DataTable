using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class KiboDuelAreaHudView : HudViewHandler
{
	private KiboDuelAreaHudMono mono;

	private const string OCUPY_INIT_ANIM = "anim_areahud_changeinit";

	private const string OCUPY_BULE_ANIM = "anim_areahud_changeblue";

	private const string OCUPY_RED_ANIM = "anim_areahud_changered";

	private const string HEIGHT_UPON_INIT_ANIM = "anim_areahud_height_topdown";

	private const string HEIGHT_FREE_INIT_ANIM = "anim_areahud_height_normal";

	private const string HEIGHT_UPON_VIEW_ANIM = "anim_areahud_height_totopdown";

	private const string HEIGHT_FREE_VIEW_ANIM = "anim_areahud_height_tonormal";

	private const string BAR_ANIM = "anim_areahud_fill";

	private Vector3 m_CurrentPosition;

	private bool m_firstCalculateHasDone;

	private float m_minScale = 0.33f;

	private float m_maxScale = 1.2f;

	private KiboDuelAreaHudData data => m_DataHandler as KiboDuelAreaHudData;

	public LImage blueBar1 => mono.blueBar1;

	public LImage blueBar2 => mono.blueBar2;

	public LImage redBar1 => mono.redBar1;

	public LImage redBar2 => mono.redBar2;

	public GameObject selfOccupied => mono.selfOccupied;

	public GameObject enemtOcuppied => mono.enemtOcuppied;

	public GameObject ocupying => mono.ocupying;

	public Animation heightCtrlAnimation => mono.heightCtrlAnimation;

	public Animation ocupyingAnimation => mono.ocupyingAnimation;

	public Animation barAnimation => mono.barAnimation;

	public override void OnReset()
	{
		base.OnReset();
		if (mono != null)
		{
			Canvas orAddComponent = mono.gameObject.GetOrAddComponent<Canvas>();
			orAddComponent.enabled = false;
			orAddComponent.worldCamera = null;
			mono = null;
		}
		m_firstCalculateHasDone = false;
		ExternalManager.RemoveEvent(EExternalEventType.PetFightBirdView, OnPetFightBirdViewChanged);
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.KiBoDuelAreaOccupied, OnNeutralAreaChanged);
	}

	public override void OnGameObjectLoadDone(GameObject gameObject)
	{
		base.OnGameObjectLoadDone(gameObject);
		mono = gameObject.GetComponent<KiboDuelAreaHudMono>();
		Canvas orAddComponent = gameObject.GetOrAddComponent<Canvas>();
		orAddComponent.enabled = true;
		orAddComponent.worldCamera = CameraManager.mainCamera;
		ExternalManager.AddEvent(EExternalEventType.PetFightBirdView, OnPetFightBirdViewChanged);
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.KiBoDuelAreaOccupied, OnNeutralAreaChanged);
		InitHeightCtrAnimation();
		ocupyingAnimation?.Play("anim_areahud_changeinit");
	}

	private void InitHeightCtrAnimation()
	{
		if (KiboDuelAPI.IsEnableBirdView())
		{
			heightCtrlAnimation?.Play("anim_areahud_height_topdown");
		}
		else
		{
			heightCtrlAnimation?.Play("anim_areahud_height_normal");
		}
	}

	private void OnPetFightBirdViewChanged(BaseEventArgs args)
	{
		if (args is BirdViewArgs birdViewArgs)
		{
			if (birdViewArgs.isEnable)
			{
				heightCtrlAnimation?.Play("anim_areahud_height_totopdown");
			}
			else
			{
				heightCtrlAnimation?.Play("anim_areahud_height_tonormal");
			}
		}
	}

	private void OnNeutralAreaChanged(EBattleEvents id, VarList args)
	{
		ECampType eCampType = (ECampType)args.GetInt(0);
		if (eCampType == KiboDuelDefine.SelfCamp)
		{
			ocupyingAnimation?.Play("anim_areahud_changeblue");
			AudioManager.Play("Play_SFX_System_QiboChallenge_Capture_Success");
		}
		else if (eCampType == KiboDuelDefine.EnemyCamp)
		{
			ocupyingAnimation?.Play("anim_areahud_changered");
			AudioManager.Play("Play_SFX_System_QiboChallenge_Capture_Fail");
		}
	}

	public override void RefreshView()
	{
		selfOccupied.gameObject.SetActive(value: false);
		enemtOcuppied.gameObject.SetActive(value: false);
		if (data.ownerCamp == KiboDuelDefine.SelfCamp)
		{
			selfOccupied.gameObject.SetActive(value: true);
		}
		else if (data.ownerCamp == KiboDuelDefine.EnemyCamp)
		{
			enemtOcuppied.gameObject.SetActive(value: true);
		}
		else
		{
			_ = data.occupyingCamep;
			_ = 3;
		}
		SetBarPercent(data.SelfPercent);
	}

	private void SetBarPercent(float selfProgress)
	{
		float normalizedTime = 1f - selfProgress;
		AnimationState animationState = barAnimation.get_Item("anim_areahud_fill");
		if (!(animationState == null))
		{
			animationState.enabled = true;
			animationState.weight = 1f;
			animationState.normalizedTime = normalizedTime;
			barAnimation.Sample();
			animationState.enabled = false;
		}
	}

	public override void CaculateTransform()
	{
		base.CaculateTransform();
		if (!(m_gameObject == null))
		{
			m_CurrentPosition = m_gameObject.transform.position;
			WorldSceneManager.GetPositionHeight(m_CurrentPosition, out var height, out var _);
			m_CurrentPosition.y = (Mathf.Approximately(height, float.MinValue) ? m_CurrentPosition.y : height);
			m_gameObject.transform.position = m_CurrentPosition;
			float sqrMagnitude = (CameraManager.mainCamera.transform.position - m_CurrentPosition).sqrMagnitude;
			float scale = CalculateScale(sqrMagnitude);
			InternalCalculateTransform(scale);
		}
	}

	private void InternalCalculateTransform(float scale)
	{
		SetScale(scale, scale);
		bool flag = false;
		float num = 0.005f;
		float x = m_gameObject.transform.localScale.x;
		flag = ((!(x <= 0f)) ? (math.abs(scale - x) / x > num) : (scale >= 0f));
		if (flag || !m_firstCalculateHasDone)
		{
			m_firstCalculateHasDone = true;
			m_gameObject.transform.SetScale(m_Scale.x, m_Scale.y, 1f);
		}
	}

	private float CalculateScale(float sqrDis)
	{
		float zoomInDis = AzurWorld.HUDMgr.zoomInDis;
		float zoomOutDis = AzurWorld.HUDMgr.zoomOutDis;
		float zoomInScale = AzurWorld.HUDMgr.zoomInScale;
		float zoomOutScale = AzurWorld.HUDMgr.zoomOutScale;
		float num = 1f;
		if (sqrDis < zoomInDis)
		{
			num -= (zoomInDis - sqrDis) / zoomInDis * zoomInScale * 0.75f;
		}
		else if (sqrDis > zoomOutDis)
		{
			num += (sqrDis - zoomOutDis) / zoomOutDis * zoomOutScale * 0.25f;
		}
		return math.clamp(num * AzurWorld.HUDMgr.platformScale, m_minScale, m_maxScale);
	}
}

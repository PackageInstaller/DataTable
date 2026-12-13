using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattleEffect3DShowUICtrl : UIControllerBase
{
	private ConfigDataCharacterSkillEffectInfo m_effectConfig;

	private NormalSceneActor m_heroActor;

	private NormalSceneActor m_cooperateActor;

	private DramaTimeline m_dramaTimeLine;

	private MeshRenderer m_envMeshRenderer;

	private Material m_envMaterial;

	private int m_curSkinId;

	private const int PoolCapacity = 5;

	private Dictionary<string, GameObject> m_dramaPool = new Dictionary<string, GameObject>(5);

	[AutoBind("./PlatformRoot/DummyHero", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_heroDummy;

	[AutoBind("./PlatformRoot/DummyAnemy01", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_enemyDummy;

	[AutoBind("./PlatformRoot/DummyFriend01", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_friendDummy;

	[AutoBind("./Scenes/TongTian01_Ground_1520_01_Stc", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_envGo;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_envMeshRenderer = m_envGo.GetComponent<MeshRenderer>();
		m_envMaterial = m_envMeshRenderer.material;
	}

	public override void Clear()
	{
		base.Clear();
		TryReleasePreRes();
	}

	public void UpdateView(int _1)
	{
		ProjectUPlayerContext playerContext = GameStaticVar.playerContext;
		int num = ((m_effectConfig != null) ? m_effectConfig.CharId : 0);
		int skinId = playerContext.GetSkinId(num);
		if (m_effectConfig != null && m_effectConfig.ID == _1 && m_curSkinId == skinId)
		{
			if (m_dramaTimeLine != null)
			{
				m_dramaTimeLine.Stop();
				m_dramaTimeLine.Through(ThroughStopDramaTimeline);
				CancelInvoke("PlayDramaAgain");
				m_dramaTimeLine.ReStart(DramaTimelinePlayEnd);
			}
			return;
		}
		TryReleasePreRes();
		m_effectConfig = ConfigDataLoader.Instance.GetConfigDataCharacterSkillEffectInfo(_1);
		num = m_effectConfig.CharId;
		int cooperateCharId = m_effectConfig.CooperateCharId;
		int num2 = LayerMask.NameToLayer("3DUI");
		skinId = playerContext.GetSkinId(num);
		int weaponGrade = playerContext.GetWeaponGrade(num);
		m_curSkinId = skinId;
		m_heroActor = SceneActorUtility.CreateNormalSceneActor(num, weaponGrade, skinId, m_heroDummy);
		m_heroActor.transform.SetLayerRecursively(num2);
		m_cooperateActor = SceneActorUtility.CreateNormalSceneActor(cooperateCharId, 0, 0, m_enemyDummy);
		m_cooperateActor.transform.SetLayerRecursively(num2);
		if (!m_dramaPool.TryGetValue(m_effectConfig.Drama, out var value))
		{
			value = Object.Instantiate(AssetUtility.GetAsset<GameObject>(m_effectConfig.Drama), gameObject.transform);
			m_dramaPool.set_Item(m_effectConfig.Drama, value);
		}
		DramaSequenceAnimationWrap component = value.GetComponent<DramaSequenceAnimationWrap>();
		m_dramaTimeLine = component.Register();
		m_dramaTimeLine.Through(OnDramaTimelineThrough);
		m_dramaTimeLine.Start(DramaTimelinePlayEnd);
	}

	public void StopDrama()
	{
		if (m_dramaTimeLine != null && m_dramaTimeLine.State != UnitState.Stopped)
		{
			m_dramaTimeLine.Stop();
			m_dramaTimeLine.Through(ThroughStopDramaTimeline);
			CancelInvoke("PlayDramaAgain");
		}
	}

	private void OnDramaTimelineThrough(DramaBase _1)
	{
		if (_1 is DramaPlayAnimationOutBattle dramaPlayAnimationOutBattle)
		{
			if (dramaPlayAnimationOutBattle.attachType == DramaAttachType.Self)
			{
				dramaPlayAnimationOutBattle.SetActor(m_heroActor);
			}
			else
			{
				dramaPlayAnimationOutBattle.SetActor(m_cooperateActor);
			}
		}
		else if (_1 is DramaPlayEfxOutBattle dramaPlayEfxOutBattle)
		{
			dramaPlayEfxOutBattle.m_layerMask = LayerMask.NameToLayer("3DUI");
			if (dramaPlayEfxOutBattle.AttachType == DramaAttachType.Self)
			{
				dramaPlayEfxOutBattle.SetParent(m_heroActor.transform);
			}
			else
			{
				dramaPlayEfxOutBattle.SetParent(m_cooperateActor.transform);
			}
		}
		else if (_1 is DramaFadeOutBattle dramaFadeOutBattle)
		{
			dramaFadeOutBattle.EventOnFade = OnFadeCallBack;
			dramaFadeOutBattle.ParseData();
		}
		else if (!(_1 is DramaDelayTime))
		{
			_1.Set("mute", _1: true);
			_1.ParseData();
		}
	}

	private void ThroughStopDramaTimeline(DramaBase _1)
	{
		if (_1 is DramaPlayEfxOutBattle dramaPlayEfxOutBattle)
		{
			dramaPlayEfxOutBattle.Stop();
		}
	}

	private void OnFadeCallBack(Color _1)
	{
		if (!(m_envMeshRenderer == null))
		{
			m_envMaterial.color = _1;
			m_envMeshRenderer.material = m_envMaterial;
		}
	}

	private void DramaTimelinePlayEnd()
	{
		Invoke("PlayDramaAgain", 2f);
	}

	private void PlayDramaAgain()
	{
		if (m_dramaTimeLine != null && m_dramaPool.Count != 0)
		{
			m_dramaTimeLine.ReStart(DramaTimelinePlayEnd);
		}
	}

	private void TryReleasePreRes()
	{
		CancelInvoke("PlayDramaAgain");
		if (m_heroActor != null)
		{
			SceneActorUtility.DespawnTransform(m_heroActor.transform);
		}
		if ((bool)m_cooperateActor)
		{
			SceneActorUtility.DespawnTransform(m_cooperateActor.transform);
		}
		if (m_dramaPool.Count >= 5)
		{
			foreach (KeyValuePair<string, GameObject> item in m_dramaPool)
			{
				Object.DestroyImmediate(item.Value);
			}
			m_dramaPool.Clear();
		}
		if (m_dramaTimeLine != null)
		{
			m_dramaTimeLine.Through(ThroughStopDramaTimeline);
			m_dramaTimeLine.Stop();
		}
	}
}

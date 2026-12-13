using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GreenSnakeSpineContentController : UIControllerBase
{
	public SpineActor m_spineBg;

	public SpineActor m_spineBoy;

	public SpineActor m_spineGirl;

	public SpineActor m_spineFront;

	public SpineActor m_spinePass;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_spineCtrl;

	[AutoBind("./SpineBg", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spineDummyBg;

	[AutoBind("./SpineFont", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spineDummyFont;

	[AutoBind("./SpineBoy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spineDummyBoy;

	[AutoBind("./SpineGirl", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spineDummyGirl;

	[AutoBind("./SpinePassBg", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spineDummyPassBg;

	public void PlayChapterAnimation(int _1, Action _1 = null)
	{
		ConfigDataGreenSnakeUIAction conf = ConfigDataLoader.Instance.GetConfigDataGreenSnakeUIAction(_1);
		if (conf != null)
		{
			Debug.LogWarning("Animation :" + conf.BgAnimation + "_01");
			m_spineBg.Play(conf.BgAnimation + "_01", 0f, _1: false, () =>
			{
				Debug.LogWarning("Animation :" + conf.BgAnimation + "_02");
				m_spineBg.Play(conf.BgAnimation + "_02", 0f, _1: true, _1);
			});
			m_spineFront.Play(conf.FontAnimation + "_01", 0f, _1: false, () =>
			{
				m_spineFront.Play(conf.FontAnimation + "_02", 0f, true);
			});
		}
	}

	public void PlayChapterOutAnimation(int _1, Action _1 = null)
	{
		ConfigDataGreenSnakeUIAction configDataGreenSnakeUIAction = ConfigDataLoader.Instance.GetConfigDataGreenSnakeUIAction(_1);
		if (configDataGreenSnakeUIAction != null)
		{
			Debug.LogWarning("Out Spine is :" + configDataGreenSnakeUIAction.BgAnimation + "_03");
			m_spineBg.Play(configDataGreenSnakeUIAction.BgAnimation + "_03", 0f, _1: false, _1);
			m_spineFront.Play(configDataGreenSnakeUIAction.FontAnimation + "_03", 0f, false);
		}
	}

	public void PlayPassAnimation(Action _1)
	{
		m_spinePass.SetActiveSafely(_1: true);
		m_spinePass.Play("idle", 0f, _1: false, _1);
	}

	public void SetPassSpineActive(bool _1)
	{
		m_spinePass.SetActiveSafely(_1);
	}

	public void CreateActorSpine(int _1)
	{
		ConfigDataGreenSnakeUIAction configDataGreenSnakeUIAction = ConfigDataLoader.Instance.GetConfigDataGreenSnakeUIAction(_1);
		if (configDataGreenSnakeUIAction != null)
		{
			ClearCharActor();
			m_spineBoy = CreateSpine(configDataGreenSnakeUIAction.LeftActorRes, m_spineDummyBoy);
			if ((bool)m_spineBoy)
			{
				m_spineBoy.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
			}
			m_spineGirl = CreateSpine(configDataGreenSnakeUIAction.RightActorRes, m_spineDummyGirl);
			if ((bool)m_spineGirl)
			{
				m_spineGirl.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
			}
			m_spineCtrl.SetToUIStateExtra("In");
		}
	}

	public void ClearCharActor()
	{
		if (m_spineBoy != null)
		{
			GameObject obj = m_spineBoy.gameObject;
			UnityEngine.Object.Destroy(m_spineBoy);
			UnityEngine.Object.Destroy(obj);
		}
		m_spineBoy = null;
		if (m_spineGirl != null)
		{
			GameObject obj2 = m_spineGirl.gameObject;
			UnityEngine.Object.Destroy(m_spineGirl);
			UnityEngine.Object.Destroy(obj2);
		}
		m_spineGirl = null;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_spineBg = CreateSpine("Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Baisheillation_ABS/Baisheillation_post_Graphic_Prefab.prefab", m_spineDummyBg.gameObject);
		m_spineFront = CreateSpine("Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Baisheillation_ABS/Baisheillation_front_Graphic_Prefab.prefab", m_spineDummyFont.gameObject);
		m_spinePass = CreateSpine("Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Baisheillation_ABS/Baisheillation_Transition_Graphic_Prefab.prefab", m_spineDummyPassBg.gameObject);
		m_spinePass.SetActiveSafely(_1: false);
	}

	private SpineActor CreateSpine(string _1, GameObject _1)
	{
		if (_1 == null || string.IsNullOrEmpty(_1))
		{
			Debug.LogWarning("In CreateSpine, get spine error !!!");
			return null;
		}
		SpineActor orAddComponent = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(_1), _1.transform).GetOrAddComponent<SpineActor>();
		orAddComponent.Init();
		return orAddComponent;
	}
}

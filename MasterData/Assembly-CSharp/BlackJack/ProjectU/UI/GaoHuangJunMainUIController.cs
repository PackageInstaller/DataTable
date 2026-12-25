using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GaoHuangJunMainUIController : UIControllerBase
{
	public Action EventOnPlayAnimEndShowUI;

	private string[] m_pointerAnimNames = new string[8] { "1_2", "2_3", "3_4", "4_5", "5_6", "6_7", "7_8", "1_2" };

	private const string s_sceneAnim_go_sunrise = "bai1_1";

	private const string s_sceneAnim_idle_sunrise = "bai1_2";

	private const string s_sceneAnim_go_night = "hei_1";

	private const string s_sceneAnim_idle_night = "hei_2";

	private const string s_sceneAnim_go_day = "bai2_1";

	private const string s_sceneAnim_idle_day = "bai2_2";

	private const string s_riguiAnim_comeout = "idle_1";

	private const string s_riguiAnim_idle = "idle_2";

	private SkeletonGraphic m_sceneGraphic;

	private Spine.AnimationState m_sceneAnimState;

	private SkeletonGraphic m_riguiGraphic;

	private Spine.AnimationState m_riguiAnimState;

	private bool m_isUIHide;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./Root/LeftTopGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Root/RightTopGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./Root/ButtonGroup/WanLiHanButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_wanLiHanBtn;

	[AutoBind("./Root/ButtonGroup/SummonButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_summonBtn;

	[AutoBind("./Root/ButtonGroup/CatStoreButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_storeBtn;

	[AutoBind("./Root/QiChengButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_startBtn;

	[AutoBind("./Root/BGGroup/HhmcSpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sceneSpineDummy;

	[AutoBind("./Root/BGGroup/RiguiSpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_riGuiSpineDummy;

	[AutoBind("./Root/BGGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_BGGroup;

	[AutoBind("./Root/LeftTopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftTopGroup;

	[AutoBind("./Root/RightTopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightTopGroup;

	[AutoBind("./Root/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buttomGroup;

	[AutoBind("./Root/QiChengButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_qiChengBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		LoadSceneSpine();
	}

	public override void Clear()
	{
		base.Clear();
		if (m_sceneAnimState != null)
		{
			m_sceneAnimState.Complete -= OnScenePlayEnd;
			m_sceneAnimState = null;
		}
		if ((bool)m_sceneGraphic)
		{
			m_sceneGraphic.Clear();
			m_sceneGraphic = null;
		}
		if (m_riguiAnimState != null)
		{
			m_riguiAnimState.Complete -= OnRiguiPlayEnd;
			m_riguiAnimState = null;
		}
		if ((bool)m_riguiGraphic)
		{
			m_riguiGraphic.Clear();
			m_riguiGraphic = null;
		}
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void PlayShowOnBattleBack(int p1, int p2)
	{
		m_BGGroup.SetActiveSafely(p2: true);
		HideUI(p1: true);
		int sceneAnimIndex = GetSceneAnimIndex(p1);
		int sceneAnimIndex2 = GetSceneAnimIndex(p2);
		if (sceneAnimIndex != sceneAnimIndex2)
		{
			switch (sceneAnimIndex2)
			{
			case 0:
				PlaySceneNight2Sunrise();
				break;
			case 1:
				PlaySceneSunrise2Day();
				break;
			default:
				PlaySceneDay2Night();
				break;
			}
		}
		else
		{
			switch (sceneAnimIndex2)
			{
			case 0:
				PlaySceneIdle("bai1_2");
				break;
			case 1:
				PlaySceneIdle("bai2_2");
				break;
			default:
				PlaySceneIdle("hei_2");
				break;
			}
		}
		PlayRiguiComeout(p1, p2);
	}

	public void PlayShowOnOpen(int p1)
	{
		switch (GetSceneAnimIndex(p1))
		{
		case 0:
			PlaySceneIdle("bai1_2");
			break;
		case 1:
			PlaySceneIdle("bai2_2");
			break;
		default:
			PlaySceneIdle("hei_2");
			break;
		}
		PlayRiguiComeout(p1);
	}

	public void PlayShowIdle(int p1)
	{
		switch (GetSceneAnimIndex(p1))
		{
		case 0:
			PlaySceneIdle("bai1_2");
			break;
		case 1:
			PlaySceneIdle("bai2_2");
			break;
		default:
			PlaySceneIdle("hei_2");
			break;
		}
		PlayRiguiIdle(p1);
	}

	public void HideUI(bool p1)
	{
		p1 &= m_sceneAnimState != null && m_riguiAnimState != null;
		m_isUIHide = p1;
		m_leftTopGroup.SetActiveSafely(!p1);
		m_rightTopGroup.SetActiveSafely(!p1);
		m_buttomGroup.SetActiveSafely(!p1);
		m_qiChengBtn.SetActiveSafely(!p1);
	}

	public void ShowUI()
	{
		HideUI(p1: false);
		m_rootStateCtrl.SetToUIStateExtra("Show");
		if (EventOnPlayAnimEndShowUI != null)
		{
			EventOnPlayAnimEndShowUI();
		}
	}

	private void PlaySceneIdle(string p1)
	{
		if (m_sceneAnimState != null)
		{
			try
			{
				m_sceneAnimState.SetAnimation(0, p1, loop: true);
			}
			catch
			{
			}
		}
	}

	public void PlaySceneSunrise2Day()
	{
		if (m_sceneAnimState != null)
		{
			try
			{
				TrackEntry trackEntry = m_sceneAnimState.SetAnimation(0, "bai2_1", loop: false);
				trackEntry.MixDuration = 0f;
				trackEntry.TrackTime = 0f;
				m_sceneAnimState.AddAnimation(0, "bai2_2", loop: true, 0f);
			}
			catch
			{
			}
		}
	}

	public void PlaySceneDay2Night()
	{
		if (m_sceneAnimState != null)
		{
			try
			{
				TrackEntry trackEntry = m_sceneAnimState.SetAnimation(0, "hei_1", loop: false);
				trackEntry.MixDuration = 0f;
				trackEntry.TrackTime = 0f;
				m_sceneAnimState.AddAnimation(0, "hei_2", loop: true, 0f);
			}
			catch
			{
			}
		}
	}

	public void PlaySceneNight2Sunrise()
	{
		if (m_sceneAnimState != null)
		{
			try
			{
				TrackEntry trackEntry = m_sceneAnimState.SetAnimation(0, "bai1_1", loop: false);
				trackEntry.MixDuration = 0f;
				trackEntry.TrackTime = 0f;
				m_sceneAnimState.AddAnimation(0, "bai1_2", loop: true, 0f);
			}
			catch
			{
			}
		}
	}

	private void OnScenePlayEnd(TrackEntry p1)
	{
		if (m_sceneAnimState != null && !(p1.Animation.Name == "bai1_1"))
		{
			_ = p1.Animation.Name == "hei_1";
		}
	}

	private void OnRiguiPlayEnd(TrackEntry p1)
	{
		if (m_riguiAnimState == null)
		{
			if (m_isUIHide)
			{
				ShowUI();
			}
		}
		else if (p1.TrackIndex == 0)
		{
			if (!(p1.Animation.Name == "idle_1") && m_isUIHide)
			{
				TrackEntry current = m_riguiAnimState.GetCurrent(1);
				if (current == null || (current.IsComplete && current.Next == null))
				{
					ShowUI();
				}
			}
		}
		else if (p1.TrackIndex == 1 && m_isUIHide && p1.Next == null)
		{
			ShowUI();
		}
	}

	private void PlayRiguiIdle(int p1 = 0)
	{
		if (m_riguiAnimState != null)
		{
			try
			{
				m_riguiAnimState.SetAnimation(0, "idle_2", loop: true).MixDuration = 0f;
				TrackEntry trackEntry = m_riguiAnimState.SetAnimation(1, GetPointerAnim(p1), loop: false);
				trackEntry.MixDuration = 0f;
				trackEntry.TrackTime = trackEntry.Animation.Duration * 0.98f;
			}
			catch
			{
			}
		}
	}

	private string GetPointerAnim(int p1)
	{
		int num = p1 % m_pointerAnimNames.Length;
		if (num < 0)
		{
			num += m_pointerAnimNames.Length;
		}
		return m_pointerAnimNames[num];
	}

	private void PlayRiguiComeout(int p1 = 0)
	{
		if (m_riguiAnimState != null)
		{
			try
			{
				TrackEntry trackEntry = m_riguiAnimState.SetAnimation(0, "idle_1", loop: false);
				trackEntry.MixDuration = 0f;
				trackEntry.TrackTime = 0f;
				m_riguiAnimState.AddAnimation(0, "idle_2", loop: true, 0f);
				TrackEntry trackEntry2 = m_riguiAnimState.SetAnimation(1, GetPointerAnim(p1), loop: false);
				trackEntry2.Delay = trackEntry.Animation.Duration;
				trackEntry2.TrackTime = trackEntry2.Animation.Duration * 0.98f;
			}
			catch
			{
			}
		}
	}

	private void PlayRiguiComeout(int p1, int p2)
	{
		if (m_riguiAnimState == null)
		{
			return;
		}
		try
		{
			TrackEntry trackEntry = m_riguiAnimState.SetAnimation(0, "idle_1", loop: false);
			trackEntry.MixDuration = 0f;
			trackEntry.TrackTime = 0f;
			m_riguiAnimState.AddAnimation(0, "idle_2", loop: true, 0f);
			p2 = Mathf.Clamp(p2, 0, m_pointerAnimNames.Length - 1);
			p1 = Mathf.Clamp(p1, 0, p2);
			m_riguiAnimState.SetAnimation(1, GetPointerAnim(p1), loop: false).Delay = trackEntry.Animation.Duration * 0.9f;
			for (int i = p1 + 1; i <= p2; i++)
			{
				m_riguiAnimState.AddAnimation(1, GetPointerAnim(i), loop: false, 0f);
			}
		}
		catch
		{
			ShowUI();
		}
	}

	private void LoadSceneSpine()
	{
		string text = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Scene_Hhmc_ABS/Scene_Hhmc_Graphic_Prefab.prefab";
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(text);
		if (gameObject != null)
		{
			GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(gameObject, m_sceneSpineDummy.transform);
			SpineActor component = gameObject2.GetComponent<SpineActor>();
			if (component != null)
			{
				UnityEngine.Object.Destroy(component);
			}
			m_sceneGraphic = gameObject2.GetComponent<SkeletonGraphic>();
			if (m_sceneGraphic != null)
			{
				try
				{
					m_sceneAnimState = m_sceneGraphic.AnimationState;
					m_sceneGraphic.Initialize(overwrite: false);
					if (m_sceneAnimState != null)
					{
						m_sceneAnimState.Complete += OnScenePlayEnd;
					}
				}
				catch
				{
				}
			}
		}
		else
		{
			Debug.LogErrorFormat("[GaoHuangJunUITask]找不到Scene立绘（spine），资源路径:{0}", text);
		}
		string text2 = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Scene_Hhmc_ABS/Scene_Rigui_Graphic_Prefab.prefab";
		GameObject gameObject3 = ResourceManager.Instance.LoadAssetSync<GameObject>(text2);
		if (gameObject3 != null)
		{
			GameObject gameObject4 = GameObjectInstanteUtil.Instantiate(gameObject3, m_riGuiSpineDummy.transform);
			SpineActor component2 = gameObject4.GetComponent<SpineActor>();
			if (component2 != null)
			{
				UnityEngine.Object.Destroy(component2);
			}
			m_riguiGraphic = gameObject4.GetComponent<SkeletonGraphic>();
			if (!(m_riguiGraphic != null))
			{
				return;
			}
			try
			{
				m_riguiAnimState = m_riguiGraphic.AnimationState;
				m_riguiGraphic.Initialize(overwrite: false);
				if (m_riguiAnimState != null)
				{
					m_riguiAnimState.Complete += OnRiguiPlayEnd;
				}
				return;
			}
			catch
			{
				return;
			}
		}
		Debug.LogErrorFormat("[GaoHuangJunUITask]找不到日晷立绘（spine），资源路径:{0}", text2);
	}

	private bool IsDay(int p1)
	{
		if (p1 < 0 || p1 >= 4)
		{
			return p1 >= 7;
		}
		return true;
	}

	private int GetSceneAnimIndex(int p1)
	{
		switch (p1)
		{
		default:
			return 0;
		case 5:
		case 6:
			return 2;
		case 1:
		case 2:
		case 3:
		case 4:
			return 1;
		}
	}
}

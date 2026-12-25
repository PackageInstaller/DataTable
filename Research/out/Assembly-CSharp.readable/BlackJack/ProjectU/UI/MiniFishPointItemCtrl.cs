using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MiniFishPointItemCtrl : UIControllerBase
{
	private float m_finishTime;

	public bool m_isActive;

	public ConfigDataFishPointInfo m_fishPointConf;

	public float m_curTime;

	public int m_pos;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ctrl;

	[AutoBind("./Chunjie_fupiao_Graphic_Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public SpineActor m_actor1;

	[AutoBind("./ClickEffect", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_clickEffect;

	public bool CanClick { get; private set; }

	public event Action<MiniFishPointItemCtrl, bool> OnEnd;

	public void ShowView(ConfigDataFishPointInfo p1, int p2)
	{
		m_fishPointConf = p1;
		m_curTime = 0f;
		m_isActive = true;
		m_finishTime = (float)m_fishPointConf.FishTime / 1000f;
		gameObject.SetActiveSafely(p2: true);
		CanClick = true;
		m_pos = p2;
		if (m_fishPointConf.FishPointType == FishPointType.FishPointType_Normal)
		{
			m_ctrl.SetToUIStateExtra("Normal");
		}
		else if (m_fishPointConf.FishPointType == FishPointType.FishPointType_Senior)
		{
			m_ctrl.SetToUIStateExtra("High");
		}
		else if (m_fishPointConf.FishPointType == FishPointType.FishPointType_Special)
		{
			m_ctrl.SetToUIStateExtra("Fast");
		}
		else if (m_fishPointConf.FishPointType == FishPointType.FishPointType_Fast)
		{
			m_ctrl.SetToUIStateExtra("Special");
		}
		m_actor1.SetActiveSafely(p2: false);
		m_clickEffect.SetActiveSafely(p2: false);
	}

	public void SetDropAni(Action p1, ConfigDataFishInfo p2 = null)
	{
		PlyAnimation("shuibo_fupiao1", p2: false, null, p4: false, () =>
		{
			string p3 = "shuibo_fupiao3";
			if (p2.Rarity == Rarity.Rarity_SSR)
			{
				p3 = "shuibo_fupiao4";
			}
			PlyAnimation(p3, p2: false, "shuibo_fupiao5", p4: false, p1);
		});
	}

	public void PlyAnimation(string p1, bool p2, string p3 = null, bool p4 = true, Action p5 = null)
	{
		m_actor1.SetActiveSafely(p2: true);
		m_actor1.Play(p1, 0f, p3: false, () =>
		{
			if (!string.IsNullOrEmpty(p3))
			{
				m_actor1.Play(p3, 0f, p4, p5);
			}
			else if (p5 != null)
			{
				p5();
			}
		});
	}

	public void SetGetFishState(Action p1 = null)
	{
		PlyAnimation("shuibo_fupiao1", p2: false, "shuibo_fupiao2");
		m_clickEffect.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			m_clickEffect.SetActiveSafely(p2: false);
			if (p1 != null)
			{
				p1();
			}
		});
	}

	public void Hide()
	{
		m_curTime = 0f;
		m_isActive = false;
		gameObject.SetActiveSafely(p2: false);
	}

	public int Pos()
	{
		return m_pos;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClick);
		m_actor1.Init();
	}

	public void Tick(float p1)
	{
		if (!m_isActive || m_fishPointConf == null)
		{
			return;
		}
		m_curTime += p1;
		if (m_curTime >= m_finishTime)
		{
			m_curTime = 0f;
			Hide();
			if (OnEnd != null)
			{
				OnEnd(this, arg2: false);
			}
		}
	}

	private void OnClick()
	{
		if (CanClick)
		{
			CanClick = false;
			if (OnEnd != null)
			{
				OnEnd(this, arg2: true);
			}
		}
	}
}

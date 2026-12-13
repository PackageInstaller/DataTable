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

	public void ShowView(ConfigDataFishPointInfo _1, int _1)
	{
		m_fishPointConf = _1;
		m_curTime = 0f;
		m_isActive = true;
		m_finishTime = (float)m_fishPointConf.FishTime / 1000f;
		gameObject.SetActiveSafely(_1: true);
		CanClick = true;
		m_pos = _1;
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
		m_actor1.SetActiveSafely(_1: false);
		m_clickEffect.SetActiveSafely(_1: false);
	}

	public void SetDropAni(Action _1, ConfigDataFishInfo _1 = null)
	{
		PlyAnimation("shuibo_fupiao1", _1: false, null, _1: false, () =>
		{
			string text = "shuibo_fupiao3";
			if (_1.Rarity == Rarity.Rarity_SSR)
			{
				text = "shuibo_fupiao4";
			}
			PlyAnimation(text, _1: false, "shuibo_fupiao5", _1: false, _1);
		});
	}

	public void PlyAnimation(string _1, bool _1, string _1 = null, bool _1 = true, Action _1 = null)
	{
		m_actor1.SetActiveSafely(_1: true);
		m_actor1.Play(_1, 0f, _1: false, () =>
		{
			if (!string.IsNullOrEmpty(_1))
			{
				m_actor1.Play(_1, 0f, _1, _1);
			}
			else if (_1 != null)
			{
				_1();
			}
		});
	}

	public void SetGetFishState(Action _1 = null)
	{
		PlyAnimation("shuibo_fupiao1", _1: false, "shuibo_fupiao2");
		m_clickEffect.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			m_clickEffect.SetActiveSafely(_1: false);
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public void Hide()
	{
		m_curTime = 0f;
		m_isActive = false;
		gameObject.SetActiveSafely(_1: false);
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

	public void Tick(float _1)
	{
		if (!m_isActive || m_fishPointConf == null)
		{
			return;
		}
		m_curTime += _1;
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

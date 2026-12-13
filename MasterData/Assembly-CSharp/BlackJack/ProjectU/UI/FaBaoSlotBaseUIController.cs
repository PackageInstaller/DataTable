using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public abstract class FaBaoSlotBaseUIController : UIControllerBase
{
	public int m_slotId;

	public FaBaoActor m_faBaoActor;

	public ConfigDataFaBaoSoulSlotInfo m_slotConf;

	protected FaBaoSoulSlotInfo m_slotInfo;

	protected FaBaoSoulType m_soulType;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_redCmp;

	[AutoBind("./ActiveEffect", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_activeEffect;

	public bool IsUnlock
	{
		get
		{
			if (m_slotInfo != null)
			{
				return m_slotInfo.Unlock;
			}
			return false;
		}
	}

	public ConfigDataFaBaoSoulSlotExtInfo CurSoulSlotExtInfo
	{
		get
		{
			int num = ((m_slotInfo != null) ? m_slotInfo.PointLevel : 0);
			return m_slotConf.GetPointLevelInfo(num);
		}
	}

	public event Action<FaBaoSlotBaseUIController> EventOnClick;

	public void ShowView(int _1, FaBaoActor _1)
	{
		m_slotId = _1;
		m_faBaoActor = _1;
		m_slotConf = ConfigDataLoader.Instance.GetConfigDataFaBaoSoulSlotInfo(_1);
		m_slotInfo = _1._0024ZjC(_1, out m_soulType);
		ShowInternal();
	}

	public virtual void ShowOpenEff(Action _1)
	{
		m_activeEffect.SetToUIStateExtra("Active", _1: false, _1: true, delegate
		{
			m_activeEffect.SetActiveSafely(_1: false);
			if (_1 != null)
			{
				_1();
			}
		});
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClick);
	}

	private void OnClick()
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}

	protected virtual void ShowInternal()
	{
	}

	protected void UpdateRedCmp()
	{
		if (m_redCmp != null)
		{
			m_redCmp._0024dpb(0, m_faBaoActor._0024AKd().ID.ToString(), _1: false);
			m_redCmp._0024dpb(1, m_slotId.ToString());
			m_redCmp._0024cpb();
		}
	}
}

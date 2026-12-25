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
			int p = ((m_slotInfo != null) ? m_slotInfo.PointLevel : 0);
			return m_slotConf.GetPointLevelInfo(p);
		}
	}

	public event Action<FaBaoSlotBaseUIController> EventOnClick;

	public void ShowView(int p1, FaBaoActor p2)
	{
		m_slotId = p1;
		m_faBaoActor = p2;
		m_slotConf = ConfigDataLoader.Instance.GetConfigDataFaBaoSoulSlotInfo(p1);
		m_slotInfo = p2._0024UOC(p1, out m_soulType);
		ShowInternal();
	}

	public virtual void ShowOpenEff(Action p1)
	{
		m_activeEffect.SetToUIStateExtra("Active", p2: false, p3: true, (bool flag) =>
		{
			m_activeEffect.SetActiveSafely(p2: false);
			if (p1 != null)
			{
				p1();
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
			m_redCmp._0024oPb(0, m_faBaoActor._0024Fqd().ID.ToString(), p3: false);
			m_redCmp._0024oPb(1, m_slotId.ToString());
			m_redCmp._0024nPb();
		}
	}
}

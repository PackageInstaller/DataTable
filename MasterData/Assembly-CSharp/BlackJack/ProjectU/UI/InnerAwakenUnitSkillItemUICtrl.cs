using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class InnerAwakenUnitSkillItemUICtrl : UIControllerBase
{
	private int m_skillId;

	private SkillTypeEnum m_skillType;

	private IStaticActor m_staticActor;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickBtn;

	public int SkillId => m_skillId;

	public SkillTypeEnum SkillType => m_skillType;

	public SkillStatus SkillStatus { get; private set; }

	public event Action<InnerAwakenUnitSkillItemUICtrl, IStaticActor> EventOnSkillItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickBtn.OnClick.AddListener(OnClick);
	}

	public void ShowSkillItemInfo(int p1, SkillTypeEnum p2, SkillStatus p3 = SkillStatus.Learned, IStaticActor p4 = null)
	{
		m_skillId = p1;
		m_skillType = p2;
		SkillStatus = p3;
		m_staticActor = p4;
		if (p1 <= 0)
		{
			m_mainStateCtrl.SetToUIStateExtra("None1", p2: true);
		}
		else
		{
			SetSelectActive(p1: false);
		}
	}

	public void SetSelectActive(bool p1)
	{
		if (SkillStatus == SkillStatus.Locked)
		{
			m_mainStateCtrl.SetToUIStateExtra(p1 ? "LockSelect" : "Lock", p2: true);
		}
		else
		{
			m_mainStateCtrl.SetToUIStateExtra(p1 ? "Select" : "UnSelect", p2: true);
		}
	}

	private void OnClick()
	{
		EventOnSkillItemClick?.Invoke(this, m_staticActor);
	}
}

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

	public void ShowSkillItemInfo(int _1, SkillTypeEnum _1, SkillStatus _1 = SkillStatus.Learned, IStaticActor _1 = null)
	{
		m_skillId = _1;
		m_skillType = _1;
		SkillStatus = _1;
		m_staticActor = _1;
		if (_1 <= 0)
		{
			m_mainStateCtrl.SetToUIStateExtra("None1", true);
		}
		else
		{
			SetSelectActive(_1: false);
		}
	}

	public void SetSelectActive(bool _1)
	{
		if (SkillStatus == SkillStatus.Locked)
		{
			m_mainStateCtrl.SetToUIStateExtra(_1 ? "LockSelect" : "Lock", true);
		}
		else
		{
			m_mainStateCtrl.SetToUIStateExtra(_1 ? "Select" : "UnSelect", true);
		}
	}

	private void OnClick()
	{
		EventOnSkillItemClick?.Invoke(this, m_staticActor);
	}
}

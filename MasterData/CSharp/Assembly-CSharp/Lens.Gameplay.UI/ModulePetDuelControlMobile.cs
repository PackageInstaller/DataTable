using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModulePetDuelControlMobile : UIModule
{
	private const string ON_JUMP = "on_jump";

	protected ActionBinderWrap p_onJump;

	private const string RECT_DODGE = "rect_dodge";

	protected RectTransform p_rectDodge;

	private bool m_isStarted;

	public override void BindComponent()
	{
		base.BindComponent();
		p_onJump = new ActionBinderWrap("on_jump", bind);
		p_rectDodge = bind.GetComponent<RectTransform>("rect_dodge");
	}

	public override void Created()
	{
	}

	public override void OnOpen()
	{
		p_onJump += new UnityAction(onClick_jump);
	}

	public override void OnShow()
	{
	}

	public override void OnClose()
	{
		p_onJump -= new UnityAction(onClick_jump);
	}

	public void DuelStart(bool isStart)
	{
		if (m_isStarted != isStart)
		{
			m_isStarted = isStart;
			if (isStart && p_rectDodge != null)
			{
				AddModule<ModuleBattleDodgeSkillBtnMobile, GameObject>(this, p_rectDodge.gameObject);
			}
			else
			{
				RemoveModule<ModuleBattleDodgeSkillBtnMobile>();
			}
		}
	}

	private void onClick_jump()
	{
		LuaShitManager.PlayerManager.DoAction("fireJump");
	}
}

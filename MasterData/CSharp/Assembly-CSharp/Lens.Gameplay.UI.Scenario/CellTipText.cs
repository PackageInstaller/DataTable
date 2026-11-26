using System;
using AK.Wwise;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI.Scenario;

public class CellTipText : UIModule
{
	protected const string GO_TALENT = "go_talent";

	protected const string TXT_TALENT = "txt_talent";

	protected const string TXT_DESC = "txt_desc";

	protected const string IMG_ICON = "img_icon";

	protected GameObjectBinderWrapBool m_goTalent;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTalent;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LImageBinderWrap<string> m_imgIcon;

	public Action<CellTipText> onCloseCallback;

	private Animation anim;

	private TimerComponent timer;

	public float time = 2f;

	public override void BindComponent()
	{
		base.BindComponent();
		m_goTalent = new GameObjectBinderWrapBool("go_talent", bind);
		m_txtTalent = new LTextMeshProUGUIBinderWrap<string>("txt_talent", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
	}

	public override void Created()
	{
		anim = gameObject.GetComponent<Animation>();
		timer = AddComponent<TimerComponent>();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		timer.AddTimerOnce(OnTimerOut, time);
	}

	private void OnTimerOut(float t)
	{
		AnimationClip clip = anim.GetClip("anim_ScenarioTips_TipText_out");
		if (clip != null)
		{
			anim.Play("anim_ScenarioTips_TipText_out");
			timer.AddTimerOnce(OnTimerClose, clip.length);
		}
		else
		{
			OnTimerClose(0f);
		}
	}

	private void OnTimerClose(float t)
	{
		onCloseCallback?.Invoke(this);
	}

	public void SetData(bool isTalent, string icon, string desc)
	{
		m_goTalent.Value = isTalent;
		if (!string.IsNullOrEmpty(icon))
		{
			m_imgIcon.Value = icon;
		}
		if (isTalent)
		{
			m_txtTalent.Value = desc;
			AudioManager.Play("Play_SFX_System_UI_Cul_104001_Buff_Left_Small");
		}
		else
		{
			m_txtDesc.Value = desc;
		}
	}
}

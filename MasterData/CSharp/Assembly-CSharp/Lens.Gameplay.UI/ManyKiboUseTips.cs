using Azur.Gameplay;
using Azur.Gameplay.Core.Play;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ManyKiboUseTips : FlymsgModule
{
	protected const string TXT_DESC = "txtDesc";

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	private const string SFX_USE_TIPS = "Play_SFX_System_UI_QiboMassSpawn_Effect_Spawn";

	private const string AnimIn = "anim_manyKiboUseTips_in";

	private const string AnimOut = "anim_manyKiboUseTips_out";

	private const float DisplayDelay = 3f;

	private const float OutAnimDelay = 0.17f;

	private string m_desc;

	private Animation m_animation;

	private int m_inTimer = -1;

	private int m_outTimer = -1;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txtDesc", bind);
	}

	public override void Created()
	{
		base.Created();
		m_animation = gameObject.GetComponent<Animation>();
	}

	protected override void SetData(object data)
	{
		m_desc = data as string;
	}

	public override void OnShow()
	{
		base.OnShow();
		m_txtDesc.Value = m_desc;
		GameAudioManager.PlaySound("Play_SFX_System_UI_QiboMassSpawn_Effect_Spawn");
		m_animation.Play("anim_manyKiboUseTips_in");
		ResetInTimer();
	}

	public override void OnHide()
	{
		ClearTimers();
		base.OnHide();
	}

	public override bool OnPause()
	{
		bool result = base.OnPause();
		ClearTimers();
		return result;
	}

	private void ResetInTimer()
	{
		ClearTimers();
		m_inTimer = TimerMgr.instance.Once(OnOutTimer, 3f);
	}

	private void ClearTimers()
	{
		if (m_inTimer != -1)
		{
			TimerMgr.instance.Stop(m_inTimer);
			m_inTimer = -1;
		}
		if (m_outTimer != -1)
		{
			TimerMgr.instance.Stop(m_outTimer);
			m_outTimer = -1;
		}
	}

	private void OnOutTimer(float t)
	{
		m_inTimer = -1;
		m_animation.Play("anim_manyKiboUseTips_out");
		m_outTimer = TimerMgr.instance.Once(OnCloseTimer, 0.17f);
	}

	private void OnCloseTimer(float t)
	{
		m_outTimer = -1;
		CloseFlymsg();
	}
}

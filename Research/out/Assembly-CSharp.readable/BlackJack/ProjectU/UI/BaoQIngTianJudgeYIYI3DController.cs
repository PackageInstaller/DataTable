using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BaoQIngTianJudgeYIYI3DController : UIControllerBase
{
	private ActorMorphAnimator m_morphAnimator;

	[AutoBind("./Camera", AutoBindAttribute.InitState.NotInit, false)]
	private Camera m_camera;

	[AutoBind("./ModelDummy/Monster311115_S", AutoBindAttribute.InitState.NotInit, false)]
	private Animator m_animator;

	[AutoBind("./ModelDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_dummy;

	private readonly string s_Idle = "TL_Idle";

	private readonly string s_Completed = "TL_Pojie";

	private readonly string s_Successed = "TL_Chenggong";

	private readonly string s_Failed = "TL_Shibai";

	private readonly string s_IsFilled = "IsFilled";

	private readonly string s_OnPlayOver = "OnPlayOver";

	private readonly string s_AllQuestionComplete = "AllQuestionComplete";

	private readonly string s_MIdle = "Angry";

	private readonly string s_MSuccessed = "Happy04";

	private readonly string s_MFailed = "Angry02";

	private readonly string s_MFilled = "Happy03";

	private readonly string s_MCompleted = "Happy";

	public Vector3 m_3dHeroInitWorldPos { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_morphAnimator = GetComponentInChildren<ActorMorphAnimator>();
	}

	public void SetPosition(Vector2 p1)
	{
		Vector3 vector = m_camera.ScreenToWorldPoint(p1);
		_ = m_animator.transform.position;
		m_dummy.transform.position = new Vector3(vector.x, vector.y, 3f);
		float num = (float)Screen.width / (float)Screen.height;
		float num2 = 1f;
		num2 = ((!(num < 1.7777778f)) ? (1920f * (float)Screen.height / (1080f * (float)Screen.width)) : (1080f * (float)Screen.width / (1920f * (float)Screen.height)));
		m_dummy.transform.localScale = new Vector3(num2, num2, num2);
	}

	public void SetYIYIState(BaoQingTianJudgeUIController.YIYIPlayState p1)
	{
		switch (p1)
		{
		case BaoQingTianJudgeUIController.YIYIPlayState.Normal:
			Idle();
			break;
		case BaoQingTianJudgeUIController.YIYIPlayState.Completed:
			Complete();
			break;
		case BaoQingTianJudgeUIController.YIYIPlayState.Successed:
			Successed();
			break;
		case BaoQingTianJudgeUIController.YIYIPlayState.Failed:
			Failed();
			break;
		case BaoQingTianJudgeUIController.YIYIPlayState.Filled:
			Filled();
			break;
		default:
			Idle();
			break;
		}
	}

	private void Idle()
	{
		if (!(m_animator == null))
		{
			if (!m_animator.GetCurrentAnimatorStateInfo(0).IsName(s_Idle))
			{
				m_animator.Play(s_Idle);
			}
			m_animator.SetTrigger(s_OnPlayOver);
			m_animator.SetBool(s_IsFilled, value: false);
			m_animator.ResetTrigger(s_AllQuestionComplete);
			if (m_morphAnimator != null)
			{
				m_morphAnimator.Play(s_MIdle, 0.2f);
			}
		}
	}

	private void Complete()
	{
		if (!(m_animator == null))
		{
			AnimatorStateInfo currentAnimatorStateInfo = m_animator.GetCurrentAnimatorStateInfo(0);
			if (!currentAnimatorStateInfo.IsName(s_Idle) && !currentAnimatorStateInfo.IsName(s_Completed))
			{
				Idle();
			}
			m_animator.SetTrigger(s_AllQuestionComplete);
			if (m_morphAnimator != null)
			{
				m_morphAnimator.Play(s_MCompleted, 0.2f);
			}
		}
	}

	private void Successed()
	{
		if (!(m_animator == null))
		{
			m_animator.ResetTrigger(s_OnPlayOver);
			m_animator.Play(s_Successed, 0);
			if (m_morphAnimator != null)
			{
				m_morphAnimator.Play(s_MSuccessed, 0.2f);
			}
		}
	}

	private void Failed()
	{
		if (!(m_animator == null))
		{
			m_animator.ResetTrigger(s_OnPlayOver);
			m_animator.Play(s_Failed, 0);
			if (m_morphAnimator != null)
			{
				m_morphAnimator.Play(s_MFailed, 0.2f);
			}
		}
	}

	private void Filled()
	{
		if (!(m_animator == null))
		{
			m_animator.SetBool(s_IsFilled, value: true);
			if (m_morphAnimator != null)
			{
				m_morphAnimator.Play(s_MFilled, 0.2f);
			}
		}
	}
}

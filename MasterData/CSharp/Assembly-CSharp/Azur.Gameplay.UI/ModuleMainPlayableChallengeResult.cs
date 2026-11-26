using AK.Wwise;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class ModuleMainPlayableChallengeResult : UIModule
{
	private const string SUCCESS = "success";

	private const string FAILURE = "failure";

	private const string SUC_ANIM = "sucAnim";

	private const string FAIL_ANIM = "failAnim";

	private RectTransform m_success;

	private RectTransform m_failure;

	private Animation m_sucAnim;

	private Animation m_failAnim;

	public override void BindComponent()
	{
		base.BindComponent();
		m_success = bind.GetComponent<RectTransform>("success");
		m_failure = bind.GetComponent<RectTransform>("failure");
		m_sucAnim = bind.GetComponent<Animation>("sucAnim");
		m_failAnim = bind.GetComponent<Animation>("failAnim");
	}

	public override void Created()
	{
		if (m_success.gameObject.activeSelf)
		{
			m_success.gameObject.SetActive(value: false);
		}
		if (m_failure.gameObject.activeSelf)
		{
			m_failure.gameObject.SetActive(value: false);
		}
	}

	public override void SetOptions(UIModuleOptions newOptions)
	{
		if (!(newOptions is PlayableChallengeResultUIOptions playableChallengeResultUIOptions))
		{
			return;
		}
		if (options != null)
		{
			ClassManager.Free(options);
			options = null;
		}
		base.SetOptions(newOptions);
		if (playableChallengeResultUIOptions.result)
		{
			if (!m_success.gameObject.activeSelf)
			{
				m_success.gameObject.SetActive(value: true);
			}
			if (!m_sucAnim.isPlaying)
			{
				m_sucAnim.PlayQueued(ChallengeConst.ChallengeSettleSucIn);
				m_sucAnim.PlayQueued(ChallengeConst.ChallengeSettleSucOut);
				AudioManager.Play("Play_SFX_System_MountChallenge_Win");
			}
		}
		else
		{
			if (!m_failure.gameObject.activeSelf)
			{
				m_failure.gameObject.SetActive(value: true);
			}
			if (!m_failAnim.isPlaying)
			{
				m_failAnim.PlayQueued(ChallengeConst.ChallengeSettleFailIn);
				m_failAnim.PlayQueued(ChallengeConst.ChallengeSettleFailOut);
				AudioManager.Play("Play_SFX_System_MountChallenge_Loose");
			}
		}
	}
}

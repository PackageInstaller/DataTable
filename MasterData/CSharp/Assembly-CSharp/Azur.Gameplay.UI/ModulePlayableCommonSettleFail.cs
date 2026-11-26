using Azur.Gameplay.CommonSettle;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class ModulePlayableCommonSettleFail : UIModule
{
	protected RectTransform m_transDefault;

	protected RectTransform m_transRealistic;

	private const string DefaultFailedAudioName = "Play_SFX_World_GPO_Puzzle_TTDDL_Failed";

	public override void BindComponent()
	{
		base.BindComponent();
		m_transDefault = bind.GetComponent<RectTransform>("trans_default");
		m_transRealistic = bind.GetComponent<RectTransform>("trans_realistic");
	}

	public override void Created()
	{
	}

	public override void SetOptions(UIModuleOptions newOptions)
	{
		if (newOptions is ModulePlayableCommonSettleFailOptions)
		{
			base.SetOptions(newOptions);
			if (status == EUIStatus.Showed)
			{
				Show();
			}
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		Show();
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	private void Show()
	{
		if (options is ModulePlayableCommonSettleFailOptions modulePlayableCommonSettleFailOptions)
		{
			bool flag = modulePlayableCommonSettleFailOptions.Style == EPlayableSettleStyle.Realistic;
			m_transDefault.gameObject.SetActive(!flag);
			m_transRealistic.gameObject.SetActive(value: false);
			m_transRealistic.gameObject.SetActive(flag);
			PlayAudio();
		}
	}

	private void PlayAudio()
	{
		if (options is ModulePlayableCommonSettleFailOptions { PlaySettleAudio: not false })
		{
			GameAudioManager.PlaySound("Play_SFX_World_GPO_Puzzle_TTDDL_Failed");
		}
	}
}

using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Graph.Blueprint;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class ModuleMainPlayableChallengeStart : UIModule
{
	private const string GO = "go";

	private const string ANIM = "anim";

	private RectTransform m_go;

	private Animator m_Animator;

	public const string MODULE_CONFIG_NAME = "moduleMainPlayableChallengeStart";

	public override void BindComponent()
	{
		base.BindComponent();
		m_go = bind.GetComponent<RectTransform>("go");
		m_Animator = bind.GetComponent<Animator>("anim");
	}

	public override void Created()
	{
		EventAdapter<EPlayable2UIEvent>.instance.RegisterEvent(EPlayable2UIEvent.PlayCommonEffect, OnPlayEffect);
	}

	public override void Destroy()
	{
		base.Destroy();
		EventAdapter<EPlayable2UIEvent>.instance.UnregisterEvent(EPlayable2UIEvent.PlayCommonEffect, OnPlayEffect);
	}

	public override void SetOptions(UIModuleOptions newOptions)
	{
		if (newOptions is PlayableChallengeStartUIOptions playableChallengeStartUIOptions)
		{
			if (options != null)
			{
				ClassManager.Free(options);
				options = null;
			}
			base.SetOptions(newOptions);
			if (playableChallengeStartUIOptions.startType == 0)
			{
				m_Animator.Play(ChallengeConst.ChallengeStartAnim);
				AudioManager.Play(ChallengeConst.ChallengeStartAudio_1);
			}
			else
			{
				m_Animator.Play(ChallengeConst.ChallengeStartAnim, 0, 0.75f);
				AudioManager.Play(ChallengeConst.ChallengeStartAudio_2);
			}
		}
	}

	private void OnPlayEffect(EPlayable2UIEvent id, VarList args)
	{
		MJLog.LogError("OnPlayEffect", ELogModule.Playable);
	}
}

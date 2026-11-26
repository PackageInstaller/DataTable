using Azur.Gameplay.UI;
using Lens.Framework;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.DormProcess;

public class DormProcessSubtitleMixer : PlayableBehaviour
{
	private int m_CurrentSubtitleId = -1;

	private bool m_HasActiveClip;

	public override void OnGraphStop(Playable playable)
	{
		base.OnGraphStop(playable);
		if (m_HasActiveClip)
		{
			m_HasActiveClip = false;
			m_CurrentSubtitleId = -1;
			OnSubtitleEnd();
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		int inputCount = playable.GetInputCount();
		bool flag = false;
		int num = -1;
		for (int i = 0; i < inputCount; i++)
		{
			if (!(playable.GetInputWeight(i) <= 0f))
			{
				DormProcessSubtitleAsset behaviour = ((ScriptPlayable<DormProcessSubtitleAsset>)playable.GetInput(i)).GetBehaviour();
				if (behaviour != null)
				{
					flag = true;
					num = behaviour.SubtitleId;
					break;
				}
			}
		}
		if (flag)
		{
			if (!m_HasActiveClip || m_CurrentSubtitleId != num)
			{
				if (m_HasActiveClip)
				{
					OnSubtitleEnd();
				}
				m_HasActiveClip = true;
				m_CurrentSubtitleId = num;
				OnSubtitleStart(num);
			}
		}
		else if (m_HasActiveClip)
		{
			m_HasActiveClip = false;
			m_CurrentSubtitleId = -1;
			OnSubtitleEnd();
		}
	}

	private void OnSubtitleStart(int subtitleId)
	{
		if (Application.isPlaying)
		{
			UIDormProcessSubtitleWindowParams uIDormProcessSubtitleWindowParams = ClassManager.Get<UIDormProcessSubtitleWindowParams>();
			uIDormProcessSubtitleWindowParams.SubtitleId = subtitleId;
			PageDormProcess page = UIManager.GetPage<PageDormProcess>("PageDormProcess");
			if (page == null)
			{
				UIManager.Open<PageDormProcess>(uIDormProcessSubtitleWindowParams);
			}
			else
			{
				page.SetOptions(uIDormProcessSubtitleWindowParams);
			}
		}
	}

	private void OnSubtitleEnd()
	{
		if (Application.isPlaying)
		{
			UIManager.Close<PageDormProcess>();
		}
	}
}

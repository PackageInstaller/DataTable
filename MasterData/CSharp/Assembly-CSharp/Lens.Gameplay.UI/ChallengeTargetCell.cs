using System;
using System.Text;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ChallengeTargetCell : MonoBehaviour
{
	private bool m_HasBoundContent;

	private int m_BoundItemId = -1;

	private int m_ContentLength = -1;

	private int m_ContentHash;

	private bool m_IsPlayingTerminalAnimation;

	private int m_TerminalItemId = -1;

	private string m_TerminalAnimationName;

	private string m_RefreshAnimationName;

	private Action m_PendingBinding;

	public Color32[] textColors = new Color32[3]
	{
		new Color32(44, 250, 147, byte.MaxValue),
		new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue),
		new Color32(byte.MaxValue, 134, 131, byte.MaxValue)
	};

	public Animation Animation;

	public LTextMeshProUGUI Text;

	public LTabGroup TabGroup;

	public bool BindContent(int itemId, string content)
	{
		return BindContent(itemId, content?.Length ?? (-1), GetContentHash(content));
	}

	public bool BindContent(int itemId, StringBuilder content)
	{
		return BindContent(itemId, content?.Length ?? (-1), GetContentHash(content));
	}

	public bool ShouldDeferBinding(int itemId)
	{
		return m_IsPlayingTerminalAnimation;
	}

	public void RequestBindingAfterTerminalAnimation(Action callback)
	{
		m_PendingBinding = callback;
	}

	public void PlayTerminalAnimation(int itemId, string animationName)
	{
		if (m_TerminalItemId != itemId || !(m_TerminalAnimationName == animationName))
		{
			ResetMainRefreshAnimationIfPlaying();
			m_TerminalAnimationName = animationName;
			m_IsPlayingTerminalAnimation = Animation != null && Animation.Play(animationName);
			m_TerminalItemId = (m_IsPlayingTerminalAnimation ? itemId : (-1));
		}
	}

	public void PlayRefreshAnimation(string animationName)
	{
		ResetRefreshAnimation();
		bool flag = Animation != null && Animation.Play(animationName);
		m_RefreshAnimationName = (flag ? animationName : null);
	}

	private bool BindContent(int itemId, int contentLength, int contentHash)
	{
		bool flag = m_BoundItemId != itemId;
		bool result = m_HasBoundContent && !flag && (m_ContentLength != contentLength || m_ContentHash != contentHash);
		if (flag)
		{
			ResetRefreshAnimation();
			m_TerminalItemId = -1;
			m_TerminalAnimationName = null;
		}
		m_HasBoundContent = true;
		m_BoundItemId = itemId;
		m_ContentLength = contentLength;
		m_ContentHash = contentHash;
		return result;
	}

	private void Update()
	{
		if (m_RefreshAnimationName != null && (Animation == null || !Animation.IsPlaying(m_RefreshAnimationName)))
		{
			ResetRefreshAnimation();
		}
		if (m_IsPlayingTerminalAnimation && (!(Animation != null) || !Animation.IsPlaying(m_TerminalAnimationName)))
		{
			m_IsPlayingTerminalAnimation = false;
			Action pendingBinding = m_PendingBinding;
			m_PendingBinding = null;
			pendingBinding?.Invoke();
		}
	}

	private void OnDisable()
	{
		ResetRefreshAnimation();
		m_HasBoundContent = false;
		m_BoundItemId = -1;
		m_ContentLength = -1;
		m_ContentHash = 0;
		m_IsPlayingTerminalAnimation = false;
		m_TerminalItemId = -1;
		m_TerminalAnimationName = null;
		m_RefreshAnimationName = null;
		m_PendingBinding = null;
	}

	private void ResetRefreshAnimation()
	{
		string refreshAnimationName = m_RefreshAnimationName;
		m_RefreshAnimationName = null;
		ResetAnimationToBeginning(refreshAnimationName);
	}

	private void ResetMainRefreshAnimationIfPlaying()
	{
		if (!(Animation == null) && Animation.IsPlaying(ChallengeConst.MainItemRefreshAnim))
		{
			if (m_RefreshAnimationName == ChallengeConst.MainItemRefreshAnim)
			{
				m_RefreshAnimationName = null;
			}
			ResetAnimationToBeginning(ChallengeConst.MainItemRefreshAnim);
		}
	}

	private void ResetAnimationToBeginning(string animationName)
	{
		if (!(Animation == null) && !string.IsNullOrEmpty(animationName))
		{
			AnimationState animationState = Animation.get_Item(animationName);
			if (!(animationState == null))
			{
				Animation.Stop(animationName);
				animationState.time = 0f;
				animationState.weight = 1f;
				animationState.enabled = true;
				Animation.Sample();
				animationState.enabled = false;
				animationState.weight = 0f;
			}
		}
	}

	private static int GetContentHash(string content)
	{
		if (content == null)
		{
			return 0;
		}
		int num = 17;
		for (int i = 0; i < content.Length; i++)
		{
			num = num * 31 + content.get_Chars(i);
		}
		return num;
	}

	private static int GetContentHash(StringBuilder content)
	{
		if (content == null)
		{
			return 0;
		}
		int num = 17;
		for (int i = 0; i < content.Length; i++)
		{
			num = num * 31 + content.get_Chars(i);
		}
		return num;
	}
}

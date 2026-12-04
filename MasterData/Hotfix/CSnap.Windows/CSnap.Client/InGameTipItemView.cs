using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class InGameTipItemView : AUIItemView
{
	[SerializeField]
	public Animation anim;

	[SerializeField]
	public Image icon;

	[SerializeField]
	public UITextMeshPro text;

	public InGameTipData m_traceData;

	public eTipStatType curStat;

	private CanvasGroup _canvasGroup;

	public CanvasGroup CanvasGroup
	{
		get
		{
			if (_canvasGroup == null)
			{
				_canvasGroup = GetComponent<CanvasGroup>();
			}
			return _canvasGroup;
		}
	}

	public void SetData(InGameTipData traceData)
	{
		m_traceData = traceData;
	}

	public void Enter()
	{
		curStat = eTipStatType.Enter;
		m_traceData.isPlay = true;
		m_traceData.isOver = false;
		CanvasGroup.alpha = 1f;
		if (anim != null && !string.IsNullOrEmpty(AnimName_fadeIn) && anim.GetClip(AnimName_fadeIn) != null)
		{
			anim.get_Item(AnimName_fadeIn).enabled = true;
			anim.get_Item(AnimName_fadeIn).time = 0f;
			anim.Play(AnimName_fadeIn);
		}
		if (m_traceData != null && !string.IsNullOrEmpty(m_traceData.tipsConfig.Fadeinsfx))
		{
			AudioManager.Instance.PostVFXEvent(m_traceData.tipsConfig.Fadeinsfx);
		}
		OnEnter();
	}

	public virtual void OnEnter()
	{
		if (text != null && m_traceData.tipsConfig.Content.HasValue)
		{
			ulong strId = (ulong)m_traceData.tipsConfig.Content.Value;
			if (m_traceData.paramData == null || m_traceData.paramData.Length == 0)
			{
				text.SetText(strId);
			}
			else
			{
				text.SetText(strId, m_traceData.paramData);
			}
		}
		if (icon != null && m_traceData.tipsConfig.Icon > 0)
		{
			UIUtils.SetImageAsync(m_traceData.tipsConfig.Icon, icon);
		}
		if (!string.IsNullOrEmpty(m_traceData.tipsConfig.Fadeinsfx))
		{
			AudioManager.Instance.PostVFXEvent(m_traceData.tipsConfig.Fadeinsfx);
		}
	}

	public void Duration()
	{
		curStat = eTipStatType.Duration;
		if (anim != null && !string.IsNullOrEmpty(AnimName_idle) && anim.GetClip(AnimName_idle) != null)
		{
			anim.get_Item(AnimName_idle).enabled = true;
			anim.get_Item(AnimName_idle).time = 0f;
			anim.Play(AnimName_idle);
		}
	}

	public virtual bool OnDuration(uint frame)
	{
		if (m_traceData == null || (m_traceData.endFrame != 0 && frame > m_traceData.endFrame) || m_traceData.isOver)
		{
			return false;
		}
		return true;
	}

	public void Exit()
	{
		curStat = eTipStatType.Exit;
		if (anim != null && !string.IsNullOrEmpty(AnimName_fadeOut) && anim.GetClip(AnimName_fadeOut) != null)
		{
			anim.get_Item(AnimName_fadeOut).enabled = true;
			anim.get_Item(AnimName_fadeOut).time = 0f;
			anim.Play(AnimName_fadeOut);
		}
		if (m_traceData != null && !string.IsNullOrEmpty(m_traceData.tipsConfig.Fadeoutsfx))
		{
			AudioManager.Instance.PostVFXEvent(m_traceData.tipsConfig.Fadeoutsfx);
		}
		OnExit();
	}

	public virtual void OnExit()
	{
	}

	public void HideUI()
	{
		curStat = eTipStatType.None;
		anim.Stop();
		CanvasGroup.alpha = 0f;
		if (m_traceData != null)
		{
			_ = m_traceData.idx;
			m_traceData.isPlay = false;
			m_traceData.isOver = true;
			m_traceData = null;
		}
	}

	public virtual bool IsPlaying(eTipStatType type)
	{
		if (anim == null)
		{
			return false;
		}
		string value;
		switch (type)
		{
		case eTipStatType.Enter:
			value = AnimName_fadeIn;
			break;
		case eTipStatType.Duration:
			value = AnimName_idle;
			break;
		case eTipStatType.Exit:
			value = AnimName_fadeOut;
			break;
		default:
			return false;
		}
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		return anim.IsPlaying(value);
	}
}

using System;
using Lens.Framework;
using Lens.Framework.UI;
using Runtime;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.HUD2;

[Serializable]
public class AnimationClipControl : IClass, IHUDAttachmentControl
{
	[SerializeField]
	[Readonly]
	private float m_TimeElapsed;

	[SerializeField]
	[Readonly]
	private AnimationClip m_Clip;

	private LImage m_Icon;

	public HUDAttachmentElement m_Element { get; set; }

	public GameObject Instance => m_Element?.m_Instance;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual bool IgnoreLayout(out HUDAnchorInfo anchorData)
	{
		anchorData = default;
		return false;
	}

	public virtual void OnAttach()
	{
		try
		{
			GameObject instance = Instance;
			if (instance == null)
			{
				Debug.LogError(string.Format("[{0}] OnAttach failed: instance is null. Element:{1}", "AnimationClipControl", m_Element));
				m_Element?.RequestRecycle();
				return;
			}
			Animation component = instance.GetComponent<Animation>();
			if (component == null)
			{
				Debug.LogError(string.Format("[{0}] OnAttach failed: missing Animation component. Instance:{1} Element:{2}", "AnimationClipControl", instance.name, m_Element));
				m_Element?.RequestRecycle();
				return;
			}
			component.enabled = false;
			m_Clip = component.clip;
			if (m_Clip == null)
			{
				Debug.LogError(string.Format("[{0}] OnAttach failed: Animation.clip is null. Instance:{1} Element:{2}", "AnimationClipControl", instance.name, m_Element));
				m_Element?.RequestRecycle();
			}
			else
			{
				m_TimeElapsed = 0f;
				m_Icon = instance.transform.Find("bg/icon")?.GetComponentInChildren<LImage>(includeInactive: true);
			}
		}
		catch (Exception exception)
		{
			Debug.LogError(string.Format("[{0}] OnAttach exception. Element:{1}", "AnimationClipControl", m_Element));
			Debug.LogException(exception);
			m_Element?.RequestRecycle();
		}
	}

	public virtual void Tick(float _deltaTime)
	{
		if (m_Clip == null)
		{
			return;
		}
		try
		{
			GameObject instance = Instance;
			if (instance == null)
			{
				Debug.LogError(string.Format("[{0}] Tick failed: instance is null. Clip:{1} Element:{2}", "AnimationClipControl", m_Clip.name, m_Element));
				m_Element?.RequestRecycle();
				return;
			}
			m_TimeElapsed += _deltaTime;
			m_Clip.SampleAnimation(instance, m_TimeElapsed);
			if (m_Clip.wrapMode == WrapMode.Once && m_TimeElapsed >= m_Clip.length)
			{
				this.RequestRecycle();
			}
		}
		catch (Exception exception)
		{
			Debug.LogError(string.Format("[{0}] Tick exception. Clip:{1} Element:{2}", "AnimationClipControl", m_Clip?.name, m_Element));
			Debug.LogException(exception);
			m_Element?.RequestRecycle();
		}
	}

	public virtual void OnDetach()
	{
		m_Clip = null;
		m_TimeElapsed = 0f;
		m_Icon = null;
	}

	public void Refresh()
	{
		m_TimeElapsed = 0f;
	}

	public void ConfigureIcon(string _iconPath)
	{
		if (!string.IsNullOrEmpty(_iconPath))
		{
			if (m_Icon == null)
			{
				Debug.LogError(string.Format("[{0}] ConfigureIcon failed: missing icon image. Element:{1}", "AnimationClipControl", m_Element));
			}
			else
			{
				m_Icon.LoadSprite(_iconPath);
			}
		}
	}

	public void OnReset()
	{
		OnDetach();
	}
}

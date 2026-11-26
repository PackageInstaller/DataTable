using System;

namespace AzurEngine.Streamix.Debug;

public sealed class StreamixLazyDebugPanel<T> : IStreamixDebugPanel where T : class, IStreamixDebugPanel, new()
{
	private T m_Inner;

	private readonly Action<T> m_OnCreated;

	private readonly Action<T> m_OnRelease;

	private readonly Action<bool> m_OnVisibleChanged;

	public string PanelId { get; }

	public string DisplayName { get; }

	public T Inner => m_Inner;

	public bool Visible
	{
		get
		{
			if (m_Inner != null)
			{
				return m_Inner.Visible;
			}
			return false;
		}
		set
		{
			bool visible = Visible;
			if (value)
			{
				Ensure().Visible = true;
			}
			else if (m_Inner != null)
			{
				m_Inner.Visible = false;
			}
			if (visible != value)
			{
				m_OnVisibleChanged?.Invoke(value);
			}
		}
	}

	public StreamixLazyDebugPanel(string panelId, string displayName, Action<T> onCreated = null, Action<T> onRelease = null, Action<bool> onVisibleChanged = null)
	{
		PanelId = panelId;
		DisplayName = displayName;
		m_OnCreated = onCreated;
		m_OnRelease = onRelease;
		m_OnVisibleChanged = onVisibleChanged;
	}

	public void CollectData()
	{
		m_Inner?.CollectData();
	}

	public void DrawPanel()
	{
		m_Inner?.DrawPanel();
	}

	public T Ensure()
	{
		if (m_Inner == null)
		{
			m_Inner = new T();
			m_OnCreated?.Invoke(m_Inner);
		}
		return m_Inner;
	}

	public void Release()
	{
		if (m_Inner != null)
		{
			m_OnRelease?.Invoke(m_Inner);
			m_Inner.Visible = false;
			m_Inner = null;
		}
	}
}

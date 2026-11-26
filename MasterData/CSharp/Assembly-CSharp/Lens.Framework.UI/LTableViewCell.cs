using System;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[RequireComponent(typeof(LayoutElement))]
public class LTableViewCell : MonoBehaviour
{
	public RectTransform content;

	private Animation m_animation;

	private RectTransform m_rectTransform;

	private LayoutElement m_layoutElement;

	protected LScrollRect m_TableView;

	[SerializeField]
	private string m_ReuseIdentifier;

	public bool autoRefreshSize = true;

	private int m_id = -1;

	public Animation Animation
	{
		get
		{
			if (!m_animation)
			{
				m_animation = GetComponent<Animation>();
			}
			return m_animation;
		}
	}

	public RectTransform rectTransform
	{
		get
		{
			if (!m_rectTransform)
			{
				m_rectTransform = transform as RectTransform;
			}
			return m_rectTransform;
		}
	}

	private LayoutElement layoutElement
	{
		get
		{
			if (!m_layoutElement)
			{
				m_layoutElement = GetComponent<LayoutElement>();
			}
			return m_layoutElement;
		}
	}

	public int id
	{
		get
		{
			return m_id;
		}
		set
		{
			if (m_id != value)
			{
				m_id = value;
			}
		}
	}

	public virtual string reuseIdentifier
	{
		get
		{
			if (string.IsNullOrEmpty(m_ReuseIdentifier))
			{
				m_ReuseIdentifier = name;
			}
			return m_ReuseIdentifier;
		}
	}

	public event Action cellUnuseCallback;

	public event Action<int, int, bool, Action> cellUseCallback;

	protected virtual void Awake()
	{
	}

	public virtual Vector2 GetSize(LScrollRect tableView)
	{
		return new Vector2(layoutElement.preferredWidth, layoutElement.preferredHeight);
	}

	public virtual Vector2 GetRealSize(LScrollRect tableView)
	{
		return new Vector2(rectTransform.sizeDelta.x * rectTransform.localScale.x, rectTransform.sizeDelta.y * rectTransform.localScale.y);
	}

	public Vector2 GetMinSize(LScrollRect tableView)
	{
		float x = ((layoutElement.minWidth <= 0f) ? layoutElement.preferredWidth : layoutElement.minWidth);
		float y = ((layoutElement.minHeight <= 0f) ? layoutElement.preferredHeight : layoutElement.minHeight);
		return new Vector2(x, y);
	}

	public float GetLayoutElementPreferredWidth()
	{
		return layoutElement.preferredWidth;
	}

	public float GetLayoutElementPreferredHeight()
	{
		return layoutElement.preferredHeight;
	}

	public virtual void SetData(LScrollRect tableView, int id)
	{
		m_TableView = tableView;
		this.id = id;
	}

	public virtual void Unused(LScrollRect tableView)
	{
		id = -1;
		cellUnuseCallback?.Invoke();
	}

	public virtual void Used(int visibleIdx, int constraint, bool start, Action animCallback = null)
	{
		if (cellUseCallback == null)
		{
			animCallback?.Invoke();
		}
		else
		{
			cellUseCallback?.Invoke(visibleIdx, constraint, start, animCallback);
		}
	}
}

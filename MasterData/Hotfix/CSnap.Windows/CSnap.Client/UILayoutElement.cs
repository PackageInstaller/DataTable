using UnityEngine;

namespace CSnap.Client;

public class UILayoutElement : MonoBehaviour
{
	public bool ignoreLayout;

	public bool useMinWidth;

	[SerializeField]
	private float _minWidth;

	public bool useMinHeight;

	[SerializeField]
	private float _minHeight;

	public bool useMaxWidth;

	[SerializeField]
	private float _maxWidth;

	public bool useMaxHeight;

	[SerializeField]
	private float _maxHeight;

	public bool usePreferredWidth;

	[SerializeField]
	private float _preferredWidth;

	public bool usePreferredHeight;

	[SerializeField]
	private float _preferredHeight;

	public bool useFlexibleWidth;

	[SerializeField]
	private float _flexibleWidth;

	public bool useFlexibleHeight;

	[SerializeField]
	private float _flexibleHeight;

	public float minWidth
	{
		get
		{
			if (!useMinWidth)
			{
				return 0f;
			}
			return _minWidth;
		}
		set
		{
			_minWidth = value;
		}
	}

	public float minHeight
	{
		get
		{
			if (!useMinHeight)
			{
				return 0f;
			}
			return _minHeight;
		}
		set
		{
			_minHeight = value;
		}
	}

	public float maxWidth
	{
		get
		{
			if (!useMaxWidth)
			{
				return 0f;
			}
			return _maxWidth;
		}
		set
		{
			_maxWidth = value;
		}
	}

	public float maxHeight
	{
		get
		{
			if (!useMaxHeight)
			{
				return 0f;
			}
			return _maxHeight;
		}
		set
		{
			_maxHeight = value;
		}
	}

	public float preferredWidth
	{
		get
		{
			if (!usePreferredWidth)
			{
				return 0f;
			}
			return _preferredWidth;
		}
		set
		{
			_preferredWidth = value;
		}
	}

	public float preferredHeight
	{
		get
		{
			if (!usePreferredHeight)
			{
				return 0f;
			}
			return _preferredHeight;
		}
		set
		{
			_preferredHeight = value;
		}
	}

	public float flexibleWidth
	{
		get
		{
			if (!useFlexibleWidth)
			{
				return 0f;
			}
			return _flexibleWidth;
		}
		set
		{
			_flexibleWidth = value;
		}
	}

	public float flexibleHeight
	{
		get
		{
			if (!useFlexibleHeight)
			{
				return 0f;
			}
			return _flexibleHeight;
		}
		set
		{
			_flexibleHeight = value;
		}
	}
}

using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[ExecuteAlways]
public class ExScatterLineRegion : MonoBehaviour
{
	private ExLineRegionBase _linePrefab;

	private ExLineRegionBase[] _regions;

	[SerializeField]
	[Range(0f, 1f)]
	private float _fillProgress;

	[SerializeField]
	[Range(0f, 5f)]
	private float _length = 3f;

	[SerializeField]
	[Range(0f, 1f)]
	private float _width = 1f;

	[Range(0f, 360f)]
	[SerializeField]
	private float _arc;

	private int _prevCount;

	public float FillProgress
	{
		get
		{
			return _fillProgress;
		}
		set
		{
			_fillProgress = Mathf.Clamp01(value);
		}
	}

	public float Length
	{
		get
		{
			return _length;
		}
		set
		{
			_length = Mathf.Max(value, 0f);
		}
	}

	public float Arc
	{
		get
		{
			return _arc;
		}
		set
		{
			_arc = Mathf.Repeat(value, 360f);
		}
	}

	public float Width
	{
		get
		{
			return _width;
		}
		set
		{
			_width = Mathf.Max(value, 0f);
		}
	}

	internal ExLineRegionBase exLinePrefab => _linePrefab;

	private void OnEnable()
	{
		_regions = GetComponentsInChildren<ExLineRegionBase>();
		_prevCount = transform.childCount;
	}

	private void Update()
	{
		if (_prevCount != transform.childCount)
		{
			_regions = GetComponentsInChildren<ExLineRegionBase>();
		}
		for (int i = 0; i < _regions.Length; i++)
		{
			if (_regions.Length > 1)
			{
				_regions[i].Angle = _arc / (float)(_regions.Length - 1) * (float)i - _arc / 2f;
			}
			else
			{
				_regions[i].Angle = 0f;
			}
			_regions[i].Width = _width;
			_regions[i].Length = _length;
			_regions[i].FillProgress = _fillProgress;
		}
		_prevCount = transform.childCount;
	}

	public void Add(int amount)
	{
		for (int i = 0; i < amount; i++)
		{
			Object.Instantiate(_linePrefab, transform);
		}
	}

	public void Remove(int amount)
	{
		amount = Mathf.Clamp(amount, 0, transform.childCount);
		for (int i = 0; i < amount; i++)
		{
			if (transform.childCount != 0)
			{
				GameObject obj = transform.GetChild(transform.childCount - 1).gameObject;
				if (Application.isPlaying)
				{
					Object.Destroy(obj);
				}
				else
				{
					Object.DestroyImmediate(obj);
				}
			}
		}
	}
}

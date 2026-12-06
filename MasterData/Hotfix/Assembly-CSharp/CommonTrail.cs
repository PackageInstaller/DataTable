using System.Collections.Generic;
using Ara;
using UnityEngine;

public class CommonTrail : MonoBehaviour
{
	private AraTrail araTrail;

	[Header("拖尾长度")]
	public float actionInterval;

	[Header("拖尾持续时间")]
	public float lifeTime;

	[Header("延迟时间")]
	public float delayTime;

	private float _lifeTimer;

	private float _delayTimer;

	[Header("拖尾控件中参数 time 曲线")]
	public AnimationCurve trailCurve;

	[Header("拖尾材质属性变化")]
	public List<TrailMatProperty> matPropertyList = new List<TrailMatProperty>();

	private Material[] _trailMats;

	private void Awake()
	{
		araTrail = GetComponent<AraTrail>();
	}

	private void OnEnable()
	{
		initTrailData();
	}

	private void initTrailData()
	{
		_lifeTimer = 0f;
		_delayTimer = 0f;
		if (araTrail != null)
		{
			_trailMats = araTrail.materials;
			araTrail.stopEmit = false;
		}
	}

	private void Update()
	{
		UpdateTrail(Time.deltaTime);
	}

	private void updateMaterialProperty(float percent)
	{
		if (_trailMats == null || _trailMats.Length == 0 || matPropertyList.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < _trailMats.Length; i++)
		{
			for (int j = 0; j < matPropertyList.Count; j++)
			{
				Material material = _trailMats[i];
				if (material != null)
				{
					string propertyName = matPropertyList.get_Item(j).propertyName;
					if (material.HasProperty(propertyName))
					{
						float value = matPropertyList.get_Item(j).propertyCurve.Evaluate(percent);
						material.SetFloat(propertyName, value);
					}
				}
			}
		}
	}

	public void UpdateTrail(float deltaTime)
	{
		if (araTrail == null)
		{
			return;
		}
		if (trailCurve == null)
		{
			araTrail.Clear();
			return;
		}
		if (_delayTimer < delayTime)
		{
			_delayTimer += deltaTime;
			araTrail.time = 0f;
			return;
		}
		_lifeTimer += deltaTime;
		if (_lifeTimer < lifeTime)
		{
			if (_lifeTimer < actionInterval)
			{
				float time = _lifeTimer / actionInterval;
				float time2 = trailCurve.Evaluate(time);
				araTrail.time = time2;
			}
			float percent = _lifeTimer / lifeTime;
			updateMaterialProperty(percent);
			araTrail.stopEmit = _lifeTimer >= actionInterval;
			araTrail.UpdateTrail(deltaTime);
		}
		else
		{
			araTrail.time = 0f;
			araTrail.Clear();
		}
	}

	private void OnDisable()
	{
		if (araTrail != null)
		{
			araTrail.time = 0f;
			araTrail.Clear();
		}
	}
}

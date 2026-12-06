using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(DecalProjector))]
public class EffectDecalModifier : MonoBehaviour
{
	[SerializeField]
	private EffectDecalModifierParam asset;

	private DecalProjector _decal;

	private Material _originalMat;

	private EffectDecalModifierParam _assetCopy;

	private Material _matCopy;

	private int[] _nameIDs;

	private float _timeElapse;

	private void Awake()
	{
		_decal = GetComponent<DecalProjector>();
		_originalMat = _decal.material;
	}

	private void OnEnable()
	{
		Reset();
	}

	private void Update()
	{
		Sample(Time.deltaTime);
	}

	private void OnDestroy()
	{
		if (_assetCopy != null)
		{
			Object.Destroy(_assetCopy);
		}
		if (_matCopy != null)
		{
			Object.Destroy(_matCopy);
		}
	}

	public void Sample(float deltaTime)
	{
		_timeElapse += deltaTime;
		if (!(_matCopy != null) || !(_assetCopy != null))
		{
			return;
		}
		for (int i = 0; i < _assetCopy.propCurves.Length; i++)
		{
			if (i < _assetCopy.propCurves.Length && _assetCopy.propCurves[i].curve != null)
			{
				_matCopy.SetFloat(_nameIDs[i], _assetCopy.propCurves[i].curve.Evaluate(_timeElapse / _assetCopy.time));
			}
		}
		Color color = _assetCopy.color.Evaluate(_timeElapse / _assetCopy.time);
		_matCopy.SetColor("_MainColor", _assetCopy.linearColor ? color.linear : color);
	}

	public void Reset()
	{
		if (_assetCopy != null)
		{
			Object.Destroy(_assetCopy);
		}
		if (asset != null)
		{
			_assetCopy = Object.Instantiate(asset);
		}
		if (_matCopy != null)
		{
			Object.Destroy(_matCopy);
		}
		if (_originalMat != null)
		{
			_matCopy = Object.Instantiate(_originalMat);
			_decal.material = _matCopy;
		}
		if (_matCopy != null && _assetCopy != null)
		{
			if (_assetCopy.time <= 0f)
			{
				_assetCopy.time = 1f;
			}
			Color color = _assetCopy.color.Evaluate(0f);
			_matCopy.SetColor("_MainColor", _assetCopy.linearColor ? color.linear : color);
			if (_assetCopy.propCurves.Length != 0)
			{
				_nameIDs = new int[_assetCopy.propCurves.Length];
				for (int i = 0; i < _assetCopy.propCurves.Length; i++)
				{
					_nameIDs[i] = Shader.PropertyToID(_assetCopy.propCurves[i].name);
					if (i < _assetCopy.propCurves.Length && _assetCopy.propCurves[i].curve != null)
					{
						_matCopy.SetFloat(_nameIDs[i], _assetCopy.propCurves[i].curve.Evaluate(0f));
					}
				}
			}
		}
		_timeElapse = 0f;
	}
}

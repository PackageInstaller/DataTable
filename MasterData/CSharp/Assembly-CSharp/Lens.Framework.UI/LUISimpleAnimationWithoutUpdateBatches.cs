using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using DG.Tweening;
using UnityEngine;

namespace Lens.Framework.UI;

[RequireComponent(typeof(LImage))]
public class LUISimpleAnimationWithoutUpdateBatches : MonoBehaviour
{
	[Header("自动旋转")]
	public bool enableRotate;

	[Range(-1f, 1f)]
	public int rotateDirection = 1;

	public float rotateTime = 1f;

	public Ease easeRotate = Ease.Linear;

	private Tween rotateTween;

	[Header("自动缩放")]
	public bool enableScale;

	public Vector2 minScaleTarget = Vector2.zero;

	public Vector2 maxScaleTarget = Vector2.one;

	public float scaleTime = 1f;

	public Ease easeScale = Ease.InOutQuad;

	private Tween scaleTween;

	[Header("自动透明度")]
	public bool enableAlpha;

	public float minAlphaTarget;

	public float maxAlphaTarget = 1f;

	public float alphaTime = 1f;

	private Tween alphaTween;

	private readonly string materialPath = "Program/Material/Lens Render Pipeline_UI_UVCenterScale.mat";

	private Material material;

	private AssetOperation materialOperation;

	private float _curRotateZ;

	private Vector2 _curScale;

	private float _curAlpha;

	private bool _isEnabled;

	private bool _isMaterialInitialized;

	private void Awake()
	{
		materialOperation = AssetManager.Instance.LoadAssetAsync<Material>(materialPath, EAssetOperationModule.UI, CallBack, AssetLoadPriority.GetPriority("UI_Page"));
	}

	private void OnDestroy()
	{
		materialOperation.Dispose();
		if (material != null)
		{
			AssetManager.Instance.DestroyNewAsset(material);
			material = null;
		}
	}

	private void OnEnable()
	{
		if (material != null)
		{
			DeatilWithMaterial();
		}
		_isEnabled = true;
	}

	private void DeatilWithMaterial()
	{
		if (material == null)
		{
			return;
		}
		if (enableRotate)
		{
			_curRotateZ = transform.localEulerAngles.z;
			material.SetFloat("_BreathRotationZ", _curRotateZ);
			rotateTween = DOTween.To(() => _curRotateZ, (float x) =>
			{
				_curRotateZ = x;
				if (!(material == null))
				{
					material.SetFloat("_BreathRotationZ", _curRotateZ);
				}
			}, transform.localEulerAngles.z + 360f * (float)rotateDirection, rotateTime).SetEase(easeRotate).SetLoops(-1)
				.SetId("LUISimpleAnimationWithoutUpdateBatches.rotate");
		}
		if (enableScale)
		{
			_curScale = minScaleTarget;
			material.SetFloat("_UVScaleX", _curScale.x);
			material.SetFloat("_UVScaleY", _curScale.y);
			scaleTween = DOTween.To(() => _curScale, (Vector2 x) =>
			{
				_curScale = x;
				if (!(material == null))
				{
					material.SetFloat("_UVScaleX", _curScale.x);
					material.SetFloat("_UVScaleY", _curScale.y);
				}
			}, maxScaleTarget, scaleTime).SetEase(easeScale).SetLoops(-1, LoopType.Yoyo)
				.SetId("LUISimpleAnimationWithoutUpdateBatches.scale");
		}
		if (enableAlpha)
		{
			_curAlpha = minAlphaTarget;
			material.SetFloat("_BreathIntensity", _curAlpha);
			alphaTween = DOTween.To(() => _curAlpha, (float x) =>
			{
				_curAlpha = x;
				if (!(material == null))
				{
					material.SetFloat("_BreathIntensity", _curAlpha);
				}
			}, maxAlphaTarget, alphaTime).SetEase(easeScale).SetLoops(-1, LoopType.Yoyo)
				.SetId("LUISimpleAnimationWithoutUpdateBatches.alpha");
		}
		_isMaterialInitialized = true;
	}

	private void CallBack(AssetOperation operation)
	{
		if (!this || !gameObject || !gameObject.activeInHierarchy)
		{
			return;
		}
		if (!operation.Success)
		{
			MJLog.LogError("load material fail: {0}", materialPath);
			return;
		}
		Material asset = materialOperation.GetAsset<Material>();
		material = AssetManager.Instance.NewMaterial(asset.name + "(Instance)", asset);
		GetComponent<LImage>().material = material;
		if (!_isMaterialInitialized && _isEnabled)
		{
			DeatilWithMaterial();
		}
	}

	private void OnDisable()
	{
		rotateTween?.Kill();
		rotateTween = null;
		scaleTween?.Kill();
		scaleTween = null;
		alphaTween?.Kill();
		alphaTween = null;
	}
}

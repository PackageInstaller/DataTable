using System;
using System.Collections.Generic;
using App.Framework.Source.Resource;
using Framework.Data;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using Naninovel;
using UnityEngine;

public class ModelImageMgr : MonoBehaviour
{
	public class ModelImage
	{
		public readonly GameData_ModelImage data;

		public readonly CommonModel model;

		public Quaternion lightRot;

		public RenderTexture tex;

		public readonly int usageCode;

		public LightShadows shadowType;

		public float strength;

		public float nearPlane;

		public int width;

		public int height;

		private Action<bool> _renderingStageAction;

		private List<string> _listScreenShot = new List<string>();

		public ModelImage(GameData_ModelImage data, CommonModel model, RenderTexture tex, int usageCode, int width, int height, Action<bool> renderingStageAction)
		{
			this.data = data;
			this.model = model;
			this.tex = tex;
			this.usageCode = usageCode;
			this.width = width;
			this.height = height;
			_renderingStageAction = renderingStageAction;
			SetPortrait();
		}

		public void ResetModelRotate()
		{
			SetPortrait();
		}

		public void OnDragModel(Vector2 in_delta)
		{
			if (!(model == null))
			{
				model.transform.Rotate(Vector3.up, -0.5f * in_delta.x);
			}
		}

		public void ScreenShot()
		{
			_listScreenShot.Add(GetCurrentRTName());
			tex = MonoSingleton<RenderMgr>.Get().CreateRenderTexture(GetCurrentRTName(), width, height, hdr: false, 0);
		}

		public string GetCurrentRTName()
		{
			return MonoSingleton<ModelImageMgr>.Get().GetRTName(data.ID, usageCode, _listScreenShot.Count);
		}

		public void RecycleSS()
		{
			if (_listScreenShot != null)
			{
				for (int i = 0; i < _listScreenShot.Count; i++)
				{
					MonoSingleton<RenderMgr>.Get().DestroyRenderTexture(_listScreenShot.get_Item(i));
				}
				_listScreenShot.Clear();
			}
		}

		public void BeforeRendering()
		{
			_renderingStageAction?.Invoke(obj: false);
		}

		public void AfterRendering()
		{
			_renderingStageAction?.Invoke(obj: true);
		}

		private void SetPortrait()
		{
			if (!(model == null))
			{
				Transform transform = model.transform;
				if (data != null)
				{
					float flScale = data.flScale;
					transform.localScale = new Vector3(flScale, flScale, flScale);
					Vector3 localPosition = new Vector3
					{
						[0] = data.flOffsetX,
						[1] = data.flOffsetY,
						[2] = data.flOffsetZ
					};
					transform.localPosition = localPosition;
					Vector3 euler = new Vector3
					{
						[0] = data.flRotateX,
						[1] = data.flRotateY,
						[2] = data.flRotateZ
					};
					transform.localRotation = Quaternion.Euler(euler);
					Vector3 direction = Quaternion.Euler(new Vector3
					{
						[0] = data.flPortraitLightX,
						[1] = data.flPortraitLightY,
						[2] = data.flPortraitLightZ
					}) * Vector3.forward;
					lightRot = Quaternion.LookRotation(transform.InverseTransformDirection(direction));
					shadowType = ((data.shadowType <= 2) ? ((LightShadows)data.shadowType) : LightShadows.None);
					strength = data.strength;
					nearPlane = data.nearPlane;
				}
			}
		}
	}

	public class ModelRoot
	{
		private string _name = string.Empty;

		private ModelImage _mi;

		public string name => _name;

		public ModelImage mi => _mi;

		public ModelRoot(string name)
		{
			_name = name;
		}

		public void Bind(ModelImage newMi)
		{
			if (_mi != newMi)
			{
				RecycleMI();
			}
			_mi = newMi;
		}

		public void RecycleMI()
		{
			if (_mi != null)
			{
				MonoSingleton<ModelImageMgr>.Get()?.Recycle(_mi);
				_mi = null;
			}
		}

		public void PlayAction(string actionName)
		{
			if (_mi != null && _mi.model != null)
			{
				if (!string.IsNullOrEmpty(actionName))
				{
					_mi.model.PlayAnimation(actionName, loop: false, 0.3f);
					_mi.model.PlayAnimationQueue(_mi.model.defaultActionName, loop: true, 0.3f);
				}
				else
				{
					_mi.model.PlayAnimation(_mi.model.defaultActionName, loop: true);
				}
			}
		}

		public void Dispose()
		{
			_name = string.Empty;
			RecycleMI();
		}
	}

	public static readonly int DEFAULT_WIDTH = (int)(80f / 117f * GUIRoot.BASE_PIXEL_Y);

	public static readonly int DEFAULT_HEIGHT = (int)GUIRoot.BASE_PIXEL_Y;

	private const int _NAME_CLEARANCE_ICON_TEXTURE = 66;

	private const int _MAX_ANIM_CURVE_NUM = 6;

	private static readonly float _FACTOR_SCALE = 20f;

	public Transform modelRoot;

	public Camera modelCamera;

	public Light modelLight;

	public GameObject shadowRecv;

	public Transform effectRoot;

	public float YMax;

	public float YMin;

	public float ScaleMax;

	public float ScaleMin;

	private Dictionary<long, ModelImage> _imagePool = new Dictionary<long, ModelImage>();

	private Dictionary<string, ModelRoot> _rootPool = new Dictionary<string, ModelRoot>();

	private List<ModelRoot> _renderList = new List<ModelRoot>();

	private Material _shadowMat;

	private bool _enableShadow;

	private float _lightIntensityOri;

	private Color _lightColorOri;

	private static readonly int ShadowStrength = Shader.PropertyToID("_ShadowStrength");

	private CommonEffect _modelEffect;

	private Vector3 _cameraPos;

	public ModelRoot RefreshMI(GameData_ModelImage miData, int modelID, string rootName, string usageLabel, ModelType modelType, Action<bool> renderingStageAction)
	{
		return RefreshMI(miData, modelID, rootName, usageLabel, modelType, DEFAULT_WIDTH, DEFAULT_HEIGHT, renderingStageAction);
	}

	public ModelRoot RefreshMI(GameData_ModelImage miData, int modelID, string rootName, string usageLabel, ModelType modelType, int width, int height, Action<bool> renderingStageAction)
	{
		return RefreshMI(miData, modelID, rootName, usageLabel, modelType, width, height, "", renderingStageAction);
	}

	public ModelRoot RefreshMI(GameData_ModelImage miData, int modelID, string rootName, string usageLabel, ModelType modelType, int width, int height, string defaultAnimName, Action<bool> renderingStageAction)
	{
		ModelRoot root = GetRoot(rootName);
		if (miData != null)
		{
			int hashCode = usageLabel.GetHashCode();
			long mIKey = GetMIKey(miData.ID, hashCode);
			if (!_imagePool.TryGetValue(mIKey, out var value))
			{
				value = Create(miData, modelID, modelType, usageLabel, width, height, renderingStageAction);
				_imagePool.Add(mIKey, value);
			}
			if (value != null)
			{
				root?.Bind(value);
				root.PlayAction(defaultAnimName);
			}
		}
		ResetTouch(root?.name);
		Record(root);
		return root;
	}

	public Vector2 GetModelNodeScreenPosition(Transform transform)
	{
		Vector2 zero = Vector2.zero;
		if (transform == null)
		{
			return zero;
		}
		Vector3 position = transform.position;
		zero = modelCamera.WorldToScreenPoint(position);
		zero.x -= 800f;
		return zero;
	}

	public List<TalkContent> GetAnimCache(string[] arrayAllPropertyName)
	{
		List<TalkContent> list = new List<TalkContent>();
		for (int i = 0; i < 6; i++)
		{
			AnimCurve animCurve = Singleton<AssetsManager>.Get().Load<AnimCurve>("Curve/curve" + i);
			if (!(animCurve == null))
			{
				List<Vector2> clipKeys = new List<Vector2>(animCurve.curveInfo);
				List<Vector2> copyKeys = new List<Vector2>(animCurve.curveInfo);
				int clipIndex = LinqUtils.IndexOf(arrayAllPropertyName, animCurve.curveName);
				TalkContent item = new TalkContent
				{
					ClipName = animCurve.curveName,
					ClipKeys = clipKeys,
					CopyKeys = copyKeys,
					AnimationCurve = null,
					ClipIndex = clipIndex
				};
				list.Add(item);
			}
		}
		return list;
	}

	public ModelImage Create(GameData_ModelImage miData, int modelID, ModelType modelType, string usageLabel, int width, int height, Action<bool> renderingStageAction)
	{
		ModelImage result = null;
		GameData_Model data = Singleton<DataHub>.Get().GetData<GameData_Model>(modelID);
		if (data != null)
		{
			CommonModel model = MonoSingleton<ModelMgr>.Get().GetModel(data.resPath, modelType, playStage: true);
			if (model != null)
			{
				int hashCode = usageLabel.GetHashCode();
				if (usageLabel.IndexOf(NaniCharacter.PREFIX_NANI_CHARACTER, StringComparison.Ordinal) > -1)
				{
					Transform transform = model.transform.GetChild(0).transform.Find("face");
					if (transform != null && transform.gameObject.GetComponent<BlinkModel>() == null)
					{
						transform.gameObject.AddComponent<BlinkModel>().InitActor(data.actor);
					}
				}
				Misc.SetParent(model.transform, modelRoot);
				model.EnableRootMotion = false;
				model.Show(show: true);
				Misc.SetLayer(model.ListNodeNeedChangelayer, 31);
				result = new ModelImage(miData, model, GetTexture(miData.ID, hashCode, 0, width, height), hashCode, width, height, renderingStageAction);
				Vector3 direction = Quaternion.Euler(new Vector3
				{
					[0] = miData.flPortraitLightX,
					[1] = miData.flPortraitLightY,
					[2] = miData.flPortraitLightZ
				}) * Vector3.forward;
				modelLight.transform.localRotation = Quaternion.LookRotation(model.transform.InverseTransformDirection(direction));
			}
		}
		if (!modelCamera.fieldOfView.AlmostSame(miData.fov))
		{
			Singleton<SignalManager>.Get().Find<Signal_Scenario__resetCharacterFadeOut>()?.Invoke(miData.ID);
		}
		modelCamera.fieldOfView = miData.fov;
		return result;
	}

	public CommonEffect PlayModelEffect(string effectName, ModelImage modelImage)
	{
		CommonEffect commonEffect = GLMisc.PlayUIEffect(effectName, effectRoot);
		if (commonEffect != null)
		{
			Misc.SetLayer(commonEffect.gameObject, 13);
			if (modelImage != null)
			{
				commonEffect.transform.position = modelImage.model.transform.position;
			}
		}
		return commonEffect;
	}

	public void ClearModelEffect()
	{
		GLMisc.ClearUIEffect(effectRoot);
	}

	public void Record(ModelRoot mr)
	{
		if (mr != null)
		{
			if (_renderList == null)
			{
				_renderList = new List<ModelRoot>();
			}
			if (!_renderList.Contains(mr))
			{
				_renderList.Add(mr);
			}
		}
	}

	public void Freeze(ModelRoot mr)
	{
		if (mr != null && _renderList != null && _renderList.Contains(mr))
		{
			_renderList.Remove(mr);
		}
	}

	public void ScreenShot(ModelRoot mr)
	{
		if (mr != null && mr.mi != null)
		{
			mr.mi.ScreenShot();
		}
	}

	public void Release(ModelRoot mr)
	{
		if (mr != null)
		{
			Freeze(mr);
			Recycle(mr);
		}
	}

	public void Release(ModelRoot[] mrs)
	{
		if (mrs != null)
		{
			for (int i = 0; i < mrs.Length; i++)
			{
				Freeze(mrs[i]);
				Recycle(mrs[i]);
			}
		}
	}

	public void ReleaseAll()
	{
		_renderList.Clear();
		RecycleAll();
	}

	public void Render(ModelImage mi)
	{
		if (mi == null || mi.model == null)
		{
			return;
		}
		if (!mi.model.gameObject.activeInHierarchy)
		{
			mi.model.gameObject.SetActive(value: true);
		}
		Misc.SetLayer(mi.model.ListNodeNeedChangelayer, 13);
		modelLight.cullingMask = 8192;
		modelLight.shadows = mi.shadowType;
		if (_enableShadow)
		{
			if (modelLight.shadows != LightShadows.None)
			{
				modelLight.shadowNearPlane = mi.nearPlane;
				if (_shadowMat != null)
				{
					_shadowMat.SetFloat(ShadowStrength, mi.strength);
				}
				Misc.SetLayer(shadowRecv, 13);
			}
			else
			{
				Misc.SetLayer(shadowRecv, 31);
			}
		}
		modelCamera.targetTexture = mi.tex;
		bool currentPAASetting = MonoSingleton<RenderMgr>.Get().GetCurrentPAASetting();
		modelCamera.SetRenderFeatureActive("PPAfterRenderingTransparentsFXAA", currentPAASetting);
		mi.BeforeRendering();
		modelCamera.Render();
		mi.AfterRendering();
		Misc.SetLayer(mi.model.ListNodeNeedChangelayer, 31);
		if (_enableShadow)
		{
			Misc.SetLayer(shadowRecv, 31);
		}
		modelLight.cullingMask = 0;
	}

	public void OnDrag(string rootName, Vector2 in_delta)
	{
		if (Mathf.Abs(in_delta.x) > Mathf.Abs(in_delta.y))
		{
			ModelRoot value = null;
			if (_rootPool.TryGetValue(rootName, out value) && value.mi != null)
			{
				value.mi.OnDragModel(in_delta);
			}
		}
	}

	public void OnScale(float in_scaleChange)
	{
		float num = in_scaleChange * _FACTOR_SCALE;
		Transform transform = modelCamera.transform;
		float z = transform.localPosition.z;
		z -= num;
		z = Mathf.Clamp(z, ScaleMax, ScaleMin);
		transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, z);
	}

	private void Awake()
	{
		modelCamera.enabled = false;
		modelCamera.allowMSAA = true;
		modelLight.cullingMask = 0;
		_shadowMat = ((shadowRecv != null) ? shadowRecv.GetComponent<MeshRenderer>() : null)?.material;
		if (shadowRecv != null)
		{
			_enableShadow = true;
			Misc.SetLayer(shadowRecv, 31);
		}
		else
		{
			_enableShadow = false;
		}
		_lightColorOri = modelLight.color;
		_lightIntensityOri = modelLight.intensity;
		_cameraPos = modelCamera.transform.localPosition;
	}

	public void RestoreLightParam()
	{
		modelLight.color = _lightColorOri;
		modelLight.intensity = _lightIntensityOri;
	}

	public void ResetTouch(string rootName)
	{
		ModelRoot value = null;
		if (_rootPool.TryGetValue(rootName, out value) && value.mi != null)
		{
			value.mi.ResetModelRotate();
		}
	}

	public void MoveCamera(Vector3 target, float duration)
	{
		_cameraPos = target;
		if (duration == 0f)
		{
			modelCamera.transform.localPosition = _cameraPos;
			return;
		}
		TweenPosition tweenPosition = TweenPosition.Begin(modelCamera.gameObject, duration, _cameraPos);
		tweenPosition.method = UITweener.Method.EaseInOut;
		tweenPosition.ignoreTimeScale = false;
	}

	public void SwipeCamera(Vector3 offset, float duration)
	{
		if (duration > 0f)
		{
			modelCamera.transform.localPosition = _cameraPos + offset;
			TweenPosition tweenPosition = TweenPosition.Begin(modelCamera.gameObject, duration, _cameraPos);
			tweenPosition.method = UITweener.Method.EaseInOut;
			tweenPosition.ignoreTimeScale = false;
		}
	}

	private void LateUpdate()
	{
		if (_renderList == null || _renderList.Count == 0)
		{
			if (modelLight.gameObject.activeSelf)
			{
				modelLight.gameObject.SetActive(value: false);
			}
			return;
		}
		if (!modelLight.gameObject.activeSelf)
		{
			modelLight.gameObject.SetActive(value: true);
		}
		for (int i = 0; i < _renderList.Count; i++)
		{
			ModelRoot modelRoot = _renderList.get_Item(i);
			if (modelRoot.mi != null)
			{
				Render(modelRoot.mi);
			}
		}
	}

	private ModelRoot GetRoot(string rootName)
	{
		ModelRoot value = null;
		if (!_rootPool.TryGetValue(rootName, out value))
		{
			value = new ModelRoot(rootName);
			_rootPool.Add(rootName, value);
		}
		return value;
	}

	private void Recycle(ModelRoot mr)
	{
		if (mr != null && _rootPool.TryGetValue(mr.name, out var value))
		{
			_rootPool.Remove(mr.name);
			value.Dispose();
		}
	}

	private void Recycle(ModelImage mi)
	{
		if (mi != null)
		{
			long mIKey = GetMIKey(mi);
			if (_imagePool.TryGetValue(mIKey, out var value))
			{
				_imagePool.Remove(mIKey);
				MonoSingleton<ModelMgr>.Get().Terminate(value.model);
				MonoSingleton<RenderMgr>.Get().DestroyRenderTexture(value.GetCurrentRTName());
			}
			mi.RecycleSS();
		}
	}

	private void RecycleAll()
	{
		foreach (KeyValuePair<string, ModelRoot> item in _rootPool)
		{
			item.Value.Dispose();
		}
		_rootPool.Clear();
		foreach (KeyValuePair<long, ModelImage> item2 in _imagePool)
		{
			MonoSingleton<ModelMgr>.Get().Terminate(item2.Value.model);
			MonoSingleton<RenderMgr>.Get().DestroyRenderTexture(item2.Value.GetCurrentRTName());
			item2.Value.RecycleSS();
		}
		_imagePool.Clear();
	}

	private RenderTexture GetTexture(int miID, int usageCode, int cnt, int width, int height)
	{
		string rTName = GetRTName(miID, usageCode, cnt);
		return MonoSingleton<RenderMgr>.Get().CreateRenderTexture(rTName, width, height, hdr: false, 0);
	}

	private string GetRTName(int miID, int usageCode, int cnt)
	{
		return "mi_" + GetMIKey(miID, usageCode) + cnt;
	}

	public static long GetMIKey(ModelImage mi)
	{
		return GetMIKey(mi.data.ID, mi.usageCode);
	}

	public static long GetMIKey(int miID, int usageCode)
	{
		return ((long)usageCode << 32) + miID;
	}
}

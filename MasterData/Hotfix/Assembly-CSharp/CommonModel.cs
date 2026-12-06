using System;
using System.Collections;
using System.Collections.Generic;
using Animancer;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Timeline;

public sealed class CommonModel : MotionBody
{
	private class tempEffectPlay
	{
		public string EffectPath;

		public string BindPoint;

		public bool InScene;

		public double PLayTimeLeft;
	}

	private class tempMatChange
	{
		public string MatModifier;

		public float Duration;

		public double PLayTimeLeft;
	}

	[Serializable]
	public class CharacterRendererAux
	{
		public string matName;

		public string[] colorNames;

		public Color[] colors;
	}

	[Serializable]
	public class GoodLookMatirial
	{
		public SkinnedMeshRenderer SMR;

		public Material MatGood;

		public Material MatSad;
	}

	[Serializable]
	public class CharacterActionAux
	{
		public string actionName;

		public bool rootMotion;

		public AnimationCurve rootCurveX;

		public AnimationCurve rootCurveZ;

		public bool ignoreTimeScale;
	}

	[Serializable]
	public class CharacterActionBlendData
	{
		public string actionFrom;

		public string actionTo;

		public AnimationCurve blendCurve;
	}

	[Serializable]
	public class CharacterBoneAux
	{
		public Transform node;

		public float drag = 50f;

		public float angelDrag = 50f;
	}

	public class MatModifier
	{
		public string func;

		public string name;

		public Color color;

		public float value;

		public float dumpVelocity;
	}

	public class MatContext
	{
		private Material _mat;

		public Dictionary<string, float> values = new Dictionary<string, float>();

		public List<string> keywords = new List<string>();

		public Material mat
		{
			get
			{
				return _mat;
			}
			set
			{
				_mat = value;
				if (_mat != null)
				{
					_mat.name = _mat.name.Replace(" (Instance)", "");
				}
			}
		}
	}

	private class RendererContext : IEnumerable<MatContext>, IEnumerable
	{
		private class MatEnumerator : IEnumerator<MatContext>, IEnumerator, IDisposable
		{
			private RendererContext _ctx;

			private int _pos = -1;

			public MatContext Current => _ctx.matContexts.get_Item(_pos);

			object IEnumerator.Current => _ctx.matContexts.get_Item(_pos);

			public void Dispose()
			{
				_ctx = null;
				_pos = -1;
			}

			public bool MoveNext()
			{
				if (_pos < _ctx.matContexts.Count - 1)
				{
					_pos++;
					return true;
				}
				return false;
			}

			public void Reset()
			{
				_pos = -1;
			}

			public MatEnumerator(RendererContext ctx)
			{
				_ctx = ctx;
			}
		}

		public bool lowModel;

		public Renderer renderer;

		public List<MatContext> matContexts;

		public Material DefaultMat;

		private List<Material> msNewTemp = new List<Material>();

		public IEnumerator<MatContext> GetEnumerator()
		{
			return new MatEnumerator(this);
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return new MatEnumerator(this);
		}

		public void ResetAllProperty()
		{
			for (int i = 0; i < matContexts.Count; i++)
			{
				foreach (KeyValuePair<string, float> value in matContexts.get_Item(i).values)
				{
					matContexts.get_Item(i).mat.SetFloat(value.Key, value.Value);
				}
				matContexts.get_Item(i).values.Clear();
				foreach (string keyword in matContexts.get_Item(i).keywords)
				{
					matContexts.get_Item(i).mat.DisableKeyword(keyword);
				}
				matContexts.get_Item(i).keywords.Clear();
			}
		}

		public void SetProperty(string property, float value)
		{
			for (int i = 0; i < matContexts.Count; i++)
			{
				MatContext matContext = matContexts.get_Item(i);
				if (matContext.mat.HasFloat(property))
				{
					if (!matContext.values.TryGetValue(property, out var _))
					{
						float value3 = matContext.mat.GetFloat(property);
						matContext.values.Add(property, value3);
					}
					matContext.mat.SetFloat(property, value);
				}
			}
		}

		public void ResetProperty(string property)
		{
			for (int i = 0; i < matContexts.Count; i++)
			{
				if (matContexts.get_Item(i).values.TryGetValue(property, out var value))
				{
					matContexts.get_Item(i).mat.SetFloat(property, value);
				}
			}
		}

		public void SetKeyword(string keyword, bool enable)
		{
			for (int i = 0; i < matContexts.Count; i++)
			{
				MatContext matContext = matContexts.get_Item(i);
				if (enable)
				{
					if (!matContext.keywords.Contains(keyword))
					{
						matContext.keywords.Add(keyword);
					}
					if (!matContext.mat.IsKeywordEnabled(keyword))
					{
						matContext.mat.EnableKeyword(keyword);
					}
				}
				else
				{
					if (matContext.keywords.Contains(keyword))
					{
						matContext.keywords.Remove(keyword);
					}
					if (matContext.mat.IsKeywordEnabled(keyword))
					{
						matContext.mat.DisableKeyword(keyword);
					}
				}
			}
		}

		public bool AddNewMaterial(Material in_mat)
		{
			if (in_mat == null)
			{
				return false;
			}
			using (IEnumerator<MatContext> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.mat.name == in_mat.name)
					{
						return false;
					}
				}
			}
			Material[] materials = renderer.materials;
			Material[] array = new Material[renderer.materials.Length + 1];
			array[array.Length - 1] = in_mat;
			for (int i = 0; i < materials.Length; i++)
			{
				array[i] = materials[i];
			}
			renderer.materials = array;
			MatContext item = new MatContext
			{
				mat = renderer.materials[renderer.materials.Length - 1]
			};
			matContexts.Add(item);
			return true;
		}

		public void RemoveNewMaterial(string in_matName)
		{
			if (in_matName.IsNullOrEmpty())
			{
				return;
			}
			Material material = null;
			for (int num = matContexts.Count - 1; num >= 0; num--)
			{
				if (matContexts.get_Item(num).mat.name == in_matName)
				{
					material = matContexts.get_Item(num).mat;
					matContexts.RemoveAt(num);
				}
			}
			msNewTemp.Clear();
			Material[] materials = renderer.materials;
			for (int i = 0; i < materials.Length; i++)
			{
				if (materials[i] != material)
				{
					msNewTemp.Add(materials[i]);
				}
			}
			renderer.materials = msNewTemp.ToArray();
		}

		public void ReplaceAllMaterial(Material in_mat, bool in_restore)
		{
			if (in_mat == null && !in_restore)
			{
				return;
			}
			if (in_restore)
			{
				msNewTemp.Clear();
				for (int i = 0; i < matContexts.Count; i++)
				{
					msNewTemp.Add(matContexts.get_Item(i).mat);
				}
				renderer.materials = msNewTemp.ToArray();
			}
			else
			{
				renderer.materials = new Material[1] { in_mat };
			}
		}
	}

	private class SwingBoneContext
	{
		private Transform _node;

		private float _drag;

		private float _angelDrag;

		private Vector3 _lastPos = Vector3.zero;

		private Quaternion _lastRot = Quaternion.identity;

		private List<SwingBoneContext> _children = new List<SwingBoneContext>();

		public SwingBoneContext(CharacterBoneAux aux)
		{
			_node = aux.node;
			_drag = aux.drag;
			_angelDrag = aux.angelDrag;
			for (int i = 0; i < _node.childCount; i++)
			{
				Transform child = _node.GetChild(i);
				_children.Add(new SwingBoneContext(child, _drag, _angelDrag));
			}
		}

		private SwingBoneContext(Transform n, float d, float a)
		{
			_node = n;
			_drag = d;
			_angelDrag = a;
			for (int i = 0; i < _node.childCount; i++)
			{
				Transform child = _node.GetChild(i);
				_children.Add(new SwingBoneContext(child, _drag, _angelDrag));
			}
		}

		public void Update(float deltaTime)
		{
			if (_lastRot != Quaternion.identity)
			{
				_node.rotation = Quaternion.Lerp(_lastRot, _node.rotation, Mathf.Clamp01(_angelDrag * deltaTime / 2f));
			}
			if (_lastRot != _node.rotation)
			{
				if (_lastPos != Vector3.zero && _lastPos != _node.position)
				{
					Vector3 fromDirection = _node.position - _node.parent.position;
					Vector3 toDirection = _lastPos - _node.parent.position;
					_lastRot = Quaternion.FromToRotation(fromDirection, toDirection) * _node.rotation;
					_node.rotation = Quaternion.Lerp(_lastRot, _node.rotation, Mathf.Clamp01(_drag * deltaTime / 2f));
				}
				else
				{
					_lastRot = _node.rotation;
				}
			}
			_lastPos = _node.position;
			for (int i = 0; i < _children.Count; i++)
			{
				_children.get_Item(i).Update(deltaTime);
			}
		}
	}

	public static readonly bool USE_ROOT_MOTION_Y = true;

	public static readonly string PATH_SHADER_MODEL_BATTLE_SHADER = "VN/Character/Generic";

	private static readonly int _ACTION_BLEND_INTRTVAL = 1000000;

	private static readonly string _PATH_MATERIAL_FOLDER = "Prefab/Character/Material/";

	private static Dictionary<string, Material> _dictMaterialCache = new Dictionary<string, Material>();

	public CharacterActionAux[] actionAuxData;

	public CharacterActionBlendData[] ActionBlendData = new CharacterActionBlendData[0];

	public CharacterBoneAux[] boneAuxData;

	public DynamicBone[] physicBone;

	public DynamicBoneCollider[] physicBoneCollider;

	public float runSpeed;

	public float walkSpeed;

	public string moveLeftAction;

	public string moveRightAction;

	public string moveForwardAction;

	public string moveBackAction;

	public bool useCC;

	public string defaultActionName;

	public TimelineAsset[] timeLineData;

	public bool useMonsterBarrier;

	public bool rayCheck = true;

	public string bindModelName;

	public bool extractAnimation;

	public string prefabName;

	public bool animUnloadable;

	public string[] arrUnloadableAnimPath;

	public string[] arrUnloadableTimelinePath;

	public Transform appearance;

	public Transform[] bipBones;

	public Transform rootBone;

	public Transform bipBone;

	public bool oldModel;

	public byte forceWalk;

	public float moveSpeedUpRatio = 1f;

	private float _speedRatio = 1f;

	private Dictionary<int, CharacterActionBlendData> _dictActionBlend = new Dictionary<int, CharacterActionBlendData>();

	private Dictionary<string, int> _dictActionIndex = new Dictionary<string, int>();

	private CommonModel _bindModel;

	private AnimationComponent _animationComponent;

	private Collider _bodyCollider;

	private Collider[] _hitBodies;

	private Vector3 _originAppearancePos;

	private Dictionary<string, Transform> _transDict = new Dictionary<string, Transform>();

	private Dictionary<string, string> _effectNameCache = new Dictionary<string, string>();

	private Dictionary<string, Action<string>> _callbackCache = new Dictionary<string, Action<string>>();

	private List<RendererContext> _rendererContexts = new List<RendererContext>();

	private List<GameObject> _listNodeNeedChangelayer = new List<GameObject>();

	private List<GameObject> _listNodeRender = new List<GameObject>();

	private List<ModelMatModifier> _matModifierPool = new List<ModelMatModifier>();

	private List<SwingBoneContext> _swingBones = new List<SwingBoneContext>();

	private bool _hasLowModel;

	private bool _enableRootMotion = true;

	private float _shakeTime;

	private float _shakeElapse;

	private float _shakeIntensity;

	private Vector3? _targetPosInRootMotion;

	private uint _myRemoteSerial;

	private bool _moveNotBlocked = true;

	private bool _show;

	private SkinnedMeshRenderer _emotionSMR;

	public Dictionary<string, TimelineAsset> _dictTimeLineData = new Dictionary<string, TimelineAsset>();

	private Dictionary<string, string> _dictUnloadableTimeline = new Dictionary<string, string>();

	public Dictionary<string, string> DictUnloadableAnim = new Dictionary<string, string>();

	public string DefaultActionNameNow;

	private List<Material> _listCharShaderMaterial = new List<Material>();

	private List<CommonEffect> _listNowAnimationEffect = new List<CommonEffect>();

	private bool _goodLook = true;

	private bool _disableModelShake;

	private List<tempEffectPlay> _listTempEffectPlay = new List<tempEffectPlay>();

	private List<tempMatChange> _listTempMatChange = new List<tempMatChange>();

	private List<AnimationEvent> _tmpList = new List<AnimationEvent>();

	private CombaterLookAt _cl;

	private float _vel;

	private float _angle;

	private float _delta;

	private List<ModelMatModifier> _mmTempPool = new List<ModelMatModifier>();

	public float TotalSpeedRatio => _speedRatio * moveSpeedUpRatio;

	public float RunSpeed => runSpeed;

	public float WalkSpeed => walkSpeed;

	public AnimationComponent AnimationComponent => _animationComponent;

	public List<GameObject> ListNodeNeedChangelayer => _listNodeNeedChangelayer;

	public List<GameObject> ListNodeRender => _listNodeRender;

	public bool Valid => _animationComponent != null;

	public bool InShow => _show;

	public string Path { get; set; }

	public bool CanRecycle { get; set; }

	public bool Recycled { get; set; }

	public bool StagePlayed { get; set; }

	public float BornTime { get; set; }

	public string RunStopAction { get; set; }

	public string WalkStopAction { get; set; }

	public Collider[] HitBodies => _hitBodies;

	public Collider BodyCollider => _bodyCollider;

	public Bounds? Bounds
	{
		get
		{
			if (!(CC != null))
			{
				if (!(BodyCollider != null))
				{
					return null;
				}
				return BodyCollider.bounds;
			}
			return CC.bounds;
		}
	}

	public bool EnableRootMotion
	{
		get
		{
			if (_enableRootMotion && bipBones != null)
			{
				return bipBones.Length != 0;
			}
			return false;
		}
		set
		{
			_enableRootMotion = value;
		}
	}

	public bool EnableSwingBones { get; set; }

	public bool DisableModelShake
	{
		set
		{
			_disableModelShake = value;
		}
	}

	public Transform this[string bindPoint]
	{
		get
		{
			if (!_transDict.TryGetValue(bindPoint, out var value))
			{
				value = Misc.GetChildRecursively(_cachedTrans, bindPoint);
				if (value != null)
				{
					_transDict.Add(bindPoint, value);
				}
				else
				{
					value = appearance;
					_transDict.Add(bindPoint, appearance);
				}
			}
			return value;
		}
	}

	public void InitUnbonedMountPoint(string prefix)
	{
		if (!(appearance != null))
		{
			return;
		}
		List<Transform> list = new List<Transform>();
		for (int i = 0; i < appearance.childCount; i++)
		{
			Transform child = appearance.GetChild(i);
			if (child.name.Contains(prefix))
			{
				list.Add(child);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			list.get_Item(j).SetParent(_cachedTrans);
		}
	}

	public void SetLayer(int layer)
	{
		if (gameObject.layer != layer)
		{
			for (int i = 0; i < _rendererContexts.Count; i++)
			{
				_rendererContexts.get_Item(i).renderer.gameObject.layer = layer;
			}
			gameObject.layer = layer;
		}
	}

	public float GetActionLength(string action)
	{
		if (_animationComponent == null)
		{
			return 0f;
		}
		AnimationClip animationClip = _animationComponent.GetAnimationClip(action);
		if (!(animationClip != null))
		{
			return 0f;
		}
		return animationClip.length;
	}

	public void ResetModel()
	{
		ResetDefaultActionName();
		ResetEffectLookup();
		ResetCallbackLookup();
		ResetRenderers();
		ResetSwingBones();
	}

	public void SetSpeedRatio(float in_ratio)
	{
		_speedRatio = in_ratio;
	}

	public void EnableShadow(bool enable)
	{
		for (int i = 0; i < _rendererContexts.Count; i++)
		{
			if (_rendererContexts.get_Item(i).lowModel)
			{
				_rendererContexts.get_Item(i).renderer.enabled = enable;
				continue;
			}
			ShadowCastingMode shadowCastingMode = ((!_hasLowModel && enable) ? ShadowCastingMode.On : ShadowCastingMode.Off);
			_rendererContexts.get_Item(i).renderer.shadowCastingMode = shadowCastingMode;
		}
	}

	public void ResetRenderers()
	{
		ResetAllMatProperty();
		EnableShadow(enable: true);
		_show = true;
	}

	public void EnablePhysicMesh(bool in_enable)
	{
		if (physicBone != null)
		{
			for (int i = 0; i < physicBone.Length; i++)
			{
				if (physicBone[i].enabled != in_enable)
				{
					physicBone[i].enabled = in_enable;
				}
			}
		}
		if (physicBoneCollider == null)
		{
			return;
		}
		for (int j = 0; j < physicBoneCollider.Length; j++)
		{
			if (physicBoneCollider[j].enabled != in_enable)
			{
				physicBoneCollider[j].enabled = in_enable;
			}
		}
	}

	public bool GetPhysicMeshEnable()
	{
		if (physicBone != null && physicBone.Length != 0)
		{
			return physicBone[0].enabled;
		}
		if (physicBoneCollider != null && physicBoneCollider.Length != 0)
		{
			return physicBoneCollider[0].enabled;
		}
		return false;
	}

	public void QueryLowModelRenderer(List<Renderer> renderers)
	{
		if (_hasLowModel)
		{
			bool flag = false;
			for (int i = 0; i < _rendererContexts.Count; i++)
			{
				if (!_rendererContexts.get_Item(i).lowModel)
				{
					flag |= _rendererContexts.get_Item(i).renderer.isVisible;
				}
			}
			if (!flag)
			{
				return;
			}
			for (int j = 0; j < _rendererContexts.Count; j++)
			{
				if (_rendererContexts.get_Item(j).lowModel)
				{
					renderers.Add(_rendererContexts.get_Item(j).renderer);
				}
			}
			return;
		}
		for (int k = 0; k < _rendererContexts.Count; k++)
		{
			if (_rendererContexts.get_Item(k).renderer.isVisible)
			{
				renderers.Add(_rendererContexts.get_Item(k).renderer);
			}
		}
	}

	public void AddMatModifier(ModelMatModifier modifier, float life = -1f)
	{
		if (modifier != null)
		{
			int num = -1;
			for (int i = 0; i < _matModifierPool.Count; i++)
			{
				if (_matModifierPool.get_Item(i).AssetName == modifier.AssetName)
				{
					num = i;
					break;
				}
			}
			if (num != -1)
			{
				ModelMatModifier modelMatModifier = _matModifierPool.get_Item(num);
				if (modelMatModifier != modifier)
				{
					_matModifierPool.set_Item(num, modifier);
					if (modelMatModifier != null)
					{
						UnityEngine.Object.Destroy(modelMatModifier);
					}
				}
			}
			else
			{
				_matModifierPool.Add(modifier);
			}
			_matModifierPool.Sort((ModelMatModifier a, ModelMatModifier b) => a.priority - b.priority);
			modifier.LifeTime = ((life < 0f) ? float.MaxValue : life);
			for (int num2 = 0; num2 < _rendererContexts.Count; num2++)
			{
				RendererContext rendererContext = _rendererContexts.get_Item(num2);
				foreach (MatContext item in rendererContext)
				{
					modifier.Bind(item.mat, rendererContext.renderer, this);
				}
			}
		}
		for (int num3 = 0; num3 < _matModifierPool.Count; num3++)
		{
			ModelMatModifier modelMatModifier2 = _matModifierPool.get_Item(num3);
			if (modelMatModifier2 == modifier && modelMatModifier2 != null)
			{
				modelMatModifier2.Tick(0.01f);
				if (modelMatModifier2.LifeTime <= 0f)
				{
					RemoveMatModifier(modelMatModifier2);
				}
				break;
			}
		}
	}

	public void RemoveMatModifier(ModelMatModifier modifier)
	{
		if (modifier != null && _matModifierPool.Remove(modifier))
		{
			modifier.Finish();
			UnityEngine.Object.Destroy(modifier);
		}
	}

	public void RemoveMatModifier(string modifierPath)
	{
		for (int num = _matModifierPool.Count - 1; num >= 0; num--)
		{
			ModelMatModifier modelMatModifier = _matModifierPool.get_Item(num);
			if (modelMatModifier.AssetName == modifierPath)
			{
				RemoveMatModifier(modelMatModifier);
			}
		}
	}

	public bool IsMaterialAlreadyHaveOnModel(string in_matName)
	{
		if (in_matName.IsNullOrEmpty())
		{
			return false;
		}
		for (int i = 0; i < _rendererContexts.Count; i++)
		{
			foreach (MatContext item in _rendererContexts.get_Item(i))
			{
				if (item.mat.name == in_matName)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void AddMaterialToModel(bool in_useDefaultMat, string in_matName, string in_nodeName)
	{
		Material material = null;
		if (!in_useDefaultMat)
		{
			if (in_matName.IsNullOrEmpty())
			{
				return;
			}
			if (!_dictMaterialCache.ContainsKey(in_matName))
			{
				Material material2 = Singleton<AssetsManager>.Get().Load<Material>(_PATH_MATERIAL_FOLDER + in_matName);
				if (material2 != null)
				{
					_dictMaterialCache.Add(in_matName, material2);
				}
			}
			if (!_dictMaterialCache.ContainsKey(in_matName))
			{
				return;
			}
			material = UnityEngine.Object.Instantiate(_dictMaterialCache.get_Item(in_matName));
			material.name = in_matName;
			if (material == null)
			{
				return;
			}
		}
		for (int i = 0; i < _rendererContexts.Count; i++)
		{
			if (!in_nodeName.IsNullOrEmpty() && !(_rendererContexts.get_Item(i).renderer.gameObject.name == in_nodeName))
			{
				continue;
			}
			if (in_useDefaultMat)
			{
				material = _rendererContexts.get_Item(i).DefaultMat;
			}
			if (material != null)
			{
				material.name = material.name.Replace(" (Instance)", "");
				if (!_rendererContexts.get_Item(i).AddNewMaterial(material) && !in_useDefaultMat)
				{
					UnityEngine.Object.Destroy(material);
				}
			}
		}
	}

	public void RemoveMaterialToModel(bool in_useDefaultMat, string in_matName, string in_nodeName)
	{
		string text = in_matName;
		if (!in_useDefaultMat && text.IsNullOrEmpty())
		{
			return;
		}
		for (int i = 0; i < _rendererContexts.Count; i++)
		{
			if (!in_nodeName.IsNullOrEmpty() && !(_rendererContexts.get_Item(i).renderer.gameObject.name == in_nodeName))
			{
				continue;
			}
			if (in_useDefaultMat)
			{
				text = "";
				if (_rendererContexts.get_Item(i).DefaultMat != null)
				{
					text = _rendererContexts.get_Item(i).DefaultMat.name.Replace(" (Instance)", "");
				}
			}
			if (!text.IsNullOrEmpty())
			{
				_rendererContexts.get_Item(i).RemoveNewMaterial(text);
			}
		}
	}

	public void ReplayerAllMaterialToModel(string in_matName, bool in_restore)
	{
		if (in_matName.IsNullOrEmpty())
		{
			return;
		}
		Material material = null;
		if (!in_restore)
		{
			if (!_dictMaterialCache.ContainsKey(in_matName))
			{
				Material material2 = Singleton<AssetsManager>.Get().Load<Material>(_PATH_MATERIAL_FOLDER + in_matName);
				if (material2 != null)
				{
					_dictMaterialCache.Add(in_matName, material2);
				}
			}
			if (!_dictMaterialCache.ContainsKey(in_matName))
			{
				return;
			}
			material = UnityEngine.Object.Instantiate(_dictMaterialCache.get_Item(in_matName));
			material.name = in_matName;
		}
		for (int i = 0; i < _rendererContexts.Count; i++)
		{
			_rendererContexts.get_Item(i).ReplaceAllMaterial(material, in_restore);
		}
	}

	public void SetMatProperty(string property, float value)
	{
		for (int i = 0; i < _rendererContexts.Count; i++)
		{
			_rendererContexts.get_Item(i).SetProperty(property, value);
		}
	}

	public void ResetMatProperty(string property)
	{
		for (int i = 0; i < _rendererContexts.Count; i++)
		{
			_rendererContexts.get_Item(i).ResetProperty(property);
		}
	}

	public void SetMatKeyword(string keyword, bool enable)
	{
		for (int i = 0; i < _rendererContexts.Count; i++)
		{
			_rendererContexts.get_Item(i).SetKeyword(keyword, enable);
		}
	}

	public void AddRenderingLayerMask(RenderingLayerMask mask)
	{
		for (int i = 0; i < _rendererContexts.Count; i++)
		{
			_rendererContexts.get_Item(i).renderer.AddRenderingLayerMask(mask);
		}
	}

	public void RemoveRenderingLayerMask(RenderingLayerMask mask)
	{
		for (int i = 0; i < _rendererContexts.Count; i++)
		{
			_rendererContexts.get_Item(i).renderer.RemoveRenderingLayerMask(mask);
		}
	}

	public void ResetEffectLookup()
	{
		_effectNameCache.Clear();
	}

	public void ResetCallbackLookup()
	{
		_callbackCache.Clear();
	}

	public void ResetAllMatProperty()
	{
		_matModifierPool.Clear();
		for (int i = 0; i < _rendererContexts.Count; i++)
		{
			_rendererContexts.get_Item(i).ResetAllProperty();
		}
	}

	public void ForceCloseTarget(string actionName, Vector3 startPos, Vector3 destPos, float time, Vector3? destRotation)
	{
		if (!(_animationComponent == null))
		{
			_animationComponent.ForceCloseTarget(actionName, startPos, destPos, time, destRotation);
		}
	}

	public void ClearForceCloseTarget()
	{
		if (!(_animationComponent == null))
		{
			_animationComponent.ClearForceCloseTarget();
		}
	}

	public void ResetSwingBones()
	{
		_swingBones.Clear();
		if (boneAuxData != null)
		{
			for (int i = 0; i < boneAuxData.Length; i++)
			{
				_swingBones.Add(new SwingBoneContext(boneAuxData[i]));
			}
		}
		EnableSwingBones = true;
	}

	public void ClearEffects()
	{
		CommonEffect[] componentsInChildren = GetComponentsInChildren<CommonEffect>(includeInactive: true);
		if (componentsInChildren == null)
		{
			return;
		}
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i] != null)
			{
				MonoSingleton<EffectMgr>.Get().MakeInScene(componentsInChildren[i]);
				componentsInChildren[i].Term();
			}
		}
	}

	public void ClearEffectsOnBindPoint(string in_bindPoint)
	{
		Transform transform = this[in_bindPoint];
		if (transform != null)
		{
			CommonEffect[] componentsInChildren = transform.GetComponentsInChildren<CommonEffect>(includeInactive: true);
			for (int num = componentsInChildren.Length - 1; num >= 0; num--)
			{
				MonoSingleton<EffectMgr>.Get().MakeInScene(componentsInChildren[num]);
				componentsInChildren[num].Term();
			}
		}
	}

	public void SetEffectLayer(int layer)
	{
		CommonEffect[] componentsInChildren = GetComponentsInChildren<CommonEffect>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Misc.SetLayer(componentsInChildren[i].ArrNodeNeedChangelayer, layer);
		}
	}

	public void AddEffectLookup(string key, string effName)
	{
		_effectNameCache.set_Item(key, effName);
	}

	public void AddCallbackLookup(string key, Action<string> cb)
	{
		_callbackCache.set_Item(key, cb);
	}

	public void EventReceive(AnimationEvent current)
	{
		if (current == null || string.IsNullOrEmpty(current.stringParameter))
		{
			return;
		}
		List<List<string>> list = current.stringParameter.ParseCommonMultiStrFromStr_cache('|', ':');
		for (int i = 0; i < list.Count; i++)
		{
			List<string> list2 = list.get_Item(i);
			if (list2.Count <= 0)
			{
				continue;
			}
			if (list2.get_Item(0) == "PlayEffect" && list2.Count == 5)
			{
				bool flag = list2.get_Item(3) == "true";
				CommonEffect commonEffect = PlayEffect(list2.get_Item(1), list2.get_Item(2), flag, float.Parse(list2.get_Item(4)));
				if (!(commonEffect != null))
				{
					continue;
				}
				Camera camera = commonEffect.gameObject.GetComponentInChildren<Camera>();
				if (camera != null)
				{
					GameTimer.Create(commonEffect.TimeLeft, null, () =>
					{
						if (camera != null)
						{
							Vector3 position2 = camera.gameObject.transform.position;
							Quaternion rotation = camera.gameObject.transform.rotation;
							Singleton<SignalManager>.Get().Find<Signal_World__ActivateStartRouter>()?.Invoke(position2, rotation);
						}
					});
				}
				if (!flag)
				{
					_listNowAnimationEffect.Add(commonEffect);
				}
			}
			else if (list2.get_Item(0) == "Recycle" && list2.Count == 2)
			{
				MonoSingleton<ModelMgr>.Get().Terminate(this, float.Parse(list2.get_Item(1)));
			}
			else if (list2.get_Item(0) == "RunStop" && list2.Count == 2)
			{
				RunStopAction = list2.get_Item(1);
			}
			else if (list2.get_Item(0) == "WalkStop" && list2.Count == 2)
			{
				WalkStopAction = list2.get_Item(1);
			}
			else if (list2.get_Item(0) == "ShowStep" && list2.Count == 2)
			{
				CommonEffect commonEffect2 = PlayEffectInLookup("ShowStep", list2.get_Item(1), inScene: true);
				if (commonEffect2 != null)
				{
					commonEffect2.Body.RectifyRotation();
					Vector3 position = commonEffect2.Body.position;
					position.y = CachedTrans.position.y;
					commonEffect2.Body.position = position;
				}
				InvokeCallbackInLookup("ShowStep", list2.get_Item(1));
			}
			else if (list2.get_Item(0) == "MatModifier" && list2.Count >= 3)
			{
				if (list2.get_Item(1).Equals("+"))
				{
					float life = -1f;
					if (list2.Count == 4)
					{
						life = list2.get_Item(3).ToFloat();
					}
					ModelMatModifier modelMatModifier = ModelMatModifier.Get(list2.get_Item(2));
					if (modelMatModifier != null)
					{
						AddMatModifier(modelMatModifier, life);
					}
				}
				else if (list2.get_Item(1).Equals("-"))
				{
					RemoveMatModifier(list2.get_Item(2));
				}
			}
			else if (list2.get_Item(0) == "PlayAction" && list2.Count == 2)
			{
				PlayAnimation(list2.get_Item(1), loop: true);
			}
			else if (list2.get_Item(0) == "FreeHeight" && list2.Count == 2)
			{
				NeedRectifyHeight = list2.get_Item(1) != "true";
			}
			else if (list2.get_Item(0) == "wwise" && list2.Count == 3 && MonoSingleton<WwiseAudioMgr>.Valid())
			{
				MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_play(list2.get_Item(1), list2.get_Item(2));
			}
		}
	}

	public CommonEffect PlayEffect(string effName, Transform bind, bool inScene, float lifeTime = -1f)
	{
		CommonEffect commonEffect = null;
		if (_show && !string.IsNullOrEmpty(effName))
		{
			commonEffect = MonoSingleton<EffectMgr>.Get().PlayEffect(effName, bind);
			if (commonEffect != null)
			{
				commonEffect.CanRecycle = true;
				commonEffect.SetTimeLeft(lifeTime);
				if (inScene)
				{
					MonoSingleton<EffectMgr>.Get().MakeInScene(commonEffect);
				}
			}
		}
		return commonEffect;
	}

	public CommonEffect PlayEffect(string effName, string bindPoint, bool inScene, float lifeTime = -1f)
	{
		CommonEffect commonEffect = null;
		if (_show && !string.IsNullOrEmpty(effName))
		{
			Transform parent = this[bindPoint];
			commonEffect = MonoSingleton<EffectMgr>.Get().PlayEffect(effName, parent);
			if (commonEffect != null)
			{
				commonEffect.CanRecycle = true;
				commonEffect.SetTimeLeft(lifeTime);
				if (inScene)
				{
					MonoSingleton<EffectMgr>.Get().MakeInScene(commonEffect);
				}
			}
		}
		return commonEffect;
	}

	public CommonEffect PlayEffectInLookup(string key, string bindPoint, bool inScene, float lifeTime = -1f)
	{
		if (!_effectNameCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return PlayEffect(value, bindPoint, inScene, lifeTime);
	}

	public void InvokeCallbackInLookup(string key, string param)
	{
		if (_callbackCache.TryGetValue(key, out var value))
		{
			value?.Invoke(param);
		}
	}

	public void ResetEmotionBlendShapeToZero()
	{
		if (!(_emotionSMR == null) && !(_emotionSMR.sharedMesh == null))
		{
			for (int i = 0; i < _emotionSMR.sharedMesh.blendShapeCount; i++)
			{
				_emotionSMR.SetBlendShapeWeight(i, 0f);
			}
			if (_animationComponent != null)
			{
				_animationComponent.ClearEmotion();
			}
		}
	}

	public void ChangeDefaultActionName(string actionName)
	{
		DefaultActionNameNow = actionName;
	}

	public void ResetDefaultActionName()
	{
		if (_animationComponent != null)
		{
			if (!animUnloadable && _animationComponent.AnimationClips != null && _animationComponent.AnimationClips.Length != 0 && _animationComponent.AnimationClips[0] != null)
			{
				DefaultActionNameNow = defaultActionName;
			}
			if (animUnloadable && DictUnloadableAnim.Count > 0)
			{
				DefaultActionNameNow = defaultActionName;
			}
		}
	}

	public void PlayStageAction(string actionName)
	{
		if (!StagePlayed)
		{
			if (!string.IsNullOrEmpty(actionName))
			{
				PlayAnimation(actionName);
				PlayDefault(queued: true, 0.3f);
				StagePlayed = true;
			}
			else if (!string.IsNullOrEmpty(DefaultActionNameNow))
			{
				PlayDefault(queued: false, 0f);
			}
		}
	}

	public void PlayDefault(bool queued, float fadeLength)
	{
		if (!string.IsNullOrEmpty(DefaultActionNameNow))
		{
			if (queued)
			{
				PlayAnimationQueue(DefaultActionNameNow, loop: true, fadeLength);
			}
			else
			{
				PlayAnimation(DefaultActionNameNow, loop: true, fadeLength);
			}
		}
	}

	public bool InAction(string animationName)
	{
		if (_animationComponent != null)
		{
			return _animationComponent.InAction(animationName);
		}
		return false;
	}

	public void PauseNowAction(bool in_pause)
	{
		if (!(_animationComponent == null))
		{
			_animationComponent.Paused = in_pause;
		}
	}

	public void SetAvatarMask(AnimationLayer layer, AvatarMask mask)
	{
		if (!(_animationComponent == null))
		{
			_animationComponent.Layers.get_Item((int)layer).SetMask(mask);
		}
	}

	public void SetWeight(AnimationLayer layer, float value)
	{
		if (!(_animationComponent == null))
		{
			_animationComponent.Layers.get_Item((int)layer).SetWeight(value);
		}
	}

	public bool PlayAnimationQueue(string animationName, bool loop = false, float fadeLength = 0f, float startTime = 0f, AnimationLayer layer = AnimationLayer.BaseLayer, bool clearQuene = false)
	{
		if (string.IsNullOrEmpty(animationName) || _animationComponent == null)
		{
			return false;
		}
		if (clearQuene)
		{
			ClearQueue((int)layer);
		}
		_animationComponent.PlayAnimationInQueue(animationName, loop, fadeLength, startTime, (int)layer);
		return true;
	}

	public AnimancerState PlayAnimation(string animationName, bool loop = false, float fadeLength = 0f, float startTime = 0f, AnimationLayer layer = AnimationLayer.BaseLayer, DCombater myCombater = null, bool clearQuene = true)
	{
		if (string.IsNullOrEmpty(animationName) || _animationComponent == null)
		{
			return null;
		}
		if (_bindModel != null)
		{
			_bindModel.PlayAnimation(animationName, loop, fadeLength, startTime, layer, myCombater, clearQuene);
		}
		_listTempEffectPlay.Clear();
		_listTempMatChange.Clear();
		for (int i = 0; i < _listNowAnimationEffect.Count; i++)
		{
			if (_listNowAnimationEffect.get_Item(i) != null)
			{
				_listNowAnimationEffect.get_Item(i).Term();
			}
		}
		_listNowAnimationEffect.Clear();
		_targetPosInRootMotion = null;
		_myRemoteSerial = 0u;
		_moveNotBlocked = true;
		if (myCombater != null && myCombater.BindChar != null && myCombater.HasBuffType(6))
		{
			for (int j = 0; j < actionAuxData.Length; j++)
			{
				if (actionAuxData[j] != null && actionAuxData[j].actionName == animationName && actionAuxData[j].rootMotion)
				{
					float num = 0f;
					if (actionAuxData[j].rootCurveZ != null && actionAuxData[j].rootCurveZ.keys != null && actionAuxData[j].rootCurveZ.keys.Length != 0)
					{
						num = actionAuxData[j].rootCurveZ.keys[actionAuxData[j].rootCurveZ.keys.Length - 1].value - actionAuxData[j].rootCurveZ.keys[0].value;
					}
					_myRemoteSerial = myCombater.BindChar.RemoteSerial;
					Vector3 normalized = (myCombater.BindChar.Rotation * Vector3.forward).normalized;
					_targetPosInRootMotion = myCombater.BindChar.Position + new Vector3(num * normalized.x, 0f, num * normalized.z);
					break;
				}
			}
		}
		if (animUnloadable && _dictUnloadableTimeline.ContainsKey(animationName) && !_dictTimeLineData.ContainsKey(animationName))
		{
			TimelineAsset timelineAsset = Singleton<AssetsManager>.Get().Load<TimelineAsset>(_dictUnloadableTimeline.get_Item(animationName));
			if (timelineAsset == null)
			{
				Debug.LogError("fail to load unloadable timeline: " + _dictUnloadableTimeline.get_Item(animationName));
				_dictUnloadableTimeline.Remove(animationName);
			}
			else
			{
				_dictTimeLineData.Add(animationName, timelineAsset);
			}
		}
		if (_dictTimeLineData.ContainsKey(animationName))
		{
			TimelineAsset timelineAsset2 = _dictTimeLineData.get_Item(animationName);
			for (int k = 0; k < timelineAsset2.outputTrackCount; k++)
			{
				TrackAsset outputTrack = timelineAsset2.GetOutputTrack(k);
				bool flag = false;
				foreach (TimelineClip clip in outputTrack.GetClips())
				{
					if (clip.animationClip != null && clip.animationClip.name == timelineAsset2.name)
					{
						_animationComponent.PlayAnimation(clip.animationClip, loop: false, fadeLength, startTime, clearQuene: true, 1);
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
			AnimancerState result = _animationComponent.PlayTimeLine(timelineAsset2, fadeLength);
			if (Singleton<ScenarioManager>.Get().NowPlayingScenarioName.IsNullOrEmpty())
			{
				PlayAnimationQueue(DefaultActionNameNow, loop: true, 0.3f);
			}
			for (int l = 0; l < timelineAsset2.outputTrackCount; l++)
			{
				TrackAsset outputTrack2 = timelineAsset2.GetOutputTrack(l);
				if (outputTrack2 is TLC_commonEffcetTrack)
				{
					foreach (TimelineClip clip2 in outputTrack2.GetClips())
					{
						TLC_commonEffectClip tLC_commonEffectClip = clip2.asset as TLC_commonEffectClip;
						if (tLC_commonEffectClip != null && tLC_commonEffectClip.EffectPrefab != null)
						{
							_listTempEffectPlay.Add(new tempEffectPlay
							{
								EffectPath = ActionEvent_bullet.EFF_SRC_PATH + tLC_commonEffectClip.EffectPrefab.name,
								BindPoint = tLC_commonEffectClip.BindPoint,
								InScene = tLC_commonEffectClip.InScene,
								PLayTimeLeft = clip2.start
							});
						}
					}
				}
				else
				{
					if (!(outputTrack2 is TLC_MaterialChangeTrack))
					{
						continue;
					}
					foreach (TimelineClip clip3 in outputTrack2.GetClips())
					{
						TLC_MaterialChange tLC_MaterialChange = clip3.asset as TLC_MaterialChange;
						if (tLC_MaterialChange != null && tLC_MaterialChange.MatModifier != null && !tLC_MaterialChange.MatModifier.IsNullOrEmpty())
						{
							_listTempMatChange.Add(new tempMatChange
							{
								MatModifier = tLC_MaterialChange.MatModifier,
								Duration = tLC_MaterialChange.Duration,
								PLayTimeLeft = clip3.start
							});
						}
					}
				}
			}
			return result;
		}
		return _animationComponent.PlayAnimation(animationName, loop, fadeLength, startTime, clearQuene, (int)layer);
	}

	public void ClearMatModifier()
	{
		for (int i = 0; i < _matModifierPool.Count; i++)
		{
			ModelMatModifier modifier = _matModifierPool.get_Item(i);
			RemoveMatModifier(modifier);
		}
	}

	public bool NowAnimationToEndPose()
	{
		if (_animationComponent == null)
		{
			return false;
		}
		return _animationComponent.TickPoseToLastFrame();
	}

	public AnimationClip GetNowPlayingActionClip()
	{
		if (_animationComponent == null)
		{
			return null;
		}
		return _animationComponent.GetAnimationClip(_animationComponent.GetCurrentAnimationName(0));
	}

	public float GetNowPlayingActionTime()
	{
		if (_animationComponent == null)
		{
			return 0f;
		}
		return _animationComponent.GetNowPlayingActionTime();
	}

	public void ClearQueue(int layer = 0)
	{
		if (!(_animationComponent == null))
		{
			_animationComponent.ClearQueue(layer);
		}
	}

	public void StopAnimation(AnimationLayer layer)
	{
		if (!(_animationComponent == null))
		{
			_animationComponent.Layers.get_Item((int)layer).Stop();
		}
	}

	public void ChangeActionMotionRatio(Vector3 ratio, float duration)
	{
		if (!(_animationComponent == null))
		{
			_animationComponent.SetRootMotionScale(ratio, duration);
		}
	}

	public bool InDefaultAction()
	{
		if (!string.IsNullOrEmpty(DefaultActionNameNow))
		{
			return InAction(DefaultActionNameNow);
		}
		return false;
	}

	public bool IsNowAnimationUsingRootMotion()
	{
		if (_animationComponent == null)
		{
			return false;
		}
		string currentAnimationName = _animationComponent.GetCurrentAnimationName(0);
		return IsAnimationUsingRootMotion(currentAnimationName);
	}

	public bool IsAnimationUsingRootMotion(string in_animationName)
	{
		if (!in_animationName.IsNullOrEmpty())
		{
			for (int i = 0; i < actionAuxData.Length; i++)
			{
				if (actionAuxData[i].actionName == in_animationName)
				{
					return actionAuxData[i].rootMotion;
				}
			}
		}
		return false;
	}

	public bool InReadyAction()
	{
		return InAction(DefaultActionNameNow);
	}

	public void Shake(float time, float intensity)
	{
		_shakeTime = time;
		_shakeElapse = time;
		_shakeIntensity = intensity;
	}

	public void Show(bool show)
	{
		_show = show;
		for (int i = 0; i < _rendererContexts.Count; i++)
		{
			_rendererContexts.get_Item(i).renderer.enabled = _show;
		}
	}

	public void SetGoodVisualShow(bool in_good)
	{
		if (_goodLook == in_good)
		{
			return;
		}
		_goodLook = in_good;
		for (int i = 0; i < _rendererContexts.Count; i++)
		{
			RendererContext rendererContext = _rendererContexts.get_Item(i);
			if (rendererContext == null)
			{
				continue;
			}
			if (_goodLook)
			{
				rendererContext.renderer.AddRenderingLayerMask(RenderingLayerMask.Outline);
			}
			else
			{
				rendererContext.renderer.RemoveRenderingLayerMask(RenderingLayerMask.Outline);
			}
			for (int j = 0; j < rendererContext.matContexts.Count; j++)
			{
				MatContext matContext = rendererContext.matContexts.get_Item(j);
				if (matContext != null)
				{
					if (_goodLook)
					{
						matContext.mat.EnableKeyword("ENABLE_RIM");
					}
					else
					{
						matContext.mat.DisableKeyword("ENABLE_RIM");
					}
				}
			}
		}
	}

	public void ModelUpdate(float deltaTime, float deltaTime_ori)
	{
		_tmpList.Clear();
		Vector3 pos = _cachedTrans.position;
		Quaternion rot = _cachedTrans.rotation;
		KineticUpdate(deltaTime, ref pos, TotalSpeedRatio);
		ActionUpdate(deltaTime, deltaTime_ori, ref pos, ref rot, _tmpList);
		for (int i = 0; i < _tmpList.Count; i++)
		{
			EventReceive(_tmpList.get_Item(i));
		}
		if (_moveNotBlocked)
		{
			_moveNotBlocked = MoveExec(pos, _targetPosInRootMotion, _myRemoteSerial, rayCheck, useMonsterBarrier);
		}
		SwingBonesUpdate(deltaTime);
		ShakeUpdate(deltaTime_ori);
		UpdateMaterial(deltaTime);
		TryLookAt();
		for (int num = _listTempEffectPlay.Count - 1; num >= 0; num--)
		{
			_listTempEffectPlay.get_Item(num).PLayTimeLeft -= deltaTime;
			if (_listTempEffectPlay.get_Item(num).PLayTimeLeft <= 0.0)
			{
				CommonEffect commonEffect = PlayEffect(_listTempEffectPlay.get_Item(num).EffectPath, _listTempEffectPlay.get_Item(num).BindPoint, _listTempEffectPlay.get_Item(num).InScene);
				if (commonEffect != null)
				{
					_listNowAnimationEffect.Add(commonEffect);
				}
				_listTempEffectPlay.RemoveAt(num);
			}
		}
		for (int num2 = _listTempMatChange.Count - 1; num2 >= 0; num2--)
		{
			_listTempMatChange.get_Item(num2).PLayTimeLeft -= deltaTime;
			if (_listTempMatChange.get_Item(num2).PLayTimeLeft <= 0.0)
			{
				ModelMatModifier modelMatModifier = ModelMatModifier.Get(_listTempMatChange.get_Item(num2).MatModifier);
				if (modelMatModifier != null)
				{
					AddMatModifier(modelMatModifier, _listTempMatChange.get_Item(num2).Duration);
				}
				_listTempMatChange.RemoveAt(num2);
			}
		}
	}

	public void BindWeapon(string resPath)
	{
		Mesh mesh = Singleton<AssetsManager>.Get().Load<Mesh>(resPath + "(!mesh)");
		Material material = Singleton<AssetsManager>.Get().Load<Material>(resPath);
		if (!(mesh != null))
		{
			return;
		}
		SkinnedMeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
		if (componentsInChildren == null)
		{
			return;
		}
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].sharedMesh.name.Contains("Weapon"))
			{
				componentsInChildren[i].material = material;
				componentsInChildren[i].sharedMesh = mesh;
				break;
			}
		}
	}

	public void LookAtEnemy(Character observer, Transform target)
	{
		if (observer != null && observer.Data.ID == 6201 && _cl == null)
		{
			_cl = gameObject.AddComponent<CombaterLookAt>();
		}
		_cl?.LookAt(target);
	}

	private void TryLookAt()
	{
		if (!(_cl == null) && !(_cl.Part == null) && !(_cl.Target == null))
		{
			if (!InDefaultAction())
			{
				_delta = 0f;
				return;
			}
			_angle = Vector3.SignedAngle(transform.forward, _cl.Target.position - transform.position, transform.up);
			_delta = Mathf.SmoothDamp(_delta, _angle, ref _vel, 0.3f);
			_cl.Part.localEulerAngles += new Vector3(0f - _delta, 0f, 0f);
		}
	}

	protected override void Awake()
	{
		base.Awake();
		if (appearance == null)
		{
			appearance = _cachedTrans.GetChild(0);
		}
		_originAppearancePos = appearance.localPosition;
		Collider[] componentsInChildren = gameObject.GetComponentsInChildren<Collider>();
		List<Collider> list = new List<Collider>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (!(componentsInChildren[i] is CharacterController))
			{
				list.Add(componentsInChildren[i]);
				if (componentsInChildren[i].gameObject == gameObject)
				{
					_bodyCollider = componentsInChildren[i];
				}
			}
		}
		_hitBodies = list.ToArray();
		if (!bindModelName.IsNullOrEmpty() && _bindModel == null)
		{
			_bindModel = MonoSingleton<ModelMgr>.Get().GetModel(bindModelName, ModelType.Show, playStage: false);
			if (_bindModel != null)
			{
				Transform transform = this[EnumEffectBindPoint.v_root.ToString()];
				if (transform == null)
				{
					Singleton<SignalManager>.Get().Find<Signal_ModelDestroy>()?.Invoke(_bindModel);
					UnityEngine.Object.Destroy(_bindModel);
					_bindModel = null;
				}
				else
				{
					_bindModel.transform.parent = transform;
					_bindModel.transform.localPosition = Vector3.zero;
					_bindModel.transform.localRotation = Quaternion.identity;
				}
			}
		}
		InitAnimation();
		InitRenderers();
		InitTimeLine();
		InitUnloadable();
		ResetModel();
		initActionBlend();
		Singleton<SignalManager>.Get().Find<Signal_ModelCreate>()?.Invoke(this);
		_cl = gameObject.GetComponent<CombaterLookAt>();
		_disableModelShake = false;
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectDestroyOnTimeEnd>(callback_EffectDestroy);
	}

	protected override void Update()
	{
		ModelUpdate(Time.deltaTime, Time.deltaTime);
	}

	protected override void PlayRunAction()
	{
		if (!string.IsNullOrEmpty(run) && !InAction(run))
		{
			PlayAnimation(run, loop: true);
		}
	}

	protected override void PlayWalkAction()
	{
		if (!string.IsNullOrEmpty(walk) && !InAction(walk))
		{
			PlayAnimation(walk, loop: true);
		}
	}

	protected override void PlayStopAction()
	{
		if (InAction(run))
		{
			if (!string.IsNullOrEmpty(RunStopAction))
			{
				PlayAnimation(RunStopAction);
				PlayAnimationQueue(DefaultActionNameNow, loop: true);
			}
			else
			{
				PlayAnimation(DefaultActionNameNow, loop: true);
			}
		}
		else if (InAction(walk))
		{
			if (!string.IsNullOrEmpty(WalkStopAction))
			{
				PlayAnimation(WalkStopAction);
				PlayAnimationQueue(DefaultActionNameNow, loop: true);
			}
			else
			{
				PlayAnimation(DefaultActionNameNow, loop: true);
			}
		}
		else
		{
			PlayAnimation(DefaultActionNameNow, loop: true);
		}
	}

	private void OnEnable()
	{
		Singleton<SignalManager>.Get().Find<Signal_ModelEnable>()?.Invoke(this);
	}

	private void OnDisable()
	{
		Singleton<SignalManager>.Get().Find<Signal_ModelDisable>()?.Invoke(this);
		ResetEmotionBlendShapeToZero();
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EffectDestroyOnTimeEnd>(callback_EffectDestroy);
		Singleton<SignalManager>.Get().Find<Signal_ModelDestroy>()?.Invoke(this);
		if (_bindModel != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_ModelDestroy>()?.Invoke(_bindModel);
			UnityEngine.Object.Destroy(_bindModel);
			_bindModel = null;
		}
	}

	private void OnDrawGizmos()
	{
	}

	private void SwingBonesUpdate(float deltaTime)
	{
		if (EnableSwingBones)
		{
			for (int i = 0; i < _swingBones.Count; i++)
			{
				_swingBones.get_Item(i).Update(deltaTime);
			}
		}
	}

	private void ShakeUpdate(float deltaTime)
	{
		if (!_disableModelShake && _shakeElapse > 0f)
		{
			_shakeIntensity = 0f - _shakeIntensity;
			_shakeElapse -= deltaTime;
			Vector3 vector = Vector3.zero;
			if (_shakeElapse > 0f)
			{
				vector = new Vector3(1f, 0f, 0f) * (_shakeIntensity * _shakeElapse / _shakeTime);
			}
			appearance.localPosition = _originAppearancePos + vector;
		}
	}

	private void UpdateMaterial(float deltaTime)
	{
		if (_matModifierPool.Count > 0)
		{
			_mmTempPool.Clear();
			for (int i = 0; i < _matModifierPool.Count; i++)
			{
				_mmTempPool.Add(_matModifierPool.get_Item(i));
			}
			for (int j = 0; j < _mmTempPool.Count; j++)
			{
				ModelMatModifier modelMatModifier = _mmTempPool.get_Item(j);
				modelMatModifier.Tick(deltaTime);
				if (modelMatModifier.LifeTime <= 0f)
				{
					RemoveMatModifier(modelMatModifier);
				}
			}
		}
		for (int k = 0; k < _rendererContexts.Count; k++)
		{
			foreach (MatContext item in _rendererContexts.get_Item(k))
			{
				if (item.mat.HasFloat("_DissolvePosY"))
				{
					Transform transform = this["v_body"];
					item.mat.SetFloat("_DissolvePosY", transform.position.y);
				}
			}
		}
	}

	private void InitRenderers()
	{
		_listCharShaderMaterial.Clear();
		_rendererContexts.Clear();
		_listNodeNeedChangelayer.Clear();
		_listNodeRender.Clear();
		Collider[] componentsInChildren = gameObject.GetComponentsInChildren<Collider>(includeInactive: true);
		if (componentsInChildren != null)
		{
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (!_listNodeNeedChangelayer.Contains(componentsInChildren[i].gameObject))
				{
					_listNodeNeedChangelayer.Add(componentsInChildren[i].gameObject);
				}
			}
		}
		Renderer[] componentsInChildren2 = appearance.GetComponentsInChildren<Renderer>();
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			if (componentsInChildren2[j] is ParticleSystemRenderer)
			{
				continue;
			}
			Material[] materials = componentsInChildren2[j].materials;
			List<MatContext> list = new List<MatContext>();
			for (int k = 0; k < materials.Length; k++)
			{
				MatContext item = new MatContext
				{
					mat = materials[k]
				};
				list.Add(item);
			}
			RendererContext rendererContext = new RendererContext
			{
				renderer = componentsInChildren2[j],
				matContexts = list,
				DefaultMat = componentsInChildren2[j].material
			};
			rendererContext.renderer.enabled = true;
			rendererContext.renderer.receiveShadows = false;
			rendererContext.renderer.renderingLayerMask |= 3u;
			SkinnedMeshRenderer skinnedMeshRenderer = rendererContext.renderer as SkinnedMeshRenderer;
			if (skinnedMeshRenderer != null)
			{
				skinnedMeshRenderer.updateWhenOffscreen = false;
				if (CC != null)
				{
					skinnedMeshRenderer.localBounds = new Bounds(CC.center, new Vector3(CC.radius * 2f, Mathf.Max(CC.height, skinnedMeshRenderer.localBounds.size.y), CC.radius * 2f));
				}
				if (skinnedMeshRenderer.sharedMesh != null && skinnedMeshRenderer.sharedMesh.blendShapeCount != 0)
				{
					_emotionSMR = skinnedMeshRenderer;
				}
				Material[] materials2 = skinnedMeshRenderer.materials;
				if (materials2 != null)
				{
					for (int l = 0; l < materials2.Length; l++)
					{
						if (materials2[l] != null && materials2[l].shader == GLMisc.CharShader)
						{
							_listCharShaderMaterial.Add(materials2[l]);
						}
					}
				}
			}
			if (rendererContext.renderer.name.Length > 0 && rendererContext.renderer.name.get_Chars(0) == '!')
			{
				rendererContext.lowModel = true;
				rendererContext.renderer.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
				_hasLowModel = true;
			}
			_rendererContexts.Add(rendererContext);
			if (!_listNodeNeedChangelayer.Contains(rendererContext.renderer.gameObject))
			{
				_listNodeNeedChangelayer.Add(rendererContext.renderer.gameObject);
			}
			if (!_listNodeRender.Contains(rendererContext.renderer.gameObject))
			{
				_listNodeRender.Add(rendererContext.renderer.gameObject);
			}
		}
	}

	private void InitTimeLine()
	{
		_dictTimeLineData.Clear();
		if (timeLineData == null)
		{
			return;
		}
		for (int i = 0; i < timeLineData.Length; i++)
		{
			TimelineAsset timelineAsset = timeLineData[i];
			if (!(timelineAsset == null))
			{
				string key = timelineAsset.name;
				if (!_dictTimeLineData.ContainsKey(key))
				{
					_dictTimeLineData.Add(key, timelineAsset);
				}
			}
		}
	}

	private void InitUnloadable()
	{
		DictUnloadableAnim.Clear();
		_dictUnloadableTimeline.Clear();
		if (!animUnloadable)
		{
			return;
		}
		if (arrUnloadableAnimPath != null)
		{
			for (int i = 0; i < arrUnloadableAnimPath.Length; i++)
			{
				string in_str = arrUnloadableAnimPath[i];
				if (!in_str.IsNullOrEmpty())
				{
					List<string> list = in_str.ParseCommonStrFromStr_cache('|');
					if (list.Count == 2 && !list.get_Item(0).IsNullOrEmpty() && !list.get_Item(1).IsNullOrEmpty() && !DictUnloadableAnim.ContainsKey(list.get_Item(0)))
					{
						DictUnloadableAnim.Add(list.get_Item(0), list.get_Item(1));
					}
				}
			}
		}
		if (arrUnloadableTimelinePath == null)
		{
			return;
		}
		for (int j = 0; j < arrUnloadableTimelinePath.Length; j++)
		{
			string in_str2 = arrUnloadableTimelinePath[j];
			if (!in_str2.IsNullOrEmpty())
			{
				List<string> list2 = in_str2.ParseCommonStrFromStr_cache('|');
				if (list2.Count == 2 && !list2.get_Item(0).IsNullOrEmpty() && !list2.get_Item(1).IsNullOrEmpty() && !_dictUnloadableTimeline.ContainsKey(list2.get_Item(0)))
				{
					_dictUnloadableTimeline.Add(list2.get_Item(0), list2.get_Item(1));
				}
			}
		}
	}

	private void ActionUpdate(float deltaTime, float deltaTime_ori, ref Vector3 pos, ref Quaternion rot, List<AnimationEvent> out_event)
	{
		if (_animationComponent != null)
		{
			Vector3 posOri = pos;
			_animationComponent.Tick(deltaTime, deltaTime_ori, out_event);
			if (EnableRootMotion)
			{
				_animationComponent.ExecRootMotion(ref pos, ref rot, TotalSpeedRatio);
			}
			Vector3? destRot = null;
			_animationComponent.ExecForceMove(deltaTime, posOri, ref pos, TotalSpeedRatio, ref destRot);
			if (destRot.HasValue)
			{
				Spin(Quaternion.LookRotation(destRot.Value), int.MaxValue);
			}
		}
	}

	private void InitAnimation()
	{
		_animationComponent = appearance.GetComponent<AnimationComponent>();
		if (_animationComponent != null)
		{
			_animationComponent.Bind(this);
			for (int i = 1; i < 2; i++)
			{
				_animationComponent.Layers.get_Item(i).SetMask(null);
			}
		}
	}

	private void callback_EffectDestroy(CommonEffect in_effect)
	{
		if (in_effect != null && _listNowAnimationEffect.Contains(in_effect))
		{
			_listNowAnimationEffect.Remove(in_effect);
		}
	}

	private void initActionBlend()
	{
		_dictActionBlend.Clear();
		_dictActionIndex.Clear();
		if (_animationComponent != null && _animationComponent.AnimationClips != null)
		{
			if (!animUnloadable)
			{
				for (int i = 0; i < _animationComponent.AnimationClips.Length; i++)
				{
					if (_animationComponent.AnimationClips[i] != null && !_animationComponent.AnimationClips[i].name.IsNullOrEmpty() && !_dictActionIndex.ContainsKey(_animationComponent.AnimationClips[i].name))
					{
						_dictActionIndex.Add(_animationComponent.AnimationClips[i].name, i);
					}
				}
			}
			else if (arrUnloadableAnimPath != null)
			{
				for (int j = 0; j < arrUnloadableAnimPath.Length; j++)
				{
					string in_str = arrUnloadableAnimPath[j];
					if (!in_str.IsNullOrEmpty())
					{
						List<string> list = in_str.ParseCommonStrFromStr_cache('|');
						if (list.Count == 2 && !list.get_Item(0).IsNullOrEmpty() && !list.get_Item(1).IsNullOrEmpty() && !_dictActionIndex.ContainsKey(list.get_Item(0)))
						{
							_dictActionIndex.Add(list.get_Item(0), j);
						}
					}
				}
			}
		}
		for (int k = 0; k < ActionBlendData.Length; k++)
		{
			CharacterActionBlendData characterActionBlendData = ActionBlendData[k];
			if (characterActionBlendData != null && !characterActionBlendData.actionFrom.IsNullOrEmpty() && !characterActionBlendData.actionTo.IsNullOrEmpty() && characterActionBlendData.blendCurve != null && !(characterActionBlendData.actionFrom == characterActionBlendData.actionTo) && characterActionBlendData.blendCurve.length != 0 && !(characterActionBlendData.blendCurve.keys[characterActionBlendData.blendCurve.length - 1].time <= 0f) && _dictActionIndex.ContainsKey(characterActionBlendData.actionFrom) && _dictActionIndex.ContainsKey(characterActionBlendData.actionTo))
			{
				int key = _dictActionIndex.get_Item(characterActionBlendData.actionFrom) * _ACTION_BLEND_INTRTVAL + _dictActionIndex.get_Item(characterActionBlendData.actionTo);
				if (!_dictActionBlend.ContainsKey(key))
				{
					_dictActionBlend.Add(key, characterActionBlendData);
				}
			}
		}
	}

	public bool AddActionBlend(ActionEvent_animBlend in_animBlend)
	{
		if (in_animBlend != null && !in_animBlend.AnimFrom.IsNullOrEmpty() && !in_animBlend.AnimTo.IsNullOrEmpty() && in_animBlend.BlendCurve != null && in_animBlend.AnimFrom != in_animBlend.AnimTo && in_animBlend.BlendCurve.length > 0 && in_animBlend.BlendCurve.keys[in_animBlend.BlendCurve.length - 1].time > 0f && _dictActionIndex.ContainsKey(in_animBlend.AnimFrom) && _dictActionIndex.ContainsKey(in_animBlend.AnimTo))
		{
			int key = _dictActionIndex.get_Item(in_animBlend.AnimFrom) * _ACTION_BLEND_INTRTVAL + _dictActionIndex.get_Item(in_animBlend.AnimTo);
			if (!_dictActionBlend.ContainsKey(key))
			{
				CharacterActionBlendData value = new CharacterActionBlendData
				{
					actionFrom = in_animBlend.AnimFrom,
					actionTo = in_animBlend.AnimTo,
					blendCurve = in_animBlend.BlendCurve
				};
				_dictActionBlend.Add(key, value);
				return true;
			}
		}
		return false;
	}

	public void RemoveActionBlend(ActionEvent_animBlend in_animBlend)
	{
		if (in_animBlend != null && !in_animBlend.AnimFrom.IsNullOrEmpty() && !in_animBlend.AnimTo.IsNullOrEmpty() && in_animBlend.AnimFrom != in_animBlend.AnimTo && _dictActionIndex.ContainsKey(in_animBlend.AnimFrom) && _dictActionIndex.ContainsKey(in_animBlend.AnimTo))
		{
			int key = _dictActionIndex.get_Item(in_animBlend.AnimFrom) * _ACTION_BLEND_INTRTVAL + _dictActionIndex.get_Item(in_animBlend.AnimTo);
			if (_dictActionBlend.ContainsKey(key))
			{
				_dictActionBlend.Remove(key);
			}
		}
	}

	public CharacterActionBlendData GetActionBlend(string in_from, string in_to)
	{
		if (!in_from.IsNullOrEmpty() && !in_to.IsNullOrEmpty() && _dictActionIndex.ContainsKey(in_from) && _dictActionIndex.ContainsKey(in_to))
		{
			int key = _dictActionIndex.get_Item(in_from) * _ACTION_BLEND_INTRTVAL + _dictActionIndex.get_Item(in_to);
			if (_dictActionBlend.ContainsKey(key))
			{
				return _dictActionBlend.get_Item(key);
			}
		}
		return null;
	}
}

using System.Collections.Generic;
using Framework.Helper;
using Framework.Resource;
using GameLogic.Helper;
using UnityEngine;

[CreateAssetMenu(menuName = "VR/Create Mat Modifier")]
public class ModelMatModifier : ScriptableObject, ISerializationCallbackReceiver
{
	public enum Phase
	{
		Init,
		Running,
		Term
	}

	public string shaderFilter;

	public string matFilter;

	public int priority;

	public float time;

	[SerializeField]
	private List<string> _jsonProperties = new List<string>();

	private bool _started;

	private bool _finished;

	private float _tickedTime;

	private List<Material> _bindMats = new List<Material>();

	private List<Renderer> _bindRenderers = new List<Renderer>();

	private List<string> _shaderNames;

	private List<string> _matNames;

	protected CommonModel _model;

	private static Dictionary<string, ModelMatModifier> _matModifierCache = new Dictionary<string, ModelMatModifier>();

	public string AssetName { get; set; }

	public float LifeTime { get; set; }

	public List<MaterialValueBase> PropertyList { get; } = new List<MaterialValueBase>();

	public static Phase TickPhase { get; private set; }

	public static ModelMatModifier Get(string path)
	{
		if (!_matModifierCache.TryGetValue(path, out var value))
		{
			value = Singleton<AssetsManager>.Get().Load<ModelMatModifier>(path);
			if (value != null)
			{
				_matModifierCache.set_Item(path, value);
			}
		}
		if (value != null)
		{
			ModelMatModifier modelMatModifier = Object.Instantiate(value);
			modelMatModifier.AssetName = path;
			return modelMatModifier;
		}
		return null;
	}

	public void Bind(Material mat, Renderer renderer, CommonModel model)
	{
		if (!_bindMats.Contains(mat))
		{
			_bindMats.Add(mat);
		}
		if (!_bindRenderers.Contains(renderer))
		{
			_bindRenderers.Add(renderer);
		}
		_model = model;
	}

	public void Finish()
	{
		Term();
	}

	public void Tick(float deltaTime)
	{
		if (!_finished)
		{
			if (!_started)
			{
				Init();
				_started = true;
			}
			else if (time >= 0f && _tickedTime > time)
			{
				_finished = true;
			}
			else
			{
				Run();
			}
			_tickedTime += deltaTime;
		}
		LifeTime -= deltaTime;
	}

	public void OnAfterDeserialize()
	{
		PropertyList.Clear();
		foreach (string jsonProperty in _jsonProperties)
		{
			int num = jsonProperty.IndexOf('{');
			if (num != -1)
			{
				string text = jsonProperty.Substring(0, num);
				string json = jsonProperty.Substring(num);
				MaterialValueBase materialValueBase = null;
				if (text.Equals("Keyword"))
				{
					materialValueBase = new MaterialValueKeyword();
					JsonUtility.FromJsonOverwrite(json, materialValueBase);
				}
				if (text.Equals("RenderingLayer"))
				{
					materialValueBase = new MaterialValueRenderingLayer();
					JsonUtility.FromJsonOverwrite(json, materialValueBase);
				}
				if (text.Equals("Float"))
				{
					materialValueBase = new MaterialValueFloat();
					JsonUtility.FromJsonOverwrite(json, materialValueBase);
				}
				if (text.Equals("Float4"))
				{
					materialValueBase = new MaterialValueFloat4();
					JsonUtility.FromJsonOverwrite(json, materialValueBase);
				}
				else if (text.Equals("Color"))
				{
					materialValueBase = new MaterialValueColor();
					JsonUtility.FromJsonOverwrite(json, materialValueBase);
				}
				else if (text.Equals("ColorChannel"))
				{
					materialValueBase = new MaterialValueColorChannel();
					JsonUtility.FromJsonOverwrite(json, materialValueBase);
				}
				else if (text.Equals("KeywordCurve"))
				{
					materialValueBase = new MaterialValueKeywordCurve();
					JsonUtility.FromJsonOverwrite(json, materialValueBase);
				}
				else if (text.Equals("FloatCurve"))
				{
					materialValueBase = new MaterialValueFloatCurve();
					JsonUtility.FromJsonOverwrite(json, materialValueBase);
				}
				else if (text.Equals("ColorChannelCurve"))
				{
					materialValueBase = new MaterialValueColorChannelCurve();
					JsonUtility.FromJsonOverwrite(json, materialValueBase);
				}
				if (materialValueBase != null && !string.IsNullOrEmpty(materialValueBase.propertyName))
				{
					materialValueBase.Init();
					PropertyList.Add(materialValueBase);
				}
			}
		}
	}

	public void OnBeforeSerialize()
	{
		_jsonProperties.Clear();
		foreach (MaterialValueBase property in PropertyList)
		{
			_jsonProperties.Add(property.TypeName + JsonUtility.ToJson(property));
		}
	}

	private void Awake()
	{
		if (!string.IsNullOrEmpty(shaderFilter))
		{
			_shaderNames = shaderFilter.ParseCommonStrFromStr_cache();
		}
		if (!string.IsNullOrEmpty(matFilter))
		{
			_matNames = matFilter.ParseCommonStrFromStr_cache();
		}
	}

	private void OnDestroy()
	{
		_model = null;
	}

	protected virtual void Init()
	{
		TickPhase = Phase.Init;
		foreach (MaterialValueBase property in PropertyList)
		{
			if (property.TickForMaterial)
			{
				foreach (Material bindMat in _bindMats)
				{
					if (CheckFilter(bindMat))
					{
						property.Tick(bindMat, _tickedTime);
					}
				}
				continue;
			}
			foreach (Renderer bindRenderer in _bindRenderers)
			{
				property.Tick(bindRenderer, _tickedTime);
			}
		}
	}

	protected virtual void Term()
	{
		TickPhase = Phase.Term;
		foreach (MaterialValueBase property in PropertyList)
		{
			if (property.TickForMaterial)
			{
				foreach (Material bindMat in _bindMats)
				{
					if (CheckFilter(bindMat))
					{
						property.Tick(bindMat, _tickedTime);
					}
				}
				continue;
			}
			foreach (Renderer bindRenderer in _bindRenderers)
			{
				property.Tick(bindRenderer, _tickedTime);
			}
		}
	}

	protected virtual void Run()
	{
		TickPhase = Phase.Running;
		foreach (MaterialValueBase property in PropertyList)
		{
			if (property.TickForMaterial)
			{
				foreach (Material bindMat in _bindMats)
				{
					if (CheckFilter(bindMat))
					{
						property.Tick(bindMat, _tickedTime);
					}
				}
				continue;
			}
			foreach (Renderer bindRenderer in _bindRenderers)
			{
				property.Tick(bindRenderer, _tickedTime);
			}
		}
	}

	private bool CheckFilter(Material mat)
	{
		bool flag = _shaderNames == null || _shaderNames.Contains(mat.shader.name);
		if (flag && _matNames != null)
		{
			flag = false;
			string text = mat.name;
			foreach (string matName in _matNames)
			{
				if (text.Contains(matName))
				{
					flag = true;
					break;
				}
			}
		}
		return flag;
	}
}

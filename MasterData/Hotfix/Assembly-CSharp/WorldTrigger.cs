using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Resource;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.WorldModule;
using GameLogic.Helper;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class WorldTrigger : MonoBehaviour
{
	[Serializable]
	public class Param
	{
		public int[] intParams = new int[0];

		public float[] floatParams = new float[0];

		public string[] stringParams = new string[0];

		public AssetPath[] assetParams = new AssetPath[0];

		public GameObject[] goParams = new GameObject[0];

		public object[] miscParams = new object[0];

		public int GetInt(int index)
		{
			if (index >= intParams.Length)
			{
				return 0;
			}
			return intParams[index];
		}

		public float GetFloat(int index)
		{
			if (index >= floatParams.Length)
			{
				return 0f;
			}
			return floatParams[index];
		}

		public string GetString(int index)
		{
			if (index >= stringParams.Length)
			{
				return string.Empty;
			}
			return stringParams[index];
		}

		public void SetString(int index, string str)
		{
			if (index < stringParams.Length)
			{
				stringParams[index] = str;
			}
		}

		public AssetPath GetAssetPath(int index)
		{
			if (index >= assetParams.Length)
			{
				return null;
			}
			return assetParams[index];
		}

		public GameObject GetGameObject(int index)
		{
			if (index >= goParams.Length)
			{
				return null;
			}
			return goParams[index];
		}

		public void AddObject<T>(T item) where T : class
		{
			Misc.ArrayAdd(ref miscParams, item);
		}

		public T GetObject<T>(int index) where T : class
		{
			if (miscParams == null || index >= miscParams.Length)
			{
				return null;
			}
			return (T)miscParams[index];
		}
	}

	public string Desc = string.Empty;

	public GameObject[] observedObjects;

	public bool destroyAfterEntered;

	public bool allowOutsideTrigger;

	public int triggerID;

	public float delayTrigger;

	public string triggerEvent;

	public Param param;

	public CharacterTag triggerTag;

	public bool triggerTagCanBeOverride = true;

	public string alias;

	private Collider _col;

	private TriggerFunc _func;

	private readonly List<Character> _incomers = new List<Character>();

	private List<int> _initIntParam = new List<int>();

	private List<float> _initFloatParam = new List<float>();

	private List<string> _initStringParam = new List<string>();

	private List<AssetPath> _initAssetParam = new List<AssetPath>();

	private List<GameObject> _initGoParam = new List<GameObject>();

	private List<object> _initMiscParam = new List<object>();

	private List<Collider> _enterOther = new List<Collider>();

	private List<Collider> _exitOther = new List<Collider>();

	private int _initTag;

	private static bool _outerUpdate;

	private bool _inited;

	private bool? _isChildrenOfEffect;

	private static List<WorldTrigger> _worldTriggerPool = new List<WorldTrigger>();

	public Collider Col => _col;

	public static Action EnterOuterUpdate()
	{
		_outerUpdate = true;
		return OuterUpdateExec;
	}

	public static void ExitOuterUpdate()
	{
		_outerUpdate = false;
	}

	public void OuterUpdate()
	{
		for (int i = 0; i < _enterOther.Count; i++)
		{
			Collider other = _enterOther.get_Item(i);
			TriggerEnter(other);
		}
		_enterOther.Clear();
		_func?.Update();
		for (int j = 0; j < _exitOther.Count; j++)
		{
			Collider other2 = _exitOther.get_Item(j);
			TriggerExit(other2);
		}
		_exitOther.Clear();
	}

	public void InvokeTrigger(Character incomer, Collider other)
	{
		if (!allowOutsideTrigger)
		{
			return;
		}
		GameTimer.Create(delayTrigger, null, () =>
		{
			if (_func != null && _func.CharacterEnter(incomer, other))
			{
				if (observedObjects != null)
				{
					for (int i = 0; i < observedObjects.Length; i++)
					{
						if (observedObjects[i] != null)
						{
							observedObjects[i].SendMessage("Message_TriggerInvoke");
						}
					}
				}
				if (destroyAfterEntered)
				{
					UnityEngine.Object.Destroy(gameObject);
				}
				if (!_incomers.Contains(incomer))
				{
					_incomers.Add(incomer);
				}
			}
		});
	}

	public void ResetParam()
	{
		param.intParams = new int[_initIntParam.Count];
		for (int i = 0; i < _initIntParam.Count; i++)
		{
			param.intParams[i] = _initIntParam.get_Item(i);
		}
		param.floatParams = new float[_initFloatParam.Count];
		for (int j = 0; j < _initFloatParam.Count; j++)
		{
			param.floatParams[j] = _initFloatParam.get_Item(j);
		}
		param.stringParams = new string[_initStringParam.Count];
		for (int k = 0; k < _initStringParam.Count; k++)
		{
			param.stringParams[k] = _initStringParam.get_Item(k);
		}
		param.assetParams = new AssetPath[_initAssetParam.Count];
		for (int l = 0; l < _initAssetParam.Count; l++)
		{
			param.assetParams[l] = _initAssetParam.get_Item(l);
		}
		param.goParams = new GameObject[_initGoParam.Count];
		for (int m = 0; m < _initGoParam.Count; m++)
		{
			param.goParams[m] = _initGoParam.get_Item(m);
		}
		param.miscParams = new object[_initMiscParam.Count];
		for (int n = 0; n < _initMiscParam.Count; n++)
		{
			param.miscParams[n] = _initMiscParam.get_Item(n);
		}
		triggerTag.Value = _initTag;
	}

	private void Awake()
	{
		_col = GetComponent<Collider>();
		_col.isTrigger = true;
		if (triggerEvent == "Skill")
		{
			Rigidbody rigidbody = gameObject.GetComponent<Rigidbody>();
			if (rigidbody == null)
			{
				rigidbody = gameObject.AddComponent<Rigidbody>();
			}
			rigidbody.isKinematic = true;
			rigidbody.useGravity = false;
		}
		if (!_isChildrenOfEffect.HasValue)
		{
			_isChildrenOfEffect = transform.GetComponentInParent<CommonEffect>(includeInactive: true) != null;
		}
		if (_isChildrenOfEffect.Value)
		{
			initParam();
		}
	}

	private void Start()
	{
		if (!_isChildrenOfEffect.HasValue)
		{
			_isChildrenOfEffect = transform.GetComponentInParent<CommonEffect>(includeInactive: true) != null;
		}
		if (!_isChildrenOfEffect.Value)
		{
			initParam();
		}
	}

	private void initParam()
	{
		if (_inited)
		{
			return;
		}
		_inited = true;
		for (int i = 0; i < param.intParams.Length; i++)
		{
			_initIntParam.Add(param.intParams[i]);
		}
		for (int j = 0; j < param.floatParams.Length; j++)
		{
			_initFloatParam.Add(param.floatParams[j]);
		}
		for (int k = 0; k < param.stringParams.Length; k++)
		{
			_initStringParam.Add(param.stringParams[k]);
		}
		for (int l = 0; l < param.assetParams.Length; l++)
		{
			_initAssetParam.Add(param.assetParams[l]);
		}
		for (int m = 0; m < param.goParams.Length; m++)
		{
			_initGoParam.Add(param.goParams[m]);
		}
		for (int n = 0; n < param.miscParams.Length; n++)
		{
			_initMiscParam.Add(param.miscParams[n]);
		}
		_initTag = triggerTag.Value;
		if (_outerUpdate)
		{
			if (!_worldTriggerPool.Contains(this))
			{
				_worldTriggerPool.Add(this);
			}
			_enterOther.Clear();
			_exitOther.Clear();
		}
	}

	private void OnEnable()
	{
		_func = ObjectCache<TriggerFunc>.Get(triggerEvent);
		_func?.Init(this, param, _col);
	}

	private void OnDisable()
	{
		for (int num = _incomers.Count - 1; num >= 0; num--)
		{
			CharacterExit(_incomers.get_Item(num), null);
		}
		_incomers.Clear();
		if (_func != null)
		{
			_func.Dispose();
			ObjectCache<TriggerFunc>.Recycle(_func);
			_func = null;
		}
	}

	private void OnDestroy()
	{
		if (_worldTriggerPool.Contains(this))
		{
			_worldTriggerPool.Remove(this);
		}
	}

	private void Update()
	{
		if (!_outerUpdate)
		{
			_func?.Update();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (_outerUpdate && _worldTriggerPool.Contains(this))
		{
			_enterOther.Add(other);
		}
		else
		{
			TriggerEnter(other);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (_outerUpdate && _worldTriggerPool.Contains(this))
		{
			_exitOther.Add(other);
		}
		else
		{
			TriggerExit(other);
		}
	}

	private static void OuterUpdateExec()
	{
		for (int i = 0; i < _worldTriggerPool.Count; i++)
		{
			if (_worldTriggerPool.get_Item(i) == null)
			{
				Debug.LogError("WorldTriggerPool not clean");
			}
			else
			{
				_worldTriggerPool.get_Item(i).OuterUpdate();
			}
		}
	}

	private Character GetCharacter(Collider col)
	{
		if (!(col is CharacterController))
		{
			return col.GetComponentInParent<Character>();
		}
		return null;
	}

	public void TriggerEnter(Collider other)
	{
		if ((_func is TriggerFuncBuffField || _func is TriggerFuncForceField) && other != null && other.GetComponent<CommonEffect>() != null)
		{
			return;
		}
		Character incomer = GetCharacter(other);
		if (incomer != null)
		{
			if (_incomers.Contains(incomer) || !triggerTag.Check(incomer.Trait))
			{
				return;
			}
			if (!alias.IsNullOrEmpty())
			{
				GameData_Character data = incomer.Data;
				if (data == null || data.alias?.LineSpliteContain_and(alias) != true)
				{
					return;
				}
			}
			GameTimer.Create(delayTrigger, null, () =>
			{
				CharacterEnter(incomer, other);
			});
		}
		else
		{
			GameTimer.Create(delayTrigger, null, () =>
			{
				ColliderEnter(other);
			});
		}
	}

	public void TriggerExit(Collider other)
	{
		if ((_func is TriggerFuncBuffField || _func is TriggerFuncForceField) && other != null && other.GetComponent<CommonEffect>() != null)
		{
			return;
		}
		Character character = GetCharacter(other);
		if (character != null)
		{
			if (_incomers.Contains(character))
			{
				CharacterExit(character, other);
			}
		}
		else
		{
			ColliderExit(other);
		}
	}

	public void CharacterEnter(Character incomer, Collider other)
	{
		if (_func == null || !_func.CharacterEnter(incomer, other))
		{
			return;
		}
		if (observedObjects != null)
		{
			for (int i = 0; i < observedObjects.Length; i++)
			{
				if (observedObjects[i] != null)
				{
					observedObjects[i].SendMessage("Message_TriggerEnter", SendMessageOptions.DontRequireReceiver);
				}
				else
				{
					Debug.LogError($"Check trigger enter: null observer. index[{i}] name={gameObject.name}");
				}
			}
		}
		if (destroyAfterEntered)
		{
			UnityEngine.Object.Destroy(gameObject);
		}
		_incomers.Add(incomer);
	}

	public void CharacterExit(Character incomer, Collider other)
	{
		_func?.CharacterExit(incomer, other);
		if (observedObjects != null)
		{
			for (int i = 0; i < observedObjects.Length; i++)
			{
				if (observedObjects[i] != null)
				{
					observedObjects[i].SendMessage("Message_TriggerExit");
				}
				else
				{
					Debug.LogError($"Check trigger exit: null observer. index[{i}] name={gameObject.name}");
				}
			}
		}
		_incomers.Remove(incomer);
	}

	private void ColliderEnter(Collider other)
	{
		_func?.ColliderEnter(other);
	}

	private void ColliderExit(Collider other)
	{
		_func?.ColliderExit(other);
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

public class MapGridItemCtrl : IDarkAndLit
{
	private BlockUnitCtrl _cannotDestroyBlock;

	private List<BaseUnitModel> _unitSign = new List<BaseUnitModel>();

	private List<Renderer> _decorationsRenderers = new List<Renderer>();

	private Transform _parent;

	private Vector3 _worldPos;

	private List<Renderer> _renderers = new List<Renderer>();

	private List<Color> _colors = new List<Color>();

	private Dictionary<int, Color> _multiMaterialColorDic = new Dictionary<int, Color>();

	private bool _hasMultiMaterialRenderer;

	private StringBuilder _sb;

	private bool _isInFOW;

	public bool isDark;

	private float[] _tipsY = new float[3] { 0.3f, 0f, -0.3f };

	public GameObject gameObject { get; private set; }

	public MapGridItemData data { get; private set; }

	public GridVector gridPos { get; private set; }

	public float height { get; private set; }

	public float selfHeight { get; private set; }

	public BaseUnitModel curUnit => (_unitSign.Count != 0) ? _unitSign.get_Item(0) : null;

	public bool hasUnit
	{
		[CompilerGenerated]
		get
		{
			return _unitSign.Count > 0 && !_unitSign.get_Item(0).IsDead;
		}
	}

	public bool hasDeadUnit
	{
		[CompilerGenerated]
		get
		{
			return _unitSign.Count > 0 && _unitSign.get_Item(0).IsDead;
		}
	}

	public int unitsCount
	{
		[CompilerGenerated]
		get
		{
			return _unitSign.Count;
		}
	}

	public List<BaseUnitModel> unitSign
	{
		[CompilerGenerated]
		get
		{
			return _unitSign;
		}
	}

	public GameObject curNormalDecoration { get; private set; }

	public List<GameObject> extraDecorations { get; private set; } = new List<GameObject>();

	public Dictionary<int, GameObject> dicExtraDecorations { get; private set; } = new Dictionary<int, GameObject>();

	public BaseBuffContainer BuffContainer { get; private set; }

	public BlockUnitCtrl block
	{
		get
		{
			if (_cannotDestroyBlock != null)
			{
				return _cannotDestroyBlock;
			}
			if (hasUnit && curUnit.isBlock)
			{
				return (BlockUnitCtrl)UnitManager.Inst.GetUnitCtrl(curUnit.dynamicId);
			}
			return null;
		}
	}

	public MapGridItemCtrl(Transform parent, Vector3 worldPos, MapGridItemData itemData)
	{
		_parent = parent;
		_worldPos = worldPos;
		data = itemData;
		gridPos = itemData.pos;
		RefreshGrid();
		MapGridLayout.inst.RecordRenderer(gameObject.GetComponentsInChildren<Renderer>());
		BuffContainer = new BaseBuffContainer();
	}

	public bool IsOccupyByUnitIgnoreDead(BaseUnitCtrl unit)
	{
		if (unit == null)
		{
			return false;
		}
		if (_unitSign.Count > 0)
		{
			return _unitSign.get_Item(0) == unit.model;
		}
		return false;
	}

	public bool IsOccupyByUnit(BaseUnitCtrl unit)
	{
		if (unit == null)
		{
			return false;
		}
		return IsOccupyByUnit(unit.model);
	}

	public bool IsOccupyByUnit(BaseUnitModel unitModel)
	{
		if (!hasUnit)
		{
			return false;
		}
		return curUnit == unitModel;
	}

	public void RefreshGrid()
	{
		if (this.gameObject != null)
		{
			UnityEngine.Object.DestroyImmediate(this.gameObject);
		}
		string hotPath = data.hotPath;
		if (BaseBattleScene.inst != null && !BaseBattleScene.inst.useMapVillage)
		{
			string key = "grid_" + data.pos.x + "_" + data.pos.y;
			if (!MapGridLayout.inst.Record2GO.ContainsKey(key))
			{
				this.gameObject = UnityEngine.Object.Instantiate(WMResources.Load<GameObject>(hotPath));
				this.gameObject.transform.SetParent(_parent);
				this.gameObject.transform.position = MapGridLayout.inst.ToWorldPos(data.pos);
			}
			else
			{
				this.gameObject = MapGridLayout.inst.Record2GO.get_Item(key);
			}
		}
		else
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(WMResources.Load<GameObject>(hotPath));
			gameObject.transform.parent = _parent;
			gameObject.transform.localEulerAngles = new Vector3(0f, data.yRotate * 90, 0f);
			gameObject.transform.localScale = ((!data.isMirror) ? Vector3.one : new Vector3(-1f, 1f, 1f));
			gameObject.transform.position = _worldPos;
			gameObject.name = "grid_" + gridPos.x + "_" + gridPos.y;
			Vector3 localPosition = gameObject.transform.localPosition;
			gameObject.transform.localPosition = new Vector3(localPosition.x, data.yOffset + data.heightOffset, localPosition.z);
			this.gameObject = gameObject;
		}
		BoxCollider componentInChildren = this.gameObject.GetComponentInChildren<BoxCollider>();
		if (componentInChildren != null)
		{
			selfHeight = componentInChildren.size.y * componentInChildren.transform.localScale.y;
			height = selfHeight + data.yOffset + data.heightOffset;
			if (data.isMirror)
			{
				componentInChildren.size = new Vector3(-1f * componentInChildren.size.x, componentInChildren.size.y, componentInChildren.size.z);
			}
		}
		Renderer[] componentsInChildren = this.gameObject.GetComponentsInChildren<MeshRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			try
			{
				Renderer renderer = componentsInChildren[i];
				RecordColorForRenderer(renderer);
			}
			catch
			{
				Debug.LogError("材质球丢失!", componentsInChildren[i]);
			}
		}
		if (BattleEditScene.inst != null && !BattleEditScene.inst.isClickOnGrid)
		{
			componentInChildren.enabled = false;
		}
		if (!(BattleEditScene.inst == null))
		{
			return;
		}
		for (int j = 0; j < data.effectsGridMark.Count; j++)
		{
			if (string.IsNullOrEmpty(data.effectsGridMark.get_Item(j)))
			{
				continue;
			}
			GameObject gameObject2 = WMResources.Load<GameObject>("UIPrefabsInMap/SelectGrid/" + data.effectsGridMark.get_Item(j));
			if (gameObject2 == null)
			{
				Debug.LogError("加载失败:" + data.effectsGridMark.get_Item(j));
				continue;
			}
			GameObject gameObject3 = UnityEngine.Object.Instantiate(gameObject2);
			gameObject3.transform.SetParent(this.gameObject.transform);
			gameObject3.transform.localPosition = new Vector3(0f, height + 0.06f, 0f);
			BoxCollider componentInChildren2 = gameObject3.GetComponentInChildren<BoxCollider>();
			if ((bool)componentInChildren2)
			{
				componentInChildren2.enabled = false;
			}
		}
	}

	public void RegisterCannotDestroyBlock(BlockUnitCtrl block)
	{
		_cannotDestroyBlock = block;
	}

	public void UnRegisterCannotDestroyBlock()
	{
		_cannotDestroyBlock = null;
	}

	public void RegisterUnit(BaseUnitModel unit)
	{
		if (!unit.isCannotBeDestroyBlock)
		{
			if (EditorDebug.NeedShowLog())
			{
				LogState("【添加】记录战斗单位成功, dynamicId:", unit.dynamicId, "  old pos:", unit.pos.ToInt());
			}
			_unitSign.Add(unit);
		}
	}

	public void UnregisterUnit(BaseUnitModel unit)
	{
		if (unit.isCannotBeDestroyBlock || _unitSign.Count <= 0)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < _unitSign.Count; i++)
		{
			if (_unitSign.get_Item(i) == unit)
			{
				num = i;
				break;
			}
		}
		if (num > -1)
		{
			_unitSign.RemoveAt(num);
			if (BattleEventSystem.Inst != null)
			{
				OnlyUnitIdEvtParam onlyUnitIdEvtParam = new OnlyUnitIdEvtParam();
				onlyUnitIdEvtParam.dynamicId = unit.dynamicId;
				BattleEventSystem.Inst.DispatchEvent(90, onlyUnitIdEvtParam);
			}
			if (EditorDebug.NeedShowLog())
			{
				LogState("【移除】取消战斗单位记录成功,dynamicId:", unit.dynamicId, "  old pos:", unit.pos.ToInt());
			}
		}
	}

	public void LogState(params object[] log)
	{
		if (HotApp.inst.IsEditor)
		{
			if (_sb == null)
			{
				_sb = new StringBuilder();
			}
			_sb.Clear();
			for (int i = 0; i < log.Length; i++)
			{
				_sb.Append(log[i]);
			}
			LogStackManager.Log(gameObject, LogType.MapGridIten, _sb.ToString());
		}
	}

	public void RegisterNormalDecoration(GameObject decoration)
	{
		curNormalDecoration = decoration;
		Renderer componentInChildren = decoration.GetComponentInChildren<Renderer>();
		RecordColorForRenderer(componentInChildren);
	}

	public void UnregisterDecoration(GameObject decoration)
	{
		if (!(decoration == null))
		{
			Renderer componentInChildren = decoration.GetComponentInChildren<Renderer>();
			_renderers.Remove(componentInChildren);
		}
	}

	public void UnRegisterNormalDecoration()
	{
		curNormalDecoration = null;
	}

	public void RegisterExtraDecoration(int index, GameObject decoration)
	{
		extraDecorations.Add(decoration);
		dicExtraDecorations.set_Item(index, decoration);
		Renderer[] componentsInChildren = decoration.GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			_decorationsRenderers.Add(renderer);
			if (!(renderer.sharedMaterial == null))
			{
				RecordColorForRenderer(renderer);
			}
		}
	}

	public void Dark(MaterialPropertyBlock prop)
	{
		Color value = ((!_isInFOW) ? BattleMask.MASK_COLOR : BattleMask.FOW_DARK_COLOR);
		for (int i = 0; i < _renderers.Count; i++)
		{
			if (_colors.get_Item(i).a == 0f)
			{
				continue;
			}
			if (_hasMultiMaterialRenderer)
			{
				int j;
				for (j = i * 100; _multiMaterialColorDic.ContainsKey(j); j++)
				{
					prop.SetColor(ShaderPropertyToID._Color, value);
					_renderers.get_Item(i).SetPropertyBlock(prop, j % 100);
				}
				if (j == i * 100)
				{
					prop.SetColor(ShaderPropertyToID._Color, value);
					_renderers.get_Item(i).SetPropertyBlock(prop);
				}
			}
			else
			{
				prop.SetColor(ShaderPropertyToID._Color, value);
				_renderers.get_Item(i).SetPropertyBlock(prop);
			}
		}
		isDark = true;
	}

	public void Lit(MaterialPropertyBlock prop)
	{
		if (_isInFOW)
		{
			return;
		}
		for (int i = 0; i < _renderers.Count; i++)
		{
			Color value = _colors.get_Item(i);
			if (value.a == 0f)
			{
				continue;
			}
			if (_hasMultiMaterialRenderer)
			{
				int j;
				for (j = i * 100; _multiMaterialColorDic.ContainsKey(j); j++)
				{
					prop.SetColor(ShaderPropertyToID._Color, _multiMaterialColorDic.get_Item(j));
					_renderers.get_Item(i).SetPropertyBlock(prop, j % 100);
				}
				if (j == i * 100)
				{
					prop.SetColor(ShaderPropertyToID._Color, value);
					_renderers.get_Item(i).SetPropertyBlock(prop);
				}
			}
			else
			{
				prop.SetColor(ShaderPropertyToID._Color, value);
				_renderers.get_Item(i).SetPropertyBlock(prop);
			}
		}
		isDark = false;
	}

	private void RecordColorForRenderer(Renderer renderer)
	{
		int num = _renderers.IndexOf(renderer);
		if (renderer.sharedMaterial.HasProperty(ShaderPropertyToID._Color))
		{
			if (num == -1)
			{
				_renderers.Add(renderer);
				_colors.Add(renderer.sharedMaterial.color);
				if (renderer.sharedMaterials.Length <= 1)
				{
					return;
				}
				_hasMultiMaterialRenderer = true;
				int num2 = _renderers.IndexOf(renderer);
				for (int i = 0; i < renderer.sharedMaterials.Length; i++)
				{
					try
					{
						_multiMaterialColorDic.set_Item(num2 * 100 + i, renderer.sharedMaterials[i].color);
					}
					catch (Exception ex)
					{
						Debug.LogError(ex.ToString(), _renderers.get_Item(i));
					}
				}
			}
			else
			{
				_colors.set_Item(num, renderer.sharedMaterial.color);
			}
		}
		else if (num == -1)
		{
			_renderers.Add(renderer);
			_colors.Add(Color.white);
		}
		else
		{
			_colors.set_Item(num, Color.white);
		}
	}

	private void RemoveColorRecord(Renderer renderer)
	{
		int num = _renderers.IndexOf(renderer);
		if (num >= 0)
		{
			_renderers.RemoveAt(num);
			_colors.RemoveAt(num);
		}
	}

	public Color GetRendererOriColor(Renderer renderer)
	{
		int num = _renderers.IndexOf(renderer);
		if (num == -1)
		{
			return Color.white;
		}
		return _colors.get_Item(num);
	}

	public void ClearAndUpdateGridEffect(params string[] effectId)
	{
		data.effects.Clear();
		data.effects.AddRange(effectId);
	}

	public void OnDestroy()
	{
		BuffContainer.OnDestroy();
	}

	public static bool CheckIsAttackablePos(GridVector pos)
	{
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(pos);
		return CheckIsAttackablePos(byPos);
	}

	public static bool CheckIsAttackablePos(MapGridItemCtrl gridItemCtrl)
	{
		if (gridItemCtrl != null && gridItemCtrl.data.isAttackRange)
		{
			return true;
		}
		return false;
	}

	public GameObject CreateEffect(string effectName, float delayDestroy = -1f)
	{
		return CreateEffectInternal("Effect/RoleEffects/" + effectName, GameCamera.inst.transform.localEulerAngles.x, delayDestroy);
	}

	public GameObject CreateGridEffect(string effectName, float delayDestroy = -1f)
	{
		return CreateEffectInternal("Effect/RoleEffects/" + effectName, 0f, delayDestroy);
	}

	public GameObject CreatePrefabOnGrid(string hotPath)
	{
		GameObject gameObject = CreateEffectInternal(hotPath, 0f);
		if (data.slopeDir != SlopeDirection.None)
		{
			Shader shader = WMResources.Load<Shader>("Shaders/P05/FxCommon.shader");
			Renderer componentInChildren = gameObject.GetComponentInChildren<Renderer>();
			if (componentInChildren != null && shader != null)
			{
				Material material = componentInChildren.material;
				Material material2 = new Material(shader);
				material2.SetFloat("_BlendMode", 0f);
				material2.SetFloat("_ZTestMode", 8f);
				material2.SetTexture("_MainTex", material.GetTexture("_MainTex"));
				componentInChildren.material = material2;
			}
		}
		return gameObject;
	}

	private GameObject CreateEffectInternal(string hotPath, float angleX, float delayDestroy = -1f)
	{
		GameObject gameObject = Common.CreateObj<GameObject>(hotPath);
		gameObject.transform.SetParent(this.gameObject.transform.parent);
		Vector3 position = this.gameObject.transform.position;
		float num = height;
		gameObject.transform.localPosition = new Vector3(position.x, num + 0.01f, position.z);
		gameObject.transform.eulerAngles = new Vector3(angleX, 0f, 0f);
		if (delayDestroy > 0f)
		{
			UnityEngine.Object.Destroy(gameObject, delayDestroy);
		}
		return gameObject;
	}

	public void RefreshDxEffectOnBroken(BlockUnitModel block)
	{
		data.ClearEffect(clearDestroyEffects: false);
		if (block.dxEffectAfterBroken != null)
		{
			for (int i = 0; i < block.dxEffectAfterBroken.Count; i++)
			{
				string text = block.dxEffectAfterBroken.get_Item(i);
				int num = data.destroyEffects.IndexOf(text);
				if (num != -1)
				{
					data.AddEffect(text, data.destroyEffectsParams.get_Item(num));
				}
				else
				{
					data.AddEffect(text, string.Empty);
				}
			}
		}
		else
		{
			data.AddEffect(GridEffect.DX00, string.Empty);
			data.AddEffect(GridEffect.DX01, string.Empty);
			data.AddEffect(GridEffect.DX02, string.Empty);
			data.AddEffect(GridEffect.DX03, string.Empty);
		}
	}

	public void GridSkillStart(PerformData performData)
	{
		List<string> skills = data.GetSkills();
		for (int i = 0; i < skills.Count; i++)
		{
			string effect = skills.get_Item(i);
			if (!GridEffect.NeedPreTrigger(effect))
			{
				OnGridSkillStart(performData, effect);
			}
		}
	}

	public void GridPreSkillStart(PerformData performData)
	{
		List<string> skills = data.GetSkills();
		for (int i = 0; i < skills.Count; i++)
		{
			string effect = skills.get_Item(i);
			if (GridEffect.NeedPreTrigger(effect))
			{
				OnGridSkillStart(performData, effect);
			}
		}
	}

	private void OnGridSkillStart(PerformData performData, string effect)
	{
		if (effect == "DX58")
		{
			return;
		}
		string text = "Skill" + effect;
		Type type = Type.GetType(text);
		if (type == null)
		{
			Debug.LogError(text + "不存在!");
			return;
		}
		if (data.HasEffect(GridEffect.DX54))
		{
			int wZDId = data.GetWZDId();
			if (wZDId == -1 || (!MapCtrl.inst.mapData.WZDCanReGet(wZDId) && MapData.wzdServerRecord.Contains(wZDId)))
			{
				return;
			}
		}
		GridBaseSkillCtrl gridBaseSkillCtrl = Activator.CreateInstance(Type.GetType(text)) as GridBaseSkillCtrl;
		gridBaseSkillCtrl.Start(performData, gridPos, effect);
	}

	public void CannotDestroyBlockBroken()
	{
		if (!(block == null))
		{
			string extraEffect = block.blockModel.extraEffect;
			if (!string.IsNullOrEmpty(extraEffect))
			{
				MapGridLayout.inst.CreateEffectOnGrid(this, extraEffect);
			}
			block.view.OnDead();
		}
	}

	public void ChangeBlock(int newBlockId)
	{
		if (block != null)
		{
			block.blockView.OnDisappear();
		}
		WMTimer.Delay(0.5f, () =>
		{
			if (block != null)
			{
				ElementsClickFeedBack.inst.RemvoeBlock(block);
				UnitManager.Inst.Remove(block.model.dynamicId, needDestroy: true);
				RefreshDxEffectOnBroken(block.blockModel);
			}
			CreateBlock(newBlockId);
		});
	}

	public void CreateBlock(int blockId)
	{
		if (blockId == 0)
		{
			return;
		}
		BlockUnitStaticModel blockUnitStaticModel = new BlockUnitStaticModel(blockId);
		int unitDynamicId = UnitManager.CreateNewDynamicId();
		UnitInfo info = UnitInfo.CreateFromBlockUnit(blockUnitStaticModel, gridPos, unitDynamicId);
		MapPointBlockData mapPointBlockData = new MapPointBlockData();
		BlockUnitModel blockUnitModel = new BlockUnitModel(mapPointBlockData, unitDynamicId, info);
		blockUnitModel.SetMarkId(mapPointBlockData.markId);
		UnitManager.Inst.AddUnitModel(blockUnitModel);
		string battleModel = blockUnitStaticModel.battleModel;
		GameObject goUnit = Common.CreateObj<GameObject>(battleModel);
		if (goUnit.GetComponent<BoxCollider>() == null)
		{
			BoxCollider componentInChildren = goUnit.GetComponentInChildren<BoxCollider>();
			BoxCollider boxCollider = goUnit.AddComponent<BoxCollider>();
			if (componentInChildren != null)
			{
				boxCollider.size = componentInChildren.size;
				boxCollider.center = componentInChildren.center;
				UnityEngine.Object.Destroy(componentInChildren);
			}
		}
		BlockUnitCtrl blockUnitCtrl = goUnit.RequireHotComponent<BlockUnitCtrl>();
		blockUnitCtrl.Init(MapCtrl.inst.DynamicObjsAnchor, blockUnitModel);
		UnitManager.Inst.AddUnitCtrl(blockUnitCtrl);
		goUnit.SetActive(value: false);
		RegisterCannotDestroyBlock(blockUnitCtrl);
		ElementsClickFeedBack.inst.AddBlock(blockUnitCtrl);
		blockUnitCtrl.model.OnEnterBattle();
		blockUnitCtrl.view.OnEnterBattle(() =>
		{
			goUnit.SetActive(value: true);
		});
		data.ClearEffect(clearDestroyEffects: true);
		data.effects.AddRange(blockUnitStaticModel.elementData.effects);
		if (blockUnitStaticModel.elementData.effectsParamPreset != null)
		{
			data.effectsParams.AddRange(blockUnitStaticModel.elementData.effectsParamPreset);
		}
	}

	public void RefreshTips()
	{
		Transform transform = gameObject.transform.Find("TipsAnchor");
		if (transform == null)
		{
			transform = new GameObject("TipsAnchor").transform;
			transform.SetParent(gameObject.transform);
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.Euler(Vector3.zero);
			transform.localScale = Vector3.one;
		}
		LogicUtils.ClearAllOldContents(transform, true);
		int num = 0;
		if (data.enableForm)
		{
			AddTips(transform, "Form", Color.blue, _tipsY[num++]);
		}
		if (data.isOriginPos)
		{
			AddTips(transform, "Origin", Color.yellow, _tipsY[num++]);
		}
	}

	private void AddTips(Transform parent, string tips, Color color, float posY)
	{
		GameObject gameObject = LogicUtils.AddGameObjectChild(parent, "UIPrefabsScenes/BattleEditScene/BattleEditGridTips", -1, string.Empty);
		TextMesh component = gameObject.GetComponent<TextMesh>();
		component.transform.localPosition = new Vector3(0f, height + 0.1f, posY);
		component.transform.localRotation = Quaternion.Euler(new Vector3(90f, 0f, 0f));
		component.transform.localScale = Vector3.one;
		component.text = tips;
		component.color = color;
	}
}

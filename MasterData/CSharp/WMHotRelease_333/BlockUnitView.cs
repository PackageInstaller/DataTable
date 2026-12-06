using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockUnitView : BaseUnitView
{
	public BlockUnitCtrl blockCtrl;

	public BlockUnitModel blockModel;

	public Transform selectCenter;

	private Renderer[] _renders;

	private Dictionary<Renderer, Color> _originColMap = new Dictionary<Renderer, Color>();

	private Renderer[] _hideRenderersWhenDead;

	private Animator _blockAnimator;

	private bool _hasEffect;

	private GameObject _effectAnchor;

	private Dictionary<BlockDefine.EffectType, GameObject> _effectDic = new Dictionary<BlockDefine.EffectType, GameObject>();

	private GameObject _disappearEff;

	private WMTimer _delayShowStayEff;

	private string _modelPath;

	private List<Dictionary<string, object>> _record = new List<Dictionary<string, object>>();

	private bool _isDead;

	private Transform _finalModelTs;

	public override void Update()
	{
		if (blockModel.isRotateByCamera)
		{
			float x = GameCamera.inst.camera3D.transform.localEulerAngles.x;
			transform.localEulerAngles = new Vector3(x, 0f, 0f);
			_collider.transform.localEulerAngles = new Vector3(0f - x, 0f, 0f);
		}
	}

	public void Init(BlockUnitCtrl ctrl, BlockUnitModel model)
	{
		UndoCtrl.inst.Add(this);
		base.ctrl = ctrl;
		base.model = model;
		blockModel = model;
		blockCtrl = ctrl;
		_content = base.transform.Find("content");
		selectCenter = base.transform.Find("SelectCenter");
		if (selectCenter == null)
		{
			selectCenter = base.transform;
		}
		if (_content == null)
		{
			_content = base.transform;
		}
		base.transform.localEulerAngles = new Vector3(0f, model.yRotation, 0f);
		InitEffect();
		base.transform.localScale = ((!model.isMirror) ? Vector3.one : Define.LEFT_SCALE);
		InitUnitRenderer();
		_mpb = new MaterialPropertyBlock();
		_collider = gameObject.GetComponentInChildren<BoxCollider>();
		if (_collider == null)
		{
			_collider = gameObject.AddComponent<BoxCollider>();
		}
		Vector3 colliderSize = _collider.size;
		int x = Mathf.Max(1, Mathf.RoundToInt(Mathf.Abs(colliderSize.x)));
		int y = Mathf.Max(1, Mathf.RoundToInt(Mathf.Abs(colliderSize.z)));
		_size = new Vector2Int(x, y);
		blockModel.InitOccupyGrids(_size);
		ProcessBoxcollider(_collider, colliderSize);
		CalcBloodAnchorPos();
		_spineTs = gameObject.transform.Find("content/Spine");
		if (_spineTs != null)
		{
			_spineMesh = _spineTs.GetComponent<MeshRenderer>();
		}
		unitAnchors = new UnitAnchors(this, (!_spineTs) ? base.transform : _spineTs);
		_center = unitAnchors.GetAnchor("centre");
		if (_center == null)
		{
			_center = bloodAnchor;
		}
		CreateHeadAnchor();
		if (blockModel.isRotateByCamera)
		{
			base.SetUnitLayer(base.transform, LayerDefine.LayerUnit);
			Renderer componentInChildren = gameObject.GetComponentInChildren<Renderer>();
			if (componentInChildren != null)
			{
				Material material = componentInChildren.material;
				material.renderQueue = 2999;
			}
		}
		else if (!model.canClick)
		{
			SetUnitLayer(base.transform, LayerDefine.LayerMap);
		}
		else
		{
			SetUnitLayer(base.transform, LayerDefine.LayerUnit);
		}
		_animator = gameObject.GetComponentInChildren<Animator>();
		base.transform.position = MapCtrl.ToWorldPos(model.OriginPos);
		SetHeight();
		Vector3 position = base.transform.position;
		base.transform.position = new Vector3(position.x, position.y + 0.01f, position.z);
		base.transform.position += model.posOffset;
		_originContentPos = _content.localPosition;
		SetNormalMatParam();
		if (!model.needShowModeInBattle && BattleEditScene.inst == null)
		{
			Transform transform = base.transform.Find("base");
			if (transform != null)
			{
				transform.gameObject.SetActive(value: false);
			}
		}
		_modelPath = model.ResPath;
	}

	protected override void CalcBloodAnchorPos()
	{
		List<GridVector> gridsPosOffset = GridVectorHelper.GetGridsPosOffset(_collider, transform.localEulerAngles.y / 90f % 2f == 1f);
		bloodAnchor = transform.Find("content/BloodAnchor");
		if (bloodAnchor == null)
		{
			bloodAnchor = new GameObject("BloodAnchor").transform;
			bloodAnchor.parent = transform;
		}
		float x = gameObject.transform.localScale.x;
		if (gridsPosOffset.Count > 1)
		{
			RectInt rectBoundary = GridVectorHelper.GetRectBoundary(gridsPosOffset);
			bloodAnchor.localPosition = new Vector3(0.5f * (float)(rectBoundary.width - 1) / x, 0.1f, (-0.5f + (float)(1 - rectBoundary.height)) / x);
			RotateBloodAnchorForDecoration();
		}
		else
		{
			bloodAnchor.localPosition = new Vector3(0f, 0.1f, -0.5f / x);
			RotateBloodAnchorForDecoration();
		}
	}

	private void RotateBloodAnchorForDecoration()
	{
		float f = gameObject.transform.localEulerAngles.y / 180f * (float)Math.PI;
		float x = bloodAnchor.localPosition.x;
		float z = bloodAnchor.localPosition.z;
		float x2 = x * Mathf.Cos(f) - z * Mathf.Sin(f);
		float z2 = x * Mathf.Sin(f) + z * Mathf.Cos(f);
		bloodAnchor.localPosition = new Vector3(x2, 0.1f, z2);
	}

	protected override void CreateHeadAnchor()
	{
		_headAnchor = unitAnchors.GetAnchor("top head");
		if (_headAnchor == null)
		{
			_headAnchor = transform;
		}
	}

	protected override void InitUnitRenderer()
	{
		_spineRenderer = gameObject.GetComponentInChildren<Renderer>();
		_renders = gameObject.GetComponentsInChildren<Renderer>();
		_originColMap.Clear();
		for (int i = 0; i < _renders.Length; i++)
		{
			_originColMap.set_Item(_renders[i], GetRenderColor(_renders[i]));
		}
	}

	private Color GetRenderColor(Renderer renderer)
	{
		GridToningColor hotComponent = renderer.gameObject.GetHotComponent<GridToningColor>();
		if (hotComponent != null)
		{
			return hotComponent.GetToningColor();
		}
		Material sharedMaterial = renderer.sharedMaterial;
		if ((bool)sharedMaterial)
		{
			if (sharedMaterial.HasProperty(ShaderPropertyToID._Color))
			{
				return sharedMaterial.color;
			}
			if (sharedMaterial.HasProperty(ShaderPropertyToID._MainColor))
			{
				return sharedMaterial.GetColor(ShaderPropertyToID._MainColor);
			}
			if (sharedMaterial.HasProperty(ShaderPropertyToID._Tint))
			{
				return sharedMaterial.GetColor(ShaderPropertyToID._Tint);
			}
		}
		return Color.white;
	}

	protected override Transform GetSignAnchor()
	{
		if (blockModel.isRotateByCamera)
		{
			return _collider.transform;
		}
		return base.GetSignAnchor();
	}

	public override void OnEnterBattle(CallBackVoid onEnterFinished)
	{
		BeforeBlockShowParam eventParamData = BattleDataPool.Inst.GetEventParamData<BeforeBlockShowParam>();
		eventParamData.block = blockCtrl;
		BattleEventSystem.Inst.DispatchEvent(117, eventParamData);
		if (!eventParamData.needShow)
		{
			blockModel.OnMoveoutBattle();
			onEnterFinished?.Invoke();
		}
		else
		{
			BattleDataPool.Inst.ClearEventParamData(eventParamData);
			Show(onEnterFinished);
		}
	}

	public void Show(CallBackVoid onEnterFinished = null)
	{
		model.OnEnterBattle();
		if (!MapCtrl.inst.hasFOW)
		{
			ShowBirthEffect();
			ShowContent(showSpine: false, showAlwaysEffect: false);
			OnBlockEntryAnim();
		}
		else
		{
			CheckContentVisible();
		}
		WMTimer.Delay(0.01f, () =>
		{
			onEnterFinished?.Invoke();
		});
	}

	public override void HideContent()
	{
		base.HideContent();
		_content.transform.localPosition = Define.HIDE_POS;
	}

	public override void OnDead()
	{
		_isDead = true;
		StartCoroutine(Dead());
	}

	private IEnumerator Dead()
	{
		yield return 0;
		if (_collider != null)
		{
			_collider.enabled = false;
		}
		ElementsClickFeedBack.inst.RemvoeBlock(blockCtrl);
		model.SetDynamic(AttributeType.Hp, 0);
		OnBlockDead();
		UnitManager.Inst.Remove(model.dynamicId, needDestroy: false);
		DispathDeadFinishEvent();
	}

	public void DelayToDead(float delay)
	{
		WMTimer.Delay(delay, OnDead);
	}

	public void BlockBomb()
	{
		Renderer componentInChildren = base.transform.GetComponentInChildren<Renderer>();
		if (componentInChildren == null)
		{
			return;
		}
		GameObject oldBlock = componentInChildren.gameObject;
		Transform transform = base.transform.Find("effect/hit");
		if (transform != null)
		{
			GameObject gameObject = transform.gameObject;
			GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject);
			Transform transform2 = gameObject2.transform;
			transform2.SetParent(base.transform.parent);
			transform2.position = gameObject.transform.position;
			transform2.eulerAngles = gameObject.transform.eulerAngles;
			transform2.localScale = gameObject.transform.localScale;
			gameObject2.SetActive(value: false);
			gameObject2.SetActive(value: true);
			HotBehaviour.Destroy(gameObject2, 3f);
		}
		WMTimer.Delay(0.24f, () =>
		{
			for (int i = 0; i < blockModel.brokenDatas.Count; i++)
			{
				if (blockModel.brokenDatas.get_Item(i).CheckHp(model.Hp))
				{
					SwitchBlockRenderer(blockModel.brokenDatas.get_Item(i).modelPath, oldBlock);
					break;
				}
			}
		});
	}

	private void SwitchBlockRenderer(string modelPath, GameObject oldBlock)
	{
		if (!string.IsNullOrEmpty(_modelPath) && !string.IsNullOrEmpty(modelPath))
		{
			if (oldBlock != null)
			{
				HotBehaviour.Destroy(oldBlock);
			}
			Transform transform = Common.AddChild(base.transform, modelPath);
			transform.SetAsFirstSibling();
			if (_effectAnchor != null)
			{
				HotBehaviour.Destroy(_effectAnchor.gameObject);
			}
			Transform transform2 = transform.Find("effect");
			if (transform2 != null)
			{
				transform2.SetParent(base.transform);
			}
			BoxCollider componentInChildren = transform.GetComponentInChildren<BoxCollider>();
			if (componentInChildren != null)
			{
				HotBehaviour.Destroy(componentInChildren);
			}
			WMTimer.WaitForSeveralFrame(1, ReInitView);
			_modelPath = modelPath;
			return;
		}
		if (_hideRenderersWhenDead != null)
		{
			for (int i = 0; i < _hideRenderersWhenDead.Length; i++)
			{
				_hideRenderersWhenDead[i].enabled = true;
			}
		}
		base.transform.Find("base")?.gameObject.SetActive(value: true);
		if ((object)_disappearEff != null)
		{
			_disappearEff.SetActive(value: false);
		}
		_modelPath = modelPath;
	}

	private void ReInitView()
	{
		InitUnitRenderer();
		InitEffect();
	}

	private void OnBlockDead()
	{
		_modelPath = blockModel.finalPath;
		if (string.IsNullOrEmpty(blockModel.finalPath))
		{
			_hideRenderersWhenDead = gameObject.GetComponentsInChildren<Renderer>();
			for (int i = 0; i < _hideRenderersWhenDead.Length; i++)
			{
				_hideRenderersWhenDead[i].enabled = false;
			}
		}
		else
		{
			Renderer componentInChildren = transform.GetComponentInChildren<Renderer>();
			if (componentInChildren != null)
			{
				HotBehaviour.Destroy(componentInChildren.gameObject);
			}
			if (_effectAnchor != null)
			{
				HotBehaviour.Destroy(_effectAnchor.gameObject);
			}
			_finalModelTs = Common.AddChild(transform, blockModel.finalPath);
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(model.pos);
			byPos.RegisterNormalDecoration(_finalModelTs.gameObject);
		}
		Collider[] componentsInChildren = gameObject.GetComponentsInChildren<Collider>();
		for (int j = 0; j < componentsInChildren.Length; j++)
		{
			componentsInChildren[j].enabled = false;
		}
		if (_finalModelTs != null)
		{
			_finalModelTs.SetParent(transform.parent);
		}
	}

	public void OnBlockEntryAnim()
	{
		PlayBlockAnim("opening");
	}

	public void OnBlockTurnOn()
	{
		PlayBlockAnim("turn_on");
	}

	public void OnBlockTurnOff()
	{
		PlayBlockAnim("turn_off");
	}

	public void PlayBlockAnim(string anim)
	{
		_blockAnimator = gameObject.GetComponentInChildren<Animator>();
		if (_blockAnimator != null)
		{
			RuntimeAnimatorController runtimeAnimatorController = _blockAnimator.runtimeAnimatorController;
			AnimationClip[] animationClips = runtimeAnimatorController.animationClips;
			for (int i = 0; i < animationClips.Length; i++)
			{
				if (animationClips[i].name == anim)
				{
					if ((object)_blockAnimator != null)
					{
						_blockAnimator.Play(anim);
					}
					break;
				}
			}
		}
		transform.Find(anim)?.gameObject.SetActive(value: true);
	}

	protected override void SetUnitLayer(Transform ts, int layer)
	{
		ts.gameObject.layer = layer;
		if (blockModel.isRotateByCamera)
		{
			_collider.gameObject.layer = layer;
		}
	}

	protected override void ProcessBoxcollider(BoxCollider collider, Vector3 colliderSize)
	{
		Vector3 vector = collider.center;
		vector.y = 0f;
		collider.center = vector;
		colliderSize.y = 0.01f;
		collider.size = colliderSize;
	}

	public override GameObject ShowOneEffect(string effectName, float duration = 2f)
	{
		if (string.IsNullOrEmpty(effectName))
		{
			return null;
		}
		if (!MapCtrl.inst.IsGridVisible(model))
		{
			return null;
		}
		return RoleEffectPool.inst.ShowEffect(FaceTo.Right, model.ModelName, effectName, transform, duration, attackerRight: true, EffectDefine.EffectType.Other);
	}

	public void OnUnitForcesChange()
	{
		UnitForces unitForce = model.unitForce;
	}

	protected override GridVector GetViewCenterPos()
	{
		return model.pos;
	}

	private GameObject GetEffect(BlockDefine.EffectType effectType)
	{
		if (_effectDic.ContainsKey(effectType))
		{
			return _effectDic.get_Item(effectType);
		}
		Transform transform = base.transform.Find(BlockDefine.GetStringByEffectType(effectType));
		if (transform != null)
		{
			GameObject gameObject = transform.gameObject;
			gameObject.SetActive(value: false);
			_effectDic.Add(effectType, gameObject);
			return gameObject;
		}
		_effectDic.Add(effectType, null);
		return null;
	}

	private void InitEffect()
	{
		_effectAnchor = gameObject.FindChild("effect");
		_hasEffect = _effectAnchor != null;
		if (blockModel.needFocusEffectRotate && _effectAnchor != null)
		{
			_effectAnchor.transform.localEulerAngles = new Vector3(0f, 0f - blockModel.yRotation, 0f);
		}
		if (!_hasEffect)
		{
			return;
		}
		foreach (BlockDefine.EffectType value in Enum.GetValues(typeof(BlockDefine.EffectType)))
		{
			GetEffect(value);
		}
		_effectAnchor.SetActive(value: true);
	}

	private GameObject PlayEffect(BlockDefine.EffectType effectType, bool show)
	{
		if (!_hasEffect)
		{
			return null;
		}
		GameObject effect = GetEffect(effectType);
		if (effect != null)
		{
			effect.SetActive(show);
		}
		return effect;
	}

	public void PlayHighlightEffect(bool show)
	{
		PlayEffect(BlockDefine.EffectType.highlight, show);
	}

	public void PlayWarningEffect(bool show, bool isMonster)
	{
		Transform transform = base.transform.Find(BlockDefine.GetStringByEffectType(BlockDefine.EffectType.warning));
		if (!(transform != null))
		{
			return;
		}
		GameObject gameObject = transform.gameObject;
		gameObject.SetActive(show);
		if (show)
		{
			Transform transform2 = transform.Find("VFX_darkReadyCall");
			if (transform2 != null)
			{
				transform2.gameObject.SetActive(isMonster);
			}
			Transform transform3 = transform.Find("VFX_NPC_ReadyCall");
			if (transform3 != null)
			{
				transform3.gameObject.SetActive(!isMonster);
			}
		}
	}

	public void OnDisappear()
	{
		_disappearEff = PlayEffect(BlockDefine.EffectType.disappear, show: true);
		Transform transform = base.transform.Find("base");
		if (transform != null)
		{
			transform.gameObject.SetActive(value: false);
		}
	}

	public void PlayTouchEff()
	{
		PlayEffect(BlockDefine.EffectType.touch, show: true);
		WMTimer.Delay(2f, () =>
		{
			PlayEffect(BlockDefine.EffectType.touch, show: false);
		});
	}

	public void PlayLoopEff()
	{
		PlayEffect(BlockDefine.EffectType.loop, show: true);
	}

	public void StopLoopEff()
	{
		PlayEffect(BlockDefine.EffectType.loop, show: false);
	}

	public void PlayLoopEff(bool show)
	{
		WMTimer.Cancel(_delayShowStayEff);
		_delayShowStayEff = WMTimer.Delay(0.2f, () =>
		{
			if (show)
			{
				PlayLoopEff();
			}
			else
			{
				StopLoopEff();
			}
		});
	}

	public void PlayOnceEffect(float delayHide = 2f)
	{
		PlayEffect(BlockDefine.EffectType.trigger, show: true);
		WMTimer.Delay(delayHide, () =>
		{
			PlayEffect(BlockDefine.EffectType.trigger, show: false);
		});
	}

	public override void SetColor(UnitSpineColorType color, bool force)
	{
	}

	public override void SetFlashColor(Color startColor, Color endColor)
	{
	}

	public override void ShowOutline(Color outlineColor, float width = 0.98f)
	{
	}

	public override void HideOutline()
	{
	}

	public override void Lit(MaterialPropertyBlock prop)
	{
		SetRendersBlock(dark: false);
	}

	public override void Dark(MaterialPropertyBlock prop)
	{
		SetRendersBlock(dark: true);
	}

	private void SetRendersBlock(bool dark)
	{
		for (int i = 0; i < _renders.Length; i++)
		{
			SetOneRenderBlock(dark, _originColMap.get_Item(_renders[i]), _renders[i]);
		}
	}

	private void SetOneRenderBlock(bool dark, Color originColor, Renderer renderer)
	{
		if (dark)
		{
			Color value = originColor * 0.6f;
			value.a = 1f;
			_mpb.SetColor(ShaderPropertyToID._Color, value);
			_mpb.SetColor(ShaderPropertyToID._Tint, value);
			_mpb.SetColor(ShaderPropertyToID._MainColor, value);
		}
		else
		{
			_mpb.SetColor(ShaderPropertyToID._Color, originColor);
			_mpb.SetColor(ShaderPropertyToID._Tint, originColor);
			_mpb.SetColor(ShaderPropertyToID._MainColor, originColor);
		}
		if (renderer != null)
		{
			renderer.SetPropertyBlock(_mpb);
		}
	}

	public override void ShowSelectLit()
	{
		Lit(null);
	}

	protected override void SetNormalMatParam()
	{
		if (!(_spineRenderer == null))
		{
			base.SetNormalMatParam();
		}
	}

	public override void Undo(PerformData performData)
	{
		Dictionary<string, object> dictionary = _record.Undo();
		if (dictionary == null)
		{
			this.RemoveUndo();
			OnDead();
			return;
		}
		string text = dictionary.get_Item("modelPath").ToString();
		if (text != _modelPath)
		{
			Renderer componentInChildren = transform.GetComponentInChildren<Renderer>();
			if (componentInChildren == null)
			{
				SwitchBlockRenderer(text, null);
			}
			else
			{
				SwitchBlockRenderer(text, componentInChildren.gameObject);
			}
		}
		if (!(dictionary.get_Item("dead").ToString() == "1") && _isDead)
		{
			UndoDead();
		}
	}

	public override void Record()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("modelPath", _modelPath);
		dictionary.Add("dead", _isDead ? 1 : 0);
		Dictionary<string, object> data = dictionary;
		_record.Record(data);
	}

	public override void UndoDead()
	{
		_isDead = false;
		if (_finalModelTs != null)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(model.pos);
			byPos.UnregisterDecoration(_finalModelTs.gameObject);
			HotBehaviour.Destroy(_finalModelTs.gameObject);
		}
		Collider[] componentsInChildren = gameObject.GetComponentsInChildren<Collider>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = true;
		}
		ElementsClickFeedBack.inst.AddBlock(blockCtrl);
		UnitManager.Inst.AddUnitCtrl(blockCtrl);
		UnitManager.Inst.AddUnitModel(blockModel);
		ShowContent(showSpine: false, showAlwaysEffect: true);
	}
}

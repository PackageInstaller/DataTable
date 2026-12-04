using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MapEntityIcon : UIBaseNode
{
	protected class UIB_UIN_MapEntityIcon
	{
		public ExImage icon { get; protected set; }

		public ExButton button { get; protected set; }

		public ExImage btnSelected { get; protected set; }

		public RectTransform iconRoot { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<ExButton>("button", out var value2);
			button = value2;
			__binding.TryGetVariableValue<ExImage>("btnSelected", out var value3);
			btnSelected = value3;
			__binding.TryGetVariableValue<RectTransform>("iconRoot", out var value4);
			iconRoot = value4;
		}
	}

	private static int versionGen;

	private int _version;

	private Vector2 _defaultViewSize;

	private readonly List<Graphic> _raycastTargets = new List<Graphic>();

	private Sprite _originSelectSprite;

	private Sprite _areaSelectSprite;

	private UIEffectEntityView _questTrackHintEffect;

	private int _questTrackHintEffectId;

	private uint _questTrackHintTimerId;

	protected UIB_UIN_MapEntityIcon ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public MapUIEntityData data { get; private set; }

	public CfgMapUiEntity cfgMapUIEntity { get; private set; }

	public bool isOn
	{
		get
		{
			return ui.button.isSelected;
		}
		set
		{
			ui.button.SetSelectState(value);
		}
	}

	public event Action<UIN_MapEntityIcon> onSelect;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MapEntityIcon();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_defaultViewSize = ui.iconRoot.sizeDelta;
		Graphic[] componentsInChildren = ui.button.GetComponentsInChildren<Graphic>(includeInactive: true);
		foreach (Graphic graphic in componentsInChildren)
		{
			if (graphic.raycastTarget)
			{
				_raycastTargets.Add(graphic);
			}
		}
		_originSelectSprite = ui.btnSelected.sprite;
	}

	protected override void OnShow()
	{
		versionGen++;
		_version = versionGen;
	}

	protected override void OnHide()
	{
		_version = 0;
		ReleaseQuestTrackHint();
		ui.icon.sprite = null;
		ui.iconRoot.sizeDelta = _defaultViewSize;
		SetRaycastTargetsEnabled(enabled: true);
		ui.button.enabled = true;
		cfgMapUIEntity = null;
		ui.btnSelected.sprite = _originSelectSprite;
		onSelect = null;
		transform.localRotation = Quaternion.identity;
		transform.localScale = Vector3.one;
		ui.icon.color = Color.white;
		data = null;
	}

	protected override void AddUGUIListener()
	{
		ui.button.onValueChanged.AddListener(OnButtonSelectedValueChanged);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_version = 0;
		ReleaseQuestTrackHint();
		_originSelectSprite = null;
		_areaSelectSprite = null;
	}

	public async UniTask ShowQuestTrackHint()
	{
		ReleaseQuestTrackHint();
		if (!isActive || data == null)
		{
			return;
		}
		int iconVersion = _version;
		UIEffectEntityView effect = Singleton<UIEffectManager>.Instance.CreateEntity(100061);
		int effectId = effect.Id;
		_questTrackHintEffect = effect;
		_questTrackHintEffectId = effectId;
		try
		{
			if (await Singleton<UIEffectManager>.Instance.LoadEntity(effect, transform) != EntityLoadState.Error && isActive && _version == iconVersion && _questTrackHintEffect == effect && _questTrackHintEffectId == effectId && effect.Id == effectId)
			{
				if (belongWindow != null)
				{
					effect.ChangeSortingOrder(SortingLayer.NameToID(belongWindow.sortLayerName), belongWindow.sortOrder + 1);
				}
				float effectDurationSecond = EffectUtil.GetEffectDurationSecond(effect);
				if (effect.isLoop || effectDurationSecond < 0f)
				{
					LogGame.LogError("地图任务追踪提示必须配置可计时的非循环粒子特效。");
					return;
				}
				_questTrackHintTimerId = Singleton<TimerManager>.Instance.StartOneTimer(effectDurationSecond);
				await _questTrackHintTimerId.AwaitTimer();
			}
		}
		catch (OperationCanceledException)
		{
		}
		finally
		{
			if (_questTrackHintEffect == effect && _questTrackHintEffectId == effectId)
			{
				ReleaseQuestTrackHint();
			}
		}
	}

	private void ReleaseQuestTrackHint()
	{
		UIEffectEntityView questTrackHintEffect = _questTrackHintEffect;
		int questTrackHintEffectId = _questTrackHintEffectId;
		uint questTrackHintTimerId = _questTrackHintTimerId;
		_questTrackHintEffect = null;
		_questTrackHintEffectId = 0;
		_questTrackHintTimerId = 0u;
		if (questTrackHintTimerId != 0)
		{
			Singleton<TimerManager>.Instance.StopTimer(questTrackHintTimerId);
		}
		if (questTrackHintEffect != null && questTrackHintEffect.Id == questTrackHintEffectId)
		{
			Singleton<UIEffectManager>.Instance.HideEntity(questTrackHintEffect);
		}
	}

	public async UniTaskVoid Show(MapUIEntityData data, UIN_BaseMapContainer.MapType mapType, Quaternion mapRotationOffset, ResLoader resLoader, float mapFactor, int playerRoomId)
	{
		ui.button.SetSelectState(isSelected: false);
		gameObject.name = "EntityIcon_" + data.entityMcid;
		await Refresh(data, mapType, mapRotationOffset, resLoader, mapFactor, playerRoomId);
	}

	public async UniTask Refresh(MapUIEntityData data, UIN_BaseMapContainer.MapType mapType, Quaternion mapRotationOffset, ResLoader resLoader, float mapFactor, int playerRoomId)
	{
		int spriteVersion = (_version = ++versionGen);
		ReleaseQuestTrackHint();
		this.data = data;
		cfgMapUIEntity = TableCenter.mapUiEntity.Get(data.mapUIEntityCid);
		bool isTerrain = cfgMapUIEntity.StaticTerrainMimetic;
		ui.button.enabled = mapType == UIN_BaseMapContainer.MapType.Comprehensive && !isTerrain;
		SetRaycastTargetsEnabled(!isTerrain);
		RefreshColor(playerRoomId);
		Sprite sprite = await resLoader.LoadABAssetAwait<Sprite>((mapType == UIN_BaseMapContainer.MapType.RealtimeAround) ? cfgMapUIEntity.SmallIcon_fullPath : cfgMapUIEntity.Icon_fullPath);
		if (_version == 0 || spriteVersion != _version)
		{
			return;
		}
		ui.icon.sprite = sprite;
		ui.iconRoot.sizeDelta = ((isTerrain && sprite != null) ? sprite.rect.size : _defaultViewSize);
		if (data.trackQuestAreaSize > 0)
		{
			Sprite sprite2 = _areaSelectSprite;
			if ((object)sprite2 == null)
			{
				sprite2 = await resLoader.LoadABAssetAwait<Sprite>("Res/05_Images/Sprite/UILevelMap/QuestArea2.png");
			}
			Sprite areaSelectSprite = sprite2;
			if (_version == 0 || spriteVersion != _version)
			{
				return;
			}
			_areaSelectSprite = areaSelectSprite;
			ui.btnSelected.sprite = _areaSelectSprite;
		}
		else
		{
			ui.btnSelected.sprite = _originSelectSprite;
		}
		float num = ((data.trackQuestAreaSize == 0) ? 1f : ((float)data.trackQuestAreaSize / 100f * mapFactor));
		transform.localScale = new Vector3(num, num, 1f);
		if (cfgMapUIEntity.SyncWithEntityRotation)
		{
			transform.localRotation = UIN_BaseMapContainer.WorldRotation2MapRotation(data.rotation, mapRotationOffset);
		}
	}

	private void OnButtonSelectedValueChanged(bool isOn)
	{
		if (isOn)
		{
			onSelect?.Invoke(this);
		}
	}

	public void RefreshColor(int playerRoomId)
	{
		if (data.mapRoomId == playerRoomId && (!data.isCheckPoint || data.isCheckPointActive))
		{
			ui.icon.color = Color.white;
		}
		else if (data.mapRoomId != playerRoomId)
		{
			ui.icon.color = APIUIMap.EntityIconColorOutOfPlayerRoom;
		}
		else
		{
			ui.icon.color = APIUIMap.NotActiveCheckPointColor;
		}
	}

	private void SetRaycastTargetsEnabled(bool enabled)
	{
		foreach (Graphic raycastTarget in _raycastTargets)
		{
			raycastTarget.raycastTarget = enabled;
		}
	}
}

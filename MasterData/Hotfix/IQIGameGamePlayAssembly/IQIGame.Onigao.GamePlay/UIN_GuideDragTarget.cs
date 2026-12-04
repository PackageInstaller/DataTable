using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_GuideDragTarget : UIBaseNode
{
	protected class UIB_UIN_GuideDragTarget
	{
		public EventTriggerListener triggerListener { get; protected set; }

		public GameObject talkPos { get; protected set; }

		public RectTransform buttonRect { get; protected set; }

		public ExImage buttonImg { get; protected set; }

		public ImageHollowOut imageHollowOut { get; protected set; }

		public ExImage image { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<EventTriggerListener>("triggerListener", out var value);
			triggerListener = value;
			__binding.TryGetVariableValue<GameObject>("talkPos", out var value2);
			talkPos = value2;
			__binding.TryGetVariableValue<RectTransform>("buttonRect", out var value3);
			buttonRect = value3;
			__binding.TryGetVariableValue<ExImage>("buttonImg", out var value4);
			buttonImg = value4;
			__binding.TryGetVariableValue<ImageHollowOut>("imageHollowOut", out var value5);
			imageHollowOut = value5;
			__binding.TryGetVariableValue<ExImage>("image", out var value6);
			image = value6;
		}
	}

	private GameObject targetObject;

	private UIN_GuideDragTargetTalk dragTargetTalk;

	private float _closeDelayTime;

	private bool _dragging;

	private Vector2 _endDragPos;

	private uint _delayShowTimer;

	private int guideId { get; set; }

	private int guideSubId { get; set; }

	private GuideStepDragTargetTemplateData templateData { get; set; }

	private Rect lastRect { get; set; }

	protected UIB_UIN_GuideDragTarget ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_GuideDragTarget();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		isUpdate = true;
		dragTargetTalk = InitChildNode<UIN_GuideDragTargetTalk>(ui.talkPos);
		ui.triggerListener.onDown += OnPointerDown;
		ui.triggerListener.onUp += OnPointerUp;
		ui.triggerListener.onBeginDrag += OnBeginDrag;
		ui.triggerListener.onEndDrag += OnEndDrag;
		ui.triggerListener.onDrag += OnDrag;
	}

	protected override void OnShow()
	{
		ui.imageHollowOut.SetHollowClipEnable(v: false);
		RefreshPosition();
		SetBtnSize();
		ShowGuideTalk();
		if (templateData.closeTime > 0)
		{
			_closeDelayTime = Time.time + (float)templateData.closeTime;
		}
		else
		{
			_closeDelayTime = 0f;
		}
	}

	protected override void OnHide()
	{
		StopTimer();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		ui.triggerListener.onDown -= OnPointerDown;
		ui.triggerListener.onUp -= OnPointerUp;
		ui.triggerListener.onBeginDrag -= OnBeginDrag;
		ui.triggerListener.onEndDrag -= OnEndDrag;
		ui.triggerListener.onDrag -= OnDrag;
	}

	protected override void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		if (_closeDelayTime > 0f && Time.time > _closeDelayTime)
		{
			GuideSubEnd();
		}
		if (!(targetObject == null))
		{
			RefreshImgHollowOut();
		}
	}

	private void OnPointerDown(GameObject go, PointerEventData eventData)
	{
		if (targetObject != null)
		{
			EventTriggerListener eventTriggerListener = EventTriggerListener.Get(targetObject);
			if (eventTriggerListener != null)
			{
				eventTriggerListener.OnPointerDown(eventData);
			}
		}
	}

	private void OnPointerUp(GameObject go, PointerEventData eventData)
	{
		if (targetObject != null)
		{
			EventTriggerListener eventTriggerListener = EventTriggerListener.Get(targetObject);
			if (eventTriggerListener != null && Vector2.Distance(eventData.position, _endDragPos) >= templateData.dragDistance)
			{
				eventTriggerListener.OnPointerUp(eventData);
				GuideSubEnd();
			}
		}
	}

	private void OnDrag(GameObject go, PointerEventData eventData)
	{
		if (targetObject != null)
		{
			EventTriggerListener eventTriggerListener = EventTriggerListener.Get(targetObject);
			if (eventTriggerListener != null)
			{
				eventTriggerListener.OnDrag(eventData);
			}
		}
	}

	private void OnEndDrag(GameObject go, PointerEventData eventData)
	{
		if (targetObject != null)
		{
			EventTriggerListener eventTriggerListener = EventTriggerListener.Get(targetObject);
			if (eventTriggerListener != null)
			{
				eventTriggerListener.OnEndDrag(eventData);
				_dragging = false;
			}
		}
	}

	private void OnBeginDrag(GameObject go, PointerEventData eventData)
	{
		if (targetObject != null)
		{
			EventTriggerListener eventTriggerListener = EventTriggerListener.Get(targetObject);
			if (eventTriggerListener != null)
			{
				_dragging = true;
				_endDragPos = eventData.position;
				eventTriggerListener.OnBeginDrag(eventData);
			}
		}
	}

	private void GuideSubEnd()
	{
		base.CloseParentWindow();
		Singleton<GuideModule>.Instance.GuideSubEnd(guideSubId).Forget();
	}

	private void ShowGuideTalk()
	{
		dragTargetTalk.Show(templateData.npcID, templateData.bubbleID);
	}

	private void RefreshPosition()
	{
		Vector3 position = targetObject.transform.position;
		Vector3 vector = new Vector3(templateData.offsetX, templateData.offsetY, 0f);
		ui.triggerListener.transform.position = position + vector;
	}

	private void SetBtnSize()
	{
		Vector2 sizeDelta = new Vector2(templateData.imgWidth, templateData.imgHeight);
		ui.buttonRect.sizeDelta = sizeDelta;
	}

	private void LoadCenterImg()
	{
		string atlasSpritePath = PathConstant.GetAtlasSpritePath("UIGuide", templateData.centerImagePath);
		SetImageSprite(ui.buttonImg, atlasSpritePath);
		Color color = ui.buttonImg.color;
		color.a = templateData.alpha;
		ui.buttonImg.color = color;
	}

	private async UniTask LoadHoleImg()
	{
		string texturePath = PathConstant.GetTexturePath(templateData.punchImagePath);
		Texture2D hollowTex = await resLoader.LoadABAssetAwait<Texture2D>(texturePath);
		ui.imageHollowOut.SetHollowClipEnable(v: true);
		ui.imageHollowOut.SetHollowTex(hollowTex);
		RefreshImgHollowOut();
	}

	private void RefreshImgHollowOut()
	{
		Vector2 vector = ui.buttonRect.sizeDelta + new Vector2(20f, 20f);
		if (_dragging)
		{
			vector += new Vector2(200f, 200f);
		}
		Vector2 anchoredPosition = ui.buttonRect.anchoredPosition;
		Rect rect = new Rect(anchoredPosition.x - vector.x / 2f, anchoredPosition.y - vector.y / 2f, vector.x, vector.y);
		if (!(rect == lastRect))
		{
			ui.imageHollowOut.SetHollowClipEnable(v: true);
			ui.imageHollowOut.SetHollowRect(rect);
			lastRect = rect;
		}
	}

	private void StopTimer()
	{
		if (_delayShowTimer != 0)
		{
			_delayShowTimer.StopTimer();
			_delayShowTimer = 0u;
		}
	}

	private async UniTask DelayShowDragTargetGuide()
	{
		StopTimer();
		if (templateData != null && templateData.startTime > 0)
		{
			try
			{
				_delayShowTimer = ManagerCenter.Timer.StartOneTimer(templateData.startTime);
				await _delayShowTimer.AwaitTimer();
			}
			catch (Exception)
			{
			}
			_delayShowTimer = 0u;
		}
	}

	public async UniTask Show(int guideId, int guideSubId, GuideStepDragTargetTemplateData templateData)
	{
		this.guideId = guideId;
		this.guideSubId = guideSubId;
		this.templateData = templateData;
		try
		{
			targetObject = await Singleton<GuideModule>.Instance.FindTargetObject(templateData.templateType, templateData.guidePath);
		}
		catch (OperationCanceledException)
		{
			return;
		}
		catch (Exception ex2)
		{
			LogGame.LogError($"点击区域引导显示失败: {ex2.Message}，引导ID: {guideId} 子引导ID： {guideSubId}");
			base.CloseParentWindow();
			return;
		}
		LoadCenterImg();
		await LoadHoleImg();
		await DelayShowDragTargetGuide();
		Show();
	}
}

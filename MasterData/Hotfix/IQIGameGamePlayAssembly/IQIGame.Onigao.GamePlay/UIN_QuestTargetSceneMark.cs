using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_QuestTargetSceneMark : UIBaseNode
{
	protected class UIB_QuestTargetSceneMark
	{
		public ExText txtDistance { get; protected set; }

		public ExImage icon { get; protected set; }

		public RectTransform effectRoot { get; protected set; }

		public GameObject viewRoot { get; protected set; }

		public RectTransform arrowRoot { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("txtDistance", out var value);
			txtDistance = value;
			__binding.TryGetVariableValue<ExImage>("icon", out var value2);
			icon = value2;
			__binding.TryGetVariableValue<RectTransform>("effectRoot", out var value3);
			effectRoot = value3;
			__binding.TryGetVariableValue<GameObject>("viewRoot", out var value4);
			viewRoot = value4;
			__binding.TryGetVariableValue<RectTransform>("arrowRoot", out var value5);
			arrowRoot = value5;
		}
	}

	private const float MarginRatio = 0.2f;

	private static float _marginX = (float)Screen.width * 0.2f;

	private static float _marginY = (float)Screen.height * 0.2f;

	private const float HideDistance = 1f;

	private Transform _bindPoint;

	private TViewEntity _lastRefEntity;

	private int _relativeQuestCid;

	private int _lastTrackMetre = -1;

	protected UIB_QuestTargetSceneMark ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_QuestTargetSceneMark();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		_lastRefEntity = null;
		_bindPoint = null;
		_relativeQuestCid = 0;
	}

	public void SetData(TViewEntity entity, int relativeQuestCid)
	{
		_lastRefEntity = entity;
		_relativeQuestCid = relativeQuestCid;
		UpdateManualTrackEntityIcon();
	}

	private Vector3 GetEntityHeadPosition(TViewEntity entity)
	{
		if (entity != null && !entity.isTransformNull)
		{
			if (_bindPoint == null)
			{
				_bindPoint = BindPointUtil.GetBindPoint(EntityBindPointCommonType.Top, entity.transform);
			}
		}
		else
		{
			_bindPoint = null;
		}
		if (_bindPoint != null)
		{
			return _bindPoint.position;
		}
		return entity.unityPosOfData + new Vector3(0f, 1f, 0f);
	}

	public void Update(TViewEntity entity)
	{
		if (entity != null && entity.isAvailable)
		{
			if (_lastRefEntity != entity)
			{
				_bindPoint = null;
				_lastRefEntity = entity;
			}
			Vector3 unityPosOfData = Singleton<GameplayAreaManager>.Instance.curSceneArea.GetPlayerAvatarEntity().unityPosOfData;
			Vector3 entityHeadPosition = GetEntityHeadPosition(entity);
			Vector2 vector = ManagerCenter.UI.World2UIPosition(entityHeadPosition);
			Vector2 vector2 = ManagerCenter.UI.World2UIPosition(entityHeadPosition, _marginX, _marginY);
			Vector2 vector3 = vector - vector2;
			transform.localPosition = vector2;
			ui.arrowRoot.gameObject.SetActive(vector3 != Vector2.zero);
			if (vector3 != Vector2.zero)
			{
				Quaternion rotation = ui.arrowRoot.rotation;
				rotation.eulerAngles = new Vector3(0f, 0f, Vector2.SignedAngle(Vector2.up, vector3));
				ui.arrowRoot.rotation = rotation;
			}
			float num = Vector3.Distance(unityPosOfData, entity.unityPosOfData);
			int num2 = (int)Mathf.Round(num);
			if (_lastTrackMetre != num2)
			{
				ui.txtDistance.text = APIUIQuestTrack.GetMarkDistanceText(num2);
			}
			_lastTrackMetre = num2;
			ui.viewRoot.SetActive(num >= 1f);
		}
		else
		{
			ui.viewRoot.SetActive(value: false);
		}
	}

	public void UpdateManualTrackEntityIcon()
	{
		if (_relativeQuestCid != 0)
		{
			CfgQuest cfgQuest = TableCenter.quest.Get(_relativeQuestCid);
			SetImageSprite(ui.icon, APIUIQuestTrack.GetTrackMarkIcon(cfgQuest.Type));
			return;
		}
		TViewEntity trackingEntity = Singleton<GameplayAreaManager>.Instance.curSceneArea.GetTrackingEntity();
		if (trackingEntity != null)
		{
			int num = trackingEntity.mapUIEntityCid;
			if (num == 0)
			{
				num = TableCenter.mapUiEntity.offerQuestCid;
			}
			SetImageSprite(ui.icon, TableCenter.mapUiEntity.Get(num).Icon_fullPath);
		}
		else
		{
			LogGame.LogError("跟踪实体图标显示错误：既不是任务追踪的实体，也不是手动追踪的实体。");
			SetImageSprite(ui.icon, APIUIQuestTrack.GetTrackMarkIcon(QuestType.Main));
		}
	}

	protected override void OnDispose()
	{
	}
}

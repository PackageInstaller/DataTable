#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Gameplay;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class TeamatePanel : APanelController
{
	[Serializable]
	public class FTeammateHudItem
	{
		public TeammateHudItem ItemView;

		public float unDisplayTimeHelper;

		public uint BindingEntityID
		{
			get
			{
				if (!(ItemView != null))
				{
					return 0u;
				}
				return ItemView.CacheOwnerEntityId;
			}
		}

		public uint BindingPlayerEntityID
		{
			get
			{
				if (!(ItemView != null))
				{
					return 0u;
				}
				return ItemView.BindingPlayerEntityId;
			}
			set
			{
				if (ItemView != null)
				{
					ItemView.SetBindPlayerEntityId(value);
				}
			}
		}
	}

	[Header("活跃节点")]
	public Transform ActiveParent;

	[Header("策划配置-视野区域最远距离(世界空间)")]
	public float ViewAreaMaxDistance;

	[Header("策划配置-编号显示区域横轴和纵轴最大距离(View空间0-1)")]
	public Vector2 ViewAreaXY;

	[Header("策划配置-血条显示区域横轴和纵轴的最大距离(View空间0-1)")]
	public Vector2 HpViewAreaXY;

	[Header("策划配置-UIScale波动范围(X:最小，Y最大)")]
	public Vector2 UIScaleRange;

	[Header("策划配置-开始缩小的距离")]
	public float changeScaleDistance;

	[Header("策划配置-当超过缩小距离时，每米的缩小比例")]
	public float reducePercentPerMeter;

	[Header("策划配置-当脱离显示范围后，多少秒内不消失")]
	public float unDisplayDelayTime;

	[Header("策划配置-当角色血条出现时，数字上浮距离")]
	public float numberMoveUpDistance;

	[Header("策划配置-当角色血条出现时，数字左移距离")]
	public float numberMoveLeftDistance;

	[Header("策划配置-面板追随目标的插值速度")]
	public float PositionInterpSpeed;

	[Header("策划配置-被遮挡透明度")]
	public float BlockedAlpha;

	private string m_templatePrefabName = "TematePaneltem";

	private RectTransform currentRectTransform;

	private const int HudPoolSize = 5;

	[SerializeField]
	private List<FTeammateHudItem> ActiveList;

	private Camera _worldCamera;

	private PoolService m_poolService;

	private MonoTeamatePanel monoData;

	private HudState _hudState = HudState.ShowMiniMap;

	protected override void OnLateUpdate()
	{
		UpdateHUDItem();
	}

	protected override void OnOpen()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		m_poolService = world.GetService<IService>("NewPoolService") as PoolService;
		_worldCamera = Camera.main;
		ActiveList = CollectionPool<List<FTeammateHudItem>, FTeammateHudItem>.Get();
		currentRectTransform = GetComponent<RectTransform>();
		IMessageSystem service = MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IMessageSystem>("MessageService");
		service?.AddListenerCB<uint>(7000u, OnPlayerCreate);
		service?.AddListenerCB<uint>(7001u, OnPlayerDeath);
		Signals.Get<ShoppingStateSignal>().AddListener(OnShoppingStateSignal);
		AddLateUpdate();
		foreach (IEntityActor item in world.GetAllEntityActor())
		{
			EntityActor entityActor = item as EntityActor;
			if (entityActor != null && entityActor.OwnerEntity != null && entityActor.OwnerEntity.GetComponent<PlayerPropertyAvartarComponent, Game>() != null)
			{
				RoleHudLogicSocket roleHudLogicSocket = entityActor.FindLogicSocket<RoleHudLogicSocket>();
				if ((object)roleHudLogicSocket == null || roleHudLogicSocket.BMeshLoadComplete)
				{
					OnPlayerCreate(entityActor.OwnerEntity.ID);
				}
			}
		}
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	private void OnShoppingStateSignal(uint entityId)
	{
		foreach (FTeammateHudItem active in ActiveList)
		{
			if (active.BindingPlayerEntityID == entityId)
			{
				active.ItemView.FreshShoppingState();
				break;
			}
		}
	}

	protected override void OnClose()
	{
		MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IObjectPoolService>("PoolService");
		foreach (FTeammateHudItem active in ActiveList)
		{
			RecycleHUDItem(active);
		}
		CollectionPool<List<FTeammateHudItem>, FTeammateHudItem>.Release(ActiveList);
		ActiveList = null;
		IMessageSystem service = MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IMessageSystem>("MessageService");
		service?.RemoveListenerCB<uint>(7000u, OnPlayerCreate);
		service?.RemoveListenerCB<uint>(7001u, OnPlayerDeath);
		Signals.Get<ShoppingStateSignal>().RemoveListener(OnShoppingStateSignal);
		RemoveLateUpdate();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
	}

	private void UpdateHUDItem()
	{
		if (!MonoSingleton<UIViewManager>.Instance.IsWorldValid)
		{
			return;
		}
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		uint localRoleEntityId = PawnUtil.GetLocalRoleEntityId(world);
		for (int num = ActiveList.Count - 1; num >= 0; num--)
		{
			FTeammateHudItem fTeammateHudItem = ActiveList.get_Item(num);
			uint bindingPlayerEntityID = fTeammateHudItem.BindingPlayerEntityID;
			Entity playerControlRole = GamePlayStaticUtils.GetPlayerControlRole(world, bindingPlayerEntityID);
			if (playerControlRole != null)
			{
				uint iD = playerControlRole.ID;
				if (iD != fTeammateHudItem.BindingEntityID)
				{
					fTeammateHudItem.ItemView.Recycle();
					fTeammateHudItem.BindingPlayerEntityID = bindingPlayerEntityID;
					fTeammateHudItem.ItemView.OnCreate(iD);
				}
			}
			Entity entity = world.GetEntity(fTeammateHudItem.BindingEntityID);
			if (playerControlRole == null || !PawnUtil.IsAlive(playerControlRole))
			{
				fTeammateHudItem.ItemView.gameObject.SetActive(value: false);
			}
			else if (fTeammateHudItem.BindingEntityID == 0 || entity == null)
			{
				Debug.Log("[TeammatePanel]Remove:" + fTeammateHudItem.BindingEntityID);
				RecycleHUDItem(fTeammateHudItem);
				ActiveList.RemoveAt(num);
			}
			else
			{
				fTeammateHudItem.ItemView.DoRefresh(Time.deltaTime);
				if (localRoleEntityId == playerControlRole.ID)
				{
					fTeammateHudItem.ItemView.gameObject.SetActive(value: false);
				}
				else if (!(entity.GetEntityActor<IEntityActor>() is ITransformView transformView))
				{
					fTeammateHudItem.ItemView.gameObject.SetActive(value: false);
				}
				else
				{
					Vector3 vector = transformView?.GetPosition().ToVector3() ?? entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos().ToVector3();
					vector.y = fTeammateHudItem.ItemView.GetUIHeight();
					Vector3 b = world.GetEntity(CameraUtil.GetCameraOwnerEntityID(world))?.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos().ToVector3() ?? Vector3.zero;
					float num2 = Vector3.Distance(vector, b);
					Vector3 vector2 = _worldCamera.WorldToViewportPoint(vector);
					if (vector2.x < -1f || vector2.x > 1f || vector2.y < -1f || vector2.y > 1f || vector2.z < 0f)
					{
						fTeammateHudItem.ItemView.gameObject.SetActive(value: false);
					}
					else
					{
						fTeammateHudItem.ItemView.gameObject.SetActive(value: true);
						if (fTeammateHudItem.ItemView.gameObject.activeSelf)
						{
							bool flag = VisibleUtil.IsInCamera(world, playerControlRole);
							fTeammateHudItem.ItemView.numberAreaCanvasGroup.alpha = (flag ? 1f : BlockedAlpha);
							if (num2 > ViewAreaMaxDistance || Mathf.Abs(vector2.x - 0.5f) > ViewAreaXY.x || Mathf.Abs(vector2.y - 0.5f) > ViewAreaXY.y)
							{
								fTeammateHudItem.ItemView.SetStateAreaState(state: false);
							}
							else
							{
								fTeammateHudItem.ItemView.SetStateAreaState(state: true);
								fTeammateHudItem.ItemView.stateAreaCanvasGroup.alpha = (flag ? 1f : BlockedAlpha);
							}
							fTeammateHudItem.unDisplayTimeHelper += Time.deltaTime;
							if (Mathf.Abs(vector2.x - 0.5f) > HpViewAreaXY.x || Mathf.Abs(vector2.y - 0.5f) > HpViewAreaXY.y)
							{
								if (fTeammateHudItem.unDisplayTimeHelper >= unDisplayDelayTime)
								{
									fTeammateHudItem.ItemView.SetStateUIPanelState(state: false, numberMoveUpDistance, numberMoveLeftDistance);
								}
							}
							else
							{
								fTeammateHudItem.ItemView.SetStateUIPanelState(state: true, numberMoveUpDistance, numberMoveLeftDistance);
								fTeammateHudItem.unDisplayTimeHelper = 0f;
							}
							fTeammateHudItem.ItemView.FreshActiveState();
							if (num2 <= changeScaleDistance)
							{
								fTeammateHudItem.ItemView.transform.localScale = Vector3.one;
							}
							else
							{
								float value = (num2 - changeScaleDistance) * reducePercentPerMeter;
								value = Mathf.Clamp(value, 1f - UIScaleRange.y, 1f - UIScaleRange.x);
								fTeammateHudItem.ItemView.transform.localScale = Vector3.one - new Vector3(value, value, 0f);
							}
							Vector3 vector3 = _worldCamera.WorldToScreenPoint(vector);
							RectTransformUtility.ScreenPointToLocalPointInRectangle(currentRectTransform, vector3, MonoSingleton<UIViewManager>.Instance.GetUICamera(), out var localPoint);
							Vector3 localPosition = fTeammateHudItem.ItemView.transform.localPosition;
							Mathf.Lerp(localPosition.x, localPoint.x, PositionInterpSpeed * Time.deltaTime);
							Mathf.Lerp(localPosition.y, localPoint.y, PositionInterpSpeed * Time.deltaTime);
							fTeammateHudItem.ItemView.transform.localPosition = new Vector3(localPoint.x, localPoint.y, 0f);
							ActiveList.set_Item(num, fTeammateHudItem);
						}
					}
				}
			}
		}
	}

	private void OnPlayerCreate(uint playerEntityId)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (MonoSingleton<UIViewManager>.Instance.IsWorldValid)
		{
			Entity entity = world.GetEntity(playerEntityId);
			if (entity == null)
			{
				Log.Error($"playerEntity Null {entity}");
			}
			else
			{
				if (entity.HasTag(1))
				{
					return;
				}
				PlayerPropertyAvartarComponent component = entity.GetComponent<PlayerPropertyAvartarComponent, Game>();
				PlayerPropertyAvartarComponent playerPropertyAvartarComponent = PawnUtil.LocalPlayerEntity(world)?.GetComponent<PlayerPropertyAvartarComponent, Game>();
				if (component == null || playerPropertyAvartarComponent == null || component.GroupId != playerPropertyAvartarComponent.GroupId)
				{
					return;
				}
				Entity playerControlRole = GamePlayStaticUtils.GetPlayerControlRole(world, playerEntityId);
				if (playerControlRole != null)
				{
					FTeammateHudItem fTeammateHudItem = CreateNewHUDItem();
					if (fTeammateHudItem != null)
					{
						fTeammateHudItem.BindingPlayerEntityID = entity.ID;
						fTeammateHudItem.ItemView.OnCreate(playerControlRole.ID);
						ActiveList.Add(fTeammateHudItem);
						int numberIndexAndSprite = (int)(component.PlayerIndex % 5);
						fTeammateHudItem.ItemView.SetNumberIndexAndSprite(numberIndexAndSprite);
						Color hPColor = UIUtils.StringToColor("00ffd9");
						fTeammateHudItem.ItemView.numberAreaCanvasGroup.alpha = 1f;
						fTeammateHudItem.ItemView.SetIsAlly(isAlly: true);
						fTeammateHudItem.ItemView.SetHPColor(hPColor);
					}
				}
			}
		}
		else
		{
			Log.Error("[UIFrame]:TeammatePanel OnShow Without World");
		}
	}

	private void OnPlayerDeath(uint deathPlayerID)
	{
		for (int num = ActiveList.Count - 1; num >= 0; num--)
		{
			FTeammateHudItem fTeammateHudItem = ActiveList.get_Item(num);
			if (fTeammateHudItem.BindingPlayerEntityID == deathPlayerID)
			{
				RecycleHUDItem(fTeammateHudItem);
				ActiveList.RemoveAt(num);
			}
		}
	}

	private FTeammateHudItem CreateNewHUDItem()
	{
		GameObject gameObject = m_poolService.GetDefault().Spawn(m_templatePrefabName, ActiveParent).GetGameObject();
		if (gameObject == null)
		{
			Debug.LogError("[TeamatePanel] Error " + m_templatePrefabName);
			return null;
		}
		TeammateHudItem component = gameObject.GetComponent<TeammateHudItem>();
		if (component == null)
		{
			Debug.LogError("Can't find res : " + m_templatePrefabName);
			return null;
		}
		FTeammateHudItem fTeammateHudItem = GenericPool<FTeammateHudItem>.Get();
		fTeammateHudItem.ItemView = component;
		component.transform.SetParent(ActiveParent);
		return fTeammateHudItem;
	}

	private void RecycleHUDItem(FTeammateHudItem hudItem)
	{
		if (hudItem.ItemView != null)
		{
			hudItem.ItemView.Recycle();
			m_poolService.GetDefault().Release(hudItem.ItemView.gameObject);
		}
		GenericPool<FTeammateHudItem>.Release(hudItem);
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoTeamatePanel>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}

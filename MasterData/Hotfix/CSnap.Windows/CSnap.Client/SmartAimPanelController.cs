using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class SmartAimPanelController : InputBattleBasePanelController
{
	[Header("这个UI元素指定了智能瞄准框的大小形状")]
	[SerializeField]
	private RectTransform _smartAimUI;

	[Header("在这里指定判定形状!!!!!")]
	[SerializeField]
	private EBtnShapeType _btnShapeType = EBtnShapeType.Box;

	[Header("内圈-这个UI元素指定了智能瞄准框的大小形状")]
	[SerializeField]
	private RectTransform _smartAimUIInner;

	[Header("内圈-在这里指定判定形状!!!!!")]
	[SerializeField]
	private EBtnShapeType _btnShapeTypeInner = EBtnShapeType.Box;

	[Header("连线直线部分长度")]
	[SerializeField]
	private float LinkLinelength = 3f;

	private float refreshInterval = 10f;

	private float cacheRefreshTime;

	private Vector2 cacheSize = Vector2.zero;

	private const int BersCount = 20;

	private Vector3[] Points = new Vector3[20];

	public RectTransform panel;

	public AimLockEffectItemMono prefab;

	public LineRenderer LinkLineRenderer;

	private List<AimLockEffectItemMono> active_list = new List<AimLockEffectItemMono>();

	private List<AimLockEffectItemMono> cache_list = new List<AimLockEffectItemMono>();

	private Dictionary<uint, AimLockEffectItemMono> active_dic = new Dictionary<uint, AimLockEffectItemMono>();

	private HudState _hudState = HudState.Count | HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.TimelineHideUI;

	protected override EPropertyEnum Property => EPropertyEnum.None;

	public override void SetUpUIRangeArea(bool setEnable = true)
	{
		MonoSingleton<UIViewManager>.Instance.GetWorld();
	}

	public Vector2 GetUIPos()
	{
		return GetScreenPos(_smartAimUI);
	}

	public Vector2 GetUISize()
	{
		return GetTrueScreenSize(_smartAimUI);
	}

	public Vector2 GetTrueScreenSize(RectTransform trans)
	{
		if (trans == null)
		{
			Debug.LogError("RectTransform is null.");
			return Vector2.zero;
		}
		Canvas componentInParent = trans.GetComponentInParent<Canvas>();
		if (componentInParent == null)
		{
			Debug.LogError("RectTransform is not part of a Canvas.");
			return Vector2.zero;
		}
		Rect rect = default;
		Vector3[] array = new Vector3[4];
		trans.GetWorldCorners(array);
		for (int i = 0; i < 4; i++)
		{
			Vector2 vector = RectTransformUtility.WorldToScreenPoint(componentInParent.worldCamera, array[i]);
			if (i == 0)
			{
				rect.xMin = vector.x;
				rect.yMin = vector.y;
				rect.xMax = vector.x;
				rect.yMax = vector.y;
			}
			else
			{
				rect.xMin = Mathf.Min(rect.xMin, vector.x);
				rect.yMin = Mathf.Min(rect.yMin, vector.y);
				rect.xMax = Mathf.Max(rect.xMax, vector.x);
				rect.yMax = Mathf.Max(rect.yMax, vector.y);
			}
		}
		return new Vector2(rect.width, rect.height);
	}

	public Vector2 GetUIPosInner()
	{
		return GetScreenPos(_smartAimUIInner);
	}

	public Vector2 GetUISizeInner()
	{
		return GetScreenSize(_smartAimUIInner);
	}

	protected override void OnBattleDelayOpen()
	{
		base.OnBattleDelayOpen();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		ClearLinePoint();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		base.OnClose();
	}

	protected override void OnBattleUpdate()
	{
		base.OnBattleUpdate();
		if (AimHelperSettting.AimRangeUIInfos.TryGetValue(EAimRangeUI.SmartAimInner, out var value) && cacheSize != value.Size)
		{
			cacheSize = value.Size;
			ReadUIRangeArea(value, EAimRangeUI.SmartAimInner, _smartAimUIInner);
		}
		if (AimHelperSettting.AimRangeUIInfos.TryGetValue(EAimRangeUI.SmartAim, out var value2) && cacheSize != value2.Size)
		{
			cacheSize = value2.Size;
			ReadUIRangeArea(value2, EAimRangeUI.SmartAim, _smartAimUI);
		}
		cacheRefreshTime += Time.deltaTime;
		if (cacheRefreshTime > refreshInterval)
		{
			cacheRefreshTime = 0f;
			if (AimHelperSettting.AimRangeUIInfos.TryGetValue(EAimRangeUI.SmartAimInner, out var value3))
			{
				ReadUIRangeArea(value3, EAimRangeUI.SmartAimInner, _smartAimUIInner);
			}
			if (AimHelperSettting.AimRangeUIInfos.TryGetValue(EAimRangeUI.SmartAim, out var value4))
			{
				ReadUIRangeArea(value4, EAimRangeUI.SmartAim, _smartAimUI);
			}
		}
		OperateMono();
	}

	private void ReadUIRangeArea(UIRangeInfo info, EAimRangeUI type, RectTransform target)
	{
		Canvas componentInParent = target.GetComponentInParent<Canvas>();
		if (componentInParent == null)
		{
			Debug.LogError("Target is not a child of any Canvas.");
			return;
		}
		float num = 1f;
		float num2 = 1f;
		RectTransform rectTransform = target;
		while (rectTransform != null && rectTransform != componentInParent.transform as RectTransform)
		{
			num *= rectTransform.localScale.x;
			num2 *= rectTransform.localScale.y;
			if (!(rectTransform.parent is RectTransform rectTransform2))
			{
				break;
			}
			rectTransform = rectTransform2;
		}
		float scaleFactor = componentInParent.scaleFactor;
		Vector2 sizeDelta = new Vector2(info.Size.x / (num * scaleFactor), info.Size.y / (num2 * scaleFactor));
		target.sizeDelta = sizeDelta;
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

	protected override void OnHide()
	{
		base.OnHide();
		CacheAllData();
	}

	protected override void OnReset()
	{
		base.OnReset();
		CacheAllData();
	}

	public void OperateMono()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return;
		}
		AimHelperDataComponent singletonComponent = world.GetSingletonComponent<AimHelperDataComponent>();
		foreach (AimLockEffectItemMono item in active_list)
		{
			item.IsActiveInframe = false;
		}
		int num = 8;
		int count = singletonComponent.TargetEntityLockSliderValue.Count;
		int count2 = singletonComponent.TargetEntityLockSliderClearTime.Count;
		int num2 = ((count > num) ? num : count);
		int num3 = num - singletonComponent.TargetEntityLockSliderValue.Count;
		int num4 = math.clamp((count2 > num3) ? num3 : count2, 0, num);
		bool lowQualityItem = num2 + num4 > 5;
		for (int i = 0; i < count; i++)
		{
			EntitySmartAimInfo entitySmartAimInfo = singletonComponent.TargetEntityLockSliderValue.get_Item(i);
			AimLockEffectItemMono itemMono = GetItemMono(entitySmartAimInfo.entityId);
			if (i < num2 || itemMono.EntityID == singletonComponent.MostImportantTarget)
			{
				itemMono.IsActiveInframe = true;
				itemMono.UpdatePos(world, itemMono.EntityID == singletonComponent.MostImportantTarget, entitySmartAimInfo, lowQualityItem);
			}
		}
		for (int j = 0; j < count2; j++)
		{
			EntitySmartAimInfo entitySmartAimInfo2 = singletonComponent.TargetEntityLockSliderClearTime.get_Item(j);
			AimLockEffectItemMono itemMono2 = GetItemMono(entitySmartAimInfo2.entityId);
			if (j < num4 || itemMono2.EntityID == singletonComponent.MostImportantTarget)
			{
				itemMono2.IsActiveInframe = true;
				itemMono2.UpdatePos(world, itemMono2.EntityID == singletonComponent.MostImportantTarget, entitySmartAimInfo2, lowQualityItem);
			}
		}
		for (int num5 = active_list.Count - 1; num5 >= 0; num5--)
		{
			if (!active_list.get_Item(num5).IsActiveInframe)
			{
				AimLockEffectItemMono aimLockEffectItemMono = active_list.get_Item(num5);
				active_list.RemoveAt(num5);
				if (active_dic.ContainsKey(aimLockEffectItemMono.EntityID))
				{
					active_dic.Remove(aimLockEffectItemMono.EntityID);
				}
				CacheData(aimLockEffectItemMono);
			}
		}
		LinkLineLogic(world, singletonComponent);
	}

	public static void GenerateBezierCurve(Vector3 orginalStart, Vector3 start, Vector3 end, int segments, ref Vector3[] points)
	{
		Vector3 control = start + (start - orginalStart).normalized * Vector3.Distance(start, end);
		points[0] = orginalStart;
		points[1] = start;
		for (int i = 2; i < segments; i++)
		{
			float t = (float)(i - 2) / (float)(segments - 3);
			Vector3 vector = CalculateBezierPoint(start, end, control, t);
			points[i] = vector;
		}
	}

	private static Vector3 CalculateBezierPoint(Vector3 start, Vector3 end, Vector3 control, float t)
	{
		float num = 1f - t;
		float num2 = t * t;
		return num * num * start + 2f * num * t * control + num2 * end;
	}

	private void LinkLineLogic(World world, AimHelperDataComponent AimComp)
	{
		if (LinkLineRenderer == null || !AimComp.GetSmartAimActiveFinal() || AimComp.MostImportantTarget == 0)
		{
			ClearLinePoint();
			return;
		}
		if (!LevelUtils.CheckInOperPhase(world, LevelUtils.GetMatchPhase(world)))
		{
			ClearLinePoint();
			return;
		}
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity == null || !PawnUtil.IsAlive(entity))
		{
			ClearLinePoint();
			return;
		}
		Entity entity2 = world.GetEntity(AimComp.MostImportantTarget);
		if (entity2 == null)
		{
			ClearLinePoint();
			return;
		}
		float3 v = AimHelperSystemUtil.ClientGetAimHelperCenter(entity2);
		Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(entity, world);
		if (currentWeaponEntity == null)
		{
			ClearLinePoint();
			return;
		}
		IWeaponActor entityActor = world.GetEntityActor<IWeaponActor>(currentWeaponEntity);
		if (entityActor == null)
		{
			ClearLinePoint();
			return;
		}
		ISocketActor socketActor = ((entity != null) ? entity.GetEntityActor<IEntityActor>() : null) as ISocketActor;
		Transform transform = null;
		float3 position = float3.zero;
		if (socketActor == null || !socketActor.TryGetSocketPosition("SmartAimStartSocket", out position))
		{
			transform = entityActor.GetSocketTransform("WeaponFireMuzzleFlashSocket", LRWeaponType.RightWeapon);
			if (transform != null)
			{
				position = transform.position.ToFloat3();
			}
		}
		Vector3 vector = position.ToVector3();
		LinkLineRenderer.positionCount = 20;
		Vector3 start = vector + CameraUtil.GetWorldCameraForward(world).ToVector3().normalized * LinkLinelength;
		GenerateBezierCurve(vector, start, v.ToVector3(), 20, ref Points);
		LinkLineRenderer.SetPositions(Points);
	}

	private void ClearLinePoint()
	{
		if (LinkLineRenderer != null)
		{
			LinkLineRenderer.positionCount = 0;
		}
	}

	private AimLockEffectItemMono GetItemMono(uint id)
	{
		if (active_dic.TryGetValue(id, out var value))
		{
			return value;
		}
		if (cache_list.Count > 0)
		{
			AimLockEffectItemMono aimLockEffectItemMono = cache_list.get_Item(cache_list.Count - 1);
			cache_list.RemoveAt(cache_list.Count - 1);
			if (aimLockEffectItemMono != null)
			{
				aimLockEffectItemMono.Init(id);
				AddData(aimLockEffectItemMono);
				return aimLockEffectItemMono;
			}
		}
		AimLockEffectItemMono aimLockEffectItemMono2 = Object.Instantiate(prefab, panel);
		aimLockEffectItemMono2.Init(id);
		AddData(aimLockEffectItemMono2);
		return aimLockEffectItemMono2;
	}

	private AimLockEffectItemMono RemoveData(uint id)
	{
		if (active_dic.ContainsKey(id))
		{
			active_dic.Remove(id);
		}
		for (int num = active_list.Count - 1; num >= 0; num--)
		{
			if (id == active_list.get_Item(num).EntityID)
			{
				AimLockEffectItemMono result = active_list.get_Item(num);
				active_list.RemoveAt(num);
				return result;
			}
		}
		return null;
	}

	private void AddData(AimLockEffectItemMono data)
	{
		if (active_dic != null && active_dic.ContainsKey(data.EntityID))
		{
			AimLockEffectItemMono data2 = RemoveData(data.EntityID);
			CacheData(data2);
		}
		active_dic.Add(data.EntityID, data);
		active_list.Add(data);
	}

	private void CacheData(AimLockEffectItemMono data)
	{
		data.IntoCache();
		cache_list.Add(data);
	}

	private void CacheAllData()
	{
		for (int num = active_list.Count - 1; num >= 0; num--)
		{
			AimLockEffectItemMono data = RemoveData(active_list.get_Item(num).EntityID);
			CacheData(data);
		}
	}
}

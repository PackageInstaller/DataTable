#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.UIFramework;
using CustomGamePlay;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class DamageTextPanelController : APanelController
{
	private class DamageInfo : IRecycle
	{
		public DamageTextPanelController owner;

		public DamageTextItemView damageText;

		public DamageIconItemView damageIcon;

		public DamageInfoItemView damageInfo;

		public DamageTextAnimView damageTextAnim;

		public float LifeTime;

		public Vector3 KeepPos;

		public float AnimHorizontalCoe;

		public float AnimVerticalCoe;

		public int dirHorizontal;

		public int dirVertical;

		private bool hasIcon;

		public void OnGet()
		{
		}

		public void OnRelease()
		{
			hasIcon = false;
			KeepPos = Vector3.zero;
			LifeTime = 0f;
			AnimHorizontalCoe = 0f;
			AnimVerticalCoe = 0f;
			if (damageText != null)
			{
				owner.ReleaseDamageTextItemView(damageText);
				damageText = null;
			}
			if (damageIcon != null)
			{
				owner.ReleaseDamageIconItemView(damageIcon);
				damageIcon = null;
			}
			if (damageInfo != null)
			{
				owner.ReleaseDamageInfoItemView(damageInfo);
				damageInfo = null;
			}
			if (damageTextAnim != null)
			{
				owner.ReleaseDamageTextAnimView(damageTextAnim);
				damageTextAnim = null;
			}
			owner = null;
		}

		public void OnDestroy()
		{
		}

		public void UpdatePosition(Vector3 position)
		{
			if (damageText != null)
			{
				position.x *= AnimHorizontalCoe;
				position.y *= AnimVerticalCoe;
				damageText.rectTrans.localPosition = position;
				if (hasIcon)
				{
					damageIcon.rectTrans.localPosition = position;
				}
			}
		}

		public void SyncTransform()
		{
			if (hasIcon && damageText != null)
			{
				Vector3 localPosition = damageText.text.rectTransform.localPosition;
				float x = localPosition.x + (damageText.TextDeltaSize.x + damageIcon.iconList.rectTrans.sizeDelta.x) * 0.5f;
				float y = localPosition.y;
				damageIcon.iconList.rectTrans.localPosition = new Vector2(x, y);
				damageIcon.iconList.rectTrans.localScale = damageText.text.rectTransform.localScale;
			}
		}

		private float GetRandomCoe(List<Vector2> randomRange)
		{
			if (randomRange.Count == 0)
			{
				return 1f;
			}
			int count = randomRange.Count;
			int index = Random.Range(0, count);
			Vector2 vector = randomRange.get_Item(index);
			return Random.Range(vector.x, vector.y);
		}

		private bool ShouldSpawnDamageTextAnim(FCreateDamageTextInfo info)
		{
			if (Time.time - owner.LastSpawnDamageTextAnimTime < owner.SpawnDamageTextAnimInterval)
			{
				return false;
			}
			if (info.DamageNum > owner.SecondMinThisDamage)
			{
				return true;
			}
			return false;
		}

		private bool ShouldSpawnDamageInfoItem(FCreateDamageTextInfo info)
		{
			if (info.IsCritical || info.HasArmorPiercing || info.IsDamageCorrectCoeHigh || info.IsAlreadyPenetrated || info.IsZeroDamage || info.IsLargeDistanceAttenuation || info.IsLowFinalDamageMultiplier || info.IsPartBreak || info.IsAbsorb)
			{
				return true;
			}
			return false;
		}

		public void SetDamage(FCreateDamageTextInfo info, List<int> gameTags, DamageTextPanelController inOwner)
		{
			if (inOwner.ObsoleteDamageText)
			{
				damageText = inOwner.GetDamageTextItemView(this);
				damageText.gameObject.SetActive(value: true);
			}
			LifeTime = 0f;
			AnimHorizontalCoe = 0f;
			AnimVerticalCoe = 0f;
			dirHorizontal = Random.Range(0, 2);
			dirVertical = Random.Range(0, 2);
			KeepPos = Vector3.zero;
			Camera main = Camera.main;
			Vector3 worldPos = GetWorldPos(info, inOwner, main);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(inOwner.panelRect, UIUtils.GetWorldPosScreenPosWithMainCamera(worldPos), MonoSingleton<UIViewManager>.Instance.GetUICamera(), out var localPoint);
			if (inOwner.ObsoleteDamageText)
			{
				damageText.rectTrans.localPosition = localPoint;
				damageText.SetDamage(info.DamageNum);
			}
			KeepPos = worldPos;
			if (ShouldSpawnDamageInfoItem(info))
			{
				SpawnAndSetDamageInfoItemView(info, inOwner);
			}
			if (ShouldSpawnDamageTextAnim(info))
			{
				SpawnAndSetDamageTextAnimView(info, inOwner);
			}
			if (!inOwner.ObsoleteDamageText)
			{
				return;
			}
			if (inOwner.bIsOpenDebug)
			{
				SetDamageText_Debug(inOwner);
			}
			else
			{
				_ = string.Empty;
				_ = string.Empty;
				int hitTypeMask = info.HitTypeMask;
				EDamageTextType damageType = EDamageTextType.Normal;
				if (!HitTypeMask.HitMaskHasEnum(hitTypeMask, EFireColliderHardness.Armor) || info.bPenetrateArmor)
				{
					if (HitTypeMask.HitMaskHasEnum(hitTypeMask, EFireColliderHardness.Weak))
					{
						damageType = EDamageTextType.WeakState;
						damageText.PlayAnim("DamageTextWeak");
						AnimHorizontalCoe = GetRandomCoe(inOwner.WeakStateHorizontal);
						AnimVerticalCoe = GetRandomCoe(inOwner.WeakStateVertical);
					}
					else if (HitTypeMask.HitMaskHasEnum(hitTypeMask, EFireColliderHardness.Normal))
					{
						damageType = EDamageTextType.Normal;
						damageText.PlayAnim("DamageTextNormal");
						AnimHorizontalCoe = GetRandomCoe(inOwner.NormalStateHorizontal);
						AnimVerticalCoe = GetRandomCoe(inOwner.NormalStateVertical);
					}
					else if (HitTypeMask.HitMaskHasEnum(hitTypeMask, EFireColliderHardness.Hard))
					{
						damageType = EDamageTextType.HardState;
						damageText.PlayAnim("DamageTextHard");
						AnimHorizontalCoe = GetRandomCoe(inOwner.HardStateHorizontal);
						AnimVerticalCoe = GetRandomCoe(inOwner.HardStateVertical);
					}
					else
					{
						damageText.PlayAnim("DamageTextNormal");
						AnimHorizontalCoe = GetRandomCoe(inOwner.NormalStateHorizontal);
						AnimVerticalCoe = GetRandomCoe(inOwner.NormalStateVertical);
					}
				}
				else
				{
					damageType = EDamageTextType.ArmorState;
					damageText.PlayAnim("DamageTextArmor");
					AnimHorizontalCoe = GetRandomCoe(inOwner.ArmorStateHorizontal);
					AnimVerticalCoe = GetRandomCoe(inOwner.ArmorStateVertical);
				}
				damageText.SetDamageType(damageType);
				_ = inOwner.bIsOpenDebugDamageTextAnimation;
			}
			SetDamageIcon(info, gameTags, inOwner);
		}

		private void SpawnAndSetDamageInfoItemView(FCreateDamageTextInfo info, DamageTextPanelController inOwner)
		{
			damageInfo = inOwner.GetDamageInfoItemView(this);
			damageInfo.gameObject.SetActive(value: true);
			damageInfo.SetDamageType(info);
			damageInfo.anim?.Play();
			damageInfo.rectTrans.localScale = Vector3.one;
		}

		private void SpawnAndSetDamageTextAnimView(FCreateDamageTextInfo info, DamageTextPanelController inOwner)
		{
			DamageTextAnimView damageTextAnimView = inOwner.GetDamageTextAnimView(this);
			if (!(damageTextAnimView == null))
			{
				inOwner.LastSpawnDamageTextAnimTime = Time.time;
				damageTextAnim = damageTextAnimView;
				damageTextAnim.gameObject.SetActive(value: true);
				damageTextAnim.SetDamageType(info);
				damageTextAnim.anim?.Play();
				damageTextAnim.rectTrans.localScale = Vector3.one;
			}
		}

		private Vector3 GetWorldPos(FCreateDamageTextInfo info, DamageTextPanelController inOwner, Camera mainCamera)
		{
			Vector3 result = Vector3.zero;
			if (mainCamera != null)
			{
				Transform transform = mainCamera.transform;
				if (info.damageType == 1)
				{
					result = info.worldPos + transform.up * inOwner.PointBiasWorldSpace.y + transform.forward * inOwner.PointBiasWorldSpace.z + transform.right * inOwner.PointBiasWorldSpace.x;
				}
				else if (info.damageType == 2)
				{
					result = info.worldPos + transform.up * inOwner.RadicalBiasWorldSpace.y + transform.forward * inOwner.RadicalBiasWorldSpace.z + transform.right * inOwner.RadicalBiasWorldSpace.x;
				}
				else if (info.damageType == 0)
				{
					result = info.worldPos;
				}
			}
			return result;
		}

		private void SetDamageText_Debug(DamageTextPanelController inOwner)
		{
			damageText.SetDamageType(inOwner.DebugDamageTextType);
			if (inOwner.DebugDamageTextType == EDamageTextType.Critical)
			{
				damageText.PlayAnim("DamageTextCritical");
				AnimHorizontalCoe = GetRandomCoe(inOwner.CriticalStateHorizontal);
				AnimVerticalCoe = GetRandomCoe(inOwner.CriticalStateVertical);
			}
			else if (inOwner.DebugDamageTextType == EDamageTextType.Normal)
			{
				damageText.PlayAnim("DamageTextNormal");
				AnimHorizontalCoe = GetRandomCoe(inOwner.NormalStateHorizontal);
				AnimVerticalCoe = GetRandomCoe(inOwner.NormalStateVertical);
			}
			else if (inOwner.DebugDamageTextType == EDamageTextType.TreatmentState)
			{
				damageText.PlayAnim("DamageTextHeal");
				AnimHorizontalCoe = GetRandomCoe(inOwner.TreatmentStateHorizontal);
				AnimVerticalCoe = GetRandomCoe(inOwner.TreatmentStateVertical);
			}
			else if (inOwner.DebugDamageTextType == EDamageTextType.WeakState)
			{
				damageText.PlayAnim("DamageTextWeak");
				AnimHorizontalCoe = GetRandomCoe(inOwner.WeakStateHorizontal);
				AnimVerticalCoe = GetRandomCoe(inOwner.WeakStateVertical);
			}
			else if (inOwner.DebugDamageTextType == EDamageTextType.HardState)
			{
				damageText.PlayAnim("DamageTextHard");
				AnimHorizontalCoe = GetRandomCoe(inOwner.HardStateHorizontal);
				AnimVerticalCoe = GetRandomCoe(inOwner.HardStateVertical);
			}
			else if (inOwner.DebugDamageTextType == EDamageTextType.ArmorState)
			{
				damageText.PlayAnim("DamageTextArmor");
				AnimHorizontalCoe = GetRandomCoe(inOwner.ArmorStateHorizontal);
				AnimVerticalCoe = GetRandomCoe(inOwner.ArmorStateVertical);
			}
		}

		private void SetDamageIcon(FCreateDamageTextInfo info, List<int> gameTags, DamageTextPanelController inOwner)
		{
			List<int> list = CollectionPool<List<int>, int>.Get();
			if (gameTags != null)
			{
				foreach (int gameTag in gameTags)
				{
					if (gameTag != 0)
					{
						GamePlayTagConfig gamePlayTagConfig = PbConfigManager.GetTables().TBGamePlayTagConfig.Get(gameTag);
						if (gamePlayTagConfig == null)
						{
							Log.Error($"[E] DamageTextPanel GamePlayTag Error {gameTag}");
						}
						else if (gamePlayTagConfig.Icon != 0 && !list.Contains(gamePlayTagConfig.Icon))
						{
							list.Add(gamePlayTagConfig.Icon);
						}
					}
				}
			}
			if (list.Count > 0)
			{
				hasIcon = true;
				damageIcon = inOwner.GetDamageIconItemView(this);
				foreach (int item in list)
				{
					Image component = damageIcon.iconList.AddListItem().GetComponent<Image>();
					UIUtils.SetImageAsync(item, component);
				}
				damageIcon.iconList.SetListReposition(immediately: true);
			}
			CollectionPool<List<int>, int>.Release(list);
		}
	}

	private HudState _hudState = HudState.GameResultHideUI | HudState.PlotHideUI | HudState.TimelineHideUI;

	public const string DamageTextItem = "DamageTextItem";

	public const string DamageIconItem = "DamageIconItem";

	public const string DamageInfoItem = "DamageInfoItem";

	public const string DamageTextAnim = "DamageTextAnim";

	[Header("策划配置-单次伤害数字的最小生成间隔时间(秒)")]
	public float SpawnDamageTextAnimInterval = 0.25f;

	[HideInInspector]
	public float LastSpawnDamageTextAnimTime;

	[Header("策划配置-第二档的单次伤害阈值")]
	public int SecondMinThisDamage = 10;

	[Header("策划配置-显示位置的偏移量(世界空间)-点伤")]
	public Vector3 PointBiasWorldSpace;

	[Header("策划配置-显示位置的偏移量(世界空间)-范围伤害")]
	public Vector3 RadicalBiasWorldSpace;

	[Header("策划配置-普通水平动画随机系数")]
	public List<Vector2> NormalStateHorizontal;

	[Header("策划配置-普通垂直动画随机系数")]
	public List<Vector2> NormalStateVertical;

	[Header("策划配置-暴击水平动画随机系数")]
	public List<Vector2> CriticalStateHorizontal;

	[Header("策划配置-暴击垂直动画随机系数")]
	public List<Vector2> CriticalStateVertical;

	[Header("策划配置-治疗水平动画随机系数")]
	public List<Vector2> TreatmentStateHorizontal;

	[Header("策划配置-治疗垂直动画随机系数")]
	public List<Vector2> TreatmentStateVertical;

	[Header("策划配置-弱化水平动画随机系数")]
	public List<Vector2> WeakStateHorizontal;

	[Header("策划配置-弱化水平动画随机系数")]
	public List<Vector2> WeakStateVertical;

	[Header("策划配置-加固(Hard)水平动画随机系数")]
	public List<Vector2> HardStateHorizontal;

	[Header("策划配置-加固(Hard)水平动画随机系数")]
	public List<Vector2> HardStateVertical;

	[Header("策划配置-护甲(Armor)水平动画随机系数")]
	public List<Vector2> ArmorStateHorizontal;

	[Header("策划配置-护甲(Armor)水平动画随机系数")]
	public List<Vector2> ArmorStateVertical;

	[Header("调试-是否开启调试")]
	public bool bIsOpenDebug;

	[Header("调试-输出伤害数字动画信息,Debug索引[DamageText]")]
	public bool bIsOpenDebugDamageTextAnimation;

	[Header("调试-当前强制选择的伤害数字类型(仅在开启调试下有效)")]
	public EDamageTextType DebugDamageTextType;

	[Header("Panel自身的RectTransform")]
	public RectTransform panelRect;

	[Header("数字移动范围")]
	public Vector2 textMoveRange;

	[Header("数字水平移动曲线")]
	public AnimationCurve textCurveHorizontal;

	[Header("数字垂直移动曲线")]
	public AnimationCurve textCurveVertical;

	[Header("伤害数字模板预制体")]
	public GameObject damageTextPrefab;

	[Header("伤害icon模板预制体")]
	public GameObject damageIconPrefab;

	[Header("伤害信息模板预制体")]
	public GameObject damageInfoPrefab;

	[Header("伤害信息模板预制体")]
	public RectTransform DamageInfoPrefabRectTransform;

	[Header("伤害小数字模板预制体")]
	public GameObject damageTextAnimPrefab;

	[Header("伤害小数字板预制体")]
	public RectTransform DamageTextAnimPrefabRectTransform;

	[Header("打开弃用的伤害数字")]
	public bool ObsoleteDamageText;

	private Camera curMainCamera;

	private List<DamageInfo> runningDamageInfos;

	private List<DamageTextItemView> damageTextItemPool;

	private List<DamageIconItemView> damageIconItemPool;

	private List<DamageInfoItemView> damageInfoItemPool;

	private List<DamageTextAnimView> damageTextAnimPool;

	private static int DefaultInfoPoolSize = 30;

	private static int DefaultTextPoolSize = 30;

	private static int DefaultIconPoolSize = 15;

	private static int DefaultTextAnimPoolSize = 15;

	private int _currentFrameCount;

	private List<FCreateDamageTextInfo> _cachedCreateDamageTextInfo = new List<FCreateDamageTextInfo>();

	private List<List<int>> _cachedCreateDamageGameTags = new List<List<int>>();

	private MonoDamageTextPanelController monoData;

	protected override void OnOpen()
	{
		damageTextItemPool = CollectionPool<List<DamageTextItemView>, DamageTextItemView>.Get();
		damageIconItemPool = CollectionPool<List<DamageIconItemView>, DamageIconItemView>.Get();
		damageInfoItemPool = CollectionPool<List<DamageInfoItemView>, DamageInfoItemView>.Get();
		damageTextAnimPool = CollectionPool<List<DamageTextAnimView>, DamageTextAnimView>.Get();
		runningDamageInfos = CollectionPool<List<DamageInfo>, DamageInfo>.Get();
		InitDamageTextPool();
		Signals.Get<CreateDamageTextSignal>().AddListener(OnCreateDamageText);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		curMainCamera = Camera.main;
		AddUpdate();
		AddLateUpdate();
	}

	protected override void OnClose()
	{
		PoolService poolService = MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IService>("NewPoolService") as PoolService;
		Signals.Get<CreateDamageTextSignal>().RemoveListener(OnCreateDamageText);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		if (poolService != null)
		{
			if (runningDamageInfos != null)
			{
				foreach (DamageInfo runningDamageInfo in runningDamageInfos)
				{
					GenericPool<DamageInfo>.Release(runningDamageInfo);
					if (runningDamageInfo.damageText != null)
					{
						poolService.GetDefault().Release(runningDamageInfo.damageText.gameObject);
					}
				}
				CollectionPool<List<DamageInfo>, DamageInfo>.Release(runningDamageInfos);
				runningDamageInfos = null;
			}
			if (damageTextItemPool != null)
			{
				foreach (DamageTextItemView item in damageTextItemPool)
				{
					if (item != null)
					{
						poolService.GetDefault().Release(item.gameObject);
					}
				}
				CollectionPool<List<DamageTextItemView>, DamageTextItemView>.Release(damageTextItemPool);
				damageTextItemPool = null;
			}
			if (damageIconItemPool != null)
			{
				foreach (DamageIconItemView item2 in damageIconItemPool)
				{
					if (item2 != null)
					{
						poolService.GetDefault().Release(item2.gameObject);
					}
				}
				CollectionPool<List<DamageIconItemView>, DamageIconItemView>.Release(damageIconItemPool);
				damageIconItemPool = null;
			}
			if (damageInfoItemPool != null)
			{
				foreach (DamageInfoItemView item3 in damageInfoItemPool)
				{
					if (item3 != null)
					{
						poolService.GetDefault().Release(item3.gameObject);
					}
				}
				CollectionPool<List<DamageInfoItemView>, DamageInfoItemView>.Release(damageInfoItemPool);
				damageInfoItemPool = null;
			}
			if (damageTextAnimPool != null)
			{
				foreach (DamageTextAnimView item4 in damageTextAnimPool)
				{
					if (item4 != null)
					{
						poolService.GetDefault().Release(item4.gameObject);
					}
				}
				CollectionPool<List<DamageTextAnimView>, DamageTextAnimView>.Release(damageTextAnimPool);
				damageTextAnimPool = null;
			}
		}
		RemoveUpdate();
		RemoveLateUpdate();
	}

	protected override void OnUpdate()
	{
		UpdateActiveDamageUI();
	}

	protected override void OnLateUpdate()
	{
		HandleCachedDamageInfosAtLast();
		LateAdjustDamageTextPos();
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

	public void SetOrCreateDamageInfo(FCreateDamageTextInfo info, List<int> gameTags)
	{
		DamageInfo damageInfo = GenericPool<DamageInfo>.Get();
		damageInfo.owner = this;
		damageInfo.SetDamage(info, gameTags, this);
		runningDamageInfos.Add(damageInfo);
	}

	private void InitDamageTextPool()
	{
		PoolService poolService = MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IService>("NewPoolService") as PoolService;
		if (ObsoleteDamageText)
		{
			for (int i = 0; i < DefaultTextPoolSize; i++)
			{
				DamageTextItemView component = poolService.GetDefault().Spawn("DamageTextItem", transform).GetGameObject()
					.GetComponent<DamageTextItemView>();
				ReleaseDamageTextItemView(component);
			}
			for (int j = 0; j < DefaultIconPoolSize; j++)
			{
				DamageIconItemView component2 = poolService.GetDefault().Spawn("DamageIconItem", transform).GetGameObject()
					.GetComponent<DamageIconItemView>();
				ReleaseDamageIconItemView(component2);
			}
		}
		for (int k = 0; k < DefaultInfoPoolSize; k++)
		{
			DamageInfoItemView component3 = poolService.GetDefault().Spawn("DamageInfoItem", transform).GetGameObject()
				.GetComponent<DamageInfoItemView>();
			ReleaseDamageInfoItemView(component3);
		}
		for (int l = 0; l < DefaultTextAnimPoolSize; l++)
		{
			DamageTextAnimView component4 = poolService.GetDefault().Spawn("DamageTextAnim", transform).GetGameObject()
				.GetComponent<DamageTextAnimView>();
			ReleaseDamageTextAnimView(component4);
		}
	}

	private void UpdateActiveDamageUI()
	{
		for (int num = runningDamageInfos.Count - 1; num >= 0; num--)
		{
			DamageInfo damageInfo = runningDamageInfos.get_Item(num);
			damageInfo.LifeTime += Time.deltaTime;
			bool num2 = (damageInfo.damageInfo != null && damageInfo.damageInfo.anim.isPlaying) || (ObsoleteDamageText && damageInfo.damageText != null && damageInfo.damageText.anim.isPlaying) || (damageInfo.damageTextAnim != null && damageInfo.damageTextAnim.anim.isPlaying);
			bool flag = !num2;
			if (num2)
			{
				UpdateDamageTextView(damageInfo);
				UpdateDamageInfoView(damageInfo);
			}
			if (flag)
			{
				GenericPool<DamageInfo>.Release(damageInfo);
				runningDamageInfos.RemoveAt(num);
			}
		}
	}

	private void UpdateDamageTextView(DamageInfo damageInfo)
	{
		if (damageInfo.damageText != null && damageInfo.damageText.text != null)
		{
			float num = Mathf.Clamp01(textCurveHorizontal.Evaluate(damageInfo.LifeTime));
			float num2 = Mathf.Clamp01(textCurveVertical.Evaluate(damageInfo.LifeTime));
			float x = ((damageInfo.dirHorizontal == 0) ? (textMoveRange.x * num) : (textMoveRange.x * (0f - num)));
			float y = ((damageInfo.dirVertical == 0) ? (textMoveRange.y * num2) : (textMoveRange.y * (0f - num2)));
			damageInfo.damageText.text.rectTransform.localPosition = new Vector3(x, y, 0f);
		}
	}

	private void UpdateDamageInfoView(DamageInfo damageInfo)
	{
	}

	private void LateAdjustDamageTextPos()
	{
		for (int num = runningDamageInfos.Count - 1; num >= 0; num--)
		{
			DamageInfo damageInfo = runningDamageInfos.get_Item(num);
			AdjustPosByAnimAndRandomCoe(damageInfo);
		}
	}

	private void AdjustPosByAnimAndRandomCoe(DamageInfo damageInfo)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(panelRect, UIUtils.GetWorldPosScreenPosWithMainCamera(damageInfo.KeepPos), MonoSingleton<UIViewManager>.Instance.GetUICamera(), out var localPoint);
		damageInfo.UpdatePosition(localPoint);
		if (curMainCamera.WorldToViewportPoint(damageInfo.KeepPos).z > 0f)
		{
			if (damageInfo.damageText != null)
			{
				damageInfo.damageText.transform.localScale = Vector3.one;
			}
			if (damageInfo.damageIcon != null)
			{
				damageInfo.damageIcon.transform.localScale = Vector3.one;
			}
			damageInfo.SyncTransform();
		}
		else
		{
			if (damageInfo.damageText != null)
			{
				damageInfo.damageText.transform.localScale = Vector3.zero;
			}
			if (damageInfo.damageIcon != null)
			{
				damageInfo.damageIcon.transform.localScale = Vector3.zero;
			}
		}
	}

	private float GetRandomCoe(List<Vector2> randomRange)
	{
		if (randomRange.Count == 0)
		{
			return 1f;
		}
		int count = randomRange.Count;
		int index = Random.Range(0, count);
		Vector2 vector = randomRange.get_Item(index);
		return Random.Range(vector.x, vector.y);
	}

	private void OnCreateDamageText(FCreateDamageTextInfo info, List<int> gameTags)
	{
		AddToCachedDamageInfos(info, gameTags);
	}

	private void AddToCachedDamageInfos(FCreateDamageTextInfo info, List<int> gameTags)
	{
		_currentFrameCount = Time.frameCount;
		_cachedCreateDamageTextInfo.Add(info);
		if (gameTags == null)
		{
			gameTags = new List<int>(0);
		}
		_cachedCreateDamageGameTags.Add(gameTags);
	}

	private void CleanUpCachedDamageInfos()
	{
		_cachedCreateDamageTextInfo.Clear();
		_cachedCreateDamageGameTags.Clear();
	}

	private void HandleCachedDamageInfosAtLast()
	{
		if (_cachedCreateDamageTextInfo.Count == 0)
		{
			return;
		}
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < _cachedCreateDamageTextInfo.Count; i++)
		{
			FCreateDamageTextInfo fCreateDamageTextInfo = _cachedCreateDamageTextInfo.get_Item(i);
			int num3 = -1;
			if (fCreateDamageTextInfo.IsPartBreak)
			{
				num3 = 7;
			}
			else if (fCreateDamageTextInfo.IsAbsorb)
			{
				num3 = 7;
			}
			else if (fCreateDamageTextInfo.IsZeroDamage)
			{
				num3 = 6;
			}
			else if (fCreateDamageTextInfo.IsLargeDistanceAttenuation)
			{
				num3 = 5;
			}
			else if (fCreateDamageTextInfo.IsLowFinalDamageMultiplier)
			{
				num3 = 4;
			}
			else if (fCreateDamageTextInfo.IsCritical)
			{
				num3 = 3;
			}
			else if (fCreateDamageTextInfo.HasArmorPiercing)
			{
				num3 = 2;
			}
			else if (fCreateDamageTextInfo.IsDamageCorrectCoeHigh)
			{
				num3 = 1;
			}
			else if (fCreateDamageTextInfo.IsAlreadyPenetrated)
			{
				num3 = 0;
			}
			if (num3 > num2)
			{
				num2 = num3;
				num = i;
			}
		}
		if (num == -1)
		{
			num = 0;
		}
		SetOrCreateDamageInfo(_cachedCreateDamageTextInfo.get_Item(num), _cachedCreateDamageGameTags.get_Item(num));
		CleanUpCachedDamageInfos();
	}

	private DamageTextItemView GetDamageTextItemView(DamageInfo info)
	{
		DamageTextItemView damageTextItemView;
		if (damageTextItemPool.Count == 0)
		{
			damageTextItemView = Object.Instantiate(damageTextPrefab).GetComponent<DamageTextItemView>();
			damageTextItemView.transform.SetParent(transform);
		}
		else
		{
			int index = damageTextItemPool.Count - 1;
			damageTextItemView = damageTextItemPool.get_Item(index);
			damageTextItemPool.RemoveAt(index);
		}
		damageTextItemView.gameObject.SetActive(value: true);
		return damageTextItemView;
	}

	private void ReleaseDamageTextItemView(DamageTextItemView instance)
	{
		instance.OnRelease();
		damageTextItemPool.Add(instance);
	}

	private DamageInfoItemView GetDamageInfoItemView(DamageInfo info)
	{
		DamageInfoItemView damageInfoItemView;
		if (damageInfoItemPool.Count == 0)
		{
			damageInfoItemView = Object.Instantiate(damageInfoPrefab).GetComponent<DamageInfoItemView>();
			damageInfoItemView.transform.SetParent(transform);
		}
		else
		{
			int index = damageInfoItemPool.Count - 1;
			damageInfoItemView = damageInfoItemPool.get_Item(index);
			damageInfoItemPool.RemoveAt(index);
		}
		RectTransform component = damageInfoItemView.gameObject.GetComponent<RectTransform>();
		CopyRectTransformPosition(DamageInfoPrefabRectTransform, component);
		damageInfoItemView.gameObject.SetActive(value: true);
		damageInfoItemView.transform.SetAsLastSibling();
		return damageInfoItemView;
	}

	private DamageTextAnimView GetDamageTextAnimView(DamageInfo info)
	{
		DamageTextAnimView damageTextAnimView;
		if (damageTextAnimPool.Count == 0)
		{
			damageTextAnimView = Object.Instantiate(damageTextAnimPrefab).GetComponent<DamageTextAnimView>();
			damageTextAnimView.transform.SetParent(transform);
		}
		else
		{
			int index = damageTextAnimPool.Count - 1;
			damageTextAnimView = damageTextAnimPool.get_Item(index);
			damageTextAnimPool.RemoveAt(index);
		}
		RectTransform component = damageTextAnimView.gameObject.GetComponent<RectTransform>();
		CopyRectTransformPosition(DamageTextAnimPrefabRectTransform, component);
		damageTextAnimView.gameObject.SetActive(value: true);
		damageTextAnimView.transform.SetAsLastSibling();
		return damageTextAnimView;
	}

	private void CopyRectTransformPosition(RectTransform source, RectTransform target)
	{
		target.anchorMin = source.anchorMin;
		target.anchorMax = source.anchorMax;
		target.anchoredPosition = source.anchoredPosition;
	}

	private void ReleaseDamageInfoItemView(DamageInfoItemView instance)
	{
		instance.OnRelease();
		damageInfoItemPool.Add(instance);
	}

	private void ReleaseDamageTextAnimView(DamageTextAnimView instance)
	{
		instance.OnRelease();
		damageTextAnimPool.Add(instance);
	}

	private DamageIconItemView GetDamageIconItemView(DamageInfo info)
	{
		DamageIconItemView damageIconItemView;
		if (damageIconItemPool.Count == 0)
		{
			damageIconItemView = Object.Instantiate(damageIconPrefab).GetComponent<DamageIconItemView>();
			damageIconItemView.transform.SetParent(transform);
		}
		else
		{
			int index = damageIconItemPool.Count - 1;
			damageIconItemView = damageIconItemPool.get_Item(index);
			damageIconItemPool.RemoveAt(index);
		}
		damageIconItemView.gameObject.SetActive(value: true);
		return damageIconItemView;
	}

	private void ReleaseDamageIconItemView(DamageIconItemView instance)
	{
		instance.OnRelease();
		damageIconItemPool.Add(instance);
	}

	protected override void AddMonoData()
	{
		monoData = GetComponent<MonoDamageTextPanelController>();
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}

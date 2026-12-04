using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class GetHitHudPanel : APanelController
{
	private class FDamagePointerInfo
	{
		public UICenterSignController damageController;

		public Animation anim;

		public float TimeHandler;

		public uint CasterId;
	}

	private MonoGetHitHudPanel monoData;

	[Header("屏幕闪动曲线-横轴代表时间，纵轴代表图片alpha强度")]
	public AnimationCurve ImgVignetteCurve;

	private float ImgVignetteTimeHandle;

	[Header("屏幕受击指示器-模板(需要拖动配置)")]
	public GameObject DamagePointerTemplate;

	[Header("屏幕受击指示器-池位置（需要拖动配置）")]
	public GameObject DamagePointerPoolParent;

	[Header("屏幕受击指示器-活跃列表位置（需要拖动配置）")]
	public GameObject DamagePointerActiveParent;

	[Header("屏幕受击指示器-横轴代表时间，纵轴代表进度条的填充度")]
	public AnimationCurve ImgUIDamagePointerCurve;

	[Header("屏幕受击指示器距中心的距离")]
	public float DamagePointerDistanceToCenter;

	[Header("屏幕受击效果消失时间")]
	public float DamagePointerDuration = 1.5f;

	private const int DamagePointerPoolSize = 5;

	private List<FDamagePointerInfo> DamagePointerPool = new List<FDamagePointerInfo>();

	private List<FDamagePointerInfo> ActiveDamagePointer = new List<FDamagePointerInfo>();

	protected override void OnUpdate()
	{
		if (MonoSingleton<UIViewManager>.Instance.IsWorldValid)
		{
			UpdateImgVignette();
			UpdateDamagePointerEffect();
		}
	}

	protected override void OnOpen()
	{
		ImgVignetteTimeHandle = 1000f;
		Signals.Get<PlayerGetHitSignal>().AddListener(OnGetHit);
		DamagePointerTemplate.SetActive(value: false);
		for (int i = 0; i < 5; i++)
		{
			GameObject gameObject = Object.Instantiate(DamagePointerTemplate, DamagePointerPoolParent.transform);
			gameObject.SetActive(value: true);
			FDamagePointerInfo item = new FDamagePointerInfo
			{
				damageController = gameObject.GetComponent<UICenterSignController>(),
				anim = gameObject.GetComponent<Animation>()
			};
			DamagePointerPool.Add(item);
		}
		AddUpdate();
	}

	protected override void OnClose()
	{
		ClearPool();
		Signals.Get<PlayerGetHitSignal>().RemoveListener(OnGetHit);
		RemoveUpdate();
	}

	private void ClearPool()
	{
		foreach (FDamagePointerInfo item in ActiveDamagePointer)
		{
			if (item.damageController != null)
			{
				Object.Destroy(item.damageController.gameObject);
			}
		}
		foreach (FDamagePointerInfo item2 in DamagePointerPool)
		{
			if (item2.damageController != null)
			{
				Object.Destroy(item2.damageController.gameObject);
			}
		}
		ActiveDamagePointer.Clear();
		DamagePointerPool.Clear();
	}

	private void UpdateImgVignette()
	{
		ImgVignetteTimeHandle += Time.deltaTime;
		Color color = monoData.imgvignette.color;
		color.a = ImgVignetteCurve.Evaluate(ImgVignetteTimeHandle);
		monoData.imgvignette.color = color;
	}

	private void UpdateDamagePointerEffect()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity? entity = PawnUtil.LocalRoleEntity(world);
		if (((entity != null) ? entity.GetComponent<BaseCombatActorComponent>() : null) == null)
		{
			return;
		}
		Vector3 vector = CameraUtil.GetWorldCameraPosition(world).ToVector3();
		for (int num = ActiveDamagePointer.Count - 1; num >= 0; num--)
		{
			FDamagePointerInfo damagePointerInfo = ActiveDamagePointer.get_Item(num);
			damagePointerInfo.TimeHandler += Time.deltaTime;
			Entity entity2 = world.GetEntity(damagePointerInfo.CasterId);
			if (entity2 == null)
			{
				RecycleDamagePointer(ref damagePointerInfo);
				ActiveDamagePointer.RemoveAt(num);
			}
			else
			{
				BaseCombatActorComponent component = entity2.GetComponent<BaseCombatActorComponent>();
				if (component != null)
				{
					Vector3 normalized = (component.BaseCombatActor.GetLogicPos().ToVector3() - vector).normalized;
					Vector3 playerForward = CameraUtil.GetPlayerLogicAimRotationQua(PawnUtil.LocalRoleEntity(world)).ToQuaternion() * Vector3.forward;
					damagePointerInfo.damageController.SetDirection(playerForward, normalized);
					if (damagePointerInfo.TimeHandler >= DamagePointerDuration)
					{
						RecycleDamagePointer(ref damagePointerInfo);
						ActiveDamagePointer.RemoveAt(num);
					}
					else
					{
						ActiveDamagePointer.set_Item(num, damagePointerInfo);
					}
				}
			}
		}
	}

	private void OnGetHit(FPlayerGetHitToUIInfo playerGetHitInfo)
	{
		ImgVignetteTimeHandle = 0f;
		CreateOneDamagePointer(playerGetHitInfo.CasterId);
	}

	private FDamagePointerInfo CreateOneDamagePointer(uint casterId)
	{
		FDamagePointerInfo fDamagePointerInfo;
		if (DamagePointerPool.Count > 0)
		{
			fDamagePointerInfo = DamagePointerPool.get_Item(DamagePointerPool.Count - 1);
			DamagePointerPool.RemoveAt(DamagePointerPool.Count - 1);
		}
		else if (ActiveDamagePointer.Count > 0)
		{
			fDamagePointerInfo = ActiveDamagePointer.get_Item(0);
			if (fDamagePointerInfo != null)
			{
				ActiveDamagePointer.RemoveAt(0);
			}
			if (fDamagePointerInfo.anim.isPlaying)
			{
				fDamagePointerInfo.anim.Stop();
				fDamagePointerInfo.anim.Rewind();
			}
		}
		else
		{
			GameObject gameObject = Object.Instantiate(DamagePointerTemplate, DamagePointerPoolParent.transform);
			gameObject.SetActive(value: true);
			fDamagePointerInfo = new FDamagePointerInfo
			{
				damageController = gameObject.GetComponent<UICenterSignController>(),
				anim = gameObject.GetComponent<Animation>()
			};
		}
		fDamagePointerInfo.damageController.CanvasGroup.alpha = 1f;
		fDamagePointerInfo.damageController.ToggleSleep(value: false);
		fDamagePointerInfo.CasterId = casterId;
		fDamagePointerInfo.TimeHandler = 0f;
		fDamagePointerInfo.anim.Play();
		ActiveDamagePointer.Add(fDamagePointerInfo);
		return fDamagePointerInfo;
	}

	private void RecycleDamagePointer(ref FDamagePointerInfo damagePointerInfo)
	{
		damagePointerInfo.damageController.ToggleSleep(value: true);
		damagePointerInfo.damageController.CanvasGroup.alpha = 0f;
		damagePointerInfo.TimeHandler = 0f;
		DamagePointerPool.Add(damagePointerInfo);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoGetHitHudPanel>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}

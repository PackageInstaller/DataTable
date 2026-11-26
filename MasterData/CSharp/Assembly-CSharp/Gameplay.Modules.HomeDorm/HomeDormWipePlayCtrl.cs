using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Azur.Gameplay.Units.World;
using Lens.Framework.Extension;
using Lens.Gameplay.DormProcess;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Gameplay.Modules.HomeDorm;

public class HomeDormWipePlayCtrl : BaseHomeDormPlayCtrl
{
	public enum WipePlayStatus
	{
		PreEnterWipePlay,
		InWipePlay
	}

	public enum ECursorState
	{
		Normal,
		LoosenTowel,
		WipeTowel
	}

	private ECursorState cursorState;

	public DormProcessCharacterActor dormProcessCharacterActor { get; set; }

	public HomeDormRole homeDormRole { get; private set; }

	public CharacterWipeConfig config { get; private set; }

	public GameObject wipeInteractPointGo { get; private set; }

	public GameObject wipeBoxGo { get; private set; }

	public WipePlayStatus lastWipePlayStatus { get; private set; }

	public WipePlayStatus wipePlayStatus { get; private set; }

	public Dictionary<Tuple<WipePlayStatus, WipePlayStatus>, Action> wipePlayStatusTransitionDic { get; private set; }

	public Dictionary<WipePlayStatus, Action> wipePlayStatusActionDic { get; private set; }

	public PageHomeDormRoleWipePlay pageHomeDormRoleWipePlay { get; private set; }

	public float wipeDistance { get; private set; }

	public int accumulateWipeSuccessCount { get; private set; }

	public bool isNpcEyesOpen { get; private set; }

	public void OnCharacterWipeBehaviourStartInput(CharacterWipeConfig inputConfig, DormProcessCharacterActor actor)
	{
		if (isStart)
		{
			return;
		}
		config = inputConfig;
		if (config == null)
		{
			MJLog.LogError("擦拭玩法 config == null", ELogModule.Home);
			return;
		}
		dormProcessCharacterActor = actor;
		if (dormProcessCharacterActor == null)
		{
			MJLog.LogError("擦拭玩法 dormProcessCharacterActor == null", ELogModule.Home);
			return;
		}
		homeDormRole = AzurWorld.HomeDormMgr.OnGetDormRole();
		if (homeDormRole == null)
		{
			MJLog.LogError("擦拭玩法 homeDormRole == null", ELogModule.Home);
		}
		else
		{
			StartPlay();
		}
	}

	public override void StartPlay()
	{
		base.StartPlay();
		InitEvents();
		InitWipePlayModelSettings();
		UIManager.Open("PageHomeDormRoleWipePlay");
	}

	public void StartPlay_OnPageOpen(EUIStatus euiStatus, VarList varList)
	{
		if (!(varList.GetString(0) != "PageHomeDormRoleWipePlay"))
		{
			InitWipePlayStateMachine();
			InitSetCursorFeature();
		}
	}

	private void OnPageInteractClosed(EUIStatus euiStatus, VarList varList)
	{
		if (!(varList.GetString(0) != "PageHomeDormRoleInteraction"))
		{
			EndPlay();
		}
	}

	public override void EndPlay()
	{
		base.EndPlay();
		pageHomeDormRoleWipePlay?.StopDrag();
		DisposeNotInitChanges();
		DisposeSetCursorFeature();
		DisposeWipePlayStateMachine();
		TryClosePage("PageHomeDormRoleWipePlay");
		DisposeWipePlayModelSettings();
		DisposeEvents();
		homeDormRole = null;
		dormProcessCharacterActor = null;
	}

	private void InitEvents()
	{
		UIManager.RegisterEvent(EUIStatus.Opened, StartPlay_OnPageOpen);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageInteractClosed);
	}

	private void DisposeEvents()
	{
		UIManager.UnregisterEvent(EUIStatus.Opened, StartPlay_OnPageOpen);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageInteractClosed);
	}

	private void InitWipePlayModelSettings()
	{
		InitInteractPointGo();
		InitWipeBoxGo();
		InitLookAtTargetGo();
	}

	private void DisposeWipePlayModelSettings()
	{
		DisposeLookAtTargetGo();
		DisposeWipeBoxGo();
		DisposeInteractPointGo();
	}

	private void InitInteractPointGo()
	{
		string text = $"Config/Home/Wipe/HomeDormRoleWipeInteractPointData_{AzurWorld.HomeDormMgr.OnGetCurRoleId()}.asset";
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<HomeDormRoleInteractPointDatasScriptableObject>(text, EAssetOperationModule.Home);
		if (!assetOperation.Success)
		{
			MJLog.LogError("[擦拭玩法] 擦拭交互点位加载失败 path:{0}", text, ELogModule.Home);
			return;
		}
		HomeDormRoleInteractPointDatasScriptableObject asset = assetOperation.GetAsset<HomeDormRoleInteractPointDatasScriptableObject>();
		Transform rawTransform = AzurWorld.HomeDormMgr.OnGetDormRole().Entity.entity.transform.GetRawTransform();
		foreach (InteractPointData interactPointData in asset.GetInteractPointDataList())
		{
			Transform transform = rawTransform.FindInChildren(interactPointData.InteractPointRootName, includeHidden: true);
			if (!(transform == null))
			{
				GameObject gameObject = transform.Find(interactPointData.InteractPointName)?.gameObject;
				if (gameObject != null)
				{
					UnityEngine.Object.Destroy(gameObject);
				}
				gameObject = new GameObject(interactPointData.InteractPointName);
				gameObject.layer = LayerMask.NameToLayer("CharacterHit");
				gameObject.transform.SetParent(transform);
				gameObject.transform.Reset();
				gameObject.transform.localPosition = interactPointData.LocalPosition;
				gameObject.transform.localRotation = Quaternion.Euler(interactPointData.LocalRotation);
				gameObject.AddComponent<BoxCollider>().size = interactPointData.BoxColliderSize;
				wipeInteractPointGo = gameObject;
			}
		}
		assetOperation.Dispose();
	}

	private void DisposeInteractPointGo()
	{
		UnityEngine.Object.Destroy(wipeInteractPointGo);
		wipeInteractPointGo = null;
	}

	private void InitWipeBoxGo()
	{
		string text = $"Config/Home/Wipe/HomeDormRoleWipeBoxData_{AzurWorld.HomeDormMgr.OnGetCurRoleId()}.asset";
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<HomeDormRoleInteractPointDatasScriptableObject>(text, EAssetOperationModule.Home);
		if (!assetOperation.Success)
		{
			MJLog.LogError("[擦拭玩法] 擦拭box加载失败 path:{0}", text, ELogModule.Home);
			return;
		}
		HomeDormRoleInteractPointDatasScriptableObject asset = assetOperation.GetAsset<HomeDormRoleInteractPointDatasScriptableObject>();
		Transform rawTransform = AzurWorld.HomeDormMgr.OnGetDormRole().Entity.entity.transform.GetRawTransform();
		foreach (InteractPointData interactPointData in asset.GetInteractPointDataList())
		{
			Transform transform = rawTransform.FindInChildren(interactPointData.InteractPointRootName, includeHidden: true);
			if (!(transform == null))
			{
				GameObject gameObject = transform.Find(interactPointData.InteractPointName)?.gameObject;
				if (gameObject != null)
				{
					UnityEngine.Object.Destroy(gameObject);
				}
				gameObject = new GameObject(interactPointData.InteractPointName);
				gameObject.layer = LayerMask.NameToLayer("CharacterHit");
				gameObject.transform.SetParent(transform);
				gameObject.transform.Reset();
				gameObject.transform.localPosition = interactPointData.LocalPosition;
				gameObject.transform.localRotation = Quaternion.Euler(interactPointData.LocalRotation);
				gameObject.AddComponent<BoxCollider>().size = interactPointData.BoxColliderSize;
				wipeBoxGo = gameObject;
			}
		}
		assetOperation.Dispose();
	}

	private void DisposeWipeBoxGo()
	{
		UnityEngine.Object.Destroy(wipeBoxGo);
		wipeBoxGo = null;
	}

	private void InitLookAtTargetGo()
	{
	}

	private void DisposeLookAtTargetGo()
	{
	}

	private void InitWipePlayStateMachine()
	{
		lastWipePlayStatus = WipePlayStatus.PreEnterWipePlay;
		wipePlayStatus = WipePlayStatus.PreEnterWipePlay;
		wipePlayStatusTransitionDic = new Dictionary<Tuple<WipePlayStatus, WipePlayStatus>, Action>
		{
			{
				new Tuple<WipePlayStatus, WipePlayStatus>(WipePlayStatus.PreEnterWipePlay, WipePlayStatus.InWipePlay),
				OnPreEnterWipePlay2InWipePlay
			},
			{
				new Tuple<WipePlayStatus, WipePlayStatus>(WipePlayStatus.InWipePlay, WipePlayStatus.PreEnterWipePlay),
				OnInWipePlay2PreEnterWipePlay
			}
		};
		wipePlayStatusActionDic = new Dictionary<WipePlayStatus, Action>
		{
			{
				WipePlayStatus.PreEnterWipePlay,
				OnWipePlayPrepare
			},
			{
				WipePlayStatus.InWipePlay,
				OnWipePlayStart
			}
		};
		pageHomeDormRoleWipePlay = UIManager.GetPage("PageHomeDormRoleWipePlay") as PageHomeDormRoleWipePlay;
		pageHomeDormRoleWipePlay.SetExitBtnActive(isActive: false);
		pageHomeDormRoleWipePlay.SetInteractPointActive(isActive: true);
	}

	private void DisposeWipePlayStateMachine()
	{
		lastWipePlayStatus = WipePlayStatus.PreEnterWipePlay;
		wipePlayStatus = WipePlayStatus.PreEnterWipePlay;
		wipePlayStatusTransitionDic.Clear();
		wipePlayStatusTransitionDic = null;
		wipePlayStatusActionDic.Clear();
		wipePlayStatusActionDic = null;
		pageHomeDormRoleWipePlay = null;
	}

	private void OnPreEnterWipePlay2InWipePlay()
	{
		pageHomeDormRoleWipePlay.SetExitBtnActive(isActive: true);
		pageHomeDormRoleWipePlay.SetInteractPointActive(isActive: false);
		InitInWipePlayControl();
	}

	private void OnInWipePlay2PreEnterWipePlay()
	{
		pageHomeDormRoleWipePlay.StopDrag();
		pageHomeDormRoleWipePlay.SetExitBtnActive(isActive: false);
		pageHomeDormRoleWipePlay.SetInteractPointActive(isActive: true);
		SetNpcEyesOpenStatus(isOpen: true);
		DisposeInWipePlayControl();
	}

	private void TryClosePage(string pageName)
	{
		if (UIManager.GetPage(pageName) != null)
		{
			UIManager.Close(pageName);
		}
	}

	private void OnWipePlayPrepare()
	{
	}

	private void OnWipePlayStart()
	{
	}

	private void InitSetCursorFeature()
	{
		cursorState = ECursorState.Normal;
		pageHomeDormRoleWipePlay.towelImg.transform.ActiveTrans(isActive: false);
		pageHomeDormRoleWipePlay.untowelImg.transform.ActiveTrans(isActive: false);
		pageHomeDormRoleWipePlay.SetCursorVisible(visible: true);
	}

	private void DisposeSetCursorFeature()
	{
		cursorState = ECursorState.Normal;
		pageHomeDormRoleWipePlay.SetCursorVisible(visible: true);
	}

	public void SetCursorState(ECursorState setCursorState)
	{
		if (cursorState != setCursorState)
		{
			if (setCursorState != ECursorState.WipeTowel)
			{
				pageHomeDormRoleWipePlay.towelAnim.GetClip("anim_WipePlaytowel_loop").SampleAnimation(pageHomeDormRoleWipePlay.towelImg.gameObject, 0f);
			}
			if (cursorState == ECursorState.LoosenTowel && setCursorState == ECursorState.WipeTowel)
			{
				pageHomeDormRoleWipePlay.towelAnim.Play("anim_WipePlaytowel_change");
			}
			else if (cursorState == ECursorState.WipeTowel && setCursorState == ECursorState.LoosenTowel)
			{
				pageHomeDormRoleWipePlay.untowelAnim.Play("anim_WipePlayUntowel_change");
			}
			else if (cursorState == ECursorState.LoosenTowel && setCursorState == ECursorState.Normal)
			{
				AnimationClip clip = pageHomeDormRoleWipePlay.untowelAnim.GetClip("anim_WipePlayUntowel_change");
				clip.SampleAnimation(pageHomeDormRoleWipePlay.untowelAnim.gameObject, clip.length);
			}
			else if (cursorState == ECursorState.WipeTowel && setCursorState == ECursorState.Normal)
			{
				AnimationClip clip2 = pageHomeDormRoleWipePlay.towelAnim.GetClip("anim_WipePlaytowel_change");
				clip2.SampleAnimation(pageHomeDormRoleWipePlay.towelAnim.gameObject, clip2.length);
			}
			cursorState = setCursorState;
			pageHomeDormRoleWipePlay.towelImg.transform.ActiveTrans(cursorState == ECursorState.WipeTowel);
			pageHomeDormRoleWipePlay.untowelImg.transform.ActiveTrans(cursorState == ECursorState.LoosenTowel);
			pageHomeDormRoleWipePlay.SetCursorVisible(cursorState == ECursorState.Normal);
		}
	}

	private void InitInWipePlayControl()
	{
		wipeDistance = 0f;
		accumulateWipeSuccessCount = 0;
		isNpcEyesOpen = true;
	}

	private void DisposeInWipePlayControl()
	{
		wipeDistance = 0f;
		accumulateWipeSuccessCount = 0;
		isNpcEyesOpen = true;
	}

	public void SetWipePlayStatus(WipePlayStatus wipePlayStatus)
	{
		if (wipePlayStatus != this.wipePlayStatus)
		{
			Tuple<WipePlayStatus, WipePlayStatus> key = new Tuple<WipePlayStatus, WipePlayStatus>(this.wipePlayStatus, wipePlayStatus);
			if (!wipePlayStatusTransitionDic.ContainsKey(key))
			{
				MJLog.LogError("[家园宿舍] 擦拭玩法 {0} -> {1} 没有转换途径", this.wipePlayStatus.ToString(), wipePlayStatus.ToString(), ELogModule.Home);
				return;
			}
			lastWipePlayStatus = this.wipePlayStatus;
			wipePlayStatusTransitionDic.get_Item(key)();
			this.wipePlayStatus = wipePlayStatus;
			wipePlayStatusActionDic.get_Item(this.wipePlayStatus)?.Invoke();
		}
	}

	public void AddWipeDistance(float screenDeltaDistance)
	{
		wipeDistance += screenDeltaDistance * config.Screen2WipeDistanceCoefficient;
		int num = (int)wipeDistance / (int)config.WipeDistanceThreshold;
		if (num != accumulateWipeSuccessCount)
		{
			accumulateWipeSuccessCount = num;
			OnWipeSuccess();
		}
	}

	private void OnWipeSuccess()
	{
		ShowWipeSuccessEffect();
		DecreaseCharacterMaterialWetness();
		PlayWipeAudio("Play_SFX_Dorm_Towel_Wipe_Heart");
	}

	private void ShowWipeSuccessEffect()
	{
		pageHomeDormRoleWipePlay.fx1Rect.gameObject.SetActive(value: false);
		pageHomeDormRoleWipePlay.fx2Rect.gameObject.SetActive(value: false);
		pageHomeDormRoleWipePlay.fx1Rect.gameObject.SetActive(value: true);
		pageHomeDormRoleWipePlay.fx2Rect.gameObject.SetActive(value: true);
	}

	private void DecreaseCharacterMaterialWetness()
	{
		if (homeDormRole == null)
		{
			MJLog.LogError("宿舍擦拭玩法 获取不到homeDormRole", ELogModule.Home);
			return;
		}
		float num = homeDormRole.GetWetness() - config.decreaseWetNess;
		num = ((num < 0f) ? 0f : num);
		homeDormRole.SetWetness(num);
	}

	public void SetNpcEyesOpenStatus(bool isOpen)
	{
		if (isOpen != isNpcEyesOpen)
		{
			if (isOpen)
			{
				dormProcessCharacterActor.SetBlinkOpen();
			}
			else
			{
				dormProcessCharacterActor.SetBlinkClose();
			}
			isNpcEyesOpen = isOpen;
		}
	}

	public void OnPageClickExit()
	{
		int dormStoryId = AzurWorld.HomeDormMgr.OnGetCurDormTimelineId();
		int exitBtnJumpFragId = config.exitBtnJumpFragId;
		AzurWorld.HomeDormMgr.OnPlayDormProcessFragIndex(dormStoryId, exitBtnJumpFragId);
		EndPlay();
	}

	private void DisposeNotInitChanges()
	{
		SetNpcEyesOpenStatus(isOpen: true);
	}

	public void PlayWipeAudio(string audioKey)
	{
		AudioManager.Play(audioKey);
	}
}

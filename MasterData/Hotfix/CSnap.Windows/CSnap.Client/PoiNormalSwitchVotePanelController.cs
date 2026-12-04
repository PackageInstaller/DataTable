#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.UI;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class PoiNormalSwitchVotePanelController : APanelController
{
	private MonoPoiNormalSwitchVotePanelController monoData;

	private World mWorld;

	private PVEGameFaceDataComponent mPveGameFaceDataCom;

	private List<Image> mPlayerModuleList;

	private bool mVoted;

	private float mTotalTimeInterval = -1f;

	private float mEndTime = -1f;

	private float mStartTime = -1f;

	private float mTotalTime = -1f;

	private float mCurTime = -1f;

	private int mMaxPlayerNum;

	private Color _btnTxtColorYellow = Color.black;

	private Color _btnTxtColorGray = new Color(0.5f, 0.5f, 0.5f, 1f);

	private Color _moduleColorNotSelected = new Color(1f, 1f, 1f, 0.5f);

	private Color _moduleColorSelected = new Color(0.396f, 0.937f, 0.804f, 1f);

	protected override void OnOpen()
	{
		base.OnOpen();
		AddUpdate();
		Signals.Get<PoiTowerBossVoteChangeSignal>().AddListener(OnVoteRecordChange);
		Signals.Get<PoiEndFrameChangeSignal>().AddListener(OnEndFrameChange);
		mWorld = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (mWorld == null)
		{
			Log.Error("[LevelState] PoiNormalSwitchVotePanelController Open Error!!! mWorld Is Null!!!");
			CloseSelf();
			return;
		}
		mPveGameFaceDataCom = mWorld.GetSingletonComponent<PVEGameFaceDataComponent>(createNew: false);
		if (mPveGameFaceDataCom == null)
		{
			Log.Error("[LevelState] PoiNormalSwitchVotePanelController Open Error!!! PVEGameFaceDataComponent Is Null!!!");
			CloseSelf();
			return;
		}
		InitMapDesc();
		InitPlayerModule();
		OnEndFrameChange();
		OnVoteRecordChange();
		if (mPveGameFaceDataCom.VoteRecord.Count == 0)
		{
			OnBtnConfirmClick();
		}
	}

	protected override void OnClose()
	{
		Signals.Get<PoiEndFrameChangeSignal>().RemoveListener(OnEndFrameChange);
		Signals.Get<PoiTowerBossVoteChangeSignal>().RemoveListener(OnVoteRecordChange);
		RemoveUpdate();
		mTotalTime = -1f;
		mCurTime = -1f;
		mStartTime = -1f;
		mTotalTimeInterval = -1f;
		mEndTime = -1f;
		mMaxPlayerNum = 0;
		mVoted = false;
		mWorld = null;
		if (mPlayerModuleList != null)
		{
			monoData.listModule.IdleAll();
			mPlayerModuleList.Clear();
			CollectionPool<List<Image>, Image>.Release(mPlayerModuleList);
			mPlayerModuleList = null;
		}
		base.OnClose();
	}

	private void CloseSelf()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("PoiNormalSwitchVotePanelController");
	}

	private void InitMapDesc()
	{
		int num = mPveGameFaceDataCom.CurPoiIndex + 1;
		List<int> poiIdList = mPveGameFaceDataCom.PoiIdList;
		List<int> poiExtendIdList = mPveGameFaceDataCom.PoiExtendIdList;
		if (num >= poiIdList.Count || num >= poiExtendIdList.Count)
		{
			ShowDefaultMapName();
			return;
		}
		string empty = string.Empty;
		int num2 = poiIdList.get_Item(num);
		int num3 = poiExtendIdList.get_Item(num);
		Tables tables = mWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		if (num3 > 0)
		{
			PVEModeConfig pVEModeConfig = tables.TbPVEModeConfig.Get(num2, num3);
			if (pVEModeConfig != null)
			{
				empty = UIUtils.GetLanguageText(pVEModeConfig.AppearingPannelMapName);
				if (!string.IsNullOrEmpty(empty))
				{
					monoData.txtMapName.SetText(empty);
					return;
				}
			}
		}
		empty = UIUtils.GetLanguageText(tables.TbGameModesConfig.Get(num2).AppearingPannelMapName);
		if (!string.IsNullOrEmpty(empty))
		{
			monoData.txtMapName.SetText(empty);
			return;
		}
		Log.Error($"[POI][BossProgress]PoiNormalSwitchVotePanelController Cannot Find Map Name!!!! PoiId : {num2} ExtendId : {num3}");
		ShowDefaultMapName();
	}

	private void ShowDefaultMapName()
	{
		monoData.txtMapName.SetText(931uL);
	}

	private void InitPlayerModule()
	{
		monoData.listModule.IdleAll();
		mPlayerModuleList = CollectionPool<List<Image>, Image>.Get();
		Entity[] entities = mWorld.GetContexts().GetContext<Game>().GetGroup(CommonMatcher.AllRealPawnMatcher)
			.GetEntities();
		_ = entities.LongLength;
		mMaxPlayerNum = 0;
		Entity[] array = entities;
		foreach (Entity entity in array)
		{
			if (entity != null)
			{
				Image componentInChildren = monoData.listModule.AddListItem().GetComponentInChildren<Image>();
				componentInChildren.color = _moduleColorNotSelected;
				mPlayerModuleList.Add(componentInChildren);
				mMaxPlayerNum++;
			}
		}
		Log.Publish($"[LevelState]PoiNormalSwitchVotePanelController InitPlayerModule mMaxPlayerNum : {mMaxPlayerNum} _playerEntities.Length : 【 {entities.Length} 】");
	}

	protected override void OnUpdate()
	{
		if (mWorld == null)
		{
			CloseSelf();
			return;
		}
		if (!LevelUtils.CheckLevelState(mWorld, LevelState.POI_NormalWaitVote) && !LevelUtils.CheckLevelState(mWorld, LevelState.POI_NormalWaitSwitch))
		{
			CloseSelf();
			return;
		}
		UpdateCurTime();
		UpdateSlider();
		UpdateLeftTimeDesc();
	}

	private void UpdateCurTime()
	{
		if (!(mTotalTimeInterval < 0f))
		{
			mCurTime = (float)(mWorld.CommandFrame - mPveGameFaceDataCom.LevelStageEnterFrame) * mWorld.ConstantCommandFrameInterval;
		}
	}

	private void UpdateSlider()
	{
		if (mTotalTimeInterval < 0f)
		{
			monoData.sliderCutDownTime.value = 1f;
			return;
		}
		if (mCurTime < 0f)
		{
			mCurTime = 0f;
		}
		monoData.sliderCutDownTime.value = 1f - mCurTime * mTotalTimeInterval;
	}

	private void UpdateLeftTimeDesc()
	{
		if (mTotalTimeInterval < 0f)
		{
			UIUtils.SetActive(monoData.txtTime.gameObject, flag: false);
			return;
		}
		UIUtils.SetActive(monoData.txtTime.gameObject, flag: true);
		float num = mTotalTime - mCurTime;
		if (num < 0f)
		{
			num = 0f;
		}
		monoData.txtTime.SetText(917uL, IntToStringCache.ToStringCached((int)num));
	}

	private void OnEndFrameChange()
	{
		if (mPveGameFaceDataCom != null)
		{
			if (mPveGameFaceDataCom.LevelStageTotalTime > 0f)
			{
				mTotalTime = mPveGameFaceDataCom.LevelStageTotalTime + mPveGameFaceDataCom.LevelStageTotalTimeExtend;
				mTotalTimeInterval = 1f / mTotalTime;
			}
			else
			{
				mTotalTime = -1f;
				mCurTime = -1f;
				mTotalTimeInterval = -1f;
			}
		}
	}

	private void OnVoteRecordChange()
	{
		if (mWorld == null)
		{
			return;
		}
		Entity entity = PawnUtil.LocalPlayerEntity(mWorld);
		if (entity == null)
		{
			return;
		}
		uint iD = entity.ID;
		foreach (long item in mPveGameFaceDataCom.VoteRecord)
		{
			uint num = (uint)item;
			if (num == iD)
			{
				ShowConfirmBtnOnVoted();
				mVoted = true;
			}
			Entity entity2 = mWorld.GetEntity(num);
			if (entity2 != null)
			{
				int num2 = (int)(entity2.GetComponent<PlayerPropertyAvartarComponent>().PlayerIndex % 5);
				if (num2 >= 0 && num2 < mPlayerModuleList.Count)
				{
					mPlayerModuleList.get_Item(num2).color = _moduleColorSelected;
				}
			}
		}
		if (!mVoted)
		{
			ShowConfirmBtnNotVoted();
			mVoted = false;
		}
	}

	private void ShowConfirmBtnOnVoted()
	{
		monoData.txtConfirm.SetText(297uL);
		monoData.txtConfirmNumCur.SetText(IntToStringCache.ToStringCached(mPveGameFaceDataCom.VoteRecord.Count));
		monoData.txtConfirmNumTotal.SetText(IntToStringCache.ToStringCached(mMaxPlayerNum));
		UIUtils.SetActive(monoData.imgConfirmAsh.gameObject, flag: true);
		UIUtils.SetActive(monoData.imgConfirmYellow.gameObject, flag: false);
		monoData.txtConfirm.color = _btnTxtColorGray;
		monoData.txtConfirmNum.color = _btnTxtColorGray;
		monoData.txtConfirmNumCur.color = _btnTxtColorGray;
		monoData.txtConfirmNumSplit.color = _btnTxtColorGray;
		monoData.txtConfirmNumTotal.color = _btnTxtColorGray;
	}

	private void ShowConfirmBtnNotVoted()
	{
		monoData.txtConfirm.SetText(296uL);
		monoData.txtConfirmNumCur.SetText(IntToStringCache.ToStringCached(mPveGameFaceDataCom.VoteRecord.Count));
		monoData.txtConfirmNumTotal.SetText(IntToStringCache.ToStringCached(mMaxPlayerNum));
		UIUtils.SetActive(monoData.imgConfirmAsh.gameObject, flag: false);
		UIUtils.SetActive(monoData.imgConfirmYellow.gameObject, flag: true);
		monoData.txtConfirm.color = _btnTxtColorYellow;
		monoData.txtConfirmNum.color = _btnTxtColorYellow;
		monoData.txtConfirmNumCur.color = _btnTxtColorYellow;
		monoData.txtConfirmNumSplit.color = _btnTxtColorYellow;
		monoData.txtConfirmNumTotal.color = _btnTxtColorYellow;
	}

	private void OnBtnConfirmClick()
	{
		if (mWorld != null)
		{
			Entity entity = PawnUtil.LocalPlayerEntity(mWorld);
			if (entity != null)
			{
				PoiContinueC2SReliableMsg poiContinueC2SReliableMsg = ReliableMsgManager.Alloc(ReliableEventIndex<PoiContinueC2SReliableMsg>.Index) as PoiContinueC2SReliableMsg;
				poiContinueC2SReliableMsg.VoteType = EPoiContinueVoteType.NormalSwitch;
				poiContinueC2SReliableMsg.playerId = entity.ID;
				poiContinueC2SReliableMsg.CurTowerStage = LevelUtils.GetTowerLayer(mWorld);
				poiContinueC2SReliableMsg.isAgree = true;
				ReliableEventUtil.ClientSendReliableEvent(mWorld, poiContinueC2SReliableMsg);
			}
		}
	}

	private void OnBtnCancelClick()
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoPoiNormalSwitchVotePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
		monoData.btnCancel.onClick.AddListener(OnBtnCancelClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnConfirm.onClick.RemoveListener(OnBtnConfirmClick);
		monoData.btnCancel.onClick.RemoveListener(OnBtnCancelClick);
	}
}

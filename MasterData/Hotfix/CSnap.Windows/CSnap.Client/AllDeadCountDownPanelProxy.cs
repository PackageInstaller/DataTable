#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class AllDeadCountDownPanelProxy
{
	private WatchingTheBattlePanelController mController;

	private MonoWatchingTheBattlePanelController monoData;

	private CanvasGroup mCanvasGroup;

	private World mWorld;

	private int mUseItemId;

	private float mStartTime;

	private float mTotalTime;

	private int mCostUse;

	private int mCostTotal;

	private float mTotalTimeInterval;

	private float mLeftTime = float.MaxValue;

	private float mLastConfirmTime = -1f;

	private bool mOpened;

	public bool Opened => mOpened;

	public void Init(WatchingTheBattlePanelController _ctrl, MonoWatchingTheBattlePanelController _monoData)
	{
		mController = _ctrl;
		monoData = _monoData;
		mCanvasGroup = monoData.transAllDeadCountDownPanel.GetComponent<CanvasGroup>();
		SetActive(_bool: false);
		mOpened = false;
	}

	public void Open(AllDeadTimeChangeInfo _openParam)
	{
		mWorld = MonoSingleton<UIViewManager>.Instance.GetWorld();
		SetActive(_bool: true);
		InitData(_openParam);
		InitClick();
		InitShow();
		mOpened = true;
	}

	public void Close()
	{
		if (mOpened)
		{
			mOpened = false;
			SetActive(_bool: false);
			ClearClick();
			mLastConfirmTime = -1f;
			mLeftTime = float.MaxValue;
			mWorld = null;
		}
	}

	public void Clear()
	{
		Close();
		monoData = null;
		mCanvasGroup = null;
		mController = null;
	}

	private void SetActive(bool _bool)
	{
		if (!(null == mCanvasGroup))
		{
			if (_bool)
			{
				mCanvasGroup.alpha = 1f;
				mCanvasGroup.blocksRaycasts = true;
				mCanvasGroup.interactable = true;
			}
			else
			{
				mCanvasGroup.alpha = 0f;
				mCanvasGroup.blocksRaycasts = false;
				mCanvasGroup.interactable = false;
			}
		}
	}

	private void InitData(AllDeadTimeChangeInfo _openParam)
	{
		mStartTime = _openParam.StartTime;
		mTotalTime = GameConfigManager.GetCurModeConfigData(MonoSingleton<UIViewManager>.Instance.GetWorld()).AllDeadWaitTime;
		if (mTotalTime <= 0f)
		{
			mTotalTime = 1f;
		}
		mTotalTimeInterval = 1f / mTotalTime;
		PbConfigService service = mWorld.GetService<PbConfigService>(EServiceType.PbConfig);
		mUseItemId = service.GetTables().TbGameConst.Get(60001).IntData;
		TryGetLocalRoleInfo(out var _);
	}

	private void InitShow()
	{
		monoData.txtTitle.SetText(258uL);
		monoData.txtRescueDesc.SetText(18082uL, mCostUse);
		monoData.txtProgressDesc1.SetText(18083uL);
		monoData.txtEnter.SetText(260uL);
		monoData.txtCostUse.SetText(mCostUse.ToString());
		monoData.txtCostTotal.SetText(mCostTotal.ToString());
		if (mCostTotal < mCostUse)
		{
			monoData.txtCostUse.color = mController.ConsumeTxtColorRed;
		}
		else
		{
			monoData.txtCostUse.color = mController.ConsumeTxtColorNormal;
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(mUseItemId);
		if (itemsBase == null)
		{
			Log.Error($"[GameResult][AllDead]ItemId {mUseItemId} Not Find in ItemsBase!!! ");
		}
		else
		{
			Icon icon = PbConfigManager.GetTables().TBIcon.Get(itemsBase.Icon);
			if (icon == null)
			{
				Log.Error($"[GameResult][AllDead]ItemId {mUseItemId} Not Find Correct Icon Config!!! ");
			}
			else
			{
				monoData.imgCostIcon.sprite = AssetFacade4Battle.LoadSprite(icon.SpritePath);
			}
		}
		UpdateLeftTime();
		UpdateSliderProgress();
	}

	private void InitClick()
	{
		monoData.btnCancel.onClick.AddListener(OnCancelClick);
		monoData.btnConfirm.onClick.AddListener(OnConfirmClick);
	}

	private void ClearClick()
	{
		monoData.btnCancel.onClick.RemoveListener(OnCancelClick);
		monoData.btnConfirm.onClick.RemoveListener(OnConfirmClick);
	}

	public void OnUpdate()
	{
		if (mOpened)
		{
			if (mCostTotal < 0 && TryGetLocalRoleInfo(out var _))
			{
				monoData.txtCostUse.SetText(mCostUse.ToString());
				monoData.txtCostTotal.SetText(mCostTotal.ToString());
			}
			UpdateLeftTime();
			UpdateSliderProgress();
		}
	}

	private void UpdateLeftTime()
	{
		float num = mWorld.CommandFrameTime - mStartTime;
		float num2 = mTotalTime - num;
		if (num2 < 0f)
		{
			num2 = 0f;
		}
		mLeftTime = num2;
		monoData.txtCancel.SetText(18084uL, math.ceil(mLeftTime));
	}

	private void UpdateSliderProgress()
	{
		float value = math.clamp(mLeftTime * mTotalTimeInterval, 0f, 1f);
		monoData.sliderProgressAllDead1.value = value;
	}

	private bool TryGetLocalRoleInfo(out uint _localRoleId)
	{
		mCostUse = -1;
		mCostTotal = -1;
		_localRoleId = 0u;
		Entity entity = PawnUtil.LocalRoleEntity(mWorld);
		if (entity == null)
		{
			return false;
		}
		_localRoleId = entity.ID;
		Entity entity2 = PawnUtil.LocalPlayerEntity(mWorld);
		if (entity2 != null)
		{
			PlayerRescueComponent component = entity2.GetComponent<PlayerRescueComponent>();
			mCostUse = (int)component.NextRescuedNeedIconNum;
			mCostTotal = BackPackUtils.GetItemNum(mWorld, entity.ID, mUseItemId);
			if (mCostTotal < 0)
			{
				mCostTotal = 0;
			}
		}
		return true;
	}

	private void OnConfirmClick()
	{
		float commandFrameTime = mWorld.CommandFrameTime;
		if (commandFrameTime - mLastConfirmTime < 1f)
		{
			return;
		}
		mLastConfirmTime = commandFrameTime;
		if (TryGetLocalRoleInfo(out var _localRoleId))
		{
			if (mCostTotal < mCostUse)
			{
				MonoSingleton<UIViewManager>.Instance.ShowBroadCast(505);
			}
			else
			{
				PawnUtil.RespawnOtherEntity(mWorld, _localRoleId, _localRoleId, FreeRespawn: false);
			}
		}
	}

	private void OnCancelClick()
	{
		if (TryGetLocalRoleInfo(out var _localRoleId))
		{
			AllDeadGiveUpRescueReliableMsg allDeadGiveUpRescueReliableMsg = ReliableMsgManager.Alloc(ReliableEventIndex<AllDeadGiveUpRescueReliableMsg>.Index) as AllDeadGiveUpRescueReliableMsg;
			allDeadGiveUpRescueReliableMsg.RequestFrame = mWorld.CommandFrame;
			allDeadGiveUpRescueReliableMsg.RoleId = _localRoleId;
			ReliableEventUtil.ClientSendReliableEvent(mWorld, allDeadGiveUpRescueReliableMsg);
			AllDeadTimeChangeInfo arg = new AllDeadTimeChangeInfo
			{
				StartTime = mStartTime
			};
			Signals.Get<AllDeadGiveUpRescueSignal>().Dispatch(arg);
		}
	}
}

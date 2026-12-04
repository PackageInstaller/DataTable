using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using Main.Client;
using cfg.common;

namespace CSnap.Client;

public class InteractTipPanelController : LobbyBasePanelController
{
	private MonoInteractTipPanelController monoData;

	private long mCanClickFrame;

	private long mClickFrameCd = 15L;

	private List<uint> mCachedEntityIdList;

	private List<int> mInteractStateIdList;

	private List<InteractInstance> mCachedInstanceXlsList;

	private List<bool> mCachedBtnStateList;

	private bool mInited;

	private HudState _hudState = HudState.ShowMiniMap | HudState.PlayerDead | HudState.GameResultHideUI;

	protected override void OnOpen()
	{
		base.OnOpen();
		mCachedEntityIdList = CollectionPool<List<uint>, uint>.Get();
		mInteractStateIdList = CollectionPool<List<int>, int>.Get();
		mCachedInstanceXlsList = CollectionPool<List<InteractInstance>, InteractInstance>.Get();
		mCachedBtnStateList = CollectionPool<List<bool>, bool>.Get();
		Signals.Get<AddInteractWaitInputSignal>().AddListener(OnAddWaitInput);
		Signals.Get<RemoveInteractWaitInputSignal>().AddListener(OnRemoveWaitInput);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		mInited = true;
	}

	protected override void OnClose()
	{
		if (mCachedEntityIdList != null)
		{
			CollectionPool<List<uint>, uint>.Release(mCachedEntityIdList);
			mCachedEntityIdList = null;
		}
		if (mInteractStateIdList != null)
		{
			CollectionPool<List<int>, int>.Release(mInteractStateIdList);
			mInteractStateIdList = null;
		}
		if (mCachedInstanceXlsList != null)
		{
			CollectionPool<List<InteractInstance>, InteractInstance>.Release(mCachedInstanceXlsList);
			mCachedInstanceXlsList = null;
		}
		if (mCachedBtnStateList != null)
		{
			CollectionPool<List<bool>, bool>.Release(mCachedBtnStateList);
			mCachedBtnStateList = null;
		}
		Signals.Get<AddInteractWaitInputSignal>().RemoveListener(OnAddWaitInput);
		Signals.Get<RemoveInteractWaitInputSignal>().RemoveListener(OnRemoveWaitInput);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		mInited = false;
		base.OnClose();
	}

	private void OnAddWaitInput(uint _entityId, int _interactStateId, bool _isHandling)
	{
		if (!mInited)
		{
			return;
		}
		if (mCachedEntityIdList.Contains(_entityId))
		{
			int index = mCachedEntityIdList.IndexOf(_entityId);
			if (mCachedBtnStateList.get_Item(index) == _isHandling && mInteractStateIdList.get_Item(index) == _interactStateId)
			{
				return;
			}
			mCachedEntityIdList.RemoveAt(index);
			mInteractStateIdList.RemoveAt(index);
			mCachedInstanceXlsList.RemoveAt(index);
			mCachedBtnStateList.RemoveAt(index);
		}
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 3)
		{
			return;
		}
		Entity entity = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetEntity(_entityId);
		if (entity == null)
		{
			return;
		}
		CombatActorInteract combatActor = PawnUtil.GetCombatActor<CombatActorInteract>(entity);
		if (combatActor == null)
		{
			return;
		}
		InteractInstance instanceXls = combatActor.GetInstanceXls();
		if (instanceXls == null)
		{
			return;
		}
		if (mCachedInstanceXlsList.Count > 0)
		{
			InteractInstance interactInstance = mCachedInstanceXlsList.get_Item(mCachedInstanceXlsList.Count - 1);
			if (instanceXls.HandlePriority < interactInstance.HandlePriority)
			{
				return;
			}
		}
		mCachedEntityIdList.Add(_entityId);
		mInteractStateIdList.Add(_interactStateId);
		mCachedInstanceXlsList.Add(instanceXls);
		mCachedBtnStateList.Add(_isHandling);
		OnWaitInputIdChange();
	}

	private void OnRemoveWaitInput(uint _entityId)
	{
		if (!mInited || !mCachedEntityIdList.Contains(_entityId))
		{
			return;
		}
		int index = mCachedEntityIdList.Count - 1;
		if (mCachedEntityIdList.get_Item(index) == _entityId)
		{
			mCachedEntityIdList.RemoveAt(index);
			mCachedInstanceXlsList.RemoveAt(index);
			mCachedBtnStateList.RemoveAt(index);
			OnWaitInputIdChange();
			return;
		}
		for (int i = 0; i < mCachedEntityIdList.Count; i++)
		{
			if (mCachedEntityIdList.get_Item(i) == _entityId)
			{
				mCachedEntityIdList.RemoveAt(i);
				mCachedInstanceXlsList.RemoveAt(i);
				mCachedBtnStateList.RemoveAt(i);
				break;
			}
		}
	}

	private void OnWaitInputIdChange()
	{
		if (mCachedEntityIdList.Count == 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("InteractTipPanelController");
			if (CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ChoosePoiLevelPanelController"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("ChoosePoiLevelPanelController");
			}
			return;
		}
		int key = mInteractStateIdList.get_Item(0);
		InteractHandleState interactHandleState = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables()
			.TbInteractHandleState.Get(key);
		if (interactHandleState != null)
		{
			monoData.txtTips.SetText(UIUtils.GetLanguageText(interactHandleState.InputUIDesc));
			monoData.content.GetComponent<StaticLayoutGroup>().RefreshLayout();
		}
	}

	protected override void OnUpdate()
	{
		if (!mInited)
		{
			return;
		}
		base.OnUpdate();
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 3)
		{
			return;
		}
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null || world.CommandFrame < mCanClickFrame || !world.GetService<IInputService>(EServiceType.Input).GetInput(EInputParam.kInteractiveBtnDownInput))
		{
			return;
		}
		uint localRoleEntityId = world.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId;
		Entity entity = world.GetEntity(localRoleEntityId);
		int index = mCachedEntityIdList.Count - 1;
		Entity entity2 = world.GetEntity(mCachedEntityIdList.get_Item(index));
		if (entity2 == null)
		{
			return;
		}
		bool flag = mCachedBtnStateList.get_Item(index);
		InteractHandleStateComponent component = entity2.GetComponent<InteractHandleStateComponent>();
		if (flag)
		{
			if (!(entity2.GetEntityActor<IEntityActor>() as InteractEntityActor4Client).UICheckAttachHandleableRequired(entity))
			{
				mCanClickFrame = world.CommandFrame + mClickFrameCd;
				return;
			}
			InteractUtils.HandlingTriggered(world, localRoleEntityId, entity2.ID, component.HandleStateId);
		}
		else
		{
			InteractUtils.HandlingInterrupt(world, localRoleEntityId, entity2.ID, component.HandleStateId, 0f);
		}
		mCanClickFrame = world.CommandFrame + mClickFrameCd;
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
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
			monoData = gameObject.GetComponent<MonoInteractTipPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}

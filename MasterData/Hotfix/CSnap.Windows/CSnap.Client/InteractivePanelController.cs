using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class InteractivePanelController : InputBattleBasePanelController
{
	private MonoInteractivePanelController monoData;

	[SerializeField]
	private RectTransform interactiveButton;

	private long mCanClickFrame;

	private long mClickFrameCd = 15L;

	private List<uint> mCachedEntityIdList;

	private List<InteractInstance> mCachedInstanceXlsList;

	private List<bool> mCachedBtnStateList;

	private bool mInited;

	private HudState _hudState = HudState.GameResultHideUI;

	protected override EPropertyEnum Property => EPropertyEnum.None;

	protected override void OnOpen()
	{
		base.OnOpen();
		mCachedEntityIdList = CollectionPool<List<uint>, uint>.Get();
		mCachedInstanceXlsList = CollectionPool<List<InteractInstance>, InteractInstance>.Get();
		mCachedBtnStateList = CollectionPool<List<bool>, bool>.Get();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		mInited = true;
		Signals.Get<AddInteractWaitInputSignal>().AddListener(OnAddWaitInput);
		Signals.Get<RemoveInteractWaitInputSignal>().AddListener(OnRemoveWaitInput);
	}

	protected override void OnClose()
	{
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		if (mCachedEntityIdList != null)
		{
			CollectionPool<List<uint>, uint>.Release(mCachedEntityIdList);
			mCachedEntityIdList = null;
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
		RemoveUpdate();
		Signals.Get<AddInteractWaitInputSignal>().RemoveListener(OnAddWaitInput);
		Signals.Get<RemoveInteractWaitInputSignal>().RemoveListener(OnRemoveWaitInput);
		mInited = false;
		base.OnClose();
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

	private void OnAddWaitInput(uint _entityId, int _interactStateId, bool _isHandling)
	{
		if (!mInited)
		{
			return;
		}
		if (mCachedEntityIdList.Contains(_entityId))
		{
			int index = mCachedEntityIdList.IndexOf(_entityId);
			if (mCachedBtnStateList.get_Item(index) == _isHandling)
			{
				return;
			}
			mCachedEntityIdList.RemoveAt(index);
			mCachedInstanceXlsList.RemoveAt(index);
			mCachedBtnStateList.RemoveAt(index);
		}
		Entity entity = MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetEntity(_entityId);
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
			MonoSingleton<UIViewManager>.Instance.CloseScreen("InteractivePanelController");
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ChoosePoiLevelPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.CloseScreen("ChoosePoiLevelPanelController");
			}
			return;
		}
		int index = mCachedEntityIdList.Count - 1;
		uint id = mCachedEntityIdList.get_Item(index);
		Entity entity = MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetEntity(id);
		if (entity == null)
		{
			return;
		}
		CombatActorInteract combatActor = PawnUtil.GetCombatActor<CombatActorInteract>(entity);
		if (combatActor == null)
		{
			return;
		}
		InteractHandleState handleStateXls = combatActor.GetHandleStateXls();
		if (handleStateXls != null)
		{
			int num = (mCachedBtnStateList.get_Item(index) ? handleStateXls.InteractiveIcon : handleStateXls.CancelHandleIcon);
			if (num > 0)
			{
				UIUtils.SetImageAsync(num, monoData.imgInteractiveIcon);
			}
		}
	}

	protected override void OnBattleUpdate()
	{
		if (!mInited || mCachedEntityIdList == null || mCachedBtnStateList == null)
		{
			return;
		}
		base.OnBattleUpdate();
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null || world.CommandFrame < mCanClickFrame)
		{
			return;
		}
		IInputService service = world.GetService<IInputService>(EServiceType.Input);
		if (service == null || !service.GetInput(EInputParam.kInteractiveBtnDownInput))
		{
			return;
		}
		uint localRoleEntityId = world.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId;
		Entity entity = world.GetEntity(localRoleEntityId);
		int num = mCachedEntityIdList.Count - 1;
		if (num < 0 || num >= mCachedEntityIdList.Count)
		{
			return;
		}
		Entity entity2 = world.GetEntity(mCachedEntityIdList.get_Item(num));
		if (entity2 == null || num >= mCachedBtnStateList.Count)
		{
			return;
		}
		bool flag = mCachedBtnStateList.get_Item(num);
		InteractHandleStateComponent component = entity2.GetComponent<InteractHandleStateComponent>();
		if (flag)
		{
			InteractEntityActor4Client interactEntityActor4Client = entity2.GetEntityActor<IEntityActor>() as InteractEntityActor4Client;
			if (interactEntityActor4Client == null || !interactEntityActor4Client.UICheckAttachHandleableRequired(entity))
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

	public override void SetUpInputServiceArea(bool setEnable)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
		{
			inputService_Mobile.InitBtn(PlayerInputType.InteractiveButton, GetInteractiveBtnPos(), GetInteractiveBtnSize(), setEnable);
		}
	}

	public override void SetUpInputServiceArea()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
		{
			inputService_Mobile.InitBtn(PlayerInputType.InteractiveButton, GetInteractiveBtnPos(), GetInteractiveBtnSize());
		}
	}

	public Vector2 GetInteractiveBtnSize()
	{
		return GetScreenSize(interactiveButton);
	}

	public Vector2 GetInteractiveBtnPos()
	{
		return GetScreenPos(interactiveButton);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoInteractivePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}

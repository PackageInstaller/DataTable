using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;

namespace CSnap.Client;

public class BattleEnterGameNotifyPanelController : APanelController
{
	private MonoBattleEnterGameNotifyPanelController monoData;

	private const float mShowDuration = 0.2f;

	private const int mMaxShowNum = 5;

	private List<Entity> mWaitEntityList;

	private float mLastShowTime;

	private List<BattleEnterGameNotifyItemView> mShowList;

	private HashSet<uint> mCheckSet;

	private UILayoutGroup _uiLayoutGroup;

	protected override void OnOpen()
	{
		base.OnOpen();
		mWaitEntityList = CollectionPool<List<Entity>, Entity>.Get();
		mShowList = CollectionPool<List<BattleEnterGameNotifyItemView>, BattleEnterGameNotifyItemView>.Get();
		mCheckSet = CollectionPool<HashSet<uint>, uint>.Get();
		mLastShowTime = -1f;
		InitExistPlayers();
		MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IMessageSystem>("MessageService").AddListenerCB<uint>(7000u, OnSpawnPlayer);
		_uiLayoutGroup = monoData.listTips.GetComponent<UILayoutGroup>();
		AddUpdate();
	}

	protected override void OnClose()
	{
		RemoveUpdate();
		_uiLayoutGroup = null;
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		world.GetService<IMessageSystem>("MessageService").RemoveListenerCB<uint>(7000u, OnSpawnPlayer);
		if (mWaitEntityList != null)
		{
			CollectionPool<List<Entity>, Entity>.Release(mWaitEntityList);
			mWaitEntityList = null;
		}
		if (mShowList != null)
		{
			foreach (BattleEnterGameNotifyItemView mShow in mShowList)
			{
				mShow.Recycle(world);
			}
			monoData.listTips.IdleAll();
			CollectionPool<List<BattleEnterGameNotifyItemView>, BattleEnterGameNotifyItemView>.Release(mShowList);
			mShowList = null;
		}
		if (mCheckSet != null)
		{
			CollectionPool<HashSet<uint>, uint>.Release(mCheckSet);
			mCheckSet = null;
		}
		mLastShowTime = -1f;
		base.OnClose();
	}

	private void CloseSelf()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("BattleEnterGameNotifyPanelController");
	}

	private void OnSpawnPlayer(uint playerEntityId)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		AddWaitEntity(world.GetEntity(playerEntityId));
	}

	private void InitExistPlayers()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity[] array = ContextExtension.GetEntities(matcher: CommonMatcher.AllPawnNotOBMatcher, context: world.GetContexts().GetContext<Game>());
		foreach (Entity playerEntity in array)
		{
			AddWaitEntity(playerEntity);
		}
	}

	private void AddWaitEntity(Entity playerEntity)
	{
		if (playerEntity != null && mCheckSet.Add(playerEntity.ID))
		{
			mWaitEntityList.Add(playerEntity);
		}
	}

	protected override void OnUpdate()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (mShowList.Count == 0 && mWaitEntityList.Count == 0)
		{
			return;
		}
		for (int num = mShowList.Count - 1; num >= 0; num--)
		{
			BattleEnterGameNotifyItemView battleEnterGameNotifyItemView = mShowList.get_Item(num);
			battleEnterGameNotifyItemView.OnUpdate(world);
			if (battleEnterGameNotifyItemView.CanRecycle())
			{
				mShowList.RemoveAt(num);
				battleEnterGameNotifyItemView.Recycle(world);
				monoData.listTips.IdleItem(battleEnterGameNotifyItemView.gameObject);
			}
		}
		if (mWaitEntityList.Count > 0 && world.CommandFrameTime - mLastShowTime > 0.2f && mShowList.Count < 5)
		{
			bool flag = false;
			while (mWaitEntityList.Count > 0 && !flag)
			{
				Entity playerEntity = mWaitEntityList.get_Item(0);
				mWaitEntityList.RemoveAt(0);
				if (ShowPlayerEnter(world, playerEntity))
				{
					flag = true;
					mLastShowTime = world.CommandFrameTime;
				}
			}
		}
		_uiLayoutGroup?.RefreshLayout();
	}

	private bool ShowPlayerEnter(World world, Entity playerEntity)
	{
		if (playerEntity == null)
		{
			return false;
		}
		PlayerPropertyAvartarComponent component = playerEntity.GetComponent<PlayerPropertyAvartarComponent>();
		if (component == null)
		{
			return false;
		}
		int nameplateId = component.NameplateId;
		string playerName = component.PlayerName;
		if (nameplateId <= 0)
		{
			return false;
		}
		BattleEnterGameNotifyItemView component2 = monoData.listTips.AddListItem().GetComponent<BattleEnterGameNotifyItemView>();
		component2.Open(world, nameplateId, playerName);
		mShowList.Add(component2);
		return true;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleEnterGameNotifyPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}

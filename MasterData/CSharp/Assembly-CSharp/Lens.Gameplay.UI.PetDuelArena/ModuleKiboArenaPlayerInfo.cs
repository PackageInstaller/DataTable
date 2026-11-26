using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.UI.PetDuelArena;

public class ModuleKiboArenaPlayerInfo : UIModule
{
	public class KiboArenaPlayerInfo
	{
		public ulong playerId;

		public string NpcIcon;

		public bool isNpc;

		public bool isRobot;

		public int heroId;

		public int index;

		public string playerName;
	}

	protected const string ICON_HEAD = "icon_head";

	protected const string TXT_NAME = "txt_name";

	protected const string LIST_PETS = "listPets";

	protected const string ACTIVE_PET = "activePet";

	protected const string ACTIVE_LOADING = "activeLoading";

	protected const string ACTIVE_DISCONNECT = "activeDisconnect";

	protected const string ACTIVE_CONNECTED = "activeConnected";

	protected const string ACTIVE_STATE = "activeState";

	protected const string TXT_NUM = "txtNum";

	protected const string IMG_SORT = "img_Sort";

	protected const string EMPTY_WARN = "emptyWarn";

	protected const string TXT_KIBO_NUMBER = "txt_KiboNumber";

	protected const string LIST_CARDS = "listCards";

	protected LImageBinderWrap<string> m_iconHead;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LListBinderModuleWrap<CellArenaPlayerPet> m_listPets;

	protected GameObjectBinderWrapBool m_activePet;

	protected GameObjectBinderWrapBool m_activeLoading;

	protected GameObjectBinderWrapBool m_activeDisconnect;

	protected GameObjectBinderWrapBool m_activeConnected;

	protected GameObjectBinderWrapBool m_activeState;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	protected LImageBinderWrapColor m_imgSort;

	protected GameObjectBinderWrapBool m_emptyWarn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtKiboNumber;

	protected LListBinderModuleWrap<ModuleKiboArenaPlayerCard> m_listCards;

	protected const string RECT_IMG_HEAD = "rect_imgHead";

	protected const string ANI_PLAYER_STATE = "ani_playerState";

	protected const string IMG_HEAD = "imgHead";

	protected RectTransform m_rectImgHead;

	protected Animation m_aniPlayerState;

	protected LImage m_imgHead;

	private KiboArenaPlayerInfo data;

	private bool isSelf;

	private Texture2D headTex;

	private TimerComponent m_timer;

	private bool isSolo;

	private bool needRefresh;

	private bool isDisconnect;

	private bool isConnected;

	private bool isLoading;

	private bool isShow;

	private Animator _animator;

	private int lastDeadCardCount = -1;

	private int lastAliveReserveCount = -1;

	private bool m_mainUIShowPlayed;

	private List<CellArenaPlayerPet> listCells = new List<CellArenaPlayerPet>();

	private Dictionary<CellArenaPlayerPet, GameObject> cellGoMap = new Dictionary<CellArenaPlayerPet, GameObject>();

	private List<ModuleKiboArenaPlayerCard> listCards = new List<ModuleKiboArenaPlayerCard>();

	private Dictionary<ModuleKiboArenaPlayerCard, GameObject> cardGoMap = new Dictionary<ModuleKiboArenaPlayerCard, GameObject>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectImgHead = bind.GetComponent<RectTransform>("rect_imgHead");
		m_aniPlayerState = bind.GetComponent<Animation>("ani_playerState");
		m_imgHead = bind.GetComponent<LImage>("imgHead");
		m_iconHead = new LImageBinderWrap<string>("icon_head", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_listPets = new LListBinderModuleWrap<CellArenaPlayerPet>("listPets", bind, this);
		m_activePet = new GameObjectBinderWrapBool("activePet", bind);
		m_activeLoading = new GameObjectBinderWrapBool("activeLoading", bind);
		m_activeDisconnect = new GameObjectBinderWrapBool("activeDisconnect", bind);
		m_activeConnected = new GameObjectBinderWrapBool("activeConnected", bind);
		m_activeState = new GameObjectBinderWrapBool("activeState", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txtNum", bind);
		m_imgSort = new LImageBinderWrapColor("img_Sort", bind);
		m_emptyWarn = new GameObjectBinderWrapBool("emptyWarn", bind);
		m_txtKiboNumber = new LTextMeshProUGUIBinderWrap<string>("txt_KiboNumber", bind);
		m_listCards = new LListBinderModuleWrap<ModuleKiboArenaPlayerCard>("listCards", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listPets.Dispose();
		m_listCards.Dispose();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.KiboArenaSummon, OnSummonCallback);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.KiboArenaInFightChange, OnSummonCallback);
		EventAdapter<EKiboDuelStoreEvent>.instance.RegisterEvent(EKiboDuelStoreEvent.kiboKillEvent, OnkiboKillEvent);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.MainUIShow, OnMainUIShow);
		EntityManager.entityOnRemoveHandler.Add(OnEntityChanged);
		_animator = gameObject.GetComponent<Animator>();
		m_activeState.Value = false;
		m_listPets.SetOnAddAction((GameObject obj, int index, bool ani, CellArenaPlayerPet cell) =>
		{
			if (!listCells.Contains(cell))
			{
				listCells.Add(cell);
				cellGoMap.set_Item(cell, obj);
			}
			cell.SetCellGo(obj);
			cell.Init();
			cell.SetShow(isShow: false);
		});
		m_listCards.SetOnAddAction((GameObject obj, int index, bool ani, ModuleKiboArenaPlayerCard cell) =>
		{
			if (!listCards.Contains(cell))
			{
				listCards.Add(cell);
				cardGoMap.set_Item(cell, obj);
			}
			obj.SetActive(value: true);
		});
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (AzurWorld.KiboArenaSystemMgr.mainUIShowDispatched)
		{
			OnMainUIShow(EKiboArenaSystemEvent.MainUIShow, null);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		m_mainUIShowPlayed = false;
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.KiboArenaSummon, OnSummonCallback);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.KiboArenaInFightChange, OnSummonCallback);
		EventAdapter<EKiboDuelStoreEvent>.instance.UnregisterEvent(EKiboDuelStoreEvent.kiboKillEvent, OnkiboKillEvent);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.MainUIShow, OnMainUIShow);
		EntityManager.entityOnRemoveHandler.Remove(OnEntityChanged);
		if (headTex != null)
		{
			PhotoManager.ReleaseTexture(headTex);
		}
	}

	private void OnMainUIShow(EKiboArenaSystemEvent e, VarList v)
	{
		if (!m_mainUIShowPlayed)
		{
			UpdateIcon();
			m_mainUIShowPlayed = true;
			lastDeadCardCount = -1;
			lastAliveReserveCount = -1;
			InitAnimationStatus();
			m_timer.AddTimerOnce("MainUIShow_main", (float f) =>
			{
				_animator?.SetBool("Show", value: true);
			}, 1.216f);
			m_timer.AddTimerOnce("MainUIShow_pet", (float f) =>
			{
				InitShowPets();
			}, 1.316f);
			m_timer.AddTimerOnce("MainUIShow_card", (float f) =>
			{
				InitShowCards();
			}, 1.5f);
			m_timer.AddTimerOnce("MainUIShow_refresh", (float f) =>
			{
				isShow = true;
				DoRefresh();
			}, 2.5f);
		}
	}

	public void InitData(KiboArenaPlayerInfo data, bool isSelf)
	{
		this.data = data;
		this.isSelf = isSelf;
		m_txtName.Value = this.data.playerName;
		InitPetList();
		m_activePet.Value = true;
	}

	private void UpdateIcon()
	{
		if (data == null)
		{
			return;
		}
		string value;
		if (data.isNpc || data.isRobot)
		{
			value = "Assets/Arts/" + data.NpcIcon;
		}
		else
		{
			string[] kiboDuelAvatar = TDBaseTable<TDHeroTable, TDHero, int>.GetData(data.heroId).kiboDuelAvatar;
			if (kiboDuelAvatar == null || kiboDuelAvatar.Length == 0)
			{
				return;
			}
			string text;
			if (isSelf)
			{
				text = kiboDuelAvatar[0];
			}
			else
			{
				text = ((kiboDuelAvatar.Length > 1) ? kiboDuelAvatar[1] : kiboDuelAvatar[0]);
			}
			value = "Assets/Arts/" + text;
		}
		m_iconHead.Value = value;
		InitPetList();
		m_activePet.Value = true;
	}

	public void InitView(string num, string colorHTML)
	{
		m_txtNum.Value = num;
		ColorUtility.TryParseHtmlString(colorHTML, out var color);
		m_imgSort.Value = color;
	}

	private void OnEntityChanged(EntityHandle e)
	{
		if (e != null && e.IsValid() && e.GetEntity<Entity>().data.entityType == EEntityType.KiBo)
		{
			RequestRefresh();
		}
	}

	public void OnSummonCallback(EWorldEvent e, VarList v)
	{
		if (e == EWorldEvent.KiboArenaSummon || e == EWorldEvent.KiboArenaInFightChange)
		{
			RequestRefresh();
		}
	}

	private void OnkiboKillEvent(EKiboDuelStoreEvent e, VarList v)
	{
		RequestRefresh();
	}

	private void RequestRefresh()
	{
		if (!needRefresh)
		{
			needRefresh = true;
			m_timer.AddTimerOnce("refresh", OnNextFrameRefresh, 0f);
		}
	}

	private void OnNextFrameRefresh(float f)
	{
		DoRefresh();
	}

	private void InitPetList()
	{
		m_listPets.Count = KiboDuelAPI.GetMaxSummonCount();
		m_listCards.Count = AzurWorld.KiboDuelArenaMgr.GetKiboEntityCount(data.playerId == AzurWorld.playerMgr.myPlayerId);
	}

	private void DoRefresh()
	{
		needRefresh = false;
		if (!isShow || data == null || data.playerId == 0L)
		{
			return;
		}
		bool flag = data.playerId == AzurWorld.playerMgr.myPlayerId;
		List<int> list = (flag ? AzurWorld.KiboDuelArenaMgr.GetSelfListEnitityId() : AzurWorld.KiboDuelArenaMgr.GetEnemyListEnitityId());
		if (list == null)
		{
			return;
		}
		int kiboEntityCount = AzurWorld.KiboDuelArenaMgr.GetKiboEntityCount(flag);
		int count = AzurWorld.KiboDuelArenaMgr.GetAliveEntityList(flag).Count;
		int num = 0;
		foreach (int item in list)
		{
			KiBoEntity kiBoEntity = EntityManager.GetEntity(item)?.GetEntity<KiBoEntity>();
			if (kiBoEntity != null && kiBoEntity.data.aliveProperty.hp > 0f)
			{
				num++;
			}
		}
		int num2 = kiboEntityCount - num;
		int num3 = math.max(0, count - num);
		int num4 = num2 - num3;
		int num5 = ((lastDeadCardCount >= 0) ? math.max(0, num4 - lastDeadCardCount) : 0);
		lastDeadCardCount = num4;
		int num6 = ((lastAliveReserveCount >= 0) ? math.max(0, lastAliveReserveCount - num3) : 0);
		lastAliveReserveCount = num3;
		int num7 = num3 + num6;
		int num8 = num7 + num4;
		for (int i = 0; i < listCards.Count; i++)
		{
			ModuleKiboArenaPlayerCard card = listCards.get_Item(i);
			if (i < num3)
			{
				card.SetShow(isShow: true);
				card.SetDead(isDead: false);
			}
			else if (i < num7)
			{
				card.SetShow(isShow: false);
				card.SetDead(isDead: false);
			}
			else if (i < num8)
			{
				float interval = ((i < num7 + num5) ? 0.2f : 0f);
				m_timer.AddTimerOnce($"ShowCard_{i}", (float f) =>
				{
					card.SetShow(isShow: true);
					card.SetDead(isDead: true);
				}, interval);
			}
			else
			{
				card.SetShow(isShow: false, Immediate: true);
				card.SetDead(isDead: false, Immediate: true);
			}
		}
		List<int> list2 = new List<int>();
		foreach (int item2 in list)
		{
			KiBoEntity kiBoEntity2 = EntityManager.GetEntity(item2)?.GetEntity<KiBoEntity>();
			if (kiBoEntity2 == null || kiBoEntity2.data.aliveProperty.hp <= 0f)
			{
				continue;
			}
			bool flag2 = false;
			foreach (CellArenaPlayerPet listCell in listCells)
			{
				if (listCell.entityId == item2)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				list2.Add(item2);
			}
		}
		foreach (CellArenaPlayerPet listCell2 in listCells)
		{
			if (listCell2.entityId != 0 && !list.Contains(listCell2.entityId))
			{
				if (list2.Count > 0)
				{
					int newEntityId = list2.get_Item(0);
					list2.RemoveAt(0);
					listCell2.OnReplace(newEntityId);
				}
				else
				{
					listCell2.OnDeath();
				}
			}
		}
		foreach (int item3 in list2)
		{
			foreach (CellArenaPlayerPet listCell3 in listCells)
			{
				if (listCell3.entityId == 0)
				{
					listCell3.OnEnter(item3);
					CellArenaPlayerPet enterCell = listCell3;
					m_timer.AddTimerOnce($"PetEnter_{item3}", (float f) =>
					{
						enterCell.SetDead(dead: false);
						enterCell.SetShow(isShow: true);
					}, 0.166f);
					break;
				}
			}
		}
	}

	private void InitAnimationStatus()
	{
		for (int i = 0; i < listCards.Count; i++)
		{
			ModuleKiboArenaPlayerCard moduleKiboArenaPlayerCard = listCards.get_Item(i);
			moduleKiboArenaPlayerCard.SetShow(isShow: false);
			moduleKiboArenaPlayerCard.SetDead(isDead: false);
		}
		foreach (CellArenaPlayerPet listCell in listCells)
		{
			listCell.SetShow(isShow: false);
			listCell.SetDead(dead: false);
		}
	}

	private void InitShowCards()
	{
		for (int i = 0; i < listCards.Count; i++)
		{
			ModuleKiboArenaPlayerCard card = listCards.get_Item(i);
			float interval = 0.033f * (float)(i + 2);
			m_timer.AddTimerOnce($"ShowCard_Init_{i}", (float f) =>
			{
				card.SetShow(isShow: true);
			}, interval);
		}
	}

	private void InitShowPets()
	{
		if (data == null || data.playerId == 0L)
		{
			return;
		}
		List<int> list = ((data.playerId == AzurWorld.playerMgr.myPlayerId) ? AzurWorld.KiboDuelArenaMgr.GetSelfListEnitityId() : AzurWorld.KiboDuelArenaMgr.GetEnemyListEnitityId());
		if (list == null)
		{
			return;
		}
		List<int> list2 = new List<int>();
		foreach (int item in list)
		{
			KiBoEntity kiBoEntity = EntityManager.GetEntity(item)?.GetEntity<KiBoEntity>();
			if (kiBoEntity == null || kiBoEntity.data.aliveProperty.hp <= 0f)
			{
				continue;
			}
			bool flag = false;
			foreach (CellArenaPlayerPet listCell in listCells)
			{
				if (listCell.entityId == item)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list2.Add(item);
			}
		}
		foreach (CellArenaPlayerPet listCell2 in listCells)
		{
			if (listCell2.entityId != 0 && !list.Contains(listCell2.entityId))
			{
				if (list2.Count > 0)
				{
					int newEntityId = list2.get_Item(0);
					list2.RemoveAt(0);
					listCell2.OnReplace(newEntityId);
				}
				else
				{
					listCell2.OnDeath();
				}
			}
		}
		foreach (int item2 in list2)
		{
			foreach (CellArenaPlayerPet listCell3 in listCells)
			{
				if (listCell3.entityId == 0)
				{
					listCell3.OnEnter(item2);
					CellArenaPlayerPet enterCell = listCell3;
					m_timer.AddTimerOnce($"PetEnter_{item2}", (float f) =>
					{
						enterCell.SetDead(dead: false);
						enterCell.SetShow(isShow: true);
					}, 0.166f);
					break;
				}
			}
		}
	}
}

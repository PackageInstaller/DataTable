using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.NestCoop;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Framework.UI.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI.Nest.Inside;

public class ModuleNestPlayerInfo : UIModule
{
	public class NestPlayerInfo
	{
		public ulong playerId;

		public int npcId;

		public ulong npcGuid;

		public int heroId;

		public int index;

		public string playerName;
	}

	private const string ICON_HEAD = "icon_head";

	private const string TXT_NAME = "txt_name";

	private const string LIST_PETS = "listPets";

	private const string ACTIVE_PET = "activePet";

	private const string ACTIVE_LOADING = "activeLoading";

	private const string ACTIVE_DISCONNECT = "activeDisconnect";

	private const string ACTIVE_CONNECTED = "activeConnected";

	private const string ACTIVE_STATE = "activeState";

	private const string TXT_NUM = "txtNum";

	private const string IMG_SORT = "img_Sort";

	private LImageBinderWrap<string> m_iconHead;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LListBinderModuleWrap<CellNestPlayerPet> m_listPets;

	private GameObjectBinderWrapBool m_activePet;

	private GameObjectBinderWrapBool m_activeLoading;

	private GameObjectBinderWrapBool m_activeDisconnect;

	private GameObjectBinderWrapBool m_activeConnected;

	private GameObjectBinderWrapBool m_activeState;

	private LTextMeshProUGUIBinderWrap<string> m_txtNum;

	private LImageBinderWrapColor m_imgSort;

	private const string RECT_IMG_HEAD = "rect_imgHead";

	private const string ANI_PLAYER_STATE = "ani_playerState";

	private const string IMG_HEAD = "imgHead";

	private RectTransform m_rectImgHead;

	private Animation m_aniPlayerState;

	private LImage m_imgHead;

	private NestPlayerInfo data;

	private Texture2D headTex;

	private TimerComponent m_timer;

	private bool isSolo;

	private bool needRefresh;

	private bool isDisconnect;

	private bool isConnected;

	private bool isLoading;

	private NestCoopPlayerState curPlayerState;

	private List<CellNestPlayerPet> listCells = new List<CellNestPlayerPet>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectImgHead = bind.GetComponent<RectTransform>("rect_imgHead");
		m_aniPlayerState = bind.GetComponent<Animation>("ani_playerState");
		m_imgHead = bind.GetComponent<LImage>("imgHead");
		m_iconHead = new LImageBinderWrap<string>("icon_head", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_listPets = new LListBinderModuleWrap<CellNestPlayerPet>("listPets", bind, this);
		m_activePet = new GameObjectBinderWrapBool("activePet", bind);
		m_activeLoading = new GameObjectBinderWrapBool("activeLoading", bind);
		m_activeDisconnect = new GameObjectBinderWrapBool("activeDisconnect", bind);
		m_activeConnected = new GameObjectBinderWrapBool("activeConnected", bind);
		m_activeState = new GameObjectBinderWrapBool("activeState", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txtNum", bind);
		m_imgSort = new LImageBinderWrapColor("img_Sort", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listPets.Dispose();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		EntityManager.entityBirthHandler.Add(OnEntityChanged);
		EntityManager.entityOnRemoveHandler.Add(OnEntityChanged);
		isSolo = AzurWorld.KiboDuelSystemMgr.IsSoloNest();
		if (!isSolo)
		{
			AzurWorld.NestCoopMgr.RegisterEvent(ENestCoopEvent.ChangePlayerStatus, OnPlayerStatusChanged);
			AzurWorld.NestCoopMgr.RegisterEvent(ENestCoopEvent.SyncServerData, OnServerStatusChanged);
		}
		else
		{
			m_activeState.Value = false;
		}
		m_listPets.SetOnAddAction((GameObject obj, int index, bool ani, CellNestPlayerPet cell) =>
		{
			listCells.Add(cell);
			cell.Init();
		});
	}

	public override void OnClose()
	{
		base.OnClose();
		EntityManager.entityBirthHandler.Remove(OnEntityChanged);
		EntityManager.entityOnRemoveHandler.Remove(OnEntityChanged);
		if (headTex != null)
		{
			PhotoManager.ReleaseTexture(headTex);
		}
		AzurWorld.NestCoopMgr.UnregisterEvent(ENestCoopEvent.ChangePlayerStatus, OnPlayerStatusChanged);
		AzurWorld.NestCoopMgr.UnregisterEvent(ENestCoopEvent.SyncServerData, OnServerStatusChanged);
	}

	public void InitData(NestPlayerInfo data)
	{
		this.data = data;
		m_txtName.Value = this.data.playerName;
		if (IsDefaultHero(data.heroId))
		{
			StoreManager.GetStore<MultiTeamStore>().GetPlayerIcon(this.data.playerId, 3, (Texture2D tex) =>
			{
				if (tex != null)
				{
					if (headTex != null)
					{
						PhotoManager.ReleaseTexture(headTex);
					}
					tex.wrapMode = TextureWrapMode.Clamp;
					headTex = tex;
					Sprite sprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f));
					m_rectImgHead.anchoredPosition = new Vector2(-92.1f, 15f);
					m_imgHead.sprite = sprite;
				}
			}, data.heroId);
		}
		else
		{
			string value = $"Assets/Arts/UI/Icon/HeroS/tex_icon_hero_s_{data.heroId}.png";
			m_iconHead.Value = value;
		}
		if (this.data.npcId != 0)
		{
			string value2 = $"Assets/Arts/UI/Icon/HeroS/tex_icon_hero_s_{data.heroId}.png";
			m_iconHead.Value = value2;
		}
		InitPetList();
		m_timer.AddTimer("update", Update, 1f);
		Update(0f);
		if (this.data.playerId != 0L)
		{
			if (AzurWorld.KiboDuelSystemMgr.IsSoloNest())
			{
				m_activePet.Value = true;
				return;
			}
			NestCoopPlayerState playerState = AzurWorld.NestCoopMgr.GetPlayerState((int)this.data.playerId);
			SetPlayerStatus(playerState);
		}
		else if (this.data.npcGuid != 0L)
		{
			m_activePet.Value = true;
			m_activeLoading.Value = false;
			m_activeDisconnect.Value = false;
		}
	}

	public void InitView(string num, string colorHTML)
	{
		m_txtNum.Value = num;
		ColorUtility.TryParseHtmlString(colorHTML, out var color);
		m_imgSort.Value = color;
	}

	private void OnPlayerStatusChanged(ENestCoopEvent e, VarList v)
	{
		int num = v.GetInt(0);
		NestCoopPlayerState playerStatus = (NestCoopPlayerState)v.GetObject(1);
		if (num != 0 && !isSolo && data != null)
		{
			SetPlayerStatus(playerStatus);
		}
	}

	private void OnServerStatusChanged(ENestCoopEvent e, VarList v)
	{
		if (data != null && data.playerId != 0L)
		{
			NestCoopPlayerState playerState = AzurWorld.NestCoopMgr.GetPlayerState((int)data.playerId);
			SetPlayerStatus(playerState);
		}
	}

	private void OnEntityChanged(EntityHandle e)
	{
		if (e != null && e.IsValid() && e.GetEntity<Entity>().data.entityType == EEntityType.KiBo)
		{
			needRefresh = true;
		}
	}

	private void SetPlayerStatus(NestCoopPlayerState status)
	{
		NestCoopStatus getNestCoopStatus = AzurWorld.NestCoopMgr.GetNestCoopStatus;
		m_activePet.Value = status == NestCoopPlayerState.NcpsReady && getNestCoopStatus == NestCoopStatus.NccsStart;
		m_activeState.Value = getNestCoopStatus != NestCoopStatus.NccsStart || status == NestCoopPlayerState.NcpsNone || status == NestCoopPlayerState.NcpsQuit || status == NestCoopPlayerState.NcpsLoad;
		m_activeLoading.Value = status == NestCoopPlayerState.NcpsLoad;
		m_activeDisconnect.Value = status == NestCoopPlayerState.NcpsQuit || status == NestCoopPlayerState.NcpsNone;
		m_activeConnected.Value = status == NestCoopPlayerState.NcpsReady && (getNestCoopStatus == NestCoopStatus.NccsReady1 || getNestCoopStatus == NestCoopStatus.NccsReady2 || getNestCoopStatus == NestCoopStatus.NccsPreStart);
		if (m_activeDisconnect.Value && !isDisconnect)
		{
			m_aniPlayerState.Rewind();
			m_aniPlayerState.Play("anim_DuelNestCoopInfo_playerStatus_todisconnect");
		}
		else if (m_activeConnected.Value && !isConnected)
		{
			m_aniPlayerState.Rewind();
			m_aniPlayerState.Play("anim_DuelNestCoopInfo_playerStatus_toloaded");
		}
		else if (m_activeLoading.Value && !isLoading)
		{
			m_aniPlayerState.Rewind();
			m_aniPlayerState.Play("anim_DuelNestCoopInfo_playerStatus_in");
		}
		isDisconnect = m_activeDisconnect.Value;
		isConnected = m_activeConnected.Value;
		isLoading = m_activeLoading.Value;
		curPlayerState = status;
	}

	private void InitPetList()
	{
		m_listPets.Count = 3;
	}

	private void Update(float f)
	{
		if (!needRefresh || (data.playerId == 0L && data.npcGuid == 0L))
		{
			return;
		}
		needRefresh = false;
		List<int> list = null;
		if (data.playerId != 0L)
		{
			list = AzurWorld.KiboDuelSystemMgr.GetPetEntityIdByPlayerId(data.playerId);
		}
		else if (data.npcGuid != 0L)
		{
			list = AzurWorld.KiboDuelSystemMgr.GetPetEntityIdByNpcId(data.npcGuid);
		}
		if (list == null)
		{
			return;
		}
		List<CellNestPlayerPet> list2 = new List<CellNestPlayerPet>();
		foreach (CellNestPlayerPet listCell in listCells)
		{
			list2.Add(listCell);
		}
		List<int> list3 = ListPool2<int>.Get();
		foreach (int item in list)
		{
			bool flag = false;
			foreach (CellNestPlayerPet item2 in m_listPets.ModuleTable)
			{
				if (item2.entityId == item)
				{
					flag = true;
					list2.Remove(item2);
					break;
				}
			}
			if (!flag)
			{
				list3.Add(item);
			}
		}
		for (int i = 0; i < list3.Count; i++)
		{
			int num = list3.get_Item(i);
			if (i < list2.Count)
			{
				list2.get_Item(i).SetData(num);
			}
		}
		ListPool2<int>.Release(list3);
	}

	private bool IsDefaultHero(int heroId)
	{
		int num = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_FEMALE);
		int num2 = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_MALE);
		if (heroId != num)
		{
			return heroId == num2;
		}
		return true;
	}
}

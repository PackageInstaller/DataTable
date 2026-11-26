using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleTeamMember : UIModule
{
	private MultTeamNumData m_MultTeamNumData = new MultTeamNumData();

	private UnityAction<int> m_ClickListener;

	private UnityAction<int> m_InviteListener;

	private int CONST_HERO_NUM = 3;

	private int m_Pos = -1;

	private int m_ControlHeroID;

	private ulong m_SelfPlayerId;

	private CancellationTokenSource m_AvatarRequestCts;

	private const string C_KIBO_PET = "UI/Texture/PetPixelIcon/tex_icon_pet_{0}_1.png";

	private GameObject m_GoEmpty;

	private LButton m_BtnInvite;

	private LButton m_BtnClick;

	private GameObject m_GoTeamMember;

	private LTextMeshProUGUI m_TxtState;

	private LImage m_ImageState;

	private LImage m_ImagePos;

	private GameObject m_GoLeader;

	private LTextMeshProUGUI m_TxtName;

	private LTextMeshProUGUI m_TxtLv;

	private LImage m_ImgReady;

	private List<ModuleMultiHeroHead> m_MultiHeroHeads = new List<ModuleMultiHeroHead>(3);

	private LImage m_ImgHero;

	private LImage m_ImgHeroMask;

	private GameObject m_KiboNode;

	private GameObject m_KiboEmpty;

	private LImage m_ImgKibo;

	private GameObject m_TxtInvitedMembers;

	private GameObject m_GoOwner;

	private GameObject m_GoOther;

	private Animator m_AnimatorSlot;

	private LFrameAnimSpriteImage m_Eft;

	private GameObject m_GoEft;

	private List<string> m_HeadNameList = new List<string> { "ModuleMultiHeroHead_01", "ModuleMultiHeroHead_02", "ModuleMultiHeroHead_03" };

	public override void Created()
	{
		InitStaticUI();
		InitStaticModule();
		m_BtnInvite?.onClick.AddListener(OnClickInviteCallback);
		m_BtnClick?.onClick.AddListener(OnClickCallBack);
		m_SelfPlayerId = LuaShitManager.L_PlayerStore.DoFunc<ulong>("getPlayerId");
	}

	public override void Destroy()
	{
		CancelAvatarRequest();
		ClearStaticUI();
		ClearStaticModule();
		RemoveInviteAllListener();
		RemoveClickListenerAllListener();
		base.Destroy();
	}

	public void RefreshEmptyState(bool isEmpty)
	{
		SetEmptyVisibility(isEmpty);
		SetTeamMemberVisibility(!isEmpty);
		if (isEmpty)
		{
			m_MultTeamNumData = null;
			CancelAvatarRequest();
		}
	}

	public MultTeamNumData GetMultTeamNumData()
	{
		return m_MultTeamNumData;
	}

	public void InitPos(int pos)
	{
		m_Pos = pos;
	}

	public int GetPos()
	{
		return m_Pos;
	}

	public int GetControlHeroID()
	{
		return m_ControlHeroID;
	}

	public void RefreshTeamState(MultTeamNumData teamData)
	{
		if (teamData != null)
		{
			m_MultTeamNumData = teamData;
			RefreshPos(teamData.TeamPos);
			SetLeaderVisibility(teamData.IsLeader);
			SetTxtName(teamData.PlayerName);
			SetTxtLv(teamData.Level.ToString());
			RefreshTeamMemberState(teamData.IsLeader || teamData.IsReady, teamData.PlayerState);
			RefreshTeamHero(teamData);
			m_ControlHeroID = teamData.MainHeroPos;
			bool flag = teamData.TryGetHeroById(teamData.MainHeroPos, out var data);
			RefreshMainHero(clothingId: flag ? data.ClothingId : teamData.MainHeroPos, heroId: teamData.MainHeroPos);
			if (flag)
			{
				SetKibo(data.KiboId, data.KiboIsFlashed, data.KiboSpecial);
			}
			SetOwner(teamData.PlayerId == (int)m_SelfPlayerId);
		}
	}

	public void SetInviteMemberVisibility(bool visible)
	{
		SetTxtInviteMembersVisible(visible);
	}

	public void LockInviteBtn(bool isLock)
	{
		m_BtnInvite.interactable = !isLock;
	}

	public void RefreshTeamMemberState(bool isReady, EMultiTeamPlayerState state)
	{
		if (isReady || state == EMultiTeamPlayerState.InTeam)
		{
			m_ImageState?.gameObject.SetActive(value: false);
		}
		else
		{
			m_ImageState?.gameObject.SetActive(value: true);
		}
		SetReady(isReady);
		string empty = string.Empty;
		SetTxTMemberState(state switch
		{
			EMultiTeamPlayerState.InWorld => TDWordsTable.GetValue("residual_code_moduleteammember_01"), 
			EMultiTeamPlayerState.InTeam => TDWordsTable.GetValue("residual_code_moduleteammember_02"), 
			EMultiTeamPlayerState.InSelect => TDWordsTable.GetValue("residual_code_moduleteammember_03"), 
			_ => TDWordsTable.GetValue("residual_code_moduleteammember_01"), 
		});
	}

	public void RefreshTeamHero(MultTeamNumData data)
	{
		if (data == null)
		{
			return;
		}
		for (int i = 0; i < m_MultiHeroHeads.Count; i++)
		{
			m_MultiHeroHeads.get_Item(i)?.SetActive(isActive: true);
			if (data.Heroes.TryGetValue(i, out var value))
			{
				if (value.HeroId == data.MainHeroPos)
				{
					m_MultiHeroHeads.get_Item(i)?.SetActive(isActive: false);
					continue;
				}
				m_MultiHeroHeads.get_Item(i)?.SetActive(isActive: true);
				m_MultiHeroHeads.get_Item(i).Init(value.HeroId, value.KiboId, data.PlayerId, value.ClothingId);
			}
			else
			{
				m_MultiHeroHeads.get_Item(i).SetEmpty();
			}
		}
	}

	public void AddInviteCallback(UnityAction<int> listener)
	{
		AddInviteListener(listener);
	}

	public void AddClickCallback(UnityAction<int> listener)
	{
		AddClickListener(listener);
	}

	public void PlaySlotAnimation(string stateName)
	{
		m_AnimatorSlot.Play(stateName, 0, 0f);
	}

	public int GetTeamPos(int playerId)
	{
		if (m_MultTeamNumData != null && m_MultTeamNumData.PlayerId == playerId)
		{
			return m_MultTeamNumData.TeamPos;
		}
		return 0;
	}

	private void RefreshPos(int pos)
	{
		string empty = string.Empty;
		SetImagePos(empty);
	}

	public bool TryGetHeroHeadByPos(int heroPos, out ModuleMultiHeroHead heroHead)
	{
		heroHead = null;
		if (m_MultiHeroHeads == null || m_MultiHeroHeads.Count <= heroPos)
		{
			return false;
		}
		heroHead = m_MultiHeroHeads.get_Item(heroPos);
		return true;
	}

	private void OnClickCallBack()
	{
		if (m_MultTeamNumData != null)
		{
			m_ClickListener?.Invoke(m_MultTeamNumData.PlayerId);
		}
		else
		{
			m_ClickListener?.Invoke(0);
		}
	}

	private void OnClickInviteCallback()
	{
		m_InviteListener?.Invoke(m_Pos);
	}

	private void RefreshMainHero(int heroId, int clothingId)
	{
		CancelAvatarRequest();
		if (GameUtil.IsMainHero(heroId))
		{
			if (m_MultTeamNumData != null && m_MultTeamNumData.PlayerId != (int)m_SelfPlayerId)
			{
				int playerId = m_MultTeamNumData.PlayerId;
				CancellationTokenSource requestCts = CancellationTokenSource.CreateLinkedTokenSource(gameObject.GetCancellationTokenOnDestroy());
				m_AvatarRequestCts = requestCts;
				AzurWorld.avatarMgr.GetOtherData(playerId, (AvatarData avatarData) =>
				{
					requestCts.Dispose();
					m_AvatarRequestCts = null;
					RefreshMainHeroPic(heroId, avatarData);
				}, requestCts.Token);
			}
			else
			{
				RefreshMainHeroPic(heroId, AzurWorld.avatarMgr.GetSelfData());
			}
		}
		else
		{
			TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(clothingId);
			if (data != null && data.avatarTexture.Length > 5)
			{
				string text = data.avatarTexture[5];
				SetImgHero(text);
				SetImgHeroMask(text);
			}
		}
	}

	private void CancelAvatarRequest()
	{
		m_AvatarRequestCts?.Cancel();
		m_AvatarRequestCts?.Dispose();
		m_AvatarRequestCts = null;
	}

	private void RefreshMainHeroPic(int heroId, AvatarData avatarData)
	{
		if (avatarData == null)
		{
			EPlayerSexType sexByHeroId = GameUtil.GetSexByHeroId(heroId);
			avatarData = AzurWorld.avatarMgr.GetDefaultData((int)sexByHeroId);
		}
		string teamPic = avatarData.GetTeamPic();
		if (!string.IsNullOrEmpty(teamPic))
		{
			SetImgHero(teamPic);
			SetImgHeroMask(teamPic);
		}
	}

	private void SetKibo(int kiboId, bool isFlash, int color)
	{
		if (TDBaseTable<TDPetTable, TDPet, int>.GetData(kiboId) == null)
		{
			SetKiboVisible(visible: false);
			return;
		}
		SetKiboVisible(visible: true);
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(kiboId);
		if (data != null)
		{
			if (color == 0)
			{
				SetImageKibo(data.petPixelIcon[0]);
			}
			else if (data.petPixelIconSp.Count > color - 1)
			{
				SetImageKibo(data.petPixelIconSp.get_Item(color - 1).get_Item(0));
			}
		}
		SetPetEft(isFlash);
	}

	private void InitStaticModule()
	{
		m_MultiHeroHeads.Clear();
		foreach (string headName in m_HeadNameList)
		{
			ModuleMultiHeroHead moduleMultiHeroHead = UIEntityRegistry.CreateAndAddEntity<ModuleMultiHeroHead, GameObject>(bind.GetComponent<RectTransform>(headName)?.gameObject, this);
			if (moduleMultiHeroHead != null)
			{
				m_MultiHeroHeads.Add(moduleMultiHeroHead);
			}
			else
			{
				LogError(headName);
			}
		}
	}

	private void ClearStaticModule()
	{
		if (m_MultiHeroHeads == null)
		{
			return;
		}
		foreach (ModuleMultiHeroHead multiHeroHead in m_MultiHeroHeads)
		{
			UIEntityRegistry.ReleaseAndRemoveEntity(multiHeroHead);
			multiHeroHead?.Destroy();
		}
		m_MultiHeroHeads.Clear();
	}

	private void InitStaticUI()
	{
		m_GoEmpty = bind.GetComponent<RectTransform>("go_empty")?.gameObject;
		m_BtnInvite = bind.GetComponent<LButton>("btn_invite");
		m_GoTeamMember = bind.GetComponent<RectTransform>("go_mumber")?.gameObject;
		m_TxtState = bind.GetComponent<LTextMeshProUGUI>("txt_state");
		m_ImageState = bind.GetComponent<LImage>("img_state");
		m_ImagePos = bind.GetComponent<LImage>("img_pos");
		m_GoLeader = bind.GetComponent<RectTransform>("img_leader")?.gameObject;
		m_TxtName = bind.GetComponent<LTextMeshProUGUI>("txt_name");
		m_TxtLv = bind.GetComponent<LTextMeshProUGUI>("txt_lv");
		m_BtnClick = bind.GetComponent<LButton>("btn_bg");
		m_ImgHero = bind.GetComponent<LImage>("img_hero");
		m_ImgHeroMask = bind.GetComponent<LImage>("img_hero_mask");
		m_KiboEmpty = bind.GetComponent<RectTransform>("pet_empty")?.gameObject;
		m_KiboNode = bind.GetComponent<RectTransform>("pet_content")?.gameObject;
		m_ImgKibo = bind.GetComponent<LImage>("img_icon");
		m_ImgReady = bind.GetComponent<LImage>("img_ready");
		m_TxtInvitedMembers = bind.GetComponent<RectTransform>("txt_invite")?.gameObject;
		m_GoOwner = bind.GetComponent<RectTransform>("img_owner")?.gameObject;
		m_GoOther = bind.GetComponent<RectTransform>("img_other")?.gameObject;
		m_AnimatorSlot = bind.GetComponent<Animator>("animator_player");
		m_GoEft = bind.GetComponent<RectTransform>("imgSpecialEft")?.gameObject;
		m_Eft = bind.GetComponent<RectTransform>("imgSpecialEft")?.GetComponent<LFrameAnimSpriteImage>();
		if (m_Eft == null)
		{
			LogError("m_Eft");
		}
		if (m_GoEft == null)
		{
			LogError("m_GoEft");
		}
		if (m_AnimatorSlot == null)
		{
			LogError("m_AnimatorSlot");
		}
		if (m_ImgHeroMask == null)
		{
			LogError("m_ImgHeroMask");
		}
		if (m_GoOwner == null)
		{
			LogError("m_GoOwner");
		}
		if (m_TxtInvitedMembers == null)
		{
			LogError("m_TxtInvitedMembers");
		}
		if (m_ImgReady == null)
		{
			LogError("img_ready");
		}
		if (m_KiboEmpty == null)
		{
			LogError("pet_empty");
		}
		if (m_KiboNode == null)
		{
			LogError("pet_content");
		}
		if (m_ImgKibo == null)
		{
			LogError("img_icon");
		}
		if (m_ImgHero == null)
		{
			LogError("img_hero");
		}
		if (m_BtnClick == null)
		{
			LogError("btn_bg");
		}
		if (m_GoEmpty == null)
		{
			LogError("go_empty");
		}
		if (m_BtnInvite == null)
		{
			LogError("btn_invite");
		}
		if (m_GoTeamMember == null)
		{
			LogError("go_mumber");
		}
		if (m_TxtState == null)
		{
			LogError("txt_state");
		}
		if (m_ImageState == null)
		{
			LogError("img_state");
		}
		if (m_GoLeader == null)
		{
			LogError("img_leader");
		}
		if (m_TxtName == null)
		{
			LogError("txt_name");
		}
		if (m_TxtLv == null)
		{
			LogError("txt_lv");
		}
	}

	private void ClearStaticUI()
	{
		m_GoEmpty = null;
		m_BtnInvite = null;
		m_GoTeamMember = null;
		m_TxtState = null;
		m_ImageState = null;
		m_ImagePos = null;
		m_GoLeader = null;
		m_TxtName = null;
		m_TxtLv = null;
		m_ImgReady = null;
		m_ImgHero = null;
		m_ImgHeroMask = null;
		m_KiboEmpty = null;
		m_KiboNode = null;
		m_ImgKibo = null;
	}

	private void LogError(string message)
	{
		MJLog.LogError("UI，初始化 {0} UI bind失败，UI总节点名字 {1}", message, gameObject.name);
	}

	private void SetOwner(bool isOwner)
	{
		m_GoOwner?.SetActive(isOwner);
		m_GoOther?.SetActive(!isOwner);
	}

	private void SetTxtInviteMembersVisible(bool visible)
	{
		m_TxtInvitedMembers?.SetActive(visible);
		SetEmptyVisibility(!visible);
	}

	public void SetReady(bool isReady)
	{
		m_ImgReady?.gameObject.SetActive(isReady);
	}

	private void SetPetEft(bool isFlash)
	{
		m_GoEft?.SetActive(isFlash);
		if (isFlash)
		{
			m_Eft?.Play();
		}
		else
		{
			m_Eft?.Stop();
		}
	}

	private void SetKiboVisible(bool visible)
	{
		m_KiboNode?.SetActive(visible);
		m_KiboEmpty?.SetActive(!visible);
	}

	private void SetImageKibo(string icon)
	{
		if (!string.IsNullOrEmpty(icon))
		{
			m_ImgKibo?.LoadSprite(icon);
		}
	}

	private void SetEmptyVisibility(bool visible)
	{
		m_GoEmpty?.SetActive(visible);
	}

	private void AddInviteListener(UnityAction<int> callback)
	{
		m_InviteListener = callback;
	}

	private void RemoveInviteAllListener()
	{
		m_BtnInvite?.onClick.RemoveAllListeners();
	}

	private void AddClickListener(UnityAction<int> callback)
	{
		m_ClickListener = callback;
	}

	private void RemoveClickListenerAllListener()
	{
		m_BtnClick?.onClick.RemoveAllListeners();
	}

	private void SetTeamMemberVisibility(bool visible)
	{
		m_GoTeamMember?.SetActive(visible);
		m_GoEmpty?.SetActive(!visible);
	}

	private void SetTxTMemberState(string state)
	{
		if (!string.IsNullOrEmpty(state) & (m_TxtState != null))
		{
			m_TxtState.text = state;
		}
	}

	private void SetImageState(string state)
	{
		if (!string.IsNullOrEmpty(state))
		{
			m_ImageState?.LoadSprite(state);
		}
	}

	private void SetImagePos(string pos)
	{
		if (!string.IsNullOrEmpty(pos))
		{
			m_ImagePos?.LoadSprite(pos);
		}
	}

	private void SetLeaderVisibility(bool isLeader)
	{
		m_GoLeader?.SetActive(isLeader);
	}

	private void SetTxtName(string name)
	{
		if (!string.IsNullOrEmpty(name) & (m_TxtName != null))
		{
			m_TxtName.text = name;
		}
	}

	private void SetTxtLv(string lv)
	{
		if (!string.IsNullOrEmpty(lv) & (m_TxtLv != null))
		{
			m_TxtLv.text = lv;
		}
	}

	private void SetImgHero(string icon)
	{
		if (!string.IsNullOrEmpty(icon))
		{
			m_ImgHero?.LoadSprite(icon, isAtlas: false);
		}
	}

	private void SetImgHeroMask(string icon)
	{
		if (!string.IsNullOrEmpty(icon))
		{
			m_ImgHeroMask?.LoadSprite(icon, isAtlas: false);
		}
	}
}

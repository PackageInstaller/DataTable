using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleNestMember : UIModule
{
	private NestTeamData m_MultTeamNumData = new NestTeamData();

	private UnityAction<int> m_ClickListener;

	private UnityAction<int> m_InviteListener;

	private int CONST_HERO_NUM = 3;

	private int m_Pos = -1;

	private ulong m_SelfPlayerId;

	private const string C_KIBO_PET = "UI/Texture/PetPixelIcon/tex_icon_pet_{0}_1.png";

	private Material mat;

	private bool isHeroChanged;

	private readonly Dictionary<int, float> m_posTimeWait = new Dictionary<int, float>
	{
		{ 0, 0.05f },
		{ 1, 0.07f },
		{ 2, 0.09f }
	};

	private TimerComponent m_TimerComponent;

	private bool isMobile;

	private bool bIsLoading;

	private RectTransform m_maskRole;

	private LContentSizeFitterWithMax m_contentSizeMemeberInfo;

	private RectTransform m_memberInfo;

	private GameObject m_GoEmpty;

	private LButton m_BtnInvite;

	private LTextMeshProUGUI m_TxtName;

	private LTextMeshProUGUI m_TxtLv;

	private List<ModuleMultiHeroHead> m_MultiHeroHeads = new List<ModuleMultiHeroHead>(3);

	private GameObject m_TxtInvitedMembers;

	private Animator m_AnimatorSlot;

	private LToggle m_isConnected;

	private LToggle m_isLeader;

	private LToggle m_isReady;

	private ModuleNestPetList m_ModuleNestPetList = new ModuleNestPetList();

	private LRawImage m_RT;

	private LButton m_btnChangeHero;

	private LImage m_ImgHero;

	private GameObject m_GoRT;

	private GameObject m_GoImgHero;

	private LImage m_ImgHeroMask;

	private Animation anim_OnlineState;

	public override void Created()
	{
		InitStaticUI();
		InitStaticModule();
		m_BtnInvite?.onClick.AddListener(OnClickInviteCallback);
		m_SelfPlayerId = LuaShitManager.L_PlayerStore.DoFunc<ulong>("getPlayerId");
		m_btnChangeHero?.onClick.AddListener(OnClickCallBack);
		m_TimerComponent = AddComponent<TimerComponent>();
		isMobile = AppConfigManager.IsMobilePlatformForUI;
		RefreshPlatform(isMobile);
		m_contentSizeMemeberInfo.maxWidth = (isMobile ? 250 : 320);
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void Destroy()
	{
		ClearStaticUI();
		m_TimerComponent.ClearTimer();
		RemoveInviteAllListener();
	}

	public NestTeamData GetMultTeamNumData()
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

	public void RefreshTeamState(NestTeamData teamData, bool isInit = false, bool isShow = false, NestTeamScene _scene = null)
	{
		bool flag = teamData == null;
		SetImgHeroShow(!flag && isMobile);
		if (!m_AnimatorSlot.GetBool("Filled") && !flag && !isInit && !isShow)
		{
			AudioManager.Play("Play_SFX_System_UI_Nest_Role");
		}
		SetSlotAnimatorParam("Filled", !flag);
		if (isShow)
		{
			if (flag)
			{
				PlaySlotAnimation("init_empty", 0);
			}
			else if (teamData.IsReady || teamData.IsLeader)
			{
				PlaySlotAnimation("init_ready", 0);
			}
			else
			{
				PlaySlotAnimation("init_filled", 0);
			}
		}
		if (isInit)
		{
			PlaySlotAnimation("show", 1);
			if (!flag)
			{
				m_TimerComponent.AddTimerOnce("waitShow" + m_Pos, (float timerOut) =>
				{
					PlaySlotAnimation("join", 0);
				}, m_posTimeWait.get_Item(m_Pos));
			}
		}
		else
		{
			PlaySlotAnimation("init_show", 1);
		}
		if (!flag)
		{
			SetSlotAnimatorParam("Ready", teamData.IsReady || teamData.IsLeader);
			if (m_MultTeamNumData != null && m_MultTeamNumData.MainHeroPos != 0 && teamData.MainHeroPos != 0)
			{
				if (teamData.MainHeroPos != m_MultTeamNumData.MainHeroPos)
				{
					RefreshMainHero(teamData.MainHeroPos, teamData.ClothingId, maskOnly: true);
					isHeroChanged = true;
					m_TimerComponent.AddTimerOnce("changeHeroAnimationWait" + m_Pos, (float timerOut) =>
					{
						AudioManager.Play("Play_SFX_System_UI_Nest_Role");
						m_AnimatorSlot.SetTrigger("Change");
						m_TimerComponent.AddTimerOnce("changeHeroAnimation" + m_Pos, (float num) =>
						{
							isHeroChanged = false;
							RefreshInfo(teamData, _scene, isInit | isShow);
						}, 0.1f);
					}, 0.3f);
				}
				else if (!isHeroChanged)
				{
					RefreshInfo(teamData, _scene, isInit | isShow);
				}
			}
			else if (!isHeroChanged)
			{
				RefreshInfo(teamData, _scene, isInit | isShow);
			}
		}
		else
		{
			SetSlotAnimatorParam("Ready", isTrue: false);
			m_ModuleNestPetList.ClearData();
		}
		m_MultTeamNumData = teamData;
	}

	public bool IsPlayingAnimation(string animationName, int layerIndex = 0)
	{
		if (m_AnimatorSlot == null)
		{
			return false;
		}
		return m_AnimatorSlot.GetCurrentAnimatorStateInfo(layerIndex).IsName(animationName);
	}

	private void RefreshInfo(NestTeamData teamData, NestTeamScene _scene, bool isInit)
	{
		SetLeaderVisibility(teamData.IsLeader);
		bool ready = bIsLoading || teamData.IsReady;
		SetReady(ready);
		SetTxtName(teamData.PlayerName);
		SetTxtLv(teamData.Level.ToString());
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_memberInfo);
		RefreshPetList(teamData);
		SetRTMaterial();
		RefreshMainHero(teamData.MainHeroPos, teamData.ClothingId);
		RefreshOnlineState(teamData.IsOnline, isInit);
		_scene?.SwitchCharacter(m_Pos);
	}

	private void RefreshOnlineState(bool isOnline, bool isInit)
	{
		if (isOnline && !m_isConnected.isOn && !isInit)
		{
			anim_OnlineState.Play("anim_nest_member_connected");
			m_TimerComponent.AddTimerOnce("reconnect", (float timerOut) =>
			{
				SetIsConnected(isOnline);
			}, 0.5f);
		}
		else if (!isOnline && m_isConnected.isOn)
		{
			SetIsConnected(isOnline);
			anim_OnlineState.Play("anim_nest_member_disconnected");
		}
		else
		{
			SetIsConnected(isOnline);
		}
	}

	private void _RefreshInfo(NestTeamData teamData)
	{
	}

	public void SetRTImage(RenderTexture RT)
	{
		SetRT(RT);
	}

	public void SetRTMaterial()
	{
		mat = Object.Instantiate(m_RT.material);
		mat.EnableKeyword("FIX_TO_GAMMA");
		m_RT.material = mat;
	}

	public void SetInviteMemberVisibility(bool visible)
	{
		SetTxtInviteMembersVisible(visible);
	}

	public void LockInviteBtn(bool isLock)
	{
		m_BtnInvite.interactable = !isLock;
	}

	public void RefreshPetList(NestTeamData data)
	{
		if (data != null)
		{
			m_ModuleNestPetList.RefreshList(data);
		}
	}

	public void RefreshTeamMemberState(bool isLeader, bool isReady, EMultiTeamPlayerState state)
	{
		if (m_MultTeamNumData != null)
		{
			if (!m_MultTeamNumData.IsReady & isReady)
			{
				AudioManager.Play("Play_SFX_System_UI_Nest_Ready");
			}
			else if (m_MultTeamNumData.IsReady && !isReady)
			{
				AudioManager.Play("Play_SFX_System_UI_Nest_NoReady");
			}
			SetSlotAnimatorParam("Ready", isReady | isLeader);
			SetLeaderVisibility(isLeader);
			SetReady(isReady);
			m_MultTeamNumData.IsLeader = isLeader;
			m_MultTeamNumData.IsReady = isReady;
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

	public void PlaySlotAnimation(string stateName, int layer)
	{
		m_AnimatorSlot.Play(stateName, layer, 0f);
	}

	public void SetSlotAnimatorParam(string param, bool isTrue)
	{
		m_AnimatorSlot.SetBool(param, isTrue);
	}

	public bool CheckAnimatorState(string state)
	{
		if (m_AnimatorSlot.GetCurrentAnimatorStateInfo(0).IsName(state))
		{
			return true;
		}
		return false;
	}

	public int GetTeamPos(int playerId)
	{
		if (m_MultTeamNumData != null && m_MultTeamNumData.PlayerId == playerId)
		{
			return m_MultTeamNumData.TeamPos;
		}
		return 0;
	}

	public void SetIsLoading(bool value)
	{
		bIsLoading = value;
		m_ModuleNestPetList?.SetIsLoading(bIsLoading);
	}

	private void OpenPagePetDuelMain()
	{
		UIManager.OpenCutin(6);
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("isPlayerSelf", value: true);
		luaOptions.table.Set("isNestFormation", value: true);
		luaOptions.table.Set("changeHero", value: true);
		UIManager.Open("pagePetDuelMain", luaOptions);
	}

	private void onClickChangeHero()
	{
		if (bIsLoading || LuaShitManager.L_PlayerStore.DoFunc<int>("getPlayerId") != m_MultTeamNumData.PlayerId)
		{
			return;
		}
		if (!m_MultTeamNumData.IsLeader && m_MultTeamNumData.IsReady)
		{
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			string value = TDWordsTable.GetValue("residual_code_pagenestteam_09");
			pageCommonTipParams.txtContent = value;
			pageCommonTipParams.confirmCallback = () =>
			{
				OpenPagePetDuelMain();
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		else
		{
			OpenPagePetDuelMain();
		}
	}

	private void RefreshPos(int pos)
	{
		_ = string.Empty;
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

	public void RefreshMainHero(int heroId, int clothingId, bool maskOnly = false)
	{
		TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(clothingId);
		if (data != null && data.avatarTexture.Length > 5)
		{
			string text = data.avatarTexture[5];
			if (isMobile && !maskOnly)
			{
				SetImgHero(text);
			}
			SetImgHeroMask(text);
		}
	}

	private void SetKibo(int kiboId)
	{
		_ = TDBaseTable<TDPetTable, TDPet, int>.GetData(kiboId) == null;
	}

	private void InitStaticModule()
	{
		m_ModuleNestPetList = AddModule<ModuleNestPetList, GameObject>(this, bind.GetComponent<RectTransform>("moduleNestPetInfo")?.gameObject);
		if (m_ModuleNestPetList == null)
		{
			LogError("m_ModuleNestPetList");
		}
		m_ModuleNestPetList?.SetIsLoading(bIsLoading);
	}

	private void InitStaticUI()
	{
		m_memberInfo = bind.GetComponent<RectTransform>("member_info");
		m_contentSizeMemeberInfo = bind.GetComponent<LContentSizeFitterWithMax>("size_memberInfo");
		m_maskRole = bind.GetComponent<RectTransform>("mask_role");
		m_GoEmpty = bind.GetComponent<RectTransform>("go_empty")?.gameObject;
		m_BtnInvite = bind.GetComponent<LButton>("btn_invite");
		m_TxtName = bind.GetComponent<LTextMeshProUGUI>("txt_name");
		m_TxtLv = bind.GetComponent<LTextMeshProUGUI>("txt_lv");
		m_TxtInvitedMembers = bind.GetComponent<RectTransform>("txt_invite")?.gameObject;
		m_AnimatorSlot = bind.GetComponent<Animator>("animator_player");
		m_RT = bind.GetComponent<LRawImage>("img_RT");
		m_isConnected = bind.GetComponent<LToggle>("toggle_isConnected");
		m_isLeader = bind.GetComponent<LToggle>("toggle_isLeader");
		m_isReady = bind.GetComponent<LToggle>("toggle_isReady");
		m_btnChangeHero = bind.GetComponent<LButton>("btn_changeHero");
		m_ImgHero = bind.GetComponent<LImage>("img_hero");
		m_ImgHeroMask = bind.GetComponent<LImage>("img_hero_mask");
		m_GoRT = bind.GetComponent<RectTransform>("go_RT")?.gameObject;
		m_GoImgHero = bind.GetComponent<RectTransform>("go_imgHero")?.gameObject;
		anim_OnlineState = bind.GetComponent<Animation>("state_disconnected");
		if (anim_OnlineState == null)
		{
			LogError("anim_OnlineState");
		}
		if (m_GoRT == null)
		{
			LogError("go_RT");
		}
		if (m_GoImgHero == null)
		{
			LogError("go_imgHero");
		}
		if (m_btnChangeHero == null)
		{
			LogError("m_btnChangeHero");
		}
		if (m_isConnected == null)
		{
			LogError("m_isConnected");
		}
		if (m_isLeader == null)
		{
			LogError("m_isLeader");
		}
		if (m_isReady == null)
		{
			LogError("m_isReady");
		}
		if (m_RT == null)
		{
			LogError("m_RT");
		}
		if (m_AnimatorSlot == null)
		{
			LogError("m_AnimatorSlot");
		}
		if (m_TxtInvitedMembers == null)
		{
			LogError("m_TxtInvitedMembers");
		}
		if (m_maskRole == null)
		{
			LogError("mask_role");
		}
		if (m_GoEmpty == null)
		{
			LogError("go_empty");
		}
		if (m_BtnInvite == null)
		{
			LogError("btn_invite");
		}
		if (m_TxtName == null)
		{
			LogError("txt_name");
		}
		if (m_TxtLv == null)
		{
			LogError("txt_lv");
		}
		if (m_ImgHero == null)
		{
			LogError("img_hero");
		}
		if (m_ImgHeroMask == null)
		{
			LogError("img_hero_mask");
		}
	}

	private void ClearStaticUI()
	{
		m_maskRole = null;
		m_GoEmpty = null;
		m_BtnInvite = null;
		m_TxtName = null;
		m_TxtLv = null;
		m_AnimatorSlot = null;
		m_RT = null;
		m_isConnected = null;
		m_isLeader = null;
		m_isReady = null;
		m_btnChangeHero = null;
		m_ImgHero = null;
		m_ImgHeroMask = null;
		m_GoRT = null;
		m_GoImgHero = null;
		anim_OnlineState = null;
	}

	private void LogError(string message)
	{
		MJLog.LogError("UI，初始化 {0} UI bind失败，UI总节点名字 {1}", message, gameObject.name);
	}

	private void SetRT(RenderTexture rt)
	{
		m_RT.texture = rt;
	}

	private void RefreshPlatform(bool isMobile)
	{
		m_RT.enabled = !isMobile;
		m_GoImgHero?.SetActive(isMobile);
	}

	private void SetImgHeroShow(bool isShow)
	{
		m_GoImgHero?.SetActive(isShow);
	}

	private void SetTxtInviteMembersVisible(bool visible)
	{
		m_TxtInvitedMembers?.SetActive(visible);
		SetEmptyVisibility(!visible);
	}

	public void SetReady(bool isReady)
	{
		if (!bIsLoading || isReady)
		{
			m_isReady.isOn = isReady;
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

	private void SetIsConnected(bool isConnected)
	{
		m_isConnected.isOn = isConnected;
	}

	private void SetLeaderVisibility(bool isLeader)
	{
		m_isLeader.isOn = isLeader;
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
			m_TxtLv.text = $"<size=22>Lv.</size><size=36>{lv}</size>";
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

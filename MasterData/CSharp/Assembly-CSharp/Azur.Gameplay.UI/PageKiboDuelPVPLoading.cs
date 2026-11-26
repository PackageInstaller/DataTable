using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Flows;
using Azur.Gameplay.KiboDuelArena;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

namespace Azur.Gameplay.UI;

[CSPage("pageKiboDuelPVPLoading")]
public class PageKiboDuelPVPLoading : Page
{
	private enum CharacterCaptureStatus
	{
		Loading,
		Ready,
		Captured,
		Failed
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCaptureAndShowRTImages_003Ed__89 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PageKiboDuelPVPLoading _003C_003E4__this;

		private int _003CopenVersion_003E5__2;

		private KiboArenaLoadingScene _003Cscene_003E5__3;

		private bool _003CisPlayer_003E5__4;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			PageKiboDuelPVPLoading pageKiboDuelPVPLoading = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_0050;
				}
				if (!pageKiboDuelPVPLoading.m_IsClosed && !pageKiboDuelPVPLoading.m_isCapturing && !pageKiboDuelPVPLoading.m_sceneLoaded)
				{
					_003CopenVersion_003E5__2 = pageKiboDuelPVPLoading.m_openVersion;
					_003Cscene_003E5__3 = pageKiboDuelPVPLoading.uiScene;
					pageKiboDuelPVPLoading.m_isCapturing = true;
					goto IL_0050;
				}
				result = false;
				goto end_IL_000e;
				IL_0050:
				try
				{
					if (num != 0)
					{
						goto IL_0128;
					}
					UniTask<bool>.Awaiter awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cd;
					IL_00cd:
					bool result2 = awaiter.GetResult();
					if (pageKiboDuelPVPLoading.IsCurrentOpen(_003CopenVersion_003E5__2, _003Cscene_003E5__3))
					{
						CharacterCaptureStatus characterCaptureStatus = (result2 ? CharacterCaptureStatus.Captured : CharacterCaptureStatus.Failed);
						if (_003CisPlayer_003E5__4)
						{
							pageKiboDuelPVPLoading.m_playerCaptureStatus = characterCaptureStatus;
						}
						else
						{
							pageKiboDuelPVPLoading.m_enemyCaptureStatus = characterCaptureStatus;
							if (!result2)
							{
								pageKiboDuelPVPLoading.RetryEnemyCapture().Forget();
							}
						}
						goto IL_0128;
					}
					result = false;
					goto end_IL_0050;
					IL_0128:
					if (pageKiboDuelPVPLoading.m_playerCaptureStatus == CharacterCaptureStatus.Ready || pageKiboDuelPVPLoading.m_enemyCaptureStatus == CharacterCaptureStatus.Ready)
					{
						_003CisPlayer_003E5__4 = pageKiboDuelPVPLoading.m_playerCaptureStatus == CharacterCaptureStatus.Ready;
						awaiter = _003Cscene_003E5__3.CaptureCharacter(_003CisPlayer_003E5__4).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00cd;
					}
					bool num2 = pageKiboDuelPVPLoading.m_playerCaptureStatus == CharacterCaptureStatus.Captured || pageKiboDuelPVPLoading.m_playerCaptureStatus == CharacterCaptureStatus.Failed;
					bool flag = pageKiboDuelPVPLoading.m_enemyCaptureStatus == CharacterCaptureStatus.Captured;
					if (!num2 || !flag)
					{
						result = false;
					}
					else
					{
						pageKiboDuelPVPLoading.SetRTImagesActive((pageKiboDuelPVPLoading.m_playerCaptureStatus == CharacterCaptureStatus.Captured) & flag);
						pageKiboDuelPVPLoading.m_sceneLoaded = true;
						result = true;
					}
					end_IL_0050:;
				}
				finally
				{
					if (num < 0 && _003CopenVersion_003E5__2 == pageKiboDuelPVPLoading.m_openVersion && _003Cscene_003E5__3 == pageKiboDuelPVPLoading.uiScene)
					{
						pageKiboDuelPVPLoading.m_isCapturing = false;
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cscene_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cscene_003E5__3 = null;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetPlayerHeroIdAsync_003Ed__100 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

		public PageKiboDuelPVPLoading _003C_003E4__this;

		private ulong _003CplayerHeroGuid_003E5__2;

		private float _003Celapsed_003E5__3;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			PageKiboDuelPVPLoading pageKiboDuelPVPLoading = _003C_003E4__this;
			int result;
			try
			{
				Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fe;
				}
				Azur.Gameplay.PlayerModule.HeroData hero;
				if (AzurWorld.KiboDuelSystemMgr.IsTrialDuel(pageKiboDuelPVPLoading.m_duelId))
				{
					result = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(pageKiboDuelPVPLoading.m_duelId).trialRole;
				}
				else
				{
					Lens.Gameplay.KiboArenaSystem.PetDuelGroupInfo kiboArenaDuelFormationData = AzurWorld.KiboArenaSystemMgr.GetKiboArenaDuelFormationData();
					if (kiboArenaDuelFormationData != null)
					{
						_003CplayerHeroGuid_003E5__2 = kiboArenaDuelFormationData.hero;
						hero = AzurWorld.heroMgr.GetHero(_003CplayerHeroGuid_003E5__2);
						if (hero == null && kiboArenaDuelFormationData.slot == 0)
						{
							_003Celapsed_003E5__3 = 0f;
							goto IL_012d;
						}
						goto IL_013d;
					}
					MJLog.LogError("PageKiboDuelPVPLoading GetPlayerHeroIdAsync: formationData is null", ELogModule.KiboArena);
					result = -1;
				}
				goto end_IL_000e;
				IL_013d:
				if (hero == null)
				{
					MJLog.LogError("PageKiboDuelPVPLoading GetPlayerHeroIdAsync: heroData is null, heroId={0}", _003CplayerHeroGuid_003E5__2, ELogModule.KiboArena);
					result = -1;
				}
				else
				{
					result = hero.configId;
				}
				goto end_IL_000e;
				IL_00fe:
				awaiter.GetResult();
				_003Celapsed_003E5__3 += Time.deltaTime;
				hero = AzurWorld.heroMgr.GetHero(_003CplayerHeroGuid_003E5__2);
				if (hero == null)
				{
					goto IL_012d;
				}
				goto IL_013d;
				IL_012d:
				if (_003Celapsed_003E5__3 < 10f)
				{
					awaiter = UniTask.Yield().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00fe;
				}
				goto IL_013d;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	protected const string TXT_PLAYER_NAME = "txt_PlayerName";

	protected const string TXT_ENEMY_NAME = "txt_EnemyName";

	protected const string ACTIVE_IMG_ROOT = "active_imgRoot";

	protected const string IMG_PLAYER_CHARACTER = "img_playerCharacter";

	protected const string IMG_ENEMY_CHARACTER = "img_enemyCharacter";

	protected const string TEXT_LOADING_TIP_PERCENT = "text_loadingTipPercent";

	protected const string TXT_LOADING_TIP = "txt_loadingTip";

	protected LTextMeshProUGUIBinderWrap<string> m_txtPlayerName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEnemyName;

	protected GameObjectBinderWrapBool m_activeImgRoot;

	protected LImageBinderWrap<string> m_imgPlayerCharacter;

	protected LImageBinderWrap<string> m_imgEnemyCharacter;

	protected LTextMeshProUGUIBinderWrap<string> m_textLoadingTipPercent;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLoadingTip;

	protected const string LAYOUT_LINE_DEC02_R = "layout_lineDec02R";

	protected const string LAYOUT_LINE_DEC02_L = "layout_lineDec02L";

	protected const string CELL_HEAD_PIC_PLAYER = "cellHeadPic_player";

	protected const string CELL_HEAD_PIC_ENEMY = "cellHeadPic_enemy";

	protected const string MODULE_PLAYER_MATCH_INFO = "modulePlayerMatchInfo";

	protected const string MODULE_ENEMY_MATCH_INFO = "moduleEnemyMatchInfo";

	protected const string IMG_RT_R = "img_RT_R";

	protected const string IMG_RT_L = "img_RT_L";

	protected const string PAGE_ANIMATION = "pageAnimation";

	protected const string FX_SCONFIRM_ANIMATION = "fxSconfirmAnimation";

	protected const string FX_ECONFIRM_ANIMATION = "fxEconfirmAnimation";

	protected const string FX_SCONFIRM = "FX_Sconfirm";

	protected const string FX_ECONFIRM = "FX_Econfirm";

	protected const string RECT_IMG_RT_R = "rect_img_RT_R";

	protected const string RECT_IMG_RT_L = "rect_img_RT_L";

	protected LayoutElement m_layoutLineDec02R;

	protected LayoutElement m_layoutLineDec02L;

	protected RectTransform m_cellHeadPicPlayer;

	protected RectTransform m_cellHeadPicEnemy;

	protected RectTransform m_modulePlayerMatchInfo;

	protected RectTransform m_moduleEnemyMatchInfo;

	protected LRawImage m_imgRtR;

	protected LRawImage m_imgRtL;

	protected Animation m_pageAnimation;

	protected Animation m_fxSconfirmAnimation;

	protected Animation m_fxEconfirmAnimation;

	protected RectTransform m_fxSconfirm;

	protected RectTransform m_fxEconfirm;

	protected RectTransform m_rectImgRtR;

	protected RectTransform m_rectImgRtL;

	private static UniTaskCompletionSource s_sceneLoadedTcs;

	private ModuleHeadPic m_PlayerHeadPic;

	private ModuleHeadPic m_EnemyHeadPic;

	private ModuleKiboArenaInfo m_PlayerKiboArenaInfo;

	private ModuleKiboArenaInfo m_EnemyKiboArenaInfo;

	private TimerComponent m_TimerComponent;

	private bool m_selfLoaded;

	private bool m_sceneLoaded;

	private CharacterCaptureStatus m_playerCaptureStatus;

	private CharacterCaptureStatus m_enemyCaptureStatus;

	private bool m_isCapturing;

	private bool m_hasEnteredArena;

	private Action m_OnArenaEntryPrepared;

	private bool m_IsClosed;

	private int m_openVersion;

	private int m_enemyId;

	private bool m_isPvp;

	private bool m_hasInit;

	private bool m_waitingForRank;

	private bool m_waitingForEnemyInfo;

	private int m_duelId;

	protected KiboArenaLoadingScene uiScene;

	private Material mat_R;

	private Material mat_L;

	public bool HasEnteredArena => m_hasEnteredArena;

	public override void BindComponent()
	{
		base.BindComponent();
		m_layoutLineDec02R = bind.GetComponent<LayoutElement>("layout_lineDec02R");
		m_layoutLineDec02L = bind.GetComponent<LayoutElement>("layout_lineDec02L");
		m_cellHeadPicPlayer = bind.GetComponent<RectTransform>("cellHeadPic_player");
		m_cellHeadPicEnemy = bind.GetComponent<RectTransform>("cellHeadPic_enemy");
		m_modulePlayerMatchInfo = bind.GetComponent<RectTransform>("modulePlayerMatchInfo");
		m_moduleEnemyMatchInfo = bind.GetComponent<RectTransform>("moduleEnemyMatchInfo");
		m_imgRtR = bind.GetComponent<LRawImage>("img_RT_R");
		m_imgRtL = bind.GetComponent<LRawImage>("img_RT_L");
		m_pageAnimation = bind.GetComponent<Animation>("pageAnimation");
		m_fxSconfirmAnimation = bind.GetComponent<Animation>("fxSconfirmAnimation");
		m_fxEconfirmAnimation = bind.GetComponent<Animation>("fxEconfirmAnimation");
		m_fxSconfirm = bind.GetComponent<RectTransform>("FX_Sconfirm");
		m_fxEconfirm = bind.GetComponent<RectTransform>("FX_Econfirm");
		m_rectImgRtR = bind.GetComponent<RectTransform>("rect_img_RT_R");
		m_rectImgRtL = bind.GetComponent<RectTransform>("rect_img_RT_L");
		m_txtPlayerName = new LTextMeshProUGUIBinderWrap<string>("txt_PlayerName", bind);
		m_txtEnemyName = new LTextMeshProUGUIBinderWrap<string>("txt_EnemyName", bind);
		m_activeImgRoot = new GameObjectBinderWrapBool("active_imgRoot", bind);
		m_imgPlayerCharacter = new LImageBinderWrap<string>("img_playerCharacter", bind);
		m_imgEnemyCharacter = new LImageBinderWrap<string>("img_enemyCharacter", bind);
		m_textLoadingTipPercent = new LTextMeshProUGUIBinderWrap<string>("text_loadingTipPercent", bind);
		m_txtLoadingTip = new LTextMeshProUGUIBinderWrap<string>("txt_loadingTip", bind);
		SetRTImagesActive(active: false);
	}

	public static UniTask WaitForSceneLoaded()
	{
		return s_sceneLoadedTcs?.Task ?? UniTask.CompletedTask;
	}

	public override void Created()
	{
		SetRTMaterial();
		m_OnArenaEntryPrepared = OnArenaEntryPrepared;
		m_PlayerHeadPic = AddModuleMulti<ModuleHeadPic, GameObject>(this, m_cellHeadPicPlayer?.gameObject);
		m_EnemyHeadPic = AddModuleMulti<ModuleHeadPic, GameObject>(this, m_cellHeadPicEnemy?.gameObject);
		m_PlayerKiboArenaInfo = AddModuleMulti<ModuleKiboArenaInfo, GameObject>(this, m_modulePlayerMatchInfo?.gameObject);
		m_EnemyKiboArenaInfo = AddModuleMulti<ModuleKiboArenaInfo, GameObject>(this, m_moduleEnemyMatchInfo?.gameObject);
		EventAdapter<EFriendStoreEvent>.instance.Listen(EFriendStoreEvent.SyncReqPlayerBaseInfos, OnReqPlayerBaseInfos);
		AzurWorld.KiboDuelArenaMgr.RegisterEvent(EKiboDuelArenaEvent.ServerStatusChanged, OnServerStatusChanged);
		AzurWorld.KiboDuelArenaMgr.RegisterEvent(EKiboDuelArenaEvent.ServerStatusEndTimeChanged, OnServerStatusChanged);
		AzurWorld.KiboDuelArenaMgr.RegisterEvent(EKiboDuelArenaEvent.StoryStatusChanged, OnStoryStatusChanged);
		AzurWorld.KiboDuelArenaMgr.RegisterEvent(EKiboDuelArenaEvent.KiboArenaLevelUpdate, OnKiboArenaLevelUpdate);
		AzurWorld.KiboDuelArenaMgr.RegisterEvent(EKiboDuelArenaEvent.KiboAreaRrankUpdate, OnPlayerRankSynced);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageClosed);
		uiScene = AddModule<KiboArenaLoadingScene>(this);
	}

	public override void UnBindComponent()
	{
		UnityEngine.Object.Destroy(mat_R);
		UnityEngine.Object.Destroy(mat_L);
		mat_R = null;
		mat_L = null;
		base.UnBindComponent();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_openVersion++;
		m_IsClosed = false;
		m_textLoadingTipPercent.Value = "0%";
		m_TimerComponent = AddComponent<TimerComponent>();
		m_selfLoaded = false;
		m_sceneLoaded = false;
		m_playerCaptureStatus = CharacterCaptureStatus.Loading;
		m_enemyCaptureStatus = CharacterCaptureStatus.Loading;
		m_isCapturing = false;
		m_hasInit = false;
		m_waitingForRank = false;
		m_waitingForEnemyInfo = false;
		m_enemyId = 0;
		m_duelId = 0;
		m_isPvp = false;
		m_hasEnteredArena = false;
		s_sceneLoadedTcs?.TrySetResult();
		s_sceneLoadedTcs = new UniTaskCompletionSource();
		SetConfirmFxActive(isSelf: true, active: false);
		SetConfirmFxActive(isSelf: false, active: false);
		SetRTImagesActive(active: false);
		GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_08_Fight");
		AdaptLineDecForPlatform();
		if (AzurWorld.KiboArenaSystemMgr.GetHasSyncLevelId() || AzurWorld.KiboDuelArenaMgr.IsArenaConfigApplied)
		{
			intiView();
		}
		LoadingAdapter.AddLoadingProgressEvent(name, updateProgress);
	}

	public override void OnClose()
	{
		m_IsClosed = true;
		SetRTImagesActive(active: false);
		int num;
		if (!m_hasEnteredArena)
		{
			num = (AzurWorld.KiboDuelArenaMgr.IsInKiBoDuel() ? 1 : 0);
			if (num != 0)
			{
				AzurWorld.KiboDuelArenaMgr.NotifyArenaLoadingInterrupted();
			}
		}
		else
		{
			num = 0;
		}
		m_TimerComponent?.ClearTimer();
		destroyScene();
		UISceneManager.SetSceneVisibleTag(isActive: false, name);
		UISceneManager.SetSceneVisible();
		s_sceneLoadedTcs?.TrySetResult();
		s_sceneLoadedTcs = null;
		LoadingAdapter.RemoveLoadingProgressEvent(name, updateProgress);
		EventAdapter<EFriendStoreEvent>.instance.Cancel(EFriendStoreEvent.SyncReqPlayerBaseInfos, OnReqPlayerBaseInfos);
		AzurWorld.KiboDuelArenaMgr.UnregisterEvent(EKiboDuelArenaEvent.ServerStatusChanged, OnServerStatusChanged);
		AzurWorld.KiboDuelArenaMgr.UnregisterEvent(EKiboDuelArenaEvent.ServerStatusEndTimeChanged, OnServerStatusChanged);
		AzurWorld.KiboDuelArenaMgr.UnregisterEvent(EKiboDuelArenaEvent.StoryStatusChanged, OnStoryStatusChanged);
		AzurWorld.KiboDuelArenaMgr.UnregisterEvent(EKiboDuelArenaEvent.KiboArenaLevelUpdate, OnKiboArenaLevelUpdate);
		AzurWorld.KiboDuelArenaMgr.UnregisterEvent(EKiboDuelArenaEvent.KiboAreaRrankUpdate, OnPlayerRankSynced);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
		ReleaseLoadingVirtualCursorControl();
		base.OnClose();
		if (num == 0 && UIManager.IsPageShowed("pagePetDuelMain"))
		{
			UIManager.Close("pagePetDuelMain", null, null, igNoreAnim: true);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		DisableLoadingVirtualCursor();
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnLoadingControlSchemeChange);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnLoadingControlSchemeChange);
		m_TimerComponent.AddTimerOnce((float f) =>
		{
			if (UIManager.IsPageShowed("pagePetDuelMain"))
			{
				UIManager.BackAllWithExclusion(new List<string> { "pagePetDuel" });
			}
		}, 1.2f);
	}

	public override void OnHide()
	{
		base.OnHide();
		ReleaseLoadingVirtualCursorControl();
	}

	private void DisableLoadingVirtualCursor()
	{
		InputManager.SetVirtualMouseEnable(isEnable: false);
		InputManager.SetVirtualCursorVisible(isEnable: false);
	}

	private void OnLoadingControlSchemeChange(BaseEventArgs args)
	{
		DisableLoadingVirtualCursor();
	}

	private void ReleaseLoadingVirtualCursorControl()
	{
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnLoadingControlSchemeChange);
	}

	public void OnLoadingEnd()
	{
		if (m_isPvp)
		{
			m_txtLoadingTip.Value = TDWordsTable.Get("ui_kiboDuel_14");
			m_textLoadingTipPercent.Value = "100%";
		}
		else
		{
			m_textLoadingTipPercent.Value = "75%";
		}
		m_selfLoaded = true;
		CheckEnter();
	}

	private void intiView()
	{
		ClientKiboDuelType kiboDuelType = KiboDuelAPI.kiboDuelType;
		if (m_IsClosed || m_hasInit || (!AzurWorld.KiboArenaSystemMgr.GetHasSyncLevelId() && !AzurWorld.KiboDuelArenaMgr.IsArenaConfigApplied) || (kiboDuelType != ClientKiboDuelType.KiboRing_PVE && kiboDuelType != ClientKiboDuelType.KiboRing_PVP))
		{
			return;
		}
		m_hasInit = true;
		AzurWorld.KiboArenaSystemMgr.SetHasSyncLevelId(ret: false);
		m_txtLoadingTip.Value = TDWordsTable.Get("ui_kiboDuel_81");
		m_activeImgRoot.Value = false;
		m_isPvp = AzurWorld.KiboArenaSystemMgr.GetIsPvpMode();
		if (m_isPvp)
		{
			KiboArenaStore store = StoreManager.GetStore<KiboArenaStore>();
			if (HasPvpEnemyInfo(store))
			{
				m_enemyId = (int)store.GetPvpEnemyPlayerId();
				m_EnemyKiboArenaInfo.initModule_pvpEnemy(store.GetEnemyName());
			}
		}
		else
		{
			m_duelId = StoreManager.GetStore<KiBoDuelStore>().GetCurChallengeLevelId();
			m_EnemyKiboArenaInfo.initModule_npcEnmey(m_duelId);
		}
		if (m_isPvp && StoreManager.GetStore<KiboArenaStore>().GetPlayerRank() <= 0)
		{
			m_waitingForRank = true;
		}
		else
		{
			m_PlayerKiboArenaInfo.initModule_playerSelf(m_isPvp);
		}
		InitScene().Forget();
		if (m_selfLoaded)
		{
			OnLoadingEnd();
		}
	}

	private void AdaptLineDecForPlatform()
	{
		if (AppConfigManager.IsPcPlatformForUI)
		{
			SetLineDecLayout(m_layoutLineDec02R, 628.7f);
			SetLineDecLayout(m_layoutLineDec02L, 628.7f);
		}
		else
		{
			SetLineDecLayout(m_layoutLineDec02R, -1f);
			SetLineDecLayout(m_layoutLineDec02L, -1f);
		}
	}

	private static bool HasPvpEnemyInfo(KiboArenaStore store)
	{
		if (store.GetPvpEnemyHeroSkinId() != 0)
		{
			if (store.GetPvpEnemyPlayerId() != 0L && store.GetPvpEnemyHeroId() != 0L)
			{
				return TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData((int)store.GetPvpEnemyHeroSkinId()) != null;
			}
			return false;
		}
		if (store.GetPvpEnemySpawnerId() != 0)
		{
			return TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData((int)store.GetPvpEnemySpawnerId()) != null;
		}
		return false;
	}

	private void SetLineDecLayout(LayoutElement layout, float preferredWidth)
	{
		if (!(layout == null))
		{
			bool flag = preferredWidth >= 0f;
			layout.preferredWidth = (flag ? preferredWidth : (-1f));
			layout.flexibleWidth = (flag ? (-1f) : 1f);
		}
	}

	private void SetRTMaterial()
	{
		mat_R = UnityEngine.Object.Instantiate(m_imgRtR.material);
		mat_R.EnableKeyword("FIX_TO_GAMMA");
		m_imgRtR.material = mat_R;
		mat_L = UnityEngine.Object.Instantiate(m_imgRtL.material);
		mat_L.EnableKeyword("FIX_TO_GAMMA");
		m_imgRtL.material = mat_L;
	}

	private void SetRTImagesActive(bool active)
	{
		if (m_imgRtL != null)
		{
			m_imgRtL.enabled = active;
		}
		if (m_imgRtR != null)
		{
			m_imgRtR.enabled = active;
		}
	}

	[AsyncStateMachine(typeof(_003CCaptureAndShowRTImages_003Ed__89))]
	private UniTask<bool> CaptureAndShowRTImages()
	{
		_003CCaptureAndShowRTImages_003Ed__89 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void CheckEnter()
	{
		if (!m_IsClosed && m_selfLoaded)
		{
			if (AzurWorld.KiboDuelArenaMgr.serverStatus == KiboDuelArenaStatus.KiboDuelArenaStatusExit)
			{
				UIManager.Close(name);
			}
			else if (m_sceneLoaded && !m_hasEnteredArena)
			{
				AzurWorld.KiboDuelArenaMgr.TryEnterArenaPresentation(m_OnArenaEntryPrepared);
			}
		}
	}

	public void PlaySelfConfirmFx()
	{
		PlayConfirmFx(isSelf: true);
	}

	public void PlayEnemyConfirmFx()
	{
		PlayConfirmFx(isSelf: false);
	}

	public void PlayLoadingOut()
	{
		PlayAnimation(m_pageAnimation, "anim_petduel_loading_out", "loadingOutEnd", () =>
		{
			UIManager.Close(name);
		});
	}

	private void OnArenaEntryPrepared()
	{
		m_hasEnteredArena = true;
		ReleaseLoadingVirtualCursorControl();
		if (AzurWorld.KiboDuelArenaMgr.serverStatus != KiboDuelArenaStatus.KiboDuelArenaStatusFirst)
		{
			PlayLoadingOut();
		}
		else
		{
			PlayAnimation(m_pageAnimation, "anim_petduel_loading_hide", "loadingHideEnd");
		}
	}

	private void PlayConfirmFx(bool isSelf)
	{
		SetConfirmFxActive(isSelf, active: true);
		PlayAnimation(isSelf ? m_fxSconfirmAnimation : m_fxEconfirmAnimation, isSelf ? "anim_petduel_bg_Sconfirm" : "anim_petduel_bg_Econfirm", isSelf ? "loadingSelfConfirmEnd" : "loadingEnemyConfirmEnd");
	}

	private void SetConfirmFxActive(bool isSelf, bool active)
	{
		RectTransform rectTransform = (isSelf ? m_fxSconfirm : m_fxEconfirm);
		if (rectTransform != null)
		{
			rectTransform.gameObject.SetActive(active);
		}
	}

	private void RemoveTimerIfExists(string timerName)
	{
		if (m_TimerComponent != null && m_TimerComponent.FindTimer(timerName))
		{
			m_TimerComponent.RemoveTimer(timerName);
		}
	}

	private void PlayAnimation(Animation animation, string animationName, string timerName, Action onComplete = null)
	{
		if (animation == null)
		{
			MJLog.LogError("pageKiboDuelPVPLoading animation is null, animationName:{0}", animationName, ELogModule.KiboArena);
			return;
		}
		RemoveTimerIfExists(timerName);
		AnimationClip clip = animation.GetClip(animationName);
		if (clip == null)
		{
			MJLog.LogError("pageKiboDuelPVPLoading animation clip not found, animationName:{0}", animationName, ELogModule.KiboArena);
			return;
		}
		animation.Stop();
		animation.Rewind(animationName);
		animation.Play(animationName);
		if (onComplete != null)
		{
			m_TimerComponent.AddTimerOnce(timerName, (float _) =>
			{
				onComplete();
			}, clip.length);
		}
	}

	private int GetPlayerHeroId()
	{
		Lens.Gameplay.KiboArenaSystem.PetDuelGroupInfo kiboArenaDuelFormationData = AzurWorld.KiboArenaSystemMgr.GetKiboArenaDuelFormationData();
		if (kiboArenaDuelFormationData == null)
		{
			MJLog.LogError("PageKiboDuelPVPLoading GetPlayerHeroId: formationData is null", ELogModule.KiboArena);
			return -1;
		}
		Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.heroMgr.GetHero(kiboArenaDuelFormationData.hero);
		if (hero == null)
		{
			MJLog.LogError("PageKiboDuelPVPLoading GetPlayerHeroId: heroData is null, heroId={0}", kiboArenaDuelFormationData.hero, ELogModule.KiboArena);
			return -1;
		}
		return hero.configId;
	}

	[AsyncStateMachine(typeof(_003CGetPlayerHeroIdAsync_003Ed__100))]
	private UniTask<int> GetPlayerHeroIdAsync()
	{
		_003CGetPlayerHeroIdAsync_003Ed__100 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<int>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private int GetEnemyHeroId()
	{
		if (m_isPvp)
		{
			return (int)StoreManager.GetStore<KiboArenaStore>().GetPvpEnemyHeroId();
		}
		int curChallengeLevelId = StoreManager.GetStore<KiBoDuelStore>().GetCurChallengeLevelId();
		TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(curChallengeLevelId);
		if (data == null)
		{
			MJLog.LogError("PageKiboDuelPVPLoading GetEnemyHeroId: TDKiboDuelTable data is null, duelId={0}", curChallengeLevelId, ELogModule.KiboArena);
			return -1;
		}
		return data.worldSpawnerId;
	}

	private void OnReqPlayerBaseInfos(EFriendStoreEvent id, VarList var)
	{
		PlayerInfoData playerBaseInfo = StoreManager.GetStore<FriendStore>().GetPlayerBaseInfo(m_enemyId);
		if (playerBaseInfo == null)
		{
			MJLog.LogError("敌方baseInfo信息为空", ELogModule.KiboArena);
		}
		else
		{
			m_EnemyKiboArenaInfo.initModule_pvpEnemy(playerBaseInfo.playerName);
		}
	}

	private void updateProgress(float progress)
	{
		if ((double)progress > 0.75 && !m_isPvp)
		{
			progress = 0.75f;
		}
		m_textLoadingTipPercent.Value = StringTool.Format("{0}%", math.floor(progress * 100f));
	}

	private void OnServerStatusChanged(EKiboDuelArenaEvent e, VarList v)
	{
		CheckEnter();
	}

	private void OnStoryStatusChanged(EKiboDuelArenaEvent e, VarList v)
	{
		CheckEnter();
	}

	private void OnKiboArenaLevelUpdate(EKiboDuelArenaEvent e, VarList v)
	{
		if (!m_hasInit)
		{
			intiView();
		}
	}

	private void OnPlayerRankSynced(EKiboDuelArenaEvent e, VarList v)
	{
		if (m_waitingForRank)
		{
			m_waitingForRank = false;
			m_PlayerKiboArenaInfo.initModule_playerSelf(m_isPvp);
		}
	}

	private bool IsCurrentOpen(int openVersion, KiboArenaLoadingScene scene)
	{
		if (!m_IsClosed && openVersion == m_openVersion)
		{
			return scene == uiScene;
		}
		return false;
	}

	private async UniTaskVoid InitScene()
	{
		int openVersion = m_openVersion;
		KiboArenaLoadingScene scene = uiScene;
		UISceneManager.SetSceneVisibleTag(isActive: true, name);
		UISceneManager.SetSceneVisible();
		int num = await GetPlayerHeroIdAsync();
		if (!IsCurrentOpen(openVersion, scene))
		{
			return;
		}
		if (num <= 0)
		{
			MJLog.LogError("pageKiboDuelPVPLoading InitScene: invalid playerHeroId");
		}
		bool flag = false;
		uiScene.SetPlayerData(num);
		if (m_isPvp)
		{
			if (HasPvpEnemyInfo(StoreManager.GetStore<KiboArenaStore>()))
			{
				m_enemyId = (int)StoreManager.GetStore<KiboArenaStore>().GetPvpEnemyPlayerId();
				int enemyHeroId = GetEnemyHeroId();
				if (enemyHeroId <= 0 && StoreManager.GetStore<KiboArenaStore>().GetPvpEnemySpawnerId() == 0)
				{
					MJLog.LogError("pageKiboDuelPVPLoading InitScene: invalid enemyHeroId");
				}
				int pvpEnemyHeroSkinId = (int)StoreManager.GetStore<KiboArenaStore>().GetPvpEnemyHeroSkinId();
				int pvpEnemySpawnerId = (int)StoreManager.GetStore<KiboArenaStore>().GetPvpEnemySpawnerId();
				uiScene.SetEnemyData(enemyHeroId, m_enemyId, pvpEnemyHeroSkinId, pvpEnemySpawnerId);
			}
			else
			{
				flag = true;
				uiScene.SetDeferEnemyLoading();
			}
		}
		else
		{
			int enemyHeroId2 = GetEnemyHeroId();
			if (enemyHeroId2 <= 0)
			{
				MJLog.LogError("pageKiboDuelPVPLoading InitScene: invalid enemyHeroId");
			}
			uiScene.SetNpcEnemyData(enemyHeroId2);
		}
		string path = "Program/UIScene/pre_kiboArenaLoadingScene_ui_01.prefab";
		SetModelLoadCallback();
		uiScene.SetRenderTargets(m_imgRtL.texture as RenderTexture, m_imgRtR.texture as RenderTexture);
		uiScene.Generate(path).Forget();
		if (flag)
		{
			WaitAndLoadEnemy().Forget();
		}
	}

	private async UniTaskVoid WaitAndLoadEnemy()
	{
		if (m_waitingForEnemyInfo || m_IsClosed)
		{
			return;
		}
		int openVersion = m_openVersion;
		KiboArenaLoadingScene scene = uiScene;
		KiboArenaStore kiboArenaStore = StoreManager.GetStore<KiboArenaStore>();
		m_waitingForEnemyInfo = true;
		try
		{
			await UniTask.WaitUntil(() => !IsCurrentOpen(openVersion, scene) || (HasPvpEnemyInfo(kiboArenaStore) && scene.sceneRoot != null));
			if (IsCurrentOpen(openVersion, scene))
			{
				m_enemyId = (int)kiboArenaStore.GetPvpEnemyPlayerId();
				m_EnemyKiboArenaInfo.initModule_pvpEnemy(kiboArenaStore.GetEnemyName());
				int enemyHeroId = GetEnemyHeroId();
				int pvpEnemyHeroSkinId = (int)kiboArenaStore.GetPvpEnemyHeroSkinId();
				int pvpEnemySpawnerId = (int)kiboArenaStore.GetPvpEnemySpawnerId();
				scene.SetEnemyData(enemyHeroId, m_enemyId, pvpEnemyHeroSkinId, pvpEnemySpawnerId);
				scene.StartEnemyLoading();
			}
		}
		finally
		{
			if (IsCurrentOpen(openVersion, scene))
			{
				m_waitingForEnemyInfo = false;
			}
		}
	}

	private async UniTaskVoid RetryEnemyCapture()
	{
		int openVersion = m_openVersion;
		KiboArenaLoadingScene scene = uiScene;
		await UniTask.Delay(1000, ignoreTimeScale: true);
		if (IsCurrentOpen(openVersion, scene) && m_enemyCaptureStatus == CharacterCaptureStatus.Failed)
		{
			m_enemyCaptureStatus = CharacterCaptureStatus.Ready;
			CloseCameraAfterRender().Forget();
		}
	}

	private async UniTaskVoid RetryEnemyLoading()
	{
		int openVersion = m_openVersion;
		KiboArenaLoadingScene scene = uiScene;
		await UniTask.Delay(1000, ignoreTimeScale: true);
		if (IsCurrentOpen(openVersion, scene) && m_enemyCaptureStatus == CharacterCaptureStatus.Loading)
		{
			if (m_isPvp)
			{
				WaitAndLoadEnemy().Forget();
			}
			else
			{
				scene.StartEnemyLoading();
			}
		}
	}

	private void destroyScene()
	{
		uiScene.Destroy();
	}

	private void SetModelLoadCallback()
	{
		int openVersion = m_openVersion;
		KiboArenaLoadingScene scene = uiScene;
		scene.SetOnModelLoadWaitOverCallback((bool isPlayer, bool result) =>
		{
			if (IsCurrentOpen(openVersion, scene))
			{
				onModelLoadWaitOver(isPlayer, result);
			}
		});
	}

	private void onModelLoadWaitOver(bool isPlayer, bool result)
	{
		if (m_IsClosed || (isPlayer ? m_playerCaptureStatus : m_enemyCaptureStatus) != CharacterCaptureStatus.Loading)
		{
			return;
		}
		if (!isPlayer && !result)
		{
			RetryEnemyLoading().Forget();
			return;
		}
		CharacterCaptureStatus characterCaptureStatus = (result ? CharacterCaptureStatus.Ready : CharacterCaptureStatus.Failed);
		if (isPlayer)
		{
			m_playerCaptureStatus = characterCaptureStatus;
		}
		else
		{
			m_enemyCaptureStatus = characterCaptureStatus;
		}
		uiScene.OnShow();
		if (UIManager.IsPageShowed("pagePetDuelMain"))
		{
			UIManager.ForbidCutinOnce();
			UIManager.Close("pagePetDuelMain", null, null, igNoreAnim: true);
		}
		else
		{
			CloseCameraAfterRender().Forget();
		}
	}

	private void OnPageClosed(EUIStatus id, VarList args)
	{
		if (!m_IsClosed && !m_sceneLoaded && (m_playerCaptureStatus != CharacterCaptureStatus.Loading || m_enemyCaptureStatus != CharacterCaptureStatus.Loading) && string.Equals(args.GetString(0), "pagePetDuelMain"))
		{
			CloseCameraAfterRender().Forget();
		}
	}

	private async UniTaskVoid CloseCameraAfterRender()
	{
		if (await CaptureAndShowRTImages())
		{
			UISceneManager.SetSceneVisibleTag(isActive: false, name);
			UISceneManager.SetSceneVisible();
			s_sceneLoadedTcs?.TrySetResult();
			CheckEnter();
		}
	}
}

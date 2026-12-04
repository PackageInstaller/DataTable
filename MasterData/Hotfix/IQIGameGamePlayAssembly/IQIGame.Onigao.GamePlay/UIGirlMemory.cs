using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using NetProtocol.Client;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIGirlMemory : UIBaseWindow
{
	protected class UIB_UIGirlMemory
	{
		public GameObject memory_Video { get; protected set; }

		public GameObject book { get; protected set; }

		public ExButton btn_LastChapter { get; protected set; }

		public ExButton btn_NextChapter { get; protected set; }

		public ExText chapterNum { get; protected set; }

		public ExText titleName { get; protected set; }

		public GameObject memory_Lock { get; protected set; }

		public ExButton btn_Unlock { get; protected set; }

		public ExButton btn_Attr { get; protected set; }

		public GameObject attr_Panel { get; protected set; }

		public ExButton button_CloseAttr { get; protected set; }

		public GameObject attributeMould { get; protected set; }

		public GameObject topLeftBack { get; protected set; }

		public GameObject panel_Memory { get; protected set; }

		public ExButton btnOpen { get; protected set; }

		public ExImage image_RoleItem { get; protected set; }

		public GameObject reward { get; protected set; }

		public ExButton gift { get; protected set; }

		public GameObject memory_Book { get; protected set; }

		public GameObject memory_Title { get; protected set; }

		public GameObject rewardCommonItem { get; protected set; }

		public ExButton button_RewardGet { get; protected set; }

		public ExButtonBack button_RewardClose { get; protected set; }

		public ExRawImage soulMemoryIcon { get; protected set; }

		public GameObject chapterItem { get; protected set; }

		public ExButton btnChapter { get; protected set; }

		public ExText titleChapterName { get; protected set; }

		public GameObject chapterList { get; protected set; }

		public DynamicRedDotComponent unlockRedDot { get; protected set; }

		public ExText name { get; protected set; }

		public ExButtonBack chapterListBgBtn { get; protected set; }

		public ExText rewardTitle { get; protected set; }

		public ExRawImage image_BookWrapper { get; protected set; }

		public DynamicRedDotComponent giftDynamicRedDot { get; protected set; }

		public ExText rewardDesc_Text { get; protected set; }

		public RectTransform fX { get; protected set; }

		public UIRectSwipeEventTrigger pageDrag { get; protected set; }

		public GameObject memory_Table { get; protected set; }

		public ExButton btn_Table { get; protected set; }

		public RectTransform panel_Lock { get; protected set; }

		public ExText unlockTxt { get; protected set; }

		public GameObject unlock { get; protected set; }

		public ExImage img_BtnGift { get; protected set; }

		public Animator prefab_Node { get; protected set; }

		public ExImage image_Last { get; protected set; }

		public ExImage image_Next { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("memory_Video", out var value);
			memory_Video = value;
			__binding.TryGetVariableValue<GameObject>("book", out var value2);
			book = value2;
			__binding.TryGetVariableValue<ExButton>("btn_LastChapter", out var value3);
			btn_LastChapter = value3;
			__binding.TryGetVariableValue<ExButton>("btn_NextChapter", out var value4);
			btn_NextChapter = value4;
			__binding.TryGetVariableValue<ExText>("chapterNum", out var value5);
			chapterNum = value5;
			__binding.TryGetVariableValue<ExText>("titleName", out var value6);
			titleName = value6;
			__binding.TryGetVariableValue<GameObject>("memory_Lock", out var value7);
			memory_Lock = value7;
			__binding.TryGetVariableValue<ExButton>("btn_Unlock", out var value8);
			btn_Unlock = value8;
			__binding.TryGetVariableValue<ExButton>("btn_Attr", out var value9);
			btn_Attr = value9;
			__binding.TryGetVariableValue<GameObject>("attr_Panel", out var value10);
			attr_Panel = value10;
			__binding.TryGetVariableValue<ExButton>("button_CloseAttr", out var value11);
			button_CloseAttr = value11;
			__binding.TryGetVariableValue<GameObject>("attributeMould", out var value12);
			attributeMould = value12;
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value13);
			topLeftBack = value13;
			__binding.TryGetVariableValue<GameObject>("panel_Memory", out var value14);
			panel_Memory = value14;
			__binding.TryGetVariableValue<ExButton>("btnOpen", out var value15);
			btnOpen = value15;
			__binding.TryGetVariableValue<ExImage>("image_RoleItem", out var value16);
			image_RoleItem = value16;
			__binding.TryGetVariableValue<GameObject>("reward", out var value17);
			reward = value17;
			__binding.TryGetVariableValue<ExButton>("gift", out var value18);
			gift = value18;
			__binding.TryGetVariableValue<GameObject>("memory_Book", out var value19);
			memory_Book = value19;
			__binding.TryGetVariableValue<GameObject>("memory_Title", out var value20);
			memory_Title = value20;
			__binding.TryGetVariableValue<GameObject>("rewardCommonItem", out var value21);
			rewardCommonItem = value21;
			__binding.TryGetVariableValue<ExButton>("button_RewardGet", out var value22);
			button_RewardGet = value22;
			__binding.TryGetVariableValue<ExButtonBack>("button_RewardClose", out var value23);
			button_RewardClose = value23;
			__binding.TryGetVariableValue<ExRawImage>("soulMemoryIcon", out var value24);
			soulMemoryIcon = value24;
			__binding.TryGetVariableValue<GameObject>("chapterItem", out var value25);
			chapterItem = value25;
			__binding.TryGetVariableValue<ExButton>("btnChapter", out var value26);
			btnChapter = value26;
			__binding.TryGetVariableValue<ExText>("titleChapterName", out var value27);
			titleChapterName = value27;
			__binding.TryGetVariableValue<GameObject>("chapterList", out var value28);
			chapterList = value28;
			__binding.TryGetVariableValue<DynamicRedDotComponent>("unlockRedDot", out var value29);
			unlockRedDot = value29;
			__binding.TryGetVariableValue<ExText>("name", out var value30);
			name = value30;
			__binding.TryGetVariableValue<ExButtonBack>("chapterListBgBtn", out var value31);
			chapterListBgBtn = value31;
			__binding.TryGetVariableValue<ExText>("rewardTitle", out var value32);
			rewardTitle = value32;
			__binding.TryGetVariableValue<ExRawImage>("image_BookWrapper", out var value33);
			image_BookWrapper = value33;
			__binding.TryGetVariableValue<DynamicRedDotComponent>("giftDynamicRedDot", out var value34);
			giftDynamicRedDot = value34;
			__binding.TryGetVariableValue<ExText>("rewardDesc_Text", out var value35);
			rewardDesc_Text = value35;
			__binding.TryGetVariableValue<RectTransform>("fX", out var value36);
			fX = value36;
			__binding.TryGetVariableValue<UIRectSwipeEventTrigger>("pageDrag", out var value37);
			pageDrag = value37;
			__binding.TryGetVariableValue<GameObject>("memory_Table", out var value38);
			memory_Table = value38;
			__binding.TryGetVariableValue<ExButton>("btn_Table", out var value39);
			btn_Table = value39;
			__binding.TryGetVariableValue<RectTransform>("panel_Lock", out var value40);
			panel_Lock = value40;
			__binding.TryGetVariableValue<ExText>("unlockTxt", out var value41);
			unlockTxt = value41;
			__binding.TryGetVariableValue<GameObject>("unlock", out var value42);
			unlock = value42;
			__binding.TryGetVariableValue<ExImage>("img_BtnGift", out var value43);
			img_BtnGift = value43;
			__binding.TryGetVariableValue<Animator>("prefab_Node", out var value44);
			prefab_Node = value44;
			__binding.TryGetVariableValue<ExImage>("image_Last", out var value45);
			image_Last = value45;
			__binding.TryGetVariableValue<ExImage>("image_Next", out var value46);
			image_Next = value46;
		}
	}

	private enum EMemoryTurnDirection
	{
		Prev,
		Next
	}

	public class ChapterData
	{
		public CfgSoulMemoryChapter cfg;

		public int cid;

		public SoulMemoryChapterData data;

		public int lv;

		public List<string> memoryBooks = new List<string>();

		public string GetMemoryBookPath(int page)
		{
			if (memoryBooks.Count > page && page >= 0)
			{
				return PathConstant.GetMemoryBookPath(memoryBooks.get_Item(page));
			}
			return string.Empty;
		}

		public string GetMemoryTablePath()
		{
			return cfg.BookTable_fullPath;
		}

		public bool IsLock()
		{
			if (data == null)
			{
				return cfg.MemoryType != 3;
			}
			return false;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPreparePageFlipEffectAsync_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UIGirlMemory _003C_003E4__this;

		public int viewGeneration;

		public ChapterData targetChapter;

		private string _003CrPageFlipPath_003E5__2;

		private UIEffectEntityView _003CrPageFlipEntity_003E5__3;

		private UniTask<EntityLoadState>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIGirlMemory uIGirlMemory = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_0116;
				}
				if (!uIGirlMemory.IsMemoryViewActive(viewGeneration))
				{
					result = false;
				}
				else if (string.IsNullOrWhiteSpace(targetChapter?.cfg?.PageFlip))
				{
					LogGame.LogWarning($"回忆章节未配置翻页特效，chapter={targetChapter?.cid}");
					uIGirlMemory.HidePageFlipEffect();
					result = false;
				}
				else
				{
					_003CrPageFlipPath_003E5__2 = targetChapter.cfg.PageFlip_fullPath;
					if (string.IsNullOrWhiteSpace(_003CrPageFlipPath_003E5__2))
					{
						LogGame.LogWarning($"回忆章节翻页特效路径为空，chapter={targetChapter.cid}");
						uIGirlMemory.HidePageFlipEffect();
						result = false;
					}
					else
					{
						if (uIGirlMemory._pageFlipEntity == null || !(uIGirlMemory._pageFlipPath == _003CrPageFlipPath_003E5__2) || !(uIGirlMemory._pageFlipAnimator != null))
						{
							_003CrPageFlipEntity_003E5__3 = null;
							goto IL_0116;
						}
						result = true;
					}
				}
				goto end_IL_000e;
				IL_0116:
				EntityLoadState result2;
				try
				{
					UniTask<EntityLoadState>.Awaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01e6;
					}
					_003CrPageFlipEntity_003E5__3 = Singleton<UIEffectManager>.Instance.CreateEntity(_003CrPageFlipPath_003E5__2);
					if (_003CrPageFlipEntity_003E5__3 != null)
					{
						awaiter = Singleton<UIEffectManager>.Instance.LoadEntity(_003CrPageFlipEntity_003E5__3, uIGirlMemory.ui.fX).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_01e6;
					}
					LogGame.LogWarning($"回忆翻页特效实体创建失败，chapter={targetChapter.cid}, path={_003CrPageFlipPath_003E5__2}");
					uIGirlMemory.HidePageFlipEffect();
					result = false;
					goto end_IL_000e;
					IL_01e6:
					result2 = awaiter.GetResult();
				}
				catch (Exception e)
				{
					LogGame.LogException(e);
					if (_003CrPageFlipEntity_003E5__3 != null)
					{
						Singleton<UIEffectManager>.Instance.HideEntity(_003CrPageFlipEntity_003E5__3);
					}
					result = false;
					goto end_IL_000e;
				}
				if (!uIGirlMemory.IsMemoryViewActive(viewGeneration) || result2 == EntityLoadState.Error)
				{
					if (result2 == EntityLoadState.Error)
					{
						LogGame.LogWarning($"回忆翻页特效加载失败，chapter={targetChapter.cid}, path={_003CrPageFlipPath_003E5__2}");
					}
					Singleton<UIEffectManager>.Instance.HideEntity(_003CrPageFlipEntity_003E5__3);
					result = false;
				}
				else
				{
					Animator componentInChildren = _003CrPageFlipEntity_003E5__3.gameObject.GetComponentInChildren<Animator>(includeInactive: true);
					if (componentInChildren == null)
					{
						LogGame.LogWarning("回忆翻页特效缺少Animator，path=" + _003CrPageFlipPath_003E5__2);
						Singleton<UIEffectManager>.Instance.HideEntity(_003CrPageFlipEntity_003E5__3);
						result = false;
					}
					else
					{
						uIGirlMemory.HidePageFlipEffect();
						uIGirlMemory._pageFlipEntity = _003CrPageFlipEntity_003E5__3;
						uIGirlMemory._pageFlipAnimator = componentInChildren;
						uIGirlMemory._pageFlipPath = _003CrPageFlipPath_003E5__2;
						_003CrPageFlipEntity_003E5__3.gameObject.SetActive(value: false);
						result = true;
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrPageFlipPath_003E5__2 = null;
				_003CrPageFlipEntity_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrPageFlipPath_003E5__2 = null;
			_003CrPageFlipEntity_003E5__3 = null;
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
	private struct _003CSendRewardChapter_003Ed__92 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UIGirlMemory _003C_003E4__this;

		public int chapterCid;

		public bool waitRewardPanelClose;

		private CfgSoulMemoryChapter _003CrChapterConfig_003E5__2;

		private SoulMemoryChapterData _003CrChapterData_003E5__3;

		private UniTask<CNetSoul.GetMemoryRewardsResultData>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIGirlMemory uIGirlMemory = _003C_003E4__this;
			bool result;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_00a2;
				}
				if (uIGirlMemory._isSendingReward)
				{
					result = false;
				}
				else
				{
					_003CrChapterConfig_003E5__2 = TableCenter.soulMemoryChapter.Get(chapterCid);
					if (_003CrChapterConfig_003E5__2.MemoryType == 3)
					{
						result = false;
					}
					else
					{
						if (GameDataCenter.PlayerData.soul.TryGetSoul(_003CrChapterConfig_003E5__2.SoulId, out var soulData) && soulData.memoryChapters.TryGetValue(chapterCid, out _003CrChapterData_003E5__3) && !_003CrChapterData_003E5__3.isGetReward)
						{
							uIGirlMemory._isSendingReward = true;
							goto IL_00a2;
						}
						result = false;
					}
				}
				goto end_IL_000e;
				IL_00a2:
				try
				{
					UniTask.Awaiter awaiter;
					UniTask<CNetSoul.GetMemoryRewardsResultData>.Awaiter awaiter2;
					if (num != 0)
					{
						if (num == 1)
						{
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0262;
						}
						awaiter2 = SoulModule.NetCore.CS_getMemoryRewards(chapterCid).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					else
					{
						awaiter2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					CNetSoul.GetMemoryRewardsResultData result2 = awaiter2.GetResult();
					if (result2.IsSuccess)
					{
						_003CrChapterData_003E5__3.isGetReward = true;
						Singleton<SoulModule>.Instance.RefreshRedDot(_003CrChapterConfig_003E5__2.SoulId);
						if (!uIGirlMemory.isDisposed)
						{
							uIGirlMemory.RefreshChapterList();
							if (chapterCid == uIGirlMemory._curChapter?.cid)
							{
								uIGirlMemory.ui.gift.SetActive(isActive: false);
								uIGirlMemory.ui.reward.SetActive(value: false);
							}
						}
					}
					else if (result2.IsFail)
					{
						LogGame.LogWarning($"Get memory reward failed, chapterCid={chapterCid}");
					}
					if (!result2.IsSuccess)
					{
						result = false;
					}
					else
					{
						if (!waitRewardPanelClose)
						{
							NoticeModule.ShowUIItemGet(result2.showRewards);
							goto IL_0277;
						}
						if (uIGirlMemory.isActive)
						{
							awaiter = NoticeModule.ShowUIItemGetAsync(result2.showRewards).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0262;
						}
						result = true;
					}
					goto end_IL_00a2;
					IL_0277:
					result = true;
					goto end_IL_00a2;
					IL_0262:
					awaiter.GetResult();
					goto IL_0277;
					end_IL_00a2:;
				}
				finally
				{
					if (num < 0)
					{
						uIGirlMemory._isSendingReward = false;
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrChapterConfig_003E5__2 = null;
				_003CrChapterData_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrChapterConfig_003E5__2 = null;
			_003CrChapterData_003E5__3 = null;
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

	private static readonly UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIGirlMemory",
		layer = EUILayer.Normal,
		isFullScreen = true
	};

	private UIItemPool<UIN_CommonAttribute> _attrItemPool;

	private ListScrollAdapter<UIN_OneItem> _rewards;

	private Dictionary<GameObject, UIEntityViewHelper> _modelHelper = new Dictionary<GameObject, UIEntityViewHelper>();

	private int _chapterViewVersion;

	private ListScrollAdapter<UIN_MemoryChapterItem> _chapters;

	private UIN_MemoryVideo _memoryVideo;

	private UIN_MemoryBook _memoryBook;

	private UIN_MemoryTable _memoryTable;

	private SoulData _curSoul;

	private int _curChapterIndex;

	private ChapterData _curChapter;

	private ChapterData _tableChapter;

	private readonly List<ChapterData> _chapterList = new List<ChapterData>();

	private List<(int, int)> _rewardItems = new List<(int, int)>();

	private bool _isShowChapterList;

	private PlayerPreferenceBool memoryBookComplete;

	private UIEffectEntityView effectEntity;

	private UIEffectEntityView _pageFlipEntity;

	private Animator _pageFlipAnimator;

	private string _pageFlipPath;

	private uint _waitEffectTimer;

	private bool _isSendingReward;

	private bool _isPlayingUnlockFlow;

	private bool _isTurningMemoryPage;

	private int _memoryViewGeneration;

	private bool _isShowingChapterCover;

	private UIGirlMemoryLock _curLock;

	private string _unlockIconPath;

	public override IUICreateConfig createConfig => _createConfig;

	private bool isShowingTable => _curChapterIndex < 0;

	protected UIB_UIGirlMemory ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIGirlMemory();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		_memoryVideo = InitChildNode<UIN_MemoryVideo>(ui.memory_Video);
		_memoryBook = InitChildNode<UIN_MemoryBook>(ui.memory_Book);
		_memoryTable = InitChildNode<UIN_MemoryTable>(ui.memory_Table);
		_attrItemPool = new UIItemPool<UIN_CommonAttribute>(ui.attributeMould, this);
		_rewards = InitListScroll<UIN_OneItem>(ui.rewardCommonItem, OnRewardItemChanged);
		_chapters = InitListScroll<UIN_MemoryChapterItem>(ui.chapterItem, OnChapterItemChanged);
	}

	protected override void OnShow(UIBaseData data)
	{
		_memoryViewGeneration++;
		_curSoul = (data as UD_Soul).soul;
		_isShowingChapterCover = false;
		_isTurningMemoryPage = false;
		ClearWaitEffectTimer();
		ui.panel_Memory.SetActive(value: true);
		ui.book.SetActive(value: false);
		ShowModel(_curSoul.cfgSoul.SoulMemoryPicture_fullPath, ui.soulMemoryIcon.gameObject);
		RefreshChapterList();
		_memoryVideo.Hide();
		_memoryBook.Hide();
		_memoryTable.Hide();
		ui.reward.SetActive(value: false);
		ui.fX.gameObject.SetActive(value: false);
		PlayPrefabNodeFadeIn();
		ShowMemory();
	}

	protected override void OnHide()
	{
		_memoryViewGeneration++;
		_chapterViewVersion++;
		_isShowingChapterCover = false;
		_isTurningMemoryPage = false;
		_memoryVideo.Hide();
		_memoryBook.Hide();
		_memoryTable.Hide();
		ClearWaitEffectTimer();
		HideEffect();
		HidePageFlipEffect();
		ClearLockPanel();
	}

	protected override void AddUGUIListener()
	{
		ui.btnOpen.onClick.AddListener(ShowMemory);
		ui.btn_Unlock.onClick.AddListener(UnLockChapter);
		ui.btn_LastChapter.onClick.AddListener(Last);
		ui.btn_NextChapter.onClick.AddListener(Next);
		ui.btn_Attr.onClick.AddListener(ShowAttrPanel);
		ui.button_CloseAttr.onClick.AddListener(HideAttrPanel);
		ui.gift.onClick.AddListener(ShowReward);
		ui.button_RewardGet.onClick.AddListener(OnBtnRewardGet_Clicked);
		ui.button_RewardClose.onClick.AddListener(OnBtnRewardClose_Clicked);
		ui.btnChapter.onClick.AddListener(OnBtnChapter_Clicked);
		ui.btn_Table.onClick.AddListener(OnBtnTable_Clicked);
		ui.chapterListBgBtn.onClick.AddListener(HideChapterList);
		ui.pageDrag.RegisterSwipe(Last, Next);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_memoryViewGeneration++;
		_chapterViewVersion++;
		_isShowingChapterCover = false;
		HidePageFlipEffect();
		ClearLockPanel();
		foreach (UIEntityViewHelper value in _modelHelper.Values)
		{
			value.Put2Pool();
		}
		_modelHelper.Clear();
	}

	private void ClearWaitEffectTimer()
	{
		if (_waitEffectTimer != 0)
		{
			_waitEffectTimer.StopTimer();
			_waitEffectTimer = 0u;
		}
	}

	private async UniTaskVoid ShowMemoryEffect()
	{
		ui.panel_Memory.SetActive(value: false);
		ui.book.SetActive(value: true);
	}

	private void ShowMemory()
	{
		ShowMemoryEffect().Forget();
		if (_chapterList.Count <= 0)
		{
			if (_tableChapter != null)
			{
				RefreshChapter(_tableChapter).Forget();
			}
			return;
		}
		ChapterData chapterData = _chapterList.Find((ChapterData x) => x.data != null && !x.data.isGetReward);
		if (chapterData == null)
		{
			chapterData = _chapterList.Find((ChapterData x) => x.data == null);
		}
		if (chapterData == null)
		{
			List<ChapterData> chapterList = _chapterList;
			int index = chapterList.Count - 1;
			chapterData = chapterList.get_Item(index);
		}
		RefreshChapter(chapterData, autoPlayAfterReward: false, fadeIn: false, showChapterCover: false, continuousPlay: false, playBookTimelineFromStart: true).Forget();
	}

	private void RefreshChapterList()
	{
		_tableChapter = null;
		_chapterList.Clear();
		if (TableCenter.soulMemoryChapter.soulLvMap.TryGetValue(_curSoul.cid, out var value))
		{
			foreach (KeyValuePair<int, int> item in value)
			{
				ChapterData chapterData = new ChapterData();
				chapterData.cid = item.Value;
				chapterData.lv = item.Key;
				chapterData.cfg = TableCenter.soulMemoryChapter.Get(item.Value);
				for (int i = 0; i < chapterData.cfg.MemoryBook.Count; i++)
				{
					if (!string.IsNullOrEmpty(chapterData.cfg.MemoryBook.get_Item(i)))
					{
						chapterData.memoryBooks.Add(chapterData.cfg.MemoryBook.get_Item(i));
					}
				}
				if (IsTableChapter(chapterData))
				{
					if (_tableChapter != null)
					{
						LogGame.LogWarning($"Memory table repeated, chapterCid={chapterData.cid}");
					}
					else
					{
						_tableChapter = chapterData;
					}
				}
				else
				{
					_chapterList.Add(chapterData);
				}
			}
			_chapterList.Sort((ChapterData x, ChapterData y) => x.lv.CompareTo(y.lv));
		}
		for (int num = 0; num < _chapterList.Count; num++)
		{
			if (_curSoul.memoryChapters.TryGetValue(_chapterList.get_Item(num).cid, out var value2))
			{
				_chapterList.get_Item(num).data = value2;
			}
		}
		if (_curChapter != null)
		{
			_curChapterIndex = _chapterList.FindIndex((ChapterData x) => x.cid == _curChapter.cid);
			if (_curChapterIndex >= 0)
			{
				_curChapter = _chapterList.get_Item(_curChapterIndex);
			}
		}
		RefillChapterList();
	}

	private bool IsTableChapter(ChapterData chapter)
	{
		if (chapter == null)
		{
			return false;
		}
		return chapter.cfg?.MemoryType == 3;
	}

	private void PlayPrefabNodeFadeIn()
	{
		ui.prefab_Node?.Play("FadeIn", 0, 0f);
	}

	private void PlayPrefabNodeFadeOut()
	{
		ui.prefab_Node?.Play("FadeOut", 0, 0f);
	}

	private async UniTask RefreshChapter(ChapterData chapter, bool autoPlayAfterReward = false, bool fadeIn = false, bool showChapterCover = false, bool continuousPlay = false, bool playBookTimelineFromStart = false, bool resumePendingReward = true, bool playDissolveOut = true)
	{
		if (chapter == null || !isActive)
		{
			return;
		}
		if (resumePendingReward && !_isPlayingUnlockFlow && chapter.data != null && !chapter.data.isGetReward)
		{
			await ResumePendingRewardFlow(chapter, playDissolveOut);
			return;
		}
		int chapterViewVersion = ++_chapterViewVersion;
		if (playDissolveOut)
		{
			await PlayCurrentContentDissolveOutAsync(_memoryViewGeneration);
			if (!isActive || chapterViewVersion != _chapterViewVersion)
			{
				return;
			}
		}
		HideChapterList();
		_memoryTable.Clear();
		_memoryTable.Hide();
		_curChapter = chapter;
		_curChapterIndex = _chapterList.FindIndex((ChapterData x) => x == chapter);
		_isShowingChapterCover = chapter.IsLock() | showChapterCover;
		RefreshChapterSwitchButton();
		ui.btnChapter.gameObject.SetActive(value: true);
		ui.btn_Table.gameObject.SetActive(_tableChapter != null);
		ui.chapterNum.text = chapter.lv.ToString();
		ui.titleChapterName.text = chapter.cfg.Order;
		SetImageSprite(ui.image_Last, APIUIGirlMemory.GetPageTurningButtonSpritePath(chapter.cfg.SoulId));
		SetImageSprite(ui.image_Next, APIUIGirlMemory.GetPageTurningButtonSpritePath(chapter.cfg.SoulId));
		ui.titleName.text = APIUIGirl.GetMemoryChapterNum(chapter.lv);
		ui.name.text = chapter.cfg.Name;
		ShowModel(chapter.cfg.BookPic_fullPath, ui.image_BookWrapper.gameObject);
		ui.memory_Lock.SetActive(value: false);
		_memoryVideo.Hide();
		_memoryBook.Hide();
		_memoryTable.Hide();
		if (_curChapterIndex < 0)
		{
			ui.btnChapter.gameObject.SetActive(value: false);
			ui.btn_Table.gameObject.SetActive(value: false);
			if (fadeIn)
			{
				PlayPrefabNodeFadeIn();
			}
			await _memoryTable.ShowChapter(chapter, _chapterList, GetChapterShowCount(), OnTableChapterSelected, fadeIn);
			if (isActive && _curChapter == chapter)
			{
				_attrItemPool.HideAll();
				ui.gift.SetActive(isActive: false);
				_rewardItems.Clear();
			}
			return;
		}
		if (showChapterCover && !chapter.IsLock())
		{
			await ShowUnlockedChapterCover(chapter, chapterViewVersion);
			if (isActive && _curChapter == chapter && !(_curLock == null))
			{
				_attrItemPool.HideAll();
				ui.gift.SetActive(isActive: false);
				_rewardItems.Clear();
			}
			return;
		}
		if (chapter.IsLock())
		{
			if (chapter.cfg.Icon_fullPath != _unlockIconPath || _curLock == null)
			{
				ClearLockPanel();
				_unlockIconPath = chapter.cfg.Icon_fullPath;
				GameObject gameObject = await resLoader.LoadABAssetAwait<GameObject>(_unlockIconPath);
				if (chapterViewVersion != _chapterViewVersion || !isActive || isDisposed)
				{
					return;
				}
				if (gameObject == null)
				{
					LogGame.LogError($"加载回忆[{chapter.cid}]的解锁背景失败");
					return;
				}
				GameObject gameObject2 = UnityExtension.Instantiate(gameObject, ui.panel_Lock);
				_curLock = gameObject2.GetComponent<UIGirlMemoryLock>();
				if (_curLock == null)
				{
					LogGame.LogError($"回忆[{chapter.cid}]的解锁背景没有UIGirlMemoryLock组件");
					return;
				}
			}
			_curLock.RegisterUnlock(UnLockChapter);
			_curLock.SetUnlockVisible(visible: true);
			_curLock.SetFadeAlpha(1f);
			_curLock.SetSortingOrder(canvasEx.sortingLayerName, canvasEx.sortingOrder + 1);
			_curLock.SetUnlockedState(unlocked: false);
			UIGirlMemoryDissolveUtil.ResetThreshold(ui.memory_Lock);
			ui.memory_Lock.SetActive(value: true);
			int defaultHero = _curSoul.cfgSoul.DefaultHero;
			CfgHeroFateTrajectory cfg = TableCenter.heroFateTrajectory.GetCfg(defaultHero, chapter.cfg.HeroFateTrajectoryStage);
			string heroFateTrajectoryStage = APIUIGirl.GetHeroFateTrajectoryStage(_curSoul.cfgSoul.Name, cfg.Name);
			bool flag = _curLock.unlockButton != null;
			ui.unlock.SetActive(!flag);
			if (flag)
			{
				_curLock.SetUnlockText(heroFateTrajectoryStage);
				if (_curLock.redDot != null)
				{
					_curLock.redDot.Refresh(RedDotId.GirlMemoryChapterUnlock, chapter.cid);
				}
			}
			else
			{
				ui.unlockTxt.text = heroFateTrajectoryStage;
				ui.unlockRedDot.Refresh(RedDotId.GirlMemoryChapterUnlock, chapter.cid);
			}
		}
		else if (chapter.cfg.MemoryType == 1)
		{
			bool autoPlay = continuousPlay || TryConsumeFirstShow(chapter.cid, autoPlayAfterReward);
			if (fadeIn)
			{
				PlayPrefabNodeFadeIn();
			}
			await _memoryVideo.ShowChapter(chapter, autoPlay, fadeIn);
			if (!isActive || _curChapter != chapter)
			{
				return;
			}
		}
		else if (chapter.cfg.MemoryType == 2)
		{
			if (!showChapterCover & playBookTimelineFromStart)
			{
				playBookTimelineFromStart = TryConsumeFirstShow(chapter.cid, forceAutoPlay: true);
			}
			bool autoPlay2 = playBookTimelineFromStart;
			if (fadeIn)
			{
				PlayPrefabNodeFadeIn();
			}
			await _memoryBook.ShowChapter(chapter, autoPlay2, fadeIn);
			if (!isActive || _curChapter != chapter)
			{
				return;
			}
		}
		_attrItemPool.HideAll();
		int num = Math.Min(chapter.cfg.AttributeType.Count, chapter.cfg.AttributeNum.Count);
		for (int num2 = 0; num2 < num; num2++)
		{
			_attrItemPool.GetOne().Show(chapter.cfg.AttributeType.get_Item(num2), chapter.cfg.AttributeNum.get_Item(num2));
		}
		RefreshChapterReward(chapter, showEntry: true);
	}

	private void RefreshChapterReward(ChapterData chapter, bool showEntry)
	{
		if (chapter != null)
		{
			SetImageSprite(ui.img_BtnGift, APIUIGirlMemory.GetBtnGiftSpritePath(chapter.cfg.SoulId));
			ui.gift.SetActive(showEntry && (chapter.data == null || !chapter.data.isGetReward) && _curChapterIndex >= 0);
			_rewardItems.Clear();
			for (int i = 0; i < chapter.cfg.MemoryReward.Count - 1; i += 2)
			{
				_rewardItems.Add((chapter.cfg.MemoryReward.get_Item(i), chapter.cfg.MemoryReward.get_Item(i + 1)));
			}
			ui.giftDynamicRedDot.Refresh(RedDotId.GirlMemoryChapterReward, chapter.cid);
		}
	}

	private async UniTask ShowUnlockedChapterCover(ChapterData chapter, int chapterViewVersion)
	{
		if (chapter.cfg.Icon_fullPath != _unlockIconPath || _curLock == null)
		{
			ClearLockPanel();
			_unlockIconPath = chapter.cfg.Icon_fullPath;
			GameObject gameObject = await resLoader.LoadABAssetAwait<GameObject>(_unlockIconPath);
			if (chapterViewVersion != _chapterViewVersion || !isActive || isDisposed)
			{
				return;
			}
			if (gameObject == null)
			{
				LogGame.LogError($"加载回忆[{chapter.cid}]的封面失败");
				return;
			}
			GameObject gameObject2 = UnityExtension.Instantiate(gameObject, ui.panel_Lock);
			_curLock = gameObject2.GetComponent<UIGirlMemoryLock>();
			if (_curLock == null)
			{
				LogGame.LogError($"回忆[{chapter.cid}]的封面没有UIGirlMemoryLock组件");
				return;
			}
		}
		_curLock.SetFadeAlpha(1f);
		_curLock.SetSortingOrder(canvasEx.sortingLayerName, canvasEx.sortingOrder + 1);
		_curLock.SetUnlockedState(unlocked: true);
		_curLock.SetUnlockVisible(visible: false);
		_curLock.RegisterUnlock(null);
		ui.unlock.SetActive(value: false);
		UIGirlMemoryDissolveUtil.ResetThreshold(ui.memory_Lock);
		ui.memory_Lock.SetActive(value: true);
	}

	private void ClearLockPanel()
	{
		if (_curLock != null)
		{
			UnityExtension.SafeDestroy(_curLock.gameObject);
			_curLock = null;
		}
		_unlockIconPath = null;
	}

	private bool TryConsumeFirstShow(int chapterCid, bool forceAutoPlay)
	{
		if (!forceAutoPlay)
		{
			return false;
		}
		PlayerPreferenceBool playerPreferenceBool = new PlayerPreferenceBool(GetMemoryBookSaveKey(chapterCid));
		if (playerPreferenceBool.Value)
		{
			return false;
		}
		playerPreferenceBool.Value = true;
		return true;
	}

	private async UniTaskVoid TurnMemoryPageAsync(int targetChapterIndex, int targetBookPage = -1, bool targetChapterCover = false, bool continuousPlay = false)
	{
		if (_isTurningMemoryPage)
		{
			return;
		}
		_isTurningMemoryPage = true;
		int rViewGeneration = _memoryViewGeneration;
		try
		{
			if (!CanTurnMemoryPage(targetChapterIndex, targetBookPage, targetChapterCover))
			{
				return;
			}
			EMemoryTurnDirection rDirection = GetTurnDirection(targetChapterIndex, targetBookPage, targetChapterCover);
			StopCurrentPagePlaybackForTurn();
			ChapterData turnTargetChapter = GetTurnTargetChapter(targetChapterIndex);
			bool playPageFlip = await PreparePageFlipEffectAsync(turnTargetChapter, rViewGeneration);
			if (!IsMemoryViewActive(rViewGeneration))
			{
				return;
			}
			await PlayTurnPageEffectAsync(rDirection, playPageFlip, rViewGeneration);
			if (IsMemoryViewActive(rViewGeneration))
			{
				await ApplyTurnTargetAsync(targetChapterIndex, targetBookPage, targetChapterCover, continuousPlay);
				if (IsMemoryViewActive(rViewGeneration))
				{
					PlayPrefabNodeFadeIn();
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			if (rViewGeneration == _memoryViewGeneration)
			{
				_isTurningMemoryPage = false;
			}
		}
	}

	private bool CanTurnMemoryPage(int targetChapterIndex, int targetBookPage = -1, bool targetChapterCover = false)
	{
		if (_isPlayingUnlockFlow)
		{
			return false;
		}
		if (targetChapterIndex == -1)
		{
			if (!targetChapterCover && _tableChapter != null)
			{
				return !isShowingTable;
			}
			return false;
		}
		if (targetChapterIndex < 0)
		{
			return false;
		}
		if (_chapterList.Count <= 0 || targetChapterIndex >= _chapterList.Count)
		{
			return false;
		}
		if (targetChapterIndex < _curChapterIndex && !CanSwitchLast())
		{
			return false;
		}
		if (targetChapterIndex > _curChapterIndex && !CanSwitchNext())
		{
			return false;
		}
		if (targetBookPage >= 0)
		{
			ChapterData chapterData = _chapterList.get_Item(targetChapterIndex);
			if (targetBookPage >= chapterData.memoryBooks.Count)
			{
				return false;
			}
		}
		if (targetChapterIndex != _curChapterIndex)
		{
			return true;
		}
		if (targetChapterCover)
		{
			return !_isShowingChapterCover;
		}
		if (_isShowingChapterCover)
		{
			return !_chapterList.get_Item(targetChapterIndex).IsLock();
		}
		if (targetBookPage < 0)
		{
			return false;
		}
		if (_memoryBook.HasBookEntity)
		{
			return _memoryBook.CurPage != targetBookPage;
		}
		return false;
	}

	private EMemoryTurnDirection GetTurnDirection(int targetChapterIndex, int targetBookPage, bool targetChapterCover)
	{
		if (isShowingTable)
		{
			return EMemoryTurnDirection.Next;
		}
		if (targetChapterIndex != _curChapterIndex)
		{
			if (targetChapterIndex >= _curChapterIndex)
			{
				return EMemoryTurnDirection.Next;
			}
			return EMemoryTurnDirection.Prev;
		}
		if (targetChapterCover != _isShowingChapterCover)
		{
			if (!targetChapterCover)
			{
				return EMemoryTurnDirection.Next;
			}
			return EMemoryTurnDirection.Prev;
		}
		if (!_memoryBook.HasBookEntity)
		{
			return EMemoryTurnDirection.Next;
		}
		if (targetBookPage >= _memoryBook.CurPage)
		{
			return EMemoryTurnDirection.Next;
		}
		return EMemoryTurnDirection.Prev;
	}

	private ChapterData GetTurnTargetChapter(int targetChapterIndex)
	{
		if (targetChapterIndex == -1)
		{
			return _tableChapter;
		}
		if (targetChapterIndex < 0 || targetChapterIndex >= _chapterList.Count)
		{
			return null;
		}
		return _chapterList.get_Item(targetChapterIndex);
	}

	private bool IsMemoryViewActive(int viewGeneration)
	{
		if (viewGeneration == _memoryViewGeneration && isActive)
		{
			return !isDisposed;
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CPreparePageFlipEffectAsync_003Ed__65))]
	private UniTask<bool> PreparePageFlipEffectAsync(ChapterData targetChapter, int viewGeneration)
	{
		_003CPreparePageFlipEffectAsync_003Ed__65 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.targetChapter = targetChapter;
		stateMachine.viewGeneration = viewGeneration;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private async UniTask ApplyTurnTargetAsync(int targetChapterIndex, int targetBookPage = -1, bool targetChapterCover = false, bool continuousPlay = false)
	{
		ChapterData chapterData = ((targetChapterIndex == -1) ? _tableChapter : _chapterList.get_Item(targetChapterIndex));
		bool num = targetChapterIndex != _curChapterIndex || targetChapterCover != _isShowingChapterCover;
		bool flag = false;
		if (num)
		{
			await RefreshChapter(chapterData, autoPlayAfterReward: false, continuousPlay || (targetBookPage < 0 && _isTurningMemoryPage), targetChapterCover, continuousPlay, !targetChapterCover && chapterData != null && chapterData.cfg.MemoryType == 2, resumePendingReward: true, playDissolveOut: false);
			flag = true;
			if (!isActive || _curChapterIndex != targetChapterIndex || (targetChapterCover && !_isShowingChapterCover))
			{
				return;
			}
		}
		if (!targetChapterCover && targetBookPage >= 0 && _memoryBook.HasBookEntity && (!flag || targetBookPage > 0))
		{
			if (_memoryBook.IsAutoPlaying)
			{
				return;
			}
			await _memoryBook.ShowPage(targetBookPage, showPageEnd: true, _isTurningMemoryPage);
			if (!isActive)
			{
				return;
			}
		}
		RefreshChapterSwitchButton();
	}

	private void StopCurrentPagePlaybackForTurn()
	{
		_memoryVideo.Stop();
		_memoryBook.StopPlaybackForTurn();
	}

	private async UniTask PlayCurrentContentDissolveOutAsync(int viewGeneration)
	{
		await UIGirlMemoryDissolveUtil.PlayAsync(GetCurrentContentDissolveRoots(), 0.5f, () => IsMemoryViewActive(viewGeneration));
	}

	private List<GameObject> GetCurrentContentDissolveRoots()
	{
		List<GameObject> list = new List<GameObject>(4);
		AddDissolveRoot(list, ui.memory_Lock);
		AddDissolveRoot(list, _memoryVideo.gameObject);
		AddDissolveRoot(list, _memoryBook.gameObject);
		AddDissolveRoot(list, _memoryTable.gameObject);
		return list;
	}

	private void AddDissolveRoot(List<GameObject> roots, GameObject root)
	{
		if (root != null && root.activeInHierarchy && !roots.Contains(root))
		{
			roots.Add(root);
		}
	}

	private async UniTask PlayTurnPageEffectAsync(EMemoryTurnDirection direction, bool playPageFlip, int viewGeneration)
	{
		List<GameObject> currentContentDissolveRoots = GetCurrentContentDissolveRoots();
		bool flag = UIGirlMemoryDissolveUtil.HasDissolveGroup(currentContentDissolveRoots);
		UniTask dissolveTask = UIGirlMemoryDissolveUtil.PlayAsync(currentContentDissolveRoots, 0.5f, () => IsMemoryViewActive(viewGeneration));
		if (!flag)
		{
			PlayPrefabNodeFadeOut();
			_memoryBook.PlayFadeOut().Forget();
			_memoryVideo.PlayFadeOut().Forget();
			_memoryTable.PlayFadeOut().Forget();
			_curLock?.PlayFadeOut().Forget();
		}
		CanvasGroup[] rCanvasGroups = ui.fX.GetComponentsInChildren<CanvasGroup>(includeInactive: true);
		SetTurnPageEffectAlpha(rCanvasGroups, 0f);
		ui.fX.gameObject.SetActive(value: true);
		if (playPageFlip && _pageFlipAnimator != null)
		{
			_pageFlipEntity.gameObject.SetActive(value: true);
			_pageFlipAnimator.Play((direction == EMemoryTurnDirection.Prev) ? "L2R" : "R2L", 0, 0f);
		}
		await OnWaitPlayTurnPageEffect(rCanvasGroups, viewGeneration);
		await dissolveTask;
		if (IsMemoryViewActive(viewGeneration))
		{
			ui.fX.gameObject.SetActive(value: false);
			SetTurnPageEffectAlpha(rCanvasGroups, 0f);
		}
	}

	private async UniTask OnWaitPlayTurnPageEffect(IReadOnlyList<CanvasGroup> canvasGroups, int viewGeneration)
	{
		float rTotalDuration = 1.4f;
		if (rTotalDuration <= 0f)
		{
			SetTurnPageEffectAlpha(canvasGroups, 0f);
			return;
		}
		float rFadeDuration = Mathf.Min(0.5f, rTotalDuration * 0.5f);
		ClearWaitEffectTimer();
		uint rWaitTimer = (_waitEffectTimer = Singleton<TimerManager>.Instance.StartOneTimer(rTotalDuration));
		UniTask rWaitTask = rWaitTimer.AwaitTimer();
		try
		{
			float rElapsedTime = 0f;
			while (IsMemoryViewActive(viewGeneration) && rElapsedTime < rTotalDuration)
			{
				rElapsedTime += Time.unscaledDeltaTime;
				float alpha = 1f;
				if (rFadeDuration > 0f)
				{
					if (rElapsedTime < rFadeDuration)
					{
						alpha = Mathf.Clamp01(rElapsedTime / rFadeDuration);
					}
					else if (rElapsedTime > rTotalDuration - rFadeDuration)
					{
						alpha = Mathf.Clamp01((rTotalDuration - rElapsedTime) / rFadeDuration);
					}
				}
				SetTurnPageEffectAlpha(canvasGroups, alpha);
				await UniTask.Yield(PlayerLoopTiming.Update);
			}
			await rWaitTask;
			if (IsMemoryViewActive(viewGeneration))
			{
				SetTurnPageEffectAlpha(canvasGroups, 0f);
			}
		}
		finally
		{
			if (_waitEffectTimer == rWaitTimer)
			{
				_waitEffectTimer = 0u;
			}
		}
	}

	private void SetTurnPageEffectAlpha(IReadOnlyList<CanvasGroup> canvasGroups, float alpha)
	{
		for (int i = 0; i < canvasGroups.Count; i++)
		{
			CanvasGroup canvasGroup = canvasGroups.get_Item(i);
			if (canvasGroup != null)
			{
				canvasGroup.alpha = alpha;
			}
		}
	}

	private int GetLastBookPageOrDefault(int chapterIndex)
	{
		if (chapterIndex < 0 || chapterIndex >= _chapterList.Count)
		{
			return -1;
		}
		ChapterData chapterData = _chapterList.get_Item(chapterIndex);
		if (chapterData.memoryBooks.Count <= 0)
		{
			return -1;
		}
		return chapterData.memoryBooks.Count - 1;
	}

	private void Last()
	{
		if (!CanSwitchLast() || isShowingTable)
		{
			return;
		}
		if (_isShowingChapterCover)
		{
			if (_curChapterIndex == 0 && _tableChapter != null)
			{
				TurnMemoryPageAsync(-1).Forget();
				return;
			}
			int num = _curChapterIndex - 1;
			TurnMemoryPageAsync(num, GetLastBookPageOrDefault(num)).Forget();
		}
		else if (!_memoryBook.HasBookEntity || _memoryBook.CurPage <= 0)
		{
			TurnMemoryPageAsync(_curChapterIndex, -1, targetChapterCover: true).Forget();
		}
		else
		{
			TurnMemoryPageAsync(_curChapterIndex, _memoryBook.CurPage - 1).Forget();
		}
	}

	private void Next()
	{
		if (!CanSwitchNext())
		{
			return;
		}
		if (isShowingTable)
		{
			TurnMemoryPageAsync(0, -1, targetChapterCover: true).Forget();
		}
		else if (_isShowingChapterCover)
		{
			ChapterData curChapter = _curChapter;
			if (curChapter != null && curChapter.cfg.MemoryType == 2)
			{
				TurnMemoryPageAsync(_curChapterIndex, 0).Forget();
			}
			else
			{
				TurnMemoryPageAsync(_curChapterIndex).Forget();
			}
		}
		else if (!_memoryBook.HasBookEntity || _memoryBook.CurPage >= _memoryBook.PageCount - 1)
		{
			TurnMemoryPageAsync(_curChapterIndex + 1, -1, targetChapterCover: true).Forget();
		}
		else
		{
			TurnMemoryPageAsync(_curChapterIndex, _memoryBook.CurPage + 1).Forget();
		}
	}

	private void RefreshChapterSwitchButton()
	{
		ui.btn_LastChapter.gameObject.SetActive(CanSwitchLast());
		ui.btn_NextChapter.gameObject.SetActive(CanSwitchNext());
	}

	private bool CanSwitchLast()
	{
		if (isShowingTable)
		{
			return false;
		}
		if (_isShowingChapterCover)
		{
			if (_curChapterIndex <= 0)
			{
				if (_curChapterIndex == 0)
				{
					return _tableChapter != null;
				}
				return false;
			}
			return true;
		}
		if (_memoryBook.HasBookEntity && _memoryBook.CurPage > 0)
		{
			return true;
		}
		return _curChapterIndex >= 0;
	}

	private bool CanSwitchNext()
	{
		if (isShowingTable)
		{
			return _chapterList.Count > 0;
		}
		if (_isShowingChapterCover)
		{
			if (_curChapter?.data != null)
			{
				if (_curChapter.cfg.MemoryType == 2)
				{
					return _curChapter.memoryBooks.Count > 0;
				}
				return true;
			}
			return false;
		}
		if (_memoryBook.HasBookEntity && _memoryBook.CurPage < _memoryBook.PageCount - 1)
		{
			return true;
		}
		if (_curChapterIndex < _chapterList.Count - 1)
		{
			return _curChapter?.data != null;
		}
		return false;
	}

	private void UnLockChapter()
	{
		SendUnlockChapter(_curChapter.cid).Forget();
	}

	private async UniTask ResumePendingRewardFlow(ChapterData chapter, bool playDissolveOut = true)
	{
		if (_isPlayingUnlockFlow || chapter?.data == null || chapter.data.isGetReward)
		{
			return;
		}
		_isPlayingUnlockFlow = true;
		try
		{
			await RefreshChapter(chapter, autoPlayAfterReward: false, fadeIn: false, showChapterCover: true, continuousPlay: false, playBookTimelineFromStart: false, resumePendingReward: false, playDissolveOut);
			if (!isActive || chapter.cid != _curChapter?.cid)
			{
				return;
			}
			if (!(await SendRewardChapter(chapter.cid, waitRewardPanelClose: true)))
			{
				if (isActive && chapter.cid == _curChapter?.cid)
				{
					RefreshChapterReward(_curChapter, showEntry: true);
					RefreshChapterSwitchButton();
				}
			}
			else if (isActive)
			{
				RefreshChapterList();
				if (chapter.cid == _curChapter?.cid)
				{
					await ApplyTurnTargetAsync(_curChapterIndex, -1, targetChapterCover: false, continuousPlay: true);
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		finally
		{
			_isPlayingUnlockFlow = false;
		}
	}

	private async UniTaskVoid SendUnlockChapter(int chapterCid)
	{
		if (_isPlayingUnlockFlow)
		{
			return;
		}
		_isPlayingUnlockFlow = true;
		try
		{
			CfgSoulMemoryChapter rChapterConfig = TableCenter.soulMemoryChapter.Get(chapterCid);
			if (rChapterConfig.MemoryType == 3)
			{
				return;
			}
			if (rChapterConfig.HeroFateTrajectoryStage > 0)
			{
				int soulId = rChapterConfig.SoulId;
				Dictionary<int, HeroData> dicCidHero = GameDataCenter.PlayerData.hero.dicCidHero;
				bool flag = false;
				foreach (HeroData value in dicCidHero.Values)
				{
					if (value.cfgSoul.Id == soulId && value.fateTrajectoryStage >= rChapterConfig.HeroFateTrajectoryStage)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					NoticeModule.ShowNotice(20128).Forget();
					return;
				}
			}
			CNetSoul.ActiveMemoryResultData activeMemoryResultData = await SoulModule.NetCore.CS_activeMemory(chapterCid);
			if (activeMemoryResultData.IsCanceled)
			{
				return;
			}
			if (activeMemoryResultData.IsFail)
			{
				LogGame.LogWarning($"相伴回忆{chapterCid}解锁失败");
				return;
			}
			int soulId2 = rChapterConfig.SoulId;
			if (GameDataCenter.PlayerData.soul.TryGetSoul(soulId2, out var soulData))
			{
				SoulMemoryChapterData soulMemoryChapterData = ClassPool<SoulMemoryChapterData>.Get();
				soulMemoryChapterData.Update(chapterCid, isGetReward: false);
				soulData.memoryChapters.set_Item(chapterCid, soulMemoryChapterData);
			}
			RefreshChapterList();
			Singleton<SoulModule>.Instance.RefreshRedDot(soulId2);
			await PlayUnlockEffect();
			if (!isActive)
			{
				return;
			}
			if (!(await SendRewardChapter(chapterCid, waitRewardPanelClose: true)))
			{
				if (isActive && chapterCid == _curChapter?.cid)
				{
					await RefreshChapter(_curChapter, autoPlayAfterReward: false, fadeIn: false, showChapterCover: true);
					if (isActive && chapterCid == _curChapter?.cid)
					{
						RefreshChapterReward(_curChapter, showEntry: true);
						RefreshChapterSwitchButton();
					}
				}
			}
			else if (isActive)
			{
				RefreshChapterList();
				if (chapterCid == _curChapter?.cid)
				{
					await ApplyTurnTargetAsync(_curChapterIndex, -1, targetChapterCover: false, continuousPlay: true);
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		finally
		{
			_isPlayingUnlockFlow = false;
		}
	}

	private void HideEffect()
	{
		if (effectEntity != null)
		{
			Singleton<UIEffectManager>.Instance.HideEntity(effectEntity);
			effectEntity = null;
		}
	}

	private void HidePageFlipEffect()
	{
		UIEffectEntityView pageFlipEntity = _pageFlipEntity;
		_pageFlipEntity = null;
		_pageFlipAnimator = null;
		_pageFlipPath = null;
		if (pageFlipEntity != null)
		{
			Singleton<UIEffectManager>.Instance.HideEntity(pageFlipEntity);
		}
	}

	private async UniTask PlayUnlockEffect()
	{
		if (!(_curLock == null))
		{
			_curLock.SetUnlockedState(unlocked: true);
			_curLock.SetUnlockVisible(visible: false);
			ui.unlock.SetActive(value: false);
			ClearWaitEffectTimer();
			_waitEffectTimer = ManagerCenter.Timer.StartOneTimer(_curLock.duration);
			await _waitEffectTimer.AwaitTimer();
		}
	}

	private async UniTask PlayBookEffect()
	{
		HideEffect();
		effectEntity = Singleton<UIEffectManager>.Instance.CreateEntity(APIUIGirl.GetBookEffectPath());
		UIEffectEntityView rEffectEntity = effectEntity;
		EntityLoadState entityLoadState = await Singleton<UIEffectManager>.Instance.LoadEntity(rEffectEntity, ui.panel_Memory.transform);
		if (isActive && effectEntity == rEffectEntity && entityLoadState != EntityLoadState.Error)
		{
			rEffectEntity.ChangeSortingOrder(SortingLayer.NameToID("Middle"));
		}
	}

	private void ShowAttrPanel()
	{
		ui.attr_Panel.SetActive(value: true);
	}

	private void HideAttrPanel()
	{
		ui.attr_Panel.SetActive(value: false);
	}

	private void ShowReward()
	{
		_rewards.RefillCells(_rewardItems.Count);
		ui.reward.SetActive(value: true);
		bool active = Singleton<SoulModule>.Instance.CheckMemoryChapterRewardRedDot(_curChapter?.cid ?? 0);
		ui.rewardDesc_Text.SetActive(_curChapter?.data == null);
		ui.rewardTitle.text = _curChapter?.cfg.Order;
		ui.button_RewardGet.gameObject.SetActive(active);
	}

	private void ShowModel(string assetPath, GameObject parent, Action<UIEntityView> onLoaded = null)
	{
		if (!_modelHelper.TryGetValue(parent, out var value))
		{
			value = UIEntityViewHelper.NewFromPool();
			_modelHelper.set_Item(parent, value);
			value.Sync(onLoaded);
		}
		value.ShowModel(assetPath, parent);
	}

	private void OnBtnRewardGet_Clicked()
	{
		if (_curChapter?.data != null && Singleton<SoulModule>.Instance.CheckMemoryChapterRewardRedDot(_curChapter.cid))
		{
			SendRewardChapter(_curChapter.cid).Forget();
		}
	}

	[AsyncStateMachine(typeof(_003CSendRewardChapter_003Ed__92))]
	private UniTask<bool> SendRewardChapter(int chapterCid, bool waitRewardPanelClose = false)
	{
		_003CSendRewardChapter_003Ed__92 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.chapterCid = chapterCid;
		stateMachine.waitRewardPanelClose = waitRewardPanelClose;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void OnBtnRewardClose_Clicked()
	{
		ui.reward.SetActive(value: false);
	}

	private void OnRewardItemChanged(UIN_OneItem item, int index)
	{
		(int, int) tuple = _rewardItems.get_Item(index);
		item.Show(tuple.Item1, tuple.Item2);
	}

	private void OnBtnChapter_Clicked()
	{
		if (_isShowChapterList)
		{
			HideChapterList();
		}
		else
		{
			ShowChapterList();
		}
	}

	private void OnBtnTable_Clicked()
	{
		if (!_isPlayingUnlockFlow && !_isSendingReward && !_isTurningMemoryPage && _tableChapter != null)
		{
			HideChapterList();
			TurnMemoryPageAsync(-1).Forget();
		}
	}

	private void OnChapterItemChanged(UIN_MemoryChapterItem item, int index)
	{
		item.ShowChapterItem(_chapterList.get_Item(index), index, OnChapterSelected);
	}

	private void OnChapterSelected(int index)
	{
		TurnMemoryPageAsync(index, -1, targetChapterCover: true).Forget();
	}

	private void OnTableChapterSelected(int chapterId)
	{
		int num = _chapterList.FindIndex((ChapterData x) => x.cid == chapterId);
		if (num < 0)
		{
			LogGame.LogWarning($"Memory table chapter not found, chapterId={chapterId}");
		}
		else
		{
			TurnMemoryPageAsync(num, -1, targetChapterCover: true).Forget();
		}
	}

	private void HideChapterList()
	{
		_isShowChapterList = false;
		ui.chapterList.SetActive(value: false);
	}

	private void ShowChapterList()
	{
		ui.chapterList.SetActive(value: true);
		_isShowChapterList = true;
	}

	private void RefillChapterList()
	{
		_chapters.RefillCells(GetChapterShowCount(), _curChapterIndex);
	}

	private int GetChapterShowCount()
	{
		int num = 0;
		for (int i = 0; i < _chapterList.Count; i++)
		{
			num++;
			if (_chapterList.get_Item(i).data == null)
			{
				break;
			}
		}
		return num;
	}

	private string GetMemoryBookSaveKey(int chapterCid)
	{
		return "Game_SoulMemoryBook_" + GameDataCenter.PlayerData.pid + "_" + chapterCid;
	}
}

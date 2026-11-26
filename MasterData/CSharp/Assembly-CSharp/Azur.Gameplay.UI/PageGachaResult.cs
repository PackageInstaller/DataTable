using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using XLua;

namespace Azur.Gameplay.UI;

[CSPage("pageGachaResult")]
public class PageGachaResult : Page, IUpdateSystem, IEscSystem, IUISystem, ITopBarRefreshable
{
	protected const string LIST_RESULT = "list_result";

	protected const string GO_RESULT1 = "go_result1";

	protected const string GO_RESULT10 = "go_result10";

	protected const string TXT_NAME = "txt_name";

	protected const string IMG_RARITY = "img_rarity";

	protected const string LIST_STAR = "list_star";

	protected const string ONCLICK_BTN_SHARE = "onclick_btnShare";

	protected const string BTN_CONFIRM = "btn_confirm";

	protected const string LIST_EXTRA_ITEMS = "list_extraItems";

	protected const string BTN_CONFIRM_ENABLE = "btn_confirm_enable";

	protected const string GO_SHARE_ENABLE = "go_shareEnable";

	protected const string GROUP_BOTTOM_BTN = "groupBottomBtn";

	protected const string GO_CONFIRM = "go_confirm";

	protected const string CONFIRM10_ENABLED = "confirm10_enabled";

	protected const string GACHA10_ENABLED = "gacha10_enabled";

	protected const string BTN_CONFIRM10 = "btn_confirm10";

	protected const string BTN_GACHA10 = "btn_Gacha10";

	protected const string IMG_GACHA10 = "img_gacha10";

	protected const string GO_DISCOUNT = "go_discount";

	protected const string TXT_DISCOUNT = "txt_discount";

	protected const string TXT_GACHA10NUM = "txt_gacha10num";

	protected LListBinderModuleWrap<CellGachaResultItem> m_listResult;

	protected GameObjectBinderWrapBool m_goResult1;

	protected GameObjectBinderWrapBool m_goResult10;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LImageBinderWrap<string> m_imgRarity;

	protected LListBinderModuleWrap<CellIconUnitStar> m_listStar;

	protected LButtonBinderWrap<UnityAction> m_onclickBtnShare;

	protected LButtonBinderWrap<UnityAction> m_btnConfirm;

	protected LListBinderModuleWrap<CellGachaExtraItem> m_listExtraItems;

	protected LButtonBinderWrapBool m_btnConfirmEnable;

	protected LButtonBinderWrapBool m_goShareEnable;

	protected GameObjectBinderWrapBool m_groupBottomBtn;

	protected GameObjectBinderWrapBool m_goConfirm;

	protected LButtonBinderWrapBool m_confirm10Enabled;

	protected LButtonBinderWrapBool m_gacha10Enabled;

	protected LButtonBinderWrap<UnityAction> m_btnConfirm10;

	protected LButtonBinderWrap<UnityAction> m_btnGacha10;

	protected LImageBinderWrap<string> m_imgGacha10;

	protected GameObjectBinderWrapBool m_goDiscount;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDiscount;

	protected LTextMeshProUGUIBinderWrap<string> m_txtGacha10num;

	protected const string BTN_SHARE = "btn_share";

	protected const string CELL_TRANSFORM_ITEM = "cell_transformItem";

	protected const string DIRECTOR = "director";

	protected const string RECEIVER = "receiver";

	protected const string GO_BTN_ROOT = "go_btn_root";

	protected RectTransform m_btnShare;

	protected RectTransform m_cellTransformItem;

	protected PlayableDirector m_director;

	protected SignalReceiver m_receiver;

	protected RectTransform m_goBtnRoot;

	private int mPoolId;

	private const string GACHA_RESULT_ANIM_PATH = "Assets/Arts/UI_FX/GachaGet/GachaResult/Anim/";

	private List<GachaResult> data;

	private CellIconBag m_cellTransformOne;

	private SignalAsset m_clickSignalAsset;

	private SignalAsset m_stopSignalAsset;

	private readonly UnityEvent m_clickSignalEvent = new UnityEvent();

	private readonly UnityEvent m_stopSignalEvent = new UnityEvent();

	private List<AssetOperation> m_clipHandles = new List<AssetOperation>();

	private bool m_hasHidden;

	private double m_hiddenDirectorTime;

	private AudioSourceWrap wrap;

	private bool m_canGacha;

	private List<RewardItemInfo> extraRwds = new List<RewardItemInfo>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnShare = bind.GetComponent<RectTransform>("btn_share");
		m_cellTransformItem = bind.GetComponent<RectTransform>("cell_transformItem");
		m_director = bind.GetComponent<PlayableDirector>("director");
		m_receiver = bind.GetComponent<SignalReceiver>("receiver");
		m_goBtnRoot = bind.GetComponent<RectTransform>("go_btn_root");
		m_listResult = new LListBinderModuleWrap<CellGachaResultItem>("list_result", bind, this);
		m_goResult1 = new GameObjectBinderWrapBool("go_result1", bind);
		m_goResult10 = new GameObjectBinderWrapBool("go_result10", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_imgRarity = new LImageBinderWrap<string>("img_rarity", bind);
		m_listStar = new LListBinderModuleWrap<CellIconUnitStar>("list_star", bind, this);
		m_onclickBtnShare = new LButtonBinderWrap<UnityAction>("onclick_btnShare", bind);
		m_btnConfirm = new LButtonBinderWrap<UnityAction>("btn_confirm", bind);
		m_listExtraItems = new LListBinderModuleWrap<CellGachaExtraItem>("list_extraItems", bind, this);
		m_btnConfirmEnable = new LButtonBinderWrapBool("btn_confirm_enable", bind);
		m_goShareEnable = new LButtonBinderWrapBool("go_shareEnable", bind);
		m_groupBottomBtn = new GameObjectBinderWrapBool("groupBottomBtn", bind);
		m_goConfirm = new GameObjectBinderWrapBool("go_confirm", bind);
		m_confirm10Enabled = new LButtonBinderWrapBool("confirm10_enabled", bind);
		m_gacha10Enabled = new LButtonBinderWrapBool("gacha10_enabled", bind);
		m_btnConfirm10 = new LButtonBinderWrap<UnityAction>("btn_confirm10", bind);
		m_btnGacha10 = new LButtonBinderWrap<UnityAction>("btn_Gacha10", bind);
		m_imgGacha10 = new LImageBinderWrap<string>("img_gacha10", bind);
		m_goDiscount = new GameObjectBinderWrapBool("go_discount", bind);
		m_txtDiscount = new LTextMeshProUGUIBinderWrap<string>("txt_discount", bind);
		m_txtGacha10num = new LTextMeshProUGUIBinderWrap<string>("txt_gacha10num", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listResult.Dispose();
		m_listStar.Dispose();
		m_listExtraItems.Dispose();
	}

	public override void Created()
	{
		m_cellTransformOne = UIEntityRegistry.CreateAndAddEntity<CellIconBag, GameObject>(m_cellTransformItem.gameObject, this);
		m_listResult.SetOnAddAction(OnResultAdd);
		m_listExtraItems.SetOnAddAction(OnAddExtraItem);
		m_onclickBtnShare.Add = OnClickShare;
		m_clickSignalEvent.AddListener(OnEnableInteraction);
		m_stopSignalEvent.AddListener(OnPause);
		BindTimelineEvent();
		m_btnConfirm.Add = OnClickConfirm;
		m_btnConfirm10.Add = OnClickConfirm;
		m_btnGacha10.Add = OnClickGacha10;
		m_btnConfirmEnable.Value = false;
		m_goShareEnable.Value = false;
		m_confirm10Enabled.Value = false;
		m_gacha10Enabled.Value = false;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnConfirm.Remove = OnClickConfirm;
		m_btnConfirm10.Remove = OnClickConfirm;
		m_btnGacha10.Remove = OnClickGacha10;
		AzurWorld.IntegrateMgr.TopBarModule.SetLeftBgVisible(isShow: true);
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_hasHidden)
		{
			m_hasHidden = false;
			if (!(m_director == null) && !(m_director.duration <= 0.0) && !(m_hiddenDirectorTime >= m_director.duration))
			{
				m_director.time = m_hiddenDirectorTime;
				m_director.Play();
			}
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		if (m_director != null && m_director.state == PlayState.Playing)
		{
			m_hasHidden = true;
			m_hiddenDirectorTime = m_director.time;
		}
		else
		{
			m_hasHidden = false;
		}
		wrap.Stop();
		wrap.ManualFree();
	}

	public override void Destroy()
	{
		if (m_cellTransformOne != null)
		{
			UIEntityRegistry.ReleaseAndRemoveEntity(m_cellTransformOne);
		}
		ReleaseClipHandles();
		m_clickSignalEvent.RemoveListener(OnEnableInteraction);
		m_stopSignalEvent.RemoveListener(OnPause);
		if (m_receiver != null)
		{
			if (m_clickSignalAsset != null)
			{
				m_receiver.Remove(m_clickSignalAsset);
			}
			if (m_stopSignalAsset != null)
			{
				m_receiver.Remove(m_stopSignalAsset);
			}
		}
		base.Destroy();
	}

	private void BindTimelineEvent()
	{
		if (m_director == null || m_receiver == null || !(m_director.playableAsset is TimelineAsset timelineAsset))
		{
			return;
		}
		foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
		{
			if (!(outputTrack is SignalTrack))
			{
				continue;
			}
			foreach (SignalEmitter item in GetAllEmittersOnTrack(outputTrack as SignalTrack))
			{
				if (item.asset == null)
				{
					continue;
				}
				string text = item.name;
				if (!(text == "click"))
				{
					if (text == "stop")
					{
						m_stopSignalAsset = item.asset;
						AddSignalReaction(m_stopSignalAsset, m_stopSignalEvent);
					}
				}
				else
				{
					m_clickSignalAsset = item.asset;
					AddSignalReaction(m_clickSignalAsset, m_clickSignalEvent);
				}
			}
		}
	}

	private void AddSignalReaction(SignalAsset signalAsset, UnityEvent reaction)
	{
		if (m_receiver.GetReaction(signalAsset) == null)
		{
			m_receiver.AddReaction(signalAsset, reaction);
		}
	}

	private List<SignalEmitter> GetAllEmittersOnTrack(SignalTrack track)
	{
		List<SignalEmitter> list = new List<SignalEmitter>();
		foreach (IMarker marker in track.GetMarkers())
		{
			if (marker is SignalEmitter item)
			{
				list.Add(item);
			}
		}
		list.Sort((SignalEmitter a, SignalEmitter b) => a.time.CompareTo(b.time));
		return list;
	}

	private void ReleaseClipHandles()
	{
		for (int i = 0; i < m_clipHandles.Count; i++)
		{
			m_clipHandles.get_Item(i).Dispose();
		}
		m_clipHandles.Clear();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is PageGachaResultOptions pageGachaResultOptions)
		{
			mPoolId = pageGachaResultOptions.poolId;
			data = pageGachaResultOptions.gachas;
			if (pageGachaResultOptions.gachas.Count == 1)
			{
				SetOneGachaResult();
			}
			else if (pageGachaResultOptions.gachas.Count > 1)
			{
				SetTenGachaResult();
			}
			RefreshBottomButtons();
			UpdateResultResBar();
			UpdateGachaIcon();
			AzurWorld.IntegrateMgr.TopBarModule.SetLeftBgVisible(isShow: false);
		}
		m_director.Play();
		wrap = AudioManager.Play("Play_SFX_System_UI_Gacha_General_Reveal_Muilt");
	}

	private void RefreshBottomButtons()
	{
		m_canGacha = data != null && data.Count > 1 && AzurWorld.GachaMgr.CanGacha(mPoolId);
		m_groupBottomBtn.Value = m_canGacha;
		m_goConfirm.Value = !m_canGacha;
		m_confirm10Enabled.Value = false;
		m_gacha10Enabled.Value = false;
	}

	private void UpdateResultResBar()
	{
		if (data == null || data.Count <= 1)
		{
			return;
		}
		TDGacha value = TDBaseTable<TDGachaTable, TDGacha, int>.GetData(mPoolId);
		if (!(value == null))
		{
			TDGachaType tDGachaType = TDBaseTable<TDGachaTypeTable, TDGachaType, int>.GetData(value.gachaType);
			if (tDGachaType.resourceBar != null && tDGachaType.resourceBar.Count != 0)
			{
				AzurWorld.IntegrateMgr.TopBarModule.SetResourcesByResList(tDGachaType.resourceBar.get_Item(0));
			}
		}
	}

	public void OnRefreshTopBar()
	{
		UpdateResultResBar();
	}

	private void UpdateGachaIcon()
	{
		TDGacha value = TDBaseTable<TDGachaTable, TDGacha, int>.GetData(mPoolId);
		if (value == null)
		{
			m_imgGacha10.Value = string.Empty;
			m_goDiscount.Value = false;
			m_txtDiscount.Value = string.Empty;
			m_txtGacha10num.Value = "10";
			return;
		}
		m_txtGacha10num.Value = ((value.tenPullDiscount != 0) ? ((int)(10f * ((float)value.tenPullDiscount / 10f))) : 10).ToString();
		m_goDiscount.Value = value.tenPullDiscount != 0;
		m_txtDiscount.Value = "-" + (float)(10 - value.tenPullDiscount) / 10f * 100f + "%";
		TDGachaType value2 = TDBaseTable<TDGachaTypeTable, TDGachaType, int>.GetData(value.gachaType);
		if (value2 == null)
		{
			m_imgGacha10.Value = string.Empty;
			return;
		}
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(3, value2.costItem);
		m_imgGacha10.Value = ((itemConfig != null) ? itemConfig.icon : string.Empty);
	}

	private void SetOneGachaResult()
	{
		extraRwds.Clear();
		m_goResult1.Value = true;
		m_goResult10.Value = false;
		RewardItemInfo mainItem = data.get_Item(0).mainItem;
		RewardItemInfo transformItem = data.get_Item(0).transformItem;
		if (transformItem != null)
		{
			extraRwds.Add(transformItem);
		}
		if (data.get_Item(0).extraItems != null)
		{
			extraRwds.AddRange(data.get_Item(0).extraItems);
		}
		HashSet<int> gradeUpItemIds = null;
		if (mainItem.itemType == 1)
		{
			TDHero value = TDBaseTable<TDHeroTable, TDHero, int>.GetData((int)mainItem.itemId);
			if (value != null && value.gradeUpItem != null)
			{
				gradeUpItemIds = new HashSet<int>();
				foreach (List<int> item in value.gradeUpItem)
				{
					if (item != null && item.Count > 0)
					{
						gradeUpItemIds.Add(item.get_Item(0));
					}
				}
			}
		}
		if (gradeUpItemIds != null)
		{
			extraRwds.RemoveAll((RewardItemInfo x) => gradeUpItemIds.Contains((int)x.itemId));
		}
		LangString langString = null;
		int num = 0;
		switch (mainItem.itemType)
		{
		case 1u:
		{
			TDHero tDHero = TDBaseTable<TDHeroTable, TDHero, int>.GetData((int)mainItem.itemId);
			langString = tDHero.name;
			num = tDHero.rarity;
			break;
		}
		case 9u:
		{
			TDSoulessence tDSoulessence = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData((int)mainItem.itemId);
			langString = tDSoulessence.name;
			num = tDSoulessence.rarity;
			break;
		}
		}
		if (langString != null)
		{
			m_txtName.Value = langString.value;
		}
		m_imgRarity.Value = "PageSoulEssence/tex_herosoulessence_zk_icon_" + num;
		m_listStar.Count = num + 1;
		m_cellTransformOne.gameObject.SetActive(value: false);
		m_listExtraItems.Count = extraRwds.Count;
	}

	private void SetTenGachaResult()
	{
		m_goResult1.Value = false;
		m_goResult10.Value = true;
		m_listResult.Count = data.Count;
		extraRwds.Clear();
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < data.Count; i++)
		{
			RewardItemInfo mainItem = data.get_Item(i).mainItem;
			if (mainItem.itemType != 1)
			{
				continue;
			}
			TDHero value = TDBaseTable<TDHeroTable, TDHero, int>.GetData((int)mainItem.itemId);
			if (!(value != null) || value.gradeUpItem == null)
			{
				continue;
			}
			foreach (List<int> item in value.gradeUpItem)
			{
				if (item != null && item.Count > 0)
				{
					hashSet.Add(item.get_Item(0));
				}
			}
		}
		for (int j = 0; j < data.Count; j++)
		{
			RewardItemInfo transformItem = data.get_Item(j).transformItem;
			if (transformItem != null && !hashSet.Contains((int)transformItem.itemId))
			{
				RewardItemInfo rewardItemInfo = extraRwds.Find((RewardItemInfo x) => x.itemId == transformItem.itemId);
				if (rewardItemInfo != null)
				{
					rewardItemInfo.itemNum += transformItem.itemNum;
				}
				else
				{
					extraRwds.Add(transformItem);
				}
			}
			List<RewardItemInfo> extra = data.get_Item(j).extraItems;
			if (extra == null)
			{
				continue;
			}
			int j2;
			for (j2 = 0; j2 < extra.Count; j2++)
			{
				if (!hashSet.Contains((int)extra.get_Item(j2).itemId))
				{
					RewardItemInfo rewardItemInfo2 = extraRwds.Find((RewardItemInfo x) => x.itemId == extra.get_Item(j2).itemId);
					if (rewardItemInfo2 != null)
					{
						rewardItemInfo2.itemNum += extra.get_Item(j2).itemNum;
					}
					else
					{
						extraRwds.Add(extra.get_Item(j2));
					}
				}
			}
		}
		SetTimelineState();
		m_listExtraItems.Count = extraRwds.Count;
	}

	private void SetIconBagDataContent(CellIconBag cellIconBag, RewardItemInfo data)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("itemNum", data.itemNum);
		cellIconBag.scriptObject.DoAction("setDataContent", (int)data.itemType, 0, (int)data.itemId, luaTable);
	}

	private void OnResultAdd(GameObject obj, int index, bool isAnimation, CellGachaResultItem gachaResultItem)
	{
		gachaResultItem.SetData(data.get_Item(index));
	}

	private void OnAddExtraItem(GameObject obj, int index, bool isAnimation, CellGachaExtraItem cell)
	{
		RewardItemInfo rewardItemInfo = extraRwds.get_Item(index);
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig((int)rewardItemInfo.itemType, (int)rewardItemInfo.itemId);
		cell.SetData((itemConfig != null) ? itemConfig.icon : "", rewardItemInfo.itemNum.ToString());
	}

	public void OnUpdate(float time)
	{
	}

	private void OnAddCellIconBag(GameObject obj, int index, bool isAnimation, CellIconBag cellIconBag)
	{
		RewardItemInfo rewardItemInfo = extraRwds.get_Item(index);
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("itemNum", rewardItemInfo.itemNum);
		cellIconBag.scriptObject.DoAction("setDataContent", (int)rewardItemInfo.itemType, 0, (int)rewardItemInfo.itemId, luaTable);
	}

	private void SetTimelineState()
	{
		ReleaseClipHandles();
		if (m_director == null || data == null || !(m_director.playableAsset is TimelineAsset timelineAsset))
		{
			return;
		}
		Dictionary<int, AnimationClip> dictionary = new Dictionary<int, AnimationClip>();
		foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
		{
			if (!int.TryParse(outputTrack.name, out var result))
			{
				continue;
			}
			int num = result - 1;
			if (num < 0 || num >= data.Count)
			{
				continue;
			}
			int gachaItemRarity = GetGachaItemRarity(data.get_Item(num));
			if (!dictionary.TryGetValue(gachaItemRarity, out var value))
			{
				string gachaResultAnimClipName = GetGachaResultAnimClipName(gachaItemRarity);
				string address = "Assets/Arts/UI_FX/GachaGet/GachaResult/Anim/" + gachaResultAnimClipName + ".anim";
				AssetOperation item = AssetManager.Instance.LoadAssetSync<AnimationClip>(address, EAssetOperationModule.UI);
				m_clipHandles.Add(item);
				value = (item.Success ? item.GetAsset<AnimationClip>() : null);
				dictionary.set_Item(gachaItemRarity, value);
			}
			foreach (TimelineClip clip in outputTrack.GetClips())
			{
				if ((clip.displayName == "in" || clip.displayName == "show") && clip.asset is AnimationPlayableAsset animationPlayableAsset)
				{
					animationPlayableAsset.clip = value;
				}
			}
		}
		m_director.RebuildGraph();
	}

	private void OnEnableInteraction()
	{
		m_btnConfirmEnable.Value = true;
		m_goShareEnable.Value = true;
		m_confirm10Enabled.Value = m_canGacha;
		m_gacha10Enabled.Value = m_canGacha;
	}

	private void OnPause()
	{
		m_director.Pause();
	}

	private int GetGachaItemRarity(GachaResult gachaResult)
	{
		switch (gachaResult.mainItem.itemType)
		{
		case 1u:
		{
			TDHero value2 = TDBaseTable<TDHeroTable, TDHero, int>.GetData((int)gachaResult.mainItem.itemId);
			if (!(value2 != null))
			{
				return 0;
			}
			return value2.rarity;
		}
		case 9u:
		{
			TDSoulessence value = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData((int)gachaResult.mainItem.itemId);
			if (!(value != null))
			{
				return 0;
			}
			return value.rarity;
		}
		default:
			return 0;
		}
	}

	private string GetGachaResultAnimClipName(int rarity)
	{
		return rarity switch
		{
			4 => "anim_gacharesult_item_glod_show", 
			3 => "anim_gacharesult_item_purple_show", 
			_ => "anim_gacharesult_item_blue_show", 
		};
	}

	private void OnClickShare()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(isShow: false);
		GachaUtil.CaptureAndOpenPhotoPreviewForGacha(mPoolId, (int)math.ceil(rectTransform.rect.width), (int)math.ceil(rectTransform.rect.height), new List<GameObject> { m_btnShare.gameObject, m_goBtnRoot.gameObject }, () =>
		{
			AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(isShow: true);
		});
	}

	private void OnClickConfirm()
	{
		UIManager.Close("pageGachaResult");
	}

	private void OnClickGacha10()
	{
		if (m_canGacha)
		{
			if (!AzurWorld.GachaMgr.CanGacha(mPoolId))
			{
				RefreshBottomButtons();
				return;
			}
			int poolId = mPoolId;
			AzurWorld.GachaMgr.Gacha(poolId, 10);
		}
	}

	public void OnEsc()
	{
		if (m_btnConfirmEnable.Value)
		{
			OnClickConfirm();
		}
	}
}

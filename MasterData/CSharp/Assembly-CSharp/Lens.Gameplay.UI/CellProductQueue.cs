using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellProductQueue : UIModule
{
	public sealed class ProductQueueCellData
	{
		public bool IsFastQueue;

		public bool IsUnlock;

		public int UnlockLevel;

		public bool IsEmpty;

		public uint BuildingGuid;

		public int Index;

		public FastProductData FastData;

		public HomeBuildProductData HomeBuildProductData;
	}

	protected const string TAB_MODE = "tab_mode";

	protected const string IMG_PRODUCT = "img_product";

	protected const string TXT_TIME = "txt_time";

	protected const string ON_CLICK_DELETE = "onClick_delete";

	protected const string ON_CLICK_REWARD = "onClick_reward";

	protected const string ON_CLICK_ICON = "onClick_icon";

	protected const string TOGGLE_FINISH = "toggle_finish";

	protected const string TOGGLE_IS_EATING = "toggle_isEating";

	protected const string TXT_FINISH_NUM = "txt_finishNum";

	protected const string TXT_TOTAL_NUM = "txt_totalNum";

	protected const string ACTIVE_TIME_IMG = "active_timeImg";

	protected const string IMG_ICON_FILTER = "img_iconFilter";

	protected const string ACTIVE_PAUSE = "active_pause";

	protected const string COLOR_TIME = "color_time";

	protected const string IMG_ICON_GET_ICON = "img_icon_getIcon";

	protected const string IMG_ICON_FILTER_GET_ICON = "img_iconFilter_getIcon";

	protected const string FINISH_FX = "finish_FX";

	protected const string GET_FX = "get_FX";

	protected const string ACTIVE_SATIETY_PAUSE = "active_satietyPause";

	protected const string ACTIVE_TIME = "active_time";

	protected const string FILL_PROGRESS = "fill_progress";

	protected const string IMG_RARITYEP = "img_rarityep";

	protected const string IMG_RARITYEP_GET_ICON = "img_rarityep_getIcon";

	protected const string ON_CLICK_SELECT = "onClick_select";

	protected const string ON_SELECTED_BTN = "onSelected_btn";

	protected LTabGroupBinderWrapInt m_tabMode;

	protected LImageBinderWrap<string> m_imgProduct;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected LButtonBinderWrap<UnityAction> m_onClickDelete;

	protected LButtonBinderWrap<UnityAction> m_onClickReward;

	protected LButtonBinderWrap<UnityAction> m_onClickIcon;

	protected LToggleBinderWrapBool m_toggleFinish;

	protected LToggleBinderWrapBool m_toggleIsEating;

	protected LTextMeshProUGUIBinderWrap<string> m_txtFinishNum;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTotalNum;

	protected GameObjectBinderWrapBool m_activeTimeImg;

	protected LImageBinderWrap<string> m_imgIconFilter;

	protected GameObjectBinderWrapBool m_activePause;

	protected LTextMeshProUGUIBinderWrapColor m_colorTime;

	protected LImageBinderWrap<string> m_imgIconGetIcon;

	protected LImageBinderWrap<string> m_imgIconFilterGetIcon;

	protected GameObjectBinderWrapBool m_finishFx;

	protected GameObjectBinderWrapBool m_getFx;

	protected GameObjectBinderWrapBool m_activeSatietyPause;

	protected GameObjectBinderWrapBool m_activeTime;

	protected LImageBinderWrapFloat m_fillProgress;

	protected LImageBinderWrap<string> m_imgRarityep;

	protected LImageBinderWrap<string> m_imgRarityepGetIcon;

	protected LButtonBinderWrap<UnityAction> m_onClickSelect;

	protected LButtonBinderWrap<UnityAction> m_onBtnSelected;

	protected const string ANIMATION_NORMAL_ON = "animation_normal_on";

	protected const string ANIMATION_NONE_ON = "animation_none_on";

	protected const string ANIMATION_LOCK_ON = "animation_lock_on";

	protected const string ANIMATION_TAB1_NORMAL = "animation_tab1_normal";

	protected const string RECT_BTN = "rect_btn";

	protected Animation m_animationNormalOn;

	protected Animation m_animationNoneOn;

	protected Animation m_animationLockOn;

	protected Animation m_animationTab1Normal;

	protected RectTransform m_rectBtn;

	private Dictionary<ProductQueueCellMode, Animation> CellMode2Animation;

	private const string QualityPath = "Assets/ResourcesAssets/UI/Atlas/CommonItem/tex_common_bg_quality_dark_0{0}.png";

	private const string AnimProductQueueNormalIn = "anim_product_queue_normal_in";

	private const string AnimProductQueueComplete = "anim_product_queue_complete";

	private const string AnimProductQueueGet = "anim_product_queue_get";

	private const string SoundQuickProductComplete = "Play_System_QuickProduct_Complete";

	private ProductQueueCellData m_cellData;

	private FastProductData m_fastProductData;

	private HomeBuildProductData m_homeBuildProductData;

	private uint m_buildingGuid;

	private bool m_isFastQueue;

	private ProductQueueCellMode m_currentMode;

	private bool m_hasSetNormalProductQueue;

	private bool m_hasSetFastProductQueue;

	private bool m_isFinish;

	private bool m_isClose;

	private int m_tabModeValue = -1;

	private int m_refreshTimerId;

	private int m_setNormalProductQueueTaskTimerId;

	private int m_setFastProductQueueTaskTimerId;

	private int m_setNormalProductQueueTaskCount;

	private int m_setFastProductQueueTaskCount;

	public Action<CellProductQueue> OnDelete;

	public Action<CellProductQueue> OnReward;

	public Action<CellProductQueue> OnSelect;

	public Action<CellProductQueue> OnFinish;

	public Action<CellProductQueue> OnEmpty;

	public Action<CellProductQueue> OnNavigationSelect;

	public Func<List<CellProductQueue>> GetCellProductQueueList;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animationNormalOn = bind.GetComponent<Animation>("animation_normal_on");
		m_animationNoneOn = bind.GetComponent<Animation>("animation_none_on");
		m_animationLockOn = bind.GetComponent<Animation>("animation_lock_on");
		m_animationTab1Normal = bind.GetComponent<Animation>("animation_tab1_normal");
		m_rectBtn = bind.GetComponent<RectTransform>("rect_btn");
		m_tabMode = new LTabGroupBinderWrapInt("tab_mode", bind);
		m_imgProduct = new LImageBinderWrap<string>("img_product", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_onClickDelete = new LButtonBinderWrap<UnityAction>("onClick_delete", bind);
		m_onClickReward = new LButtonBinderWrap<UnityAction>("onClick_reward", bind);
		m_onClickIcon = new LButtonBinderWrap<UnityAction>("onClick_icon", bind);
		m_toggleFinish = new LToggleBinderWrapBool("toggle_finish", bind);
		m_toggleIsEating = new LToggleBinderWrapBool("toggle_isEating", bind);
		m_txtFinishNum = new LTextMeshProUGUIBinderWrap<string>("txt_finishNum", bind);
		m_txtTotalNum = new LTextMeshProUGUIBinderWrap<string>("txt_totalNum", bind);
		m_activeTimeImg = new GameObjectBinderWrapBool("active_timeImg", bind);
		m_imgIconFilter = new LImageBinderWrap<string>("img_iconFilter", bind);
		m_activePause = new GameObjectBinderWrapBool("active_pause", bind);
		m_colorTime = new LTextMeshProUGUIBinderWrapColor("color_time", bind);
		m_imgIconGetIcon = new LImageBinderWrap<string>("img_icon_getIcon", bind);
		m_imgIconFilterGetIcon = new LImageBinderWrap<string>("img_iconFilter_getIcon", bind);
		m_finishFx = new GameObjectBinderWrapBool("finish_FX", bind);
		m_getFx = new GameObjectBinderWrapBool("get_FX", bind);
		m_activeSatietyPause = new GameObjectBinderWrapBool("active_satietyPause", bind);
		m_activeTime = new GameObjectBinderWrapBool("active_time", bind);
		m_fillProgress = new LImageBinderWrapFloat("fill_progress", bind);
		m_imgRarityep = new LImageBinderWrap<string>("img_rarityep", bind);
		m_imgRarityepGetIcon = new LImageBinderWrap<string>("img_rarityep_getIcon", bind);
		m_onClickSelect = new LButtonBinderWrap<UnityAction>("onClick_select", bind);
		m_onBtnSelected = new LButtonBinderWrap<UnityAction>("onSelected_btn", bind);
	}

	public override void Created()
	{
		CellMode2Animation = new Dictionary<ProductQueueCellMode, Animation>();
		CellMode2Animation.set_Item(ProductQueueCellMode.NORMAL, m_animationNormalOn);
		CellMode2Animation.set_Item(ProductQueueCellMode.NONE, m_animationNoneOn);
		CellMode2Animation.set_Item(ProductQueueCellMode.LOCK, m_animationLockOn);
		m_onClickDelete.Add = OnClickDelete;
		m_onClickReward.Add = OnClickReward;
		m_onClickIcon.Add = OnClickIcon;
		m_onClickSelect.Add = OnClickSelect;
		m_onBtnSelected.Add = OnBtnSelected;
		m_activeTimeImg.Value = false;
		m_txtTime.Value = "";
		m_txtFinishNum.Value = "";
		m_txtTotalNum.Value = "";
		m_fillProgress.Value = 0f;
		m_toggleIsEating.Value = false;
		m_activePause.Value = false;
		m_toggleFinish.Value = false;
		m_imgIconGetIcon.Value = "";
		m_imgIconFilterGetIcon.Value = "";
		m_finishFx.Value = false;
		m_getFx.Value = false;
		m_activeTime.Value = true;
		m_activeSatietyPause.Value = false;
	}

	public override void OnOpen()
	{
		RefreshCell();
		m_setNormalProductQueueTaskCount = 0;
		m_setFastProductQueueTaskCount = 0;
		m_setNormalProductQueueTaskTimerId = TimerMgr.instance.Repeat((float _) =>
		{
			if (m_setNormalProductQueueTaskCount != 0 && !CheckIsPlayingAnyAnimationOfNormalProduct())
			{
				SetNormalProductQueue();
			}
		}, 0.01f);
		m_setFastProductQueueTaskTimerId = TimerMgr.instance.Repeat((float _) =>
		{
			if (m_setFastProductQueueTaskCount != 0 && !CheckIsPlayingAnyAnimationOfFastProduct())
			{
				SetFastProductQueue();
			}
		}, 0.01f);
	}

	public override void OnShow()
	{
		RefreshOnShow();
	}

	public override void OnClose()
	{
		StopAllTimers();
		OnDelete = null;
		OnReward = null;
		OnSelect = null;
		OnFinish = null;
		OnEmpty = null;
		OnNavigationSelect = null;
		GetCellProductQueueList = null;
	}

	public void SetData(ProductQueueCellData data)
	{
		m_cellData = data;
		m_isFastQueue = data.IsFastQueue;
		RefreshCell();
	}

	public void RefreshCell()
	{
		if (m_cellData == null)
		{
			return;
		}
		if (m_isFastQueue)
		{
			if (CheckIsPlayingAnimProductQueueCompleteOfNormalProduct() && m_cellData.IsEmpty)
			{
				m_setFastProductQueueTaskCount = 1;
			}
			else
			{
				SetFastProductQueue();
			}
		}
		else if (CheckIsCellProductQueueListPlayingAnyAnimationOfNormalProduct())
		{
			m_setNormalProductQueueTaskCount = 1;
		}
		else
		{
			SetNormalProductQueue();
		}
	}

	public void RefreshOnShow()
	{
	}

	public void StopAllTimers()
	{
		TimerMgr.instance.Stop(m_refreshTimerId);
		TimerMgr.instance.Stop(m_setNormalProductQueueTaskTimerId);
		TimerMgr.instance.Stop(m_setFastProductQueueTaskTimerId);
		m_refreshTimerId = 0;
		m_setNormalProductQueueTaskTimerId = 0;
		m_setFastProductQueueTaskTimerId = 0;
	}

	public HomeBuildProductData GetHomeBuildProductData()
	{
		return m_homeBuildProductData;
	}

	public bool CheckIsPlayingAnyAnimation()
	{
		return CheckIsPlayingAnyAnimationOfNormalProduct();
	}

	public void SetTabMode(ProductQueueCellMode mode)
	{
		int tabModeValue = m_tabModeValue;
		m_currentMode = mode;
		m_tabModeValue = (int)mode;
		m_tabMode.Value = (int)mode;
		if (tabModeValue <= 0 || tabModeValue == (int)mode)
		{
			return;
		}
		if (CellMode2Animation.TryGetValue(mode, out var value))
		{
			if (value.isPlaying)
			{
				value.Stop();
			}
			value.Play("anim_product_queue_normal_in");
		}
		if (tabModeValue == 1 && tabModeValue != (int)mode)
		{
			OnEmpty?.Invoke(this);
		}
	}

	public void PlayTabModeAnim(ProductQueueCellMode mode)
	{
		if (CellMode2Animation.TryGetValue(mode, out var value))
		{
			if (value.isPlaying)
			{
				value.Stop();
			}
			value.Play("anim_product_queue_normal_in");
		}
	}

	public ProductQueueCellMode GetCurrentMode()
	{
		return m_currentMode;
	}

	public bool IsFinish()
	{
		return m_toggleFinish.Value;
	}

	private void OnClickDelete()
	{
		if (m_isFastQueue)
		{
			OnClickDeleteFastProduct();
		}
		else
		{
			OnClickDeleteNormalProduct();
		}
	}

	private void OnClickReward()
	{
		if (!m_isFastQueue)
		{
			OnReward?.Invoke(this);
		}
	}

	private void OnClickIcon()
	{
		if (!m_isFastQueue)
		{
			OnReward?.Invoke(this);
		}
	}

	private void OnClickSelect()
	{
		if (InputManager.IsEnableGamePad && m_currentMode == ProductQueueCellMode.NORMAL)
		{
			if (m_toggleFinish.Value)
			{
				OnClickReward();
			}
			else
			{
				OnClickDelete();
			}
		}
	}

	private void OnBtnSelected()
	{
		if (InputManager.IsEnableGamePad && m_currentMode == ProductQueueCellMode.NORMAL)
		{
			OnNavigationSelect?.Invoke(this);
		}
	}

	private void SetFastProductQueue()
	{
		TimerMgr.instance.Stop(m_refreshTimerId);
		if (bind == null || m_cellData == null)
		{
			return;
		}
		m_fastProductData = m_cellData.FastData;
		if (m_fastProductData == null)
		{
			SetTabMode(ProductQueueCellMode.NONE);
		}
		else
		{
			SetTabMode(ProductQueueCellMode.NORMAL);
			TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData((int)m_fastProductData.ProductId);
			if (data.id <= 0)
			{
				return;
			}
			List<RewardData> list = DataUtil.ParseRewardConfig(data.rewardId);
			if (list == null || list.Count <= 0)
			{
				return;
			}
			RewardData rewardData = list.get_Item(0);
			ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(rewardData.itemType, rewardData.itemId);
			m_imgProduct.Value = itemConfig.icon;
			m_imgIconGetIcon.Value = itemConfig.icon;
			string valueOrDefault = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(rewardData.itemId).filterIcon.GetValueOrDefault(0, "");
			m_imgIconFilter.Value = valueOrDefault;
			m_imgIconFilterGetIcon.Value = valueOrDefault;
			string value = $"Assets/ResourcesAssets/UI/Atlas/CommonItem/tex_common_bg_quality_dark_0{itemConfig.quality + 1}.png";
			m_imgRarityep.Value = value;
			m_imgRarityepGetIcon.Value = value;
			uint startTime = m_fastProductData.StartTime;
			uint finishTime = m_fastProductData.FinishTime;
			if (startTime != 0 && finishTime != 0)
			{
				m_refreshTimerId = TimerMgr.instance.Repeat((float _) =>
				{
					OnTimer();
				}, 0.5f);
				OnTimer();
			}
			else
			{
				m_txtTime.Value = TDWordsTable.GetValue("ui_cellFastProductQueue_01");
				m_colorTime.Value = new Color(1f, 1f, 1f, 0.5f);
				m_txtFinishNum.Value = "0";
				m_txtTotalNum.Value = $"/{m_fastProductData.TotalCount}";
			}
		}
		m_hasSetFastProductQueue = true;
		m_setFastProductQueueTaskCount = 0;
	}

	private void OnTimerFastProductQueue()
	{
		if (m_fastProductData == null)
		{
			return;
		}
		uint totalCount = m_fastProductData.TotalCount;
		uint num = 0u;
		uint startTime = m_fastProductData.StartTime;
		uint finishTime = m_fastProductData.FinishTime;
		if (startTime != 0 || finishTime != 0)
		{
			if (m_hasSetFastProductQueue && !m_isFinish && totalCount == 0)
			{
				PlayAnimProductQueueCompleteOfNormalProduct();
			}
			if (totalCount == 0)
			{
				m_isFinish = true;
				m_txtTime.Value = TDWordsTable.GetValue("notice_cellProductQueueNew_03");
				m_colorTime.Value = new Color(1f, 191f / 255f, 52f / 255f, 1f);
			}
			else
			{
				m_isFinish = false;
				m_colorTime.Value = new Color(1f, 1f, 1f, 1f);
			}
			double num2 = math.floor(TimeUtility.NowServer);
			uint num3 = finishTime;
			if (totalCount > 1)
			{
				num3 = finishTime + (finishTime - startTime) * (totalCount - 1);
			}
			int num4 = Math.Max(0, (int)((double)num3 - num2));
			m_txtTime.Value = ((num4 > 0) ? TimeUtility.LeftCountdownShow(num3, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD) : TimeUtility.SecondToString(num4, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD));
			m_txtFinishNum.Value = num.ToString();
			m_txtTotalNum.Value = $"/{totalCount}";
			m_fillProgress.Value = ((totalCount != 0) ? Mathf.Lerp(0f, 1f, (float)num / (float)totalCount) : 0f);
		}
	}

	private void OnClickDeleteFastProduct()
	{
		if (m_fastProductData != null)
		{
			HideFinishFX();
			m_isClose = true;
			uint productGuid = m_fastProductData.ProductGuid;
			LuaShitManager.GetTable("L_ProductStore").DoAction("req_CSProtoSimpleProductCancel", productGuid);
		}
	}

	private bool CheckIsPlayingAnimProductQueueCompleteOfNormalProduct()
	{
		if (m_animationTab1Normal != null && m_animationTab1Normal.isPlaying)
		{
			return true;
		}
		return false;
	}

	private bool CheckIsPlayingAnyAnimationOfFastProduct()
	{
		if (m_animationTab1Normal != null && m_animationTab1Normal.isPlaying)
		{
			return true;
		}
		if (CellMode2Animation.TryGetValue(m_currentMode, out var value) && value != null && value.isPlaying)
		{
			return true;
		}
		return false;
	}

	public void PlayAnimProductQueueCompleteOfFastProduct()
	{
		Animation animationTab1Normal = m_animationTab1Normal;
		if (!(m_animationTab1Normal == null))
		{
			if (m_animationTab1Normal.isPlaying)
			{
				animationTab1Normal.Stop();
			}
			if (!m_isClose)
			{
				animationTab1Normal.Play("anim_product_queue_complete");
				GameAudioManager.PlaySound("Play_System_QuickProduct_Complete");
			}
			m_isClose = false;
		}
	}

	public void HideFinishFX()
	{
		Animation animationTab1Normal = m_animationTab1Normal;
		if (!(animationTab1Normal == null))
		{
			if (animationTab1Normal.isPlaying)
			{
				animationTab1Normal.Stop();
			}
			m_finishFx.Value = false;
		}
	}

	private void SetNormalProductQueue()
	{
		TimerMgr.instance.Stop(m_refreshTimerId);
		bool isUnlock = m_cellData.IsUnlock;
		_ = m_cellData.UnlockLevel;
		HomeBuildProductData homeBuildProductData = m_cellData.HomeBuildProductData;
		bool isEmpty = m_cellData.IsEmpty;
		uint buildingGuid = m_cellData.BuildingGuid;
		m_homeBuildProductData = homeBuildProductData;
		m_buildingGuid = buildingGuid;
		int buildingType = HomeUtil.GetBuildingType(buildingGuid);
		if (!isUnlock)
		{
			SetTabMode(ProductQueueCellMode.LOCK);
		}
		else if (isEmpty)
		{
			SetTabMode(ProductQueueCellMode.NONE);
		}
		else
		{
			SetTabMode(ProductQueueCellMode.NORMAL);
			RefreshNormalProductIcon(buildingType);
			m_refreshTimerId = TimerMgr.instance.Repeat((float _) =>
			{
				OnTimer();
			}, 0.5f);
			OnTimer();
		}
		m_hasSetNormalProductQueue = true;
		m_setNormalProductQueueTaskCount = 0;
	}

	private void RefreshNormalProductIcon(int buildType)
	{
		if (m_homeBuildProductData == null)
		{
			return;
		}
		uint productId = m_homeBuildProductData.productId;
		if (buildType == 12)
		{
			TDPetEgg tpl = TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetData((int)StoreManager.GetStore<PetStore>().GetEggData(m_homeBuildProductData.specialGuid).configId);
			string eggImgIcon = TDPetEggTable.GetEggImgIcon(in tpl);
			m_imgIconFilter.Value = "";
			m_imgIconFilterGetIcon.Value = "";
			m_imgProduct.Value = eggImgIcon;
			m_imgIconGetIcon.Value = eggImgIcon;
			string value = $"Assets/ResourcesAssets/UI/Atlas/CommonItem/tex_common_bg_quality_dark_0{tpl.rarity + 1}.png";
			m_imgRarityep.Value = value;
			m_imgRarityepGetIcon.Value = value;
		}
		else if (HomeUtil.IsAccessoryProductBuild(m_buildingGuid))
		{
			string value2 = "";
			int num = 1;
			uint designatedItemId = m_homeBuildProductData.designatedItemId;
			if (designatedItemId != 0)
			{
				int itemType = 15;
				if (TDBaseTable<TDAccessoryCustomedTable, TDAccessoryCustomed, int>.GetData((int)designatedItemId) != null)
				{
					itemType = 33;
				}
				ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(itemType, (int)designatedItemId);
				value2 = itemConfig.icon ?? "";
				num = itemConfig.quality + 1;
			}
			else
			{
				int dungeonId = TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetData((int)productId).dungeonId;
				if (dungeonId > 0)
				{
					TDDungeonMaterial data = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(dungeonId);
					value2 = ((data.icon != null && data.icon.Length != 0) ? data.icon[0] : string.Empty);
				}
			}
			string value3 = $"Assets/ResourcesAssets/UI/Atlas/CommonItem/tex_common_bg_quality_dark_0{num}.png";
			m_imgIconFilter.Value = "";
			m_imgIconFilterGetIcon.Value = "";
			m_imgProduct.Value = value2;
			m_imgIconGetIcon.Value = value2;
			m_imgRarityep.Value = value3;
			m_imgRarityepGetIcon.Value = value3;
		}
		else
		{
			List<RewardData> list = DataUtil.ParseRewardConfig(TDBaseTable<TDProductsTable, TDProducts, int>.GetData((int)productId).rewardId);
			if (list != null && list.Count > 0)
			{
				RewardData rewardData = list.get_Item(0);
				ItemManager.ItemConfigData itemConfig2 = AzurWorld.ItemMgr.getItemConfig(rewardData.itemType, rewardData.itemId);
				string valueOrDefault = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(rewardData.itemId).filterIcon.GetValueOrDefault(0, "");
				m_imgIconFilter.Value = valueOrDefault;
				m_imgIconFilterGetIcon.Value = valueOrDefault;
				m_imgProduct.Value = itemConfig2.icon;
				m_imgIconGetIcon.Value = itemConfig2.icon;
				string value4 = $"Assets/ResourcesAssets/UI/Atlas/CommonItem/tex_common_bg_quality_dark_0{itemConfig2.quality + 1}.png";
				m_imgRarityep.Value = value4;
				m_imgRarityepGetIcon.Value = value4;
			}
		}
	}

	private void OnTimerNormalProductQueue()
	{
		if (m_buildingGuid != 0 && m_homeBuildProductData != null && !CheckIsPlayingAnimProductQueueGetOrCompleteOfNormalProduct())
		{
			double nowTime = math.floor(TimeUtility.NowServer);
			var (num, petIsEating) = GetProductState(m_buildingGuid, m_homeBuildProductData.guid);
			m_activePause.Value = false;
			bool isHatch = HomeUtil.GetBuildingType(m_buildingGuid) == 12;
			m_activeSatietyPause.Value = false;
			m_activeTime.Value = true;
			m_toggleIsEating.Value = false;
			m_colorTime.Value = new Color(1f, 1f, 1f, 1f);
			switch (num)
			{
			case 2:
				HandlePauseState(petIsEating);
				break;
			case 4:
				HandleFinishState(isHatch);
				break;
			case 1:
				m_activeTimeImg.Value = true;
				m_txtTime.Value = TDWordsTable.GetValue("ui_cellFastProductQueue_01");
				m_colorTime.Value = new Color(1f, 1f, 1f, 0.5f);
				break;
			default:
				HandleRunningState(nowTime);
				break;
			}
			uint finishCount = m_homeBuildProductData.finishCount;
			uint totalCount = m_homeBuildProductData.totalCount;
			uint num2 = finishCount + totalCount;
			if (m_hasSetNormalProductQueue && !m_toggleFinish.Value && totalCount == 0)
			{
				PlayAnimProductQueueCompleteOfNormalProduct();
			}
			if (m_hasSetNormalProductQueue && m_toggleFinish.Value && totalCount == 0)
			{
				PlayCompleteResetAnim();
			}
			bool value = m_toggleFinish.Value;
			m_toggleFinish.Value = totalCount == 0;
			m_txtFinishNum.Value = finishCount.ToString();
			m_txtTotalNum.Value = $"/{num2}";
			m_fillProgress.Value = ((num2 != 0) ? Mathf.Lerp(0f, 1f, (float)finishCount / (float)num2) : 0f);
			if (m_toggleFinish.Value && !value)
			{
				OnFinish?.Invoke(this);
			}
		}
	}

	private void HandlePauseState(bool petIsEating)
	{
		int index = m_cellData.Index;
		bool flag = index == 0;
		bool flag2 = false;
		if (flag)
		{
			flag2 = true;
		}
		else if (index > 1)
		{
			List<HomeBuildProductData> produceQueueForBuilding = GetProduceQueueForBuilding(m_buildingGuid);
			if (produceQueueForBuilding != null && index < produceQueueForBuilding.Count)
			{
				HomeBuildProductData homeBuildProductData = produceQueueForBuilding.get_Item(index - 1);
				if (homeBuildProductData != null && GetProductState(m_buildingGuid, homeBuildProductData.guid).state == 4)
				{
					flag2 = true;
				}
			}
		}
		if (!flag2)
		{
			m_activeTimeImg.Value = true;
			m_txtTime.Value = TDWordsTable.GetValue("ui_cellFastProductQueue_01");
			m_colorTime.Value = new Color(1f, 1f, 1f, 0.5f);
			return;
		}
		if (petIsEating)
		{
			m_activeTimeImg.Value = true;
			m_txtTime.Value = GameUtil.FillColor(TDWordsTable.GetValue("notice_cellProductQueueNew_01"), "#ffffff80");
		}
		else
		{
			m_activeTimeImg.Value = false;
			m_activeSatietyPause.Value = true;
			m_activeTime.Value = false;
		}
		m_toggleIsEating.Value = petIsEating;
		m_activePause.Value = true;
	}

	private void HandleFinishState(bool isHatch)
	{
		m_activeTimeImg.Value = false;
		string key = (isHatch ? TDWordsTable.GetValue("notice_cellProductQueueNew_02") : TDWordsTable.GetValue("notice_cellProductQueueNew_03"));
		m_txtTime.Value = GameUtil.FillColor(key, "#ffbf35");
	}

	private void HandleRunningState(double nowTime)
	{
		int num = Math.Max(0, (int)((double)m_homeBuildProductData.totalFinishTime - nowTime));
		m_activeTimeImg.Value = num != 0;
		ref LTextMeshProUGUIBinderWrap<string> txtTime = ref m_txtTime;
		string value = (m_txtTime.Value = ((num > 0) ? TimeUtility.LeftCountdownShow(m_homeBuildProductData.totalFinishTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD) : TimeUtility.SecondToString(num, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD)));
		txtTime.Value = value;
	}

	private void OnClickDeleteNormalProduct()
	{
		if (m_homeBuildProductData != null)
		{
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			bool flag = HomeUtil.GetBuildingType(m_buildingGuid) == 12;
			if (!flag)
			{
				pageCommonTipParams.txtTitle = TDWordsTable.GetValue("ui_product_cancle");
			}
			pageCommonTipParams.txtContent = TDWordsTable.GetValue(flag ? "ui_modulePetHatchEggInfoNew_02" : "ui_product_cancle_tip");
			uint buildingGuid = m_buildingGuid;
			uint productGuid = m_homeBuildProductData.guid;
			pageCommonTipParams.confirmCallback = () =>
			{
				StoreManager.GetStore<HomeStore>().ProductModule.ReqCancelProduct(buildingGuid, productGuid, null);
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
	}

	private void PlayAnimProductQueueCompleteOfNormalProduct()
	{
		Animation animationTab1Normal = m_animationTab1Normal;
		if (!(animationTab1Normal == null))
		{
			if (animationTab1Normal.isPlaying)
			{
				animationTab1Normal.Stop();
			}
			animationTab1Normal.Play("anim_product_queue_complete");
			GameAudioManager.PlaySound("Play_System_QuickProduct_Complete");
		}
	}

	public void PlayAnimProductQueueGetOfNormalProduct()
	{
		Animation animationTab1Normal = m_animationTab1Normal;
		if (!(animationTab1Normal == null))
		{
			if (animationTab1Normal.isPlaying)
			{
				animationTab1Normal.Stop();
			}
			animationTab1Normal.Play("anim_product_queue_get");
		}
	}

	private void PlayCompleteResetAnim()
	{
		Animation animationTab1Normal = m_animationTab1Normal;
		if (!(animationTab1Normal == null) && !animationTab1Normal.isPlaying)
		{
			animationTab1Normal.Play("anim_product_queue_complete");
			AnimationState animationState = animationTab1Normal.get_Item("anim_product_queue_complete");
			if (animationState != null)
			{
				animationState.time = animationState.length;
				animationTab1Normal.Sample();
			}
		}
	}

	public bool CheckIsPlayingAnimProductQueueGetOrCompleteOfNormalProduct()
	{
		Animation animationTab1Normal = m_animationTab1Normal;
		if (animationTab1Normal != null && animationTab1Normal.isPlaying)
		{
			return true;
		}
		return false;
	}

	private bool CheckIsPlayingAnyAnimationOfNormalProduct()
	{
		if (bind == null)
		{
			return false;
		}
		if (m_animationTab1Normal != null && m_animationTab1Normal.isPlaying)
		{
			return true;
		}
		if (CellMode2Animation.TryGetValue(m_currentMode, out var value) && value != null && value.isPlaying)
		{
			return true;
		}
		return false;
	}

	private bool CheckIsCellProductQueueListPlayingAnyAnimationOfNormalProduct()
	{
		List<CellProductQueue> list = GetCellProductQueueList?.Invoke();
		if (list == null)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).CheckIsPlayingAnyAnimation())
			{
				return true;
			}
		}
		return false;
	}

	private void OnTimer()
	{
		if (m_isFastQueue)
		{
			OnTimerFastProductQueue();
		}
		else
		{
			OnTimerNormalProductQueue();
		}
	}

	private (int state, bool petIsEating) GetProductState(uint buildingGuid, uint productGuid)
	{
		bool petIsEating;
		return (state: (int)StoreManager.GetStore<HomeStore>().ProductModule.GetProductState(buildingGuid, productGuid, out petIsEating), petIsEating: petIsEating);
	}

	private List<HomeBuildProductData> GetProduceQueueForBuilding(uint buildingGuid)
	{
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(buildingGuid);
		if (buildData == null || buildData.products == null)
		{
			return null;
		}
		return buildData.products;
	}

	public bool IsNavigationSelected()
	{
		if (EventSystem.current != null)
		{
			return EventSystem.current.currentSelectedGameObject == m_rectBtn.gameObject;
		}
		return false;
	}
}

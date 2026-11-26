using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudHomeBuildProductComponent : HudSubBaseComponent
{
	public Animator animator;

	public LImage fill1;

	public LSlider fill2;

	public LImage itemIcon1;

	public LImage itemIcon2;

	public LImage itemFilterIcon;

	public LTextMeshProUGUI leftTimeText;

	public LTextMeshProUGUI produceNum;

	public GameObject finishFx;

	public GameObject doingNode;

	public GameObject zzzNode;

	public GameObject finishNode;

	public GameObject readyNode;

	private HudSysView m_hudSysView;

	private EntityHandle m_homeObjectEntity;

	private uint m_buildingGuid;

	private HomeBuildData m_homeBuildData;

	private int m_preProductId;

	private int m_curProductId;

	private bool currIsShow;

	private bool m_isFirstSetAnimator = true;

	private int m_UpdateTimerId;

	public override void Reset2Cache()
	{
		base.Reset2Cache();
		m_hudSysView = null;
		m_homeObjectEntity = null;
		m_buildingGuid = 0u;
		m_homeBuildData = null;
		currIsShow = false;
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.HomeBuildBlockBaseHomeBuildRefreshComplete, OnBaseHomeBuildRefresh);
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.ShowOrHideAllHomeBuildingHud, OnShowOrHideAllHomeBuildingHud);
		TimerMgr.instance.Stop(m_UpdateTimerId);
		m_UpdateTimerId = 0;
	}

	public override void Init(HudSysView view)
	{
		base.Init(view);
		m_hudSysView = view;
		m_homeObjectEntity = ((EntityToken)view.userToken).owner;
		if (m_homeObjectEntity == null)
		{
			SetVisible(isVisible: false);
			return;
		}
		m_buildingGuid = m_homeObjectEntity.GetEntity<HomeObjectEntity>().homeObjectData.buildGuid;
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.HomeBuildBlockBaseHomeBuildRefreshComplete, OnBaseHomeBuildRefresh);
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.ShowOrHideAllHomeBuildingHud, OnShowOrHideAllHomeBuildingHud);
		OnRefreshHomeBuild();
		TimerMgr.instance.Stop(m_UpdateTimerId);
		m_UpdateTimerId = TimerMgr.instance.Repeat((float d) =>
		{
			OnTimerUpdateOfInterval();
		}, 0.5f);
		OnTimerUpdateOfInterval();
	}

	private void OnShowOrHideAllHomeBuildingHud(EHomeEvents eHomeEvents, VarList varList)
	{
		bool visible = varList.GetBool(0);
		m_hudSysView?.SetVisible(visible, WorldHudDefine.EHudHideReason.HatchGetPet);
	}

	private void OnBaseHomeBuildRefresh(EHomeEvents id, VarList args)
	{
		List<uint> list = args?.GetObject(0) as List<uint>;
		if (m_buildingGuid != 0 && list.Contains(m_buildingGuid))
		{
			OnRefreshHomeBuild();
		}
	}

	private void OnRefreshHomeBuild()
	{
		m_homeBuildData = StoreManager.GetStore<HomeStore>().GetBuildData(m_buildingGuid);
		if (m_homeBuildData == null)
		{
			SetVisible(isVisible: false);
			return;
		}
		bool flag = m_homeBuildData.products.Count > 0 && ((double)m_homeBuildData.products.get_Item(0).startTime < TimeUtility.NowServer || m_homeBuildData.products.get_Item(0).finishCount != 0);
		SetVisible(flag);
		if (flag)
		{
			HomeBuildProductData homeBuildProductData = m_homeBuildData.products.get_Item(0);
			m_curProductId = (int)homeBuildProductData.productId;
			uint finishCount = homeBuildProductData.finishCount;
			uint totalCount = homeBuildProductData.totalCount;
			uint num = finishCount + totalCount;
			if (m_curProductId != m_preProductId || m_homeBuildData.GetBuildType() == WorldMapBuildType.WmbtHatch || m_homeBuildData.GetBuildType() == WorldMapBuildType.WmbtProOrnament)
			{
				RefreshProductIcon();
			}
			readyNode.TrySetActive(finishCount != 0 && m_homeBuildData.IsProducting());
			finishNode.TrySetActive(!m_homeBuildData.IsProducting());
			finishFx.TrySetActive(!m_homeBuildData.IsProducting());
			zzzNode.TrySetActive(m_homeBuildData.IsPausing());
			doingNode.TrySetActive(!m_homeBuildData.IsPausing() && !finishNode.activeSelf);
			float num2 = (float)finishCount / (float)num;
			fill1.fillAmount = num2;
			fill2.value = num2;
			produceNum.text = $"{finishCount.ToString()}/{num}";
			m_preProductId = m_curProductId;
		}
	}

	private void OnTimerUpdateOfInterval()
	{
		if (m_hudSysView.DataHandler.NeedHide)
		{
			return;
		}
		bool isInteractingBuild = AzurWorld.HomeMgr.InteractModule.GetIsInteractingBuild(m_buildingGuid);
		if (isInteractingBuild != animator.GetBool("selected") || m_isFirstSetAnimator)
		{
			animator.SetBool("selected", isInteractingBuild);
		}
		bool flag = Vector3.Distance(CameraManager.mainCamera.transform.position, transform.position) < 17f;
		if (flag != animator.GetBool("close") || m_isFirstSetAnimator)
		{
			animator.SetBool("close", flag);
		}
		m_isFirstSetAnimator = false;
		if (m_homeBuildData.products.Count == 0)
		{
			return;
		}
		HomeBuildProductData homeBuildProductData = m_homeBuildData.products.get_Item(0);
		if (m_homeBuildData.GetFirstQueueProductState() == HomeBuildProductState.PAUSE)
		{
			leftTimeText.SetLangString(TDWordsTable.GetData("residual_code_hudhomebuildproductcomponent_01").words);
		}
		else if (homeBuildProductData.totalCount != 0)
		{
			double num = homeBuildProductData.totalFinishTime;
			if (num - TimeUtility.NowServer > 0.0)
			{
				leftTimeText.text = TimeUtility.LeftCountdownShow(num, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
			}
			else
			{
				leftTimeText.SetLangString(TDWordsTable.GetData("residual_code_hudhomebuildproductcomponent_02").words);
			}
		}
		else
		{
			leftTimeText.SetLangString(TDWordsTable.GetData("residual_code_hudhomebuildproductcomponent_02").words);
		}
	}

	private void SetVisible(bool isVisible)
	{
		m_hudSysView?.SetVisible(isVisible);
		animator.SetBool("show", isVisible);
	}

	private void RefreshProductIcon()
	{
		string text = "";
		string path = "";
		if (m_homeBuildData.GetBuildType() == WorldMapBuildType.WmbtHatch)
		{
			uint specialGuid = m_homeBuildData.products.get_Item(0).specialGuid;
			TDPetEgg data = TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetData((int)StoreManager.GetStore<PetStore>().GetEggData(specialGuid).configId);
			text = ((data.eggImg.Length != 0) ? data.eggImg[0] : "UI/Atlas/Item/tex_icon_petegg_default.png");
		}
		else if (m_homeBuildData.IsNewProduceAccessoryBuild())
		{
			int productId = (int)m_homeBuildData.products.get_Item(0).productId;
			int designatedItemId = (int)m_homeBuildData.products.get_Item(0).designatedItemId;
			if (designatedItemId > 0)
			{
				int itemType = 15;
				if (TDBaseTable<TDAccessoryCustomedTable, TDAccessoryCustomed, int>.GetData(designatedItemId) != null)
				{
					itemType = 33;
				}
				text = RewardUtil.GetRewardIcon(new RewardData
				{
					itemType = itemType,
					itemId = designatedItemId
				});
			}
			else
			{
				text = TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetData(productId).GetDungeonMaterialIcon();
			}
		}
		else
		{
			RewardData rewardData = DataUtil.ParseRewardConfig(TDBaseTable<TDProductsTable, TDProducts, int>.GetData((int)m_homeBuildData.products.get_Item(0).productId).rewardId).get_Item(0);
			LuaTable luaTable = LuaShitManager.L_ItemTplManager.DoFunc<int, int, LuaTable>("getItemConfig", rewardData.itemType, rewardData.itemId);
			TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(rewardData.itemId);
			if (data2 != null)
			{
				path = ((data2.filterIcon != null && data2.filterIcon.Length != 0) ? data2.filterIcon[0] : "");
			}
			text = luaTable.Get<string, string>("icon");
		}
		itemIcon1.LoadSprite(text);
		itemIcon2.LoadSprite(text);
		itemFilterIcon.LoadSprite(path);
	}
}

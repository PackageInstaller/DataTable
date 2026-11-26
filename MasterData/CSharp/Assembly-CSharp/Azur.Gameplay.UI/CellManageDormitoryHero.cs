using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellManageDormitoryHero : UIModule
{
	private CellManageDormitoryHeroBaseData m_cellManageDormitoryHeroBaseData;

	private string m_heroIconImgPath;

	private string m_redDotKey;

	private LButton m_cellBtn;

	private RectTransform m_emptyRectTrans;

	private RectTransform m_contentRectTrans;

	private LImage m_heroIconImg;

	private RectTransform m_redDotRectTrans;

	public override void Created()
	{
		m_cellBtn = bind.GetComponent<LButton>("cellBtn");
		m_cellBtn.onClick.AddListener(OnClickCellBtn);
		m_emptyRectTrans = bind.GetComponent<RectTransform>("emptyRectTrans");
		m_contentRectTrans = bind.GetComponent<RectTransform>("contentRectTrans");
		m_heroIconImg = bind.GetComponent<LImage>("heroIconImg");
		m_redDotRectTrans = bind.GetComponent<RectTransform>("redDotRectTrans");
	}

	public override void OnClose()
	{
		UnRegisterRedDot();
		m_heroIconImg = null;
		m_contentRectTrans = null;
		m_emptyRectTrans = null;
		m_cellBtn.onClick.RemoveAllListeners();
		m_cellBtn = null;
		m_heroIconImgPath = null;
		m_cellManageDormitoryHeroBaseData = default;
	}

	private void OnClickCellBtn()
	{
		VarList varList = VarList.Get() < m_cellManageDormitoryHeroBaseData.BuildingGuid < m_cellManageDormitoryHeroBaseData.HomeDormIndex;
		EventAdapter<EPageHomeDromitoryManageEvent>.instance.Dispatch(EPageHomeDromitoryManageEvent.ClickCellManageDormitoryHero, varList);
	}

	private bool OnCheckHaveRoleDailyTopicDot(RedDotNode dotNode)
	{
		int roleId = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(m_cellManageDormitoryHeroBaseData.HeroGuid)?.configId ?? (-1);
		return StoreManager.GetStore<HomeDormStore>().HomeRoleDailyTopicData.IsHaveDailyTopicOfRole(roleId);
	}

	private void RegisterRedDot()
	{
		if (!string.IsNullOrEmpty(m_redDotKey))
		{
			AzurWorld.RedDotMgr.RegistRedDotWithPrefix(m_redDotKey, OnCheckHaveRoleDailyTopicDot, isRefresh: true);
			AzurWorld.RedDotMgr.BindRedDotRenderer(m_redDotKey, m_redDotRectTrans.gameObject);
		}
	}

	private void UnRegisterRedDot()
	{
		if (!string.IsNullOrEmpty(m_redDotKey))
		{
			AzurWorld.RedDotMgr.UnRegistRedDot(m_redDotKey);
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_redDotKey);
			m_redDotKey = "";
		}
	}

	public void RefreshData(CellManageDormitoryHeroBaseData cellManageDormitoryHeroBaseData)
	{
		UnRegisterRedDot();
		m_cellManageDormitoryHeroBaseData = cellManageDormitoryHeroBaseData;
		if (m_cellManageDormitoryHeroBaseData.HeroGuid == 0L)
		{
			m_heroIconImgPath = null;
			return;
		}
		m_redDotKey = $"HomeDorm_RoleDailyTopic_MgrRole{m_cellManageDormitoryHeroBaseData.HeroGuid}";
		RegisterRedDot();
		int heroConfigId = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(m_cellManageDormitoryHeroBaseData.HeroGuid)?.configId ?? (-1);
		TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(m_cellManageDormitoryHeroBaseData.HeroGuid, heroConfigId));
		if (data == null)
		{
			m_heroIconImgPath = null;
		}
		else
		{
			m_heroIconImgPath = data.avatarTexture[2];
		}
	}

	public void RefreshView()
	{
		m_emptyRectTrans.gameObject.SetActive(m_cellManageDormitoryHeroBaseData.HeroGuid == 0);
		m_contentRectTrans.gameObject.SetActive(m_cellManageDormitoryHeroBaseData.HeroGuid != 0);
		if (m_cellManageDormitoryHeroBaseData.HeroGuid != 0L)
		{
			m_heroIconImg.LoadSprite(m_heroIconImgPath);
		}
	}
}

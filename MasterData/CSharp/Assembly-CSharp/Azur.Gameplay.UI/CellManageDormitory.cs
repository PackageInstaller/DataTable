using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using ProximaWebSocketSharp;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellManageDormitory : UIModule
{
	private CellManageDormitoryBaseData m_cellManageDormitoryBaseData;

	private HomeBuildData m_homeBuildData;

	private int m_maxDormCharactorNum;

	private string m_dormitoryPixelImgPath;

	private RectTransform m_emptyRectTrans;

	private RectTransform m_contentRectTrans;

	private LImage m_dormitoryPixelImg;

	private LList m_cellManageDormitoryHeroList;

	private TableComponent<CellManageDormitoryHero> m_cellManageDormitoryHeroTableComponent;

	private LTextMeshProUGUI m_indexText;

	private LTextMeshProUGUI m_homeDormNameText;

	private RectTransform m_lineDescRectTrans;

	private RectTransform m_lineRightRectTrans;

	private RectTransform m_lineDownRectTrans;

	private RectTransform m_startRectTrans;

	private LButton m_cellBtn;

	public override void Created()
	{
		m_emptyRectTrans = bind.GetComponent<RectTransform>("emptyRectTrans");
		m_contentRectTrans = bind.GetComponent<RectTransform>("contentRectTrans");
		m_dormitoryPixelImg = bind.GetComponent<LImage>("dormitoryPixelImg");
		m_cellManageDormitoryHeroList = bind.GetComponent<LList>("cellManageDormitoryHeroList");
		LList cellManageDormitoryHeroList = m_cellManageDormitoryHeroList;
		cellManageDormitoryHeroList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(cellManageDormitoryHeroList.onAddHandler, new Action<GameObject, int, bool>(OnListAddCell));
		m_cellManageDormitoryHeroTableComponent = AddComponent<TableComponent<CellManageDormitoryHero>>();
		m_indexText = bind.GetComponent<LTextMeshProUGUI>("indexText");
		m_homeDormNameText = bind.GetComponent<LTextMeshProUGUI>("homeDormNameText");
		m_lineDescRectTrans = bind.GetComponent<RectTransform>("lineDescRectTrans");
		m_lineRightRectTrans = bind.GetComponent<RectTransform>("lineRightRectTrans");
		m_lineDownRectTrans = bind.GetComponent<RectTransform>("lineDownRectTrans");
		m_startRectTrans = bind.GetComponent<RectTransform>("starRectTrans");
		m_cellBtn = bind.GetComponent<LButton>("cellBtn");
		m_cellBtn.onClick.AddListener(OnClickCellBtn);
	}

	public override void OnClose()
	{
		m_cellBtn.onClick.RemoveAllListeners();
		m_cellBtn = null;
		m_startRectTrans = null;
		m_lineDownRectTrans = null;
		m_lineRightRectTrans = null;
		m_lineDescRectTrans = null;
		m_homeDormNameText = null;
		m_indexText = null;
		m_cellManageDormitoryHeroTableComponent?.Clear();
		m_cellManageDormitoryHeroTableComponent = null;
		if (m_cellManageDormitoryHeroList?.onAddHandler != null)
		{
			LList cellManageDormitoryHeroList = m_cellManageDormitoryHeroList;
			cellManageDormitoryHeroList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(cellManageDormitoryHeroList.onAddHandler, new Action<GameObject, int, bool>(OnListAddCell));
		}
		m_cellManageDormitoryHeroList = null;
		m_dormitoryPixelImg = null;
		m_contentRectTrans = null;
		m_emptyRectTrans = null;
		m_maxDormCharactorNum = 0;
		m_homeBuildData = null;
		m_cellManageDormitoryBaseData = default;
	}

	public void RefreshData(CellManageDormitoryBaseData cellManageDormitoryBaseData)
	{
		m_cellManageDormitoryBaseData = cellManageDormitoryBaseData;
		if (m_cellManageDormitoryBaseData.BuildingGuid != 0)
		{
			m_homeBuildData = StoreManager.GetStore<HomeStore>().GetBuildData(m_cellManageDormitoryBaseData.BuildingGuid);
			RefreshDynamicData();
		}
	}

	public void RefreshDynamicData()
	{
		if (m_cellManageDormitoryBaseData.BuildingGuid != 0 && m_homeBuildData != null)
		{
			TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)m_homeBuildData.buildId);
			int dormCharacterNum = data.dormCharacterNum;
			m_maxDormCharactorNum = ((dormCharacterNum <= 3) ? dormCharacterNum : 3);
			m_dormitoryPixelImgPath = ((data.dormPixelIconSmall.Length != 0) ? data.dormPixelIconSmall[0] : null);
		}
	}

	public void RefreshView()
	{
		m_emptyRectTrans.gameObject.SetActive(value: false);
		m_contentRectTrans.gameObject.SetActive(value: false);
		int num = m_cellManageDormitoryBaseData.Index / 3 + 1;
		int num2 = m_cellManageDormitoryBaseData.Index % 3;
		int num3 = m_cellManageDormitoryBaseData.CellTotalCount / 3;
		m_lineRightRectTrans.gameObject.SetActive(num2 != 2);
		m_lineDownRectTrans.gameObject.SetActive(num != num3);
		m_startRectTrans.gameObject.SetActive(num2 != 2 && num != num3);
		if (m_cellManageDormitoryBaseData.BuildingGuid == 0 || m_homeBuildData == null)
		{
			m_emptyRectTrans.gameObject.SetActive(m_cellManageDormitoryBaseData.Index < m_cellManageDormitoryBaseData.MaxCanBuildDormNum);
			return;
		}
		m_contentRectTrans.gameObject.SetActive(value: true);
		m_dormitoryPixelImg.LoadSprite(m_dormitoryPixelImgPath);
		m_cellManageDormitoryHeroList.totalCount = m_maxDormCharactorNum;
		m_cellManageDormitoryHeroList.ReloadData();
		int num4 = m_cellManageDormitoryBaseData.Index + 1;
		m_indexText.text = $"No.{num4}";
		string text = m_homeBuildData.GetHomeDormName();
		if (text.IsNullOrEmpty())
		{
			text = TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)m_homeBuildData.buildId).groupId).name.value;
		}
		m_homeDormNameText.text = text;
	}

	private void OnListAddCell(GameObject go, int index, bool isAnim)
	{
		uint num = (uint)(index + 1);
		CellManageDormitoryHero cellManageDormitoryHero = m_cellManageDormitoryHeroTableComponent.Spawn(go, index);
		ulong heroGuid = (m_homeBuildData.HomeDormIndex2HeroGuid.ContainsKey(num) ? m_homeBuildData.HomeDormIndex2HeroGuid.get_Item(num) : 0);
		cellManageDormitoryHero.RefreshData(new CellManageDormitoryHeroBaseData
		{
			HeroGuid = heroGuid,
			HomeDormIndex = (int)num,
			BuildingGuid = m_cellManageDormitoryBaseData.BuildingGuid
		});
		cellManageDormitoryHero.RefreshView();
	}

	private void OnClickCellBtn()
	{
		VarList varList = VarList.Get() < m_cellManageDormitoryBaseData.BuildingGuid < 1;
		EventAdapter<EPageHomeDromitoryManageEvent>.instance.Dispatch(EPageHomeDromitoryManageEvent.ClickCellManageDormitoryHero, varList);
	}
}

using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoChooseHeroItemUIController : UIControllerBase
{
	public Action<FaBaoChooseHeroItemUIController> EventOnItemUpdate;

	public Action<FaBaoChooseHeroItemUIController> EventOnClick;

	private int m_itemIndex;

	private FaBaoChooseHeroUIController.HeroUIData m_data;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectImg;

	[AutoBind("./PatternImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroBgImg;

	[AutoBind("./PatternImage/ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImg;

	[AutoBind("./LevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTxt;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	public int ItemIndex => m_itemIndex;

	public FaBaoChooseHeroUIController.HeroUIData Data => m_data;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GetComponent<PoolObject>().EventOnScrollCellIndex += ScrollCellIndex;
		SetButtonClickListener("m_itemBtn", OnItemBtnClick);
	}

	public override void Clear()
	{
		base.Clear();
		EventOnClick = null;
		EventOnItemUpdate = null;
		m_data = null;
	}

	public void Refresh(FaBaoChooseHeroUIController.HeroUIData p1)
	{
		m_data = p1;
		if (p1 != null)
		{
			m_selectImg.SetActiveSafely(p1.isSelect);
			m_heroBgImg.sprite = AssetUtility.GetSprite(UIUtility.GetItemFrame(p1.sActor._0024aGC()));
			m_heroImg.sprite = ((p1.m_heroCfg != null) ? AssetUtility.GetSprite(p1.m_heroCfg.GetCharacterCircleHeadIconPath(p1.sActor._0024JJC())) : null);
			m_levelTxt.text = p1.sActor._0024WgC().ToString();
			ActorSignCareerCtrl.SetInfo(p1.sActor, m_propertyDummy);
		}
	}

	private void ScrollCellIndex(int p1)
	{
		m_itemIndex = p1;
		if (EventOnItemUpdate != null)
		{
			EventOnItemUpdate(this);
		}
	}

	private void OnItemBtnClick(UIControllerBase p1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}
}

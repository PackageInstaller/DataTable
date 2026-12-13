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

	public void Refresh(FaBaoChooseHeroUIController.HeroUIData _1)
	{
		m_data = _1;
		if (_1 != null)
		{
			m_selectImg.SetActiveSafely(_1.isSelect);
			m_heroBgImg.sprite = AssetUtility.GetSprite(UIUtility.GetItemFrame(_1.sActor._0024EFC()));
			m_heroImg.sprite = ((_1.m_heroCfg != null) ? AssetUtility.GetSprite(_1.m_heroCfg.GetCharacterCircleHeadIconPath(_1.sActor._0024NIC())) : null);
			m_levelTxt.text = _1.sActor._0024bFC().ToString();
			ActorSignCareerCtrl.SetInfo(_1.sActor, m_propertyDummy);
		}
	}

	private void ScrollCellIndex(int _1)
	{
		m_itemIndex = _1;
		if (EventOnItemUpdate != null)
		{
			EventOnItemUpdate(this);
		}
	}

	private void OnItemBtnClick(UIControllerBase _1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}
}

using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FarmPlantTimeDisplayUIController : UIControllerBase
{
	private CommonItemIconUIController m_iconCtrl;

	private PlantInfo m_curSelectedPlantInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_backButton;

	[AutoBind("./RsualtGroupNew/DoneGroup/RecommendButtonBig", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_cancelButton;

	[AutoBind("./IconDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_iconDummy;

	[AutoBind("./Border/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_textNum;

	[AutoBind("./TitleGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_titleText;

	[AutoBind("./RsualtGroupNew/DoneGroup/Text_Time", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_remainTime;

	public event Action<int> EventOnGiveUpPlantSeed;

	private void Update()
	{
		if (m_curSelectedPlantInfo != null && !m_curSelectedPlantInfo.IsRipe(GameStaticVar.gamePlayer._0024NTd()))
		{
			Debug.Log("FarmPlantTimeDisplayUIController :: Update is ticking");
			TimeSpan timeSpan = m_curSelectedPlantInfo.GetRipenTime() - GameStaticVar.gamePlayer._0024NTd();
			m_remainTime.text = UIUtility.TimeSpanToStringHMS(timeSpan);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backButton.onClick.AddListener(() =>
		{
			Close();
			m_curSelectedPlantInfo = null;
		});
		m_cancelButton.onClick.AddListener(OnGiveUpPlantSeed);
		m_iconCtrl = CommonItemIconUIController.CreateItemIcon(m_iconDummy.transform, null, _1: false);
	}

	public void Show(GameObject _1, Camera _1, Transform _1)
	{
		UIUtility.UpdateTargetGoPosByReferenceGo(gameObject, _1, _1 as RectTransform, _1);
		m_state.SetToUIStateExtra("Show");
	}

	public void Close()
	{
		m_state.SetToUIStateExtra("Close");
	}

	public void UpdateView(PlantInfo _1)
	{
		if (_1 != null)
		{
			m_curSelectedPlantInfo = _1;
			ConfigDataHomeSeedInfo configDataHomeSeedInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(_1.SeedId);
			if (configDataHomeSeedInfo.Produce.Count == 0)
			{
				ItemInfo itemInfo = FarmUtility.FindFlowerFirstDropItem(configDataHomeSeedInfo.Produce2);
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId);
				m_iconCtrl.SetItemInfo(configDataItemInfo.ItemIcon, configDataItemInfo.Rarity, 0, _1: false);
				m_textNum.text = itemInfo.Count.ToString();
				m_titleText.text = ConfigDataUtils._0024MGb(configDataItemInfo.ItemNameStrKey);
			}
			else
			{
				ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataHomeSeedInfo.Produce.get_Item(0).ItemId);
				m_iconCtrl.SetItemInfo(configDataItemInfo2.ItemIcon, configDataItemInfo2.Rarity, 0, _1: false);
				List<ItemInfo> list = GameStaticVar.gamePlayer._0024bBe(_1.Index, _1.SeedId);
				m_textNum.text = list.get_Item(0).Count.ToString();
				m_titleText.text = ConfigDataUtils._0024MGb(configDataItemInfo2.ItemNameStrKey);
			}
		}
	}

	private void OnGiveUpPlantSeed()
	{
		if (m_curSelectedPlantInfo == null)
		{
			Debug.LogError("FarmPlnatTimeDisplayUIController :: no plant info has been selected");
		}
		else if (EventOnGiveUpPlantSeed != null)
		{
			EventOnGiveUpPlantSeed(m_curSelectedPlantInfo.Index);
		}
	}
}

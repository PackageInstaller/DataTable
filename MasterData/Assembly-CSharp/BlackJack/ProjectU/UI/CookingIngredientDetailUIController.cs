using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CookingIngredientDetailUIController : UIControllerBase
{
	private GameObjectPool<CookingGetPathItemUIController> m_getPathCtrlPool = new GameObjectPool<CookingGetPathItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_subState;

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_bgBlackButton;

	[AutoBind("./Detail/TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_titleText;

	[AutoBind("./Detail/GetGroup/Item/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_getGroupIconImage;

	[AutoBind("./Detail/GetGroup/Item/Num/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_possessCountText;

	[AutoBind("./Detail/GetGroup/ItemInfoGroup/ScrollRect/ViewPort/Content/Text1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_getItemDesc;

	[AutoBind("./Detail/NotacquiredGroup/Item/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_getGroupRarityBg;

	[AutoBind("./Detail/NotacquiredGroup/Item/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_notAcquiredGroupIconImage;

	[AutoBind("./Detail/NotacquiredGroup/ItemInfoGroup/ScrollRect/ViewPort/Content/Text1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_notAcquireditemDesc;

	[AutoBind("./Detail/NotacquiredGroup/MissionGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_gainWayParent;

	[AutoBind("./Detail/NotacquiredGroup/MissionGroup/ScrollView/Viewport/Content/Group1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_gainWayTemplate;

	[AutoBind("./Detail/GetGroup/Item/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_notAcquiredRarityBg;

	public event Action<GetPathData> EventOnGoToButtonClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_getPathCtrlPool.Setup(m_gainWayTemplate, m_gainWayParent);
		m_gainWayTemplate.SetActiveSafely(p2: false);
	}

	public UIProcess CreateUIProcess(string p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_state, p1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(ConfigDataItemInfo p1)
	{
		int num = GameStaticVar.gamePlayer._0024tud(p1.ItemType, p1.ID);
		if (num == 0)
		{
			m_subState.SetToUIStateExtra("Notacquired");
		}
		else
		{
			m_subState.SetToUIStateExtra("Get");
		}
		string itemFrame = UIUtility.GetItemFrame(p1.Rarity);
		m_titleText.text = ConfigDataUtils._0024Shb(p1.ItemNameStrKey);
		m_getGroupIconImage.sprite = AssetUtility.GetSprite(p1.ItemIcon);
		m_getGroupRarityBg.sprite = AssetUtility.GetSprite(itemFrame);
		m_notAcquiredGroupIconImage.sprite = AssetUtility.GetSprite(p1.ItemIcon);
		m_notAcquiredRarityBg.sprite = AssetUtility.GetSprite(itemFrame);
		m_getItemDesc.text = ConfigDataUtils._0024Shb(p1.ItemDescStrKey);
		m_notAcquireditemDesc.text = ConfigDataUtils._0024Shb(p1.ItemDescStrKey);
		m_possessCountText.text = num.ToString();
		GeneratePathList(p1);
	}

	private void GeneratePathList(ConfigDataItemInfo p1)
	{
		m_getPathCtrlPool.Deactive();
		foreach (GetPathData getPath in p1.GetPathList)
		{
			CookingGetPathItemUIController cookingGetPathItemUIController = m_getPathCtrlPool.Allocate(out var p2);
			cookingGetPathItemUIController.UpdateView(getPath);
			if (p2)
			{
				cookingGetPathItemUIController.EventOnJumpToAnotherFunction += OnJumpToAnothWindowCb;
			}
		}
	}

	private void OnJumpToAnothWindowCb(GetPathData p1)
	{
		if (EventOnGoToButtonClicked != null)
		{
			EventOnGoToButtonClicked(p1);
		}
	}
}

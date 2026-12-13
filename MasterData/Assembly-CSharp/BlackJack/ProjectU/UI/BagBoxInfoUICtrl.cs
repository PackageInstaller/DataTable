using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BagBoxInfoUICtrl : UIControllerBase
{
	private CommonItemIconUIController m_itemCtrl;

	private List<ItemInfo> m_itemInfos = new List<ItemInfo>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/TitleGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/Describes/Icon/Dummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy;

	[AutoBind("./Detail/Describes/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./Detail/Describes/ItemDescScrollView/Viewport/Content/Text01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_infoText;

	[AutoBind("./Detail/ContentRoot", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_contentRoot;

	[AutoBind("./Detail/ContentRoot/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObjectPool m_itemPool;

	[AutoBind("./Detail/ContentRoot/Viewport/Content/Item", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_itemPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Init(m_itemPrefab, OnItemInit);
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(ConfigDataItemInfo _1)
	{
		if (m_itemCtrl == null)
		{
			m_itemCtrl = UIUtility.AttachCommonItemIconCtrl(m_dummy.transform, false, false);
		}
		m_titleText.text = _1.ItemName;
		m_infoText.text = _1.ItemDesc;
		m_numText.text = GameStaticVar.gamePlayer._0024Qtd(_1.ID, _1.ItemType).ToString();
		m_itemCtrl.SetItemInfo(_1);
		m_itemPool.ReleaseAll(_1: true);
		if (_1.BoxInfo > 0)
		{
			m_itemInfos.Clear();
			switch (_1.FunType)
			{
			case ItemFunType.ItemFunType_TreasureBox:
				UIUtility.AddItemInfoToListByDropGroup(_1.FunParams.GetValueSafely(0, 0), m_itemInfos);
				break;
			case ItemFunType.ItemFunType_SelfTreasureBox:
			{
				ConfigDataTreasureBoxItemInfo configDataTreasureBoxItemInfo = ConfigDataLoader.Instance.GetConfigDataTreasureBoxItemInfo(_1.FunParams.GetValueSafely(0, 0));
				if (configDataTreasureBoxItemInfo != null)
				{
					m_itemInfos.AddRange(configDataTreasureBoxItemInfo.Items);
				}
				break;
			}
			}
			foreach (ItemInfo itemInfo in m_itemInfos)
			{
				m_itemPool.FetchComponent<BagBoxInfoItemCtrl>().UpdateInfo(itemInfo);
			}
		}
		m_contentRoot.ScrollToTop();
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder _1)
	{
		BagBoxInfoItemCtrl bagBoxInfoItemCtrl = GameObjectUtility.AddControllerToGameObject<BagBoxInfoItemCtrl>(_1.obj);
		_1.AddComponent(bagBoxInfoItemCtrl);
	}
}

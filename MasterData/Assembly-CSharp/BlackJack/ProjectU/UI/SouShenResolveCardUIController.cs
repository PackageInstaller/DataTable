using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenResolveCardUIController : UIControllerBase
{
	private List<SouShenCardItemUIController> m_cardItemList = new List<SouShenCardItemUIController>();

	private GameObjectPool<SouShenCardItemUIController> m_cardItemPool = new GameObjectPool<SouShenCardItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/GetGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tipText;

	[AutoBind("./Detail/GetGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemImage;

	[AutoBind("./Detail/GetGroup/ValueText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemCount;

	[AutoBind("./Detail/CardScrollView/Viewport/CardGroupContent", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardItemRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(SouShenCardItemUIController.GetCardGameObject(), m_cardItemRoot.transform);
		GameObjectUtility.AddControllerToGameObject<SouShenCardItemUIController>(gameObject);
		m_cardItemPool.Setup(gameObject, m_cardItemRoot);
		gameObject.SetActiveSafely(_1: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(Dictionary<int, int> _1, int _1, int _1)
	{
		m_cardItemList.Clear();
		m_cardItemPool.Deactive();
		foreach (int key in _1.Keys)
		{
			SouShenCardItemUIController souShenCardItemUIController = m_cardItemPool.Allocate(out var _2);
			if (_2)
			{
				souShenCardItemUIController.Init();
			}
			souShenCardItemUIController.UpdateItem(0, key, true, _1.get_Item(key), false, false);
			m_cardItemList.Add(souShenCardItemUIController);
		}
		m_tipText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SouShenCardDecompoundTip), _1);
		ConfigDataSouShenConstInfo constValue = ConfigDataSouShenConstInfo.ConstValue;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(constValue.YaoChenItemId);
		m_itemImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		m_itemCount.text = _1.ToString();
	}

	public void ShowFragmentAni(Action _1)
	{
		for (int i = 0; i < m_cardItemList.Count; i++)
		{
			m_cardItemList.get_Item(i).ShowItemFragmentAni((i == 0) ? _1 : null);
		}
	}
}

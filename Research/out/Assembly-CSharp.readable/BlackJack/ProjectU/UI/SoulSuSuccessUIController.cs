using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulSuSuccessUIController : UIControllerBase
{
	private CommonItemIconUIController m_itemCtrl;

	private GameObjectPool<SoulSuSuccessPropUICtrl> m_itemPool = new GameObjectPool<SoulSuSuccessPropUICtrl>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_clickButton;

	[AutoBind("./SoulIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulIconImage;

	[AutoBind("./DescGroup/PropretyGroup/Group", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_group;

	[AutoBind("./DescGroup/PropretyGroup/Group/PropretyItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_propretyItem;

	[AutoBind("./Pattern/TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	public UIProcess GetSuccessUIProcess(SoulItemInfo p1, List<int> p2)
	{
		UpdatePanel(p1, p2);
		List<UIPlayingEffectInfo> list = new List<UIPlayingEffectInfo>();
		list.Add(new UIPlayingEffectInfo(m_mainStateController, "Show"));
		for (int i = 0; i < p1.AdvanceProperties.Count && i < m_itemPool.GetList().Count; i++)
		{
			SoulSuSuccessPropUICtrl soulSuSuccessPropUICtrl = m_itemPool.GetList().get_Item(i);
			if (p2 == null || !p2.Contains((int)soulSuSuccessPropUICtrl.PropId))
			{
				list.Add(new UIPlayingEffectInfo(soulSuSuccessPropUICtrl.m_stateCtrl, "ShowUnLocked"));
			}
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, list.ToArray());
	}

	private void UpdatePanel(SoulItemInfo p1, List<int> p2)
	{
		m_nameText.text = p1.ItemConfig.ItemName;
		m_itemCtrl.SetItemInfo(p1, p2: false);
		Dictionary<int, ConfigDataSoulLevelInfo> allConfigDataSoulLevelInfo = ConfigDataLoader.Instance.GetAllConfigDataSoulLevelInfo();
		ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(p1.Level);
		IOrderedEnumerable<KeyValuePair<int, ConfigDataSoulLevelInfo>> source = allConfigDataSoulLevelInfo.OrderBy((KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair2) => keyValuePair2.Key);
		int i;
		for (i = 0; i < p1.AdvanceProperties.Count; i++)
		{
			SoulSuSuccessPropUICtrl soulSuSuccessPropUICtrl = m_itemPool.Refresh(i, out var _);
			CommonPropertyInfo commonPropertyInfo = p1.AdvanceProperties.get_Item(i);
			KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair = source.FirstOrDefault((KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair2) => keyValuePair2.Value.UnlockCount > i);
			GameStaticVar.gamePlayer._0024DjD(p1, (int)commonPropertyInfo.Id);
			bool p4 = p2?.Contains((int)commonPropertyInfo.Id) ?? false;
			if (keyValuePair.Value != null)
			{
				soulSuSuccessPropUICtrl.ShowProp(commonPropertyInfo.Id, p4, keyValuePair.Value.ID);
			}
			else
			{
				soulSuSuccessPropUICtrl.ShowProp(commonPropertyInfo.Id, p4);
			}
		}
		m_itemPool.DeactiveFrom(p1.AdvanceProperties.Count);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = CommonItemIconUIController.CreateItemIcon(m_soulIconImage.transform, null);
		m_itemPool.Setup(m_propretyItem, m_group);
		m_clickButton.onClick.AddListener(OnCloseBtnClick);
	}

	private void OnCloseBtnClick()
	{
		m_mainStateController.SetToUIStateExtra("Close");
	}
}

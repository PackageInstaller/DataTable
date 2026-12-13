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

	public UIProcess GetSuccessUIProcess(SoulItemInfo _1, List<int> _1)
	{
		UpdatePanel(_1, _1);
		List<UIPlayingEffectInfo> list = new List<UIPlayingEffectInfo>();
		list.Add(new UIPlayingEffectInfo(m_mainStateController, "Show"));
		for (int i = 0; i < _1.AdvanceProperties.Count && i < m_itemPool.GetList().Count; i++)
		{
			SoulSuSuccessPropUICtrl soulSuSuccessPropUICtrl = m_itemPool.GetList().get_Item(i);
			if (_1 == null || !_1.Contains((int)soulSuSuccessPropUICtrl.PropId))
			{
				list.Add(new UIPlayingEffectInfo(soulSuSuccessPropUICtrl.m_stateCtrl, "ShowUnLocked"));
			}
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, list.ToArray());
	}

	private void UpdatePanel(SoulItemInfo _1, List<int> _1)
	{
		m_nameText.text = _1.ItemConfig.ItemName;
		m_itemCtrl.SetItemInfo(_1, false);
		Dictionary<int, ConfigDataSoulLevelInfo> allConfigDataSoulLevelInfo = ConfigDataLoader.Instance.GetAllConfigDataSoulLevelInfo();
		ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(_1.Level);
		IOrderedEnumerable<KeyValuePair<int, ConfigDataSoulLevelInfo>> source = allConfigDataSoulLevelInfo.OrderBy((KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair2) => keyValuePair2.Key);
		int i;
		for (i = 0; i < _1.AdvanceProperties.Count; i++)
		{
			SoulSuSuccessPropUICtrl soulSuSuccessPropUICtrl = m_itemPool.Refresh(i, out var _);
			CommonPropertyInfo commonPropertyInfo = _1.AdvanceProperties.get_Item(i);
			KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair = source.FirstOrDefault((KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair2) => keyValuePair2.Value.UnlockCount > i);
			GameStaticVar.gamePlayer._0024BiD(_1, (int)commonPropertyInfo.Id);
			bool flag = _1?.Contains((int)commonPropertyInfo.Id) ?? false;
			if (keyValuePair.Value != null)
			{
				soulSuSuccessPropUICtrl.ShowProp(commonPropertyInfo.Id, flag, keyValuePair.Value.ID);
			}
			else
			{
				soulSuSuccessPropUICtrl.ShowProp(commonPropertyInfo.Id, flag);
			}
		}
		m_itemPool.DeactiveFrom(_1.AdvanceProperties.Count);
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

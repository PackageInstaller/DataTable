using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class DreamSealUIController : UIControllerBase
{
	private UIItemList<DreamSealItemCtrl> m_SealItemLst = new UIItemList<DreamSealItemCtrl>();

	private DreamSealLevelUIController m_sealLvCtrl;

	public DreamSealSfxItemCtrl m_fusfxCtrl;

	[AutoBind("./Margin/ListPanel/ListScrollPanel/ViewPort/Comtent/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ItemObj;

	[AutoBind("./Margin/ListPanel/ListScrollPanel/ViewPort/Comtent", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_Content;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./FuGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fuSfx;

	[AutoBind("./Margin/ListPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_LvCtrl;

	[AutoBind("./Margin/ListPanel/RateOfProgress/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_collectTxt;

	[AutoBind("./Margin/ListPanel/RateOfProgress/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_completeTxt;

	[AutoBind("./HuaXiangTips", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goTips;

	[AutoBind("./HuaXiangTips/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnTipsClose;

	[AutoBind("./HuaXiangTips/TipsGroup/TitleGrp/TitleTxt1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTipsTitle;

	[AutoBind("./HuaXiangTips/TipsGroup/DestTxt", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTipsContent;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_SealItemLst.Create(gameObject, m_Content.transform, m_ItemObj, 32);
		m_sealLvCtrl = GameObjectUtility.AddControllerToGameObject<DreamSealLevelUIController>(m_LvCtrl);
		m_sealLvCtrl.m_mainCtrl = this;
		m_sealLvCtrl.SetButtonClickListener("m_btnOverview", OnBackToOverview);
		m_fuSfx.SetActiveSafely(_1: false);
		m_fusfxCtrl = GameObjectUtility.AddControllerToGameObject<DreamSealSfxItemCtrl>(m_fuSfx);
		m_goTips.SetActiveSafely(_1: false);
		m_btnTipsClose.onClick.AddListener(CloseTip);
	}

	public void ShowOverview(bool _1 = false)
	{
		if (_1)
		{
			m_uiState.SetToUIStateExtra("Yilan");
		}
		m_SealItemLst.ClearItem();
		foreach (KeyValuePair<int, ConfigDataHalloweenLevelGroup> item in ConfigDataLoader.Instance.GetAllConfigDataHalloweenLevelGroup())
		{
			DreamSealItemCtrl itemctrl = m_SealItemLst.CreateItem();
			ConfigDataHalloweenLevelGroup grpcfg = item.Value;
			itemctrl.Show(grpcfg);
			itemctrl.OnClick = () =>
			{
				SelectLevel(grpcfg);
			};
			itemctrl.OnSelRwd = () =>
			{
				ShowTip(itemctrl);
			};
		}
		Dictionary<int, ConfigDataHalloweenLevel> allConfigDataHalloweenLevel = ConfigDataLoader.Instance.GetAllConfigDataHalloweenLevel();
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<int, ConfigDataHalloweenLevel> item2 in allConfigDataHalloweenLevel)
		{
			if (PlayerContext.GamePlayer._0024uxd().Contains(item2.Value.ID))
			{
				num++;
				num2++;
			}
			else if (PlayerContext.GamePlayer._0024Qtd(item2.Value.NeedItemId, ItemType.ItemType_Material) > 0)
			{
				num2++;
			}
		}
		m_collectTxt.text = $"{num2}/{allConfigDataHalloweenLevel.Count}";
		m_completeTxt.text = $"{num}/{num2}";
	}

	public void UpdateGroupState(int _1)
	{
		for (int i = 0; i < m_SealItemLst.m_ItemList.Count; i++)
		{
			if (m_SealItemLst.m_ItemList.get_Item(i).Cfg.ID == _1)
			{
				m_SealItemLst.m_ItemList.get_Item(i).Show(m_SealItemLst.m_ItemList.get_Item(i).Cfg);
			}
		}
	}

	public void SelectLevel(ConfigDataHalloweenLevelGroup _1)
	{
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataHalloweenLevel> item in ConfigDataLoader.Instance.GetAllConfigDataHalloweenLevel())
		{
			if (item.Value.GroupId == _1.ID)
			{
				if (PlayerContext.GamePlayer._0024uxd().Contains(item.Value.ID))
				{
					num++;
				}
				else if (PlayerContext.GamePlayer._0024Qtd(item.Value.NeedItemId, ItemType.ItemType_Material) > 0)
				{
					PlayerContext.GamePlayer._0024Xzd(GameFunctionType.GameFunctionType_HalloweenLevel, item.Value.ID);
				}
			}
		}
		if (num >= 3 && !PlayerContext.GamePlayer._0024Uxd().Contains(_1.ID))
		{
			PlayerContext.SendReceiveHalloweenGroupReward(_1.ID);
			return;
		}
		m_uiState.SetToUIStateExtra("Huanmeng");
		m_sealLvCtrl.Show(_1);
	}

	public void OnBackToOverview(UIControllerBase _1)
	{
		ShowOverview(_1: true);
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	private void CloseTip()
	{
		CommonUIStateController component = m_goTips.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			component.SetToUIStateExtra("Close");
		}
		else
		{
			m_goTips.SetActiveSafely(_1: false);
		}
	}

	private void ShowTip(DreamSealItemCtrl _1)
	{
		CommonUIStateController component = m_goTips.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			component.SetToUIStateExtra("Show");
		}
		else
		{
			m_goTips.SetActiveSafely(_1: true);
		}
		m_txtTipsTitle.text = $"{_1.Cfg.Name}({_1.mCompleteCount}/3)";
		m_txtTipsContent.text = _1.Cfg.Reward_Info;
	}
}

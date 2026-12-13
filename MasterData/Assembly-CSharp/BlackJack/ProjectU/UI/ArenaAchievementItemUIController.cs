using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaAchievementItemUIController : UIControllerBase
{
	private int m_missionConfigId;

	private ConfigDataMissionInfo m_missionInfo;

	private ILBGamePlayerProcessingMissionBase m_mission;

	private Action<int> OnGetMissionReward;

	private readonly List<CommonItemIconUIController> m_items = new List<CommonItemIconUIController>();

	[AutoBind("./Detail/Title", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_title;

	[AutoBind("./Detail/Info/DescText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_descText;

	[AutoBind("./Detail/Info/ExpImage/ExpProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_expProgressBar;

	[AutoBind("./Detail/Info/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_textNum;

	[AutoBind("./Detail/Info/GetRewardButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_getRewardButton;

	[AutoBind("./Detail/Info/GetRewardButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_getRewardUIState;

	[AutoBind("./Detail/Info/Completed", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_completed;

	[AutoBind("./Detail/ItemGroupDummy/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_itemDummy1;

	[AutoBind("./Detail/ItemGroupDummy/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_itemDummy2;

	[AutoBind("./Detail/ItemGroupDummy/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_itemDummy3;

	[AutoBind("./Detail/ItemGroupDummy/ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_itemDummy4;

	public ScrollItemBaseUIController ScrollItemCtrl { get; private set; }

	protected override void OnDestroy()
	{
		base.OnDestroy();
		Clear();
	}

	public override void Clear()
	{
		base.Clear();
		foreach (CommonItemIconUIController item in m_items)
		{
			if (item != null)
			{
				item.Clear();
			}
		}
		m_items.Clear();
	}

	public void UpdateView(ILBGamePlayerProcessingMissionBase _1)
	{
		m_mission = _1;
		m_missionConfigId = m_mission._0024GBe();
		m_missionInfo = m_mission._0024FBe();
		UpdateInfo();
	}

	public void UpdateView(ConfigDataMissionInfo _1)
	{
		m_missionInfo = _1;
		m_mission = null;
		m_missionConfigId = 0;
		UpdateInfo();
	}

	public void UpdateInfo()
	{
		m_title.text = ConfigDataUtils._0024kGb(m_missionInfo.TitleStrKey);
		m_descText.text = ConfigDataUtils._0024kGb(m_missionInfo.DescStrKey);
		if (m_mission != null)
		{
			int num = m_mission._0024HBe();
			int num2 = m_missionInfo._0024Pjb(0);
			m_expProgressBar.fillAmount = (float)num * 1f / (float)num2;
			m_textNum.text = $"<size=40><color=#F19149FF>{num}</color></size>/{num2}";
			m_completed.SetActiveSafely(_1: false);
			m_getRewardButton.SetActiveSafely(_1: true);
			m_getRewardUIState.SetToUIStateExtra(m_mission._0024hBe() ? "Normal" : "Grey");
			m_getRewardButton.interactable = m_mission._0024hBe();
		}
		else
		{
			float num3 = (float)m_missionInfo._0024Pjb(0) * 1f;
			m_expProgressBar.fillAmount = 1f;
			m_textNum.text = $"<size=40><color=#F19149FF>{num3}</color></size>/{num3}";
			m_completed.SetActiveSafely(_1: true);
			m_getRewardButton.SetActiveSafely(_1: false);
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(m_missionInfo.DropReward, out var );
		if ( != null)
		{
			int i;
			for (i = 0; i < .Count; i++)
			{
				m_items.get_Item(i).SetItemInfo(.get_Item(i), .get_Item(i).m_count != 0);
				m_items.get_Item(i).SetActiveSafely(_1: true);
			}
			while (i < m_items.Count)
			{
				m_items.get_Item(i++).SetActiveSafely(_1: false);
			}
		}
	}

	public void Init()
	{
		ScrollItemCtrl = gameObject.GetOrAddComponent<ScrollItemBaseUIController>();
		ScrollItemCtrl.Init(this);
		if (m_items.Count == 0)
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
			m_items.Add(GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectInstanteUtil.Instantiate(asset, m_itemDummy1)));
			m_items.Add(GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectInstanteUtil.Instantiate(asset, m_itemDummy2)));
			m_items.Add(GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectInstanteUtil.Instantiate(asset, m_itemDummy3)));
			m_items.Add(GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectInstanteUtil.Instantiate(asset, m_itemDummy4)));
			m_items.ForEach((CommonItemIconUIController commonItemIconUIController) =>
			{
				commonItemIconUIController.RegisterDefaultItemClick();
			});
			m_items.ForEach((CommonItemIconUIController commonItemIconUIController) =>
			{
				commonItemIconUIController.SetActiveSafely(_1: false);
			});
		}
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemCtrl.EventOnUIItemNeedFill = _1;
	}

	public void RegisterItemClickEvent(Action<int> _1)
	{
		OnGetMissionReward = _1;
		m_getRewardButton.onClick.RemoveListener(OnGetRewardsButtonClick);
		m_getRewardButton.onClick.AddListener(OnGetRewardsButtonClick);
	}

	private void OnGetRewardsButtonClick()
	{
		if (OnGetMissionReward != null)
		{
			OnGetMissionReward(m_missionConfigId);
		}
	}
}

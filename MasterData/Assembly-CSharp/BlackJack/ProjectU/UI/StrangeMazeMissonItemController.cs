using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class StrangeMazeMissonItemController : UIControllerBase
{
	protected int m_missionConfigId;

	protected ConfigDataMissionInfo m_missionInfo;

	protected ILBGamePlayerProcessingMissionBase m_mission;

	protected Action<int> OnGetMissionReward;

	public GameObjectPool<CommonItemIconUIController> m_itempPool = new GameObjectPool<CommonItemIconUIController>();

	[AutoBind("./GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_getRewardButton;

	[AutoBind("./GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_getRewardButtonUIState;

	[AutoBind("./GetImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_getImage;

	[AutoBind("./GetImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_completedUIState;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./ProgressGroup/ProgessBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progessBar;

	[AutoBind("./ProgressGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemGroup;

	public void UpdateView(ILBGamePlayerProcessingMissionBase p1)
	{
		m_mission = p1;
		m_missionConfigId = m_mission._0024Hje();
		m_missionInfo = m_mission._0024Gje();
		UpdateInfo();
	}

	public void UpdateView(ConfigDataMissionInfo p1)
	{
		m_missionInfo = p1;
		m_mission = null;
		m_missionConfigId = m_missionInfo.ID;
		UpdateInfo();
	}

	public void RegisterItemGetRewardEvent(Action<int> p1)
	{
		OnGetMissionReward = p1;
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_itempPool.Setup(asset, m_itemGroup);
	}

	private void UpdateInfo()
	{
		m_titleText.text = ConfigDataUtils._0024Shb(m_missionInfo.TitleStrKey);
		m_descText.text = ConfigDataUtils._0024Shb(m_missionInfo.DescStrKey);
		FillDropItemInfo(GameStaticVar.gamePlayer._0024UYD(m_missionConfigId));
		float num = (float)m_missionInfo._0024zJb(0) * 1f;
		float p = ((m_mission != null) ? ((float)m_mission._0024Ije() * 1f) : num);
		bool p2 = m_mission != null && m_mission._0024ije();
		FillProgressInfo(p, num, p2, m_mission == null);
	}

	protected virtual void FillProgressInfo(float p1, float p2, bool p3, bool p4)
	{
		m_progessBar.fillAmount = p1 * 1f / p2;
		m_valueText.text = $"<size=40><color=#F19149FF>{p1}</color></size>/{p2}";
		if (p4)
		{
			m_getRewardButtonUIState.SetActiveSafely(p2: false);
			m_completedUIState.SetActiveSafely(p2: true);
			m_completedUIState.SetToUIStateExtra(UnityEngine.Random.Range(1, 3).ToString());
			m_getRewardButton.interactable = false;
		}
		else
		{
			m_getRewardButtonUIState.SetActiveSafely(p2: true);
			m_getRewardButtonUIState.SetToUIStateExtra(p3 ? "Normal" : "Grey");
			m_completedUIState.SetActiveSafely(p2: false);
			m_getRewardButton.interactable = p3;
		}
	}

	protected virtual void FillDropItemInfo(int p1)
	{
		m_itempPool.Deactive();
		if (ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(p1) == null)
		{
			return;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1, out var p2);
		foreach (BagItem item in p2)
		{
			bool p3 = false;
			CommonItemIconUIController commonItemIconUIController = m_itempPool.Allocate(out p3);
			commonItemIconUIController.SetItemInfo(item);
			commonItemIconUIController.RegisterDefaultItemClick();
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_getRewardButton.onClick.AddListener(OnGetRewardsButtonClick);
	}

	private void OnGetRewardsButtonClick()
	{
		if (m_missionConfigId != 0 && OnGetMissionReward != null)
		{
			OnGetMissionReward(m_missionConfigId);
		}
	}
}

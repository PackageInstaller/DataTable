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
		m_missionConfigId = m_missionInfo.ID;
		UpdateInfo();
	}

	public void RegisterItemGetRewardEvent(Action<int> _1)
	{
		OnGetMissionReward = _1;
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_itempPool.Setup(asset, m_itemGroup);
	}

	private void UpdateInfo()
	{
		m_titleText.text = ConfigDataUtils._0024kGb(m_missionInfo.TitleStrKey);
		m_descText.text = ConfigDataUtils._0024kGb(m_missionInfo.DescStrKey);
		FillDropItemInfo(GameStaticVar.gamePlayer._0024bSD(m_missionConfigId));
		float num = (float)m_missionInfo._0024Pjb(0) * 1f;
		float num2 = ((m_mission != null) ? ((float)m_mission._0024HBe() * 1f) : num);
		bool flag = m_mission != null && m_mission._0024hBe();
		FillProgressInfo(num2, num, flag, m_mission == null);
	}

	protected virtual void FillProgressInfo(float _1, float _1, bool _1, bool _1)
	{
		m_progessBar.fillAmount = _1 * 1f / _1;
		m_valueText.text = $"<size=40><color=#F19149FF>{_1}</color></size>/{_1}";
		if (_1)
		{
			m_getRewardButtonUIState.SetActiveSafely(_1: false);
			m_completedUIState.SetActiveSafely(_1: true);
			m_completedUIState.SetToUIStateExtra(UnityEngine.Random.Range(1, 3).ToString());
			m_getRewardButton.interactable = false;
		}
		else
		{
			m_getRewardButtonUIState.SetActiveSafely(_1: true);
			m_getRewardButtonUIState.SetToUIStateExtra(_1 ? "Normal" : "Grey");
			m_completedUIState.SetActiveSafely(_1: false);
			m_getRewardButton.interactable = _1;
		}
	}

	protected virtual void FillDropItemInfo(int _1)
	{
		m_itempPool.Deactive();
		if (ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(_1) == null)
		{
			return;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1, out var _2);
		foreach (BagItem item in _2)
		{
			bool _3 = false;
			CommonItemIconUIController commonItemIconUIController = m_itempPool.Allocate(out _3);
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

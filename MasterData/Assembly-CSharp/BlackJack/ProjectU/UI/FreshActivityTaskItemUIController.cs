using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class FreshActivityTaskItemUIController : UIControllerBase
{
	private int m_missionConfigId = -1;

	private ConfigDataMissionInfo m_curMission;

	private ILBGamePlayerProcessingMissionBase m_curProcessingMission;

	private Func<MissionCompleteCondInfo, bool> ongotomission;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./ButtonGroup/GoToButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnGoto;

	[AutoBind("./ButtonGroup/GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnGet;

	[AutoBind("./ButtonGroup/GotImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uistateImgGot;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemshow;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./CountTextGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue1;

	[AutoBind("./CountTextGroup/DenominatorText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue2;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public void ShowProcessingTask(int _1, Func<MissionCompleteCondInfo, bool> _1)
	{
		m_commonUIState.SetToUIStateExtra("GoTo");
		ongotomission = _1;
		m_curProcessingMission = null;
		m_curMission = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1);
		if (m_curMission != null)
		{
			string text = ConfigDataUtils._0024MGb(m_curMission.TitleStrKey);
			m_txtName.text = text;
			m_txtValue1.text = "0";
			m_txtValue2.text = "1";
		}
		else
		{
			m_txtName.text = "error mission";
		}
		m_missionConfigId = -1;
		UpdateRewardItem();
	}

	public void ShowProcessingTask(ILBGamePlayerProcessingMissionBase _1, Func<MissionCompleteCondInfo, bool> _1)
	{
		if (_1._0024tHe())
		{
			ongotomission = null;
			m_commonUIState.SetToUIStateExtra("Get");
		}
		else
		{
			m_commonUIState.SetToUIStateExtra("GoTo");
			ongotomission = _1;
		}
		m_curProcessingMission = _1;
		m_curMission = _1._0024RHe();
		if (m_curMission != null)
		{
			string text = ConfigDataUtils._0024MGb(m_curMission.TitleStrKey);
			m_txtName.text = text;
			if (_1._0024RHe().CompleteCondList.Count > 0)
			{
				m_txtValue1.text = _1._0024THe().ToString();
				m_txtValue2.text = _1._0024uHe().ToString();
			}
			else
			{
				m_txtValue1.text = "0";
				m_txtValue2.text = "0";
			}
			m_missionConfigId = _1._0024SHe();
		}
		else
		{
			m_txtName.text = "error mission";
			m_missionConfigId = -1;
		}
		UpdateRewardItem();
	}

	public void ShowFinishTask(int _1)
	{
		m_curProcessingMission = null;
		m_commonUIState.SetToUIStateExtra("Got");
		int num = Time.frameCount % 3 + 1;
		m_uistateImgGot.SetToUIStateExtra(num.ToString());
		m_curMission = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1);
		if (m_curMission != null)
		{
			string text = ConfigDataUtils._0024MGb(m_curMission.TitleStrKey);
			m_txtName.text = text;
		}
		else
		{
			m_txtName.text = "error mission";
		}
		UpdateRewardItem();
	}

	public void OnMissionGetAck(ILBGamePlayerProcessingMissionBase _1)
	{
		if (m_curProcessingMission != null && m_curProcessingMission._0024SHe() == _1._0024SHe())
		{
			ShowFinishTask(_1._0024SHe());
		}
	}

	private void UpdateRewardItem()
	{
		CommonItemIconUIController commonItemIconUIController = null;
		if (m_itemshow.transform.childCount > 0)
		{
			commonItemIconUIController = m_itemshow.transform.GetChild(0).GetComponent<CommonItemIconUIController>();
		}
		if (commonItemIconUIController == null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
			PrefabControllerCreater.CreateAllControllers(gameObject);
			gameObject.transform.SetParent(m_itemshow.transform, worldPositionStays: false);
			commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
		}
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(m_curMission.DropReward);
		commonItemIconUIController.SetActiveSafely(_1: false);
		if (configDataDropGroupInfo != null)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataDropGroupInfo.ID, out var );
			if (.Count > 0)
			{
				commonItemIconUIController.SetActiveSafely(_1: true);
				commonItemIconUIController.SetItemInfo(.get_Item(0));
				commonItemIconUIController.RegisterDefaultItemClick();
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnGoto.onClick.AddListener(OnGotoTask);
		m_btnGet.onClick.AddListener(OnGetTaskReward);
	}

	private void OnGotoTask()
	{
		if (ongotomission == null || m_curMission == null)
		{
			return;
		}
		if (m_curProcessingMission != null)
		{
			if (m_curProcessingMission._0024RHe().CompleteCondList.Count > 0 && m_curProcessingMission._0024THe() < m_curProcessingMission._0024uHe())
			{
				ongotomission(m_curMission.CompleteCondList.get_Item(0));
			}
		}
		else
		{
			for (int i = 0; i < m_curMission.CompleteCondList.Count && !ongotomission(m_curMission.CompleteCondList.get_Item(i)); i++)
			{
			}
		}
	}

	private void OnGetTaskReward()
	{
		if (m_missionConfigId >= 0)
		{
			new FreshActivitySendGetMissionRewardTask(m_missionConfigId).Start();
		}
	}
}

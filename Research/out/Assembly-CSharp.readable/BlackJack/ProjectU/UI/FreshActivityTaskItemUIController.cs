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

	public void ShowProcessingTask(int p1, Func<MissionCompleteCondInfo, bool> p2)
	{
		m_commonUIState.SetToUIStateExtra("GoTo");
		ongotomission = p2;
		m_curProcessingMission = null;
		m_curMission = ConfigDataLoader.Instance.GetConfigDataMissionInfo(p1);
		if (m_curMission != null)
		{
			string text = ConfigDataUtils._0024Shb(m_curMission.TitleStrKey);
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

	public void ShowProcessingTask(ILBGamePlayerProcessingMissionBase p1, Func<MissionCompleteCondInfo, bool> p2)
	{
		if (p1._0024ije())
		{
			ongotomission = null;
			m_commonUIState.SetToUIStateExtra("Get");
		}
		else
		{
			m_commonUIState.SetToUIStateExtra("GoTo");
			ongotomission = p2;
		}
		m_curProcessingMission = p1;
		m_curMission = p1._0024Gje();
		if (m_curMission != null)
		{
			string text = ConfigDataUtils._0024Shb(m_curMission.TitleStrKey);
			m_txtName.text = text;
			if (p1._0024Gje().CompleteCondList.Count > 0)
			{
				m_txtValue1.text = p1._0024Ije().ToString();
				m_txtValue2.text = p1._0024jje().ToString();
			}
			else
			{
				m_txtValue1.text = "0";
				m_txtValue2.text = "0";
			}
			m_missionConfigId = p1._0024Hje();
		}
		else
		{
			m_txtName.text = "error mission";
			m_missionConfigId = -1;
		}
		UpdateRewardItem();
	}

	public void ShowFinishTask(int p1)
	{
		m_curProcessingMission = null;
		m_commonUIState.SetToUIStateExtra("Got");
		int num = Time.frameCount % 3 + 1;
		m_uistateImgGot.SetToUIStateExtra(num.ToString());
		m_curMission = ConfigDataLoader.Instance.GetConfigDataMissionInfo(p1);
		if (m_curMission != null)
		{
			string text = ConfigDataUtils._0024Shb(m_curMission.TitleStrKey);
			m_txtName.text = text;
		}
		else
		{
			m_txtName.text = "error mission";
		}
		UpdateRewardItem();
	}

	public void OnMissionGetAck(ILBGamePlayerProcessingMissionBase p1)
	{
		if (m_curProcessingMission != null && m_curProcessingMission._0024Hje() == p1._0024Hje())
		{
			ShowFinishTask(p1._0024Hje());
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
		commonItemIconUIController.SetActiveSafely(p2: false);
		if (configDataDropGroupInfo != null)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataDropGroupInfo.ID, out var p);
			if (p.Count > 0)
			{
				commonItemIconUIController.SetActiveSafely(p2: true);
				commonItemIconUIController.SetItemInfo(p.get_Item(0));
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
			if (m_curProcessingMission._0024Gje().CompleteCondList.Count > 0 && m_curProcessingMission._0024Ije() < m_curProcessingMission._0024jje())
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

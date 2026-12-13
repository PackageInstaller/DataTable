using System;
using System.Collections.Generic;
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

public sealed class GuildCallMissionItemUIController : UIControllerBase
{
	private List<CommonItemIconUIController> mItems = new List<CommonItemIconUIController>(3);

	public int m_missionConfigId = -1;

	public ConfigDataMissionInfo m_curMission;

	private ILBGamePlayerProcessingMissionBase m_curProcessingMission;

	private Func<MissionCompleteCondInfo, bool> ongotomission;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnGet;

	[AutoBind("./GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uistateImgGot;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public void ShowProcessingTask(ILBGamePlayerProcessingMissionBase _1, Func<MissionCompleteCondInfo, bool> _1)
	{
		if (_1._0024hBe())
		{
			ongotomission = null;
			m_uistateImgGot.SetToUIStateExtra("Normal");
		}
		else
		{
			m_uistateImgGot.SetToUIStateExtra("Grey");
			ongotomission = _1;
		}
		m_curProcessingMission = _1;
		m_curMission = _1._0024FBe();
		m_txtValue.SetActiveSafely(_1: true);
		if (m_curMission != null)
		{
			string text = ConfigDataUtils._0024kGb(m_curMission.TitleStrKey);
			m_txtName.text = text;
			if (_1._0024FBe().CompleteCondList.Count > 0)
			{
				m_txtValue.text = $"{_1._0024HBe()}/{_1._0024iBe()}";
			}
			else
			{
				m_txtValue.text = "0/0";
			}
			m_missionConfigId = _1._0024GBe();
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
		m_uistateImgGot.SetToUIStateExtra("Got");
		int num = Time.frameCount % 3 + 1;
		m_uistateImgGot.SetToUIStateExtra(num.ToString());
		m_curMission = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1);
		if (m_curMission != null)
		{
			string text = ConfigDataUtils._0024kGb(m_curMission.TitleStrKey);
			m_txtName.text = text;
		}
		else
		{
			m_txtName.text = "error mission";
		}
		m_txtValue.SetActiveSafely(_1: false);
		UpdateRewardItem();
	}

	public void OnMissionGetAck(ILBGamePlayerProcessingMissionBase _1)
	{
		if (m_curProcessingMission != null && m_curProcessingMission._0024GBe() == _1._0024GBe())
		{
			ShowFinishTask(_1._0024GBe());
		}
	}

	public void ClearRwdItem()
	{
		for (int i = 0; i < mItems.Count; i++)
		{
			mItems.get_Item(i).SetActiveSafely(_1: false);
		}
	}

	private void UpdateRewardItem()
	{
		ClearRwdItem();
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(m_curMission.DropReward);
		if (configDataDropGroupInfo == null)
		{
			return;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(configDataDropGroupInfo.ID, out var );
		for (int i = 0; i < .Count && i < 3; i++)
		{
			if (i < mItems.Count)
			{
				mItems.get_Item(i).SetActiveSafely(_1: true);
				mItems.get_Item(i).SetItemInfo(.get_Item(i));
				mItems.get_Item(i).Init();
				mItems.get_Item(i).RegisterDefaultItemClick();
				continue;
			}
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
			PrefabControllerCreater.CreateAllControllers(gameObject);
			gameObject.transform.SetParent(m_itemRoot.transform, worldPositionStays: false);
			CommonItemIconUIController commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
			commonItemIconUIController.SetItemInfo(.get_Item(i));
			commonItemIconUIController.Init();
			commonItemIconUIController.RegisterDefaultItemClick();
			mItems.Add(commonItemIconUIController);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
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
			if (m_curProcessingMission._0024FBe().CompleteCondList.Count > 0 && m_curProcessingMission._0024HBe() < m_curProcessingMission._0024iBe())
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
		if (m_curProcessingMission != null && m_curProcessingMission._0024hBe())
		{
			new GuildCallGetTaskRwdNetTask(m_curProcessingMission._0024GBe()).Start();
		}
	}
}

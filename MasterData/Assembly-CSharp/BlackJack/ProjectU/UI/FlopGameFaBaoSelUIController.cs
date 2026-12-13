using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameFaBaoSelUIController : UIControllerBase
{
	private List<FlopGameFaBaoSelItemCtrl> m_faBaoCtrls = new List<FlopGameFaBaoSelItemCtrl>();

	public FlopGameFaBaoSelItemCtrl m_curSelItem;

	private GameObjectPool<FlopGameFaBaoEffItemCtrl> m_effPool = new GameObjectPool<FlopGameFaBaoEffItemCtrl>();

	private GameObjectPoolIns m_bufPool = new GameObjectPoolIns();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Root/PanelState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightState;

	[AutoBind("./Root/ListPanel/ListGroup/ChooseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_chooseButton;

	[AutoBind("./Root/ListPanel/ListGroup/RemoveButton", AutoBindAttribute.InitState.Inactive, false)]
	public Button m_removeButton;

	[AutoBind("./Root/ListPanel/ListGroup/CancelButton", AutoBindAttribute.InitState.Inactive, false)]
	public Button m_cancelButton;

	[AutoBind("./Root/ListPanel/ListGroup/ReplaceButton", AutoBindAttribute.InitState.Inactive, false)]
	public Button m_replaceButton;

	[AutoBind("./Root/ChooseGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chooseGroup;

	[AutoBind("./Root/ListPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_listPanel;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./Root/ChooseGroup/Detail/TitleGroup/BGImage/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./Root/ChooseGroup/Detail/SpineItem1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spineItem1;

	[AutoBind("./Root/ChooseGroup/Detail/SpineItem2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spineItem2;

	[AutoBind("./Root/ChooseGroup/Detail/SpineItem3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spineItem3;

	[AutoBind("./Root/ChooseGroup/Detail/SpineItem4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spineItem4;

	[AutoBind("./Root/ChooseGroup/Detail/SpineItem5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spineItem5;

	[AutoBind("./Root/ChooseGroup/Detail/SpineItem6", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spineItem6;

	[AutoBind("./Root/ChooseGroup/Detail/CenterGroup/ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_clickArea;

	[AutoBind("./Root/ListPanel/TopGroup/TopGroup/TitleText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText1;

	[AutoBind("./Root/ListPanel/TopGroup/TopGroup/BuffGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_buffGroup;

	[AutoBind("./Root/ListPanel/TopGroup/TopGroup/BuffGroup/Buff", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_buff;

	[AutoBind("./Root/ListPanel/TopGroup/SpineItem/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Root/ListPanel/TopGroup/BottomGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bottomGroup;

	[AutoBind("./Root/ListPanel/TopGroup/BottomGroup/PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_propertyImage;

	[AutoBind("./Root/ListPanel/TopGroup/BottomGroup/LImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./Root/ListPanel/TopGroup/BottomGroup/RImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rImage;

	[AutoBind("./Root/ListPanel/TopGroup/BottomGroup/RImage/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./Root/ListPanel/MiddleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_middleText;

	[AutoBind("./Root/ListPanel/ListGroup/LeftScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Root/ListPanel/ListGroup/LeftScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel()
	{
		ShowFaBaoLst();
		UpdateRightUI();
	}

	public void CleanCache()
	{
		m_curSelItem = null;
	}

	public void OnChooseCb()
	{
		if (!(m_curSelItem == null))
		{
			ConfigDataTearlessGateFaBaoFacultyInfo faBaoInfo = m_curSelItem.m_faBaoInfo;
			if (FlopGameFaBaoSelUITask.m_confs.Contains(faBaoInfo))
			{
				FlopGameFaBaoSelUITask.m_confs.Remove(faBaoInfo);
			}
			else
			{
				FlopGameFaBaoSelUITask.m_confs.Add(faBaoInfo);
			}
			if (FlopGameFaBaoSelUITask.m_confs.Count > 2)
			{
				FlopGameFaBaoSelUITask.m_confs.RemoveAt(0);
			}
			ShowFaBaoLst();
			UpdateRightUI();
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		AddRwdCtrl(m_spineItem1);
		AddRwdCtrl(m_spineItem2);
		AddRwdCtrl(m_spineItem3);
		AddRwdCtrl(m_spineItem4);
		AddRwdCtrl(m_spineItem5);
		AddRwdCtrl(m_spineItem6);
		m_effPool.Setup(m_item, m_content);
		m_item.SetActiveSafely(_1: false);
		m_buff.SetActiveSafely(_1: false);
		m_bufPool.Setup(m_buff.gameObject, m_buffGroup.gameObject);
		m_cancelButton.SetActiveSafely(_1: false);
	}

	private void ShowFaBaoLst()
	{
		Dictionary<int, ConfigDataTearlessGateFaBaoFacultyInfo> allConfigDataTearlessGateFaBaoFacultyInfo = ConfigDataLoader.Instance.GetAllConfigDataTearlessGateFaBaoFacultyInfo();
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataTearlessGateFaBaoFacultyInfo> item in allConfigDataTearlessGateFaBaoFacultyInfo)
		{
			FlopGameFaBaoSelItemCtrl flopGameFaBaoSelItemCtrl = m_faBaoCtrls.get_Item(num);
			flopGameFaBaoSelItemCtrl.ShowView(item.Value);
			bool selected = FlopGameFaBaoSelUITask.m_confs.Contains(item.Value);
			flopGameFaBaoSelItemCtrl.SetSelect(flopGameFaBaoSelItemCtrl.Equals(m_curSelItem));
			flopGameFaBaoSelItemCtrl.SetSelected(selected);
			num++;
		}
		m_numText.text = FlopGameFaBaoSelUITask.m_confs.Count + "/2";
	}

	private void AddRwdCtrl(GameObject _1)
	{
		FlopGameFaBaoSelItemCtrl flopGameFaBaoSelItemCtrl = GameObjectUtility.AddControllerToGameObject<FlopGameFaBaoSelItemCtrl>(_1);
		flopGameFaBaoSelItemCtrl.OnClickReward = OnClickReward;
		m_faBaoCtrls.Add(flopGameFaBaoSelItemCtrl);
	}

	private void OnClickReward(FlopGameFaBaoSelItemCtrl _1)
	{
		if (_1.m_faBaoInfo != null && _1.IsUnlock)
		{
			if (_1.Equals(m_curSelItem))
			{
				m_curSelItem = null;
			}
			else
			{
				m_curSelItem = _1;
			}
			ShowFaBaoLst();
			UpdateRightUI(_1: true);
		}
	}

	private void UpdateRightUI(bool _1 = false)
	{
		if (m_curSelItem == null)
		{
			if (m_listPanel.activeSelf)
			{
				m_rightState.SetToUIStateExtra("PanelClose");
			}
			m_listPanel.SetActiveSafely(_1: false);
			return;
		}
		ConfigDataTearlessGateFaBaoFacultyInfo faBaoInfo = m_curSelItem.m_faBaoInfo;
		if (faBaoInfo == null)
		{
			Debug.LogError("In UpdateRightUI, get conf error !!! ");
			return;
		}
		if (!m_listPanel.activeSelf)
		{
			m_rightState.SetToUIStateExtra("PanelShow");
		}
		m_listPanel.SetActiveSafely(_1: true);
		m_effPool.Deactive();
		foreach (int missionId in faBaoInfo.MissionIds)
		{
			bool _2 = false;
			ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo configDataTearlessGateFaBaoFacultyMissionEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyMissionEffectInfo(missionId);
			ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(configDataTearlessGateFaBaoFacultyMissionEffectInfo.EffectId);
			if (configDataTearlessGateFacultyEffectInfo != null)
			{
				bool flag = GameStaticVar.gamePlayer._0024ZRD(missionId);
				m_effPool.Allocate(out _2).ShowItem(configDataTearlessGateFacultyEffectInfo, flag);
			}
		}
		int num = GameStaticVar.gamePlayer._0024SWD(faBaoInfo.ID);
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(faBaoInfo.ID);
		ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(num);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataTearlessGateItemInfo.ID);
		m_titleText1.text = configDataFaBaoInfo.Name;
		m_iconImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		m_propertyImage.SetActiveSafely(_1: false);
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)configDataTearlessGateItemInfo.Sign);
		if (configDataActorSignInfo != null && faBaoInfo.ActorSign != ActorSign.ActorSign_None)
		{
			m_propertyImage.SetActiveSafely(_1: true);
			m_propertyImage.sprite = AssetUtility.GetSprite(configDataActorSignInfo.SmallRectIconPath);
			UIUtility.SetWeakComp(m_propertyImage.gameObject);
		}
		m_valueText.text = faBaoInfo.EnergyCost.ToString();
		m_middleText.text = FlopGameUtils.GetFaBaoDesc(faBaoInfo.ID);
		bool flag2 = FlopGameFaBaoSelUITask.m_confs.Contains(faBaoInfo);
		m_chooseButton.SetActiveSafely(!flag2);
		m_removeButton.SetActiveSafely(flag2);
	}
}

using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenTrainUIController : UIControllerBase
{
	private List<FlatActorWrap> m_soliderWrapList = new List<FlatActorWrap>();

	private List<FengShenTrainCommandItemUIController> m_trainCommandList = new List<FengShenTrainCommandItemUIController>();

	private List<FengShenRewardCommandItemUIController> m_rewardCommandList = new List<FengShenRewardCommandItemUIController>();

	private List<FengShenTrainScheduleItemUIController> m_scheduleList = new List<FengShenTrainScheduleItemUIController>();

	private List<FengShenTrainTargetSkillPropItemUIController> m_targetSkillPropList = new List<FengShenTrainTargetSkillPropItemUIController>();

	private List<FengShenTrainPropItemUIController> m_propItemList = new List<FengShenTrainPropItemUIController>();

	private FengShenTrainMoraleItemUIController m_moraleCtrl;

	private FengShenTrainingInfo m_trainInfo;

	private FengShenRoundInfo m_roundInfo;

	private List<GameObject> m_spineList = new List<GameObject>();

	private FengShenTrainEventGroupUIController m_eventGroupCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/TitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_titleGroup;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/TitleGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./Root/Detail/LeftHeroGroup/HeroDummy/HeroDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chiefRoot;

	[AutoBind("./Root/Detail/LeftHeroGroup/HeroDummy/HeroDummy", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_chiefActorWarp;

	[AutoBind("./Root/Detail/RightHeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soliderRoot;

	[AutoBind("./Root/Detail/4PropertiesGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propRoot;

	[AutoBind("./Root/Detail/RightHeroGroup/Morale", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_moraleRoot;

	[AutoBind("./Root/Detail/RightHeroGroup/EventGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_eventRoot;

	[AutoBind("./Root/BottomGroup/XiuXingAimGroup/Detail/IconItem", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_targetSkillStateCtrl;

	[AutoBind("./Root/BottomGroup/XiuXingAimGroup/Detail/IconItem/Icon/Normal", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_targetSkillImage;

	[AutoBind("./Root/BottomGroup/XiuXingAimGroup/Detail/IconItem", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_targetSkillButton;

	[AutoBind("./Root/BottomGroup/XiuXingAimGroup/Detail/IconItem/ReduceButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_targetSkillRemoveButton;

	[AutoBind("./Root/BottomGroup/XiuXingAimGroup/Detail/Layout", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_targetSkillPropRoot;

	[AutoBind("./Root/Detail/TrainAndReward/TrainList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_trainCommandRoot;

	[AutoBind("./Root/Detail/TrainAndReward/RewardList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardCommandRoot;

	[AutoBind("./Root/BottomGroup/AssistAndCalendarGroup/CalendarGroup/RemindTextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lowMoraleTip;

	[AutoBind("./Root/Detail/TrainAndReward/RoundBG/TrainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_commandTrainButton;

	[AutoBind("./Root/Detail/TrainAndReward/RoundBG/RewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_commandRewardButton;

	[AutoBind("./Root/Detail/TrainAndReward/RoundBG/TrainButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commandTrainStateCtrl;

	[AutoBind("./Root/Detail/TrainAndReward/RoundBG/RewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commandRewardStateCtrl;

	[AutoBind("./Root/Detail/TrainAndReward/TrainList", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commandTrainListStateCtrl;

	[AutoBind("./Root/Detail/TrainAndReward/RewardList", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commandRewardListStateCtrl;

	[AutoBind("./Root/BottomGroup/AssistAndCalendarGroup/AssistGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_assistantButton;

	[AutoBind("./Root/BottomGroup/AssistAndCalendarGroup/AssistGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_assistantStateCtrl;

	[AutoBind("./Root/BottomGroup/AssistAndCalendarGroup/AssistGroup/NameGroup/QualityGroup/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_assistantQualityImage;

	[AutoBind("./Root/BottomGroup/AssistAndCalendarGroup/AssistGroup/NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_assistantEffectNameText;

	[AutoBind("./Root/BottomGroup/AssistAndCalendarGroup/AssistGroup/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_assistantImage;

	[AutoBind("./Root/BottomGroup/AssistAndCalendarGroup/CalendarGroup/SlotGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scheduleRoot;

	[AutoBind("./Root/BottomGroup/PracticeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_trainButton;

	[AutoBind("./Root/BottomGroup/PracticeButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_trainButtonStateCtrl;

	[AutoBind("./Root/BottomGroup/PracticeButton/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_trainCommandCountText;

	public event Action<int> EventOnTrainCommandItemClick;

	public event Action<int> EventOnRewardCommandItemClick;

	public event Action<int> EventOnScheduleItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		FengShenEventUtil.InitPropCtrl(m_propRoot, m_propItemList);
		m_moraleCtrl = GameObjectUtility.AddControllerToGameObject<FengShenTrainMoraleItemUIController>(m_moraleRoot);
		m_trainCommandList.Clear();
		m_rewardCommandList.Clear();
		m_scheduleList.Clear();
		foreach (GameObject child in m_trainCommandRoot.GetChildren())
		{
			FengShenTrainCommandItemUIController fengShenTrainCommandItemUIController = GameObjectUtility.AddControllerToGameObject<FengShenTrainCommandItemUIController>(child);
			fengShenTrainCommandItemUIController.EventOnButtonClick += OnTrainCommandItemClick;
			m_trainCommandList.Add(fengShenTrainCommandItemUIController);
		}
		foreach (GameObject child2 in m_rewardCommandRoot.GetChildren())
		{
			FengShenRewardCommandItemUIController fengShenRewardCommandItemUIController = GameObjectUtility.AddControllerToGameObject<FengShenRewardCommandItemUIController>(child2);
			fengShenRewardCommandItemUIController.EventOnButtonClick += OnRewardCommandItemClick;
			m_rewardCommandList.Add(fengShenRewardCommandItemUIController);
		}
		int num = 0;
		foreach (GameObject child3 in m_scheduleRoot.GetChildren())
		{
			FengShenTrainScheduleItemUIController fengShenTrainScheduleItemUIController = GameObjectUtility.AddControllerToGameObject<FengShenTrainScheduleItemUIController>(child3);
			fengShenTrainScheduleItemUIController.InitItem(num);
			fengShenTrainScheduleItemUIController.EventActionOnClick += OnScheduleItemClick;
			m_scheduleList.Add(fengShenTrainScheduleItemUIController);
			num++;
		}
		foreach (GameObject child4 in m_targetSkillPropRoot.GetChildren())
		{
			if (child4.transform.name.Contains("List"))
			{
				FengShenTrainTargetSkillPropItemUIController item = GameObjectUtility.AddControllerToGameObject<FengShenTrainTargetSkillPropItemUIController>(child4);
				m_targetSkillPropList.Add(item);
			}
		}
		m_soliderWrapList.Clear();
		foreach (GameObject child5 in m_soliderRoot.GetChildren())
		{
			if (child5.transform.name.Contains("SoliderRoot"))
			{
				FlatActorWrap component = child5.GetComponent<FlatActorWrap>();
				if (component != null)
				{
					m_soliderWrapList.Add(component);
				}
			}
		}
		m_eventGroupCtrl = GameObjectUtility.AddControllerToGameObject<FengShenTrainEventGroupUIController>(m_eventRoot);
	}

	public override void Clear()
	{
		base.Clear();
		ClearRes();
	}

	public virtual void ClearRes()
	{
		foreach (GameObject spine in m_spineList)
		{
			UnityEngine.Object.Destroy(spine);
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void InitPanel(FengShenRoundInfo p1, FengShenTrainingInfo p2, int p3, List<FengShenTrainingInstructionInfo> p4, List<FengShenTrainingInstructionInfo> p5)
	{
		ClearRes();
		m_roundInfo = p1;
		m_trainInfo = p2;
		for (int i = 1; i <= m_propItemList.Count; i++)
		{
			m_propItemList.get_Item(i - 1).Init((FengShenTrainingPropertyType)i, p2.Properties.get_Item((FengShenTrainingPropertyType)i));
		}
		m_moraleCtrl.InitItem(p2.Properties.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale));
		ConfigDataFengShenRoundChiefRelationInfo relationInfo = ConfigDataFengShenRoundChiefRelationInfo.GetRelationInfo(m_roundInfo.Round, m_roundInfo.ChiefId);
		m_chiefActorWarp.SetActor(p1.ChiefId, EFlatActorRootType.FengShen);
		for (int j = 0; j < m_soliderWrapList.Count; j++)
		{
			if (j < relationInfo.Soldiers.Count)
			{
				m_soliderWrapList.get_Item(j).SetActiveSafely(p2: true);
				m_soliderWrapList.get_Item(j).SetActor(relationInfo.Soldiers.get_Item(j), EFlatActorRootType.FengShen);
			}
			else
			{
				m_soliderWrapList.get_Item(j).SetActiveSafely(p2: false);
			}
		}
		for (int k = 0; k < m_trainCommandList.Count; k++)
		{
			m_trainCommandList.get_Item(k).InitItem((k < p4.Count) ? p4.get_Item(k) : null, k);
		}
		for (int l = 0; l < m_rewardCommandList.Count; l++)
		{
			m_rewardCommandList.get_Item(l).InitItem((l < p5.Count) ? p5.get_Item(l) : null, l);
		}
		InitTargetSkill(p3);
		m_eventGroupCtrl.InitEventEffectInfo(m_trainInfo);
	}

	public void InitTargetSkill(int p1)
	{
		ConfigDataFengShenPracticeNodeInfo configDataFengShenPracticeNodeInfo = ConfigDataLoader.Instance.GetConfigDataFengShenPracticeNodeInfo(p1);
		if (p1 == 0 || configDataFengShenPracticeNodeInfo == null)
		{
			m_targetSkillStateCtrl.SetToUIStateExtra("Empty");
			{
				foreach (FengShenTrainTargetSkillPropItemUIController targetSkillProp in m_targetSkillPropList)
				{
					targetSkillProp.InitItem(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Charm, p2: true, 0);
					targetSkillProp.UpdateItem(0);
				}
				return;
			}
		}
		m_targetSkillImage.sprite = AssetUtility.GetSprite(configDataFengShenPracticeNodeInfo.NodeNormalIconResPath);
		m_targetSkillStateCtrl.SetToUIStateExtra("Normal");
		int num = 0;
		foreach (FengShenTrainTargetSkillPropItemUIController targetSkillProp2 in m_targetSkillPropList)
		{
			if (num < configDataFengShenPracticeNodeInfo.NeedTrainingProperty.Count)
			{
				FengShenTrainingProperty fengShenTrainingProperty = configDataFengShenPracticeNodeInfo.NeedTrainingProperty.get_Item(num);
				targetSkillProp2.InitItem(fengShenTrainingProperty.Type, p2: false, fengShenTrainingProperty.Value);
				targetSkillProp2.UpdateItem(m_trainInfo.Properties.get_Item(fengShenTrainingProperty.Type));
			}
			else
			{
				targetSkillProp2.InitItem(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Charm, p2: true, 0);
				targetSkillProp2.UpdateItem(0);
			}
			num++;
		}
	}

	private void CreateCharacterSpine(int p1, GameObject p2)
	{
		p2.SetActiveSafely(p2: false);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo == null)
		{
			return;
		}
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
		if (configDataCharacterShowInfo != null)
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(configDataCharacterShowInfo.Spine);
			if (asset != null)
			{
				p2.SetActiveSafely(p2: true);
				GameObject item = UnityEngine.Object.Instantiate(asset, p2.transform);
				m_spineList.Add(item);
			}
		}
	}

	public void UpdatePanel(Dictionary<FengShenTrainingPropertyType, int> p1, List<FengShenTrainingInstructionInfo> p2)
	{
		for (int i = 0; i < m_propItemList.Count; i++)
		{
			m_propItemList.get_Item(i).UpdateItem(p1.get_Item(m_propItemList.get_Item(i).PropertyType), p2: true);
		}
		m_moraleCtrl.UpdateItem(p1.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale), p2: true, m_lowMoraleTip, p4: true);
		ConfigDataFengShenEffectGroupInfo configDataFengShenEffectGroupInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectGroupInfo(m_trainInfo.UsedTrainingSkillId);
		CommonUIStateController assistantStateCtrl = m_assistantStateCtrl;
		string p3;
		if (FengShenEventUtil.IsTrainAssistLock())
		{
			p3 = "Lock";
		}
		else
		{
			p3 = ((configDataFengShenEffectGroupInfo != null) ? "Normal" : "Empty");
		}
		assistantStateCtrl.SetToUIStateExtra(p3);
		if (configDataFengShenEffectGroupInfo != null)
		{
			m_assistantImage.sprite = UIUtility.GetHeadIconWithSkin(m_roundInfo.AssistId);
			UIUtility.SetRareImg(m_assistantQualityImage, configDataFengShenEffectGroupInfo.Rarity);
			m_assistantEffectNameText.SetTextSafely(configDataFengShenEffectGroupInfo.EffectName);
		}
		for (int j = 0; j < m_scheduleList.Count; j++)
		{
			m_scheduleList.get_Item(j).UpdateItem((j < p2.Count) ? p2.get_Item(j) : null);
		}
		foreach (FengShenTrainCommandItemUIController trainCommand in m_trainCommandList)
		{
			trainCommand.UpdateItem();
		}
		foreach (FengShenRewardCommandItemUIController rewardCommand in m_rewardCommandList)
		{
			rewardCommand.UpdateItem();
		}
		int num = 0;
		foreach (FengShenTrainingInstructionInfo item in p2)
		{
			if (item != null)
			{
				num++;
			}
		}
		m_trainButtonStateCtrl.SetToUIStateExtra((num == p2.Count) ? "Normal" : "Gray");
		m_trainCommandCountText.SetTextSafely($"{num}/{p2.Count}");
	}

	public void UpdateScheduleEfficient(List<int> p1)
	{
		for (int i = 0; i < m_scheduleList.Count; i++)
		{
			if (i < p1.Count)
			{
				m_scheduleList.get_Item(i).UpdateEfficient(p1.get_Item(i));
			}
			else
			{
				m_scheduleList.get_Item(i).UpdateEfficient(0);
			}
		}
	}

	public void UpdateTrainCommandEfficientInfo(List<int> p1)
	{
		for (int i = 0; i < m_trainCommandList.Count; i++)
		{
			if (i < p1.Count)
			{
				m_trainCommandList.get_Item(i).UpdateEfficient(p1.get_Item(i));
			}
			else
			{
				m_trainCommandList.get_Item(i).UpdateEfficient(0);
			}
		}
	}

	public bool IsTrainCommandState()
	{
		return m_commandTrainStateCtrl.CheckCurrentUIState("Selected");
	}

	public void SetCommandListState(bool p1, bool p2, int p3)
	{
		m_commandTrainStateCtrl.SetToUIStateExtra(p1 ? "Selected" : "Unselect", p2);
		m_commandRewardStateCtrl.SetToUIStateExtra((!p1) ? "Selected" : "Unselect", p2);
		m_commandTrainListStateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close", p2, p3: true, (bool flag) =>
		{
			if (flag)
			{
				m_commandTrainListStateCtrl.gameObject.SetActiveSafely(p1);
			}
		});
		m_commandRewardListStateCtrl.SetToUIStateExtra((!p1) ? (Mathf.Min(p3, m_rewardCommandList.Count) + "Show") : (p3 + "Close"), p2, p3: true, (bool flag) =>
		{
			if (flag)
			{
				m_commandRewardListStateCtrl.gameObject.SetActiveSafely(!p1);
			}
		});
	}

	private void OnTrainCommandItemClick(int p1)
	{
		if (EventOnTrainCommandItemClick != null)
		{
			EventOnTrainCommandItemClick(p1);
		}
	}

	private void OnRewardCommandItemClick(int p1)
	{
		if (EventOnRewardCommandItemClick != null)
		{
			EventOnRewardCommandItemClick(p1);
		}
	}

	private void OnScheduleItemClick(int p1)
	{
		if (EventOnScheduleItemClick != null)
		{
			EventOnScheduleItemClick(p1);
		}
	}
}

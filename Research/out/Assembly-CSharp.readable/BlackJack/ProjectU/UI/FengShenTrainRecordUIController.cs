using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenTrainRecordUIController : UIControllerBase
{
	private List<FengShenTrainPropItemUIController> m_propItemList = new List<FengShenTrainPropItemUIController>();

	private FengShenTrainMoraleItemUIController m_moraleCtrl;

	private GameObjectPool<FengShenTrainRecordCommandItemUIController> m_commandItemPool = new GameObjectPool<FengShenTrainRecordCommandItemUIController>();

	private GameObjectPoolIns m_eventItemPool = new GameObjectPoolIns();

	private Dictionary<FengShenTrainingPropertyType, int> m_properties = new Dictionary<FengShenTrainingPropertyType, int>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/Detail/LeftGroup/PropRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propRoot;

	[AutoBind("./Root/Detail/LeftGroup/Morale", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_moraleRoot;

	[AutoBind("./Root/Detail/LeftGroup/HeroImageGroup/Hero1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_cheifImage;

	[AutoBind("./Root/Detail/LeftGroup/AssistGroup/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_assistantImage;

	[AutoBind("./Root/Detail/LeftGroup/AssistGroup/BoardGroup/QualityGroup/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_assistantQuailtyImage;

	[AutoBind("./Root/Detail/LeftGroup/AssistGroup/BoardGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_assistantText;

	[AutoBind("./Root/Detail/LeftGroup/AssistGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_assistantRoot;

	[AutoBind("./Root/Detail/RightGroup/ScrollView/Viewport", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_commandContentParent;

	[AutoBind("./Root/Detail/RightGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_commandContent;

	[AutoBind("./Root/Detail/RightGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_commandItemRoot;

	[AutoBind("./Root/Detail/RightGroup/ScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_commandItemObj;

	[AutoBind("./Root/Detail/RightGroup/EventGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_eventGroup;

	[AutoBind("./Root/Detail/RightGroup/EventGroup/EventLayout", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_eventItemRoot;

	[AutoBind("./Root/Detail/RightGroup/EventGroup/EventLayout/EventGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_eventItemObj;

	[AutoBind("./Root/SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skipButton;

	[AutoBind("./Root/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_backButtonStateCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		FengShenEventUtil.InitPropCtrl(m_propRoot, m_propItemList);
		m_moraleCtrl = GameObjectUtility.AddControllerToGameObject<FengShenTrainMoraleItemUIController>(m_moraleRoot);
		m_eventItemPool.Setup(m_eventItemObj, m_eventItemRoot);
		m_eventItemObj.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<FengShenTrainRecordCommandItemUIController>(m_commandItemObj);
		m_commandItemPool.Setup(m_commandItemObj, m_commandItemRoot);
		m_commandItemObj.SetActiveSafely(p2: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void InitPanel(Dictionary<FengShenTrainingPropertyType, int> p1, FengShenRoundInfo p2)
	{
		m_eventGroup.SetActiveSafely(p2: false);
		m_backButtonStateCtrl.SetToUIStateExtra("Close", p2: true);
		m_properties.Clear();
		foreach (KeyValuePair<FengShenTrainingPropertyType, int> item in p1)
		{
			m_properties.set_Item(item.Key, item.Value);
		}
		ConfigDataFengShenRoundChiefRelationInfo relationInfo = ConfigDataFengShenRoundChiefRelationInfo.GetRelationInfo(p2.Round, p2.ChiefId);
		m_cheifImage.sprite = AssetUtility.GetSprite(relationInfo.RecordImage);
		ConfigDataFengShenEffectGroupInfo configDataFengShenEffectGroupInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectGroupInfo(p2.TrainingInfo.UsedTrainingSkillId);
		m_assistantRoot.SetActiveSafely(configDataFengShenEffectGroupInfo != null);
		if (configDataFengShenEffectGroupInfo != null)
		{
			m_assistantImage.sprite = UIUtility.GetHeadIconWithSkin(p2.AssistId);
			UIUtility.SetRareImg(m_assistantQuailtyImage, configDataFengShenEffectGroupInfo.Rarity);
			m_assistantText.SetTextSafely(configDataFengShenEffectGroupInfo.EffectName);
		}
		for (int i = 0; i < m_propItemList.Count; i++)
		{
			FengShenTrainingPropertyType fengShenTrainingPropertyType = (FengShenTrainingPropertyType)(m_propItemList.Count - i);
			m_propItemList.get_Item(i).Init(fengShenTrainingPropertyType, p1.get_Item(fengShenTrainingPropertyType));
		}
		m_moraleCtrl.InitItem(p1.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale));
		m_commandItemPool.Deactive();
		m_eventItemPool.Deactive();
		m_skipButton.SetActiveSafely(FengShenTrainRecordUITask.CanSkipRecord());
		StopAllCoroutines();
	}

	public void PlaySingleCommand(int p1, Dictionary<FengShenTrainingPropertyType, int> p2, Dictionary<FengShenTrainingPropertyType, int> p3)
	{
		bool p4 = false;
		FengShenTrainRecordCommandItemUIController fengShenTrainRecordCommandItemUIController = m_commandItemPool.Allocate(out p4);
		if (p4)
		{
			fengShenTrainRecordCommandItemUIController.Init();
		}
		fengShenTrainRecordCommandItemUIController.UpdatePropItem(p1, GetPropertyChangeList(p2, p3), p3: false);
		for (int i = 0; i < m_propItemList.Count; i++)
		{
			m_propItemList.get_Item(i).UpdateItem(p3.get_Item(m_propItemList.get_Item(i).PropertyType), p2: true);
		}
		m_moraleCtrl.UpdateItem(p3.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale), p2: false, null, p4: true);
		MoveContentToEnd();
	}

	private void MoveContentToEnd(float p1 = 0f)
	{
		StopAllCoroutines();
		StartCoroutine(DoMoveContentToEnd(p1));
	}

	private IEnumerator DoMoveContentToEnd(float p1 = 0f)
	{
		yield return null;
		while (!gameObject.activeSelf)
		{
			yield return null;
		}
		yield return null;
		if (m_commandContent.rect.height <= m_commandContentParent.rect.height)
		{
			Vector2 anchoredPosition = m_commandContent.anchoredPosition;
			anchoredPosition.y = 0f;
			m_commandContent.anchoredPosition = anchoredPosition;
			yield break;
		}
		float startPosY = m_commandContent.anchoredPosition.y;
		float entPosY = m_commandContent.rect.height - m_commandContentParent.rect.height;
		float time = 0f;
		while (time <= p1)
		{
			time += Time.deltaTime;
			yield return null;
		}
		float totalTime = 0.8f;
		time = 0f;
		while (time <= totalTime)
		{
			time += Time.deltaTime;
			float num = Mathf.Clamp01(time / totalTime);
			float y = Mathf.Lerp(startPosY, entPosY, num);
			Vector2 anchoredPosition2 = m_commandContent.anchoredPosition;
			anchoredPosition2.y = y;
			m_commandContent.anchoredPosition = anchoredPosition2;
			yield return null;
		}
	}

	public void CreateEventTip(int p1)
	{
		m_eventGroup.SetActiveSafely(p2: true);
		bool p2 = false;
		Text componentInChildren = m_eventItemPool.Allocate(out p2).GetComponentInChildren<Text>();
		if (componentInChildren != null)
		{
			ConfigDataFengShenTrainingInstructionInfo configDataFengShenTrainingInstructionInfo = ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(p1);
			componentInChildren.SetTextSafely(configDataFengShenTrainingInstructionInfo.Name);
		}
	}

	public void PlayEnd()
	{
		bool p = false;
		FengShenTrainRecordCommandItemUIController fengShenTrainRecordCommandItemUIController = m_commandItemPool.Allocate(out p);
		if (p)
		{
			fengShenTrainRecordCommandItemUIController.Init();
		}
		fengShenTrainRecordCommandItemUIController.UpdateEndItem();
		MoveContentToEnd();
	}

	public void StopAllEffect()
	{
		for (int i = 1; i < m_propItemList.Count; i++)
		{
			m_propItemList.get_Item(i).StopAllCoroutines();
		}
		m_moraleCtrl.StopAllCoroutines();
	}

	public void CompRecord(FengShenTrainingInfo p1, List<Dictionary<FengShenTrainingPropertyType, int>> p2, float p3 = 0f)
	{
		m_eventGroup.SetActiveSafely(p2: false);
		m_commandItemPool.Deactive();
		m_eventItemPool.Deactive();
		for (int i = 0; i < m_propItemList.Count; i++)
		{
			m_propItemList.get_Item(i).UpdateItem(p1.Properties.get_Item(m_propItemList.get_Item(i).PropertyType));
		}
		m_moraleCtrl.UpdateItem(p1.Properties.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale), p2: false, null);
		int num = 1;
		foreach (FengShenTrainingExecInstructionInfo execInstructionInfo in p1.ExecInstructionInfos)
		{
			bool p4 = false;
			FengShenTrainRecordCommandItemUIController fengShenTrainRecordCommandItemUIController = m_commandItemPool.Allocate(out p4);
			if (p4)
			{
				fengShenTrainRecordCommandItemUIController.Init();
			}
			fengShenTrainRecordCommandItemUIController.UpdatePropItem(execInstructionInfo.Id, (num < p2.Count) ? GetPropertyChangeList(p2.get_Item(num - 1), p2.get_Item(num)) : null);
			num++;
			if (execInstructionInfo.IsTrainingEvent)
			{
				m_eventGroup.SetActiveSafely(p2: true);
				p4 = false;
				Text componentInChildren = m_eventItemPool.Allocate(out p4).GetComponentInChildren<Text>();
				if (componentInChildren != null)
				{
					ConfigDataFengShenTrainingInstructionInfo configDataFengShenTrainingInstructionInfo = ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(execInstructionInfo.Id);
					componentInChildren.SetTextSafely(configDataFengShenTrainingInstructionInfo.Name);
				}
			}
		}
		bool p5 = false;
		FengShenTrainRecordCommandItemUIController fengShenTrainRecordCommandItemUIController2 = m_commandItemPool.Allocate(out p5);
		if (p5)
		{
			fengShenTrainRecordCommandItemUIController2.Init();
		}
		fengShenTrainRecordCommandItemUIController2.UpdateEndItem();
		SetEndState();
		MoveContentToEnd(p3);
	}

	public void SetEndState()
	{
		m_skipButton.SetActiveSafely(p2: false);
		m_backButtonStateCtrl.SetToUIStateExtra("Show");
	}

	private List<FengShenTrainingPropertyInfo> GetPropertyChangeList(Dictionary<FengShenTrainingPropertyType, int> p1, Dictionary<FengShenTrainingPropertyType, int> p2)
	{
		List<FengShenTrainingPropertyInfo> list = new List<FengShenTrainingPropertyInfo>();
		foreach (KeyValuePair<FengShenTrainingPropertyType, int> item in p2)
		{
			if (!p1.ContainsKey(item.Key))
			{
				list.Add(new FengShenTrainingPropertyInfo
				{
					Key = item.Key,
					Value = item.Value
				});
			}
			else if (p1.get_Item(item.Key) != item.Value)
			{
				list.Add(new FengShenTrainingPropertyInfo
				{
					Key = item.Key,
					Value = item.Value - p1.get_Item(item.Key)
				});
			}
		}
		return list;
	}
}

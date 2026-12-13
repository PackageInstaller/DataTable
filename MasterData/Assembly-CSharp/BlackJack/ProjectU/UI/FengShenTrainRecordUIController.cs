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
		m_eventItemObj.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<FengShenTrainRecordCommandItemUIController>(m_commandItemObj);
		m_commandItemPool.Setup(m_commandItemObj, m_commandItemRoot);
		m_commandItemObj.SetActiveSafely(_1: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void InitPanel(Dictionary<FengShenTrainingPropertyType, int> _1, FengShenRoundInfo _1)
	{
		m_eventGroup.SetActiveSafely(_1: false);
		m_backButtonStateCtrl.SetToUIStateExtra("Close", true);
		m_properties.Clear();
		foreach (KeyValuePair<FengShenTrainingPropertyType, int> item in _1)
		{
			m_properties.set_Item(item.Key, item.Value);
		}
		ConfigDataFengShenRoundChiefRelationInfo relationInfo = ConfigDataFengShenRoundChiefRelationInfo.GetRelationInfo(_1.Round, _1.ChiefId);
		m_cheifImage.sprite = AssetUtility.GetSprite(relationInfo.RecordImage);
		ConfigDataFengShenEffectGroupInfo configDataFengShenEffectGroupInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectGroupInfo(_1.TrainingInfo.UsedTrainingSkillId);
		m_assistantRoot.SetActiveSafely(configDataFengShenEffectGroupInfo != null);
		if (configDataFengShenEffectGroupInfo != null)
		{
			m_assistantImage.sprite = UIUtility.GetHeadIconWithSkin(_1.AssistId);
			UIUtility.SetRareImg(m_assistantQuailtyImage, configDataFengShenEffectGroupInfo.Rarity);
			m_assistantText.SetTextSafely(configDataFengShenEffectGroupInfo.EffectName);
		}
		for (int i = 0; i < m_propItemList.Count; i++)
		{
			FengShenTrainingPropertyType fengShenTrainingPropertyType = (FengShenTrainingPropertyType)(m_propItemList.Count - i);
			m_propItemList.get_Item(i).Init(fengShenTrainingPropertyType, _1.get_Item(fengShenTrainingPropertyType));
		}
		m_moraleCtrl.InitItem(_1.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale));
		m_commandItemPool.Deactive();
		m_eventItemPool.Deactive();
		m_skipButton.SetActiveSafely(FengShenTrainRecordUITask.CanSkipRecord());
		StopAllCoroutines();
	}

	public void PlaySingleCommand(int _1, Dictionary<FengShenTrainingPropertyType, int> _1, Dictionary<FengShenTrainingPropertyType, int> _1)
	{
		bool _2 = false;
		FengShenTrainRecordCommandItemUIController fengShenTrainRecordCommandItemUIController = m_commandItemPool.Allocate(out _2);
		if (_2)
		{
			fengShenTrainRecordCommandItemUIController.Init();
		}
		fengShenTrainRecordCommandItemUIController.UpdatePropItem(_1, GetPropertyChangeList(_1, _1), _1: false);
		for (int i = 0; i < m_propItemList.Count; i++)
		{
			m_propItemList.get_Item(i).UpdateItem(_1.get_Item(m_propItemList.get_Item(i).PropertyType), _1: true);
		}
		m_moraleCtrl.UpdateItem(_1.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale), _1: false, null, _1: true);
		MoveContentToEnd();
	}

	private void MoveContentToEnd(float _1 = 0f)
	{
		StopAllCoroutines();
		StartCoroutine(DoMoveContentToEnd(_1));
	}

	private IEnumerator DoMoveContentToEnd(float _1 = 0f)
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
		while (time <= _1)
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

	public void CreateEventTip(int _1)
	{
		m_eventGroup.SetActiveSafely(_1: true);
		bool _2 = false;
		Text componentInChildren = m_eventItemPool.Allocate(out _2).GetComponentInChildren<Text>();
		if (componentInChildren != null)
		{
			ConfigDataFengShenTrainingInstructionInfo configDataFengShenTrainingInstructionInfo = ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(_1);
			componentInChildren.SetTextSafely(configDataFengShenTrainingInstructionInfo.Name);
		}
	}

	public void PlayEnd()
	{
		bool  = false;
		FengShenTrainRecordCommandItemUIController fengShenTrainRecordCommandItemUIController = m_commandItemPool.Allocate(out );
		if ()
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

	public void CompRecord(FengShenTrainingInfo _1, List<Dictionary<FengShenTrainingPropertyType, int>> _1, float _1 = 0f)
	{
		m_eventGroup.SetActiveSafely(_1: false);
		m_commandItemPool.Deactive();
		m_eventItemPool.Deactive();
		for (int i = 0; i < m_propItemList.Count; i++)
		{
			m_propItemList.get_Item(i).UpdateItem(_1.Properties.get_Item(m_propItemList.get_Item(i).PropertyType));
		}
		m_moraleCtrl.UpdateItem(_1.Properties.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale), _1: false, null);
		int num = 1;
		foreach (FengShenTrainingExecInstructionInfo execInstructionInfo in _1.ExecInstructionInfos)
		{
			bool _2 = false;
			FengShenTrainRecordCommandItemUIController fengShenTrainRecordCommandItemUIController = m_commandItemPool.Allocate(out _2);
			if (_2)
			{
				fengShenTrainRecordCommandItemUIController.Init();
			}
			fengShenTrainRecordCommandItemUIController.UpdatePropItem(execInstructionInfo.Id, (num < _1.Count) ? GetPropertyChangeList(_1.get_Item(num - 1), _1.get_Item(num)) : null);
			num++;
			if (execInstructionInfo.IsTrainingEvent)
			{
				m_eventGroup.SetActiveSafely(_1: true);
				_2 = false;
				Text componentInChildren = m_eventItemPool.Allocate(out _2).GetComponentInChildren<Text>();
				if (componentInChildren != null)
				{
					ConfigDataFengShenTrainingInstructionInfo configDataFengShenTrainingInstructionInfo = ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(execInstructionInfo.Id);
					componentInChildren.SetTextSafely(configDataFengShenTrainingInstructionInfo.Name);
				}
			}
		}
		bool _3 = false;
		FengShenTrainRecordCommandItemUIController fengShenTrainRecordCommandItemUIController2 = m_commandItemPool.Allocate(out _3);
		if (_3)
		{
			fengShenTrainRecordCommandItemUIController2.Init();
		}
		fengShenTrainRecordCommandItemUIController2.UpdateEndItem();
		SetEndState();
		MoveContentToEnd(_1);
	}

	public void SetEndState()
	{
		m_skipButton.SetActiveSafely(_1: false);
		m_backButtonStateCtrl.SetToUIStateExtra("Show");
	}

	private List<FengShenTrainingPropertyInfo> GetPropertyChangeList(Dictionary<FengShenTrainingPropertyType, int> _1, Dictionary<FengShenTrainingPropertyType, int> _1)
	{
		List<FengShenTrainingPropertyInfo> list = new List<FengShenTrainingPropertyInfo>();
		foreach (KeyValuePair<FengShenTrainingPropertyType, int> item in _1)
		{
			if (!_1.ContainsKey(item.Key))
			{
				list.Add(new FengShenTrainingPropertyInfo
				{
					Key = item.Key,
					Value = item.Value
				});
			}
			else if (_1.get_Item(item.Key) != item.Value)
			{
				list.Add(new FengShenTrainingPropertyInfo
				{
					Key = item.Key,
					Value = item.Value - _1.get_Item(item.Key)
				});
			}
		}
		return list;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class FestivalSpUIController : UIControllerBase
{
	public List<FestivalUIItemController> m_itemUICtrls = new List<FestivalUIItemController>();

	public GameObjectPool<FestivalUIItemCharNameController> m_charNamePool = new GameObjectPool<FestivalUIItemCharNameController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./HeadInfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_headInfoGroup;

	[AutoBind("./HeadInfoGroup/NoticeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_noticeGroup;

	[AutoBind("./HeadInfoGroup/ExperienceText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_experienceText;

	[AutoBind("./HeadInfoGroup/ExperienceText/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_experienceInfoTxt;

	[AutoBind("./HeadInfoGroup/ExpBar", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_expBar;

	[AutoBind("./HeadInfoGroup/ExpBar/BloodText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bloodText;

	[AutoBind("./HeadInfoGroup/ExperienceText/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	[AutoBind("./HeadInfoGroup/ExperienceText/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playNameTxt;

	[AutoBind("./HeadInfoGroup/ExperienceText/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textNum;

	[AutoBind("./HeadInfoGroup/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_redMark;

	[AutoBind("./Entrys", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_springItemGroup;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainedButton;

	[AutoBind("./NameTextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nameTextGroup;

	[AutoBind("./NameTextGroup/NamePrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_namePrefab;

	public event Action<FestivalUIItemBaseController> EventFunType;

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		UpdateObjTitle();
		UpdateBottomUI();
		UpdateCharName();
	}

	public void UpdateRedPoint()
	{
		foreach (FestivalUIItemController itemUICtrl in m_itemUICtrls)
		{
			itemUICtrl.UpdateRedPoint();
		}
	}

	public void UpdateObjTitle()
	{
		foreach (FestivalUIItemController itemUICtrl in m_itemUICtrls)
		{
			itemUICtrl.ShowItem();
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_explainedButton.onClick.AddListener(OnExplaintionCb);
		for (int i = 0; i < m_springItemGroup.transform.childCount; i++)
		{
			FestivalUIItemController festivalUIItemController = GameObjectUtility.AddControllerToGameObject<FestivalUIItemController>(m_springItemGroup.transform.GetChild(i).gameObject);
			festivalUIItemController.OnClickCb = CtrlOnOnClickCb;
			m_itemUICtrls.Add(festivalUIItemController);
		}
		m_charNamePool.Setup(m_namePrefab, m_nameTextGroup);
	}

	private void OnExplaintionCb()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SpringFestival);
	}

	private void UpdateBottomUI()
	{
		ILBSpringFestivalOperationalBase festivalInfo = FestivalUtility.GetFestivalInfo();
		if (festivalInfo == null)
		{
			Debug.LogError("================ UpdateBottomUI UpdateBottomUI");
			return;
		}
		int num = festivalInfo._0024rje();
		int maxLevel = ConfigDataFestiveValueInfo.GetMaxLevel(num);
		ConfigDataFestiveValueInfo config = ConfigDataFestiveValueInfo.GetConfig(num, festivalInfo._0024sje());
		string text = config.Name + "(" + festivalInfo._0024sje() + "/" + maxLevel + ")";
		m_textNum.text = text;
		Debug.LogWarning("info.GetFestiveValue()  " + festivalInfo._0024Rje());
		m_expBar.value = 0f;
		if (festivalInfo._0024sje() == maxLevel)
		{
			ConfigDataSpringFestivalInfo configDataSpringFestivalInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(num);
			m_bloodText.text = festivalInfo._0024Rje() + "/" + configDataSpringFestivalInfo.DecorateBoxNeedFestiveValue;
			float value = ((configDataSpringFestivalInfo.DecorateBoxNeedFestiveValue > 0) ? Mathf.Clamp01((float)festivalInfo._0024Rje() / (float)configDataSpringFestivalInfo.DecorateBoxNeedFestiveValue) : 0f);
			m_expBar.value = value;
			m_experienceInfoTxt.SetTextSafely(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SpringExperienceInfo1));
		}
		else
		{
			m_bloodText.text = festivalInfo._0024Rje() + "/" + config.NeedFestiveValue;
			float value2 = ((config.NeedFestiveValue > 0) ? Mathf.Clamp01((float)festivalInfo._0024Rje() / (float)config.NeedFestiveValue) : 0f);
			m_expBar.value = value2;
			m_experienceInfoTxt.SetTextSafely(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SpringExperienceInfo0));
		}
		bool flag = FestivalUtility.CanReceiveReward(out var _);
		CommonUIStateController component = m_headInfoGroup.GetComponent<CommonUIStateController>();
		if ((bool)component)
		{
			component.SetToUIStateExtra(flag ? "CanGot" : "Normal");
		}
		m_redMark.SetActiveSafely(flag);
		IEnumerable<ReceiveWordInfo> enumerable = GameStaticVar.gamePlayer._0024RuD();
		bool flag2 = enumerable == null || !enumerable.Any();
		FestivalUIItemBaseController wordItem = GetWordItem();
		wordItem.SetActiveSafely(!flag2);
		if (!flag2 && null != wordItem)
		{
			wordItem.ShowStandByState();
		}
	}

	private void CtrlOnOnClickCb(FestivalUIItemBaseController _1)
	{
		if (EventFunType != null)
		{
			EventFunType(_1);
		}
	}

	private void UpdateCharName()
	{
		List<ReceiveWordInfo> list = GameStaticVar.gamePlayer._0024RuD().ToList();
		m_charNamePool.Deactive();
		bool flag = false;
		foreach (ReceiveWordInfo item in list)
		{
			bool  = false;
			string text;
			if (item.m_source == ReceiveWordSource.System && !flag)
			{
				text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_SpringFestivalTip5);
				flag = true;
			}
			else
			{
				UserSummary userById = FestivalStaticVar.GetUserById(item.m_friendUserId);
				if (userById == null)
				{
					continue;
				}
				text = userById.Name;
			}
			m_charNamePool.Allocate(out ).ShowName(text);
		}
	}

	private FestivalUIItemBaseController GetWordItem()
	{
		foreach (FestivalUIItemController itemUICtrl in m_itemUICtrls)
		{
			if (itemUICtrl.EntryParam.Equals(FestivalSubEntryParamInstance.WordsAuspiciousV1))
			{
				return itemUICtrl;
			}
		}
		return null;
	}
}

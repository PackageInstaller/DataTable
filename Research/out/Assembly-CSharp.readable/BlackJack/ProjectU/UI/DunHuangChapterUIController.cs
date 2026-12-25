using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DunHuangChapterUIController : UIControllerBase
{
	public CommonUIStateController m_mainUIState;

	public ButtonEx[] m_chapterBtnList;

	public DunHuangChapterStageBtnUI[] m_stageBtnList;

	public int m_currentChapterIndex;

	public WaitForSeconds m_wait = new WaitForSeconds(0.1f);

	[AutoBind("./Root/LeftTopGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/FirstChapter", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_firstChapter;

	[AutoBind("./Root/SecondChapter", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_secondChapter;

	[AutoBind("./Root/ThirdChapter", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_thirdChapter;

	[AutoBind("./Root/ChapterButtonGroup/Chapter1-6", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_chapter1_6;

	[AutoBind("./Root/ChapterButtonGroup/Chapter1-6/Chapter1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_stageBtnTemplate;

	[AutoBind("./Root/QiChengButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_qiChengButton;

	[AutoBind("./Root/QiChengButton/ui_icon_qicheng_Graphic_Prefab", AutoBindAttribute.InitState.NotInit, false)]
	private SpineActor m_qiChengUIState;

	[AutoBind("./Root/QiChengButton/Energy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_energy;

	[AutoBind("./Root/QiChengButton/Energy/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyValueText;

	[AutoBind("./Root/PaintingRepairButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_repairBtn;

	[AutoBind("./Root/RightTopChapterGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelNameText;

	[AutoBind("./Root/RightTopChapterGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chapterNametext;

	public event Action<int, int> EventOnStageBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUIState = GetComponent<CommonUIStateController>();
		m_chapterBtnList = new ButtonEx[3] { m_firstChapter, m_secondChapter, m_thirdChapter };
		m_stageBtnTemplate.SetActiveSafely(p2: false);
		ConfigDataUnrealSeaSetting p = null;
		List<ConfigDataUnrealSeaInfo> confList = DunHuangHelper.GetConfList(ref p);
		if (confList != null)
		{
			m_stageBtnList = new DunHuangChapterStageBtnUI[confList.Count];
			for (int i = 0; i < confList.Count; i++)
			{
				int iD = confList.get_Item(i).ID;
				ConfigDataDunHuangUIComplement uiConfig = ConfigDataLoader.Instance.GetConfigDataDunHuangUIComplement(iD);
				DunHuangChapterStageBtnUI dunHuangChapterStageBtnUI = GameObjectUtility.AddControllerToGameObject<DunHuangChapterStageBtnUI>(UnityEngine.Object.Instantiate(m_stageBtnTemplate, m_chapter1_6.transform));
				int stageIndex = i + 1;
				dunHuangChapterStageBtnUI.m_btn.OnClick.AddListener(() =>
				{
					int chpaterIndex = uiConfig.ChpaterIndex;
					if (EventOnStageBtnClick != null)
					{
						EventOnStageBtnClick(chpaterIndex, stageIndex);
					}
				});
				m_stageBtnList[i] = dunHuangChapterStageBtnUI;
			}
		}
		else
		{
			Debug.LogError("OnBindFiledsCompleted dunhuangStageConfig is NULL");
		}
		m_qiChengUIState.Init();
		m_qiChengUIState.Play("qicheng", 0f, p3: true);
	}

	public UIProcess ShowMainUI(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void InitUIState()
	{
		ConfigDataUnrealSeaSetting p = null;
		List<ConfigDataUnrealSeaInfo> confList = DunHuangHelper.GetConfList(ref p);
		if (confList != null)
		{
			for (int i = 0; i < confList.Count; i++)
			{
				if (m_stageBtnList.Length > i)
				{
					m_stageBtnList[i].RefreshUI(confList.get_Item(i).ID);
					m_stageBtnList[i].SetActiveSafely(p2: false);
				}
			}
			ILBOperationalActivityBase activityInfo = DunHuangHelper.GetActivityInfo();
			for (int j = 0; j < m_chapterBtnList.Length; j++)
			{
				int p2 = 0;
				int p3 = 0;
				DunHuangHelper.GetFirstStageIndexByChapterIndex(j + 1, out p2);
				bool flag = activityInfo != null && GameStaticVar.gamePlayer._0024Rae(activityInfo._0024eke(), p2, out p3);
				m_chapterBtnList[j].GetComponent<CommonUIStateController>().SetToUIStateExtra(flag ? "Unselected" : "Lock", p2: true);
			}
		}
		else
		{
			Debug.LogError("InitUIState dunhuangStageConfig is NULL");
		}
		m_currentChapterIndex = -1;
	}

	public void RefreshUI(int p1, int p2)
	{
		Debug.Log($"chapterIndex: {p1}, stageIndex: {p2}");
		m_stageBtnTemplate.SetActiveSafely(p2: false);
		for (int i = 0; i < m_chapterBtnList.Length; i++)
		{
			if (!m_chapterBtnList[i].GetComponent<CommonUIStateController>().CheckCurrentUIState("Lock"))
			{
				if (p1 - 1 == i)
				{
					m_chapterBtnList[i].GetComponent<CommonUIStateController>().SetToUIStateExtra("Selected", p2: false, p3: false);
				}
				else
				{
					m_chapterBtnList[i].GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselected", p2: false, p3: false);
				}
			}
		}
		for (int j = 0; j < m_stageBtnList.Length; j++)
		{
			m_stageBtnList[j].SetSelect(p2 - 1 == j);
		}
		if (p1 != m_currentChapterIndex)
		{
			DunHuangChapterStageBtnUI[] stageBtnList = m_stageBtnList;
			for (int k = 0; k < stageBtnList.Length; k++)
			{
				stageBtnList[k].SetActiveSafely(p2: false);
			}
			StartCoroutine(ShowChapterStageBtn(p1));
		}
		m_currentChapterIndex = p1;
	}

	private IEnumerator ShowChapterStageBtn(int p1)
	{
		Dictionary<int, ConfigDataDunHuangUIComplement> dunhuangUIConfigDic = ConfigDataLoader.Instance.GetAllConfigDataDunHuangUIComplement();
		ConfigDataUnrealSeaSetting p2 = null;
		List<ConfigDataUnrealSeaInfo> unrealSeaConfigList = DunHuangHelper.GetConfList(ref p2);
		UIManager.Instance.GlobalUIInputEnable("ShowChapterStageBtn", p2: false);
		if (unrealSeaConfigList != null)
		{
			for (int i = 0; i < unrealSeaConfigList.Count; i++)
			{
				if (dunhuangUIConfigDic.get_Item(unrealSeaConfigList.get_Item(i).ID).ChpaterIndex == p1)
				{
					m_stageBtnList[i].SetActiveSafely(p2: true);
					m_stageBtnList[i].Show();
					yield return m_wait;
				}
			}
		}
		UIManager.Instance.GlobalUIInputEnable("ShowChapterStageBtn", p2: true);
	}

	private void OnDisable()
	{
		UIManager.Instance.GlobalUIInputEnable("ShowChapterStageBtn", p2: true);
	}
}

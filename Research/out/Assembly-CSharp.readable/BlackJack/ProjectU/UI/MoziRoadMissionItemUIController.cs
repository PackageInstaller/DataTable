using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MoziRoadMissionItemUIController : UIControllerBase
{
	public Action<MoziRoadMissionItemUIController, int> EventOnUIItemUpdate;

	public Action<int> EventOnGetBtnClick;

	public Action<int> EventOnGoBtnClick;

	private int m_itemIndex;

	private int m_missionConfigId;

	private ConfigDataMissionInfo m_missionInfo;

	private ILBGamePlayerProcessingMissionBase m_mission;

	private static string s_profressValueFormat = "<size=40><color=#F19149FF>{0}</color></size>/{1}";

	private List<CommonItemIconUIController> m_itemCtrlList = new List<CommonItemIconUIController>();

	[AutoBind("./GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_getBtn;

	[AutoBind("./GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_getBtnState;

	[AutoBind("./GetImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_getImage;

	[AutoBind("./GetImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_getImageState;

	[AutoBind("./GoToButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_gotoBtn;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./ProgressGroup/ProgessBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressBar;

	[AutoBind("./ProgressGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_progressValueText;

	[AutoBind("./Daliy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_DailyObj;

	[AutoBind("./ItemGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1;

	[AutoBind("./ItemGroup/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2;

	[AutoBind("./ItemGroup/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy3;

	public int ItemIndex => m_itemIndex;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GetComponent<PoolObject>().EventOnScrollCellIndex += ScrollCellIndex;
		SetButtonClickListener("m_getBtn", OnGetBtnClick);
		SetButtonClickListener("m_gotoBtn", OnGotoBtnClick);
		m_itemCtrlList.Clear();
		InitItemCtrl(m_itemDummy1);
		InitItemCtrl(m_itemDummy2);
		InitItemCtrl(m_itemDummy3);
	}

	public void UpdateView(ILBGamePlayerProcessingMissionBase p1)
	{
		m_mission = p1;
		m_missionConfigId = p1._0024Hje();
		m_missionInfo = p1._0024Gje();
		RefreshInfo();
		RefreshDropItem();
		RefreshProgressBar();
	}

	public void UpdateView(ConfigDataMissionInfo p1)
	{
		m_mission = null;
		m_missionInfo = p1;
		m_missionConfigId = p1.ID;
		RefreshInfo();
		RefreshDropItem();
		RefreshProgressBar();
	}

	private void RefreshInfo()
	{
		if (m_missionInfo != null)
		{
			m_titleText.text = ConfigDataUtils._0024Shb(m_missionInfo.TitleStrKey);
			float num = 0f;
			Font font = m_descText.font;
			string text = ConfigDataUtils._0024Shb(m_missionInfo.DescStrKey);
			UnityEngine.CharacterInfo info = default;
			font.RequestCharactersInTexture(text, m_descText.fontSize, m_descText.fontStyle);
			string text2 = text;
			for (int i = 0; i < text2.Length; i++)
			{
				char ch = text2.get_Chars(i);
				font.GetCharacterInfo(ch, out info, m_descText.fontSize);
				num += (float)info.advance;
			}
			m_descText.alignment = ((num > m_descText.gameObject.GetComponent<RectTransform>().sizeDelta.x) ? TextAnchor.MiddleLeft : TextAnchor.MiddleRight);
			m_descText.text = text;
			m_DailyObj.SetActive(m_missionInfo.MissionType == MissionType.MissionType_MoziDaily || m_missionInfo.IsWeekly);
		}
	}

	private void RefreshDropItem()
	{
		UIUtility.RefreshItemCtrlListByDropGroup(m_itemCtrlList, GameStaticVar.gamePlayer._0024UYD(m_missionConfigId), p3: true);
	}

	private void RefreshProgressBar()
	{
		int num = ((m_missionInfo == null) ? 1 : m_missionInfo._0024zJb(0));
		int num2 = ((m_mission != null) ? m_mission._0024Ije() : num);
		bool flag = m_mission != null && m_mission._0024ije();
		bool flag2 = m_mission == null;
		m_progressValueText.text = string.Format(s_profressValueFormat, Mathf.Min(num2, num), num);
		if (flag2)
		{
			m_progressBar.fillAmount = 1f;
			m_getBtnState.SetActiveSafely(p2: false);
			m_getImageState.SetActiveSafely(p2: true);
			m_getImageState.SetToUIStateExtra(UnityEngine.Random.Range(1, 4).ToString());
			m_gotoBtn.SetActiveSafely(p2: false);
			return;
		}
		float value = ((num > 0) ? ((float)num2 / (float)num) : 1f);
		m_progressBar.fillAmount = Mathf.Clamp01(value);
		m_getImageState.SetActiveSafely(p2: false);
		if (flag)
		{
			m_getBtnState.SetActiveSafely(p2: true);
			m_getBtnState.SetToUIStateExtra("Normal");
			m_getBtn.interactable = true;
			m_gotoBtn.SetActiveSafely(p2: false);
		}
		else if (m_missionInfo == null || m_missionInfo.GoToFunction == GameFunctionType.GameFunctionType_None)
		{
			m_getBtnState.SetActiveSafely(p2: true);
			m_getBtnState.SetToUIStateExtra("Grey");
			m_getBtn.interactable = false;
			m_gotoBtn.SetActiveSafely(p2: false);
		}
		else
		{
			m_getBtnState.SetActiveSafely(p2: false);
			m_gotoBtn.SetActiveSafely(p2: true);
		}
	}

	private void InitItemCtrl(GameObject p1)
	{
		m_itemCtrlList.Add(UIUtility.AttachCommonItemIconCtrl(p1.transform, p2: true, p3: false));
	}

	private void ScrollCellIndex(int p1)
	{
		m_itemIndex = p1;
		if (EventOnUIItemUpdate != null)
		{
			EventOnUIItemUpdate(this, p1);
		}
	}

	private void OnGetBtnClick(UIControllerBase p1)
	{
		if (UIControllerBase.CheckAndUpdateCurrFrameButtonClickStateInfo() && EventOnGetBtnClick != null)
		{
			EventOnGetBtnClick(m_missionConfigId);
		}
	}

	private void OnGotoBtnClick(UIControllerBase p1)
	{
		if (UIControllerBase.CheckAndUpdateCurrFrameButtonClickStateInfo() && EventOnGoBtnClick != null)
		{
			EventOnGoBtnClick(m_missionConfigId);
		}
	}
}

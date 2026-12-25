using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameFaBaoSelItemCtrl : UIControllerBase
{
	public ConfigDataTearlessGateFaBaoFacultyInfo m_faBaoInfo;

	public ConfigDataFaBaoInfo m_fabaoConf;

	public Action<FlopGameFaBaoSelItemCtrl> OnClickReward;

	public FaBaoActor m_faBaoActor;

	protected SpineActor m_spineActor;

	public bool IsUnlock;

	public bool m_isSel;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./TitleGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./ChooseGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_chooseGroup;

	[AutoBind("./FX", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fX;

	public void ShowView(ConfigDataTearlessGateFaBaoFacultyInfo p1)
	{
		m_faBaoInfo = p1;
		m_faBaoActor = GameStaticVar.gamePlayer._0024YtD(m_faBaoInfo.ID) as FaBaoActor;
		IsUnlock = m_faBaoActor != null && m_faBaoActor._0024rOC();
		ShowInternal();
	}

	public void SetSelect(bool p1)
	{
		m_isSel = p1;
		m_fX.SetActiveSafely(p1);
	}

	public void SetSelected(bool p1)
	{
		m_chooseGroup.SetActiveSafely(p1);
	}

	protected override void OnBindFiledsCompleted()
	{
		m_btn.onClick.AddListener(OnItemClick);
		base.OnBindFiledsCompleted();
	}

	private void ShowInternal()
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(m_faBaoInfo.ID);
		int num = 0;
		foreach (int missionId in m_faBaoInfo.MissionIds)
		{
			if (GameStaticVar.gamePlayer._0024tyD(missionId))
			{
				num++;
			}
		}
		m_stateCtrl.SetToUIStateExtra(IsUnlock ? "Normal" : "Grey");
		m_numText.text = $"{num}/{m_faBaoInfo.MissionIds.Count}";
		if (m_spineActor == null)
		{
			m_spineActor = FaBaoUtility.CreateSpine(configDataFaBaoInfo.Spine, m_iconImage.gameObject);
		}
		m_spineActor.SetColor(IsUnlock ? Color.white : Color.gray);
		m_nameText.text = configDataFaBaoInfo.Name;
		SetSelect(p1: false);
	}

	private void OnItemClick()
	{
		if (OnClickReward != null)
		{
			OnClickReward(this);
		}
	}
}

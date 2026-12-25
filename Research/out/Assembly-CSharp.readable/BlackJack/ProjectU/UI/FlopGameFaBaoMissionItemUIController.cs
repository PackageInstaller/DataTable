using System;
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

public class FlopGameFaBaoMissionItemUIController : UIControllerBase
{
	private int m_itemIndex;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleTxt;

	[AutoBind("./ContentText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_contentTxt;

	[AutoBind("./ConditionText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_conditionTxt;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_progressTxt;

	[AutoBind("./FillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressImg;

	[AutoBind("./LeftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftGroupStateCtrl;

	[AutoBind("./LeftGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./LabelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_activeObj;

	public int ItemIndex => m_itemIndex;

	public event Action<FlopGameFaBaoMissionItemUIController> EventOnItemUpdate;

	public event Action<FlopGameFaBaoMissionItemUIController> EventOnItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_itemBtn", OnItemClick);
		PoolObject component = GetComponent<PoolObject>();
		if (component != null)
		{
			component.EventOnScrollCellIndex += ScrollCellIndex;
		}
	}

	public override void Clear()
	{
		base.Clear();
	}

	public void RefreshView(FlopGameFaBaoMissionListUIController.MissionUIData p1)
	{
		RefreshInfo(p1);
		RefreshProgress(p1);
	}

	private void RefreshInfo(FlopGameFaBaoMissionListUIController.MissionUIData p1)
	{
		if (p1 != null)
		{
			ConfigDataMissionInfo missionCfg = p1.missionCfg;
			if (missionCfg != null)
			{
				m_conditionTxt.text = ConfigDataUtils._0024Shb(missionCfg.DescStrKey);
			}
			else
			{
				m_conditionTxt.text = "";
			}
			ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo configDataTearlessGateFaBaoFacultyMissionEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyMissionEffectInfo(p1.id);
			ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = ((configDataTearlessGateFaBaoFacultyMissionEffectInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(configDataTearlessGateFaBaoFacultyMissionEffectInfo.EffectId));
			if (configDataTearlessGateFacultyEffectInfo != null)
			{
				m_titleTxt.text = configDataTearlessGateFacultyEffectInfo.Name;
				m_contentTxt.text = configDataTearlessGateFacultyEffectInfo.Desc;
				m_icon.sprite = AssetUtility.GetSprite(configDataTearlessGateFacultyEffectInfo.Icon);
				m_icon.preserveAspect = true;
				m_icon.SetNativeSize();
			}
			else
			{
				m_titleTxt.text = "";
				m_contentTxt.text = "";
				m_icon.sprite = null;
			}
		}
	}

	private void RefreshProgress(FlopGameFaBaoMissionListUIController.MissionUIData p1)
	{
		if (p1 != null)
		{
			ILBGamePlayerProcessingMissionBase mission = p1.mission;
			bool flag = mission?._0024ije() ?? false;
			bool flag2 = mission == null;
			int num = ((p1.missionCfg == null) ? 1 : Mathf.Max(1, p1.missionCfg._0024zJb(0)));
			int num2 = mission?._0024Ije() ?? num;
			if (flag2 | flag)
			{
				m_progressImg.fillAmount = 1f;
				m_progressTxt.text = $"{num}/{num}";
				m_activeObj.SetActiveSafely(p2: true);
				m_leftGroupStateCtrl.SetToUIStateExtra("Activate", p2: true, p3: false);
			}
			else
			{
				float value = (float)num2 / (float)num;
				m_progressImg.fillAmount = Mathf.Clamp01(value);
				m_progressTxt.text = $"{Mathf.Min(num2, num)}/{num}";
				m_activeObj.SetActiveSafely(p2: false);
				m_leftGroupStateCtrl.SetToUIStateExtra("Inactivate", p2: true, p3: false);
			}
		}
	}

	private void ScrollCellIndex(int p1)
	{
		m_itemIndex = p1;
		if (EventOnItemUpdate != null)
		{
			EventOnItemUpdate(this);
		}
	}

	private void OnItemClick(UIControllerBase p1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}
}

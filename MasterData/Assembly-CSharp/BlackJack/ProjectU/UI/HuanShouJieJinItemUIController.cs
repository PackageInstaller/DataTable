using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouJieJinItemUIController : UIControllerBase
{
	public SBSectHuanShouCrystalPlanInfo m_planInfo;

	private int m_index;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ctrl;

	[AutoBind("./MonsterImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_monsterImage;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	[AutoBind("./NewStoneDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_newStoneDummy;

	[AutoBind("./PlanText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_planText;

	public int Index => m_index;

	public event Action<HuanShouJieJinItemUIController> EventOnClick;

	public void ShowItem(SBSectHuanShouCrystalPlanInfo _1, int _1)
	{
		m_planInfo = _1;
		m_index = _1;
		ShowInternal();
	}

	public void SetSelect(bool _1)
	{
		m_selectImage.SetActiveSafely(_1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClick);
	}

	private void OnClick()
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}

	private void ShowInternal()
	{
		SetSelect(_1: false);
		if (m_planInfo == null || m_planInfo.PlateId == 0)
		{
			m_ctrl.SetToUIStateExtra("Available");
			return;
		}
		m_ctrl.SetToUIStateExtra("Selected");
		ConfigDataSBSectHuanShouCrystalPlateInfo configDataSBSectHuanShouCrystalPlateInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(m_planInfo.PlateId);
		m_monsterImage.sprite = AssetUtility.GetSprite(configDataSBSectHuanShouCrystalPlateInfo.Icon);
		m_planText.text = HuanShouUtils.GetPlanName(m_planInfo.Name, m_planInfo.PlanIdx);
	}
}

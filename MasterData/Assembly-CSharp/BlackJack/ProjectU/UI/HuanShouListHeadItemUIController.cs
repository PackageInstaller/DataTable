using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouListHeadItemUIController : UIControllerBase
{
	private int m_preHuanPlateId;

	public ConfigDataSBSectHuanShouBaseInfo m_huanShouConf;

	public ConfigDataSBSectHuanShouCrystalPlateInfo m_huanShouPlateConf;

	public SBSectHuanShouPrefabInstance m_huanShouInfo;

	public HuanShouPlateUIController m_plateCtrl;

	public int m_index;

	public HuanShouListUITask.E_HuanShouType m_uiType;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./MonsterImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_monsterImage;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	[AutoBind("./PlanText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_planText;

	[AutoBind("./BuffGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bufGroup;

	[AutoBind("./BuffGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./PlateDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_plateDummy;

	[AutoBind("./ChoDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_choDummy;

	public event Action<HuanShouListHeadItemUIController> EventOnClick;

	public void ShowItem(SBSectHuanShouPrefabInstance _1, int _1 = 0, HuanShouListUITask.E_HuanShouType _1 = HuanShouListUITask.E_HuanShouType.List)
	{
		m_huanShouInfo = _1;
		m_index = _1;
		m_uiType = _1;
		m_huanShouConf = ((m_huanShouInfo != null) ? ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(m_huanShouInfo._0024qme()) : null);
		m_huanShouPlateConf = ((m_huanShouInfo != null) ? ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(m_huanShouInfo._0024rme()) : null);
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
		m_choDummy.SetActiveSafely(_1: false);
		if (m_huanShouConf == null)
		{
			m_state.SetToUIStateExtra("Available");
			m_levelText.text = "+";
			m_bufGroup.SetActiveSafely(_1: false);
			m_planText.text = "";
			return;
		}
		m_state.SetToUIStateExtra("Selected");
		int charId = m_huanShouConf.CharId;
		string characterCircleHeadIconPath = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(charId).GetCharacterCircleHeadIconPath();
		m_monsterImage.sprite = AssetUtility.GetSprite(characterCircleHeadIconPath);
		if (m_huanShouPlateConf != null)
		{
			m_image.sprite = AssetUtility.GetSprite(m_huanShouPlateConf.Icon);
			m_bufGroup.SetActiveSafely(_1: true);
			ShowPlate();
			m_plateDummy.SetActiveSafely(_1: true);
		}
		else
		{
			m_bufGroup.SetActiveSafely(_1: false);
			m_plateDummy.SetActiveSafely(_1: false);
		}
		m_planText.text = HuanShouUtils.GetPrefabName(m_huanShouInfo._0024Pme(), m_huanShouInfo._0024yhc());
		m_levelText.text = m_huanShouInfo._0024Sme().ToString();
		m_choDummy.SetActiveSafely(_1: false);
		if (m_uiType == HuanShouListUITask.E_HuanShouType.Save)
		{
			m_choDummy.SetActiveSafely(HuanShouSaveUITask.m_tuplesInfo.Contains(m_huanShouInfo));
		}
	}

	private void ShowPlate()
	{
		if (m_plateCtrl != null && m_preHuanPlateId != m_huanShouPlateConf.ID)
		{
			UnityEngine.Object.DestroyImmediate(m_plateCtrl.gameObject);
			m_plateCtrl = null;
		}
		if (m_plateCtrl == null)
		{
			m_plateCtrl = HuanShouPlateUIController.CreateItemIcon(m_plateDummy, m_huanShouPlateConf);
		}
		m_preHuanPlateId = m_huanShouPlateConf.ID;
		SBSectHuanShouCrystalPlanInfo valueSafely = GameStaticVar.gamePlayer._0024ude().GetValueSafely(m_huanShouInfo._0024Qme());
		m_plateCtrl.ShowView(valueSafely, _1: false);
	}
}

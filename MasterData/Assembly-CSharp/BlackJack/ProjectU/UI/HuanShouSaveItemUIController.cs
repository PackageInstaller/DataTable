using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouSaveItemUIController : UIControllerBase
{
	public SBSectHuanShouSnapshotInfo m_info;

	private HuanShouPlateUIController m_palteCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ctrl;

	[AutoBind("./AddText/Btn", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_btn;

	[AutoBind("./AddText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_addText;

	[AutoBind("./MonsterImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_monsterImage;

	[AutoBind("./CheckButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_checkButton;

	[AutoBind("./BuffGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./PlateDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_plateDummy;

	[AutoBind("./ReplaceButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_replaceButton;

	[AutoBind("./AvailableGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_availableGroup;

	public int Index { get; private set; }

	public event Action<HuanShouSaveItemUIController> EventOnClick;

	public event Action<HuanShouSaveItemUIController> EventOnReplace;

	public void ShowItem(SBSectHuanShouSnapshotInfo p1, int p2)
	{
		m_info = p1;
		Index = p2;
		if (p1 == null || p1.HuanShouId <= 0)
		{
			m_ctrl.SetToUIStateExtra("Available", p2: true);
		}
		else
		{
			m_ctrl.SetToUIStateExtra("Normal", p2: true);
			if (m_palteCtrl != null)
			{
				UnityEngine.Object.DestroyImmediate(m_palteCtrl.gameObject);
			}
			int crystalPlateId = m_info.CrystalPlateId;
			if (crystalPlateId != 0)
			{
				ConfigDataSBSectHuanShouCrystalPlateInfo configDataSBSectHuanShouCrystalPlateInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(crystalPlateId);
				m_palteCtrl = HuanShouPlateUIController.CreateItemIcon(m_plateDummy.transform, configDataSBSectHuanShouCrystalPlateInfo);
				m_iconImage.sprite = AssetUtility.GetSprite(configDataSBSectHuanShouCrystalPlateInfo.Icon);
				m_palteCtrl.ShowView(m_info, p2: false);
			}
			int huanShouId = m_info.HuanShouId;
			int charId = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(huanShouId).CharId;
			string characterCircleHeadIconPath = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(charId).GetCharacterCircleHeadIconPath();
			m_monsterImage.sprite = AssetUtility.GetSprite(characterCircleHeadIconPath);
		}
		m_availableGroup.SetActiveSafely(GameStaticVar.gamePlayer._0024EEe(p2, out var p3) && SBSectHomeUIUtil.IsInReward());
		m_replaceButton.SetActiveSafely(GameStaticVar.gamePlayer._0024EEe(p2, out p3) && SBSectHomeUIUtil.IsInReward());
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_checkButton.onClick.AddListener(OnClick);
		m_btn.onClick.AddListener(OnReplaceCb);
		m_replaceButton.onClick.AddListener(OnReplaceCb);
	}

	private void OnClick()
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}

	private void OnReplaceCb()
	{
		if (EventOnReplace != null)
		{
			EventOnReplace(this);
		}
	}
}

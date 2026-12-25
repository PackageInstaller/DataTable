using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouJieJinPanToggleCtrl : ToggleUIController
{
	private bool m_isUnlock;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.OnClick.AddListener(OnClicked);
	}

	public void UpdateView(ConfigDataSBSectHuanShouCrystalPlateInfo p1)
	{
		m_isUnlock = GameStaticVar.gamePlayer._0024zee(p1.ID);
		m_mainStateCtrl.SetToUIStateExtra(m_isUnlock ? "Nornal" : "Lock");
		m_iconImage.sprite = AssetUtility.GetSprite(p1.Icon);
	}

	protected override void OnToggleViewChanged(bool p1)
	{
		m_selectImage.SetActiveSafely(p1);
	}
}

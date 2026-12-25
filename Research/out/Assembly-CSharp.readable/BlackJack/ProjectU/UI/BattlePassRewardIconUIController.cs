using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattlePassRewardIconUIController : UIControllerBase
{
	private GameObject m_spine;

	[AutoBind("./IconDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_spineContent;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./TipsGroup", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_tipsButton;

	public event Action<UIControllerBase> EventOnButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_button", OnButtonClick);
		SetButtonClickListener("m_tipsButton", OnButtonClick);
		m_tipsButton.SetActiveSafely(p2: false);
	}

	public override void Clear()
	{
		base.Clear();
		if (m_spine != null)
		{
			UnityEngine.Object.Destroy(m_spine);
			m_spine = null;
		}
	}

	public void UpdateIcon(string p1, string p2, bool p3 = false)
	{
		m_stateCtrl.SetToUIStateExtra(p3 ? "Lock" : "Normal");
		m_nameText.text = ConfigDataUtils._0024Shb(p1);
		if (m_spine != null)
		{
			UnityEngine.Object.Destroy(m_spine);
			m_spine = null;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(p2);
		if (!(asset == null))
		{
			m_spine = UnityEngine.Object.Instantiate(asset, m_spineContent);
			m_spine.transform.localPosition = Vector3.zero;
			m_spine.transform.localScale = Vector3.one;
			m_spine.GetComponent<SkeletonGraphic>().color = (p3 ? Color.grey : Color.white);
			m_tipsButton.SetActiveSafely(p2: false);
			if (BattlePassUtil.CanShowBugLevelTip())
			{
				m_tipsButton.SetActiveSafely(p2: true);
			}
		}
	}

	private void OnButtonClick(UIControllerBase p1)
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(p1);
		}
	}
}

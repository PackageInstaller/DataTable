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
		m_tipsButton.SetActiveSafely(_1: false);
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

	public void UpdateIcon(string _1, string _1, bool _1 = false)
	{
		m_stateCtrl.SetToUIStateExtra(_1 ? "Lock" : "Normal");
		m_nameText.text = ConfigDataUtils._0024kGb(_1);
		if (m_spine != null)
		{
			UnityEngine.Object.Destroy(m_spine);
			m_spine = null;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(_1);
		if (!(asset == null))
		{
			m_spine = UnityEngine.Object.Instantiate(asset, m_spineContent);
			m_spine.transform.localPosition = Vector3.zero;
			m_spine.transform.localScale = Vector3.one;
			m_spine.GetComponent<SkeletonGraphic>().color = (_1 ? Color.grey : Color.white);
			m_tipsButton.SetActiveSafely(_1: false);
			if (BattlePassUtil.CanShowBugLevelTip())
			{
				m_tipsButton.SetActiveSafely(_1: true);
			}
		}
	}

	private void OnButtonClick(UIControllerBase _1)
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(_1);
		}
	}
}

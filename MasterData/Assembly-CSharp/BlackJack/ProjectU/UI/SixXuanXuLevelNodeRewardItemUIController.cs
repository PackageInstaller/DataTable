using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuLevelNodeRewardItemUIController : UIControllerBase
{
	private CommonItemIconUIController m_itemIconCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Icon/IconDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_iconDummy;

	[AutoBind("./Num", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_numText;

	[AutoBind("./Round", AutoBindAttribute.InitState.Inactive, true)]
	public GameObject m_achieveObj;

	[AutoBind("./Round/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achieveText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_iconDummy != null)
		{
			m_itemIconCtrl = CommonItemIconUIController.CreateItemIcon(m_iconDummy, null, false, true);
		}
	}

	public void UpdateView(BagItem _1, bool _1)
	{
		bool flag = _1 != null;
		string text = "None";
		if (flag)
		{
			text = (_1 ? "Collect" : "Normal");
		}
		m_stateCtrl.SetToUIStateExtra(text);
		m_achieveObj.SetActiveSafely(_1: false);
		if (flag)
		{
			if (m_itemIconCtrl != null)
			{
				m_itemIconCtrl.SetItemInfo(_1, _1: false, CharacterDetailDataType.Normal);
				m_itemIconCtrl.ShowNorState();
			}
			bool flag2 = _1.m_count > 0;
			SetCountText(flag2 ? _1.m_count.ToString() : string.Empty, flag2);
		}
	}

	public void UpdateView(SixXuanXuAchievementRewardInfo _1)
	{
		UpdateView(_1?.Reward, _1?.IsComplete ?? false);
		if (_1 != null)
		{
			m_achieveObj.SetActiveSafely(_1: true);
			m_achieveText.SetTextSafely(_1.Title);
		}
	}

	private void SetCountText(string _1, bool _1)
	{
		m_numText.SetTextSafely(_1);
		if (m_numText != null)
		{
			m_numText.gameObject.SetActiveSafely(_1);
		}
	}
}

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
			m_itemIconCtrl = CommonItemIconUIController.CreateItemIcon(m_iconDummy, null, p3: false, p4: true);
		}
	}

	public void UpdateView(BagItem p1, bool p2)
	{
		bool flag = p1 != null;
		string p3 = "None";
		if (flag)
		{
			p3 = (p2 ? "Collect" : "Normal");
		}
		m_stateCtrl.SetToUIStateExtra(p3);
		m_achieveObj.SetActiveSafely(p2: false);
		if (flag)
		{
			if (m_itemIconCtrl != null)
			{
				m_itemIconCtrl.SetItemInfo(p1, p2: false);
				m_itemIconCtrl.ShowNorState();
			}
			bool flag2 = p1.m_count > 0;
			SetCountText(flag2 ? p1.m_count.ToString() : string.Empty, flag2);
		}
	}

	public void UpdateView(SixXuanXuAchievementRewardInfo p1)
	{
		UpdateView(p1?.Reward, p1?.IsComplete ?? false);
		if (p1 != null)
		{
			m_achieveObj.SetActiveSafely(p2: true);
			m_achieveText.SetTextSafely(p1.Title);
		}
	}

	private void SetCountText(string p1, bool p2)
	{
		m_numText.SetTextSafely(p1);
		if (m_numText != null)
		{
			m_numText.gameObject.SetActiveSafely(p2);
		}
	}
}

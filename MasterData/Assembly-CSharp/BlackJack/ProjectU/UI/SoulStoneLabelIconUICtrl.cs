using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulStoneLabelIconUICtrl : UIControllerBase
{
	public int m_labelId;

	public Action<int> OnLabelCb;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./ImageLight", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_lockOpen;

	public void ShowIcon(int p1, bool p2)
	{
		m_labelId = p1;
		m_stateCtrl.SetToUIStateExtra(p2 ? "Light" : "Normal");
		ConfigDataSoulStoneLabelInfo configDataSoulStoneLabelInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneLabelInfo(p1);
		if (configDataSoulStoneLabelInfo != null)
		{
			m_image.sprite = AssetUtility.GetSprite(configDataSoulStoneLabelInfo.GrayImg);
			m_lockOpen.sprite = AssetUtility.GetSprite(configDataSoulStoneLabelInfo.NormalImg);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.AddClickListener(OnClick);
	}

	private void OnClick()
	{
		if (OnLabelCb != null)
		{
			OnLabelCb(m_labelId);
		}
	}
}

using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SoulArrangeIconUIController : UIControllerBase
{
	public int m_labelId;

	public Action<int> OnLabelCb;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./LockGrey", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_lockGrey;

	[AutoBind("./LockOpen", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_lockOpen;

	public void ShowIcon(int _1, bool _1)
	{
		m_labelId = _1;
		m_stateCtrl.SetToUIStateExtra(_1 ? "Lock" : "Unlock");
		ConfigDataSoulStoneLabelInfo configDataSoulStoneLabelInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneLabelInfo(_1);
		if (configDataSoulStoneLabelInfo != null)
		{
			m_lockGrey.sprite = AssetUtility.GetSprite(configDataSoulStoneLabelInfo.GrayImg);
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

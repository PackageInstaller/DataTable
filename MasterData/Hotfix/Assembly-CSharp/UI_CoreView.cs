using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_CoreView : UIBase
{
	[Header("礼装图")]
	public UITexture textureBg;

	[Header("礼装描述")]
	public Transform trans_coreInfo;

	public UILabel label_desc;

	[Header("按钮")]
	public Transform trans_reset;

	public Transform trans_bar;

	public Transform trans_viewBtn;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Preview_OpenCore>(SetCoreInfo);
		SetPanelView(isView: false);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Preview_OpenCore>(SetCoreInfo);
	}

	private void SetCoreInfo(GameData_Item itemData)
	{
		if (itemData != null)
		{
			GLMisc.SetTexture_Core(textureBg, itemData.icon);
			GLMisc.SetText(label_desc, itemData.intro);
		}
	}

	private void SetPanelView(bool isView)
	{
		GLMisc.SetActive(trans_coreInfo, !isView);
		GLMisc.SetActive(trans_reset, isView);
		GLMisc.SetActive(trans_bar, !isView);
		GLMisc.SetActive(trans_viewBtn, !isView);
	}

	public void Callback_ClickReset()
	{
		SetPanelView(isView: false);
	}

	public void Callback_ClickView()
	{
		SetPanelView(isView: true);
	}

	public void Callback_ClickBack()
	{
		CB_BottomBack();
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}

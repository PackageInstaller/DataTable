using Framework.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_BindAccount_ios : UIBase
{
	public GameObject uObj_unbindConfirm;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
	}

	public override void RequestData()
	{
		base.RequestData();
	}

	public override void Term()
	{
		base.Term();
	}

	public void CB_delete()
	{
		uObj_unbindConfirm.SetActive(value: true);
	}

	public void CB_deleteConfirmYes()
	{
		MonoSingleton<VGMain>.Get().DeleteAccount();
	}

	public void CB_deleteConfirmNo()
	{
		uObj_unbindConfirm.SetActive(value: false);
	}
}

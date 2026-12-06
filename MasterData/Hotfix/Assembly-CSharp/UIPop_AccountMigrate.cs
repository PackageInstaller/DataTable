using System;
using GameLogic.UI;
using UnityEngine;

public class UIPop_AccountMigrate : UIBase
{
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

	protected override void showBeginProcess(bool withAnim, bool invisible, Action finish)
	{
		base.showBeginProcess(withAnim, invisible, finish);
	}

	public override void Term()
	{
		base.Term();
	}

	public void CB_Confirm()
	{
		PlayerPrefs.SetInt("AccountMigrate", 1);
		closeMe();
	}

	public void CB_Cancel()
	{
		CB_Confirm();
	}
}

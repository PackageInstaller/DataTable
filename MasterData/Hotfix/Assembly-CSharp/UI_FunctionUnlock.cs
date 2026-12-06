using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_FunctionUnlock : UIBase
{
	public GameObject uObj_withPicture;

	public UITexture uTexture_withPictureIcon;

	public UILabel uLabel_withPictureTitle;

	public GameObject uObj_onlyText;

	public UILabel uLabel_onlyTextTitle;

	public UILabel uLabel_onlyTextDesc2;

	private CSV_systemOpen _dataOpen;

	public override void Init()
	{
		base.Init();
		uObj_withPicture.SetActive(value: false);
		uObj_onlyText.SetActive(value: false);
		TryPush();
	}

	public override void Term()
	{
		base.Term();
	}

	private void TryPush()
	{
		List<CSV_systemOpen> needShowFunctionList = Singleton<SystemOpenManager>.Get().GetNeedShowFunctionList();
		CSV_systemOpen cSV_systemOpen = null;
		for (int i = 0; i < needShowFunctionList.Count; i++)
		{
			if (SystemOpenManager.IsSystemUnlockCanShow(needShowFunctionList.get_Item(i)))
			{
				cSV_systemOpen = needShowFunctionList.get_Item(i);
				break;
			}
		}
		if (cSV_systemOpen != null)
		{
			_dataOpen = cSV_systemOpen;
			DelayInvoke(0.2f, ShowPanel);
			needShowFunctionList.Remove(cSV_systemOpen);
			GLMisc.SetTagNotValid("FunctionUnlockShow" + cSV_systemOpen.system);
		}
	}

	private void ShowPanel()
	{
		if (_dataOpen != null)
		{
			if (_dataOpen.icon.IsNullOrEmpty())
			{
				uObj_withPicture.SetActive(value: false);
				uLabel_onlyTextTitle.text = GLMisc.StringText(_dataOpen.title);
				uLabel_onlyTextDesc2.text = GLMisc.StringText(_dataOpen.desc2);
				uObj_onlyText.SetActive(value: true);
				PlayAnim("UI_FunctionUnlock_Text", 1);
			}
			else
			{
				uObj_withPicture.SetActive(value: true);
				uObj_onlyText.SetActive(value: false);
				uTexture_withPictureIcon.mainTexture = GLMisc.LoadUITexture(_dataOpen.icon, "UI_FunctionUnlock");
				uLabel_withPictureTitle.text = GLMisc.StringText(_dataOpen.title);
				PlayAnim("UI_FunctionUnlock_Picture", 1);
			}
		}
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

	public void CB_goto()
	{
		if (_dataOpen != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Tutorial__systemOpenGoto>()?.Invoke(_dataOpen.system);
			HelperGotoUI.Go(_dataOpen.goto_string);
			closeMe();
		}
	}

	public void CB_close()
	{
		closeMe();
	}
}

using System.Text;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_StageSelect : UIBase
{
	public UILabel uiLabel_desc;

	public GameObject uiObj_open;

	public GameObject uiObj_close;

	private bool _open;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitUpgrade_RefreshPopStageSelect>(CallBack_InitData);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitUpgrade_RefreshPopStageSelect>(CallBack_InitData);
	}

	public void CB_SetStageSelect()
	{
		_open = !_open;
		RefreshOption();
		Singleton<SignalManager>.Get().Find<Signal_UI__SuitUpgrade_SetStageSelect>()?.Invoke(_open);
	}

	private void CallBack_InitData(bool open)
	{
		_open = open;
		StringBuilder stringBuilder = new StringBuilder(20);
		string[] array = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_UP_LEVEL).Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				int.TryParse(array[i], out var result);
				if (stringBuilder.Length == 0)
				{
					stringBuilder.Append("+");
					stringBuilder.Append(result - 1);
				}
				else
				{
					stringBuilder.Append("/");
					stringBuilder.Append("+");
					stringBuilder.Append(result - 1);
				}
			}
		}
		uiLabel_desc.text = string.Format(Localization.Get("UI_StageSelect_Desc"), stringBuilder.ToString());
		RefreshOption();
		stringBuilder.Clear();
	}

	private void RefreshOption()
	{
		GLMisc.SetActive(uiObj_open, _open);
		GLMisc.SetActive(uiObj_close, !_open);
	}
}

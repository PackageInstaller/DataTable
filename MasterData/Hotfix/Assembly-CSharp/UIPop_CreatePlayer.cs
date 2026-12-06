using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using GameLogic.UI;

public class UIPop_CreatePlayer : UIBase
{
	public UILabel uiLabel_name;

	public UIInput uiInput_name;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Register_RefreshName>(CallBack_RefreshName);
		uiInput_name.onChange.Clear();
		uiInput_name.onChange.Add(new EventDelegate(() =>
		{
			string text = uiInput_name.value.Trim('\n', '\r', '\t');
			uiLabel_name.text = text;
			uiInput_name.value = text;
			uiInput_name.defaultText = text;
		}));
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Register_RefreshName>(CallBack_RefreshName);
	}

	private void CallBack_RefreshName(string name)
	{
		uiLabel_name.text = name;
		uiInput_name.value = name;
		uiInput_name.defaultText = name;
	}

	public void CB_ConfirmName()
	{
		if (MonoSingleton<VGMain>.Get().HasBlackWords(uiInput_name.value))
		{
			CommonUI.ShowFloatText(Localization.Get("ServerHandler_Error10101_SensitiveWord"));
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Register_SetName>()?.Invoke(uiInput_name.value);
		}
	}

	public void CB_CancelName()
	{
		Singleton<SignalManager>.Get().Find<Signal_Register_CancelName>()?.Invoke();
		closeMe();
	}
}

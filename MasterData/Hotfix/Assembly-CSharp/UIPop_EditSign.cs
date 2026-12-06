using Framework.Helper;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;

public class UIPop_EditSign : UIBase
{
	public UILabel uiLabel_signNum;

	public UILabel uiLabel_sign;

	public UIInput uiInput_sign;

	public UILabel uilabel_desc;

	public UI2DSprite ui2DSprite_btnBg;

	public UILabel uiLabel_btnText;

	private Ctrl_PlayerInfo _ctrl;

	public override void Init()
	{
		base.Init();
		InitPanel();
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_PlayerInfo>();
	}

	public override void Term()
	{
		base.Term();
	}

	public void InitPanel()
	{
		uiLabel_sign.text = Singleton<PlayerManager>.Get().Master.Sign;
		uiInput_sign.value = uiLabel_sign.text;
		uiInput_sign.defaultText = GLMisc.StringText("Prefab_AutoExportText146");
		UpdateSignDesc();
	}

	public void CB_Confirm()
	{
		string value = uiInput_sign.value;
		if (MonoSingleton<VGMain>.Get().HasBlackWords(value))
		{
			CommonUI.ShowFloatText(Localization.Get("ServerHandler_Error10101_SensitiveWord"));
			return;
		}
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_SIGN_LENGTH_MAX) * 2;
		if (GLMisc.getStringLength(value) > num)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UIPop_EditSignText2"));
		}
		else if (GLMisc.TextCheck(value, GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_SIGN_LENGTH_MAX), GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_SIGN_LENGTH_MIN)))
		{
			_ctrl.RP_SubmitSign(uiInput_sign.value);
		}
	}

	public void OnInputValueChange()
	{
		UpdateSignDesc();
	}

	private void UpdateSignDesc()
	{
		string value = uiInput_sign.value;
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_SIGN_LENGTH_MAX) * 2;
		if (GLMisc.getStringLength(value) > num)
		{
			GLMisc.SetText(uilabel_desc, GLMisc.StringText("UIPop_EditSignText2"));
		}
		else
		{
			GLMisc.SetText(uilabel_desc, "");
		}
	}

	private void UpdateSignNum()
	{
		int stringByteCount = GLMisc.GetStringByteCount(uiInput_sign.value);
		GLMisc.SetText(uiLabel_signNum, stringByteCount + "/" + uiInput_sign.characterLimit);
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

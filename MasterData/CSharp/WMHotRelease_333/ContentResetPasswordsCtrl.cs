using System.Text.RegularExpressions;
using UnityEngine.UI;

public class ContentResetPasswordsCtrl : HotBehaviour
{
	public InputField NewPassword;

	public InputField NewPasswordRepet;

	public Text Tip;

	public void Init()
	{
	}

	public void OnClickConfirm()
	{
		string pattern = "^(?![0-9]+$)(?![a-zA-Z]+$)[0-9A-Za-z]{8,16}$";
		Regex regex = new Regex(pattern);
		if (!regex.IsMatch(NewPassword.text) || !regex.IsMatch(NewPasswordRepet.text))
		{
			Tip.text = HotBehaviour.LANG("1995");
		}
		else if (NewPassword.text != NewPasswordRepet.text)
		{
			Tip.text = HotBehaviour.LANG("1996");
		}
		else
		{
			WMSDKUIManager.inst.Request(null, null, null);
		}
	}

	public void OnClickForgetPassword()
	{
		TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentLoadSucceed);
	}
}

using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine.UI;

public class ContentLoginAccountCtrl : HotBehaviour
{
	public InputField inputMail;

	public InputField inputPassword;

	public Text Tip;

	public Dropdown DropdownID;

	private List<Dropdown.OptionData> _options = new List<Dropdown.OptionData>();

	private Dictionary<string, string> newDicUserRecords;

	private static TraditionalChineseLoginSceneCtrl _inst;

	private void OnEnable()
	{
		DropdownID.onValueChanged.AddListener(ChooseOldId);
	}

	private void OnDisable()
	{
		DropdownID.onValueChanged.RemoveListener(ChooseOldId);
	}

	public static void Init()
	{
		TraditionalChineseLoginSceneCtrl.inst.ContentLoginAccount.GetHotComponent<ContentLoginAccountCtrl>().Show();
	}

	public void Show()
	{
		bool active = !LoginHelper.IsCN();
		transform.GetChild(7).gameObject.SetActive(active);
		DropdownID.value = 0;
		_options.Clear();
		Tip.text = string.Empty;
		DropdownID.options.Clear();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("appId", (object)WMSDK.appId);
		dictionary.set_Item("deviceId", (object)WMUtilDeviceId.Get());
		newDicUserRecords = new Dictionary<string, string>();
		WMSDKHelper.Request(WMSDK.wmsdkUrl, "wmsdk.logic_login.getLastLoginUser", dictionary, (string errmsg, object objRst) =>
		{
			Dictionary<string, object> dictionary2 = objRst as Dictionary<string, object>;
			Dictionary<string, object> dictionary3 = dictionary2.get_Item("dicUserRecords") as Dictionary<string, object>;
			List<object> list = dictionary2.get_Item("usernameRecords") as List<object>;
			bool flag = true;
			for (int i = 0; i < list.Count; i++)
			{
				string text = list.get_Item(i).ToString();
				string text2 = dictionary3.get_Item(text).ToString();
				string pattern = "^[a-zA-Z0-9_+&*-]+(?:\\.[a-zA-Z0-9_+&*-]+)*@(?:[a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,7}$";
				Regex regex = new Regex(pattern);
				if (regex.IsMatch(text))
				{
					newDicUserRecords.Add(text, text2);
					Dropdown.OptionData item = new Dropdown.OptionData(text);
					DropdownID.options.Add(item);
					_options.Add(item);
					if (flag)
					{
						inputMail.text = text;
						inputPassword.text = WMUtilEncrypt.WMDecrypt(text2);
						flag = false;
					}
				}
			}
		});
	}

	private void ChooseOldId(int value)
	{
		int value2 = DropdownID.value;
		string text = DropdownID.options.get_Item(value2).text;
		string text2 = WMUtilEncrypt.WMDecrypt(newDicUserRecords.get_Item(text));
		inputMail.text = text;
		inputPassword.text = text2;
	}

	public void OnClickConfirm()
	{
		string pattern = "^[a-zA-Z0-9_+&*-]+(?:\\.[a-zA-Z0-9_+&*-]+)*@(?:[a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,7}$";
		Regex regex = new Regex(pattern);
		if (!regex.IsMatch(inputMail.text))
		{
			Tip.text = HotBehaviour.LANG("1969");
			return;
		}
		pattern = "^(?![0-9]+$)(?![a-zA-Z]+$)[0-9A-Za-z]{8,16}$";
		regex = new Regex(pattern);
		if (!regex.IsMatch(inputPassword.text))
		{
			Tip.text = HotBehaviour.LANG("1995");
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("appId", (object)WMSDK.appId);
		dictionary.set_Item("deviceId", (object)WMUtilDeviceId.Get());
		dictionary.set_Item("username", (object)inputMail.text);
		dictionary.set_Item("password", (object)inputPassword.text);
		dictionary.set_Item("isDebugQuickNew", (object)0);
		string uuid = AlertManager.ShowLoading();
		WMSDKHelper.Request(WMSDK.wmsdkUrl, "wmsdk.logic_login.ajaxLogin", dictionary, (string err, object objRst) =>
		{
			AlertManager.HideLoading(uuid);
			if (!string.IsNullOrEmpty(err))
			{
				AlertManager.ShowMini("Login06:" + err);
				Tip.text = string.Empty;
			}
			else
			{
				Dictionary<string, object> dictionary2 = objRst as Dictionary<string, object>;
				string text = dictionary2.get_Item("username").ToString();
				string ext = (TraditionalChineseLoginSceneCtrl.deleteTime = dictionary2.get_Item("deleteTime").ToString());
				TraditionalChineseLoginSceneCtrl.inst.DoLoginSuccess(text, inputPassword.text, ext);
				TraditionalChineseLoginSceneCtrl.inst.lastLoginMail = text;
				inputMail.text = string.Empty;
				inputPassword.text = string.Empty;
				Tip.text = string.Empty;
			}
		});
	}

	public void ForGetPassWord()
	{
		TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentFindPassword);
	}

	public void CreateNewId()
	{
		if (!LoginHelper.IsCN())
		{
			TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentCreateId);
		}
	}

	public void OnClickReturn()
	{
		TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentLogin);
	}
}

using System.Collections.Generic;
using UnityEngine.UI;

public class ContenSwitchIdCtrl : HotBehaviour
{
	public Dropdown DropdownID;

	private List<Dropdown.OptionData> _options = new List<Dropdown.OptionData>();

	private Dictionary<string, string> newDicUserRecords;

	public static void Init()
	{
		TraditionalChineseLoginSceneCtrl.inst.ContenSwitchId.GetHotComponent<ContenSwitchIdCtrl>().Show();
	}

	public void Show()
	{
		_options.Clear();
		DropdownID.options.Clear();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("appId", (object)WMSDK.appId);
		dictionary.set_Item("deviceId", (object)WMUtilDeviceId.Get());
		newDicUserRecords = new Dictionary<string, string>();
		WMSDKHelper.Request(WMSDK.wmsdkUrl, "wmsdk.logic_login.getLastLoginUser", dictionary, (string errmsg, object objRst) =>
		{
			Dictionary<string, object> dictionary2 = objRst as Dictionary<string, object>;
			Dictionary<string, object> dictionary3 = dictionary2.get_Item("dicUserRecords") as Dictionary<string, object>;
			foreach (KeyValuePair<string, object> item2 in dictionary3)
			{
				newDicUserRecords.Add(item2.Key, item2.Value.ToString());
				Dropdown.OptionData item = new Dropdown.OptionData(item2.Key);
				DropdownID.options.Add(item);
				_options.Add(item);
			}
		});
	}

	public void OnClickConfirm()
	{
		int value = DropdownID.value;
		string text = DropdownID.options.get_Item(value).text;
		string password = WMUtilEncrypt.WMDecrypt(newDicUserRecords.get_Item(text));
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("appId", (object)WMSDK.appId);
		dictionary.set_Item("deviceId", (object)WMUtilDeviceId.Get());
		dictionary.set_Item("username", (object)text);
		dictionary.set_Item("password", (object)password);
		dictionary.set_Item("isDebugQuickNew", (object)0);
		WMSDKHelper.Request(WMSDK.wmsdkUrl, "wmsdk.logic_login.ajaxLogin", dictionary, (string err, object objRst) =>
		{
			if (!string.IsNullOrEmpty(err))
			{
				AlertManager.ShowMini(err);
			}
			else
			{
				Dictionary<string, object> dictionary2 = objRst as Dictionary<string, object>;
				string text2 = dictionary2.get_Item("username").ToString();
				string ext = (TraditionalChineseLoginSceneCtrl.deleteTime = dictionary2.get_Item("deleteTime").ToString());
				LoginBase.inst.Logon3rdCompeleted(text2, password, ext);
				TraditionalChineseLoginSceneCtrl.inst.lastLoginMail = text2;
				TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentLoadSucceed);
			}
		});
	}

	public void OnClickReturn()
	{
		TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentLoadSucceed);
	}
}

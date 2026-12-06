using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RoleCreateScene : WMBaseScene
{
	public InputField NameInputField;

	public Image Button;

	public RawImage Commander;

	public Text ID;

	public Text Placeholder;

	public Image BasePlaceholder;

	private RoleCreateSceneData _data;

	private int sex;

	public Toggle Man;

	public Toggle Woman;

	private bool _haveSetCaret;

	private void Start()
	{
		NeteaseLog.SendCreateRoleStart(WMUtilTime.TimeUnix().ToString());
		ID.text = "UID: " + LoginBase.inst.lastLoginRst.uid;
		string text = "ui-qmz-nan";
		WMResourcesHelper.LoadTextureToRawImage(Commander, "Textures/Common/" + text + ".png", (Texture tex) =>
		{
			Commander.SetNativeSize();
		});
		_data = sceneData.objParam as RoleCreateSceneData;
		if (!_haveSetCaret)
		{
			StartCoroutine(DelaySetCaretPos());
		}
		Man.onValueChanged.AddListener(ToggleMan);
		Woman.onValueChanged.AddListener(ToggleWoman);
		float num = Placeholder.preferredWidth - Placeholder.rectTransform.rect.width;
		if (num > 0f)
		{
			RectTransform component = NameInputField.gameObject.GetComponent<RectTransform>();
			BasePlaceholder.rectTransform.sizeDelta = new Vector2(BasePlaceholder.rectTransform.sizeDelta.x + num + 1f, BasePlaceholder.rectTransform.sizeDelta.y);
			component.sizeDelta = new Vector2(component.sizeDelta.x + num + 1f, component.sizeDelta.y);
		}
	}

	public override void OnSceneWillDestroy()
	{
		base.OnSceneWillDestroy();
	}

	public void ToggleMan(bool isChange)
	{
		if (isChange)
		{
			sex = 0;
			Man.transform.GetChild(0).gameObject.SetActive(value: true);
			Man.transform.GetChild(1).gameObject.SetActive(value: false);
			Woman.transform.GetChild(0).gameObject.SetActive(value: false);
			Woman.transform.GetChild(1).gameObject.SetActive(value: true);
			PlayerModel model = LocalPlayer.inst.model;
			string text = "ui-qmz-nan";
			WMResourcesHelper.LoadTextureToRawImage(Commander, "Textures/Common/" + text + ".png", (Texture tex) =>
			{
				Commander.SetNativeSize();
			});
		}
	}

	public void ToggleWoman(bool isChange)
	{
		if (isChange)
		{
			sex = 1;
			Woman.transform.GetChild(0).gameObject.SetActive(value: true);
			Woman.transform.GetChild(1).gameObject.SetActive(value: false);
			Man.transform.GetChild(0).gameObject.SetActive(value: false);
			Man.transform.GetChild(1).gameObject.SetActive(value: true);
			string text = "ui-qmz-nan_f";
			WMResourcesHelper.LoadTextureToRawImage(Commander, "Textures/Common/" + text + ".png", (Texture tex) =>
			{
				Commander.SetNativeSize();
			});
		}
	}

	public override void Update()
	{
	}

	private void OnDestroy()
	{
	}

	private IEnumerator DelaySetCaretPos()
	{
		yield return new WaitForEndOfFrame();
		GameObject caret = NameInputField.gameObject.FindChild(NameInputField.name + " Input Caret");
		if ((bool)caret)
		{
			RectTransform component = caret.GetComponent<RectTransform>();
			component.localPosition = new Vector2(component.localPosition.x, component.localPosition.y + 10f);
			_haveSetCaret = true;
		}
	}

	public void OnClickRandomName()
	{
		NameInputField.text = GetRandomName();
	}

	public void OnClickOK()
	{
		string text = NameInputField.text;
		if (WMUtils.StrContainsSpecialChar(text))
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key361"));
			return;
		}
		int strLength = WMUtils.GetStrLength(text);
		if (strLength < 4 || strLength > 16)
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key362"));
		}
		else if (StrContainsSensitiveWord(text))
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key361"));
		}
		else
		{
			CreateRole();
		}
	}

	public void CreateRole()
	{
		DeviceInfo deviceInfo = WMUtils.DeviceInfo;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("Sex", (object)sex);
		dictionary.set_Item("faceId", (object)"0");
		dictionary.set_Item("areaId", (object)_data.loginRstData.areaId);
		dictionary.set_Item("nickname", (object)NameInputField.text);
		dictionary.set_Item("platform", (object)LoginBase.inst.Platform);
		dictionary.set_Item("product", (object)_data.loginRstData.product_id_first);
		dictionary.set_Item("product_id_latest", (object)Startup.buildConfig.productId);
		dictionary.set_Item("device_os", (object)deviceInfo.deviceSystem);
		dictionary.set_Item("initCardId", (object)1);
		dictionary.set_Item("device_model", (object)LoginNeteaseNoHot.GetDeviceInfo());
		dictionary.set_Item("device_unique_id", (object)deviceInfo.deviceId);
		dictionary.set_Item("device_info", (object)LoginSendMessageNoHot.initSendDeviceInfo());
		RpcClient.inst.RpcWait("main.logic_player.on_create", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			string text = dictionary2.get_Item("state").ToString();
			if (text == "ok")
			{
				LoginBase.inst.CreateRoleSuccess(_data.loginRstData.uid);
				if (PlayerGuideCtrl.IsSkipGuide)
				{
					LocalPlayer.inst.EnterGame(_data.loginRstData, _data.loadingCircle, enterGame: true, isCreate: true);
				}
				else
				{
					LocalPlayer.inst.EnterGame(_data.loginRstData, _data.loadingCircle, enterGame: true, isCreate: true);
				}
				NeteaseLog.SendCreateRoleMessage();
			}
			else if (text == "Used")
			{
				AlertManager.ShowMini(WMClientLanguage.GetString("Key371"));
			}
		}, (string errmsg) =>
		{
			if (errmsg == "ERROR_EXISTED")
			{
				WMSceneManager.inst.Forward(Scenes.MainScene);
			}
			else
			{
				AlertManager.ShowMini(errmsg);
			}
		});
	}

	public static bool StrContainsSensitiveWord(string str)
	{
		foreach (KeyValuePair<string, IReadOnlyDictionary<string, string>> item in LogicCache.DicSensitiveWordConfig)
		{
			IReadOnlyDictionary<string, string> value = item.Value;
			if (value.ContainsKey("offstring"))
			{
				if (str.Contains(value.get_Item("offstring")))
				{
					return true;
				}
				continue;
			}
			Debug.LogError("t_sensitive_word表中没有offstring这一列,请检查!");
			return false;
		}
		return false;
	}

	public static string GetRandomName()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in LogicCache.DicRandnameLibConfig)
		{
			if (!string.IsNullOrEmpty(item.Value.get_Item("first_name")))
			{
				list.Add(item.Value.get_Item("first_name"));
			}
			if (!string.IsNullOrEmpty(item.Value.get_Item("last_name")))
			{
				list2.Add(item.Value.get_Item("last_name"));
			}
		}
		if (list.Count == 0 || list2.Count == 0)
		{
			Debug.LogError("t_randname_lib表未配置完全,请检查!");
			return "Random";
		}
		return list.get_Item(Random.Range(0, list.Count)) + list2.get_Item(Random.Range(0, list2.Count));
	}

	public void ChangeValue(string value)
	{
	}
}

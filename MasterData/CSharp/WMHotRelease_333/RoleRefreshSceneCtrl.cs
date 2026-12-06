using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RoleRefreshSceneCtrl : WMBaseScene
{
	public InputField NameInputField;

	public RawImage Commander;

	public Text ID;

	public Text Placeholder;

	public Image BasePlaceholder;

	public Toggle Man;

	public Toggle Woman;

	private int _sex;

	private void Start()
	{
		ID.text = "UID: " + LoginBase.inst.lastLoginRst.uid;
		string text = "ui-qmz-nan";
		WMResourcesHelper.LoadTextureToRawImage(Commander, "Textures/Common/" + text + ".png", (Texture tex) =>
		{
			Commander.SetNativeSize();
		});
		StartCoroutine(DelaySetCaretPos());
		Man.onValueChanged.AddListener(ToggleMan);
		Woman.onValueChanged.AddListener(ToggleWoman);
		float num = Placeholder.preferredWidth - Placeholder.rectTransform.rect.width;
		if (num > 0f)
		{
			RectTransform component = NameInputField.gameObject.GetComponent<RectTransform>();
			BasePlaceholder.rectTransform.sizeDelta = new Vector2(BasePlaceholder.rectTransform.sizeDelta.x + num + 1f, BasePlaceholder.rectTransform.sizeDelta.y);
			component.sizeDelta = new Vector2(component.sizeDelta.x + num + 1f, component.sizeDelta.y);
		}
		if (LocalPlayer.inst.model.sex == 1)
		{
			Woman.isOn = true;
			ToggleWoman(isChange: true);
		}
		else
		{
			Man.isOn = true;
			ToggleMan(isChange: true);
		}
		NameInputField.text = LocalPlayer.inst.model.nickname;
	}

	public void ToggleMan(bool isChange)
	{
		if (isChange)
		{
			_sex = 0;
			Man.transform.GetChild(0).gameObject.SetActive(value: true);
			Man.transform.GetChild(1).gameObject.SetActive(value: false);
			Woman.transform.GetChild(0).gameObject.SetActive(value: false);
			Woman.transform.GetChild(1).gameObject.SetActive(value: true);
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
			_sex = 1;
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

	private IEnumerator DelaySetCaretPos()
	{
		yield return new WaitForEndOfFrame();
		GameObject caret = NameInputField.gameObject.FindChild(NameInputField.name + " Input Caret");
		if ((bool)caret)
		{
			RectTransform component = caret.GetComponent<RectTransform>();
			component.localPosition = new Vector2(component.localPosition.x, component.localPosition.y + 10f);
		}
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
		else if (RoleCreateScene.StrContainsSensitiveWord(text))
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
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		string newName = NameInputField.text;
		dictionary.set_Item("nickname", (object)newName);
		dictionary.set_Item("sex", (object)_sex);
		RpcClient.inst.RpcWait("main.logic_player_information.on_changeNickname", dictionary, (object ok) =>
		{
			Dictionary<string, object> dictionary2 = ok as Dictionary<string, object>;
			string text = dictionary2.get_Item("state").ToString();
			if (text == "ok")
			{
				NameInputField.text = string.Empty;
				AlertManager.ShowMini(WMClientLanguage.GetString("Key96"));
				LocalPlayer.inst.model.RefreshNickname(newName);
				LocalPlayer.inst.model.RefreshSex(_sex);
				WMSceneManager.inst.Forward(Scenes.MainScene);
			}
		}, (string ex) =>
		{
			Debug.LogError(ex.ToString());
			AlertManager.ShowMini(ex.ToString());
			WMSceneManager.inst.Forward(Scenes.MainScene);
		});
	}

	public void OnClickClose()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.ReturnScene();
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}
}

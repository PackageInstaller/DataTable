using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using Naninovel.UI;
using UnityEngine;
using UnityEngine.UI;

public class CUSkipDialog : MonoBehaviour
{
	private static readonly float MAX_BG_HEIGHT = 1096f;

	private static readonly float LINE_STEP = 51f;

	private static readonly int LINE_MAX = 14;

	public RectTransform uiTrans_all;

	public Text uiText_title;

	public Text uiText_intro;

	public RectTransform uiTrans_bg;

	public RectTransform uiTrans_bottom;

	private Transform PIP;

	private Transform PIP2;

	[Header("高斯模糊背景")]
	public RawImage uiRawImage_blur;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	public void OnShow()
	{
		GameData_ScenarioIntro gameData_ScenarioIntro = null;
		Singleton<DataHub>.Get().GetDataList(out List<GameData_ScenarioIntro> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_ScenarioIntro gameData_ScenarioIntro2 = dataList.get_Item(i);
			if (gameData_ScenarioIntro2.scriptName == Singleton<ScenarioManager>.Get().NowPlayingScenarioName)
			{
				gameData_ScenarioIntro = gameData_ScenarioIntro2;
				break;
			}
		}
		if (gameData_ScenarioIntro != null)
		{
			uiText_title.text = gameData_ScenarioIntro.title;
			uiText_intro.text = gameData_ScenarioIntro.intro;
		}
		else
		{
			uiText_title.text = "";
			uiText_intro.text = Localization.Get("Code_CUSkipDialog_skip");
		}
		hidden_PIP(isHidden: true);
		DoBlur();
		Singleton<SignalManager>.Get().Find<Signal_Volume_NaniUI_EnablePP>()?.Invoke(enable: false);
		foreach (KeyValuePair<string, CommonEffect> item in Singleton<ScenarioManager>.Get().DictScenarioEffect)
		{
			if (item.Value != null)
			{
				Canvas componentInChildren = item.Value.gameObject.GetComponentInChildren<Canvas>();
				if (componentInChildren != null)
				{
					componentInChildren.enabled = false;
				}
			}
		}
	}

	public void OnHidden()
	{
		hidden_PIP(isHidden: false);
		Singleton<SignalManager>.Get().Find<Signal_Volume_NaniUI_EnablePP>()?.Invoke(enable: true);
		foreach (KeyValuePair<string, CommonEffect> item in Singleton<ScenarioManager>.Get().DictScenarioEffect)
		{
			if (item.Value != null)
			{
				Canvas componentInChildren = item.Value.gameObject.GetComponentInChildren<Canvas>();
				if (componentInChildren != null)
				{
					componentInChildren.enabled = true;
				}
			}
		}
	}

	private void DoBlur()
	{
		Invoke("midFunc", 0.1f);
	}

	private void midFunc()
	{
		Camera camera = null;
		if (transform.parent != null && transform.parent.parent != null)
		{
			camera = transform.parent.parent.Find("CameraManager").GetChild(0).GetChild(0)
				.GetComponent<Camera>();
		}
		if (camera != null)
		{
			uiRawImage_blur.texture = GLMisc.GetNaniUIScreenShotTexture(2, camera);
		}
	}

	public void CB_Skip()
	{
		ScenarioManager.TempSkipEnd = true;
		GetComponent<CustomUI>().Hide();
	}

	private void hidden_PIP(bool isHidden)
	{
		if (isHidden)
		{
			if (PIP == null)
			{
				Transform transform = base.transform.parent?.transform;
				if ((object)transform != null)
				{
					PIP = transform?.Find("PIP");
				}
			}
			if (PIP != null)
			{
				PIP.gameObject.SetActive(value: false);
			}
			if (PIP2 == null)
			{
				Transform transform2 = base.transform.parent?.transform;
				if ((object)transform2 != null)
				{
					PIP2 = transform2?.Find("PIP2");
				}
			}
			if (PIP2 != null)
			{
				PIP2.gameObject.SetActive(value: false);
			}
		}
		else
		{
			if (PIP != null)
			{
				PIP.gameObject.SetActive(value: true);
			}
			if (PIP2 != null)
			{
				PIP2.gameObject.SetActive(value: true);
			}
		}
	}
}

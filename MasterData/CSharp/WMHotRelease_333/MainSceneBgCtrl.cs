using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainSceneBgCtrl : HotBehaviour
{
	public RawImage MainBgImg;

	public Transform EffectLoadAnthor;

	private IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> _allBgConfig;

	private string _nowEffectStr;

	private string _nowBgImgName;

	private int _nowBgId;

	private Coroutine _tick;

	public static MainSceneBgCtrl Show(Transform parent)
	{
		MainSceneBgCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/MainScene/MainSceneBg.prefab", -1, string.Empty).GetHotComponent<MainSceneBgCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Init()
	{
		_allBgConfig = LogicCache.DicBackgroundInfos;
		ChangeBackground(LocalPlayer.inst.model.bgSelectId);
	}

	public void ChangeBackground(int bgId)
	{
		if (!_allBgConfig.ContainsKey(bgId))
		{
			Debug.LogError("当前背景Id配置表中不存在：" + bgId);
		}
		else if (bgId != _nowBgId)
		{
			_nowBgId = bgId;
			LoadBgImg(bgId);
			LoadEffect(bgId);
		}
	}

	private void LoadBgImg(int bgId)
	{
		if (_tick != null)
		{
			StopCoroutine(_tick);
		}
		MainSceneBgType mainSceneBgType = (MainSceneBgType)int.Parse(_allBgConfig.get_Item(bgId).get_Item("show_type"));
		if (mainSceneBgType == MainSceneBgType.TimeVariant)
		{
			_tick = StartCoroutine(SelectTimerBgImage(bgId));
			return;
		}
		string text = _allBgConfig.get_Item(bgId).get_Item("picture_file_name");
		WMResourcesHelper.LoadTextureToRawImage(MainBgImg, "Textures/StoryDialog/BG/" + text + ".jpg");
		_nowBgImgName = text;
	}

	private void LoadEffect(int bgId)
	{
		string text = _allBgConfig.get_Item(bgId).get_Item("special_effects_name");
		if (!(_nowEffectStr == text))
		{
			Common.ClearChilds(EffectLoadAnthor);
			_nowEffectStr = text;
			if (!string.IsNullOrEmpty(text))
			{
				LogicUtils.AddGameObjectChild(EffectLoadAnthor, "ScenePrefabs/MainScene/Effect/" + text, -1, string.Empty);
			}
		}
	}

	private IEnumerator SelectTimerBgImage(int BgId)
	{
		string[] configHourStrArr = _allBgConfig.get_Item(BgId).get_Item("show_type_param").Split(';');
		int[] intArray = Array.ConvertAll(configHourStrArr, int.Parse);
		string[] bgNameArr = _allBgConfig.get_Item(BgId).get_Item("picture_file_name").Split(';');
		while (true)
		{
			int nowHour = int.Parse(DateTime.Now.ToLocalTime().ToString("HH"));
			int nowNeedSelectIndex = 0;
			for (int i = 0; i < intArray.Length; i++)
			{
				if (intArray[i] >= nowHour)
				{
					nowNeedSelectIndex = i;
					break;
				}
			}
			if (bgNameArr.Length - 1 >= nowNeedSelectIndex)
			{
				if (_nowBgImgName != bgNameArr[nowNeedSelectIndex])
				{
					WMResourcesHelper.LoadTextureToRawImage(MainBgImg, "Textures/StoryDialog/BG/" + bgNameArr[nowNeedSelectIndex] + ".jpg");
					_nowBgImgName = bgNameArr[nowNeedSelectIndex];
				}
			}
			else
			{
				Debug.LogError("当前背景index超出配置范围：" + nowNeedSelectIndex);
			}
			yield return new WaitForSeconds(1f);
		}
	}
}

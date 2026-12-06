using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class FeatureUnlockManager : WMBaseDialog
{
	public float TitleTime;

	public Transform ItemGroup;

	public RawImage Bg;

	public float ItemsBGYScale;

	public CanvasGroup ItemsBG;

	public float ItemsBGTime;

	public float ItemShowTime;

	public float ItemWaitTime;

	public int ShowMaxNum;

	private List<FeatureType> _typeShowList;

	private List<FeatureType> _nextList = new List<FeatureType>();

	private static FeatureUnlockManager _inst;

	private CallbackVoid _closeBack;

	public static FeatureUnlockManager Inst
	{
		get
		{
			if (_inst == null)
			{
				GameObject gameObject = new GameObject("FeatureUnlockManager");
				Object.DontDestroyOnLoad(gameObject);
				_inst = gameObject.RequireHotComponent<FeatureUnlockManager>();
			}
			return _inst;
		}
	}

	public static bool FeatureLocked(FeatureType featureKey, bool showTips = false)
	{
		if (!LogicCache.DicFeatureUnlockConfig.ContainsKey((int)featureKey))
		{
			return false;
		}
		if (LogicCache.GetDicByKey((int)featureKey, LogicCache.DicFeatureUnlockConfig).get_Item("is_open") == "1")
		{
			return false;
		}
		bool flag = !LocalPlayer.inst.model.unlock_featrue.ContainsKey(featureKey);
		if (flag && showTips)
		{
			string text = Cookie.GetPrivate("willShowFeature", string.Empty);
			List<FeatureType> list = new List<FeatureType>();
			string[] array = text.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					list.Add((FeatureType)int.Parse(array[i]));
				}
			}
			if (list.Contains(featureKey))
			{
				AlertManager.ShowMini(HotBehaviour.LANG("2052"));
			}
			else
			{
				string key = LogicCache.GetDicByKey((int)featureKey, LogicCache.DicFeatureUnlockConfig).get_Item("locked_tips");
				AlertManager.ShowMini(HotBehaviour.LANG(key));
			}
		}
		return flag;
	}

	public static FeatureUnlockManager CheckFeatureUnlock(List<FeatureType> featureTypesList, CallbackVoid closeBack = null)
	{
		FeatureUnlockManager featureUnlockManager = LogicUtils.AddChild<FeatureUnlockManager>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/UICommon/FunctionUlockDialog", -1, string.Empty);
		featureUnlockManager.Init(featureTypesList, closeBack);
		return featureUnlockManager;
	}

	private void Init(List<FeatureType> featureTypesList, CallbackVoid closeBack = null)
	{
		_closeBack = closeBack;
		EffectUtils.ShowBlurEffect(gameObject, Bg);
		_typeShowList = featureTypesList;
		CheckNeedShow();
		DoItems(_nextList);
		string text = "解锁功能:";
		for (int i = 0; i < featureTypesList.Count; i++)
		{
			text = text + featureTypesList.get_Item(i).ToString() + ",";
		}
		NeteaseLog.SendTutorialMessage(string.Empty, text, 0L, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.Mainscene);
	}

	private void DoItems(List<FeatureType> featureTypesList)
	{
		List<UnLockItemCtrl> list = new List<UnLockItemCtrl>();
		foreach (FeatureType featureTypes in featureTypesList)
		{
			UnLockItemCtrl item = UnLockItemCtrl.GetItem(ItemGroup);
			item.Show(featureTypes);
			item.Bg.GetComponent<CanvasGroup>().alpha = 0f;
			list.Add(item);
		}
		Sequence s = DOTween.Sequence();
		for (int i = 0; i < list.Count; i++)
		{
			UnLockItemCtrl item2 = list.get_Item(i);
			s.Append(list.get_Item(i).transform.DOScale(Vector3.one, ItemShowTime).OnPlay(() =>
			{
				WMTimer.Delay(0f, () =>
				{
					item2.ShowLight();
				});
			}));
			s.Join(list.get_Item(i).Bg.GetComponent<CanvasGroup>().DOFade(1f, ItemShowTime).SetEase(Ease.InCubic));
			s.AppendInterval(ItemWaitTime);
		}
	}

	private IEnumerator ShowUnlockFeatrue(Queue<string> keyQueue)
	{
		while (keyQueue.Count > 0)
		{
			AlertManager.ShowMini(HotBehaviour.LANG(keyQueue.Dequeue()));
			yield return new WaitForSeconds(4f);
		}
	}

	public bool CheckNeedShow()
	{
		if (_typeShowList.Count != 0)
		{
			_nextList.Clear();
			int count = ((ShowMaxNum >= _typeShowList.Count) ? _typeShowList.Count : ShowMaxNum);
			for (int i = 0; i < ShowMaxNum && i < _typeShowList.Count; i++)
			{
				_nextList.Add(_typeShowList.get_Item(i));
			}
			_typeShowList.RemoveRange(0, count);
			return true;
		}
		return false;
	}

	public void Hide()
	{
		if (CheckNeedShow())
		{
			Common.ClearChilds(ItemGroup);
			DoItems(_nextList);
			return;
		}
		if (_closeBack != null && _closeBack != null)
		{
			_closeBack();
		}
		HideDialog();
	}

	public static bool ShouldGuideFeature(FeatureType type)
	{
		return LogicCache.DicFeatureUnlockConfig.get_Item((int)type).get_Item("has_force_guide") == "0" && LocalPlayer.inst.model.unlock_featrue.ContainsKey(type) && !LocalPlayer.inst.model.unlock_featrue.get_Item(type);
	}

	public static bool FinishFeatureGuide(FeatureType featureType)
	{
		if (!LocalPlayer.inst.model.unlock_featrue.ContainsKey(featureType))
		{
			Debug.LogError("检查未解锁为什么开始检查引导:" + featureType);
			return false;
		}
		if (LocalPlayer.inst.model.unlock_featrue.get_Item(featureType))
		{
			Debug.LogError("该功能已经完成引导: " + featureType);
			return false;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("featrue", (object)(int)featureType);
		string text = LogicCache.DicFeatureUnlockConfig.get_Item((int)featureType).get_Item("guide_dictionary_id");
		if (LogicCache.DicGuideDictionaryConfig.ContainsKey(int.Parse(text)))
		{
			dictionary.set_Item("guideDicType", (object)text);
			dictionary.set_Item("guideDicTypeStage", (object)1);
			LocalPlayer.inst.model.RefreshGuideDictionary((GuideDictionaryType)int.Parse(text), 1);
		}
		RpcClient.inst.RpcWithoutBack("main.logic_unlock_function.on_finish_function_guide", dictionary);
		LocalPlayer.inst.model.FinishGuide(featureType);
		return true;
	}

	public static void ShowGuideDictionary(FeatureType featureType, CallBackVoid callback = null)
	{
		string text = LogicCache.DicFeatureUnlockConfig.get_Item((int)featureType).get_Item("guide_dictionary_id");
		if (LogicCache.DicGuideDictionaryConfig.ContainsKey(int.Parse(text)))
		{
			GuideDictionaryType guideDictionaryType = (GuideDictionaryType)int.Parse(text);
			if (!LocalPlayer.inst.model.guide_dictionary_stage.ContainsKey(guideDictionaryType) || LocalPlayer.inst.model.guide_dictionary_stage.get_Item(guideDictionaryType).Count == 0)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.set_Item("guideDicType", (object)text);
				dictionary.set_Item("guideDicTypeStage", (object)1);
				LocalPlayer.inst.model.RefreshGuideDictionary((GuideDictionaryType)int.Parse(text), 1);
				RpcClient.inst.RpcWithoutBack("main.logic_unlock_function.on_finish_function_guide", dictionary);
			}
			GuideDictionaryDialogCtrl dialog = GuideDictionaryDialogCtrl.GetDialog();
			dialog.Init(guideDictionaryType, callback);
		}
	}

	public static void ShowGuideDictionary(GuideDictionaryType guideDictionaryType, CallBackVoid callback = null)
	{
		if (LogicCache.DicGuideDictionaryConfig.ContainsKey((int)guideDictionaryType))
		{
			if (!LocalPlayer.inst.model.guide_dictionary_stage.ContainsKey(guideDictionaryType) || LocalPlayer.inst.model.guide_dictionary_stage.get_Item(guideDictionaryType).Count == 0)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.set_Item("guideDicType", (object)(int)guideDictionaryType);
				dictionary.set_Item("guideDicTypeStage", (object)1);
				LocalPlayer.inst.model.RefreshGuideDictionary(guideDictionaryType, 1);
				RpcClient.inst.RpcWithoutBack("main.logic_unlock_function.on_finish_function_guide", dictionary);
			}
			GuideDictionaryDialogCtrl dialog = GuideDictionaryDialogCtrl.GetDialog();
			dialog.Init(guideDictionaryType, callback);
		}
	}

	public static void BeforeBattleUnlockGuideDictionary(object dicInfo)
	{
		List<object> list = dicInfo as List<object>;
		foreach (object item in list)
		{
			Dictionary<string, object> dictionary = item as Dictionary<string, object>;
			GuideDictionaryType guideType = (GuideDictionaryType)int.Parse(dictionary.Keys.ToList().get_Item(0));
			int stageId = int.Parse(dictionary.Values.ToList().get_Item(0).ToString());
			LocalPlayer.inst.model.RefreshGuideDictionary(guideType, stageId);
		}
	}
}

using System;
using UnityEngine;

public class TestSettingBase : HotBehaviour
{
	public const string INVALIDE_KEY = "-1";

	public static bool isOpen;

	public virtual GameObject Show(Transform ts)
	{
		return null;
	}

	public virtual GameObject Show(Transform ts, StoryDialogCtrl StoryDialogCtrl, Action clear)
	{
		return null;
	}

	public virtual GameObject Show(CallbackVoid callback)
	{
		return null;
	}

	public virtual void Init(StoryDialogCtrl ts, Action clear)
	{
	}

	public virtual string GetAttackSelectTimeline(string modelName)
	{
		return null;
	}

	public virtual string GetSkillSelectTimeline(string modelName)
	{
		return null;
	}

	public virtual TestSettingBase Show(Transform parent, RectTransform posTs, RectTransform scaleTs, string key, string posKeyStr, string scaleKeyStr)
	{
		Debug.LogError("调用父类");
		return null;
	}

	public static string GetKey(int cardId, int skinId)
	{
		return cardId + "_" + skinId;
	}

	public virtual string OnClickNext(int cardId, int skinId)
	{
		return null;
	}

	public virtual string OnClickPrev(int cardId, int skinId)
	{
		return null;
	}

	public static void GetCardIdAndSkinId(string key, out int cardId, out int skinId)
	{
		string[] array = key.Split('_');
		cardId = int.Parse(array[0]);
		skinId = int.Parse(array[1]);
	}
}

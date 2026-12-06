using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ActivityBaseCtrl : HotBehaviour
{
	protected int _activityId;

	public static ActivityBaseCtrl GetPanel(Transform parent, int activityId)
	{
		string text = LogicCache.DicActivityOpenTimeConfig.get_Item(activityId).get_Item("prefab_name");
		ActivityBaseCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/ActivityScene/" + text, -1, string.Empty).GetHotComponent<ActivityBaseCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public virtual void Init(int activityId, ActivitySceneCtrl activitySceneCtrl)
	{
	}

	public virtual void InitReturnTeam(int activityId, ReturnTeamSceneCtrl returnTeamSceneCtrl)
	{
	}

	public virtual void OnClickExplain()
	{
		TrialActivityExplainDialogCtrl dialog = TrialActivityExplainDialogCtrl.GetDialog();
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicActivityChapterConfig.get_Item(7 + "_" + _activityId);
		dialog.Init(HotBehaviour.LANG("1383"), readOnlyDictionary.get_Item("panel_desc"));
	}

	protected IEnumerator ChangeCd(long endTime, Coroutine coroutine, Text ActivityLastTime)
	{
		int lastTime = (int)(endTime - RpcClient.inst.ServerTime);
		ShowCdText(lastTime, ActivityLastTime);
		while (lastTime >= 0)
		{
			yield return new WaitForSeconds(1f);
			lastTime--;
			ShowCdText(lastTime, ActivityLastTime);
		}
		if (lastTime <= 0)
		{
			StopCoroutine(coroutine);
			ActivityLastTime.text = HotBehaviour.LANG("1109") + string.Format(HotBehaviour.LANG("1681"), 0, 0);
		}
	}

	public static void ShowCdText(int lastTime, Text ActivityLastTime)
	{
		int num = lastTime / 86400;
		int num2 = (lastTime - num * 86400) / 3600;
		int num3 = (lastTime - num * 86400 - num2 * 3600) / 60;
		int num4 = lastTime - num * 86400 - num2 * 3600 - 60 * num3;
		if (num >= 1)
		{
			ActivityLastTime.text = string.Format(HotBehaviour.LANG("1378"), num, num2);
		}
		else if (num2 >= 1)
		{
			ActivityLastTime.text = HotBehaviour.LANG("1109") + string.Format(HotBehaviour.LANG("1680"), num2, num3);
		}
		else
		{
			ActivityLastTime.text = HotBehaviour.LANG("1109") + string.Format(HotBehaviour.LANG("1681"), num3, num4);
		}
	}
}

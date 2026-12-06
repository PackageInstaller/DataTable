using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapDropSceneCtrl : WMBaseDialog
{
	public GridLayoutGroup GroupFirst;

	public GridLayoutGroup GroupStarts;

	public GridLayoutGroup GroupStarts2;

	public GridLayoutGroup GroupStarts1;

	public GridLayoutGroup GroupCommon;

	public RawImage BG;

	public GameObject FirstGetMask;

	public GameObject Starts3;

	public GameObject Starts2;

	public GameObject Starts1;

	public GameObject Common;

	private IReadOnlyDictionary<string, string> _stageInfo;

	public static MapDropSceneCtrl Show(MapRecord mapRecored, string[] resFirst, string[] resThree, string[] resTwo, string[] resOne, string[] resList, CallbackVoid callback)
	{
		MapDropSceneCtrl mapDropSceneCtrl = LogicUtils.AddChild<MapDropSceneCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/ChapterStoryLine/MapDropScene", -1, string.Empty);
		mapDropSceneCtrl.Init(mapRecored, resFirst, resThree, resTwo, resOne, resList, callback);
		return mapDropSceneCtrl;
	}

	public void Init(MapRecord mapRecored, string[] resFirst, string[] resThree, string[] resTwo, string[] resOne, string[] resList, CallbackVoid callBack)
	{
		EffectUtils.ShowBlurEffect(gameObject, BG);
		IReadOnlyDictionary<string, string> mapsDicByKey = LogicCache.GetMapsDicByKey(mapRecored.MapId);
		int num = int.Parse(mapsDicByKey.get_Item("type"));
		if (num == 12 || num == 13)
		{
			Starts3.SetActive(value: false);
			Starts2.SetActive(value: false);
			Starts1.SetActive(value: false);
			Common.SetActive(value: false);
		}
		for (int i = 0; i < resFirst.Length; i++)
		{
			if (!string.IsNullOrEmpty(resFirst[i]))
			{
				CommonResItemCtrl item = CommonResItemCtrl.GetItem(GroupFirst.gameObject, null);
				item.ShowMapDropRate(resFirst[i], HotBehaviour.LANG("384"), useNew: true);
				if (mapRecored.HaveWin)
				{
					FirstGetMask.SetActive(value: true);
				}
			}
		}
		for (int j = 0; j < resThree.Length; j++)
		{
			if (!string.IsNullOrEmpty(resThree[j]))
			{
				CommonResItemCtrl item2 = CommonResItemCtrl.GetItem(GroupStarts.gameObject, null);
				item2.ShowMapDropRate(resThree[j], HotBehaviour.LANG("790"), useNew: true);
			}
		}
		for (int k = 0; k < resTwo.Length; k++)
		{
			if (!string.IsNullOrEmpty(resTwo[k]))
			{
				CommonResItemCtrl item3 = CommonResItemCtrl.GetItem(GroupStarts2.gameObject, null);
				item3.ShowMapDropRate(resTwo[k], HotBehaviour.LANG("790"), useNew: true);
			}
		}
		for (int l = 0; l < resOne.Length; l++)
		{
			if (!string.IsNullOrEmpty(resOne[l]))
			{
				CommonResItemCtrl item4 = CommonResItemCtrl.GetItem(GroupStarts1.gameObject, null);
				item4.ShowMapDropRate(resOne[l], HotBehaviour.LANG("790"), useNew: true);
			}
		}
		for (int m = 0; m < resList.Length; m++)
		{
			if (!string.IsNullOrEmpty(resList[m]))
			{
				CommonResItemCtrl item5 = CommonResItemCtrl.GetItem(GroupCommon.gameObject, null);
				string[] array = resList[m].Split(',');
				if (int.Parse(array[1]) == 100)
				{
					item5.ShowMapDropRate(array[0], HotBehaviour.LANG("1036"), useNew: true);
				}
				else
				{
					item5.ShowMapDropRate(array[0], array[1] + HotBehaviour.LANG("837"), useNew: true);
				}
			}
		}
	}

	public void OnClickClose()
	{
		HotBehaviour.Destroy(gameObject);
	}
}

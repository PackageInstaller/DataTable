using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ResourcesPanelCtrl : HotBehaviour
{
	public Toggle Exercise;

	public GameObject ExerciseLight;

	public Toggle Combat;

	public GameObject CombatLight;

	public GameObject Group;

	public Dictionary<int, ResAndChallengeItemCtrl> _collectChapters = new Dictionary<int, ResAndChallengeItemCtrl>();

	public GameObject DoubleTag;

	public Text DoubleTagText;

	private List<int> ExerciseList = new List<int>();

	private List<int> CombatList = new List<int>();

	private CallBackInt _callback;

	public static ResourcesPanelCtrl GetPanel(GameObject parent)
	{
		ResourcesPanelCtrl hotComponent = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/ChapterScene/ResourcesPanel", -1, string.Empty).GetHotComponent<ResourcesPanelCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	private void OnEnable()
	{
		Exercise.onValueChanged.AddListener(ToggleExercise);
		Combat.onValueChanged.AddListener(ToggleCombat);
	}

	private void OnDisable()
	{
		Exercise.onValueChanged.RemoveListener(ToggleExercise);
		Combat.onValueChanged.RemoveListener(ToggleCombat);
	}

	public void Init(CallBackInt callback, int jumpChapter = -1)
	{
		_callback = callback;
		IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> collectConfig = LogicCache.DicCollectChapterInfos;
		Dictionary<string, object> openday = new Dictionary<string, object>();
		Dictionary<string, object> rstDic = new Dictionary<string, object>();
		ExerciseList.Clear();
		CombatList.Clear();
		RpcClient.inst.RpcWait("main.logic_chapter.on_get_resourse_open", null, (object rst) =>
		{
			rstDic = rst as Dictionary<string, object>;
			openday = rstDic.get_Item("open") as Dictionary<string, object>;
			foreach (KeyValuePair<string, IReadOnlyDictionary<string, string>> item in collectConfig)
			{
				ResAndChallengeItemCtrl item2 = ResAndChallengeItemCtrl.GetItem(Group);
				int num = int.Parse(item.Value.get_Item("chapterId"));
				item2.Init(num, 5, item.Value, isOpenBottomText: false, isOpenChapterNameText: true, isOpenChallengeNameText: false, (int id) =>
				{
					if (_callback != null)
					{
						_callback(id);
					}
					WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 5 + "_" + id + "_" + item.Value.get_Item("storyLineId"));
				});
				if (!openday.ContainsKey(num.ToString()))
				{
					item2.LockResources();
				}
				_collectChapters.Add(num, item2);
				if (item.Value.get_Item("openTime") == "0")
				{
					ExerciseList.Add(num);
				}
				else
				{
					CombatList.Add(num);
				}
			}
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			for (int num2 = 0; num2 < CombatList.Count; num2++)
			{
				if (!openday.ContainsKey(CombatList.get_Item(num2).ToString()))
				{
					list2.Add(CombatList.get_Item(num2));
				}
				else
				{
					list.Add(CombatList.get_Item(num2));
				}
			}
			list.AddRange(list2);
			CombatList = list;
			foreach (int combat in CombatList)
			{
				_collectChapters.get_Item(combat).transform.SetAsLastSibling();
			}
			if (CombatList.Contains(jumpChapter))
			{
				Combat.isOn = true;
			}
			else
			{
				Exercise.isOn = true;
			}
			List<int> list3 = ActivitySceneCtrl.CheakDoubleActivityTimes(5);
			if (list3.Count > 0)
			{
				DoubleTag.SetActive(value: true);
				DoubleTagText.text = HotBehaviour.LANG("2246") + $"({list3.get_Item(0)}/{list3.get_Item(1)})";
			}
			else
			{
				DoubleTag.SetActive(value: false);
			}
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	public void ToggleExercise(bool isActive)
	{
		ExerciseLight.SetActive(isActive);
		if (isActive)
		{
			for (int i = 0; i < ExerciseList.Count; i++)
			{
				int key = ExerciseList.get_Item(i);
				_collectChapters.get_Item(key).gameObject.SetActive(value: true);
			}
			for (int j = 0; j < CombatList.Count; j++)
			{
				int key2 = CombatList.get_Item(j);
				_collectChapters.get_Item(key2).gameObject.SetActive(value: false);
			}
		}
	}

	public void ToggleCombat(bool isActive)
	{
		CombatLight.SetActive(isActive);
		if (isActive)
		{
			for (int i = 0; i < ExerciseList.Count; i++)
			{
				int key = ExerciseList.get_Item(i);
				_collectChapters.get_Item(key).gameObject.SetActive(value: false);
			}
			for (int j = 0; j < CombatList.Count; j++)
			{
				int key2 = CombatList.get_Item(j);
				_collectChapters.get_Item(key2).gameObject.SetActive(value: true);
			}
		}
	}
}

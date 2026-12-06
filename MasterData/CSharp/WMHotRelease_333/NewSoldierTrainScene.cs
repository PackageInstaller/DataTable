using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NewSoldierTrainScene : WMBaseScene
{
	public GameObject AllChapterAnchor;

	public GameObject AllCourseAnchor;

	public ScrollRect Scroll;

	public RectTransform TitleGroup;

	private Dictionary<int, TrainTypeCtrl> _allTypeDic = new Dictionary<int, TrainTypeCtrl>();

	private Dictionary<string, object> _chapterDic = new Dictionary<string, object>();

	private List<TrainCoursesCtrl> _curCoursesList;

	private UIItemPoolComponent<TrainCoursesCtrl> _coursePool;

	private static int _gotoChapterId = 1;

	private int _gotoMapId = -1;

	private Coroutine _resetCoroutine;

	private void Awake()
	{
		_curCoursesList = new List<TrainCoursesCtrl>();
		_coursePool = new UIItemPoolComponent<TrainCoursesCtrl>();
		_coursePool.Init(CreateCourse, HideCourse);
	}

	private void Start()
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(TitleGroup);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("typeId", (object)8);
		RpcClient.inst.RpcWait("main.logic_chapter.on_getChaptersByType", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			_chapterDic = dictionary2.get_Item("chapterInfo") as Dictionary<string, object>;
			IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> dicTrainChapterInfos = LogicCache.DicTrainChapterInfos;
			foreach (KeyValuePair<string, IReadOnlyDictionary<string, string>> item2 in dicTrainChapterInfos)
			{
				TrainTypeCtrl item = TrainTypeCtrl.GetItem(AllChapterAnchor);
				bool flag = !_chapterDic.ContainsKey(item2.Key);
				if (!string.IsNullOrEmpty(item2.Value.get_Item("lock")))
				{
					flag = true;
				}
				if (!flag)
				{
					item.gameObject.GetComponent<WmCommonToggle>().group = AllChapterAnchor.GetComponentInParent<ToggleGroup>();
				}
				int chapterid = int.Parse(item2.Value.get_Item("chapterId").ToString());
				item.GetTrainType(item2.Value, flag, () =>
				{
					_gotoChapterId = chapterid;
					GetCousesByType(_gotoChapterId);
					if (_resetCoroutine != null)
					{
						StopCoroutine(_resetCoroutine);
					}
					_resetCoroutine = StartCoroutine(ResetContenPos());
				});
				_allTypeDic.Add(chapterid, item);
			}
			if (_allTypeDic.Count > 0)
			{
				_allTypeDic.get_Item(_gotoChapterId).GetComponent<WmCommonToggle>().isOn = true;
				GotoMapPos();
			}
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private IEnumerator ResetContenPos()
	{
		Scroll.inertia = false;
		Vector3 anPos = AllCourseAnchor.GetComponent<RectTransform>().anchoredPosition;
		AllCourseAnchor.GetComponent<RectTransform>().anchoredPosition = new Vector3(anPos.x, 0f, anPos.z);
		yield return 0;
		Scroll.inertia = true;
	}

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		if (sceneData.objParam == null)
		{
			_gotoMapId = -1;
			return;
		}
		string[] array = sceneData.objParam.ToString().Split('_');
		_gotoChapterId = int.Parse(array[1]);
		if (array.Length > 2)
		{
			_gotoMapId = int.Parse(array[2]);
		}
	}

	public void OnClickReturn()
	{
		_gotoChapterId = 1;
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.ReturnScene();
	}

	public void GetCousesByType(int chapterId)
	{
		for (int num = _curCoursesList.Count - 1; num > -1; num--)
		{
			_coursePool.HideObject(_curCoursesList.get_Item(num));
		}
		_curCoursesList.Clear();
		bool flag = _chapterDic.ContainsKey(chapterId.ToString());
		AllCourseAnchor.SetActive(flag);
		if (flag)
		{
			Dictionary<string, object> dictionary = _chapterDic.get_Item(chapterId.ToString()) as Dictionary<string, object>;
			Dictionary<string, object> dictionary2 = dictionary.get_Item("mapsInfo") as Dictionary<string, object>;
			List<IReadOnlyDictionary<string, string>> listByKey = LogicCache.GetListByKey(chapterId.ToString(), LogicCache.DicTrainMapsConfig);
			foreach (IReadOnlyDictionary<string, string> item in listByKey)
			{
				TrainCoursesCtrl trainCoursesCtrl = _coursePool.GetObject();
				trainCoursesCtrl.gameObject.SetActive(value: true);
				trainCoursesCtrl.transform.SetAsLastSibling();
				string text = item.get_Item("id");
				if (dictionary2.ContainsKey(text))
				{
					MapRecord mapRecord = new MapRecord(text, dictionary2.get_Item(text) as Dictionary<string, object>);
					trainCoursesCtrl.ShowCourse(item, mapRecord, isLocked: false);
				}
				else
				{
					MapRecord mapRecord = new MapRecord();
					mapRecord.MapId = text;
					trainCoursesCtrl.ShowCourse(item, mapRecord, isLocked: true);
				}
				_curCoursesList.Add(trainCoursesCtrl);
			}
			if (_curCoursesList.Count > 0)
			{
				float y = _curCoursesList.get_Item(0).GetComponent<RectTransform>().sizeDelta.y;
				Vector3 vector = AllCourseAnchor.GetComponent<RectTransform>().sizeDelta;
				AllCourseAnchor.GetComponent<RectTransform>().sizeDelta = new Vector3(vector.x, (y + AllCourseAnchor.GetComponent<VerticalLayoutGroup>().spacing) * (float)_curCoursesList.Count + 100f, vector.z);
			}
		}
		for (int i = 0; i < _curCoursesList.Count; i++)
		{
			if (i != _curCoursesList.Count - 1)
			{
				if (!_curCoursesList.get_Item(i)._isLocked && !_curCoursesList.get_Item(i + 1)._isLocked)
				{
					_curCoursesList.get_Item(i).transform.SetAsLastSibling();
				}
			}
			else if (_curCoursesList.get_Item(i)._hasWinFirst)
			{
				_curCoursesList.get_Item(i).transform.SetAsLastSibling();
			}
		}
	}

	private void GotoMapPos()
	{
		if (_curCoursesList.Count <= 0 || _gotoMapId == -1)
		{
			return;
		}
		int index = -1;
		float itemHeight = 0f;
		foreach (TrainCoursesCtrl curCourses in _curCoursesList)
		{
			if (int.Parse(curCourses._mapId) == _gotoMapId)
			{
				index = curCourses.transform.GetSiblingIndex();
				itemHeight = curCourses.GetComponent<RectTransform>().sizeDelta.y;
				break;
			}
		}
		if (index > -1)
		{
			WMTimer.WaitForSeveralFrame(1, () =>
			{
				Vector3 vector = AllCourseAnchor.GetComponent<RectTransform>().anchoredPosition;
				AllCourseAnchor.GetComponent<RectTransform>().anchoredPosition = new Vector3(vector.x, (itemHeight + AllCourseAnchor.GetComponent<VerticalLayoutGroup>().spacing) * (float)index, vector.z);
			});
		}
		else
		{
			Debug.LogError("NewSoldierTrainScene.GetCousesByType error: can't find mapId" + _gotoMapId);
		}
		_gotoMapId = -1;
	}

	private TrainCoursesCtrl CreateCourse()
	{
		return TrainCoursesCtrl.GetItem(AllCourseAnchor);
	}

	private void HideCourse(TrainCoursesCtrl item)
	{
		item.gameObject.SetActive(value: false);
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			_gotoChapterId = 1;
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			HotBehaviour.DestroyImmediate(gameObject);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}

	public override void OnSceneWillDestroy()
	{
		base.OnSceneWillDestroy();
		sceneData.objParam = null;
	}
}

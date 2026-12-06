using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GuideDictionaryDialogCtrl : WMBaseDialog
{
	public Transform PointGroup;

	public RawImage GuideImg;

	public ToggleGroup TypeToggleGroup;

	public ToggleGroup TypeItemToggleGroup;

	public Text GuideNum;

	public Text ImgIndex;

	public GameObject LastBtn;

	public GameObject NextBtn;

	public Text ImgArrName;

	public RectTransform Content;

	public RectTransform Mask;

	private List<GameObject> _miniIcon = new List<GameObject>();

	private List<string> _guideImgList = new List<string>();

	private int _currentIndex;

	private CallBackVoid _closeback;

	private GuideTypeBtnCtrl _selectTypeBtn;

	private GuideAltaBtnCtrl _selectGuideAltaBtn;

	private int _unLockNum;

	private Queue<GameObject> _pointPool = new Queue<GameObject>();

	private List<GameObject> _redPointList;

	private GuideDictionaryType _initType;

	private string _initChoseImg;

	private int _initChoseIndex;

	private int _initStage;

	private float _startX;

	public static GuideDictionaryDialogCtrl GetDialog()
	{
		GuideDictionaryDialogCtrl guideDictionaryDialogCtrl = LogicUtils.AddChild<GuideDictionaryDialogCtrl>(UIRootCtrl.inst.canvas_top.transform, "ScenePrefabs/Guide/GuideDictionaryDialog.prefab", -1, string.Empty);
		guideDictionaryDialogCtrl.transform.SetAsFirstSibling();
		UIRootCtrl.inst.HideUIPanel();
		return guideDictionaryDialogCtrl;
	}

	public void Init(GuideDictionaryType guideType, CallBackVoid closeback = null, int initSatge = 1)
	{
		IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> dicGuideTypeConfig = LogicCache.DicGuideTypeConfig;
		_closeback = closeback;
		_initType = guideType;
		_initStage = initSatge;
		foreach (KeyValuePair<string, List<IReadOnlyDictionary<string, string>>> item5 in dicGuideTypeConfig)
		{
			string[] array = item5.Value.get_Item(0).get_Item("dictionary_id").Split(';');
			if (array.Length == 0)
			{
				continue;
			}
			GuideTypeBtnCtrl item = GuideTypeBtnCtrl.GetItem(TypeToggleGroup.transform);
			List<GuideDictionaryType> list = new List<GuideDictionaryType>();
			for (int i = 0; i < array.Length; i++)
			{
				GuideDictionaryType tempType = (GuideDictionaryType)int.Parse(array[i]);
				if (LocalPlayer.inst.model.guide_dictionary_stage.ContainsKey(tempType))
				{
					list.Add(tempType);
					GuideAltaBtnCtrl item2 = GuideAltaBtnCtrl.GetItem(item.FeatureGroup.transform);
					item2.Init(tempType, () =>
					{
						RefreshPanel(tempType);
					});
					item2.Toggle.group = TypeItemToggleGroup;
					_unLockNum++;
					if (tempType == guideType)
					{
						_selectTypeBtn = item;
						_selectGuideAltaBtn = item2;
					}
				}
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(item.FeatureGroup.transform as RectTransform);
			if (list.Count == 0)
			{
				item.gameObject.SetActive(value: false);
			}
			else
			{
				item.Init(item5.Value.get_Item(0), list.Count, TypeToggleGroup);
			}
		}
		GuideNum.text = string.Format(HotBehaviour.LANG("1257"), "<color=#ea6d08>" + _unLockNum + "</color>");
		if (LocalPlayer.inst.model.new_guide_dic_list.Count != 0)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.set_Item("type_name", HotBehaviour.LANG("1474"));
			dictionary.set_Item("icon_name", "ui-yd-zjtb");
			GuideTypeBtnCtrl item3 = GuideTypeBtnCtrl.GetItem(TypeToggleGroup.transform);
			item3.Init(dictionary, LocalPlayer.inst.model.new_guide_dic_list.Count, TypeToggleGroup);
			for (int num = LocalPlayer.inst.model.new_guide_dic_list.Count - 1; num >= 0; num--)
			{
				GuideDictionaryType newGuideType = LocalPlayer.inst.model.new_guide_dic_list.get_Item(num);
				GuideAltaBtnCtrl item4 = GuideAltaBtnCtrl.GetItem(item3.FeatureGroup.transform);
				item4.Init(newGuideType, () =>
				{
					RefreshPanel(newGuideType);
				});
				item4.Toggle.group = TypeItemToggleGroup;
				if (newGuideType == guideType)
				{
					_selectTypeBtn = item3;
					_selectGuideAltaBtn = item4;
				}
			}
			item3.transform.SetAsFirstSibling();
		}
		_selectTypeBtn.Toggle.isOn = true;
		_selectGuideAltaBtn.Toggle.isOn = true;
		LayoutRebuilder.ForceRebuildLayoutImmediate(Content);
		float num2 = 38f;
		float height = Mask.rect.height;
		float num3 = _selectGuideAltaBtn.transform.position.y - num2 / 2f - (Mask.transform.position.y - height / 2f);
		if (num3 < 0f)
		{
			Content.localPosition = new Vector2(Content.localPosition.x, Content.localPosition.y - num3 + 30f);
		}
	}

	private void RefreshPanel(GuideDictionaryType guideDicType)
	{
		_currentIndex = 0;
		_guideImgList.Clear();
		for (int i = 0; i < _miniIcon.Count; i++)
		{
			_miniIcon.get_Item(i).SetActive(value: false);
			_miniIcon.get_Item(i).transform.parent.gameObject.SetActive(value: false);
			_pointPool.Enqueue(_miniIcon.get_Item(i).transform.parent.gameObject);
		}
		_miniIcon.Clear();
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicGuideDictionaryConfig.get_Item((int)guideDicType);
		ImgArrName.text = string.Format("· {0} ·", readOnlyDictionary.get_Item("atlas_name"));
		string[] array = readOnlyDictionary.get_Item("guide_image").Split('#');
		List<int> list = LocalPlayer.inst.model.guide_dictionary_stage.get_Item(guideDicType);
		List<string> list2 = new List<string>();
		foreach (int item in list)
		{
			string[] collection = array[item - 1].Split(';');
			list2.AddRange(collection);
		}
		foreach (string item2 in list2)
		{
			_guideImgList.Add(item2);
			GameObject gameObject;
			if (_pointPool.Count != 0)
			{
				gameObject = _pointPool.Dequeue();
				gameObject.SetActive(value: true);
			}
			else
			{
				gameObject = LogicUtils.AddGameObjectChild(PointGroup, "ScenePrefabs/Guide/Point.prefab", -1, string.Empty).gameObject;
			}
			gameObject.transform.SetAsLastSibling();
			_miniIcon.Add(gameObject.transform.GetChild(0).gameObject);
		}
		if (_miniIcon.Count == 0)
		{
			Debug.LogError("检查" + guideDicType.ToString() + "在解锁配置表是否配置有图片");
			return;
		}
		if (_miniIcon.Count == 1)
		{
			PointGroup.gameObject.SetActive(value: false);
		}
		else
		{
			PointGroup.gameObject.SetActive(value: true);
		}
		if (guideDicType == _initType)
		{
			IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicGuideDictionaryConfig = LogicCache.DicGuideDictionaryConfig;
			string[] array2 = dicGuideDictionaryConfig.get_Item((int)guideDicType).get_Item("stage_first_img").Split('#');
			if (_initStage <= array2.Length)
			{
				_initChoseImg = array2[_initStage - 1];
				_initChoseIndex = GetNowImgIndex();
			}
			else
			{
				_initChoseIndex = 0;
			}
		}
		else
		{
			_initChoseIndex = 0;
		}
		ShowScene(_initChoseIndex);
	}

	private void ShowScene(int newScene)
	{
		_miniIcon.get_Item(_currentIndex).SetActive(value: false);
		WMClientLanguage.SetLanguageTexture(GuideImg, "Textures/GuidePanel/" + _guideImgList.get_Item(newScene) + ".png", (Texture tex) =>
		{
			GuideImg.SetNativeSize();
		});
		_miniIcon.get_Item(newScene).SetActive(value: true);
		_currentIndex = newScene;
		if (_currentIndex == 0)
		{
			LastBtn.SetActive(value: false);
		}
		else
		{
			LastBtn.SetActive(value: true);
		}
		if (_currentIndex == _guideImgList.Count - 1)
		{
			NextBtn.SetActive(value: false);
		}
		else
		{
			NextBtn.SetActive(value: true);
		}
		ImgIndex.text = (_currentIndex + 1).ToString("00");
	}

	public void ClickToLeft()
	{
		int num = _currentIndex - 1;
		if (num >= 0)
		{
			ShowScene(num);
		}
	}

	public void ClickToRight()
	{
		int num = _currentIndex + 1;
		if (num < _guideImgList.Count)
		{
			ShowScene(num);
		}
	}

	public int GetNowImgIndex()
	{
		int result = 0;
		for (int i = 0; i < _guideImgList.Count; i++)
		{
			if (_guideImgList.get_Item(i) == _initChoseImg)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public void ClickReturn()
	{
		if (_closeback != null && _closeback != null)
		{
			_closeback();
		}
		HideDialog();
	}

	private void OnBeginDrag(PointerEventData eventData)
	{
		_startX = eventData.position.x;
	}

	private void OnEndDrag(PointerEventData eventData)
	{
		if (Mathf.Abs(eventData.delta.x) >= Mathf.Abs(eventData.delta.y))
		{
			if (eventData.position.x > _startX)
			{
				ClickToLeft();
			}
			else
			{
				ClickToRight();
			}
		}
	}

	private new void OnDestroy()
	{
		base.OnDestroy();
		UIRootCtrl.inst.ShowUIPanel();
	}
}

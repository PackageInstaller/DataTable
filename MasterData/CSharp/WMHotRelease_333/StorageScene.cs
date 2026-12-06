using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class StorageScene : WMBaseScene
{
	public enum ResGroupType
	{
		None = -1,
		All = 0,
		Cost = 1,
		Grow = 2,
		Build = 3,
		Craft = 100
	}

	public List<GameObject> _typeToggleList;

	public RectTransform ResItemParent;

	public GameObject ResItemHideParent;

	public WMScrollGridGroup ScrollGridGroup;

	public List<RectTransform> ClassTagsTxtRectList;

	public float ResDoFadeTime;

	public CanvasGroup MainAnchorCG;

	public CanvasGroup CraftAnchorCG;

	public GameObject CraftBtnObj;

	public Text TitleNameText;

	private CraftPanelCtrl _craftPanelCtrl;

	private Toggle[] _typeToggleArr;

	private List<int>[] _typeResArr = new List<int>[4];

	private List<int> _allRes = new List<int>();

	private List<int> _costRes = new List<int>();

	private List<int> _growRes = new List<int>();

	private List<int> _buildRes = new List<int>();

	private List<GameObject> _typeSelectedUI = new List<GameObject>();

	private List<GameObject> _typeDeselectedUI = new List<GameObject>();

	private List<Animator> _animatorsList = new List<Animator>();

	private int _craftResId;

	private Dictionary<int, StorageResItemCtrl> _currentShowResItemDic = new Dictionary<int, StorageResItemCtrl>();

	private Queue<StorageResItemCtrl> _resItemQueue = new Queue<StorageResItemCtrl>();

	private Dictionary<int, ResourceModel> _allResDic = new Dictionary<int, ResourceModel>();

	private ResGroupType _curSelectGroup = ResGroupType.None;

	private Tweener _resFade;

	private void OnEnable()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		if (resourceContainer != null)
		{
			resourceContainer.OnChanged += ChangeRes;
		}
	}

	private void OnDisable()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		if (resourceContainer != null)
		{
			resourceContainer.OnChanged -= ChangeRes;
		}
	}

	private void ChangeRes(ResourceModel resModel)
	{
		int num = int.Parse(LogicCache.DicResInfo.get_Item(resModel.r_id).get_Item("group"));
		if (num == 0 || resModel.r_type == 1 || resModel.r_type == 6)
		{
			return;
		}
		if (!_allResDic.ContainsKey(resModel.r_id))
		{
			ResourceModel resourceModel = new ResourceModel();
			resourceModel.r_type = resModel.r_type;
			resourceModel.r_id = resModel.r_id;
			resourceModel.r_num = resModel.r_num;
			_allResDic.set_Item(resourceModel.r_id, resourceModel);
		}
		else
		{
			_allResDic.get_Item(resModel.r_id).r_num = resModel.r_num;
		}
		if (resModel.r_num <= 0 && _typeResArr[num].Contains(resModel.r_id) && LogicCache.DicResInfo.get_Item(resModel.r_id).get_Item("gather_in_storage") == "1")
		{
			if (_curSelectGroup == ResGroupType.All || _curSelectGroup == (ResGroupType)num)
			{
				for (int i = 0; i < _typeResArr[(int)_curSelectGroup].Count; i++)
				{
					if (_typeResArr[(int)_curSelectGroup].get_Item(i) == resModel.r_id)
					{
						ScrollGridGroup.OnRemoveOneItem(i);
						break;
					}
				}
			}
			_typeResArr[num].Remove(resModel.r_id);
			_typeResArr[0].Remove(resModel.r_id);
			return;
		}
		if (_typeResArr[num].Contains(resModel.r_id) && LogicCache.DicResInfo.get_Item(resModel.r_id).get_Item("gather_in_storage") == "1")
		{
			if (_curSelectGroup != ResGroupType.All && _curSelectGroup != (ResGroupType)num)
			{
				return;
			}
			for (int j = 0; j < _typeResArr[(int)_curSelectGroup].Count; j++)
			{
				if (_typeResArr[(int)_curSelectGroup].get_Item(j) == resModel.r_id)
				{
					ScrollGridGroup.TryRefreshOneItem(j);
					break;
				}
			}
			return;
		}
		CheckAndAddResToList(resModel.r_id, _typeResArr[0]);
		CheckAndAddResToList(resModel.r_id, _typeResArr[num]);
		_typeResArr[0].Sort((int a, int b) => CheckType2(a, b));
		_typeResArr[num].Sort((int a, int b) => CheckType2(a, b));
		if (_curSelectGroup != ResGroupType.All && _curSelectGroup != (ResGroupType)num)
		{
			return;
		}
		List<int> list = _typeResArr[(int)_curSelectGroup];
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			if (list.get_Item(num2) == resModel.r_id)
			{
				ScrollGridGroup.TryOnAddOneItem(num2);
				break;
			}
		}
	}

	public override void OnSceneForwarded()
	{
		ResGroupType enterType = ResGroupType.All;
		int craftResId = -1;
		if (sceneData.objParam != null)
		{
			string[] array = sceneData.objParam.ToString().Split('_');
			enterType = (ResGroupType)int.Parse(array[0]);
			if (array.Length > 1)
			{
				craftResId = int.Parse(array[1]);
			}
		}
		CraftBtnObj.SetActive(value: true);
		InitScene(enterType, craftResId);
	}

	private void InitScene(ResGroupType enterType, int craftResId = -1)
	{
		_typeToggleArr = new Toggle[_typeToggleList.Count];
		for (int i = 0; i < _typeToggleList.Count; i++)
		{
			_typeToggleArr[i] = _typeToggleList.get_Item(i).GetComponent<Toggle>();
			_typeSelectedUI.Add(_typeToggleArr[i].transform.GetChild(0).gameObject);
			_typeDeselectedUI.Add(_typeToggleArr[i].transform.GetChild(1).gameObject);
			_animatorsList.Add(_typeToggleArr[i].transform.GetChild(2).GetComponent<Animator>());
		}
		ScrollGridGroup.Init(ShowResItem, HideResItem, RefreshResItemIndex, RefreshResItemPos, RefreshResItemCount);
		_typeToggleArr[0].onValueChanged.AddListener(OnTypeAllChanged);
		_typeToggleArr[1].onValueChanged.AddListener(OnTypeCostChanged);
		_typeToggleArr[2].onValueChanged.AddListener(OnTypeGrowChanged);
		_typeToggleArr[3].onValueChanged.AddListener(OnTypeBuildChanged);
		InitResInfo(enterType, craftResId);
	}

	private void InitResInfo(ResGroupType enterType, int craftResId)
	{
		RpcClient.inst.RpcWait("main.logic_res.on_get_resInfo", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary2 = dictionary.get_Item("resInfo") as Dictionary<string, object>;
			foreach (KeyValuePair<string, object> item in dictionary2)
			{
				Dictionary<string, object> dictionary3 = item.Value as Dictionary<string, object>;
				if (int.Parse(dictionary3.get_Item("r_type").ToString()) != 1 && int.Parse(dictionary3.get_Item("r_type").ToString()) != 6 && int.Parse(LogicCache.DicResInfo.get_Item(int.Parse(dictionary3.get_Item("r_id").ToString())).get_Item("group")) != 0)
				{
					ResourceModel resourceModel = new ResourceModel
					{
						r_type = int.Parse(dictionary3.get_Item("r_type").ToString()),
						r_id = int.Parse(dictionary3.get_Item("r_id").ToString()),
						r_num = long.Parse(dictionary3.get_Item("r_num").ToString())
					};
					_allResDic.set_Item(resourceModel.r_id, resourceModel);
				}
			}
			FormatRes();
			if (enterType == ResGroupType.Craft)
			{
				_craftResId = craftResId;
				OnClickCraft();
			}
			else
			{
				ShowMainPanel();
				_typeToggleArr[(int)enterType].isOn = true;
			}
		}, (string ex) =>
		{
			Debug.LogError(ex.ToString());
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void FormatRes()
	{
		foreach (KeyValuePair<int, ResourceModel> item in _allResDic)
		{
			if (item.Value.r_num == 0)
			{
				continue;
			}
			if (!LogicCache.DicResInfo.ContainsKey(item.Key))
			{
				if (WMUtilPlatform.IsEditor)
				{
					Debug.LogError("资源已经不在配置表中,ID: " + item.Key);
				}
				continue;
			}
			ResGroupType resGroupType = (ResGroupType)int.Parse(LogicCache.DicResInfo.get_Item(item.Key).get_Item("group"));
			if (resGroupType == ResGroupType.Cost)
			{
				CheckAndAddResToList(item.Key, _costRes);
			}
			else if (resGroupType == ResGroupType.Grow)
			{
				CheckAndAddResToList(item.Key, _growRes);
			}
			else
			{
				if (resGroupType != ResGroupType.Build)
				{
					continue;
				}
				CheckAndAddResToList(item.Key, _buildRes);
			}
			CheckAndAddResToList(item.Key, _allRes);
		}
		_allRes.Sort((int a, int b) => CheckType2(a, b));
		_costRes.Sort((int a, int b) => CheckType2(a, b));
		_growRes.Sort((int a, int b) => CheckType2(a, b));
		_buildRes.Sort((int a, int b) => CheckType2(a, b));
		_typeResArr[0] = _allRes;
		_typeResArr[1] = _costRes;
		_typeResArr[2] = _growRes;
		_typeResArr[3] = _buildRes;
	}

	public static int CheckType2(int a, int b)
	{
		if (a == b)
		{
			return 0;
		}
		int num = int.Parse(LogicCache.DicResInfo.get_Item(a).get_Item("r_type"));
		int num2 = int.Parse(LogicCache.DicResInfo.get_Item(b).get_Item("r_type"));
		if (num == 2 && num2 != 2)
		{
			return 1;
		}
		if (num != 2 && num2 == 2)
		{
			return -1;
		}
		return CheckGroup(a, b);
	}

	private static int CheckGroup(int a, int b)
	{
		int num = int.Parse(LogicCache.DicResInfo.get_Item(a).get_Item("group"));
		int num2 = int.Parse(LogicCache.DicResInfo.get_Item(b).get_Item("group"));
		if (num > num2)
		{
			return 1;
		}
		if (num == num2)
		{
			if (num == 2)
			{
				int num3 = int.Parse(LogicCache.DicResInfo.get_Item(a).get_Item("r_type"));
				if (num3 != 2)
				{
					return CheckResIdDescending(a, b);
				}
				return CheckRarity(a, b);
			}
			return CheckResIdAscending(a, b);
		}
		return -1;
	}

	private static int CheckResIdDescending(int a, int b)
	{
		int num = int.Parse(LogicCache.DicResInfo.get_Item(a).get_Item("r_id"));
		int num2 = int.Parse(LogicCache.DicResInfo.get_Item(b).get_Item("r_id"));
		if (num < num2)
		{
			return 1;
		}
		if (num == num2)
		{
			return 0;
		}
		return -1;
	}

	private static int CheckRarity(int a, int b)
	{
		int num = int.Parse(LogicCache.DicResInfo.get_Item(a).get_Item("rarity"));
		int num2 = int.Parse(LogicCache.DicResInfo.get_Item(b).get_Item("rarity"));
		num = ((num != 0) ? num : 5);
		num2 = ((num2 != 0) ? num2 : 5);
		if (num > num2)
		{
			return 1;
		}
		if (num == num2)
		{
			return CheckResIdAscending(a, b);
		}
		return -1;
	}

	private static int CheckResIdAscending(int a, int b)
	{
		if (a > b)
		{
			return 1;
		}
		if (a == b)
		{
			return 0;
		}
		return -1;
	}

	private void ShowMainPanel()
	{
		_craftResId = -1;
		TitleNameText.text = HotBehaviour.LANG("514");
		MainAnchorCG.alpha = 1f;
		MainAnchorCG.interactable = true;
		CraftAnchorCG.DOFade(0f, 0.1f);
		CraftAnchorCG.interactable = false;
		CraftAnchorCG.blocksRaycasts = false;
		if ((object)_craftPanelCtrl != null)
		{
			_craftPanelCtrl.HideDialog();
		}
	}

	private void OnTypeAllChanged(bool isActive)
	{
		OnChangedShow(ResGroupType.All, isActive);
	}

	private void OnTypeCostChanged(bool isActive)
	{
		OnChangedShow(ResGroupType.Cost, isActive);
	}

	private void OnTypeGrowChanged(bool isActive)
	{
		OnChangedShow(ResGroupType.Grow, isActive);
	}

	private void OnTypeBuildChanged(bool isActive)
	{
		OnChangedShow(ResGroupType.Build, isActive);
	}

	private void OnChangedShow(ResGroupType groupType, bool isActive)
	{
		if (_curSelectGroup != groupType || !isActive)
		{
			sceneData.objParam = (int)groupType;
			_curSelectGroup = groupType;
			CanvasGroup component = ScrollGridGroup.GetComponent<CanvasGroup>();
			component.alpha = 0f;
			if (_resFade != null)
			{
				_resFade.Kill();
			}
			_resFade = component.DOFade(1f, ResDoFadeTime);
			ShowRes(_typeResArr[(int)_curSelectGroup].Count);
			if (isActive)
			{
				PlayBtnAnimator(groupType, 0);
				_typeSelectedUI.get_Item((int)groupType).SetActive(value: true);
				_typeDeselectedUI.get_Item((int)groupType).SetActive(value: false);
			}
			else
			{
				PlayBtnAnimator(groupType, 1);
				_typeSelectedUI.get_Item((int)groupType).SetActive(value: false);
				_typeDeselectedUI.get_Item((int)groupType).SetActive(value: true);
			}
		}
	}

	private void PlayBtnAnimator(ResGroupType groupType, int animatorIndex)
	{
		AnimationClip[] animationClips = _animatorsList.get_Item((int)groupType).runtimeAnimatorController.animationClips;
		_animatorsList.get_Item((int)groupType).enabled = true;
		_animatorsList.get_Item((int)groupType).Play(animationClips[animatorIndex].name);
	}

	private void CheckAndAddResToList(int resId, List<int> list)
	{
		if (LogicCache.DicResInfo.get_Item(resId).get_Item("gather_in_storage") == "0")
		{
			long r_num = ClientCache.GetResourceContainer().GetResById(resId).r_num;
			for (int i = 0; i < r_num; i++)
			{
				list.Add(resId);
			}
		}
		else
		{
			list.Add(resId);
		}
	}

	private void ShowRes(int resCount)
	{
		if (_currentShowResItemDic.Count > 0)
		{
			foreach (KeyValuePair<int, StorageResItemCtrl> item in _currentShowResItemDic)
			{
				StorageResItemCtrl value = item.Value;
				value.SetParent(ResItemHideParent.transform);
				_resItemQueue.Enqueue(value);
			}
			_currentShowResItemDic.Clear();
		}
		ScrollGridGroup.RefreshShow(resCount);
	}

	private StorageResItemCtrl GetResItem()
	{
		if (_resItemQueue.Count == 0)
		{
			return StorageResItemCtrl.GetItem(ResItemHideParent);
		}
		return _resItemQueue.Dequeue();
	}

	private void ShowResItem(int index, Vector2 pos, ScrollRect scroll)
	{
		int resId = _typeResArr[(int)_curSelectGroup].get_Item(index);
		StorageResItemCtrl storageResItemCtrl;
		if (_currentShowResItemDic.ContainsKey(index))
		{
			storageResItemCtrl = _currentShowResItemDic.get_Item(index);
		}
		else
		{
			storageResItemCtrl = GetResItem();
			storageResItemCtrl.SetParent(ResItemParent);
			_currentShowResItemDic.Add(index, storageResItemCtrl);
		}
		storageResItemCtrl.SetLocalPosition(pos);
		storageResItemCtrl.Init(resId, (int id) =>
		{
			StorageResInfoDialogCtrl.GetDialog().Show(id, isJump: true);
		});
	}

	private void HideResItem(int index)
	{
		if (_currentShowResItemDic.ContainsKey(index))
		{
			StorageResItemCtrl storageResItemCtrl = _currentShowResItemDic.get_Item(index);
			storageResItemCtrl.SetParent(ResItemHideParent.transform);
			_resItemQueue.Enqueue(storageResItemCtrl);
			_currentShowResItemDic.Remove(index);
		}
	}

	private void RefreshResItemIndex(int index, int newIndex, Vector2 pos)
	{
		if (_currentShowResItemDic.ContainsKey(index))
		{
			StorageResItemCtrl storageResItemCtrl = _currentShowResItemDic.get_Item(index);
			storageResItemCtrl.Refresh(pos);
			_currentShowResItemDic.Remove(index);
			_currentShowResItemDic.Add(newIndex, storageResItemCtrl);
		}
	}

	private void RefreshResItemPos(int index, Vector2 pos, ScrollRect scroll)
	{
		StorageResItemCtrl storageResItemCtrl = _currentShowResItemDic.get_Item(index);
		storageResItemCtrl.Refresh(pos);
	}

	private void RefreshResItemCount(int index)
	{
		StorageResItemCtrl storageResItemCtrl = _currentShowResItemDic.get_Item(index);
		storageResItemCtrl.RefreshCount();
	}

	public void GotoCraftRes(int craftResId)
	{
		if (!_allResDic.ContainsKey(craftResId))
		{
			AlertManager.ShowMini(HotBehaviour.LANG("2151"));
			return;
		}
		GameObject gameObject = UIRootCtrl.inst.defaultPanel.FindChild("StorageResInfo");
		if ((object)gameObject != null)
		{
			gameObject.GetHotComponent<StorageResInfoDialogCtrl>().HideDialog();
		}
		if (CraftAnchorCG.interactable)
		{
			ChangeCraftPanelSelect(craftResId);
			return;
		}
		_craftResId = craftResId;
		OnClickCraft();
	}

	private void OnClickCraft()
	{
		if (FeatureUnlockManager.FeatureLocked(FeatureType.Craft, showTips: true))
		{
			return;
		}
		if (CraftPanelCtrl.CheckCanCraftRes(_allResDic, ResGroupType.All).Count == 0)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("2147"));
			return;
		}
		TitleNameText.text = HotBehaviour.LANG("514") + "  " + HotBehaviour.LANG("2133");
		sceneData.objParam = 100 + ((_craftResId != -1) ? ("_" + _craftResId) : string.Empty);
		MainAnchorCG.alpha = 0f;
		MainAnchorCG.interactable = false;
		CraftAnchorCG.DOFade(1f, 0.2f);
		CraftAnchorCG.interactable = true;
		CraftAnchorCG.blocksRaycasts = true;
		_craftPanelCtrl = CraftPanelCtrl.GetPanel(CraftAnchorCG.transform);
		_craftPanelCtrl.Show(_allResDic, _craftResId, (string resIdStr) =>
		{
			sceneData.objParam = 100 + "_" + resIdStr;
		});
	}

	private void ChangeCraftPanelSelect(int resId)
	{
		if (!(_craftPanelCtrl == null) && resId != -1)
		{
			_craftPanelCtrl.ForceSelectRes(resId);
		}
	}

	public void OnClickClose()
	{
		if (CraftAnchorCG.interactable)
		{
			ShowMainPanel();
			if (_curSelectGroup == ResGroupType.None)
			{
				_typeToggleArr[0].isOn = true;
			}
		}
		else
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.ReturnScene();
		}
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

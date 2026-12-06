using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using UnityEngine.UI;

public class PlatformTipItemCtrl : HotBehaviour
{
	public Text Name;

	public GameObject CanLvUp;

	private PlatformBaseData _data;

	private ConstructScenceCtrl _sceneCtrl;

	private PlatformType _type;

	private Dictionary<int, int> _lvUpRes = new Dictionary<int, int>();

	private bool _canMove = true;

	private RectTransform _parentRectTransform;

	private Camera _uiCamera;

	public static PlatformTipItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Infrastructure/PlatformTipItem", -1, string.Empty).GetHotComponent<PlatformTipItemCtrl>();
	}

	public void Show(PlatformType type, ConstructScenceCtrl sceneCtrl)
	{
		_type = type;
		_sceneCtrl = sceneCtrl;
		_data = InfrastructController.Inst.GetPlatformData(_type);
		Name.text = _data.PlatformConfig.get_Item("name");
		_parentRectTransform = transform.parent.GetComponent<RectTransform>();
		_uiCamera = UIRootCtrl.inst.uiCamera;
		_canMove = true;
		GetLvUPRes();
	}

	public void OnEnable()
	{
		CinemachineCore.CameraUpdatedEvent.AddListener(UpdatePosition);
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		resourceContainer.OnChanged += ShowLvUP;
	}

	public void OnDisable()
	{
		CinemachineCore.CameraUpdatedEvent.RemoveListener(UpdatePosition);
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		if (resourceContainer != null)
		{
			resourceContainer.OnChanged -= ShowLvUP;
		}
	}

	public void ChangeMovePostion(bool canMove)
	{
		_canMove = canMove;
	}

	private void UpdatePosition(CinemachineBrain cine)
	{
		if (_canMove)
		{
			Vector3 platformPostion = _sceneCtrl.GetPlatformPostion(_data.Position);
			Camera mainCamera = _sceneCtrl.GetMainCamera();
			Vector3 vector = RectTransformUtility.WorldToScreenPoint(mainCamera, platformPostion);
			Vector2 localPoint = Vector2.zero;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(_parentRectTransform, vector, _uiCamera, out localPoint);
			transform.localPosition = localPoint;
		}
	}

	private void GetLvUPRes()
	{
		_lvUpRes.Clear();
		if (_data.Lv >= 5)
		{
			CanLvUp.SetActive(value: false);
			return;
		}
		string key = (int)_data.TypeId + "_" + _data.Lv;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.GetPlatformDicsByType(_data.TypeId).get_Item(key);
		string[] array = readOnlyDictionary.get_Item("sub_res").Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('-');
			int key2 = int.Parse(array2[1]);
			int value = int.Parse(array2[2]);
			_lvUpRes.Add(key2, value);
		}
		CheckLvUP();
	}

	public void ShowLvUP(ResourceModel resModel)
	{
		if (_data.Lv >= 5)
		{
			CanLvUp.SetActive(value: false);
		}
		else if (_lvUpRes.ContainsKey(resModel.r_id))
		{
			CheckLvUP();
		}
	}

	public void CheckLvUP()
	{
		if (_data == null)
		{
			return;
		}
		_data = InfrastructController.Inst.GetPlatformData(_type);
		if (_data.Lv >= 5)
		{
			CanLvUp.SetActive(value: false);
			return;
		}
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		bool flag = true;
		foreach (KeyValuePair<int, int> lvUpRe in _lvUpRes)
		{
			if (flag)
			{
				flag = resourceContainer.CheckResEnoughById(lvUpRe.Key, lvUpRe.Value);
				continue;
			}
			break;
		}
		CanLvUp.SetActive(flag);
	}
}

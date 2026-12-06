using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class ChapterMapBGCtrl : HotBehaviour, IDarkAndLit
{
	public Camera MainCamera;

	public GameObject HideFlagBox;

	public GameObject Flag;

	public GameObject Blurmask;

	public PostProcessVolume Post;

	public GameObject HideItems;

	public StageInfoCtrl RiseBuilding;

	public Transform DissolutionParent;

	private List<MeshRenderer> DissolutionMapProps = new List<MeshRenderer>();

	public float VIGNEETE_SHOW_DURATION;

	public float VIGNEETE_HIDE_DURATION;

	public float VIGNEETE_BEGIN_VAL;

	public float VIGNEETE_END_VAL;

	public float StageMoveTime = 0.15f;

	public float StageMoveWaitTime;

	public float DissolutionTime;

	private Dictionary<int, Dictionary<int, StageInfoCtrl>> _storyLineNodesDic = new Dictionary<int, Dictionary<int, StageInfoCtrl>>();

	private Dictionary<int, GameObject> _storyItem = new Dictionary<int, GameObject>();

	private Dictionary<string, StageInfoCtrl> _stages = new Dictionary<string, StageInfoCtrl>();

	private int _selectStory = -1;

	private int _selectNode = -1;

	private string _selectMap = string.Empty;

	private Vignette _vigneete;

	private MeshRenderer _blurmaskMesh;

	private GameObject _decoration;

	private float _addPos = -2.5f;

	private Sequence _tweener;

	private Tweener _blurmaskTween;

	public float Blurmask_End_Value = 4f;

	public float Blurmask_Begin_Value;

	public float Blurmask_Show_Duration = 0.5f;

	public float Blurmask_Hide_Duration = 0.15f;

	private Tweener _colorTween;

	public float a1;

	public float a2 = 9.2f;

	public float a3 = 9.2f;

	public float a4;

	private Color _color = new Color(0.0007314645f, 0.0005514706f, 0.0004250919f);

	private Tweener _vignetteTween;

	private void Awake()
	{
		MainCamera.gameObject.SetActive(value: false);
	}

	public void Init(int typeId, int chapterId)
	{
		_storyLineNodesDic.Clear();
		_stages.Clear();
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicChapterConfig.get_Item(typeId.ToString()).get_Item(chapterId - 1);
		string[] array = readOnlyDictionary.get_Item("storyLineId").Split(';');
		for (int i = 0; i < transform.childCount; i++)
		{
			StageInfoCtrl hotComponent = transform.GetChild(i).gameObject.GetHotComponent<StageInfoCtrl>();
			_stages.Add(hotComponent.transform.name, hotComponent);
		}
		for (int j = 0; j < array.Length; j++)
		{
			int key = int.Parse(array[j]);
			IReadOnlyDictionary<string, string> readOnlyDictionary2 = LogicCache.DicChapterStoryLineConfig.get_Item(key);
			string[] array2 = readOnlyDictionary2.get_Item("node_id").Split(';');
			if (!_storyLineNodesDic.ContainsKey(key))
			{
				_storyLineNodesDic.Add(key, new Dictionary<int, StageInfoCtrl>());
			}
			for (int k = 0; k < array2.Length; k++)
			{
				int key2 = int.Parse(array2[k]);
				IReadOnlyDictionary<string, string> readOnlyDictionary3 = LogicCache.DicNodeInfos.get_Item(key2);
				string text = readOnlyDictionary3.get_Item("scene_num");
				if (!_stages.ContainsKey(text))
				{
					Debug.LogError("地图节点存在错误：" + text);
				}
				else
				{
					_storyLineNodesDic.get_Item(key).Add(key2, _stages.get_Item(text));
				}
			}
		}
		ChangeFlag(HideFlagBox.transform, isShow: false);
		ChangeBlurmask(HideFlagBox.transform, isShow: false);
		Post.enabled = false;
		_vigneete = Post.profile.GetSetting<Vignette>();
		_blurmaskMesh = Blurmask.GetComponent<MeshRenderer>();
		DissolutionMapProps.Clear();
		for (int l = 0; l < DissolutionParent.childCount; l++)
		{
			DissolutionMapProps.Add(DissolutionParent.GetChild(l).GetComponent<MeshRenderer>());
		}
	}

	public Vector3 GetNodePostion(int storyLineId, int nodeId)
	{
		if (!_storyLineNodesDic.ContainsKey(storyLineId))
		{
			return Vector3.zero;
		}
		if (!_storyLineNodesDic.get_Item(storyLineId).ContainsKey(nodeId))
		{
			return Vector3.zero;
		}
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicNodeInfos.get_Item(nodeId);
		string n = readOnlyDictionary.get_Item("scene_name");
		Transform transform = _storyLineNodesDic.get_Item(storyLineId).get_Item(nodeId).transform.Find(n);
		return transform.position;
	}

	public Vector3 ReturnStartPos(int storyLineId, int nodeId)
	{
		if (nodeId == 11 || nodeId == 12)
		{
			return new Vector3(23.5f, 34f, 105f);
		}
		return new Vector3(-11f, 50f, -8f);
	}

	public Vector3 GetMapPostion(int storyLineId, int nodeId, string mapId)
	{
		if (!_storyLineNodesDic.ContainsKey(storyLineId))
		{
			return Vector3.zero;
		}
		if (!_storyLineNodesDic.get_Item(storyLineId).ContainsKey(nodeId))
		{
			return Vector3.zero;
		}
		_selectMap = mapId;
		IReadOnlyDictionary<string, string> mapsDicByKey = LogicCache.GetMapsDicByKey(mapId);
		string text = mapsDicByKey.get_Item("scene_name");
		if (string.IsNullOrEmpty(text))
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicNodeInfos.get_Item(nodeId);
			text = readOnlyDictionary.get_Item("scene_name");
		}
		Transform transform = _storyLineNodesDic.get_Item(storyLineId).get_Item(nodeId).transform.Find(text);
		ChangeFlag(transform, isShow: true);
		return transform.position + new Vector3(0f, 0f, _addPos);
	}

	public void ChangeSelectNode(int storyLineId, int nodeId)
	{
		if (_selectStory != -1 && _selectNode != -1)
		{
			ChangeNodeState(_selectStory, _selectNode, isChange: false);
		}
		_selectStory = storyLineId;
		_selectNode = nodeId;
		ChangeNodeState(_selectStory, _selectNode, isChange: true);
	}

	public void CancleSelectNode()
	{
		if (_selectStory != -1 && _selectNode != -1)
		{
			ChangeNodeState(_selectStory, _selectNode, isChange: false);
			_selectStory = -1;
			_selectNode = -1;
		}
	}

	private void ChangeNodeState(int storyLineId, int nodeId, bool isChange)
	{
		StageInfoCtrl stageInfoCtrl = _storyLineNodesDic.get_Item(storyLineId).get_Item(nodeId);
		if (_tweener != null)
		{
			_tweener.Kill();
		}
		if (isChange)
		{
			float moveDistance = stageInfoCtrl.MoveDistance;
			_tweener = DOTween.Sequence();
			_tweener.AppendInterval(StageMoveWaitTime);
			_tweener.Append(stageInfoCtrl.transform.DOLocalMoveY(moveDistance, StageMoveTime));
			_tweener.Join(RiseBuilding.transform.DOLocalMoveY(RiseBuilding.MoveDistance, StageMoveTime));
			_tweener.OnComplete(() =>
			{
				_tweener = null;
			});
			GameAudioManger.Inst.PlayUIAudioByName("g_map_stagemoveup_Play");
		}
		else
		{
			Vector3 localPosition = stageInfoCtrl.transform.localPosition;
			stageInfoCtrl.transform.localPosition = new Vector3(localPosition.x, 0f, localPosition.z);
			Vector3 localPosition2 = RiseBuilding.transform.localPosition;
			RiseBuilding.transform.localPosition = new Vector3(localPosition2.x, 0f, localPosition2.z);
		}
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicNodeInfos.get_Item(nodeId);
		string n = readOnlyDictionary.get_Item("scene_name");
		string path = "Scenes/AreaMap/prefab/Stage/" + stageInfoCtrl.transform.name + "_D";
		Transform parent = stageInfoCtrl.transform.Find(n);
		MeshRenderer component = stageInfoCtrl.transform.GetChild(0).GetComponent<MeshRenderer>();
		if (component == null)
		{
			return;
		}
		if (isChange)
		{
			LightColor(component.material);
			HideItems.SetActive(value: false);
			GetDecoration(path, stageInfoCtrl.transform);
			ShowBlurmask(parent);
			Vignette();
			for (int num = 0; num < DissolutionMapProps.Count; num++)
			{
				Dissolution(DissolutionMapProps.get_Item(num).material);
			}
			return;
		}
		HideColor(component.material);
		HideItems.SetActive(value: true);
		DestoryDecortion();
		HideFlage();
		HideBlurmask();
		HideVignette();
		for (int num2 = 0; num2 < DissolutionMapProps.Count; num2++)
		{
			HideDissolution(DissolutionMapProps.get_Item(num2).material);
		}
	}

	public void HideFlage()
	{
		ChangeFlag(HideFlagBox.transform, isShow: false);
		GameAudioManger.Inst.PlayUIAudioByName("g_map_flag_Stop");
	}

	private void ChangeFlag(Transform parent, bool isShow)
	{
		Flag.SetActive(value: false);
		Flag.transform.parent = parent;
		Flag.transform.localPosition = Vector3.zero;
		Flag.SetActive(isShow);
		if (Flag.activeSelf)
		{
			GameAudioManger.Inst.PlayUIAudioByName("g_map_flag_Play");
		}
	}

	private void GetDecoration(string path, Transform parent)
	{
		if (_decoration != null)
		{
			DestoryDecortion();
		}
		_decoration = UnityEngine.Object.Instantiate(WMResources.Load<GameObject>(path));
		_decoration.transform.parent = parent;
		_decoration.transform.localRotation = Quaternion.Euler(Vector3.zero);
		_decoration.transform.localPosition = Vector3.zero;
	}

	private void DestoryDecortion()
	{
		HotBehaviour.Destroy(_decoration);
		_decoration = null;
	}

	private void ChangeBlurmask(Transform parent, bool isShow)
	{
		Blurmask.SetActive(value: false);
		Blurmask.transform.parent = parent;
		Blurmask.transform.localPosition = new Vector3(0f, -0.1f, 0f);
		Blurmask.SetActive(isShow);
	}

	private void ShowBlurmask(Transform parent)
	{
		if (!(_blurmaskMesh == null))
		{
			if (_blurmaskTween != null)
			{
				_blurmaskTween.Kill();
			}
			Blurmask.SetActive(value: true);
			Blurmask.transform.parent = parent;
			Blurmask.transform.localPosition = new Vector3(0f, -0.1f, 0f);
			float va = Blurmask_Begin_Value;
			_blurmaskTween = DOTween.To(() => va, (float c) =>
			{
				va = c;
				_blurmaskMesh.material.SetFloat("_Size", va);
			}, Blurmask_End_Value, Blurmask_Show_Duration).SetEase(Ease.OutCubic);
		}
	}

	private void HideBlurmask()
	{
		if (!(_blurmaskMesh == null))
		{
			if (_blurmaskTween != null)
			{
				_blurmaskTween.Kill();
			}
			float va = Blurmask_End_Value;
			_blurmaskTween = DOTween.To(() => va, (float c) =>
			{
				va = c;
				_blurmaskMesh.material.SetFloat("_Size", va);
			}, Blurmask_Begin_Value, Blurmask_Hide_Duration).SetEase(Ease.OutCubic).OnComplete(() =>
			{
				Blurmask.SetActive(value: false);
				Blurmask.transform.parent = HideFlagBox.transform;
			});
		}
	}

	private void LightColor(Material material)
	{
		if (_colorTween != null)
		{
			_colorTween.Kill();
		}
		float va = 0f;
		_colorTween = DOTween.To(() => va, (float c) =>
		{
			va = c;
			float num = Mathf.Pow(2f, va);
			material.SetColor("_EmissionColor", new Color(_color.r * num, _color.g * num, _color.b * num));
		}, 9.2f, StageMoveTime).SetEase(Ease.OutCubic);
		Debug.Log("MOVE");
	}

	private void HideColor(Material material)
	{
		if (_colorTween != null)
		{
			_colorTween.Kill();
		}
		float va = 9.2f;
		_colorTween = DOTween.To(() => va, (float c) =>
		{
			va = c;
			float num = Mathf.Pow(2f, va);
			material.SetColor("_EmissionColor", new Color(_color.r * num, _color.g * num, _color.b * num));
		}, 0f, StageMoveTime).SetEase(Ease.OutCubic);
	}

	private void Vignette()
	{
		if (!(_vigneete == null))
		{
			if (_vignetteTween != null)
			{
				_vignetteTween.Kill();
			}
			Post.enabled = true;
			_vigneete.enabled.value = true;
			_vigneete.smoothness.value = 0.4f;
			float va = VIGNEETE_BEGIN_VAL;
			_vignetteTween = DOTween.To(() => va, (float c) =>
			{
				va = c;
				_vigneete.intensity.value = va;
			}, VIGNEETE_END_VAL, VIGNEETE_SHOW_DURATION).SetEase(Ease.OutCubic);
		}
	}

	private void HideVignette()
	{
		if (!(_vigneete == null))
		{
			if (_vignetteTween != null)
			{
				_vignetteTween.Kill();
			}
			float va = VIGNEETE_END_VAL;
			_vignetteTween = DOTween.To(() => va, (float c) =>
			{
				va = c;
				_vigneete.intensity.value = va;
			}, VIGNEETE_BEGIN_VAL, VIGNEETE_HIDE_DURATION).SetEase(Ease.OutCubic).OnComplete(() =>
			{
				_vigneete.enabled.value = false;
				Post.enabled = false;
			});
		}
	}

	private void Dissolution(Material material)
	{
		float va = 0f;
		DOTween.To(() => va, (float c) =>
		{
			va = c;
			material.SetFloat("_Progress", va);
		}, 1f, DissolutionTime).SetEase(Ease.OutCubic);
	}

	private void HideDissolution(Material material)
	{
		float va = 1f;
		DOTween.To(() => va, (float c) =>
		{
			va = c;
			material.SetFloat("_Progress", va);
		}, 0f, DissolutionTime).SetEase(Ease.OutCubic);
	}

	public void ChangeStoryLine(int storyLineId)
	{
		foreach (KeyValuePair<int, GameObject> item in _storyItem)
		{
			if (item.Key == storyLineId)
			{
				item.Value.SetActive(value: true);
			}
			else
			{
				item.Value.SetActive(value: false);
			}
		}
	}

	public void Dark(MaterialPropertyBlock prop)
	{
		throw new NotImplementedException();
	}

	public void Lit(MaterialPropertyBlock prop)
	{
		throw new NotImplementedException();
	}
}

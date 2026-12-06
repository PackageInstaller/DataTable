using System.Collections.Generic;
using UnityEngine;

public class UICtrl_circleScrollSimu : MonoBehaviour
{
	private static readonly float _MIN_SCALE = 0.85f;

	private static readonly float _SCREEN_POS_X_EDGE = 164f;

	private static readonly int _STEP_DEPTH = 6;

	public UIPanel uiPanel_scroll;

	public Transform uiTrans_addTo;

	private int _centerIdx = -1;

	private List<Transform> _listChildTrans = new List<Transform>();

	private Dictionary<int, UI2DSprite[]> _dictChildSprite = new Dictionary<int, UI2DSprite[]>();

	private Dictionary<int, UITexture[]> _dictChildTexture = new Dictionary<int, UITexture[]>();

	private Dictionary<int, UILabel[]> _dictChildLabel = new Dictionary<int, UILabel[]>();

	private Dictionary<UI2DSprite, int> _dictSpriteOriDepth = new Dictionary<UI2DSprite, int>();

	private Dictionary<UITexture, int> _dictTextureOriDepth = new Dictionary<UITexture, int>();

	private Dictionary<UILabel, int> _dictLabelOriDepth = new Dictionary<UILabel, int>();

	public int CenterIdx => _centerIdx;

	public void Init()
	{
		Clear();
		initChildData();
	}

	public void Clear()
	{
		_listChildTrans.Clear();
	}

	private void Update()
	{
		if (_listChildTrans.Count == 0)
		{
			return;
		}
		float num = 0f;
		_centerIdx = 0;
		float num2 = float.MaxValue;
		for (int i = 0; i < _listChildTrans.Count; i++)
		{
			float num3 = Mathf.Abs(-1f * uiPanel_scroll.clipOffset.x + _listChildTrans.get_Item(i).localPosition.x - num);
			if (num3 < num2)
			{
				num2 = num3;
				_centerIdx = i;
			}
		}
		int count = _listChildTrans.Count;
		for (int j = 0; j < _listChildTrans.Count; j++)
		{
			int num4 = Mathf.Abs(j - _centerIdx);
			setNodeDepth(j, (count - num4) * _STEP_DEPTH);
		}
		for (int k = 0; k < _listChildTrans.Count; k++)
		{
			setNodeScaleAndPos(num, k);
		}
	}

	private void initChildData()
	{
		_dictChildSprite.Clear();
		_dictChildTexture.Clear();
		_dictChildLabel.Clear();
		_dictSpriteOriDepth.Clear();
		_dictTextureOriDepth.Clear();
		_dictLabelOriDepth.Clear();
		for (int i = 0; i < uiTrans_addTo.transform.childCount; i++)
		{
			_listChildTrans.Add(uiTrans_addTo.transform.GetChild(i));
			UI2DSprite[] componentsInChildren = uiTrans_addTo.transform.GetChild(i).GetComponentsInChildren<UI2DSprite>(includeInactive: true);
			if (componentsInChildren != null)
			{
				_dictChildSprite.Add(i, componentsInChildren);
				for (int j = 0; j < componentsInChildren.Length; j++)
				{
					_dictSpriteOriDepth.Add(componentsInChildren[j], componentsInChildren[j].depth);
				}
			}
			UITexture[] componentsInChildren2 = uiTrans_addTo.transform.GetChild(i).GetComponentsInChildren<UITexture>(includeInactive: true);
			if (componentsInChildren2 != null)
			{
				_dictChildTexture.Add(i, componentsInChildren2);
				for (int k = 0; k < componentsInChildren2.Length; k++)
				{
					_dictTextureOriDepth.Add(componentsInChildren2[k], componentsInChildren2[k].depth);
				}
			}
			UILabel[] componentsInChildren3 = uiTrans_addTo.transform.GetChild(i).GetComponentsInChildren<UILabel>(includeInactive: true);
			if (componentsInChildren3 != null)
			{
				_dictChildLabel.Add(i, componentsInChildren3);
				for (int l = 0; l < componentsInChildren3.Length; l++)
				{
					_dictLabelOriDepth.Add(componentsInChildren3[l], componentsInChildren3[l].depth);
				}
			}
		}
	}

	private void setNodeDepth(int in_idx, int in_depth)
	{
		if (_dictChildSprite.ContainsKey(in_idx))
		{
			UI2DSprite[] array = _dictChildSprite.get_Item(in_idx);
			for (int i = 0; i < array.Length; i++)
			{
				if (_dictSpriteOriDepth.ContainsKey(array[i]))
				{
					array[i].depth = _dictSpriteOriDepth.get_Item(array[i]) + in_depth;
				}
			}
		}
		if (_dictChildTexture.ContainsKey(in_idx))
		{
			UITexture[] array2 = _dictChildTexture.get_Item(in_idx);
			for (int j = 0; j < array2.Length; j++)
			{
				if (_dictTextureOriDepth.ContainsKey(array2[j]))
				{
					array2[j].depth = _dictTextureOriDepth.get_Item(array2[j]) + in_depth;
				}
			}
		}
		if (!_dictChildLabel.ContainsKey(in_idx))
		{
			return;
		}
		UILabel[] array3 = _dictChildLabel.get_Item(in_idx);
		for (int k = 0; k < array3.Length; k++)
		{
			if (_dictLabelOriDepth.ContainsKey(array3[k]))
			{
				array3[k].depth = _dictLabelOriDepth.get_Item(array3[k]) + in_depth;
			}
		}
	}

	private void setNodeScaleAndPos(float in_centerX, int in_idx)
	{
		if (0 <= in_idx && in_idx < _listChildTrans.Count)
		{
			Transform transform = _listChildTrans.get_Item(in_idx).transform;
			if (!(transform == null))
			{
				float t = Mathf.Clamp01(Mathf.Abs(-1f * uiPanel_scroll.clipOffset.x + _listChildTrans.get_Item(in_idx).localPosition.x - in_centerX) / _SCREEN_POS_X_EDGE);
				transform.localScale = new Vector3(Mathf.Lerp(1f, _MIN_SCALE, t), Mathf.Lerp(1f, _MIN_SCALE, t), 1f);
			}
		}
	}
}

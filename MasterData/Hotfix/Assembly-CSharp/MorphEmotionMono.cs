using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class MorphEmotionMono : MonoBehaviour
{
	private MorphEmotionData _emotionData;

	private SkinnedMeshRenderer _smr;

	private string _modelName = string.Empty;

	public float _heiHua;

	public float _haiXiu;

	public MorphEmotionData EmotionData => _emotionData;

	public SkinnedMeshRenderer SMR => _smr;

	public string ModelName => _modelName;

	public float HeiHua
	{
		get
		{
			return _heiHua;
		}
		set
		{
			_heiHua = Mathf.Clamp01(value);
		}
	}

	public float HaiXiu
	{
		get
		{
			return _haiXiu;
		}
		set
		{
			_haiXiu = Mathf.Clamp01(value);
		}
	}

	private void Awake()
	{
		_smr = gameObject.GetComponent<SkinnedMeshRenderer>();
		if (!IsLegalMorph())
		{
			_smr = null;
		}
		else if (transform.parent != null)
		{
			_modelName = transform.parent.name.Replace("Model_", "");
		}
	}

	public bool IsLegalMorph()
	{
		if (_smr == null || _smr.sharedMesh == null || _smr.sharedMesh.blendShapeCount == 0)
		{
			return false;
		}
		return true;
	}

	public bool IsNowBlendShapeNotSoloInOneGroup()
	{
		if (!IsLegalMorph())
		{
			return false;
		}
		List<char> list = new List<char>();
		for (int i = 0; i < _smr.sharedMesh.blendShapeCount; i++)
		{
			string blendShapeName = _smr.sharedMesh.GetBlendShapeName(i);
			float blendShapeWeight = _smr.GetBlendShapeWeight(i);
			if (string.IsNullOrEmpty(blendShapeName))
			{
				continue;
			}
			char item = blendShapeName.get_Chars(0);
			if (blendShapeWeight > 0f)
			{
				if (list.Contains(item))
				{
					return true;
				}
				list.Add(item);
			}
		}
		return false;
	}

	public void RefreshNowData(List<BlendShapeData> in_bsData, float in_heihua, float in_haixiu)
	{
		if (in_bsData == null || !IsLegalMorph())
		{
			return;
		}
		ResetNowDataToZero();
		for (int i = 0; i < in_bsData.Count; i++)
		{
			if (in_bsData.get_Item(i) == null)
			{
				continue;
			}
			string blendShapeName = in_bsData.get_Item(i).BlendShapeName;
			float blendShapeWeight = in_bsData.get_Item(i).BlendShapeWeight;
			for (int j = 0; j < _smr.sharedMesh.blendShapeCount; j++)
			{
				string blendShapeName2 = _smr.sharedMesh.GetBlendShapeName(j);
				if (!string.IsNullOrEmpty(blendShapeName2) && blendShapeName2 == blendShapeName)
				{
					_smr.SetBlendShapeWeight(j, blendShapeWeight);
					break;
				}
			}
		}
		HeiHua = in_heihua;
		HaiXiu = in_haixiu;
	}

	public void ResetNowDataToZero()
	{
		if (IsLegalMorph())
		{
			for (int i = 0; i < _smr.sharedMesh.blendShapeCount; i++)
			{
				_smr.SetBlendShapeWeight(i, 0f);
			}
			HeiHua = 0f;
			HaiXiu = 0f;
		}
	}

	public List<BlendShapeData> GetNowBlendShapeData()
	{
		List<BlendShapeData> list = new List<BlendShapeData>();
		if (IsLegalMorph())
		{
			for (int i = 0; i < _smr.sharedMesh.blendShapeCount; i++)
			{
				string blendShapeName = _smr.sharedMesh.GetBlendShapeName(i);
				float blendShapeWeight = _smr.GetBlendShapeWeight(i);
				if (!string.IsNullOrEmpty(blendShapeName) && blendShapeWeight > 0f)
				{
					list.Add(new BlendShapeData
					{
						BlendShapeName = blendShapeName,
						BlendShapeWeight = blendShapeWeight
					});
				}
			}
		}
		return list;
	}
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class ActorMorphAnimator : MonoBehaviour
{
	private struct PlayInfo
	{
		public string clipName;

		public int layerIndex;

		public float fadeTime;
	}

	[SerializeField]
	private Animation m_anim;

	[SerializeField]
	private SkinnedMeshRenderer m_meshRenderer;

	[SerializeField]
	private List<string> m_blendShapeNameList = new List<string>();

	[SerializeField]
	private List<ActorMorphAnimClipInfo> m_clipInfoList = new List<ActorMorphAnimClipInfo>();

	private List<ActorMorphLayer> m_layerList = new List<ActorMorphLayer>();

	private List<PlayInfo> m_playInfoList = new List<PlayInfo>();

	private ActorMorphFadePool m_fadePool = new ActorMorphFadePool();

	private bool m_isInitialized;

	private static List<int> m_tempIntList = new List<int>();

	public List<ActorMorphAnimClipInfo> clipInfoList => m_clipInfoList;

	public event Action<ActorMorphAnimClipInfo, float, ActorMorphLayer> eventOnAnimStartPlay;

	protected virtual void Awake()
	{
		Init();
	}

	public void Init()
	{
		if (!m_isInitialized)
		{
			if (m_meshRenderer == null)
			{
				m_meshRenderer = GetComponent<SkinnedMeshRenderer>();
			}
			if (m_anim == null)
			{
				m_anim = GetComponent<Animation>();
			}
			m_isInitialized = true;
			m_fadePool.actionOnSetValue = OnFadeSetValue;
			m_fadePool.funcOnGetEndValue = OnFadeGetEndValue;
		}
	}

	public void Play(string _1, float _1, int _1 = 0)
	{
		PlayInfo item = new PlayInfo
		{
			clipName = _1,
			fadeTime = _1,
			layerIndex = _1
		};
		m_playInfoList.Add(item);
	}

	public void ResetState(float _1, int _1 = 0)
	{
		PlayInfo item = new PlayInfo
		{
			clipName = string.Empty,
			fadeTime = _1,
			layerIndex = _1
		};
		m_playInfoList.Add(item);
	}

	public void ClearAllBlendShape()
	{
	}

	public void ApplyClip(string _1)
	{
	}

	public void SetOverrideValue(string _1, float _1, float _1, int _1 = 0)
	{
		int blendShapeIndex = GetBlendShapeIndex(_1);
		if (blendShapeIndex >= 0)
		{
			SetOverrideValue(blendShapeIndex, _1, _1, _1);
		}
	}

	public void SetOverrideValue(int _1, float _1, float _1, int _1 = 0)
	{
		GetLayer(_1).SetOverride(_1, _1, _1);
	}

	public void SetOverrideValue(int _1, float _1, float _1, Action _1, int _1 = 0)
	{
	}

	public void ResetOverrideValue(int _1, float _1, int _1 = 0)
	{
		GetLayer(_1).ResetOverride(_1);
	}

	public void ResetOverrideValue(int _1, float _1, Action _1, int _1 = 0)
	{
	}

	public int GetBlendShapeIndex(string _1)
	{
		return m_blendShapeNameList.IndexOf(_1);
	}

	public string GetBlendShapeName(int _1)
	{
		if (_1 >= 0 && _1 < m_blendShapeNameList.Count)
		{
			return m_blendShapeNameList.get_Item(_1);
		}
		return string.Empty;
	}

	private void PlayInternal(PlayInfo _1)
	{
		string clipName = _1.clipName;
		int layerIndex = _1.layerIndex;
		float fadeTime = _1.fadeTime;
		ActorMorphLayer layer = GetLayer(layerIndex);
		ActorMorphAnimClipInfo clipInfo = GetClipInfo(clipName);
		ActorMorphAnimClipInfo clipInfo2 = GetClipInfo(layer.curClipName);
		if (clipInfo == clipInfo2)
		{
			return;
		}
		if (m_anim != null)
		{
			m_anim.Stop(layer.curClipName);
		}
		CollectAllBlendShapeIndex(clipInfo2, m_tempIntList);
		CollectAllBlendShapeIndex(clipInfo, m_tempIntList);
		ExceptAllHigherLayerBlendShapeIndex(m_tempIntList, layerIndex);
		for (int i = 0; i < m_tempIntList.Count; i++)
		{
			int num = m_tempIntList.get_Item(i);
			int blendShapeIndexLocation = GetBlendShapeIndexLocation(clipInfo2, clipInfo, num);
			ActorMorphLayer topLayerUsing = GetTopLayerUsing(num, layerIndex);
			ActorMorphFadeHandler fadeHandler = m_fadePool.GetFadeHandler(num, _1: true);
			float blendShapeWeight = GetBlendShapeWeight(num);
			float _2;
			if (blendShapeIndexLocation < 0)
			{
				if (topLayerUsing != null)
				{
					fadeHandler.Start(num, blendShapeWeight, fadeTime);
				}
				else
				{
					fadeHandler.Start(num, blendShapeWeight, 0f, fadeTime);
				}
			}
			else if (clipInfo.TryGetStartValue(num, out _2))
			{
				fadeHandler.Start(num, blendShapeWeight, _2, fadeTime);
			}
		}
		m_tempIntList.Clear();
		layer.curClipName = clipName;
		layer.isFading = true;
		layer.fadeTime = fadeTime;
		if (eventOnAnimStartPlay != null)
		{
			eventOnAnimStartPlay(clipInfo, fadeTime, layer);
		}
	}

	private void CollectAllBlendShapeIndex(ActorMorphAnimClipInfo _1, List<int> _1)
	{
		if (_1 == null)
		{
			return;
		}
		for (int i = 0; i < _1.blendShapeIndexList.Count; i++)
		{
			if (!_1.Contains(_1.blendShapeIndexList.get_Item(i)))
			{
				_1.Add(_1.blendShapeIndexList.get_Item(i));
			}
		}
	}

	private void ExceptAllHigherLayerBlendShapeIndex(List<int> _1, int _1)
	{
		for (int num = _1.Count - 1; num >= 0; num--)
		{
			ActorMorphLayer topLayerUsing = GetTopLayerUsing(m_tempIntList.get_Item(num), _1);
			if (topLayerUsing != null && topLayerUsing.index > _1)
			{
				_1.RemoveAt(num);
			}
		}
	}

	private int GetBlendShapeIndexLocation(ActorMorphAnimClipInfo _1, ActorMorphAnimClipInfo _1, int _1)
	{
		if (_1 == null && _1 == null)
		{
			Debug.LogError("Error: Both Clip Info is Null");
		}
		int num = 0;
		if (_1 != null && _1.blendShapeIndexList.Contains(_1))
		{
			num--;
		}
		if (_1 != null && _1.blendShapeIndexList.Contains(_1))
		{
			num++;
		}
		return num;
	}

	private ActorMorphLayer GetTopLayerUsing(int _1, int _1 = -1)
	{
		for (int num = m_layerList.Count - 1; num >= 0; num--)
		{
			if (m_layerList.get_Item(num).index != _1)
			{
				ActorMorphAnimClipInfo clipInfo = GetClipInfo(m_layerList.get_Item(num).curClipName);
				if (clipInfo != null && clipInfo.blendShapeIndexList.Contains(_1))
				{
					return m_layerList.get_Item(num);
				}
			}
		}
		return null;
	}

	public ActorMorphAnimClipInfo GetClipInfo(string _1)
	{
		for (int i = 0; i < m_clipInfoList.Count; i++)
		{
			if (m_clipInfoList.get_Item(i).name == _1)
			{
				return m_clipInfoList.get_Item(i);
			}
		}
		return null;
	}

	private float OnFadeGetEndValue(int _1)
	{
		return GetBlendShapeWeight(_1);
	}

	private void OnFadeSetValue(int _1, float _1)
	{
		SetBlendShapeWeight(_1, _1);
	}

	private float GetBlendShapeWeight(int _1)
	{
		if (m_meshRenderer == null)
		{
			return 0f;
		}
		return m_meshRenderer.GetBlendShapeWeight(_1);
	}

	private void SetBlendShapeWeight(int _1, float _1)
	{
		if (!(m_meshRenderer == null) && _1 >= 0 && _1 < m_meshRenderer.sharedMesh.blendShapeCount)
		{
			m_meshRenderer.SetBlendShapeWeight(_1, _1);
		}
	}

	public ActorMorphLayer GetLayer(int _1)
	{
		ActorMorphLayer actorMorphLayer;
		for (int i = 0; i < m_layerList.Count; i++)
		{
			actorMorphLayer = m_layerList.get_Item(i);
			if (actorMorphLayer.index == _1)
			{
				return actorMorphLayer;
			}
		}
		actorMorphLayer = new ActorMorphLayer();
		actorMorphLayer.index = _1;
		int num = -1;
		for (int j = 0; j < m_layerList.Count; j++)
		{
			if (m_layerList.get_Item(j).index > actorMorphLayer.index)
			{
				num = j;
				break;
			}
		}
		if (num < 0)
		{
			m_layerList.Add(actorMorphLayer);
		}
		else
		{
			m_layerList.Insert(num, actorMorphLayer);
		}
		return actorMorphLayer;
	}

	private void Update()
	{
		for (int i = 0; i < m_playInfoList.Count; i++)
		{
			PlayInternal(m_playInfoList.get_Item(i));
		}
		m_playInfoList.Clear();
		for (int j = 0; j < m_layerList.Count; j++)
		{
			ActorMorphLayer actorMorphLayer = m_layerList.get_Item(j);
			if (!actorMorphLayer.isFading)
			{
				continue;
			}
			actorMorphLayer.fadeTime -= Time.deltaTime;
			if (actorMorphLayer.fadeTime < 0f)
			{
				actorMorphLayer.isFading = false;
				if (GetClipInfo(actorMorphLayer.curClipName) != null && m_anim != null && m_anim.get_Item(actorMorphLayer.curClipName) != null)
				{
					m_anim.get_Item(actorMorphLayer.curClipName).layer = actorMorphLayer.index;
					m_anim.Play(actorMorphLayer.curClipName);
				}
			}
		}
	}

	private void LateUpdate()
	{
		m_fadePool.Update(Time.deltaTime);
		for (int num = m_layerList.Count - 1; num >= 0; num--)
		{
			ActorMorphLayer actorMorphLayer = m_layerList.get_Item(num);
			string curClipName = actorMorphLayer.curClipName;
			ActorMorphAnimClipInfo clipInfo = GetClipInfo(curClipName);
			for (int i = 0; i < actorMorphLayer.overrideList.Count; i++)
			{
				ActorMorphLayer.OverrideValue overrideValue = actorMorphLayer.overrideList.get_Item(i);
				if (overrideValue.isActive && overrideValue.blendShapeIndex >= 0 && !m_tempIntList.Contains(overrideValue.blendShapeIndex))
				{
					m_tempIntList.Add(overrideValue.blendShapeIndex);
					float a = ((GetTopLayerUsing(overrideValue.blendShapeIndex) != null) ? GetBlendShapeWeight(overrideValue.blendShapeIndex) : 0f);
					a = Mathf.Lerp(a, overrideValue.value, overrideValue.rate);
					SetBlendShapeWeight(overrideValue.blendShapeIndex, a);
				}
			}
			if (clipInfo != null)
			{
				for (int j = 0; j < clipInfo.blendShapeIndexList.Count; j++)
				{
					if (!m_tempIntList.Contains(clipInfo.blendShapeIndexList.get_Item(j)))
					{
						m_tempIntList.Add(clipInfo.blendShapeIndexList.get_Item(j));
					}
				}
			}
		}
		m_tempIntList.Clear();
	}

	private void OnDestroy()
	{
		m_fadePool.Clear();
	}
}

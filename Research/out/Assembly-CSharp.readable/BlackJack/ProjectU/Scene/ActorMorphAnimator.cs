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

	public void Play(string p1, float p2, int p3 = 0)
	{
		PlayInfo item = new PlayInfo
		{
			clipName = p1,
			fadeTime = p2,
			layerIndex = p3
		};
		m_playInfoList.Add(item);
	}

	public void ResetState(float p1, int p2 = 0)
	{
		PlayInfo item = new PlayInfo
		{
			clipName = string.Empty,
			fadeTime = p1,
			layerIndex = p2
		};
		m_playInfoList.Add(item);
	}

	public void ClearAllBlendShape()
	{
	}

	public void ApplyClip(string p1)
	{
	}

	public void SetOverrideValue(string p1, float p2, float p3, int p4 = 0)
	{
		int blendShapeIndex = GetBlendShapeIndex(p1);
		if (blendShapeIndex >= 0)
		{
			SetOverrideValue(blendShapeIndex, p2, p3, p4);
		}
	}

	public void SetOverrideValue(int p1, float p2, float p3, int p4 = 0)
	{
		GetLayer(p4).SetOverride(p1, p2, p3);
	}

	public void SetOverrideValue(int p1, float p2, float p3, Action p4, int p5 = 0)
	{
	}

	public void ResetOverrideValue(int p1, float p2, int p3 = 0)
	{
		GetLayer(p3).ResetOverride(p1);
	}

	public void ResetOverrideValue(int p1, float p2, Action p3, int p4 = 0)
	{
	}

	public int GetBlendShapeIndex(string p1)
	{
		return m_blendShapeNameList.IndexOf(p1);
	}

	public string GetBlendShapeName(int p1)
	{
		if (p1 >= 0 && p1 < m_blendShapeNameList.Count)
		{
			return m_blendShapeNameList.get_Item(p1);
		}
		return string.Empty;
	}

	private void PlayInternal(PlayInfo p1)
	{
		string clipName = p1.clipName;
		int layerIndex = p1.layerIndex;
		float fadeTime = p1.fadeTime;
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
			ActorMorphFadeHandler fadeHandler = m_fadePool.GetFadeHandler(num, p2: true);
			float blendShapeWeight = GetBlendShapeWeight(num);
			float p2;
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
			else if (clipInfo.TryGetStartValue(num, out p2))
			{
				fadeHandler.Start(num, blendShapeWeight, p2, fadeTime);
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

	private void CollectAllBlendShapeIndex(ActorMorphAnimClipInfo p1, List<int> p2)
	{
		if (p1 == null)
		{
			return;
		}
		for (int i = 0; i < p1.blendShapeIndexList.Count; i++)
		{
			if (!p2.Contains(p1.blendShapeIndexList.get_Item(i)))
			{
				p2.Add(p1.blendShapeIndexList.get_Item(i));
			}
		}
	}

	private void ExceptAllHigherLayerBlendShapeIndex(List<int> p1, int p2)
	{
		for (int num = p1.Count - 1; num >= 0; num--)
		{
			ActorMorphLayer topLayerUsing = GetTopLayerUsing(m_tempIntList.get_Item(num), p2);
			if (topLayerUsing != null && topLayerUsing.index > p2)
			{
				p1.RemoveAt(num);
			}
		}
	}

	private int GetBlendShapeIndexLocation(ActorMorphAnimClipInfo p1, ActorMorphAnimClipInfo p2, int p3)
	{
		if (p1 == null && p2 == null)
		{
			Debug.LogError("Error: Both Clip Info is Null");
		}
		int num = 0;
		if (p1 != null && p1.blendShapeIndexList.Contains(p3))
		{
			num--;
		}
		if (p2 != null && p2.blendShapeIndexList.Contains(p3))
		{
			num++;
		}
		return num;
	}

	private ActorMorphLayer GetTopLayerUsing(int p1, int p2 = -1)
	{
		for (int num = m_layerList.Count - 1; num >= 0; num--)
		{
			if (m_layerList.get_Item(num).index != p2)
			{
				ActorMorphAnimClipInfo clipInfo = GetClipInfo(m_layerList.get_Item(num).curClipName);
				if (clipInfo != null && clipInfo.blendShapeIndexList.Contains(p1))
				{
					return m_layerList.get_Item(num);
				}
			}
		}
		return null;
	}

	public ActorMorphAnimClipInfo GetClipInfo(string p1)
	{
		for (int i = 0; i < m_clipInfoList.Count; i++)
		{
			if (m_clipInfoList.get_Item(i).name == p1)
			{
				return m_clipInfoList.get_Item(i);
			}
		}
		return null;
	}

	private float OnFadeGetEndValue(int p1)
	{
		return GetBlendShapeWeight(p1);
	}

	private void OnFadeSetValue(int p1, float p2)
	{
		SetBlendShapeWeight(p1, p2);
	}

	private float GetBlendShapeWeight(int p1)
	{
		if (m_meshRenderer == null)
		{
			return 0f;
		}
		return m_meshRenderer.GetBlendShapeWeight(p1);
	}

	private void SetBlendShapeWeight(int p1, float p2)
	{
		if (!(m_meshRenderer == null) && p1 >= 0 && p1 < m_meshRenderer.sharedMesh.blendShapeCount)
		{
			m_meshRenderer.SetBlendShapeWeight(p1, p2);
		}
	}

	public ActorMorphLayer GetLayer(int p1)
	{
		ActorMorphLayer actorMorphLayer;
		for (int i = 0; i < m_layerList.Count; i++)
		{
			actorMorphLayer = m_layerList.get_Item(i);
			if (actorMorphLayer.index == p1)
			{
				return actorMorphLayer;
			}
		}
		actorMorphLayer = new ActorMorphLayer();
		actorMorphLayer.index = p1;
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

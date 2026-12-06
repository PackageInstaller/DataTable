using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

namespace GF2.Cutscene;

internal class BlendShapeOffsetLateUpdater : MonoBehaviour
{
	public int actorId;

	public string faceNodeName;

	public List<MJAMMBPLKMC.BlendShapeOffsetItem> offsets;

	public Dictionary<int, float> originalWeights;

	public bool restoreOnDestroy;

	private SkinnedMeshRenderer DBECMJBEMCI;

	private float NGICJILIONC;

	public bool Stop;

	private void OJBMMEOCAOO()
	{
		NGICJILIONC += Time.deltaTime;
		foreach (MJAMMBPLKMC.BlendShapeOffsetItem offset in offsets)
		{
			int num = KHBEJLMLFOC(offset);
			if (num >= 0)
			{
				float blendShapeWeight = DBECMJBEMCI.GetBlendShapeWeight(num);
				originalWeights.set_Item(num, blendShapeWeight);
				float num2 = 1f;
				if (offset.transitionDuration > 0f)
				{
					float num3 = NGICJILIONC / offset.transitionDuration;
					num2 = HADJGJDDABA(DEFOAMHMDLH: (!offset.loop) ? Mathf.Clamp01(num3) : Mathf.Repeat(num3, 1f), OIAPNLFMIFI: offset);
				}
				float value = Mathf.Clamp(blendShapeWeight + offset.offset * num2, 0f, 100f);
				DBECMJBEMCI.SetBlendShapeWeight(num, value);
			}
		}
	}

	private int KHBEJLMLFOC(MJAMMBPLKMC.BlendShapeOffsetItem OIAPNLFMIFI)
	{
		int num = -1;
		if (!string.IsNullOrEmpty(OIAPNLFMIFI.blendShapeName))
		{
			int blendShapeIndex = DBECMJBEMCI.sharedMesh.GetBlendShapeIndex(OIAPNLFMIFI.blendShapeName);
			if (blendShapeIndex < 0)
			{
				Debug.LogError($"[BlendShapeOffset] ActorId={actorId} 在 mesh 中未找到名为 '{OIAPNLFMIFI.blendShapeName}' 的 BlendShape");
				return -1;
			}
			num = blendShapeIndex;
		}
		if (num < 0 || num >= DBECMJBEMCI.sharedMesh.blendShapeCount)
		{
			Debug.LogError($"[BlendShapeOffset] ActorId={actorId} blendshape 索引 {num} 超出范围 (0~{DBECMJBEMCI.sharedMesh.blendShapeCount - 1})");
			return -1;
		}
		return num;
	}

	private float HADJGJDDABA(MJAMMBPLKMC.BlendShapeOffsetItem OIAPNLFMIFI, float DEFOAMHMDLH)
	{
		if (OIAPNLFMIFI.curvatureMode == MJAMMBPLKMC.IJJMJBJIOKB.AnimationCurve)
		{
			if (OIAPNLFMIFI.curve != null && OIAPNLFMIFI.curve.length > 0)
			{
				return OIAPNLFMIFI.curve.Evaluate(DEFOAMHMDLH);
			}
			return DEFOAMHMDLH;
		}
		return NMOGGJMEPDP.MDPAEEALCPA(OIAPNLFMIFI.easing, DEFOAMHMDLH);
	}

	private void LateUpdate()
	{
		if (DBECMJBEMCI == null || DBECMJBEMCI.sharedMesh == null)
		{
			Object.Destroy(gameObject);
			return;
		}
		OJBMMEOCAOO();
		if (Stop)
		{
			Object.Destroy(gameObject);
		}
	}

	private void OnDestroy()
	{
		if (!restoreOnDestroy || DBECMJBEMCI == null || DBECMJBEMCI.sharedMesh == null)
		{
			return;
		}
		foreach (KeyValuePair<int, float> originalWeight in originalWeights)
		{
			if (originalWeight.Key < DBECMJBEMCI.sharedMesh.blendShapeCount)
			{
				DBECMJBEMCI.SetBlendShapeWeight(originalWeight.Key, originalWeight.Value);
			}
		}
	}

	public BlendShapeOffsetLateUpdater()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void Start()
	{
		if (!(Singleton<HAMNFKMOPPG>.Instance.MHEANADOCDM(actorId) is MNLCOEFAPKJ { JILALONNJLE: var eNCNFDNCNNN }))
		{
			Debug.LogError($"[BlendShapeOffset] ActorId={actorId} 未找到对应的 PlayableActor");
			return;
		}
		if (!(eNCNFDNCNNN?.JLJJLHALGAD is GameObject gameObject))
		{
			Debug.LogError($"[BlendShapeOffset] ActorId={actorId} 的 AnimatedModel 或 UnityObject 为空");
			return;
		}
		Transform transform = gameObject.transform.Find(faceNodeName);
		if (transform == null)
		{
			Debug.LogError($"[BlendShapeOffset] ActorId={actorId} 在模型下未找到名为 '{faceNodeName}' 的节点，请检查节点名是否正确");
			return;
		}
		DBECMJBEMCI = transform.GetComponent<SkinnedMeshRenderer>();
		if (DBECMJBEMCI == null)
		{
			Debug.LogError($"[BlendShapeOffset] ActorId={actorId} 节点 '{faceNodeName}' 上没有 SkinnedMeshRenderer 组件");
		}
	}
}

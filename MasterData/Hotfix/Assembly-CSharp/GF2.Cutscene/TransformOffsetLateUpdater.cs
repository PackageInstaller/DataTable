using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

namespace GF2.Cutscene;

internal class TransformOffsetLateUpdater : MonoBehaviour
{
	private class FAEFLCCIJMG
	{
		public Transform NMHIDLMLBHE;

		public AKLBAFEAKDA.TransformOffsetItem OIAPNLFMIFI;

		public FAEFLCCIJMG()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public int actorId;

	public List<AKLBAFEAKDA.TransformOffsetItem> offsets;

	private readonly List<FAEFLCCIJMG> CPHJMNPNHJH = new List<FAEFLCCIJMG>();

	private float NGICJILIONC;

	private float HADJGJDDABA(AKLBAFEAKDA.TransformOffsetSetting HKEECEAMPNH, float DEFOAMHMDLH)
	{
		if (HKEECEAMPNH.curvatureMode == AKLBAFEAKDA.BFKAMGKILBA.AnimationCurve)
		{
			if (HKEECEAMPNH.curve != null && HKEECEAMPNH.curve.length > 0)
			{
				return HKEECEAMPNH.curve.Evaluate(DEFOAMHMDLH);
			}
			return DEFOAMHMDLH;
		}
		return NMOGGJMEPDP.MDPAEEALCPA(HKEECEAMPNH.easing, DEFOAMHMDLH);
	}

	private void PAHPNNJICJB()
	{
		NGICJILIONC += Time.deltaTime;
		foreach (FAEFLCCIJMG item in CPHJMNPNHJH)
		{
			if (!(item.NMHIDLMLBHE == null))
			{
				item.NMHIDLMLBHE.localPosition += item.OIAPNLFMIFI.position.offset * IJLKPNJPAAL(item.OIAPNLFMIFI.position);
				item.NMHIDLMLBHE.localEulerAngles += item.OIAPNLFMIFI.rotation.offset * IJLKPNJPAAL(item.OIAPNLFMIFI.rotation);
				item.NMHIDLMLBHE.localScale += item.OIAPNLFMIFI.scale.offset * IJLKPNJPAAL(item.OIAPNLFMIFI.scale);
			}
		}
	}

	private void Start()
	{
		if (!(Singleton<HAMNFKMOPPG>.Instance.MHEANADOCDM(actorId) is MNLCOEFAPKJ { JILALONNJLE: var eNCNFDNCNNN }))
		{
			Debug.LogError($"[TransformOffset] ActorId={actorId} 未找到对应的 PlayableActor");
			return;
		}
		if (!(eNCNFDNCNNN?.JLJJLHALGAD is GameObject gameObject))
		{
			Debug.LogError($"[TransformOffset] ActorId={actorId} 的 AnimatedModel 或 UnityObject 为空");
			return;
		}
		foreach (AKLBAFEAKDA.TransformOffsetItem offset in offsets)
		{
			if (string.IsNullOrEmpty(offset.nodeName))
			{
				Debug.LogError($"[TransformOffset] ActorId={actorId} nodeName 为空，请配置子节点路径");
				continue;
			}
			Transform transform = gameObject.transform.Find(offset.nodeName);
			if (transform == null)
			{
				Debug.LogError($"[TransformOffset] ActorId={actorId} 在模型下未找到名为 '{offset.nodeName}' 的节点，请检查节点路径是否正确");
				continue;
			}
			CPHJMNPNHJH.Add(new FAEFLCCIJMG
			{
				NMHIDLMLBHE = transform,
				OIAPNLFMIFI = offset
			});
		}
	}

	private float IJLKPNJPAAL(AKLBAFEAKDA.TransformOffsetSetting HKEECEAMPNH)
	{
		if (HKEECEAMPNH.transitionDuration <= 0f)
		{
			return 1f;
		}
		float num = NGICJILIONC / HKEECEAMPNH.transitionDuration;
		return HADJGJDDABA(DEFOAMHMDLH: (!HKEECEAMPNH.loop) ? Mathf.Clamp01(num) : Mathf.Repeat(num, 1f), HKEECEAMPNH: HKEECEAMPNH);
	}

	private void LateUpdate()
	{
		PAHPNNJICJB();
	}
}

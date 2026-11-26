using System.Collections.Generic;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Story.ResStream;
using UnityEngine;

namespace Lens.Gameplay.Tools;

[ExecuteInEditMode]
public class CharacterFadeGroup : MonoBehaviour, ITImelineRetarget, ITImelineRetarget<MonoBehaviour>, IStreamRefHolder
{
	private struct FadeClipState
	{
		public float fadeClip;

		public bool fadeOn;
	}

	public static readonly int FadeClip = Shader.PropertyToID("_FadeClip");

	[Header("拖拽想要控制的角色根节点到这里")]
	public GameObject characterRoot;

	[Space(8f)]
	public List<BiologyAvatar> targets = new List<BiologyAvatar>();

	[Range(0f, 1f)]
	public float visibility = 1f;

	private readonly Dictionary<Material, FadeClipState> m_FadeClipStates = new Dictionary<Material, FadeClipState>();

	private float last_visibility = -114514f;

	public bool IsTimelineMainCharacter
	{
		get
		{
			if (targets.Count > 0 && targets.get_Item(0) != null)
			{
				return targets.get_Item(0).gameObject.name.Equals("pre_1_15_199002");
			}
			return false;
		}
	}

	public EStreamRefHolder HolderKind => EStreamRefHolder.CharacterFadeGroup;

	private void OnEnable()
	{
		last_visibility = -114514f;
	}

	private void OnDisable()
	{
		RestoreFadeClip();
		last_visibility = -114514f;
	}

	private void LateUpdate()
	{
		if (targets.Count >= 1 && !Mathf.Approximately(last_visibility, visibility))
		{
			UpdateCharacterFade();
		}
	}

	private void UpdateCharacterFade()
	{
		foreach (BiologyAvatar target in targets)
		{
			if (!target)
			{
				continue;
			}
			foreach (SkinnedMeshRenderer item in target.allRenderersNoGC)
			{
				Material sharedMaterial = item.sharedMaterial;
				if ((bool)sharedMaterial && sharedMaterial.HasProperty(FadeClip))
				{
					if (!m_FadeClipStates.ContainsKey(sharedMaterial))
					{
						m_FadeClipStates.Add(sharedMaterial, new FadeClipState
						{
							fadeClip = sharedMaterial.GetFloat(FadeClip),
							fadeOn = sharedMaterial.IsKeywordEnabled("_FADE_ON")
						});
					}
					sharedMaterial.EnableKeyword("_FADE_ON");
					sharedMaterial.SetFloat(FadeClip, visibility);
				}
			}
		}
		last_visibility = visibility;
	}

	private void RestoreFadeClip()
	{
		foreach (KeyValuePair<Material, FadeClipState> fadeClipState in m_FadeClipStates)
		{
			Material key = fadeClipState.Key;
			if ((bool)key)
			{
				key.SetFloat(FadeClip, fadeClipState.Value.fadeClip);
				if (fadeClipState.Value.fadeOn)
				{
					key.EnableKeyword("_FADE_ON");
				}
				else
				{
					key.DisableKeyword("_FADE_ON");
				}
			}
		}
		m_FadeClipStates.Clear();
	}

	public void ReTarget(GameObject newTarget)
	{
		RestoreFadeClip();
		targets.Clear();
		BiologyAvatar[] componentsInChildren = newTarget.GetComponentsInChildren<BiologyAvatar>();
		foreach (BiologyAvatar item in componentsInChildren)
		{
			targets.Add(item);
		}
		UpdateCharacterFade();
	}

	public GameObject GetCharacterRoot()
	{
		return characterRoot;
	}

	public void ResetFade()
	{
		RestoreFadeClip();
		foreach (BiologyAvatar target in targets)
		{
			_ = (bool)target;
		}
		targets.Clear();
		last_visibility = -114514f;
	}

	public void CaptureStreamRefs(List<StreamRefSlot> outSlots)
	{
		if (targets == null)
		{
			return;
		}
		for (int i = 0; i < targets.Count; i++)
		{
			if (!(targets.get_Item(i) == null))
			{
				outSlots.Add(new StreamRefSlot
				{
					slot = i,
					target = targets.get_Item(i).transform
				});
			}
		}
	}

	public void RestoreStreamRef(int slot, Transform newTarget)
	{
		if (targets != null && slot >= 0 && slot < targets.Count)
		{
			BiologyAvatar component = newTarget.GetComponent<BiologyAvatar>();
			if (!(component == null))
			{
				RestoreFadeClip();
				targets.set_Item(slot, component);
				last_visibility = -114514f;
				UpdateCharacterFade();
			}
		}
	}
}

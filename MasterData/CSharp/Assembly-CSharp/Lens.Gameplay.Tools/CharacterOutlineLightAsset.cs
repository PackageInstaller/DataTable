using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
public class CharacterOutlineLightAsset : PlayableBehaviour
{
	[SerializeField]
	public string path = "";

	[SerializeField]
	public AnimationCurve thicknessCurve;

	[SerializeField]
	[GradientUsage(true)]
	public Gradient colorGradient;

	private bool m_inited;

	private GameObject m_characterFireObject;

	private SkinnedMeshRenderer m_skinnedMeshRenderer;

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		if (m_inited)
		{
			m_inited = false;
			DeleteCharacterFire();
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		if (playerData != null)
		{
			Material mat = playerData as Material;
			if (!m_inited)
			{
				m_inited = true;
				FindTargetAndCopySkinnedMeshRenderer(path, mat);
			}
			if (m_characterFireObject != null)
			{
				double num = playable.GetTime() / playable.GetDuration();
				UpdateMaterialProperty(mat, (float)num);
			}
		}
	}

	private void FindTargetAndCopySkinnedMeshRenderer(string path, Material mat)
	{
		GameObject gameObject = GameObject.Find(path);
		if (!(gameObject == null) && !(m_characterFireObject != null))
		{
			SkinnedMeshRenderer componentInChildren = gameObject.GetComponentInChildren<SkinnedMeshRenderer>();
			m_characterFireObject = new GameObject("CharacterOutlineLight");
			m_characterFireObject.transform.SetParent(gameObject.transform);
			m_skinnedMeshRenderer = m_characterFireObject.AddComponent<SkinnedMeshRenderer>();
			CopySkinnedMeshRenderer(componentInChildren, m_skinnedMeshRenderer, mat);
		}
	}

	private void CopySkinnedMeshRenderer(SkinnedMeshRenderer sourceSkinnedMeshRenderer, SkinnedMeshRenderer targetSkinnedMeshRenderer, Material mat)
	{
		if (!(sourceSkinnedMeshRenderer == null))
		{
			targetSkinnedMeshRenderer.sharedMesh = sourceSkinnedMeshRenderer.sharedMesh;
			Transform[] bones = sourceSkinnedMeshRenderer.bones;
			targetSkinnedMeshRenderer.rootBone = sourceSkinnedMeshRenderer.rootBone;
			targetSkinnedMeshRenderer.bones = bones;
			int num = sourceSkinnedMeshRenderer.sharedMaterials.Length;
			Material[] array = new Material[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = mat;
			}
			targetSkinnedMeshRenderer.sharedMaterials = array;
		}
	}

	public void UpdateMaterialProperty(Material mat, float time)
	{
		float value = thicknessCurve.Evaluate(time);
		Color value2 = colorGradient.Evaluate(time);
		mat.SetFloat("_Thickness", value);
		mat.SetColor("_BaseColor", value2);
	}

	private void DeleteCharacterFire()
	{
		if (!(m_characterFireObject == null))
		{
			UnityEngine.Object.DestroyImmediate(m_characterFireObject);
		}
	}
}

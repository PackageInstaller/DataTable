using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Utility.ArtScenePreviewUtility;

[ExecuteInEditMode]
public class MoveInEditorMode : MonoBehaviour
{
	public bool selectCameraControl = true;

	[Range(0.1f, 20f)]
	public float moveSpeed = 3f;

	[Range(1f, 20f)]
	public float cameraDistance = 5f;

	[HideInInspector]
	public Vector2 orbitAngles = new Vector2(20f, 0f);

	[Range(1f, 180f)]
	public float rotationSpeed = 60f;

	[HideInInspector]
	public float minVerticalAngle = -30f;

	[HideInInspector]
	public float maxVerticalAngle = 60f;

	[HideInInspector]
	public Animator animator;

	public RuntimeAnimatorController animatorController;

	public AnimMachine animMachine;

	public Dictionary<string, AnimationClip> clipMap;

	private void OnEnable()
	{
		animator = GetComponent<Animator>();
		if (animatorController == null)
		{
			animatorController = animator.runtimeAnimatorController;
		}
		else
		{
			animator.runtimeAnimatorController = animatorController;
		}
		clipMap = new Dictionary<string, AnimationClip>();
		AnimationClip[] animationClips = animator.runtimeAnimatorController.animationClips;
		foreach (AnimationClip animationClip in animationClips)
		{
			if (!clipMap.ContainsKey(animationClip.name))
			{
				clipMap.Add(animationClip.name, animationClip);
			}
		}
		Object.DestroyImmediate(animator);
		animator = transform.gameObject.AddComponent<Animator>();
		animMachine = new AnimMachine(animator);
	}

	private void Update()
	{
		if (!animMachine.graph.IsValid())
		{
			animMachine = new AnimMachine(animator);
		}
		animMachine.Update(Time.deltaTime);
		transform.localScale = Vector3.one;
	}
}

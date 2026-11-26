using UnityEngine;

namespace Lens.Gameplay.Utility.ArtScenePreviewUtility;

public class SwimingController : MonoBehaviour
{
	public float speed;

	private new Transform transform;

	private Transform camera;

	private AnimMachine animMachine;

	private AnimationClip clip;

	private Quaternion originRotation;

	private Quaternion targetRotation;

	private float turnTime;

	protected void Awake()
	{
		transform = gameObject.transform;
		camera = Camera.main.transform;
		Animator component = GetComponent<Animator>();
		AnimationClip[] animationClips = component.runtimeAnimatorController.animationClips;
		clip = animationClips[0];
		AnimationClip[] array = animationClips;
		foreach (AnimationClip animationClip in array)
		{
			if (animationClip.name == "SwimingOn")
			{
				clip = animationClip;
				break;
			}
		}
		Object.DestroyImmediate(component);
		component = gameObject.AddComponent<Animator>();
		animMachine = new AnimMachine(component);
	}

	protected void Start()
	{
		if ((bool)clip)
		{
			animMachine.Play("Base", clip);
		}
		originRotation = transform.rotation;
	}

	protected void Update()
	{
		float deltaTime = Time.deltaTime;
		animMachine.Update(deltaTime);
		ControlMove();
	}

	private void ControlMove()
	{
		Quaternion b = Quaternion.LookRotation(transform.forward);
		Vector3 position = transform.position;
		if (Input.GetKey(KeyCode.W))
		{
			b = Quaternion.LookRotation(camera.forward);
			position += camera.transform.forward * speed;
		}
		else if (Input.GetKey(KeyCode.S))
		{
			b = Quaternion.LookRotation(-camera.forward);
			position += -camera.transform.forward * speed;
		}
		else if (Input.GetKey(KeyCode.A))
		{
			b = Quaternion.LookRotation(-camera.right);
			position += -camera.transform.right * speed;
		}
		else if (Input.GetKey(KeyCode.D))
		{
			b = Quaternion.LookRotation(camera.right);
			position += camera.transform.right * speed;
		}
		transform.rotation = Quaternion.Lerp(transform.rotation, b, Time.deltaTime * 60f);
		transform.position = position;
	}
}

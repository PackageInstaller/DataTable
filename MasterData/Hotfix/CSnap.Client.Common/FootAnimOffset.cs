using UnityEngine;

public class FootAnimOffset : MonoBehaviour
{
	[Header("目标骨骼")]
	public Transform targetBone0;

	[Header("目标骨骼")]
	public Transform targetBone1;

	[Header("偏移角度")]
	public Vector3 rotationOffset = Vector3.zero;

	[Header("ScaleOffset")]
	public Vector3 scaleOffset = Vector3.one;

	private Quaternion _offsetRotation;

	public bool IsLobby;

	public Animator animator;

	private void Awake()
	{
		if (gameObject.name.Contains("_Lobby"))
		{
			IsLobby = true;
		}
		if (animator == null)
		{
			animator = GetComponentInChildren<Animator>();
		}
	}

	private void Start()
	{
		if (targetBone0 != null || targetBone1 != null)
		{
			_offsetRotation = Quaternion.Euler(rotationOffset);
		}
	}

	private void LateUpdate()
	{
		if (IsLobby)
		{
			OnUpdate();
		}
	}

	public void OnUpdate()
	{
		if (!(animator == null) && animator.enabled && animator.isInitialized)
		{
			if (targetBone0 != null)
			{
				targetBone0.parent.localScale = scaleOffset;
				targetBone0.localRotation *= _offsetRotation;
			}
			if (targetBone1 != null)
			{
				targetBone1.parent.localScale = scaleOffset;
				targetBone1.localRotation *= _offsetRotation;
			}
		}
	}
}

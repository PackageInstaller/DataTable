[DisallowMultipleComponent]
[ExecuteAlways]
public class CapsuleAOItem : MonoBehaviour
{
	[Header("显示距离")]
	public float distance = 100f;

	public int bodyType;

	public CapsuleCollider[] capsuleColliders;

	private float timer;

	private SkinnedMeshRenderer _renderer;

	private GameObject character;

	public bool Show { get; private set; } = true;

	private void OnEnable()
	{
		((CapsuleAOItem)(this)).InitCapsuleAO();
		((CapsuleAOManager)(CapsuleAOManager.instance)).AddCapsule((CapsuleAOItem)(this));
	}

	private void InitCapsuleAO()
	{
		if (!(UnityEngine.Object)(((Transform)(((UnityEngine.Component)(this)).transform)).parent) != (UnityEngine.Object)(null))
		{
			return;
		}
		character = ((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(this)).transform)).parent)).gameObject;
		if (!(UnityEngine.Object)(character) == (UnityEngine.Object)(null))
		{
			Transform transform = ((Transform)(((GameObject)(character)).transform)).Find((string)("Root"));
			if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
			{
				capsuleColliders = ((UnityEngine.Component)(transform)).GetComponentsInChildren<CapsuleCollider>();
				_renderer = ((UnityEngine.Component)(this)).GetComponentInChildren<SkinnedMeshRenderer>();
			}
		}
	}

	private void OnDisable()
	{
		((CapsuleAOManager)(CapsuleAOManager.instance)).RemoveCapsule((CapsuleAOItem)(this));
	}

	private void LateUpdate()
	{
		CapsuleAOManager instance = CapsuleAOManager.instance;
		((CapsuleAOManager)(instance)).EnsureRegistered((CapsuleAOItem)(this));
		if (((CapsuleAOManager)(instance)).IsEnabled())
		{
			timer += Time.deltaTime;
			if (timer > 0.1f)
			{
				((CapsuleAOManager)(CapsuleAOManager.instance)).UpdateCapsule((CapsuleAOItem)(this));
				timer = 0f;
				((CapsuleAOItem)(this)).Show = ((1)) != 0;
			}
		}
	}
}

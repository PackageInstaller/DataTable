using UnityEngine;

[ExecuteAlways]
public class FreezeRotation : MonoBehaviour
{
	public bool isChild;

	public Transform root;

	[SerializeField]
	private Quaternion startQuaternion;

	private void Start()
	{
	}

	private void Update()
	{
		if (isChild)
		{
			if ((bool)root)
			{
				transform.rotation = Quaternion.Euler(startQuaternion.eulerAngles.x, root.rotation.eulerAngles.y, startQuaternion.eulerAngles.z);
			}
		}
		else
		{
			transform.rotation = startQuaternion;
		}
	}

	[ContextMenu("Record Data")]
	private void RecordData()
	{
		startQuaternion = transform.rotation;
	}
}

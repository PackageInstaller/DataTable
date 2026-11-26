using UnityEngine;

public class UMABoneVisualizer : MonoBehaviour
{
	public Transform rootNode;

	public bool DrawAsBones;

	public bool DrawAdjustBones;

	public bool AlwaysDrawGizmos;

	public Mesh BoneMesh;

	public string Filter;

	private string lastFilter;

	private Transform[] childNodes;

	private Vector3 Scale;

	private void Start()
	{
		if (rootNode == null || BoneMesh == null)
		{
			Setup();
		}
		_ = Application.isPlaying;
	}

	private void Setup()
	{
		if (rootNode == null)
		{
			rootNode = RecursiveFindBone(gameObject.transform, "Hips");
		}
		if (BoneMesh == null)
		{
			BoneMesh = Resources.Load<Mesh>("PlaceholderAssets/BoneMesh");
		}
	}

	private Transform RecursiveFindBone(Transform bone, string boneName)
	{
		if (bone.name == boneName)
		{
			return bone;
		}
		for (int i = 0; i < bone.childCount; i++)
		{
			Transform transform = RecursiveFindBone(bone.GetChild(i), boneName);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	private void OnDrawGizmos()
	{
		if (AlwaysDrawGizmos)
		{
			DrawBoneGizmos();
		}
	}

	private void OnDrawGizmosSelected()
	{
		DrawBoneGizmos();
	}

	private void DrawBoneGizmos()
	{
		if (rootNode == null)
		{
			Setup();
		}
		if (!(rootNode != null))
		{
			return;
		}
		if (childNodes == null || childNodes.Length == 0)
		{
			PopulateChildren();
		}
		Transform[] array = childNodes;
		foreach (Transform transform in array)
		{
			if (transform == rootNode)
			{
				Gizmos.color = Color.green;
				Gizmos.DrawSphere(transform.position, 0.01f);
			}
			else
			{
				if ((!DrawAdjustBones && transform.gameObject.name.ToLower().Contains("adjust")) || (!string.IsNullOrEmpty(Filter) && !transform.gameObject.name.ToLower().Contains(Filter.ToLower())))
				{
					continue;
				}
				if (DrawAsBones && BoneMesh != null)
				{
					float num = Vector3.Distance(transform.position, transform.parent.position);
					Scale.Set(num / 10f, num / 10f, num);
					Vector3 vector = transform.transform.position - transform.parent.transform.position;
					if (!(vector.magnitude < 0.001f))
					{
						Quaternion rotation = ((vector == Vector3.zero) ? Quaternion.identity : Quaternion.LookRotation(vector));
						Gizmos.DrawMesh(BoneMesh, transform.parent.position, rotation, Scale);
					}
				}
				else
				{
					Gizmos.color = Color.blue;
					Gizmos.DrawLine(transform.position, transform.parent.position);
					Gizmos.DrawCube(transform.position, new Vector3(0.01f, 0.01f, 0.01f));
				}
			}
		}
	}

	public void PopulateChildren()
	{
		if (rootNode != null)
		{
			childNodes = rootNode.GetComponentsInChildren<Transform>();
		}
	}
}

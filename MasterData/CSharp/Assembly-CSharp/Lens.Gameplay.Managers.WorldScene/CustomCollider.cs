using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class CustomCollider : MonoBehaviour
{
	public static string platformName = "Standalone";

	[SerializeField]
	private bool isDraw;

	[SerializeField]
	private EColliderType colliderType = EColliderType.Mesh;

	[SerializeField]
	private Vector3 center = Vector3.zero;

	[SerializeField]
	private Vector3 size = Vector3.one;

	[SerializeField]
	private float radius = 0.5f;

	[SerializeField]
	private float height = 1f;

	[SerializeField]
	private Vector3 selfEulerAngles = Vector3.zero;

	[SerializeField]
	private CapsuleDirection direction = CapsuleDirection.Y_Axis;

	[SerializeField]
	public List<MeshFilter> meshFilters = new List<MeshFilter>();

	[SerializeField]
	private List<Meshes> lodMeshes = new List<Meshes>();

	[SerializeField]
	private bool isDraw_mobile;

	[SerializeField]
	public EColliderType colliderType_mobile = EColliderType.None;

	[SerializeField]
	private Vector3 center_mobile = Vector3.zero;

	[SerializeField]
	private Vector3 size_mobile = Vector3.one;

	[SerializeField]
	private float radius_mobile = 0.5f;

	[SerializeField]
	private float height_mobile = 1f;

	[SerializeField]
	private Vector3 selfEulerAngles_mobile = Vector3.zero;

	[SerializeField]
	private CapsuleDirection direction_mobile = CapsuleDirection.Y_Axis;

	[SerializeField]
	public List<Meshes> lodMeshes_mobile = new List<Meshes>();

	[SerializeField]
	public Mesh mobileMesh;

	[SerializeField]
	public List<MeshCollider> mesheColliders = new List<MeshCollider>();

	[SerializeField]
	private List<MeshCollider> mesheColliders_mobile = new List<MeshCollider>();

	[SerializeField]
	public bool convex;

	[SerializeField]
	public bool isTrigger;

	[SerializeField]
	public ECollisionForceBehavior collisionForceBehavior;

	private static Mesh tempPrimitiveCubeMesh;

	private static Mesh tempPrimitiveSphereMesh;

	private static Mesh tempPrimitiveCapsuleMesh;

	public Mesh cubeMesh;

	public Mesh sphereMesh;

	public Mesh capsuleMesh;

	private bool isRemoveSelf;

	public List<Meshes> LodMeshesByPlatform
	{
		get
		{
			if (platformName.Equals("Mobile"))
			{
				if (colliderType_mobile == EColliderType.None || (colliderType_mobile == EColliderType.Mesh && lodMeshes_mobile.Count == 0))
				{
					return lodMeshes;
				}
				return lodMeshes_mobile;
			}
			return lodMeshes;
		}
	}

	public Vector3 SelfEulerAnglesByPlatform
	{
		get
		{
			if (platformName.Equals("Mobile"))
			{
				return selfEulerAngles_mobile;
			}
			return selfEulerAngles;
		}
	}

	public bool IsDrawByPlatform
	{
		set
		{
			if (platformName.Equals("Mobile"))
			{
				isDraw_mobile = value;
			}
			else
			{
				isDraw = value;
			}
		}
	}

	public float HeightByPlatform
	{
		get
		{
			if (platformName.Equals("Mobile"))
			{
				if (colliderType_mobile != EColliderType.None)
				{
					return height_mobile;
				}
				return height;
			}
			return height;
		}
	}

	public EColliderType ColliderTypeByPlatform
	{
		get
		{
			if (platformName.Equals("Mobile"))
			{
				if (colliderType_mobile != EColliderType.None)
				{
					return colliderType_mobile;
				}
				return colliderType;
			}
			return colliderType;
		}
		set
		{
			if (platformName.Equals("Mobile"))
			{
				colliderType_mobile = value;
			}
			else
			{
				colliderType = value;
			}
		}
	}

	public Vector3 CenterByPlatform
	{
		get
		{
			if (platformName.Equals("Mobile"))
			{
				if (colliderType_mobile != EColliderType.None)
				{
					return center_mobile;
				}
				return center;
			}
			return center;
		}
	}

	public Vector3 SizeByPlatform
	{
		get
		{
			if (platformName.Equals("Mobile"))
			{
				if (colliderType_mobile != EColliderType.None)
				{
					return size_mobile;
				}
				return size;
			}
			return size;
		}
	}

	public float RadiusByPlatform
	{
		get
		{
			if (platformName.Equals("Mobile"))
			{
				if (colliderType_mobile != EColliderType.None)
				{
					return radius_mobile;
				}
				return radius;
			}
			return radius;
		}
	}

	public CapsuleDirection CapsuleDirectionByPlatform
	{
		get
		{
			if (platformName.Equals("Mobile"))
			{
				if (colliderType_mobile != EColliderType.None)
				{
					return direction_mobile;
				}
				return direction;
			}
			return direction;
		}
	}
}

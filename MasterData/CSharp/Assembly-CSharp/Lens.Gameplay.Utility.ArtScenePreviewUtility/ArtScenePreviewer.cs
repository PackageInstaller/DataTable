using System.Collections.Generic;
using Azur.Gameplay.Log;
using Cinemachine;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Tools.MagicaCloth;
using UnityEngine;

namespace Lens.Gameplay.Utility.ArtScenePreviewUtility;

public class ArtScenePreviewer : MonoBehaviour
{
	public static string prefabPath = "Assets/Program/Battle/Prefabs/pre_1_06_199001.prefab";

	public static string cameraPath = "Assets/ResourcesAssets/Program/Camera/pre_previewVirtualCamera.prefab";

	[HideInInspector]
	public GameObject characterPrefab;

	[HideInInspector]
	public GameObject virtualCamera;

	public float cameraAxisSpeed = 300f;

	public float speed = 0.1f;

	public float flashPower = 1.5f;

	public bool mouseDownToRotate = true;

	[HideInInspector]
	public GameObject Character;

	private CinemachinePOV pov;

	private CinemachineFramingTransposer cft;

	private CinemachineVirtualCamera vc;

	private readonly Vector2 zoomRange = new Vector2(8f, 1f);

	private float zoomValue = 0.5f;

	private const float zoomSpeed = 1f;

	private const float farClipPlane = 5000f;

	private bool focus;

	private bool swimingMode;

	private bool isMagicaDisabled;

	private void Reset()
	{
	}

	private void Awake()
	{
		if (ValidateSingleInstance())
		{
			ConvertCustomCollidersToMeshColliders();
			if (SetupCamera() && InstantiateCharacter())
			{
				SetupVirtualCamera();
			}
		}
	}

	private void ConvertCustomCollidersToMeshColliders()
	{
		CustomCollider[] array = Object.FindObjectsOfType<CustomCollider>();
		foreach (CustomCollider customCollider in array)
		{
			List<Meshes> lodMeshesByPlatform = customCollider.LodMeshesByPlatform;
			if (lodMeshesByPlatform.Count == 0)
			{
				continue;
			}
			foreach (Meshes item in lodMeshesByPlatform)
			{
				foreach (MeshFilter mesh in item.meshes)
				{
					if (mesh != null && mesh.sharedMesh != null && mesh.gameObject.activeInHierarchy)
					{
						MeshCollider meshCollider = mesh.gameObject.AddComponent<MeshCollider>();
						meshCollider.sharedMesh = mesh.sharedMesh;
						meshCollider.convex = customCollider.convex;
					}
				}
			}
		}
	}

	private bool ValidateSingleInstance()
	{
		if (Object.FindObjectsOfType<ArtScenePreviewer>().Length <= 1)
		{
			return true;
		}
		Debug.LogError("有多个预览脚本被添加，清理后再运行");
		gameObject.SetActive(value: false);
		return false;
	}

	private bool SetupCamera()
	{
		GameObject gameObject = Camera.main?.gameObject;
		if (!gameObject)
		{
			MJLog.LogError("当前场景无主相机！");
			return false;
		}
		CinemachineBrain cinemachineBrain = gameObject.GetComponent<CinemachineBrain>();
		if (!cinemachineBrain)
		{
			cinemachineBrain = gameObject.AddComponent<CinemachineBrain>();
			cinemachineBrain.enabled = true;
		}
		cinemachineBrain.enabled = true;
		return true;
	}

	private bool InstantiateCharacter()
	{
		if (!characterPrefab)
		{
			MJLog.LogError("当前角色预制体为空！");
			return false;
		}
		GameObject gameObject = Object.Instantiate(characterPrefab, transform);
		gameObject.AddComponent(swimingMode ? typeof(SwimingController) : typeof(CharacterController));
		Character = gameObject;
		return true;
	}

	private void SetupVirtualCamera()
	{
		GameObject gameObject = new GameObject("Center");
		gameObject.transform.SetParent(Character.transform);
		gameObject.transform.localPosition = Vector3.up * 0.5f;
		GameObject gameObject2 = Object.Instantiate(virtualCamera);
		vc = gameObject2.GetComponent<CinemachineVirtualCamera>();
		vc.Follow = gameObject.transform;
		vc.LookAt = gameObject.transform;
		vc.m_Lens.FieldOfView = 60f;
		pov = vc.GetCinemachineComponent<CinemachinePOV>();
		cft = vc.GetCinemachineComponent<CinemachineFramingTransposer>();
		cft.m_CameraDistance = Mathf.Lerp(zoomRange.x, zoomRange.y, zoomValue);
	}

	private void DisableMagica()
	{
		if (!isMagicaDisabled)
		{
			MagicaPhysicsManager magicaPhysicsManager = Object.FindObjectOfType<MagicaPhysicsManager>();
			if (magicaPhysicsManager != null)
			{
				magicaPhysicsManager.enabled = false;
				isMagicaDisabled = true;
			}
		}
	}

	protected void Update()
	{
		DisableMagica();
		SyncCharacterControllerValues();
		HandleCameraRotation();
		HandleCameraZoom();
		vc.m_Lens.FarClipPlane = 5000f;
	}

	private void SyncCharacterControllerValues()
	{
		if (Character == null)
		{
			return;
		}
		CharacterController component = Character.GetComponent<CharacterController>();
		if (!(component == null))
		{
			if (component.speed != speed)
			{
				component.speed = speed;
			}
			if (component.flashPower != flashPower)
			{
				component.flashPower = flashPower;
			}
		}
	}

	private void HandleCameraRotation()
	{
		if (!(pov == null))
		{
			if (mouseDownToRotate)
			{
				bool mouseButton = Input.GetMouseButton(0);
				pov.m_VerticalAxis.m_MaxSpeed = (mouseButton ? cameraAxisSpeed : 0f);
				pov.m_HorizontalAxis.m_MaxSpeed = (mouseButton ? cameraAxisSpeed : 0f);
			}
			else
			{
				pov.m_VerticalAxis.m_MaxSpeed = cameraAxisSpeed;
				pov.m_HorizontalAxis.m_MaxSpeed = cameraAxisSpeed;
			}
		}
	}

	private void HandleCameraZoom()
	{
		if (!(cft == null) && focus)
		{
			float axis = Input.GetAxis("Mouse ScrollWheel");
			if (axis != 0f)
			{
				zoomValue += 1f * axis;
				zoomValue = Mathf.Clamp(zoomValue, 0f, 1f);
				cft.m_CameraDistance = Mathf.Lerp(zoomRange.x, zoomRange.y, zoomValue);
			}
		}
	}

	protected void OnDrawGizmosSelected()
	{
		Gizmos.DrawSphere(transform.position, 1f);
	}

	protected void OnApplicationFocus(bool hasFocus)
	{
		focus = hasFocus;
	}
}

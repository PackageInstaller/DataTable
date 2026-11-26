using Cinemachine;
using Lens.Framework.Extension;
using Lens.Gameplay.World.Tools;
using UnityEngine;

public class ViewControler : MonoBehaviour
{
	[SerializeField]
	private Camera m_camera;

	private GameObject m_avatar;

	private Transform m_target;

	[SerializeField]
	private Transform m_viewControlerRoot;

	private readonly string m_avatarPath = "Assets/ResourcesAssets/Character/Prefab/pre_mammal_abbydragon_abbydragon.prefab";

	private readonly string m_animatorControllerPath = "Assets/ResourcesAssets/Config/PlayableConfig/Mount/ast_mammal_abbydragon_abbydragon.asset";

	public float cameraMoveSpeed = 10f;

	public float cameraRotSpeed = 300f;

	public float cameraOffset_distance = 9.25f;

	public float cameraOffset_hight = 3f;

	public float avatarDefaultHeight = 3f;

	public bool updateSceneView = true;

	private float trans_y;

	private float trans_x;

	private float trans_z;

	private float eulerAngles_x;

	private float eulerAngles_y;

	private bool m_inputMouse;

	private bool m_tips = true;

	private CinemachineBrain m_brain;

	private void Start()
	{
		m_viewControlerRoot = new GameObject("ViewControllerRoot").transform;
		WorldDataTag[] array = Object.FindObjectsByType<WorldDataTag>(FindObjectsInactive.Include, FindObjectsSortMode.None);
		Vector3 position = new Vector3(4225f, avatarDefaultHeight, 4225f);
		if (array != null)
		{
			WorldDataTag[] array2 = array;
			foreach (WorldDataTag worldDataTag in array2)
			{
				if (worldDataTag.tagType == EWorldTagType.BorthPos)
				{
					position = worldDataTag.transform.position;
					position.y = avatarDefaultHeight;
					break;
				}
			}
		}
		m_viewControlerRoot.position = position;
		GameObject gameObject = null;
		if (Camera.main != null)
		{
			gameObject = Object.Instantiate(Camera.main.gameObject);
			Camera.main.gameObject.SetActive(value: false);
		}
		else
		{
			gameObject = new GameObject("viewControllerCameraNode");
		}
		m_camera = gameObject.GetOrAddComponent<Camera>();
		m_brain = gameObject.GetComponent<CinemachineBrain>();
		if (m_brain != null)
		{
			Object.Destroy(m_brain);
		}
		m_camera.depth = 99f;
		m_target = new GameObject("target").transform;
		m_target.SetParent(m_viewControlerRoot);
		m_target.localPosition = Vector3.zero;
		m_target.localRotation = Quaternion.identity;
		Vector3 eulerAngles = m_viewControlerRoot.eulerAngles;
		eulerAngles_x = eulerAngles.y;
		eulerAngles_y = eulerAngles.x;
		m_inputMouse = false;
		m_tips = true;
	}

	private void OnGUI()
	{
		if (m_tips)
		{
			_ = GUI.color;
			GUI.color = Color.yellow;
			new GUIStyle(GUI.skin.textArea)
			{
				alignment = TextAnchor.MiddleLeft,
				fontStyle = FontStyle.Bold,
				fontSize = 60
			};
		}
	}

	private void OnDisable()
	{
		UCursor.visible = true;
		m_inputMouse = false;
	}

	private void Update()
	{
	}

	private void FixedUpdate()
	{
		if (!(m_camera == null) && !(m_avatar == null))
		{
			if (Input.GetMouseButton(0))
			{
				UCursor.visible = false;
				m_inputMouse = true;
				m_tips = false;
			}
			if (Input.GetKey(KeyCode.LeftAlt))
			{
				UCursor.visible = true;
				m_inputMouse = false;
			}
			if (Input.GetKeyDown(KeyCode.Escape))
			{
				m_tips = !m_tips;
			}
			Vector3 position = m_viewControlerRoot.position;
			position.y = avatarDefaultHeight;
			m_viewControlerRoot.position = position;
			m_target.transform.localPosition = new Vector3(0f, cameraOffset_hight, 0f);
			if (m_inputMouse)
			{
				eulerAngles_x += Input.GetAxis("Mouse X") * cameraRotSpeed * Time.deltaTime;
				eulerAngles_y -= Input.GetAxis("Mouse Y") * cameraRotSpeed * Time.deltaTime;
				eulerAngles_y = Mathf.Clamp(eulerAngles_y, -70f, 70f);
				m_viewControlerRoot.rotation = Quaternion.AngleAxis(eulerAngles_x, m_viewControlerRoot.up);
				Vector3 localEulerAngles = m_target.transform.localEulerAngles;
				m_target.transform.localEulerAngles = new Vector3(eulerAngles_y, localEulerAngles.y, localEulerAngles.z);
				moveCameraByKey(cameraMoveSpeed);
			}
			m_camera.transform.position = m_viewControlerRoot.position + m_target.transform.rotation * new Vector3(0f, 0f, 0f - cameraOffset_distance);
			m_camera.transform.LookAt(m_target.transform);
		}
	}

	private void moveCameraByKey(float speed)
	{
		if (Input.GetKey(KeyCode.LeftControl))
		{
			avatarDefaultHeight -= speed * Time.deltaTime;
		}
		if (Input.GetKey(KeyCode.Space))
		{
			avatarDefaultHeight += speed * Time.deltaTime;
		}
		avatarDefaultHeight = Mathf.Clamp(avatarDefaultHeight, 3f, 2000f);
		float axis = Input.GetAxis("Vertical");
		float axis2 = Input.GetAxis("Horizontal");
		m_viewControlerRoot.Translate(Vector3.forward * speed * axis * Time.deltaTime + Vector3.right * speed * axis2 * Time.deltaTime);
	}
}

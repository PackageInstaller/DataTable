namespace UnityEngine.Rendering
{
	public class CameraSwitcher : MonoBehaviour
	{
		public Camera[] m_Cameras;

		private int m_CurrentCameraIndex = -1;

		private Camera m_OriginalCamera;

		private Vector3 m_OriginalCameraPosition;

		private Quaternion m_OriginalCameraRotation;

		private Camera m_CurrentCamera;

		private GUIContent[] m_CameraNames;

		private int[] m_CameraIndices;

		private DebugUI.EnumField m_DebugEntry;

		private int m_DebugEntryEnumIndex;

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(465))
			{
				WrappersManagerImpl.GetPatch(465).__Gen_Wrap_12(this);
				return;
			}
			m_OriginalCamera = GetComponent<Camera>();
			m_CurrentCamera = m_OriginalCamera;
			if (m_OriginalCamera == null)
			{
				Debug.LogError("Camera Switcher needs a Camera component attached");
				return;
			}
			m_CurrentCameraIndex = GetCameraCount() - 1;
			m_CameraNames = new GUIContent[GetCameraCount()];
			m_CameraIndices = new int[GetCameraCount()];
			for (int i = 0; i < m_Cameras.Length; i++)
			{
				Camera camera = m_Cameras[i];
				if (camera != null)
				{
					m_CameraNames[i] = new GUIContent(camera.name);
				}
				else
				{
					m_CameraNames[i] = new GUIContent("null");
				}
				m_CameraIndices[i] = i;
			}
			m_CameraNames[GetCameraCount() - 1] = new GUIContent("Original Camera");
			m_CameraIndices[GetCameraCount() - 1] = GetCameraCount() - 1;
			m_DebugEntry = new DebugUI.EnumField
			{
				displayName = "Camera Switcher",
				getter = () => m_CurrentCameraIndex,
				setter = (int value) =>
				{
					SetCameraIndex(value);
				},
				enumNames = m_CameraNames,
				enumValues = m_CameraIndices,
				getIndex = () => m_DebugEntryEnumIndex,
				setIndex = (int value) =>
				{
					m_DebugEntryEnumIndex = value;
				}
			};
			DebugManager.instance.GetPanel("Camera", createIfNull: true).children.Add(m_DebugEntry);
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(475))
			{
				WrappersManagerImpl.GetPatch(475).__Gen_Wrap_12(this);
			}
			else if (m_DebugEntry != null && m_DebugEntry.panel != null)
			{
				m_DebugEntry.panel.children.Remove(m_DebugEntry);
			}
		}

		private int GetCameraCount()
		{
			if (WrappersManagerImpl.IsPatched(466))
			{
				return WrappersManagerImpl.GetPatch(466).__Gen_Wrap_18(this);
			}
			return m_Cameras.Length + 1;
		}

		private Camera GetNextCamera()
		{
			if (WrappersManagerImpl.IsPatched(470))
			{
				return WrappersManagerImpl.GetPatch(470).__Gen_Wrap_190(this);
			}
			if (m_CurrentCameraIndex == m_Cameras.Length)
			{
				return m_OriginalCamera;
			}
			return m_Cameras[m_CurrentCameraIndex];
		}

		private void SetCameraIndex(int index)
		{
			if (WrappersManagerImpl.IsPatched(469))
			{
				WrappersManagerImpl.GetPatch(469).__Gen_Wrap_53(this, index);
			}
			else
			{
				if (index <= 0 || index >= GetCameraCount())
				{
					return;
				}
				m_CurrentCameraIndex = index;
				if (m_CurrentCamera == m_OriginalCamera)
				{
					m_OriginalCameraPosition = m_OriginalCamera.transform.position;
					m_OriginalCameraRotation = m_OriginalCamera.transform.rotation;
				}
				m_CurrentCamera = GetNextCamera();
				if (m_CurrentCamera != null)
				{
					if (m_CurrentCamera == m_OriginalCamera)
					{
						m_OriginalCamera.transform.position = m_OriginalCameraPosition;
						m_OriginalCamera.transform.rotation = m_OriginalCameraRotation;
					}
					transform.position = m_CurrentCamera.transform.position;
					transform.rotation = m_CurrentCamera.transform.rotation;
				}
			}
		}
	}
}

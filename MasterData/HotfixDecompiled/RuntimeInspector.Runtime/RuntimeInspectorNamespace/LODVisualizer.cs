namespace RuntimeInspectorNamespace
{
	public class LODVisualizer : MonoBehaviour
	{
		private LODGroup _selectedLODGroup;

		private GameObject _selectedObject;

		public RuntimeHierarchy hierarchy;

		private StringBuilder _stringBuilder = new StringBuilder();

		public bool _ShowLODMobile = true;

		private void Awake()
		{
			hierarchy = UnityEngine.Object.FindObjectOfType<RuntimeHierarchy>();
		}

		private void OnEnable()
		{
			if (hierarchy != null)
			{
				RuntimeHierarchy runtimeHierarchy = hierarchy;
				runtimeHierarchy.OnSelectionChanged = (RuntimeHierarchy.SelectionChangedDelegate)Delegate.Combine(runtimeHierarchy.OnSelectionChanged, new RuntimeHierarchy.SelectionChangedDelegate(OnHierarchySelectionChanged));
			}
		}

		private void OnDisable()
		{
			if (hierarchy != null)
			{
				RuntimeHierarchy runtimeHierarchy = hierarchy;
				runtimeHierarchy.OnSelectionChanged = (RuntimeHierarchy.SelectionChangedDelegate)Delegate.Remove(runtimeHierarchy.OnSelectionChanged, new RuntimeHierarchy.SelectionChangedDelegate(OnHierarchySelectionChanged));
			}
		}

		private void OnHierarchySelectionChanged(ReadOnlyCollection<Transform> selection)
		{
			if (selection.Count > 0)
			{
				LODGroup componentInChildren = selection[0].GetComponentInChildren<LODGroup>();
				if (componentInChildren != null)
				{
					SetSelection(componentInChildren, componentInChildren.gameObject);
				}
			}
		}

		private void Update()
		{
			if (Camera.main == null)
			{
				return;
			}
			bool flag = false;
			Vector3 pos = Vector3.zero;
			if (Input.GetMouseButtonDown(0))
			{
				flag = true;
				pos = Input.mousePosition;
			}
			else if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
			{
				flag = true;
				pos = Input.GetTouch(0).position;
			}
			if (!flag)
			{
				return;
			}
			if (Physics.Raycast(Camera.main.ScreenPointToRay(pos), out var hitInfo))
			{
				LODGroup componentInParent = hitInfo.collider.gameObject.GetComponentInParent<LODGroup>();
				if (componentInParent != null)
				{
					SetSelection(componentInParent, componentInParent.gameObject);
				}
				return;
			}
			GameObject gameObject = RaycastWithoutCollider(pos);
			if (gameObject != null)
			{
				LODGroup componentInChildren = gameObject.GetComponentInChildren<LODGroup>();
				if (componentInChildren != null)
				{
					SetSelection(componentInChildren, componentInChildren.gameObject);
				}
			}
		}

		private void SetSelection(LODGroup group, GameObject go)
		{
			_selectedLODGroup = group;
			_selectedObject = go;
			UnityEngine.Debug.Log("选中了: " + _selectedObject.name);
		}

		private GameObject RaycastWithoutCollider(Vector3 pos)
		{
			if (Camera.main == null)
			{
				return null;
			}
			Ray ray = Camera.main.ScreenPointToRay(pos);
			Renderer[] array = UnityEngine.Object.FindObjectsOfType<Renderer>();
			Renderer renderer = null;
			float num = float.MaxValue;
			Renderer[] array2 = array;
			foreach (Renderer renderer2 in array2)
			{
				if (renderer2.bounds.IntersectRay(ray, out var distance) && distance < num)
				{
					num = distance;
					renderer = renderer2;
				}
			}
			if (!(renderer != null))
			{
				return null;
			}
			return renderer.gameObject;
		}

		private string GetFbxNameRuntime(Mesh mesh)
		{
			return mesh.name;
		}

		private bool TryGetRendererMesh(Renderer renderer, out Mesh mesh)
		{
			mesh = null;
			if (renderer is SkinnedMeshRenderer skinnedMeshRenderer)
			{
				mesh = skinnedMeshRenderer.sharedMesh;
				return mesh != null;
			}
			if (renderer is MeshRenderer meshRenderer)
			{
				MeshFilter component = meshRenderer.GetComponent<MeshFilter>();
				mesh = ((component != null) ? component.sharedMesh : null);
				return mesh != null;
			}
			return false;
		}

		private string GetLODMeshNames(LOD[] lods, int lodIndex)
		{
			if (lods == null || lodIndex < 0 || lodIndex >= lods.Length)
			{
				return "None";
			}
			HashSet<string> hashSet = new HashSet<string>();
			Renderer[] renderers = lods[lodIndex].renderers;
			if (renderers != null)
			{
				Renderer[] array = renderers;
				foreach (Renderer renderer in array)
				{
					if (renderer != null && TryGetRendererMesh(renderer, out var mesh))
					{
						hashSet.Add(mesh.name);
					}
				}
			}
			if (hashSet.Count == 0)
			{
				return "None";
			}
			return string.Join(", ", hashSet);
		}

		private bool HasSameMeshBetweenLOD0AndLOD1(LODGroup lodGroup, out string sameMeshNames)
		{
			sameMeshNames = string.Empty;
			LOD[] lODs = lodGroup.GetLODs();
			if (lODs == null || lODs.Length < 2)
			{
				return false;
			}
			HashSet<Mesh> hashSet = new HashSet<Mesh>();
			Renderer[] renderers = lODs[0].renderers;
			foreach (Renderer renderer in renderers)
			{
				if (renderer != null && TryGetRendererMesh(renderer, out var mesh))
				{
					hashSet.Add(mesh);
				}
			}
			if (hashSet.Count == 0)
			{
				return false;
			}
			HashSet<string> hashSet2 = new HashSet<string>();
			renderers = lODs[1].renderers;
			foreach (Renderer renderer2 in renderers)
			{
				if (renderer2 != null && TryGetRendererMesh(renderer2, out var mesh2) && hashSet.Contains(mesh2))
				{
					hashSet2.Add(mesh2.name);
				}
			}
			if (hashSet2.Count == 0)
			{
				return false;
			}
			sameMeshNames = string.Join(", ", hashSet2);
			return true;
		}

		private void OnGUI()
		{
			if (_selectedLODGroup == null || _selectedObject == null || Camera.main == null)
			{
				return;
			}
			LOD[] lODs = _selectedLODGroup.GetLODs();
			int activeLODIndex = GetActiveLODIndex(_selectedLODGroup);
			_stringBuilder.Clear();
			string lODMeshNames = GetLODMeshNames(lODs, activeLODIndex);
			if (HasSameMeshBetweenLOD0AndLOD1(_selectedLODGroup, out var sameMeshNames))
			{
				_stringBuilder.Append("[LOD0=LOD1] ").Append(_selectedObject.name).Append("\nMesh:")
					.Append(sameMeshNames);
			}
			else
			{
				_stringBuilder.Append("[LOD").Append(activeLODIndex).Append("] ")
					.Append(_selectedObject.name)
					.Append("\nMesh:")
					.Append(lODMeshNames);
			}
			GUI.color = Color.yellow;
			Vector3 vector = Camera.main.WorldToScreenPoint(_selectedLODGroup.transform.position);
			if (vector.z > 0f)
			{
				float x = vector.x - 180f;
				float y = (float)Screen.height - vector.y - 20f;
				GUI.Label(new Rect(x, y, 500f, 100f), _stringBuilder.ToString());
			}
			GUI.color = Color.white;
			if (!_ShowLODMobile)
			{
				return;
			}
			GUI.color = Color.yellow;
			LODGroup[] array = UnityEngine.Object.FindObjectsOfType<LODGroup>();
			foreach (LODGroup lODGroup in array)
			{
				if (!(lODGroup == _selectedLODGroup) && HasSameMeshBetweenLOD0AndLOD1(lODGroup, out var sameMeshNames2))
				{
					Vector3 vector2 = Camera.main.WorldToScreenPoint(lODGroup.transform.position);
					if (!(vector2.z <= 0f))
					{
						float x2 = vector2.x - 180f;
						float y2 = (float)Screen.height - vector2.y - 20f;
						GUI.Label(new Rect(x2, y2, 360f, 100f), "[LOD0=LOD1] " + lODGroup.name + "\nMesh: " + sameMeshNames2);
					}
				}
			}
			GUI.color = Color.white;
		}

		private int GetActiveLODIndex(LODGroup lodGroup)
		{
			if (lodGroup == null || Camera.main == null)
			{
				return 0;
			}
			LOD[] lODs = lodGroup.GetLODs();
			if (lODs == null || lODs.Length == 0)
			{
				return 0;
			}
			float relativeScreenHeight = GetRelativeScreenHeight(lodGroup);
			for (int i = 0; i < lODs.Length; i++)
			{
				if (relativeScreenHeight >= lODs[i].screenRelativeTransitionHeight)
				{
					return i;
				}
			}
			return lODs.Length - 1;
		}

		private float GetRelativeScreenHeight(LODGroup lodGroup)
		{
			if (lodGroup == null || Camera.main == null)
			{
				return 0f;
			}
			Camera main = Camera.main;
			Vector3 vector = lodGroup.transform.TransformPoint(lodGroup.localReferencePoint);
			float num = Vector3.Distance(main.transform.position, vector);
			if (num <= 0.0001f)
			{
				return 1f;
			}
			Vector3 lossyScale = lodGroup.transform.lossyScale;
			float num2 = Mathf.Max(Mathf.Abs(lossyScale.x), Mathf.Abs(lossyScale.y), Mathf.Abs(lossyScale.z));
			float num3 = lodGroup.size * num2;
			if (num3 <= 0.0001f)
			{
				LOD[] lODs = lodGroup.GetLODs();
				if (lODs != null && lODs.Length != 0 && lODs[0].renderers != null)
				{
					Bounds bounds = new Bounds(vector, Vector3.zero);
					bool flag = false;
					Renderer[] renderers = lODs[0].renderers;
					foreach (Renderer renderer in renderers)
					{
						if (!(renderer == null))
						{
							if (!flag)
							{
								bounds = renderer.bounds;
								flag = true;
							}
							else
							{
								bounds.Encapsulate(renderer.bounds);
							}
						}
					}
					if (flag)
					{
						num3 = Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z));
					}
				}
			}
			if (num3 <= 0.0001f)
			{
				return 0f;
			}
			if (main.orthographic)
			{
				return num3 / (main.orthographicSize * 2f);
			}
			float f = main.fieldOfView * 0.5f * (MathF.PI / 180f);
			return num3 / (num * Mathf.Tan(f) * 2f);
		}
	}
}

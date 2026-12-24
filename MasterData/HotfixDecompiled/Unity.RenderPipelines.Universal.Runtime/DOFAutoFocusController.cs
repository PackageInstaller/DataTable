[ExecuteAlways]
public class DOFAutoFocusController : MonoBehaviour
{
	[Header("编辑器下实时刷新")]
	public bool editorMode;

	public Camera camera;

	public List<GameObject> AutoFocusGameObjects = new List<GameObject>();

	public float focusOffset;

	private float distanceCache;

	private static readonly int AutoFocusDist = Shader.PropertyToID("_AutoFocusDist");

	private Vector3 lastFocusPosition;

	private bool hasCachedBounds;

	private float distance;

	private void Update()
	{
		if (WrappersManagerImpl.IsPatched(4))
		{
			WrappersManagerImpl.GetPatch(4).__Gen_Wrap_1(this);
		}
		else
		{
			if (AutoFocusGameObjects == null || AutoFocusGameObjects.Count == 0)
			{
				return;
			}
			if (camera == null)
			{
				camera = Camera.main;
			}
			if (camera == null)
			{
				return;
			}
			Vector3 a;
			if (!hasCachedBounds)
			{
				Bounds bounds = default;
				bool flag = false;
				foreach (GameObject autoFocusGameObject in AutoFocusGameObjects)
				{
					if (autoFocusGameObject == null)
					{
						continue;
					}
					Renderer[] componentsInChildren = autoFocusGameObject.GetComponentsInChildren<Renderer>();
					if (componentsInChildren.Length != 0)
					{
						Renderer[] array = componentsInChildren;
						foreach (Renderer renderer in array)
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
					else if (!flag)
					{
						bounds.center = autoFocusGameObject.transform.position;
						bounds.size = Vector3.zero;
						flag = true;
					}
					else
					{
						bounds.Encapsulate(autoFocusGameObject.transform.position);
					}
				}
				if (flag)
				{
					a = (lastFocusPosition = bounds.center);
					hasCachedBounds = true;
				}
				else
				{
					a = Vector3.zero;
				}
			}
			else
			{
				a = lastFocusPosition;
			}
			distance = Vector3.Distance(a, camera.transform.position) - focusOffset;
			distance = Mathf.Max(distance, 0.1f);
			if (distanceCache != distance)
			{
				distanceCache = distance;
				Shader.SetGlobalFloat(AutoFocusDist, distance);
			}
		}
	}
}

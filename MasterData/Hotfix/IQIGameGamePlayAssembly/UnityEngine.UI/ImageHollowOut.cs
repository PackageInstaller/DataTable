namespace UnityEngine.UI;

public class ImageHollowOut : MonoBehaviour
{
	[SerializeField]
	private Image mImage;

	[SerializeField]
	private bool mHollowClipEnable = true;

	[SerializeField]
	private Texture mHollowTexture;

	[SerializeField]
	private Rect mHollowRect;

	private Material _runtimeMaterial;

	private Image Image
	{
		get
		{
			if (mImage == null)
			{
				mImage = GetComponent<Image>();
			}
			return mImage;
		}
	}

	private void Awake()
	{
		EnsureRuntimeMaterial();
	}

	private void EnsureRuntimeMaterial()
	{
		if (!(_runtimeMaterial != null))
		{
			Material material = Image.material;
			if (!(material == null))
			{
				_runtimeMaterial = new Material(material)
				{
					name = material.name + " (Runtime)",
					hideFlags = HideFlags.DontSave
				};
				Image.material = _runtimeMaterial;
			}
		}
	}

	public void SetHollowRect(Rect v)
	{
		mHollowRect = v;
		EnsureRuntimeMaterial();
		Image.material.SetHollowRect(v);
	}

	public void SetHollowTex(Texture v)
	{
		mHollowTexture = v;
		EnsureRuntimeMaterial();
		Image.material.SetHollowTexture(v);
	}

	public void SetHollowClipEnable(bool v)
	{
		mHollowClipEnable = v;
		EnsureRuntimeMaterial();
		Image.material.SetHollowClipEnable(v);
	}

	private void OnDrawGizmosSelected()
	{
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
		if (_runtimeMaterial != null)
		{
			Object.Destroy(_runtimeMaterial);
			_runtimeMaterial = null;
		}
	}

	private void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
	}
}

public sealed class TextureSimilarityTest : MonoBehaviour
{
	public enum SimilarityMethod
	{
		MSE,
		PSNR,
		SSIM
	}

	[SerializeField]
	private Texture2D textureA;

	[SerializeField]
	private Texture2D textureB;

	[SerializeField]
	private SimilarityMethod method;

	[SerializeField]
	private bool useReduce = (byte)(1) != 0;

	[SerializeField]
	private float lastResult;

	public Texture2D TextureA
	{
		get
		{
			return textureA;
		}
		set
		{
			textureA = value;
		}
	}

	public Texture2D TextureB
	{
		get
		{
			return textureB;
		}
		set
		{
			textureB = value;
		}
	}

	public SimilarityMethod Method
	{
		get
		{
			return method;
		}
		set
		{
			method = value;
		}
	}

	public bool UseReduce
	{
		get
		{
			return useReduce;
		}
		set
		{
			useReduce = value;
		}
	}

	public float LastResult
	{
		get
		{
			return lastResult;
		}
		set
		{
			lastResult = value;
		}
	}
}

namespace Animancer
{
	[AddComponentMenu("Animancer/Sprite Renderer Texture Swap")]
	[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/SpriteRendererTextureSwap")]
	[DefaultExecutionOrder(30000)]
	public class SpriteRendererTextureSwap : MonoBehaviour
	{
		public const int DefaultExecutionOrder = 30000;

		[SerializeField]
		[Tooltip("The SpriteRenderer that will have its Sprite modified")]
		private SpriteRenderer _Renderer;

		[SerializeField]
		[Tooltip("The replacement for the original Sprite texture")]
		private Texture2D _Texture;

		[Tooltip("Should the secondary textures be swapped as well?")]
		[SerializeField]
		private bool _SwapSecondaryTextures = true;

		[Tooltip("The replacement secondary textures for the Sprite to use")]
		[SerializeField]
		private SecondarySpriteTexture[] _SecondaryTextures;

		private Dictionary<Sprite, Sprite> _SpriteMap;

		private static readonly Dictionary<Texture2D, Dictionary<Sprite, Sprite>> TextureToSpriteMap = new Dictionary<Texture2D, Dictionary<Sprite, Sprite>>();

		private static List<SecondarySpriteTexture[]> _SecondaryTextureCache;

		public ref SpriteRenderer Renderer => ref _Renderer;

		public Texture2D Texture
		{
			get
			{
				return _Texture;
			}
			set
			{
				_Texture = value;
				RefreshSpriteMap();
			}
		}

		public bool SwapSecondaryTextures
		{
			get
			{
				return _SwapSecondaryTextures;
			}
			set
			{
				_SwapSecondaryTextures = value;
				RefreshSpriteMap();
			}
		}

		public SecondarySpriteTexture[] SecondaryTextures
		{
			get
			{
				return _SecondaryTextures;
			}
			set
			{
				_SecondaryTextures = value;
				RefreshSpriteMap();
			}
		}

		private void RefreshSpriteMap()
		{
			_SpriteMap = GetSpriteMap(_Texture);
		}

		protected virtual void OnValidate()
		{
			if (_Renderer == null)
			{
				TryGetComponent<SpriteRenderer>(out _Renderer);
			}
			if (_SwapSecondaryTextures && (_SecondaryTextures == null || _SecondaryTextures.Length == 0) && _Renderer != null && _Renderer.sprite != null)
			{
				Sprite sprite = _Renderer.sprite;
				int secondaryTextureCount = sprite.GetSecondaryTextureCount();
				if (secondaryTextureCount > 0)
				{
					_SecondaryTextures = new SecondarySpriteTexture[secondaryTextureCount];
					sprite.GetSecondaryTextures(_SecondaryTextures);
				}
			}
			if (_SpriteMap != null)
			{
				DestroySprites(_SpriteMap);
			}
		}

		protected virtual void Awake()
		{
			RefreshSpriteMap();
		}

		protected virtual void LateUpdate()
		{
			if (!(_Renderer == null))
			{
				Sprite sprite = _Renderer.sprite;
				SecondarySpriteTexture[] secondaryTextures = (_SwapSecondaryTextures ? _SecondaryTextures : null);
				if (TrySwapTexture(_SpriteMap, _Texture, secondaryTextures, ref sprite))
				{
					_Renderer.sprite = sprite;
				}
			}
		}

		public void ClearCache()
		{
			DestroySprites(_SpriteMap);
		}

		public static Dictionary<Sprite, Sprite> GetSpriteMap(Texture2D texture)
		{
			if (texture == null)
			{
				return null;
			}
			if (!TextureToSpriteMap.TryGetValue(texture, out var value))
			{
				TextureToSpriteMap.Add(texture, value = new Dictionary<Sprite, Sprite>());
			}
			return value;
		}

		public static bool TrySwapTexture(Dictionary<Sprite, Sprite> spriteMap, Texture2D texture, SecondarySpriteTexture[] secondaryTextures, ref Sprite sprite)
		{
			if (spriteMap == null || sprite == null || texture == null || sprite.texture == texture)
			{
				return false;
			}
			if (!spriteMap.TryGetValue(sprite, out var value))
			{
				Vector2 pivot = sprite.pivot;
				pivot.x /= sprite.rect.width;
				pivot.y /= sprite.rect.height;
				if (secondaryTextures == null)
				{
					secondaryTextures = GetSecondaryTexturesCached(sprite);
				}
				value = Sprite.Create(texture, sprite.rect, pivot, sprite.pixelsPerUnit, 0u, SpriteMeshType.FullRect, sprite.border, generateFallbackPhysicsShape: false, secondaryTextures);
				spriteMap.Add(sprite, value);
			}
			sprite = value;
			return true;
		}

		public static SecondarySpriteTexture[] GetSecondaryTexturesCached(Sprite sprite)
		{
			int secondaryTextureCount = sprite.GetSecondaryTextureCount();
			if (secondaryTextureCount == 0)
			{
				return Array.Empty<SecondarySpriteTexture>();
			}
			if (_SecondaryTextureCache == null)
			{
				_SecondaryTextureCache = new List<SecondarySpriteTexture[]>();
			}
			while (_SecondaryTextureCache.Count < secondaryTextureCount)
			{
				_SecondaryTextureCache.Add(null);
			}
			SecondarySpriteTexture[] array = _SecondaryTextureCache[secondaryTextureCount - 1];
			if (array == null)
			{
				array = new SecondarySpriteTexture[secondaryTextureCount];
				_SecondaryTextureCache[secondaryTextureCount - 1] = array;
			}
			sprite.GetSecondaryTextures(array);
			return array;
		}

		public static SecondarySpriteTexture[] GetSecondaryTextures(Sprite sprite)
		{
			int secondaryTextureCount = sprite.GetSecondaryTextureCount();
			if (secondaryTextureCount == 0)
			{
				return Array.Empty<SecondarySpriteTexture>();
			}
			SecondarySpriteTexture[] array = new SecondarySpriteTexture[secondaryTextureCount];
			sprite.GetSecondaryTextures(array);
			return array;
		}

		public static void DestroySprites(Dictionary<Sprite, Sprite> spriteMap)
		{
			if (spriteMap == null)
			{
				return;
			}
			foreach (Sprite value in spriteMap.Values)
			{
				UnityEngine.Object.Destroy(value);
			}
			spriteMap.Clear();
		}

		public static void DestroySprites(Texture2D texture)
		{
			if (TextureToSpriteMap.TryGetValue(texture, out var value))
			{
				TextureToSpriteMap.Remove(texture);
				DestroySprites(value);
			}
		}
	}
}

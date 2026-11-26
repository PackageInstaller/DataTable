using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Framework.Managers;

public class DynamicAtlas
{
	private const float AREA_RATIO_THRESHOLD = 0.25f;

	private ITextureLoadProvider m_loadProvider;

	private List<DynamicAtlasTexture> m_pages = new List<DynamicAtlasTexture>();

	private Dictionary<string, DynamicTextureReference> m_usingTexture = new Dictionary<string, DynamicTextureReference>();

	public AtlasIdentifier identifier { get; private set; }

	public Vector2Int size => identifier.GetSize();

	public int pageCount => m_pages.Count;

	public int usingCount => m_usingTexture.Count;

	public DynamicAtlas(AtlasIdentifier identifier, ITextureLoadProvider provider)
	{
		this.identifier = identifier;
		m_loadProvider = provider;
		m_pages.Add(CreateAtlasTexture());
	}

	public DynamicTextureHandle GetTextureHandle(string path)
	{
		DynamicTextureHandle result = null;
		if (m_usingTexture.TryGetValue(path, out var value))
		{
			result = value.CreateHandle();
		}
		return result;
	}

	public DynamicTextureHandle GetTexture(string path, Sprite sprite)
	{
		DynamicTextureHandle result = null;
		if (m_usingTexture.TryGetValue(path, out var value))
		{
			result = value.CreateHandle();
		}
		else
		{
			if (sprite == null)
			{
				MJLog.LogError("只有本地调试动态图集Debug模式才会走到这里");
				sprite = m_loadProvider.LoadSprite(path);
			}
			if ((bool)sprite)
			{
				Texture2D texture = sprite.texture;
				Vector4 border = sprite.border;
				Vector2 deltaRect = new Vector2((float)texture.width - sprite.rect.width, (float)texture.height - sprite.rect.height);
				if (CalculateAreaRatio(texture, size, identifier.padding) > 0.25f)
				{
					Rect textureRect = sprite.textureRect;
					result = new DynamicTextureHandle(path, identifier, sprite, textureRect, border, deltaRect);
				}
				else
				{
					result = AddTexture(path, texture, border, deltaRect);
					m_loadProvider.ReleaseSprite(sprite);
				}
			}
			else
			{
				MJLog.LogError("Failed to load sprite: {0}", path);
			}
		}
		return result;
	}

	public float CalculateAreaRatio(Texture2D target, Vector2Int atlasSize, int padding = 0)
	{
		int num = target.width + padding * 2;
		int num2 = target.height + padding * 2;
		if (num > atlasSize.x || num2 > atlasSize.y)
		{
			return 1f;
		}
		float num3 = num * num2;
		float num4 = atlasSize.x * atlasSize.y;
		return num3 / num4;
	}

	private DynamicTextureHandle AddTexture(string name, Texture2D texture, Vector4 border, Vector2 deltaRect)
	{
		DynamicTextureHandle result = null;
		DynamicTextureReference dynamicTextureReference = TryAddReference(name, texture, border, deltaRect);
		if (dynamicTextureReference != null)
		{
			m_usingTexture.Add(name, dynamicTextureReference);
		}
		if (dynamicTextureReference != null)
		{
			result = dynamicTextureReference.CreateHandle();
		}
		return result;
	}

	private DynamicTextureReference TryAddReference(string name, Texture2D texture, Vector4 border, Vector2 deltaRect)
	{
		AtlasRegin regin = default;
		DynamicAtlasTexture dynamicAtlasTexture = null;
		DynamicTextureReference result = null;
		for (int num = m_pages.Count - 1; num >= 0; num--)
		{
			regin = m_pages.get_Item(num).AddTexture(texture);
			if (regin.isValid)
			{
				dynamicAtlasTexture = m_pages.get_Item(num);
				break;
			}
		}
		if (!regin.isValid)
		{
			dynamicAtlasTexture = CreateAtlasTexture();
			m_pages.Add(dynamicAtlasTexture);
			regin = dynamicAtlasTexture.AddTexture(texture);
		}
		if (regin.isValid)
		{
			result = new DynamicTextureReference(name, dynamicAtlasTexture, regin, border, deltaRect);
		}
		else
		{
			MJLog.LogError("Failed to add texture: {0}, size {1}x{2} too large for atlas", name, texture.width, texture.height);
		}
		return result;
	}

	public void ReleaseTexture(DynamicTextureHandle handle)
	{
		if (!handle.IsValid())
		{
			return;
		}
		DynamicTextureReference reference = handle.reference;
		if (reference == null)
		{
			handle.Release();
			return;
		}
		reference.DecreaseReference();
		handle.Release();
		if (reference.referenceCount <= 0 && m_usingTexture.TryGetValue(reference.path, out var value) && value == reference)
		{
			reference.RemoveFromAtlasTexture();
			m_usingTexture.Remove(reference.path);
		}
	}

	public void Clear()
	{
		m_usingTexture.Clear();
		foreach (DynamicAtlasTexture page in m_pages)
		{
			page.Clear();
		}
	}

	private DynamicAtlasTexture CreateAtlasTexture()
	{
		return new DynamicAtlasTexture(this);
	}

	public List<DynamicAtlasTexture> GetAllPages()
	{
		return m_pages;
	}

	public void ForceGarbage()
	{
		ForceGarbage(dispatchEvent: true);
	}

	public void ForceGarbage(bool dispatchEvent)
	{
		List<DynamicTextureReference> list = m_usingTexture.Values.ToList();
		list.Sort(CompareByPackOrder);
		for (int i = 0; i < m_pages.Count; i++)
		{
			m_pages.get_Item(i).Clear();
		}
		List<DynamicTextureReference> list2 = null;
		for (int j = 0; j < list.Count; j++)
		{
			DynamicTextureReference dynamicTextureReference = list.get_Item(j);
			Sprite sprite = m_loadProvider.LoadSprite(dynamicTextureReference.path);
			bool flag = false;
			if ((bool)sprite && (bool)sprite.texture)
			{
				Texture2D texture = sprite.texture;
				Vector2 deltaRect = new Vector2((float)texture.width - sprite.rect.width, (float)texture.height - sprite.rect.height);
				DynamicAtlasTexture dynamicAtlasTexture = null;
				AtlasRegin regin = default;
				for (int k = 0; k < m_pages.Count; k++)
				{
					regin = m_pages.get_Item(k).AddTexture(texture);
					if (regin.isValid)
					{
						dynamicAtlasTexture = m_pages.get_Item(k);
						break;
					}
				}
				if (!regin.isValid)
				{
					dynamicAtlasTexture = CreateAtlasTexture();
					m_pages.Add(dynamicAtlasTexture);
					regin = dynamicAtlasTexture.AddTexture(texture);
				}
				if (regin.isValid)
				{
					dynamicTextureReference.SetAtlastTexture(dynamicAtlasTexture, regin, sprite.border, deltaRect);
					flag = true;
				}
			}
			if ((bool)sprite)
			{
				m_loadProvider.ReleaseSprite(sprite);
			}
			if (!flag)
			{
				MJLog.LogError("ForceGarbage 重排失败，图素已从动态图集移除: {0}", dynamicTextureReference.path);
				if (list2 == null)
				{
					list2 = new List<DynamicTextureReference>();
				}
				list2.Add(dynamicTextureReference);
			}
		}
		if (list2 != null)
		{
			for (int l = 0; l < list2.Count; l++)
			{
				list2.get_Item(l).Invalidate();
				m_usingTexture.Remove(list2.get_Item(l).path);
			}
		}
		DestroyUnusedPages();
		if (dispatchEvent)
		{
			DynamicAtlasManager.DispatchCollectionEvent();
		}
	}

	private static int CompareByPackOrder(DynamicTextureReference a, DynamicTextureReference b)
	{
		int num = Mathf.Max(a.regin.rect.width, a.regin.rect.height);
		int num2 = Mathf.Max(b.regin.rect.width, b.regin.rect.height);
		if (num != num2)
		{
			return num2.CompareTo(num);
		}
		int value = a.regin.rect.width * a.regin.rect.height;
		return (b.regin.rect.width * b.regin.rect.height).CompareTo(value);
	}

	private void DestroyUnusedPages()
	{
		for (int num = m_pages.Count - 1; num >= 0; num--)
		{
			DynamicAtlasTexture dynamicAtlasTexture = m_pages.get_Item(num);
			if (!(dynamicAtlasTexture.GetOccupancy() > 0f) && !IsPageReferenced(dynamicAtlasTexture))
			{
				dynamicAtlasTexture.Destroy();
				m_pages.RemoveAt(num);
			}
		}
	}

	private bool IsPageReferenced(DynamicAtlasTexture page)
	{
		foreach (DynamicTextureReference value in m_usingTexture.Values)
		{
			if (value.atlasTexture == page)
			{
				return true;
			}
		}
		return false;
	}

	public void Dispose()
	{
		for (int num = m_pages.Count - 1; num >= 0; num--)
		{
			m_pages.get_Item(num).Destroy();
		}
		m_pages.Clear();
	}
}

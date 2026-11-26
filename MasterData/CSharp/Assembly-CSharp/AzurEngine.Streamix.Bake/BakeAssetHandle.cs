using YooAsset;

namespace AzurEngine.Streamix.Bake;

public class BakeAssetHandle
{
	public readonly AssetHandle Handle;

	public readonly string Location;

	private bool m_IsDisposed;

	public int RefCount { get; private set; }

	public bool IsValid
	{
		get
		{
			if (Handle != null)
			{
				return Handle.IsValid;
			}
			return false;
		}
	}

	public BakeAssetHandle(string location, AssetHandle handle)
	{
		Handle = handle;
		Location = location;
		RefCount = 0;
		m_IsDisposed = false;
	}

	public void IncRef()
	{
		RefCount++;
	}

	public void DecRef()
	{
		RefCount--;
	}

	public void Dispose()
	{
		if (!m_IsDisposed)
		{
			if (IsValid)
			{
				Handle.Release();
			}
			m_IsDisposed = true;
		}
	}
}

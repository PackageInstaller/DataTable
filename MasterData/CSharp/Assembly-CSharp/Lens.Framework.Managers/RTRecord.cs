using UnityEngine;

namespace Lens.Framework.Managers;

public sealed class RTRecord
{
	public RenderTexture rt;

	public string owner;

	public ERTTier tier;

	public bool isTemp;

	public bool pending;

	public string pendingOwner;

	public int width;

	public int height;

	public int depth;

	public RenderTextureFormat format;

	public long bytes;

	public float acquireTime;

	public bool Matches(RenderTexture other)
	{
		if ((object)rt != other)
		{
			if (rt != null && other != null)
			{
				return rt.GetInstanceID() == other.GetInstanceID();
			}
			return false;
		}
		return true;
	}
}

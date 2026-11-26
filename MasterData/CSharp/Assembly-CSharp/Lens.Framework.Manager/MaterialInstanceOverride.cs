using UnityEngine;

namespace Lens.Framework.Manager;

internal class MaterialInstanceOverride
{
	private int m_useCount;

	public readonly Material instance;

	public MaterialInstanceOverride(Material instance)
	{
		this.instance = instance;
		m_useCount = 1;
	}

	public Material Get()
	{
		m_useCount++;
		return instance;
	}

	public bool Release()
	{
		return --m_useCount == 0;
	}
}

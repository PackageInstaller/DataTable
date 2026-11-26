using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public abstract class AssetItem : IDisposable
{
	[SerializeField]
	protected string m_Name;

	protected UnityEngine.Object m_Item;

	public string addressablePath;

	[SerializeField]
	protected string m_Guid;

	public abstract UnityEngine.Object GetItem();

	public AssetItem()
	{
	}

	public AssetItem(string name, UnityEngine.Object asset)
	{
		m_Name = name;
		UpdateItem(asset);
	}

	public virtual void UpdateItem(UnityEngine.Object asset)
	{
	}

	public virtual void Dispose()
	{
	}
}

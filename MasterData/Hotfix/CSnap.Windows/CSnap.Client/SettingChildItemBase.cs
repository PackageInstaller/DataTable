using UnityEngine;

namespace CSnap.Client;

public abstract class SettingChildItemBase : MonoBehaviour
{
	public virtual void Reset()
	{
	}

	public virtual void Init(int index, SettingChildItemData childItemData, GameObject window)
	{
	}
}

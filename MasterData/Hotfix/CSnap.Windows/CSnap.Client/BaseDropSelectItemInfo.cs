using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class BaseDropSelectItemInfo : MonoBehaviour
{
	public virtual EDropItemTypeEnum GetDropItemType()
	{
		return EDropItemTypeEnum.None;
	}

	public virtual void Clear()
	{
	}
}

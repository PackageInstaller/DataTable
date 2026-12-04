using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class CompositeOrganChildDropEditData
{
	[Header("子物体编号，不可重复")]
	public int ChildIndex;

	[Header("跟随机关一起创建")]
	public bool SpawnWithOrgan = true;

	[Header("跟随机关一起销毁")]
	public bool DestroyWithOrgan = true;

	public Transform ChildRoot;
}

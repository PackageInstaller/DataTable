using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

[RequireComponent(typeof(SkinnedMeshMerger))]
public class SkinnedMeshMergerLOD : MonoBehaviour
{
	[Serializable]
	public class Item
	{
		[Tooltip("子节点路径")]
		public string nodePath;

		[Tooltip("mesh 资源路径（如 \"Effect/Buff_xxx_lod0\"）")]
		public string meshPath;

		[Tooltip("此 mesh 属于哪个 LOD 等级（0/1/5(lodm0)），只有当前 LOD 匹配时才显示")]
		public int lodLevel;

		[HideInInspector]
		public MeshRenderer renderer;

		[HideInInspector]
		public MeshFilter filter;

		public Item()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public List<Item> items = new List<Item>();

	private LODCustomGroup DMOAMHAILMD;

	private int ADNFFCHHGFE = -1;

	private void Start()
	{
		Transform parent = base.transform.parent;
		if (parent != null)
		{
			DMOAMHAILMD = parent.GetComponent<LODCustomGroup>();
		}
		foreach (Item item in items)
		{
			if (!string.IsNullOrEmpty(item.nodePath))
			{
				Transform transform = base.transform.Find(item.nodePath);
				if (!(transform == null))
				{
					item.renderer = transform.GetComponent<MeshRenderer>();
					item.filter = transform.GetComponent<MeshFilter>();
				}
			}
		}
	}

	private void Update()
	{
		if (DMOAMHAILMD == null)
		{
			return;
		}
		int num = DMOAMHAILMD.FMCPIGLPNFB();
		if (num == ADNFFCHHGFE)
		{
			return;
		}
		ADNFFCHHGFE = num;
		foreach (Item item in items)
		{
			if (!(item.filter == null) && !(item.renderer == null))
			{
				bool flag = item.lodLevel == num;
				item.renderer.enabled = flag;
				if (flag && item.filter.sharedMesh == null && !string.IsNullOrEmpty(item.meshPath))
				{
					item.filter.sharedMesh = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Mesh>(item.meshPath);
				}
			}
		}
	}
}

using System.Collections.Generic;
using UnityEngine;

public class ScrollListChild : MonoBehaviour, NAAEKJCOIAI
{
	private List<Transform> MLBLLENNOIB = new List<Transform>();

	private List<Transform> PNIGHEFFAMC = new List<Transform>();

	public bool usePool = true;

	[Tooltip("快速查找用")]
	public Transform childItem;

	public GameObject BJPHPFFLPPA
	{
		get
		{
			if (!(childItem != null))
			{
				return null;
			}
			return childItem.gameObject;
		}
	}

	public Transform JBJILGPFMHJ(Transform NMMILDIJDLE = null)
	{
		if (!usePool)
		{
			return GHHMGPGKEBD(NMMILDIJDLE);
		}
		Transform transform = null;
		if (MLBLLENNOIB.Count > 0)
		{
			transform = MLBLLENNOIB.get_Item(0);
			transform.SetParent((NMMILDIJDLE == null) ? base.transform : NMMILDIJDLE);
			transform.SetAsLastSibling();
			MLBLLENNOIB.RemoveAt(0);
		}
		else
		{
			transform = GHHMGPGKEBD(NMMILDIJDLE);
		}
		transform.KJKHOEOBEPE(JLDANEKNAAH: true);
		PNIGHEFFAMC.Add(transform);
		return transform;
	}

	public void BPKMAGBMFEB(Transform IIFNEBFEMAN)
	{
		if (PNIGHEFFAMC.Contains(IIFNEBFEMAN))
		{
			PNIGHEFFAMC.Remove(IIFNEBFEMAN);
			MLBLLENNOIB.Add(IIFNEBFEMAN);
			IIFNEBFEMAN.KJKHOEOBEPE(JLDANEKNAAH: false);
			IIFNEBFEMAN.SetAsLastSibling();
		}
	}

	public void GCOIBHGFMOC()
	{
		PNIJEOPHBEE();
		if (MLBLLENNOIB == null || MLBLLENNOIB.Count <= 0)
		{
			if (transform.childCount <= 0)
			{
				return;
			}
			List<Transform> list = null;
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				if (child.name.Contains(childItem.name))
				{
					if (list == null)
					{
						list = new List<Transform>();
					}
					list.Add(child);
				}
			}
			if (list != null)
			{
				for (int j = 0; j < list.Count; j++)
				{
					Object.Destroy(list.get_Item(j).gameObject);
				}
			}
			return;
		}
		for (int num = MLBLLENNOIB.Count - 1; num >= 0; num--)
		{
			if ((bool)MLBLLENNOIB.get_Item(num))
			{
				MLBLLENNOIB.get_Item(num).parent = null;
				MLBLLENNOIB.get_Item(num).KJKHOEOBEPE(JLDANEKNAAH: false);
				Object.Destroy(MLBLLENNOIB.get_Item(num).gameObject);
			}
		}
		MLBLLENNOIB.Clear();
	}

	public void HPHCNHJIOMP(Transform IIFNEBFEMAN)
	{
		if (PNIGHEFFAMC.Contains(IIFNEBFEMAN))
		{
			PNIGHEFFAMC.Remove(IIFNEBFEMAN);
			MLBLLENNOIB.Add(IIFNEBFEMAN);
			IIFNEBFEMAN.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public Transform DADLGCOOECC(Transform NMMILDIJDLE = null)
	{
		Transform transform = null;
		if (MLBLLENNOIB.Count > 0)
		{
			Transform transform2 = ((NMMILDIJDLE == null) ? base.transform : NMMILDIJDLE);
			int childCount = transform2.childCount;
			for (int i = 0; i < childCount; i++)
			{
				Transform child = transform2.GetChild(i);
				if (!child.gameObject.activeSelf)
				{
					transform = child;
					MLBLLENNOIB.Remove(transform);
					break;
				}
			}
			if (transform == null && MLBLLENNOIB.Count > 0)
			{
				transform = MLBLLENNOIB.get_Item(0);
				MLBLLENNOIB.RemoveAt(0);
				transform.SetParent(transform2);
			}
		}
		else
		{
			transform = GHHMGPGKEBD(NMMILDIJDLE);
		}
		transform.KJKHOEOBEPE(JLDANEKNAAH: true);
		PNIGHEFFAMC.Add(transform);
		return transform;
	}

	public void PNIJEOPHBEE()
	{
		foreach (Transform item in PNIGHEFFAMC)
		{
			MLBLLENNOIB.Add(item);
			item.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		PNIGHEFFAMC.Clear();
	}

	public Transform GHHMGPGKEBD(Transform NMMILDIJDLE = null)
	{
		if (childItem == null)
		{
			return null;
		}
		return Object.Instantiate(childItem, (NMMILDIJDLE == null) ? transform : NMMILDIJDLE);
	}

	public List<Transform> PGCCFJPCIPJ()
	{
		return PNIGHEFFAMC;
	}

	private void Awake()
	{
	}

	public RectTransform AGKMMNILDEP()
	{
		if (childItem == null)
		{
			return null;
		}
		return Object.Instantiate(childItem, transform) as RectTransform;
	}
}

using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public class SkinnedMeshMerger : MonoBehaviour
{
	private List<SkinnedMeshRenderer> NLMHAEOBOFN;

	private bool MNLHOAOHGCK;

	private Transform LKKACBFDJPK;

	private LODCustomGroup MJJHHHAMIGO;

	private Dictionary<SkinnedMeshRenderer, Transform> IJFJIHFOIEK;

	private Dictionary<SkinnedMeshRenderer, Transform[]> GKOEIEDDMOH;

	private Transform IDEENAPNODE;

	public bool HideMesh = true;

	public void LMJEEKKJPBE()
	{
		KOKFMKBDBNI();
		ENLBOFHCEDO();
	}

	public void OnDisable()
	{
		Reset();
	}

	public void OnEnable()
	{
		if (IDEENAPNODE == null)
		{
			IDEENAPNODE = transform.Find("root");
		}
		if (IDEENAPNODE != null)
		{
			IDEENAPNODE.name = "root_merger";
		}
		ENLBOFHCEDO();
	}

	public void ENLBOFHCEDO()
	{
		LKKACBFDJPK = LKKACBFDJPK ?? base.transform.parent;
		if (LKKACBFDJPK == null)
		{
			return;
		}
		if (IDEENAPNODE != null)
		{
			IDEENAPNODE.name = "root";
		}
		if (MNLHOAOHGCK)
		{
			List<SkinnedMeshRenderer> list = global::CBJBMMNFNCJ<List<SkinnedMeshRenderer>>.BPNNBLKPKGL();
			foreach (SkinnedMeshRenderer item in NLMHAEOBOFN)
			{
				if (item != null)
				{
					if (item.sharedMesh == null)
					{
						MNLHOAOHGCK = false;
					}
				}
				else
				{
					list.Add(item);
				}
			}
			foreach (SkinnedMeshRenderer item2 in list)
			{
				NLMHAEOBOFN.Remove(item2);
			}
			if (!MNLHOAOHGCK)
			{
				NLMHAEOBOFN = null;
			}
		}
		if (!MNLHOAOHGCK)
		{
			IJFJIHFOIEK = new Dictionary<SkinnedMeshRenderer, Transform>();
			GKOEIEDDMOH = new Dictionary<SkinnedMeshRenderer, Transform[]>();
			List<SkinnedMeshRenderer> list2 = new List<SkinnedMeshRenderer>();
			for (int i = 0; i < base.transform.childCount; i++)
			{
				Transform child = base.transform.GetChild(i);
				SkinnedMeshRenderer component = child.GetComponent<SkinnedMeshRenderer>();
				if (!(component != null))
				{
					continue;
				}
				Match match = Regex.Match(child.name, "(\\w*_lod[0-1](?:_Fight)?)");
				_ = match.Success;
				string value = match.Groups.get_Item(0).Value;
				Transform transform = LKKACBFDJPK.Find(value);
				if (transform == null)
				{
					transform = LKKACBFDJPK.Find(child.name);
				}
				else
				{
					SkinnedMeshRenderer component2 = transform.GetComponent<SkinnedMeshRenderer>();
					bool flag = !transform.gameObject.activeSelf;
					if ((component2 == null || component2.sharedMesh == null) & flag)
					{
						string text = Regex.Replace(child.name, "_lod[0-1]", "");
						Transform transform2 = LKKACBFDJPK.Find(text + "/" + value);
						if (transform2 != null)
						{
							transform = transform2;
						}
					}
				}
				if (transform != null)
				{
					SkinnedMeshRenderer component3 = transform.GetComponent<SkinnedMeshRenderer>();
					if (component3 != null)
					{
						component.sharedMesh = component3.sharedMesh;
						list2.Add(component);
					}
				}
			}
			foreach (SkinnedMeshRenderer item3 in list2)
			{
				if (!(item3.sharedMesh == null))
				{
					Transform[] bones = item3.bones;
					Transform[] array = new Transform[bones.Length];
					for (int j = 0; j < bones.Length; j++)
					{
						array[j] = MMJCJHGDHGJ.BIOGPANOLBM(LKKACBFDJPK, base.transform, bones[j]);
					}
					if (item3.rootBone != null && item3.rootBone.IsChildOf(base.transform))
					{
						IJFJIHFOIEK.set_Item(item3, item3.rootBone);
						GKOEIEDDMOH.set_Item(item3, item3.bones);
						item3.rootBone = MMJCJHGDHGJ.BIOGPANOLBM(LKKACBFDJPK, base.transform, item3.rootBone);
						item3.bones = array;
					}
				}
			}
			NLMHAEOBOFN = list2;
			MNLHOAOHGCK = NLMHAEOBOFN != null;
		}
		MJJHHHAMIGO = LKKACBFDJPK.GetComponent<LODCustomGroup>();
		if (MJJHHHAMIGO != null && HideMesh)
		{
			MJJHHHAMIGO.FPFPMMGJCFD(OBIMIJEHMMO: true);
		}
		if (IDEENAPNODE != null)
		{
			IDEENAPNODE.name = "root_merger";
		}
		Animator component4 = LKKACBFDJPK.GetComponent<Animator>();
		if (component4 != null)
		{
			CIFHPLOINLI.LMJEEKKJPBE(component4);
		}
	}

	public void Reset()
	{
		if (MJJHHHAMIGO != null && HideMesh)
		{
			MJJHHHAMIGO.FPFPMMGJCFD(OBIMIJEHMMO: false);
		}
	}

	public void KOKFMKBDBNI()
	{
		if (!MNLHOAOHGCK)
		{
			return;
		}
		if (NLMHAEOBOFN != null && IJFJIHFOIEK != null && GKOEIEDDMOH != null)
		{
			foreach (SkinnedMeshRenderer item in NLMHAEOBOFN)
			{
				if (IJFJIHFOIEK.TryGetValue(item, out var value))
				{
					item.rootBone = value;
				}
				if (GKOEIEDDMOH.TryGetValue(item, out var value2))
				{
					item.bones = value2;
				}
			}
		}
		MNLHOAOHGCK = false;
	}
}

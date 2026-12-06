using System.Collections.Generic;
using System.Text.RegularExpressions;
using LogEngine;
using UnityEngine;

public class TrailShadowMeshMerger : MonoBehaviour, LMDJLIKFEAJ
{
	private bool MNLHOAOHGCK;

	private Transform KEMGAGMGNII;

	private Dictionary<Transform, Transform> AHEOBCKGKEG;

	[SerializeField]
	private Vector3 m_Offset;

	public void ENLBOFHCEDO()
	{
		if (KEMGAGMGNII == null)
		{
			LoggerHelper.Error("[ShadowMeshMerger] " + gameObject.name + "需要挂在角色prefab下。");
		}
		else
		{
			if (MNLHOAOHGCK)
			{
				return;
			}
			AHEOBCKGKEG = new Dictionary<Transform, Transform>();
			List<SkinnedMeshRenderer> list = new List<SkinnedMeshRenderer>();
			for (int i = 0; i < base.transform.GetChild(0).childCount; i++)
			{
				Transform child = base.transform.GetChild(0).GetChild(i);
				SkinnedMeshRenderer component = child.GetComponent<SkinnedMeshRenderer>();
				if (component != null)
				{
					Match match = Regex.Match(child.name, "(\\w*_lod[0-1])");
					_ = match.Success;
					string value = match.Groups.get_Item(0).Value;
					Transform transform = KEMGAGMGNII.Find(value);
					if (transform != null && transform.GetComponent<SkinnedMeshRenderer>() != null)
					{
						list.Add(component);
					}
				}
			}
			foreach (SkinnedMeshRenderer item in list)
			{
				if (item.sharedMesh == null)
				{
					continue;
				}
				Transform[] componentsInChildren = item.rootBone.GetComponentsInChildren<Transform>();
				Transform[] array = new Transform[componentsInChildren.Length];
				for (int j = 0; j < array.Length; j++)
				{
					array[j] = MMJCJHGDHGJ.BIOGPANOLBM(KEMGAGMGNII, base.transform.GetChild(0), componentsInChildren[j], LHKPMLBIDDC: false);
				}
				if (!(item.rootBone != null) || !item.rootBone.IsChildOf(base.transform))
				{
					continue;
				}
				Transform value2 = MMJCJHGDHGJ.BIOGPANOLBM(KEMGAGMGNII, base.transform.GetChild(0), item.rootBone, LHKPMLBIDDC: false);
				AHEOBCKGKEG.set_Item(item.rootBone, value2);
				for (int k = 0; k < array.Length; k++)
				{
					if (componentsInChildren[k] != null && array[k] != null)
					{
						AHEOBCKGKEG.set_Item(componentsInChildren[k], array[k]);
					}
				}
			}
			MNLHOAOHGCK = true;
		}
	}

	private void LateUpdate()
	{
		if (KEMGAGMGNII == null || AHEOBCKGKEG == null)
		{
			return;
		}
		foreach (KeyValuePair<Transform, Transform> item in AHEOBCKGKEG)
		{
			if (!(item.Key == null) && !(item.Value == null))
			{
				Vector3 vector = KEMGAGMGNII.TransformDirection(m_Offset);
				item.Key.position = item.Value.position + vector;
				item.Key.rotation = item.Value.rotation;
				item.Key.localScale = item.Value.localScale;
			}
		}
	}

	public void AJDJGIBPJBJ(Vector3 MKEMAJFGGCH, GameObject FJLDHJOMDCO)
	{
		m_Offset = MKEMAJFGGCH;
		if (FJLDHJOMDCO != null)
		{
			KEMGAGMGNII = FJLDHJOMDCO.transform;
		}
		ENLBOFHCEDO();
	}

	public void LMJEEKKJPBE()
	{
		MNLHOAOHGCK = false;
		ENLBOFHCEDO();
	}

	public TrailShadowMeshMerger()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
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

using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshResBase))]
public class LinkRelationMeshLoad : MonoBehaviour
{
	[Serializable]
	public class LinkRelationItem
	{
		[NonSerialized]
		public LinkRelationMeshLoad Parent;

		public Transform Transform;

		public Transform LinkPrimitiveTransform;

		public string TransformPath;

		public string LinkPrimitivePath;

		public void OAOFLECLCEA(Transform IIHMKDNGOAA)
		{
			if (LinkPrimitiveTransform != null)
			{
				LinkRelationMeshLoad componentInParent = LinkPrimitiveTransform.GetComponentInParent<LinkRelationMeshLoad>();
				LinkPrimitivePath = MMJCJHGDHGJ.EAHJEPCJOJJ(componentInParent.transform, LinkPrimitiveTransform);
			}
			else
			{
				LinkPrimitivePath = string.Empty;
			}
		}

		public void ILAKABMFPHP()
		{
			if (Transform != null)
			{
				LinkRelationMeshLoad componentInParent = Transform.GetComponentInParent<LinkRelationMeshLoad>();
				TransformPath = MMJCJHGDHGJ.EAHJEPCJOJJ(componentInParent.transform, Transform);
			}
			else
			{
				TransformPath = string.Empty;
			}
		}

		public bool GFGDGHNJMFD()
		{
			if (Parent != null)
			{
				return Parent.ShowPath;
			}
			return false;
		}

		public LinkRelationItem()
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

	public bool ShowPath;

	public List<LinkRelationItem> LinkRelationList = new List<LinkRelationItem>();

	private void OnValidate()
	{
		foreach (LinkRelationItem linkRelation in LinkRelationList)
		{
			linkRelation.Parent = this;
		}
	}
}

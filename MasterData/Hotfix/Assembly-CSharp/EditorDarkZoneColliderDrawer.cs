using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

[KLHOELNDKEP]
public class EditorDarkZoneColliderDrawer : MonoBehaviour
{
	[SerializeField]
	[KLHOELNDKEP]
	private bool m_IgnoreHeight;

	[CompilerGenerated]
	private bool DHEODBMEOKD__BackingField;

	[KLHOELNDKEP]
	private List<BoxCollider> HELKEHNKPEI;

	[KLHOELNDKEP]
	public bool GHBBPPICJHA
	{
		[CompilerGenerated]
		get
		{
			return DHEODBMEOKD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DHEODBMEOKD__BackingField = value;
		}
	}

	public EditorDarkZoneColliderDrawer()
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

	[KLHOELNDKEP]
	public void BAPIENIKIOA(Transform NHFMCHKINND)
	{
		HELKEHNKPEI = NHFMCHKINND.GetComponentsInChildren<BoxCollider>().ToList();
	}

	[KLHOELNDKEP]
	public void HLIOCLCPLEF(bool KGLHBNLBMMA)
	{
		GHBBPPICJHA = KGLHBNLBMMA;
	}

	[KLHOELNDKEP]
	private void BICDKGKHDHP()
	{
		foreach (BoxCollider item in HELKEHNKPEI)
		{
			Transform transform = item.transform;
			Vector3 center = item.center;
			Vector3 size = item.size;
			if (m_IgnoreHeight)
			{
				center.y = 0f;
				size.y = 0f;
			}
			Gizmos.color = Color.green;
			Gizmos.matrix = transform.localToWorldMatrix;
			Gizmos.DrawWireCube(center, size);
			Gizmos.matrix = Matrix4x4.identity;
		}
	}

	[KLHOELNDKEP]
	private void OnDrawGizmos()
	{
		if (GHBBPPICJHA)
		{
			BICDKGKHDHP();
		}
	}

	[KLHOELNDKEP]
	public void NHKDLDFJLJA(bool GGBCDJMLEDB)
	{
		m_IgnoreHeight = GGBCDJMLEDB;
	}
}

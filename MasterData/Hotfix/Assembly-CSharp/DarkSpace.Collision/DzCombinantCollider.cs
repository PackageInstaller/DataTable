using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

namespace DarkSpace.Collision;

public class DzCombinantCollider : GF2MonoBaseComp, KLDJJBGBKKG
{
	[Serializable]
	public class ShapeGroup
	{
		public HEGJOKCDKNK flags;

		public List<SubCollider> colliders;

		public Color color = new Color(0f, 1f, 1f, 0.5f);

		[NonSerialized]
		private Mesh _mesh;

		private void ELBIEBKNEJL()
		{
		}

		internal void JHJOGOGDJPN(Transform PPJGFEAOAKE)
		{
		}

		public Vector3 JDJFCHFNBHN()
		{
			Vector3 zero = Vector3.zero;
			for (int i = 0; i < colliders.Count; i++)
			{
				zero += colliders.get_Item(i).center;
			}
			return zero / colliders.Count;
		}
	}

	private Collider[] AIKLPMAKKKF;

	public List<ShapeGroup> colliderGroup;

	private DBHPNIOBBHP.EMDLEKHMEEH[] KHLHPLBANHB;

	private HashSet<int>[] DPHKIJKNJMH;

	private int[] DJIDLCGGJNP;

	private bool GGPCNLGBNII;

	private Vector3[] PLKCKJHPOLM;

	private Vector3 KCHHIPIJCKM;

	private DBHPNIOBBHP NMGCEOBLEML;

	private GameObject PMHADOJPAAN
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (long)/*Error near IL_0003: Stack underflow*/;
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

	private int OICOBCKEKGJ
	{
		get
		{
			//IL_0003: Invalid comparison between Unknown and F8
			//IL_0008: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)/*Error near IL_0005: Stack underflow*/ <= ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0009: Stack underflow*/ > (int)(ushort)/*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6;
			/*Error: End of method reached without returning.*/;
		}
	}

	private string LGEDNMGDDLN
	{
		get
		{
			//IL_0003: Invalid comparison between Unknown and F8
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)/*Error near IL_0005: Stack underflow*/ <= ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Unknown opcode: 0xC8*/;
		}
	}

	public void LPGHBBNLIFA()
	{
		if (Singleton<DMAIBPDOCDD>.Instance == null)
		{
			return;
		}
		NMGCEOBLEML = DMAIBPDOCDD.MCCLJPPNAAN;
		if (NMGCEOBLEML == null)
		{
			return;
		}
		KCHHIPIJCKM = transform.position;
		KHLHPLBANHB = new DBHPNIOBBHP.EMDLEKHMEEH[colliderGroup.Count];
		PLKCKJHPOLM = new Vector3[colliderGroup.Count];
		DPHKIJKNJMH = new HashSet<int>[colliderGroup.Count];
		DJIDLCGGJNP = new int[colliderGroup.Count];
		for (int i = 0; i < colliderGroup.Count; i++)
		{
			DBHPNIOBBHP.EMDLEKHMEEH eMDLEKHMEEH = new DBHPNIOBBHP.EMDLEKHMEEH();
			eMDLEKHMEEH.AGFOOEIJDHF = this;
			eMDLEKHMEEH.HCPEGCJLEOB = new DBHPNIOBBHP.IBBABBMMAEF[colliderGroup.get_Item(i).colliders.Count];
			PLKCKJHPOLM[i] = colliderGroup.get_Item(i).JDJFCHFNBHN();
			for (int j = 0; j < eMDLEKHMEEH.HCPEGCJLEOB.Length; j++)
			{
				eMDLEKHMEEH.HCPEGCJLEOB[j] = default;
				eMDLEKHMEEH.HCPEGCJLEOB[j].PAPJDGEPNMB = (NDJIBPPAONH)colliderGroup.get_Item(i).colliders.get_Item(j).type;
				eMDLEKHMEEH.HCPEGCJLEOB[j].OEKBDIEELED = colliderGroup.get_Item(i).colliders.get_Item(j).center - PLKCKJHPOLM[i];
				eMDLEKHMEEH.HCPEGCJLEOB[j].MICLJJNHJEA = colliderGroup.get_Item(i).colliders.get_Item(j).size;
			}
			eMDLEKHMEEH.OPADFCOKLIM = transform.TransformPoint(PLKCKJHPOLM[i]);
			eMDLEKHMEEH.LLKOLAIIBDB = transform.rotation;
			KHLHPLBANHB[i] = eMDLEKHMEEH;
			DPHKIJKNJMH[i] = new HashSet<int>();
			foreach (int value in Enum.GetValues(typeof(HEGJOKCDKNK)))
			{
				if (((uint)colliderGroup.get_Item(i).flags & (uint)value) != 0)
				{
					DPHKIJKNJMH[i].Add(value);
				}
			}
			DJIDLCGGJNP[i] = NMGCEOBLEML.HAPGGBKAPNI(eMDLEKHMEEH);
		}
		GGPCNLGBNII = true;
	}

	private void OnDestroy()
	{
		FKBEHNIDJED();
	}

	private void OOPEPLNOFLE()
	{
	}

	private void OnDisable()
	{
		FGMAJDDKGFJ();
	}

	private void Awake()
	{
		AIKLPMAKKKF = GetComponents<Collider>();
	}

	private void OnEnable()
	{
		OENCDFIBGFH();
	}

	public void LEEIIKDOIKD()
	{
	}

	public void EDCEFBKDCEF(bool NMBFAHLNFFF)
	{
		if (AIKLPMAKKKF != null)
		{
			for (int i = 0; i < AIKLPMAKKKF.Length; i++)
			{
				AIKLPMAKKKF[i].enabled = NMBFAHLNFFF;
			}
		}
	}

	private void OnDrawGizmos()
	{
	}

	public void FGMAJDDKGFJ()
	{
		if (GGPCNLGBNII)
		{
			for (int i = 0; i < DPHKIJKNJMH.Length; i++)
			{
				NMGCEOBLEML?.GGNIPKNAHKJ(DJIDLCGGJNP[i], DPHKIJKNJMH[i]);
			}
		}
	}

	public void OENCDFIBGFH()
	{
		if (!GGPCNLGBNII)
		{
			LPGHBBNLIFA();
		}
		if (GGPCNLGBNII)
		{
			for (int i = 0; i < DPHKIJKNJMH.Length; i++)
			{
				NMGCEOBLEML?.CHEOANDAGAM(DJIDLCGGJNP[i], DPHKIJKNJMH[i]);
			}
		}
	}

	private void Update()
	{
		if (KCHHIPIJCKM != transform.position && KHLHPLBANHB != null)
		{
			KCHHIPIJCKM = transform.position;
			for (int i = 0; i < KHLHPLBANHB.Length; i++)
			{
				KHLHPLBANHB[i].OPADFCOKLIM = transform.TransformPoint(PLKCKJHPOLM[i]);
				KHLHPLBANHB[i].ANAAMHBIMOI = true;
			}
		}
	}

	public void FKBEHNIDJED()
	{
		if (!GGPCNLGBNII)
		{
			return;
		}
		if (KHLHPLBANHB != null && NMGCEOBLEML != null)
		{
			for (int i = 0; i < KHLHPLBANHB.Length; i++)
			{
				NMGCEOBLEML.FIBAAEDGHFC(DJIDLCGGJNP[i]);
			}
		}
		KHLHPLBANHB = null;
		DJIDLCGGJNP = null;
		DPHKIJKNJMH = null;
	}

	public DzCombinantCollider()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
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

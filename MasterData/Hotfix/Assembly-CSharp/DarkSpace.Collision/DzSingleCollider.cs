using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

namespace DarkSpace.Collision;

public class DzSingleCollider : GF2MonoBaseComp, KLDJJBGBKKG
{
	private Collider MJMFMLOFJAB;

	public HEGJOKCDKNK flags;

	public SubCollider collider;

	private DBHPNIOBBHP.EMDLEKHMEEH KHLHPLBANHB;

	private HashSet<int> DPHKIJKNJMH;

	public Color color = new Color(0f, 1f, 1f, 0.5f);

	[NonSerialized]
	private Mesh GFODHDLNLKL;

	private int DJIDLCGGJNP;

	private bool GGPCNLGBNII;

	private Vector3 PLKCKJHPOLM;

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

	private void OOPEPLNOFLE()
	{
	}

	private void KHCOCHEOCMF()
	{
	}

	public void FKBEHNIDJED()
	{
		if (GGPCNLGBNII)
		{
			if (KHLHPLBANHB != null && NMGCEOBLEML != null)
			{
				NMGCEOBLEML.FIBAAEDGHFC(DJIDLCGGJNP);
			}
			KHLHPLBANHB = null;
			DJIDLCGGJNP = -1;
			DPHKIJKNJMH = null;
		}
	}

	private void ELBIEBKNEJL()
	{
	}

	public void EDCEFBKDCEF(bool NMBFAHLNFFF)
	{
		if (!(MJMFMLOFJAB == null))
		{
			MJMFMLOFJAB.enabled = NMBFAHLNFFF;
		}
	}

	private void OnEnable()
	{
		EMKMFAJKOLE();
	}

	public void EMKMFAJKOLE()
	{
		if (!GGPCNLGBNII)
		{
			LPGHBBNLIFA();
		}
		if (GGPCNLGBNII)
		{
			NMGCEOBLEML?.CHEOANDAGAM(DJIDLCGGJNP, DPHKIJKNJMH);
		}
	}

	private void Awake()
	{
		MJMFMLOFJAB = GetComponent<Collider>();
	}

	private void OnDisable()
	{
		CDFDIAIALOJ();
	}

	private void Update()
	{
		if (KCHHIPIJCKM != transform.position && KHLHPLBANHB != null)
		{
			KCHHIPIJCKM = transform.position;
			KHLHPLBANHB.OPADFCOKLIM = transform.TransformPoint(PLKCKJHPOLM);
			KHLHPLBANHB.ANAAMHBIMOI = true;
		}
	}

	private void OnDestroy()
	{
		FKBEHNIDJED();
	}

	public void LEEIIKDOIKD()
	{
	}

	public void CDFDIAIALOJ()
	{
		if (GGPCNLGBNII)
		{
			NMGCEOBLEML?.GGNIPKNAHKJ(DJIDLCGGJNP, DPHKIJKNJMH);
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
		KHLHPLBANHB = new DBHPNIOBBHP.EMDLEKHMEEH();
		DBHPNIOBBHP.IBBABBMMAEF iBBABBMMAEF = new DBHPNIOBBHP.IBBABBMMAEF
		{
			PAPJDGEPNMB = (NDJIBPPAONH)collider.type,
			OEKBDIEELED = Vector3.zero,
			MICLJJNHJEA = collider.size
		};
		KHLHPLBANHB.AGFOOEIJDHF = this;
		KHLHPLBANHB.HCPEGCJLEOB = new DBHPNIOBBHP.IBBABBMMAEF[1] { iBBABBMMAEF };
		KHLHPLBANHB.OPADFCOKLIM = transform.TransformPoint(collider.center);
		KHLHPLBANHB.LLKOLAIIBDB = transform.rotation;
		DPHKIJKNJMH = new HashSet<int>();
		foreach (int value in Enum.GetValues(typeof(HEGJOKCDKNK)))
		{
			if (((uint)flags & (uint)value) != 0)
			{
				DPHKIJKNJMH.Add(value);
			}
		}
		DJIDLCGGJNP = NMGCEOBLEML.HAPGGBKAPNI(KHLHPLBANHB);
		GGPCNLGBNII = true;
	}

	private void OnDrawGizmos()
	{
	}
}

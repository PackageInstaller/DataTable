using System.Runtime.CompilerServices;
using UnityEngine;

public abstract class AEMIODFJKKJ
{
	[CompilerGenerated]
	private long IMGDBPFDCLO__BackingField;

	[CompilerGenerated]
	private KLFLCLAAAAC HEBEGCCEMME__BackingField;

	[CompilerGenerated]
	private Collider[] AIAHEFLPDGE__BackingField;

	private bool CDFDFDFJHHD;

	protected Transform CGALHNDBCOK;

	protected GameObject FNBPEMFDKOM;

	public Object JLJJLHALGAD => FNBPEMFDKOM;

	public long GPNEDNDNELJ
	{
		[CompilerGenerated]
		get
		{
			return IMGDBPFDCLO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IMGDBPFDCLO__BackingField = value;
		}
	}

	public bool NKKFNNPACGH
	{
		get
		{
			if (FNBPEMFDKOM != null)
			{
				return FNBPEMFDKOM.activeInHierarchy;
			}
			return false;
		}
	}

	public KLFLCLAAAAC KLFLCLAAAAC
	{
		[CompilerGenerated]
		get
		{
			return HEBEGCCEMME__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HEBEGCCEMME__BackingField = value;
		}
	}

	public string MOLMKCBPIAH
	{
		get
		{
			if (!(FNBPEMFDKOM == null))
			{
				return FNBPEMFDKOM.name;
			}
			return string.Empty;
		}
		set
		{
			if (FNBPEMFDKOM != null)
			{
				FNBPEMFDKOM.name = value;
			}
		}
	}

	public Collider[] HCGOICAFHMJ
	{
		[CompilerGenerated]
		get
		{
			return AIAHEFLPDGE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AIAHEFLPDGE__BackingField = value;
		}
	}

	public int MOOIAKONNFG
	{
		get
		{
			if (!(FNBPEMFDKOM != null))
			{
				return 0;
			}
			return FNBPEMFDKOM.layer;
		}
	}

	public Quaternion MBBACMGANGM
	{
		get
		{
			if (!(CGALHNDBCOK != null))
			{
				return Quaternion.identity;
			}
			return CGALHNDBCOK.rotation;
		}
		set
		{
			if (CGALHNDBCOK != null)
			{
				CGALHNDBCOK.rotation = value;
			}
		}
	}

	public Vector3 MCPKBJGHOOL
	{
		get
		{
			if (!(CGALHNDBCOK != null))
			{
				return Vector3.one;
			}
			return CGALHNDBCOK.localScale;
		}
	}

	public virtual Vector3 BMPKMJAHGJB
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 3;
			/*Error near IL_0008: Unknown opcode: 0xC1*/;
		}
		set
		{
			if (CGALHNDBCOK != null)
			{
				CGALHNDBCOK.position = value;
			}
		}
	}

	public virtual Vector3 KEDKDBNFCJF
	{
		get
		{
			if (!(CGALHNDBCOK != null))
			{
				return Vector3.forward;
			}
			return CGALHNDBCOK.forward;
		}
		set
		{
			if (CGALHNDBCOK != null)
			{
				CGALHNDBCOK.forward = value;
			}
		}
	}

	public Transform IJEFOGPHPEI
	{
		get
		{
			if (!(CGALHNDBCOK != null))
			{
				return null;
			}
			return CGALHNDBCOK.parent;
		}
	}

	public bool CLMHKIKNFKA
	{
		get
		{
			if (FNBPEMFDKOM != null)
			{
				return FNBPEMFDKOM.activeSelf;
			}
			return false;
		}
	}

	public void LNILLCFJMOJ(Transform PPJGFEAOAKE, bool DEOFNMNBAKN = true)
	{
		if (CGALHNDBCOK != null)
		{
			PPJGFEAOAKE.SetParent(CGALHNDBCOK, DEOFNMNBAKN);
		}
	}

	public T KDKIIMDDIBM<T>() where T : Component
	{
		if (FNBPEMFDKOM != null)
		{
			T val = FNBPEMFDKOM.GetComponent<T>();
			if (val == null)
			{
				val = FNBPEMFDKOM.AddComponent<T>();
			}
			return val;
		}
		return null;
	}

	public virtual void GCOIBHGFMOC(bool MNNGPDJEIKF = true)
	{
		if (MNNGPDJEIKF && !CDFDFDFJHHD)
		{
			FNBPEMFDKOM.SetActive(value: false);
			FNBPEMFDKOM = null;
		}
	}

	public void EDGGOOJDABA(int MAFGBGEHLBJ)
	{
		if (CGALHNDBCOK != null)
		{
			CGALHNDBCOK.eulerAngles = new Vector3(0f, MAFGBGEHLBJ, 0f);
		}
	}

	public virtual void JFMPBAPKJHD(Transform IIHMKDNGOAA, bool MLMFBAEMDBM = false, bool DEOFNMNBAKN = true)
	{
	}

	public virtual void ACCGEHLMDBC()
	{
	}

	public virtual void AOJJHIILIGN(bool IMBDBDFDNLH)
	{
		if (HCGOICAFHMJ == null)
		{
			return;
		}
		Collider[] array = HCGOICAFHMJ;
		foreach (Collider collider in array)
		{
			if (collider != null)
			{
				collider.enabled = IMBDBDFDNLH;
			}
		}
	}

	public void IHFMOEOODKB(int JFDBEBMJNEE, int MAFGBGEHLBJ)
	{
		Transform child = CGALHNDBCOK.GetChild(JFDBEBMJNEE);
		if (child != null)
		{
			child.localEulerAngles = new Vector3(0f, MAFGBGEHLBJ, 0f);
		}
	}

	public virtual void LPGHBBNLIFA(KLFLCLAAAAC PAPJDGEPNMB, GameObject PJIBLJBPEAO, bool OBKPJFDACDL = true)
	{
		KLFLCLAAAAC = PAPJDGEPNMB;
		FNBPEMFDKOM = PJIBLJBPEAO;
		CDFDFDFJHHD = OBKPJFDACDL;
		if (PJIBLJBPEAO != null)
		{
			CGALHNDBCOK = PJIBLJBPEAO.transform;
			HCGOICAFHMJ = PJIBLJBPEAO.GetComponentsInChildren<Collider>();
		}
	}

	public AEMIODFJKKJ(long IHCHOJFOAAJ)
	{
		GPNEDNDNELJ = IHCHOJFOAAJ;
	}

	public void CDGBJPIFIIN(Transform PPJGFEAOAKE, bool DEOFNMNBAKN = true)
	{
		if (CGALHNDBCOK != null && PPJGFEAOAKE != null)
		{
			CGALHNDBCOK.SetParent(PPJGFEAOAKE, DEOFNMNBAKN);
		}
	}

	public virtual void Update()
	{
	}

	public void FPNPPHIPMGF(bool IMBDBDFDNLH)
	{
		if (FNBPEMFDKOM != null)
		{
			FNBPEMFDKOM.SetActive(IMBDBDFDNLH);
		}
	}

	public T GGIKAPJFCNL<T>() where T : Component
	{
		if (FNBPEMFDKOM != null)
		{
			T component = FNBPEMFDKOM.GetComponent<T>();
			if (component != null)
			{
				return component;
			}
			return FNBPEMFDKOM.AddComponent<T>();
		}
		return null;
	}

	public T[] DFGEHJCBKOF<T>(bool DEGIKJNDPNE = false) where T : Component
	{
		if (FNBPEMFDKOM != null)
		{
			return FNBPEMFDKOM.GetComponentsInChildren<T>(DEGIKJNDPNE);
		}
		return null;
	}

	public Transform FJLJHJKBIBM(string AHEIGFLMOBP)
	{
		if (CGALHNDBCOK != null)
		{
			return CGALHNDBCOK.Find(AHEIGFLMOBP);
		}
		return null;
	}

	public T EDKDAPFBELC<T>(bool DEGIKJNDPNE = false) where T : Component
	{
		if (FNBPEMFDKOM != null)
		{
			return FNBPEMFDKOM.GetComponentInChildren<T>(DEGIKJNDPNE);
		}
		return null;
	}

	public T HFDJAMHIMAA<T>() where T : Component
	{
		if (FNBPEMFDKOM != null)
		{
			return FNBPEMFDKOM.GetComponent<T>();
		}
		return null;
	}
}

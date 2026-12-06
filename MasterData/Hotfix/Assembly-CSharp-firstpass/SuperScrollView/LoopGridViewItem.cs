using System.Runtime.CompilerServices;
using UnityEngine;

namespace SuperScrollView;

public class LoopGridViewItem : MonoBehaviour
{
	public enum DNEDBAFKGHA
	{
		Active,
		Alpha
	}

	private int JFLHBHBBJJG = -1;

	private int FACEDMGOMKB = -1;

	private int MBADFIEFBJH = -1;

	private int FLONLLDHKHJ = -1;

	private LoopGridView BDKKCEANCEG;

	private bool GNDNKHBFDMG;

	private string BPBHKAJPDCC;

	private RectTransform HFNLCJIOMKL;

	private int LCJBFAAMKLC;

	private object CIOPIJDNAJM;

	private int DPNPJNNOBMO;

	private int OKLKADCKFGF;

	private string ACMKILHDABM;

	private string FGMAIKFJABB;

	private LoopGridViewItem AMFBAMGMMKD;

	private LoopGridViewItem OGEODILNHOE;

	private CanvasGroup DOBGCNIGHBB;

	[CompilerGenerated]
	private bool DHEODBMEOKD__BackingField;

	private uint KCGDINAILFH;

	private DNEDBAFKGHA HMPDEOHJCCK;

	public object NBDMNNLCMBP
	{
		get
		{
			return CIOPIJDNAJM;
		}
		set
		{
			CIOPIJDNAJM = value;
		}
	}

	public int PEMGDDLJMHL
	{
		get
		{
			return DPNPJNNOBMO;
		}
		set
		{
			DPNPJNNOBMO = value;
		}
	}

	public int NOBIALNBAEN
	{
		get
		{
			return OKLKADCKFGF;
		}
		set
		{
			OKLKADCKFGF = value;
		}
	}

	public string PEBBCNDKLJH
	{
		get
		{
			return ACMKILHDABM;
		}
		set
		{
			ACMKILHDABM = value;
		}
	}

	public string DCCNALDFDAF
	{
		get
		{
			return FGMAIKFJABB;
		}
		set
		{
			FGMAIKFJABB = value;
		}
	}

	public int KNMOPPAGIHK
	{
		get
		{
			return LCJBFAAMKLC;
		}
		set
		{
			LCJBFAAMKLC = value;
		}
	}

	public RectTransform HEBBAPGFALO
	{
		get
		{
			if (HFNLCJIOMKL == null)
			{
				HFNLCJIOMKL = gameObject.GetComponent<RectTransform>();
			}
			return HFNLCJIOMKL;
		}
	}

	public string IOHDHNKAMDO
	{
		get
		{
			return BPBHKAJPDCC;
		}
		set
		{
			BPBHKAJPDCC = value;
		}
	}

	public int KNMOONJHJPI
	{
		get
		{
			return FACEDMGOMKB;
		}
		set
		{
			FACEDMGOMKB = value;
		}
	}

	public int HEJPILMKMAL
	{
		get
		{
			return MBADFIEFBJH;
		}
		set
		{
			MBADFIEFBJH = value;
		}
	}

	public int CKBCDPFIMLH
	{
		get
		{
			return JFLHBHBBJJG;
		}
		set
		{
			JFLHBHBBJJG = value;
		}
	}

	public int HFECNFHCGGM
	{
		get
		{
			return FLONLLDHKHJ;
		}
		set
		{
			FLONLLDHKHJ = value;
		}
	}

	public bool LNNPDIMKPEC
	{
		get
		{
			return GNDNKHBFDMG;
		}
		set
		{
			GNDNKHBFDMG = value;
		}
	}

	public LoopGridView JNKPPMPKJCH
	{
		get
		{
			return BDKKCEANCEG;
		}
		set
		{
			BDKKCEANCEG = value;
		}
	}

	public LoopGridViewItem DFIBDEPGFIF
	{
		get
		{
			return AMFBAMGMMKD;
		}
		set
		{
			AMFBAMGMMKD = value;
		}
	}

	public LoopGridViewItem OGIMJEELNCK
	{
		get
		{
			return OGEODILNHOE;
		}
		set
		{
			OGEODILNHOE = value;
		}
	}

	private CanvasGroup ADBIBNOJKBJ
	{
		get
		{
			if (DOBGCNIGHBB == null)
			{
				DOBGCNIGHBB = gameObject.GetComponent<CanvasGroup>();
				if (!DOBGCNIGHBB)
				{
					DOBGCNIGHBB = gameObject.AddComponent<CanvasGroup>();
				}
			}
			return DOBGCNIGHBB;
		}
	}

	public uint MGIBNJGHDLD => KCGDINAILFH;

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

	public object DMLAAAJAFLL
	{
		get
		{
			return NBDMNNLCMBP;
		}
		set
		{
			NBDMNNLCMBP = value;
		}
	}

	public void IJOLIHMLOHE(DNEDBAFKGHA HMPDEOHJCCK)
	{
		this.HMPDEOHJCCK = HMPDEOHJCCK;
	}

	public void GBMNHOALLHH(uint KOKKEMABOMA)
	{
		KCGDINAILFH = KOKKEMABOMA;
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		DNEDBAFKGHA hMPDEOHJCCK = HMPDEOHJCCK;
		if (hMPDEOHJCCK == DNEDBAFKGHA.Active || hMPDEOHJCCK != DNEDBAFKGHA.Alpha)
		{
			gameObject.SetActive(KGLHBNLBMMA);
			if (KGLHBNLBMMA && ADBIBNOJKBJ.alpha == 0f)
			{
				ADBIBNOJKBJ.alpha = 1f;
			}
		}
		else
		{
			ADBIBNOJKBJ.blocksRaycasts = KGLHBNLBMMA;
			ADBIBNOJKBJ.alpha = (KGLHBNLBMMA ? 1f : 0f);
		}
		GHBBPPICJHA = KGLHBNLBMMA;
	}
}

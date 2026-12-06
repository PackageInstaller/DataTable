using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class LoopListViewItem2ForChat : MonoBehaviour, ILayoutController
{
	private int JFLHBHBBJJG = -1;

	private int FLONLLDHKHJ = -1;

	private LoopListView2ForChat CFBIFMANHAO;

	private bool GNDNKHBFDMG;

	private string BPBHKAJPDCC;

	private RectTransform HFNLCJIOMKL;

	private float LAKNGCEJOOK;

	private float EDMDDLDLPIL;

	private int LCJBFAAMKLC;

	private float CBPNPJCAONC;

	private object CIOPIJDNAJM;

	private int DPNPJNNOBMO;

	private int OKLKADCKFGF;

	private string ACMKILHDABM;

	private string FGMAIKFJABB;

	[CompilerGenerated]
	private object FMDPGLEGGOJ__BackingField;

	[CompilerGenerated]
	private float OABLBPFEKAF__BackingField;

	[CompilerGenerated]
	private RectOffset ENHGGGMKLKN__BackingField;

	[CompilerGenerated]
	private int CIEEFOLLHBE__BackingField;

	private bool PPABILAPOJM;

	public object DMLAAAJAFLL
	{
		[CompilerGenerated]
		get
		{
			return FMDPGLEGGOJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FMDPGLEGGOJ__BackingField = value;
		}
	}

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

	public float NECFPCPBBNN
	{
		get
		{
			return EDMDDLDLPIL;
		}
		set
		{
			EDMDDLDLPIL = value;
		}
	}

	public float EGBHPIOMCFM
	{
		get
		{
			return CBPNPJCAONC;
		}
		set
		{
			CBPNPJCAONC = value;
		}
	}

	public float CPFJPAMJEON
	{
		[CompilerGenerated]
		get
		{
			return OABLBPFEKAF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OABLBPFEKAF__BackingField = value;
		}
	}

	public RectOffset HJLPBGEKBPO
	{
		[CompilerGenerated]
		get
		{
			return ENHGGGMKLKN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			ENHGGGMKLKN__BackingField = value;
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

	public float HHNFJCNFFPH
	{
		get
		{
			return LAKNGCEJOOK;
		}
		set
		{
			LAKNGCEJOOK = value;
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

	public int KCADELJACPM
	{
		[CompilerGenerated]
		get
		{
			return CIEEFOLLHBE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CIEEFOLLHBE__BackingField = value;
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

	public LoopListView2ForChat OOMDAECOEBK
	{
		get
		{
			return CFBIFMANHAO;
		}
		set
		{
			CFBIFMANHAO = value;
		}
	}

	public float BJHMKIKDFBG => OOMDAECOEBK.AOONHEONOMH switch
	{
		NALAEBGNPGP.TopToBottom => HEBBAPGFALO.anchoredPosition3D.y, 
		NALAEBGNPGP.BottomToTop => HEBBAPGFALO.anchoredPosition3D.y + HEBBAPGFALO.rect.height, 
		_ => 0f, 
	};

	public float BENPJIOPEPG => OOMDAECOEBK.AOONHEONOMH switch
	{
		NALAEBGNPGP.TopToBottom => HEBBAPGFALO.anchoredPosition3D.y - HEBBAPGFALO.rect.height, 
		NALAEBGNPGP.BottomToTop => HEBBAPGFALO.anchoredPosition3D.y, 
		_ => 0f, 
	};

	public float KPIDKKGGJCB => OOMDAECOEBK.AOONHEONOMH switch
	{
		NALAEBGNPGP.LeftToRight => HEBBAPGFALO.anchoredPosition3D.x, 
		NALAEBGNPGP.RightToLeft => HEBBAPGFALO.anchoredPosition3D.x - HEBBAPGFALO.rect.width, 
		_ => 0f, 
	};

	public float AFNNAFMKBIB => OOMDAECOEBK.AOONHEONOMH switch
	{
		NALAEBGNPGP.LeftToRight => HEBBAPGFALO.anchoredPosition3D.x + HEBBAPGFALO.rect.width, 
		NALAEBGNPGP.RightToLeft => HEBBAPGFALO.anchoredPosition3D.x, 
		_ => 0f, 
	};

	public float NNMEHCHAHPN
	{
		get
		{
			if (OOMDAECOEBK.OAJFBIPKEBA)
			{
				return HEBBAPGFALO.rect.height;
			}
			return HEBBAPGFALO.rect.width;
		}
	}

	public float HOPGCDGFGHA => NNMEHCHAHPN + LAKNGCEJOOK;

	public void CCMCPMDPPFB()
	{
		if (gameObject.activeInHierarchy)
		{
			PPABILAPOJM = true;
			LayoutRebuilder.ForceRebuildLayoutImmediate(HEBBAPGFALO);
		}
	}

	public void SetLayoutHorizontal()
	{
	}

	public void SetLayoutVertical()
	{
		if (!PPABILAPOJM)
		{
			CFBIFMANHAO?.BCHFPAIGGDC(CKBCDPFIMLH);
		}
		else
		{
			PPABILAPOJM = false;
		}
	}
}

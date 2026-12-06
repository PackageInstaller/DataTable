using CommonFrameWork;
using Framework.Model;
using LogEngine;
using UnityEngine;

public class BAHDIBOHMNH
{
	protected string CLPIBAHMDDP;

	protected uint GHOANJEJADK;

	public uint CDKBAECEPIN;

	protected uint HHIGMHJBDFC;

	protected bool KDMOIBHCMMG;

	protected GameObject ADEEMNGBBNB;

	protected ModelLgpBehaviour EMEEPMDBPBI;

	protected KEOOFMNKAFO KPHMIKPDGJC;

	protected GNFAEHCLNDI GOEJFHJEJFL;

	public string FKDGELDHGHP => CLPIBAHMDDP;

	public uint ILPBKBJOJJO
	{
		get
		{
			return GHOANJEJADK;
		}
		set
		{
			GHOANJEJADK = value;
		}
	}

	public uint GPNEDNDNELJ => HHIGMHJBDFC;

	public bool JFJGMMKALLB => KDMOIBHCMMG;

	public GameObject LLJMDMEOLKJ => ADEEMNGBBNB;

	public Transform PPJGFEAOAKE => ADEEMNGBBNB.transform;

	public KEOOFMNKAFO NLCEOGLCJCH
	{
		get
		{
			return KPHMIKPDGJC;
		}
		set
		{
			KPHMIKPDGJC = value;
		}
	}

	public virtual void MNJCDHPHIBP()
	{
	}

	public virtual void GLEBMHEGNNM()
	{
	}

	public virtual void BGEOHDGJPOC()
	{
		KDMOIBHCMMG = true;
		if (ADEEMNGBBNB != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(ADEEMNGBBNB);
		}
		Singleton<IMPDNPHCNMH>.Instance.PLNDGPBBFBG(this);
		ADEEMNGBBNB = null;
		EMEEPMDBPBI = null;
	}

	public void FJCKNDEFDKB(bool KGLHBNLBMMA)
	{
		if (!(ADEEMNGBBNB == null))
		{
			ADEEMNGBBNB.SetActive(KGLHBNLBMMA);
		}
	}

	protected virtual void GHHMGPGKEBD()
	{
	}

	public void HNALDKEKEBL(GameObject OEHBJHOIKDN, uint MDCINKGJNPF)
	{
		_ = OEHBJHOIKDN != null;
	}

	public void OFCHJEBIIKP()
	{
	}

	public void GGMBBFPLMHH(uint IHCHOJFOAAJ, GNFAEHCLNDI GLGMNKLPFIB)
	{
		KDMOIBHCMMG = false;
		HHIGMHJBDFC = IHCHOJFOAAJ;
		GOEJFHJEJFL = GLGMNKLPFIB;
		if (ADEEMNGBBNB == null)
		{
			GHHMGPGKEBD();
		}
		if (ADEEMNGBBNB == null)
		{
			LoggerHelper.Error("code ： 错误无法加载模型！ ：" + CLPIBAHMDDP);
		}
		else
		{
			FJCKNDEFDKB(KGLHBNLBMMA: true);
		}
	}

	public void ICNEAHCIBDP()
	{
		KDMOIBHCMMG = true;
		FJCKNDEFDKB(KGLHBNLBMMA: false);
	}

	public BAHDIBOHMNH()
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

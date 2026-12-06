using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class NEPPGPOMMPF : IALDMMBIMPE
{
	[CompilerGenerated]
	private Dictionary<int, ParticleFade> OHDOPCOHHIH__BackingField;

	private int FDHNDEPCPJL;

	private bool OPIOGIFMDNP;

	private bool FPJDIGMOJBC;

	protected override bool GGCMJEPFFIN => true;

	public Dictionary<int, ParticleFade> DJJHEFBGBGK
	{
		[CompilerGenerated]
		get
		{
			return OHDOPCOHHIH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OHDOPCOHHIH__BackingField = value;
		}
	}

	protected override void PPDFDNHBAIB()
	{
		foreach (KeyValuePair<int, ParticleFade> item in DJJHEFBGBGK)
		{
			if (item.Value != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value.gameObject);
			}
		}
	}

	public void LGPDNKBIGDL(int JJDBINEHHEK)
	{
		if (JJDBINEHHEK == FDHNDEPCPJL)
		{
			return;
		}
		if (OPIOGIFMDNP || FPJDIGMOJBC)
		{
			FDHNDEPCPJL = JJDBINEHHEK;
			return;
		}
		if (FDHNDEPCPJL != 0)
		{
			LHHINPMCNEH(FDHNDEPCPJL, JMIBAFKJDJF: false);
		}
		FDHNDEPCPJL = JJDBINEHHEK;
		if (FDHNDEPCPJL != 0)
		{
			LHHINPMCNEH(FDHNDEPCPJL, JMIBAFKJDJF: true);
		}
	}

	protected override void DGCKKEKHJLD()
	{
		FPJDIGMOJBC = false;
		if (FDHNDEPCPJL != 0)
		{
			LHHINPMCNEH(FDHNDEPCPJL, JMIBAFKJDJF: true);
		}
	}

	private void GGLFCADEKCN(bool JMIBAFKJDJF = true)
	{
		if (FDHNDEPCPJL != 0)
		{
			LHHINPMCNEH(FDHNDEPCPJL, JMIBAFKJDJF);
		}
	}

	private GameObject JGOGJFLPJGC(string LJOKKHADJFE, Transform OKGEOMLLOJE)
	{
		if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Invalid branch target*/;
	}

	public NEPPGPOMMPF(GameObject GHOGAOMOFMP)
		: base(GHOGAOMOFMP)
	{
		DJJHEFBGBGK = new Dictionary<int, ParticleFade>();
	}

	protected override void KMOJODPFGFL()
	{
		base.KMOJODPFGFL();
		GGLFCADEKCN(JMIBAFKJDJF: false);
	}

	protected override void CHOIAHPHGDP()
	{
		OPIOGIFMDNP = true;
		if (FDHNDEPCPJL != 0)
		{
			LHHINPMCNEH(FDHNDEPCPJL, JMIBAFKJDJF: false);
		}
	}

	protected override void ANBLLGBNHCE()
	{
		OPIOGIFMDNP = false;
		if (FDHNDEPCPJL != 0)
		{
			LHHINPMCNEH(FDHNDEPCPJL, JMIBAFKJDJF: true);
		}
	}

	private void LHHINPMCNEH(int JFDBEBMJNEE, bool JMIBAFKJDJF)
	{
		if (!DJJHEFBGBGK.TryGetValue(JFDBEBMJNEE, out var value))
		{
			FMPLLHLOFKI dataById = LKPKEOCIFAI.MFEMFFIJLHL.GetDataById(JFDBEBMJNEE);
			GameObject gameObject = JGOGJFLPJGC(dataById.OEHBJHOIKDN, KKBBOCJAIJI.transform);
			if (gameObject == null)
			{
				return;
			}
			value = gameObject.GetComponent<ParticleFade>();
			DJJHEFBGBGK.Add((int)dataById.IHCHOJFOAAJ, value);
		}
		if (JMIBAFKJDJF)
		{
			value.FJCKNDEFDKB();
		}
		else
		{
			value.BNMIMODLHDJ();
		}
	}

	protected override void PKEDDPLDIPM()
	{
		FPJDIGMOJBC = true;
		if (FDHNDEPCPJL != 0)
		{
			LHHINPMCNEH(FDHNDEPCPJL, JMIBAFKJDJF: false);
		}
	}
}

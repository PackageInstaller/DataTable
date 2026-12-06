using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Animancer;
using GF.DarKov;
using UnityEngine;

public sealed class BAGDELDIAIK : KAPHADNMBFM
{
	private JKFHOKMANMN KHEPLJLIFIB;

	[CompilerGenerated]
	private bool HCFABMKHFNN__BackingField;

	[CompilerGenerated]
	private bool MDCNJAIELBI__BackingField;

	private DarkovAimIK DLEEDFCJLGK;

	private readonly Dictionary<string, (Transform target, float weight)> JIGICNHAFFP = new Dictionary<string, (Transform, float)>();

	private bool LPJLAMNNNDJ;

	private float HICMKFNKLLK = 1f;

	public AnimancerClipsConfig LCDCAKOGPLK => KHEPLJLIFIB?.KMKAJLIAEBN?.LCDCAKOGPLK;

	public bool PEOHCJGGPEH
	{
		[CompilerGenerated]
		get
		{
			return HCFABMKHFNN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HCFABMKHFNN__BackingField = value;
		}
	}

	public bool FKOAAHPLPID
	{
		[CompilerGenerated]
		get
		{
			return MDCNJAIELBI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MDCNJAIELBI__BackingField = value;
		}
	}

	public float DBIEGCKDEBM
	{
		get
		{
			if (!(DLEEDFCJLGK != null))
			{
				return 0f;
			}
			return DLEEDFCJLGK.BBAKBLGEPLO;
		}
	}

	private bool LHGHOHKBGPD => DLEEDFCJLGK != null;

	public float EPKAICDLDAG(string LPDCEFFGEMM, string MBBGBFIJHPA, int DBCJOJGIAGB)
	{
		return KHEPLJLIFIB.KMKAJLIAEBN.EPKAICDLDAG(LPDCEFFGEMM, MBBGBFIJHPA, DBCJOJGIAGB);
	}

	public void BMJFGEPHPBG(string ADFAFGDMBLM)
	{
	}

	private void AMAPEKOIFOG()
	{
		if (!LHGHOHKBGPD)
		{
			return;
		}
		if (JIGICNHAFFP.Count == 0)
		{
			DLEEDFCJLGK.solver.target = null;
			DLEEDFCJLGK.solver.IKPositionWeight = 0f;
			return;
		}
		float num = 0f;
		Transform target = null;
		foreach (var value in JIGICNHAFFP.Values)
		{
			if (value.weight > num)
			{
				num = value.weight;
				(target, _) = value;
			}
		}
		DLEEDFCJLGK.solver.target = target;
		DLEEDFCJLGK.solver.IKPositionWeight = num;
	}

	public void IKNPIAKLFMJ(string LOFOELMBDBM, int IMBDBDFDNLH)
	{
	}

	public Vector3 IBKIFNCOMPP()
	{
		if (!FDLOOLHKLAK())
		{
			return Vector3.zero;
		}
		return KHEPLJLIFIB.IBKIFNCOMPP();
	}

	protected override bool ENJOHBDDLGM()
	{
		KHEPLJLIFIB = new JKFHOKMANMN();
		KHEPLJLIFIB.NPDMGKJOMDO(NMMOCLDOLIG);
		DLEEDFCJLGK = NMMOCLDOLIG.HFDJAMHIMAA<DarkovAimIK>(GFAMPEJGMOO: true);
		if (DLEEDFCJLGK != null)
		{
			DLEEDFCJLGK.axisReference = NMMOCLDOLIG.LLJMDMEOLKJ.transform;
		}
		return true;
	}

	public bool LMOAPHHMOAK(string BJJOMCGHLOM, out TransitionAudioData KFLOCINDAAA)
	{
		EOLMNLCODGP eOLMNLCODGP = KHEPLJLIFIB?.KMKAJLIAEBN;
		if (eOLMNLCODGP != null)
		{
			return eOLMNLCODGP.LMOAPHHMOAK(BJJOMCGHLOM, out KFLOCINDAAA);
		}
		KFLOCINDAAA = null;
		return false;
	}

	public void NLELBNMIHBO(float HKBKMKOIBMD = 1f)
	{
		if (LHGHOHKBGPD && !(DLEEDFCJLGK.solver.target == null))
		{
			DLEEDFCJLGK.solver.IKPositionWeight = HKBKMKOIBMD;
		}
	}

	public void PJDEILOOIFM(bool JMIBAFKJDJF)
	{
		FKOAAHPLPID = JMIBAFKJDJF;
	}

	public float LDJMHOLPGHF()
	{
		if (DLEEDFCJLGK != null && DLEEDFCJLGK.IKJCAIJICPN == MHGEPBNMPMB.Mechanical)
		{
			return 180f;
		}
		return BGEGKEHMHHO();
	}

	public void DBFNAPFGDDE(in HBEDBKCMDME JHANAKEJDOP)
	{
	}

	public bool OGBOMMBNFME()
	{
		AnimancerComponent animancerComponent = KHEPLJLIFIB?.KMKAJLIAEBN?.ILJANAJFKFK;
		GFAnimationEvent gFAnimationEvent = ((animancerComponent != null) ? animancerComponent.GetComponent<GFAnimationEvent>() : null);
		if (gFAnimationEvent != null)
		{
			return gFAnimationEvent.DisableAllEvents;
		}
		return false;
	}

	public void BELHMFKCNDA(string LOFOELMBDBM, bool IMBDBDFDNLH)
	{
	}

	public float BNGCFAFKDNI()
	{
		if (!FDLOOLHKLAK())
		{
			return 0f;
		}
		return KHEPLJLIFIB.BNGCFAFKDNI();
	}

	public void DGDOKEJAEMN(string JJHIEGJDPCP, Transform IEELGIJIDAL, float HKBKMKOIBMD)
	{
		if (IEELGIJIDAL == null || HKBKMKOIBMD <= 0f)
		{
			CLLKJOLDFEE(JJHIEGJDPCP);
			return;
		}
		JIGICNHAFFP.set_Item(JJHIEGJDPCP, (IEELGIJIDAL, HKBKMKOIBMD));
		AMAPEKOIFOG();
	}

	public float BGEGKEHMHHO()
	{
		return KHEPLJLIFIB?.BGEGKEHMHHO() ?? 90f;
	}

	public void DCBGPHMHAOA(bool JMIBAFKJDJF)
	{
		PEOHCJGGPEH = JMIBAFKJDJF;
	}

	public void EHMDJBPDNHP(string LOFOELMBDBM)
	{
	}

	public void IMKDADMAAFJ(int DBCJOJGIAGB, float HKBKMKOIBMD, float IKALFBEIPAJ)
	{
		if (FDLOOLHKLAK())
		{
			KHEPLJLIFIB.LHCOHJCEEJJ(DBCJOJGIAGB, HKBKMKOIBMD, IKALFBEIPAJ);
		}
	}

	public float CMDIACBBIOE()
	{
		if (!LHGHOHKBGPD)
		{
			return 0f;
		}
		return DLEEDFCJLGK.solver.IKPositionWeight;
	}

	public void DGAKLECOLCM(Transform IEELGIJIDAL)
	{
		if (LHGHOHKBGPD)
		{
			if (!IEELGIJIDAL)
			{
				DLEEDFCJLGK.solver.target = null;
				DLEEDFCJLGK.solver.IKPositionWeight = 0f;
			}
			else
			{
				DLEEDFCJLGK.solver.target = IEELGIJIDAL;
			}
		}
	}

	public AnimancerComponent JHJMBHDJDKN()
	{
		return KHEPLJLIFIB?.KMKAJLIAEBN?.ILJANAJFKFK;
	}

	public void KIEMPIFANIN(int DBCJOJGIAGB, float HKBKMKOIBMD)
	{
		if (FDLOOLHKLAK())
		{
			KHEPLJLIFIB.KIEMPIFANIN(DBCJOJGIAGB, HKBKMKOIBMD);
		}
	}

	public void OPLJPAHDFBI(int DBCJOJGIAGB, string BJJOMCGHLOM, AnimancerState DCNCKLOKFJM)
	{
		(KHEPLJLIFIB?.KMKAJLIAEBN?.ILJANAJFKFK)?.GetComponent<GFAnimationEvent>()?.RegisterDarKovAudioPlaybackScope(DBCJOJGIAGB, BJJOMCGHLOM, DCNCKLOKFJM);
	}

	public void CECKFACCHPL()
	{
		if (FDLOOLHKLAK())
		{
			KHEPLJLIFIB.CECKFACCHPL();
		}
	}

	public Transform AGBACAFLFOM()
	{
		if (!LHGHOHKBGPD)
		{
			return null;
		}
		return DLEEDFCJLGK.solver.target;
	}

	public void NOLOHKKKDAO(float PHLIBECGKMO)
	{
		KHEPLJLIFIB?.KMKAJLIAEBN.ILJANAJFKFK.Evaluate(PHLIBECGKMO);
	}

	public void EOGLJOCOBFI(Transform IEELGIJIDAL, float HKBKMKOIBMD)
	{
		if (LHGHOHKBGPD)
		{
			if (!IEELGIJIDAL)
			{
				DLEEDFCJLGK.solver.target = null;
				DLEEDFCJLGK.solver.IKPositionWeight = 0f;
			}
			else
			{
				DLEEDFCJLGK.solver.target = IEELGIJIDAL;
				DLEEDFCJLGK.solver.IKPositionWeight = HKBKMKOIBMD;
			}
		}
	}

	public void INNFGFHDKOB(NOIBENINIII AGFOOEIJDHF)
	{
		if (DLEEDFCJLGK != null)
		{
			DLEEDFCJLGK.INNFGFHDKOB(AGFOOEIJDHF);
		}
	}

	public void OLJGFBHAAMP(string LOFOELMBDBM, float IMBDBDFDNLH)
	{
	}

	public void EFFLDGHDCDD(bool LFPOKKAEMHH)
	{
		AnimancerComponent animancerComponent = KHEPLJLIFIB?.KMKAJLIAEBN?.ILJANAJFKFK;
		if (animancerComponent == null || !animancerComponent.IsPlayableInitialized)
		{
			return;
		}
		bool flag = animancerComponent.Animator != null && animancerComponent.Animator.runtimeAnimatorController != null;
		if (LFPOKKAEMHH)
		{
			if (flag)
			{
				if (!LPJLAMNNNDJ)
				{
					LPJLAMNNNDJ = true;
					HICMKFNKLLK = animancerComponent.Playable.Speed;
				}
				animancerComponent.Playable.Speed = 0f;
			}
			else
			{
				animancerComponent.Playable.PauseGraph();
			}
		}
		else
		{
			if (LPJLAMNNNDJ)
			{
				LPJLAMNNNDJ = false;
				animancerComponent.Playable.Speed = HICMKFNKLLK;
			}
			animancerComponent.Playable.UnpauseGraph();
		}
	}

	public AnimancerState PADJHECFOCO(AnimancerState DCNCKLOKFJM, int DBCJOJGIAGB = 0, float IKALFBEIPAJ = 0f)
	{
		return KHEPLJLIFIB?.KMKAJLIAEBN.PADJHECFOCO(DCNCKLOKFJM, DBCJOJGIAGB, IKALFBEIPAJ);
	}

	public void JAJGDFEICML()
	{
		if (DLEEDFCJLGK != null)
		{
			DLEEDFCJLGK.DOKCDGPHAEA(this);
		}
		else
		{
			NOLOHKKKDAO(0f);
		}
	}

	public AnimancerState EFLNMFNCJEM(string LOFOELMBDBM, int DBCJOJGIAGB = 0)
	{
		return KHEPLJLIFIB?.KMKAJLIAEBN.EFLNMFNCJEM(LOFOELMBDBM, DBCJOJGIAGB);
	}

	public void CLLKJOLDFEE(string JJHIEGJDPCP)
	{
		if (JIGICNHAFFP.Remove(JJHIEGJDPCP))
		{
			AMAPEKOIFOG();
		}
	}

	public Quaternion EJODCFMEPPN()
	{
		return KHEPLJLIFIB?.KMKAJLIAEBN.ILJANAJFKFK.Animator.deltaRotation ?? Quaternion.identity;
	}

	public GameObject PHFPEFBMCHL()
	{
		return KHEPLJLIFIB?.KMKAJLIAEBN?.ILJANAJFKFK?.gameObject;
	}

	public float AMBHEKNMBLJ(string LOFOELMBDBM)
	{
		return KHEPLJLIFIB.KMKAJLIAEBN.AMBHEKNMBLJ(LOFOELMBDBM);
	}

	public void NABEDBMGPJL(string LEPFEOJODJI, int DBCJOJGIAGB)
	{
	}

	public int JAGPOLBBEMD()
	{
		return KHEPLJLIFIB?.KMKAJLIAEBN?.MGGMMAJABIG ?? 3;
	}
}

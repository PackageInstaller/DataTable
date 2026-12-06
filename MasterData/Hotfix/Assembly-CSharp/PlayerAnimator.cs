using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class MPABHDANLJN
	{
		public PlayerAnimator _003C_003E4__this;

		public int index;

		internal void ONFOJBMNLDK(object o)
		{
			_003C_003E4__this.KFFLGAFACJG(index + 1);
			if (index == 5)
			{
				if (!HNPDKPBBNJF.HKAJBNMPFNJ(SingleTon<PlayerComponents>.IMEHFOJFKKB.collider2d))
				{
					SingleTon<PlayerComponents>.IMEHFOJFKKB.collider2d.enabled = true;
					ACHBMGAKEIC.NOLNMFLKKEI();
				}
				_003C_003E4__this.PCIKKIOHMNI(null);
			}
		}

		public MPABHDANLJN()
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

	public float flashTime = 0.2f;

	public Color flashColor = new Color(255f, 255f, 255f, 0f);

	public Color defaultColor;

	private GFSpine ENLMGGLOEFO;

	[SerializeField]
	private ParticleSystem shootParticles;

	[SerializeField]
	private ParticleSystem moveParticles;

	[SerializeField]
	private ParticleSystem hurtParticles;

	private List<AJKNCHEJGEA> HLALIPFAOMJ;

	private AJKNCHEJGEA IDIGIDBAPHE;

	private void OnEnable()
	{
		ACHBMGAKEIC.KHMNLNALNLB += JNMLKGGBAMP;
		ACHBMGAKEIC.IKDGLJCEBJN += HOKFANDNFMI;
		ACHBMGAKEIC.PPNNPIADDHN += CAHKMJLNHKA;
		Singleton<MessageSystemEx>.Instance.AddListener(LAMIONDELAC.RestartMiniShootGame, PCIKKIOHMNI);
	}

	public void PCIKKIOHMNI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (HLALIPFAOMJ != null)
		{
			for (int i = 0; i < HLALIPFAOMJ.Count; i++)
			{
				HLALIPFAOMJ.get_Item(i).OFCHJEBIIKP();
			}
			HLALIPFAOMJ.Clear();
		}
		if (IDIGIDBAPHE != null)
		{
			IDIGIDBAPHE.OFCHJEBIIKP();
		}
		IDIGIDBAPHE = null;
		if (ENLMGGLOEFO != null)
		{
			ENLMGGLOEFO.JPFIFHHICAB(1f);
		}
	}

	private void Start()
	{
		HLALIPFAOMJ = new List<AJKNCHEJGEA>();
		ENLMGGLOEFO = Singleton<IAEHKHOJJGL>.Instance.ANKAOONOMAO;
	}

	private void HOKFANDNFMI()
	{
		SingleTon<PlayerComponents>.IMEHFOJFKKB.collider2d.enabled = false;
		PCIKKIOHMNI(null);
		if (ENLMGGLOEFO != null)
		{
			ENLMGGLOEFO.AEGBKIDCNEK.FKMJHCHEDEK(flashTime);
			if (IDIGIDBAPHE != null)
			{
				IDIGIDBAPHE.OFCHJEBIIKP();
				IDIGIDBAPHE = null;
			}
			IDIGIDBAPHE = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(flashTime, (object BPHHALPPCME) =>
			{
				LDNEAKCMHEI();
				IDIGIDBAPHE.OFCHJEBIIKP();
				IDIGIDBAPHE = null;
			});
		}
	}

	[CompilerGenerated]
	private void CFCMBKKCOEP(object BPHHALPPCME)
	{
		LDNEAKCMHEI();
		IDIGIDBAPHE.OFCHJEBIIKP();
		IDIGIDBAPHE = null;
	}

	public void ILNAKMAFHBA()
	{
		KFFLGAFACJG(0);
		CGBMGEDJEOK.GIHGGCIHBLK(590017);
	}

	private void OnDisable()
	{
		ACHBMGAKEIC.KHMNLNALNLB -= JNMLKGGBAMP;
		ACHBMGAKEIC.IKDGLJCEBJN -= HOKFANDNFMI;
		ACHBMGAKEIC.PPNNPIADDHN -= CAHKMJLNHKA;
		Singleton<MessageSystemEx>.Instance.RemoveListener(LAMIONDELAC.RestartMiniShootGame, PCIKKIOHMNI);
	}

	private unsafe void CAHKMJLNHKA()
	{
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between I8 and F8
		//IL_0020: Invalid comparison between Unknown and F8
		//IL_0027: Invalid comparison between Unknown and I8
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
		{
			if (/*Error near IL_000b: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/>> 6)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ >= /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)(long)(ulong)/*Error near IL_0011: Stack underflow*/ >= 4.2699520319588024E+49)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)/*Error near IL_0022: Stack underflow*/ <= *(double*)(nint)/*Error near IL_0020: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0024: Stack underflow*/ <= /*Error near IL_0024: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0026: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_0029: Stack underflow*/ != (long)(ulong)/*Error near IL_0027: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0029: Invalid branch target*/;
		}
		if (/*Error near IL_002a: Stack underflow*/ > /*Error near IL_002a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_002d: Stack underflow*/ < 3)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_002d: stloc 2 (out-of-bounds)*/;
		/*Error near IL_002e: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public void Update()
	{
	}

	public void KFFLGAFACJG(int JFDBEBMJNEE)
	{
		MPABHDANLJN CS_0024_003C_003E8__locals8 = new MPABHDANLJN();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.index = JFDBEBMJNEE;
		if (CS_0024_003C_003E8__locals8.index > 5)
		{
			return;
		}
		ENLMGGLOEFO.JPFIFHHICAB(CS_0024_003C_003E8__locals8.index % 2);
		AJKNCHEJGEA aJKNCHEJGEA = null;
		aJKNCHEJGEA = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(flashTime, (object o) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.KFFLGAFACJG(CS_0024_003C_003E8__locals8.index + 1);
			if (CS_0024_003C_003E8__locals8.index == 5)
			{
				if (!HNPDKPBBNJF.HKAJBNMPFNJ(SingleTon<PlayerComponents>.IMEHFOJFKKB.collider2d))
				{
					SingleTon<PlayerComponents>.IMEHFOJFKKB.collider2d.enabled = true;
					ACHBMGAKEIC.NOLNMFLKKEI();
				}
				CS_0024_003C_003E8__locals8._003C_003E4__this.PCIKKIOHMNI(null);
			}
		});
		HLALIPFAOMJ.Add(aJKNCHEJGEA);
	}

	private unsafe void JNMLKGGBAMP(int LOKMLJIFKIO)
	{
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between I8 and F8
		//IL_0020: Invalid comparison between Unknown and F8
		//IL_0027: Invalid comparison between Unknown and I8
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
		{
			if (/*Error near IL_000b: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/>> 6)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ >= /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)(long)(ulong)/*Error near IL_0011: Stack underflow*/ >= 4.2699520319588024E+49)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)/*Error near IL_0022: Stack underflow*/ <= *(double*)(nint)/*Error near IL_0020: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0024: Stack underflow*/ <= /*Error near IL_0024: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0026: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_0029: Stack underflow*/ != (long)(ulong)/*Error near IL_0027: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0029: Invalid branch target*/;
		}
		if (/*Error near IL_002a: Stack underflow*/ > /*Error near IL_002a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_002d: Stack underflow*/ < 3)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_002d: stloc 2 (out-of-bounds)*/;
		/*Error near IL_002e: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public void LDNEAKCMHEI()
	{
		ACHBMGAKEIC.DALDIAFKNEA();
	}
}

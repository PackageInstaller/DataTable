using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class BCBCGBMKDHJ : OGKMALGAPJJ
{
	[CompilerGenerated]
	private sealed class LOENHAPLKFM
	{
		public BCBCGBMKDHJ _003C_003E4__this;

		public string spineName;

		public LOENHAPLKFM()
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

		internal void GOPGLIJLKND(string path, UnityEngine.Object o, object u)
		{
			GameObject gameObject = (GameObject)o;
			if (gameObject == null)
			{
				return;
			}
			if (_003C_003E4__this.HNNKGCBFPGH != spineName)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				return;
			}
			if (!_003C_003E4__this.DHBGLLGMPDB)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
			}
			_003C_003E4__this.DHBGLLGMPDB = false;
			GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
			_003C_003E4__this.COEFCDLBMPD.PKBOPPHBMCE(_003C_003E4__this.HNNKGCBFPGH, component);
			_003C_003E4__this.JGEMELOJJOJ();
			_003C_003E4__this.NEHLDLJHECF.AGHHMENBCAK(IDJOLHPECMD: true);
			_003C_003E4__this.CFLIJHIHFOM?.Invoke();
			_003C_003E4__this.CFLIJHIHFOM = null;
		}
	}

	[CompilerGenerated]
	private sealed class AIBKLDADOFB
	{
		public BCBCGBMKDHJ _003C_003E4__this;

		public Action onComplete;

		internal void JKCMBOGIEFF()
		{
			_003C_003E4__this.EOLGDPLKNEC(onComplete);
		}

		public AIBKLDADOFB()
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

	public KGIBAKKPCJC COEFCDLBMPD;

	public EFANAJANOIC NEHLDLJHECF;

	public OJJLAKFLIDI CNKAFJDLEDC;

	private BMKBDDHOLMM NIIFINMDLAB;

	private OPMOEDNENNO BPLMHLFHOBE;

	private bool DHBGLLGMPDB;

	private string HNNKGCBFPGH;

	private Action<BCBCGBMKDHJ> PCFDOOKIFOA;

	[CompilerGenerated]
	private MIJGPIOECCC HBMNAMGCPAH__BackingField;

	private GFDMPDJAKNH EBGECNDGFLE;

	private Action CFLIJHIHFOM;

	public BMKBDDHOLMM IBAIAMKFJNL
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAB*/;
		}
	}

	public OPMOEDNENNO ENIHHPLPMDL => BPLMHLFHOBE;

	public uint LAAEEFGDILH => DFBFJCBHAJE.EEKPIJAHOFK;

	public MIJGPIOECCC DFBFJCBHAJE
	{
		[CompilerGenerated]
		get
		{
			return HBMNAMGCPAH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HBMNAMGCPAH__BackingField = value;
		}
	}

	public void EALHMHBGLLI(float MAFGBGEHLBJ)
	{
		COEFCDLBMPD.EALHMHBGLLI(MAFGBGEHLBJ);
	}

	public void BJCLKELGDIL()
	{
		BPLMHLFHOBE.IPPHGLHMOEI();
		NIIFINMDLAB.IPPHGLHMOEI();
		COEFCDLBMPD.HFFHGNKNHEB(DFBFJCBHAJE.OGKNKBKNBDH);
		COEFCDLBMPD.LEFDDGLBGBL(DFBFJCBHAJE.GBBEGEEJPOA());
	}

	public void MHFJEHIMAKE()
	{
		BPLMHLFHOBE.FJNGPNLAKCA();
		EBGECNDGFLE = GFDMPDJAKNH.Leave;
	}

	private void IJFFAOAIEHP()
	{
		PCFDOOKIFOA?.Invoke(this);
	}

	public void FNLEINHLBFP()
	{
		JGEMELOJJOJ();
		MAOHDNBAEIH(GFGKMHNLLOF.Idle);
		BPLMHLFHOBE.OABHCNLNEBE();
		EBGECNDGFLE = GFDMPDJAKNH.Idle;
	}

	public void NNGKLLKDPIP(BMKBDDHOLMM OIAPNLFMIFI)
	{
		NIIFINMDLAB = OIAPNLFMIFI;
	}

	public void EOLGDPLKNEC(Action NBMEINEPCOJ = null)
	{
		AIBKLDADOFB CS_0024_003C_003E8__locals5 = new AIBKLDADOFB();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.onComplete = NBMEINEPCOJ;
		if (DHBGLLGMPDB)
		{
			CFLIJHIHFOM = () =>
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.EOLGDPLKNEC(CS_0024_003C_003E8__locals5.onComplete);
			};
		}
		else
		{
			COEFCDLBMPD.EOLGDPLKNEC(BLHNANEHGND: true, CS_0024_003C_003E8__locals5.onComplete);
			BPLMHLFHOBE.EOLGDPLKNEC();
		}
	}

	public BMKBDDHOLMM ODKKDGILJEP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAB*/;
	}

	public void LPGHBBNLIFA()
	{
		COEFCDLBMPD.CMMNJGFPGFI(IJFFAOAIEHP);
		CNKAFJDLEDC.AGHHMENBCAK(IDJOLHPECMD: false);
		NEHLDLJHECF.AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public void IKFEKJOELCN(Vector3 OPADFCOKLIM)
	{
		COEFCDLBMPD.IIOABMACGMK.localPosition = OPADFCOKLIM;
		NEHLDLJHECF.IIOABMACGMK.localPosition = OPADFCOKLIM;
		CNKAFJDLEDC.IIOABMACGMK.localPosition = OPADFCOKLIM;
	}

	public void MEOBMMEDMFO(Action NBMEINEPCOJ = null)
	{
		COEFCDLBMPD.MEOBMMEDMFO(NBMEINEPCOJ);
	}

	public GFDMPDJAKNH GNHMAJFCLNC()
	{
		return EBGECNDGFLE;
	}

	public void CMMNJGFPGFI(Action<BCBCGBMKDHJ> JJKNCOLEFOO)
	{
		PCFDOOKIFOA = JJKNCOLEFOO;
	}

	public void OCJHPGDFPFE(bool JGOFOKFGDKI)
	{
		if (NIIFINMDLAB != null)
		{
			NIIFINMDLAB.OCJHPGDFPFE(JGOFOKFGDKI);
		}
		COEFCDLBMPD.OCJHPGDFPFE(JGOFOKFGDKI);
		if (JGOFOKFGDKI)
		{
			COEFCDLBMPD.IIOABMACGMK.SetAsLastSibling();
			NEHLDLJHECF.IIOABMACGMK.SetAsLastSibling();
			CNKAFJDLEDC.IIOABMACGMK.SetAsLastSibling();
		}
	}

	public void DEKELNKJBHE(OGKMALGAPJJ OICOHDOLLEI)
	{
		COEFCDLBMPD.EALHMHBGLLI(OICOHDOLLEI.DIGBPALPCIE().x - DIGBPALPCIE().x);
		MAOHDNBAEIH(GFGKMHNLLOF.Fight);
		BPLMHLFHOBE.DLHGIJNEBOI();
		EBGECNDGFLE = GFDMPDJAKNH.Siege;
	}

	public void DMHNMAIMEAM(string OEIPDCMDMME)
	{
		BPLMHLFHOBE.EPFKOGBAAGC(OEIPDCMDMME);
	}

	public void DNOCLPDEHCE()
	{
		CNKAFJDLEDC.AGHHMENBCAK(IDJOLHPECMD: false);
		CNKAFJDLEDC.LAGBGNDFIOG(null);
	}

	public BCBCGBMKDHJ()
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

	public void MAOHDNBAEIH(GFGKMHNLLOF DCNCKLOKFJM)
	{
		COEFCDLBMPD.MAOHDNBAEIH(DCNCKLOKFJM);
	}

	public void IPIPCMINMCD(MIJGPIOECCC HMEBFOMHJON)
	{
		DFBFJCBHAJE = HMEBFOMHJON;
		if (HMEBFOMHJON.IEENCDAKLJJ != null && HMEBFOMHJON.IEENCDAKLJJ.Count != 0)
		{
			CLHFHGJABNF cLHFHGJABNF = HOMJKCMHFCE.PJCFELKGNKN(HMEBFOMHJON.IEENCDAKLJJ.get_Item(0));
			if (cLHFHGJABNF != null)
			{
				IOPBGGCBCPM(cLHFHGJABNF.ENLMGGLOEFO);
			}
			if (BPLMHLFHOBE == null)
			{
				BPLMHLFHOBE = NEHLDLJHECF.MPPKFEHGEND();
			}
			BPLMHLFHOBE.NCPABFEDFHF(ECACABAAFDJ: true);
			BPLMHLFHOBE.IBMFACPGEIM(HMEBFOMHJON);
			NIIFINMDLAB.PKBKGFGNFBL(HMEBFOMHJON);
			COEFCDLBMPD.HFFHGNKNHEB(DFBFJCBHAJE.OGKNKBKNBDH);
			COEFCDLBMPD.LEFDDGLBGBL(DFBFJCBHAJE.GBBEGEEJPOA());
		}
	}

	public Transform PJAAFIACCHN()
	{
		return COEFCDLBMPD.IIOABMACGMK;
	}

	public Vector3 DEANHMHHMCN()
	{
		return COEFCDLBMPD.DEANHMHHMCN();
	}

	private void IOPBGGCBCPM(string KABMNOLANPI)
	{
		LOENHAPLKFM CS_0024_003C_003E8__locals16 = new LOENHAPLKFM();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		CS_0024_003C_003E8__locals16.spineName = KABMNOLANPI;
		if ((COEFCDLBMPD.KLAIIFMEPLE() && HNNKGCBFPGH.Equals(CS_0024_003C_003E8__locals16.spineName)) || (DHBGLLGMPDB && HNNKGCBFPGH.Equals(CS_0024_003C_003E8__locals16.spineName)))
		{
			return;
		}
		COEFCDLBMPD.FOKMGMKDJDB();
		DHBGLLGMPDB = true;
		HNNKGCBFPGH = CS_0024_003C_003E8__locals16.spineName;
		Singleton<JIHMNDGPNMF>.Instance.PFBMNIEDBFB(CS_0024_003C_003E8__locals16.spineName, (string path, UnityEngine.Object o, object u) =>
		{
			GameObject gameObject = (GameObject)o;
			if (!(gameObject == null))
			{
				if (CS_0024_003C_003E8__locals16._003C_003E4__this.HNNKGCBFPGH != CS_0024_003C_003E8__locals16.spineName)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
				else
				{
					if (!CS_0024_003C_003E8__locals16._003C_003E4__this.DHBGLLGMPDB)
					{
						Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
					}
					CS_0024_003C_003E8__locals16._003C_003E4__this.DHBGLLGMPDB = false;
					GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
					CS_0024_003C_003E8__locals16._003C_003E4__this.COEFCDLBMPD.PKBOPPHBMCE(CS_0024_003C_003E8__locals16._003C_003E4__this.HNNKGCBFPGH, component);
					CS_0024_003C_003E8__locals16._003C_003E4__this.JGEMELOJJOJ();
					CS_0024_003C_003E8__locals16._003C_003E4__this.NEHLDLJHECF.AGHHMENBCAK(IDJOLHPECMD: true);
					CS_0024_003C_003E8__locals16._003C_003E4__this.CFLIJHIHFOM?.Invoke();
					CS_0024_003C_003E8__locals16._003C_003E4__this.CFLIJHIHFOM = null;
				}
			}
		});
	}

	public void JGEMELOJJOJ()
	{
		COEFCDLBMPD.EALHMHBGLLI(1f);
	}

	public void MHEEICBDOEE()
	{
		DHBGLLGMPDB = false;
		HNNKGCBFPGH = null;
		COEFCDLBMPD.MHEEICBDOEE();
		NEHLDLJHECF.MHEEICBDOEE();
		CNKAFJDLEDC.MHEEICBDOEE();
		CFLIJHIHFOM = null;
	}

	public void DLJBGCIMPJP(List<string> EGDBNFCGDDA, Action<int> NMBEFJOGCPC)
	{
		CNKAFJDLEDC.AGHHMENBCAK(IDJOLHPECMD: true);
		CNKAFJDLEDC.BCDANIFDOMP(EGDBNFCGDDA);
		CNKAFJDLEDC.LAGBGNDFIOG(NMBEFJOGCPC);
	}

	public Vector3 DIGBPALPCIE()
	{
		return COEFCDLBMPD.IIOABMACGMK.localPosition;
	}

	public void LEFDDGLBGBL(bool HFOHLMGDDJO)
	{
		COEFCDLBMPD.LEFDDGLBGBL(HFOHLMGDDJO);
	}

	public void HNKBPNMPMJN(Action NBMEINEPCOJ = null)
	{
		COEFCDLBMPD.HNKBPNMPMJN(BLHNANEHGND: true, NBMEINEPCOJ);
	}
}

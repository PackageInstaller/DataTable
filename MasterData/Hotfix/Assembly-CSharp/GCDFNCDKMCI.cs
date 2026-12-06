using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class GCDFNCDKMCI : OGKMALGAPJJ
{
	[CompilerGenerated]
	private sealed class DANJFIJBAOL
	{
		public GCDFNCDKMCI _003C_003E4__this;

		public string spineName;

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
		}

		public DANJFIJBAOL()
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

	private FGDHGHCNABM KDCNGLLPHGL;

	private bool DHBGLLGMPDB;

	private string HNNKGCBFPGH;

	private Action<GCDFNCDKMCI> PCFDOOKIFOA;

	private INPHGBFBBLC JEJOMOIPHGB;

	private uint MKGIJDDCONO;

	public uint GOEHIEOEGDM => JEJOMOIPHGB.EEKPIJAHOFK;

	public void JGEMELOJJOJ()
	{
		COEFCDLBMPD.EALHMHBGLLI(-1f);
	}

	public void FJCBEKEDNED(INPHGBFBBLC MHOMGIADNBB)
	{
		JEJOMOIPHGB = MHOMGIADNBB;
		MKGIJDDCONO = MHOMGIADNBB.HDEKOGOEOCI;
		DHFFBIKGGHF dataById = LKPKEOCIFAI.KHJOKHNKAKK.GetDataById(MHOMGIADNBB.HDEKOGOEOCI);
		if (dataById != null)
		{
			IOPBGGCBCPM(dataById.ENLMGGLOEFO);
		}
		DHFFBIKGGHF dataById2 = LKPKEOCIFAI.KHJOKHNKAKK.GetDataById(MHOMGIADNBB.HDEKOGOEOCI);
		if (dataById2 != null)
		{
			COEFCDLBMPD.NMJBENFMHEF((float)dataById2.BEEEBCFONMP / 1000f);
		}
		if (KDCNGLLPHGL == null)
		{
			KDCNGLLPHGL = NEHLDLJHECF.MACIDJGHGPN();
		}
		IIIIPJNMAKA();
	}

	public void OMEDNKPJJPL(MIJGPIOECCC LEBGHLNENGK)
	{
		switch (EFBEMALADAI.PAJNGDFDPCL(LEBGHLNENGK, JEJOMOIPHGB))
		{
		case 0:
			KDCNGLLPHGL.MJBIKDONMMC();
			break;
		case 1:
			KDCNGLLPHGL.IDICKHGEOCP();
			break;
		case 2:
			KDCNGLLPHGL.CAHCONPOFAI();
			break;
		default:
			KDCNGLLPHGL.CAHCONPOFAI();
			break;
		}
	}

	public void LPGHBBNLIFA()
	{
		COEFCDLBMPD.CMMNJGFPGFI(IJFFAOAIEHP);
		CNKAFJDLEDC.AGHHMENBCAK(IDJOLHPECMD: false);
		NEHLDLJHECF.AGHHMENBCAK(IDJOLHPECMD: false);
		COEFCDLBMPD.LEFDDGLBGBL(IDJOLHPECMD: false);
	}

	public void HNDIKKBNMPC()
	{
		KDCNGLLPHGL.HNDIKKBNMPC();
	}

	private void IOPBGGCBCPM(string KABMNOLANPI)
	{
		DANJFIJBAOL CS_0024_003C_003E8__locals14 = new DANJFIJBAOL();
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.spineName = KABMNOLANPI;
		if ((COEFCDLBMPD.KLAIIFMEPLE() && HNNKGCBFPGH.Equals(CS_0024_003C_003E8__locals14.spineName)) || (DHBGLLGMPDB && HNNKGCBFPGH.Equals(CS_0024_003C_003E8__locals14.spineName)))
		{
			return;
		}
		COEFCDLBMPD.FOKMGMKDJDB();
		DHBGLLGMPDB = true;
		HNNKGCBFPGH = CS_0024_003C_003E8__locals14.spineName;
		Singleton<JIHMNDGPNMF>.Instance.CDEMICMKGBD(CS_0024_003C_003E8__locals14.spineName, (string path, UnityEngine.Object o, object u) =>
		{
			GameObject gameObject = (GameObject)o;
			if (!(gameObject == null))
			{
				if (CS_0024_003C_003E8__locals14._003C_003E4__this.HNNKGCBFPGH != CS_0024_003C_003E8__locals14.spineName)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
				else
				{
					if (!CS_0024_003C_003E8__locals14._003C_003E4__this.DHBGLLGMPDB)
					{
						Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
					}
					CS_0024_003C_003E8__locals14._003C_003E4__this.DHBGLLGMPDB = false;
					GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
					CS_0024_003C_003E8__locals14._003C_003E4__this.COEFCDLBMPD.PKBOPPHBMCE(CS_0024_003C_003E8__locals14._003C_003E4__this.HNNKGCBFPGH, component);
					CS_0024_003C_003E8__locals14._003C_003E4__this.JGEMELOJJOJ();
					CS_0024_003C_003E8__locals14._003C_003E4__this.NEHLDLJHECF.AGHHMENBCAK(IDJOLHPECMD: true);
				}
			}
		});
	}

	public void KPBFHOBMLPA()
	{
		KDCNGLLPHGL.AOOAGFJMOIO();
	}

	public void DLJBGCIMPJP(List<string> EGDBNFCGDDA, Action<int> NMBEFJOGCPC)
	{
		CNKAFJDLEDC.AGHHMENBCAK(IDJOLHPECMD: true);
		CNKAFJDLEDC.BCDANIFDOMP(EGDBNFCGDDA);
		CNKAFJDLEDC.LAGBGNDFIOG(NMBEFJOGCPC);
	}

	public void EOLGDPLKNEC(Action NBMEINEPCOJ = null)
	{
		COEFCDLBMPD.EOLGDPLKNEC(BLHNANEHGND: false, NBMEINEPCOJ);
	}

	public Vector3 DIGBPALPCIE()
	{
		return COEFCDLBMPD.IIOABMACGMK.localPosition;
	}

	public void MHEEICBDOEE()
	{
		DHBGLLGMPDB = false;
		HNNKGCBFPGH = null;
		HNNKGCBFPGH = null;
		COEFCDLBMPD.MHEEICBDOEE();
		NEHLDLJHECF.MHEEICBDOEE();
		CNKAFJDLEDC.MHEEICBDOEE();
	}

	public void MEOBMMEDMFO(Action NBMEINEPCOJ = null)
	{
		COEFCDLBMPD.MEOBMMEDMFO(NBMEINEPCOJ);
	}

	public void EALHMHBGLLI(float MAFGBGEHLBJ)
	{
		COEFCDLBMPD.EALHMHBGLLI(MAFGBGEHLBJ);
	}

	public void MAOHDNBAEIH(GFGKMHNLLOF DCNCKLOKFJM)
	{
		COEFCDLBMPD.MAOHDNBAEIH(DCNCKLOKFJM);
	}

	public void HOBLECFOGDN()
	{
		KDCNGLLPHGL.BIBHKLGJEOL();
	}

	public void IIIIPJNMAKA()
	{
		KDCNGLLPHGL.PKBKGFGNFBL(JEJOMOIPHGB);
	}

	public void HNKBPNMPMJN(Action NBMEINEPCOJ = null)
	{
		COEFCDLBMPD.HNKBPNMPMJN(BLHNANEHGND: false, NBMEINEPCOJ);
	}

	public void CMMNJGFPGFI(Action<GCDFNCDKMCI> JJKNCOLEFOO)
	{
		PCFDOOKIFOA = JJKNCOLEFOO;
	}

	public Vector3 DEANHMHHMCN()
	{
		return COEFCDLBMPD.DEANHMHHMCN();
	}

	private void IJFFAOAIEHP()
	{
		PCFDOOKIFOA?.Invoke(this);
	}

	public void IKFEKJOELCN(Vector3 OPADFCOKLIM)
	{
		COEFCDLBMPD.IIOABMACGMK.localPosition = OPADFCOKLIM;
		NEHLDLJHECF.IIOABMACGMK.localPosition = OPADFCOKLIM;
		CNKAFJDLEDC.IIOABMACGMK.localPosition = OPADFCOKLIM;
	}

	public void DNOCLPDEHCE()
	{
		CNKAFJDLEDC.AGHHMENBCAK(IDJOLHPECMD: false);
		CNKAFJDLEDC.LAGBGNDFIOG(null);
	}

	public Transform PJAAFIACCHN()
	{
		return COEFCDLBMPD.IIOABMACGMK;
	}

	public GCDFNCDKMCI()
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

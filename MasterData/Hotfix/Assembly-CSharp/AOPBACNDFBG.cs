using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AOPBACNDFBG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	protected abstract class NGHJNHBHCFP
	{
		public AOPBACNDFBG ALAOMJGKDBI;

		public virtual void LKOLLIOIEBI()
		{
		}

		public virtual void HEIOIBOCHLK()
		{
		}

		public virtual void CBNHIAGIGNK()
		{
		}

		public virtual void ALOHINJCNFG()
		{
		}

		public virtual void CADMIGPKNIM()
		{
		}

		public virtual void HEKGDJBHLCE()
		{
		}

		public virtual void FALCDMCOLAO()
		{
		}

		public virtual void IAADGMJOODK()
		{
		}

		public virtual void FAGHHFMMNLH()
		{
		}

		protected NGHJNHBHCFP()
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

		public virtual void MHEEICBDOEE()
		{
		}
	}

	public enum INOMPKHICHB
	{
		Stamina,
		WorldBossTicket
	}

	public class JJADPLHGAKF
	{
		public INOMPKHICHB EAKLFKIJAPM;

		public uint JPPDLEADKEK;

		public JJADPLHGAKF()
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

	public enum PDADGCLFHBP
	{
		Item = 1,
		Diamond,
		ControlRoom
	}

	public enum DHLDJJFJFAM
	{
		None,
		OverFlow,
		ItemNotEnough
	}

	public struct JHJKCPNHMCB
	{
		public LDLDDKKCPLH FDNGKGCIFJB;

		public OIJFLKHENML OEDJAIAEONJ;

		public MPCAEBJJGFD BAGGADMOKAF;

		public int ODCLEJNOGJF;

		public bool LLADJKGLLGC;

		public MJHJCPICCOD OIAPNLFMIFI;

		public int JFDBEBMJNEE;

		public PDADGCLFHBP PAPJDGEPNMB;

		public long FPBPNJPKBFG;

		public void PKBKGFGNFBL(LDLDDKKCPLH FDNGKGCIFJB, OIJFLKHENML OEDJAIAEONJ, MPCAEBJJGFD BAGGADMOKAF, int ODCLEJNOGJF, bool LLADJKGLLGC, int JFDBEBMJNEE, long FPBPNJPKBFG)
		{
			this.FDNGKGCIFJB = FDNGKGCIFJB;
			this.OEDJAIAEONJ = OEDJAIAEONJ;
			this.BAGGADMOKAF = BAGGADMOKAF;
			this.ODCLEJNOGJF = ODCLEJNOGJF;
			this.LLADJKGLLGC = LLADJKGLLGC;
			this.JFDBEBMJNEE = JFDBEBMJNEE;
			this.FPBPNJPKBFG = FPBPNJPKBFG;
			switch (JFDBEBMJNEE)
			{
			case 1:
			case 2:
				PAPJDGEPNMB = PDADGCLFHBP.Item;
				break;
			case 0:
				PAPJDGEPNMB = PDADGCLFHBP.ControlRoom;
				break;
			default:
				PAPJDGEPNMB = PDADGCLFHBP.Diamond;
				break;
			}
		}

		public JHJKCPNHMCB(MJHJCPICCOD KACOAKLCHFH)
		{
			OIAPNLFMIFI = KACOAKLCHFH;
			FDNGKGCIFJB = null;
			OEDJAIAEONJ = null;
			BAGGADMOKAF = null;
			ODCLEJNOGJF = 0;
			LLADJKGLLGC = false;
			JFDBEBMJNEE = 0;
			PAPJDGEPNMB = (PDADGCLFHBP)0;
			FPBPNJPKBFG = 0L;
		}
	}

	protected class CIBKCDPDEEM : NGHJNHBHCFP
	{
		[CompilerGenerated]
		private sealed class KIMBOOGLJGM
		{
			public CIBKCDPDEEM _003C_003E4__this;

			public JHJKCPNHMCB itemParam;

			public KIMBOOGLJGM()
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

			internal void FDNKOGDHOMG()
			{
				_003C_003E4__this.BGEMAIPPFGA(itemParam);
			}
		}

		[CompilerGenerated]
		private sealed class AEKEJILHEIB
		{
			public Action jumpFunc;

			public AEKEJILHEIB()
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

			internal void PPOGLKINFEH(object callback)
			{
				jumpFunc();
			}
		}

		[CompilerGenerated]
		private sealed class LBPJJBCLBAP
		{
			public JHJKCPNHMCB itemParam;

			public CIBKCDPDEEM _003C_003E4__this;

			internal void MOMONLEAIMD()
			{
				_003C_003E4__this.BHMGLFGDPGC(itemParam);
			}

			public LBPJJBCLBAP()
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

		private List<JHJKCPNHMCB> ENNLKKNAMON = new List<JHJKCPNHMCB>();

		private List<EEHABJAEJKH> LNPGJEDEMAJ = new List<EEHABJAEJKH>();

		private JHJKCPNHMCB AMEACOBEICN;

		private JHJKCPNHMCB EPLKFOJIKMA;

		private uint FDLONCPJKKI = 101u;

		private int NKNKCKNBOAA;

		private bool FJPNOLFNCLH = true;

		private JHJKCPNHMCB KCINFCLCJNA;

		private int DJFOJKKFLHG;

		private int PKMMLDBNLIH;

		private int OCBFIJCBENF;

		private OIJFLKHENML PGBNACGCJBD;

		private int LBMONJJLOHK
		{
			get
			{
				if (OCBFIJCBENF > 0)
				{
					return 1;
				}
				return 0;
			}
		}

		private void FKHOBNMIJOA()
		{
			ALAOMJGKDBI.LOGBNPNPLOM.minValue = 1f;
			ALAOMJGKDBI.LOGBNPNPLOM.value = OCBFIJCBENF;
			ALAOMJGKDBI.IEPKCLBBHAJ.text = "1";
			MDBJOEGEDNP(OCBFIJCBENF);
		}

		[CompilerGenerated]
		private void NMBEPGHNMNK(GameObject MDLJCPCEJCM)
		{
			NLDOADIGHNG();
		}

		private void PJAJDMHKDDN(float EEFOLGDBFGN)
		{
			int iMBDBDFDNLH = (int)EEFOLGDBFGN;
			PJAJDMHKDDN(iMBDBDFDNLH);
		}

		private void FJNHIPFPBME()
		{
			MHCKECCEIAH.DCCGIKDBLPO(ALAOMJGKDBI.GDAFPBPJKPG).onClick = (GameObject MDLJCPCEJCM) =>
			{
				NLDOADIGHNG();
			};
			MHCKECCEIAH.DCCGIKDBLPO(ALAOMJGKDBI.MKKIEBOAPAL).onClick = (GameObject MDLJCPCEJCM) =>
			{
				NLDOADIGHNG();
			};
			MHCKECCEIAH.DCCGIKDBLPO(ALAOMJGKDBI.HLBCLDBCECP).onClick = (GameObject MDLJCPCEJCM) =>
			{
				NLDOADIGHNG();
			};
			MHCKECCEIAH.DCCGIKDBLPO(ALAOMJGKDBI.EKLHLCICAGO).onClick = (GameObject MDLJCPCEJCM) =>
			{
				if (AMEACOBEICN.PAPJDGEPNMB == PDADGCLFHBP.ControlRoom)
				{
					CKKJPBCEOIA();
				}
				else if (!Singleton<KPCJJPMADCP>.Instance.NIDEONHKDAO(AMEACOBEICN.BAGGADMOKAF.IMJMMNPMIEH, AMEACOBEICN.BAGGADMOKAF.INBEPFFJIJG))
				{
					if (AMEACOBEICN.LLADJKGLLGC)
					{
						AFHGJFBBOFH(AMEACOBEICN);
					}
					else if (AMEACOBEICN.PAPJDGEPNMB == PDADGCLFHBP.Diamond)
					{
						EMAHGIPEEDO(AMEACOBEICN.OEDJAIAEONJ.IHCHOJFOAAJ, () =>
						{
							BGEMAIPPFGA(AMEACOBEICN);
						});
					}
					else if (AMEACOBEICN.PAPJDGEPNMB == PDADGCLFHBP.Item)
					{
						PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(225), AMEACOBEICN.OEDJAIAEONJ.LOFOELMBDBM.EFBNCCHMFCE));
					}
				}
			};
			MHCKECCEIAH.DCCGIKDBLPO(ALAOMJGKDBI.CDMHCAJBMCM).onClick = (GameObject MDLJCPCEJCM) =>
			{
				FGIIBPAIJIC();
			};
			MHCKECCEIAH.DCCGIKDBLPO(ALAOMJGKDBI.ANFPIKIKCMI).onClick = (GameObject MDLJCPCEJCM) =>
			{
				ALAOMJGKDBI.IGDAAEBMIIP.gameObject.SetActive(value: false);
				EGPFDCNCBKA(NMBFAHLNFFF: false);
			};
			ButtonEventTriggerListener.GMBACJEEACH(ALAOMJGKDBI.BPANOBAGBLK.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
			{
				MDBJOEGEDNP(LBMONJJLOHK);
			};
			ButtonEventTriggerListener.GMBACJEEACH(ALAOMJGKDBI.CHAODDJNBLM.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
			{
				MDBJOEGEDNP(PKMMLDBNLIH);
			};
			checked
			{
				ButtonEventTriggerListener.GMBACJEEACH(ALAOMJGKDBI.DODANKLOPFJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = (byte)(-18);
					/*Error near IL_0005: Invalid branch target*/;
				};
				ButtonEventTriggerListener.GMBACJEEACH(ALAOMJGKDBI.MEINNPALLAK.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = (byte)(-18);
					/*Error near IL_0005: Invalid branch target*/;
				};
				ALAOMJGKDBI.EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LT, ALAOMJGKDBI.DODANKLOPFJ.transform, ALAOMJGKDBI.FBMAMKMPLDP).FJFIIBJLFCG(1f, 0.02f, () =>
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = (byte)(-18);
					/*Error near IL_0005: Invalid branch target*/;
				});
				ALAOMJGKDBI.EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RT, ALAOMJGKDBI.MEINNPALLAK.transform, ALAOMJGKDBI.KICOBOIAPDE).FJFIIBJLFCG(1f, 0.02f, () =>
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = (byte)(-18);
					/*Error near IL_0005: Invalid branch target*/;
				});
				ALAOMJGKDBI.LOGBNPNPLOM.onValueChanged.AddListener(PJAJDMHKDDN);
				Singleton<MessageSystemEx>.Instance.AddListener(5007u, DEEEAGKEPPE);
				Singleton<MessageSystemEx>.Instance.AddListener(5000u, DEEEAGKEPPE);
			}
		}

		public bool JPKGCFDMJGA()
		{
			int num = BNGMAKOMKFF.HGFLMPLBCBD(FDLONCPJKKI);
			int num2 = HOMJKCMHFCE.HAMKNFPLKAN();
			if (num >= num2)
			{
				return true;
			}
			return false;
		}

		public void AGANNOIBGGJ()
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(5007u, null);
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(106305));
		}

		private void CKKJPBCEOIA()
		{
			if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.ControlRoom, CKNCOAIPHIN: true))
			{
				return;
			}
			if (DJFOJKKFLHG == 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(400121));
				return;
			}
			int num = Singleton<EEDEOLNDCFF>.Instance.HGFLMPLBCBD(101u);
			uint num2 = PLNOKHGIEKN.DHHGAJOIBII(PGBNACGCJBD.IHCHOJFOAAJ);
			if (num + DJFOJKKFLHG > num2)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(400122));
				return;
			}
			ALAOMJGKDBI.DLODMMBEMDK(NGADOECMJMP: false);
			Singleton<MAIACLPCDLN>.Instance.EGGHFCGLLBO((uint)DJFOJKKFLHG, (int ONIFPOFFDEJ) =>
			{
				if (ONIFPOFFDEJ == -1000001)
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(400120));
					KAHELDHNIPB();
					Singleton<MessageSystemEx>.Instance.SendMessage(9007u, null);
				}
				ALAOMJGKDBI.DLODMMBEMDK(NGADOECMJMP: true);
				JHMNCBEOBDG();
			});
		}

		private void EGPFDCNCBKA(bool NMBFAHLNFFF)
		{
			if (NMBFAHLNFFF)
			{
				ALAOMJGKDBI.EBPOFLJGDIC.IJHDOHIDJAF(ALAOMJGKDBI.EBPOFLJGDIC.transform);
				ALAOMJGKDBI.EBPOFLJGDIC.LOBPLAJMABN(ALAOMJGKDBI.IGDAAEBMIIP);
				ALAOMJGKDBI.EBPOFLJGDIC.MANDOPDKCMK(OLNJLCGMCGL: true);
			}
			else
			{
				ALAOMJGKDBI.EBPOFLJGDIC.LOBPLAJMABN(ALAOMJGKDBI.EBPOFLJGDIC.transform);
				ALAOMJGKDBI.EBPOFLJGDIC.IJHDOHIDJAF(ALAOMJGKDBI.IGDAAEBMIIP);
				ALAOMJGKDBI.EBPOFLJGDIC.MANDOPDKCMK(OLNJLCGMCGL: false);
			}
		}

		private void JHMNCBEOBDG()
		{
			NOMMNLGILGA();
			if (OCBFIJCBENF != 0)
			{
				ALAOMJGKDBI.NMOACOHKBKM.text = OCBFIJCBENF.ToString();
				ALAOMJGKDBI.LOGBNPNPLOM.maxValue = OCBFIJCBENF;
			}
			KCINFCLCJNA.OIAPNLFMIFI.ALECGJNLLNK.text = OCBFIJCBENF.ToString();
			KCINFCLCJNA.OIAPNLFMIFI.ALECGJNLLNK.color = ((OCBFIJCBENF > 0) ? OGHFECDKBND.PKJAFLNHDMA : OGHFECDKBND.PKGCJACBLPD);
		}

		public void FGIIBPAIJIC()
		{
			LDLDDKKCPLH fDNGKGCIFJB = AMEACOBEICN.FDNGKGCIFJB;
			List<DJAEJHDJLKL> list = fDNGKGCIFJB.ANOFPGHHNDE;
			uint num = fDNGKGCIFJB.JFJCAGEAKFK;
			for (int i = 0; i < list.Count; i++)
			{
				EEHABJAEJKH eEHABJAEJKH;
				if (LNPGJEDEMAJ.Count > i)
				{
					eEHABJAEJKH = LNPGJEDEMAJ.get_Item(i);
				}
				else
				{
					eEHABJAEJKH = new EEHABJAEJKH(ALAOMJGKDBI.FAALMOIFKAC.GHHMGPGKEBD(), HAJIDHAOLJF: true);
					LNPGJEDEMAJ.Add(eEHABJAEJKH);
				}
				eEHABJAEJKH.PKBKGFGNFBL(list.get_Item(i));
				if (num == i)
				{
					eEHABJAEJKH.KHIIEJHFING();
				}
			}
			ALAOMJGKDBI.HFGHFMJGDEH.anchoredPosition = new Vector2(0f, 157 * (num / 5));
			ALAOMJGKDBI.IGDAAEBMIIP.gameObject.SetActive(value: true);
			EGPFDCNCBKA(NMBFAHLNFFF: true);
		}

		[CompilerGenerated]
		private void EHPBMPAOHCI()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				_ = (byte)(-18);
				/*Error near IL_0005: Invalid branch target*/;
			}
		}

		public DHLDJJFJFAM BHMKIKGHGAM(JHJKCPNHMCB LOJNCIDDMIB)
		{
			if (JPKGCFDMJGA())
			{
				return DHLDJJFJFAM.OverFlow;
			}
			if (!LOJNCIDDMIB.LLADJKGLLGC)
			{
				return DHLDJJFJFAM.ItemNotEnough;
			}
			return DHLDJJFJFAM.None;
		}

		[CompilerGenerated]
		private void KDPGFODFAIA()
		{
			BHMGLFGDPGC(KCINFCLCJNA);
		}

		private void PMPEIJPJMGM()
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ > (int)checked((short)(nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}

		public bool ONIPLAOGDBF(JHJKCPNHMCB LOJNCIDDMIB, PDADGCLFHBP PAPJDGEPNMB)
		{
			KIMBOOGLJGM CS_0024_003C_003E8__locals7 = new KIMBOOGLJGM();
			CS_0024_003C_003E8__locals7._003C_003E4__this = this;
			CS_0024_003C_003E8__locals7.itemParam = LOJNCIDDMIB;
			switch (BHMKIKGHGAM(CS_0024_003C_003E8__locals7.itemParam))
			{
			case DHLDJJFJFAM.OverFlow:
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(212));
				return true;
			case DHLDJJFJFAM.ItemNotEnough:
				switch (PAPJDGEPNMB)
				{
				case PDADGCLFHBP.Diamond:
					EMAHGIPEEDO(CS_0024_003C_003E8__locals7.itemParam.OEDJAIAEONJ.IHCHOJFOAAJ, () =>
					{
						CS_0024_003C_003E8__locals7._003C_003E4__this.BGEMAIPPFGA(CS_0024_003C_003E8__locals7.itemParam);
					});
					break;
				case PDADGCLFHBP.Item:
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(225), CS_0024_003C_003E8__locals7.itemParam.OEDJAIAEONJ.LOFOELMBDBM.EFBNCCHMFCE));
					break;
				}
				return true;
			default:
				return false;
			}
		}

		[CompilerGenerated]
		private void EHIDKJKKAJC(object BPHHALPPCME)
		{
			Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(EPLKFOJIKMA.FDNGKGCIFJB.IHCHOJFOAAJ, 1u, (int MDLJCPCEJCM) =>
			{
				AGANNOIBGGJ();
			});
		}

		[CompilerGenerated]
		private void DENMPDEPBGH(GameObject MDLJCPCEJCM)
		{
			NLDOADIGHNG();
		}

		public bool FHIMPEMFNKN(int DMPPOHIHHBJ)
		{
			int num = BNGMAKOMKFF.HGFLMPLBCBD(FDLONCPJKKI);
			int num2 = HOMJKCMHFCE.HAMKNFPLKAN();
			if (num < num2 && num + DMPPOHIHHBJ > num2)
			{
				MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(211), (object BPHHALPPCME) =>
				{
					Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(EPLKFOJIKMA.FDNGKGCIFJB.IHCHOJFOAAJ, 1u, (int MDLJCPCEJCM) =>
					{
						AGANNOIBGGJ();
					});
				});
				return true;
			}
			return false;
		}

		[CompilerGenerated]
		private void NPAAAAAIMOA(int ONIFPOFFDEJ)
		{
			if (ONIFPOFFDEJ == -1000001)
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(400120));
				KAHELDHNIPB();
				Singleton<MessageSystemEx>.Instance.SendMessage(9007u, null);
			}
			ALAOMJGKDBI.DLODMMBEMDK(NGADOECMJMP: true);
			JHMNCBEOBDG();
		}

		public void BGEMAIPPFGA(JHJKCPNHMCB LOJNCIDDMIB)
		{
			if (LOJNCIDDMIB.OEDJAIAEONJ != null && LOJNCIDDMIB.PAPJDGEPNMB == PDADGCLFHBP.Diamond)
			{
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(3);
			}
		}

		[CompilerGenerated]
		private void LOPFLHPOFOI(GameObject MDLJCPCEJCM)
		{
			ALAOMJGKDBI.IGDAAEBMIIP.gameObject.SetActive(value: false);
			EGPFDCNCBKA(NMBFAHLNFFF: false);
		}

		[CompilerGenerated]
		private void CDCNLLOBNLF(GameObject PJIBLJBPEAO)
		{
			MDBJOEGEDNP(PKMMLDBNLIH);
		}

		private void DEEEAGKEPPE(DNJBEJGCEKM DKMPBDOFJNA)
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ > (int)checked((short)(nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}

		[CompilerGenerated]
		private void HHHNOFJBCPG(GameObject PJIBLJBPEAO)
		{
			MDBJOEGEDNP(LBMONJJLOHK);
		}

		[CompilerGenerated]
		private void CKBHAOANHIM(GameObject MDLJCPCEJCM)
		{
			NLDOADIGHNG();
		}

		[CompilerGenerated]
		private void JNBOKOOLBNI(GameObject PJIBLJBPEAO)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				_ = (byte)(-18);
				/*Error near IL_0005: Invalid branch target*/;
			}
		}

		public static void EMAHGIPEEDO(uint KOKKEMABOMA, Action KCLCLCEKNMG)
		{
			AEKEJILHEIB CS_0024_003C_003E8__locals2 = new AEKEJILHEIB();
			CS_0024_003C_003E8__locals2.jumpFunc = KCLCLCEKNMG;
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
			MessageBox.FJCKNDEFDKB(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(200), dataById.LOFOELMBDBM.EFBNCCHMFCE), (object callback) =>
			{
				CS_0024_003C_003E8__locals2.jumpFunc();
			});
		}

		[CompilerGenerated]
		private void KFLKOEIGEPC(int MDLJCPCEJCM)
		{
			AGANNOIBGGJ();
		}

		public override void CADMIGPKNIM()
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ > (int)checked((short)(nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}

		[CompilerGenerated]
		private void MKHJOPIKBII()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				_ = (byte)(-18);
				/*Error near IL_0005: Invalid branch target*/;
			}
		}

		private void NOMMNLGILGA()
		{
			PKMMLDBNLIH = (int)Singleton<MAIACLPCDLN>.Instance.AFPKAGHEDDP();
			OCBFIJCBENF = (int)Singleton<MAIACLPCDLN>.Instance.INEHBDGDOEG();
			OCBFIJCBENF = Mathf.Min(OCBFIJCBENF, PKMMLDBNLIH);
		}

		private void ONPPAIPJJDE(int DMPPOHIHHBJ)
		{
			MDBJOEGEDNP(DJFOJKKFLHG + DMPPOHIHHBJ);
		}

		[CompilerGenerated]
		private void PCFIPFPLOBA(GameObject MDLJCPCEJCM)
		{
			FGIIBPAIJIC();
		}

		public override void FALCDMCOLAO()
		{
			for (int i = 0; i < ENNLKKNAMON.Count; i++)
			{
				ENNLKKNAMON.get_Item(i).OIAPNLFMIFI.MHEEICBDOEE();
			}
			ENNLKKNAMON.Clear();
			for (int j = 0; j < LNPGJEDEMAJ.Count; j++)
			{
				LNPGJEDEMAJ.get_Item(j).MHEEICBDOEE();
			}
			LNPGJEDEMAJ.Clear();
			Singleton<MessageSystemEx>.Instance.RemoveListener(5007u, DEEEAGKEPPE);
			Singleton<MessageSystemEx>.Instance.RemoveListener(5000u, DEEEAGKEPPE);
		}

		[CompilerGenerated]
		private void DIFIIBOIEOJ(GameObject PJIBLJBPEAO)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				_ = (byte)(-18);
				/*Error near IL_0005: Invalid branch target*/;
			}
		}

		[CompilerGenerated]
		private void FBPPEEMJHBD(GameObject MDLJCPCEJCM)
		{
			if (AMEACOBEICN.PAPJDGEPNMB == PDADGCLFHBP.ControlRoom)
			{
				CKKJPBCEOIA();
			}
			else
			{
				if (Singleton<KPCJJPMADCP>.Instance.NIDEONHKDAO(AMEACOBEICN.BAGGADMOKAF.IMJMMNPMIEH, AMEACOBEICN.BAGGADMOKAF.INBEPFFJIJG))
				{
					return;
				}
				if (AMEACOBEICN.LLADJKGLLGC)
				{
					AFHGJFBBOFH(AMEACOBEICN);
				}
				else if (AMEACOBEICN.PAPJDGEPNMB == PDADGCLFHBP.Diamond)
				{
					EMAHGIPEEDO(AMEACOBEICN.OEDJAIAEONJ.IHCHOJFOAAJ, () =>
					{
						BGEMAIPPFGA(AMEACOBEICN);
					});
				}
				else if (AMEACOBEICN.PAPJDGEPNMB == PDADGCLFHBP.Item)
				{
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(225), AMEACOBEICN.OEDJAIAEONJ.LOFOELMBDBM.EFBNCCHMFCE));
				}
			}
		}

		private void BHMGLFGDPGC(JHJKCPNHMCB LOJNCIDDMIB)
		{
			if (AMEACOBEICN.OIAPNLFMIFI != null)
			{
				AMEACOBEICN.OIAPNLFMIFI.KAEKFEPMOGF(JMIBAFKJDJF: false);
			}
			LOJNCIDDMIB.OIAPNLFMIFI.KAEKFEPMOGF(JMIBAFKJDJF: true);
			AMEACOBEICN = LOJNCIDDMIB;
			NKNKCKNBOAA = LOJNCIDDMIB.JFDBEBMJNEE;
			ALAOMJGKDBI.GDKJKKNCBEH.KJKHOEOBEPE(AMEACOBEICN.PAPJDGEPNMB == PDADGCLFHBP.ControlRoom);
			if (AMEACOBEICN.PAPJDGEPNMB == PDADGCLFHBP.ControlRoom)
			{
				ALAOMJGKDBI.NJGEGOILODI.KJKHOEOBEPE(JLDANEKNAAH: false);
				ALAOMJGKDBI.KJLEGJJEJCA.gameObject.SetActive(value: false);
				ALAOMJGKDBI.MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(400185);
				ALAOMJGKDBI.CACFOENHGOB.text = HOMJKCMHFCE.OEFJKLGKDEC(400116);
				ALAOMJGKDBI.JNIFLDMOINM.KJKHOEOBEPE(JLDANEKNAAH: false);
				FKHOBNMIJOA();
				return;
			}
			ALAOMJGKDBI.CACFOENHGOB.text = HOMJKCMHFCE.OEFJKLGKDEC(1108);
			string format = HOMJKCMHFCE.OEFJKLGKDEC(203);
			ALAOMJGKDBI.MDPHBEDHNFI.text = string.Format(format, AMEACOBEICN.OEDJAIAEONJ.LOFOELMBDBM.EFBNCCHMFCE);
			string format2 = HOMJKCMHFCE.OEFJKLGKDEC(204);
			string text = $"{AMEACOBEICN.FDNGKGCIFJB.LJIKGLFJAPD:g}";
			string text2 = AMEACOBEICN.OEDJAIAEONJ.LOFOELMBDBM.EFBNCCHMFCE;
			int iNBEPFFJIJG = AMEACOBEICN.BAGGADMOKAF.INBEPFFJIJG;
			string text3 = HOMJKCMHFCE.OMFPOKKFHHO(AMEACOBEICN.BAGGADMOKAF.IMJMMNPMIEH).LOFOELMBDBM.EFBNCCHMFCE;
			ALAOMJGKDBI.JNIFLDMOINM.KJKHOEOBEPE(JLDANEKNAAH: true);
			ALAOMJGKDBI.JNIFLDMOINM.text = string.Format(format2, text, text2, iNBEPFFJIJG, text3);
			if (AMEACOBEICN.FDNGKGCIFJB.EHINOHHGOFB)
			{
				ALAOMJGKDBI.KJLEGJJEJCA.gameObject.SetActive(value: true);
				ALAOMJGKDBI.NJGEGOILODI.gameObject.SetActive(value: true);
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(AMEACOBEICN.FDNGKGCIFJB.LCHJEDDDPLP);
				ALAOMJGKDBI.GCLAMIDCKEG.sprite = APCFNMEIDEM.IDCLFCHCJHK("Icon/Item", oIJFLKHENML.HJANMMINPGN);
				ALAOMJGKDBI.ALECGJNLLNK.text = $"{AMEACOBEICN.FDNGKGCIFJB.LJIKGLFJAPD:g}";
				ALAOMJGKDBI.PGNJGOFEKHH.text = AMEACOBEICN.FDNGKGCIFJB.PKNOKCAJLJF.ToString();
			}
			else
			{
				ALAOMJGKDBI.KJLEGJJEJCA.gameObject.SetActive(value: false);
				ALAOMJGKDBI.NJGEGOILODI.gameObject.SetActive(value: false);
			}
		}

		private void PJAJDMHKDDN(int IMBDBDFDNLH)
		{
			DJFOJKKFLHG = IMBDBDFDNLH;
			ALAOMJGKDBI.LOGBNPNPLOM.value = IMBDBDFDNLH;
			if (OCBFIJCBENF == 0)
			{
				ALAOMJGKDBI.OIEFHCGAAOA.text = "0";
			}
			else
			{
				ALAOMJGKDBI.OIEFHCGAAOA.text = IMBDBDFDNLH.ToString();
			}
			ALAOMJGKDBI.DODANKLOPFJ.NPHPGCCJMMO(DJFOJKKFLHG > LBMONJJLOHK);
			ALAOMJGKDBI.BPANOBAGBLK.NPHPGCCJMMO(DJFOJKKFLHG > LBMONJJLOHK);
			ALAOMJGKDBI.MEINNPALLAK.NPHPGCCJMMO(DJFOJKKFLHG < OCBFIJCBENF);
			ALAOMJGKDBI.CHAODDJNBLM.NPHPGCCJMMO(DJFOJKKFLHG < OCBFIJCBENF);
		}

		[CompilerGenerated]
		private void ILKJGMLCLMA(int MDLJCPCEJCM)
		{
			if (MDLJCPCEJCM == -1000001)
			{
				AGANNOIBGGJ();
			}
			ALAOMJGKDBI.EKLHLCICAGO.interactable = true;
		}

		private void KAHELDHNIPB()
		{
			PGBNACGCJBD = HOMJKCMHFCE.OMFPOKKFHHO(101L);
			NOMMNLGILGA();
			ALAOMJGKDBI.LOGBNPNPLOM.interactable = OCBFIJCBENF != 0;
			if (OCBFIJCBENF == 0)
			{
				ALAOMJGKDBI.NMOACOHKBKM.text = "1";
				ALAOMJGKDBI.LOGBNPNPLOM.maxValue = 1f;
				ALAOMJGKDBI.LOGBNPNPLOM.value = 0f;
			}
			else
			{
				ALAOMJGKDBI.NMOACOHKBKM.text = OCBFIJCBENF.ToString();
				ALAOMJGKDBI.LOGBNPNPLOM.maxValue = OCBFIJCBENF;
				ALAOMJGKDBI.LOGBNPNPLOM.value = OCBFIJCBENF;
			}
			MDBJOEGEDNP(OCBFIJCBENF);
			ALAOMJGKDBI.EKLHLCICAGO.interactable = true;
		}

		public override void FAGHHFMMNLH()
		{
			FJNHIPFPBME();
			KAHELDHNIPB();
			FFEPMHOEBGL();
		}

		private void FFEPMHOEBGL()
		{
			ALAOMJGKDBI.DEECIHBJKGI.text = HOMJKCMHFCE.OEFJKLGKDEC(616);
			NOMMNLGILGA();
			if (ENNLKKNAMON.Count > 0)
			{
				KCINFCLCJNA = ENNLKKNAMON.get_Item(0);
				KCINFCLCJNA.ODCLEJNOGJF = OCBFIJCBENF;
				KCINFCLCJNA.LLADJKGLLGC = true;
				ENNLKKNAMON.set_Item(0, KCINFCLCJNA);
			}
			else
			{
				MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(ALAOMJGKDBI.ECPCOGMFEPE.GHHMGPGKEBD());
				mJHJCPICCOD.HOODHEPCCMM.SetAsFirstSibling();
				OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(FDLONCPJKKI);
				MPCAEBJJGFD mPCAEBJJGFD = new MPCAEBJJGFD();
				mPCAEBJJGFD.IMJMMNPMIEH = (int)FDLONCPJKKI;
				mPCAEBJJGFD.INBEPFFJIJG = 0;
				KCINFCLCJNA = new JHJKCPNHMCB(mJHJCPICCOD);
				KCINFCLCJNA.PKBKGFGNFBL(null, oEDJAIAEONJ, mPCAEBJJGFD, OCBFIJCBENF, LLADJKGLLGC: true, 0, 0L);
				ENNLKKNAMON.Add(KCINFCLCJNA);
			}
			KCINFCLCJNA.OIAPNLFMIFI.AGBIEHDPONB(KCINFCLCJNA.OEDJAIAEONJ, OCBFIJCBENF, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, KCINFCLCJNA.OIAPNLFMIFI.HOODHEPCCMM, () =>
			{
				BHMGLFGDPGC(KCINFCLCJNA);
			}, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			KCINFCLCJNA.OIAPNLFMIFI.ALECGJNLLNK.text = OCBFIJCBENF.ToString();
			KCINFCLCJNA.OIAPNLFMIFI.ALECGJNLLNK.color = ((OCBFIJCBENF > 0) ? OGHFECDKBND.PKJAFLNHDMA : OGHFECDKBND.PKGCJACBLPD);
			KCINFCLCJNA.OIAPNLFMIFI.DAFEIGDONAF(JMIBAFKJDJF: true);
			for (int num = 1; num <= 3; num++)
			{
				LBPJJBCLBAP CS_0024_003C_003E8__locals16 = new LBPJJBCLBAP();
				CS_0024_003C_003E8__locals16._003C_003E4__this = this;
				OIJFLKHENML oIJFLKHENML = null;
				LDLDDKKCPLH lDLDDKKCPLH = null;
				int num2 = 0;
				long num3 = 0L;
				if (num == 2)
				{
					foreach (uint item in LKPKEOCIFAI.EGFIDGNJPGB.GetDataById(170L).BJHIGAPDGBP)
					{
						num2 += Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(item, KAFGHMIAFED: true, 0L);
						EEMFKFAFAHK eEMFKFAFAHK = Singleton<EEDEOLNDCFF>.Instance.GJPKECJDIBM(item);
						if (eEMFKFAFAHK == null || eEMFKFAFAHK.FFFCOPAFPOO == null)
						{
							continue;
						}
						foreach (long item2 in eEMFKFAFAHK.FFFCOPAFPOO.FHDHKCANPLA)
						{
							if (num3 == 0L || item2 < num3)
							{
								num3 = item2;
								oIJFLKHENML = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item);
								string[] array = oIJFLKHENML.GEBMKHDCGCH.Split(FOLNGIKNDAM.BMJKGGMKMKC);
								if (array.Length >= 3)
								{
									lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.IOCJKLHPBAJ(uint.Parse(array[2]));
								}
							}
						}
					}
				}
				else
				{
					int bBHADLCJJBB = 0;
					if (num == 1)
					{
						bBHADLCJJBB = LKPKEOCIFAI.NFHGNKKDPII.PDPANCLMKOA[0];
					}
					if (num == 3)
					{
						bBHADLCJJBB = LKPKEOCIFAI.NFHGNKKDPII.PDPANCLMKOA[1];
					}
					lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.IOCJKLHPBAJ((uint)bBHADLCJJBB);
					oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(lDLDDKKCPLH.LCHJEDDDPLP);
					num2 = Singleton<EEDEOLNDCFF>.Instance.MCIMNHJEICE(lDLDDKKCPLH.LCHJEDDDPLP);
				}
				if (ENNLKKNAMON.Count > num)
				{
					CS_0024_003C_003E8__locals16.itemParam = ENNLKKNAMON.get_Item(num);
				}
				else
				{
					MJHJCPICCOD kACOAKLCHFH = new MJHJCPICCOD(ALAOMJGKDBI.ECPCOGMFEPE.GHHMGPGKEBD());
					CS_0024_003C_003E8__locals16.itemParam = new JHJKCPNHMCB(kACOAKLCHFH);
					ENNLKKNAMON.Add(CS_0024_003C_003E8__locals16.itemParam);
				}
				CS_0024_003C_003E8__locals16.itemParam.OIAPNLFMIFI.FPNPPHIPMGF(lDLDDKKCPLH != null);
				if (lDLDDKKCPLH != null)
				{
					bool flag = num2 >= lDLDDKKCPLH.LJIKGLFJAPD;
					MPCAEBJJGFD bAGGADMOKAF = lDLDDKKCPLH.HNBNOGKEIIL.get_Item(0);
					CS_0024_003C_003E8__locals16.itemParam.PKBKGFGNFBL(lDLDDKKCPLH, oIJFLKHENML, bAGGADMOKAF, num2, flag, num, num3);
					CS_0024_003C_003E8__locals16.itemParam.OIAPNLFMIFI.AGBIEHDPONB(CS_0024_003C_003E8__locals16.itemParam.OEDJAIAEONJ, num2, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, CS_0024_003C_003E8__locals16.itemParam.OIAPNLFMIFI.HOODHEPCCMM, () =>
					{
						CS_0024_003C_003E8__locals16._003C_003E4__this.BHMGLFGDPGC(CS_0024_003C_003E8__locals16.itemParam);
					}, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, CS_0024_003C_003E8__locals16.itemParam.FPBPNJPKBFG);
					CS_0024_003C_003E8__locals16.itemParam.OIAPNLFMIFI.ALECGJNLLNK.text = num2.ToString();
					CS_0024_003C_003E8__locals16.itemParam.OIAPNLFMIFI.ALECGJNLLNK.color = (flag ? OGHFECDKBND.PKJAFLNHDMA : OGHFECDKBND.PKGCJACBLPD);
					CS_0024_003C_003E8__locals16.itemParam.OIAPNLFMIFI.DAFEIGDONAF(JMIBAFKJDJF: true);
					ENNLKKNAMON.set_Item(num, CS_0024_003C_003E8__locals16.itemParam);
				}
			}
			if (OCBFIJCBENF > 0 && FJPNOLFNCLH)
			{
				NKNKCKNBOAA = 0;
				FJPNOLFNCLH = false;
			}
			if (NKNKCKNBOAA == 2 && !ENNLKKNAMON.get_Item(2).OIAPNLFMIFI.GGAMCFHBHBP())
			{
				NKNKCKNBOAA = 0;
			}
			BHMGLFGDPGC(ENNLKKNAMON.get_Item(NKNKCKNBOAA));
			if (AMEACOBEICN.OIAPNLFMIFI != null)
			{
				ALAOMJGKDBI.EBPOFLJGDIC.JDDIIOKDCEM(ALAOMJGKDBI.AKLOOBCMJHG, AMEACOBEICN.OIAPNLFMIFI.HOODHEPCCMM);
			}
		}

		public void AFHGJFBBOFH(JHJKCPNHMCB FCMKJABEDAA)
		{
			if (AMEACOBEICN.FDNGKGCIFJB.PKNOKCAJLJF == 0 && NKNKCKNBOAA == 3)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(106012));
				return;
			}
			EPLKFOJIKMA = FCMKJABEDAA;
			if (ONIPLAOGDBF(FCMKJABEDAA, FCMKJABEDAA.PAPJDGEPNMB) || FHIMPEMFNKN(FCMKJABEDAA.BAGGADMOKAF.INBEPFFJIJG))
			{
				return;
			}
			Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(FCMKJABEDAA.FDNGKGCIFJB.IHCHOJFOAAJ, 1u, (int MDLJCPCEJCM) =>
			{
				if (MDLJCPCEJCM == -1000001)
				{
					AGANNOIBGGJ();
				}
				ALAOMJGKDBI.EKLHLCICAGO.interactable = true;
			});
			ALAOMJGKDBI.EKLHLCICAGO.interactable = false;
		}

		private void NLDOADIGHNG()
		{
			if (ALAOMJGKDBI.IGDAAEBMIIP.gameObject.activeSelf)
			{
				ALAOMJGKDBI.IGDAAEBMIIP.gameObject.SetActive(value: false);
				EGPFDCNCBKA(NMBFAHLNFFF: false);
			}
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIComStaminaGetDialogV2);
		}

		private void MDBJOEGEDNP(int INBEPFFJIJG)
		{
			DJFOJKKFLHG = Mathf.Clamp(INBEPFFJIJG, LBMONJJLOHK, OCBFIJCBENF);
			PJAJDMHKDDN(DJFOJKKFLHG);
		}

		public override void HEKGDJBHLCE()
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ > (int)checked((short)(nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}

		[CompilerGenerated]
		private void HKBAIABHCAD()
		{
			BGEMAIPPFGA(AMEACOBEICN);
		}
	}

	protected class IJKKLGKIAAA : NGHJNHBHCFP
	{
		private uint BBADBPKMNDA;

		private MJHJCPICCOD IIAFALNHEHI;

		private uint KOKKEMABOMA;

		private uint KKNJLNOCKJM;

		private List<EEHABJAEJKH> LNPGJEDEMAJ = new List<EEHABJAEJKH>();

		private bool KBNLHOIIAJB;

		private void AFBNFIPKONO()
		{
			long count = LKPKEOCIFAI.AFKEKLAGAFK.Count;
			ALAOMJGKDBI.FAALMOIFKAC.PNIJEOPHBEE();
			for (int i = 0; i < count; i++)
			{
				EEHABJAEJKH eEHABJAEJKH = new EEHABJAEJKH(ALAOMJGKDBI.FAALMOIFKAC.JBJILGPFMHJ(), HAJIDHAOLJF: true);
				KLELKDHAMPG dataById = LKPKEOCIFAI.AFKEKLAGAFK.GetDataById(i + 1);
				LNPGJEDEMAJ.Add(eEHABJAEJKH);
				DJAEJHDJLKL dJAEJHDJLKL = new DJAEJHDJLKL();
				dJAEJHDJLKL.OILCAEAKEGO = (dJAEJHDJLKL.LIHGKBDLEJN = dataById.IHCHOJFOAAJ);
				using (IEnumerator<KeyValuePair<uint, uint>> enumerator = dataById.LJIKGLFJAPD.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						KeyValuePair<uint, uint> current = enumerator.Current;
						dJAEJHDJLKL.LJIKGLFJAPD = (int)current.Value;
						dJAEJHDJLKL.FNPLEGONLHE = current.Key;
					}
				}
				eEHABJAEJKH.PKBKGFGNFBL(dJAEJHDJLKL);
			}
			KBNLHOIIAJB = true;
		}

		private void FCAJNGKADOP(GameObject ILBHDFODPJI)
		{
			ALAOMJGKDBI.IGDAAEBMIIP.gameObject.SetActive(value: false);
		}

		public override void FAGHHFMMNLH()
		{
			BAPLPIKFMKH();
			BECGLGNGOJH();
			ALAOMJGKDBI.GDKJKKNCBEH.KJKHOEOBEPE(JLDANEKNAAH: false);
		}

		private void BECGLGNGOJH()
		{
			ALAOMJGKDBI.DEECIHBJKGI.text = HOMJKCMHFCE.OEFJKLGKDEC(570072);
			IIAFALNHEHI = new MJHJCPICCOD(ALAOMJGKDBI.ECPCOGMFEPE.JBJILGPFMHJ());
			ALAOMJGKDBI.KJLEGJJEJCA.KJKHOEOBEPE(JLDANEKNAAH: true);
			ALAOMJGKDBI.NJGEGOILODI.KJKHOEOBEPE(JLDANEKNAAH: true);
			NMDJHKGGDPC();
		}

		private void IFIBHFNAELA(GameObject ILBHDFODPJI)
		{
			if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(KOKKEMABOMA, 0L) < KKNJLNOCKJM)
			{
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
				MessageBox.FJCKNDEFDKB(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(200), dataById.LOFOELMBDBM.EFBNCCHMFCE), (object callback) =>
				{
					_ = 5;
					/*Error near IL_0001: Unknown opcode: 0xE6*/;
				});
				return;
			}
			Singleton<BNDNAEHHCIL>.Instance.OEGOOOCFEPO(BBADBPKMNDA, (int JENJHNLHGFO) =>
			{
				if (JENJHNLHGFO == -1000001)
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(106305));
				}
				NMDJHKGGDPC();
			});
		}

		private void FPOOHOIGMDJ(GameObject ILBHDFODPJI)
		{
			if (!KBNLHOIIAJB)
			{
				AFBNFIPKONO();
			}
			EMPLIIDCJPH();
			ALAOMJGKDBI.IGDAAEBMIIP.gameObject.SetActive(value: true);
		}

		public override void FALCDMCOLAO()
		{
			GIJKHKOKNJF();
			IIAFALNHEHI.MHEEICBDOEE();
			IIAFALNHEHI = null;
			ALAOMJGKDBI.KJLEGJJEJCA.KJKHOEOBEPE(JLDANEKNAAH: false);
			ALAOMJGKDBI.NJGEGOILODI.KJKHOEOBEPE(JLDANEKNAAH: false);
			base.FALCDMCOLAO();
		}

		private void EMPLIIDCJPH()
		{
			uint num = Singleton<BNDNAEHHCIL>.Instance.EEIKNPHLGIN(BBADBPKMNDA);
			for (int i = 0; i < LNPGJEDEMAJ.Count; i++)
			{
				if (i == num)
				{
					LNPGJEDEMAJ.get_Item(i).KHIIEJHFING();
				}
				else
				{
					LNPGJEDEMAJ.get_Item(i).OGDBCMDNAII();
				}
			}
		}

		private void GIJKHKOKNJF()
		{
			MHCKECCEIAH.DCCGIKDBLPO(ALAOMJGKDBI.GDAFPBPJKPG).onClick = null;
			MHCKECCEIAH.DCCGIKDBLPO(ALAOMJGKDBI.MKKIEBOAPAL).onClick = null;
			MHCKECCEIAH.DCCGIKDBLPO(ALAOMJGKDBI.HLBCLDBCECP).onClick = null;
			MHCKECCEIAH.DCCGIKDBLPO(ALAOMJGKDBI.EKLHLCICAGO).onClick = null;
			MHCKECCEIAH.DCCGIKDBLPO(ALAOMJGKDBI.CDMHCAJBMCM).onClick = null;
			MHCKECCEIAH.DCCGIKDBLPO(ALAOMJGKDBI.ANFPIKIKCMI).onClick = null;
		}

		private void BAPLPIKFMKH()
		{
			MHCKECCEIAH.DCCGIKDBLPO(ALAOMJGKDBI.GDAFPBPJKPG).onClick = JDCDBANLCCB;
			MHCKECCEIAH.DCCGIKDBLPO(ALAOMJGKDBI.MKKIEBOAPAL).onClick = JDCDBANLCCB;
			MHCKECCEIAH.DCCGIKDBLPO(ALAOMJGKDBI.HLBCLDBCECP).onClick = JDCDBANLCCB;
			MHCKECCEIAH.DCCGIKDBLPO(ALAOMJGKDBI.EKLHLCICAGO).onClick = IFIBHFNAELA;
			MHCKECCEIAH.DCCGIKDBLPO(ALAOMJGKDBI.CDMHCAJBMCM).onClick = FPOOHOIGMDJ;
			MHCKECCEIAH.DCCGIKDBLPO(ALAOMJGKDBI.ANFPIKIKCMI).onClick = FCAJNGKADOP;
		}

		private void NMDJHKGGDPC()
		{
			uint num = Singleton<BNDNAEHHCIL>.Instance.EEIKNPHLGIN(BBADBPKMNDA);
			uint num2 = Singleton<BNDNAEHHCIL>.Instance.IGGGDMEJHIC(BBADBPKMNDA);
			KLELKDHAMPG kLELKDHAMPG = ((num2 == 0) ? LKPKEOCIFAI.AFKEKLAGAFK.GetDataById(num) : LKPKEOCIFAI.AFKEKLAGAFK.GetDataById(num + 1));
			using (IEnumerator<KeyValuePair<uint, uint>> enumerator = kLELKDHAMPG.LJIKGLFJAPD.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					KeyValuePair<uint, uint> current = enumerator.Current;
					KOKKEMABOMA = current.Key;
					KKNJLNOCKJM = current.Value;
				}
			}
			if (KOKKEMABOMA != 0)
			{
				IIAFALNHEHI.OEFDOBHINHI(KOKKEMABOMA, (int)KKNJLNOCKJM, 0L, NNDHIEINDCA: true);
				IIAFALNHEHI.NKKEJDKGIKJ(JJBLGHEKMCD: true);
				IIAFALNHEHI.KAEKFEPMOGF(JMIBAFKJDJF: true);
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
				ALAOMJGKDBI.MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(570073, dataById.LOFOELMBDBM.EFBNCCHMFCE);
				ALAOMJGKDBI.JNIFLDMOINM.text = HOMJKCMHFCE.OEFJKLGKDEC(570074, dataById.LOFOELMBDBM.EFBNCCHMFCE, KKNJLNOCKJM);
				ALAOMJGKDBI.PGNJGOFEKHH.text = num2.ToString();
				ALAOMJGKDBI.ALECGJNLLNK.text = $"{KKNJLNOCKJM:g}";
				ALAOMJGKDBI.GCLAMIDCKEG.sprite = APCFNMEIDEM.NKNPPPJIJLH(KOKKEMABOMA);
			}
		}

		public static IJKKLGKIAAA CPHAJOBJLKL(uint BBADBPKMNDA)
		{
			return new IJKKLGKIAAA
			{
				BBADBPKMNDA = BBADBPKMNDA
			};
		}

		[CompilerGenerated]
		private void NENFMBJJJAL(int JENJHNLHGFO)
		{
			if (JENJHNLHGFO == -1000001)
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(106305));
			}
			NMDJHKGGDPC();
		}

		private void JDCDBANLCCB(GameObject ILBHDFODPJI)
		{
			ALAOMJGKDBI.OBBAHOMKLNP();
		}
	}

	private NGHJNHBHCFP JADIJLMKGDF;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MKKIEBOAPAL;

	private Button EKLHLCICAGO;

	private Button HLBCLDBCECP;

	private Text MDPHBEDHNFI;

	private Text JNIFLDMOINM;

	private RectTransform KJLEGJJEJCA;

	private Image GCLAMIDCKEG;

	private Text ALECGJNLLNK;

	private Button CDMHCAJBMCM;

	private RectTransform IGDAAEBMIIP;

	private ScrollListChild FAALMOIFKAC;

	private Button ANFPIKIKCMI;

	private Text PGNJGOFEKHH;

	private RectTransform NJGEGOILODI;

	private ScrollListChild ECPCOGMFEPE;

	private RectTransform HFGHFMJGDEH;

	private RectTransform GDKJKKNCBEH;

	private Text OIEFHCGAAOA;

	private Button BPANOBAGBLK;

	private Button DODANKLOPFJ;

	private Button MEINNPALLAK;

	private Button CHAODDJNBLM;

	private Text IEPKCLBBHAJ;

	private Text NMOACOHKBKM;

	private Slider LOGBNPNPLOM;

	private Text CACFOENHGOB;

	private Text DEECIHBJKGI;

	private RectTransform KICOBOIAPDE;

	private RectTransform FBMAMKMPLDP;

	private RectTransform AKLOOBCMJHG;

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		JADIJLMKGDF.HEIOIBOCHLK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		JADIJLMKGDF.CBNHIAGIGNK();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		JADIJLMKGDF.CADMIGPKNIM();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		JADIJLMKGDF.HEKGDJBHLCE();
	}

	protected override void FALCDMCOLAO()
	{
		JADIJLMKGDF.FALCDMCOLAO();
		base.FALCDMCOLAO();
	}

	public AOPBACNDFBG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is JJADPLHGAKF { EAKLFKIJAPM: var eAKLFKIJAPM } jJADPLHGAKF)
		{
			if (eAKLFKIJAPM != INOMPKHICHB.Stamina && eAKLFKIJAPM == INOMPKHICHB.WorldBossTicket)
			{
				JADIJLMKGDF = IJKKLGKIAAA.CPHAJOBJLKL(jJADPLHGAKF.JPPDLEADKEK);
			}
			else
			{
				JADIJLMKGDF = new CIBKCDPDEEM();
			}
		}
		else
		{
			JADIJLMKGDF = new CIBKCDPDEEM();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MKKIEBOAPAL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close1");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
		KJLEGJJEJCA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Btn");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		CDMHCAJBMCM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Info");
		IGDAAEBMIIP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PriceDetails");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		ANFPIKIKCMI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Info1");
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		NJGEGOILODI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextNum");
		ECPCOGMFEPE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content1");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		GDKJKKNCBEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PurchaseQuantity");
		OIEFHCGAAOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CompoundNum");
		BPANOBAGBLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Minimum");
		DODANKLOPFJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Reduce");
		MEINNPALLAK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Increase");
		CHAODDJNBLM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Maximum");
		IEPKCLBBHAJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MinNum");
		NMOACOHKBKM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MaxNum");
		LOGBNPNPLOM = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_Slider");
		CACFOENHGOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num2");
		DEECIHBJKGI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DialogTitle");
		KICOBOIAPDE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PsIncrease");
		FBMAMKMPLDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PsReduce");
		AKLOOBCMJHG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NavGrid");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JADIJLMKGDF.ALAOMJGKDBI = this;
		JADIJLMKGDF.FAGHHFMMNLH();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
		JADIJLMKGDF.IAADGMJOODK();
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		JADIJLMKGDF.MHEEICBDOEE();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		JADIJLMKGDF.LKOLLIOIEBI();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		JADIJLMKGDF.ALOHINJCNFG();
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Logic.Oversea;
using GF2.Message;
using GF2.SDK;
using GF2.UI;
using MICASDK;
using Playstation.SDKBridge;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PMFKKOLKOEO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private interface LJBMNIJCHKH
	{
		void FJCKNDEFDKB();

		void Update();

		void JEADCDLBMBI(bool NJJPPEKFIEA);

		void BNMIMODLHDJ();

		void GCOIBHGFMOC();

		void JNCHBEHOKEL(PKPHAFMGFLC KNPPFIOIELF, bool AOLPHBJAMHO);
	}

	private class DHFOMLDEJJI : LJBMNIJCHKH
	{
		private PMFKKOLKOEO MPAEEPBKAFK;

		private List<LDLDDKKCPLH> HCDDIKDIDEB;

		private List<LDLDDKKCPLH> KFLBMPJKJEL;

		private readonly List<DDCPEDLPMMF> MNDKPFLPNIF = new List<DDCPEDLPMMF>();

		private global::LGNCCELJDJA<LDLDDKKCPLH> OIPDCCINAEA;

		private global::KKOINPFMOIF<LDLDDKKCPLH> LDKFAALMELB;

		private global::MBKFJEICOHH<LDLDDKKCPLH> HHGJGKPMJKE;

		private void IPPHGLHMOEI(bool AOLPHBJAMHO)
		{
			HHGJGKPMJKE.GMFJBJADNIP(HCDDIKDIDEB, KFLBMPJKJEL);
			LDKFAALMELB.JDFJOKBIIHK(KFLBMPJKJEL);
			MPAEEPBKAFK.EPMPLPGCNAN.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			int num = 0;
			foreach (LDLDDKKCPLH item in KFLBMPJKJEL)
			{
				if (item.AOJLKMGGJCD())
				{
					MPAEEPBKAFK.EPMPLPGCNAN.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
					num++;
					DDCPEDLPMMF dDCPEDLPMMF;
					if (MNDKPFLPNIF.Count < num)
					{
						dDCPEDLPMMF = new DDCPEDLPMMF(MPAEEPBKAFK.EPCALAJDNLA.transform);
						MNDKPFLPNIF.Add(dDCPEDLPMMF);
					}
					else
					{
						dDCPEDLPMMF = MNDKPFLPNIF.get_Item(num - 1);
					}
					dDCPEDLPMMF.AGHHMENBCAK(IDJOLHPECMD: true);
					dDCPEDLPMMF.PKBKGFGNFBL(item);
				}
			}
			for (int i = num; i < MNDKPFLPNIF.Count; i++)
			{
				MNDKPFLPNIF.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
			}
			if (AOLPHBJAMHO)
			{
				MPAEEPBKAFK.EPCALAJDNLA.GetComponent<AutoScrollFade>().enabled = false;
				MPAEEPBKAFK.EPCALAJDNLA.GetComponent<AutoScrollFade>().enabled = true;
			}
		}

		public void BNMIMODLHDJ()
		{
			MPAEEPBKAFK.JPLMDNAPDAE.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (OIPDCCINAEA != null)
			{
				OIPDCCINAEA.MHEEICBDOEE();
				MPAEEPBKAFK.KOEMFPAPADA.HPHCNHJIOMP(OIPDCCINAEA.IIOABMACGMK);
				OIPDCCINAEA = null;
			}
			MPAEEPBKAFK.FGPPPHHFMNE.KJKHOEOBEPE(JLDANEKNAAH: false);
		}

		private void HECFNGJOAJM()
		{
			IPPHGLHMOEI(AOLPHBJAMHO: true);
		}

		public void JNCHBEHOKEL(PKPHAFMGFLC KNPPFIOIELF, bool AOLPHBJAMHO)
		{
			HCDDIKDIDEB.Clear();
			Singleton<OILGONAIODM>.Instance.LDNJGIMCPKE(KNPPFIOIELF.IHCHOJFOAAJ, HCDDIKDIDEB);
			IPPHGLHMOEI(AOLPHBJAMHO);
		}

		public void Update()
		{
			foreach (DDCPEDLPMMF item in MNDKPFLPNIF)
			{
				if (item.IIOABMACGMK.gameObject.activeInHierarchy)
				{
					item.Update();
				}
			}
		}

		public void FJCKNDEFDKB()
		{
			MPAEEPBKAFK.JPLMDNAPDAE.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (OIPDCCINAEA == null)
			{
				OIPDCCINAEA = new global::LGNCCELJDJA<LDLDDKKCPLH>(MPAEEPBKAFK.KOEMFPAPADA.JBJILGPFMHJ());
				OIPDCCINAEA.NAFGAOGMPCM(HHGJGKPMJKE);
				OIPDCCINAEA.PJPEGLDDFMD(LDKFAALMELB);
				OIPDCCINAEA.EFJIODBJOIO(ENKHOOOFNMP: true);
				OIPDCCINAEA.NKLIGFJCJCC(HECFNGJOAJM);
			}
			MPAEEPBKAFK.FGPPPHHFMNE.KJKHOEOBEPE(JLDANEKNAAH: true);
		}

		public DHFOMLDEJJI(PMFKKOLKOEO IIHMKDNGOAA)
		{
			MPAEEPBKAFK = IIHMKDNGOAA;
			HCDDIKDIDEB = new List<LDLDDKKCPLH>(50);
			KFLBMPJKJEL = new List<LDLDDKKCPLH>(50);
			HHGJGKPMJKE = NAIEHFICACK.EHENBDNOBGH();
			LDKFAALMELB = new global::KKOINPFMOIF<LDLDDKKCPLH>();
			LDKFAALMELB.OMFFJCOCGIF(new EIEEPEOJALF());
			LDKFAALMELB.OMFFJCOCGIF(new IHPOFGKHLIB());
		}

		public void JEADCDLBMBI(bool NJJPPEKFIEA)
		{
			for (int i = 0; i < MNDKPFLPNIF.Count; i++)
			{
				MNDKPFLPNIF.get_Item(i).PPIEEMDKCIG(NJJPPEKFIEA);
			}
		}

		public void GCOIBHGFMOC()
		{
			foreach (DDCPEDLPMMF item in MNDKPFLPNIF)
			{
				item.MHEEICBDOEE();
			}
			MNDKPFLPNIF.Clear();
		}
	}

	private class CKNAHKKBDFH : LJBMNIJCHKH
	{
		private PMFKKOLKOEO MPAEEPBKAFK;

		private readonly List<CLHCJFDJOKG> EHGPIAELBFH = new List<CLHCJFDJOKG>();

		public CKNAHKKBDFH(PMFKKOLKOEO IIHMKDNGOAA)
		{
			MPAEEPBKAFK = IIHMKDNGOAA;
		}

		public void BNMIMODLHDJ()
		{
			MPAEEPBKAFK.FHBBGIPLPIE.KJKHOEOBEPE(JLDANEKNAAH: false);
		}

		private void IBHCOAFOJMJ()
		{
			foreach (CLHCJFDJOKG item in EHGPIAELBFH)
			{
				item.MHEEICBDOEE();
			}
			EHGPIAELBFH.Clear();
			MPAEEPBKAFK.NNBDHNNMMDB.PNIJEOPHBEE();
		}

		public void JNCHBEHOKEL(PKPHAFMGFLC KNPPFIOIELF, bool AOLPHBJAMHO)
		{
			MPAEEPBKAFK.HCMICCPDHME();
			List<LDLDDKKCPLH> list = Singleton<OILGONAIODM>.Instance.LDNJGIMCPKE(KNPPFIOIELF.IHCHOJFOAAJ);
			int num = 0;
			for (int i = 0; i < list.Count; i++)
			{
				LDLDDKKCPLH lDLDDKKCPLH = list.get_Item(i);
				if (lDLDDKKCPLH.AOJLKMGGJCD())
				{
					CLHCJFDJOKG cLHCJFDJOKG;
					if (EHGPIAELBFH.Count <= num)
					{
						cLHCJFDJOKG = new CLHCJFDJOKG();
						cLHCJFDJOKG.OKOFIGHNBCJ(MPAEEPBKAFK.NNBDHNNMMDB.JBJILGPFMHJ());
						EHGPIAELBFH.Add(cLHCJFDJOKG);
					}
					else
					{
						cLHCJFDJOKG = EHGPIAELBFH.get_Item(num);
					}
					cLHCJFDJOKG.AGHHMENBCAK(IDJOLHPECMD: true);
					cLHCJFDJOKG.PKBKGFGNFBL(lDLDDKKCPLH);
					cLHCJFDJOKG.JEADCDLBMBI(MPAEEPBKAFK.OABJAOECNNF.JPCDKDEOKMG.MDDMEIPDLPC);
					cLHCJFDJOKG.IONGEMLGIAF(MPAEEPBKAFK.KEPLNHLKNDE, MPAEEPBKAFK.OABJAOECNNF.CDDJKLOJGNF);
					num++;
				}
			}
			for (int j = num; j < EHGPIAELBFH.Count; j++)
			{
				EHGPIAELBFH.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
			}
			if (AOLPHBJAMHO)
			{
				MPAEEPBKAFK.NNBDHNNMMDB.GetComponent<MonoScrollerFadeManager>().DHDDIAKBKOB();
			}
		}

		public void JEADCDLBMBI(bool NJJPPEKFIEA)
		{
			foreach (CLHCJFDJOKG item in EHGPIAELBFH)
			{
				if (item.IIOABMACGMK.gameObject.activeInHierarchy)
				{
					item.JEADCDLBMBI(NJJPPEKFIEA);
				}
			}
		}

		public void FJCKNDEFDKB()
		{
			MPAEEPBKAFK.FHBBGIPLPIE.KJKHOEOBEPE(JLDANEKNAAH: true);
		}

		public void Update()
		{
			foreach (CLHCJFDJOKG item in EHGPIAELBFH)
			{
				if (item.IIOABMACGMK.gameObject.activeInHierarchy)
				{
					item.Update();
				}
			}
		}

		public void GCOIBHGFMOC()
		{
			IBHCOAFOJMJ();
		}
	}

	private class PKIJAKLELNI : LJBMNIJCHKH
	{
		[CompilerGenerated]
		private sealed class GICDBAHLGKJ
		{
			public uint curSelGoodId;

			internal bool EDKMKCDDGCE(IIHNGOPIDJO i)
			{
				return i.JPCDKDEOKMG.IHCHOJFOAAJ == curSelGoodId;
			}

			public GICDBAHLGKJ()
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

		[CompilerGenerated]
		private sealed class NFGINKIEKHN
		{
			public PKIJAKLELNI _003C_003E4__this;

			public string actionName;

			public string commanderName;

			internal void EPJFMMHGGCP(string path, UnityEngine.Object o, object u)
			{
				GameObject gameObject = (GameObject)o;
				if (gameObject == null)
				{
					return;
				}
				if (_003C_003E4__this.KCMAEDIOHGD != actionName || _003C_003E4__this.MPAEEPBKAFK.DBLOJELNLHO == null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
					return;
				}
				_003C_003E4__this.LHMIJKELHEO = gameObject;
				gameObject.transform.SetParent(_003C_003E4__this.MPAEEPBKAFK.DBLOJELNLHO, worldPositionStays: false);
				gameObject.transform.localPosition = Vector3.zero;
				GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
				if (component != null)
				{
					component.DFGBMGNIAOB(NMBFAHLNFFF: true);
					component.PBEDHJLFBHF(commanderName);
					component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
					component.GCOMOJDHOPL(IGFSpine.PPLAIOHHFIO.Left);
					component.PADJHECFOCO(1, actionName, EIJJJNEBLLN: true);
					component.FANBMNGPLKC();
				}
				gameObject.SetActive(value: true);
			}

			public NFGINKIEKHN()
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

		[CompilerGenerated]
		private sealed class CMEKKAKJHNH
		{
			public PKIJAKLELNI _003C_003E4__this;

			public uint gunId;

			public string spineName;

			public CMEKKAKJHNH()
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
				if (_003C_003E4__this.BBIHKILLCAL != gunId || _003C_003E4__this.MPAEEPBKAFK.COMGLAIDAGE == null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
					return;
				}
				_003C_003E4__this.AGBCDJDIBMF = gameObject;
				gameObject.transform.SetParent(_003C_003E4__this.MPAEEPBKAFK.COMGLAIDAGE, worldPositionStays: false);
				gameObject.transform.localPosition = Vector3.zero;
				GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
				if (component != null)
				{
					component.DFGBMGNIAOB(NMBFAHLNFFF: true);
					component.PBEDHJLFBHF(spineName);
					component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
					component.FANBMNGPLKC();
				}
				gameObject.SetActive(value: true);
			}
		}

		private PMFKKOLKOEO MPAEEPBKAFK;

		private IIHNGOPIDJO INKECIFALIC;

		private DKBMFDCACEH GFEEFELCGOK;

		private readonly List<IIHNGOPIDJO> NGLKNLBDJOK = new List<IIHNGOPIDJO>();

		private GameObject LHMIJKELHEO;

		private GameObject AGBCDJDIBMF;

		private string KCMAEDIOHGD;

		private uint BBIHKILLCAL;

		public PKIJAKLELNI(PMFKKOLKOEO IIHMKDNGOAA)
		{
			MPAEEPBKAFK = IIHMKDNGOAA;
			ButtonEventTriggerListener.GMBACJEEACH(MPAEEPBKAFK.EOCKJKINMKH).onClick = (GameObject PJIBLJBPEAO) =>
			{
				if (INKECIFALIC != null)
				{
					INKECIFALIC.BAKJLBOOAIM();
				}
			};
		}

		public void BNMIMODLHDJ()
		{
			MPAEEPBKAFK.NHNLJLOENDO.KJKHOEOBEPE(JLDANEKNAAH: false);
			foreach (IIHNGOPIDJO item in NGLKNLBDJOK)
			{
				item.AGHHMENBCAK(IDJOLHPECMD: false);
			}
		}

		public void GCOIBHGFMOC()
		{
			DJCEPCFJPAP();
		}

		private void IOPBGGCBCPM(uint GLMHFKJLMDP)
		{
			CMEKKAKJHNH CS_0024_003C_003E8__locals14 = new CMEKKAKJHNH();
			CS_0024_003C_003E8__locals14._003C_003E4__this = this;
			CS_0024_003C_003E8__locals14.gunId = GLMHFKJLMDP;
			if (BBIHKILLCAL == CS_0024_003C_003E8__locals14.gunId)
			{
				return;
			}
			if (AGBCDJDIBMF != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AGBCDJDIBMF);
				AGBCDJDIBMF = null;
			}
			BBIHKILLCAL = CS_0024_003C_003E8__locals14.gunId;
			if (CS_0024_003C_003E8__locals14.gunId == 0)
			{
				return;
			}
			uint num = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(CS_0024_003C_003E8__locals14.gunId).HFEHAIICHFN;
			CS_0024_003C_003E8__locals14.spineName = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(num).ENLMGGLOEFO;
			Singleton<JIHMNDGPNMF>.Instance.FNKKNOJAHDD(CS_0024_003C_003E8__locals14.spineName, (string path, UnityEngine.Object o, object u) =>
			{
				GameObject gameObject = (GameObject)o;
				if (!(gameObject == null))
				{
					if (CS_0024_003C_003E8__locals14._003C_003E4__this.BBIHKILLCAL != CS_0024_003C_003E8__locals14.gunId || CS_0024_003C_003E8__locals14._003C_003E4__this.MPAEEPBKAFK.COMGLAIDAGE == null)
					{
						Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
					}
					else
					{
						CS_0024_003C_003E8__locals14._003C_003E4__this.AGBCDJDIBMF = gameObject;
						gameObject.transform.SetParent(CS_0024_003C_003E8__locals14._003C_003E4__this.MPAEEPBKAFK.COMGLAIDAGE, worldPositionStays: false);
						gameObject.transform.localPosition = Vector3.zero;
						GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
						if (component != null)
						{
							component.DFGBMGNIAOB(NMBFAHLNFFF: true);
							component.PBEDHJLFBHF(CS_0024_003C_003E8__locals14.spineName);
							component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
							component.FANBMNGPLKC();
						}
						gameObject.SetActive(value: true);
					}
				}
			});
		}

		private void ECGLGONCHLD(string FOFIMHJHAOL)
		{
			NFGINKIEKHN CS_0024_003C_003E8__locals13 = new NFGINKIEKHN();
			CS_0024_003C_003E8__locals13._003C_003E4__this = this;
			CS_0024_003C_003E8__locals13.actionName = FOFIMHJHAOL;
			if (KCMAEDIOHGD == CS_0024_003C_003E8__locals13.actionName)
			{
				return;
			}
			if (LHMIJKELHEO != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LHMIJKELHEO);
				LHMIJKELHEO = null;
			}
			KCMAEDIOHGD = CS_0024_003C_003E8__locals13.actionName;
			CS_0024_003C_003E8__locals13.commanderName = ((Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Male) ? "Player_M" : "Player_F");
			Singleton<JIHMNDGPNMF>.Instance.FNKKNOJAHDD(CS_0024_003C_003E8__locals13.commanderName, (string path, UnityEngine.Object o, object u) =>
			{
				GameObject gameObject = (GameObject)o;
				if (!(gameObject == null))
				{
					if (CS_0024_003C_003E8__locals13._003C_003E4__this.KCMAEDIOHGD != CS_0024_003C_003E8__locals13.actionName || CS_0024_003C_003E8__locals13._003C_003E4__this.MPAEEPBKAFK.DBLOJELNLHO == null)
					{
						Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
					}
					else
					{
						CS_0024_003C_003E8__locals13._003C_003E4__this.LHMIJKELHEO = gameObject;
						gameObject.transform.SetParent(CS_0024_003C_003E8__locals13._003C_003E4__this.MPAEEPBKAFK.DBLOJELNLHO, worldPositionStays: false);
						gameObject.transform.localPosition = Vector3.zero;
						GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
						if (component != null)
						{
							component.DFGBMGNIAOB(NMBFAHLNFFF: true);
							component.PBEDHJLFBHF(CS_0024_003C_003E8__locals13.commanderName);
							component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
							component.GCOMOJDHOPL(IGFSpine.PPLAIOHHFIO.Left);
							component.PADJHECFOCO(1, CS_0024_003C_003E8__locals13.actionName, EIJJJNEBLLN: true);
							component.FANBMNGPLKC();
						}
						gameObject.SetActive(value: true);
					}
				}
			});
		}

		private void DJCEPCFJPAP()
		{
			if (LHMIJKELHEO != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LHMIJKELHEO);
				LHMIJKELHEO = null;
			}
			KCMAEDIOHGD = null;
			if (AGBCDJDIBMF != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AGBCDJDIBMF);
				AGBCDJDIBMF = null;
			}
			BBIHKILLCAL = 0u;
		}

		private void FEINPGFDGFK(IIHNGOPIDJO OIAPNLFMIFI)
		{
			MPAEEPBKAFK.BHOMPMDIBLD.KJKHOEOBEPE(JLDANEKNAAH: false);
			MPAEEPBKAFK.BHOMPMDIBLD.KJKHOEOBEPE(JLDANEKNAAH: true);
			LDLDDKKCPLH jPCDKDEOKMG = OIAPNLFMIFI.JPCDKDEOKMG;
			KHLHEMECDPM kHLHEMECDPM = OIAPNLFMIFI.JPCDKDEOKMG.NDNLKANMBJF();
			GFEEFELCGOK = new DKBMFDCACEH(MPAEEPBKAFK.IIGOKPJENCM);
			GFEEFELCGOK.PKBKGFGNFBL(jPCDKDEOKMG);
			MPAEEPBKAFK.DJPKMMGPJKO.text = jPCDKDEOKMG.LOFOELMBDBM;
			MPAEEPBKAFK.JHGKNMDHPNJ.text = jPCDKDEOKMG.JNKJGPLPKNN;
			MPAEEPBKAFK.LOICGDOPMGM.PNIJEOPHBEE();
			foreach (MPCAEBJJGFD item in jPCDKDEOKMG.HNBNOGKEIIL)
			{
				new MJHJCPICCOD(MPAEEPBKAFK.LOICGDOPMGM.JBJILGPFMHJ()).OEFDOBHINHI((uint)item.IMJMMNPMIEH, item.INBEPFFJIJG, 0L);
			}
			uint num = kHLHEMECDPM.ADMFKLMEHJJ;
			MPAEEPBKAFK.FNEGFDOANND.KJKHOEOBEPE(num != 0);
			if (num != 0)
			{
				uint num2 = kHLHEMECDPM.LIEJAKDPGMJ;
				uint num3 = ((kHLHEMECDPM.ADMFKLMEHJJ >= jPCDKDEOKMG.JFJCAGEAKFK) ? (kHLHEMECDPM.ADMFKLMEHJJ - jPCDKDEOKMG.JFJCAGEAKFK) : 0u);
				switch (num2)
				{
				case 1u:
					MPAEEPBKAFK.LFBHHHBMCDE.text = HOMJKCMHFCE.CEKDGPMKOLP(450036, $"{num3}/{kHLHEMECDPM.ADMFKLMEHJJ}");
					break;
				case 2u:
					MPAEEPBKAFK.LFBHHHBMCDE.text = HOMJKCMHFCE.CEKDGPMKOLP(450035, $"{num3}/{kHLHEMECDPM.ADMFKLMEHJJ}");
					break;
				case 3u:
					MPAEEPBKAFK.LFBHHHBMCDE.text = HOMJKCMHFCE.CEKDGPMKOLP(450034, $"{num3}/{kHLHEMECDPM.ADMFKLMEHJJ}");
					break;
				default:
					MPAEEPBKAFK.LFBHHHBMCDE.text = HOMJKCMHFCE.CEKDGPMKOLP(106050, $"{num3}/{kHLHEMECDPM.ADMFKLMEHJJ}");
					break;
				}
			}
			JDJKFDGCPJN jDJKFDGCPJN = jPCDKDEOKMG.HMOKBLLDINC();
			if (jDJKFDGCPJN.CFACBHFGIJJ)
			{
				MPAEEPBKAFK.MPCONKOCIIJ.KJKHOEOBEPE(jDJKFDGCPJN.FPBDBBMMKPM);
				MPAEEPBKAFK.MPCONKOCIIJ.text = jDJKFDGCPJN.PBLEOLLEPFM;
				MPAEEPBKAFK.JKKMHPFMMHP.text = jDJKFDGCPJN.EHEDKCFBMOH;
			}
			bool flag = jPCDKDEOKMG.NGIAOPAAMNG();
			bool flag2 = jPCDKDEOKMG.NABCGPPIHOL();
			MPAEEPBKAFK.EOCKJKINMKH.KJKHOEOBEPE(!flag && !flag2);
			MPAEEPBKAFK.CANAMPENKBE.KJKHOEOBEPE(flag | flag2);
			if (!MFOJJCADFLK.FNGCCMMKDEK(kHLHEMECDPM.KKIKNLKONCO))
			{
				MPAEEPBKAFK.KHAJGIIAPPG.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Store/Letter/" + kHLHEMECDPM.KKIKNLKONCO);
			}
			if (!MFOJJCADFLK.FNGCCMMKDEK(kHLHEMECDPM.EILNLHFLFDP))
			{
				MPAEEPBKAFK.DBLOJELNLHO.KJKHOEOBEPE(JLDANEKNAAH: true);
				ECGLGONCHLD(kHLHEMECDPM.EILNLHFLFDP);
			}
			else
			{
				MPAEEPBKAFK.DBLOJELNLHO.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			if (kHLHEMECDPM.FCBMJCOKBFG != 0)
			{
				MPAEEPBKAFK.COMGLAIDAGE.KJKHOEOBEPE(JLDANEKNAAH: true);
				IOPBGGCBCPM(kHLHEMECDPM.FCBMJCOKBFG);
			}
			else
			{
				MPAEEPBKAFK.COMGLAIDAGE.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}

		public void FJCKNDEFDKB()
		{
			MPAEEPBKAFK.NHNLJLOENDO.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (INKECIFALIC != null)
			{
				INKECIFALIC.NKKEJDKGIKJ(GFDABLKFBKG: false);
				INKECIFALIC = null;
			}
		}

		private void INMAMLDLHFK(IIHNGOPIDJO OIAPNLFMIFI)
		{
			if (INKECIFALIC != null)
			{
				INKECIFALIC.NKKEJDKGIKJ(GFDABLKFBKG: false);
			}
			INKECIFALIC = OIAPNLFMIFI;
			OIAPNLFMIFI.NKKEJDKGIKJ(GFDABLKFBKG: true);
			FEINPGFDGFK(OIAPNLFMIFI);
		}

		public void JNCHBEHOKEL(PKPHAFMGFLC KNPPFIOIELF, bool AOLPHBJAMHO)
		{
			GICDBAHLGKJ CS_0024_003C_003E8__locals3 = new GICDBAHLGKJ();
			CS_0024_003C_003E8__locals3.curSelGoodId = INKECIFALIC?.JPCDKDEOKMG?.IHCHOJFOAAJ ?? 0;
			List<LDLDDKKCPLH> list = Singleton<OILGONAIODM>.Instance.LDNJGIMCPKE(KNPPFIOIELF.IHCHOJFOAAJ);
			int num = 0;
			List<IIHNGOPIDJO> list2 = new List<IIHNGOPIDJO>();
			for (int i = 0; i < list.Count; i++)
			{
				LDLDDKKCPLH lDLDDKKCPLH = list.get_Item(i);
				if (lDLDDKKCPLH.AOJLKMGGJCD())
				{
					IIHNGOPIDJO iIHNGOPIDJO;
					if (NGLKNLBDJOK.Count <= num)
					{
						iIHNGOPIDJO = new IIHNGOPIDJO(MPAEEPBKAFK.JKGFHJNDBJI.GHHMGPGKEBD(), INMAMLDLHFK);
						NGLKNLBDJOK.Add(iIHNGOPIDJO);
					}
					else
					{
						iIHNGOPIDJO = NGLKNLBDJOK.get_Item(num);
					}
					list2.Add(iIHNGOPIDJO);
					iIHNGOPIDJO.AGHHMENBCAK(IDJOLHPECMD: true);
					iIHNGOPIDJO.PKBKGFGNFBL(lDLDDKKCPLH);
					iIHNGOPIDJO.JEADCDLBMBI(MPAEEPBKAFK.OABJAOECNNF.JPCDKDEOKMG.MDDMEIPDLPC);
					iIHNGOPIDJO.IONGEMLGIAF(MPAEEPBKAFK.KEPLNHLKNDE, MPAEEPBKAFK.OABJAOECNNF.CDDJKLOJGNF);
					num++;
				}
			}
			for (int j = num; j < NGLKNLBDJOK.Count; j++)
			{
				NGLKNLBDJOK.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
			}
			if (list2.Count <= 0)
			{
				return;
			}
			if (CS_0024_003C_003E8__locals3.curSelGoodId != 0)
			{
				INMAMLDLHFK(list2.Find((IIHNGOPIDJO iIHNGOPIDJO2) => iIHNGOPIDJO2.JPCDKDEOKMG.IHCHOJFOAAJ == CS_0024_003C_003E8__locals3.curSelGoodId) ?? list2.get_Item(0));
			}
			else
			{
				INMAMLDLHFK(list2.get_Item(0));
			}
		}

		public void JEADCDLBMBI(bool NJJPPEKFIEA)
		{
			foreach (IIHNGOPIDJO item in NGLKNLBDJOK)
			{
				if (item.IIOABMACGMK.gameObject.activeInHierarchy)
				{
					item.JEADCDLBMBI(NJJPPEKFIEA);
				}
			}
		}

		[CompilerGenerated]
		private void DDNIAJLAHML(GameObject PJIBLJBPEAO)
		{
			if (INKECIFALIC != null)
			{
				INKECIFALIC.BAKJLBOOAIM();
			}
		}

		public void Update()
		{
			foreach (IIHNGOPIDJO item in NGLKNLBDJOK)
			{
				if (item.IIOABMACGMK.gameObject.activeInHierarchy)
				{
					item.Update();
				}
			}
			if (GFEEFELCGOK != null && GFEEFELCGOK.IIOABMACGMK.gameObject.activeInHierarchy)
			{
				GFEEFELCGOK.Update();
			}
		}
	}

	private class CPMICMPHBMC : LJBMNIJCHKH
	{
		private PMFKKOLKOEO MPAEEPBKAFK;

		private KMONDOBFCNM AJEONMAALPB;

		private KABNCHHAKJF CACNJDMEDIE;

		private readonly List<CLHCJFDJOKG> EHGPIAELBFH = new List<CLHCJFDJOKG>();

		public void BNMIMODLHDJ()
		{
			MPAEEPBKAFK.EMNKHHKHDEM.KJKHOEOBEPE(JLDANEKNAAH: false);
			AJEONMAALPB.AGHHMENBCAK(IDJOLHPECMD: false);
		}

		private void IBHCOAFOJMJ()
		{
			if (CACNJDMEDIE == null)
			{
				return;
			}
			foreach (CLHCJFDJOKG item in EHGPIAELBFH)
			{
				item.MHEEICBDOEE();
			}
			EHGPIAELBFH.Clear();
			CACNJDMEDIE.JHPGPJDEJBC().PNIJEOPHBEE();
		}

		public void JEADCDLBMBI(bool NJJPPEKFIEA)
		{
			foreach (CLHCJFDJOKG item in EHGPIAELBFH)
			{
				if (item.IIOABMACGMK.gameObject.activeInHierarchy)
				{
					item.JEADCDLBMBI(NJJPPEKFIEA);
				}
			}
		}

		public CPMICMPHBMC(PMFKKOLKOEO IIHMKDNGOAA)
		{
			MPAEEPBKAFK = IIHMKDNGOAA;
			AJEONMAALPB = new KMONDOBFCNM(MPAEEPBKAFK.BAAHOJJIHEH);
			AJEONMAALPB.AGHHMENBCAK(IDJOLHPECMD: false);
		}

		public void JNCHBEHOKEL(PKPHAFMGFLC KNPPFIOIELF, bool AOLPHBJAMHO)
		{
			MPAEEPBKAFK.HCMICCPDHME();
			List<LDLDDKKCPLH> list = Singleton<OILGONAIODM>.Instance.LDNJGIMCPKE(KNPPFIOIELF.IHCHOJFOAAJ);
			int num = 0;
			for (int i = 0; i < list.Count; i++)
			{
				LDLDDKKCPLH lDLDDKKCPLH = list.get_Item(i);
				if (lDLDDKKCPLH.AOJLKMGGJCD())
				{
					CLHCJFDJOKG cLHCJFDJOKG;
					if (EHGPIAELBFH.Count <= num)
					{
						cLHCJFDJOKG = new CLHCJFDJOKG();
						cLHCJFDJOKG.OKOFIGHNBCJ(CACNJDMEDIE.JHPGPJDEJBC().JBJILGPFMHJ());
						EHGPIAELBFH.Add(cLHCJFDJOKG);
					}
					else
					{
						cLHCJFDJOKG = EHGPIAELBFH.get_Item(num);
					}
					cLHCJFDJOKG.AGHHMENBCAK(IDJOLHPECMD: true);
					cLHCJFDJOKG.PKBKGFGNFBL(lDLDDKKCPLH);
					cLHCJFDJOKG.JEADCDLBMBI(MPAEEPBKAFK.OABJAOECNNF.JPCDKDEOKMG.MDDMEIPDLPC);
					cLHCJFDJOKG.IONGEMLGIAF(MPAEEPBKAFK.KEPLNHLKNDE, MPAEEPBKAFK.OABJAOECNNF.CDDJKLOJGNF);
					num++;
				}
			}
			for (int j = num; j < EHGPIAELBFH.Count; j++)
			{
				EHGPIAELBFH.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
			}
			if (AOLPHBJAMHO)
			{
				MPAEEPBKAFK.PLHOJFIOEJM.GetComponent<MonoScrollerFadeManager>().DHDDIAKBKOB();
			}
		}

		public void Update()
		{
			foreach (CLHCJFDJOKG item in EHGPIAELBFH)
			{
				if (item.IIOABMACGMK.gameObject.activeInHierarchy)
				{
					item.Update();
				}
			}
		}

		public void GCOIBHGFMOC()
		{
			IBHCOAFOJMJ();
			AJEONMAALPB.MHEEICBDOEE();
			CACNJDMEDIE?.MHEEICBDOEE();
			CACNJDMEDIE = null;
			MPAEEPBKAFK.PLHOJFIOEJM.PNIJEOPHBEE();
		}

		public void FJCKNDEFDKB()
		{
			MPAEEPBKAFK.EMNKHHKHDEM.KJKHOEOBEPE(JLDANEKNAAH: true);
			JCCPKIKHAMA dataById = LKPKEOCIFAI.FBPOPDGBECP.GetDataById(Singleton<MKEEOCNKMMM>.Instance.IAFJDOGNNLM);
			if (dataById != null)
			{
				if (dataById.NGMODGBPMLO != 0)
				{
					AJEONMAALPB.DGCCHHLIDGE(dataById.NGMODGBPMLO);
					AJEONMAALPB.FMLOJIJGJJI();
					AJEONMAALPB.AGHHMENBCAK(IDJOLHPECMD: true);
				}
				else
				{
					AJEONMAALPB.AGHHMENBCAK(IDJOLHPECMD: false);
				}
			}
			else
			{
				AJEONMAALPB.AGHHMENBCAK(IDJOLHPECMD: false);
			}
			if (CACNJDMEDIE == null)
			{
				CACNJDMEDIE = new KABNCHHAKJF(MPAEEPBKAFK.PLHOJFIOEJM.JBJILGPFMHJ());
				CACNJDMEDIE.PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(394138));
			}
		}
	}

	public class ACBEPAKMICC : HPLOFJAJFFN
	{
		[CompilerGenerated]
		private sealed class PODAMNEHFLA
		{
			public int index;

			public ACBEPAKMICC _003C_003E4__this;

			internal void LCKOOIGPJKJ()
			{
				_003C_003E4__this.OICBBCENBPF(index);
			}

			public PODAMNEHFLA()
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

		[CompilerGenerated]
		private sealed class DLKPDACKPAP
		{
			public PKPHAFMGFLC tagData;

			public ACBEPAKMICC _003C_003E4__this;

			internal void FGLEGCLAPJP()
			{
				_003C_003E4__this.DACOEOPPHMF(tagData.IHCHOJFOAAJ);
			}

			public DLKPDACKPAP()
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

		[CompilerGenerated]
		private sealed class HAPIDHODHNC
		{
			public HDPAFMLOEHO sortComparer;

			public HAPIDHODHNC()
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

			internal int IJCGNLJBMLM(uint l, uint r)
			{
				return sortComparer.Compare(Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(l), Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(r));
			}
		}

		private uint CLKKBAIAGPJ;

		private uint HNFBBDNPIEM;

		private uint AFKMDLGCPHJ;

		private List<DFDIFPEGIKI> FHOGPNMNIFE = new List<DFDIFPEGIKI>();

		private readonly List<INLGAFIANEP> JJGAKIJOHBA = new List<INLGAFIANEP>();

		private List<uint> KCFJHJFHKIA = new List<uint>();

		private List<uint> HINEEBJMPDL = new List<uint>();

		private List<uint> KBBPAHNHHLC = new List<uint>();

		private MHAIHDFDDLC JOPMOPFMKGN;

		private MCJBDEFFFFH IGGJIGCDGHA;

		private void DGNCFDPJOPK(int JFDBEBMJNEE)
		{
			for (int i = 0; i < FHOGPNMNIFE.Count; i++)
			{
				FHOGPNMNIFE.get_Item(i).KBHKCIHMBBK(JFDBEBMJNEE == i);
			}
			KGLAKJPCAEL(KCFJHJFHKIA.get_Item(JFDBEBMJNEE));
		}

		private void DACOEOPPHMF(uint LGJDPMNOFEP)
		{
			CLKKBAIAGPJ = LGJDPMNOFEP;
			for (int i = 0; i < JJGAKIJOHBA.Count; i++)
			{
				JJGAKIJOHBA.get_Item(i).GHFBIPNAGJM(JJGAKIJOHBA.get_Item(i).DLLNHEHNJLO != CLKKBAIAGPJ);
			}
			PKPHAFMGFLC dataById = LKPKEOCIFAI.PLHJOBIOIGC.GetDataById(CLKKBAIAGPJ);
			MPAEEPBKAFK.POHMCJOBCEN(dataById);
			ONPFAEPLPPK(CLKKBAIAGPJ);
		}

		public override void CADMIGPKNIM()
		{
			JDKGBIKFKBN();
		}

		private void OOEFNAJILDF()
		{
			MPAEEPBKAFK.LHMIHFEBICK.KJKHOEOBEPE(JLDANEKNAAH: true);
			MPAEEPBKAFK.HHLPNJJLHIL.KJKHOEOBEPE(JLDANEKNAAH: false);
			MPAEEPBKAFK.JOHNDPBGMCK.KJKHOEOBEPE(JLDANEKNAAH: true);
		}

		protected override void FAGHHFMMNLH(LEAPIPKKACH BLBAOLKJKLI)
		{
			IGGJIGCDGHA = new MCJBDEFFFFH();
			BAPLPIKFMKH();
			OOEFNAJILDF();
			JOPMOPFMKGN = new MHAIHDFDDLC(MPAEEPBKAFK.LHMIHFEBICK);
			MGGLAEHOMCD dataById = LKPKEOCIFAI.JILIAMFKOBH.GetDataById(1L);
			if (dataById == null)
			{
				return;
			}
			KCFJHJFHKIA.Clear();
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				if (OMMILDILLLK(LKPKEOCIFAI.GDHDKJJGHGB.GetDataById(dataById.BJHIGAPDGBP[i])))
				{
					KCFJHJFHKIA.Add(dataById.BJHIGAPDGBP[i]);
				}
			}
			KCFJHJFHKIA.Sort((uint l, uint r) =>
			{
				DHINCIELGNC dataById3 = LKPKEOCIFAI.GDHDKJJGHGB.GetDataById(l);
				DHINCIELGNC dataById4 = LKPKEOCIFAI.GDHDKJJGHGB.GetDataById(r);
				int num4 = -dataById3.HDLBLNMJEIF.CompareTo(dataById4.HDLBLNMJEIF);
				if (num4 == 0)
				{
					num4 = l.CompareTo(r);
				}
				return num4;
			});
			for (int num = 0; num < KCFJHJFHKIA.Count; num++)
			{
				DFDIFPEGIKI dFDIFPEGIKI = null;
				if (num < FHOGPNMNIFE.Count)
				{
					dFDIFPEGIKI = FHOGPNMNIFE.get_Item(num);
				}
				else
				{
					PODAMNEHFLA CS_0024_003C_003E8__locals4 = new PODAMNEHFLA();
					CS_0024_003C_003E8__locals4._003C_003E4__this = this;
					dFDIFPEGIKI = new DFDIFPEGIKI(MPAEEPBKAFK.NDMNNPLNCFO);
					CS_0024_003C_003E8__locals4.index = num;
					dFDIFPEGIKI.MPJLIKCKPBC(() =>
					{
						CS_0024_003C_003E8__locals4._003C_003E4__this.OICBBCENBPF(CS_0024_003C_003E8__locals4.index);
					});
					FHOGPNMNIFE.Add(dFDIFPEGIKI);
				}
				DHINCIELGNC dataById2 = LKPKEOCIFAI.GDHDKJJGHGB.GetDataById(KCFJHJFHKIA.get_Item(num));
				dFDIFPEGIKI.PKBKGFGNFBL(dataById2.IHCHOJFOAAJ, dataById2.LOFOELMBDBM.EFBNCCHMFCE);
				dFDIFPEGIKI.LIECKMJFODD(AJPIGLEMODD.IMHCKMKEAPK(dataById2.IHCHOJFOAAJ));
				dFDIFPEGIKI.MNFCIEHCAKO(AJPIGLEMODD.LKCIMPHNJFL(dataById2.IHCHOJFOAAJ));
			}
			if (BLBAOLKJKLI.IALKBGCDBPM != 0)
			{
				for (int num2 = 0; num2 < KCFJHJFHKIA.Count; num2++)
				{
					if (LKPKEOCIFAI.GDHDKJJGHGB.GetDataById(KCFJHJFHKIA.get_Item(num2)).LLBFMIEFJDF.Contains(BLBAOLKJKLI.IALKBGCDBPM))
					{
						DGNCFDPJOPK(num2);
						return;
					}
				}
			}
			int jFDBEBMJNEE = 0;
			for (int num3 = 0; num3 < KCFJHJFHKIA.Count; num3++)
			{
				KBBPAHNHHLC.Clear();
				AJPIGLEMODD.JPPJECJNGGK(KCFJHJFHKIA.get_Item(num3), KBBPAHNHHLC);
				if (KBBPAHNHHLC.Count > 0)
				{
					jFDBEBMJNEE = num3;
					break;
				}
			}
			DGNCFDPJOPK(jFDBEBMJNEE);
		}

		public override void ALOHINJCNFG()
		{
		}

		public override void LKOLLIOIEBI()
		{
		}

		private void JMNHLIFOIHJ()
		{
			if (Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() == MPAEEPBKAFK)
			{
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(450052), HOMJKCMHFCE.OEFJKLGKDEC(450053), MessageBox.MNHIMMPCGOE.eMidBtn, (object BPHHALPPCME) =>
				{
					JDKGBIKFKBN();
				}, KOOODOBOGBA.OFPKOLFGBEM.Default);
			}
			else
			{
				JDKGBIKFKBN();
			}
		}

		public override void FALCDMCOLAO()
		{
			GIJKHKOKNJF();
			JOPMOPFMKGN.MHEEICBDOEE();
			IGGJIGCDGHA.GCOIBHGFMOC();
		}

		private void GIJKHKOKNJF()
		{
			MHCKECCEIAH.DCCGIKDBLPO(MPAEEPBKAFK.OMBLGEKENFA).onClick = null;
			MHCKECCEIAH.DCCGIKDBLPO(MPAEEPBKAFK.OHLFAIIJBOC).onClick = null;
			Singleton<EDKIFPKEJCF>.Instance.MJNIGOHANIC("Main/Store/WishList", EAHCKJMEJIM);
			Singleton<MessageSystemEx>.Instance.RemoveListener(130004u, ALHPKHKMJOP);
			Singleton<MessageSystemEx>.Instance.RemoveListener(1136u, DPIMPHLPGFA);
			Singleton<MessageSystemEx>.Instance.RemoveListener(130007u, ALHPKHKMJOP);
			Singleton<MessageSystemEx>.Instance.RemoveListener(130008u, ALHPKHKMJOP);
			IGGJIGCDGHA.FFPMIIBKNHD(null);
		}

		private void FDGLOGKGCML(uint PCONHCLLNBM, List<uint> OJGIGMPHAON)
		{
			HAPIDHODHNC CS_0024_003C_003E8__locals2 = new HAPIDHODHNC();
			OJGIGMPHAON.Clear();
			if (LKPKEOCIFAI.GDHDKJJGHGB.GetDataById(AFKMDLGCPHJ).APAFKGPIGOB)
			{
				AJPIGLEMODD.MNJCFFGDNCE(PCONHCLLNBM, OJGIGMPHAON);
			}
			else
			{
				AJPIGLEMODD.JPPJECJNGGK(AFKMDLGCPHJ, OJGIGMPHAON);
			}
			CS_0024_003C_003E8__locals2.sortComparer = new HDPAFMLOEHO();
			OJGIGMPHAON.Sort((uint l, uint r) => CS_0024_003C_003E8__locals2.sortComparer.Compare(Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(l), Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(r)));
		}

		public override void CBNHIAGIGNK()
		{
		}

		private void EAHCKJMEJIM(string LJOKKHADJFE, int IMBDBDFDNLH)
		{
			JMIMJLGFKGJ();
		}

		public override void IAADGMJOODK()
		{
		}

		private void ONPFAEPLPPK(uint PCONHCLLNBM)
		{
			FDGLOGKGCML(PCONHCLLNBM, KBBPAHNHHLC);
			JOPMOPFMKGN.BKJAKAAABGE(KBBPAHNHHLC);
			int oNMNBCGFDLA = (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			for (int i = 0; i < KBBPAHNHHLC.Count; i++)
			{
				Singleton<OILGONAIODM>.Instance.BDEBDOPGBAP(KBBPAHNHHLC.get_Item(i), oNMNBCGFDLA);
			}
			IGGJIGCDGHA.PCIKKIOHMNI();
			IGGJIGCDGHA.AKGOOCLOIPL(KBBPAHNHHLC);
		}

		private void DPIMPHLPGFA(DNJBEJGCEKM IHIJNGMLPPK)
		{
			OHLCIBELLNL();
			ONPFAEPLPPK(CLKKBAIAGPJ);
		}

		private void JMIMJLGFKGJ()
		{
			for (int i = 0; i < FHOGPNMNIFE.Count; i++)
			{
				FHOGPNMNIFE.get_Item(i).LIECKMJFODD(AJPIGLEMODD.IMHCKMKEAPK(KCFJHJFHKIA.get_Item(i)));
			}
			for (int j = 0; j < JJGAKIJOHBA.Count; j++)
			{
				JJGAKIJOHBA.get_Item(j).LIECKMJFODD(AJPIGLEMODD.GCHFLMLEPLK(HINEEBJMPDL.get_Item(j)));
			}
		}

		private void JDKGBIKFKBN()
		{
			JMIMJLGFKGJ();
			OHLCIBELLNL();
			ONPFAEPLPPK(CLKKBAIAGPJ);
		}

		public override void HEIOIBOCHLK()
		{
			for (int i = 0; i < KCFJHJFHKIA.Count; i++)
			{
				if (KCFJHJFHKIA.get_Item(i) == AFKMDLGCPHJ)
				{
					MPAEEPBKAFK.HBMGLMINDLG.verticalNormalizedPosition = 1f - (float)i / (float)(KCFJHJFHKIA.Count - 1);
					break;
				}
			}
		}

		private void BAPLPIKFMKH()
		{
			MHCKECCEIAH.DCCGIKDBLPO(MPAEEPBKAFK.OMBLGEKENFA).onClick = JDCDBANLCCB;
			MHCKECCEIAH.DCCGIKDBLPO(MPAEEPBKAFK.OHLFAIIJBOC).onClick = JKIEIEHHBIG;
			Singleton<EDKIFPKEJCF>.Instance.ICPFKGDAFPK("Main/Store/WishList", EAHCKJMEJIM);
			Singleton<MessageSystemEx>.Instance.AddListener(130004u, ALHPKHKMJOP);
			Singleton<MessageSystemEx>.Instance.AddListener(1136u, DPIMPHLPGFA);
			Singleton<MessageSystemEx>.Instance.AddListener(130007u, ALHPKHKMJOP);
			Singleton<MessageSystemEx>.Instance.AddListener(130008u, ALHPKHKMJOP);
			IGGJIGCDGHA.FFPMIIBKNHD(JMNHLIFOIHJ);
		}

		private void OHLCIBELLNL()
		{
			for (int i = 0; i < FHOGPNMNIFE.Count; i++)
			{
				FHOGPNMNIFE.get_Item(i).MNFCIEHCAKO(AJPIGLEMODD.LKCIMPHNJFL(KCFJHJFHKIA.get_Item(i)));
			}
		}

		private void KGLAKJPCAEL(uint LFEHMMICMBL)
		{
			AFKMDLGCPHJ = LFEHMMICMBL;
			AJPIGLEMODD.LIKBPIJNBPP(LFEHMMICMBL, HINEEBJMPDL);
			for (int i = 0; i < HINEEBJMPDL.Count; i++)
			{
				DLKPDACKPAP CS_0024_003C_003E8__locals6 = new DLKPDACKPAP();
				CS_0024_003C_003E8__locals6._003C_003E4__this = this;
				INLGAFIANEP iNLGAFIANEP = null;
				if (i < JJGAKIJOHBA.Count)
				{
					iNLGAFIANEP = JJGAKIJOHBA.get_Item(i);
				}
				else
				{
					iNLGAFIANEP = new INLGAFIANEP(MPAEEPBKAFK.FNFBMBBINJL, LJBAECJBKDL: true);
					JJGAKIJOHBA.Add(iNLGAFIANEP);
				}
				iNLGAFIANEP.AGHHMENBCAK(IDJOLHPECMD: true);
				CS_0024_003C_003E8__locals6.tagData = LKPKEOCIFAI.PLHJOBIOIGC.GetDataById(HINEEBJMPDL.get_Item(i));
				iNLGAFIANEP.PKBKGFGNFBL(CS_0024_003C_003E8__locals6.tagData, () =>
				{
					CS_0024_003C_003E8__locals6._003C_003E4__this.DACOEOPPHMF(CS_0024_003C_003E8__locals6.tagData.IHCHOJFOAAJ);
				});
				iNLGAFIANEP.LIECKMJFODD(AJPIGLEMODD.GCHFLMLEPLK(CS_0024_003C_003E8__locals6.tagData.IHCHOJFOAAJ));
			}
			for (int num = HINEEBJMPDL.Count; num < JJGAKIJOHBA.Count; num++)
			{
				JJGAKIJOHBA.get_Item(num).AGHHMENBCAK(IDJOLHPECMD: false);
			}
			if (HINEEBJMPDL.Count > 0)
			{
				int index = 0;
				for (int num2 = 0; num2 < HINEEBJMPDL.Count; num2++)
				{
					KBBPAHNHHLC.Clear();
					AJPIGLEMODD.MNJCFFGDNCE(HINEEBJMPDL.get_Item(num2), KBBPAHNHHLC);
					if (KBBPAHNHHLC.Count > 0)
					{
						index = num2;
						break;
					}
				}
				DACOEOPPHMF(HINEEBJMPDL.get_Item(index));
			}
			else
			{
				JOPMOPFMKGN.CNKLBGJDCPN(JCKLKPMBLED: true);
			}
			DHINCIELGNC dataById = LKPKEOCIFAI.GDHDKJJGHGB.GetDataById(LFEHMMICMBL);
			MPAEEPBKAFK.FNFBMBBINJL.KJKHOEOBEPE(HINEEBJMPDL.Count > 0 && dataById.APAFKGPIGOB);
		}

		private void JKIEIEHHBIG(GameObject ILBHDFODPJI)
		{
			PMHNEKNEIIC.AOHHKJIGLMJ(LKPKEOCIFAI.GDHDKJJGHGB.GetDataById(AFKMDLGCPHJ), CLKKBAIAGPJ);
		}

		private void ALHPKHKMJOP(DNJBEJGCEKM IHIJNGMLPPK)
		{
			OHLCIBELLNL();
		}

		[CompilerGenerated]
		private void HKJDDKGLDCO(object BPHHALPPCME)
		{
			JDKGBIKFKBN();
		}

		public override void HEKGDJBHLCE()
		{
			JDKGBIKFKBN();
		}

		private void JDCDBANLCCB(GameObject ILBHDFODPJI)
		{
			MPAEEPBKAFK.OBBAHOMKLNP();
		}

		private void OICBBCENBPF(int JFDBEBMJNEE)
		{
			DGNCFDPJOPK(JFDBEBMJNEE);
		}
	}

	public class LEAPIPKKACH
	{
		public uint MICMKHPPDJB;

		public uint IALKBGCDBPM;

		public uint NINHHMJAJCI;

		public uint AEOFEGLOJEC;

		public uint CHPNOENFLAB;

		public uint BIGKPIDLALL;

		public bool MBAKCFBFOND;

		public DKFHFGLLLFP GDKHONMJFKM;

		public LEAPIPKKACH(uint HFANBCHLOLL = 1u, uint OEJOIBPHBBM = 0u, uint FFILGECDGGI = 0u, uint FPPAAHBGDIC = 0u, DKFHFGLLLFP PBHCMCKBCOM = DKFHFGLLLFP.Default)
		{
			MICMKHPPDJB = HFANBCHLOLL;
			IALKBGCDBPM = OEJOIBPHBBM;
			NINHHMJAJCI = FFILGECDGGI;
			AEOFEGLOJEC = FPPAAHBGDIC;
			GDKHONMJFKM = PBHCMCKBCOM;
		}
	}

	[CompilerGenerated]
	private sealed class ADCEKHEDBBG
	{
		public AMIFOLALMAD data;

		public PMFKKOLKOEO _003C_003E4__this;

		public ADCEKHEDBBG()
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

	[CompilerGenerated]
	private sealed class BPLOKOEODII
	{
		public DFDIFPEGIKI item;

		public ADCEKHEDBBG CS_0024_003C_003E8__locals1;

		public BPLOKOEODII()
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

		internal void IKOEGIIJKBC()
		{
			if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB((uint)CS_0024_003C_003E8__locals1.data.AKJFLNJEBCF))
			{
				if (!item.CDDJKLOJGNF)
				{
					CS_0024_003C_003E8__locals1._003C_003E4__this.OICBBCENBPF(CS_0024_003C_003E8__locals1.data.IHCHOJFOAAJ);
					return;
				}
				long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				if (num < CS_0024_003C_003E8__locals1.data.MNHAHNPNCGH)
				{
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(273013L).NHIJNFCHPLL), DKPKAKAEJLO.FGFEBGGJAKA((uint)(CS_0024_003C_003E8__locals1.data.MNHAHNPNCGH - num))));
				}
				else
				{
					PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(273017L).NHIJNFCHPLL));
				}
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(MHCKECCEIAH.HIGIFJNJEGD(LKPKEOCIFAI.KLJENOKHPAH.GetDataById(CS_0024_003C_003E8__locals1.data.AKJFLNJEBCF)));
			}
		}
	}

	[CompilerGenerated]
	private sealed class GLMJCKDKEHP
	{
		public uint tagId;

		internal bool KOOIEDLMHEB(DFDIFPEGIKI i)
		{
			if (i.DLLNHEHNJLO == tagId)
			{
				return i.JMPMDLNJKKJ();
			}
			return false;
		}

		public GLMJCKDKEHP()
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

	[CompilerGenerated]
	private sealed class CIGLIFJIPKP
	{
		public uint subTagId;

		public PMFKKOLKOEO _003C_003E4__this;

		internal void GJOBGIIOBCK()
		{
			_003C_003E4__this.HBJMHOHCLGO(subTagId);
		}

		public CIGLIFJIPKP()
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

	[CompilerGenerated]
	private sealed class NEPEBCANGOK
	{
		public uint subTagId;

		internal bool KIPPPBEONPP(INLGAFIANEP i)
		{
			if (i.DLLNHEHNJLO == subTagId)
			{
				return i.JMPMDLNJKKJ();
			}
			return false;
		}

		public NEPEBCANGOK()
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

	[CompilerGenerated]
	private sealed class GMBMEDKMJHP
	{
		public KDPAGOKLCAH monthCard;

		public CFGJFMNHKLD bigMonthCard;

		public LDLDDKKCPLH goodsData;

		public PMFKKOLKOEO _003C_003E4__this;

		public FPMEMJGMAJF _003C_003E9__2;

		public GMBMEDKMJHP()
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

		internal void PNLOIGGHFOD(GameObject go)
		{
			MessageBox.GDIJNFPJOMH(bigMonthCard.FGEANDDHBBM.EFBNCCHMFCE, bigMonthCard.CMNDMBHKHDM.EFBNCCHMFCE);
		}

		internal void JIKELOAFLNM(GameObject go)
		{
			if (monthCard != null && monthCard.CDBNNOBMGMK - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() > (bigMonthCard.ICDIJIBPLFG - 30) * 24 * 60 * 60)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(106045));
				return;
			}
			uint mJBHKKOHIMM = goodsData.NDNLKANMBJF().IHCHOJFOAAJ;
			if (_003C_003E4__this.KDMJJGBAGNC)
			{
				mJBHKKOHIMM = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(Singleton<OILGONAIODM>.Instance.MKBMADHAOKH).NDNLKANMBJF().IHCHOJFOAAJ;
			}
			Singleton<OILGONAIODM>.Instance.ADCMFCCAMJK(mJBHKKOHIMM, (int errorCode) =>
			{
				if (errorCode == -1000001)
				{
					if (KBEBLHEANKM.LHPJEEKKJCE())
					{
						string[] param = new string[1] { Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString() };
						if (!KBEBLHEANKM.OKNPILEHHAG())
						{
							Singlet<PlatformLoginManager>.Instance.StatsEvent("monthlypass", param);
						}
						else
						{
							Singlet<PlatformLoginManager>.Instance.StatsEvent("stdmonthly", param);
						}
					}
					if (Singleton<EEDEOLNDCFF>.Instance.JBNMOLFINJJ().Count > 0)
					{
						Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
					}
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(106013));
					_003C_003E4__this.EOCMLIMIMBD();
					Singleton<OILGONAIODM>.Instance.BJLKBDLHAGE(IMBDBDFDNLH: false);
					_003C_003E4__this.JMIMJLGFKGJ();
					_003C_003E4__this.PGPOMELLNKP.JMIMJLGFKGJ();
					Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.BuyMonthCardLog, null, null);
				}
			});
		}

		internal void AGLNPPLPMPM(int errorCode)
		{
			if (errorCode != -1000001)
			{
				return;
			}
			if (KBEBLHEANKM.LHPJEEKKJCE())
			{
				string[] param = new string[1] { Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString() };
				if (!KBEBLHEANKM.OKNPILEHHAG())
				{
					Singlet<PlatformLoginManager>.Instance.StatsEvent("monthlypass", param);
				}
				else
				{
					Singlet<PlatformLoginManager>.Instance.StatsEvent("stdmonthly", param);
				}
			}
			if (Singleton<EEDEOLNDCFF>.Instance.JBNMOLFINJJ().Count > 0)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			}
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(106013));
			_003C_003E4__this.EOCMLIMIMBD();
			Singleton<OILGONAIODM>.Instance.BJLKBDLHAGE(IMBDBDFDNLH: false);
			_003C_003E4__this.JMIMJLGFKGJ();
			_003C_003E4__this.PGPOMELLNKP.JMIMJLGFKGJ();
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.BuyMonthCardLog, null, null);
		}
	}

	[CompilerGenerated]
	private sealed class MKEEOLPMKFL
	{
		public KDPAGOKLCAH monthCard;

		public CFGJFMNHKLD bigMonthCard;

		public LDLDDKKCPLH goodsData;

		public PMFKKOLKOEO _003C_003E4__this;

		public FPMEMJGMAJF _003C_003E9__2;

		public MKEEOLPMKFL()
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

		internal void EPJBOBEPMDE(int errorCode)
		{
			if (errorCode != -1000001)
			{
				return;
			}
			if (KBEBLHEANKM.LHPJEEKKJCE())
			{
				string[] param = new string[1] { Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString() };
				if (!KBEBLHEANKM.OKNPILEHHAG())
				{
					Singlet<PlatformLoginManager>.Instance.StatsEvent("minimooncard", param);
				}
				else
				{
					Singlet<PlatformLoginManager>.Instance.StatsEvent("stdlackofdiamonds", param);
				}
			}
			if (Singleton<EEDEOLNDCFF>.Instance.JBNMOLFINJJ().Count > 0)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			}
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(106013));
			_003C_003E4__this.GJLOCKJFLCP();
			_003C_003E4__this.JMIMJLGFKGJ();
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.BuyMonthCardLog, null, null);
		}

		internal void MPAJPCPKFDO(GameObject go)
		{
			MessageBox.GDIJNFPJOMH(bigMonthCard.FGEANDDHBBM.EFBNCCHMFCE, bigMonthCard.CMNDMBHKHDM.EFBNCCHMFCE);
		}

		internal void GGEGEHKCGFO(GameObject go)
		{
			if (monthCard != null && monthCard.CDBNNOBMGMK - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() > (bigMonthCard.ICDIJIBPLFG - 30) * 24 * 60 * 60)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(106045));
				return;
			}
			Singleton<OILGONAIODM>.Instance.ADCMFCCAMJK(goodsData.NDNLKANMBJF().IHCHOJFOAAJ, (int errorCode) =>
			{
				if (errorCode == -1000001)
				{
					if (KBEBLHEANKM.LHPJEEKKJCE())
					{
						string[] param = new string[1] { Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString() };
						if (!KBEBLHEANKM.OKNPILEHHAG())
						{
							Singlet<PlatformLoginManager>.Instance.StatsEvent("minimooncard", param);
						}
						else
						{
							Singlet<PlatformLoginManager>.Instance.StatsEvent("stdlackofdiamonds", param);
						}
					}
					if (Singleton<EEDEOLNDCFF>.Instance.JBNMOLFINJJ().Count > 0)
					{
						Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
					}
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(106013));
					_003C_003E4__this.GJLOCKJFLCP();
					_003C_003E4__this.JMIMJLGFKGJ();
					Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.BuyMonthCardLog, null, null);
				}
			});
		}
	}

	[CompilerGenerated]
	private sealed class AOEIGFHKBBD
	{
		public int groupIndex;

		public int goodsIndex;

		public PMFKKOLKOEO _003C_003E4__this;

		internal void HINNAMODGLI(object _)
		{
			LoopListViewItem2ForChat loopListViewItem2ForChat = _003C_003E4__this.EPFJOKAMHBC.LKJODPPBHEN(groupIndex);
			if (!(loopListViewItem2ForChat == null) && loopListViewItem2ForChat.DMLAAAJAFLL is KABNCHHAKJF kABNCHHAKJF)
			{
				ScrollRect component = _003C_003E4__this.EPFJOKAMHBC.GetComponent<ScrollRect>();
				RectTransform viewport = component.viewport;
				RectTransform content = component.content;
				RectTransform rectTransform = kABNCHHAKJF.NBGJBKAKGMN.get_Item(goodsIndex).IIOABMACGMK as RectTransform;
				Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, rectTransform);
				Rect rect = rectTransform.rect;
				Rect rect2 = viewport.rect;
				float y = bounds.center.y;
				float num = rect2.height * (1f - viewport.pivot.y) - rect.height * 0.5f - y;
				Vector3 localPosition = content.localPosition;
				localPosition.y += num;
				content.localPosition = localPosition;
			}
		}

		public AOEIGFHKBBD()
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

	private DKFHFGLLLFP KHPHGFGEPJP;

	private uint GOGBAJIGOOL;

	private uint LGAEJGEBGBH;

	private uint FLEEFEKAMLI;

	private uint NIBKOEBCCAM;

	private uint KALHHAMMDDA;

	private bool KEHDEOBCJDB;

	private GameObject EBNHPCAAKLG;

	private List<uint> NFPLDLBDDIB = new List<uint>();

	private uint KEPLNHLKNDE;

	private uint DLEHIDHIMGE;

	private DFDIFPEGIKI OABJAOECNNF;

	private INLGAFIANEP EDFKPLCGDJE;

	private PKPHAFMGFLC JBBPHBINLJM;

	private HPLOFJAJFFN GCCELMLAOCL;

	private LJBMNIJCHKH NBLINEDKAOJ;

	private Dictionary<uint, LJBMNIJCHKH> LIINKIAEACH;

	private LJBMNIJCHKH DHBJPFLMHDK;

	private readonly List<DFDIFPEGIKI> JLGOOCCGJCM = new List<DFDIFPEGIKI>();

	private readonly List<INLGAFIANEP> KHFLBANHPNC = new List<INLGAFIANEP>();

	private readonly List<CEDNOHPGLMO> GGMGMGNFPAP = new List<CEDNOHPGLMO>();

	private readonly List<GAEHHADCMCP> JBJAEPEMMNI = new List<GAEHHADCMCP>();

	private readonly List<ACCLHPPKMFB> APEJMHBKPNK = new List<ACCLHPPKMFB>();

	private readonly List<DMAKGJOIPAC> OHGMCCPLIMK = new List<DMAKGJOIPAC>();

	private readonly List<HGKKOCIJFKI> BKMDKDHBOJA = new List<HGKKOCIJFKI>();

	private List<PJJEIAAPKKL> NKHOAODCAHC = new List<PJJEIAAPKKL>();

	private readonly List<PJJEIAAPKKL> JNGDKALCBHO = new List<PJJEIAAPKKL>();

	private bool HINAMECIEJE;

	private bool KDMJJGBAGNC;

	private readonly uint MCEFLNFELNC = 11u;

	private readonly uint GMAJOMGALBG = 12u;

	private readonly uint LJBKENLPIFG = 13u;

	private readonly uint NMENFFPDONH = 14u;

	private readonly uint CLCNEMIOIOL = 17u;

	private readonly uint BJAEFPJEHPP = 18u;

	private readonly uint LKOIPBEOOJL = 102u;

	private readonly uint JCLMAFOKILO = 107u;

	private readonly uint KMOEIHEOFFE = 108u;

	private readonly uint DMEAPJGGEGB = 113u;

	private readonly uint FGCKIAEKFNL = 114u;

	private readonly uint CDLJPCKHIAG = 115u;

	private readonly uint DMHIIOOEMAK = 116u;

	private readonly uint KOFHCKCHNIO = 117u;

	private readonly uint GCOGGKFOGPD = 123u;

	private readonly uint GMNJDLCJFMC = 2002u;

	private bool PHNFIKMMCPF;

	private List<LDLDDKKCPLH> KCKGJPHEGLK;

	private FEHNDODJBDM PGPOMELLNKP;

	private bool GDOAEICICEE;

	private bool EHOEOFJHKEF;

	private readonly List<uint> MIHIKLNMACB = new List<uint>();

	private float FDFDOEDBCKE;

	private bool KJLENLPMCCH;

	private bool OKHLFFGFCAB;

	private static readonly int ALKGPEIIMLP = Animator.StringToHash("Add");

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private RectTransform NDMNNPLNCFO;

	private RectTransform JHHAIGMEFAL;

	private RectTransform FHBBGIPLPIE;

	private RectTransform HKKLLGABOOI;

	private ScrollListChild NNBDHNNMMDB;

	private RectTransform KKHLPAKDHKF;

	private Animator KNLOEPNJDIK;

	private Text DCLHIBHKHKB;

	private Text AEAEMNGPIFA;

	private Text JLANDIPLNBF;

	private Text DAHMOOJFHIJ;

	private Text MBDILMMLNHD;

	private Text BGBHGKGDPCC;

	private GFButton KHFNHKIBFEF;

	private GFButton GHDMDAPFCCB;

	private GFButton ANOAGHGFDOJ;

	private GFButton OGBPGGELNEP;

	private ScrollListChild KMBMNKJDCCF;

	private ScrollListChild JDDFHDLEILD;

	private ScrollListChild MLABGDADPNB;

	private ScrollListChild FDPDBEDDCJL;

	private Text NGAJAJELKEO;

	private Text MJAMBLPCNLA;

	private RectTransform PMAABFLIPCO;

	private RectTransform APKEIHHJHMI;

	private RectTransform JPLMDNAPDAE;

	private ScrollListChild EPCALAJDNLA;

	private RectTransform FNFBMBBINJL;

	private RectTransform DOMEDHFJEBC;

	private RectTransform BIADDINIJDP;

	private Text PCDAIGGMDHP;

	private RectTransform OAJGGADPEJC;

	private RectTransform NLFMHDOKNOG;

	private Text DDMNFKHGCPJ;

	private RectTransform JHMAABNFFJK;

	private Text LDIMAGLOLCN;

	private RectTransform BLNDFGMHNPO;

	private RectTransform BBFBEAPKHFD;

	private RectTransform FGCCJGONEGG;

	private RectTransform GKJBKLCAAOD;

	private RectTransform EPMPLPGCNAN;

	private RectTransform IBMDFFFBEMO;

	private RectTransform FOHKFOMBHAF;

	private ScrollListChild JOCFDNEJFIG;

	private ScrollListChild EHJIBCADIMF;

	private ScrollListChild EFJHCAJDKCM;

	private RectTransform CCNBMCCCKJP;

	private ScrollRect NDBICIBIAKF;

	private RectTransform GHFBOFDDNPK;

	private SuperChatScrollerController EPFJOKAMHBC;

	private RectTransform LHMIHFEBICK;

	private RectTransform HHLPNJJLHIL;

	private GFButton GNNAAIDPEDB;

	private RectTransform OFDBLBPIFGG;

	private ScrollRect HBMGLMINDLG;

	private Animator OLNEBADPMAJ;

	private RectTransform JOHNDPBGMCK;

	private GFButton OHLFAIIJBOC;

	private RectTransform FGPPPHHFMNE;

	private ScrollListChild KOEMFPAPADA;

	private RectTransform NHNLJLOENDO;

	private ScrollListChild JKGFHJNDBJI;

	private RectTransform IIGOKPJENCM;

	private Text DJPKMMGPJKO;

	private Text JHGKNMDHPNJ;

	private ScrollListChild LOICGDOPMGM;

	private Text LFBHHHBMCDE;

	private GFButton EOCKJKINMKH;

	private Text JKKMHPFMMHP;

	private Text MPCONKOCIIJ;

	private RectTransform CANAMPENKBE;

	private RectTransform FNEGFDOANND;

	private RectTransform COMGLAIDAGE;

	private RectTransform DBLOJELNLHO;

	private Image KHAJGIIAPPG;

	private RectTransform BHOMPMDIBLD;

	private RectTransform BAAHOJJIHEH;

	private ScrollListChild PLHOJFIOEJM;

	private RectTransform EMNKHHKHDEM;

	private RectTransform BABHCLICKOD;

	private bool IFDDKIFCGEA => LIAFHLEDHLB.FAOKMNEEOFH.LLBFHOCCPKL() == this;

	private void OGBLKEOHGLJ(PKPHAFMGFLC KNPPFIOIELF)
	{
		List<LDLDDKKCPLH> list = new List<LDLDDKKCPLH>(Singleton<OILGONAIODM>.Instance.LDNJGIMCPKE(KNPPFIOIELF.IHCHOJFOAAJ));
		list.Sort(new JELDHBPGANK());
		int num = 0;
		foreach (LDLDDKKCPLH item in list)
		{
			if (item.AOJLKMGGJCD())
			{
				num++;
				DMAKGJOIPAC dMAKGJOIPAC;
				if (num > OHGMCCPLIMK.Count)
				{
					dMAKGJOIPAC = new DMAKGJOIPAC(DOMEDHFJEBC);
					OHGMCCPLIMK.Add(dMAKGJOIPAC);
				}
				else
				{
					dMAKGJOIPAC = OHGMCCPLIMK.get_Item(num - 1);
				}
				dMAKGJOIPAC.AGHHMENBCAK(IDJOLHPECMD: true);
				dMAKGJOIPAC.PKBKGFGNFBL(item);
			}
		}
	}

	public PMFKKOLKOEO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private bool ADBKHABPCGP()
	{
		if (!KBEBLHEANKM.JMCMDBIOGOP())
		{
			return true;
		}
		if (KBEBLHEANKM.LHPJEEKKJCE() && Singleton<OverseaManager>.Instance.LMBKDOPMMJF())
		{
			return true;
		}
		return false;
	}

	private void DBOKPMKODDA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JCACACIPABE();
	}

	private void DDEEDGBBOCJ(uint IHCHOJFOAAJ)
	{
		List<LDLDDKKCPLH> list = Singleton<OILGONAIODM>.Instance.LDNJGIMCPKE(IHCHOJFOAAJ);
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			LDLDDKKCPLH lDLDDKKCPLH = list.get_Item(i);
			if (lDLDDKKCPLH.AOJLKMGGJCD())
			{
				ACCLHPPKMFB aCCLHPPKMFB;
				if (APEJMHBKPNK.Count <= num)
				{
					aCCLHPPKMFB = new ACCLHPPKMFB(JOCFDNEJFIG.GHHMGPGKEBD());
					APEJMHBKPNK.Add(aCCLHPPKMFB);
				}
				else
				{
					aCCLHPPKMFB = APEJMHBKPNK.get_Item(num);
				}
				aCCLHPPKMFB.AGHHMENBCAK(IDJOLHPECMD: true);
				aCCLHPPKMFB.PKBKGFGNFBL(lDLDDKKCPLH);
				aCCLHPPKMFB.JEADCDLBMBI(OABJAOECNNF.JPCDKDEOKMG.MDDMEIPDLPC);
				num++;
			}
		}
	}

	private void GOPHIEEKEKN()
	{
		if (ADBKHABPCGP())
		{
			AMIFOLALMAD dataById = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(GMAJOMGALBG);
			if (dataById.MEPOINDCEPE != GOGBAJIGOOL)
			{
				CECDFMFDPDB(dataById.MEPOINDCEPE);
				HNFDMIENHJF(dataById.IHCHOJFOAAJ);
			}
			else
			{
				HNFDMIENHJF(dataById.IHCHOJFOAAJ);
			}
		}
	}

	public static bool OMMILDILLLK(DHINCIELGNC OHOMHJMHJFB)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(OHOMHJMHJFB.IDHNKHMOEHN))
		{
			return false;
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (OHOMHJMHJFB.HADLJHNHFNC != 0)
		{
			DALANANJKPD dataById = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(OHOMHJMHJFB.HADLJHNHFNC, ignoreEmpty: true);
			if (dataById != null)
			{
				for (int i = 0; i < dataById.FOPMADAGIDE.Count; i++)
				{
					KCGABDGICPG dataById2 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dataById.FOPMADAGIDE[i], ignoreEmpty: true);
					if (dataById2 != null)
					{
						FIIHKPPPKLA dataById3 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById2.JCBIJCJMMHJ, ignoreEmpty: true);
						if (dataById3 != null && num >= dataById3.PJGLDKEOBNI && num < dataById3.DPNEGCDHJHI)
						{
							return true;
						}
					}
				}
			}
		}
		else
		{
			bool num2 = OHOMHJMHJFB.ACFFDNHHDGH <= 0 || num >= OHOMHJMHJFB.ACFFDNHHDGH;
			bool flag = OHOMHJMHJFB.EIDLLAIHCCC <= 0 || num < OHOMHJMHJFB.EIDLLAIHCCC;
			if (num2 & flag)
			{
				return true;
			}
		}
		return false;
	}

	private void CPOFBFKFDBL(PKPHAFMGFLC KNPPFIOIELF)
	{
		NIJMDDGHKBM();
		EPFJOKAMHBC.NDHGHLJMJKB = JNGDKALCBHO.Count;
		if (EPFJOKAMHBC.NDHGHLJMJKB <= 0)
		{
			return;
		}
		EPFJOKAMHBC.OOBMAFNFHCM();
		if (!MIHIKLNMACB.Contains(KNPPFIOIELF.BJHIGAPDGBP))
		{
			MIHIKLNMACB.Add(KNPPFIOIELF.BJHIGAPDGBP);
			ADCEMEHOMOE(0, (object BPNAMLNEDMJ) =>
			{
				EPFJOKAMHBC.OOBMAFNFHCM();
			});
		}
		if (KALHHAMMDDA != 0)
		{
			AOEIGFHKBBD CS_0024_003C_003E8__locals12 = new AOEIGFHKBBD();
			CS_0024_003C_003E8__locals12._003C_003E4__this = this;
			CS_0024_003C_003E8__locals12.groupIndex = 0;
			CS_0024_003C_003E8__locals12.goodsIndex = -1;
			for (int num = 0; num < JNGDKALCBHO.Count; num++)
			{
				List<LDLDDKKCPLH> list = ((JNGDKALCBHO.get_Item(num).BJHIGAPDGBP == GMNJDLCJFMC && DLEHIDHIMGE == DMEAPJGGEGB) ? KCKGJPHEGLK : Singleton<OILGONAIODM>.Instance.KJJJGJBCHAL(DLEHIDHIMGE, JNGDKALCBHO.get_Item(num).BJHIGAPDGBP));
				for (int num2 = 0; num2 < list.Count; num2++)
				{
					if (list.get_Item(num2).IHCHOJFOAAJ == KALHHAMMDDA)
					{
						CS_0024_003C_003E8__locals12.goodsIndex = num2;
						break;
					}
				}
				if (CS_0024_003C_003E8__locals12.goodsIndex > 0)
				{
					CS_0024_003C_003E8__locals12.groupIndex = num;
					break;
				}
			}
			if (CS_0024_003C_003E8__locals12.goodsIndex > 0)
			{
				EPFJOKAMHBC.CHMBEHKCGJE(CS_0024_003C_003E8__locals12.groupIndex, 0f);
				ADCEMEHOMOE(1, (object _) =>
				{
					LoopListViewItem2ForChat loopListViewItem2ForChat = CS_0024_003C_003E8__locals12._003C_003E4__this.EPFJOKAMHBC.LKJODPPBHEN(CS_0024_003C_003E8__locals12.groupIndex);
					if (!(loopListViewItem2ForChat == null) && loopListViewItem2ForChat.DMLAAAJAFLL is KABNCHHAKJF kABNCHHAKJF)
					{
						ScrollRect component = CS_0024_003C_003E8__locals12._003C_003E4__this.EPFJOKAMHBC.GetComponent<ScrollRect>();
						RectTransform viewport = component.viewport;
						RectTransform content = component.content;
						RectTransform rectTransform = kABNCHHAKJF.NBGJBKAKGMN.get_Item(CS_0024_003C_003E8__locals12.goodsIndex).IIOABMACGMK as RectTransform;
						Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, rectTransform);
						Rect rect = rectTransform.rect;
						Rect rect2 = viewport.rect;
						float y = bounds.center.y;
						float num3 = rect2.height * (1f - viewport.pivot.y) - rect.height * 0.5f - y;
						Vector3 localPosition = content.localPosition;
						localPosition.y += num3;
						content.localPosition = localPosition;
					}
				});
			}
			else
			{
				EPFJOKAMHBC.CHMBEHKCGJE(0, 0f);
			}
		}
		else
		{
			EPFJOKAMHBC.CHMBEHKCGJE(0, 0f);
		}
	}

	private void HCMICCPDHME()
	{
		if (OABJAOECNNF != null)
		{
			BIADDINIJDP.KJKHOEOBEPE(OABJAOECNNF.CDDJKLOJGNF);
			if (OABJAOECNNF.CDDJKLOJGNF)
			{
				long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				AMIFOLALMAD dataById = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(KEPLNHLKNDE);
				string format = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(273013L).NHIJNFCHPLL.EFBNCCHMFCE;
				PCDAIGGMDHP.text = string.Format(format, DKPKAKAEJLO.FGFEBGGJAKA((uint)(dataById.MNHAHNPNCGH - num)));
			}
		}
	}

	private void BNFAIJCDGEK()
	{
		if (JBBPHBINLJM != null)
		{
			DHCNKIKDGHN(JBBPHBINLJM);
		}
	}

	private bool DALPCFEJMIF(uint KLCNCCJPEDJ)
	{
		foreach (LDLDDKKCPLH item in Singleton<OILGONAIODM>.Instance.JAHGMBHBOMN(KLCNCCJPEDJ))
		{
			if (item.AOJLKMGGJCD() && item.ONJLNMHLJIM != 0)
			{
				return true;
			}
		}
		return false;
	}

	private void IJNIPOJEEDO(uint IHCHOJFOAAJ)
	{
		List<LDLDDKKCPLH> list = Singleton<OILGONAIODM>.Instance.LDNJGIMCPKE(IHCHOJFOAAJ);
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			LDLDDKKCPLH lDLDDKKCPLH = list.get_Item(i);
			if (lDLDDKKCPLH.AOJLKMGGJCD())
			{
				GAEHHADCMCP gAEHHADCMCP;
				if (JBJAEPEMMNI.Count <= num)
				{
					gAEHHADCMCP = new GAEHHADCMCP(EHJIBCADIMF.GHHMGPGKEBD());
					JBJAEPEMMNI.Add(gAEHHADCMCP);
				}
				else
				{
					gAEHHADCMCP = JBJAEPEMMNI.get_Item(num);
				}
				gAEHHADCMCP.AGHHMENBCAK(IDJOLHPECMD: true);
				gAEHHADCMCP.PKBKGFGNFBL(lDLDDKKCPLH, ECMDIEOBAPA);
				gAEHHADCMCP.JEADCDLBMBI(OABJAOECNNF.JPCDKDEOKMG.MDDMEIPDLPC);
				num++;
			}
		}
	}

	private void POHMCJOBCEN(PKPHAFMGFLC KNPPFIOIELF)
	{
		IEFJJDIPBFP.JPCFHINBFMJ.AEPHPDAIKNC(KNPPFIOIELF.FGOJAPFIHAG);
		IEFJJDIPBFP.JPCFHINBFMJ.KEJPNJJNEFB();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		if (GCCELMLAOCL != null)
		{
			GCCELMLAOCL.CADMIGPKNIM();
		}
		else if (JBBPHBINLJM != null)
		{
			DHCNKIKDGHN(JBBPHBINLJM);
		}
	}

	private void EOCMLIMIMBD()
	{
		GMBMEDKMJHP CS_0024_003C_003E8__locals22 = new GMBMEDKMJHP();
		CS_0024_003C_003E8__locals22._003C_003E4__this = this;
		CS_0024_003C_003E8__locals22.goodsData = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(Singleton<OILGONAIODM>.Instance.DAAJLPEFGJF);
		MJAMBLPCNLA.text = CS_0024_003C_003E8__locals22.goodsData.NPAELKKBLIA();
		uint iMJMMNPMIEH = (uint)CS_0024_003C_003E8__locals22.goodsData.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH;
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		CS_0024_003C_003E8__locals22.monthCard = Singleton<AccountNetCmdHandler>.Instance.BMCMJCACAKM(iMJMMNPMIEH);
		if (CS_0024_003C_003E8__locals22.monthCard != null && CS_0024_003C_003E8__locals22.monthCard.CDBNNOBMGMK > num)
		{
			int num2 = NJLJGIPKOMP.NKENDDOBFLL(CS_0024_003C_003E8__locals22.monthCard.CDBNNOBMGMK - num);
			MBDILMMLNHD.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(106019), num2);
			PMAABFLIPCO.gameObject.SetActive(value: true);
		}
		else
		{
			MBDILMMLNHD.text = "";
			PMAABFLIPCO.gameObject.SetActive(value: false);
		}
		CS_0024_003C_003E8__locals22.bigMonthCard = LKPKEOCIFAI.ILGNFMPHBPM.GetDataById(iMJMMNPMIEH);
		if (CS_0024_003C_003E8__locals22.bigMonthCard == null)
		{
			return;
		}
		DAHMOOJFHIJ.text = CS_0024_003C_003E8__locals22.goodsData.LOFOELMBDBM;
		BGBHGKGDPCC.text = CS_0024_003C_003E8__locals22.bigMonthCard.IDOCEIKFBEC.EFBNCCHMFCE;
		ButtonEventTriggerListener.GMBACJEEACH(OGBPGGELNEP).onClick = (GameObject go) =>
		{
			if (CS_0024_003C_003E8__locals22.monthCard != null && CS_0024_003C_003E8__locals22.monthCard.CDBNNOBMGMK - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() > (CS_0024_003C_003E8__locals22.bigMonthCard.ICDIJIBPLFG - 30) * 24 * 60 * 60)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(106045));
			}
			else
			{
				uint mJBHKKOHIMM = CS_0024_003C_003E8__locals22.goodsData.NDNLKANMBJF().IHCHOJFOAAJ;
				if (CS_0024_003C_003E8__locals22._003C_003E4__this.KDMJJGBAGNC)
				{
					mJBHKKOHIMM = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(Singleton<OILGONAIODM>.Instance.MKBMADHAOKH).NDNLKANMBJF().IHCHOJFOAAJ;
				}
				Singleton<OILGONAIODM>.Instance.ADCMFCCAMJK(mJBHKKOHIMM, (int errorCode) =>
				{
					if (errorCode == -1000001)
					{
						if (KBEBLHEANKM.LHPJEEKKJCE())
						{
							string[] param = new string[1] { Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString() };
							if (!KBEBLHEANKM.OKNPILEHHAG())
							{
								Singlet<PlatformLoginManager>.Instance.StatsEvent("monthlypass", param);
							}
							else
							{
								Singlet<PlatformLoginManager>.Instance.StatsEvent("stdmonthly", param);
							}
						}
						if (Singleton<EEDEOLNDCFF>.Instance.JBNMOLFINJJ().Count > 0)
						{
							Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
						}
						PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(106013));
						CS_0024_003C_003E8__locals22._003C_003E4__this.EOCMLIMIMBD();
						Singleton<OILGONAIODM>.Instance.BJLKBDLHAGE(IMBDBDFDNLH: false);
						CS_0024_003C_003E8__locals22._003C_003E4__this.JMIMJLGFKGJ();
						CS_0024_003C_003E8__locals22._003C_003E4__this.PGPOMELLNKP.JMIMJLGFKGJ();
						Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.BuyMonthCardLog, null, null);
					}
				});
			}
		};
		ButtonEventTriggerListener.GMBACJEEACH(ANOAGHGFDOJ).onClick = (GameObject go) =>
		{
			MessageBox.GDIJNFPJOMH(CS_0024_003C_003E8__locals22.bigMonthCard.FGEANDDHBBM.EFBNCCHMFCE, CS_0024_003C_003E8__locals22.bigMonthCard.CMNDMBHKHDM.EFBNCCHMFCE);
		};
		EMPCHDBPGLD();
	}

	private void DKLGEJOOMFE(int DLLNHEHNJLO, bool FGOFGGPIKEJ = true)
	{
		AMIFOLALMAD dataById = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(DLLNHEHNJLO);
		if (dataById != null)
		{
			DKLGEJOOMFE(dataById, FGOFGGPIKEJ);
		}
	}

	private List<LDLDDKKCPLH> ALFDKOGMHBG()
	{
		List<FOJHPAKEMGD> list = new List<FOJHPAKEMGD>();
		List<LDLDDKKCPLH> list2 = new List<LDLDDKKCPLH>();
		foreach (uint item in LKPKEOCIFAI.PFCLPIBLOFE.GetDataById(2L).BJHIGAPDGBP)
		{
			FOJHPAKEMGD dataById = LKPKEOCIFAI.GHKKHBMCDKO.GetDataById(item);
			if (Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(dataById.FPLAAHCJOOB) != null)
			{
				list.Add(dataById);
			}
		}
		list.Sort((FOJHPAKEMGD a, FOJHPAKEMGD b) =>
		{
			LDLDDKKCPLH lDLDDKKCPLH2 = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(a.FPLAAHCJOOB);
			LDLDDKKCPLH lDLDDKKCPLH3 = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(b.FPLAAHCJOOB);
			bool flag = lDLDDKKCPLH2.NGIAOPAAMNG() || lDLDDKKCPLH2.NABCGPPIHOL();
			bool flag2 = lDLDDKKCPLH3.NGIAOPAAMNG() || lDLDDKKCPLH3.NABCGPPIHOL();
			if (flag != flag2)
			{
				return flag.CompareTo(flag2);
			}
			return (a.IEHIOEDNFAH != b.IEHIOEDNFAH) ? a.IEHIOEDNFAH.CompareTo(b.IEHIOEDNFAH) : a.BJHIGAPDGBP.CompareTo(b.BJHIGAPDGBP);
		});
		foreach (FOJHPAKEMGD item2 in list)
		{
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(item2.FPLAAHCJOOB);
			if (lDLDDKKCPLH.AOJLKMGGJCD())
			{
				list2.Add(lDLDDKKCPLH);
				if (list2.Count == 4)
				{
					return list2;
				}
			}
		}
		return list2;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (GCCELMLAOCL != null)
		{
			GCCELMLAOCL.HEIOIBOCHLK();
			return;
		}
		Singleton<OILGONAIODM>.Instance.IPOKCGADAJF();
		BNFAIJCDGEK();
		if (OAJGGADPEJC != null)
		{
			OAJGGADPEJC.GetComponent<Image>().raycastTarget = true;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM is LEAPIPKKACH lEAPIPKKACH)
		{
			GOGBAJIGOOL = lEAPIPKKACH.MICMKHPPDJB;
			LGAEJGEBGBH = lEAPIPKKACH.IALKBGCDBPM;
			FLEEFEKAMLI = lEAPIPKKACH.NINHHMJAJCI;
			NIBKOEBCCAM = lEAPIPKKACH.AEOFEGLOJEC;
			KHPHGFGEPJP = lEAPIPKKACH.GDKHONMJFKM;
			KEHDEOBCJDB = lEAPIPKKACH.MBAKCFBFOND;
			NFPLDLBDDIB.Clear();
		}
		else if (MMCIMBBDCPD.CEGOMBCLFEM is int[] array)
		{
			GOGBAJIGOOL = 1u;
			LGAEJGEBGBH = (uint)array[0];
			FLEEFEKAMLI = (uint)array[1];
			if (array.Length > 2)
			{
				KALHHAMMDDA = (uint)array[2];
			}
			AMIFOLALMAD dataById = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(LGAEJGEBGBH);
			if (dataById != null)
			{
				if (dataById.MEPOINDCEPE != 0)
				{
					GOGBAJIGOOL = dataById.MEPOINDCEPE;
				}
				else
				{
					LGAEJGEBGBH = 0u;
					FLEEFEKAMLI = 0u;
				}
			}
		}
		else
		{
			GOGBAJIGOOL = 1u;
		}
		if (KHPHGFGEPJP != DKFHFGLLLFP.Default)
		{
			GCCELMLAOCL = MFNGJDHENHK.CPHAJOBJLKL(KHPHGFGEPJP);
		}
		if (GCCELMLAOCL != null)
		{
			GCCELMLAOCL.LPGHBBNLIFA(this, MMCIMBBDCPD.CEGOMBCLFEM as LEAPIPKKACH);
			return;
		}
		ButtonEventTriggerListener.GMBACJEEACH(OMBLGEKENFA).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(EOEFCKDNDBN).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(GNNAAIDPEDB).onClick = (GameObject PJIBLJBPEAO) =>
		{
			LEAPIPKKACH lCHDHKPOFMB = new LEAPIPKKACH
			{
				GDKHONMJFKM = DKFHFGLLLFP.WishList,
				IALKBGCDBPM = KEPLNHLKNDE
			};
			Singleton<KOOODOBOGBA>.Instance.COEDIAPMHBB(LODPNJFOIBN.UIStorePanelV2_WishList, lCHDHKPOFMB);
		};
		MLMKNPCIAIB(1381u, CJOOFPOCMDN);
		MLMKNPCIAIB(1601u, MFEGALAEBFD);
		MLMKNPCIAIB(1136u, JBGFNIKMEJL);
		MLMKNPCIAIB(1173u, LMEEJILCIEE);
		MLMKNPCIAIB(130004u, DBOKPMKODDA);
		MLMKNPCIAIB(130006u, FFBCKNGBBDP);
		MLMKNPCIAIB(OCCHHEPOCNL.ThemeActivityEnd, LKGAFLNJHPK);
		MLMKNPCIAIB(130007u, BFBLONCOEKG);
		IEFJJDIPBFP.JPCFHINBFMJ.LPGHBBNLIFA(MDBOOEDJLKF: true);
		HHLPNJJLHIL.KJKHOEOBEPE(GOGBAJIGOOL == 1);
		UIRedPointWatcher.FNHOIPPPNIL(OFDBLBPIFGG, "Main/Store/WishList");
		HINAMECIEJE = true;
		AMIFOLALMAD dataById2 = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(CLCNEMIOIOL);
		if (dataById2 != null)
		{
			foreach (uint item in dataById2.OINKMJNEJLD)
			{
				List<LDLDDKKCPLH> list = Singleton<OILGONAIODM>.Instance.JAHGMBHBOMN(item);
				if (list == null)
				{
					continue;
				}
				foreach (LDLDDKKCPLH item2 in list)
				{
					if (item2.AOJLKMGGJCD() && !item2.NGIAOPAAMNG())
					{
						HINAMECIEJE = false;
						break;
					}
				}
			}
		}
		LIINKIAEACH = new Dictionary<uint, LJBMNIJCHKH>
		{
			{
				JCLMAFOKILO,
				new DHFOMLDEJJI(this)
			},
			{
				KOFHCKCHNIO,
				new CPMICMPHBMC(this)
			},
			{
				GCOGGKFOGPD,
				new PKIJAKLELNI(this)
			}
		};
		DHBJPFLMHDK = new CKNAHKKBDFH(this);
		GHKKBNLIDIJ();
		CJGFIGEKJAN();
		CECDFMFDPDB(GOGBAJIGOOL);
		HNFDMIENHJF(LGAEJGEBGBH);
		EBPOFLJGDIC.JDDIIOKDCEM(HBMGLMINDLG.transform, CGGBCHEBMJL(LGAEJGEBGBH).IIOABMACGMK);
		OGGEODBDLNL();
	}

	private void FGKOBFPIPHF(uint IHCHOJFOAAJ)
	{
		List<DHINCIELGNC> list = LKPKEOCIFAI.GDHDKJJGHGB.GetList();
		list.Sort((DHINCIELGNC x, DHINCIELGNC y) =>
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((int[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (int)/*Error near IL_0003: Stack underflow*/;
			_ = /*Error near IL_0004: Stack underflow*/| /*Error near IL_0004: Stack underflow*/;
			/*Error near IL_0004: Invalid branch target*/;
		});
		int num = 0;
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			DHINCIELGNC oHOMHJMHJFB = list.get_Item(num2);
			if (OMMILDILLLK(oHOMHJMHJFB))
			{
				HGKKOCIJFKI hGKKOCIJFKI;
				if (BKMDKDHBOJA.Count <= num)
				{
					hGKKOCIJFKI = new HGKKOCIJFKI(EFJHCAJDKCM.GHHMGPGKEBD());
					BKMDKDHBOJA.Add(hGKKOCIJFKI);
				}
				else
				{
					hGKKOCIJFKI = BKMDKDHBOJA.get_Item(num);
				}
				hGKKOCIJFKI.AGHHMENBCAK(IDJOLHPECMD: true);
				hGKKOCIJFKI.PKBKGFGNFBL(oHOMHJMHJFB);
				num++;
			}
		}
	}

	private void ECMDIEOBAPA(GAEHHADCMCP OIAPNLFMIFI)
	{
		foreach (GAEHHADCMCP item in JBJAEPEMMNI)
		{
			item.CHHNILKHJAH(OIAPNLFMIFI.MDOEPDEILIN.IHCHOJFOAAJ == item.MDOEPDEILIN.IHCHOJFOAAJ);
		}
	}

	private void CJOOFPOCMDN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (MJNHLHOIFMD != null)
		{
			GOPHIEEKEKN();
		}
	}

	private void DKLGEJOOMFE(AMIFOLALMAD DMLAAAJAFLL, bool FGOFGGPIKEJ = true)
	{
		for (int i = 0; i < KHFLBANHPNC.Count; i++)
		{
			KHFLBANHPNC.get_Item(i).IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		int num = 0;
		for (int j = 0; j < DMLAAAJAFLL.OINKMJNEJLD.Count; j++)
		{
			CIGLIFJIPKP CS_0024_003C_003E8__locals13 = new CIGLIFJIPKP();
			CS_0024_003C_003E8__locals13._003C_003E4__this = this;
			CS_0024_003C_003E8__locals13.subTagId = DMLAAAJAFLL.OINKMJNEJLD[j];
			if (CS_0024_003C_003E8__locals13.subTagId == 110 && HINAMECIEJE)
			{
				continue;
			}
			PKPHAFMGFLC dataById = LKPKEOCIFAI.PLHJOBIOIGC.GetDataById(CS_0024_003C_003E8__locals13.subTagId);
			if (dataById == null || !HOMJKCMHFCE.LCKCNCHCODK(dataById.IHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.ShopSideTag) || !dataById.IOOMEFHFBLH(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()))
			{
				continue;
			}
			INLGAFIANEP iNLGAFIANEP;
			if (j >= KHFLBANHPNC.Count)
			{
				iNLGAFIANEP = new INLGAFIANEP(FNFBMBBINJL, LJBAECJBKDL: true);
				KHFLBANHPNC.Add(iNLGAFIANEP);
			}
			else
			{
				iNLGAFIANEP = KHFLBANHPNC.get_Item(j);
			}
			bool flag = true;
			if (CS_0024_003C_003E8__locals13.subTagId == KOFHCKCHNIO)
			{
				bool flag2 = Singleton<MKEEOCNKMMM>.Instance.CPFDFBDLDFF();
				MFNAEIDHGFJ mFNAEIDHGFJ = Singleton<MKEEOCNKMMM>.Instance.FPDLNCNNAMM();
				if (!flag2 || mFNAEIDHGFJ == null || mFNAEIDHGFJ.IAFJDOGNNLM <= 1)
				{
					flag = false;
				}
			}
			else if (CS_0024_003C_003E8__locals13.subTagId == FGCKIAEKFNL || CS_0024_003C_003E8__locals13.subTagId == CDLJPCKHIAG || CS_0024_003C_003E8__locals13.subTagId == DMHIIOOEMAK)
			{
				List<LDLDDKKCPLH> list = Singleton<OILGONAIODM>.Instance.LDNJGIMCPKE(CS_0024_003C_003E8__locals13.subTagId);
				int num2 = 0;
				foreach (LDLDDKKCPLH item in list)
				{
					if (item.AOJLKMGGJCD())
					{
						num2++;
					}
				}
				flag = num2 > 0;
			}
			if (flag)
			{
				num++;
			}
			iNLGAFIANEP.IIOABMACGMK.KJKHOEOBEPE(flag);
			iNLGAFIANEP.PKBKGFGNFBL(dataById, () =>
			{
				CS_0024_003C_003E8__locals13._003C_003E4__this.HBJMHOHCLGO(CS_0024_003C_003E8__locals13.subTagId);
			});
			iNLGAFIANEP.FDENLENAIDK();
			string jOKMLKMJMFD = Singleton<OILGONAIODM>.Instance.GNJPDACANBC.POGMIBNMEJP(DMLAAAJAFLL.IHCHOJFOAAJ, CS_0024_003C_003E8__locals13.subTagId);
			if (Singleton<EDKIFPKEJCF>.Instance.OCBFCECEKHL(jOKMLKMJMFD) != null)
			{
				iNLGAFIANEP.LMPMGLBBPHN(jOKMLKMJMFD);
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(jOKMLKMJMFD);
			}
			string jOKMLKMJMFD2 = Singleton<OILGONAIODM>.Instance.GNJPDACANBC.MBOKCNOCCIG(DMLAAAJAFLL.IHCHOJFOAAJ, CS_0024_003C_003E8__locals13.subTagId);
			if (Singleton<EDKIFPKEJCF>.Instance.OCBFCECEKHL(jOKMLKMJMFD2) != null)
			{
				iNLGAFIANEP.LMPMGLBBPHN(jOKMLKMJMFD2);
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(jOKMLKMJMFD2);
			}
		}
		if (FGOFGGPIKEJ)
		{
			if (FLEEFEKAMLI != 0)
			{
				HBJMHOHCLGO(FLEEFEKAMLI);
				FLEEFEKAMLI = 0u;
			}
			else if (DMLAAAJAFLL.OINKMJNEJLD.Count > 0)
			{
				HBJMHOHCLGO(DMLAAAJAFLL.OINKMJNEJLD[0]);
			}
		}
		FNFBMBBINJL.KJKHOEOBEPE(num > 1);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		NDMNNPLNCFO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LeftTabContent");
		JHHAIGMEFAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MonthlyCardBuy");
		FHBBGIPLPIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ComBuy");
		HKKLLGABOOI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CreditBuy");
		NNBDHNNMMDB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_BuyContent");
		KKHLPAKDHKF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CreditContent");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		DAHMOOJFHIJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name1");
		MBDILMMLNHD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time1");
		BGBHGKGDPCC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info1");
		KHFNHKIBFEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Icon");
		GHDMDAPFCCB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Buy");
		ANOAGHGFDOJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Icon1");
		OGBPGGELNEP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Buy1");
		KMBMNKJDCCF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_GrpTabList");
		JDDFHDLEILD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_Content");
		MLABGDADPNB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_Content1");
		FDPDBEDDCJL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_GrpCurrency");
		NGAJAJELKEO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Buy");
		MJAMBLPCNLA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Buy1");
		PMAABFLIPCO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PlusTitle");
		APKEIHHJHMI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NormalTitle");
		JPLMDNAPDAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSkin");
		EPCALAJDNLA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_Content2");
		FNFBMBBINJL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TopTabContent");
		DOMEDHFJEBC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponSkinBuyContent");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		PCDAIGGMDHP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lock");
		OAJGGADPEJC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBg");
		NLFMHDOKNOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDiscount");
		DDMNFKHGCPJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time2");
		JHMAABNFFJK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Text");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		BLNDFGMHNPO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBuyWithScreen");
		BBFBEAPKHFD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChainGift");
		FGCCJGONEGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChainGiftContent");
		GKJBKLCAAOD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNewArrivals");
		EPMPLPGCNAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNone");
		IBMDFFFBEMO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpWeaponSkin");
		FOHKFOMBHAF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpWeaponSkinSuit");
		JOCFDNEJFIG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSlc_WeaponSkin");
		EHJIBCADIMF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSlc_WeaponSkinSuit");
		EFJHCAJDKCM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Barter");
		CCNBMCCCKJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBarter");
		NDBICIBIAKF = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpComBuy");
		GHFBOFDDNPK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ClassifyGift");
		EPFJOKAMHBC = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mScsc_ClassifyGift");
		LHMIHFEBICK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WishList");
		HHLPNJJLHIL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WishListEntrance");
		GNNAAIDPEDB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_WishListEntrance");
		OFDBLBPIFGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WishListRedPoint");
		HBMGLMINDLG = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScroll_LeftTab");
		OLNEBADPMAJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_WishListEntrance");
		JOHNDPBGMCK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WishListStore");
		OHLFAIIJBOC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_WishListStore");
		FGPPPHHFMNE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Screen");
		KOEMFPAPADA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Screen");
		NHNLJLOENDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFestiveGiftBox");
		JKGFHJNDBJI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_FestiveGift");
		IIGOKPJENCM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFestiveGiftState");
		DJPKMMGPJKO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FestiveGiftName");
		JHGKNMDHPNJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FestiveGiftDesc");
		LOICGDOPMGM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_FestiveGiftItem");
		LFBHHHBMCDE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FestiveGift1");
		EOCKJKINMKH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_FestiveGift");
		JKKMHPFMMHP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FestiveGift2");
		MPCONKOCIIJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FestiveGift3");
		CANAMPENKBE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSoldout");
		FNEGFDOANND = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFestiveGiftLimit");
		COMGLAIDAGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FestiveGiftSpineL");
		DBLOJELNLHO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FestiveGiftSpineR");
		KHAJGIIAPPG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_FestiveGiftBg");
		BHOMPMDIBLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FestiveGiftInfo");
		BAAHOJJIHEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RegressSign");
		PLHOJFIOEJM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_RegressGoods");
		EMNKHHKHDEM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Regress");
		BABHCLICKOD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSeasonTitle");
	}

	private void CPILNDMEDDA()
	{
		foreach (INLGAFIANEP item in KHFLBANHPNC)
		{
			if (item.JMPMDLNJKKJ())
			{
				if (item.DLLNHEHNJLO == KOFHCKCHNIO)
				{
					if (Singleton<MKEEOCNKMMM>.Instance.CPFDFBDLDFF())
					{
						long bNAJLNADEPE = Singleton<MKEEOCNKMMM>.Instance.DMOHGDOLALP();
						string cKDEHPPKOEB = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(106307L).NHIJNFCHPLL), NJLJGIPKOMP.OMJAEGCHDKI(bNAJLNADEPE));
						item.KEMLBJIJAEE(NMBFAHLNFFF: true, cKDEHPPKOEB);
					}
					else
					{
						item.KEMLBJIJAEE(NMBFAHLNFFF: false);
					}
				}
				else
				{
					item.KEMLBJIJAEE(NMBFAHLNFFF: false);
				}
			}
			else
			{
				item.KEMLBJIJAEE(NMBFAHLNFFF: false);
			}
		}
		if (KEPLNHLKNDE != LJBKENLPIFG)
		{
			return;
		}
		long num = Singleton<MKEEOCNKMMM>.Instance.DMOHGDOLALP();
		if (num <= 0 || DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < num || PHNFIKMMCPF)
		{
			return;
		}
		PHNFIKMMCPF = true;
		if (DLEHIDHIMGE == KOFHCKCHNIO)
		{
			MessageBox.KMAIKLFCPGD(HOMJKCMHFCE.OEFJKLGKDEC(106308), (object ACCGGGPIHAM) =>
			{
				OICBBCENBPF(LJBKENLPIFG, KOIOGLNOFPH: true);
			}, null, MessageBox.MNHIMMPCGOE.eMidBtn);
		}
		else
		{
			DKLGEJOOMFE((int)LJBKENLPIFG, FGOFGGPIKEJ: false);
		}
	}

	[CompilerGenerated]
	private void IGGIODJJIEJ(object ACCGGGPIHAM)
	{
		FLEEFEKAMLI = DLEHIDHIMGE;
		OICBBCENBPF(KEPLNHLKNDE, KOIOGLNOFPH: true);
		GDOAEICICEE = false;
	}

	private void CJGFIGEKJAN()
	{
		if (PGPOMELLNKP == null)
		{
			PGPOMELLNKP = new FEHNDODJBDM(GKJBKLCAAOD);
		}
		PGPOMELLNKP.FJJIKNKNOOB(this);
		PGPOMELLNKP.IINNCIEKELB(GNGDBMOLANA());
		PGPOMELLNKP.JIJHPPEIGLI(ALFDKOGMHBG());
		PGPOMELLNKP.OBALBFCCIJC();
	}

	private void LMEEJILCIEE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JCACACIPABE();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		if (GCCELMLAOCL != null)
		{
			GCCELMLAOCL.HEKGDJBHLCE();
		}
		else if (KJLENLPMCCH && JBBPHBINLJM != null)
		{
			KJLENLPMCCH = false;
			DHCNKIKDGHN(JBBPHBINLJM, AOLPHBJAMHO: false);
		}
	}

	private void DHCNKIKDGHN(PKPHAFMGFLC KNPPFIOIELF, bool AOLPHBJAMHO = true)
	{
		EPMPLPGCNAN.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		foreach (CEDNOHPGLMO item in GGMGMGNFPAP)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		foreach (DMAKGJOIPAC item2 in OHGMCCPLIMK)
		{
			item2.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		foreach (GAEHHADCMCP item3 in JBJAEPEMMNI)
		{
			item3.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		foreach (ACCLHPPKMFB item4 in APEJMHBKPNK)
		{
			item4.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		foreach (HGKKOCIJFKI item5 in BKMDKDHBOJA)
		{
			item5.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		POHMCJOBCEN(KNPPFIOIELF);
		if (LIINKIAEACH.TryGetValue(KNPPFIOIELF.IHCHOJFOAAJ, out var value))
		{
			if (NBLINEDKAOJ != null && NBLINEDKAOJ != value)
			{
				NBLINEDKAOJ.BNMIMODLHDJ();
			}
			NBLINEDKAOJ = value;
			NBLINEDKAOJ.FJCKNDEFDKB();
			NBLINEDKAOJ.JNCHBEHOKEL(KNPPFIOIELF, AOLPHBJAMHO);
			NBLINEDKAOJ.JEADCDLBMBI(OABJAOECNNF.JPCDKDEOKMG.MDDMEIPDLPC);
		}
		else
		{
			bool flag = false;
			if (KNPPFIOIELF.IHCHOJFOAAJ == LKOIPBEOOJL)
			{
				EOCMLIMIMBD();
				GJLOCKJFLCP();
			}
			else if (KNPPFIOIELF.IHCHOJFOAAJ == 101)
			{
				List<LDLDDKKCPLH> list = Singleton<OILGONAIODM>.Instance.JAHGMBHBOMN(KNPPFIOIELF.IHCHOJFOAAJ);
				for (int i = 0; i < list.Count; i++)
				{
					LDLDDKKCPLH dMLAAAJAFLL = list.get_Item(i);
					CEDNOHPGLMO cEDNOHPGLMO;
					if (GGMGMGNFPAP.Count <= i)
					{
						cEDNOHPGLMO = new CEDNOHPGLMO(KKHLPAKDHKF);
						GGMGMGNFPAP.Add(cEDNOHPGLMO);
					}
					else
					{
						cEDNOHPGLMO = GGMGMGNFPAP.get_Item(i);
					}
					cEDNOHPGLMO.PKBKGFGNFBL(dMLAAAJAFLL);
					cEDNOHPGLMO.AGHHMENBCAK(IDJOLHPECMD: true);
				}
				if (AOLPHBJAMHO)
				{
					KKHLPAKDHKF.GetComponent<MonoScrollerFadeManager>().enabled = false;
					KKHLPAKDHKF.GetComponent<MonoScrollerFadeManager>().enabled = true;
				}
			}
			else if (KNPPFIOIELF.IHCHOJFOAAJ == KMOEIHEOFFE)
			{
				OGBLKEOHGLJ(KNPPFIOIELF);
			}
			else if (KNPPFIOIELF.IHCHOJFOAAJ == 112)
			{
				CJGFIGEKJAN();
			}
			else if (KNPPFIOIELF.IHCHOJFOAAJ == FGCKIAEKFNL)
			{
				IJNIPOJEEDO(FGCKIAEKFNL);
			}
			else if (KNPPFIOIELF.IHCHOJFOAAJ == CDLJPCKHIAG)
			{
				DDEEDGBBOCJ(CDLJPCKHIAG);
			}
			else if (KNPPFIOIELF.IHCHOJFOAAJ == 225)
			{
				FGKOBFPIPHF(225u);
			}
			else if (EHOEOFJHKEF)
			{
				CPOFBFKFDBL(KNPPFIOIELF);
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				if (NBLINEDKAOJ != DHBJPFLMHDK)
				{
					NBLINEDKAOJ?.BNMIMODLHDJ();
					NBLINEDKAOJ = null;
					NBLINEDKAOJ = DHBJPFLMHDK;
					NBLINEDKAOJ.FJCKNDEFDKB();
				}
				NBLINEDKAOJ.JNCHBEHOKEL(KNPPFIOIELF, AOLPHBJAMHO);
				NBLINEDKAOJ.JEADCDLBMBI(OABJAOECNNF.JPCDKDEOKMG.MDDMEIPDLPC);
			}
			else
			{
				NBLINEDKAOJ?.BNMIMODLHDJ();
				NBLINEDKAOJ = null;
			}
		}
		CPILNDMEDDA();
		JMIMJLGFKGJ();
		NDBICIBIAKF.normalizedPosition = Vector2.one;
		if (GOGBAJIGOOL != 1)
		{
			HHLPNJJLHIL.KJKHOEOBEPE(Singleton<OILGONAIODM>.Instance.MPCIEECNKCH(KNPPFIOIELF.IHCHOJFOAAJ));
		}
	}

	private List<LDLDDKKCPLH> GNGDBMOLANA()
	{
		List<FOJHPAKEMGD> list = new List<FOJHPAKEMGD>();
		List<LDLDDKKCPLH> list2 = new List<LDLDDKKCPLH>();
		foreach (uint item in LKPKEOCIFAI.PFCLPIBLOFE.GetDataById(1L).BJHIGAPDGBP)
		{
			FOJHPAKEMGD dataById = LKPKEOCIFAI.GHKKHBMCDKO.GetDataById(item);
			list.Add(dataById);
		}
		list.Sort((FOJHPAKEMGD a, FOJHPAKEMGD b) =>
		{
			LDLDDKKCPLH lDLDDKKCPLH2 = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(a.FPLAAHCJOOB);
			LDLDDKKCPLH lDLDDKKCPLH3 = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(b.FPLAAHCJOOB);
			bool flag = ((!Singleton<OILGONAIODM>.Instance.IPNBMGJLDKO(lDLDDKKCPLH2)) ? Singleton<OILGONAIODM>.Instance.JEAKDGJKIBP(lDLDDKKCPLH2) : (Singleton<OILGONAIODM>.Instance.JEAKDGJKIBP(lDLDDKKCPLH2) && Singleton<OILGONAIODM>.Instance.KEBIEPFFFCH(lDLDDKKCPLH2.IHCHOJFOAAJ)));
			bool flag2 = ((!Singleton<OILGONAIODM>.Instance.IPNBMGJLDKO(lDLDDKKCPLH3)) ? Singleton<OILGONAIODM>.Instance.JEAKDGJKIBP(lDLDDKKCPLH3) : (Singleton<OILGONAIODM>.Instance.JEAKDGJKIBP(lDLDDKKCPLH3) && Singleton<OILGONAIODM>.Instance.KEBIEPFFFCH(lDLDDKKCPLH3.IHCHOJFOAAJ)));
			if (flag != flag2)
			{
				return flag.CompareTo(flag2);
			}
			if (flag)
			{
				uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				bool flag3 = a.FAGLEFNDPLG > 0 && num > a.FAGLEFNDPLG && !Singleton<OILGONAIODM>.Instance.KEBIEPFFFCH(lDLDDKKCPLH2.IHCHOJFOAAJ);
				bool flag4 = b.FAGLEFNDPLG > 0 && num > b.FAGLEFNDPLG && !Singleton<OILGONAIODM>.Instance.KEBIEPFFFCH(lDLDDKKCPLH3.IHCHOJFOAAJ);
				if (flag3 != flag4)
				{
					return -flag3.CompareTo(flag4);
				}
			}
			return (a.IEHIOEDNFAH != b.IEHIOEDNFAH) ? a.IEHIOEDNFAH.CompareTo(b.IEHIOEDNFAH) : a.BJHIGAPDGBP.CompareTo(b.BJHIGAPDGBP);
		});
		foreach (FOJHPAKEMGD item2 in list)
		{
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(item2.FPLAAHCJOOB);
			if (lDLDDKKCPLH.AOJLKMGGJCD())
			{
				list2.Add(lDLDDKKCPLH);
				if (list2.Count == 4)
				{
					return list2;
				}
			}
		}
		return list2;
	}

	private void JBGFNIKMEJL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object BPHHALPPCME) =>
		{
			JCACACIPABE();
		});
	}

	[CompilerGenerated]
	private void HDFPPGGCHHG(object ACCGGGPIHAM)
	{
		OICBBCENBPF(LJBKENLPIFG, KOIOGLNOFPH: true);
	}

	private void NIJMDDGHKBM()
	{
		JNGDKALCBHO.Clear();
		List<PJJEIAAPKKL> list = new List<PJJEIAAPKKL>();
		if (DLEHIDHIMGE == DMEAPJGGEGB)
		{
			foreach (PJJEIAAPKKL item in NKHOAODCAHC)
			{
				List<LDLDDKKCPLH> list2 = ((item.BJHIGAPDGBP == GMNJDLCJFMC) ? KCKGJPHEGLK : Singleton<OILGONAIODM>.Instance.KJJJGJBCHAL(DMEAPJGGEGB, item.BJHIGAPDGBP));
				bool flag = false;
				bool flag2 = true;
				foreach (LDLDDKKCPLH item2 in list2)
				{
					if (item2.AOJLKMGGJCD())
					{
						flag = true;
						if (!item2.NGIAOPAAMNG())
						{
							flag2 = false;
						}
					}
				}
				if (flag)
				{
					if (flag2)
					{
						list.Add(item);
					}
					else
					{
						JNGDKALCBHO.Add(item);
					}
				}
			}
			{
				foreach (PJJEIAAPKKL item3 in list)
				{
					JNGDKALCBHO.Add(item3);
				}
				return;
			}
		}
		foreach (PJJEIAAPKKL item4 in NKHOAODCAHC)
		{
			bool flag3 = false;
			bool flag4 = true;
			foreach (LDLDDKKCPLH item5 in Singleton<OILGONAIODM>.Instance.KJJJGJBCHAL(DLEHIDHIMGE, item4.BJHIGAPDGBP))
			{
				if (item5.AOJLKMGGJCD())
				{
					flag3 = true;
					if (!item5.NGIAOPAAMNG())
					{
						flag4 = false;
					}
				}
			}
			if (flag3)
			{
				if (flag4)
				{
					list.Add(item4);
				}
				else
				{
					JNGDKALCBHO.Add(item4);
				}
			}
		}
		foreach (PJJEIAAPKKL item6 in list)
		{
			JNGDKALCBHO.Add(item6);
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (GCCELMLAOCL != null)
		{
			GCCELMLAOCL.ALOHINJCNFG();
			return;
		}
		KALHHAMMDDA = 0u;
		JMIMJLGFKGJ();
		typeof(PlatformLoginManager).GetMethod("QueryPendingTransaction")?.Invoke(Singlet<PlatformLoginManager>.Instance, new object[0]);
		JIMPEEPEDEG();
	}

	private void LKGAFLNJHPK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		if (num == 0)
		{
			return;
		}
		DALANANJKPD dataById = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(NIBKOEBCCAM);
		if (dataById == null)
		{
			return;
		}
		foreach (uint item in dataById.FOPMADAGIDE)
		{
			if (num == item)
			{
				Singleton<FDBHFFLALCK>.Instance.ONFBCPBJIOB();
				break;
			}
		}
	}

	private void CECDFMFDPDB(uint HFANBCHLOLL)
	{
		HGMMDLKIBHD dataById = LKPKEOCIFAI.ELPMJIAEALO.GetDataById(HFANBCHLOLL);
		if (dataById == null)
		{
			return;
		}
		GOGBAJIGOOL = HFANBCHLOLL;
		List<AMIFOLALMAD> list = new List<AMIFOLALMAD>();
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			AMIFOLALMAD dataById2 = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (HOMJKCMHFCE.LCKCNCHCODK(dataById.BJHIGAPDGBP[i], HOMJKCMHFCE.AMIMOHLAOML.ShopSideTag))
			{
				list.Add(dataById2);
			}
		}
		list.Sort((AMIFOLALMAD a, AMIFOLALMAD b) => a.HDLBLNMJEIF.CompareTo(b.HDLBLNMJEIF));
		int num = 0;
		using List<AMIFOLALMAD>.Enumerator enumerator = list.GetEnumerator();
		while (enumerator.MoveNext())
		{
			ADCEKHEDBBG aDCEKHEDBBG = new ADCEKHEDBBG();
			aDCEKHEDBBG._003C_003E4__this = this;
			aDCEKHEDBBG.data = enumerator.Current;
			BPLOKOEODII CS_0024_003C_003E8__locals14 = new BPLOKOEODII();
			CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1 = aDCEKHEDBBG;
			if (CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1.data.IHCHOJFOAAJ == CLCNEMIOIOL)
			{
				continue;
			}
			if (num < JLGOOCCGJCM.Count)
			{
				CS_0024_003C_003E8__locals14.item = JLGOOCCGJCM.get_Item(num);
			}
			else
			{
				CS_0024_003C_003E8__locals14.item = new DFDIFPEGIKI(NDMNNPLNCFO);
				JLGOOCCGJCM.Add(CS_0024_003C_003E8__locals14.item);
			}
			num++;
			CS_0024_003C_003E8__locals14.item.PKBKGFGNFBL(CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1.data, () =>
			{
				if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB((uint)CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1.data.AKJFLNJEBCF))
				{
					if (!CS_0024_003C_003E8__locals14.item.CDDJKLOJGNF)
					{
						CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1._003C_003E4__this.OICBBCENBPF(CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1.data.IHCHOJFOAAJ);
					}
					else
					{
						long num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
						if (num2 < CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1.data.MNHAHNPNCGH)
						{
							PDOCNHDPILG.DLPJCGHFIBL(string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(273013L).NHIJNFCHPLL), DKPKAKAEJLO.FGFEBGGJAKA((uint)(CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1.data.MNHAHNPNCGH - num2))));
						}
						else
						{
							PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(273017L).NHIJNFCHPLL));
						}
					}
				}
				else
				{
					PDOCNHDPILG.DLPJCGHFIBL(MHCKECCEIAH.HIGIFJNJEGD(LKPKEOCIFAI.KLJENOKHPAH.GetDataById(CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1.data.AKJFLNJEBCF)));
				}
			});
		}
	}

	[CompilerGenerated]
	private void AFKIALFOKIM(object BPNAMLNEDMJ)
	{
		EPFJOKAMHBC.OOBMAFNFHCM();
	}

	private void GHKKBNLIDIJ()
	{
		KCKGJPHEGLK = (from i in Singleton<OILGONAIODM>.Instance.KJJJGJBCHAL(DMEAPJGGEGB, GMNJDLCJFMC)
			where Singleton<OILGONAIODM>.Instance.NFMCCHKFGFG(i.MNHAHNPNCGH, i.DPNEGCDHJHI)
			select i).OrderBy((Func<LDLDDKKCPLH, int>)((LDLDDKKCPLH a) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF3*/;
		})).ThenBy((Func<LDLDDKKCPLH, uint>)((LDLDDKKCPLH a) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF7*/;
		})).ToList();
		NKHOAODCAHC = LKPKEOCIFAI.DEFFCAFDMJM.GetList();
		NKHOAODCAHC.Sort((PJJEIAAPKKL a, PJJEIAAPKKL b) => a.IEHIOEDNFAH.CompareTo(b.IEHIOEDNFAH));
		EPFJOKAMHBC.FNDPOPNPFMI = AMHAMPLIMEF;
		EPFJOKAMHBC.PLPAJEHLGFB = JHBEFPEMNFC;
	}

	private void DHACMKIGKKN(uint KLCNCCJPEDJ)
	{
		JHHAIGMEFAL.KJKHOEOBEPE(KEPLNHLKNDE == MCEFLNFELNC);
		CCNBMCCCKJP.KJKHOEOBEPE(KEPLNHLKNDE == NMENFFPDONH);
		BLNDFGMHNPO.KJKHOEOBEPE(KEPLNHLKNDE != MCEFLNFELNC);
		GKJBKLCAAOD.KJKHOEOBEPE(KEPLNHLKNDE == BJAEFPJEHPP);
		bool jLDANEKNAAH = KEPLNHLKNDE == GMAJOMGALBG;
		EHOEOFJHKEF = DALPCFEJMIF(KLCNCCJPEDJ);
		bool jLDANEKNAAH2 = KLCNCCJPEDJ == FGCKIAEKFNL;
		bool jLDANEKNAAH3 = KLCNCCJPEDJ == CDLJPCKHIAG;
		IBMDFFFBEMO.KJKHOEOBEPE(jLDANEKNAAH3);
		FOHKFOMBHAF.KJKHOEOBEPE(jLDANEKNAAH2);
		HKKLLGABOOI.KJKHOEOBEPE(jLDANEKNAAH);
		GHFBOFDDNPK.KJKHOEOBEPE(EHOEOFJHKEF);
		JIMPEEPEDEG();
	}

	[CompilerGenerated]
	private void HBDPAIGPHLP(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private DFDIFPEGIKI CGGBCHEBMJL(uint HNDJFLMBJMI)
	{
		int index = 0;
		for (int num = JLGOOCCGJCM.Count - 1; num >= 0; num--)
		{
			DFDIFPEGIKI dFDIFPEGIKI = JLGOOCCGJCM.get_Item(num);
			if (!dFDIFPEGIKI.CDDJKLOJGNF)
			{
				if (dFDIFPEGIKI.DLLNHEHNJLO == HNDJFLMBJMI)
				{
					index = num;
					break;
				}
				index = num;
			}
		}
		return JLGOOCCGJCM.get_Item(index);
	}

	private void JHBEFPEMNFC(int JFDBEBMJNEE, LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= JNGDKALCBHO.Count || !(OIAPNLFMIFI.DMLAAAJAFLL is KABNCHHAKJF kABNCHHAKJF))
		{
			return;
		}
		kABNCHHAKJF.PKBKGFGNFBL(JPKBLHJDOAI.MEKONCAOKFG(JNGDKALCBHO.get_Item(JFDBEBMJNEE).MOLMKCBPIAH));
		bool flag = JNGDKALCBHO.get_Item(JFDBEBMJNEE).BJHIGAPDGBP == GMNJDLCJFMC;
		List<LDLDDKKCPLH> list = ((flag && DLEHIDHIMGE == DMEAPJGGEGB) ? KCKGJPHEGLK : Singleton<OILGONAIODM>.Instance.KJJJGJBCHAL(DLEHIDHIMGE, JNGDKALCBHO.get_Item(JFDBEBMJNEE).BJHIGAPDGBP));
		_ = KCKGJPHEGLK.Count;
		if (flag)
		{
			for (int i = 0; i < KCKGJPHEGLK.Count && KCKGJPHEGLK.get_Item(i).NGIAOPAAMNG(); i++)
			{
			}
		}
		RectTransform nMMILDIJDLE = kABNCHHAKJF.INCFAMAAHEP();
		foreach (CLHCJFDJOKG item in kABNCHHAKJF.NBGJBKAKGMN)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		int num = 0;
		foreach (LDLDDKKCPLH item2 in list)
		{
			if (item2.AOJLKMGGJCD())
			{
				CLHCJFDJOKG cLHCJFDJOKG;
				if (num >= kABNCHHAKJF.NBGJBKAKGMN.Count)
				{
					cLHCJFDJOKG = new CLHCJFDJOKG(nMMILDIJDLE);
					kABNCHHAKJF.NBGJBKAKGMN.Add(cLHCJFDJOKG);
				}
				else
				{
					cLHCJFDJOKG = kABNCHHAKJF.NBGJBKAKGMN.get_Item(num);
				}
				cLHCJFDJOKG.AGHHMENBCAK(IDJOLHPECMD: true);
				cLHCJFDJOKG.PKBKGFGNFBL(item2);
				cLHCJFDJOKG.IONGEMLGIAF(KEPLNHLKNDE, OABJAOECNNF.CDDJKLOJGNF);
				num++;
			}
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (GCCELMLAOCL != null)
		{
			GCCELMLAOCL.LKOLLIOIEBI();
			return;
		}
		if (KJLENLPMCCH && IFDDKIFCGEA)
		{
			KJLENLPMCCH = false;
			if (JBBPHBINLJM != null)
			{
				DHCNKIKDGHN(JBBPHBINLJM, OKHLFFGFCAB);
			}
		}
		if (Time.time - FDFDOEDBCKE < 1f)
		{
			return;
		}
		FDFDOEDBCKE = Time.time;
		foreach (DFDIFPEGIKI item in JLGOOCCGJCM)
		{
			item.Update();
			if (item.DLLNHEHNJLO != CLCNEMIOIOL)
			{
				continue;
			}
			if (HINAMECIEJE)
			{
				item.AGHHMENBCAK(IDJOLHPECMD: false);
				continue;
			}
			AMIFOLALMAD dataById = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(CLCNEMIOIOL);
			bool flag = false;
			long num = 0L;
			foreach (uint item2 in dataById.OINKMJNEJLD)
			{
				List<LDLDDKKCPLH> list = Singleton<OILGONAIODM>.Instance.JAHGMBHBOMN(item2);
				if (list == null)
				{
					continue;
				}
				foreach (LDLDDKKCPLH item3 in list)
				{
					if (item3.AOJLKMGGJCD())
					{
						flag = true;
						if (num == 0L || item3.DPNEGCDHJHI > num)
						{
							num = item3.DPNEGCDHJHI;
						}
					}
				}
			}
			item.AGHHMENBCAK(flag);
			if (flag)
			{
				item.GLLIJFLJDIK(num > 0);
				if (num > 0)
				{
					item.LEBKLCHKDGI(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260266), Singleton<OILGONAIODM>.Instance.GKAKKFBHHDO(num)));
				}
			}
			if (!flag && KEPLNHLKNDE == CLCNEMIOIOL)
			{
				OICBBCENBPF(LJBKENLPIFG);
			}
		}
		if (NBLINEDKAOJ != null)
		{
			NBLINEDKAOJ.Update();
		}
		foreach (GAEHHADCMCP item4 in JBJAEPEMMNI)
		{
			if (item4.IIOABMACGMK.gameObject.activeInHierarchy)
			{
				item4.Update();
			}
		}
		foreach (ACCLHPPKMFB item5 in APEJMHBKPNK)
		{
			if (item5.IIOABMACGMK.gameObject.activeInHierarchy)
			{
				item5.Update();
			}
		}
		foreach (HGKKOCIJFKI item6 in BKMDKDHBOJA)
		{
			if (item6.IIOABMACGMK.gameObject.activeInHierarchy)
			{
				item6.Update();
			}
		}
		HCMICCPDHME();
		EMPCHDBPGLD();
		JMINGCNJHIG();
		CPILNDMEDDA();
	}

	public void JMIMJLGFKGJ()
	{
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Store");
		ADJIIEBDLJJ();
	}

	[CompilerGenerated]
	private void IHCMBDLGMMB(object BPHHALPPCME)
	{
		JCACACIPABE();
	}

	protected override void IAADGMJOODK()
	{
		if (GCCELMLAOCL != null)
		{
			GCCELMLAOCL.IAADGMJOODK();
			base.IAADGMJOODK();
		}
		else
		{
			base.IAADGMJOODK();
		}
	}

	private void OICBBCENBPF(uint DLLNHEHNJLO, bool KOIOGLNOFPH = false)
	{
		GLMJCKDKEHP CS_0024_003C_003E8__locals7 = new GLMJCKDKEHP();
		CS_0024_003C_003E8__locals7.tagId = DLLNHEHNJLO;
		if (!KOIOGLNOFPH && KEPLNHLKNDE == CS_0024_003C_003E8__locals7.tagId)
		{
			return;
		}
		OABJAOECNNF = JLGOOCCGJCM.Find((DFDIFPEGIKI i) => i.DLLNHEHNJLO == CS_0024_003C_003E8__locals7.tagId && i.JMPMDLNJKKJ());
		if (OABJAOECNNF == null)
		{
			if (CS_0024_003C_003E8__locals7.tagId == CLCNEMIOIOL)
			{
				OICBBCENBPF(LJBKENLPIFG);
			}
			else if (CS_0024_003C_003E8__locals7.tagId != MCEFLNFELNC)
			{
				OICBBCENBPF(MCEFLNFELNC);
			}
			return;
		}
		AMIFOLALMAD dataById = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(CS_0024_003C_003E8__locals7.tagId);
		if (dataById == null)
		{
			return;
		}
		KEPLNHLKNDE = CS_0024_003C_003E8__locals7.tagId;
		foreach (DFDIFPEGIKI item in JLGOOCCGJCM)
		{
			item.KBHKCIHMBBK(JJBLGHEKMCD: false);
		}
		OABJAOECNNF.KBHKCIHMBBK(JJBLGHEKMCD: true);
		DKLGEJOOMFE(dataById);
		if (OABJAOECNNF.DLLNHEHNJLO == MCEFLNFELNC)
		{
			Singleton<OILGONAIODM>.Instance.BJLKBDLHAGE(IMBDBDFDNLH: true);
			JMIMJLGFKGJ();
			PGPOMELLNKP.JMIMJLGFKGJ();
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(301083u, LODPNJFOIBN.UIStorePanelV2, OABJAOECNNF.BNMGLCDJFAD());
	}

	private void ADJIIEBDLJJ()
	{
		foreach (DFDIFPEGIKI item in JLGOOCCGJCM)
		{
			AMIFOLALMAD dataById = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(item.DLLNHEHNJLO);
			if (dataById != null && Singleton<OILGONAIODM>.Instance.GNJPDACANBC.NFILJDCEMCK(dataById.MEPOINDCEPE))
			{
				string jOKMLKMJMFD = Singleton<OILGONAIODM>.Instance.GNJPDACANBC.JBFCGPLIIDK(dataById.IHCHOJFOAAJ);
				item.FNHOIPPPNIL(jOKMLKMJMFD);
				Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI(jOKMLKMJMFD);
				continue;
			}
			item.GIKJINDPGJH();
			bool flag = false;
			if (item.DLLNHEHNJLO == BJAEFPJEHPP)
			{
				flag |= Singleton<OILGONAIODM>.Instance.DIAEGGLNEGO();
				flag |= PGPOMELLNKP.JMFABCAOCEC.Exists(Singleton<OILGONAIODM>.Instance.IIIJKDBODKN);
			}
			if (item.DLLNHEHNJLO == MCEFLNFELNC)
			{
				flag |= Singleton<OILGONAIODM>.Instance.DIAEGGLNEGO();
			}
			item.LIECKMJFODD(flag);
		}
	}

	private void JMINGCNJHIG()
	{
		if (EPFJOKAMHBC.NGKDJOAJPGD == null)
		{
			return;
		}
		foreach (LoopListViewItem2ForChat item in EPFJOKAMHBC.LIEAFHPMJJP())
		{
			foreach (CLHCJFDJOKG item2 in ((KABNCHHAKJF)item.DMLAAAJAFLL).NBGJBKAKGMN)
			{
				if (item2.IIOABMACGMK.gameObject.activeInHierarchy)
				{
					item2.Update();
				}
			}
		}
	}

	private void AMHAMPLIMEF(LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		KABNCHHAKJF iMBDBDFDNLH = new KABNCHHAKJF(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void MFEGALAEBFD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (MJNHLHOIFMD != null)
		{
			JCACACIPABE();
		}
	}

	private void OGGEODBDLNL()
	{
		if (!(BABHCLICKOD == null))
		{
			BABHCLICKOD.KJKHOEOBEPE(KEHDEOBCJDB);
			if (KEHDEOBCJDB && !(EBNHPCAAKLG != null))
			{
				EBNHPCAAKLG = Singleton<MHJIIPMGNOD>.Instance.FMAMLBCNBHD(BABHCLICKOD);
			}
		}
	}

	[CompilerGenerated]
	private void GGAAKBBCCEH(GameObject PJIBLJBPEAO)
	{
		LEAPIPKKACH lCHDHKPOFMB = new LEAPIPKKACH
		{
			GDKHONMJFKM = DKFHFGLLLFP.WishList,
			IALKBGCDBPM = KEPLNHLKNDE
		};
		Singleton<KOOODOBOGBA>.Instance.COEDIAPMHBB(LODPNJFOIBN.UIStorePanelV2_WishList, lCHDHKPOFMB);
	}

	private void HNFDMIENHJF(uint HNDJFLMBJMI)
	{
		DFDIFPEGIKI dFDIFPEGIKI = CGGBCHEBMJL(HNDJFLMBJMI);
		OICBBCENBPF(dFDIFPEGIKI.DLLNHEHNJLO);
	}

	private void EMPCHDBPGLD()
	{
		if (DLEHIDHIMGE != LKOIPBEOOJL)
		{
			return;
		}
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(Singleton<OILGONAIODM>.Instance.DAAJLPEFGJF);
		NLFMHDOKNOG.KJKHOEOBEPE(JLDANEKNAAH: false);
		JHMAABNFFJK.KJKHOEOBEPE(JLDANEKNAAH: false);
		MJAMBLPCNLA.text = lDLDDKKCPLH.NPAELKKBLIA();
		string[] array = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(Singleton<OILGONAIODM>.Instance.MKBMADHAOKH).NDNLKANMBJF().FNDOJCFLIBC.Split(',');
		uint result = 0u;
		if (array.Length != 0)
		{
			string[] array2 = array[0].Split(':');
			if (array2.Length != 0)
			{
				uint.TryParse(array2[0], out result);
			}
		}
		long num = 0L;
		KDMJJGBAGNC = false;
		if (result != 0)
		{
			EEMFKFAFAHK eEMFKFAFAHK = Singleton<EEDEOLNDCFF>.Instance.GJPKECJDIBM(result);
			if (eEMFKFAFAHK != null && eEMFKFAFAHK.FFFCOPAFPOO != null)
			{
				long num2 = long.MaxValue;
				foreach (long item in eEMFKFAFAHK.FFFCOPAFPOO.FHDHKCANPLA)
				{
					num += item;
					if (item > DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() && item < num2)
					{
						KDMJJGBAGNC = true;
						num2 = item;
					}
				}
				if (KDMJJGBAGNC)
				{
					NLFMHDOKNOG.KJKHOEOBEPE(JLDANEKNAAH: true);
					JHMAABNFFJK.KJKHOEOBEPE(JLDANEKNAAH: true);
					DDMNFKHGCPJ.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(106306), NJLJGIPKOMP.DPNHHMCGAOC(num2));
					LDIMAGLOLCN.text = lDLDDKKCPLH.NPAELKKBLIA();
					LDLDDKKCPLH lDLDDKKCPLH2 = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(Singleton<OILGONAIODM>.Instance.MKBMADHAOKH);
					if (lDLDDKKCPLH2 != null)
					{
						MJAMBLPCNLA.text = lDLDDKKCPLH2.NPAELKKBLIA();
					}
					else
					{
						MJAMBLPCNLA.text = "";
					}
				}
			}
		}
		string key = Singleton<OILGONAIODM>.Instance.NFJMAIPHPIM(LKOIPBEOOJL);
		string text = num.ToString();
		if (!string.Equals(PlayerPrefs.GetString(key), text))
		{
			PlayerPrefs.SetString(key, text);
		}
	}

	private void JCACACIPABE()
	{
		KJLENLPMCCH = true;
		OKHLFFGFCAB = IFDDKIFCGEA;
	}

	protected override void FALCDMCOLAO()
	{
		if (GCCELMLAOCL != null)
		{
			GCCELMLAOCL.FALCDMCOLAO();
			base.FALCDMCOLAO();
			return;
		}
		PlaystationSDKBridge.IMEHFOJFKKB.MBBJCBGPEMG();
		if (DLEHIDHIMGE != 0)
		{
			Singleton<OILGONAIODM>.Instance.DFCBJJPEPBK(DLEHIDHIMGE);
		}
		foreach (KeyValuePair<uint, LJBMNIJCHKH> item in LIINKIAEACH)
		{
			item.Value.GCOIBHGFMOC();
		}
		LIINKIAEACH.Clear();
		DHBJPFLMHDK?.GCOIBHGFMOC();
		DHBJPFLMHDK = null;
		base.FALCDMCOLAO();
	}

	private void HBJMHOHCLGO(uint KLCNCCJPEDJ)
	{
		NEPEBCANGOK CS_0024_003C_003E8__locals5 = new NEPEBCANGOK();
		CS_0024_003C_003E8__locals5.subTagId = KLCNCCJPEDJ;
		EDFKPLCGDJE = KHFLBANHPNC.Find((INLGAFIANEP i) => i.DLLNHEHNJLO == CS_0024_003C_003E8__locals5.subTagId && i.JMPMDLNJKKJ());
		if (EDFKPLCGDJE == null)
		{
			INLGAFIANEP iNLGAFIANEP = KHFLBANHPNC.FirstOrDefault((INLGAFIANEP i) => i.JMPMDLNJKKJ());
			if (iNLGAFIANEP != null && iNLGAFIANEP.DLLNHEHNJLO != CS_0024_003C_003E8__locals5.subTagId)
			{
				HBJMHOHCLGO(iNLGAFIANEP.DLLNHEHNJLO);
			}
			return;
		}
		foreach (INLGAFIANEP item in KHFLBANHPNC)
		{
			item.NKKEJDKGIKJ(JGOFOKFGDKI: false);
		}
		if (DLEHIDHIMGE != 0)
		{
			Singleton<OILGONAIODM>.Instance.DFCBJJPEPBK(DLEHIDHIMGE);
		}
		DHACMKIGKKN(CS_0024_003C_003E8__locals5.subTagId);
		DLEHIDHIMGE = CS_0024_003C_003E8__locals5.subTagId;
		EDFKPLCGDJE.NKKEJDKGIKJ(JGOFOKFGDKI: true);
		JBBPHBINLJM = EDFKPLCGDJE.KNPPFIOIELF;
		DHCNKIKDGHN(EDFKPLCGDJE.KNPPFIOIELF);
	}

	private void FFBCKNGBBDP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!GDOAEICICEE)
		{
			GDOAEICICEE = true;
			MessageBox.KMAIKLFCPGD(HOMJKCMHFCE.OEFJKLGKDEC(106314), (object ACCGGGPIHAM) =>
			{
				FLEEFEKAMLI = DLEHIDHIMGE;
				OICBBCENBPF(KEPLNHLKNDE, KOIOGLNOFPH: true);
				GDOAEICICEE = false;
			}, null, MessageBox.MNHIMMPCGOE.eMidBtn);
		}
	}

	private void GJLOCKJFLCP()
	{
		MKEEOLPMKFL CS_0024_003C_003E8__locals20 = new MKEEOLPMKFL();
		CS_0024_003C_003E8__locals20._003C_003E4__this = this;
		CS_0024_003C_003E8__locals20.goodsData = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(Singleton<OILGONAIODM>.Instance.ENEAGMKKPCN);
		NGAJAJELKEO.text = CS_0024_003C_003E8__locals20.goodsData.NPAELKKBLIA();
		uint iMJMMNPMIEH = (uint)CS_0024_003C_003E8__locals20.goodsData.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH;
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		CS_0024_003C_003E8__locals20.monthCard = Singleton<AccountNetCmdHandler>.Instance.BMCMJCACAKM(iMJMMNPMIEH);
		if (CS_0024_003C_003E8__locals20.monthCard != null && CS_0024_003C_003E8__locals20.monthCard.CDBNNOBMGMK > num)
		{
			int num2 = NJLJGIPKOMP.NKENDDOBFLL(CS_0024_003C_003E8__locals20.monthCard.CDBNNOBMGMK - num);
			AEAEMNGPIFA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(106019), num2);
			APKEIHHJHMI.gameObject.SetActive(value: true);
		}
		else
		{
			AEAEMNGPIFA.text = "";
			APKEIHHJHMI.gameObject.SetActive(value: false);
		}
		CS_0024_003C_003E8__locals20.bigMonthCard = LKPKEOCIFAI.ILGNFMPHBPM.GetDataById(iMJMMNPMIEH);
		if (CS_0024_003C_003E8__locals20.bigMonthCard == null)
		{
			return;
		}
		DCLHIBHKHKB.text = CS_0024_003C_003E8__locals20.goodsData.LOFOELMBDBM;
		JLANDIPLNBF.text = CS_0024_003C_003E8__locals20.bigMonthCard.IDOCEIKFBEC.EFBNCCHMFCE;
		ButtonEventTriggerListener.GMBACJEEACH(GHDMDAPFCCB).onClick = (GameObject go) =>
		{
			if (CS_0024_003C_003E8__locals20.monthCard != null && CS_0024_003C_003E8__locals20.monthCard.CDBNNOBMGMK - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() > (CS_0024_003C_003E8__locals20.bigMonthCard.ICDIJIBPLFG - 30) * 24 * 60 * 60)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(106045));
			}
			else
			{
				Singleton<OILGONAIODM>.Instance.ADCMFCCAMJK(CS_0024_003C_003E8__locals20.goodsData.NDNLKANMBJF().IHCHOJFOAAJ, (int errorCode) =>
				{
					if (errorCode == -1000001)
					{
						if (KBEBLHEANKM.LHPJEEKKJCE())
						{
							string[] param = new string[1] { Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString() };
							if (!KBEBLHEANKM.OKNPILEHHAG())
							{
								Singlet<PlatformLoginManager>.Instance.StatsEvent("minimooncard", param);
							}
							else
							{
								Singlet<PlatformLoginManager>.Instance.StatsEvent("stdlackofdiamonds", param);
							}
						}
						if (Singleton<EEDEOLNDCFF>.Instance.JBNMOLFINJJ().Count > 0)
						{
							Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
						}
						PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(106013));
						CS_0024_003C_003E8__locals20._003C_003E4__this.GJLOCKJFLCP();
						CS_0024_003C_003E8__locals20._003C_003E4__this.JMIMJLGFKGJ();
						Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.BuyMonthCardLog, null, null);
					}
				});
			}
		};
		ButtonEventTriggerListener.GMBACJEEACH(KHFNHKIBFEF).onClick = (GameObject go) =>
		{
			MessageBox.GDIJNFPJOMH(CS_0024_003C_003E8__locals20.bigMonthCard.FGEANDDHBBM.EFBNCCHMFCE, CS_0024_003C_003E8__locals20.bigMonthCard.CMNDMBHKHDM.EFBNCCHMFCE);
		};
	}

	protected override void CBNHIAGIGNK()
	{
		if (GCCELMLAOCL != null)
		{
			GCCELMLAOCL.CBNHIAGIGNK();
			base.CBNHIAGIGNK();
		}
		else
		{
			PlaystationSDKBridge.IMEHFOJFKKB.MBBJCBGPEMG();
			base.CBNHIAGIGNK();
		}
	}

	private void BFBLONCOEKG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((bool)DKMPBDOFJNA.NGKDJOAJPGD)
		{
			OLNEBADPMAJ.SetTrigger(ALKGPEIIMLP);
		}
	}

	private void JIMPEEPEDEG()
	{
		if (KEPLNHLKNDE == BJAEFPJEHPP || KEPLNHLKNDE == MCEFLNFELNC || KEPLNHLKNDE == GMAJOMGALBG)
		{
			PlaystationSDKBridge.IMEHFOJFKKB.EPJFBEGCNHC(FANGAPKCDGL.Center);
		}
		else
		{
			PlaystationSDKBridge.IMEHFOJFKKB.MBBJCBGPEMG();
		}
	}
}

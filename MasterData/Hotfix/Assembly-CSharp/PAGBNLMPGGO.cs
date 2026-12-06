using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using Utage;

public class PAGBNLMPGGO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class IDGLOEPKOCK
	{
		public uint dataId;

		public PAGBNLMPGGO _003C_003E4__this;

		public uint num;

		public FPMEMJGMAJF BuyCallback;

		public IDGLOEPKOCK()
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

		internal void KMEONDPIPFI(object _)
		{
			Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(dataId, _003C_003E4__this.FKPICAEGGEI, num, BuyCallback);
		}
	}

	protected bool PIENLHHAGHK;

	protected Action ANAMAJMJKBF;

	protected Action BICJJHHEEHB;

	protected Action FCIBJALEGHF;

	protected Func<bool, bool> BEOOFEJHBPN;

	protected LDLDDKKCPLH AEMNBFLDPLA;

	protected KHLHEMECDPM LIBJHDKCLGM;

	protected LDLDDKKCPLH KBHBAKBJNEB;

	protected KHLHEMECDPM EJDFDDOPCNL;

	protected LDLDDKKCPLH EPKLNBHOIBF;

	protected KHLHEMECDPM PKILBBOLIKM;

	protected CFGJFMNHKLD PJOGDLLHHLG;

	protected JDJKFDGCPJN GEFIEKLMCHL;

	protected JDJKFDGCPJN CJHOKEMBKMF;

	protected JDJKFDGCPJN PIGNLHOKLHJ;

	protected int FDLONCPJKKI = 101;

	protected int OHKHCGJBDBN = 999;

	protected int ABOOBLLGPAC = 999;

	protected int KIBJIDBKAFG;

	protected int LNKMPMCOBDA = 10;

	protected int JBJDCOJNOMO = 302;

	protected int LNGODLBAPDN = 303;

	protected int HNHAOKCMJDN = 304;

	protected int BEMKCGDPCKA;

	protected int KHFCNIAEEBE;

	protected bool OKMKECPMFMF;

	protected Color GCANFGJIIII = OGHFECDKBND.JPDCCPKBBJJ("325563");

	protected uint FKPICAEGGEI
	{
		get
		{
			if (PIGNLHOKLHJ == null)
			{
				return 0u;
			}
			return PIGNLHOKLHJ.ODKBAMLOAGJ;
		}
	}

	[CompilerGenerated]
	private void OABLDOIAGDF()
	{
		BICJJHHEEHB?.Invoke();
		if (PIENLHHAGHK && DLMENDMGKHG())
		{
			if (BEOOFEJHBPN != null && BEOOFEJHBPN(arg: true))
			{
				OBBAHOMKLNP();
			}
			else
			{
				HEKGDJBHLCE();
			}
		}
	}

	[CompilerGenerated]
	private void GMLNHJNODMD()
	{
		if (!PIENLHHAGHK || !DLMENDMGKHG())
		{
			return;
		}
		if (BEOOFEJHBPN != null && BEOOFEJHBPN(arg: false))
		{
			GameObject gameObject = MLLNNPOCEDM;
			if ((object)gameObject != null)
			{
				GameObject gameObject2 = gameObject.gameObject;
				if ((object)gameObject2 != null)
				{
					gameObject2.KLCJCELOAKB(JMIBAFKJDJF: false);
				}
			}
			return;
		}
		GameObject gameObject3 = MLLNNPOCEDM;
		if ((object)gameObject3 != null)
		{
			GameObject gameObject4 = gameObject3.gameObject;
			if ((object)gameObject4 != null)
			{
				gameObject4.KLCJCELOAKB(JMIBAFKJDJF: true);
			}
		}
	}

	protected int BNMBMMACFDA()
	{
		int result = 0;
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(FKPICAEGGEI);
		if (oIJFLKHENML == null)
		{
			return result;
		}
		if (oIJFLKHENML.PAPJDGEPNMB != LGKMAACCKOO.Resource.GetHashCode())
		{
			return Singleton<EEDEOLNDCFF>.Instance.HDOACDLEGAK(FKPICAEGGEI)?.KPLBBCMGMKJ ?? 0;
		}
		return Singleton<EEDEOLNDCFF>.Instance.MCIMNHJEICE(oIJFLKHENML.IHCHOJFOAAJ);
	}

	private void AEKJPOFHLMO()
	{
		KHLHEMECDPM kHLHEMECDPM = AEMNBFLDPLA.NDNLKANMBJF();
		if (!KNNEEFFOGOM.FMIPCCHJBDL(kHLHEMECDPM.IHCHOJFOAAJ, out var NAFIFHCADIB))
		{
			PDOCNHDPILG.DLPJCGHFIBL(NAFIFHCADIB);
			Singleton<MessageSystemEx>.Instance.SendMessage(1173u);
			OBBAHOMKLNP();
			return;
		}
		int kHFCNIAEEBE = KHFCNIAEEBE;
		BEMKCGDPCKA = KHFCNIAEEBE;
		int num = ((KHFCNIAEEBE == 0) ? 1 : KHFCNIAEEBE);
		long num2 = PIGNLHOKLHJ.EPGNAMCNAKN * num;
		if (AEMNBFLDPLA.HNBNOGKEIIL != null)
		{
			int iMJMMNPMIEH = AEMNBFLDPLA.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH;
			if (LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(iMJMMNPMIEH).NLCEOGLCJCH == 6 && FHIMPEMFNKN(AEMNBFLDPLA.HNBNOGKEIIL.get_Item(0).INBEPFFJIJG * BEMKCGDPCKA, AEMNBFLDPLA.IHCHOJFOAAJ, (uint)kHFCNIAEEBE, KJLKDJOHGPB))
			{
				return;
			}
		}
		if (!DLMKOPANDKE((int)num2, FKPICAEGGEI))
		{
			string arg = "";
			if (!PIGNLHOKLHJ.NCKMBNOAKOC)
			{
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(FKPICAEGGEI);
				if (oIJFLKHENML == null)
				{
					Debug.LogError("未知的PriceType" + FKPICAEGGEI + ",Item表里没有该ID");
					return;
				}
				arg = oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE;
			}
			if (FKPICAEGGEI == IBFNELNNCPO.CreditFree.GetHashCode())
			{
				IJEJOMCEIAJ.IPEBKKMJKGB(AEMNBFLDPLA, null, kHFCNIAEEBE, KJLKDJOHGPB, OBBAHOMKLNP);
			}
			else if (FKPICAEGGEI == 1)
			{
				OBBAHOMKLNP();
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(3);
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(225), arg));
			}
			return;
		}
		MFBEAGHDPJH mFBEAGHDPJH = Singleton<OILGONAIODM>.Instance.GKODIPMBEDL(AEMNBFLDPLA.LCHEENAAGGA + "#" + AEMNBFLDPLA.IHCHOJFOAAJ);
		if (mFBEAGHDPJH != null && mFBEAGHDPJH.JNMBCMFDCOD == 0)
		{
			OKMKECPMFMF = true;
		}
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		if (kHLHEMECDPM != null)
		{
			if (OKMKECPMFMF)
			{
				foreach (KeyValuePair<uint, uint> item in kHLHEMECDPM.OBJMAMMIOJG)
				{
					dictionary.set_Item(item.Key, item.Value);
				}
			}
			foreach (KeyValuePair<uint, uint> item2 in kHLHEMECDPM.LKLOOKMPPJK)
			{
				uint num3 = (dictionary.ContainsKey(item2.Key) ? dictionary.get_Item(item2.Key) : 0u);
				dictionary.set_Item(item2.Key, (uint)(item2.Value * BEMKCGDPCKA + num3));
			}
			List<MPCAEBJJGFD> list = AEMNBFLDPLA.HNBNOGKEIIL;
			for (int i = 0; i < list.Count; i++)
			{
				int iMJMMNPMIEH2 = list.get_Item(i).IMJMMNPMIEH;
				int iNBEPFFJIJG = list.get_Item(i).INBEPFFJIJG;
				uint num4 = (dictionary.ContainsKey((uint)iMJMMNPMIEH2) ? dictionary.get_Item((uint)iMJMMNPMIEH2) : 0u);
				dictionary.set_Item((uint)iMJMMNPMIEH2, (uint)(iNBEPFFJIJG * BEMKCGDPCKA + num4));
			}
		}
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		foreach (KeyValuePair<uint, uint> item3 in dictionary)
		{
			if (!dictionary2.ContainsKey((int)item3.Key))
			{
				dictionary2.set_Item((int)item3.Key, 0);
			}
			dictionary2.get_Item((int)item3.Key) += (int)item3.Value;
		}
		if (Singleton<KPCJJPMADCP>.Instance.LKHHJPNPPCF(dictionary2))
		{
			return;
		}
		if (!PIGNLHOKLHJ.NCKMBNOAKOC)
		{
			if (FKPICAEGGEI != HNHAOKCMJDN)
			{
				if (FKPICAEGGEI == IBFNELNNCPO.CreditFree.GetHashCode())
				{
					IJEJOMCEIAJ.IPEBKKMJKGB(AEMNBFLDPLA, null, kHFCNIAEEBE, KJLKDJOHGPB, OBBAHOMKLNP, (int)PIGNLHOKLHJ.EPGNAMCNAKN);
				}
				else
				{
					Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(AEMNBFLDPLA.IHCHOJFOAAJ, FKPICAEGGEI, PIGNLHOKLHJ.EPGNAMCNAKN, (uint)kHFCNIAEEBE, null, KJLKDJOHGPB);
				}
			}
		}
		else
		{
			Singleton<OILGONAIODM>.Instance.CJNEAPGJKBL(AEMNBFLDPLA.IHCHOJFOAAJ, KJLKDJOHGPB, GEFIEKLMCHL);
		}
	}

	protected void KJLKDJOHGPB(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO == -1000001)
		{
			if (!PIENLHHAGHK && DLMENDMGKHG())
			{
				OBBAHOMKLNP();
			}
			PBAGCMJFFDJ pBAGCMJFFDJ = new PBAGCMJFFDJ(() =>
			{
				BICJJHHEEHB?.Invoke();
				if (PIENLHHAGHK && DLMENDMGKHG())
				{
					if (BEOOFEJHBPN != null && BEOOFEJHBPN(arg: true))
					{
						OBBAHOMKLNP();
					}
					else
					{
						HEKGDJBHLCE();
					}
				}
			}, () =>
			{
				FCIBJALEGHF?.Invoke();
			}, EGNEOBEKBEO: false, KGLOKKNMGBF: false, null, null, DBINMACLOFB.Dialog, () =>
			{
				if (PIENLHHAGHK && DLMENDMGKHG())
				{
					if (BEOOFEJHBPN != null && BEOOFEJHBPN(arg: false))
					{
						GameObject gameObject = MLLNNPOCEDM;
						if ((object)gameObject != null)
						{
							GameObject gameObject2 = gameObject.gameObject;
							if ((object)gameObject2 != null)
							{
								gameObject2.KLCJCELOAKB(JMIBAFKJDJF: false);
							}
						}
					}
					else
					{
						GameObject gameObject3 = MLLNNPOCEDM;
						if ((object)gameObject3 != null)
						{
							GameObject gameObject4 = gameObject3.gameObject;
							if ((object)gameObject4 != null)
							{
								gameObject4.KLCJCELOAKB(JMIBAFKJDJF: true);
							}
						}
					}
				}
			});
			if (Singleton<ELCLECKEIGP>.Instance.MCPAPMNIEMK(AEMNBFLDPLA.MLJBDOFEPOG))
			{
				List<Dictionary<string, uint>> list = new List<Dictionary<string, uint>>();
				foreach (MPCAEBJJGFD item2 in AEMNBFLDPLA.HNBNOGKEIIL)
				{
					Dictionary<string, uint> item = new Dictionary<string, uint>
					{
						{
							"ItemId",
							(uint)item2.IMJMMNPMIEH
						},
						{
							"ItemNum",
							(uint)item2.INBEPFFJIJG
						}
					};
					list.Add(item);
				}
				pBAGCMJFFDJ.NBGJBKAKGMN = CPCHHGOFGPK.BCBEIHHDMBH(list);
				Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
			}
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(pBAGCMJFFDJ);
			ANAMAJMJKBF?.Invoke();
		}
		else
		{
			OBBAHOMKLNP();
			LoggerHelper.Error("购买失败，errorCode:" + JENJHNLHGFO);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object idx) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				_ = /*Error near IL_0002: Stack underflow*/>> 8;
				/*Error near IL_0002: Unknown opcode: 0xF6*/;
			}, 0);
		}
	}

	protected void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		KHLHEMECDPM kHLHEMECDPM = AEMNBFLDPLA.NDNLKANMBJF();
		if (!string.IsNullOrEmpty(kHLHEMECDPM.APNJCNAAJBE))
		{
			string[] array = kHLHEMECDPM.APNJCNAAJBE.Trim(';').Split(':');
			uint.TryParse(array[0], out var result);
			uint.TryParse(array[1].Replace(";", ""), out var result2);
			if (result == 1)
			{
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(result2).HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
				CEEBEMCOODL dataById = LKPKEOCIFAI.BPMFKMPEABO.GetDataById(result2);
				OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dataById.BJHIGAPDGBP[0]);
				DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
				string dAGKDNMBOKK = $"{dataById2.BJHIGAPDGBP}_{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}";
				string fEKDBLLCBHK = $"{dateTime.Year}_{dateTime.Month}_{dateTime.Day}";
				int num = Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.Costume.GetHashCode(), (uint)oIJFLKHENML.FJOHFBDLKDH[0]);
				bool flag = Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(dataById2.BJHIGAPDGBP);
				if (num == 0 && !flag && Singleton<OILGONAIODM>.Instance.OJNKLFOLLEF(dAGKDNMBOKK, fEKDBLLCBHK))
				{
					string text = "#" + ColorUtil.ToColorString(HOMJKCMHFCE.BNKHNBLJLLJ((int)dataById2.KKGGKKJLEFG));
					JBJDAHEKFPF.GEAMGMBIHOP lCHDHKPOFMB = new JBJDAHEKFPF.GEAMGMBIHOP(HOMJKCMHFCE.OEFJKLGKDEC(520024, text, dataById2.LOFOELMBDBM.EFBNCCHMFCE), dAGKDNMBOKK, AEKJPOFHLMO, null, EIEFPGOLEPL: true, fEKDBLLCBHK, 520023, KOOODOBOGBA.OFPKOLFGBEM.Default, null, Singleton<OILGONAIODM>.Instance.AEGDPBMGKKA);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComTodayTipsDialog, lCHDHKPOFMB);
					return;
				}
			}
		}
		if (LIBJHDKCLGM.LCHEENAAGGA == 1010)
		{
			if (!Singleton<COGHNFFEMCF>.Instance.KBEPLPLPNDL(LIBJHDKCLGM.IHCHOJFOAAJ))
			{
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(900621), null, (object GLMFLEDLPEK) =>
				{
					AEKJPOFHLMO();
				});
			}
			else
			{
				AEKJPOFHLMO();
			}
		}
		else
		{
			AEKJPOFHLMO();
		}
	}

	public PAGBNLMPGGO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected void KEOEILAFIEH()
	{
		GEFIEKLMCHL = AEMNBFLDPLA.BPPHBOBFPNJ(2);
		CJHOKEMBKMF = AEMNBFLDPLA.BPPHBOBFPNJ(1);
		if (CJHOKEMBKMF.CFACBHFGIJJ && CJHOKEMBKMF.NCKMBNOAKOC)
		{
			JDJKFDGCPJN cJHOKEMBKMF = CJHOKEMBKMF;
			JDJKFDGCPJN gEFIEKLMCHL = GEFIEKLMCHL;
			GEFIEKLMCHL = cJHOKEMBKMF;
			CJHOKEMBKMF = gEFIEKLMCHL;
		}
	}

	[CompilerGenerated]
	private void FCDOIHBEOBK()
	{
		FCIBJALEGHF?.Invoke();
	}

	protected bool FHIMPEMFNKN(int DMPPOHIHHBJ, uint OIEOAJCKKMO, uint INBEPFFJIJG, FPMEMJGMAJF MKHFOJHPHPG)
	{
		IDGLOEPKOCK CS_0024_003C_003E8__locals8 = new IDGLOEPKOCK();
		CS_0024_003C_003E8__locals8.dataId = OIEOAJCKKMO;
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.num = INBEPFFJIJG;
		CS_0024_003C_003E8__locals8.BuyCallback = MKHFOJHPHPG;
		int num = BNGMAKOMKFF.HGFLMPLBCBD((uint)FDLONCPJKKI);
		int num2 = HOMJKCMHFCE.HAMKNFPLKAN();
		if (num <= num2 && num + DMPPOHIHHBJ > num2)
		{
			string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(211);
			MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(64), fCMKJABEDAA, (object _) =>
			{
				Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(CS_0024_003C_003E8__locals8.dataId, CS_0024_003C_003E8__locals8._003C_003E4__this.FKPICAEGGEI, CS_0024_003C_003E8__locals8.num, CS_0024_003C_003E8__locals8.BuyCallback);
			});
			return true;
		}
		return false;
	}

	protected bool DLMKOPANDKE(int DCKABJGMECB, uint LCHJEDDDPLP)
	{
		if (LCHJEDDDPLP == KIBJIDBKAFG)
		{
			return true;
		}
		int num = BNMBMMACFDA();
		if (DCKABJGMECB > num)
		{
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private void PCNICFMGJJF(object GLMFLEDLPEK)
	{
		AEKJPOFHLMO();
	}

	protected virtual bool DLMENDMGKHG()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	protected void NNCDDILDEHO()
	{
		if (AEMNBFLDPLA.MAPFEHMDONG != 0)
		{
			IEFJJDIPBFP.JPCFHINBFMJ.LPGHBBNLIFA(MDBOOEDJLKF: true);
			List<Dictionary<string, int>> list = new List<Dictionary<string, int>>();
			if (AEMNBFLDPLA.ELIGLPGFDFI > 0)
			{
				list.Add(new Dictionary<string, int>
				{
					["id"] = (int)AEMNBFLDPLA.OLMPICICJNA,
					["param"] = 0,
					["jumpID"] = ((AEMNBFLDPLA.OLMPICICJNA == 11) ? 5102 : 0)
				});
			}
			if (AEMNBFLDPLA.MAPFEHMDONG > 0)
			{
				list.Add(new Dictionary<string, int>
				{
					["id"] = (int)AEMNBFLDPLA.LCHJEDDDPLP,
					["param"] = 0,
					["jumpID"] = ((AEMNBFLDPLA.LCHJEDDDPLP == 11) ? 5102 : 0)
				});
			}
			IEFJJDIPBFP.JPCFHINBFMJ.AEPHPDAIKNC(list);
		}
	}
}

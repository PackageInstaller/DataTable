using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;

public class KPCJJPMADCP : global::MMAJNENNFBA<KPCJJPMADCP>
{
	public enum HHLKCEDOBIH
	{
		eNull,
		eResource,
		eMonthCard,
		eNormalItem,
		eGun,
		eEquip,
		eCarrierItem,
		eCarrier,
		eSkillCore,
		eGunSkin,
		eNpcSKin,
		eGift
	}

	public enum DMICNPHALHP
	{
		eNull,
		eRepository
	}

	[CompilerGenerated]
	private sealed class NCLGKLGICGB
	{
		public OIJFLKHENML itemData;

		public Action openCallback;

		public int num;

		public bool bNeedGetWay;

		public bool showTime;

		public ulong relateId;

		public Action closeCallback;

		public bool bShowWeaponPartTips;

		public bool bShowCreditCount;

		public bool bIsBattleGroupParam;

		public bool bHideCompose;

		public bool bShowUse;

		public bool bIsRecommend;

		public List<object> bExtraParamList;

		public NCLGKLGICGB()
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

		internal void DFLLPGEGJBN(GameObject o)
		{
			if (itemData != null)
			{
				openCallback?.Invoke();
				if (itemData.PAPJDGEPNMB == LGKMAACCKOO.Gun.GetHashCode())
				{
					Singleton<BAOMMGKLFOI>.Instance.NFGAIENEODE(itemData.IHCHOJFOAAJ);
				}
				else
				{
					NLMJDPDDGON.JLKLAKGIIAK(itemData, num, bNeedGetWay, showTime, relateId, closeCallback, bShowWeaponPartTips, FIODDCNPDGO: false, bShowCreditCount, bIsBattleGroupParam, bHideCompose, bShowUse, bIsRecommend, bExtraParamList);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class NHJECNBLDMD
	{
		public GPJHOIEDJGH typeData;

		internal void KLICKCGMBPF(object param)
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)typeData.HJKPCMBFLKK);
		}

		public NHJECNBLDMD()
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

	private readonly Dictionary<int, int> NLMIFACHJFP = new Dictionary<int, int>();

	private readonly Dictionary<int, int> JCAFEFGDHNH = new Dictionary<int, int>();

	public void EINHINKHIBO(int KOKKEMABOMA)
	{
		NHJECNBLDMD CS_0024_003C_003E8__locals5 = new NHJECNBLDMD();
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
		CS_0024_003C_003E8__locals5.typeData = LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(oIJFLKHENML.PAPJDGEPNMB);
		string arg = ((CS_0024_003C_003E8__locals5.typeData.HIOLAOAHEHF == 1) ? oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE : CS_0024_003C_003E8__locals5.typeData.MCOBJKIDCFN.EFBNCCHMFCE);
		string fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(901066), arg);
		if (CS_0024_003C_003E8__locals5.typeData.HJKPCMBFLKK != 0)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), fCMKJABEDAA, HOMJKCMHFCE.OEFJKLGKDEC(20), HOMJKCMHFCE.OEFJKLGKDEC(19), null, (object param) =>
			{
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)CS_0024_003C_003E8__locals5.typeData.HJKPCMBFLKK);
			});
		}
		else
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), fCMKJABEDAA, HOMJKCMHFCE.OEFJKLGKDEC(18), null, MessageBox.MNHIMMPCGOE.eMidBtn);
		}
	}

	public void FLCIELOJMFG()
	{
	}

	public override void HIMGLOBHPPI()
	{
		base.HIMGLOBHPPI();
		HABNAEGHLEL();
	}

	public bool GDJPJPKHPOA(uint KOKKEMABOMA, uint CCFNJIAIHMB, bool JGBJLEADJML = true)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
		if (oIJFLKHENML == null)
		{
			return false;
		}
		uint num = PLNOKHGIEKN.DHHGAJOIBII(KOKKEMABOMA);
		if (num == 0)
		{
			return false;
		}
		if (Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(KOKKEMABOMA, MDNIILLFDAD: false, 0L) + CCFNJIAIHMB > num)
		{
			if (JGBJLEADJML)
			{
				string content = HOMJKCMHFCE.OEFJKLGKDEC(30009).LDCKJACLBFO(oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE);
				MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(208), content);
			}
			return true;
		}
		return false;
	}

	public bool BDBJILMGCHD(uint AAMBOGGFBHO)
	{
		int num = BNGMAKOMKFF.HGFLMPLBCBD(KOMCKEPGAAF.FDLONCPJKKI);
		if (AAMBOGGFBHO > num)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(101L);
			string.Format(HOMJKCMHFCE.OEFJKLGKDEC(200), dataById.LOFOELMBDBM);
			HOMJKCMHFCE.OEFJKLGKDEC(64);
			Singleton<KPCJJPMADCP>.Instance.AHNOCEECOBO();
			return false;
		}
		return true;
	}

	public bool LKHHJPNPPCF(Dictionary<int, int> JPFCMHEDDEJ, int NFMBIILEIPF = 0, bool JHCNPDJBJLA = false, bool AJKFHCPKDPE = false)
	{
		return JGPGANLCNAE(JPFCMHEDDEJ, NFMBIILEIPF, JHCNPDJBJLA, AJKFHCPKDPE, JGBJLEADJML: true);
	}

	public bool OMDBMKFHFIE(int PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB == 0)
		{
			return false;
		}
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB((uint)PAPJDGEPNMB))
		{
			MLKDHFOFLBM mLKDHFOFLBM = HOMJKCMHFCE.PKIEEGAPBNI((PIMBOIHDNAI)PAPJDGEPNMB);
			if (mLKDHFOFLBM != null)
			{
				DateTime t = DKPKAKAEJLO.ODOGCFLNIEM(mLKDHFOFLBM.BDEBMNMIHKD);
				DateTime t2 = DKPKAKAEJLO.EEOAMDDGONL(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
				string format = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(903320L).NHIJNFCHPLL.EFBNCCHMFCE;
				string arg = "";
				if (mLKDHFOFLBM.BDEBMNMIHKD > 0 && DateTime.Compare(t2, t) < 0)
				{
					int num = 0;
					if (t.Day > t2.Day)
					{
						arg = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(53L)?.NHIJNFCHPLL.EFBNCCHMFCE;
						num = t.Day - t2.Day;
					}
					else if (t.Hour > t2.Hour)
					{
						arg = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(52L)?.NHIJNFCHPLL.EFBNCCHMFCE;
						num = t.Hour - t2.Hour;
					}
					else if (t.Minute > t2.Minute)
					{
						arg = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(51L)?.NHIJNFCHPLL.EFBNCCHMFCE;
						num = t.Minute - t2.Minute;
					}
					arg = string.Format(format, arg, num);
				}
				else
				{
					arg = MHCKECCEIAH.HIGIFJNJEGD(mLKDHFOFLBM);
				}
				PDOCNHDPILG.DLPJCGHFIBL(arg);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(301067u, null);
			return true;
		}
		return false;
	}

	public void AHNOCEECOBO()
	{
		if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(27000))
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object obj) =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComStaminaGetDialogV2);
			});
		}
	}

	public bool NIDEONHKDAO(int KOKKEMABOMA, int CCFNJIAIHMB = 1, int NFMBIILEIPF = 0, bool JHCNPDJBJLA = false)
	{
		if (KOKKEMABOMA == 0)
		{
			return false;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		dictionary.set_Item(KOKKEMABOMA, CCFNJIAIHMB);
		return Singleton<KPCJJPMADCP>.Instance.LKHHJPNPPCF(dictionary, NFMBIILEIPF, JHCNPDJBJLA);
	}

	public bool GNCJLOIKAMJ(Dictionary<int, int> JPFCMHEDDEJ, int NFMBIILEIPF = 0, bool JHCNPDJBJLA = false, bool AJKFHCPKDPE = false)
	{
		return JGPGANLCNAE(JPFCMHEDDEJ, NFMBIILEIPF, JHCNPDJBJLA, AJKFHCPKDPE, JGBJLEADJML: false);
	}

	private void HABNAEGHLEL()
	{
	}

	public bool MIBOCMEPHAL(int ANJKFOCKCLA, int AGJIMJLACDL)
	{
		int num = 0;
		EHCKIANMLHP eHCKIANMLHP = Singleton<EEDEOLNDCFF>.Instance.LHIHDCMGHKL((uint)AGJIMJLACDL);
		if (eHCKIANMLHP != null)
		{
			num = eHCKIANMLHP.DLNMMODBIIJ;
		}
		if (ANJKFOCKCLA > num)
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(194006), LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(AGJIMJLACDL).LOFOELMBDBM.EFBNCCHMFCE));
			return false;
		}
		return true;
	}

	public void LDLOOKIHCMO(GameObject PJIBLJBPEAO, uint KOKKEMABOMA)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		if (dataById != null)
		{
			LDLOOKIHCMO(PJIBLJBPEAO, dataById, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
		}
	}

	private bool JGPGANLCNAE(Dictionary<int, int> JPFCMHEDDEJ, int NFMBIILEIPF, bool JHCNPDJBJLA, bool AJKFHCPKDPE, bool JGBJLEADJML)
	{
		NLMIFACHJFP.Clear();
		DGCMMKNMKAJ.OLBIIIPNHLJ(JPFCMHEDDEJ, NLMIFACHJFP, JHCNPDJBJLA, AJKFHCPKDPE);
		JCAFEFGDHNH.Clear();
		if (!DGCMMKNMKAJ.HHKPMDHFNCA(NLMIFACHJFP, JCAFEFGDHNH, NFMBIILEIPF, AJKFHCPKDPE))
		{
			return false;
		}
		if (JGBJLEADJML)
		{
			int kOKKEMABOMA = 0;
			using (Dictionary<int, int>.Enumerator enumerator = JCAFEFGDHNH.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					kOKKEMABOMA = enumerator.Current.Key;
				}
			}
			EINHINKHIBO(kOKKEMABOMA);
		}
		return true;
	}

	public bool AEHDEMEDFMI(int AAMBOGGFBHO, bool JMOONBCMPME)
	{
		int num = BNGMAKOMKFF.HGFLMPLBCBD(KOMCKEPGAAF.FDLONCPJKKI);
		if (AAMBOGGFBHO > num)
		{
			if (JMOONBCMPME)
			{
				PDOCNHDPILG.DLPJCGHFIBL(KOMCKEPGAAF.JGABPEFOCHO((int)KOMCKEPGAAF.FDLONCPJKKI));
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComStaminaGetDialogV2);
			return false;
		}
		return true;
	}

	public void LDLOOKIHCMO(GameObject PJIBLJBPEAO, OIJFLKHENML OEDJAIAEONJ, int INBEPFFJIJG = 0, bool FHLACNJDNDM = false, bool NIIFDJDJMNP = false, ulong FLHJHNHEODB = 0uL, Action LEGMGDPOEME = null, Action GABHIJJKEOE = null, bool FGIKNNIFKND = false, bool IDLJBCFKIDJ = false, bool BFJDPHDKPDP = false, bool LJDHIANBLPB = false, bool MNFKNAJENPP = false, List<object> JAGKLINNDEK = null, bool DMOHOGKAKJN = false)
	{
		NCLGKLGICGB CS_0024_003C_003E8__locals31 = new NCLGKLGICGB();
		CS_0024_003C_003E8__locals31.itemData = OEDJAIAEONJ;
		CS_0024_003C_003E8__locals31.openCallback = LEGMGDPOEME;
		CS_0024_003C_003E8__locals31.num = INBEPFFJIJG;
		CS_0024_003C_003E8__locals31.bNeedGetWay = FHLACNJDNDM;
		CS_0024_003C_003E8__locals31.showTime = NIIFDJDJMNP;
		CS_0024_003C_003E8__locals31.relateId = FLHJHNHEODB;
		CS_0024_003C_003E8__locals31.closeCallback = GABHIJJKEOE;
		CS_0024_003C_003E8__locals31.bShowWeaponPartTips = FGIKNNIFKND;
		CS_0024_003C_003E8__locals31.bShowCreditCount = IDLJBCFKIDJ;
		CS_0024_003C_003E8__locals31.bIsBattleGroupParam = DMOHOGKAKJN;
		CS_0024_003C_003E8__locals31.bHideCompose = BFJDPHDKPDP;
		CS_0024_003C_003E8__locals31.bShowUse = LJDHIANBLPB;
		CS_0024_003C_003E8__locals31.bIsRecommend = MNFKNAJENPP;
		CS_0024_003C_003E8__locals31.bExtraParamList = JAGKLINNDEK;
		MHCKECCEIAH.DCCGIKDBLPO(PJIBLJBPEAO).onClick = (GameObject o) =>
		{
			if (CS_0024_003C_003E8__locals31.itemData != null)
			{
				CS_0024_003C_003E8__locals31.openCallback?.Invoke();
				if (CS_0024_003C_003E8__locals31.itemData.PAPJDGEPNMB == LGKMAACCKOO.Gun.GetHashCode())
				{
					Singleton<BAOMMGKLFOI>.Instance.NFGAIENEODE(CS_0024_003C_003E8__locals31.itemData.IHCHOJFOAAJ);
				}
				else
				{
					NLMJDPDDGON.JLKLAKGIIAK(CS_0024_003C_003E8__locals31.itemData, CS_0024_003C_003E8__locals31.num, CS_0024_003C_003E8__locals31.bNeedGetWay, CS_0024_003C_003E8__locals31.showTime, CS_0024_003C_003E8__locals31.relateId, CS_0024_003C_003E8__locals31.closeCallback, CS_0024_003C_003E8__locals31.bShowWeaponPartTips, FIODDCNPDGO: false, CS_0024_003C_003E8__locals31.bShowCreditCount, CS_0024_003C_003E8__locals31.bIsBattleGroupParam, CS_0024_003C_003E8__locals31.bHideCompose, CS_0024_003C_003E8__locals31.bShowUse, CS_0024_003C_003E8__locals31.bIsRecommend, CS_0024_003C_003E8__locals31.bExtraParamList);
				}
			}
		};
	}

	public void AJEODGCDBDF(object DMLAAAJAFLL)
	{
	}

	public bool AKOHFCPHEFP(int PAPJDGEPNMB)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB((uint)PAPJDGEPNMB))
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(PAPJDGEPNMB).AMAINBNGKAK;
			List<string> list = new List<string>();
			for (int i = 0; i < repeatedField.Count; i++)
			{
				if (Singleton<MEHBJMAHEFM>.Instance.IBHMCIPOBGC(DHBLIJOFKJI.CounterSystemUnlockDetail, (uint)(PAPJDGEPNMB * 10 + i)) < LKPKEOCIFAI.FPJJNNELKBC.GetDataById(repeatedField[i]).JANBCAGKDBA)
				{
					list.Add(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FPJJNNELKBC.GetDataById(repeatedField[i]).LFGKLDPELDJ));
				}
			}
			int count = list.Count;
			if (count > 0)
			{
				string empty = string.Empty;
				empty = ((count <= 1) ? list.get_Item(0) : string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240121), list.get_Item(0), list.get_Item(1)));
				PDOCNHDPILG.DLPJCGHFIBL(empty);
				return true;
			}
		}
		return false;
	}

	public GameObject MMBKCKONFJL(HHLKCEDOBIH DKECGFBEPCO)
	{
		string empty = string.Empty;
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO(empty);
		if (gameObject == null)
		{
			Debug.LogError("找不到tips预设资源");
		}
		return gameObject;
	}

	public bool PPDCBHLDMGC(HNOIJIAPLAD PLIAKPIMEOB, bool BAICHJIGNIP = true)
	{
		if (PLIAKPIMEOB == null)
		{
			return false;
		}
		bool flag = Singleton<KMGAMKPNMOB>.Instance.PPDCBHLDMGC(PLIAKPIMEOB);
		if (!flag)
		{
			if (PLIAKPIMEOB.OLPLGBLGLOI == 1)
			{
				if (PLIAKPIMEOB.PAPJDGEPNMB == 20)
				{
					if (BAICHJIGNIP)
					{
						uint num = Singleton<KCNFHMGJJHM>.Instance.IPDMCEJAPAH(PLIAKPIMEOB.IHCHOJFOAAJ);
						KJGOIADBFBH dataById = LKPKEOCIFAI.MGNMLIPIHDO.GetDataById(num);
						PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(103138, dataById.LBAHFFPMGPP.EFBNCCHMFCE));
					}
					return false;
				}
				if (BAICHJIGNIP)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(103077));
				}
			}
			else if (PLIAKPIMEOB.OLPLGBLGLOI == 2)
			{
				if (PLIAKPIMEOB.PAPJDGEPNMB == 20)
				{
					if (BAICHJIGNIP)
					{
						uint num2 = Singleton<KCNFHMGJJHM>.Instance.IPDMCEJAPAH(PLIAKPIMEOB.IHCHOJFOAAJ);
						KJGOIADBFBH dataById2 = LKPKEOCIFAI.MGNMLIPIHDO.GetDataById(num2);
						PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(103138, dataById2.LBAHFFPMGPP.EFBNCCHMFCE));
					}
					return false;
				}
				if (BAICHJIGNIP)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(103078));
				}
			}
		}
		return flag;
	}

	public override void AOLIBMFIGEL()
	{
		base.AOLIBMFIGEL();
		FLCIELOJMFG();
	}

	public bool CMFEGFPLPLO()
	{
		if (Singleton<EEDEOLNDCFF>.Instance.MCIMNHJEICE(KOMCKEPGAAF.PDIDFEBIJCN) <= 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(KOMCKEPGAAF.JGABPEFOCHO((int)KOMCKEPGAAF.PDIDFEBIJCN));
			return false;
		}
		return true;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DONJPKLKMJB
{
	[CompilerGenerated]
	private sealed class DKFPGGACIGH
	{
		public Action<int> onClick;

		public int index;

		public DONJPKLKMJB _003C_003E4__this;

		internal void IONALCKIEOG(GameObject go)
		{
			onClick?.OIGDDKFNLFK(index);
		}

		internal void AHJGIHDPLNG(GameObject go)
		{
			_003C_003E4__this.HLFHGNGMPGD();
		}

		public DKFPGGACIGH()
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
	private sealed class LJMLJOGPFJO
	{
		public EOICOPLMKAL gunData;

		public DONJPKLKMJB _003C_003E4__this;

		public LJMLJOGPFJO()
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

		internal void OGLLFABKJGB(EOICOPLMKAL data)
		{
			_003C_003E4__this.BCHHDEDOKHG(gunData);
		}
	}

	private int COACHGFPJNP;

	private List<long> APPIJPOOIJD;

	private bool FPFBHDAGIHA;

	private bool NDFKMEGNLDJ = true;

	private bool PAIIAPDPGDO;

	private int APAMINMHHOE;

	private OAPHGOBMKJJ JMMCJJBJOOL;

	private Dictionary<int, MFGDPCEMNDN> MDHLDGBEPJB = new Dictionary<int, MFGDPCEMNDN>();

	private Dictionary<int, GameObject> LOFEBOKHPIE = new Dictionary<int, GameObject>();

	private Dictionary<int, GameObject> EJILDAOIFEO = new Dictionary<int, GameObject>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BHMBNPHKLKN;

	private Text ABMIGLKKMNK;

	private ScrollListChild BEBEPPMOMJE;

	private RectTransform NKCEDJACBCO;

	private RectTransform NFKIDPLLFGA;

	private RectTransform DLABECIBKKA;

	private RectTransform ABDALNLHEPI;

	private Image GCLAMIDCKEG;

	private Image LCCKDFFNCED;

	private Text ALECGJNLLNK;

	private RectTransform LOJMHDNCGNO;

	private RectTransform MNIMDPJAEFF;

	private GFButton LALOIPJEIPO;

	private RectTransform PFFBJCGBJHG;

	[CompilerGenerated]
	private void OANEJNOLHIO(int LMOJOLOLOCJ)
	{
		if (LMOJOLOLOCJ > 0)
		{
			APAMINMHHOE = LMOJOLOLOCJ;
			JMMCJJBJOOL?.GEHFAGPPPBE(COACHGFPJNP, APAMINMHHOE);
		}
		NNLPNCLMJMN();
	}

	private void HLFHGNGMPGD()
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Supportteam, CKNCOAIPHIN: true))
		{
			return;
		}
		ACBKJEPCNPF.HDBEEBHNFFH hDBEEBHNFFH = new ACBKJEPCNPF.HDBEEBHNFFH
		{
			MIABBHBOEIL = APAMINMHHOE,
			FLENMJFHPKK = (int LMOJOLOLOCJ) =>
			{
				if (LMOJOLOLOCJ > 0)
				{
					APAMINMHHOE = LMOJOLOLOCJ;
					JMMCJJBJOOL?.GEHFAGPPPBE(COACHGFPJNP, APAMINMHHOE);
				}
				NNLPNCLMJMN();
			}
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIFormationSupportTeamPanel, hDBEEBHNFFH);
	}

	private void NNLPNCLMJMN()
	{
		ALFOOBAFOFO aLFOOBAFOFO = ((APAMINMHHOE > 0) ? Singleton<CHBCOICEBKF>.Instance.DMGLCPKIPOI(APAMINMHHOE) : null);
		uint num = ((aLFOOBAFOFO != null) ? aLFOOBAFOFO.EPHBNLKMEBI() : 0u);
		bool flag = num != 0;
		DLABECIBKKA.KJKHOEOBEPE(flag);
		LOJMHDNCGNO.KJKHOEOBEPE(flag);
		MNIMDPJAEFF.KJKHOEOBEPE(flag);
		ABDALNLHEPI.KJKHOEOBEPE(!flag);
		if (flag)
		{
			uint num2 = 0u;
			for (int i = 1; i <= 3; i++)
			{
				num2 += aLFOOBAFOFO.IIHAMKCMNFB(i);
			}
			ALECGJNLLNK.text = num2.ToString();
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(LKPKEOCIFAI.BOABFBBLJKB.GetDataById(num).GOHLAPNFOGC);
			LCCKDFFNCED.color = HOMJKCMHFCE.BNKHNBLJLLJ(oIJFLKHENML.LLHOLOLDGHL);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		ABMIGLKKMNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TeamNum");
		BEBEPPMOMJE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_TeamList");
		NKCEDJACBCO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CharNone");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		LCCKDFFNCED = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BottomLine");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		LOJMHDNCGNO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_QualityCor");
		MNIMDPJAEFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Num");
		LALOIPJEIPO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SupprotItem");
		PFFBJCGBJHG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_End");
	}

	private void BCHHDEDOKHG(EOICOPLMKAL KHPNDKKKENF)
	{
		JMMCJJBJOOL?.PMKACOIDFOL(KHPNDKKKENF.IHCHOJFOAAJ);
	}

	public int JMKGKCEIKGG()
	{
		return APAMINMHHOE;
	}

	public void PKBKGFGNFBL(OAPHGOBMKJJ NFNJMCIOLPK, int JFDBEBMJNEE, List<long> BNFFOMANKLH, bool GFDABLKFBKG, Action<int> FAPMMFAGJFE, int EOJEPMCEHJF = 0)
	{
		DKFPGGACIGH CS_0024_003C_003E8__locals9 = new DKFPGGACIGH();
		CS_0024_003C_003E8__locals9.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals9.index = JFDBEBMJNEE;
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		JMMCJJBJOOL = NFNJMCIOLPK;
		COACHGFPJNP = CS_0024_003C_003E8__locals9.index;
		APPIJPOOIJD = BNFFOMANKLH;
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Supportteam))
		{
			APAMINMHHOE = 0;
		}
		else if (EOJEPMCEHJF > 0)
		{
			APAMINMHHOE = EOJEPMCEHJF;
		}
		else if (APAMINMHHOE == 0)
		{
			APAMINMHHOE = CS_0024_003C_003E8__locals9.index + 1;
		}
		ABMIGLKKMNK.text = "{0:d2}".LDCKJACLBFO(CS_0024_003C_003E8__locals9.index + 1);
		BHMBNPHKLKN.HNHNMLLJGOI((GameObject go) =>
		{
			CS_0024_003C_003E8__locals9.onClick?.OIGDDKFNLFK(CS_0024_003C_003E8__locals9.index);
		});
		LALOIPJEIPO.HNHNMLLJGOI((GameObject go) =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.HLFHGNGMPGD();
		});
		HNEJCFMCMNB();
		FDCCAGAIPBJ(GFDABLKFBKG);
		NNLPNCLMJMN();
	}

	public void FDCCAGAIPBJ(bool GFDABLKFBKG)
	{
		FPFBHDAGIHA = GFDABLKFBKG;
		BHFEBCKDKFM();
		GJJAGLIHBOH();
	}

	public void CLBAKAEHAHF(int EOJEPMCEHJF)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Supportteam))
		{
			EOJEPMCEHJF = 0;
		}
		APAMINMHHOE = EOJEPMCEHJF;
		JMMCJJBJOOL?.GEHFAGPPPBE(COACHGFPJNP, APAMINMHHOE);
		NNLPNCLMJMN();
	}

	private void BHFEBCKDKFM()
	{
		PFFBJCGBJHG.KJKHOEOBEPE(PAIIAPDPGDO);
		BHMBNPHKLKN.interactable = !FPFBHDAGIHA;
		BHMBNPHKLKN.enabled = !PAIIAPDPGDO;
	}

	public void FPMMHNBAKOM(int EOJEPMCEHJF)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Supportteam))
		{
			APAMINMHHOE = 0;
		}
		else
		{
			APAMINMHHOE = EOJEPMCEHJF;
		}
		NNLPNCLMJMN();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void HNEJCFMCMNB()
	{
		foreach (KeyValuePair<int, MFGDPCEMNDN> item in MDHLDGBEPJB)
		{
			item.Value.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		foreach (KeyValuePair<int, GameObject> item2 in LOFEBOKHPIE)
		{
			item2.Value.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		foreach (KeyValuePair<int, GameObject> item3 in EJILDAOIFEO)
		{
			item3.Value.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		uint num = JMMCJJBJOOL.NIANBOONIEK(COACHGFPJNP);
		for (int i = 0; i < num; i++)
		{
			if (i < APPIJPOOIJD.Count)
			{
				LJMLJOGPFJO CS_0024_003C_003E8__locals5 = new LJMLJOGPFJO();
				CS_0024_003C_003E8__locals5._003C_003E4__this = this;
				if (!MDHLDGBEPJB.TryGetValue(i, out var value))
				{
					value = new MFGDPCEMNDN(BEBEPPMOMJE.GHHMGPGKEBD());
					MDHLDGBEPJB.set_Item(i, value);
				}
				CS_0024_003C_003E8__locals5.gunData = JMMCJJBJOOL.KIILDJHNEPC(COACHGFPJNP, APPIJPOOIJD.get_Item(i));
				value.AGHHMENBCAK(IDJOLHPECMD: true);
				value.KOIJIFPHLHP(LHAKAMMMCHM: false);
				value.PKBKGFGNFBL(CS_0024_003C_003E8__locals5.gunData, (EOICOPLMKAL data) =>
				{
					CS_0024_003C_003E8__locals5._003C_003E4__this.BCHHDEDOKHG(CS_0024_003C_003E8__locals5.gunData);
				});
				value.IIOABMACGMK.SetAsLastSibling();
			}
			else
			{
				if (!LOFEBOKHPIE.TryGetValue(i, out var value2))
				{
					value2 = UnityEngine.Object.Instantiate(NKCEDJACBCO.gameObject, BEBEPPMOMJE.transform);
					LOFEBOKHPIE.set_Item(i, value2);
				}
				value2.transform.SetParent(BEBEPPMOMJE.transform);
				value2.transform.localPosition = Vector3.zero;
				value2.KJKHOEOBEPE(JLDANEKNAAH: true);
				value2.transform.SetAsLastSibling();
			}
		}
		if (num >= 6)
		{
			return;
		}
		for (int num2 = (int)num; (long)num2 < 6L; num2++)
		{
			if (!EJILDAOIFEO.TryGetValue(num2, out var value3))
			{
				value3 = UnityEngine.Object.Instantiate(NFKIDPLLFGA.gameObject, BEBEPPMOMJE.transform);
				EJILDAOIFEO.set_Item(num2, value3);
			}
			value3.KJKHOEOBEPE(JLDANEKNAAH: true);
			value3.transform.SetAsLastSibling();
		}
	}

	private void GJJAGLIHBOH()
	{
		bool flag = NDFKMEGNLDJ && FPFBHDAGIHA;
		LALOIPJEIPO.interactable = flag;
		foreach (KeyValuePair<int, MFGDPCEMNDN> item in MDHLDGBEPJB)
		{
			item.Value.PMIBPHFKOAG(flag);
		}
	}

	public void ACIJHCGJHAJ(bool NGADOECMJMP)
	{
		NDFKMEGNLDJ = NGADOECMJMP;
		GJJAGLIHBOH();
	}

	public void EAIAHLAFHKN(bool LFAFCNAEHPO)
	{
		PAIIAPDPGDO = LFAFCNAEHPO;
		BHFEBCKDKFM();
	}

	public DONJPKLKMJB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		PFFBJCGBJHG.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void MHEEICBDOEE()
	{
		foreach (KeyValuePair<int, MFGDPCEMNDN> item in MDHLDGBEPJB)
		{
			item.Value.MHEEICBDOEE();
			if (item.Value.IIOABMACGMK != null && item.Value.IIOABMACGMK.gameObject != null)
			{
				UnityEngine.Object.Destroy(item.Value.IIOABMACGMK.gameObject);
			}
		}
		MDHLDGBEPJB.Clear();
		JMMCJJBJOOL = null;
		foreach (KeyValuePair<int, GameObject> item2 in LOFEBOKHPIE)
		{
			if (item2.Value != null)
			{
				UnityEngine.Object.Destroy(item2.Value);
			}
		}
		LOFEBOKHPIE.Clear();
		foreach (KeyValuePair<int, GameObject> item3 in EJILDAOIFEO)
		{
			if (item3.Value != null)
			{
				UnityEngine.Object.Destroy(item3.Value);
			}
		}
		EJILDAOIFEO.Clear();
		if (IIOABMACGMK != null && IIOABMACGMK.gameObject != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}
}

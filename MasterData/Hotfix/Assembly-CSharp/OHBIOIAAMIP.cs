using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using DG.Tweening;
using GF2.FixedMath;
using UnityEngine;

public class OHBIOIAAMIP
{
	[CompilerGenerated]
	private sealed class JJCMILNOKHG
	{
		public fix64 targetWarn;

		public OHBIOIAAMIP _003C_003E4__this;

		public JJCMILNOKHG()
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

		internal void JAHJMOHHECL()
		{
			_003C_003E4__this.KBIEAEEGJLI(targetWarn);
		}
	}

	public IELNCFDLIPB AEHOBKJIEPP;

	private GameObject EEFBGHOKGOO;

	public ViewConeController LNCKHOIOCCK;

	public OANIHDEJCNP IIEFHKPDCCL;

	private bool FJEMNEIDPHC;

	public uint EJBJBIGCNKB;

	private bool JMPMDLNJKKJ => AEHOBKJIEPP?.PHFHKGMPJGP() ?? false;

	public void BGEOHDGJPOC()
	{
		FHHCFKKGLNE(() =>
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		});
		IIEFHKPDCCL.GCOIBHGFMOC();
	}

	private void JHEBOIOPPAG(GameObject OEHBJHOIKDN)
	{
		LNCKHOIOCCK = OEHBJHOIKDN.GetComponent<ViewConeController>();
		if (!LNCKHOIOCCK)
		{
			return;
		}
		try
		{
			LNCKHOIOCCK.FLLJHEEJKEK = AEHOBKJIEPP.HEBEDGMDAPJ.AEGDKGKFIEC();
			LNCKHOIOCCK.m_Height = AEHOBKJIEPP.HEHFGPFHINA.AEGDKGKFIEC();
			LNCKHOIOCCK.EAEOCKOMKAO = AEHOBKJIEPP.JFNAFPBAOLB.AEGDKGKFIEC();
			IKOAMFECPNA(AEHOBKJIEPP.AAGDNCONIEA.AEGDKGKFIEC());
			LNCKHOIOCCK.LPGHBBNLIFA(EEFBGHOKGOO.transform);
			LNCKHOIOCCK.MOADPFEGFNL(AEHOBKJIEPP.JGAFDEMKGGB, 0.2f);
			LNCKHOIOCCK.ECCFKMNKGBG(0.01f);
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
	}

	public void EPAEMFLAKDN()
	{
		if (IIEFHKPDCCL.AFFJPPPMDLD())
		{
			FHHCFKKGLNE(() => "OnReset StopFovEffect");
			IIEFHKPDCCL.GCOIBHGFMOC();
		}
		AEHOBKJIEPP = null;
		LNCKHOIOCCK = null;
		IIEFHKPDCCL = default;
		EJBJBIGCNKB = 0u;
	}

	public void Update()
	{
		GMBLMIHKOPB(JMPMDLNJKKJ);
		if (JMPMDLNJKKJ && (bool)LNCKHOIOCCK && AEHOBKJIEPP != null)
		{
			LNCKHOIOCCK.MOADPFEGFNL(AEHOBKJIEPP.JGAFDEMKGGB, 0.2f);
			LNCKHOIOCCK.FLLJHEEJKEK = AEHOBKJIEPP.HEBEDGMDAPJ.AEGDKGKFIEC();
			LNCKHOIOCCK.EAEOCKOMKAO = fix64.PFGINIDOEPH(AEHOBKJIEPP.JFNAFPBAOLB, AEHOBKJIEPP.PKEHIHCPBHI).AEGDKGKFIEC();
			LNCKHOIOCCK.transform.position = EEFBGHOKGOO.transform.position;
			if (AEHOBKJIEPP.BOFCHPIPANP)
			{
				GNJOEHEMFAF(AEHOBKJIEPP.HMHECKBKDDD);
				AEHOBKJIEPP.BOFCHPIPANP = false;
			}
			if (AEHOBKJIEPP.PEOKHBMLPKL)
			{
				IPBFKIADHHA();
				AEHOBKJIEPP.PEOKHBMLPKL = false;
			}
			if (AEHOBKJIEPP.EGCBBOLGNBG)
			{
				DLMEAAKBOAI(KOIOGLNOFPH: false);
				AEHOBKJIEPP.EGCBBOLGNBG = false;
			}
		}
	}

	public static void ILLFODIJPML(OHBIOIAAMIP MPAEEPBKAFK)
	{
	}

	private void IKOAMFECPNA(float HCOOIDAADAF)
	{
		AEHOBKJIEPP.GKJKFMLEGMH = Mathf.Clamp(HCOOIDAADAF, 0f, 1f);
		if ((bool)LNCKHOIOCCK)
		{
			LNCKHOIOCCK.CEFGOBIHJEA(AEHOBKJIEPP.GKJKFMLEGMH);
		}
	}

	[CompilerGenerated]
	private void COAGAMFCGMC(float MDLJCPCEJCM)
	{
		AEHOBKJIEPP.GKJKFMLEGMH = MDLJCPCEJCM;
	}

	private void AJJNKDDANEI()
	{
		if (EEFBGHOKGOO != null)
		{
			DMAIBPDOCDD.MKPNHFOJINC.HNIBJBAELML(EEFBGHOKGOO);
			EEFBGHOKGOO = null;
		}
	}

	private void GMBLMIHKOPB(bool JLDANEKNAAH)
	{
		if (FJEMNEIDPHC == JLDANEKNAAH)
		{
			return;
		}
		FJEMNEIDPHC = JLDANEKNAAH;
		if (JLDANEKNAAH)
		{
			if (IIEFHKPDCCL.AFFJPPPMDLD())
			{
				FHHCFKKGLNE(() => "ActiveFov NO");
				return;
			}
			FHHCFKKGLNE(() => "ActiveFov TrgCreateFOV");
			HFBJOMPPHHO();
			LKODBJLPIEC lKODBJLPIEC = DMAIBPDOCDD.NBAOPNIFJJL.NKPLDDEDIKP();
			lKODBJLPIEC.BHIFBGJNJAE(JHEBOIOPPAG);
			lKODBJLPIEC.JDMGIKDBCFG(IIGHHNDOFCN);
			lKODBJLPIEC.IFDBBJGNGHE(FMPJDENNHPC);
			lKODBJLPIEC.OFODMNLFFGO(EEFBGHOKGOO.transform.position);
			lKODBJLPIEC.PCBPCICLONK(NAHGAOHJCNK);
			lKODBJLPIEC.IIGGDJBKMMC(!AEHOBKJIEPP.NPCJIGKJMBE);
			IIEFHKPDCCL = DMAIBPDOCDD.NBAOPNIFJJL.ALKPHMHCNPG(204u, lKODBJLPIEC);
			return;
		}
		LNCKHOIOCCK.FLLJHEEJKEK = 0f;
		FHHCFKKGLNE(() =>
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		});
		IIEFHKPDCCL.GCOIBHGFMOC();
		AJJNKDDANEI();
	}

	private GPNIMAEILFH NAHGAOHJCNK(LKODBJLPIEC EAIGEFHFHJL, Func<GameObject> GHACMMMMLMJ)
	{
		try
		{
			if (AEHOBKJIEPP == null)
			{
				return default;
			}
			if (fix64.IBNIKKECHNI(fix64.MEKONCAOKFG(0), AEHOBKJIEPP.KDABNCFBFKB) && null != LNCKHOIOCCK)
			{
				JJCMILNOKHG CS_0024_003C_003E8__locals6 = new JJCMILNOKHG();
				CS_0024_003C_003E8__locals6._003C_003E4__this = this;
				CS_0024_003C_003E8__locals6.targetWarn = AEHOBKJIEPP.AAGDNCONIEA;
				if (Mathf.Abs(fix64.LIPKFHHPDOF(CS_0024_003C_003E8__locals6.targetWarn, fix64.MEKONCAOKFG(AEHOBKJIEPP.GKJKFMLEGMH)).AEGDKGKFIEC()) > 0.01f)
				{
					DOTween.To(() => AEHOBKJIEPP.GKJKFMLEGMH, (float MDLJCPCEJCM) =>
					{
						AEHOBKJIEPP.GKJKFMLEGMH = MDLJCPCEJCM;
					}, CS_0024_003C_003E8__locals6.targetWarn.AEGDKGKFIEC(), 0.6f).OnUpdate(() =>
					{
						CS_0024_003C_003E8__locals6._003C_003E4__this.KBIEAEEGJLI(CS_0024_003C_003E8__locals6.targetWarn);
					});
				}
			}
			GameObject gameObject = GHACMMMMLMJ();
			if (null != gameObject && EEFBGHOKGOO != null)
			{
				gameObject.transform.position = EEFBGHOKGOO.transform.position;
			}
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
		return default;
	}

	public static void DGJAIFIAEKB(OHBIOIAAMIP MPAEEPBKAFK)
	{
		MPAEEPBKAFK.NALMLFBHNBK();
	}

	public static void DGNEGPKKAHF(OHBIOIAAMIP MPAEEPBKAFK)
	{
		MPAEEPBKAFK?.NALMLFBHNBK();
	}

	public OHBIOIAAMIP()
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

	private void FMPJDENNHPC(GameObject OEHBJHOIKDN)
	{
		if ((bool)LNCKHOIOCCK)
		{
			FHHCFKKGLNE(() => "FovRelease");
			LNCKHOIOCCK.FLLJHEEJKEK = 0f;
			LNCKHOIOCCK.m_Height = 0f;
			LNCKHOIOCCK.EAEOCKOMKAO = 0f;
			LNCKHOIOCCK.CEFGOBIHJEA(0f);
			LNCKHOIOCCK.HMLHJPGAOIF();
			LNCKHOIOCCK.MOADPFEGFNL(ViewConeController.LAMHGCIHFPG.Standard, 0f);
		}
	}

	[CompilerGenerated]
	private float EHKILNPFLIM()
	{
		return AEHOBKJIEPP.GKJKFMLEGMH;
	}

	private void NALMLFBHNBK()
	{
		AJJNKDDANEI();
		EPAEMFLAKDN();
	}

	protected void FHHCFKKGLNE(Func<object> DPEHMBGOPBC)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Read out of bounds.*/;
	}

	private void GNJOEHEMFAF(Quaternion POBNEHJCFBH)
	{
		if (!(EEFBGHOKGOO == null))
		{
			EEFBGHOKGOO.transform.localRotation = POBNEHJCFBH;
		}
	}

	public void LDMFAIPFPJA(BDMBBEEBBJP LHNLBNABPBD, IELNCFDLIPB GBIBNCCCLLH)
	{
		AEHOBKJIEPP = GBIBNCCCLLH;
		EJBJBIGCNKB = LHNLBNABPBD.JIKEGFMPGMP;
	}

	private void HFBJOMPPHHO()
	{
		if (EEFBGHOKGOO == null)
		{
			EEFBGHOKGOO = DMAIBPDOCDD.MKPNHFOJINC.ECFIMKGGDPN();
		}
		EEFBGHOKGOO.transform.parent = AEHOBKJIEPP.FFOAIJPLJMH;
		EEFBGHOKGOO.name = $"fovNode_clientID_{EJBJBIGCNKB}";
		EEFBGHOKGOO.transform.localPosition = Vector3.zero;
		EEFBGHOKGOO.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		EEFBGHOKGOO.transform.localScale = Vector3.one;
	}

	private void KBIEAEEGJLI(fix64 GKGLFCOIPHO)
	{
		if ((bool)LNCKHOIOCCK)
		{
			if (fix64.GJFPPBMKEJA(GKGLFCOIPHO, fix64.MEKONCAOKFG(1)) || AEHOBKJIEPP.GKJKFMLEGMH <= 0.98f)
			{
				LNCKHOIOCCK.CEFGOBIHJEA(AEHOBKJIEPP.GKJKFMLEGMH);
			}
			else if (AEHOBKJIEPP.GKJKFMLEGMH >= 0.98f)
			{
				LNCKHOIOCCK.CEFGOBIHJEA(1f);
			}
		}
	}

	private void DLMEAAKBOAI(bool KOIOGLNOFPH)
	{
		if ((bool)LNCKHOIOCCK && (KOIOGLNOFPH || !(Time.unscaledTime - AEHOBKJIEPP.OFFAFLMJNDK < 1f)))
		{
			LNCKHOIOCCK.ECCFKMNKGBG();
			AEHOBKJIEPP.OFFAFLMJNDK = Time.unscaledTime;
		}
	}

	private void IIGHHNDOFCN(GameObject OEHBJHOIKDN, uint CGGKBCLLMFM)
	{
		IPBFKIADHHA(KOIOGLNOFPH: true);
	}

	private async void IPBFKIADHHA(bool KOIOGLNOFPH = false)
	{
		if (!KOIOGLNOFPH && Time.unscaledTime - AEHOBKJIEPP.IKHLPGEJBEB < 1f)
		{
			return;
		}
		AEHOBKJIEPP.IKHLPGEJBEB = 1f;
		if (!(null == LNCKHOIOCCK))
		{
			FHHCFKKGLNE(() => "FovEndAction");
			LNCKHOIOCCK.HHJGCPCJEAD(AEHOBKJIEPP.IBKKFCFNPCI);
			await Task.Delay(2000);
			if ((bool)LNCKHOIOCCK && !(DMAIBPDOCDD.DBHMFICPLEC?.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle) ?? true))
			{
				LNCKHOIOCCK.ECCFKMNKGBG(0.01f);
			}
		}
	}
}

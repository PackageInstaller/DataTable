using System;
using System.Runtime.CompilerServices;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class MIJLJPAACOI
{
	[CompilerGenerated]
	private sealed class OBCODNBENNE
	{
		public MIJLJPAACOI _003C_003E4__this;

		public float curValue;

		public float baseValue;

		public float arrowValue;

		internal void NDHKKACJFEL(Unit unit)
		{
			_003C_003E4__this.IGKNECEONGM(curValue, baseValue, arrowValue);
		}

		public OBCODNBENNE()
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

	public DOJMNCEFIOO FCLCDANFGMM;

	public JHOOMEAACNC AJFFIPEEMKH;

	private int IMBDBDFDNLH;

	private bool HDJCHDJFACP;

	private Color OHCFFFKJFOI = BJELBPNBMGF.JPDCCPKBBJJ("efefef");

	private Color LBGKKAFBPBA = BJELBPNBMGF.JPDCCPKBBJJ("0F1A1E");

	private static string ELFKBJPPMGL = "f26c1c";

	private Color BAIBFNKKICD = BJELBPNBMGF.JPDCCPKBBJJ(ELFKBJPPMGL);

	private Color IIHEPPCIBNG = BJELBPNBMGF.JPDCCPKBBJJ("00a0e9");

	private Color NLECBDPMCAM = BJELBPNBMGF.JPDCCPKBBJJ("f0af14");

	private IDisposable ECELDHMEDHK;

	public Transform HOODHEPCCMM => AJFFIPEEMKH.HOODHEPCCMM;

	public void HDMBDJDDCOB(bool OLIIJIHNFLE)
	{
		HDJCHDJFACP = OLIIJIHNFLE;
	}

	private void DCBAHCDBMGM(Graphic EFAOABPGIJN, Color DEMILDDLMBN)
	{
		if (!(null == EFAOABPGIJN))
		{
			float a = EFAOABPGIJN.color.a;
			DEMILDDLMBN.a = a;
			EFAOABPGIJN.color = DEMILDDLMBN;
		}
	}

	public void BONDPCLDPLC(DOJMNCEFIOO PBNFDMCPKGO, int JNJDCNCFDCB)
	{
		if (PBNFDMCPKGO != null)
		{
			JNJDCNCFDCB = Mathf.Abs(JNJDCNCFDCB);
			AJFFIPEEMKH.HOODHEPCCMM.gameObject.SetActive(value: true);
			FCLCDANFGMM = PBNFDMCPKGO;
			IMBDBDFDNLH = JNJDCNCFDCB;
			if (null != AJFFIPEEMKH.DCLHIBHKHKB)
			{
				AJFFIPEEMKH.DCLHIBHKHKB.text = FCLCDANFGMM.JNBNDPLPCHO.EFBNCCHMFCE;
			}
			if (null != AJFFIPEEMKH.MCCHMPDEIDB)
			{
				AJFFIPEEMKH.MCCHMPDEIDB.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			string text = JNJDCNCFDCB.ToString();
			if (FCLCDANFGMM.PEHPKKFOKGN == 2)
			{
				text = MHCKECCEIAH.BJCPODKDEGO(JNJDCNCFDCB);
			}
			if (null != AJFFIPEEMKH.ALECGJNLLNK)
			{
				AJFFIPEEMKH.ALECGJNLLNK.text = "+" + text;
			}
			if (null != AJFFIPEEMKH.GCOAFIOCDJL)
			{
				AJFFIPEEMKH.GCOAFIOCDJL.text = "+" + text;
			}
		}
	}

	public void PKBKGFGNFBL(DOJMNCEFIOO PBNFDMCPKGO, int JNJDCNCFDCB, bool JGLEKOCCPPE = true, bool DJDDMHJEBNF = false, bool FFMEFDAAKMN = false)
	{
		if (PBNFDMCPKGO == null)
		{
			PKBKGFGNFBL();
			return;
		}
		JNJDCNCFDCB = Mathf.Abs(JNJDCNCFDCB);
		AJFFIPEEMKH.HOODHEPCCMM.gameObject.SetActive(value: true);
		FCLCDANFGMM = PBNFDMCPKGO;
		IMBDBDFDNLH = JNJDCNCFDCB;
		AJFFIPEEMKH.DCLHIBHKHKB.text = FCLCDANFGMM.JNBNDPLPCHO.EFBNCCHMFCE;
		AJFFIPEEMKH.MCCHMPDEIDB.KJKHOEOBEPE(FFMEFDAAKMN);
		string text = JNJDCNCFDCB.ToString();
		if (FCLCDANFGMM.PEHPKKFOKGN == 2)
		{
			text = MHCKECCEIAH.BJCPODKDEGO(JNJDCNCFDCB);
		}
		if (JGLEKOCCPPE)
		{
			AJFFIPEEMKH.ALECGJNLLNK.text = "+" + text;
			if (null != AJFFIPEEMKH.GCOAFIOCDJL)
			{
				AJFFIPEEMKH.GCOAFIOCDJL.text = "+" + text;
			}
		}
		else
		{
			AJFFIPEEMKH.ALECGJNLLNK.text = text;
			if (null != AJFFIPEEMKH.GCOAFIOCDJL)
			{
				AJFFIPEEMKH.GCOAFIOCDJL.text = text;
			}
		}
		if (DJDDMHJEBNF)
		{
			DCBAHCDBMGM(AJFFIPEEMKH.ALECGJNLLNK, BAIBFNKKICD);
			if (null != AJFFIPEEMKH.GCOAFIOCDJL)
			{
				DCBAHCDBMGM(AJFFIPEEMKH.GCOAFIOCDJL, BAIBFNKKICD);
			}
			if (null != AJFFIPEEMKH.GCLONJHBHCB)
			{
				DCBAHCDBMGM(AJFFIPEEMKH.GCLONJHBHCB, BAIBFNKKICD);
			}
		}
		else
		{
			DCBAHCDBMGM(AJFFIPEEMKH.ALECGJNLLNK, HDJCHDJFACP ? OHCFFFKJFOI : LBGKKAFBPBA);
			if (null != AJFFIPEEMKH.GCOAFIOCDJL)
			{
				DCBAHCDBMGM(AJFFIPEEMKH.GCOAFIOCDJL, HDJCHDJFACP ? OHCFFFKJFOI : LBGKKAFBPBA);
			}
			if (null != AJFFIPEEMKH.GCLONJHBHCB)
			{
				DCBAHCDBMGM(AJFFIPEEMKH.GCLONJHBHCB, HDJCHDJFACP ? OHCFFFKJFOI : LBGKKAFBPBA);
			}
		}
	}

	public void CNJDKGFHHFD(float ODDJFLOFBKC, float IDPNPHKPLCG, float PGFHNMBKMCI)
	{
		OBCODNBENNE CS_0024_003C_003E8__locals8 = new OBCODNBENNE();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.curValue = ODDJFLOFBKC;
		CS_0024_003C_003E8__locals8.baseValue = IDPNPHKPLCG;
		CS_0024_003C_003E8__locals8.arrowValue = PGFHNMBKMCI;
		ECELDHMEDHK?.Dispose();
		ECELDHMEDHK = Observable.NextFrame().DelayFrame(1).Subscribe((Unit unit) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.IGKNECEONGM(CS_0024_003C_003E8__locals8.curValue, CS_0024_003C_003E8__locals8.baseValue, CS_0024_003C_003E8__locals8.arrowValue);
		});
	}

	public void PKBKGFGNFBL()
	{
		FCLCDANFGMM = null;
		AJFFIPEEMKH.HOODHEPCCMM.gameObject.SetActive(value: false);
	}

	public void MHEEICBDOEE(bool HBBIHLOGEDB)
	{
		if (!HNPDKPBBNJF.HKAJBNMPFNJ(AJFFIPEEMKH.HOODHEPCCMM) & HBBIHLOGEDB)
		{
			ECELDHMEDHK?.Dispose();
			UnityEngine.Object.Destroy(AJFFIPEEMKH.HOODHEPCCMM);
		}
		AJFFIPEEMKH.HOODHEPCCMM = null;
	}

	private void IGKNECEONGM(float ODDJFLOFBKC, float IDPNPHKPLCG, float PGFHNMBKMCI)
	{
		if (null != AJFFIPEEMKH.AJDMOLIAKMJ)
		{
			AJFFIPEEMKH.AJDMOLIAKMJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		if (null != AJFFIPEEMKH.PFLMIFILLCD)
		{
			AJFFIPEEMKH.PFLMIFILLCD.KJKHOEOBEPE(JLDANEKNAAH: true);
			AJFFIPEEMKH.PFLMIFILLCD.fillAmount = ODDJFLOFBKC;
		}
		if (null != AJFFIPEEMKH.JMIFMGJCBAB)
		{
			AJFFIPEEMKH.JMIFMGJCBAB.KJKHOEOBEPE(JLDANEKNAAH: true);
			AJFFIPEEMKH.JMIFMGJCBAB.fillAmount = IDPNPHKPLCG;
		}
		if (null != AJFFIPEEMKH.CEJBDEADMKN && null != AJFFIPEEMKH.PBEGKGABFBE)
		{
			AJFFIPEEMKH.CEJBDEADMKN.KJKHOEOBEPE(JLDANEKNAAH: true);
			AJFFIPEEMKH.PBEGKGABFBE.KJKHOEOBEPE(JLDANEKNAAH: true);
			RectTransform component = AJFFIPEEMKH.HOODHEPCCMM.GetComponent<RectTransform>();
			if (null != component)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(component);
			}
			float width = AJFFIPEEMKH.AJDMOLIAKMJ.rect.width;
			Vector2 anchoredPosition = new Vector2(width * (PGFHNMBKMCI - 0.5f) + AJFFIPEEMKH.PBEGKGABFBE.anchoredPosition.x, AJFFIPEEMKH.CEJBDEADMKN.anchoredPosition.y);
			AJFFIPEEMKH.CEJBDEADMKN.anchoredPosition = anchoredPosition;
		}
	}

	public void FPEFBOPOHJM(bool DOPNDNCHIAB)
	{
		if (!(null == AJFFIPEEMKH.LBJAMBJGDIO) && !AJFFIPEEMKH.LBJAMBJGDIO.gameObject.activeSelf.Equals(DOPNDNCHIAB))
		{
			AJFFIPEEMKH.LBJAMBJGDIO.gameObject.SetActive(DOPNDNCHIAB);
		}
	}

	public void BIPHEMFGAFD(Transform NMMILDIJDLE, GameObject BPNAMLNEDMJ = null)
	{
		AJFFIPEEMKH = new JHOOMEAACNC(NMMILDIJDLE, BPNAMLNEDMJ);
	}

	public void GOCLCJCDHBE()
	{
		if (null != AJFFIPEEMKH.NNLNKJELOHN)
		{
			AJFFIPEEMKH.NNLNKJELOHN.gameObject.SetActive(value: false);
		}
		AJFFIPEEMKH.ALECGJNLLNK.gameObject.SetActive(value: true);
	}

	public void GHPLKMGDNFG(float IMBDBDFDNLH)
	{
		ECELDHMEDHK?.Dispose();
		RectTransform aJDMOLIAKMJ = AJFFIPEEMKH.AJDMOLIAKMJ;
		if ((object)aJDMOLIAKMJ != null)
		{
			aJDMOLIAKMJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		Image pFLMIFILLCD = AJFFIPEEMKH.PFLMIFILLCD;
		if ((object)pFLMIFILLCD != null)
		{
			pFLMIFILLCD.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		RectTransform cEJBDEADMKN = AJFFIPEEMKH.CEJBDEADMKN;
		if ((object)cEJBDEADMKN != null)
		{
			cEJBDEADMKN.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (null != AJFFIPEEMKH.JMIFMGJCBAB)
		{
			AJFFIPEEMKH.JMIFMGJCBAB.KJKHOEOBEPE(JLDANEKNAAH: true);
			AJFFIPEEMKH.JMIFMGJCBAB.fillAmount = IMBDBDFDNLH;
		}
	}

	public bool MKCADCKOKLK(int PIDGPBPHBBE, bool BLMAOJBOADE = true, int NBCOEEOEEIA = 0)
	{
		PIDGPBPHBBE = Mathf.Abs(PIDGPBPHBBE);
		int num;
		if (IMBDBDFDNLH != PIDGPBPHBBE)
		{
			num = ((PIDGPBPHBBE != 0) ? 1 : 0);
			if (num != 0)
			{
				if (null != AJFFIPEEMKH.NNLNKJELOHN)
				{
					AJFFIPEEMKH.NNLNKJELOHN.gameObject.SetActive(value: true);
				}
				if (null != AJFFIPEEMKH.ALECGJNLLNK)
				{
					AJFFIPEEMKH.ALECGJNLLNK.gameObject.SetActive(value: false);
				}
				string text = PIDGPBPHBBE.ToString();
				if (FCLCDANFGMM.PEHPKKFOKGN == 2)
				{
					text = MHCKECCEIAH.BJCPODKDEGO(PIDGPBPHBBE);
				}
				if (null != AJFFIPEEMKH.GCLONJHBHCB)
				{
					AJFFIPEEMKH.GCLONJHBHCB.text = AJFFIPEEMKH.ALECGJNLLNK.text;
				}
				if (null != AJFFIPEEMKH.GCOAFIOCDJL)
				{
					AJFFIPEEMKH.GCOAFIOCDJL.gameObject.SetActive(value: true);
					AJFFIPEEMKH.GCOAFIOCDJL.text = "+" + text;
				}
				Color bAIBFNKKICD = BAIBFNKKICD;
				DCBAHCDBMGM(AJFFIPEEMKH.GCOAFIOCDJL, bAIBFNKKICD);
				DCBAHCDBMGM(AJFFIPEEMKH.BKIONMAOIGH, bAIBFNKKICD);
				if (null != AJFFIPEEMKH.PFLMIFILLCD)
				{
					AJFFIPEEMKH.PFLMIFILLCD.color = bAIBFNKKICD;
				}
				DCBAHCDBMGM(AJFFIPEEMKH.ALECGJNLLNK, HDJCHDJFACP ? OHCFFFKJFOI : LBGKKAFBPBA);
				if (null != AJFFIPEEMKH.GCLONJHBHCB)
				{
					DCBAHCDBMGM(AJFFIPEEMKH.GCLONJHBHCB, HDJCHDJFACP ? OHCFFFKJFOI : LBGKKAFBPBA);
					return (byte)num != 0;
				}
				goto IL_020b;
			}
		}
		else
		{
			num = 0;
		}
		AJFFIPEEMKH.HOODHEPCCMM.gameObject.SetActive(BLMAOJBOADE);
		if (null != AJFFIPEEMKH.NNLNKJELOHN)
		{
			AJFFIPEEMKH.NNLNKJELOHN.gameObject.SetActive(value: false);
		}
		AJFFIPEEMKH.ALECGJNLLNK.gameObject.SetActive(value: true);
		goto IL_020b;
		IL_020b:
		return (byte)num != 0;
	}

	public void LEKHGCFPMCD(DOJMNCEFIOO PBNFDMCPKGO, int HPKNNIFFLCL, int CIKMFFHLOBN, int PMLHNMNFENF, bool BDKMILOMKLH)
	{
		FCLCDANFGMM = PBNFDMCPKGO;
		AJFFIPEEMKH.DCLHIBHKHKB.text = FCLCDANFGMM.JNBNDPLPCHO.EFBNCCHMFCE;
		AJFFIPEEMKH.NNLNKJELOHN.gameObject.SetActive(value: true);
		AJFFIPEEMKH.ALECGJNLLNK.gameObject.SetActive(value: false);
		string text = HPKNNIFFLCL.ToString();
		if (FCLCDANFGMM.PEHPKKFOKGN == 2)
		{
			text = MHCKECCEIAH.BJCPODKDEGO(HPKNNIFFLCL);
		}
		string text2 = CIKMFFHLOBN.ToString();
		if (FCLCDANFGMM.PEHPKKFOKGN == 2)
		{
			text2 = MHCKECCEIAH.BJCPODKDEGO(CIKMFFHLOBN);
		}
		string text3 = "";
		AJFFIPEEMKH.GCLONJHBHCB.text = "+" + text;
		AJFFIPEEMKH.GCOAFIOCDJL.text = "+" + text2 + text3;
		DCBAHCDBMGM(AJFFIPEEMKH.GCOAFIOCDJL, BDKMILOMKLH ? NLECBDPMCAM : IIHEPPCIBNG);
		DCBAHCDBMGM(AJFFIPEEMKH.BKIONMAOIGH, BDKMILOMKLH ? NLECBDPMCAM : IIHEPPCIBNG);
		AJFFIPEEMKH.EJGGFKJKHPB.KJKHOEOBEPE(BDKMILOMKLH);
	}

	public void PKBKGFGNFBL(DOJMNCEFIOO PBNFDMCPKGO, int JNJDCNCFDCB, int IDPNPHKPLCG, int JGHFMFGANDP, bool FFMEFDAAKMN)
	{
		AJFFIPEEMKH.MCCHMPDEIDB.KJKHOEOBEPE(FFMEFDAAKMN);
		if (PBNFDMCPKGO == null)
		{
			PKBKGFGNFBL();
			return;
		}
		JNJDCNCFDCB = Mathf.Abs(JNJDCNCFDCB);
		AJFFIPEEMKH.HOODHEPCCMM.gameObject.SetActive(value: true);
		FCLCDANFGMM = PBNFDMCPKGO;
		IMBDBDFDNLH = JNJDCNCFDCB;
		AJFFIPEEMKH.DCLHIBHKHKB.text = FCLCDANFGMM.JNBNDPLPCHO.EFBNCCHMFCE;
		if (!HDJCHDJFACP)
		{
			_ = LBGKKAFBPBA;
		}
		else
		{
			_ = OHCFFFKJFOI;
		}
		string text = JNJDCNCFDCB.ToString();
		if (FCLCDANFGMM.PEHPKKFOKGN == 2)
		{
			text = MHCKECCEIAH.BJCPODKDEGO(JNJDCNCFDCB);
		}
		if (JGHFMFGANDP == 0)
		{
			AJFFIPEEMKH.ALECGJNLLNK.text = "+" + text;
		}
		else
		{
			string arg = IDPNPHKPLCG.ToString();
			string arg2 = JGHFMFGANDP.ToString();
			if (FCLCDANFGMM.PEHPKKFOKGN == 2)
			{
				arg = MHCKECCEIAH.BJCPODKDEGO(IDPNPHKPLCG);
				arg2 = MHCKECCEIAH.BJCPODKDEGO(JGHFMFGANDP);
			}
			string text2 = string.Format("+{1}<color=#{0}>+{2}</color>", ELFKBJPPMGL, arg, arg2);
			AJFFIPEEMKH.ALECGJNLLNK.text = text2;
		}
		DCBAHCDBMGM(AJFFIPEEMKH.ALECGJNLLNK, HDJCHDJFACP ? OHCFFFKJFOI : LBGKKAFBPBA);
	}
}

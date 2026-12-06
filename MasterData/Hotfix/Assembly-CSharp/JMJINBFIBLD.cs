using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class JMJINBFIBLD
{
	[CompilerGenerated]
	private sealed class ECHEJGCILLE
	{
		public Action closeCallback;

		public JMJINBFIBLD _003C_003E4__this;

		public ECHEJGCILLE()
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

		internal void JMADJKIHBGP()
		{
			closeCallback?.Invoke();
			_003C_003E4__this.ENGADFKMDHK();
		}
	}

	private Transform IGCMLFPNIFG;

	private Transform PCHIJDPGCKE;

	private UIBlockHepler KIEOHEEKFOF;

	private GameObject COKELMKPMAO;

	private GameObject JOHIDFBLOFH;

	public BAABIPIBICP AJFFIPEEMKH;

	public int GKAOLENBPKD = 1;

	public bool ECLFAMKPMJA;

	private Dictionary<string, Transform> NNBPGNJCOAJ;

	public HEMOFEBKPBA IJADFGKJAPF;

	public HEMOFEBKPBA HIMHBCOAKOA;

	public HEMOFEBKPBA EIPCHEJPCLF;

	public HEMOFEBKPBA ADHAGEIEGAL;

	public HEMOFEBKPBA CBHAJHNGCBK;

	public HEMOFEBKPBA LMNFGBDJALA;

	public HEMOFEBKPBA DBEMHHDFBJG;

	protected KLKAKCLCFMO JFENADMJAHN => Singleton<KLKAKCLCFMO>.Instance;

	protected void MHLLFPIHDHF(bool NMBFAHLNFFF)
	{
		if (((Toggle)AJFFIPEEMKH.IOMJAINHOIA.JOKJKBCBJAG("mToggle_ComLockItemV2")).isOn != NMBFAHLNFFF)
		{
			((Toggle)AJFFIPEEMKH.IOMJAINHOIA.JOKJKBCBJAG("mToggle_ComLockItemV2")).isOn = NMBFAHLNFFF;
		}
	}

	protected virtual void LPGHBBNLIFA()
	{
		if (!PCHIJDPGCKE.gameObject.activeSelf)
		{
			PCHIJDPGCKE.gameObject.SetActive(value: true);
		}
	}

	[CompilerGenerated]
	private void LHBBANELBFC()
	{
		CBHAJHNGCBK.NBEIDALGGAH();
	}

	public virtual void BODIFNDGEAL(bool NMBFAHLNFFF, bool BOADHDAAANF = false)
	{
		if (null != PCHIJDPGCKE)
		{
			PCHIJDPGCKE.gameObject.SetActive(NMBFAHLNFFF);
		}
		if (NMBFAHLNFFF)
		{
			NHIBLOGKJME();
		}
		if (BOADHDAAANF)
		{
			AJFFIPEEMKH.MLLNNPOCEDM.SetActive(NMBFAHLNFFF);
		}
	}

	[CompilerGenerated]
	private void HIPMPAHLHIO()
	{
		ADHAGEIEGAL.NBEIDALGGAH();
	}

	protected unsafe void EOMBPJBPMFH(GameObject DCAJJALHFBJ, Color DEMILDDLMBN = default(Color))
	{
		//IL_0009: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_000e: Stack underflow*/ <= 6.7138615E-07f)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000e: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0024: Stack underflow*/ = /*Error near IL_0024: Stack underflow*/;
		/*Error near IL_0024: Unknown opcode: 0xF7*/;
	}

	protected JMJINBFIBLD(Transform DGDEAALIDFK)
	{
		PCHIJDPGCKE = DGDEAALIDFK;
		ScrollRect component = DGDEAALIDFK.GetComponent<ScrollRect>();
		if (null == component)
		{
			IGCMLFPNIFG = DGDEAALIDFK;
		}
		else
		{
			IGCMLFPNIFG = component.content;
		}
	}

	protected virtual void JANEGDDIMPC()
	{
		if (ECLFAMKPMJA)
		{
			(AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Exist") as Button).onClick.RemoveAllListeners();
			(AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Exist") as Button).onClick.AddListener(() =>
			{
				IJADFGKJAPF.NBEIDALGGAH();
			});
			(AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Equiped") as Button).onClick.RemoveAllListeners();
			(AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Equiped") as Button).onClick.AddListener(() =>
			{
				HIMHBCOAKOA.NBEIDALGGAH();
			});
			(AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Take") as Button).onClick.RemoveAllListeners();
			(AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Take") as Button).onClick.AddListener(() =>
			{
				EIPCHEJPCLF.NBEIDALGGAH();
			});
			(AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Uninstall") as Button).onClick.RemoveAllListeners();
			(AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Uninstall") as Button).onClick.AddListener(() =>
			{
				ADHAGEIEGAL.NBEIDALGGAH();
			});
			(AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Replace") as Button).onClick.RemoveAllListeners();
			(AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Replace") as Button).onClick.AddListener(() =>
			{
				CBHAJHNGCBK.NBEIDALGGAH();
			});
			(AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mBtn_UseItem") as Button).onClick.RemoveAllListeners();
			(AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mBtn_UseItem") as Button).onClick.AddListener(() =>
			{
				LMNFGBDJALA.NBEIDALGGAH();
			});
			(AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Dis") as Button).onClick.RemoveAllListeners();
			(AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Dis") as Button).onClick.AddListener(() =>
			{
				DBEMHHDFBJG.NBEIDALGGAH();
			});
		}
	}

	public void MEPGDMBOEJG(GameObject MMBDMBGACFE, GameObject KGLHMFCAPLD, Action GABHIJJKEOE = null)
	{
		ECHEJGCILLE CS_0024_003C_003E8__locals4 = new ECHEJGCILLE();
		CS_0024_003C_003E8__locals4.closeCallback = GABHIJJKEOE;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		if (null == KGLHMFCAPLD)
		{
			KGLHMFCAPLD = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL().MLLNNPOCEDM;
		}
		if (null == MMBDMBGACFE)
		{
			MMBDMBGACFE = PCHIJDPGCKE.gameObject;
		}
		JOHIDFBLOFH = MMBDMBGACFE;
		COKELMKPMAO = KGLHMFCAPLD;
		KIEOHEEKFOF = JOHIDFBLOFH.GGIKAPJFCNL<UIBlockHepler>();
		KIEOHEEKFOF.MGPCJJANMAI(JOHIDFBLOFH.GetComponent<RectTransform>(), COKELMKPMAO.GetComponent<RectTransform>(), () =>
		{
			CS_0024_003C_003E8__locals4.closeCallback?.Invoke();
			CS_0024_003C_003E8__locals4._003C_003E4__this.ENGADFKMDHK();
		});
		MMBDMBGACFE.SetActive(value: false);
		MMBDMBGACFE.SetActive(value: true);
	}

	protected unsafe Transform GDEMGHFDLJF(ScrollListChild FPOBJFHKGJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xE7*/;
	}

	public void GCOIBHGFMOC()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AJFFIPEEMKH.MLLNNPOCEDM);
	}

	[CompilerGenerated]
	private void IJMHNAGPKML()
	{
		EIPCHEJPCLF.NBEIDALGGAH();
	}

	protected void BMDKKLKAFCI(string FAPAGLHJHLL, bool DOPNDNCHIAB)
	{
		NNBPGNJCOAJ.get_Item(FAPAGLHJHLL).gameObject.SetActive(DOPNDNCHIAB);
		if (FAPAGLHJHLL.Equals("mTrans_BottomAction"))
		{
			return;
		}
		bool active = false;
		foreach (KeyValuePair<string, Transform> item in NNBPGNJCOAJ)
		{
			if (!item.Key.Equals("mTrans_BottomAction") && item.Value.gameObject.activeSelf)
			{
				active = true;
				break;
			}
		}
		NNBPGNJCOAJ.get_Item("mTrans_BottomAction").gameObject.SetActive(active);
	}

	protected virtual void PFOEHPGCBIO(bool JNFINIOCLBP)
	{
	}

	[CompilerGenerated]
	private void GOGJGEGFAAN()
	{
		HIMHBCOAKOA.NBEIDALGGAH();
	}

	protected virtual void NHIBLOGKJME()
	{
		AJFFIPEEMKH.CLJMGNOMANF.gameObject.SetActive(value: false);
		AJFFIPEEMKH.CNFFNONIHLH.gameObject.SetActive(value: false);
		AJFFIPEEMKH.GMJMHMBBCIG.gameObject.SetActive(value: false);
		AJFFIPEEMKH.DABGEMBDCEK.gameObject.SetActive(value: false);
		AJFFIPEEMKH.CLJMGNOMANF.JOKJKBCBJAG("mBtn_Access").gameObject.SetActive(value: false);
		AJFFIPEEMKH.CNFFNONIHLH.JOKJKBCBJAG("mBtn_Access").gameObject.SetActive(value: false);
		AJFFIPEEMKH.GMJMHMBBCIG.JOKJKBCBJAG("mBtn_Access").gameObject.SetActive(value: false);
		NNBPGNJCOAJ = new Dictionary<string, Transform>();
		NNBPGNJCOAJ.Add("mTrans_BottomAction", AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mTrans_BottomAction").transform);
		NNBPGNJCOAJ.Add("mTrans_GrpSelNum", AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mTrans_GrpSelNum").transform);
		NNBPGNJCOAJ.Add("mTrans_Stock", AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mTrans_Stock").transform);
		NNBPGNJCOAJ.Add("mBtn_Exist", AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Exist").transform.parent);
		NNBPGNJCOAJ.Add("mBtn_Take", AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Take").transform.parent);
		NNBPGNJCOAJ.Add("mBtn_Equiped", AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Equiped").transform.parent);
		NNBPGNJCOAJ.Add("mBtn_Replace", AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Replace").transform.parent);
		NNBPGNJCOAJ.Add("mBtn_Uninstall", AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Uninstall").transform.parent);
		NNBPGNJCOAJ.Add("mBtn_Dis", AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Dis").transform.parent);
		NNBPGNJCOAJ.Add("mTran_Equip", AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mTran_Equip").transform);
		foreach (KeyValuePair<string, Transform> item in NNBPGNJCOAJ)
		{
			item.Value.gameObject.SetActive(value: false);
		}
	}

	public virtual void ENGADFKMDHK()
	{
		if (null != PCHIJDPGCKE && PCHIJDPGCKE.gameObject.activeSelf)
		{
			PCHIJDPGCKE.gameObject.SetActive(value: false);
		}
	}

	[CompilerGenerated]
	private void LKBKGLLHDDL()
	{
		LMNFGBDJALA.NBEIDALGGAH();
	}

	[CompilerGenerated]
	private void HEIHMIAJCIG()
	{
		DBEMHHDFBJG.NBEIDALGGAH();
	}

	protected virtual void FCNJOPJOIBN()
	{
	}

	protected void JDANNMKDDME()
	{
		RectTransform rectTransform = AJFFIPEEMKH.EGBGKPPLNCH.JOKJKBCBJAG("transAttrList") as RectTransform;
		for (int i = 0; i < rectTransform.childCount; i++)
		{
			rectTransform.GetChild(i).gameObject.SetActive(value: false);
		}
	}

	internal void FAGHHFMMNLH()
	{
		AJFFIPEEMKH = new BAABIPIBICP(IGCMLFPNIFG, GKAOLENBPKD);
		GFToggle component = AJFFIPEEMKH.JCFPCFEECPN.GetComponent<GFToggle>();
		component.LIBEDOBEFKF();
		component.onValueChanged.AddListener(PFOEHPGCBIO);
		NHIBLOGKJME();
		FCNJOPJOIBN();
		LPGHBBNLIFA();
	}

	protected void LFMAAIOMGML(GameObject DCAJJALHFBJ, DOJMNCEFIOO FHMAHPLLGCK, int IMBDBDFDNLH, bool KKAIIHANIMI = false)
	{
		string text = "+";
		DCAJJALHFBJ.transform.Find("GrpContent/GrpList/Text_Name").GetComponent<Text>().text = FHMAHPLLGCK.JNBNDPLPCHO.EFBNCCHMFCE;
		float num = IMBDBDFDNLH;
		if (FHMAHPLLGCK.PEHPKKFOKGN == 2)
		{
			num = (float)IMBDBDFDNLH / 10f;
			num = Mathf.Floor(num * 10f + 0.5f) / 10f;
			text += $"{num}%";
		}
		else
		{
			text += $"{num}";
		}
		DCAJJALHFBJ.transform.Find("GrpContent/Text_Num").GetComponent<Text>().text = text;
		DCAJJALHFBJ.transform.Find("GrpContent/Trans_GrpBg").gameObject.SetActive(KKAIIHANIMI);
	}

	public virtual void PMBOCADMLKI(HEMOFEBKPBA AOEAIOEHIAF)
	{
	}

	[CompilerGenerated]
	private void ODGEFDBEHJB()
	{
		IJADFGKJAPF.NBEIDALGGAH();
	}
}

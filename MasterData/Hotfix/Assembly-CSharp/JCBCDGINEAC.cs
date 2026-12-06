using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using StaticTable;
using UnityEngine;
using UnityEngine.UI;

public class JCBCDGINEAC
{
	[CompilerGenerated]
	private sealed class KIFIHJANLKO
	{
		public Action onCloseClick;

		internal unsafe void ODGBONGNEPH()
		{
			//IL_0004: Invalid comparison between Unknown and Obj
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			object obj = Unsafe.Read<object>((void*)(nint)/*Error near IL_0002: ldarg 3 (out-of-bounds)*/);
			if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0006: Stack underflow*/) < Unsafe.As<object, UIntPtr>(ref obj))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_0006: ldloca 26 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000a: stloc 89 (out-of-bounds)*/;
			if (checked((ulong)/*Error near IL_000d: Stack underflow*/) == 0L)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0010: Read out of bounds.*/;
		}

		public KIFIHJANLKO()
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

		internal unsafe void HIDOMDLNNOB()
		{
			//IL_0004: Invalid comparison between Unknown and Obj
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			object obj = Unsafe.Read<object>((void*)(nint)/*Error near IL_0002: ldarg 3 (out-of-bounds)*/);
			if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0006: Stack underflow*/) < Unsafe.As<object, UIntPtr>(ref obj))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_0006: ldloca 26 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000a: stloc 89 (out-of-bounds)*/;
			if (checked((ulong)/*Error near IL_000d: Stack underflow*/) == 0L)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0010: Read out of bounds.*/;
		}
	}

	[CompilerGenerated]
	private sealed class MINDMNMCINJ
	{
		public string curServerName;

		public MINDMNMCINJ()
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

		internal int FPDOGNIHGDA(EOMAKNMEBOP a, EOMAKNMEBOP b)
		{
			if (a.AMJCPLDLNEK == curServerName)
			{
				return -1;
			}
			if (b.AMJCPLDLNEK == curServerName)
			{
				return 1;
			}
			if (a.DGHHDPMHDAG > b.DGHHDPMHDAG)
			{
				return 1;
			}
			return -1;
		}
	}

	private GameObject AAFLPOEJELP;

	private Transform KLPGFNDEGJJ;

	private Text GOLAOIABNFD;

	private Button OCPCNKCCLEC;

	private Animator ANJDCPMPNAG;

	private int OOLPAAIEAAJ = 1;

	private Action<string> AHPKAIJJBPA;

	private AJKNCHEJGEA LJEFNMPCFPK;

	private GameObject MOKDLLHHFKG;

	private List<OMOPBABPCDD> AIDMGCFBDBN;

	private string FEKFKJLLOKJ;

	private string DNAHODEKMDI;

	private ServerSelectDialog_Gamepad EDDGHMEEFIJ;

	private List<EOMAKNMEBOP> JBLAHNPAJGI(Dictionary<string, string> LADKDAHJBPC, string MMEADFJGBDG)
	{
		MINDMNMCINJ CS_0024_003C_003E8__locals3 = new MINDMNMCINJ();
		CS_0024_003C_003E8__locals3.curServerName = MMEADFJGBDG;
		List<EOMAKNMEBOP> list = new List<EOMAKNMEBOP>();
		foreach (KeyValuePair<string, uint> item in new Dictionary<string, uint>
		{
			{ "intl", 141u },
			{ "jp", 142u },
			{ "kr", 143u },
			{ "tw", 144u }
		})
		{
			if (LADKDAHJBPC.ContainsKey(item.Key))
			{
				list.Add(new EOMAKNMEBOP
				{
					AMJCPLDLNEK = item.Key,
					LCIPOEFOFLB = LanguageDataManager.Instance.GetLanguageStringContent(item.Value),
					DGHHDPMHDAG = item.Value
				});
			}
		}
		list.Sort((EOMAKNMEBOP a, EOMAKNMEBOP b) =>
		{
			if (a.AMJCPLDLNEK == CS_0024_003C_003E8__locals3.curServerName)
			{
				return -1;
			}
			if (b.AMJCPLDLNEK == CS_0024_003C_003E8__locals3.curServerName)
			{
				return 1;
			}
			return (a.DGHHDPMHDAG > b.DGHHDPMHDAG) ? 1 : (-1);
		});
		return list;
	}

	public void FMNPIBMJGPF()
	{
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			EDDGHMEEFIJ = KLPGFNDEGJJ.gameObject.GGIKAPJFCNL<ServerSelectDialog_Gamepad>();
			EDDGHMEEFIJ.COLDJCAAFOG();
		}
	}

	private void CNIIMJGFOHA(Dictionary<string, string> LADKDAHJBPC)
	{
		AIDMGCFBDBN = new List<OMOPBABPCDD>();
		foreach (EOMAKNMEBOP item in JBLAHNPAJGI(LADKDAHJBPC, DNAHODEKMDI))
		{
			OMOPBABPCDD oMOPBABPCDD = new OMOPBABPCDD(UnityEngine.Object.Instantiate(MOKDLLHHFKG, MOKDLLHHFKG.transform.parent));
			oMOPBABPCDD.GOBHEPIFNBN(KILMKADENDJ);
			oMOPBABPCDD.PKBKGFGNFBL(item, item.AMJCPLDLNEK == DNAHODEKMDI);
			AIDMGCFBDBN.Add(oMOPBABPCDD);
		}
		if (!string.IsNullOrEmpty(DNAHODEKMDI))
		{
			KILMKADENDJ(DNAHODEKMDI);
		}
	}

	private void GBNMEDNDDCO()
	{
		ANJDCPMPNAG.SetTrigger("ComDialog_FadeOut");
		if (LJEFNMPCFPK != null && !LJEFNMPCFPK.LLLONELJNAG)
		{
			LJEFNMPCFPK.OFCHJEBIIKP();
		}
		LJEFNMPCFPK = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.33f, (object DMLAAAJAFLL) =>
		{
			AHPKAIJJBPA?.Invoke(FEKFKJLLOKJ);
		});
	}

	public JCBCDGINEAC(GameObject BPNAMLNEDMJ)
	{
		AAFLPOEJELP = BPNAMLNEDMJ;
		KLPGFNDEGJJ = AAFLPOEJELP.transform;
	}

	public unsafe void BECGLGNGOJH(string FGEANDDHBBM, string LAFKKELAGDP, Dictionary<string, string> PFJEJOMNMEC, string ICMGDDOICCF, Action<string> CAEMJOJBBLP, Action JKOEAIJHCAN)
	{
		KIFIHJANLKO CS_0024_003C_003E8__locals1 = new KIFIHJANLKO();
		CS_0024_003C_003E8__locals1.onCloseClick = JKOEAIJHCAN;
		AHPKAIJJBPA = CAEMJOJBBLP;
		DNAHODEKMDI = ICMGDDOICCF;
		Button component = KLPGFNDEGJJ.transform.Find("Root/GrpBg/Btn_Close").GetComponent<Button>();
		component.onClick.RemoveAllListeners();
		component.onClick.AddListener(() =>
		{
			//IL_0004: Invalid comparison between Unknown and Obj
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			object obj = Unsafe.Read<object>((void*)(nint)/*Error near IL_0002: ldarg 3 (out-of-bounds)*/);
			if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0006: Stack underflow*/) < Unsafe.As<object, UIntPtr>(ref obj))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_0006: ldloca 26 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000a: stloc 89 (out-of-bounds)*/;
			if (checked((ulong)/*Error near IL_000d: Stack underflow*/) == 0L)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0010: Read out of bounds.*/;
		});
		Button component2 = KLPGFNDEGJJ.transform.Find("Root/GrpDialog/GrpTop/GrpClose/Btn_Close").GetComponent<Button>();
		component2.onClick.RemoveAllListeners();
		component2.onClick.AddListener(() =>
		{
			//IL_0004: Invalid comparison between Unknown and Obj
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			object obj = Unsafe.Read<object>((void*)(nint)/*Error near IL_0002: ldarg 3 (out-of-bounds)*/);
			if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0006: Stack underflow*/) < Unsafe.As<object, UIntPtr>(ref obj))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_0006: ldloca 26 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000a: stloc 89 (out-of-bounds)*/;
			if (checked((ulong)/*Error near IL_000d: Stack underflow*/) == 0L)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0010: Read out of bounds.*/;
		});
		GOLAOIABNFD = KLPGFNDEGJJ.transform.Find("Root/GrpDialog/GrpTop/GrpText/TitleText").GetComponent<Text>();
		GOLAOIABNFD.text = FGEANDDHBBM;
		MOKDLLHHFKG = KLPGFNDEGJJ.transform.Find("Root/GrpDialog/GrpCenter/Btn_ServerSel").gameObject;
		MOKDLLHHFKG.SetActive(value: false);
		OCPCNKCCLEC = KLPGFNDEGJJ.transform.Find("Root/GrpDialog/GrpAction/BtnConfirm/Btn_Confirm").GetComponent<Button>();
		OCPCNKCCLEC.onClick.AddListener(GBNMEDNDDCO);
		OCPCNKCCLEC.transform.Find("Root/GrpText/Text_Name").GetComponent<Text>().text = LAFKKELAGDP;
		ANJDCPMPNAG = KLPGFNDEGJJ.transform.Find("Root").GetComponent<Animator>();
		ANJDCPMPNAG.Rebind();
		if (LJEFNMPCFPK != null && !LJEFNMPCFPK.LLLONELJNAG)
		{
			LJEFNMPCFPK.OFCHJEBIIKP();
			LJEFNMPCFPK = null;
		}
		CNIIMJGFOHA(PFJEJOMNMEC);
	}

	[CompilerGenerated]
	private void HMOLAPCJKJF(object DMLAAAJAFLL)
	{
		AHPKAIJJBPA?.Invoke(FEKFKJLLOKJ);
	}

	private void KILMKADENDJ(string HNPJFBPMHPD)
	{
		foreach (OMOPBABPCDD item in AIDMGCFBDBN)
		{
			item.OCJHPGDFPFE(item.AMJCPLDLNEK == HNPJFBPMHPD);
		}
		FEKFKJLLOKJ = HNPJFBPMHPD;
		OCPCNKCCLEC.interactable = HNPJFBPMHPD != DNAHODEKMDI;
	}

	public void ENGADFKMDHK()
	{
		if (AAFLPOEJELP != null)
		{
			UnityEngine.Object.Destroy(AAFLPOEJELP);
		}
	}
}

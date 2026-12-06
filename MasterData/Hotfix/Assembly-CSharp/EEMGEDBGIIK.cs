using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;

public class EEMGEDBGIIK : CNHLOBBMOPE
{
	private struct FHADHCMOFHD
	{
		public float LECHOOBAHMN;

		public NAPPGFOPGNC NPOPEAJOONP;

		public void GGMBBFPLMHH()
		{
			NPOPEAJOONP = default;
			LECHOOBAHMN = 0f;
		}

		private void JIAIDDNNKNM(NAPPGFOPGNC JJHIEGJDPCP)
		{
			if (PDNHPBIGALJ(JJHIEGJDPCP) && JJHIEGJDPCP.ENOPGNALLNL != KeyCode.None && LECHOOBAHMN >= JJHIEGJDPCP.KEHNHNCDDKP)
			{
				LECHOOBAHMN = -1f;
				JJHIEGJDPCP.IDKNHFOILJL?.Invoke();
			}
		}

		public void Update(List<NAPPGFOPGNC> BPGGNMNCOGL)
		{
			if (AFFJPPPMDLD())
			{
				BPAADOMMMPP(NPOPEAJOONP);
				return;
			}
			int num = BPGGNMNCOGL.Count - 1;
			while (num >= 0 && num < BPGGNMNCOGL.Count)
			{
				NAPPGFOPGNC pIJDKKJKNKE = BPGGNMNCOGL.get_Item(num);
				BPAADOMMMPP(pIJDKKJKNKE);
				if (!AFFJPPPMDLD())
				{
					num--;
					continue;
				}
				break;
			}
		}

		public bool AFFJPPPMDLD()
		{
			return NPOPEAJOONP.ENOPGNALLNL != KeyCode.None;
		}

		private void BPAADOMMMPP(NAPPGFOPGNC PIJDKKJKNKE)
		{
			if (Input.GetKeyDown(PIJDKKJKNKE.ENOPGNALLNL))
			{
				if (PIJDKKJKNKE.ADJFHOJCFBL)
				{
					if (!CPCHHGOFGPK.NADKMOPHAHO())
					{
						ILBCHGPHLAP(PIJDKKJKNKE, NIENHFPCOEG: true);
					}
				}
				else
				{
					ILBCHGPHLAP(PIJDKKJKNKE);
				}
			}
			if (Input.GetKey(PIJDKKJKNKE.ENOPGNALLNL))
			{
				JIAIDDNNKNM(PIJDKKJKNKE);
			}
			if (!Input.GetKeyUp(PIJDKKJKNKE.ENOPGNALLNL) || !AFFJPPPMDLD() || NPOPEAJOONP.ENOPGNALLNL != PIJDKKJKNKE.ENOPGNALLNL)
			{
				return;
			}
			if (PIJDKKJKNKE.ADJFHOJCFBL)
			{
				if (!CPCHHGOFGPK.NADKMOPHAHO())
				{
					GFJOFAGGKLH(PIJDKKJKNKE, NIENHFPCOEG: true);
				}
			}
			else
			{
				GFJOFAGGKLH(PIJDKKJKNKE);
			}
		}

		public void AMNHOFGOKHI(float PHLIBECGKMO)
		{
			if (AFFJPPPMDLD())
			{
				LECHOOBAHMN += PHLIBECGKMO;
			}
		}

		private void ILBCHGPHLAP(NAPPGFOPGNC JJHIEGJDPCP, bool NIENHFPCOEG = false)
		{
			if (PDNHPBIGALJ(JJHIEGJDPCP) && JJHIEGJDPCP.ENOPGNALLNL != KeyCode.None)
			{
				if (JJHIEGJDPCP.KEHNHNCDDKP > 0f)
				{
					LECHOOBAHMN = 0f;
				}
				NPOPEAJOONP = JJHIEGJDPCP;
				JJHIEGJDPCP.KBDOBBKFELI?.Invoke();
				if (NIENHFPCOEG && JJHIEGJDPCP.KBDOBBKFELI != null)
				{
					CPCHHGOFGPK.HLOBHDPCLOL();
				}
			}
		}

		private void GFJOFAGGKLH(NAPPGFOPGNC JJHIEGJDPCP, bool NIENHFPCOEG = false)
		{
			if (PDNHPBIGALJ(JJHIEGJDPCP) && JJHIEGJDPCP.ENOPGNALLNL != KeyCode.None)
			{
				JJHIEGJDPCP.JJKNCOLEFOO?.Invoke();
				GGMBBFPLMHH();
				if (NIENHFPCOEG && JJHIEGJDPCP.JJKNCOLEFOO != null)
				{
					CPCHHGOFGPK.HLOBHDPCLOL();
				}
			}
		}

		private bool PDNHPBIGALJ(NAPPGFOPGNC JJHIEGJDPCP)
		{
			IEFEMBDAAII iEFEMBDAAII = DMAIBPDOCDD.LCCKJLDEKND;
			if (iEFEMBDAAII != null && iEFEMBDAAII.NKGAJNAHHDA(JJHIEGJDPCP.ENOPGNALLNL))
			{
				LoggerHelper.Info($"[KeyFilter] blocked ui shortcut KeyCode: {JJHIEGJDPCP.ENOPGNALLNL}");
				return false;
			}
			if (Singleton<POIKMNKBCAF>.Instance.LMJOHLCNKHD)
			{
				if (JJHIEGJDPCP.ENOPGNALLNL != KeyCode.Escape)
				{
					LoggerHelper.Info("[Tutorial] 引导中不可触发非Esc的快捷键!   KeyCode: " + JJHIEGJDPCP.ENOPGNALLNL);
					return false;
				}
				if (!Singleton<KOOODOBOGBA>.Instance.HGDDMEFBAHK())
				{
					return false;
				}
				if (!Singleton<POIKMNKBCAF>.Instance.HGDDMEFBAHK())
				{
					return false;
				}
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class AKAPPJBMFKB
	{
		public bool checkActive;

		public Button btn;

		public AKAPPJBMFKB()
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

		internal void CACNGIMOAIE()
		{
			if (checkActive)
			{
				if (btn.gameObject.activeInHierarchy)
				{
					btn.onClick.Invoke();
				}
			}
			else
			{
				btn.onClick.Invoke();
			}
		}
	}

	[CompilerGenerated]
	private sealed class JCPMNDONKAJ
	{
		public KeyCode code;

		public JCPMNDONKAJ()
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

		internal bool FKABAKJNMHO(NAPPGFOPGNC s)
		{
			return s.ENOPGNALLNL == code;
		}
	}

	[CompilerGenerated]
	private int COKAHMAABOO__BackingField;

	private List<NAPPGFOPGNC> CCJIIPMCNAB = new List<NAPPGFOPGNC>();

	private FHADHCMOFHD OHANMLBCAAN;

	public int EGNHEEFDOMH
	{
		[CompilerGenerated]
		get
		{
			return COKAHMAABOO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			COKAHMAABOO__BackingField = value;
		}
	}

	public void FKBEHNIDJED()
	{
		BMEMGGNDHLN();
	}

	private void HHAFAMAFPFN(KeyCode CLPIBAHMDDP, out int JFDBEBMJNEE, out NAPPGFOPGNC DMLAAAJAFLL)
	{
		JCPMNDONKAJ CS_0024_003C_003E8__locals2 = new JCPMNDONKAJ();
		CS_0024_003C_003E8__locals2.code = CLPIBAHMDDP;
		DMLAAAJAFLL = default;
		JFDBEBMJNEE = -1;
		JFDBEBMJNEE = CCJIIPMCNAB.FindIndex(0, CCJIIPMCNAB.Count, (NAPPGFOPGNC s) => s.ENOPGNALLNL == CS_0024_003C_003E8__locals2.code);
		if (JFDBEBMJNEE != -1)
		{
			DMLAAAJAFLL = CCJIIPMCNAB.get_Item(JFDBEBMJNEE);
		}
	}

	public void NIGLKEKJMIO()
	{
		OHANMLBCAAN.GGMBBFPLMHH();
	}

	public void BIKFKNAMNIA(int ONMOPBIIKHF)
	{
		EGNHEEFDOMH = ONMOPBIIKHF;
	}

	public void IBHPHNEKABB()
	{
		DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableDebugInput);
		if (CCJIIPMCNAB.Count > 0)
		{
			if (OHANMLBCAAN.AFFJPPPMDLD())
			{
				OHANMLBCAAN.AMNHOFGOKHI(Time.deltaTime);
			}
			OHANMLBCAAN.Update(CCJIIPMCNAB);
		}
	}

	public void HBOFFMCBFLO(KeyCode ENOPGNALLNL)
	{
		HHAFAMAFPFN(ENOPGNALLNL, out var JFDBEBMJNEE, out var DMLAAAJAFLL);
		if (JFDBEBMJNEE != -1)
		{
			CCJIIPMCNAB.Remove(DMLAAAJAFLL);
		}
		DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableDebugInput);
	}

	public void CPABNECANMF(KeyCode ENOPGNALLNL, Action KKPMHNNMCEE, Action IDKNHFOILJL = null, Action KBDOBBKFELI = null, float KEHNHNCDDKP = 0f, bool ADJFHOJCFBL = false)
	{
		HHAFAMAFPFN(ENOPGNALLNL, out var JFDBEBMJNEE, out var DMLAAAJAFLL);
		if (JFDBEBMJNEE != -1)
		{
			DMLAAAJAFLL.JJKNCOLEFOO = KKPMHNNMCEE;
			DMLAAAJAFLL.IDKNHFOILJL = IDKNHFOILJL;
			DMLAAAJAFLL.KBDOBBKFELI = KBDOBBKFELI;
			DMLAAAJAFLL.KEHNHNCDDKP = KEHNHNCDDKP;
			CCJIIPMCNAB.set_Item(JFDBEBMJNEE, DMLAAAJAFLL);
		}
		else
		{
			DMLAAAJAFLL = new NAPPGFOPGNC(ENOPGNALLNL, KKPMHNNMCEE, IDKNHFOILJL, KBDOBBKFELI, KEHNHNCDDKP, null, ADJFHOJCFBL);
			CCJIIPMCNAB.Add(DMLAAAJAFLL);
		}
		DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableDebugInput);
	}

	public void BMEMGGNDHLN()
	{
		foreach (NAPPGFOPGNC item in CCJIIPMCNAB)
		{
			item.FKBEHNIDJED();
		}
		CCJIIPMCNAB.Clear();
		DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableDebugInput);
	}

	public void FIEKLPCOAKP(KeyCode ENOPGNALLNL, Button ILBHDFODPJI, bool JAHJKNABLFO = false, bool ADJFHOJCFBL = false)
	{
		AKAPPJBMFKB CS_0024_003C_003E8__locals7 = new AKAPPJBMFKB();
		CS_0024_003C_003E8__locals7.checkActive = JAHJKNABLFO;
		CS_0024_003C_003E8__locals7.btn = ILBHDFODPJI;
		if (!(CS_0024_003C_003E8__locals7.btn != null))
		{
			return;
		}
		CPABNECANMF(ENOPGNALLNL, () =>
		{
			if (CS_0024_003C_003E8__locals7.checkActive)
			{
				if (CS_0024_003C_003E8__locals7.btn.gameObject.activeInHierarchy)
				{
					CS_0024_003C_003E8__locals7.btn.onClick.Invoke();
				}
			}
			else
			{
				CS_0024_003C_003E8__locals7.btn.onClick.Invoke();
			}
		}, null, null, 0f, ADJFHOJCFBL);
	}
}

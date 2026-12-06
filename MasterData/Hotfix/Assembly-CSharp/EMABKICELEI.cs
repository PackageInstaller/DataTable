using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EMABKICELEI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class NDIJMIDNGOO
	{
		public FPBCEDOHOLD NEJFFKHNOIK;

		public Action IPHEPNCMOJK;

		public Action<uint> CLCGHAHIJOM;

		public NDIJMIDNGOO()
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
	private sealed class AAONNOCDHCP
	{
		public uint id;

		public EMABKICELEI _003C_003E4__this;

		public AAONNOCDHCP()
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

		internal void OJKOHHCGNHH()
		{
			if (_003C_003E4__this.OEDLBAHOGDB)
			{
				return;
			}
			_003C_003E4__this.OEDLBAHOGDB = true;
			_003C_003E4__this.HLDCAFKGLFJ?.HEFNMPNECFI(id);
			if (_003C_003E4__this.IAMOGPPCFEM != null)
			{
				Singleton<IKLGPGLPCHM>.Instance.EHCPJCDCFLI(_003C_003E4__this.HLDCAFKGLFJ, () =>
				{
					_003C_003E4__this.OBBAHOMKLNP();
					_003C_003E4__this.IAMOGPPCFEM();
				});
			}
			else if (_003C_003E4__this.PJGACIOCEDI != null)
			{
				_003C_003E4__this.OBBAHOMKLNP();
				_003C_003E4__this.PJGACIOCEDI(id);
			}
			else
			{
				_003C_003E4__this.OBBAHOMKLNP();
			}
		}
	}

	private FPBCEDOHOLD HLDCAFKGLFJ;

	private Action IAMOGPPCFEM;

	private Action<uint> PJGACIOCEDI;

	private bool OEDLBAHOGDB;

	private List<ODJEHCFMDEM> GMGKMAPDBMD = new List<ODJEHCFMDEM>();

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton ACIGMDEHIGH;

	private GFButton CDMHCAJBMCM;

	private ScrollListChild KAJIADBBMCL;

	public EMABKICELEI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NDIJMIDNGOO nDIJMIDNGOO = (NDIJMIDNGOO)BLBAOLKJKLI.CEGOMBCLFEM;
		HLDCAFKGLFJ = nDIJMIDNGOO.NEJFFKHNOIK;
		IAMOGPPCFEM = nDIJMIDNGOO.IPHEPNCMOJK;
		PJGACIOCEDI = nDIJMIDNGOO.CLCGHAHIJOM;
	}

	[CompilerGenerated]
	private void HHPBIGOAHIN()
	{
		OBBAHOMKLNP();
		IAMOGPPCFEM();
	}

	private void PPFJLPBPNIJ()
	{
		ButtonEventTriggerListener.GMBACJEEACH(ACIGMDEHIGH).onClick = (GameObject PJIBLJBPEAO) =>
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
		ButtonEventTriggerListener.GMBACJEEACH(CDMHCAJBMCM).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xED*/;
		};
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ACIGMDEHIGH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Quit");
		CDMHCAJBMCM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Info");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
	}

	[CompilerGenerated]
	private void INHEKOHECHJ(GameObject PJIBLJBPEAO)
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (ODJEHCFMDEM item in GMGKMAPDBMD)
		{
			item.MHEEICBDOEE();
		}
		GMGKMAPDBMD.Clear();
	}

	private void IEHMBOJDDEJ()
	{
		List<uint> list = Singleton<IKLGPGLPCHM>.Instance.ABEHPMLHEGP().ToList();
		list.Sort();
		foreach (uint item in list)
		{
			AAONNOCDHCP CS_0024_003C_003E8__locals15 = new AAONNOCDHCP();
			CS_0024_003C_003E8__locals15._003C_003E4__this = this;
			CS_0024_003C_003E8__locals15.id = item;
			ODJEHCFMDEM oDJEHCFMDEM = new ODJEHCFMDEM(KAJIADBBMCL.GHHMGPGKEBD());
			oDJEHCFMDEM.PKBKGFGNFBL(item, () =>
			{
				if (!CS_0024_003C_003E8__locals15._003C_003E4__this.OEDLBAHOGDB)
				{
					CS_0024_003C_003E8__locals15._003C_003E4__this.OEDLBAHOGDB = true;
					CS_0024_003C_003E8__locals15._003C_003E4__this.HLDCAFKGLFJ?.HEFNMPNECFI(CS_0024_003C_003E8__locals15.id);
					if (CS_0024_003C_003E8__locals15._003C_003E4__this.IAMOGPPCFEM != null)
					{
						Singleton<IKLGPGLPCHM>.Instance.EHCPJCDCFLI(CS_0024_003C_003E8__locals15._003C_003E4__this.HLDCAFKGLFJ, () =>
						{
							CS_0024_003C_003E8__locals15._003C_003E4__this.OBBAHOMKLNP();
							CS_0024_003C_003E8__locals15._003C_003E4__this.IAMOGPPCFEM();
						});
					}
					else if (CS_0024_003C_003E8__locals15._003C_003E4__this.PJGACIOCEDI != null)
					{
						CS_0024_003C_003E8__locals15._003C_003E4__this.OBBAHOMKLNP();
						CS_0024_003C_003E8__locals15._003C_003E4__this.PJGACIOCEDI(CS_0024_003C_003E8__locals15.id);
					}
					else
					{
						CS_0024_003C_003E8__locals15._003C_003E4__this.OBBAHOMKLNP();
					}
				}
			});
			GMGKMAPDBMD.Add(oDJEHCFMDEM);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PPFJLPBPNIJ();
		IEHMBOJDDEJ();
	}
}

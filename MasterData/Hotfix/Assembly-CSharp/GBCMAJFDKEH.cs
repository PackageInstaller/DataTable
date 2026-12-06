using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;

public class GBCMAJFDKEH : Singleton<GBCMAJFDKEH>
{
	public enum HFDGGICDOLE
	{
		All,
		Equip,
		Resource,
		Cure
	}

	public class DOMPOBKPHAB
	{
		private CCPFEBAFIBB GOBOOBOKCPH;

		private uint PJKJJMPGAJL;

		private uint NKECONKLHPB;

		private int PAPJDGEPNMB;

		[CompilerGenerated]
		private readonly OIJFLKHENML LELKDKHLAIB__BackingField;

		[CompilerGenerated]
		private readonly NIGPOKPMGMC HLAJLHADPCM__BackingField;

		[CompilerGenerated]
		private readonly GPJHOIEDJGH LIFECIBAAHK__BackingField;

		[CompilerGenerated]
		private readonly uint FELDGIHGGHC__BackingField;

		[CompilerGenerated]
		private readonly bool CCMDNJCIGMI__BackingField;

		public uint NPDJFIGJMEE;

		public uint OAFEHLHNOHJ;

		public int COACHGFPJNP;

		public OIJFLKHENML HLBEMDFFEFE
		{
			[CompilerGenerated]
			get
			{
				return LELKDKHLAIB__BackingField;
			}
		}

		public NIGPOKPMGMC AMNEKENGEIN
		{
			[CompilerGenerated]
			get
			{
				return HLAJLHADPCM__BackingField;
			}
		}

		public GPJHOIEDJGH CHPBKLENNJO
		{
			[CompilerGenerated]
			get
			{
				return LIFECIBAAHK__BackingField;
			}
		}

		public uint ANDAHPMGBCP
		{
			[CompilerGenerated]
			get
			{
				return FELDGIHGGHC__BackingField;
			}
		}

		public uint GGONHDOHDDG => GOBOOBOKCPH.MGELNDAFOJK.BPFKEFLPGAN;

		public KLKAEDIJJHO.ODKOAFFGHMC.OFIHFDJMFGE LAFACBHMNLE
		{
			get
			{
				if (AJEOHJEAIAB)
				{
					return GOBOOBOKCPH.MGELNDAFOJK.LAFACBHMNLE;
				}
				return null;
			}
		}

		public List<KLKAEDIJJHO.ODKOAFFGHMC.OFIHFDJMFGE> EOKPMGMDBOD
		{
			get
			{
				if (AJEOHJEAIAB)
				{
					return GOBOOBOKCPH.MGELNDAFOJK.EOKPMGMDBOD.ToList();
				}
				return null;
			}
		}

		public CCPFEBAFIBB CPMECBGEJEJ => GOBOOBOKCPH;

		public bool CLBPKIMNDPB
		{
			get
			{
				if (GOBOOBOKCPH != null || PJKJJMPGAJL != 0)
				{
					return Singleton<GBCMAJFDKEH>.Instance.KIKPMGLJLJB.IndexOf(this) > -1;
				}
				return PAPJDGEPNMB == 0;
			}
		}

		public bool HCNMIFACBGL
		{
			get
			{
				if (GOBOOBOKCPH != null || PJKJJMPGAJL != 0)
				{
					return Singleton<GBCMAJFDKEH>.Instance.GNNPIKNMENH.IndexOf(this) > -1;
				}
				return PAPJDGEPNMB == 1;
			}
		}

		public bool ACICCCDGLIF
		{
			get
			{
				if (GOBOOBOKCPH == null)
				{
					return PJKJJMPGAJL == 0;
				}
				return false;
			}
		}

		public bool AJEOHJEAIAB
		{
			get
			{
				if (GOBOOBOKCPH != null)
				{
					return GOBOOBOKCPH.MGELNDAFOJK != null;
				}
				return false;
			}
		}

		public bool HIFDEGCNGPI
		{
			get
			{
				if (GOBOOBOKCPH != null)
				{
					return GOBOOBOKCPH.ODCFGINCCNG != null;
				}
				return false;
			}
		}

		public bool PJMGEALAMOG
		{
			get
			{
				if (GOBOOBOKCPH == null)
				{
					return PJKJJMPGAJL != 0;
				}
				return false;
			}
		}

		public bool NBLNDODHLNF
		{
			get
			{
				if (AJEOHJEAIAB)
				{
					return Singleton<GBCMAJFDKEH>.Instance.HCDIGCKHAGA.Values.Contains(this);
				}
				return false;
			}
		}

		public bool AEKKIFDNCHB
		{
			[CompilerGenerated]
			get
			{
				return CCMDNJCIGMI__BackingField;
			}
		}

		public uint HFECNFHCGGM => PJKJJMPGAJL;

		public uint LOIEMIPEFPI
		{
			get
			{
				return NKECONKLHPB;
			}
			set
			{
				NKECONKLHPB = value;
			}
		}

		public ulong BJHIGAPDGBP
		{
			get
			{
				if (AJEOHJEAIAB)
				{
					return GOBOOBOKCPH.MGELNDAFOJK.BJHIGAPDGBP;
				}
				if (HIFDEGCNGPI)
				{
					return GOBOOBOKCPH.ODCFGINCCNG.BJHIGAPDGBP;
				}
				return 0uL;
			}
		}

		public int KPHMIKPDGJC => PAPJDGEPNMB;

		public DOMPOBKPHAB(CCPFEBAFIBB DKCCIKDMMLJ)
		{
			GOBOOBOKCPH = DKCCIKDMMLJ;
			if (DKCCIKDMMLJ.MGELNDAFOJK != null)
			{
				LELKDKHLAIB__BackingField = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(DKCCIKDMMLJ.MGELNDAFOJK.MCGAGLHLLPG);
				HLAJLHADPCM__BackingField = LKPKEOCIFAI.BNJOFEGFNMH.GetDataById(DKCCIKDMMLJ.MGELNDAFOJK.MCGAGLHLLPG);
				PJKJJMPGAJL = DKCCIKDMMLJ.MGELNDAFOJK.MCGAGLHLLPG;
				FELDGIHGGHC__BackingField = DKCCIKDMMLJ.MGELNDAFOJK.DCMHLPFKDCA;
			}
			else if (DKCCIKDMMLJ.ODCFGINCCNG != null)
			{
				LELKDKHLAIB__BackingField = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(DKCCIKDMMLJ.ODCFGINCCNG.MCGAGLHLLPG);
				HLAJLHADPCM__BackingField = LKPKEOCIFAI.BNJOFEGFNMH.GetDataById(DKCCIKDMMLJ.ODCFGINCCNG.MCGAGLHLLPG);
				PJKJJMPGAJL = DKCCIKDMMLJ.ODCFGINCCNG.MCGAGLHLLPG;
			}
			LOIEMIPEFPI = 1u;
		}

		public DOMPOBKPHAB(uint KOKKEMABOMA, uint CCFNJIAIHMB)
		{
			PJKJJMPGAJL = KOKKEMABOMA;
			NKECONKLHPB = CCFNJIAIHMB;
			LELKDKHLAIB__BackingField = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
			LIFECIBAAHK__BackingField = LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(HLBEMDFFEFE.NLCEOGLCJCH);
		}

		public DOMPOBKPHAB(int PAPJDGEPNMB, bool INKLLJLDMCA = false)
		{
			this.PAPJDGEPNMB = PAPJDGEPNMB;
			CCMDNJCIGMI__BackingField = INKLLJLDMCA;
		}
	}

	public class KEIEKPGDODP
	{
		public int CLJAGNNBCDP;

		public BBIPLPPPFFN OIAPNLFMIFI;

		public KEIEKPGDODP()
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
	private sealed class JGLEMJGJPDC
	{
		public CBODFOLEIPG cmd;

		public GBCMAJFDKEH _003C_003E4__this;

		public int step;

		internal DOMPOBKPHAB GAEILAEHDHA(CCPFEBAFIBB v)
		{
			DOMPOBKPHAB dOMPOBKPHAB = new DOMPOBKPHAB(v);
			if (dOMPOBKPHAB.AJEOHJEAIAB && cmd.GJOCDJLDMNJ.Contains(dOMPOBKPHAB.CPMECBGEJEJ.MGELNDAFOJK.BJHIGAPDGBP))
			{
				_003C_003E4__this.HCDIGCKHAGA.set_Item(dOMPOBKPHAB.AMNEKENGEIN.NFFKJPBFJEF, dOMPOBKPHAB);
			}
			return dOMPOBKPHAB;
		}

		internal IEnumerable<KEIEKPGDODP> INDGKPACOOH(string d)
		{
			KEIEKPGDODP kEIEKPGDODP = new KEIEKPGDODP();
			string[] array = d.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
			kEIEKPGDODP.OIAPNLFMIFI = new BBIPLPPPFFN
			{
				CICBJAGANKJ = uint.Parse(array[0]),
				KPLBBCMGMKJ = int.Parse(array[1])
			};
			kEIEKPGDODP.CLJAGNNBCDP = step++;
			return Enumerable.Repeat(kEIEKPGDODP, int.Parse(array[2]));
		}

		public JGLEMJGJPDC()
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
	private sealed class CPANIECFOCI
	{
		public JJEHJCCKDGE cmd;

		internal bool LFIDMOEOKEE(DOMPOBKPHAB v)
		{
			return v.HFECNFHCGGM == cmd.BJHIGAPDGBP;
		}

		public CPANIECFOCI()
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
	private sealed class CHJPILNONGB
	{
		public DOMPOBKPHAB temp;

		internal bool CIHKHHOABGI(DOMPOBKPHAB d)
		{
			return d.HLBEMDFFEFE.IHCHOJFOAAJ == temp.HLBEMDFFEFE.IHCHOJFOAAJ;
		}

		internal bool DLKLJJMLIAB(KeyValuePair<uint, DOMPOBKPHAB> d)
		{
			return d.Value == temp;
		}

		public CHJPILNONGB()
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
	private sealed class IAPLGMJCLEO
	{
		public uint pile;

		public CHJPILNONGB CS_0024_003C_003E8__locals1;

		internal bool AKPJJEIIHNH(DOMPOBKPHAB d)
		{
			if (d.HLBEMDFFEFE.IHCHOJFOAAJ == CS_0024_003C_003E8__locals1.temp.HLBEMDFFEFE.IHCHOJFOAAJ)
			{
				return d.LOIEMIPEFPI < pile;
			}
			return false;
		}

		public IAPLGMJCLEO()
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
	private sealed class GDJIFDAIDBF
	{
		public DOMPOBKPHAB data;

		internal bool KMDLOBABIEB(DOMPOBKPHAB d)
		{
			return d.HLBEMDFFEFE.IHCHOJFOAAJ == data.HLBEMDFFEFE.IHCHOJFOAAJ;
		}

		public GDJIFDAIDBF()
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
	private sealed class DJPOIDOKHFC
	{
		public DHIAMOMOGMN cmd;

		public GBCMAJFDKEH _003C_003E4__this;

		internal DOMPOBKPHAB JMBDLDEDFLA(CCPFEBAFIBB v)
		{
			DOMPOBKPHAB dOMPOBKPHAB = new DOMPOBKPHAB(v);
			if (dOMPOBKPHAB.AJEOHJEAIAB && cmd.GJOCDJLDMNJ.Contains(dOMPOBKPHAB.CPMECBGEJEJ.MGELNDAFOJK.BJHIGAPDGBP))
			{
				_003C_003E4__this.HCDIGCKHAGA.set_Item(dOMPOBKPHAB.AMNEKENGEIN.NFFKJPBFJEF, dOMPOBKPHAB);
			}
			return dOMPOBKPHAB;
		}

		public DJPOIDOKHFC()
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
	private sealed class CAICIDLLDGH
	{
		public DOMPOBKPHAB data;

		internal bool EDNDPNINHEN(DOMPOBKPHAB d)
		{
			return d.HLBEMDFFEFE.IHCHOJFOAAJ == data.HLBEMDFFEFE.IHCHOJFOAAJ;
		}

		public CAICIDLLDGH()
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
	private sealed class NGOMAEHJHCA
	{
		public int pos;

		internal bool KEPHHOGJLCL(DOMPOBKPHAB b)
		{
			if (pos <= 0)
			{
				return b.AJEOHJEAIAB;
			}
			if (b.AJEOHJEAIAB)
			{
				return b.AMNEKENGEIN.NFFKJPBFJEF == pos;
			}
			return false;
		}

		public NGOMAEHJHCA()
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
	private sealed class KGFDIGFFLPP
	{
		public LGKMAACCKOO itemType;

		internal bool PEFAFECEAHF(DOMPOBKPHAB b)
		{
			if (b.PJMGEALAMOG)
			{
				return b.HLBEMDFFEFE.PAPJDGEPNMB == (int)itemType;
			}
			return false;
		}

		public KGFDIGFFLPP()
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
	private sealed class PAODLOOKPFN
	{
		public uint pos;

		internal bool DOJJDJFNMPL(DOMPOBKPHAB b)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)checked(/*Error near IL_0004: Stack underflow*/ + (nint)/*Error near IL_0003: Stack underflow*/) == 0)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_000a: Stack underflow*/- /*Error near IL_000a: Stack underflow*/;
			/*Error near IL_000a: Unknown opcode: 0xE1*/;
		}

		public PAODLOOKPFN()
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

		internal bool CJBKDDGPNPB(DOMPOBKPHAB b)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)checked(/*Error near IL_0004: Stack underflow*/ + (nint)/*Error near IL_0003: Stack underflow*/) == 0)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_000a: Stack underflow*/- /*Error near IL_000a: Stack underflow*/;
			/*Error near IL_000a: Unknown opcode: 0xE1*/;
		}
	}

	[CompilerGenerated]
	private sealed class IFDINBNEEJP
	{
		public int pos;

		public IFDINBNEEJP()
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

		internal bool ADMOHDGFBBE(DOMPOBKPHAB r)
		{
			if (pos <= 0)
			{
				return r.AJEOHJEAIAB;
			}
			if (r.AJEOHJEAIAB)
			{
				return r.AMNEKENGEIN.NFFKJPBFJEF == pos;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class PIMLGAIJBLM
	{
		public LGKMAACCKOO itemType;

		internal bool FFAJCANGAPK(DOMPOBKPHAB r)
		{
			if (r.PJMGEALAMOG)
			{
				return r.HLBEMDFFEFE.PAPJDGEPNMB == (int)itemType;
			}
			return false;
		}

		public PIMLGAIJBLM()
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
	private sealed class DKMENLIEPKJ
	{
		public IGrouping<uint, DOMPOBKPHAB> item;

		internal bool AEAGDBEBKGO(IGrouping<uint, DOMPOBKPHAB> d)
		{
			return d.Key == item.Key;
		}

		public DKMENLIEPKJ()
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
	private sealed class OOFJCBCEHPA
	{
		public uint i;

		public OOFJCBCEHPA()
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

		internal bool AHFKIAECFDH(DOMPOBKPHAB d)
		{
			return d.AMNEKENGEIN.NFFKJPBFJEF == i;
		}
	}

	private static readonly int MPMLECFABOP = 4;

	private List<DOMPOBKPHAB> KIKPMGLJLJB;

	private List<DOMPOBKPHAB> GNNPIKNMENH;

	private int DCAKJADONGH;

	private int FJJPFPDAJOO;

	private uint NNILKLKCEMM;

	private StcTableDataMap<JLHNFDBDOIP> JMECMNFENGL;

	private List<DOMPOBKPHAB> KONDICEHCIE;

	private List<DOMPOBKPHAB> HBCMNBBLCGA;

	private Dictionary<uint, DOMPOBKPHAB> MLBOBHOHGKC;

	private Dictionary<uint, DOMPOBKPHAB> HCDIGCKHAGA;

	private RepeatedField<string> AKJFLNJEBCF;

	private List<KEIEKPGDODP> LBBBOAMAMJJ;

	private FOPAPPOIDCO LFEJAICLDNI;

	private List<DOMPOBKPHAB> JNPHBENNKJP;

	[CompilerGenerated]
	private int JMBPBNOCGID__BackingField;

	public uint DNOKAONNHLI => NNILKLKCEMM;

	public List<BBIPLPPPFFN> LAADBKDJJCL => (from d in (from item in LBBBOAMAMJJ.Skip((int)NNILKLKCEMM)
			group item by item.CLJAGNNBCDP).First()
		select d.OIAPNLFMIFI).ToList();

	public List<DOMPOBKPHAB> EIJPBAKNAEF => JNPHBENNKJP;

	public int GFPEBAKHJKO => DCAKJADONGH + (int)NNILKLKCEMM;

	public int OEICKGKLNOA
	{
		[CompilerGenerated]
		get
		{
			return JMBPBNOCGID__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JMBPBNOCGID__BackingField = value;
		}
	}

	public int CCOOJOBDKEN
	{
		get
		{
			int num = 0;
			foreach (DOMPOBKPHAB value in HCDIGCKHAGA.Values)
			{
				if (value.CPMECBGEJEJ.MGELNDAFOJK.LAFACBHMNLE.BJHIGAPDGBP == 11111)
				{
					num += value.CPMECBGEJEJ.MGELNDAFOJK.LAFACBHMNLE.DNKINNAGKKE;
				}
				foreach (KLKAEDIJJHO.ODKOAFFGHMC.OFIHFDJMFGE item in value.CPMECBGEJEJ.MGELNDAFOJK.EOKPMGMDBOD)
				{
					if (item.BJHIGAPDGBP == 11111)
					{
						num += item.DNKINNAGKKE;
					}
				}
			}
			return FJJPFPDAJOO + num;
		}
	}

	public int GDNNJNLFKKG => KIKPMGLJLJB.Count;

	public Dictionary<uint, DOMPOBKPHAB> BJJCNJCPLAL => HCDIGCKHAGA;

	public bool FHIFBFEIBEK(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IGrouping<uint, DOMPOBKPHAB> grouping = (from d in KIKPMGLJLJB.Concat(GNNPIKNMENH)
			where d.AJEOHJEAIAB
			orderby d.CPMECBGEJEJ.MGELNDAFOJK.BJHIGAPDGBP descending
			group d by d.AMNEKENGEIN.NFFKJPBFJEF).First();
		IEnumerable<DOMPOBKPHAB> enumerable = grouping.Where((DOMPOBKPHAB d) => d.CLBPKIMNDPB);
		IEnumerable<DOMPOBKPHAB> enumerable2 = grouping.Where((DOMPOBKPHAB d) => d.HCNMIFACBGL);
		if (enumerable2.Count() > 0)
		{
			if (NNADGJHHBKG(enumerable2.Count(), EDAIPNMLICD: true))
			{
				NLDMCDOLGBA(HMHGOJIJANN: true, enumerable2, JJKNCOLEFOO);
				EONLPAEOLDH(grouping);
				return true;
			}
			if (CCOOJOBDKEN - KIKPMGLJLJB.Count > 0)
			{
				IEnumerable<DOMPOBKPHAB> enumerable3 = enumerable2.Take(CCOOJOBDKEN - KIKPMGLJLJB.Count);
				NLDMCDOLGBA(HMHGOJIJANN: true, enumerable3, JJKNCOLEFOO);
				EONLPAEOLDH(enumerable.Concat(enumerable3));
				return true;
			}
		}
		EONLPAEOLDH(enumerable);
		HNELFPOELGJ(MLBOBHOHGKC);
		return false;
	}

	public void HNELFPOELGJ(Dictionary<uint, DOMPOBKPHAB> KAIHLLHHEIK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HFKHKHHOENO hFKHKHHOENO = new HFKHKHHOENO();
		for (uint num = 1u; num <= 7; num++)
		{
			if (KAIHLLHHEIK.ContainsKey(num))
			{
				hFKHKHHOENO.ILPHFBAEMLG.Add(KAIHLLHHEIK.get_Item(num).CPMECBGEJEJ.MGELNDAFOJK.BJHIGAPDGBP);
			}
			else
			{
				hFKHKHHOENO.ILPHFBAEMLG.Add(0uL);
			}
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hFKHKHHOENO, JJKNCOLEFOO);
	}

	public bool MBNGICAJEPO(int LOLCHHKOLIP = 1, bool EDAIPNMLICD = false)
	{
		if (GNNPIKNMENH.Count + LOLCHHKOLIP > GFPEBAKHJKO)
		{
			if (EDAIPNMLICD)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903099));
			}
			return false;
		}
		return true;
	}

	public void HIEEPMPIBJD()
	{
		KONDICEHCIE.Clear();
		HBCMNBBLCGA.Clear();
		HCDIGCKHAGA.Clear();
		MLBOBHOHGKC.Clear();
		LBBBOAMAMJJ.Clear();
		KIKPMGLJLJB.Clear();
		GNNPIKNMENH.Clear();
		NNILKLKCEMM = 0u;
	}

	public int GFPCCEACDOF(int PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB == 0)
		{
			return CCOOJOBDKEN;
		}
		return EBEGCOBDADH(PAPJDGEPNMB) + CCOOJOBDKEN - KIKPMGLJLJB.Count;
	}

	public void HNELFPOELGJ(DOMPOBKPHAB KCDOBDOGAND, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!KCDOBDOGAND.AJEOHJEAIAB)
		{
			return;
		}
		if (KCDOBDOGAND.CLBPKIMNDPB)
		{
			HFKHKHHOENO hFKHKHHOENO = new HFKHKHHOENO();
			for (uint num = 1u; num <= 7; num++)
			{
				if (KCDOBDOGAND.AMNEKENGEIN.NFFKJPBFJEF == num)
				{
					hFKHKHHOENO.ILPHFBAEMLG.Add(KCDOBDOGAND.CPMECBGEJEJ.MGELNDAFOJK.BJHIGAPDGBP);
				}
				else if (HCDIGCKHAGA.ContainsKey(num))
				{
					hFKHKHHOENO.ILPHFBAEMLG.Add(HCDIGCKHAGA.get_Item(num).CPMECBGEJEJ.MGELNDAFOJK.BJHIGAPDGBP);
				}
				else
				{
					hFKHKHHOENO.ILPHFBAEMLG.Add(0uL);
				}
			}
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hFKHKHHOENO, JJKNCOLEFOO);
		}
		else if (KCDOBDOGAND.HCNMIFACBGL && NNADGJHHBKG(1, EDAIPNMLICD: true))
		{
			DHHKLGAJHCG(HMHGOJIJANN: true, KCDOBDOGAND, JJKNCOLEFOO);
			EONLPAEOLDH(KCDOBDOGAND);
		}
	}

	public void NLDMCDOLGBA(bool HMHGOJIJANN, IEnumerable<DOMPOBKPHAB> AEHOBKJIEPP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (AEHOBKJIEPP.Count() <= 0)
		{
			return;
		}
		OFNIGEHPCFI oFNIGEHPCFI = new OFNIGEHPCFI();
		oFNIGEHPCFI.DKLPOPFPKMI = HMHGOJIJANN;
		foreach (DOMPOBKPHAB item in AEHOBKJIEPP)
		{
			if (item.PJMGEALAMOG)
			{
				CKNBAEMJBAB cKNBAEMJBAB = new CKNBAEMJBAB();
				cKNBAEMJBAB.BJHIGAPDGBP = item.HFECNFHCGGM;
				cKNBAEMJBAB.DLNMMODBIIJ = item.LOIEMIPEFPI;
				oFNIGEHPCFI.AINLKIFCIBG.Add(cKNBAEMJBAB);
			}
			if (item.AJEOHJEAIAB)
			{
				oFNIGEHPCFI.ILPHFBAEMLG.Add(item.CPMECBGEJEJ.MGELNDAFOJK.BJHIGAPDGBP);
			}
			if (HMHGOJIJANN)
			{
				KONDICEHCIE.Add(item);
			}
			else
			{
				HBCMNBBLCGA.Add(item);
			}
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oFNIGEHPCFI, JJKNCOLEFOO);
	}

	public void MHGGMAMFJKF(DHIAMOMOGMN FJIJPJEHALB)
	{
		DJPOIDOKHFC CS_0024_003C_003E8__locals6 = new DJPOIDOKHFC();
		CS_0024_003C_003E8__locals6.cmd = FJIJPJEHALB;
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		KIKPMGLJLJB = CS_0024_003C_003E8__locals6.cmd.HOHEIBLEKPC.ILPHFBAEMLG.Values.Select((CCPFEBAFIBB v) =>
		{
			DOMPOBKPHAB dOMPOBKPHAB2 = new DOMPOBKPHAB(v);
			if (dOMPOBKPHAB2.AJEOHJEAIAB && CS_0024_003C_003E8__locals6.cmd.GJOCDJLDMNJ.Contains(dOMPOBKPHAB2.CPMECBGEJEJ.MGELNDAFOJK.BJHIGAPDGBP))
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.HCDIGCKHAGA.set_Item(dOMPOBKPHAB2.AMNEKENGEIN.NFFKJPBFJEF, dOMPOBKPHAB2);
			}
			return dOMPOBKPHAB2;
		}).ToList();
		foreach (KeyValuePair<uint, uint> item in CS_0024_003C_003E8__locals6.cmd.HOHEIBLEKPC.AINLKIFCIBG)
		{
			DOMPOBKPHAB dOMPOBKPHAB = new DOMPOBKPHAB(item.Key, item.Value);
			JIDJMOPIPHH(dOMPOBKPHAB.CHPBKLENNJO.KHBIBKFEMNE, dOMPOBKPHAB, KIKPMGLJLJB);
		}
		foreach (DOMPOBKPHAB item2 in KIKPMGLJLJB)
		{
			if (!GNNPIKNMENH.Contains(item2))
			{
				GNNPIKNMENH.Add(item2);
			}
		}
	}

	private void CMJIOPPCPAK(CBODFOLEIPG FJIJPJEHALB)
	{
		JGLEMJGJPDC CS_0024_003C_003E8__locals11 = new JGLEMJGJPDC();
		CS_0024_003C_003E8__locals11.cmd = FJIJPJEHALB;
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		HCDIGCKHAGA.Clear();
		KIKPMGLJLJB = CS_0024_003C_003E8__locals11.cmd.HOHEIBLEKPC.ILPHFBAEMLG.Values.Select((CCPFEBAFIBB v) =>
		{
			DOMPOBKPHAB dOMPOBKPHAB3 = new DOMPOBKPHAB(v);
			if (dOMPOBKPHAB3.AJEOHJEAIAB && CS_0024_003C_003E8__locals11.cmd.GJOCDJLDMNJ.Contains(dOMPOBKPHAB3.CPMECBGEJEJ.MGELNDAFOJK.BJHIGAPDGBP))
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.HCDIGCKHAGA.set_Item(dOMPOBKPHAB3.AMNEKENGEIN.NFFKJPBFJEF, dOMPOBKPHAB3);
			}
			return dOMPOBKPHAB3;
		}).ToList();
		foreach (KeyValuePair<uint, uint> item in CS_0024_003C_003E8__locals11.cmd.HOHEIBLEKPC.AINLKIFCIBG)
		{
			DOMPOBKPHAB dOMPOBKPHAB = new DOMPOBKPHAB(item.Key, item.Value);
			JIDJMOPIPHH(dOMPOBKPHAB.CHPBKLENNJO.KHBIBKFEMNE, dOMPOBKPHAB, KIKPMGLJLJB);
		}
		GNNPIKNMENH = ((IEnumerable<CCPFEBAFIBB>)CS_0024_003C_003E8__locals11.cmd.HJPKPEDKABM.ILPHFBAEMLG.Values).Select((Func<CCPFEBAFIBB, DOMPOBKPHAB>)((CCPFEBAFIBB v) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEC*/;
		})).ToList();
		List<DOMPOBKPHAB> list = new List<DOMPOBKPHAB>();
		foreach (DOMPOBKPHAB item2 in KIKPMGLJLJB)
		{
			if (item2.AMNEKENGEIN != null && HCDIGCKHAGA.ContainsValue(item2))
			{
				list.Add(item2);
			}
		}
		List<DOMPOBKPHAB> list2 = new List<DOMPOBKPHAB>();
		foreach (DOMPOBKPHAB item3 in KIKPMGLJLJB)
		{
			if (!list.Contains(item3))
			{
				GNNPIKNMENH.Add(item3);
				list2.Add(item3);
			}
		}
		foreach (DOMPOBKPHAB item4 in list2)
		{
			KIKPMGLJLJB.Remove(item4);
		}
		foreach (KeyValuePair<uint, uint> item5 in CS_0024_003C_003E8__locals11.cmd.HJPKPEDKABM.AINLKIFCIBG)
		{
			DOMPOBKPHAB dOMPOBKPHAB2 = new DOMPOBKPHAB(item5.Key, item5.Value);
			JIDJMOPIPHH(dOMPOBKPHAB2.CHPBKLENNJO.KHBIBKFEMNE, dOMPOBKPHAB2, GNNPIKNMENH);
		}
		NNILKLKCEMM = CS_0024_003C_003E8__locals11.cmd.MBMOHNNDCME;
		LPHFNACMGDH.AMFNHGBDHJH<NAPBIGHMICF, JLHNFDBDOIP>(out JMECMNFENGL, "GlobalDarkzoneData");
		if (JMECMNFENGL != null)
		{
			DCAKJADONGH = (int)JMECMNFENGL[0].IHJHNEIMKDC;
		}
		LFEJAICLDNI = LKPKEOCIFAI.ONNNEBCGDCA.GetDataById(1L);
		CS_0024_003C_003E8__locals11.step = 1;
		LBBBOAMAMJJ = LKPKEOCIFAI.FNDKCHDODEH.IIMIDAEJGMN.Replace(";", "").Split(FOLNGIKNDAM.DLOCGCPIOLD).SelectMany((string d) =>
		{
			KEIEKPGDODP kEIEKPGDODP = new KEIEKPGDODP();
			string[] array = d.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
			kEIEKPGDODP.OIAPNLFMIFI = new BBIPLPPPFFN
			{
				CICBJAGANKJ = uint.Parse(array[0]),
				KPLBBCMGMKJ = int.Parse(array[1])
			};
			kEIEKPGDODP.CLJAGNNBCDP = CS_0024_003C_003E8__locals11.step++;
			return Enumerable.Repeat(kEIEKPGDODP, int.Parse(array[2]));
		})
			.ToList();
		OEICKGKLNOA = DCAKJADONGH + LBBBOAMAMJJ.Count;
		FJJPFPDAJOO = LFEJAICLDNI.OEHGMONBCAJ;
	}

	private void JFPFLBDLENH(OEPDEGOLMGJ FJIJPJEHALB)
	{
		NNILKLKCEMM = FJIJPJEHALB.MBMOHNNDCME;
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(903101));
		Singleton<MessageSystemEx>.Instance.SendMessage(1100003u, null);
	}

	public List<DOMPOBKPHAB> PHKPNGKBCNF(int PAPJDGEPNMB, int HOIDOONBHGG, bool FDBFDGGMCBG)
	{
		return ((HFDGGICDOLE)PAPJDGEPNMB) switch
		{
			HFDGGICDOLE.All => CGJHDCBGBKP(HOIDOONBHGG, FDBFDGGMCBG), 
			HFDGGICDOLE.Equip => CHGOEPENKLE(HOIDOONBHGG, FDBFDGGMCBG), 
			HFDGGICDOLE.Cure => AMJJKBFMJBM(LGKMAACCKOO.DarkzoneCure, HOIDOONBHGG, FDBFDGGMCBG), 
			HFDGGICDOLE.Resource => AMJJKBFMJBM(LGKMAACCKOO.DarkzoneResource, HOIDOONBHGG, FDBFDGGMCBG), 
			_ => null, 
		};
	}

	private List<DOMPOBKPHAB> JLJBBDLHJHE(IEnumerable<DOMPOBKPHAB> FMOODLDFKGB, int HKIENPEGMBE = 0)
	{
		IEnumerable<IGrouping<uint, DOMPOBKPHAB>> enumerable = FMOODLDFKGB.GroupBy((Func<DOMPOBKPHAB, uint>)((DOMPOBKPHAB d) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xE2*/;
		}));
		int num = GFPEBAKHJKO - GNNPIKNMENH.Count - HKIENPEGMBE;
		List<DOMPOBKPHAB> list = new List<DOMPOBKPHAB>();
		using IEnumerator<IGrouping<uint, DOMPOBKPHAB>> enumerator = enumerable.GetEnumerator();
		while (enumerator.MoveNext())
		{
			DKMENLIEPKJ CS_0024_003C_003E8__locals4 = new DKMENLIEPKJ();
			CS_0024_003C_003E8__locals4.item = enumerator.Current;
			uint num2 = LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(CS_0024_003C_003E8__locals4.item.Key).KHBIBKFEMNE;
			IGrouping<uint, DOMPOBKPHAB> grouping = ((IEnumerable<DOMPOBKPHAB>)GNNPIKNMENH).GroupBy((Func<DOMPOBKPHAB, uint>)((DOMPOBKPHAB s) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE2*/;
			})).FirstOrDefault((IGrouping<uint, DOMPOBKPHAB> d) => d.Key == CS_0024_003C_003E8__locals4.item.Key);
			int num3 = 0;
			if (grouping != null && grouping.Count() > 0)
			{
				num3 = (int)grouping.Sum((DOMPOBKPHAB b) => b.LOIEMIPEFPI);
			}
			foreach (DOMPOBKPHAB item in CS_0024_003C_003E8__locals4.item)
			{
				int num4 = (int)CGEMHMDNGBH.LDDKDGBPDME((float)num3 / (float)num2);
				int num5 = (int)CGEMHMDNGBH.LDDKDGBPDME((float)(num3 + item.LOIEMIPEFPI) / (float)num2);
				if (num5 - num4 <= num)
				{
					list.Add(item);
					num -= num5 - num4;
					num3 += (int)item.LOIEMIPEFPI;
				}
			}
		}
		return list;
	}

	public void LPGHBBNLIFA()
	{
		KIKPMGLJLJB = new List<DOMPOBKPHAB>();
		GNNPIKNMENH = new List<DOMPOBKPHAB>();
		KONDICEHCIE = new List<DOMPOBKPHAB>();
		HBCMNBBLCGA = new List<DOMPOBKPHAB>();
		HCDIGCKHAGA = new Dictionary<uint, DOMPOBKPHAB>();
		MLBOBHOHGKC = new Dictionary<uint, DOMPOBKPHAB>();
		LBBBOAMAMJJ = new List<KEIEKPGDODP>();
		JNPHBENNKJP = new List<DOMPOBKPHAB>();
		DNMBGNEOJPI();
	}

	public List<DOMPOBKPHAB> AMJJKBFMJBM(LGKMAACCKOO CDIPFANGEPI, int HOIDOONBHGG, bool FDBFDGGMCBG)
	{
		PIMLGAIJBLM CS_0024_003C_003E8__locals2 = new PIMLGAIJBLM();
		CS_0024_003C_003E8__locals2.itemType = CDIPFANGEPI;
		List<DOMPOBKPHAB> list = JPCBKJNKKCL(GNNPIKNMENH.Where((DOMPOBKPHAB r) => r.PJMGEALAMOG && r.HLBEMDFFEFE.PAPJDGEPNMB == (int)CS_0024_003C_003E8__locals2.itemType), HOIDOONBHGG, FDBFDGGMCBG);
		int num = GFPEBAKHJKO - GNNPIKNMENH.Count;
		for (int num2 = 0; list.Count % MPMLECFABOP != 0 || num2 < num + MPMLECFABOP; num2++)
		{
			if (list.Count >= OEICKGKLNOA - GNNPIKNMENH.Count)
			{
				break;
			}
			list.Add(new DOMPOBKPHAB(1, num2 >= num));
		}
		return list;
	}

	public bool NNADGJHHBKG(DOMPOBKPHAB DMLAAAJAFLL, int CCFNJIAIHMB)
	{
		GDJIFDAIDBF CS_0024_003C_003E8__locals3 = new GDJIFDAIDBF();
		CS_0024_003C_003E8__locals3.data = DMLAAAJAFLL;
		IEnumerable<DOMPOBKPHAB> source = KIKPMGLJLJB.Where((DOMPOBKPHAB d) => d.HLBEMDFFEFE.IHCHOJFOAAJ == CS_0024_003C_003E8__locals3.data.HLBEMDFFEFE.IHCHOJFOAAJ);
		long num = source.Sum((DOMPOBKPHAB d) => d.LOIEMIPEFPI);
		return NNADGJHHBKG((int)CGEMHMDNGBH.LDDKDGBPDME((float)(num + CCFNJIAIHMB) / (float)CS_0024_003C_003E8__locals3.data.CHPBKLENNJO.KHBIBKFEMNE) - source.Count(), EDAIPNMLICD: true, PJEDNEAJODB: false);
	}

	private void EONLPAEOLDH(DOMPOBKPHAB DMLAAAJAFLL, bool NDCAPLPNMCN = false)
	{
		MLBOBHOHGKC.Clear();
		for (uint num = 1u; num <= 7; num++)
		{
			if (HCDIGCKHAGA.ContainsKey(num))
			{
				MLBOBHOHGKC.set_Item(num, HCDIGCKHAGA.get_Item(num));
			}
			if (DMLAAAJAFLL.AMNEKENGEIN.NFFKJPBFJEF != num)
			{
				continue;
			}
			if (NDCAPLPNMCN)
			{
				if (MLBOBHOHGKC.ContainsKey(num))
				{
					MLBOBHOHGKC.Remove(num);
				}
			}
			else
			{
				MLBOBHOHGKC.set_Item(num, DMLAAAJAFLL);
			}
		}
	}

	public void OBPJLBFCLLH(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (HCDIGCKHAGA.Count > 0)
		{
			HNELFPOELGJ(MLBOBHOHGKC, JJKNCOLEFOO);
		}
	}

	public List<DOMPOBKPHAB> CGJHDCBGBKP(int HOIDOONBHGG, bool FDBFDGGMCBG)
	{
		List<DOMPOBKPHAB> list = JPCBKJNKKCL(GNNPIKNMENH, HOIDOONBHGG, FDBFDGGMCBG);
		while ((list.Count % MPMLECFABOP != 0 || list.Count < GFPEBAKHJKO + MPMLECFABOP) && list.Count < OEICKGKLNOA)
		{
			list.Add(new DOMPOBKPHAB(1, list.Count >= GFPEBAKHJKO));
		}
		return list;
	}

	public int EBEGCOBDADH(int PAPJDGEPNMB)
	{
		return ((HFDGGICDOLE)PAPJDGEPNMB) switch
		{
			HFDGGICDOLE.All => KIKPMGLJLJB.Count, 
			HFDGGICDOLE.Equip => Enumerable.Count(KIKPMGLJLJB, (DOMPOBKPHAB s) => s.AJEOHJEAIAB), 
			HFDGGICDOLE.Cure => Enumerable.Count(KIKPMGLJLJB, (DOMPOBKPHAB s) => s.PJMGEALAMOG && s.HLBEMDFFEFE.PAPJDGEPNMB == 91), 
			HFDGGICDOLE.Resource => Enumerable.Count(KIKPMGLJLJB, (DOMPOBKPHAB s) => s.PJMGEALAMOG && s.HLBEMDFFEFE.PAPJDGEPNMB == 92), 
			_ => 0, 
		};
	}

	public void GEKJGGFNNLM(int PAPJDGEPNMB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		switch ((HFDGGICDOLE)PAPJDGEPNMB)
		{
		case HFDGGICDOLE.All:
		{
			IEnumerable<DOMPOBKPHAB> source = KIKPMGLJLJB.Where((DOMPOBKPHAB b) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (byte)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Invalid metadata token for ldtoken instruction.*/;
			});
			if (source.Count() > 0 && source.Count() >= GFPEBAKHJKO - GNNPIKNMENH.Count)
			{
				NLDMCDOLGBA(HMHGOJIJANN: false, source.Take(GFPEBAKHJKO - GNNPIKNMENH.Count), JJKNCOLEFOO);
				break;
			}
			List<DOMPOBKPHAB> first = JLJBBDLHJHE(KIKPMGLJLJB.Where((DOMPOBKPHAB b) => b.PJMGEALAMOG), source.Count());
			NLDMCDOLGBA(HMHGOJIJANN: false, first.Concat(source), JJKNCOLEFOO);
			break;
		}
		case HFDGGICDOLE.Equip:
		{
			IEnumerable<DOMPOBKPHAB> source = KIKPMGLJLJB.Where((DOMPOBKPHAB b) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (byte)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Invalid metadata token for ldtoken instruction.*/;
			});
			NLDMCDOLGBA(HMHGOJIJANN: false, source.Take(GFPEBAKHJKO - GNNPIKNMENH.Count), JJKNCOLEFOO);
			break;
		}
		case HFDGGICDOLE.Cure:
			NLDMCDOLGBA(HMHGOJIJANN: false, JLJBBDLHJHE(KIKPMGLJLJB.Where((DOMPOBKPHAB b) => b.PJMGEALAMOG && b.HLBEMDFFEFE.PAPJDGEPNMB == 91)), JJKNCOLEFOO);
			break;
		case HFDGGICDOLE.Resource:
			NLDMCDOLGBA(HMHGOJIJANN: false, JLJBBDLHJHE(KIKPMGLJLJB.Where((DOMPOBKPHAB b) => b.PJMGEALAMOG && b.HLBEMDFFEFE.PAPJDGEPNMB == 92)), JJKNCOLEFOO);
			break;
		}
	}

	public List<DOMPOBKPHAB> JODMLJDOGCO(LGKMAACCKOO CDIPFANGEPI, int HOIDOONBHGG, bool FDBFDGGMCBG)
	{
		KGFDIGFFLPP CS_0024_003C_003E8__locals2 = new KGFDIGFFLPP();
		CS_0024_003C_003E8__locals2.itemType = CDIPFANGEPI;
		List<DOMPOBKPHAB> list = JPCBKJNKKCL(KIKPMGLJLJB.Where((DOMPOBKPHAB b) => b.PJMGEALAMOG && b.HLBEMDFFEFE.PAPJDGEPNMB == (int)CS_0024_003C_003E8__locals2.itemType), HOIDOONBHGG, FDBFDGGMCBG);
		int num = CCOOJOBDKEN - KIKPMGLJLJB.Count;
		for (int num2 = 0; num2 < num; num2++)
		{
			list.Add(new DOMPOBKPHAB(0));
		}
		return list;
	}

	public void PILONCCPKDI(uint INBEPFFJIJG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NAJHDCODJOP nAJHDCODJOP = new NAJHDCODJOP();
		nAJHDCODJOP.DLNMMODBIIJ = INBEPFFJIJG;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(nAJHDCODJOP, JJKNCOLEFOO);
	}

	public int DHGPIGMPLNA(int PAPJDGEPNMB)
	{
		return ((HFDGGICDOLE)PAPJDGEPNMB) switch
		{
			HFDGGICDOLE.All => GNNPIKNMENH.Count, 
			HFDGGICDOLE.Equip => Enumerable.Count(GNNPIKNMENH, (DOMPOBKPHAB s) => s.AJEOHJEAIAB), 
			HFDGGICDOLE.Cure => Enumerable.Count(GNNPIKNMENH, (DOMPOBKPHAB s) => s.PJMGEALAMOG && s.HLBEMDFFEFE.PAPJDGEPNMB == 91), 
			HFDGGICDOLE.Resource => Enumerable.Count(GNNPIKNMENH, (DOMPOBKPHAB s) => s.PJMGEALAMOG && s.HLBEMDFFEFE.PAPJDGEPNMB == 92), 
			_ => 0, 
		};
	}

	public void DHHKLGAJHCG(bool HMHGOJIJANN, DOMPOBKPHAB DMLAAAJAFLL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DHHKLGAJHCG(HMHGOJIJANN, DMLAAAJAFLL, -1, JJKNCOLEFOO);
	}

	private List<DOMPOBKPHAB> JPCBKJNKKCL(IEnumerable<DOMPOBKPHAB> MFHLOPJGBIM, int HOIDOONBHGG, bool FDBFDGGMCBG)
	{
		if (FDBFDGGMCBG)
		{
			return HOIDOONBHGG switch
			{
				1 => MFHLOPJGBIM.OrderBy((Func<DOMPOBKPHAB, int>)((DOMPOBKPHAB d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xE2*/;
				})).ThenBy((Func<DOMPOBKPHAB, ulong>)((DOMPOBKPHAB d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xEB*/;
				})).ToList(), 
				2 => MFHLOPJGBIM.OrderBy((Func<DOMPOBKPHAB, int>)((DOMPOBKPHAB d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xE2*/;
				})).ThenBy((Func<DOMPOBKPHAB, ulong>)((DOMPOBKPHAB d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xEB*/;
				})).ToList(), 
				_ => MFHLOPJGBIM.OrderBy((Func<DOMPOBKPHAB, ulong>)((DOMPOBKPHAB d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xEB*/;
				})).ThenByDescending((Func<DOMPOBKPHAB, int>)((DOMPOBKPHAB d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xE2*/;
				})).ToList(), 
			};
		}
		return HOIDOONBHGG switch
		{
			1 => MFHLOPJGBIM.OrderByDescending((Func<DOMPOBKPHAB, int>)((DOMPOBKPHAB d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE2*/;
			})).ThenByDescending((Func<DOMPOBKPHAB, ulong>)((DOMPOBKPHAB d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xEB*/;
			})).ToList(), 
			2 => MFHLOPJGBIM.OrderByDescending((Func<DOMPOBKPHAB, int>)((DOMPOBKPHAB d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE2*/;
			})).ThenByDescending((Func<DOMPOBKPHAB, ulong>)((DOMPOBKPHAB d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xEB*/;
			})).ToList(), 
			_ => MFHLOPJGBIM.OrderByDescending((Func<DOMPOBKPHAB, ulong>)((DOMPOBKPHAB d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xEB*/;
			})).ThenByDescending((Func<DOMPOBKPHAB, int>)((DOMPOBKPHAB d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE2*/;
			})).ToList(), 
		};
	}

	public bool NNADGJHHBKG(int LOLCHHKOLIP = 1, bool EDAIPNMLICD = false, bool PJEDNEAJODB = true)
	{
		if (KIKPMGLJLJB.Count + LOLCHHKOLIP > CCOOJOBDKEN)
		{
			if (EDAIPNMLICD)
			{
				if (PJEDNEAJODB)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903103));
				}
				else
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903102));
				}
			}
			return false;
		}
		return true;
	}

	private void GEBDHJECPCH(OEEGHMANAOB FJIJPJEHALB)
	{
		CCPFEBAFIBB cCPFEBAFIBB = new CCPFEBAFIBB();
		cCPFEBAFIBB.MGELNDAFOJK = FJIJPJEHALB.MGELNDAFOJK;
		GNNPIKNMENH.Add(new DOMPOBKPHAB(cCPFEBAFIBB));
	}

	private void KNMOBAHIFMG(JJEHJCCKDGE FJIJPJEHALB)
	{
		CPANIECFOCI CS_0024_003C_003E8__locals5 = new CPANIECFOCI();
		CS_0024_003C_003E8__locals5.cmd = FJIJPJEHALB;
		DOMPOBKPHAB dOMPOBKPHAB = GNNPIKNMENH.FirstOrDefault((DOMPOBKPHAB v) => v.HFECNFHCGGM == CS_0024_003C_003E8__locals5.cmd.BJHIGAPDGBP);
		if (dOMPOBKPHAB != null)
		{
			dOMPOBKPHAB.LOIEMIPEFPI = CS_0024_003C_003E8__locals5.cmd.DLNMMODBIIJ;
		}
		else
		{
			GNNPIKNMENH.Add(new DOMPOBKPHAB(CS_0024_003C_003E8__locals5.cmd.BJHIGAPDGBP, CS_0024_003C_003E8__locals5.cmd.DLNMMODBIIJ));
		}
	}

	public void APLIKFKOOON(DOMPOBKPHAB KCDOBDOGAND, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EONLPAEOLDH(KCDOBDOGAND, NDCAPLPNMCN: true);
		HNELFPOELGJ(MLBOBHOHGKC, JJKNCOLEFOO);
	}

	private void EONLPAEOLDH(IEnumerable<DOMPOBKPHAB> DMLAAAJAFLL)
	{
		MLBOBHOHGKC.Clear();
		OOFJCBCEHPA CS_0024_003C_003E8__locals8 = new OOFJCBCEHPA();
		CS_0024_003C_003E8__locals8.i = 1u;
		while (CS_0024_003C_003E8__locals8.i <= 7)
		{
			if (HCDIGCKHAGA.ContainsKey(CS_0024_003C_003E8__locals8.i))
			{
				MLBOBHOHGKC.set_Item(CS_0024_003C_003E8__locals8.i, HCDIGCKHAGA.get_Item(CS_0024_003C_003E8__locals8.i));
			}
			DOMPOBKPHAB dOMPOBKPHAB = DMLAAAJAFLL.FirstOrDefault((DOMPOBKPHAB d) => d.AMNEKENGEIN.NFFKJPBFJEF == CS_0024_003C_003E8__locals8.i);
			if (dOMPOBKPHAB != null)
			{
				MLBOBHOHGKC.set_Item(CS_0024_003C_003E8__locals8.i, dOMPOBKPHAB);
			}
			CS_0024_003C_003E8__locals8.i++;
		}
	}

	public List<OIJFLKHENML> HIDIHKFANKI()
	{
		List<DOMPOBKPHAB> list = OFFCHCEHGGK(0, FDBFDGGMCBG: false);
		List<OIJFLKHENML> list2 = new List<OIJFLKHENML>();
		for (int i = 0; i < list.Count; i++)
		{
			list2.Add(list.get_Item(i).HLBEMDFFEFE);
		}
		return list2;
	}

	public bool MBNGICAJEPO(DOMPOBKPHAB DMLAAAJAFLL, int CCFNJIAIHMB)
	{
		CAICIDLLDGH CS_0024_003C_003E8__locals4 = new CAICIDLLDGH();
		CS_0024_003C_003E8__locals4.data = DMLAAAJAFLL;
		IEnumerable<DOMPOBKPHAB> source = GNNPIKNMENH.Where((DOMPOBKPHAB d) => d.HLBEMDFFEFE.IHCHOJFOAAJ == CS_0024_003C_003E8__locals4.data.HLBEMDFFEFE.IHCHOJFOAAJ);
		long num = source.Sum((DOMPOBKPHAB d) => d.LOIEMIPEFPI);
		return MBNGICAJEPO((int)CGEMHMDNGBH.LDDKDGBPDME((float)(num + CS_0024_003C_003E8__locals4.data.LOIEMIPEFPI) / (float)CS_0024_003C_003E8__locals4.data.CHPBKLENNJO.KHBIBKFEMNE) - source.Count(), EDAIPNMLICD: true);
	}

	public List<DOMPOBKPHAB> ICGOBCHJADM(int PAPJDGEPNMB, int HOIDOONBHGG, bool FDBFDGGMCBG)
	{
		return ((HFDGGICDOLE)PAPJDGEPNMB) switch
		{
			HFDGGICDOLE.All => OFFCHCEHGGK(HOIDOONBHGG, FDBFDGGMCBG), 
			HFDGGICDOLE.Equip => FPNMIECBKHP(HOIDOONBHGG, FDBFDGGMCBG), 
			HFDGGICDOLE.Cure => JODMLJDOGCO(LGKMAACCKOO.DarkzoneCure, HOIDOONBHGG, FDBFDGGMCBG), 
			HFDGGICDOLE.Resource => JODMLJDOGCO(LGKMAACCKOO.DarkzoneResource, HOIDOONBHGG, FDBFDGGMCBG), 
			_ => null, 
		};
	}

	public void DHHKLGAJHCG(bool HMHGOJIJANN, DOMPOBKPHAB DMLAAAJAFLL, int CCFNJIAIHMB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (HMHGOJIJANN)
		{
			if (DMLAAAJAFLL.PJMGEALAMOG)
			{
				if (!NNADGJHHBKG(DMLAAAJAFLL, (CCFNJIAIHMB < 0) ? ((int)DMLAAAJAFLL.LOIEMIPEFPI) : CCFNJIAIHMB))
				{
					return;
				}
			}
			else if (DMLAAAJAFLL.AJEOHJEAIAB && !NNADGJHHBKG(1, EDAIPNMLICD: true, PJEDNEAJODB: false))
			{
				return;
			}
		}
		else
		{
			if (!MBNGICAJEPO(DMLAAAJAFLL, (CCFNJIAIHMB < 0) ? ((int)DMLAAAJAFLL.LOIEMIPEFPI) : CCFNJIAIHMB))
			{
				return;
			}
			if (DMLAAAJAFLL.NBLNDODHLNF)
			{
				JJJLPPMOEIC(HMHGOJIJANN: false, DMLAAAJAFLL, CCFNJIAIHMB, JJKNCOLEFOO);
				return;
			}
		}
		JJJLPPMOEIC(HMHGOJIJANN, DMLAAAJAFLL, CCFNJIAIHMB, JJKNCOLEFOO);
	}

	public bool GLNKELHHHKI(uint HIBJHKBGELE)
	{
		PAODLOOKPFN CS_0024_003C_003E8__locals2 = new PAODLOOKPFN();
		CS_0024_003C_003E8__locals2.pos = HIBJHKBGELE;
		if (HCDIGCKHAGA.ContainsKey(CS_0024_003C_003E8__locals2.pos))
		{
			return false;
		}
		if (!KIKPMGLJLJB.Any((DOMPOBKPHAB b) =>
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)checked(/*Error near IL_0004: Stack underflow*/ + (nint)/*Error near IL_0003: Stack underflow*/) == 0)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_000a: Stack underflow*/- /*Error near IL_000a: Stack underflow*/;
			/*Error near IL_000a: Unknown opcode: 0xE1*/;
		}))
		{
			return GNNPIKNMENH.Any((DOMPOBKPHAB b) =>
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				//IL_0009: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)checked(/*Error near IL_0004: Stack underflow*/ + (nint)/*Error near IL_0003: Stack underflow*/) == 0)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_000a: Stack underflow*/- /*Error near IL_000a: Stack underflow*/;
				/*Error near IL_000a: Unknown opcode: 0xE1*/;
			});
		}
		return true;
	}

	private void HMLKDPJFCHC(List<DOMPOBKPHAB> NMIPEGDKAFG, List<DOMPOBKPHAB> FEJNILNCPEL, List<DOMPOBKPHAB> BHPNAHLMIHE, bool HMHGOJIJANN)
	{
		for (int i = 0; i < NMIPEGDKAFG.Count; i++)
		{
			CHJPILNONGB CS_0024_003C_003E8__locals31 = new CHJPILNONGB();
			CS_0024_003C_003E8__locals31.temp = NMIPEGDKAFG.get_Item(i);
			if (CS_0024_003C_003E8__locals31.temp.PJMGEALAMOG)
			{
				IAPLGMJCLEO CS_0024_003C_003E8__locals30 = new IAPLGMJCLEO();
				CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals31;
				if ((HMHGOJIJANN && CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1.temp.HCNMIFACBGL) || (!HMHGOJIJANN && CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1.temp.CLBPKIMNDPB))
				{
					FEJNILNCPEL.Remove(CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1.temp);
				}
				else
				{
					DOMPOBKPHAB dOMPOBKPHAB = FEJNILNCPEL.First((DOMPOBKPHAB d) => d.HLBEMDFFEFE.IHCHOJFOAAJ == CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1.temp.HLBEMDFFEFE.IHCHOJFOAAJ);
					if (dOMPOBKPHAB.LOIEMIPEFPI == CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1.temp.LOIEMIPEFPI)
					{
						FEJNILNCPEL.Remove(dOMPOBKPHAB);
					}
					else
					{
						dOMPOBKPHAB.LOIEMIPEFPI -= CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1.temp.LOIEMIPEFPI;
					}
				}
				CS_0024_003C_003E8__locals30.pile = (HMHGOJIJANN ? CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1.temp.CHPBKLENNJO.KHBIBKFEMNE : CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1.temp.CHPBKLENNJO.KHBIBKFEMNE);
				DOMPOBKPHAB dOMPOBKPHAB2 = BHPNAHLMIHE.FirstOrDefault((DOMPOBKPHAB d) => d.HLBEMDFFEFE.IHCHOJFOAAJ == CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1.temp.HLBEMDFFEFE.IHCHOJFOAAJ && d.LOIEMIPEFPI < CS_0024_003C_003E8__locals30.pile);
				if (dOMPOBKPHAB2 != null)
				{
					uint num = CS_0024_003C_003E8__locals30.pile - dOMPOBKPHAB2.LOIEMIPEFPI;
					num = ((num > CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1.temp.LOIEMIPEFPI) ? CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1.temp.LOIEMIPEFPI : num);
					dOMPOBKPHAB2.LOIEMIPEFPI += num;
					CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1.temp.LOIEMIPEFPI -= num;
					if (CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1.temp.LOIEMIPEFPI != 0)
					{
						JIDJMOPIPHH(CS_0024_003C_003E8__locals30.pile, CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1.temp, BHPNAHLMIHE);
					}
				}
				else
				{
					JIDJMOPIPHH(CS_0024_003C_003E8__locals30.pile, CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1.temp, BHPNAHLMIHE);
				}
			}
			else if (CS_0024_003C_003E8__locals31.temp.AJEOHJEAIAB)
			{
				FEJNILNCPEL.Remove(CS_0024_003C_003E8__locals31.temp);
				if (!BHPNAHLMIHE.Contains(CS_0024_003C_003E8__locals31.temp))
				{
					BHPNAHLMIHE.Add(CS_0024_003C_003E8__locals31.temp);
				}
			}
			if (CS_0024_003C_003E8__locals31.temp.NBLNDODHLNF)
			{
				HCDIGCKHAGA.Remove(HCDIGCKHAGA.First((KeyValuePair<uint, DOMPOBKPHAB> d) => d.Value == CS_0024_003C_003E8__locals31.temp).Key);
			}
		}
	}

	public void HBBIPCBONKD(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JNIGLKFDDHL dKMPBDOFJNA = new JNIGLKFDDHL();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private void JJJLPPMOEIC(bool HMHGOJIJANN, DOMPOBKPHAB DMLAAAJAFLL, int CCFNJIAIHMB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OFNIGEHPCFI oFNIGEHPCFI = new OFNIGEHPCFI();
		oFNIGEHPCFI.DKLPOPFPKMI = HMHGOJIJANN;
		if (DMLAAAJAFLL.PJMGEALAMOG)
		{
			CKNBAEMJBAB cKNBAEMJBAB = new CKNBAEMJBAB();
			cKNBAEMJBAB.BJHIGAPDGBP = DMLAAAJAFLL.HFECNFHCGGM;
			if (CCFNJIAIHMB < 0)
			{
				cKNBAEMJBAB.DLNMMODBIIJ = DMLAAAJAFLL.LOIEMIPEFPI;
			}
			else
			{
				cKNBAEMJBAB.DLNMMODBIIJ = (uint)CCFNJIAIHMB;
			}
			oFNIGEHPCFI.AINLKIFCIBG.Add(cKNBAEMJBAB);
		}
		if (DMLAAAJAFLL.AJEOHJEAIAB)
		{
			oFNIGEHPCFI.ILPHFBAEMLG.Add(DMLAAAJAFLL.CPMECBGEJEJ.MGELNDAFOJK.BJHIGAPDGBP);
		}
		if (HMHGOJIJANN)
		{
			if (CCFNJIAIHMB < 0 || DMLAAAJAFLL.AJEOHJEAIAB)
			{
				KONDICEHCIE.Add(DMLAAAJAFLL);
			}
			else
			{
				KONDICEHCIE.Add(new DOMPOBKPHAB(DMLAAAJAFLL.HFECNFHCGGM, (uint)CCFNJIAIHMB));
			}
		}
		else if (CCFNJIAIHMB < 0 || DMLAAAJAFLL.AJEOHJEAIAB)
		{
			HBCMNBBLCGA.Add(DMLAAAJAFLL);
		}
		else
		{
			HBCMNBBLCGA.Add(new DOMPOBKPHAB(DMLAAAJAFLL.HFECNFHCGGM, (uint)CCFNJIAIHMB));
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oFNIGEHPCFI, JJKNCOLEFOO);
	}

	public int PONEEFEGEOM(int PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB == 0)
		{
			return GFPEBAKHJKO;
		}
		return DHGPIGMPLNA(PAPJDGEPNMB) + GFPEBAKHJKO - GNNPIKNMENH.Count;
	}

	public void CPMOFHDOHHN()
	{
		EIJPBAKNAEF.Clear();
		foreach (KeyValuePair<uint, DOMPOBKPHAB> item in BJJCNJCPLAL)
		{
			if (item.Value != null)
			{
				EIJPBAKNAEF.Add(item.Value);
			}
		}
	}

	private void EAAGNFHNFBB(MAJOJLLNMIE FJIJPJEHALB)
	{
		HMLKDPJFCHC(KONDICEHCIE, GNNPIKNMENH, KIKPMGLJLJB, HMHGOJIJANN: true);
		HMLKDPJFCHC(HBCMNBBLCGA, KIKPMGLJLJB, GNNPIKNMENH, HMHGOJIJANN: false);
		KONDICEHCIE.Clear();
		HBCMNBBLCGA.Clear();
		Singleton<MessageSystemEx>.Instance.SendMessage(1100003u, null);
		if (MLBOBHOHGKC.Count > 0)
		{
			HNELFPOELGJ(MLBOBHOHGKC);
		}
	}

	private void OGJFMOGIFIF(MJFMNOENDGB FJIJPJEHALB)
	{
		foreach (DOMPOBKPHAB item in KIKPMGLJLJB)
		{
			if (item.AJEOHJEAIAB && FJIJPJEHALB.ILPHFBAEMLG.Contains(item.CPMECBGEJEJ.MGELNDAFOJK.BJHIGAPDGBP))
			{
				HCDIGCKHAGA.set_Item(item.AMNEKENGEIN.NFFKJPBFJEF, item);
				GNNPIKNMENH.Remove(item);
			}
			if (item.NBLNDODHLNF && !FJIJPJEHALB.ILPHFBAEMLG.Contains(item.CPMECBGEJEJ.MGELNDAFOJK.BJHIGAPDGBP))
			{
				HCDIGCKHAGA.Remove(item.AMNEKENGEIN.NFFKJPBFJEF);
				GNNPIKNMENH.Add(item);
			}
		}
		List<DOMPOBKPHAB> list = new List<DOMPOBKPHAB>();
		foreach (DOMPOBKPHAB item2 in KIKPMGLJLJB)
		{
			if (item2.AMNEKENGEIN != null && !HCDIGCKHAGA.ContainsValue(item2))
			{
				list.Add(item2);
			}
		}
		foreach (DOMPOBKPHAB item3 in list)
		{
			KIKPMGLJLJB.Remove(item3);
		}
		MLBOBHOHGKC.Clear();
		Singleton<MessageSystemEx>.Instance.SendMessage(1100004u, null);
	}

	public List<DOMPOBKPHAB> OFFCHCEHGGK(int HOIDOONBHGG, bool FDBFDGGMCBG)
	{
		List<DOMPOBKPHAB> list = JPCBKJNKKCL(KIKPMGLJLJB, HOIDOONBHGG, FDBFDGGMCBG);
		int num = CCOOJOBDKEN;
		while (list.Count < num)
		{
			list.Add(new DOMPOBKPHAB(0));
		}
		return list;
	}

	public List<DOMPOBKPHAB> CHGOEPENKLE(int HOIDOONBHGG, bool FDBFDGGMCBG, int HIBJHKBGELE = -1, int GONKOPFNBMB = 4, bool ONCLJEDEJPE = true)
	{
		IFDINBNEEJP CS_0024_003C_003E8__locals3 = new IFDINBNEEJP();
		CS_0024_003C_003E8__locals3.pos = HIBJHKBGELE;
		return JPCBKJNKKCL(GNNPIKNMENH.Where((DOMPOBKPHAB r) =>
		{
			if (CS_0024_003C_003E8__locals3.pos <= 0)
			{
				return r.AJEOHJEAIAB;
			}
			return r.AJEOHJEAIAB && r.AMNEKENGEIN.NFFKJPBFJEF == CS_0024_003C_003E8__locals3.pos;
		}), HOIDOONBHGG, FDBFDGGMCBG);
	}

	public List<DOMPOBKPHAB> FPNMIECBKHP(int HOIDOONBHGG, bool FDBFDGGMCBG, int HIBJHKBGELE = -1, int GONKOPFNBMB = 4, bool ONCLJEDEJPE = true)
	{
		NGOMAEHJHCA CS_0024_003C_003E8__locals3 = new NGOMAEHJHCA();
		CS_0024_003C_003E8__locals3.pos = HIBJHKBGELE;
		List<DOMPOBKPHAB> list = JPCBKJNKKCL(KIKPMGLJLJB.Where((DOMPOBKPHAB b) =>
		{
			if (CS_0024_003C_003E8__locals3.pos <= 0)
			{
				return b.AJEOHJEAIAB;
			}
			return b.AJEOHJEAIAB && b.AMNEKENGEIN.NFFKJPBFJEF == CS_0024_003C_003E8__locals3.pos;
		}), HOIDOONBHGG, FDBFDGGMCBG);
		if (ONCLJEDEJPE)
		{
			int num = CCOOJOBDKEN - KIKPMGLJLJB.Count;
			for (int num2 = 0; num2 < num; num2++)
			{
				list.Add(new DOMPOBKPHAB(0));
			}
		}
		else
		{
			while (list.Count % GONKOPFNBMB != 0)
			{
				list.Add(new DOMPOBKPHAB(0));
			}
		}
		return list;
	}

	private void DNMBGNEOJPI()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CBODFOLEIPG>(AFKDMDMGOAJ.MsgScDarkZoneStorage, CMJIOPPCPAK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OEEGHMANAOB>(AFKDMDMGOAJ.MsgScDarkZoneNewEquip, GEBDHJECPCH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JJEHJCCKDGE>(AFKDMDMGOAJ.MsgScDarkZoneUpdateOther, KNMOBAHIFMG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MAJOJLLNMIE>(AFKDMDMGOAJ.MsgScDarkZoneStorageMove, EAAGNFHNFBB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MJFMNOENDGB>(AFKDMDMGOAJ.MsgScDarkZoneEquip, OGJFMOGIFIF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OEPDEGOLMGJ>(AFKDMDMGOAJ.MsgScDarkZoneBuyStorage, JFPFLBDLENH);
	}

	private void JIDJMOPIPHH(uint HIOLAOAHEHF, DOMPOBKPHAB ANDADMGLADH, List<DOMPOBKPHAB> BHPNAHLMIHE)
	{
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_0007: ldloc 1 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ >= /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ == /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (byte)/*Error near IL_0015: Stack underflow*/;
		/*Error near IL_0015: Invalid metadata token for ldtoken instruction.*/;
	}
}

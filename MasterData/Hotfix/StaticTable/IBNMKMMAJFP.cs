using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using UnityEngine;

public sealed class IBNMKMMAJFP : FNJFJGIKAEC, IMessage<IBNMKMMAJFP>, IMessage, IEquatable<IBNMKMMAJFP>, IDeepCloneable<IBNMKMMAJFP>, OCKHJIPBLAO
{
	public class INNIMLJKNEI
	{
		[CompilerGenerated]
		private readonly uint ICIGOHPMJCH__BackingField;

		[CompilerGenerated]
		private readonly uint HNDJJNHEINL__BackingField;

		[CompilerGenerated]
		private readonly uint CDAPGBKKNFH__BackingField;

		public int[] IJEMFFMFAEG;

		public uint PEAEDOEIBJF;

		public MFOJJAOKJJP AFOCPCDEJLM;

		public uint OMAGEDCLDGI
		{
			[CompilerGenerated]
			get
			{
				return ICIGOHPMJCH__BackingField;
			}
		}

		public uint AEIFCINLOOK
		{
			[CompilerGenerated]
			get
			{
				return HNDJJNHEINL__BackingField;
			}
		}

		public uint KEJKPPPBHGJ
		{
			[CompilerGenerated]
			get
			{
				return CDAPGBKKNFH__BackingField;
			}
		}

		public INNIMLJKNEI(IReadOnlyList<string> FJOHFBDLKDH)
		{
			AFOCPCDEJLM = new MFOJJAOKJJP(FJOHFBDLKDH);
			string[] array = FJOHFBDLKDH.get_Item(FJOHFBDLKDH.Count - 1).DJBJBDBOEHC(FOLNGIKNDAM.DLOCGCPIOLD);
			if (array.Length >= 3)
			{
				ICIGOHPMJCH__BackingField = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array[0].BBIDCLOJABF());
				HNDJJNHEINL__BackingField = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array[2].BBIDCLOJABF());
				CDAPGBKKNFH__BackingField = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array[1].BBIDCLOJABF());
				IJEMFFMFAEG = ((array.Length <= 3) ? null : ((!string.IsNullOrEmpty(array[3])) ? array[3].MNPKAMFPDKC(FOLNGIKNDAM.GLJPJKMCGDD) : null));
				PEAEDOEIBJF = ((array.Length > 4) ? ((!string.IsNullOrEmpty(array[4])) ? ((uint)OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array[4].BBIDCLOJABF())) : 0u) : 0u);
			}
		}
	}

	public class GDCEDLHOANM
	{
		[CompilerGenerated]
		private readonly uint ICIGOHPMJCH__BackingField;

		[CompilerGenerated]
		private readonly uint HNDJJNHEINL__BackingField;

		[CompilerGenerated]
		private readonly uint GAEPKAHEKPH__BackingField;

		[CompilerGenerated]
		private readonly uint ANPIKNHAJLD__BackingField;

		public ELOBBBBMOCF NOFGKCBNIFA;

		public uint OMAGEDCLDGI
		{
			[CompilerGenerated]
			get
			{
				return ICIGOHPMJCH__BackingField;
			}
		}

		public uint AEIFCINLOOK
		{
			[CompilerGenerated]
			get
			{
				return HNDJJNHEINL__BackingField;
			}
		}

		public uint MOMEFAKPFBL
		{
			[CompilerGenerated]
			get
			{
				return GAEPKAHEKPH__BackingField;
			}
		}

		public uint GCBGJAJCCPK
		{
			[CompilerGenerated]
			get
			{
				return ANPIKNHAJLD__BackingField;
			}
		}

		public GDCEDLHOANM(IReadOnlyList<string> FJOHFBDLKDH)
		{
			NOFGKCBNIFA = new ELOBBBBMOCF(FJOHFBDLKDH);
			string[] array = FJOHFBDLKDH.get_Item(FJOHFBDLKDH.Count - 1).DJBJBDBOEHC(FOLNGIKNDAM.DLOCGCPIOLD);
			ANPIKNHAJLD__BackingField = ((array.Length != 0) ? OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array[0].BBIDCLOJABF()) : 0u);
			HNDJJNHEINL__BackingField = ((array.Length > 1) ? OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array[1].BBIDCLOJABF()) : 0u);
			GAEPKAHEKPH__BackingField = ((array.Length > 2) ? OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array[2].BBIDCLOJABF()) : 0u);
			ICIGOHPMJCH__BackingField = ((array.Length > 3) ? OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array[3].BBIDCLOJABF()) : 0u);
		}
	}

	public class GBEMNHLNBDK
	{
		public uint KBGCNIJHENM;

		public StageSide KOPPHAHIDMB;

		public int[] NPDIPFDFGOF;

		public GBEMNHLNBDK(IReadOnlyList<string> DNEJCODONNC)
		{
			KBGCNIJHENM = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(DNEJCODONNC.get_Item(0).BBIDCLOJABF());
			KOPPHAHIDMB = (StageSide)OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(DNEJCODONNC.get_Item(1).BBIDCLOJABF());
			NPDIPFDFGOF = DNEJCODONNC.get_Item(2).MNPKAMFPDKC(FOLNGIKNDAM.DLOCGCPIOLD);
		}
	}

	public class IDPNGMPJEHL
	{
		public readonly bool ANHLFPOOFGP;

		public readonly int ILFGOGHHKPC;

		public readonly int PNOFJDBAJCD;

		public readonly int KGJAKHHMPOA;

		public readonly int[] EGAFDJFONOF;

		public IDPNGMPJEHL(IReadOnlyList<string> FJOHFBDLKDH)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			if (FJOHFBDLKDH.Count > 0)
			{
				ANHLFPOOFGP = FJOHFBDLKDH.get_Item(0) == "1";
			}
			if (FJOHFBDLKDH.Count > 1)
			{
				int.TryParse(FJOHFBDLKDH.get_Item(1), out ILFGOGHHKPC);
			}
			if (FJOHFBDLKDH.Count > 2)
			{
				int.TryParse(FJOHFBDLKDH.get_Item(2), NumberStyles.Integer, invariantCulture, out PNOFJDBAJCD);
			}
			if (FJOHFBDLKDH.Count > 3)
			{
				int.TryParse(FJOHFBDLKDH.get_Item(3), NumberStyles.Integer, invariantCulture, out KGJAKHHMPOA);
			}
			if (FJOHFBDLKDH.Count > 4 && !string.IsNullOrEmpty(FJOHFBDLKDH.get_Item(4)))
			{
				string[] array = FJOHFBDLKDH.get_Item(4).Split(',');
				EGAFDJFONOF = new int[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					int.TryParse(array[i], out EGAFDJFONOF[i]);
				}
			}
			else
			{
				EGAFDJFONOF = Array.Empty<int>();
			}
		}
	}

	public class NGMAMFFAPMD
	{
		public uint[] NPDIPFDFGOF;

		public StageSide LBIEPBFLNCM;

		public uint[] HLIKEOCCDGP;

		public int[] CMDGMMELLEP;

		public bool AEKILGKJONB;

		public bool BAJPEDKJCEF;

		public NGMAMFFAPMD(IReadOnlyList<string> FJOHFBDLKDH)
		{
			string[] array = FJOHFBDLKDH.get_Item(0).Split(PEEMHCPJLHL);
			NPDIPFDFGOF = new uint[array.Length];
			for (int i = 0; i < NPDIPFDFGOF.Length; i++)
			{
				NPDIPFDFGOF[i] = uint.Parse(array[i]);
			}
			LBIEPBFLNCM = (StageSide)int.Parse(FJOHFBDLKDH.get_Item(1));
			if (!string.IsNullOrEmpty(FJOHFBDLKDH.get_Item(2)))
			{
				string[] array2 = FJOHFBDLKDH.get_Item(2).Split(PEEMHCPJLHL);
				HLIKEOCCDGP = new uint[array2.Length];
				for (int j = 0; j < HLIKEOCCDGP.Length; j++)
				{
					HLIKEOCCDGP[j] = uint.Parse(array2[j]);
				}
			}
			if (FJOHFBDLKDH.Count >= 4 && !string.IsNullOrEmpty(FJOHFBDLKDH.get_Item(3)))
			{
				string[] array3 = FJOHFBDLKDH.get_Item(3).Split(PEEMHCPJLHL);
				CMDGMMELLEP = new int[array3.Length];
				for (int k = 0; k < CMDGMMELLEP.Length; k++)
				{
					CMDGMMELLEP[k] = int.Parse(array3[k]);
				}
			}
			if (FJOHFBDLKDH.Count >= 5)
			{
				string text = FJOHFBDLKDH.get_Item(4);
				AEKILGKJONB = text == "1";
			}
			if (FJOHFBDLKDH.Count >= 6)
			{
				string text2 = FJOHFBDLKDH.get_Item(5);
				BAJPEDKJCEF = text2 == "1";
			}
		}
	}

	public class PKHPBLOBLMI
	{
		[CompilerGenerated]
		private readonly string ECOAFBCCNKB__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<int> KPDPAAJFPFD__BackingField;

		[CompilerGenerated]
		private readonly StageSide GBDHONCAJFP__BackingField;

		public string OPGMMCKPDLJ
		{
			[CompilerGenerated]
			get
			{
				return ECOAFBCCNKB__BackingField;
			}
		}

		public IReadOnlyList<int> GIEAGOLMEPE
		{
			[CompilerGenerated]
			get
			{
				return KPDPAAJFPFD__BackingField;
			}
		}

		public StageSide PLJIPABKMOM
		{
			[CompilerGenerated]
			get
			{
				return GBDHONCAJFP__BackingField;
			}
		}

		public PKHPBLOBLMI(IReadOnlyList<string> PGIPMEOFHPM)
		{
			string[] array = PGIPMEOFHPM.get_Item(0).Split(PEEMHCPJLHL);
			int[] array2 = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = int.Parse(array[i]);
			}
			KPDPAAJFPFD__BackingField = array2;
			GBDHONCAJFP__BackingField = (StageSide)int.Parse(PGIPMEOFHPM.get_Item(1));
			ECOAFBCCNKB__BackingField = PGIPMEOFHPM.get_Item(2);
		}
	}

	public class KBPFLJHMNFI
	{
		[CompilerGenerated]
		private readonly bool FFEEPKDFLME__BackingField;

		public bool IIEHPICFDKD
		{
			[CompilerGenerated]
			get
			{
				return FFEEPKDFLME__BackingField;
			}
		}

		public KBPFLJHMNFI(string CHLOOJCBMLD)
		{
			FFEEPKDFLME__BackingField = bool.Parse(CHLOOJCBMLD);
		}
	}

	public class LADIGGBKBJF
	{
		[CompilerGenerated]
		private readonly int GAEPKAHEKPH__BackingField;

		[CompilerGenerated]
		private readonly float AJNEENIKKLC__BackingField;

		public int MOMEFAKPFBL
		{
			[CompilerGenerated]
			get
			{
				return GAEPKAHEKPH__BackingField;
			}
		}

		public float KNFNBBNAKGA
		{
			[CompilerGenerated]
			get
			{
				return AJNEENIKKLC__BackingField;
			}
		}

		public LADIGGBKBJF(IReadOnlyList<string> FJOHFBDLKDH)
		{
			GAEPKAHEKPH__BackingField = int.Parse(FJOHFBDLKDH.get_Item(0));
			if (FJOHFBDLKDH.Count > 1 && !string.IsNullOrEmpty(FJOHFBDLKDH.get_Item(1)))
			{
				AJNEENIKKLC__BackingField = float.Parse(FJOHFBDLKDH.get_Item(1));
			}
			else
			{
				AJNEENIKKLC__BackingField = 0f;
			}
		}
	}

	public class AFDMOGIGLLA
	{
		[CompilerGenerated]
		private readonly uint OBPDOOLIMLI__BackingField;

		[CompilerGenerated]
		private readonly IICEDEAPOKO CBOIHHKHJEP__BackingField;

		[CompilerGenerated]
		private readonly int NEEBBMGPBFL__BackingField;

		public uint IJNFOGCCCBH
		{
			[CompilerGenerated]
			get
			{
				return OBPDOOLIMLI__BackingField;
			}
		}

		public IICEDEAPOKO BDECDKOIEJO
		{
			[CompilerGenerated]
			get
			{
				return CBOIHHKHJEP__BackingField;
			}
		}

		public int DNKINNAGKKE
		{
			[CompilerGenerated]
			get
			{
				return NEEBBMGPBFL__BackingField;
			}
		}

		public AFDMOGIGLLA(IReadOnlyList<string> FJOHFBDLKDH, IBNMKMMAJFP DMLAAAJAFLL)
		{
			if (FJOHFBDLKDH.Count > 0)
			{
				if (uint.TryParse(FJOHFBDLKDH.get_Item(0), out var result))
				{
					OBPDOOLIMLI__BackingField = result;
				}
				if (int.TryParse(FJOHFBDLKDH.get_Item(1), out var result2))
				{
					CBOIHHKHJEP__BackingField = (IICEDEAPOKO)result2;
				}
				if (int.TryParse(FJOHFBDLKDH.get_Item(2), out var result3))
				{
					NEEBBMGPBFL__BackingField = result3;
				}
			}
			else
			{
				NKPCJIMOOLG.HCACLDKOOCC($"StepChangeData parameter parse error, count of arg is 0, Id:{DMLAAAJAFLL.IHCHOJFOAAJ} type:{DMLAAAJAFLL.PAPJDGEPNMB} args:{DMLAAAJAFLL.FJOHFBDLKDH}");
			}
		}
	}

	public class DAMNAHFEPDJ
	{
		public enum MMBMHHPCDJJ
		{
			EventOpen,
			EventClose,
			EventComplete
		}

		[CompilerGenerated]
		private readonly MMBMHHPCDJJ EBJCDOFEKOE__BackingField;

		[CompilerGenerated]
		private readonly IONEIKALINB DEJPHOOOPDF__BackingField;

		[CompilerGenerated]
		private readonly uint OBPDOOLIMLI__BackingField;

		[CompilerGenerated]
		private readonly OLDDNFCCPKO LBONPKMCFJB__BackingField;

		[CompilerGenerated]
		private readonly int KNNGMACMMON__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<uint> EDCMKDNHNOD__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<uint> OPPALKEBMLA__BackingField;

		[CompilerGenerated]
		private readonly bool DONDIHOIMPM__BackingField;

		[CompilerGenerated]
		private readonly bool FNGJOEJOHMM__BackingField;

		[CompilerGenerated]
		private readonly int GAEPKAHEKPH__BackingField;

		[CompilerGenerated]
		private readonly int COAMAPCFODM__BackingField;

		public MMBMHHPCDJJ JJEIJPAPPME
		{
			[CompilerGenerated]
			get
			{
				return EBJCDOFEKOE__BackingField;
			}
		}

		public IONEIKALINB LGDLOANHHGP
		{
			[CompilerGenerated]
			get
			{
				return DEJPHOOOPDF__BackingField;
			}
		}

		public uint IJNFOGCCCBH
		{
			[CompilerGenerated]
			get
			{
				return OBPDOOLIMLI__BackingField;
			}
		}

		public OLDDNFCCPKO OGBLPOGMMJM
		{
			[CompilerGenerated]
			get
			{
				return LBONPKMCFJB__BackingField;
			}
		}

		public int OAODMLDKENE
		{
			[CompilerGenerated]
			get
			{
				return KNNGMACMMON__BackingField;
			}
		}

		public IReadOnlyList<uint> PIHEALLNNCE
		{
			[CompilerGenerated]
			get
			{
				return EDCMKDNHNOD__BackingField;
			}
		}

		public IReadOnlyList<uint> KAADKBPOBHG
		{
			[CompilerGenerated]
			get
			{
				return OPPALKEBMLA__BackingField;
			}
		}

		public bool KFIAGNPLIPM
		{
			[CompilerGenerated]
			get
			{
				return DONDIHOIMPM__BackingField;
			}
		}

		public bool JBFGMJDJNDC
		{
			[CompilerGenerated]
			get
			{
				return FNGJOEJOHMM__BackingField;
			}
		}

		public int MOMEFAKPFBL
		{
			[CompilerGenerated]
			get
			{
				return GAEPKAHEKPH__BackingField;
			}
		}

		public int NFDCOAEOEHC
		{
			[CompilerGenerated]
			get
			{
				return COAMAPCFODM__BackingField;
			}
		}

		public int EFJLNDJBHLM()
		{
			if (LGDLOANHHGP == IONEIKALINB.ShowCount && OAODMLDKENE != 0)
			{
				return LKPKEOCIFAI.KFNEPGLMAID.GetDataById(OAODMLDKENE).KFEFLBLFLHH;
			}
			return 0;
		}

		public DAMNAHFEPDJ(IReadOnlyList<string> FJOHFBDLKDH)
		{
			EBJCDOFEKOE__BackingField = (MMBMHHPCDJJ)int.Parse(FJOHFBDLKDH.get_Item(0));
			DEJPHOOOPDF__BackingField = (IONEIKALINB)int.Parse(FJOHFBDLKDH.get_Item(1));
			OBPDOOLIMLI__BackingField = uint.Parse(FJOHFBDLKDH.get_Item(2));
			LBONPKMCFJB__BackingField = (OLDDNFCCPKO)int.Parse(FJOHFBDLKDH.get_Item(3));
			KNNGMACMMON__BackingField = int.Parse(FJOHFBDLKDH.get_Item(4));
			DONDIHOIMPM__BackingField = int.Parse(FJOHFBDLKDH.get_Item(5)) == 1;
			if (!string.IsNullOrEmpty(FJOHFBDLKDH.get_Item(6)))
			{
				string[] array = FJOHFBDLKDH.get_Item(6).Split(PEEMHCPJLHL);
				List<uint> list = new List<uint>();
				for (int i = 0; i < array.Length; i++)
				{
					if (uint.TryParse(array[i], out var result))
					{
						list.Add(result);
					}
				}
				OPPALKEBMLA__BackingField = list;
			}
			else
			{
				OPPALKEBMLA__BackingField = Array.Empty<uint>();
			}
			if (!string.IsNullOrEmpty(FJOHFBDLKDH.get_Item(7)))
			{
				string[] array2 = FJOHFBDLKDH.get_Item(7).Split(PEEMHCPJLHL);
				List<uint> list2 = new List<uint>();
				for (int j = 0; j < array2.Length; j++)
				{
					if (uint.TryParse(array2[j], out var result2))
					{
						list2.Add(result2);
					}
				}
				EDCMKDNHNOD__BackingField = list2;
			}
			else
			{
				EDCMKDNHNOD__BackingField = Array.Empty<uint>();
			}
			FNGJOEJOHMM__BackingField = FJOHFBDLKDH.Count > 8 && int.Parse(FJOHFBDLKDH.get_Item(8)) == 1;
			GAEPKAHEKPH__BackingField = ((FJOHFBDLKDH.Count > 9) ? int.Parse(FJOHFBDLKDH.get_Item(9)) : 0);
			COAMAPCFODM__BackingField = ((FJOHFBDLKDH.Count > 10) ? int.Parse(FJOHFBDLKDH.get_Item(10)) : 0);
		}
	}

	public class JLMPFEOOKNM
	{
		[CompilerGenerated]
		private readonly long LIOODFKHOOP__BackingField;

		[CompilerGenerated]
		private readonly uint OLJJJHBFKGM__BackingField;

		public long NJEHAKGMJBJ
		{
			[CompilerGenerated]
			get
			{
				return LIOODFKHOOP__BackingField;
			}
		}

		public uint DMHCKOJOPNN
		{
			[CompilerGenerated]
			get
			{
				return OLJJJHBFKGM__BackingField;
			}
		}

		public JLMPFEOOKNM(IReadOnlyList<string> FJOHFBDLKDH)
		{
			LIOODFKHOOP__BackingField = long.Parse(FJOHFBDLKDH.get_Item(0));
			if (FJOHFBDLKDH.Count > 1)
			{
				OLJJJHBFKGM__BackingField = uint.Parse(FJOHFBDLKDH.get_Item(1));
			}
			else
			{
				OLJJJHBFKGM__BackingField = 0u;
			}
		}
	}

	public class OCAPIOALDNM
	{
		[CompilerGenerated]
		private readonly uint FLPPIENBJGF__BackingField;

		[CompilerGenerated]
		private readonly uint DHIEGBDGPAP__BackingField;

		public uint FDJLMEEHFKF
		{
			[CompilerGenerated]
			get
			{
				return FLPPIENBJGF__BackingField;
			}
		}

		public uint JEPIDDBKLIN
		{
			[CompilerGenerated]
			get
			{
				return DHIEGBDGPAP__BackingField;
			}
		}

		public OCAPIOALDNM(IReadOnlyList<string> FJOHFBDLKDH)
		{
			FLPPIENBJGF__BackingField = uint.Parse(FJOHFBDLKDH.get_Item(0));
			DHIEGBDGPAP__BackingField = uint.Parse(FJOHFBDLKDH.get_Item(1));
		}
	}

	public class EGPGKAAFLDA
	{
		[CompilerGenerated]
		private readonly int LGFDBPGBCHC__BackingField;

		[CompilerGenerated]
		private readonly int OANCPGJEEAP__BackingField;

		[CompilerGenerated]
		private readonly string IHKDAIGCDIC__BackingField;

		public int KBBDPNMKGOK
		{
			[CompilerGenerated]
			get
			{
				return LGFDBPGBCHC__BackingField;
			}
		}

		public int NLOJPPOEBLE
		{
			[CompilerGenerated]
			get
			{
				return OANCPGJEEAP__BackingField;
			}
		}

		public string NPPGHOAFLHF
		{
			[CompilerGenerated]
			get
			{
				return IHKDAIGCDIC__BackingField;
			}
		}

		public EGPGKAAFLDA(IReadOnlyList<string> FJOHFBDLKDH)
		{
			LGFDBPGBCHC__BackingField = int.Parse(FJOHFBDLKDH.get_Item(0));
			OANCPGJEEAP__BackingField = int.Parse(FJOHFBDLKDH.get_Item(1));
			IHKDAIGCDIC__BackingField = FJOHFBDLKDH.get_Item(2);
		}
	}

	public class POIJMDPNAKH
	{
		[CompilerGenerated]
		private readonly bool HFBELHAFNPA__BackingField;

		public bool BLKKMEFHGAC
		{
			[CompilerGenerated]
			get
			{
				return HFBELHAFNPA__BackingField;
			}
		}

		public POIJMDPNAKH(string CHLOOJCBMLD)
		{
			if (!bool.TryParse(CHLOOJCBMLD, out var result))
			{
				result = false;
			}
			HFBELHAFNPA__BackingField = result;
		}
	}

	public class OFAKFNJCJNJ
	{
		[CompilerGenerated]
		private readonly IReadOnlyList<int> CEJAJEOGDAL__BackingField;

		[CompilerGenerated]
		private readonly bool PADOGMCEDMG__BackingField;

		public IReadOnlyList<int> BJHCINKIEBB
		{
			[CompilerGenerated]
			get
			{
				return CEJAJEOGDAL__BackingField;
			}
		}

		public bool OPBFJDLPIAP
		{
			[CompilerGenerated]
			get
			{
				return PADOGMCEDMG__BackingField;
			}
		}

		public OFAKFNJCJNJ(IReadOnlyList<string> FJOHFBDLKDH)
		{
			string[] array = FJOHFBDLKDH.get_Item(0).Split(PEEMHCPJLHL);
			int[] array2 = new int[array.Length];
			if (array2 == null)
			{
				throw new ArgumentNullException("group");
			}
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array[i].BBIDCLOJABF());
			}
			CEJAJEOGDAL__BackingField = array2;
			int num = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(FJOHFBDLKDH.get_Item(1).BBIDCLOJABF());
			PADOGMCEDMG__BackingField = num == 1;
		}
	}

	public class DFPDKHOOKMJ
	{
		public readonly int KDBPKNFMCPI;

		public readonly uint BCGNEJGHNHL;

		public DFPDKHOOKMJ(IReadOnlyList<string> FJOHFBDLKDH, uint GHOANJEJADK)
		{
			if (FJOHFBDLKDH.Count < 2)
			{
				KDBPKNFMCPI = 0;
				BCGNEJGHNHL = 0u;
				NKPCJIMOOLG.HCACLDKOOCC($"天气参数填写错误 Stage_Event表id:{GHOANJEJADK}");
			}
			else
			{
				KDBPKNFMCPI = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(FJOHFBDLKDH.get_Item(0).BBIDCLOJABF());
				BCGNEJGHNHL = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(FJOHFBDLKDH.get_Item(1).BBIDCLOJABF());
			}
		}
	}

	public class ABBJBMNGJDF
	{
		public readonly bool FOEENGOJFOJ;

		public ABBJBMNGJDF(IReadOnlyList<string> FJOHFBDLKDH, uint GHOANJEJADK)
		{
			if (FJOHFBDLKDH.Count == 1)
			{
				FOEENGOJFOJ = int.TryParse(FJOHFBDLKDH.get_Item(0), out var result) && result == 0;
			}
		}
	}

	public class MMCLHPNCOOG
	{
		public readonly uint JMMBCAFFMFE;

		public readonly string GPCAEFFCAME;

		public int PBFGECDLNAH;

		public int DGDEOGCLBBF;

		public MMCLHPNCOOG(IReadOnlyList<string> FJOHFBDLKDH, uint GHOANJEJADK)
		{
			if (FJOHFBDLKDH.Count == 4)
			{
				uint.TryParse(FJOHFBDLKDH.get_Item(0), out JMMBCAFFMFE);
				GPCAEFFCAME = FJOHFBDLKDH.get_Item(1);
				int.TryParse(FJOHFBDLKDH.get_Item(2), out PBFGECDLNAH);
				int.TryParse(FJOHFBDLKDH.get_Item(3), out DGDEOGCLBBF);
			}
		}
	}

	public class OPDIKKGOFFJ
	{
		[CompilerGenerated]
		private readonly string DCGNEPIKOJO__BackingField;

		[CompilerGenerated]
		private readonly bool NJMBNHBOLAK__BackingField;

		[CompilerGenerated]
		private readonly bool HFBELHAFNPA__BackingField;

		public string HIMPACHIBPG
		{
			[CompilerGenerated]
			get
			{
				return DCGNEPIKOJO__BackingField;
			}
		}

		public bool AEICEFFJCMP
		{
			[CompilerGenerated]
			get
			{
				return NJMBNHBOLAK__BackingField;
			}
		}

		public bool BLKKMEFHGAC
		{
			[CompilerGenerated]
			get
			{
				return HFBELHAFNPA__BackingField;
			}
		}

		public OPDIKKGOFFJ(IReadOnlyList<string> KFNJACGKHIN)
		{
			if (KFNJACGKHIN.Count > 2)
			{
				DCGNEPIKOJO__BackingField = KFNJACGKHIN.get_Item(0);
				NJMBNHBOLAK__BackingField = bool.Parse(KFNJACGKHIN.get_Item(1));
				HFBELHAFNPA__BackingField = bool.Parse(KFNJACGKHIN.get_Item(2));
			}
			else if (KFNJACGKHIN.Count > 1)
			{
				DCGNEPIKOJO__BackingField = KFNJACGKHIN.get_Item(0);
				NJMBNHBOLAK__BackingField = bool.Parse(KFNJACGKHIN.get_Item(1));
				HFBELHAFNPA__BackingField = false;
			}
			else
			{
				DCGNEPIKOJO__BackingField = KFNJACGKHIN.get_Item(0);
				HFBELHAFNPA__BackingField = false;
			}
		}
	}

	public class KKEEFOJFHGD
	{
		[CompilerGenerated]
		private readonly string PGOHMDJFGMD__BackingField;

		[CompilerGenerated]
		private readonly bool DCIKEKEKELK__BackingField;

		[CompilerGenerated]
		private readonly bool KGMMLKGANHH__BackingField;

		[CompilerGenerated]
		private readonly bool GPFBGOLEKND__BackingField;

		[CompilerGenerated]
		private readonly bool EJDNMCDIMMD__BackingField;

		[CompilerGenerated]
		private readonly bool HEHOPGNFGAF__BackingField;

		[CompilerGenerated]
		private readonly float ONAHPEMCDJE__BackingField;

		[CompilerGenerated]
		private readonly bool CEAPNCEKJLK__BackingField;

		[CompilerGenerated]
		private readonly float NIHCGHCOAAC__BackingField;

		[CompilerGenerated]
		private readonly bool FGPFLAAJEKL__BackingField;

		public string KEANBCBPLPL
		{
			[CompilerGenerated]
			get
			{
				return PGOHMDJFGMD__BackingField;
			}
		}

		public bool DGFNHEKFACP
		{
			[CompilerGenerated]
			get
			{
				return DCIKEKEKELK__BackingField;
			}
		}

		public bool IFNKLPDPKEG
		{
			[CompilerGenerated]
			get
			{
				return KGMMLKGANHH__BackingField;
			}
		}

		public bool LNKBKEHFAHO
		{
			[CompilerGenerated]
			get
			{
				return GPFBGOLEKND__BackingField;
			}
		}

		public bool KABGAABNLHP
		{
			[CompilerGenerated]
			get
			{
				return EJDNMCDIMMD__BackingField;
			}
		}

		public bool IAACHIEJFBH
		{
			[CompilerGenerated]
			get
			{
				return HEHOPGNFGAF__BackingField;
			}
		}

		public float GFHOBGIGHBO
		{
			[CompilerGenerated]
			get
			{
				return ONAHPEMCDJE__BackingField;
			}
		}

		public bool JKJPFOAMOOL
		{
			[CompilerGenerated]
			get
			{
				return CEAPNCEKJLK__BackingField;
			}
		}

		public float IFGLAANDEND
		{
			[CompilerGenerated]
			get
			{
				return NIHCGHCOAAC__BackingField;
			}
		}

		public bool JDIGLONJIOA
		{
			[CompilerGenerated]
			get
			{
				return FGPFLAAJEKL__BackingField;
			}
		}

		public KKEEFOJFHGD(IReadOnlyList<string> FJOHFBDLKDH)
		{
			PGOHMDJFGMD__BackingField = FJOHFBDLKDH.get_Item(0);
			DCIKEKEKELK__BackingField = string.Equals(FJOHFBDLKDH.get_Item(1), "True");
			KGMMLKGANHH__BackingField = string.Equals(FJOHFBDLKDH.get_Item(2), "True");
			GPFBGOLEKND__BackingField = FJOHFBDLKDH.Count > 3 && string.Equals(FJOHFBDLKDH.get_Item(3), "True");
			EJDNMCDIMMD__BackingField = FJOHFBDLKDH.Count > 4 && string.Equals(FJOHFBDLKDH.get_Item(4), "True");
			HEHOPGNFGAF__BackingField = FJOHFBDLKDH.Count > 5 && string.Equals(FJOHFBDLKDH.get_Item(5), "True");
			float result = 0f;
			if (FJOHFBDLKDH.Count > 6)
			{
				float.TryParse(FJOHFBDLKDH.get_Item(6), out result);
			}
			ONAHPEMCDJE__BackingField = Math.Max(result, 1.5f);
			CEAPNCEKJLK__BackingField = FJOHFBDLKDH.Count > 7 && string.Equals(FJOHFBDLKDH.get_Item(7), "True");
			FGPFLAAJEKL__BackingField = FJOHFBDLKDH.Count > 8 && string.Equals(FJOHFBDLKDH.get_Item(8), "True");
			if (FJOHFBDLKDH.Count > 8 && float.TryParse(FJOHFBDLKDH.get_Item(6), out var result2))
			{
				NIHCGHCOAAC__BackingField = result2;
			}
		}
	}

	public class NODODKHPCEJ
	{
		[CompilerGenerated]
		private readonly bool FFKBMBNIJEN__BackingField;

		[CompilerGenerated]
		private readonly List<uint> LDCPPEBOCFH__BackingField;

		public bool JNFINIOCLBP
		{
			[CompilerGenerated]
			get
			{
				return FFKBMBNIJEN__BackingField;
			}
		}

		public List<uint> FPAJHBHOGNN
		{
			[CompilerGenerated]
			get
			{
				return LDCPPEBOCFH__BackingField;
			}
		}

		public NODODKHPCEJ(IReadOnlyList<string> FJOHFBDLKDH)
		{
			FFKBMBNIJEN__BackingField = bool.Parse(FJOHFBDLKDH.get_Item(0));
			if (FJOHFBDLKDH.Count >= 1)
			{
				string[] array = FJOHFBDLKDH.get_Item(1).Split(FOLNGIKNDAM.BMJKGGMKMKC);
				LDCPPEBOCFH__BackingField = new List<uint>();
				for (int i = 0; i < array.Length; i++)
				{
					FPAJHBHOGNN.Add(uint.Parse(array[i]));
				}
			}
		}
	}

	public class PBFOFGMAEPP
	{
		[CompilerGenerated]
		private List<uint> PIBBNLGHEJL__BackingField;

		public List<uint> OLDCFFCHHMK
		{
			[CompilerGenerated]
			get
			{
				return PIBBNLGHEJL__BackingField;
			}
			[CompilerGenerated]
			set
			{
				PIBBNLGHEJL__BackingField = value;
			}
		}

		public PBFOFGMAEPP()
		{
			OLDCFFCHHMK = new List<uint>();
		}
	}

	public class GAMJMPCPJDO
	{
		[CompilerGenerated]
		private readonly uint CLGDFNEACMB__BackingField;

		[CompilerGenerated]
		private readonly string LJMIDDLHMNF__BackingField;

		[CompilerGenerated]
		private readonly List<bool> BGHEBKGEFKC__BackingField;

		[CompilerGenerated]
		private readonly List<PBFOFGMAEPP> LCKJPMEMEEK__BackingField;

		public uint JEDDAKJPADI
		{
			[CompilerGenerated]
			get
			{
				return CLGDFNEACMB__BackingField;
			}
		}

		public string LFPLAOOIIHC
		{
			[CompilerGenerated]
			get
			{
				return LJMIDDLHMNF__BackingField;
			}
		}

		public List<bool> AMNMCAFEIHN
		{
			[CompilerGenerated]
			get
			{
				return BGHEBKGEFKC__BackingField;
			}
		}

		public List<PBFOFGMAEPP> JGOKOMHHCMK
		{
			[CompilerGenerated]
			get
			{
				return LCKJPMEMEEK__BackingField;
			}
		}

		public GAMJMPCPJDO(IReadOnlyList<string> FJOHFBDLKDH)
		{
			CLGDFNEACMB__BackingField = uint.Parse(FJOHFBDLKDH.get_Item(0));
			LJMIDDLHMNF__BackingField = FJOHFBDLKDH.get_Item(1);
			if (FJOHFBDLKDH.Count < 3)
			{
				return;
			}
			string[] array = FJOHFBDLKDH.get_Item(2).Split(FOLNGIKNDAM.BMJKGGMKMKC);
			LCKJPMEMEEK__BackingField = new List<PBFOFGMAEPP>();
			BGHEBKGEFKC__BackingField = new List<bool>();
			for (int i = 0; i < array.Length; i++)
			{
				JGOKOMHHCMK.Add(new PBFOFGMAEPP());
				string[] array2 = array[i].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
				AMNMCAFEIHN.Add(bool.Parse(array2[0]));
				string[] array3 = array2[1].Split(FOLNGIKNDAM.DLOCGCPIOLD);
				for (uint num = 0u; num < array3.Length; num++)
				{
					JGOKOMHHCMK.get_Item(i).OLDCFFCHHMK.Add(uint.Parse(array3[num]));
				}
			}
		}
	}

	public class HBGFHLGPNOL
	{
		[CompilerGenerated]
		private readonly uint BHCNJGKLPFA__BackingField;

		[CompilerGenerated]
		private readonly Vector3[] IOGBCEEIJIB__BackingField;

		[CompilerGenerated]
		private readonly bool JKKGFIKMJAF__BackingField;

		[CompilerGenerated]
		private readonly bool FJDDICMPPAP__BackingField;

		[CompilerGenerated]
		private readonly float KGAGDOHFKMD__BackingField;

		[CompilerGenerated]
		private readonly bool MFLMGBIBBNH__BackingField;

		[CompilerGenerated]
		private readonly float HILIFBKNPFB__BackingField;

		[CompilerGenerated]
		private readonly int[] NGODJGICGFD__BackingField;

		public uint FMCHAMCOODD
		{
			[CompilerGenerated]
			get
			{
				return BHCNJGKLPFA__BackingField;
			}
		}

		public Vector3[] OIGBHKDFKEI
		{
			[CompilerGenerated]
			get
			{
				return IOGBCEEIJIB__BackingField;
			}
		}

		public bool LAGIDPDMJEH
		{
			[CompilerGenerated]
			get
			{
				return JKKGFIKMJAF__BackingField;
			}
		}

		public bool EJIJDBJPIGF
		{
			[CompilerGenerated]
			get
			{
				return FJDDICMPPAP__BackingField;
			}
		}

		public float DEILIDDKFMJ
		{
			[CompilerGenerated]
			get
			{
				return KGAGDOHFKMD__BackingField;
			}
		}

		public bool ECJLFMNOMJF
		{
			[CompilerGenerated]
			get
			{
				return MFLMGBIBBNH__BackingField;
			}
		}

		public float NFGAFNGCBHL
		{
			[CompilerGenerated]
			get
			{
				return HILIFBKNPFB__BackingField;
			}
		}

		public int[] PCBBLBAGLCP
		{
			[CompilerGenerated]
			get
			{
				return NGODJGICGFD__BackingField;
			}
		}

		public HBGFHLGPNOL(IReadOnlyList<string> FJOHFBDLKDH)
		{
			BHCNJGKLPFA__BackingField = uint.Parse(FJOHFBDLKDH.get_Item(1));
			string text = FJOHFBDLKDH.get_Item(0);
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split(JCPGMGCIBNJ);
				NGODJGICGFD__BackingField = new int[array.Length];
				for (int i = 0; i < PCBBLBAGLCP.Length; i++)
				{
					PCBBLBAGLCP[i] = int.Parse(array[i]);
				}
			}
			else
			{
				NGODJGICGFD__BackingField = Array.Empty<int>();
			}
			JKKGFIKMJAF__BackingField = bool.Parse(FJOHFBDLKDH.get_Item(3));
			if (!string.IsNullOrEmpty(FJOHFBDLKDH.get_Item(2)))
			{
				string[] array2 = FJOHFBDLKDH.get_Item(2).Split(ELFKEBPIJPM);
				IOGBCEEIJIB__BackingField = new Vector3[array2.Length];
				for (int j = 0; j < OIGBHKDFKEI.Length; j++)
				{
					OIGBHKDFKEI[j] = array2[j].DABFGEAIMIC();
				}
			}
			if (FJOHFBDLKDH.Count >= 8)
			{
				FJDDICMPPAP__BackingField = bool.Parse(FJOHFBDLKDH.get_Item(4));
				KGAGDOHFKMD__BackingField = float.Parse(FJOHFBDLKDH.get_Item(5));
				MFLMGBIBBNH__BackingField = bool.Parse(FJOHFBDLKDH.get_Item(6));
				HILIFBKNPFB__BackingField = float.Parse(FJOHFBDLKDH.get_Item(7));
			}
		}
	}

	public class MFOJJAOKJJP
	{
		[CompilerGenerated]
		private readonly uint JGBJIGEBLIK__BackingField;

		[CompilerGenerated]
		private readonly int[] NGODJGICGFD__BackingField;

		[CompilerGenerated]
		private readonly Vector3[] CHFLFOODCAG__BackingField;

		[CompilerGenerated]
		private readonly bool JKKGFIKMJAF__BackingField;

		[CompilerGenerated]
		private readonly int CEPNFMGHCNK__BackingField;

		[CompilerGenerated]
		private readonly bool FDFGMEEKGCM__BackingField;

		[CompilerGenerated]
		private readonly int DOIHIBHAMDI__BackingField;

		[CompilerGenerated]
		private readonly string FADKFNJGJND__BackingField = string.Empty;

		public uint PKJAADNPLEP
		{
			[CompilerGenerated]
			get
			{
				return JGBJIGEBLIK__BackingField;
			}
		}

		public int[] PCBBLBAGLCP
		{
			[CompilerGenerated]
			get
			{
				return NGODJGICGFD__BackingField;
			}
		}

		public Vector3[] ICEOIIDLMPF
		{
			[CompilerGenerated]
			get
			{
				return CHFLFOODCAG__BackingField;
			}
		}

		public bool LAGIDPDMJEH
		{
			[CompilerGenerated]
			get
			{
				return JKKGFIKMJAF__BackingField;
			}
		}

		public int OMNICBGKLJK
		{
			[CompilerGenerated]
			get
			{
				return CEPNFMGHCNK__BackingField;
			}
		}

		public bool JDLLFEKBMKG
		{
			[CompilerGenerated]
			get
			{
				return FDFGMEEKGCM__BackingField;
			}
		}

		public int CJPAFMFODHK
		{
			[CompilerGenerated]
			get
			{
				return DOIHIBHAMDI__BackingField;
			}
		}

		public string BKOBGOMJOBA
		{
			[CompilerGenerated]
			get
			{
				return FADKFNJGJND__BackingField;
			}
		}

		public MFOJJAOKJJP(IReadOnlyList<string> FJOHFBDLKDH)
		{
			JGBJIGEBLIK__BackingField = uint.Parse(FJOHFBDLKDH.get_Item(1));
			string[] array = FJOHFBDLKDH.get_Item(0).Split(PEEMHCPJLHL);
			NGODJGICGFD__BackingField = new int[array.Length];
			for (int i = 0; i < PCBBLBAGLCP.Length; i++)
			{
				PCBBLBAGLCP[i] = int.Parse(array[i]);
			}
			if ((LKPKEOCIFAI.BCJLNMALBMP.GetDataById(PKJAADNPLEP, ignoreEmpty: true)?.PEHPKKFOKGN ?? 0) == 5)
			{
				if (FJOHFBDLKDH.Count < 6)
				{
					return;
				}
				string[] array2 = FJOHFBDLKDH.get_Item(5).Split(ELFKEBPIJPM);
				CHFLFOODCAG__BackingField = new Vector3[array2.Length - 1];
				for (int j = 0; j < array2.Length - 1; j++)
				{
					ICEOIIDLMPF[j] = array2[j + 1].DABFGEAIMIC();
				}
				if (FJOHFBDLKDH.Count < 7)
				{
					return;
				}
			}
			if (FJOHFBDLKDH.Count > 6 && int.TryParse(FJOHFBDLKDH.get_Item(6), out var result))
			{
				JKKGFIKMJAF__BackingField = result == 1;
			}
			if (FJOHFBDLKDH.Count > 7)
			{
				int.TryParse(FJOHFBDLKDH.get_Item(7), out var result2);
				CEPNFMGHCNK__BackingField = result2;
			}
			if (FJOHFBDLKDH.Count > 8)
			{
				int.TryParse(FJOHFBDLKDH.get_Item(8), out var result3);
				FDFGMEEKGCM__BackingField = result3 == 1;
			}
			if (FJOHFBDLKDH.Count > 9)
			{
				int.TryParse(FJOHFBDLKDH.get_Item(9), out var result4);
				DOIHIBHAMDI__BackingField = result4;
			}
			if (FJOHFBDLKDH.Count > 10)
			{
				FADKFNJGJND__BackingField = FJOHFBDLKDH.get_Item(10);
			}
		}
	}

	public class JLLMKFLJGLO
	{
		[CompilerGenerated]
		private readonly bool ANHNNMMJIBO__BackingField = true;

		[CompilerGenerated]
		private readonly bool JKKGFIKMJAF__BackingField = true;

		[CompilerGenerated]
		private readonly int FPPNEOLBJHI__BackingField;

		public bool DCGEGLPCJCF
		{
			[CompilerGenerated]
			get
			{
				return ANHNNMMJIBO__BackingField;
			}
		}

		public bool LAGIDPDMJEH
		{
			[CompilerGenerated]
			get
			{
				return JKKGFIKMJAF__BackingField;
			}
		}

		public int NEIPEIDOMFB
		{
			[CompilerGenerated]
			get
			{
				return FPPNEOLBJHI__BackingField;
			}
		}

		public JLLMKFLJGLO(IReadOnlyList<string> FJOHFBDLKDH)
		{
			if (FJOHFBDLKDH.Count <= 2)
			{
				return;
			}
			FPPNEOLBJHI__BackingField = int.Parse(FJOHFBDLKDH.get_Item(0));
			if (int.TryParse(FJOHFBDLKDH.get_Item(1), out var result))
			{
				if (result == 0)
				{
					ANHNNMMJIBO__BackingField = false;
				}
				else
				{
					ANHNNMMJIBO__BackingField = true;
				}
			}
			if (int.TryParse(FJOHFBDLKDH.get_Item(2), out var result2))
			{
				if (result2 == 0)
				{
					JKKGFIKMJAF__BackingField = false;
				}
				else
				{
					JKKGFIKMJAF__BackingField = true;
				}
			}
		}
	}

	public class GGBLENGFJIC
	{
		[CompilerGenerated]
		private readonly string[] PBKHPDCJGBK__BackingField;

		[CompilerGenerated]
		private readonly string[] AAJIKJLBPLN__BackingField;

		[CompilerGenerated]
		private readonly bool MJKDPPPGMJP__BackingField;

		[CompilerGenerated]
		private readonly Vector3[] CHFLFOODCAG__BackingField;

		[CompilerGenerated]
		private uint JGBJIGEBLIK__BackingField;

		public string[] PHOPMMCMJCI
		{
			[CompilerGenerated]
			get
			{
				return PBKHPDCJGBK__BackingField;
			}
		}

		public string[] DIPAJEKPJDK
		{
			[CompilerGenerated]
			get
			{
				return AAJIKJLBPLN__BackingField;
			}
		}

		public bool PHPIALPBGJA
		{
			[CompilerGenerated]
			get
			{
				return MJKDPPPGMJP__BackingField;
			}
		}

		public Vector3[] ICEOIIDLMPF
		{
			[CompilerGenerated]
			get
			{
				return CHFLFOODCAG__BackingField;
			}
		}

		public uint PKJAADNPLEP
		{
			[CompilerGenerated]
			get
			{
				return JGBJIGEBLIK__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				JGBJIGEBLIK__BackingField = value;
			}
		}

		public GGBLENGFJIC(IReadOnlyList<string> FJOHFBDLKDH)
		{
			PBKHPDCJGBK__BackingField = FJOHFBDLKDH.get_Item(0).Split(PEEMHCPJLHL);
			PKJAADNPLEP = uint.Parse(FJOHFBDLKDH.get_Item(1));
			AAJIKJLBPLN__BackingField = FJOHFBDLKDH.HEJGPLMDMNJ(7)?.Split(ELFKEBPIJPM);
			if ((LKPKEOCIFAI.BCJLNMALBMP.GetDataById(PKJAADNPLEP, ignoreEmpty: true)?.PEHPKKFOKGN ?? 0) == 5)
			{
				if (FJOHFBDLKDH.Count < 6)
				{
					NKPCJIMOOLG.HCACLDKOOCC($"关卡{this} 怪物出生配置了类型5【冲入作战区域】 args配置异常，无法解析 出生点位数据！");
					return;
				}
				string[] array = FJOHFBDLKDH.get_Item(5).Split(ELFKEBPIJPM);
				CHFLFOODCAG__BackingField = new Vector3[array.Length - 1];
				for (int i = 0; i < array.Length - 1; i++)
				{
					ICEOIIDLMPF[i] = array[i + 1].DABFGEAIMIC();
				}
				if (FJOHFBDLKDH.Count < 7)
				{
					NKPCJIMOOLG.HCACLDKOOCC($"关卡{this} 怪物出生配置了类型5【冲入作战区域】 args配置异常，无法解析 是否注视出生的怪物！");
					return;
				}
			}
			if (FJOHFBDLKDH.Count > 6 && int.TryParse(FJOHFBDLKDH.get_Item(6), out var result))
			{
				MJKDPPPGMJP__BackingField = result == 1;
			}
		}
	}

	public class CNKKEKKGPJJ
	{
		[CompilerGenerated]
		private readonly string[] PBKHPDCJGBK__BackingField;

		public string[] PHOPMMCMJCI
		{
			[CompilerGenerated]
			get
			{
				return PBKHPDCJGBK__BackingField;
			}
		}

		public CNKKEKKGPJJ(IReadOnlyList<string> FJOHFBDLKDH)
		{
			PBKHPDCJGBK__BackingField = FJOHFBDLKDH.get_Item(0).Split(PEEMHCPJLHL);
		}
	}

	public class ELOBBBBMOCF
	{
		[CompilerGenerated]
		private readonly int OHHOLDLKHFE__BackingField = 1;

		[CompilerGenerated]
		private readonly StageSide CEAKNLJDEBB__BackingField = StageSide.Player1;

		[CompilerGenerated]
		private readonly List<GEHLNJOEFPL> JHGBEJNEEFL__BackingField = new List<GEHLNJOEFPL>();

		public int MNAOCKNNLIP
		{
			[CompilerGenerated]
			get
			{
				return OHHOLDLKHFE__BackingField;
			}
		}

		public StageSide JEJDMNEDILC
		{
			[CompilerGenerated]
			get
			{
				return CEAKNLJDEBB__BackingField;
			}
		}

		public List<GEHLNJOEFPL> BNFCAIOMNKI
		{
			[CompilerGenerated]
			get
			{
				return JHGBEJNEEFL__BackingField;
			}
		}

		public ELOBBBBMOCF(IReadOnlyList<string> FJOHFBDLKDH)
		{
			string[] array = FJOHFBDLKDH.get_Item(0).Split(ELFKEBPIJPM);
			foreach (string text in array)
			{
				if (!string.IsNullOrEmpty(text) && !text.Equals(""))
				{
					GEHLNJOEFPL item = default;
					string[] array2 = text.Split(DFEBEPMOKGM);
					item.ADGAEJOCILH = uint.Parse(array2[0]);
					item.DONIJOKCEHD = int.Parse(array2[1]);
					if (array2.Length > 2)
					{
						string[] array3 = array2[2].Split(PEEMHCPJLHL);
						item.MICLJJNHJEA = new Vector2(int.Parse(array3[0]), int.Parse(array3[1]));
					}
					else
					{
						item.MICLJJNHJEA = Vector2.one;
					}
					BNFCAIOMNKI.Add(item);
				}
			}
			if (FJOHFBDLKDH.Count > 1)
			{
				string[] array4 = FJOHFBDLKDH.get_Item(1).Split(DFEBEPMOKGM);
				OHHOLDLKHFE__BackingField = int.Parse(array4[0]);
				CEAKNLJDEBB__BackingField = (StageSide)Enum.Parse(typeof(StageSide), array4[1]);
			}
		}
	}

	public class GNJAIIOBHBJ
	{
		[CompilerGenerated]
		private readonly int KMMDGHHPICL__BackingField;

		public int HJILKPAIKIP
		{
			[CompilerGenerated]
			get
			{
				return KMMDGHHPICL__BackingField;
			}
		}

		public GNJAIIOBHBJ(string FJOHFBDLKDH)
		{
			int.TryParse(FJOHFBDLKDH, out var result);
			KMMDGHHPICL__BackingField = result;
		}
	}

	public class OBKJOCAOOIK
	{
		[CompilerGenerated]
		private readonly int GGBKBFCNHJF__BackingField;

		[CompilerGenerated]
		private readonly int DJHOHBJKGHM__BackingField = -1;

		[CompilerGenerated]
		private readonly EDJAKPLCBOF NOIJPCKOFCP__BackingField;

		public int HEPBBMNLFKC
		{
			[CompilerGenerated]
			get
			{
				return GGBKBFCNHJF__BackingField;
			}
		}

		public int CFPBMLPGEHH
		{
			[CompilerGenerated]
			get
			{
				return DJHOHBJKGHM__BackingField;
			}
		}

		public EDJAKPLCBOF ILFMDHCHEIA
		{
			[CompilerGenerated]
			get
			{
				return NOIJPCKOFCP__BackingField;
			}
		}

		public OBKJOCAOOIK(IReadOnlyList<string> FJOHFBDLKDH, EDJAKPLCBOF ILFMDHCHEIA)
		{
			NOIJPCKOFCP__BackingField = ILFMDHCHEIA;
			GGBKBFCNHJF__BackingField = int.Parse(FJOHFBDLKDH.get_Item(0));
			if (ILFMDHCHEIA == EDJAKPLCBOF.StartTrigger)
			{
				DJHOHBJKGHM__BackingField = int.Parse(FJOHFBDLKDH.get_Item(1));
			}
		}
	}

	public class ABICDNALIEF
	{
		[CompilerGenerated]
		private readonly string DJJAMFKADNL__BackingField;

		[CompilerGenerated]
		private readonly bool DCIKEKEKELK__BackingField;

		[CompilerGenerated]
		private readonly bool FJDDICMPPAP__BackingField;

		[CompilerGenerated]
		private readonly float KGAGDOHFKMD__BackingField;

		[CompilerGenerated]
		private readonly bool MFLMGBIBBNH__BackingField;

		[CompilerGenerated]
		private readonly float HILIFBKNPFB__BackingField;

		[CompilerGenerated]
		private readonly uint HHJGFABEFJF__BackingField;

		[CompilerGenerated]
		private readonly bool PMDDKKNLDFF__BackingField;

		public string IFPFEPOKMOK
		{
			[CompilerGenerated]
			get
			{
				return DJJAMFKADNL__BackingField;
			}
		}

		public bool DGFNHEKFACP
		{
			[CompilerGenerated]
			get
			{
				return DCIKEKEKELK__BackingField;
			}
		}

		public bool EJIJDBJPIGF
		{
			[CompilerGenerated]
			get
			{
				return FJDDICMPPAP__BackingField;
			}
		}

		public float DEILIDDKFMJ
		{
			[CompilerGenerated]
			get
			{
				return KGAGDOHFKMD__BackingField;
			}
		}

		public bool ECJLFMNOMJF
		{
			[CompilerGenerated]
			get
			{
				return MFLMGBIBBNH__BackingField;
			}
		}

		public float NFGAFNGCBHL
		{
			[CompilerGenerated]
			get
			{
				return HILIFBKNPFB__BackingField;
			}
		}

		public uint EPIJGMPGNDG
		{
			[CompilerGenerated]
			get
			{
				return HHJGFABEFJF__BackingField;
			}
		}

		public bool MBBABFGIIPJ
		{
			[CompilerGenerated]
			get
			{
				return PMDDKKNLDFF__BackingField;
			}
		}

		public ABICDNALIEF(IReadOnlyList<string> FJOHFBDLKDH)
		{
			DJJAMFKADNL__BackingField = FJOHFBDLKDH.get_Item(0);
			DCIKEKEKELK__BackingField = bool.Parse(FJOHFBDLKDH.get_Item(1));
			FJDDICMPPAP__BackingField = bool.Parse(FJOHFBDLKDH.get_Item(2));
			KGAGDOHFKMD__BackingField = float.Parse(FJOHFBDLKDH.get_Item(3));
			MFLMGBIBBNH__BackingField = bool.Parse(FJOHFBDLKDH.get_Item(4));
			HILIFBKNPFB__BackingField = float.Parse(FJOHFBDLKDH.get_Item(5));
			HHJGFABEFJF__BackingField = uint.Parse(FJOHFBDLKDH.get_Item(6));
			PMDDKKNLDFF__BackingField = bool.Parse(FJOHFBDLKDH.get_Item(7));
		}
	}

	public class PCINPBBMBON
	{
		public uint NNJECBHICFN;

		public uint FIMGNCOJBGP;

		public StageSide KMPCGEKKDIH;

		public PCINPBBMBON(IReadOnlyList<string> FJOHFBDLKDH)
		{
			NNJECBHICFN = uint.Parse(FJOHFBDLKDH.get_Item(0));
			FIMGNCOJBGP = uint.Parse(FJOHFBDLKDH.get_Item(2));
			KMPCGEKKDIH = StageSide.Player1;
		}
	}

	public class NLFLEHBLBMP
	{
		public IFFCNBNDFLM HAGHJMAGIDM;

		public SpecialTargetTag DBIKILGHDOL;

		public FMGBEDBKIIL CJBAPNNGAIF;

		public int GNJNHGLEKFM;

		public StageSide GFCJFHNAIEK;

		public List<uint> MLLEMKFGHMM = new List<uint>();

		public NLFLEHBLBMP(IReadOnlyList<string> FJOHFBDLKDH)
		{
			HAGHJMAGIDM = (IFFCNBNDFLM)Enum.Parse(typeof(IFFCNBNDFLM), FJOHFBDLKDH.get_Item(0));
			DBIKILGHDOL = (SpecialTargetTag)Enum.Parse(typeof(SpecialTargetTag), FJOHFBDLKDH.get_Item(1));
			CJBAPNNGAIF = (FMGBEDBKIIL)Enum.Parse(typeof(FMGBEDBKIIL), FJOHFBDLKDH.get_Item(2));
			GNJNHGLEKFM = int.Parse(FJOHFBDLKDH.get_Item(3));
			GFCJFHNAIEK = (StageSide)Enum.Parse(typeof(StageSide), FJOHFBDLKDH.get_Item(4));
			string[] array = FJOHFBDLKDH.get_Item(FJOHFBDLKDH.Count - 1).Split(DFEBEPMOKGM);
			if (array.Length >= 2)
			{
				string[] array2 = array[1].Split(JCPGMGCIBNJ);
				for (int i = 0; i < array2.Length; i++)
				{
					if (uint.TryParse(array2[i], out var result))
					{
						MLLEMKFGHMM.Add(result);
					}
					else
					{
						NKPCJIMOOLG.HCACLDKOOCC("触发器中怪物组ID格式错误");
					}
				}
			}
			else
			{
				MLLEMKFGHMM = new List<uint> { 0u };
			}
		}
	}

	public class FEPDDOHKKGN
	{
		public int ABGDJFGFGCJ;

		public int[] FPGIDIECOIG;

		public FEPDDOHKKGN(IReadOnlyList<string> FJOHFBDLKDH)
		{
			string[] array = null;
			ABGDJFGFGCJ = int.Parse(FJOHFBDLKDH.get_Item(5));
			array = FJOHFBDLKDH.get_Item(6).Split(DFEBEPMOKGM)[0].Split(JCPGMGCIBNJ);
			FPGIDIECOIG = new int[array.Length];
			for (int i = 0; i < FPGIDIECOIG.Length; i++)
			{
				FPGIDIECOIG[i] = int.Parse(array[i]);
			}
		}
	}

	public class GEMELKOBENN
	{
		public int EIFKJBEHLMN = -1;

		public GEMELKOBENN(IReadOnlyList<string> FJOHFBDLKDH)
		{
			string[] array = FJOHFBDLKDH.get_Item(5).Split(DFEBEPMOKGM);
			EIFKJBEHLMN = int.Parse(array[0]);
		}
	}

	public class JCOCMCBFFBK
	{
		public DAMNAHFEPDJ.MMBMHHPCDJJ JJEIJPAPPME;

		public int IJNFOGCCCBH;

		public OLDDNFCCPKO OGBLPOGMMJM;

		public int OAODMLDKENE;

		public JCOCMCBFFBK(IReadOnlyList<string> FJOHFBDLKDH)
		{
			JJEIJPAPPME = (DAMNAHFEPDJ.MMBMHHPCDJJ)int.Parse(FJOHFBDLKDH.get_Item(0));
			IJNFOGCCCBH = int.Parse(FJOHFBDLKDH.get_Item(1));
			OGBLPOGMMJM = (OLDDNFCCPKO)int.Parse(FJOHFBDLKDH.get_Item(2));
			OAODMLDKENE = int.Parse(FJOHFBDLKDH.get_Item(3));
		}
	}

	public class DANLOELKDDB
	{
		public readonly uint[] PCBKIGJCBAP;

		public DANLOELKDDB(IReadOnlyList<string> FJOHFBDLKDH)
		{
			if (FJOHFBDLKDH.Count > 0 && !string.IsNullOrEmpty(FJOHFBDLKDH.get_Item(0)))
			{
				string[] array = FJOHFBDLKDH.get_Item(0).Split(PEEMHCPJLHL);
				PCBKIGJCBAP = new uint[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					uint.TryParse(array[i], out PCBKIGJCBAP[i]);
				}
			}
			else
			{
				PCBKIGJCBAP = Array.Empty<uint>();
			}
		}
	}

	private static readonly MessageParser<IBNMKMMAJFP> MMNJJHHIGGP = new MessageParser<IBNMKMMAJFP>(() => new IBNMKMMAJFP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int AMGKKNJMAGM = 4;

	private EDJAKPLCBOF JLJFIODDLKH;

	public const int KPKNHBOFNKJ = 5;

	private string ICBMAKDANBF = "";

	public const int KHJLDEGMBPK = 6;

	private uint NONADLJIBJH;

	public const int FMHHBKKAFKM = 7;

	private int LBKCDBMDFMD;

	public const int OHDCBLKOJKA = 8;

	private bool NICIDAINGCL;

	public const int KLBJHJAOALC = 9;

	private uint EGJMGLELBFB;

	public const int PKDFDIJEEFA = 10;

	private uint IONENONHGJA;

	public const int CAPHDJOGNOL = 11;

	private uint IAEBHEDPMEB;

	public const int JKJJOPNKFAG = 12;

	private uint ONEECDIENIN;

	public const int KLOGKGBDMDM = 13;

	private double JMNLKKJGCGH;

	public static readonly char[] DFEBEPMOKGM = new char[1] { '|' };

	public static readonly char[] PEEMHCPJLHL = new char[1] { ',' };

	public static readonly char[] JCPGMGCIBNJ = new char[1] { ':' };

	public static readonly char[] ELFKEBPIJPM = new char[1] { ';' };

	private string[] DJMJMIPEAHI;

	private string[] KEOGLFDGCCE;

	private string[] MKHMKDPBGPF;

	private string[] IDMBFNCKFNG;

	private KKEEFOJFHGD GIAEGFBCGJN;

	private OPDIKKGOFFJ OJOONALNMGG;

	private POIJMDPNAKH PEHNEDIPFNH;

	private EGPGKAAFLDA HILCFMNGGOB;

	private OCAPIOALDNM DMPFPHIFIKA;

	private OFAKFNJCJNJ DNHKHNIEJJN;

	private DFPDKHOOKMJ DPOHADPMGJK;

	private ABBJBMNGJDF PNALGGJDPKP;

	private MMCLHPNCOOG JJEAHMBCMJK;

	private JLMPFEOOKNM EGKLELHKJHK;

	private DAMNAHFEPDJ DHNHJJONMAA;

	private AFDMOGIGLLA JKBNCACKDDO;

	private NODODKHPCEJ LKGLNFOONLP;

	private GAMJMPCPJDO AMJIOAONEHD;

	private MFOJJAOKJJP HFGCGFEMBAJ;

	private HBGFHLGPNOL DKKMNJCDPDD;

	private JLLMKFLJGLO IFBBJJOHCKE;

	private GGBLENGFJIC MLNKMGDJOPF;

	private CNKKEKKGPJJ FNFODELNNGL;

	private ELOBBBBMOCF BFAGGMGGMNJ;

	private GNJAIIOBHBJ EHEBNBHHJIG;

	private OBKJOCAOOIK DLODJODIMIH;

	private LADIGGBKBJF NIHDPKBNGOM;

	private KBPFLJHMNFI LKONABOJCJH;

	private PKHPBLOBLMI GNNEBEGBCIF;

	private ABICDNALIEF FOFBCCBHGJI;

	private PCINPBBMBON IAFJBOHLEHD;

	private NLFLEHBLBMP JEBEALGJHFK;

	private FEPDDOHKKGN GKGMOCOGDNI;

	private GEMELKOBENN EOJAJOKENIC;

	private JCOCMCBFFBK IBAMFJLMECG;

	private INNIMLJKNEI IEOGHJNJJNB;

	private GDCEDLHOANM MKDAGHLHBJE;

	private GBEMNHLNBDK DNICPMKPCAM;

	private CELNHDHDLDG GFJBHECAFCH;

	private NGMAMFFAPMD OEKHPNGNGGN;

	public GCNIGLLEJKM KJNECHLAGGH;

	private IDPNGMPJEHL PEGMIBEICII;

	private DANLOELKDDB IBCPHHCACEC;

	[DebuggerNonUserCode]
	public static MessageParser<IBNMKMMAJFP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageEventReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public EDJAKPLCBOF OLGDGFKCDHD
	{
		get
		{
			return JLJFIODDLKH;
		}
		set
		{
			JLJFIODDLKH = value;
		}
	}

	[DebuggerNonUserCode]
	public string JJJJFNFNCAI
	{
		get
		{
			return ICBMAKDANBF;
		}
		set
		{
			ICBMAKDANBF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
		}
	}

	[DebuggerNonUserCode]
	public int MALHPMKCNHA
	{
		get
		{
			return LBKCDBMDFMD;
		}
		set
		{
			LBKCDBMDFMD = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IBHGEIBOLPI
	{
		get
		{
			return NICIDAINGCL;
		}
		set
		{
			NICIDAINGCL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HPDCBAHKMKA
	{
		get
		{
			return EGJMGLELBFB;
		}
		set
		{
			EGJMGLELBFB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JPKMGMKKPNJ
	{
		get
		{
			return IONENONHGJA;
		}
		set
		{
			IONENONHGJA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PKCIBOMEANH
	{
		get
		{
			return IAEBHEDPMEB;
		}
		set
		{
			IAEBHEDPMEB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint COGLCKPFCEB
	{
		get
		{
			return ONEECDIENIN;
		}
		set
		{
			ONEECDIENIN = value;
		}
	}

	[DebuggerNonUserCode]
	public double KFDGLJHANOM
	{
		get
		{
			return JMNLKKJGCGH;
		}
		set
		{
			JMNLKKJGCGH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public EDJAKPLCBOF GLOMABFJPLO => OLGDGFKCDHD;

	public string FJOHFBDLKDH => JJJJFNFNCAI;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public int GDCMEJPDFCK => MALHPMKCNHA;

	public bool COKIOBNPGAA => IBHGEIBOLPI;

	public uint LALJNPLIFNO => HPDCBAHKMKA;

	public uint AFOBELIIOLN => JPKMGMKKPNJ;

	public uint GMKPBCPJMOO => PKCIBOMEANH;

	public uint ANMPMHGDMLE => COGLCKPFCEB;

	public double CCGEJONADAE => KFDGLJHANOM;

	public IReadOnlyList<string> NKPBBGFOEFH => DJMJMIPEAHI ?? (DJMJMIPEAHI = JJJJFNFNCAI.Split(DFEBEPMOKGM));

	public IReadOnlyList<string> BCGJLLCJOHL => KEOGLFDGCCE ?? (KEOGLFDGCCE = JJJJFNFNCAI.Split(JCPGMGCIBNJ));

	public IReadOnlyList<string> AFADPPJJMNI => MKHMKDPBGPF ?? (MKHMKDPBGPF = JJJJFNFNCAI.Split(PEEMHCPJLHL));

	public IReadOnlyList<string> MHINAGNKEMC => IDMBFNCKFNG ?? (IDMBFNCKFNG = JJJJFNFNCAI.Split(ELFKEBPIJPM));

	public KKEEFOJFHGD FJGFLPCCFOA => GIAEGFBCGJN ?? (GIAEGFBCGJN = new KKEEFOJFHGD(MHINAGNKEMC));

	public OPDIKKGOFFJ AHNLAJJKPLB => OJOONALNMGG ?? (OJOONALNMGG = new OPDIKKGOFFJ(NKPBBGFOEFH));

	public POIJMDPNAKH GLCJDLNIACG => PEHNEDIPFNH ?? (PEHNEDIPFNH = new POIJMDPNAKH(FJOHFBDLKDH));

	public EGPGKAAFLDA ILODHBKFKME => HILCFMNGGOB ?? (HILCFMNGGOB = new EGPGKAAFLDA(NKPBBGFOEFH));

	public OCAPIOALDNM KMNBJPIHAKN => DMPFPHIFIKA ?? (DMPFPHIFIKA = new OCAPIOALDNM(NKPBBGFOEFH));

	public OFAKFNJCJNJ OHEPFLHLPEK => DNHKHNIEJJN ?? (DNHKHNIEJJN = new OFAKFNJCJNJ(NKPBBGFOEFH));

	public DFPDKHOOKMJ AEFKIJPCDEE => DPOHADPMGJK ?? (DPOHADPMGJK = new DFPDKHOOKMJ(AFADPPJJMNI, BJHIGAPDGBP));

	public ABBJBMNGJDF CAENCGIBEDG => PNALGGJDPKP ?? (PNALGGJDPKP = new ABBJBMNGJDF(NKPBBGFOEFH, BJHIGAPDGBP));

	public MMCLHPNCOOG ECBOBJBICCJ => JJEAHMBCMJK ?? (JJEAHMBCMJK = new MMCLHPNCOOG(NKPBBGFOEFH, BJHIGAPDGBP));

	public JLMPFEOOKNM NGNJBCJBKEG => EGKLELHKJHK ?? (EGKLELHKJHK = new JLMPFEOOKNM(NKPBBGFOEFH));

	public DAMNAHFEPDJ NGMDODJJCEE => DHNHJJONMAA ?? (DHNHJJONMAA = new DAMNAHFEPDJ(NKPBBGFOEFH));

	public AFDMOGIGLLA IPPOFAAOCGG => JKBNCACKDDO ?? (JKBNCACKDDO = new AFDMOGIGLLA(NKPBBGFOEFH, this));

	public NODODKHPCEJ GKIANJKOPNB => LKGLNFOONLP ?? (LKGLNFOONLP = new NODODKHPCEJ(NKPBBGFOEFH));

	public GAMJMPCPJDO KIDPEPNHMLJ => AMJIOAONEHD ?? (AMJIOAONEHD = new GAMJMPCPJDO(NKPBBGFOEFH));

	public MFOJJAOKJJP BDFMJMGIKBO => HFGCGFEMBAJ ?? (HFGCGFEMBAJ = new MFOJJAOKJJP(NKPBBGFOEFH));

	public HBGFHLGPNOL HBJPKHKLGKD => DKKMNJCDPDD ?? (DKKMNJCDPDD = new HBGFHLGPNOL(NKPBBGFOEFH));

	public JLLMKFLJGLO OIHLFNKNDMH => IFBBJJOHCKE ?? (IFBBJJOHCKE = new JLLMKFLJGLO(NKPBBGFOEFH));

	public GGBLENGFJIC OIHHDNKLBAC => MLNKMGDJOPF ?? (MLNKMGDJOPF = new GGBLENGFJIC(NKPBBGFOEFH));

	public CNKKEKKGPJJ GGIOPDLJFKP => FNFODELNNGL ?? (FNFODELNNGL = new CNKKEKKGPJJ(NKPBBGFOEFH));

	public ELOBBBBMOCF IDBIBJIHOJG => BFAGGMGGMNJ ?? (BFAGGMGGMNJ = new ELOBBBBMOCF(BCGJLLCJOHL));

	public GNJAIIOBHBJ MBHIEOEOONB => EHEBNBHHJIG ?? (EHEBNBHHJIG = new GNJAIIOBHBJ(JJJJFNFNCAI));

	public OBKJOCAOOIK LGKGDBIEADA => DLODJODIMIH ?? (DLODJODIMIH = new OBKJOCAOOIK(AFADPPJJMNI, OLGDGFKCDHD));

	public LADIGGBKBJF FONODEAFNMC => NIHDPKBNGOM ?? (NIHDPKBNGOM = new LADIGGBKBJF(MHINAGNKEMC));

	public KBPFLJHMNFI GDFECIOFJPJ => LKONABOJCJH ?? (LKONABOJCJH = new KBPFLJHMNFI(FJOHFBDLKDH));

	public PKHPBLOBLMI BHLJKHKPMED => GNNEBEGBCIF ?? (GNNEBEGBCIF = new PKHPBLOBLMI(NKPBBGFOEFH));

	public ABICDNALIEF MKEGMGFOIGM => FOFBCCBHGJI ?? (FOFBCCBHGJI = new ABICDNALIEF(NKPBBGFOEFH));

	public PCINPBBMBON NKNFAGMNEIB => IAFJBOHLEHD ?? (IAFJBOHLEHD = new PCINPBBMBON(MHINAGNKEMC));

	public NLFLEHBLBMP JAKIDPDJDGE => JEBEALGJHFK ?? (JEBEALGJHFK = new NLFLEHBLBMP(AFADPPJJMNI));

	public FEPDDOHKKGN CFLLFFBMKEB => GKGMOCOGDNI ?? (GKGMOCOGDNI = new FEPDDOHKKGN(AFADPPJJMNI));

	public GEMELKOBENN LKPFIIDCJOB => EOJAJOKENIC ?? (EOJAJOKENIC = new GEMELKOBENN(AFADPPJJMNI));

	public JCOCMCBFFBK IDLIJMIDMLF => IBAMFJLMECG ?? (IBAMFJLMECG = new JCOCMCBFFBK(NKPBBGFOEFH));

	public INNIMLJKNEI AIIECEKEIKB => IEOGHJNJJNB ?? (IEOGHJNJJNB = new INNIMLJKNEI(NKPBBGFOEFH));

	public GDCEDLHOANM HHGILNMBELE => MKDAGHLHBJE ?? (MKDAGHLHBJE = new GDCEDLHOANM(BCGJLLCJOHL));

	public GBEMNHLNBDK GHGGAPPALII => DNICPMKPCAM ?? (DNICPMKPCAM = new GBEMNHLNBDK(NKPBBGFOEFH));

	public CELNHDHDLDG AMIKNIMNBIH => GFJBHECAFCH ?? (GFJBHECAFCH = new CELNHDHDLDG(NKPBBGFOEFH));

	public NGMAMFFAPMD BOEEAFCIPBP => OEKHPNGNGGN ?? (OEKHPNGNGGN = new NGMAMFFAPMD(MHINAGNKEMC));

	public GCNIGLLEJKM GOGAFNOKFPC => KJNECHLAGGH ?? (KJNECHLAGGH = new GCNIGLLEJKM(NKPBBGFOEFH));

	public IDPNGMPJEHL OOFPNMIANHF => PEGMIBEICII ?? (PEGMIBEICII = new IDPNGMPJEHL(NKPBBGFOEFH));

	public DANLOELKDDB HHDLMBIEEAF => IBCPHHCACEC ?? (IBCPHHCACEC = new DANLOELKDDB(NKPBBGFOEFH));

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (OLGDGFKCDHD != EDJAKPLCBOF.EnemyBirth)
		{
			num ^= OLGDGFKCDHD.GetHashCode();
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			num ^= JJJJFNFNCAI.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (MALHPMKCNHA != 0)
		{
			num ^= MALHPMKCNHA.GetHashCode();
		}
		if (IBHGEIBOLPI)
		{
			num ^= IBHGEIBOLPI.GetHashCode();
		}
		if (HPDCBAHKMKA != 0)
		{
			num ^= HPDCBAHKMKA.GetHashCode();
		}
		if (JPKMGMKKPNJ != 0)
		{
			num ^= JPKMGMKKPNJ.GetHashCode();
		}
		if (PKCIBOMEANH != 0)
		{
			num ^= PKCIBOMEANH.GetHashCode();
		}
		if (COGLCKPFCEB != 0)
		{
			num ^= COGLCKPFCEB.GetHashCode();
		}
		if (KFDGLJHANOM != 0.0)
		{
			num ^= KFDGLJHANOM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JLJFIODDLKH = (EDJAKPLCBOF)NJLELAOLJLP.ReadEnum();
				break;
			case 42u:
				JJJJFNFNCAI = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				MALHPMKCNHA = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				IBHGEIBOLPI = NJLELAOLJLP.ReadBool();
				break;
			case 72u:
				HPDCBAHKMKA = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				JPKMGMKKPNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				PKCIBOMEANH = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				COGLCKPFCEB = NJLELAOLJLP.ReadUInt32();
				break;
			case 105u:
				KFDGLJHANOM = NJLELAOLJLP.ReadDouble();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (OLGDGFKCDHD != EDJAKPLCBOF.EnemyBirth)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteEnum((int)OLGDGFKCDHD);
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(JJJJFNFNCAI);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (MALHPMKCNHA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(MALHPMKCNHA);
		}
		if (IBHGEIBOLPI)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(IBHGEIBOLPI);
		}
		if (HPDCBAHKMKA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(HPDCBAHKMKA);
		}
		if (JPKMGMKKPNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(JPKMGMKKPNJ);
		}
		if (PKCIBOMEANH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(PKCIBOMEANH);
		}
		if (COGLCKPFCEB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(COGLCKPFCEB);
		}
		if (KFDGLJHANOM != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(105);
			PIDKCNDGKEF.WriteDouble(KFDGLJHANOM);
		}
	}

	[DebuggerNonUserCode]
	public IBNMKMMAJFP(IBNMKMMAJFP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		JLJFIODDLKH = FAGMGGJEEDO.JLJFIODDLKH;
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		LBKCDBMDFMD = FAGMGGJEEDO.LBKCDBMDFMD;
		NICIDAINGCL = FAGMGGJEEDO.NICIDAINGCL;
		EGJMGLELBFB = FAGMGGJEEDO.EGJMGLELBFB;
		IONENONHGJA = FAGMGGJEEDO.IONENONHGJA;
		IAEBHEDPMEB = FAGMGGJEEDO.IAEBHEDPMEB;
		ONEECDIENIN = FAGMGGJEEDO.ONEECDIENIN;
		JMNLKKJGCGH = FAGMGGJEEDO.JMNLKKJGCGH;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IBNMKMMAJFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.OLGDGFKCDHD != EDJAKPLCBOF.EnemyBirth)
			{
				OLGDGFKCDHD = FAGMGGJEEDO.OLGDGFKCDHD;
			}
			if (FAGMGGJEEDO.JJJJFNFNCAI.Length != 0)
			{
				JJJJFNFNCAI = FAGMGGJEEDO.JJJJFNFNCAI;
			}
			if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
			{
				IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
			}
			if (FAGMGGJEEDO.MALHPMKCNHA != 0)
			{
				MALHPMKCNHA = FAGMGGJEEDO.MALHPMKCNHA;
			}
			if (FAGMGGJEEDO.IBHGEIBOLPI)
			{
				IBHGEIBOLPI = FAGMGGJEEDO.IBHGEIBOLPI;
			}
			if (FAGMGGJEEDO.HPDCBAHKMKA != 0)
			{
				HPDCBAHKMKA = FAGMGGJEEDO.HPDCBAHKMKA;
			}
			if (FAGMGGJEEDO.JPKMGMKKPNJ != 0)
			{
				JPKMGMKKPNJ = FAGMGGJEEDO.JPKMGMKKPNJ;
			}
			if (FAGMGGJEEDO.PKCIBOMEANH != 0)
			{
				PKCIBOMEANH = FAGMGGJEEDO.PKCIBOMEANH;
			}
			if (FAGMGGJEEDO.COGLCKPFCEB != 0)
			{
				COGLCKPFCEB = FAGMGGJEEDO.COGLCKPFCEB;
			}
			if (FAGMGGJEEDO.KFDGLJHANOM != 0.0)
			{
				KFDGLJHANOM = FAGMGGJEEDO.KFDGLJHANOM;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IBNMKMMAJFP()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(IBNMKMMAJFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (OLGDGFKCDHD != FAGMGGJEEDO.OLGDGFKCDHD)
		{
			return false;
		}
		if (JJJJFNFNCAI != FAGMGGJEEDO.JJJJFNFNCAI)
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (MALHPMKCNHA != FAGMGGJEEDO.MALHPMKCNHA)
		{
			return false;
		}
		if (IBHGEIBOLPI != FAGMGGJEEDO.IBHGEIBOLPI)
		{
			return false;
		}
		if (HPDCBAHKMKA != FAGMGGJEEDO.HPDCBAHKMKA)
		{
			return false;
		}
		if (JPKMGMKKPNJ != FAGMGGJEEDO.JPKMGMKKPNJ)
		{
			return false;
		}
		if (PKCIBOMEANH != FAGMGGJEEDO.PKCIBOMEANH)
		{
			return false;
		}
		if (COGLCKPFCEB != FAGMGGJEEDO.COGLCKPFCEB)
		{
			return false;
		}
		if (KFDGLJHANOM != FAGMGGJEEDO.KFDGLJHANOM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IBNMKMMAJFP);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (OLGDGFKCDHD != EDJAKPLCBOF.EnemyBirth)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OLGDGFKCDHD);
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JJJJFNFNCAI);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (MALHPMKCNHA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MALHPMKCNHA);
		}
		if (IBHGEIBOLPI)
		{
			num += 2;
		}
		if (HPDCBAHKMKA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HPDCBAHKMKA);
		}
		if (JPKMGMKKPNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPKMGMKKPNJ);
		}
		if (PKCIBOMEANH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PKCIBOMEANH);
		}
		if (COGLCKPFCEB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(COGLCKPFCEB);
		}
		if (KFDGLJHANOM != 0.0)
		{
			num += 9;
		}
		return num;
	}

	public void Init()
	{
	}

	[DebuggerNonUserCode]
	public IBNMKMMAJFP Clone()
	{
		return new IBNMKMMAJFP(this);
	}
}

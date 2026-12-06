using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;

public static class HACMPHIEALO
{
	public class JCKFOPOPHJN
	{
		[CompilerGenerated]
		private uint KBJKMABMGCE__BackingField;

		private readonly List<uint> HAGFHEFLJHJ = new List<uint>();

		private readonly List<bool> JFNALHNGCPH = new List<bool>();

		private readonly List<uint> GDLLCLOGPLB = new List<uint>();

		private readonly List<bool> JGKDNPJMKPB = new List<bool>();

		[CompilerGenerated]
		private IICHMKNFKGC GHPECNECMEH__BackingField;

		public uint OMPKIALFHKL
		{
			[CompilerGenerated]
			get
			{
				return KBJKMABMGCE__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				KBJKMABMGCE__BackingField = value;
			}
		}

		public IICHMKNFKGC FEKJBCPAJJK
		{
			[CompilerGenerated]
			get
			{
				return GHPECNECMEH__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				GHPECNECMEH__BackingField = value;
			}
		}

		public ReadOnlyCollection<uint> OOEILBDMNNK => HAGFHEFLJHJ.AsReadOnly();

		public ReadOnlyCollection<bool> CDPFHGIJBAN => JFNALHNGCPH.AsReadOnly();

		public ReadOnlyCollection<uint> PCFJHEDCCAJ => GDLLCLOGPLB.AsReadOnly();

		public ReadOnlyCollection<bool> PKMCHBNNNJK => JGKDNPJMKPB.AsReadOnly();

		public static KFMFOKIIMEP NPCJCNJMAHC(uint JONOLPJOCKG, List<JCKFOPOPHJN> AGPKHECDENL)
		{
			KFMFOKIIMEP kFMFOKIIMEP = new KFMFOKIIMEP();
			kFMFOKIIMEP.BOFNDDFNGMD = JONOLPJOCKG;
			foreach (JCKFOPOPHJN item in AGPKHECDENL)
			{
				ONBLJMJKPGA oNBLJMJKPGA = new ONBLJMJKPGA();
				oNBLJMJKPGA.OMPKIALFHKL = item.OMPKIALFHKL;
				oNBLJMJKPGA.GCIOIBPMONH = item.FEKJBCPAJJK;
				oNBLJMJKPGA.IPBAKPFEIOL.AddRange(item.HAGFHEFLJHJ);
				oNBLJMJKPGA.FMJKKLNJBLA.AddRange(item.GDLLCLOGPLB);
				kFMFOKIIMEP.OMKMEFEFCGA.Add(oNBLJMJKPGA);
			}
			return kFMFOKIIMEP;
		}

		public void NINMABMGKHO(int JFDBEBMJNEE, uint EGKGCKCLHHJ)
		{
			if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= HAGFHEFLJHJ.Count)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"index out of range, index:{JFDBEBMJNEE}");
			}
			else
			{
				HAGFHEFLJHJ.set_Item(JFDBEBMJNEE, EGKGCKCLHHJ);
			}
		}

		public static List<uint> ECFMKHIMGBC(List<JCKFOPOPHJN> AGPKHECDENL)
		{
			List<uint> list = new List<uint>();
			foreach (JCKFOPOPHJN item in AGPKHECDENL)
			{
				list.Add(item.OMPKIALFHKL);
			}
			return list;
		}

		public void BJDBEHKGCBJ(uint EGKGCKCLHHJ, bool CLEKPIFKOLL)
		{
			GDLLCLOGPLB.Add(EGKGCKCLHHJ);
			JGKDNPJMKPB.Add(CLEKPIFKOLL);
		}

		public void IJFAHEMNAIK(IICHMKNFKGC LHLNGPHLMOB)
		{
			FEKJBCPAJJK = LHLNGPHLMOB;
		}

		public JCKFOPOPHJN MIAONEDPMMA()
		{
			JCKFOPOPHJN jCKFOPOPHJN = new JCKFOPOPHJN(OMPKIALFHKL, FEKJBCPAJJK);
			jCKFOPOPHJN.HAGFHEFLJHJ.AddRange(HAGFHEFLJHJ);
			jCKFOPOPHJN.JFNALHNGCPH.AddRange(JFNALHNGCPH);
			jCKFOPOPHJN.GDLLCLOGPLB.AddRange(GDLLCLOGPLB);
			jCKFOPOPHJN.JGKDNPJMKPB.AddRange(JGKDNPJMKPB);
			return jCKFOPOPHJN;
		}

		public JCKFOPOPHJN(uint GLMHFKJLMDP, IICHMKNFKGC LHLNGPHLMOB)
		{
			OMPKIALFHKL = GLMHFKJLMDP;
			FEKJBCPAJJK = LHLNGPHLMOB;
		}

		public void KFBLDEIAELH(int JFDBEBMJNEE, uint EGKGCKCLHHJ)
		{
			if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= GDLLCLOGPLB.Count)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"index out of range, index:{JFDBEBMJNEE}");
			}
			else
			{
				GDLLCLOGPLB.set_Item(JFDBEBMJNEE, EGKGCKCLHHJ);
			}
		}

		public void MCODDDEHOOA(uint EGKGCKCLHHJ, bool CLEKPIFKOLL)
		{
			HAGFHEFLJHJ.Add(EGKGCKCLHHJ);
			JFNALHNGCPH.Add(CLEKPIFKOLL);
		}
	}

	public class HJANBGNEEHM
	{
		[CompilerGenerated]
		private uint KBJKMABMGCE__BackingField;

		[CompilerGenerated]
		private CEAEFDODDFO ELAMJIENBNB__BackingField;

		private List<uint> HAGFHEFLJHJ;

		private List<uint> GDLLCLOGPLB;

		public uint OMPKIALFHKL
		{
			[CompilerGenerated]
			get
			{
				return KBJKMABMGCE__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				KBJKMABMGCE__BackingField = value;
			}
		}

		public CEAEFDODDFO JAEDCKKNHKM
		{
			[CompilerGenerated]
			get
			{
				return ELAMJIENBNB__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				ELAMJIENBNB__BackingField = value;
			}
		}

		public IReadOnlyList<uint> OOEILBDMNNK => HAGFHEFLJHJ?.AsReadOnly();

		public IReadOnlyList<uint> PCFJHEDCCAJ => GDLLCLOGPLB?.AsReadOnly();

		public void BJDBEHKGCBJ(uint EGKGCKCLHHJ)
		{
			if (GDLLCLOGPLB == null)
			{
				GDLLCLOGPLB = new List<uint>();
			}
			GDLLCLOGPLB.Add(EGKGCKCLHHJ);
		}

		public void MCODDDEHOOA(uint EGKGCKCLHHJ)
		{
			if (HAGFHEFLJHJ == null)
			{
				HAGFHEFLJHJ = new List<uint>();
			}
			HAGFHEFLJHJ.Add(EGKGCKCLHHJ);
		}

		public HJANBGNEEHM(uint GLMHFKJLMDP, CEAEFDODDFO HPAIIEKCBNN)
		{
			OMPKIALFHKL = GLMHFKJLMDP;
			JAEDCKKNHKM = HPAIIEKCBNN;
		}

		public bool MHHHCICOKGF()
		{
			if (HAGFHEFLJHJ == null)
			{
				return GDLLCLOGPLB == null;
			}
			return false;
		}
	}

	public enum LOPKPNDDMGK
	{
		Begin = 1,
		Success,
		Formation,
		Cancel
	}

	private static void IBDNKICFNFB(IList<uint> PDFNLHDONGC, IList<uint> PGFOIMDJJPF, IList<bool> FIJKFGCINNO, Queue<(uint, bool)> IKKLAJAOBHH, Action<int, uint> NNDDIMCKKPA)
	{
		IKKLAJAOBHH.Clear();
		for (int i = 0; i < PGFOIMDJJPF.Count; i++)
		{
			uint num = PGFOIMDJJPF.get_Item(i);
			if (num != 0 && !PDFNLHDONGC.Contains(num))
			{
				IKKLAJAOBHH.Enqueue((num, FIJKFGCINNO.get_Item(i)));
			}
		}
		for (int j = 0; j < PDFNLHDONGC.Count; j++)
		{
			uint num2 = PDFNLHDONGC.get_Item(j);
			if (num2 != 0 && PGFOIMDJJPF.Contains(num2))
			{
				NNDDIMCKKPA(j, num2);
			}
			else if (IKKLAJAOBHH.Count > 0)
			{
				(uint, bool) tuple = IKKLAJAOBHH.Dequeue();
				var (arg, _) = tuple;
				if (tuple.Item2)
				{
					NNDDIMCKKPA(j, arg);
				}
				else
				{
					NNDDIMCKKPA(j, num2);
				}
			}
			else
			{
				NNDDIMCKKPA(j, 0u);
			}
		}
	}

	public static void HGIINDANFJH(RepeatedField<KJOIANMADPL> DGENDJHBAOM, Func<uint, bool> BNBFMKKALNI, out List<HJANBGNEEHM> LOKMMAHKFPA, out List<JCKFOPOPHJN> AGPKHECDENL, out List<uint> EGEPAPIPAOE)
	{
		LOKMMAHKFPA = null;
		AGPKHECDENL = new List<JCKFOPOPHJN>();
		EGEPAPIPAOE = new List<uint>();
		foreach (KJOIANMADPL item in DGENDJHBAOM)
		{
			HJANBGNEEHM hJANBGNEEHM = null;
			JCKFOPOPHJN jCKFOPOPHJN = null;
			CEAEFDODDFO cEAEFDODDFO = CEAEFDODDFO.IDHIIDONIOL.ParseFrom(item.DABAJNOONEE);
			uint num = cEAEFDODDFO.BJHIGAPDGBP;
			EGEPAPIPAOE.Add(num);
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
			bool flag = BNBFMKKALNI?.Invoke(num) ?? false;
			if ((eOICOPLMKAL == null) | flag)
			{
				hJANBGNEEHM = new HJANBGNEEHM(num, cEAEFDODDFO);
			}
			else
			{
				jCKFOPOPHJN = new JCKFOPOPHJN(num, cEAEFDODDFO.HEBPKOOKFJM);
				PCKIHHKBBGG(eOICOPLMKAL, out var CDPBPDHCNGH);
				foreach (uint item2 in cEAEFDODDFO.IPBAKPFEIOL)
				{
					if (item2 == 0)
					{
						jCKFOPOPHJN.MCODDDEHOOA(item2, CLEKPIFKOLL: true);
						continue;
					}
					bool flag2 = CDPBPDHCNGH.Contains(item2);
					jCKFOPOPHJN.MCODDDEHOOA(item2, flag2);
					if (!flag2)
					{
						if (hJANBGNEEHM == null)
						{
							hJANBGNEEHM = new HJANBGNEEHM(num, cEAEFDODDFO);
						}
						hJANBGNEEHM.MCODDDEHOOA(item2);
					}
				}
				IKDJHAHKKCE(eOICOPLMKAL, out var BHOPKDLGAGF);
				foreach (uint item3 in cEAEFDODDFO.FMJKKLNJBLA)
				{
					if (item3 == 0)
					{
						jCKFOPOPHJN.BJDBEHKGCBJ(item3, CLEKPIFKOLL: true);
						continue;
					}
					bool flag3 = BHOPKDLGAGF.Contains(item3);
					jCKFOPOPHJN.BJDBEHKGCBJ(item3, flag3);
					if (!flag3)
					{
						if (hJANBGNEEHM == null)
						{
							hJANBGNEEHM = new HJANBGNEEHM(num, cEAEFDODDFO);
						}
						hJANBGNEEHM.BJDBEHKGCBJ(item3);
					}
				}
			}
			if (hJANBGNEEHM != null)
			{
				if (LOKMMAHKFPA == null)
				{
					LOKMMAHKFPA = new List<HJANBGNEEHM>();
				}
				LOKMMAHKFPA.Add(hJANBGNEEHM);
			}
			if (jCKFOPOPHJN != null)
			{
				AGPKHECDENL.Add(jCKFOPOPHJN);
			}
		}
	}

	public static bool PCKIHHKBBGG(EOICOPLMKAL HFFBNOLPGEK, out IList<uint> CDPBPDHCNGH)
	{
		if (HFFBNOLPGEK == null)
		{
			CDPBPDHCNGH = null;
			return false;
		}
		CDPBPDHCNGH = new List<uint>();
		foreach (uint item in HFFBNOLPGEK.KJGNOBCAPLE())
		{
			CDPBPDHCNGH.Add(item);
		}
		foreach (uint item2 in HFFBNOLPGEK.DHANAGEHHOM.IPBAKPFEIOL)
		{
			CDPBPDHCNGH.Add(item2);
		}
		return true;
	}

	public static void HCGHKOGNJPI(ulong FBCPOGFJIEF, List<uint> EGEPAPIPAOE, IPJEBGDPLAL FHHHHHIMABG)
	{
		LEEFMGIHHAN(FBCPOGFJIEF, EGEPAPIPAOE, LOPKPNDDMGK.Cancel, 0u, FHHHHHIMABG);
	}

	public static bool IKDJHAHKKCE(EOICOPLMKAL HFFBNOLPGEK, out IList<uint> BHOPKDLGAGF)
	{
		if (HFFBNOLPGEK == null)
		{
			BHOPKDLGAGF = null;
			return false;
		}
		BHOPKDLGAGF = new List<uint>();
		foreach (uint item in HFFBNOLPGEK.PCAKOLLKIBN())
		{
			BHOPKDLGAGF.Add(item);
		}
		foreach (uint item2 in HFFBNOLPGEK.DHANAGEHHOM.FMJKKLNJBLA)
		{
			BHOPKDLGAGF.Add(item2);
		}
		return true;
	}

	public static bool KMGAKJFKNCI(List<uint> LOPCOIDKNNB)
	{
		bool result = false;
		for (int i = 0; i < LOPCOIDKNNB.Count; i++)
		{
			uint num = LOPCOIDKNNB.get_Item(i);
			if (num != 0)
			{
				int jFDBEBMJNEE = (int)(num - 1);
				DMAIBPDOCDD.PLFEPCEOJHB.BAOHNOOFGJG(jFDBEBMJNEE, out var GBBGJIHLGHK);
				if (!GBBGJIHLGHK.LDANMBHJFMP())
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	private static void LEEFMGIHHAN(ulong FBCPOGFJIEF, List<uint> EGEPAPIPAOE, LOPKPNDDMGK FEALOGMPNLN, uint JONOLPJOCKG, IPJEBGDPLAL FHHHHHIMABG)
	{
		MDFJEPLLMEO sender = new MDFJEPLLMEO
		{
			BHOIKAIOJIH = (uint)FHHHHHIMABG,
			GODDLNOFPCP = FBCPOGFJIEF,
			CKGPJMFGIHI = JONOLPJOCKG,
			FFODEHHNHGL = EGEPAPIPAOE,
			LEDPGDLPMLE = (uint)FEALOGMPNLN
		};
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.CopyTeamLog, sender, null);
	}

	public static void AEBNDBJEMAK(ulong FBCPOGFJIEF, List<uint> EGEPAPIPAOE, IPJEBGDPLAL FHHHHHIMABG)
	{
		LEEFMGIHHAN(FBCPOGFJIEF, EGEPAPIPAOE, LOPKPNDDMGK.Formation, 0u, FHHHHHIMABG);
	}

	public static List<JCKFOPOPHJN> LHEDGHELNEO(List<JCKFOPOPHJN> KLFCFCBMPEM)
	{
		List<JCKFOPOPHJN> list = new List<JCKFOPOPHJN>();
		foreach (JCKFOPOPHJN item in KLFCFCBMPEM)
		{
			JCKFOPOPHJN jCKFOPOPHJN = item.MIAONEDPMMA();
			list.Add(jCKFOPOPHJN);
			uint num = jCKFOPOPHJN.OMPKIALFHKL;
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
			ReadOnlyCollection<bool> readOnlyCollection = jCKFOPOPHJN.CDPFHGIJBAN;
			for (int i = 0; i < readOnlyCollection.Count; i++)
			{
				if (!readOnlyCollection.get_Item(i))
				{
					jCKFOPOPHJN.NINMABMGKHO(i, 0u);
				}
			}
			ReadOnlyCollection<bool> readOnlyCollection2 = jCKFOPOPHJN.PKMCHBNNNJK;
			for (int j = 0; j < readOnlyCollection2.Count; j++)
			{
				if (!readOnlyCollection2.get_Item(j))
				{
					jCKFOPOPHJN.KFBLDEIAELH(j, 0u);
				}
			}
			IICHMKNFKGC LHLNGPHLMOB = jCKFOPOPHJN.FEKJBCPAJJK?.Clone() ?? MGBILBPFPJF.JGPMMKLIEBK();
			MGBILBPFPJF.IOCIJGEPBOH(num, eOICOPLMKAL.KKEKLOFIBOE, jCKFOPOPHJN.OOEILBDMNNK, jCKFOPOPHJN.PCFJHEDCCAJ, ref LHLNGPHLMOB);
			jCKFOPOPHJN.IJFAHEMNAIK(LHLNGPHLMOB);
		}
		return list;
	}

	public static List<JCKFOPOPHJN> DKMIILDIOJI(List<JCKFOPOPHJN> KLFCFCBMPEM)
	{
		List<JCKFOPOPHJN> list = new List<JCKFOPOPHJN>();
		Queue<(uint, bool)> iKKLAJAOBHH = new Queue<(uint, bool)>();
		foreach (JCKFOPOPHJN item in KLFCFCBMPEM)
		{
			JCKFOPOPHJN jCKFOPOPHJN = item.MIAONEDPMMA();
			list.Add(jCKFOPOPHJN);
			uint num = jCKFOPOPHJN.OMPKIALFHKL;
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
			List<uint> list2 = eOICOPLMKAL.DHANAGEHHOM.IPBAKPFEIOL.ToList();
			List<uint> pGFOIMDJJPF = jCKFOPOPHJN.OOEILBDMNNK.ToList();
			ReadOnlyCollection<bool> fIJKFGCINNO = jCKFOPOPHJN.CDPFHGIJBAN;
			uint num2 = IJNGNNBCAON.DNALLICIIMN(num);
			while (list2.Count < num2)
			{
				list2.Add(0u);
			}
			IBDNKICFNFB(list2, pGFOIMDJJPF, fIJKFGCINNO, iKKLAJAOBHH, jCKFOPOPHJN.NINMABMGKHO);
			List<uint> list3 = eOICOPLMKAL.DHANAGEHHOM.FMJKKLNJBLA.ToList();
			List<uint> pGFOIMDJJPF2 = jCKFOPOPHJN.PCFJHEDCCAJ.ToList();
			ReadOnlyCollection<bool> fIJKFGCINNO2 = jCKFOPOPHJN.PKMCHBNNNJK;
			uint num3 = IJNGNNBCAON.CJIPPFFLPJI(num);
			while (list3.Count < num3)
			{
				list3.Add(0u);
			}
			IBDNKICFNFB(list3, pGFOIMDJJPF2, fIJKFGCINNO2, iKKLAJAOBHH, jCKFOPOPHJN.KFBLDEIAELH);
			IICHMKNFKGC LHLNGPHLMOB = jCKFOPOPHJN.FEKJBCPAJJK?.Clone() ?? MGBILBPFPJF.JGPMMKLIEBK();
			MGBILBPFPJF.IOCIJGEPBOH(num, eOICOPLMKAL.KKEKLOFIBOE, jCKFOPOPHJN.OOEILBDMNNK, jCKFOPOPHJN.PCFJHEDCCAJ, ref LHLNGPHLMOB);
			jCKFOPOPHJN.IJFAHEMNAIK(LHLNGPHLMOB);
		}
		return list;
	}

	public static void MHGKGEDFLHH(ulong FBCPOGFJIEF, List<uint> EGEPAPIPAOE, uint JONOLPJOCKG, IPJEBGDPLAL FHHHHHIMABG)
	{
		LEEFMGIHHAN(FBCPOGFJIEF, EGEPAPIPAOE, LOPKPNDDMGK.Success, JONOLPJOCKG, FHHHHHIMABG);
	}

	public static void HDHHKGONGBC(ulong FBCPOGFJIEF, List<uint> EGEPAPIPAOE, IPJEBGDPLAL FHHHHHIMABG)
	{
		LEEFMGIHHAN(FBCPOGFJIEF, EGEPAPIPAOE, LOPKPNDDMGK.Begin, 0u, FHHHHHIMABG);
	}
}

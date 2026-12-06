using System;
using System.Collections.Generic;
using CommonFrameWork;
using Sirenix.Utilities;

public class NJAHFIIIBEB : Singleton<NJAHFIIIBEB>, AJEEMIAPBIE, FIEAPOKNKEC, BDKNBOBMFJE
{
	private class BLAKPLLBDNC : FIEAPOKNKEC
	{
		private readonly BDKNBOBMFJE JGLJMPNBNEL;

		private readonly AJEEMIAPBIE PCEGKJEEPBI;

		private Dictionary<long, HashSet<long>> PJMMMJFNDNM = new Dictionary<long, HashSet<long>>();

		private Dictionary<long, HashSet<long>> FDLHPLBPJCE = new Dictionary<long, HashSet<long>>();

		private HashSet<long> DHNGPODFLDL = new HashSet<long>();

		private HashSet<long> PDLNODNJOPF = new HashSet<long>();

		private global::CBJBMMNFNCJ<HashSet<long>> GCJFBHJAFON = new global::CBJBMMNFNCJ<HashSet<long>>(32);

		private bool IPMOEKJNBNN;

		public bool MKBACBHADCP()
		{
			return IPMOEKJNBNN;
		}

		public void GCOIBHGFMOC()
		{
			foreach (KeyValuePair<long, HashSet<long>> item in PJMMMJFNDNM)
			{
				GCJFBHJAFON.GCOIBHGFMOC(item.Value);
			}
			PJMMMJFNDNM.Clear();
			foreach (KeyValuePair<long, HashSet<long>> item2 in FDLHPLBPJCE)
			{
				GCJFBHJAFON.GCOIBHGFMOC(item2.Value);
			}
			FDLHPLBPJCE.Clear();
			GCJFBHJAFON.FCPGOMPBDOK(8);
		}

		public void AOMOJGJBAMI(long LKKIOGEINOL, bool LFJOKNIBFFI = true)
		{
			HashSet<long> hashSet = GCJFBHJAFON.KIOMHMGBHLJ();
			if (FDLHPLBPJCE.TryGetValue(LKKIOGEINOL, out var value))
			{
				hashSet.AddRange(value);
			}
			foreach (long item in hashSet)
			{
				BOKDGAJPOPK(item, LKKIOGEINOL);
			}
			if (PJMMMJFNDNM.TryGetValue(LKKIOGEINOL, out var value2))
			{
				value2.Clear();
				GCJFBHJAFON.GCOIBHGFMOC(value2);
				PJMMMJFNDNM.Remove(LKKIOGEINOL);
			}
			if (LFJOKNIBFFI)
			{
				foreach (long item2 in hashSet)
				{
					if (PJMMMJFNDNM.TryGetValue(item2, out var value3) && value3.Count == 0)
					{
						DHNGPODFLDL.Remove(item2);
						JGLJMPNBNEL.EFOMLCBNGPJ(item2);
					}
				}
			}
			hashSet.Clear();
			GCJFBHJAFON.GCOIBHGFMOC(hashSet);
			EFNKABBDJLN();
		}

		private void DBMJFMBCCBK(long LKKIOGEINOL)
		{
			DHNGPODFLDL.Remove(LKKIOGEINOL);
			if (PCEGKJEEPBI.MCNDFEIFPPL(LKKIOGEINOL, out var CALAGKJPPDG) && !CALAGKJPPDG.CHBHOPHEGHL() && !CALAGKJPPDG.MGINOGEMPHH())
			{
				CALAGKJPPDG.OFCHJEBIIKP();
				AOMOJGJBAMI(LKKIOGEINOL, LFJOKNIBFFI: false);
				CALAGKJPPDG.IGLHALBFJMC();
			}
		}

		private void EFNKABBDJLN()
		{
			IPMOEKJNBNN = true;
		}

		public BLAKPLLBDNC(AJEEMIAPBIE JPGKOJEIKCO, BDKNBOBMFJE BOEELJBBKPE)
		{
			PCEGKJEEPBI = JPGKOJEIKCO;
			JGLJMPNBNEL = BOEELJBBKPE;
			EFNKABBDJLN();
		}

		public void POHGBLCGMIH(long LKKIOGEINOL)
		{
			if (!PJMMMJFNDNM.TryGetValue(LKKIOGEINOL, out var value))
			{
				PJMMMJFNDNM.Add(LKKIOGEINOL, GCJFBHJAFON.KIOMHMGBHLJ());
				JGLJMPNBNEL.EFOMLCBNGPJ(LKKIOGEINOL);
			}
			else if (value.Count != 0)
			{
				DHNGPODFLDL.Add(LKKIOGEINOL);
				EFNKABBDJLN();
			}
			else
			{
				JGLJMPNBNEL.EFOMLCBNGPJ(LKKIOGEINOL);
			}
		}

		public void CGFBPAJFCCG(long LKKIOGEINOL)
		{
			HashSet<long> hashSet = GCJFBHJAFON.KIOMHMGBHLJ();
			if (FDLHPLBPJCE.TryGetValue(LKKIOGEINOL, out var value))
			{
				hashSet.AddRange(value);
			}
			foreach (long item in hashSet)
			{
				BOKDGAJPOPK(item, LKKIOGEINOL);
			}
			if (PJMMMJFNDNM.TryGetValue(LKKIOGEINOL, out var value2))
			{
				value2.Clear();
				GCJFBHJAFON.GCOIBHGFMOC(value2);
				PJMMMJFNDNM.Remove(LKKIOGEINOL);
			}
			hashSet.Clear();
			GCJFBHJAFON.GCOIBHGFMOC(hashSet);
			EFNKABBDJLN();
		}

		public void KDOJKMKHMGB(long LKKIOGEINOL)
		{
			if (!PJMMMJFNDNM.TryGetValue(LKKIOGEINOL, out var _))
			{
				PJMMMJFNDNM.Add(LKKIOGEINOL, GCJFBHJAFON.KIOMHMGBHLJ());
			}
			DHNGPODFLDL.Add(LKKIOGEINOL);
			EFNKABBDJLN();
		}

		public void Update()
		{
			if (!IPMOEKJNBNN)
			{
				return;
			}
			IPMOEKJNBNN = false;
			if (DHNGPODFLDL.Count == 0)
			{
				return;
			}
			PDLNODNJOPF.Clear();
			PDLNODNJOPF.AddRange(DHNGPODFLDL);
			foreach (long item in PDLNODNJOPF)
			{
				if (PJMMMJFNDNM.TryGetValue(item, out var value) && PCEGKJEEPBI.MCNDFEIFPPL(item, out var _) && !PCEGKJEEPBI.LEODJPDDNKK(item) && value.Count == 0)
				{
					JGLJMPNBNEL.EFOMLCBNGPJ(item);
					DHNGPODFLDL.Remove(item);
				}
			}
		}

		public void AKJLLAOCPKB(long LLJPPPCBNCO)
		{
			if (DHNGPODFLDL.Count == 0)
			{
				return;
			}
			if (DHNGPODFLDL.Contains(LLJPPPCBNCO))
			{
				DBMJFMBCCBK(LLJPPPCBNCO);
			}
			HashSet<long> hashSet = GCJFBHJAFON.KIOMHMGBHLJ();
			hashSet.Clear();
			if (FDLHPLBPJCE.TryGetValue(LLJPPPCBNCO, out var value))
			{
				hashSet.AddRange(value);
				foreach (long item in hashSet)
				{
					DBMJFMBCCBK(item);
				}
			}
			hashSet.Clear();
			GCJFBHJAFON.GCOIBHGFMOC(hashSet);
		}

		private void BOKDGAJPOPK(long ACHJEBEPBOL, long FHFLFLBGJFG)
		{
			if (ACHJEBEPBOL == -1 || FHFLFLBGJFG == -1)
			{
				return;
			}
			if (FDLHPLBPJCE.TryGetValue(FHFLFLBGJFG, out var value))
			{
				value.Remove(ACHJEBEPBOL);
				if (value.Count == 0)
				{
					GCJFBHJAFON.GCOIBHGFMOC(value);
					FDLHPLBPJCE.Remove(FHFLFLBGJFG);
				}
			}
			if (PJMMMJFNDNM.TryGetValue(ACHJEBEPBOL, out var value2))
			{
				value2.Remove(FHFLFLBGJFG);
			}
			EFNKABBDJLN();
		}

		public void NIKNGJHPGKD(long ACHJEBEPBOL, long FHFLFLBGJFG)
		{
			if (ACHJEBEPBOL == -1 || FHFLFLBGJFG == -1 || ACHJEBEPBOL == FHFLFLBGJFG)
			{
				return;
			}
			PCEGKJEEPBI.MCNDFEIFPPL(FHFLFLBGJFG, out var CALAGKJPPDG);
			if (CALAGKJPPDG.AFFJPPPMDLD())
			{
				if (!PJMMMJFNDNM.TryGetValue(ACHJEBEPBOL, out var value))
				{
					value = GCJFBHJAFON.KIOMHMGBHLJ();
					PJMMMJFNDNM.Add(ACHJEBEPBOL, value);
				}
				value.Add(FHFLFLBGJFG);
				if (!FDLHPLBPJCE.TryGetValue(FHFLFLBGJFG, out var value2))
				{
					value2 = GCJFBHJAFON.KIOMHMGBHLJ();
					FDLHPLBPJCE.Add(FHFLFLBGJFG, value2);
				}
				value2.Add(ACHJEBEPBOL);
				EFNKABBDJLN();
			}
		}
	}

	private class KKHNDGHJNIO : BDKNBOBMFJE
	{
		private readonly List<JMONJFCHFJH> GBEEPDGCIAP = new List<JMONJFCHFJH>();

		private readonly List<JMONJFCHFJH> AILPPINOOKO = new List<JMONJFCHFJH>();

		private readonly AJEEMIAPBIE PCEGKJEEPBI;

		private readonly FIEAPOKNKEC LKAFMKIMHFN;

		public KKHNDGHJNIO(AJEEMIAPBIE JPGKOJEIKCO, FIEAPOKNKEC HAPLHNDNOHO)
		{
			PCEGKJEEPBI = JPGKOJEIKCO;
			LKAFMKIMHFN = HAPLHNDNOHO;
		}

		public void EFOMLCBNGPJ(long LKKIOGEINOL)
		{
			if (PCEGKJEEPBI.MCNDFEIFPPL(LKKIOGEINOL, out var CALAGKJPPDG) && !LEODJPDDNKK(LKKIOGEINOL) && !CALAGKJPPDG.MGINOGEMPHH())
			{
				CALAGKJPPDG.DGFCIHCNDKP();
				if (CALAGKJPPDG.CHBHOPHEGHL())
				{
					EFJPHNGMANL(CALAGKJPPDG);
				}
				else
				{
					AILPPINOOKO.Add(CALAGKJPPDG);
				}
			}
		}

		private void EFJPHNGMANL(JMONJFCHFJH CALAGKJPPDG)
		{
			if (PCEGKJEEPBI.MCNDFEIFPPL(CALAGKJPPDG.IKGLCCPIDLH(), out var _))
			{
				LKAFMKIMHFN.AOMOJGJBAMI(CALAGKJPPDG.IKGLCCPIDLH());
				CALAGKJPPDG.IGLHALBFJMC();
			}
		}

		public bool LEODJPDDNKK(long LKKIOGEINOL)
		{
			if (AILPPINOOKO == null)
			{
				return false;
			}
			for (int i = 0; i < AILPPINOOKO.Count; i++)
			{
				JMONJFCHFJH jMONJFCHFJH = AILPPINOOKO.get_Item(i);
				if (jMONJFCHFJH != null && jMONJFCHFJH.IKGLCCPIDLH() == LKKIOGEINOL)
				{
					return true;
				}
			}
			return false;
		}

		public void Update()
		{
			GBEEPDGCIAP.Clear();
			GBEEPDGCIAP.AddRange(AILPPINOOKO);
			foreach (JMONJFCHFJH item in GBEEPDGCIAP)
			{
				if (!item.MGINOGEMPHH())
				{
					item.Update();
					if (item.CHBHOPHEGHL())
					{
						AILPPINOOKO.Remove(item);
						EFJPHNGMANL(item);
					}
				}
			}
		}

		public void AKJLLAOCPKB(long LKKIOGEINOL)
		{
			for (int num = AILPPINOOKO.Count - 1; num >= 0; num--)
			{
				JMONJFCHFJH jMONJFCHFJH = AILPPINOOKO.get_Item(num);
				if (jMONJFCHFJH.IKGLCCPIDLH() == LKKIOGEINOL && jMONJFCHFJH.AFFJPPPMDLD())
				{
					jMONJFCHFJH.OFCHJEBIIKP();
					HMBKBPBMGDN(jMONJFCHFJH);
					AILPPINOOKO.Remove(jMONJFCHFJH);
					break;
				}
			}
		}

		public void GCOIBHGFMOC()
		{
			GBEEPDGCIAP.Clear();
			AILPPINOOKO.Clear();
		}

		private void HMBKBPBMGDN(JMONJFCHFJH CALAGKJPPDG)
		{
			if (PCEGKJEEPBI.MCNDFEIFPPL(CALAGKJPPDG.IKGLCCPIDLH(), out var _))
			{
				LKAFMKIMHFN.CGFBPAJFCCG(CALAGKJPPDG.IKGLCCPIDLH());
				CALAGKJPPDG.IGLHALBFJMC();
			}
		}
	}

	public class JMNJKCMBFGC : CEEEABDKJKP
	{
		private static readonly global::CBJBMMNFNCJ<JMNJKCMBFGC> GCFFGJGKJLP = new global::CBJBMMNFNCJ<JMNJKCMBFGC>(16);

		private Action<JMONJFCHFJH, object> JIECDLANMFD;

		public override void IGLHALBFJMC()
		{
			GCFFGJGKJLP.GCOIBHGFMOC(this);
		}

		private void LPGHBBNLIFA(AJEEMIAPBIE JPGKOJEIKCO, Action<JMONJFCHFJH, object> INHMMFLLNJH, Action<JMONJFCHFJH, object> ONMMKLMEOID, object LCHDHKPOFMB)
		{
			JIECDLANMFD = INHMMFLLNJH;
			LPGHBBNLIFA(JPGKOJEIKCO, AHNDLOACHEB, null, ONMMKLMEOID, LCHDHKPOFMB);
		}

		public override void Clear()
		{
			base.Clear();
			JIECDLANMFD = null;
		}

		public static JMONJFCHFJH GEPGPCLFDMP(AJEEMIAPBIE JPGKOJEIKCO, Action<JMONJFCHFJH, object> INHMMFLLNJH, Action<JMONJFCHFJH, object> ONMMKLMEOID, object LCHDHKPOFMB)
		{
			JMNJKCMBFGC jMNJKCMBFGC = GCFFGJGKJLP.KIOMHMGBHLJ();
			jMNJKCMBFGC.LPGHBBNLIFA(JPGKOJEIKCO, INHMMFLLNJH, ONMMKLMEOID, LCHDHKPOFMB);
			return jMNJKCMBFGC;
		}

		private void AHNDLOACHEB(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB)
		{
			JIECDLANMFD?.Invoke(CALAGKJPPDG, LCHDHKPOFMB);
			HHJFKIFEALP();
		}
	}

	public class CEEEABDKJKP : KNNNIENEKNF
	{
		private static readonly global::CBJBMMNFNCJ<CEEEABDKJKP> GCFFGJGKJLP = new global::CBJBMMNFNCJ<CEEEABDKJKP>(16);

		private Action<JMONJFCHFJH, object> GOIKNAHJJGJ;

		private Action<JMONJFCHFJH, object> EPJJIPDKBHI;

		private Action<JMONJFCHFJH, object> KGEHLKFCCAF;

		private Action<JMONJFCHFJH, object> IHFFOFJHDPH;

		protected object CJCNPNHPIMH;

		public void NGGHIBNGJOP(Action<JMONJFCHFJH, object> JJKNCOLEFOO)
		{
			GOIKNAHJJGJ = (Action<JMONJFCHFJH, object>)Delegate.Combine(GOIKNAHJJGJ, JJKNCOLEFOO);
		}

		public override void Clear()
		{
			base.Clear();
			CJCNPNHPIMH = null;
			GOIKNAHJJGJ = null;
			EPJJIPDKBHI = null;
			KGEHLKFCCAF = null;
			IHFFOFJHDPH = null;
		}

		protected void LPGHBBNLIFA(AJEEMIAPBIE JPGKOJEIKCO, Action<JMONJFCHFJH, object> INHMMFLLNJH, Action<JMONJFCHFJH, object> LMKOAELFPNP, Action<JMONJFCHFJH, object> ONMMKLMEOID, object LCHDHKPOFMB)
		{
			LPGHBBNLIFA(JPGKOJEIKCO);
			GOIKNAHJJGJ = INHMMFLLNJH;
			EPJJIPDKBHI = LMKOAELFPNP;
			KGEHLKFCCAF = ONMMKLMEOID;
			CJCNPNHPIMH = LCHDHKPOFMB;
		}

		public static JMONJFCHFJH GEPGPCLFDMP(AJEEMIAPBIE JPGKOJEIKCO, Action<JMONJFCHFJH, object> INHMMFLLNJH, Action<JMONJFCHFJH, object> LMKOAELFPNP, Action<JMONJFCHFJH, object> ONMMKLMEOID, object LCHDHKPOFMB)
		{
			CEEEABDKJKP cEEEABDKJKP = GCFFGJGKJLP.KIOMHMGBHLJ();
			cEEEABDKJKP.LPGHBBNLIFA(JPGKOJEIKCO, INHMMFLLNJH, LMKOAELFPNP, ONMMKLMEOID, LCHDHKPOFMB);
			return cEEEABDKJKP;
		}

		public override void IGLHALBFJMC()
		{
			GCFFGJGKJLP.GCOIBHGFMOC(this);
		}

		public void OPBAHKDGJKJ(Action<JMONJFCHFJH, object> JJKNCOLEFOO)
		{
			IHFFOFJHDPH = (Action<JMONJFCHFJH, object>)Delegate.Combine(IHFFOFJHDPH, JJKNCOLEFOO);
		}

		public override void Update()
		{
			if (AFFJPPPMDLD())
			{
				EPJJIPDKBHI?.Invoke(this, CJCNPNHPIMH);
			}
		}

		public override void AKACFDCEELM()
		{
			base.AKACFDCEELM();
			IHFFOFJHDPH?.Invoke(this, CJCNPNHPIMH);
		}

		public void LANABCFKEAD(Action<JMONJFCHFJH, object> JJKNCOLEFOO)
		{
			KGEHLKFCCAF = (Action<JMONJFCHFJH, object>)Delegate.Combine(KGEHLKFCCAF, JJKNCOLEFOO);
		}

		public override void DGFCIHCNDKP()
		{
			GOIKNAHJJGJ?.Invoke(this, CJCNPNHPIMH);
		}

		public override void HHJFKIFEALP()
		{
			base.HHJFKIFEALP();
			KGEHLKFCCAF?.Invoke(this, CJCNPNHPIMH);
		}

		public void HKMIJDBMJIM(Action<JMONJFCHFJH, object> JJKNCOLEFOO)
		{
			EPJJIPDKBHI = (Action<JMONJFCHFJH, object>)Delegate.Combine(EPJJIPDKBHI, JJKNCOLEFOO);
		}
	}

	public abstract class KNNNIENEKNF : JMONJFCHFJH, MHENBDMLMAE
	{
		private bool NJGKICPJIHN;

		private bool HNDHBANIPJJ;

		private long DHPJGJHPAEF = -1L;

		protected AJEEMIAPBIE PCEGKJEEPBI;

		public virtual void AKACFDCEELM()
		{
		}

		public virtual void LCJPHCHEHGO()
		{
		}

		public long IKGLCCPIDLH()
		{
			return DHPJGJHPAEF;
		}

		protected void LPGHBBNLIFA(AJEEMIAPBIE AGFOOEIJDHF)
		{
			NJGKICPJIHN = false;
			HNDHBANIPJJ = false;
			PCEGKJEEPBI = AGFOOEIJDHF;
			PCEGKJEEPBI.NLECJBEIBCD(this);
		}

		public abstract void DGFCIHCNDKP();

		public void CNBIGEOONOG(JMONJFCHFJH PBOKJDDBOJO)
		{
			if (PBOKJDDBOJO != null)
			{
				PCEGKJEEPBI.NIKNGJHPGKD(IKGLCCPIDLH(), PBOKJDDBOJO.IKGLCCPIDLH());
			}
		}

		public virtual void Clear()
		{
			NJGKICPJIHN = true;
			HNDHBANIPJJ = false;
			PCEGKJEEPBI.PKECNKNONPF(this);
			DHPJGJHPAEF = -1L;
			PCEGKJEEPBI = null;
		}

		public bool CHBHOPHEGHL()
		{
			return NJGKICPJIHN;
		}

		public virtual void OFCHJEBIIKP()
		{
			HNDHBANIPJJ = true;
			AKACFDCEELM();
		}

		public abstract void Update();

		public abstract void IGLHALBFJMC();

		public bool MGINOGEMPHH()
		{
			return HNDHBANIPJJ;
		}

		public bool AFFJPPPMDLD()
		{
			if (!NJGKICPJIHN)
			{
				return !HNDHBANIPJJ;
			}
			return false;
		}

		public virtual void HHJFKIFEALP()
		{
			NJGKICPJIHN = true;
			LCJPHCHEHGO();
		}

		public void OGFBBIAJFJN(long DKKABLOAFPE)
		{
			DHPJGJHPAEF = DKKABLOAFPE;
		}
	}

	public class BFPBGKGEHGH : CEEEABDKJKP
	{
		private static global::CBJBMMNFNCJ<BFPBGKGEHGH> GCFFGJGKJLP = new global::CBJBMMNFNCJ<BFPBGKGEHGH>(16);

		protected HashSet<long> KHAPPDADDPB = new HashSet<long>();

		private long HDHOPBJCDKG = -1L;

		protected int KBCKCEDELLF;

		public void PJAPHGONDLO(JMONJFCHFJH CALAGKJPPDG)
		{
			if (CALAGKJPPDG != null)
			{
				KHAPPDADDPB.Add(CALAGKJPPDG.IKGLCCPIDLH());
			}
		}

		public float EKLJGFHEIMJ()
		{
			if (KBCKCEDELLF == 0)
			{
				return 1f;
			}
			return 1f - (float)KHAPPDADDPB.Count * 1f / (float)KBCKCEDELLF;
		}

		public override void DGFCIHCNDKP()
		{
			OMLHKOMHNDO();
			base.DGFCIHCNDKP();
			HDHOPBJCDKG = -1L;
			FNJIJOGODDE();
		}

		public static BFPBGKGEHGH NHCPLHNBHBC(AJEEMIAPBIE JPGKOJEIKCO, Action<JMONJFCHFJH, object> IPCJKHBNEIK, object LCHDHKPOFMB)
		{
			BFPBGKGEHGH bFPBGKGEHGH = GCFFGJGKJLP.KIOMHMGBHLJ();
			bFPBGKGEHGH.LPGHBBNLIFA(JPGKOJEIKCO, IPCJKHBNEIK, LCHDHKPOFMB);
			return bFPBGKGEHGH;
		}

		protected void LPGHBBNLIFA(AJEEMIAPBIE JPGKOJEIKCO, Action<JMONJFCHFJH, object> IPCJKHBNEIK, object LCHDHKPOFMB)
		{
			LPGHBBNLIFA(JPGKOJEIKCO, null, null, IPCJKHBNEIK, LCHDHKPOFMB);
		}

		public override void OFCHJEBIIKP()
		{
			base.OFCHJEBIIKP();
			foreach (long item in KHAPPDADDPB)
			{
				PCEGKJEEPBI.AKJLLAOCPKB(item);
			}
			KHAPPDADDPB.Clear();
		}

		protected virtual void OMLHKOMHNDO()
		{
		}

		protected virtual void FNJIJOGODDE()
		{
			foreach (long item in KHAPPDADDPB)
			{
				PCEGKJEEPBI.KDOJKMKHMGB(item);
			}
			KBCKCEDELLF = KHAPPDADDPB.Count;
		}

		public override void Clear()
		{
			base.Clear();
			KHAPPDADDPB.Clear();
		}

		public override void HHJFKIFEALP()
		{
			if (KHAPPDADDPB != null)
			{
				foreach (long item in KHAPPDADDPB)
				{
					if (PCEGKJEEPBI.MCNDFEIFPPL(item, out var CALAGKJPPDG))
					{
						CALAGKJPPDG.HHJFKIFEALP();
					}
				}
				KHAPPDADDPB.Clear();
			}
			base.HHJFKIFEALP();
		}

		public override void Update()
		{
			base.Update();
			KHAPPDADDPB.RemoveWhere(EBJCOLPOCBB);
			if (KHAPPDADDPB.Count == 0)
			{
				HHJFKIFEALP();
			}
		}

		protected void LPGHBBNLIFA(AJEEMIAPBIE JPGKOJEIKCO, Action<JMONJFCHFJH, object> IPCJKHBNEIK, Action<JMONJFCHFJH, object> ADHBJGKCCLC, object LCHDHKPOFMB)
		{
			LPGHBBNLIFA(JPGKOJEIKCO, null, ADHBJGKCCLC, IPCJKHBNEIK, LCHDHKPOFMB);
		}

		public void LJNGHOCEPKB(List<long> PLDNADKNAIA)
		{
			if (PLDNADKNAIA != null)
			{
				PLDNADKNAIA.Clear();
				if (KHAPPDADDPB != null && KHAPPDADDPB.Count != 0)
				{
					PLDNADKNAIA.AddRange(KHAPPDADDPB);
				}
			}
		}

		private bool EBJCOLPOCBB(long LKKIOGEINOL)
		{
			JMONJFCHFJH CALAGKJPPDG;
			return !PCEGKJEEPBI.MCNDFEIFPPL(LKKIOGEINOL, out CALAGKJPPDG);
		}

		public static BFPBGKGEHGH NHCPLHNBHBC(AJEEMIAPBIE JPGKOJEIKCO, Action<JMONJFCHFJH, object> IPCJKHBNEIK, Action<JMONJFCHFJH, object> ADHBJGKCCLC, object LCHDHKPOFMB)
		{
			BFPBGKGEHGH bFPBGKGEHGH = GCFFGJGKJLP.KIOMHMGBHLJ();
			bFPBGKGEHGH.LPGHBBNLIFA(JPGKOJEIKCO, IPCJKHBNEIK, ADHBJGKCCLC, LCHDHKPOFMB);
			return bFPBGKGEHGH;
		}

		public void DIFAFJEADCB(JMONJFCHFJH CALAGKJPPDG)
		{
			if (CALAGKJPPDG != null)
			{
				PCEGKJEEPBI.MCNDFEIFPPL(HDHOPBJCDKG, out var CALAGKJPPDG2);
				if (CALAGKJPPDG2 != CALAGKJPPDG)
				{
					CALAGKJPPDG.CNBIGEOONOG(CALAGKJPPDG2);
					CALAGKJPPDG2 = CALAGKJPPDG;
					HDHOPBJCDKG = CALAGKJPPDG.IKGLCCPIDLH();
				}
				PJAPHGONDLO(CALAGKJPPDG2);
			}
		}

		public override void IGLHALBFJMC()
		{
			GCFFGJGKJLP.GCOIBHGFMOC(this);
		}
	}

	private readonly Dictionary<long, JMONJFCHFJH> GBOMIMLFNNK = new Dictionary<long, JMONJFCHFJH>();

	private readonly FIEAPOKNKEC EADNNJGBPGP;

	private readonly BDKNBOBMFJE KKGJOJDFMIL;

	private long GFCJFCAAOPE;

	public void KDOJKMKHMGB(long LKKIOGEINOL)
	{
		EADNNJGBPGP.KDOJKMKHMGB(LKKIOGEINOL);
	}

	public bool MKBACBHADCP()
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void CGFBPAJFCCG(long LKKIOGEINOL)
	{
		EADNNJGBPGP.CGFBPAJFCCG(LKKIOGEINOL);
	}

	public bool MCNDFEIFPPL(long LKKIOGEINOL, out JMONJFCHFJH CALAGKJPPDG)
	{
		return GBOMIMLFNNK.TryGetValue(LKKIOGEINOL, out CALAGKJPPDG);
	}

	public void NIKNGJHPGKD(long LKKIOGEINOL, long BHNPECKDILM)
	{
		EADNNJGBPGP.NIKNGJHPGKD(LKKIOGEINOL, BHNPECKDILM);
	}

	public NJAHFIIIBEB()
	{
		KKGJOJDFMIL = new KKHNDGHJNIO(this, this);
		EADNNJGBPGP = new BLAKPLLBDNC(this, this);
	}

	public void NLECJBEIBCD(JMONJFCHFJH EFACOFMGMHM)
	{
		if (EFACOFMGMHM != null && EFACOFMGMHM.IKGLCCPIDLH() == -1)
		{
			do
			{
				GFCJFCAAOPE++;
			}
			while (GBOMIMLFNNK.ContainsKey(GFCJFCAAOPE));
			EFACOFMGMHM.OGFBBIAJFJN(GFCJFCAAOPE);
			GBOMIMLFNNK.Add(EFACOFMGMHM.IKGLCCPIDLH(), EFACOFMGMHM);
		}
	}

	public void AKJLLAOCPKB(long LKKIOGEINOL)
	{
		if (OGEGNMPPAFJ(LKKIOGEINOL))
		{
			KKGJOJDFMIL.AKJLLAOCPKB(LKKIOGEINOL);
			EADNNJGBPGP.AKJLLAOCPKB(LKKIOGEINOL);
		}
	}

	public void Update()
	{
		EADNNJGBPGP.Update();
		KKGJOJDFMIL.Update();
	}

	public void POHGBLCGMIH(long LKKIOGEINOL)
	{
		EADNNJGBPGP.POHGBLCGMIH(LKKIOGEINOL);
	}

	public void EFOMLCBNGPJ(long LKKIOGEINOL)
	{
		KKGJOJDFMIL.EFOMLCBNGPJ(LKKIOGEINOL);
	}

	public void GCOIBHGFMOC()
	{
		GBOMIMLFNNK.Clear();
		EADNNJGBPGP.GCOIBHGFMOC();
	}

	public void KDOJKMKHMGB(JMONJFCHFJH NHIMADMIKGI, JMONJFCHFJH PBOKJDDBOJO = null)
	{
		NHIMADMIKGI.CNBIGEOONOG(PBOKJDDBOJO);
		EADNNJGBPGP.KDOJKMKHMGB(NHIMADMIKGI.IKGLCCPIDLH());
	}

	public void PKECNKNONPF(JMONJFCHFJH EFACOFMGMHM)
	{
		GBOMIMLFNNK.Remove(EFACOFMGMHM.IKGLCCPIDLH());
	}

	public bool LEODJPDDNKK(long LKKIOGEINOL)
	{
		if (!OGEGNMPPAFJ(LKKIOGEINOL))
		{
			return false;
		}
		return KKGJOJDFMIL.LEODJPDDNKK(LKKIOGEINOL);
	}

	public bool OGEGNMPPAFJ(long IHCHOJFOAAJ)
	{
		return GBOMIMLFNNK.ContainsKey(IHCHOJFOAAJ);
	}

	public void AOMOJGJBAMI(long LKKIOGEINOL, bool LFJOKNIBFFI = true)
	{
		EADNNJGBPGP.AOMOJGJBAMI(LKKIOGEINOL, LFJOKNIBFFI);
	}
}

using System;
using System.Collections.Generic;
using System.Text;
using LogEngine;
using UnityEngine;
using UnityEngine.Rendering;

public class EGKDPIHBGIH
{
	public struct DDAIKJHOJAK
	{
		public MeshResBase.MeshResItem FMDBAPMHMOL;

		public Transform EEHCDCMKBBN;

		public string IIMMHPPFGCD;

		public static int CJPDIFKLPEO;

		public void LCJPHCHEHGO(bool DAEMJHOIEDL, MGHLKIGPKHH BKAAJALFCPE)
		{
			if (DAEMJHOIEDL)
			{
				_ = (bool)EEHCDCMKBBN;
			}
		}

		public static DDAIKJHOJAK HKLHANAMGJN(string IIMMHPPFGCD, MeshResBase.MeshResItem FMDBAPMHMOL, Transform EEHCDCMKBBN)
		{
			CJPDIFKLPEO++;
			return new DDAIKJHOJAK
			{
				EEHCDCMKBBN = EEHCDCMKBBN,
				FMDBAPMHMOL = FMDBAPMHMOL,
				IIMMHPPFGCD = IIMMHPPFGCD
			};
		}
	}

	public class GCCDAAHMMPB
	{
		private static ObjectPool<GCCDAAHMMPB> FCHMIKPAOOL;

		private static int CPHIFOPJLLM;

		public int GCCCHIGPJMG;

		public bool ADCHKENGJIM;

		private ObjectPool<GCCDAAHMMPB> JEKBCECGHJP;

		private EGKDPIHBGIH PKIDNMFEDKI;

		private Action<bool, bool> MLOHNHNKGFO;

		private Dictionary<MGHLKIGPKHH, Queue<DDAIKJHOJAK>> HCOOIDAADAF = new Dictionary<MGHLKIGPKHH, Queue<DDAIKJHOJAK>>();

		private StringBuilder KGLMPLILFFD = new StringBuilder();

		private void GLBGBLFOMND(bool DAEMJHOIEDL, MGHLKIGPKHH BKAAJALFCPE)
		{
			PKIDNMFEDKI?.LAGFGIFBIEE(BKAAJALFCPE.IIMMHPPFGCD, BKAAJALFCPE);
			if (!HCOOIDAADAF.TryGetValue(BKAAJALFCPE, out var value))
			{
				LoggerHelper.Error($"完成Group任务是发现找不到任务条目的Group任务 insId = {GCCCHIGPJMG}");
				return;
			}
			while (value.Count > 0)
			{
				DDAIKJHOJAK dDAIKJHOJAK = value.Dequeue();
				try
				{
					dDAIKJHOJAK.LCJPHCHEHGO(DAEMJHOIEDL, BKAAJALFCPE);
				}
				catch (Exception message)
				{
					LoggerHelper.Error(message);
				}
			}
			HCOOIDAADAF.Remove(BKAAJALFCPE);
			if (ONLPMPFPNBC())
			{
				GPKIMPKLEEC(DAEMJHOIEDL, ADCHKENGJIM);
				GCOIBHGFMOC();
			}
		}

		public void HELKFDBANBP(MGHLKIGPKHH BKAAJALFCPE, DDAIKJHOJAK CALAGKJPPDG)
		{
			if (!HCOOIDAADAF.TryGetValue(BKAAJALFCPE, out var value))
			{
				value = new Queue<DDAIKJHOJAK>();
				HCOOIDAADAF.Add(BKAAJALFCPE, value);
			}
			value.Enqueue(CALAGKJPPDG);
			BKAAJALFCPE.DFIMECALNMG(GLBGBLFOMND);
		}

		public override string ToString()
		{
			KGLMPLILFFD.Clear();
			foreach (KeyValuePair<MGHLKIGPKHH, Queue<DDAIKJHOJAK>> item in HCOOIDAADAF)
			{
				KGLMPLILFFD.Append(item.Key);
				KGLMPLILFFD.Append("-");
			}
			return $"{GCCCHIGPJMG} - {KGLMPLILFFD.ToString()}";
		}

		public bool ONLPMPFPNBC()
		{
			return HCOOIDAADAF.Count <= 0;
		}

		public void KLCHGOALOBM(Action<bool, bool> INIPMPJJLLO)
		{
			MLOHNHNKGFO = INIPMPJJLLO;
		}

		public void GCOIBHGFMOC()
		{
			PKIDNMFEDKI?.HOKPNNGLPBB.Remove(this);
			HCOOIDAADAF.Clear();
			if (JEKBCECGHJP != null)
			{
				JEKBCECGHJP.Release(this);
			}
			GCCCHIGPJMG = 0;
			ADCHKENGJIM = false;
			JEKBCECGHJP = null;
			PKIDNMFEDKI = null;
			MLOHNHNKGFO = null;
		}

		public static GCCDAAHMMPB CPHAJOBJLKL(ObjectPool<GCCDAAHMMPB> JEKBCECGHJP, EGKDPIHBGIH PKIDNMFEDKI)
		{
			try
			{
				GCCDAAHMMPB gCCDAAHMMPB = JEKBCECGHJP.Get();
				gCCDAAHMMPB.JEKBCECGHJP = JEKBCECGHJP;
				gCCDAAHMMPB.AJDJGIBPJBJ(PKIDNMFEDKI);
				return gCCDAAHMMPB;
			}
			catch (Exception message)
			{
				LoggerHelper.Error(message);
			}
			return null;
		}

		private void AJDJGIBPJBJ(EGKDPIHBGIH PKIDNMFEDKI)
		{
			this.PKIDNMFEDKI = PKIDNMFEDKI;
			GCCCHIGPJMG = CPHIFOPJLLM++;
		}

		public static GCCDAAHMMPB CPHAJOBJLKL(EGKDPIHBGIH PKIDNMFEDKI)
		{
			ObjectPool<GCCDAAHMMPB> objectPool = null;
			if (DMAIBPDOCDD.EGPFGPMFEAO != null)
			{
				objectPool = DMAIBPDOCDD.EGPFGPMFEAO.NPMHNKHAJKP;
			}
			if (objectPool == null)
			{
				if (FCHMIKPAOOL == null)
				{
					FCHMIKPAOOL = new ObjectPool<GCCDAAHMMPB>(null, null);
				}
				objectPool = FCHMIKPAOOL;
			}
			return CPHAJOBJLKL(objectPool, PKIDNMFEDKI);
		}

		private void GPKIMPKLEEC(bool DAEMJHOIEDL, bool ADCHKENGJIM)
		{
			MFOJJCADFLK.HEBCLOINAKO(ref MLOHNHNKGFO, DAEMJHOIEDL, ADCHKENGJIM);
		}
	}

	private Dictionary<string, Dictionary<MeshResBase.MeshResItem, MGHLKIGPKHH>> AFDMADBOGOC = new Dictionary<string, Dictionary<MeshResBase.MeshResItem, MGHLKIGPKHH>>();

	private Dictionary<string, HashSet<MGHLKIGPKHH>> AFBNLINNDPF = new Dictionary<string, HashSet<MGHLKIGPKHH>>();

	private Queue<MGHLKIGPKHH> DLNADBFOFBM = new Queue<MGHLKIGPKHH>();

	private GCCDAAHMMPB GIHKPNEBBEF;

	private HashSet<GCCDAAHMMPB> HOKPNNGLPBB = new HashSet<GCCDAAHMMPB>();

	private static Queue<GCCDAAHMMPB> CJDEIDBEMKH = new Queue<GCCDAAHMMPB>();

	public bool EFPIIBJIGCB(string LCHEENAAGGA)
	{
		if (!EMKGNJFKGLB())
		{
			return false;
		}
		if (!AFBNLINNDPF.TryGetValue(LCHEENAAGGA, out var value))
		{
			return false;
		}
		return value.Count > 0;
	}

	public bool BIHEJGCNEJG(string EHBECDHHMPJ)
	{
		if (!AFDMADBOGOC.TryGetValue(EHBECDHHMPJ, out var value))
		{
			return false;
		}
		foreach (KeyValuePair<MeshResBase.MeshResItem, MGHLKIGPKHH> item in value)
		{
			if (!item.Value.BIHEJGCNEJG())
			{
				return false;
			}
		}
		return true;
	}

	public bool MHBPBPHKIFO(string EHBECDHHMPJ)
	{
		if (!AFDMADBOGOC.TryGetValue(EHBECDHHMPJ, out var value))
		{
			return false;
		}
		foreach (KeyValuePair<MeshResBase.MeshResItem, MGHLKIGPKHH> item in value)
		{
			if (!item.Value.EFPIIBJIGCB())
			{
				return false;
			}
		}
		return value.Count > 0;
	}

	public bool OCJOEOMPEGE(ref List<MGHLKIGPKHH> KBMPOKJEBBC)
	{
		if (KBMPOKJEBBC == null)
		{
			KBMPOKJEBBC = new List<MGHLKIGPKHH>();
		}
		KBMPOKJEBBC.Clear();
		if (AFBNLINNDPF == null || AFBNLINNDPF.Count <= 0)
		{
			return false;
		}
		foreach (KeyValuePair<string, HashSet<MGHLKIGPKHH>> item in AFBNLINNDPF)
		{
			foreach (MGHLKIGPKHH item2 in item.Value)
			{
				if (item2.EFPIIBJIGCB())
				{
					KBMPOKJEBBC.Add(item2);
				}
			}
		}
		return true;
	}

	public bool OCJOEOMPEGE(string EHBECDHHMPJ, ref List<MGHLKIGPKHH> FJCKKPPFOEF)
	{
		if (FJCKKPPFOEF == null)
		{
			FJCKKPPFOEF = new List<MGHLKIGPKHH>();
		}
		if (!AFBNLINNDPF.TryGetValue(EHBECDHHMPJ, out var value))
		{
			return false;
		}
		foreach (MGHLKIGPKHH item in value)
		{
			if (item.EFPIIBJIGCB())
			{
				FJCKKPPFOEF.Add(item);
			}
		}
		return true;
	}

	public void KLCHGOALOBM(Action<bool, bool> INIPMPJJLLO)
	{
		if (GIHKPNEBBEF == null || DLNADBFOFBM.Count <= 0)
		{
			LoggerHelper.Error("没有添加任何Task");
			return;
		}
		HOKPNNGLPBB.Add(GIHKPNEBBEF);
		bool flag = false;
		foreach (MGHLKIGPKHH item in DLNADBFOFBM)
		{
			flag |= !item.EFPIIBJIGCB();
		}
		GIHKPNEBBEF.ADCHKENGJIM = flag;
		GIHKPNEBBEF.KLCHGOALOBM(INIPMPJJLLO);
		GIHKPNEBBEF = null;
		while (DLNADBFOFBM.Count > 0)
		{
			DLNADBFOFBM.Dequeue().HFDNMPEBACM();
		}
	}

	private void LAGFGIFBIEE(string LCHEENAAGGA, MGHLKIGPKHH AFPCHPEEHIB)
	{
		if (!AFBNLINNDPF.TryGetValue(LCHEENAAGGA, out var value))
		{
			value = new HashSet<MGHLKIGPKHH>();
			AFBNLINNDPF.Add(LCHEENAAGGA, value);
		}
		value.Add(AFPCHPEEHIB);
	}

	public bool EMKGNJFKGLB()
	{
		return HOKPNNGLPBB.Count <= 0;
	}

	public void CBPCMFFEFND()
	{
		LBDJNNJCFND();
		foreach (KeyValuePair<string, Dictionary<MeshResBase.MeshResItem, MGHLKIGPKHH>> item in AFDMADBOGOC)
		{
			Dictionary<MeshResBase.MeshResItem, MGHLKIGPKHH> value = item.Value;
			if (value == null)
			{
				continue;
			}
			foreach (KeyValuePair<MeshResBase.MeshResItem, MGHLKIGPKHH> item2 in value)
			{
				item2.Value?.FKBEHNIDJED();
			}
		}
		AFDMADBOGOC.Clear();
		AFBNLINNDPF.Clear();
	}

	public void HELKFDBANBP(Transform GHMGOINFCAC, string LCHEENAAGGA, MeshResBase.MeshResItem FMDBAPMHMOL)
	{
		if (!AFDMADBOGOC.TryGetValue(LCHEENAAGGA, out var value))
		{
			value = new Dictionary<MeshResBase.MeshResItem, MGHLKIGPKHH>();
			AFDMADBOGOC.Add(LCHEENAAGGA, value);
		}
		if (!value.TryGetValue(FMDBAPMHMOL, out var value2))
		{
			value2 = new MGHLKIGPKHH(LCHEENAAGGA, FMDBAPMHMOL);
			value.Add(FMDBAPMHMOL, value2);
		}
		if (GIHKPNEBBEF == null)
		{
			GIHKPNEBBEF = GCCDAAHMMPB.CPHAJOBJLKL(this);
		}
		GIHKPNEBBEF.HELKFDBANBP(value2, DDAIKJHOJAK.HKLHANAMGJN(LCHEENAAGGA, FMDBAPMHMOL, GHMGOINFCAC));
		if (!DLNADBFOFBM.Contains(value2))
		{
			DLNADBFOFBM.Enqueue(value2);
		}
	}

	public void LBDJNNJCFND()
	{
		if (HOKPNNGLPBB != null)
		{
			foreach (GCCDAAHMMPB item in HOKPNNGLPBB)
			{
				CJDEIDBEMKH.Enqueue(item);
			}
			HOKPNNGLPBB.Clear();
			while (CJDEIDBEMKH.Count > 0)
			{
				CJDEIDBEMKH.Dequeue().GCOIBHGFMOC();
			}
		}
		GIHKPNEBBEF?.GCOIBHGFMOC();
		GIHKPNEBBEF = null;
		DLNADBFOFBM.Clear();
	}

	public void LBKGFODLJCN(string EGMNGJHACHK)
	{
		if (AFDMADBOGOC.TryGetValue(EGMNGJHACHK, out var value))
		{
			foreach (KeyValuePair<MeshResBase.MeshResItem, MGHLKIGPKHH> item in value)
			{
				item.Value.GCOIBHGFMOC();
			}
		}
		AFBNLINNDPF.Remove(EGMNGJHACHK);
	}

	private void NLMGGEKFNJM(string LCHEENAAGGA, MGHLKIGPKHH AFPCHPEEHIB)
	{
		if (AFBNLINNDPF.TryGetValue(LCHEENAAGGA, out var value))
		{
			value.Remove(AFPCHPEEHIB);
			if (value.Count <= 0)
			{
				AFBNLINNDPF.Remove(LCHEENAAGGA);
			}
		}
	}

	public int CPJPGCBFKFN()
	{
		return DLNADBFOFBM.Count;
	}
}

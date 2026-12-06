using System;
using System.Collections.Generic;

internal sealed class FHEBPJKPDNP<T> where T : AANOKGAHDPC, new()
{
	private readonly Stack<global::JMOPPNCAMMC<T>> FAIAIPCHKIP;

	private readonly global::LJKDKJLMENA<global::JMOPPNCAMMC<T>> NBHIMNIJMMK;

	private readonly global::LJKDKJLMENA<T> FBLGLCOPHCP;

	private bool KDCEMJJNHMA;

	public bool FPHPIGPBFAB
	{
		get
		{
			return KDCEMJJNHMA;
		}
		set
		{
			KDCEMJJNHMA = value;
		}
	}

	public int CCHACPDJAHA => NEBELKGMPEN + CNJBKOHPDLE;

	public int NEBELKGMPEN => FAIAIPCHKIP.Count;

	public int CNJBKOHPDLE => NBHIMNIJMMK.PLOJGEPEHHL;

	public int EDJCOFCECBL => FBLGLCOPHCP.PLOJGEPEHHL;

	public bool BKBJEAIKDHC(int NGKNEEBMAAD)
	{
		using (global::LJKDKJLMENA<T>.FNNIBMPKKIH fNNIBMPKKIH = FBLGLCOPHCP.GGGLCIHLBOA())
		{
			while (fNNIBMPKKIH.MoveNext())
			{
				T current = fNNIBMPKKIH.CPBCCELOMJJ;
				if (current.ADKKCCMNPCJ == NGKNEEBMAAD)
				{
					FBLGLCOPHCP.Remove(current);
					global::CBJBMMNFNCJ<T>.ReleaseGlobal(current);
					return true;
				}
			}
		}
		LinkedListNode<global::JMOPPNCAMMC<T>> linkedListNode = NBHIMNIJMMK.AMIMBJODCHH;
		while (linkedListNode != null)
		{
			LinkedListNode<global::JMOPPNCAMMC<T>> next = linkedListNode.Next;
			global::JMOPPNCAMMC<T> value = linkedListNode.Value;
			T val = value.LKENPCMGGMN;
			if (val.ADKKCCMNPCJ == NGKNEEBMAAD)
			{
				value.GGMBBFPLMHH();
				FAIAIPCHKIP.Push(value);
				NBHIMNIJMMK.BPHECINOEEH(linkedListNode);
				global::CBJBMMNFNCJ<T>.ReleaseGlobal(val);
				return true;
			}
			linkedListNode = next;
		}
		return false;
	}

	public void HELKFDBANBP(T CALAGKJPPDG)
	{
		LinkedListNode<T> linkedListNode = FBLGLCOPHCP.PLMDONKADHH;
		while (linkedListNode != null && CALAGKJPPDG.GMMDDKGEFAI > linkedListNode.Value.GMMDDKGEFAI)
		{
			linkedListNode = linkedListNode.Previous;
		}
		if (linkedListNode != null)
		{
			FBLGLCOPHCP.GBEKFBAHKJH(linkedListNode, CALAGKJPPDG);
		}
		else
		{
			FBLGLCOPHCP.HCKPJJHBOCF(CALAGKJPPDG);
		}
	}

	public FHEBPJKPDNP()
	{
		FAIAIPCHKIP = new Stack<global::JMOPPNCAMMC<T>>();
		NBHIMNIJMMK = new global::LJKDKJLMENA<global::JMOPPNCAMMC<T>>();
		FBLGLCOPHCP = new global::LJKDKJLMENA<T>();
		KDCEMJJNHMA = false;
	}

	public int JDOKDMGBLAC(string LCHEENAAGGA)
	{
		int num = 0;
		LinkedListNode<T> linkedListNode = FBLGLCOPHCP.AMIMBJODCHH;
		while (linkedListNode != null)
		{
			LinkedListNode<T> next = linkedListNode.Next;
			T value = linkedListNode.Value;
			if (value.OBMPCABEPHF == LCHEENAAGGA)
			{
				FBLGLCOPHCP.BPHECINOEEH(linkedListNode);
				global::CBJBMMNFNCJ<T>.ReleaseGlobal(value);
				num++;
			}
			linkedListNode = next;
		}
		LinkedListNode<global::JMOPPNCAMMC<T>> linkedListNode2 = NBHIMNIJMMK.AMIMBJODCHH;
		while (linkedListNode2 != null)
		{
			LinkedListNode<global::JMOPPNCAMMC<T>> next2 = linkedListNode2.Next;
			global::JMOPPNCAMMC<T> value2 = linkedListNode2.Value;
			T val = value2.LKENPCMGGMN;
			if (val.OBMPCABEPHF == LCHEENAAGGA)
			{
				value2.GGMBBFPLMHH();
				FAIAIPCHKIP.Push(value2);
				NBHIMNIJMMK.BPHECINOEEH(linkedListNode2);
				global::CBJBMMNFNCJ<T>.ReleaseGlobal(val);
				num++;
			}
			linkedListNode2 = next2;
		}
		return num;
	}

	public int PBDLLOJCFCK()
	{
		int result = FBLGLCOPHCP.PLOJGEPEHHL + NBHIMNIJMMK.PLOJGEPEHHL;
		using (global::LJKDKJLMENA<T>.FNNIBMPKKIH fNNIBMPKKIH = FBLGLCOPHCP.GGGLCIHLBOA())
		{
			while (fNNIBMPKKIH.MoveNext())
			{
				global::CBJBMMNFNCJ<T>.ReleaseGlobal(fNNIBMPKKIH.CPBCCELOMJJ);
			}
		}
		FBLGLCOPHCP.Clear();
		using (global::LJKDKJLMENA<global::JMOPPNCAMMC<T>>.FNNIBMPKKIH fNNIBMPKKIH2 = NBHIMNIJMMK.GGGLCIHLBOA())
		{
			while (fNNIBMPKKIH2.MoveNext())
			{
				global::JMOPPNCAMMC<T> current = fNNIBMPKKIH2.CPBCCELOMJJ;
				T obj = current.LKENPCMGGMN;
				current.GGMBBFPLMHH();
				FAIAIPCHKIP.Push(current);
				global::CBJBMMNFNCJ<T>.ReleaseGlobal(obj);
			}
		}
		NBHIMNIJMMK.Clear();
		return result;
	}

	public void AHDIOGBBOHK(string LCHEENAAGGA, List<AEMBFNBBPAN> JNPKKNPHAOK)
	{
		if (JNPKKNPHAOK == null)
		{
			throw new Exception("Results is invalid.");
		}
		JNPKKNPHAOK.Clear();
		using (global::LJKDKJLMENA<global::JMOPPNCAMMC<T>>.FNNIBMPKKIH fNNIBMPKKIH = NBHIMNIJMMK.GGGLCIHLBOA())
		{
			while (fNNIBMPKKIH.MoveNext())
			{
				T val = fNNIBMPKKIH.CPBCCELOMJJ.LKENPCMGGMN;
				if (val.OBMPCABEPHF == LCHEENAAGGA)
				{
					JNPKKNPHAOK.Add(new AEMBFNBBPAN(val.ADKKCCMNPCJ, val.OBMPCABEPHF, val.GMMDDKGEFAI, val.CEGOMBCLFEM, (!val.JKPOJKJHLAM) ? MGMJLPEHNMC.Doing : MGMJLPEHNMC.Done, val.CBKAMNBKFLA));
				}
			}
		}
		using global::LJKDKJLMENA<T>.FNNIBMPKKIH fNNIBMPKKIH2 = FBLGLCOPHCP.GGGLCIHLBOA();
		while (fNNIBMPKKIH2.MoveNext())
		{
			T current = fNNIBMPKKIH2.CPBCCELOMJJ;
			if (current.OBMPCABEPHF == LCHEENAAGGA)
			{
				JNPKKNPHAOK.Add(new AEMBFNBBPAN(current.ADKKCCMNPCJ, current.OBMPCABEPHF, current.GMMDDKGEFAI, current.CEGOMBCLFEM, MGMJLPEHNMC.Todo, current.CBKAMNBKFLA));
			}
		}
	}

	public void Update(float LPEDLCHNPJK, float AANEOANGHGB)
	{
		if (!KDCEMJJNHMA)
		{
			LMFJELJBDLA(LPEDLCHNPJK, AANEOANGHGB);
			DAKGKJBADIH(LPEDLCHNPJK, AANEOANGHGB);
		}
	}

	private void DAKGKJBADIH(float LPEDLCHNPJK, float AANEOANGHGB)
	{
		LinkedListNode<T> linkedListNode = FBLGLCOPHCP.AMIMBJODCHH;
		while (linkedListNode != null && NEBELKGMPEN > 0)
		{
			global::JMOPPNCAMMC<T> jMOPPNCAMMC = FAIAIPCHKIP.Pop();
			LinkedListNode<global::JMOPPNCAMMC<T>> nMHIDLMLBHE = NBHIMNIJMMK.FKPMEJDGPIH(jMOPPNCAMMC);
			T value = linkedListNode.Value;
			LinkedListNode<T> next = linkedListNode.Next;
			GCDOLADALPJ gCDOLADALPJ = jMOPPNCAMMC.Start(value);
			if (gCDOLADALPJ == GCDOLADALPJ.Done || gCDOLADALPJ == GCDOLADALPJ.HasToWait || gCDOLADALPJ == GCDOLADALPJ.UnknownError)
			{
				jMOPPNCAMMC.GGMBBFPLMHH();
				FAIAIPCHKIP.Push(jMOPPNCAMMC);
				NBHIMNIJMMK.BPHECINOEEH(nMHIDLMLBHE);
			}
			if (gCDOLADALPJ == GCDOLADALPJ.Done || gCDOLADALPJ == GCDOLADALPJ.CanResume || gCDOLADALPJ == GCDOLADALPJ.UnknownError)
			{
				FBLGLCOPHCP.BPHECINOEEH(linkedListNode);
			}
			if (gCDOLADALPJ == GCDOLADALPJ.Done || gCDOLADALPJ == GCDOLADALPJ.UnknownError)
			{
				global::CBJBMMNFNCJ<T>.ReleaseGlobal(value);
			}
			linkedListNode = next;
		}
	}

	public AEMBFNBBPAN[] AHDIOGBBOHK(string LCHEENAAGGA)
	{
		List<AEMBFNBBPAN> list = new List<AEMBFNBBPAN>();
		AHDIOGBBOHK(LCHEENAAGGA, list);
		return list.ToArray();
	}

	public AEMBFNBBPAN[] EHLEFKCKCFL()
	{
		int num = 0;
		AEMBFNBBPAN[] array = new AEMBFNBBPAN[NBHIMNIJMMK.PLOJGEPEHHL + FBLGLCOPHCP.PLOJGEPEHHL];
		using (global::LJKDKJLMENA<global::JMOPPNCAMMC<T>>.FNNIBMPKKIH fNNIBMPKKIH = NBHIMNIJMMK.GGGLCIHLBOA())
		{
			while (fNNIBMPKKIH.MoveNext())
			{
				T val = fNNIBMPKKIH.CPBCCELOMJJ.LKENPCMGGMN;
				array[num++] = new AEMBFNBBPAN(val.ADKKCCMNPCJ, val.OBMPCABEPHF, val.GMMDDKGEFAI, val.CEGOMBCLFEM, (!val.JKPOJKJHLAM) ? MGMJLPEHNMC.Doing : MGMJLPEHNMC.Done, val.CBKAMNBKFLA);
			}
		}
		using global::LJKDKJLMENA<T>.FNNIBMPKKIH fNNIBMPKKIH2 = FBLGLCOPHCP.GGGLCIHLBOA();
		while (fNNIBMPKKIH2.MoveNext())
		{
			T current = fNNIBMPKKIH2.CPBCCELOMJJ;
			array[num++] = new AEMBFNBBPAN(current.ADKKCCMNPCJ, current.OBMPCABEPHF, current.GMMDDKGEFAI, current.CEGOMBCLFEM, MGMJLPEHNMC.Todo, current.CBKAMNBKFLA);
		}
		return array;
	}

	private void LMFJELJBDLA(float LPEDLCHNPJK, float AANEOANGHGB)
	{
		LinkedListNode<global::JMOPPNCAMMC<T>> linkedListNode = NBHIMNIJMMK.AMIMBJODCHH;
		while (linkedListNode != null)
		{
			T val = linkedListNode.Value.LKENPCMGGMN;
			if (!val.JKPOJKJHLAM)
			{
				linkedListNode.Value.Update(LPEDLCHNPJK, AANEOANGHGB);
				linkedListNode = linkedListNode.Next;
				continue;
			}
			LinkedListNode<global::JMOPPNCAMMC<T>> next = linkedListNode.Next;
			linkedListNode.Value.GGMBBFPLMHH();
			FAIAIPCHKIP.Push(linkedListNode.Value);
			NBHIMNIJMMK.BPHECINOEEH(linkedListNode);
			global::CBJBMMNFNCJ<T>.ReleaseGlobal(val);
			linkedListNode = next;
		}
	}

	public void EHLEFKCKCFL(List<AEMBFNBBPAN> JNPKKNPHAOK)
	{
		if (JNPKKNPHAOK == null)
		{
			throw new Exception("Results is invalid.");
		}
		JNPKKNPHAOK.Clear();
		using (global::LJKDKJLMENA<global::JMOPPNCAMMC<T>>.FNNIBMPKKIH fNNIBMPKKIH = NBHIMNIJMMK.GGGLCIHLBOA())
		{
			while (fNNIBMPKKIH.MoveNext())
			{
				T val = fNNIBMPKKIH.CPBCCELOMJJ.LKENPCMGGMN;
				JNPKKNPHAOK.Add(new AEMBFNBBPAN(val.ADKKCCMNPCJ, val.OBMPCABEPHF, val.GMMDDKGEFAI, val.CEGOMBCLFEM, (!val.JKPOJKJHLAM) ? MGMJLPEHNMC.Doing : MGMJLPEHNMC.Done, val.CBKAMNBKFLA));
			}
		}
		using global::LJKDKJLMENA<T>.FNNIBMPKKIH fNNIBMPKKIH2 = FBLGLCOPHCP.GGGLCIHLBOA();
		while (fNNIBMPKKIH2.MoveNext())
		{
			T current = fNNIBMPKKIH2.CPBCCELOMJJ;
			JNPKKNPHAOK.Add(new AEMBFNBBPAN(current.ADKKCCMNPCJ, current.OBMPCABEPHF, current.GMMDDKGEFAI, current.CEGOMBCLFEM, MGMJLPEHNMC.Todo, current.CBKAMNBKFLA));
		}
	}

	public AEMBFNBBPAN LOPKELKDMIC(int NGKNEEBMAAD)
	{
		using (global::LJKDKJLMENA<global::JMOPPNCAMMC<T>>.FNNIBMPKKIH fNNIBMPKKIH = NBHIMNIJMMK.GGGLCIHLBOA())
		{
			while (fNNIBMPKKIH.MoveNext())
			{
				T val = fNNIBMPKKIH.CPBCCELOMJJ.LKENPCMGGMN;
				if (val.ADKKCCMNPCJ == NGKNEEBMAAD)
				{
					return new AEMBFNBBPAN(val.ADKKCCMNPCJ, val.OBMPCABEPHF, val.GMMDDKGEFAI, val.CEGOMBCLFEM, (!val.JKPOJKJHLAM) ? MGMJLPEHNMC.Doing : MGMJLPEHNMC.Done, val.CBKAMNBKFLA);
				}
			}
		}
		using (global::LJKDKJLMENA<T>.FNNIBMPKKIH fNNIBMPKKIH2 = FBLGLCOPHCP.GGGLCIHLBOA())
		{
			while (fNNIBMPKKIH2.MoveNext())
			{
				T current = fNNIBMPKKIH2.CPBCCELOMJJ;
				if (current.ADKKCCMNPCJ == NGKNEEBMAAD)
				{
					return new AEMBFNBBPAN(current.ADKKCCMNPCJ, current.OBMPCABEPHF, current.GMMDDKGEFAI, current.CEGOMBCLFEM, MGMJLPEHNMC.Todo, current.CBKAMNBKFLA);
				}
			}
		}
		return default;
	}

	public void OPLAECLMDKP(global::JMOPPNCAMMC<T> BCEIOAPBEGC)
	{
		if (BCEIOAPBEGC == null)
		{
			throw new Exception("Task agent is invalid.");
		}
		BCEIOAPBEGC.NPDMGKJOMDO();
		FAIAIPCHKIP.Push(BCEIOAPBEGC);
	}

	public void KDJGOAOGOLM()
	{
		PBDLLOJCFCK();
		while (NEBELKGMPEN > 0)
		{
			FAIAIPCHKIP.Pop().KDJGOAOGOLM();
		}
	}
}

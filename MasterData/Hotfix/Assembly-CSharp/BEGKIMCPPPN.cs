using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class BEGKIMCPPPN
{
	private ICENIJBPLBI FJHAFKIGHJD;

	private Transform HPLGGGBLPLK;

	private List<KAMBEGFHHIE> NECGCELCJGJ;

	private ANBICAAHNEH IDDNMMOCKND;

	protected bool HGOBKHNHALA;

	private void LPGHBBNLIFA()
	{
		if (IDDNMMOCKND == null)
		{
			IDDNMMOCKND = new ANBICAAHNEH();
			IDDNMMOCKND.LPGHBBNLIFA(HPLGGGBLPLK);
		}
		IDDNMMOCKND.MABMPLIEKMO(ECACABAAFDJ: false);
	}

	public void HLLACDOKKMB()
	{
		IDDNMMOCKND.MABMPLIEKMO(ECACABAAFDJ: false);
		IDDNMMOCKND.FILLMFAJCPJ(NMBFAHLNFFF: false);
		if (HGOBKHNHALA)
		{
			IDDNMMOCKND.JALALEAHFGD = true;
			IDDNMMOCKND.GGBGMKDGHIJ = true;
			HGOBKHNHALA = false;
		}
	}

	public void Update()
	{
		IDDNMMOCKND?.Update();
	}

	private void LEJLAKHPGEE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		ABJMOLEAPHG();
	}

	public void JFFDGABJKFP()
	{
		IDDNMMOCKND.EKPCPAEGPCL = true;
	}

	public void EGKLJKGMMKH()
	{
		JLDBHJOIAHF();
	}

	public void LKNOAPNJEGE(BHJKFCLIGPC DMLAAAJAFLL)
	{
		Dictionary<long, LGKCHFJHBCM> dictionary = global::CBJBMMNFNCJ<Dictionary<long, LGKCHFJHBCM>>.BPNNBLKPKGL();
		DMLAAAJAFLL.FMBIAADNHFC(dictionary);
		HCMEGELGGDA eEOOMCEPCNB = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(DMLAAAJAFLL.DCMABPJDJHK);
		foreach (long key in dictionary.Keys)
		{
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(key);
			if (gEDOJPFMCMG != null && gEDOJPFMCMG.ABNKINHJJGO && !gEDOJPFMCMG.KHJNDMJFLDB && !gEDOJPFMCMG.IIKLIGKJFEH && DMLAAAJAFLL.GGAALOMNJBG(gEDOJPFMCMG.GPNEDNDNELJ))
			{
				KAMBEGFHHIE kAMBEGFHHIE = FJHAFKIGHJD.EEHDNOKMDPB(HPLGGGBLPLK);
				if (DMLAAAJAFLL.GDPFAFHJFJA(gEDOJPFMCMG.GPNEDNDNELJ, out var CBJNHMPKKCN))
				{
					kAMBEGFHHIE.PKBKGFGNFBL(eEOOMCEPCNB, gEDOJPFMCMG, CBJNHMPKKCN, DMLAAAJAFLL);
					NECGCELCJGJ.Add(kAMBEGFHHIE);
				}
			}
		}
		global::CBJBMMNFNCJ<Dictionary<long, LGKCHFJHBCM>>.ReleaseGlobal(dictionary);
	}

	public void ABJMOLEAPHG()
	{
		foreach (KAMBEGFHHIE item in NECGCELCJGJ)
		{
			FJHAFKIGHJD.EDLJJHODPGI(item);
		}
		NECGCELCJGJ.Clear();
	}

	public void NNMGKKMOFIC()
	{
		if (IDDNMMOCKND != null)
		{
			KDFHMDKDHAM();
		}
	}

	public BEGKIMCPPPN(Transform IIHMKDNGOAA)
	{
		Singleton<MessageSystemEx>.Instance.AddListener(611u, LEJLAKHPGEE);
		Singleton<MessageSystemEx>.Instance.AddListener(1144u, KDFHMDKDHAM);
		Singleton<MessageSystemEx>.Instance.AddListener(1145u, JLDBHJOIAHF);
		FJHAFKIGHJD = new ICENIJBPLBI();
		GameObject gameObject = new GameObject("PreviewNameplateRoot");
		gameObject.AddComponent<RectTransform>();
		gameObject.transform.SetParent(IIHMKDNGOAA, worldPositionStays: false);
		HPLGGGBLPLK = gameObject.transform;
		NECGCELCJGJ = new List<KAMBEGFHHIE>();
		LPGHBBNLIFA();
	}

	public void IOHHGFCCBFN()
	{
		if (IDDNMMOCKND != null)
		{
			IDDNMMOCKND?.HKENDAFNKBE.OAFJLFHLAHP();
			IDDNMMOCKND.EKPCPAEGPCL = false;
			IDDNMMOCKND.MABMPLIEKMO(ECACABAAFDJ: false, MIIJHNDPKFF: true);
		}
	}

	public void KDFHMDKDHAM(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		if (IDDNMMOCKND == null)
		{
			HGOBKHNHALA = true;
			return;
		}
		IDDNMMOCKND.BHKOOBJAOIO = 0;
		IDDNMMOCKND.JALALEAHFGD = true;
		IDDNMMOCKND.GGBGMKDGHIJ = true;
		IDDNMMOCKND.GGMBBFPLMHH();
	}

	public void KBIEPEIGKDF(Camera NKAPEHMHMDB, Camera CHDILGJOOFN)
	{
		foreach (KAMBEGFHHIE item in NECGCELCJGJ)
		{
			item.Update(NKAPEHMHMDB, CHDILGJOOFN);
		}
		IDDNMMOCKND?.KBIEPEIGKDF(NKAPEHMHMDB, CHDILGJOOFN);
	}

	public void GCOIBHGFMOC()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(611u, LEJLAKHPGEE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1144u, KDFHMDKDHAM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1145u, JLDBHJOIAHF);
		FJHAFKIGHJD.NIJCKENBIHJ();
		IDDNMMOCKND?.GCOIBHGFMOC();
		if (HPLGGGBLPLK?.gameObject != null)
		{
			Object.Destroy(HPLGGGBLPLK.gameObject);
		}
		HPLGGGBLPLK = null;
		IDDNMMOCKND = null;
		NECGCELCJGJ.Clear();
	}

	public void MLCBIPNBJLE(GEDOJPFMCMG IOJPEFJHEJM)
	{
		IDDNMMOCKND.MLCBIPNBJLE(IOJPEFJHEJM);
		IDDNMMOCKND.GONMDIAFIKN();
	}

	public void FILLMFAJCPJ(bool IMBDBDFDNLH)
	{
		IDDNMMOCKND.FILLMFAJCPJ(IMBDBDFDNLH);
	}

	public void JLDBHJOIAHF(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		HGOBKHNHALA = false;
		if (IDDNMMOCKND != null)
		{
			IDDNMMOCKND.JALALEAHFGD = false;
			IDDNMMOCKND.GGBGMKDGHIJ = false;
			IDDNMMOCKND.FILLMFAJCPJ(NMBFAHLNFFF: false);
		}
	}
}

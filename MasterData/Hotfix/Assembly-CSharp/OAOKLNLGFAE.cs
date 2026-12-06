using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DefaultExecutionOrder(-100)]
public class OAOKLNLGFAE : PFBMJGNNMAN
{
	private bool BIEKAAOFCKK;

	private bool GIPKOOEACIL;

	private Vector3 MAFGBGEHLBJ;

	private bool FEJOELJLKKB;

	private bool DLMCNIFHBME;

	private int NKIGHEAODAO = LayerMask.GetMask("DarkItem");

	private int JOFPHLEEPMC = LayerMask.GetMask("Enemy", "DynamicEnvironment");

	private int OKMPFKLEIIG = LayerMask.GetMask("Friend");

	private GraphicRaycaster ILEIMGNMGCK;

	private List<RaycastResult> JNPKKNPHAOK = new List<RaycastResult>();

	private RaycastHit[] FAGPDKMAFEB = new RaycastHit[10];

	private bool FHGFFADJGBF;

	private KFMHDCDLMCB PHIBEAPAAOC;

	private void DMBFMCEGCNJ()
	{
		if (CFDGJPJMHGL.AHLECPNCFJJ(GFInput.mousePosition, JOFPHLEEPMC, ILEIMGNMGCK, ref JNPKKNPHAOK, out var DKCCIKDMMLJ) && null != DKCCIKDMMLJ && DKCCIKDMMLJ.OBMPCABEPHF != 0 && DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(DKCCIKDMMLJ.OBMPCABEPHF, out var PLJIMODMACH))
		{
			BADMHDJFNBB.NJDAHKKCOKB.BLMJNLLLNMN.MMFOJPGINHO(105u, PLJIMODMACH);
		}
	}

	private void JCFDIHOEJPB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DLMCNIFHBME = true;
	}

	public override void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		CLGIGBJFFBF();
	}

	private void GCOIBHGFMOC(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		bool flag = false;
		if (GIPKOOEACIL || BIEKAAOFCKK)
		{
			flag = true;
		}
		if (flag)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1101006u, MAFGBGEHLBJ);
		}
	}

	public override void FLEEKHBILKG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1000009u, ADPGECBFCEN);
		Singleton<MessageSystemEx>.Instance.AddListener(1000022u, JCFDIHOEJPB);
	}

	private void JKPGOHCJIEL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FEJOELJLKKB = true;
	}

	public void AABKBDMJANA(Vector2 NECKPKCEBJM)
	{
		GIPKOOEACIL = false;
		BIEKAAOFCKK = true;
		MAFGBGEHLBJ = new Vector3(NECKPKCEBJM.x, 0f, NECKPKCEBJM.y);
	}

	private void ADPGECBFCEN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH();
		ILEIMGNMGCK = mCCHHLJGDBF.MLLNNPOCEDM.GetComponent<GraphicRaycaster>();
	}

	public override void GHPCAEGMIMN()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1000077u, GCOIBHGFMOC);
		Singleton<MessageSystemEx>.Instance.AddListener(1000079u, CLGIGBJFFBF);
		Singleton<MessageSystemEx>.Instance.AddListener(4010u, CLGIGBJFFBF);
		Singleton<MessageSystemEx>.Instance.AddListener(4009u, CLGIGBJFFBF);
		Singleton<MessageSystemEx>.Instance.AddListener(1001001u, JKPGOHCJIEL);
		Singleton<MessageSystemEx>.Instance.AddListener(1101002u, KGNJHCJHIIB);
	}

	public void BJBMHPDPNIE(Vector2 NECKPKCEBJM)
	{
		if (!(NECKPKCEBJM == Vector2.zero))
		{
			if (!GIPKOOEACIL)
			{
				GIPKOOEACIL = true;
				BIEKAAOFCKK = false;
			}
			MAFGBGEHLBJ = new Vector3(NECKPKCEBJM.x, 0f, NECKPKCEBJM.y);
		}
	}

	private void KGGIMIBJKBC()
	{
		if (CFDGJPJMHGL.OLCCEBBHMFP(GFInput.mousePosition, NKIGHEAODAO, ILEIMGNMGCK, LDDPMEJCKEG.Cat2 | LDDPMEJCKEG.Cat3, ref JNPKKNPHAOK, ref FAGPDKMAFEB, out var MCDILAKLOIG))
		{
			BDMBBEEBBJP bDMBBEEBBJP = MCDILAKLOIG.LINFLJAIAGP();
			if (bDMBBEEBBJP != null && ILMPNGLALOJ.NDFPDEFOCNE(bDMBBEEBBJP))
			{
				BADMHDJFNBB.NJDAHKKCOKB.BLMJNLLLNMN.MMFOJPGINHO(105u, bDMBBEEBBJP);
			}
		}
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (DLMCNIFHBME && !DMAIBPDOCDD.CNEGNMJOJDI.KBJEEOMGKAI && DMAIBPDOCDD.CNEGNMJOJDI.HEAKCNOGKAG)
		{
			MCEDJKKDGEO();
			if (GIPKOOEACIL)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1101004u, MAFGBGEHLBJ);
			}
			else if (BIEKAAOFCKK)
			{
				BIEKAAOFCKK = GIPKOOEACIL;
				Singleton<MessageSystemEx>.Instance.SendMessage(1101006u, MAFGBGEHLBJ);
			}
		}
	}

	private void CLGIGBJFFBF(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		bool flag = false;
		if (GIPKOOEACIL || BIEKAAOFCKK)
		{
			flag = true;
		}
		GIPKOOEACIL = false;
		BIEKAAOFCKK = false;
		if (flag)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1101006u, MAFGBGEHLBJ);
		}
		MAFGBGEHLBJ = new Vector3(0f, 0f, 0f);
	}

	private void KGNJHCJHIIB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FEJOELJLKKB = false;
	}

	public void BODJKGJNCML(Vector2 NECKPKCEBJM)
	{
		GIPKOOEACIL = true;
		BIEKAAOFCKK = false;
		MAFGBGEHLBJ = new Vector3(NECKPKCEBJM.x, 0f, NECKPKCEBJM.y);
	}

	public override void NICOKPIEMHN()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000077u, GCOIBHGFMOC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000079u, CLGIGBJFFBF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(4010u, CLGIGBJFFBF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(4009u, CLGIGBJFFBF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1001001u, JKPGOHCJIEL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1101002u, KGNJHCJHIIB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000009u, ADPGECBFCEN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000022u, JCFDIHOEJPB);
	}

	private void MCEDJKKDGEO()
	{
		if (FEJOELJLKKB && GFInput.GetMouseButtonDown(0) && ILEIMGNMGCK != null)
		{
			if (FHGFFADJGBF)
			{
				KGGIMIBJKBC();
			}
			else
			{
				DMBFMCEGCNJ();
			}
		}
	}
}

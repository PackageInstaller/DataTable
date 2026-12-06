using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class CLHAJELHJIO
{
	private class BAOEOCFGCEO
	{
		private class JFEMPBMHAGN : MonoBehaviour
		{
			private Text AJKBEEDAADL;

			private Text KONFGCCIPHL;

			private GameObject EANLGNOHIBE;

			private BAOEOCFGCEO BCJCECDAHAD;

			private Transform LIAFNLACNAI;

			private Transform MAMLBLCLIBD;

			private AJKNCHEJGEA DEPDHNIBCJB;

			public void GPDGIPKGFIA()
			{
				BCJCECDAHAD.GHJHGJMILDG();
				BCJCECDAHAD.DLCDBGJIEJG();
			}

			public JFEMPBMHAGN()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
				if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}

			public void OFCHJEBIIKP()
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Invalid branch target*/;
			}

			public void HMNMPANNJAG()
			{
				BCJCECDAHAD?.MMMAKDOOHIF(this);
			}

			public void LPGHBBNLIFA()
			{
				AJKBEEDAADL = transform.Find("GrpConcentrationAdd/GrpText/NumText").GetComponent<Text>();
				KONFGCCIPHL = transform.Find("GrpConcentrationLower/GrpText/NumText").GetComponent<Text>();
				LIAFNLACNAI = transform.Find("GrpConcentrationAdd");
				MAMLBLCLIBD = transform.Find("GrpConcentrationLower");
			}
		}

		private GameObject EANLGNOHIBE;

		private GameObject DLLOLKJFCOE;

		private GameObject HHAIDFIACOE;

		private PNKNHPBGGFG CGAIFLEOOIB;

		private Queue<JFEMPBMHAGN> LPKLLJIMDBK = new Queue<JFEMPBMHAGN>();

		private HashSet<JFEMPBMHAGN> LJCIPNAIOEA = new HashSet<JFEMPBMHAGN>();

		private Queue<JFEMPBMHAGN> JKJNMIGIELP = new Queue<JFEMPBMHAGN>();

		private RectTransform NPJKLBCCGFL;

		private RectTransform JCDKMKMEICA;

		private bool EBCNLGGIABK = true;

		private JFEMPBMHAGN GCFNMFIBEBC()
		{
			JFEMPBMHAGN jFEMPBMHAGN;
			if (LPKLLJIMDBK.Count > 0)
			{
				jFEMPBMHAGN = LPKLLJIMDBK.Dequeue();
			}
			else
			{
				jFEMPBMHAGN = Object.Instantiate(HHAIDFIACOE, DLLOLKJFCOE.transform, worldPositionStays: false).AddComponent<JFEMPBMHAGN>();
				jFEMPBMHAGN.LPGHBBNLIFA();
			}
			return jFEMPBMHAGN;
		}

		private void GHJHGJMILDG()
		{
			EBCNLGGIABK = true;
		}

		private void MMMAKDOOHIF(JFEMPBMHAGN PDEDJGFCJDI)
		{
			JKJNMIGIELP.Enqueue(PDEDJGFCJDI);
			LJCIPNAIOEA.Remove(PDEDJGFCJDI);
		}

		public void GCOIBHGFMOC()
		{
			Object.Destroy(HHAIDFIACOE);
			if (EANLGNOHIBE != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(EANLGNOHIBE);
			}
		}

		public void Update(Camera NKAPEHMHMDB, Camera CHDILGJOOFN)
		{
			if (!(NKAPEHMHMDB == null))
			{
				_ = CGAIFLEOOIB;
			}
		}

		public BAOEOCFGCEO(Transform HIGLIEHAPOC, long IHCHOJFOAAJ)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.PICEMFNAOGB(IHCHOJFOAAJ) is HCMEGELGGDA hCMEGELGGDA)
			{
				EANLGNOHIBE = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("UICommonFramework/PopupTextConcentrationV2.prefab");
				NPJKLBCCGFL = EANLGNOHIBE.GetComponent<RectTransform>();
				JCDKMKMEICA = HIGLIEHAPOC.GetComponent<RectTransform>();
				DLLOLKJFCOE = EANLGNOHIBE.transform.Find("LayOut").gameObject;
				HHAIDFIACOE = DLLOLKJFCOE.transform.Find("GrpConcentration").gameObject;
				CGAIFLEOOIB = hCMEGELGGDA.JEMOHMDKCNI.MPJKALMKEDE(PIMILFHPNJI.RoleHeadTagNode);
				EANLGNOHIBE.transform.SetParent(HIGLIEHAPOC, worldPositionStays: false);
			}
		}

		private void DLCDBGJIEJG()
		{
		}
	}

	private readonly Dictionary<long, BAOEOCFGCEO> BCJCECDAHAD = new Dictionary<long, BAOEOCFGCEO>();

	private Transform LPFKKLPIPEG;

	public void GCOIBHGFMOC()
	{
		foreach (KeyValuePair<long, BAOEOCFGCEO> item in BCJCECDAHAD)
		{
			item.Value.GCOIBHGFMOC();
		}
		BCJCECDAHAD.Clear();
	}

	public void KBIEPEIGKDF(Camera NKAPEHMHMDB, Camera CHDILGJOOFN)
	{
		foreach (KeyValuePair<long, BAOEOCFGCEO> item in BCJCECDAHAD)
		{
			item.Value.Update(NKAPEHMHMDB, CHDILGJOOFN);
		}
	}

	public CLHAJELHJIO(Transform PPJGFEAOAKE)
	{
		LPFKKLPIPEG = PPJGFEAOAKE.Find("PotentialTipsRoot");
	}
}

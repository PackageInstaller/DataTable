using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KCBOGPGGCPA : Singleton<KCBOGPGGCPA>
{
	private class KCMOFDCHALJ
	{
		private class ECDIPEHPCJK : MonoBehaviour
		{
			private Text LIOFAOIPJGO;

			private Text BMKGGMHMPCM;

			private GameObject EANLGNOHIBE;

			private KCMOFDCHALJ PBLAKLFDNJL;

			private Transform PIGEBNPEEDB;

			private Transform AJOKIMNKJPG;

			private AJKNCHEJGEA DEPDHNIBCJB;

			public void GPDGIPKGFIA()
			{
				PBLAKLFDNJL.GHJHGJMILDG();
				PBLAKLFDNJL.DLCDBGJIEJG();
			}

			public void LPGHBBNLIFA(LuaBindingNew DFGIIKKMIEJ)
			{
				LIOFAOIPJGO = DFGIIKKMIEJ.GMBACJEEACH<Text>("mSuppressAddText");
				BMKGGMHMPCM = DFGIIKKMIEJ.GMBACJEEACH<Text>("mSuppressLowerText");
				PIGEBNPEEDB = DFGIIKKMIEJ.GMBACJEEACH<Transform>("mTransSuppressAdd");
				AJOKIMNKJPG = DFGIIKKMIEJ.GMBACJEEACH<Transform>("mTransSuppressLower");
			}

			public void FJCKNDEFDKB(KCMOFDCHALJ DGHIOOJCBNJ, int IMBDBDFDNLH)
			{
				if (DEPDHNIBCJB != null && !DEPDHNIBCJB.LLLONELJNAG)
				{
					DEPDHNIBCJB.OFCHJEBIIKP();
				}
				PBLAKLFDNJL = DGHIOOJCBNJ;
				transform.SetAsFirstSibling();
				gameObject.SetActive(value: true);
				string text = Mathf.Abs(IMBDBDFDNLH).ToString();
				if (IMBDBDFDNLH < 0)
				{
					PIGEBNPEEDB.gameObject.SetActive(value: false);
					AJOKIMNKJPG.gameObject.SetActive(value: true);
					BMKGGMHMPCM.text = text;
				}
				else
				{
					PIGEBNPEEDB.gameObject.SetActive(value: true);
					AJOKIMNKJPG.gameObject.SetActive(value: false);
					LIOFAOIPJGO.text = text;
				}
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
				PBLAKLFDNJL?.MMMAKDOOHIF(this);
			}

			public ECDIPEHPCJK()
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
		}

		private GameObject EANLGNOHIBE;

		private GameObject DLLOLKJFCOE;

		private GameObject HHAIDFIACOE;

		private Queue<int> CNLAIPGFNCM = new Queue<int>();

		private PNKNHPBGGFG CGAIFLEOOIB;

		private Queue<ECDIPEHPCJK> LPKLLJIMDBK = new Queue<ECDIPEHPCJK>();

		private HashSet<ECDIPEHPCJK> LJCIPNAIOEA = new HashSet<ECDIPEHPCJK>();

		private Queue<ECDIPEHPCJK> JKJNMIGIELP = new Queue<ECDIPEHPCJK>();

		private RectTransform NPJKLBCCGFL;

		private RectTransform JCDKMKMEICA;

		private bool EBCNLGGIABK = true;

		private void GHJHGJMILDG()
		{
			EBCNLGGIABK = true;
		}

		private void DLCDBGJIEJG()
		{
			if (EBCNLGGIABK && CNLAIPGFNCM.Count > 0)
			{
				DKFGGMGIDHM(CNLAIPGFNCM.Dequeue());
			}
		}

		public void Update(Camera NKAPEHMHMDB, Camera CHDILGJOOFN)
		{
			if (!(NKAPEHMHMDB == null))
			{
				_ = CGAIFLEOOIB;
			}
		}

		private ECDIPEHPCJK DPGAFGKAFKP()
		{
			ECDIPEHPCJK eCDIPEHPCJK;
			if (LPKLLJIMDBK.Count > 0)
			{
				eCDIPEHPCJK = LPKLLJIMDBK.Dequeue();
			}
			else
			{
				GameObject gameObject = Object.Instantiate(HHAIDFIACOE, DLLOLKJFCOE.transform, worldPositionStays: false);
				eCDIPEHPCJK = gameObject.AddComponent<ECDIPEHPCJK>();
				LuaBindingNew component = gameObject.GetComponent<LuaBindingNew>();
				eCDIPEHPCJK.LPGHBBNLIFA(component);
			}
			return eCDIPEHPCJK;
		}

		public void GCOIBHGFMOC()
		{
			CNLAIPGFNCM.Clear();
			Object.Destroy(HHAIDFIACOE);
			if (EANLGNOHIBE != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(EANLGNOHIBE);
			}
		}

		private void MMMAKDOOHIF(ECDIPEHPCJK HNFFGFEGLNO)
		{
			JKJNMIGIELP.Enqueue(HNFFGFEGLNO);
			LJCIPNAIOEA.Remove(HNFFGFEGLNO);
			if (CNLAIPGFNCM.Count == 0 && LJCIPNAIOEA.Count == 0)
			{
				while (JKJNMIGIELP.Count > 0)
				{
					ECDIPEHPCJK eCDIPEHPCJK = JKJNMIGIELP.Dequeue();
					eCDIPEHPCJK.OFCHJEBIIKP();
					LPKLLJIMDBK.Enqueue(eCDIPEHPCJK);
				}
			}
		}

		public KCMOFDCHALJ(Transform HIGLIEHAPOC, long IHCHOJFOAAJ)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.PICEMFNAOGB(IHCHOJFOAAJ) is HCMEGELGGDA hCMEGELGGDA)
			{
				EANLGNOHIBE = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("UICommonFramework/PopupTextConcentrationV2.prefab");
				NPJKLBCCGFL = EANLGNOHIBE.GetComponent<RectTransform>();
				JCDKMKMEICA = HIGLIEHAPOC.GetComponent<RectTransform>();
				LuaBindingNew component = EANLGNOHIBE.GetComponent<LuaBindingNew>();
				Transform transform = component.GMBACJEEACH<Transform>("mLayOut");
				DLLOLKJFCOE = transform.gameObject;
				Transform transform2 = component.GMBACJEEACH<Transform>("mGrpConcentration");
				HHAIDFIACOE = transform2.gameObject;
				CGAIFLEOOIB = hCMEGELGGDA.JEMOHMDKCNI.MPJKALMKEDE(PIMILFHPNJI.RoleHeadTagNode);
				EANLGNOHIBE.transform.SetParent(HIGLIEHAPOC, worldPositionStays: false);
			}
		}

		public void DKFGGMGIDHM(int IMBDBDFDNLH)
		{
			if (EBCNLGGIABK)
			{
				ECDIPEHPCJK eCDIPEHPCJK = DPGAFGKAFKP();
				LJCIPNAIOEA.Add(eCDIPEHPCJK);
				eCDIPEHPCJK.FJCKNDEFDKB(this, IMBDBDFDNLH);
				EBCNLGGIABK = false;
			}
			else
			{
				CNLAIPGFNCM.Enqueue(IMBDBDFDNLH);
			}
		}
	}

	private readonly Dictionary<long, KCMOFDCHALJ> PBLAKLFDNJL;

	public void KBIEPEIGKDF(Camera NKAPEHMHMDB, Camera CHDILGJOOFN)
	{
		foreach (KeyValuePair<long, KCMOFDCHALJ> item in PBLAKLFDNJL)
		{
			item.Value.Update(NKAPEHMHMDB, CHDILGJOOFN);
		}
	}

	public void GCOIBHGFMOC()
	{
		foreach (KeyValuePair<long, KCMOFDCHALJ> item in PBLAKLFDNJL)
		{
			item.Value.GCOIBHGFMOC();
		}
		PBLAKLFDNJL.Clear();
	}

	public unsafe KCBOGPGGCPA()
	{
		//IL_0004: Invalid comparison between Unknown and Obj
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000f: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
		if ((object)/*Error near IL_0006: Stack underflow*/ != ((object[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000c: Stack underflow*/ <= (int)(*(uint*)(nint)/*Error near IL_0007: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0011: Stack underflow*/ < (int)((byte[])/*Error near IL_000f: Stack underflow*/)[((long[])/*Error near IL_000e: Stack underflow*/)[5]])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	public unsafe KCBOGPGGCPA(Transform PPJGFEAOAKE)
	{
		//IL_0004: Invalid comparison between Unknown and Obj
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000f: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
		if ((object)/*Error near IL_0006: Stack underflow*/ != ((object[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000c: Stack underflow*/ <= (int)(*(uint*)(nint)/*Error near IL_0007: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0011: Stack underflow*/ < (int)((byte[])/*Error near IL_000f: Stack underflow*/)[((long[])/*Error near IL_000e: Stack underflow*/)[5]])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	public void HDNDDAMHDAB(HCMEGELGGDA IOJPEFJHEJM, int HBHBKILAEMF)
	{
	}
}

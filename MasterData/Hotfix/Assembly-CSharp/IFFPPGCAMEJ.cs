using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DarkSpace.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IFFPPGCAMEJ : JJJIPEBLKII, ODOMBCDPGLK
{
	[CompilerGenerated]
	private sealed class NCOOLDPILMP
	{
		public IFFPPGCAMEJ _003C_003E4__this;

		public int mapId;

		public NCOOLDPILMP()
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

		internal void GAAEHELAALG()
		{
			_003C_003E4__this.EBILMHKIFMK?.Invoke(mapId);
		}
	}

	private ScrollRect JCDPLPCPPDA;

	private Transform MNHMLFEKJBH;

	private Transform OADELDGJCAF;

	private readonly Dictionary<int, DzEntranceMapGrid> DKNDPOKMBDP = new Dictionary<int, DzEntranceMapGrid>();

	private Func<int, MAJLGBIHBLI> OBNHGHEIHDD;

	private float OHEICONCKGA = -1f;

	private float PCEKGFGGGEM = -1f;

	public event Action<int> EBILMHKIFMK;

	private void AOLKGAGHMIB()
	{
		foreach (GFIFOILKABH item in DMAIBPDOCDD.IDLJLMKJJJA.ODCBCLAGCEA<EJJKNHGDALD>().GPODPILMPAC)
		{
			_ = item;
		}
	}

	public void LOBBKLMIMOO(int DHIALHLNLFH, MAJLGBIHBLI DCNCKLOKFJM)
	{
		if (DKNDPOKMBDP.TryGetValue(DHIALHLNLFH, out var value))
		{
			value.LOBBKLMIMOO(DCNCKLOKFJM);
		}
	}

	private void EKEIHEAKJIA()
	{
		if (!(OHEICONCKGA < 0f))
		{
			float horizontalNormalizedPosition = JCDPLPCPPDA.horizontalNormalizedPosition;
			horizontalNormalizedPosition = Math.Max(0f, Math.Min(1f, horizontalNormalizedPosition));
			MNHMLFEKJBH.gameObject.SetActive(PCEKGFGGGEM > 0f && PCEKGFGGGEM > horizontalNormalizedPosition);
			OADELDGJCAF.gameObject.SetActive(OHEICONCKGA >= 0f && OHEICONCKGA < horizontalNormalizedPosition);
		}
	}

	private void PNKHGHDDBMC(Vector2 BLPHMCDJGKI)
	{
		EKEIHEAKJIA();
	}

	private bool PNCHKLFDKOM(int DHIALHLNLFH)
	{
		return OBNHGHEIHDD(DHIALHLNLFH) == MAJLGBIHBLI.Quest;
	}

	private unsafe float EMHEIDIHLEE(ScrollRect ODKMBEEDKME, Transform IEELGIJIDAL, float CMMFNLJILLB = 1f)
	{
		//IL_0080: Expected VT, but got I4
		if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			if (7u != 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000d: Invalid branch target*/;
		}
		if ((int)/*Error near IL_003f: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0074: Stack underflow*/ < /*Error near IL_0074: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0076: Stack underflow*/ > /*Error near IL_0076: Stack underflow*/)
		{
			RectTransform rectTransform = (RectTransform)/*Error near IL_0077: Stack underflow*/;
			if (/*Error near IL_0079: Stack underflow*/ > /*Error near IL_0079: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_007e: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			Vector2 vector = (Vector2)6;
			if (/*Error near IL_0085: Stack underflow*/ == /*Error near IL_0085: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(uint*)(nint)/*Error near IL_0086: Stack underflow*/;
			/*Error near IL_0086: Not a type handle*/;
		}
		if (/*Error near IL_0089: Stack underflow*/ > /*Error near IL_0089: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_008e: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (int)/*Error near IL_008f: Stack underflow*/;
		/*Error near IL_008f: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public void BECGLGNGOJH()
	{
		JCDPLPCPPDA.onValueChanged.AddListener(PNKHGHDDBMC);
		BIGCLMAGKBO();
	}

	private void KPJEMLKNDOG(Transform CIGPLLCLBKE, int DHIALHLNLFH, bool NFEFMONHJEO)
	{
		NCOOLDPILMP CS_0024_003C_003E8__locals7 = new NCOOLDPILMP();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.mapId = DHIALHLNLFH;
		DzEntranceMapGrid dzEntranceMapGrid = CIGPLLCLBKE.GGIKAPJFCNL<DzEntranceMapGrid>();
		dzEntranceMapGrid.LPGHBBNLIFA();
		string iMBDBDFDNLH = "";
		if (NFEFMONHJEO)
		{
			Button button = dzEntranceMapGrid.GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("Btn_Click");
			button.onClick.RemoveAllListeners();
			button.onClick.AddListener(() =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.EBILMHKIFMK?.Invoke(CS_0024_003C_003E8__locals7.mapId);
			});
			foreach (GFIFOILKABH item in DMAIBPDOCDD.IDLJLMKJJJA.ODCBCLAGCEA<EJJKNHGDALD>().GPODPILMPAC)
			{
				APCNMHNNPCK dataById = LKPKEOCIFAI.CEDDDADLFOO.GetDataById(item.BJJDGJBHGNC);
				if (dataById.NAFGBCMLMKL == CS_0024_003C_003E8__locals7.mapId)
				{
					iMBDBDFDNLH = dataById.LPGGDAGEACI.EFBNCCHMFCE;
				}
			}
		}
		else
		{
			iMBDBDFDNLH = LKPKEOCIFAI.BHEKPJEDLOH.GetDataById(CS_0024_003C_003E8__locals7.mapId).LOFOELMBDBM.EFBNCCHMFCE;
		}
		dzEntranceMapGrid.MHCBHMHCEJC(iMBDBDFDNLH);
		DKNDPOKMBDP.Add(CS_0024_003C_003E8__locals7.mapId, dzEntranceMapGrid);
	}

	private void BIGCLMAGKBO()
	{
		PointGeneratorExample component = JCDPLPCPPDA.content.GetComponent<PointGeneratorExample>();
		DKNDPOKMBDP.Clear();
		List<CKANPKBBDNG> list = LKPKEOCIFAI.POGPKHBNCKK.GetList();
		list.Sort((CKANPKBBDNG x, CKANPKBBDNG y) => x.IHCHOJFOAAJ.CompareTo(y.IHCHOJFOAAJ));
		int num = 0;
		Transform transform = null;
		Transform transform2 = null;
		foreach (CKANPKBBDNG item in list)
		{
			if (num >= component.generatedPoints.Count)
			{
				break;
			}
			int num2 = (int)item.DPDJMCJOHHP;
			if (DKNDPOKMBDP.ContainsKey(num2))
			{
				continue;
			}
			Transform transform3 = component.generatedPoints.get_Item(num).transform;
			ScrollListChild scrollListChild = transform3.GGIKAPJFCNL<ScrollListChild>();
			scrollListChild.childItem = component.pointPrefab.transform;
			Transform transform4 = ((transform3.childCount == 0) ? scrollListChild.GHHMGPGKEBD() : transform3.GetChild(0));
			bool flag = PNCHKLFDKOM(num2);
			KPJEMLKNDOG(transform4, num2, flag);
			if (flag)
			{
				Transform parent = transform4.parent;
				if (transform == null || parent.localPosition.x >= transform.localPosition.x)
				{
					transform = parent;
				}
				if (transform2 == null || parent.localPosition.x <= transform2.localPosition.x)
				{
					transform2 = parent;
				}
			}
			num++;
		}
		if (transform2 != null)
		{
			OHEICONCKGA = EMHEIDIHLEE(JCDPLPCPPDA, transform2, 0f);
			JCDPLPCPPDA.horizontalNormalizedPosition = EMHEIDIHLEE(JCDPLPCPPDA, transform2, 0.5f);
		}
		if (transform != null)
		{
			PCEKGFGGGEM = EMHEIDIHLEE(JCDPLPCPPDA, transform);
		}
		MNHMLFEKJBH.gameObject.SetActive(value: false);
		OADELDGJCAF.gameObject.SetActive(value: false);
		EKEIHEAKJIA();
	}

	public void KAMKBFBDJDD(Func<int, MAJLGBIHBLI> JLDANEKNAAH)
	{
		OBNHGHEIHDD = JLDANEKNAAH;
	}

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		LuaBindingNew component = JFECKPKINIC.GMBACJEEACH<RectTransform>("mTrans_Normal").GetComponent<LuaBindingNew>();
		component.DEEGNNPPAOH<ScrollRect>("Scroll_Map", out JCDPLPCPPDA);
		component.DEEGNNPPAOH<Transform>("Trans_ArrowRight", out MNHMLFEKJBH);
		component.DEEGNNPPAOH<Transform>("Trans_ArrowLeft", out OADELDGJCAF);
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DarkSpace.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EIMOGBNNMBD : AKKFPAFPIJA, EFEOFOLEAJC
{
	[CompilerGenerated]
	private sealed class LAKOPFNHHCG
	{
		public EIMOGBNNMBD _003C_003E4__this;

		public int mapId;

		public LAKOPFNHHCG()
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

	private Func<int, int> OBNHGHEIHDD;

	private float OHEICONCKGA = -1f;

	private float PCEKGFGGGEM = -1f;

	public event Action<int> EBILMHKIFMK;

	public void BECGLGNGOJH()
	{
		JCDPLPCPPDA.onValueChanged.AddListener(PNKHGHDDBMC);
		BIGCLMAGKBO();
	}

	public void KAMKBFBDJDD(Func<int, int> JLDANEKNAAH)
	{
		OBNHGHEIHDD = JLDANEKNAAH;
	}

	private void PNKHGHDDBMC(Vector2 BLPHMCDJGKI)
	{
		EKEIHEAKJIA();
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

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		LuaBindingNew component = JFECKPKINIC.GMBACJEEACH<RectTransform>("mTrans_Normal").GetComponent<LuaBindingNew>();
		component.DEEGNNPPAOH<ScrollRect>("Scroll_Map", out JCDPLPCPPDA);
		component.DEEGNNPPAOH<Transform>("Trans_ArrowRight", out MNHMLFEKJBH);
		component.DEEGNNPPAOH<Transform>("Trans_ArrowLeft", out OADELDGJCAF);
	}

	public void LOBBKLMIMOO(int DHIALHLNLFH, MIOOMJAOCHE DCNCKLOKFJM)
	{
		if (DKNDPOKMBDP.TryGetValue(DHIALHLNLFH, out var value))
		{
			value.LOBBKLMIMOO((MAJLGBIHBLI)DCNCKLOKFJM);
		}
	}

	private void BIGCLMAGKBO()
	{
		PointGeneratorExample component = JCDPLPCPPDA.content.GetComponent<PointGeneratorExample>();
		DKNDPOKMBDP.Clear();
		LKPKEOCIFAI.DJINGMJOLJH.ForcePreLoadAll();
		List<HLFHJEOKGDE> list = LKPKEOCIFAI.DJINGMJOLJH.GetList();
		list.Sort((HLFHJEOKGDE x, HLFHJEOKGDE y) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: ldloca 105 (out-of-bounds)*/;
			/*Error near IL_0004: Invalid branch target*/;
		});
		int num = 0;
		foreach (HLFHJEOKGDE item in list)
		{
			if (num >= component.generatedPoints.Count)
			{
				break;
			}
			int num2 = (int)item.BJHIGAPDGBP;
			if (!DKNDPOKMBDP.ContainsKey(num2))
			{
				Transform transform = component.generatedPoints.get_Item(num).transform;
				ScrollListChild scrollListChild = transform.GGIKAPJFCNL<ScrollListChild>();
				scrollListChild.childItem = component.pointPrefab.transform;
				Transform cIGPLLCLBKE = ((transform.childCount == 0) ? scrollListChild.GHHMGPGKEBD() : transform.GetChild(0));
				KPJEMLKNDOG(cIGPLLCLBKE, num2, NFEFMONHJEO: false);
				num++;
			}
		}
		MNHMLFEKJBH.gameObject.SetActive(value: false);
		OADELDGJCAF.gameObject.SetActive(value: false);
		EKEIHEAKJIA();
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

	private void KPJEMLKNDOG(Transform CIGPLLCLBKE, int DHIALHLNLFH, bool NFEFMONHJEO)
	{
		LAKOPFNHHCG CS_0024_003C_003E8__locals6 = new LAKOPFNHHCG();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.mapId = DHIALHLNLFH;
		DzEntranceMapGrid dzEntranceMapGrid = CIGPLLCLBKE.GGIKAPJFCNL<DzEntranceMapGrid>();
		dzEntranceMapGrid.LPGHBBNLIFA();
		string text = "";
		Button button = dzEntranceMapGrid.GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("Btn_Click");
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(() =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.EBILMHKIFMK?.Invoke(CS_0024_003C_003E8__locals6.mapId);
		});
		text = LKPKEOCIFAI.DJINGMJOLJH.GetDataById(CS_0024_003C_003E8__locals6.mapId).LOFOELMBDBM.EFBNCCHMFCE;
		dzEntranceMapGrid.MHCBHMHCEJC(text);
		DKNDPOKMBDP.Add(CS_0024_003C_003E8__locals6.mapId, dzEntranceMapGrid);
	}
}

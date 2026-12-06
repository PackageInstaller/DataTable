using System.Collections.Generic;
using UnityEngine;
using WXB;

public static class ADJLBABJODD
{
	public interface BFCGEFFOPOG
	{
		void GBCNPCHKCBF(DAAJIIMIKPN GLMFLEDLPEK);

		DAAJIIMIKPN CPHAJOBJLKL(GameObject PJIBLJBPEAO);
	}

	public static class JGBBKKOIMHE<T> where T : MonoBehaviour, DAAJIIMIKPN, new()
	{
		public static List<T> HKCINKDPABJ = new List<T>();

		public static List<T> MMMONMNKBDP = new List<T>();

		public static void GBCNPCHKCBF(T GLMFLEDLPEK)
		{
			GLMFLEDLPEK.GCOIBHGFMOC();
			MMMONMNKBDP.Remove(GLMFLEDLPEK);
			if (HKCINKDPABJ.Count <= 10)
			{
				HKCINKDPABJ.Add(GLMFLEDLPEK);
			}
			else
			{
				GLMFLEDLPEK.GEGMMJHKJMP();
			}
		}

		public static T DGNOIAMIIEE(GameObject NMMILDIJDLE)
		{
			T val = null;
			while (HKCINKDPABJ.Count != 0)
			{
				val = HKCINKDPABJ.FIMEKANEJHL();
				if (val != null)
				{
					break;
				}
			}
			if (val == null)
			{
				int num = ++JDFMCHGEMIN;
				string name = num.ToString();
				val = NMMILDIJDLE.LNILLCFJMOJ<T>();
				val.name = name;
			}
			val.transform.SetParent(NMMILDIJDLE.transform);
			val.gameObject.layer = NMMILDIJDLE.layer;
			val.FAGHHFMMNLH();
			return val;
		}
	}

	public class GJAFBLOFLKK<T> : BFCGEFFOPOG where T : MonoBehaviour, DAAJIIMIKPN, new()
	{
		public void GBCNPCHKCBF(DAAJIIMIKPN GLMFLEDLPEK)
		{
			JGBBKKOIMHE<T>.GBCNPCHKCBF((T)GLMFLEDLPEK);
		}

		public GJAFBLOFLKK()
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

		public DAAJIIMIKPN CPHAJOBJLKL(GameObject PJIBLJBPEAO)
		{
			return JGBBKKOIMHE<T>.DGNOIAMIIEE(PJIBLJBPEAO);
		}
	}

	private static int JDFMCHGEMIN;

	private static BFCGEFFOPOG OEJCGCBNJPC;

	private static Dictionary<LHMINFJNPFI, BFCGEFFOPOG> AKJGLIPNHNI;

	public static DAAJIIMIKPN CPHAJOBJLKL(GameObject PJIBLJBPEAO, LHMINFJNPFI PAPJDGEPNMB)
	{
		return GMBACJEEACH(PAPJDGEPNMB)?.CPHAJOBJLKL(PJIBLJBPEAO);
	}

	public static void GBCNPCHKCBF(DAAJIIMIKPN PJIBLJBPEAO)
	{
		if (PJIBLJBPEAO != null)
		{
			BFCGEFFOPOG bFCGEFFOPOG = GMBACJEEACH(PJIBLJBPEAO.PAPJDGEPNMB);
			if (bFCGEFFOPOG == null)
			{
				PJIBLJBPEAO.GEGMMJHKJMP();
			}
			else
			{
				bFCGEFFOPOG.GBCNPCHKCBF(PJIBLJBPEAO);
			}
		}
	}

	static ADJLBABJODD()
	{
		JDFMCHGEMIN = 0;
		OEJCGCBNJPC = new GJAFBLOFLKK<DrawObject>();
		AKJGLIPNHNI = new Dictionary<LHMINFJNPFI, BFCGEFFOPOG>();
		AKJGLIPNHNI.Add(LHMINFJNPFI.Outline, new GJAFBLOFLKK<OutlineDraw>());
		AKJGLIPNHNI.Add(LHMINFJNPFI.Alpha, new GJAFBLOFLKK<AlphaDraw>());
		AKJGLIPNHNI.Add(LHMINFJNPFI.Offset, new GJAFBLOFLKK<OffsetDraw>());
		AKJGLIPNHNI.Add(LHMINFJNPFI.OffsetAndAlpha, new GJAFBLOFLKK<AlphaOffsetDraw>());
		AKJGLIPNHNI.Add(LHMINFJNPFI.Cartoon, new GJAFBLOFLKK<CartoonDraw>());
		AKJGLIPNHNI.Add(LHMINFJNPFI.ISprite, new GJAFBLOFLKK<ISpriteDraw>());
	}

	private static BFCGEFFOPOG GMBACJEEACH(LHMINFJNPFI PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB == LHMINFJNPFI.Default)
		{
			return OEJCGCBNJPC;
		}
		BFCGEFFOPOG value = null;
		if (AKJGLIPNHNI.TryGetValue(PAPJDGEPNMB, out value))
		{
			return value;
		}
		Debug.LogErrorFormat("type:{0} not find!", PAPJDGEPNMB);
		return null;
	}
}

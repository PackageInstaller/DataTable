using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CKGMCCHDIDC : ICOECIHHMMA
{
	[CompilerGenerated]
	private sealed class PHKOAKGHCJK
	{
		public Dictionary<uint, EIFCIMALHCP.LCABHBJBDFM> nodes;

		public Comparison<EIFCIMALHCP.LCABHBJBDFM> _003C_003E9__0;

		internal int IONBNMNBGPD(EIFCIMALHCP.LCABHBJBDFM a, EIFCIMALHCP.LCABHBJBDFM b)
		{
			if (a.JHALEJIMINO.Count > 0 && b.JHALEJIMINO.Count > 0)
			{
				uint key = a.JHALEJIMINO.get_Item(0);
				uint key2 = b.JHALEJIMINO.get_Item(0);
				if (nodes.get_Item(key).HEJPILMKMAL > nodes.get_Item(key2).HEJPILMKMAL)
				{
					return 1;
				}
				if (nodes.get_Item(key).HEJPILMKMAL < nodes.get_Item(key2).HEJPILMKMAL)
				{
					return -1;
				}
			}
			if (a.BJHIGAPDGBP > b.BJHIGAPDGBP)
			{
				return 1;
			}
			if (a.BJHIGAPDGBP < b.BJHIGAPDGBP)
			{
				return -1;
			}
			return 0;
		}

		public PHKOAKGHCJK()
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
	}

	private readonly int CIABMGKPOCJ;

	private readonly int AFAKNODCDPM;

	private readonly int GLFLLNGNKFJ;

	private readonly Vector2Int LIOHKJBACCJ = Vector2Int.right;

	private readonly Vector2Int LHCGIDEJLDH = Vector2Int.up;

	private float OHCLPPIHFBE = 1f;

	private List<List<EIFCIMALHCP.LCABHBJBDFM>> KIPKEHNKJNI = new List<List<EIFCIMALHCP.LCABHBJBDFM>>();

	private void IBNBFLDPNJK(List<EIFCIMALHCP.LCABHBJBDFM> JPFCMHEDDEJ)
	{
		OHCLPPIHFBE = 0.4f;
		switch (JPFCMHEDDEJ.Count)
		{
		case 1:
			JPFCMHEDDEJ.get_Item(0).HEJPILMKMAL = 0;
			break;
		case 2:
			JPFCMHEDDEJ.get_Item(0).HEJPILMKMAL = -3;
			JPFCMHEDDEJ.get_Item(1).HEJPILMKMAL = 3;
			break;
		case 3:
			JPFCMHEDDEJ.get_Item(0).HEJPILMKMAL = -2;
			JPFCMHEDDEJ.get_Item(1).HEJPILMKMAL = 0;
			JPFCMHEDDEJ.get_Item(2).HEJPILMKMAL = 2;
			break;
		case 4:
			JPFCMHEDDEJ.get_Item(0).HEJPILMKMAL = -5;
			JPFCMHEDDEJ.get_Item(1).HEJPILMKMAL = -1;
			JPFCMHEDDEJ.get_Item(2).HEJPILMKMAL = 1;
			JPFCMHEDDEJ.get_Item(3).HEJPILMKMAL = 5;
			break;
		case 5:
			JPFCMHEDDEJ.get_Item(0).HEJPILMKMAL = -4;
			JPFCMHEDDEJ.get_Item(1).HEJPILMKMAL = -2;
			JPFCMHEDDEJ.get_Item(2).HEJPILMKMAL = 0;
			JPFCMHEDDEJ.get_Item(3).HEJPILMKMAL = 2;
			JPFCMHEDDEJ.get_Item(4).HEJPILMKMAL = 4;
			break;
		case 6:
			JPFCMHEDDEJ.get_Item(0).HEJPILMKMAL = -5;
			JPFCMHEDDEJ.get_Item(1).HEJPILMKMAL = -3;
			JPFCMHEDDEJ.get_Item(2).HEJPILMKMAL = -1;
			JPFCMHEDDEJ.get_Item(3).HEJPILMKMAL = 1;
			JPFCMHEDDEJ.get_Item(4).HEJPILMKMAL = 3;
			JPFCMHEDDEJ.get_Item(5).HEJPILMKMAL = 5;
			break;
		default:
			CMHFCBLMKEL("数量{0}不满足排版需求", JPFCMHEDDEJ.Count);
			break;
		}
	}

	private void EGEANABIEOF(List<EIFCIMALHCP.LCABHBJBDFM> JPFCMHEDDEJ)
	{
		int count = JPFCMHEDDEJ.Count;
		if (count == 1)
		{
			JPFCMHEDDEJ.get_Item(0).HEJPILMKMAL = 0;
			return;
		}
		CMHFCBLMKEL("数量{0}不满足排版需求", JPFCMHEDDEJ.Count);
	}

	private void LGEBNFBIPKC(List<EIFCIMALHCP.LCABHBJBDFM> JPFCMHEDDEJ)
	{
		OHCLPPIHFBE = 1f;
		switch (JPFCMHEDDEJ.Count)
		{
		case 1:
			JPFCMHEDDEJ.get_Item(0).HEJPILMKMAL = 0;
			break;
		case 2:
			JPFCMHEDDEJ.get_Item(0).HEJPILMKMAL = -1;
			JPFCMHEDDEJ.get_Item(1).HEJPILMKMAL = 1;
			break;
		case 3:
			JPFCMHEDDEJ.get_Item(0).HEJPILMKMAL = -1;
			JPFCMHEDDEJ.get_Item(1).HEJPILMKMAL = 0;
			JPFCMHEDDEJ.get_Item(2).HEJPILMKMAL = 1;
			break;
		default:
			CMHFCBLMKEL("数量{0}不满足排版需求", JPFCMHEDDEJ.Count);
			break;
		}
	}

	private void CMHFCBLMKEL(string BBKGLKJHKAJ, params object[] FJOHFBDLKDH)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 5;
		/*Error near IL_0003: Unknown opcode: 0xF0*/;
	}

	private void OJOODBOGLLA(List<EIFCIMALHCP.LCABHBJBDFM> JPFCMHEDDEJ)
	{
		OHCLPPIHFBE = 1f;
		switch (JPFCMHEDDEJ.Count)
		{
		case 1:
			JPFCMHEDDEJ.get_Item(0).HEJPILMKMAL = 0;
			break;
		case 2:
			JPFCMHEDDEJ.get_Item(0).HEJPILMKMAL = -1;
			JPFCMHEDDEJ.get_Item(1).HEJPILMKMAL = 1;
			break;
		case 3:
			JPFCMHEDDEJ.get_Item(0).HEJPILMKMAL = -2;
			JPFCMHEDDEJ.get_Item(1).HEJPILMKMAL = 0;
			JPFCMHEDDEJ.get_Item(2).HEJPILMKMAL = 2;
			break;
		case 4:
			JPFCMHEDDEJ.get_Item(0).HEJPILMKMAL = -2;
			JPFCMHEDDEJ.get_Item(1).HEJPILMKMAL = -1;
			JPFCMHEDDEJ.get_Item(2).HEJPILMKMAL = 1;
			JPFCMHEDDEJ.get_Item(3).HEJPILMKMAL = 2;
			break;
		case 5:
			JPFCMHEDDEJ.get_Item(0).HEJPILMKMAL = -2;
			JPFCMHEDDEJ.get_Item(1).HEJPILMKMAL = -1;
			JPFCMHEDDEJ.get_Item(2).HEJPILMKMAL = 0;
			JPFCMHEDDEJ.get_Item(3).HEJPILMKMAL = 1;
			JPFCMHEDDEJ.get_Item(4).HEJPILMKMAL = 2;
			break;
		default:
			CMHFCBLMKEL("数量{0}不满足排版需求", JPFCMHEDDEJ.Count);
			break;
		}
	}

	private void DPLDNCAOCHF(List<EIFCIMALHCP.LCABHBJBDFM> JPFCMHEDDEJ)
	{
		OHCLPPIHFBE = 0.5f;
		switch (JPFCMHEDDEJ.Count)
		{
		case 1:
			JPFCMHEDDEJ.get_Item(0).HEJPILMKMAL = 0;
			break;
		case 2:
			JPFCMHEDDEJ.get_Item(0).HEJPILMKMAL = -1;
			JPFCMHEDDEJ.get_Item(1).HEJPILMKMAL = 1;
			break;
		case 3:
			JPFCMHEDDEJ.get_Item(0).HEJPILMKMAL = -2;
			JPFCMHEDDEJ.get_Item(1).HEJPILMKMAL = 0;
			JPFCMHEDDEJ.get_Item(2).HEJPILMKMAL = 2;
			break;
		case 4:
			JPFCMHEDDEJ.get_Item(0).HEJPILMKMAL = -3;
			JPFCMHEDDEJ.get_Item(1).HEJPILMKMAL = -1;
			JPFCMHEDDEJ.get_Item(2).HEJPILMKMAL = 1;
			JPFCMHEDDEJ.get_Item(3).HEJPILMKMAL = 3;
			break;
		default:
			CMHFCBLMKEL("数量{0}不满足排版需求", JPFCMHEDDEJ.Count);
			break;
		}
	}

	public void IEHIOEDNFAH(Dictionary<uint, EIFCIMALHCP.LCABHBJBDFM> PDDJJPFGMJO)
	{
		PHKOAKGHCJK CS_0024_003C_003E8__locals9 = new PHKOAKGHCJK();
		CS_0024_003C_003E8__locals9.nodes = PDDJJPFGMJO;
		KIPKEHNKJNI.Clear();
		KIPKEHNKJNI.Add(new List<EIFCIMALHCP.LCABHBJBDFM>());
		HashSet<uint> hashSet = new HashSet<uint>();
		List<uint> list = new List<uint>();
		foreach (EIFCIMALHCP.LCABHBJBDFM value2 in CS_0024_003C_003E8__locals9.nodes.Values)
		{
			list.Add(value2.BJHIGAPDGBP);
		}
		int count = list.Count;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			EIFCIMALHCP.LCABHBJBDFM lCABHBJBDFM = CS_0024_003C_003E8__locals9.nodes.get_Item(list.get_Item(num));
			if (lCABHBJBDFM.JHALEJIMINO == null || lCABHBJBDFM.JHALEJIMINO.Count == 0)
			{
				lCABHBJBDFM.KNMOONJHJPI = 0;
				KIPKEHNKJNI.get_Item(0).Add(lCABHBJBDFM);
				hashSet.Add(lCABHBJBDFM.BJHIGAPDGBP);
				list.RemoveAt(num);
			}
			else
			{
				num++;
			}
		}
		int num2 = 0;
		int num3 = 0;
		while (list.Count > 0)
		{
			num2++;
			count = list.Count;
			num = 0;
			for (int j = 0; j < count; j++)
			{
				EIFCIMALHCP.LCABHBJBDFM lCABHBJBDFM2 = CS_0024_003C_003E8__locals9.nodes.get_Item(list.get_Item(num));
				bool flag = true;
				int num4 = 0;
				foreach (uint item in lCABHBJBDFM2.JHALEJIMINO)
				{
					if (list.Contains(item))
					{
						flag = false;
						break;
					}
					if (CS_0024_003C_003E8__locals9.nodes.TryGetValue(item, out var value))
					{
						if (value.KNMOONJHJPI > num4)
						{
							num4 = value.KNMOONJHJPI;
						}
					}
					else
					{
						CMHFCBLMKEL("节点{0}未能找到前置节点{1}", lCABHBJBDFM2.BJHIGAPDGBP, item);
					}
				}
				if (flag)
				{
					num4 = (lCABHBJBDFM2.KNMOONJHJPI = num4 + 1);
					int num5 = num4 + 1 - KIPKEHNKJNI.Count;
					for (int k = 0; k < num5; k++)
					{
						KIPKEHNKJNI.Add(new List<EIFCIMALHCP.LCABHBJBDFM>());
					}
					KIPKEHNKJNI.get_Item(num4).Add(lCABHBJBDFM2);
					num3 = Mathf.Max(num3, KIPKEHNKJNI.get_Item(num4).Count);
					list.Remove(lCABHBJBDFM2.BJHIGAPDGBP);
					hashSet.Add(lCABHBJBDFM2.BJHIGAPDGBP);
				}
				else
				{
					num++;
				}
			}
			if (num2 > 200)
			{
				break;
			}
		}
		for (int l = 0; l < KIPKEHNKJNI.Count; l++)
		{
			List<EIFCIMALHCP.LCABHBJBDFM> list2 = KIPKEHNKJNI.get_Item(l);
			list2.Sort((EIFCIMALHCP.LCABHBJBDFM a, EIFCIMALHCP.LCABHBJBDFM b) =>
			{
				if (a.JHALEJIMINO.Count > 0 && b.JHALEJIMINO.Count > 0)
				{
					uint key = a.JHALEJIMINO.get_Item(0);
					uint key2 = b.JHALEJIMINO.get_Item(0);
					if (CS_0024_003C_003E8__locals9.nodes.get_Item(key).HEJPILMKMAL > CS_0024_003C_003E8__locals9.nodes.get_Item(key2).HEJPILMKMAL)
					{
						return 1;
					}
					if (CS_0024_003C_003E8__locals9.nodes.get_Item(key).HEJPILMKMAL < CS_0024_003C_003E8__locals9.nodes.get_Item(key2).HEJPILMKMAL)
					{
						return -1;
					}
				}
				if (a.BJHIGAPDGBP > b.BJHIGAPDGBP)
				{
					return 1;
				}
				return (a.BJHIGAPDGBP < b.BJHIGAPDGBP) ? (-1) : 0;
			});
			switch (num3)
			{
			case 1:
				EGEANABIEOF(list2);
				break;
			case 3:
				LGEBNFBIPKC(list2);
				break;
			case 4:
				DPLDNCAOCHF(list2);
				break;
			case 5:
				OJOODBOGLLA(list2);
				break;
			case 6:
				IBNBFLDPNJK(list2);
				break;
			default:
				CMHFCBLMKEL("未找到{0}列的排列方式", num3);
				break;
			}
			foreach (EIFCIMALHCP.LCABHBJBDFM item2 in list2)
			{
				item2.BMPKMJAHGJB = LIOHKJBACCJ * (item2.KNMOONJHJPI * CIABMGKPOCJ + GLFLLNGNKFJ) + LHCGIDEJLDH * (int)((float)(item2.HEJPILMKMAL * AFAKNODCDPM) * OHCLPPIHFBE);
			}
		}
	}

	public CKGMCCHDIDC(int BKFBBABLGMA, int FFAFNIGDFCI, int GPOGOMPBCJO, Vector2Int MAFGBGEHLBJ)
	{
		CIABMGKPOCJ = BKFBBABLGMA;
		AFAKNODCDPM = FFAFNIGDFCI;
		GLFLLNGNKFJ = GPOGOMPBCJO;
		LIOHKJBACCJ = MAFGBGEHLBJ;
		LHCGIDEJLDH = MAFGBGEHLBJ.FFABEIPNLJG();
	}

	public void GCOIBHGFMOC()
	{
		KIPKEHNKJNI?.Clear();
		KIPKEHNKJNI = null;
	}
}

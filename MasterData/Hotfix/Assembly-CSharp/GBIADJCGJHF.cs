using System.Collections.Generic;
using UnityEngine;

public class GBIADJCGJHF : OOMBNALJGFA
{
	private sealed class ECJGGICILOA
	{
		public uint PAODKMIIBEI;

		public Vector3 BMPKMJAHGJB;

		public LCBEFNEMONC IDKKJOCHDLI;

		public OICPJAGJEFA LEFFDLCBHEH;

		public PMLBKGEGJGL CGIENHDBKFE;

		public float CINGKCFMPDI;

		public bool FANMOGPHIDC;

		public ECJGGICILOA()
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

	public const int AJJKCLLLANH = 5;

	private const float HDHEGJLGFAI = 3f;

	private static readonly int[,] EMOKGBNKAGJ = new int[5, 6]
	{
		{ 0, 1, 2, 3, 4, 5 },
		{ 0, 0, 1, 2, 3, 4 },
		{ 0, 0, 0, 1, 2, 3 },
		{ 0, 0, 0, 0, 1, 2 },
		{ 0, 0, 0, 0, 0, 1 }
	};

	private float OKDOIFJFKJG;

	private readonly Dictionary<uint, ECJGGICILOA> OKHHEAGBBNP = new Dictionary<uint, ECJGGICILOA>();

	private readonly List<uint> NHFELOEPINP = new List<uint>();

	private static OICPJAGJEFA NKCGACIBMAE(float BHCGKACPHII)
	{
		if (BHCGKACPHII >= 5f)
		{
			return OICPJAGJEFA.Extreme;
		}
		if (BHCGKACPHII >= 4f)
		{
			return OICPJAGJEFA.VeryStrong;
		}
		if (BHCGKACPHII >= 3f)
		{
			return OICPJAGJEFA.Strong;
		}
		if (BHCGKACPHII >= 2f)
		{
			return OICPJAGJEFA.Medium;
		}
		if (BHCGKACPHII >= 1f)
		{
			return OICPJAGJEFA.Weak;
		}
		return OICPJAGJEFA.None;
	}

	private static int FLCONIKDLEM(float AGGKNIAGFOI, float OCAMAHGPCFP, OICPJAGJEFA JJDBINEHHEK)
	{
		float num = OCAMAHGPCFP / 5f;
		int num2 = 4;
		for (int i = 1; i < 5; i++)
		{
			float num3 = num * (float)i;
			if (AGGKNIAGFOI <= num3 * num3)
			{
				num2 = i - 1;
				break;
			}
		}
		return EMOKGBNKAGJ[num2, (int)JJDBINEHHEK];
	}

	public void NJLKNHJOJIF(AGGEBKLHHBE OCFPBMHKNFO, EFNJNPDBIBH DMLAAAJAFLL, float PHLIBECGKMO)
	{
		if (OKHHEAGBBNP.Count == 0)
		{
			return;
		}
		float num = OMHIICNDGBA.FJGEBJEBPJG;
		Vector3 vector = OCFPBMHKNFO.FGFGFDDKLPC;
		float num2 = HHDKJOJMELB(OCFPBMHKNFO);
		if (num2 <= 0f)
		{
			return;
		}
		float num3 = num2 * num2;
		float num4 = 0f;
		bool flag = false;
		int num5 = 0;
		PMLBKGEGJGL pMLBKGEGJGL = null;
		NHFELOEPINP.Clear();
		foreach (KeyValuePair<uint, ECJGGICILOA> item in OKHHEAGBBNP)
		{
			ECJGGICILOA value = item.Value;
			if (num - value.CINGKCFMPDI > 3f)
			{
				NHFELOEPINP.Add(item.Key);
			}
			else
			{
				if (!value.FANMOGPHIDC)
				{
					continue;
				}
				float sqrMagnitude = (value.BMPKMJAHGJB - vector).sqrMagnitude;
				if (sqrMagnitude > num3)
				{
					continue;
				}
				int num6 = FLCONIKDLEM(sqrMagnitude, num2, value.LEFFDLCBHEH);
				if (num6 > 0)
				{
					num4 += (float)num6;
					value.FANMOGPHIDC = false;
					flag = true;
					if (num6 > num5)
					{
						num5 = num6;
						pMLBKGEGJGL = value.CGIENHDBKFE;
					}
				}
			}
		}
		for (int i = 0; i < NHFELOEPINP.Count; i++)
		{
			OKHHEAGBBNP.Remove(NHFELOEPINP.get_Item(i));
		}
		if ((!flag || !DMLAAAJAFLL.PGOPMHNKMKF(OMHIICNDGBA.PBPGNMMNBNC)) && flag)
		{
			if (pMLBKGEGJGL != null)
			{
				DMLAAAJAFLL.FLABODFILNM(pMLBKGEGJGL);
			}
			DMLAAAJAFLL.DFIEGLMHJHB(Mathf.Min(num4, 5f));
			DMLAAAJAFLL.CICNAADOOPG(num);
		}
	}

	private float HHDKJOJMELB(AGGEBKLHHBE OCFPBMHKNFO)
	{
		return OKDOIFJFKJG;
	}

	public void IEENPDBKCLD(float MBDPDNCALLO)
	{
		OKDOIFJFKJG = Mathf.Max(0f, MBDPDNCALLO);
	}

	public GBIADJCGJHF(float MBDPDNCALLO)
	{
		OKDOIFJFKJG = MBDPDNCALLO;
	}

	public void EFGHHAHLODK(uint NNEKCKPCFOL, Vector3 OPADFCOKLIM, float BHCGKACPHII = 1f, LCBEFNEMONC PAPJDGEPNMB = LCBEFNEMONC.Default, PMLBKGEGJGL KIEJJIILIIG = null)
	{
		float num = OMHIICNDGBA.FJGEBJEBPJG;
		if (!OKHHEAGBBNP.TryGetValue(NNEKCKPCFOL, out var value))
		{
			value = new ECJGGICILOA
			{
				PAODKMIIBEI = NNEKCKPCFOL
			};
			OKHHEAGBBNP.set_Item(NNEKCKPCFOL, value);
		}
		value.BMPKMJAHGJB = OPADFCOKLIM;
		value.IDKKJOCHDLI = PAPJDGEPNMB;
		value.LEFFDLCBHEH = NKCGACIBMAE(BHCGKACPHII);
		value.CINGKCFMPDI = num;
		value.FANMOGPHIDC = true;
		value.CGIENHDBKFE = KIEJJIILIIG ?? value.CGIENHDBKFE ?? new PMLBKGEGJGL(NNEKCKPCFOL);
		value.CGIENHDBKFE.FEFCMDCNIAL(new PCPMIFKBIPG(NNEKCKPCFOL, OPADFCOKLIM, PAPJDGEPNMB, BHCGKACPHII, num));
	}
}

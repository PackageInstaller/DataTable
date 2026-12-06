using System.Collections.Generic;
using System.Text;

public sealed class ADHEICPFDLI
{
	public struct MANFGEABGFN
	{
		public string FOGGPDJOKBP;

		public string NEKAELFGKIA;

		public int ICHALGJLHPG;

		public string EDAKGPGPHHA;

		public string FDGEILFLDCM;
	}

	private readonly List<MANFGEABGFN> BPFIAEGFEME = new List<MANFGEABGFN>();

	private readonly StringBuilder LEKOACBCJOE = new StringBuilder(256);

	public int PLOJGEPEHHL => BPFIAEGFEME.Count;

	public bool FBNLLEOCMGD => BPFIAEGFEME.Count > 0;

	public void NIJCKENBIHJ()
	{
		BPFIAEGFEME.Clear();
	}

	public MANFGEABGFN LGOKNMPFMDF(int JFDBEBMJNEE)
	{
		return BPFIAEGFEME.get_Item(JFDBEBMJNEE);
	}

	public void KEOEILEBBKO(string IMJEPJKHLDA, string MOFINOEMDNB, int NLMBIBJFFPJ, string JGKAHBPHPFO, string DKMPBDOFJNA)
	{
		BPFIAEGFEME.Add(new MANFGEABGFN
		{
			FOGGPDJOKBP = IMJEPJKHLDA,
			NEKAELFGKIA = MOFINOEMDNB,
			ICHALGJLHPG = NLMBIBJFFPJ,
			EDAKGPGPHHA = JGKAHBPHPFO,
			FDGEILFLDCM = DKMPBDOFJNA
		});
	}

	public string KMNGABNNAEK()
	{
		if (BPFIAEGFEME.Count == 0)
		{
			return string.Empty;
		}
		LEKOACBCJOE.Clear();
		for (int i = 0; i < BPFIAEGFEME.Count; i++)
		{
			MANFGEABGFN mANFGEABGFN = BPFIAEGFEME.get_Item(i);
			if (i > 0)
			{
				LEKOACBCJOE.Append('\n');
			}
			LEKOACBCJOE.Append("数据源=").Append(mANFGEABGFN.FOGGPDJOKBP);
			LEKOACBCJOE.Append(" 引导=").Append(mANFGEABGFN.NEKAELFGKIA);
			if (mANFGEABGFN.ICHALGJLHPG >= 0)
			{
				LEKOACBCJOE.Append(" 第").Append(mANFGEABGFN.ICHALGJLHPG + 1).Append("步");
			}
			if (!string.IsNullOrEmpty(mANFGEABGFN.EDAKGPGPHHA))
			{
				LEKOACBCJOE.Append(" 字段=").Append(mANFGEABGFN.EDAKGPGPHHA);
			}
			LEKOACBCJOE.Append(" : ").Append(mANFGEABGFN.FDGEILFLDCM);
		}
		return LEKOACBCJOE.ToString();
	}
}

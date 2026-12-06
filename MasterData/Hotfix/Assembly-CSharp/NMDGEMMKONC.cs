using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class NMDGEMMKONC : global::FKNEGCCBBKM<NMDGEMMKONC>
{
	private Dictionary<long, MEIFJKEJNGG> CDGIICGJAGM = new Dictionary<long, MEIFJKEJNGG>();

	private long NALHGFLGNJE;

	private Action<long> ONOBFLGJNAD;

	private void INABELFAFKF(long NDJODELPCEN)
	{
		MEIFJKEJNGG mEIFJKEJNGG = IDOCLMMMDFD(NDJODELPCEN);
		if (mEIFJKEJNGG != null)
		{
			CDGIICGJAGM.Remove(NDJODELPCEN);
			Singleton<CKLDCNIBFAG>.Instance.OJPKJKGGLJI.NALMLFBHNBK(mEIFJKEJNGG);
		}
	}

	protected override void MHEEICBDOEE()
	{
		foreach (KeyValuePair<long, MEIFJKEJNGG> item in CDGIICGJAGM)
		{
			Singleton<CKLDCNIBFAG>.Instance.OJPKJKGGLJI.NALMLFBHNBK(item.Value);
		}
		CDGIICGJAGM.Clear();
	}

	public MEIFJKEJNGG ALKPHMHCNPG(GameObject NMMILDIJDLE, string OBPFFNOFNIO, float NIIFDJDJMNP)
	{
		if (NMMILDIJDLE == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH("特效父节点不能为空");
			return null;
		}
		if (MFOJJCADFLK.FNGCCMMKDEK(OBPFFNOFNIO))
		{
			JPEAOPCAEDK.MLMGJKIELBH("空特效不能播放");
			return null;
		}
		MEIFJKEJNGG mEIFJKEJNGG = Singleton<CKLDCNIBFAG>.Instance.OJPKJKGGLJI.KIOMHMGBHLJ<MEIFJKEJNGG>();
		mEIFJKEJNGG.LPGHBBNLIFA(++NALHGFLGNJE);
		mEIFJKEJNGG.NPKGGGHLCMF(NMMILDIJDLE, OBPFFNOFNIO, NIIFDJDJMNP, ONOBFLGJNAD);
		CDGIICGJAGM.Add(mEIFJKEJNGG.FNKDPLCGPCG, mEIFJKEJNGG);
		return mEIFJKEJNGG;
	}

	protected override void FAGHHFMMNLH()
	{
		ONOBFLGJNAD = INABELFAFKF;
	}

	public MEIFJKEJNGG IDOCLMMMDFD(long NDJODELPCEN)
	{
		if (CDGIICGJAGM.TryGetValue(NDJODELPCEN, out var value))
		{
			return value;
		}
		return null;
	}
}

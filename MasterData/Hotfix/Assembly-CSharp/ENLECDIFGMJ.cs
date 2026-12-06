using UnityEngine;

public abstract class ENLECDIFGMJ : DBDLPOGKNHK
{
	private bool NDOMIJMNFLF;

	private KAJALKHNKII DGBKELMBFPF;

	protected override void INKIBAGGHGI()
	{
		base.INKIBAGGHGI();
		if (NDOMIJMNFLF && DGBKELMBFPF != null)
		{
			DGBKELMBFPF.KHLIIDKDIIM();
			DGBKELMBFPF = null;
			HHJFKIFEALP();
		}
	}

	protected void NFDBDJACECC(Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		GameObject gameObject = BPNAMLNEDMJ as GameObject;
		if (gameObject != null)
		{
			gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		NDOMIJMNFLF = true;
	}

	protected void DPHOHICLECI(KAJALKHNKII CALAGKJPPDG)
	{
		DGBKELMBFPF = CALAGKJPPDG;
	}
}

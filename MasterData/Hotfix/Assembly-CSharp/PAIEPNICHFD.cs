using System;
using UnityEngine;

public abstract class PAIEPNICHFD
{
	private object DMLAAAJAFLL;

	private Action<bool, object> JIKFICLMOBG;

	private bool MFFJFKEJCBF;

	public virtual bool AFFJPPPMDLD()
	{
		return true;
	}

	public PAIEPNICHFD(object DMLAAAJAFLL, Action<bool, object> JIKFICLMOBG)
	{
		this.DMLAAAJAFLL = DMLAAAJAFLL;
		this.JIKFICLMOBG = JIKFICLMOBG;
	}

	public void HEKHPDNAFMB(bool DMABCFMOFHP)
	{
		if (!MFFJFKEJCBF)
		{
			MFFJFKEJCBF = true;
			JIKFICLMOBG(DMABCFMOFHP, DMLAAAJAFLL);
		}
	}

	public abstract Vector3 DDKKFJABKDI();
}

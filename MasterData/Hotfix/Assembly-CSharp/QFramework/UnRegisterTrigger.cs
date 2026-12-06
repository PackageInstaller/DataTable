using System.Collections.Generic;
using UnityEngine;

namespace QFramework;

public abstract class UnRegisterTrigger : MonoBehaviour
{
	private readonly HashSet<HPNADDBCDHN> AHGCMNFJPFM = new HashSet<HPNADDBCDHN>();

	public void JAJOCFPAACC(HPNADDBCDHN DOAPGMMBPAP)
	{
		AHGCMNFJPFM.Remove(DOAPGMMBPAP);
	}

	public void BNFLFBMDGOB(HPNADDBCDHN DOAPGMMBPAP)
	{
		AHGCMNFJPFM.Add(DOAPGMMBPAP);
	}

	public void BPPPLLEIOLJ()
	{
		foreach (HPNADDBCDHN item in AHGCMNFJPFM)
		{
			item.BPPPLLEIOLJ();
		}
		AHGCMNFJPFM.Clear();
	}
}

using QFramework;
using UnityEngine;

public static class LMGJMIJJEBJ
{
	public static HPNADDBCDHN ICPCPOALPDO<T>(this HPNADDBCDHN OCFPBMHKNFO, T AAKDAINNPBB) where T : Component
	{
		return OCFPBMHKNFO.ICPCPOALPDO(AAKDAINNPBB.gameObject);
	}

	public static HPNADDBCDHN HPJCGIMNBGJ<T>(this HPNADDBCDHN OCFPBMHKNFO, T AAKDAINNPBB) where T : Component
	{
		return OCFPBMHKNFO.HPJCGIMNBGJ(AAKDAINNPBB.gameObject);
	}

	public static HPNADDBCDHN HPJCGIMNBGJ(this HPNADDBCDHN DOAPGMMBPAP, GameObject LLJMDMEOLKJ)
	{
		UnRegisterOnDestroyTrigger unRegisterOnDestroyTrigger = LLJMDMEOLKJ.GetComponent<UnRegisterOnDestroyTrigger>();
		if (!unRegisterOnDestroyTrigger)
		{
			unRegisterOnDestroyTrigger = LLJMDMEOLKJ.AddComponent<UnRegisterOnDestroyTrigger>();
		}
		unRegisterOnDestroyTrigger.BNFLFBMDGOB(DOAPGMMBPAP);
		return DOAPGMMBPAP;
	}

	public static HPNADDBCDHN ICPCPOALPDO(this HPNADDBCDHN DOAPGMMBPAP, GameObject LLJMDMEOLKJ)
	{
		UnRegisterOnDisableTrigger unRegisterOnDisableTrigger = LLJMDMEOLKJ.GetComponent<UnRegisterOnDisableTrigger>();
		if (!unRegisterOnDisableTrigger)
		{
			unRegisterOnDisableTrigger = LLJMDMEOLKJ.AddComponent<UnRegisterOnDisableTrigger>();
		}
		unRegisterOnDisableTrigger.BNFLFBMDGOB(DOAPGMMBPAP);
		return DOAPGMMBPAP;
	}
}

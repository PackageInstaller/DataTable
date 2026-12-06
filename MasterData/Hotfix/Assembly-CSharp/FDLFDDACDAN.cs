using CommonFrameWork;
using MiniGames.Bicycle;
using UnityEngine;

public class FDLFDDACDAN : Singleton<FDLFDDACDAN>
{
	private global::IEPNIGCHIGN<EffectFx> JFEHJPAMIKH;

	private FJLLGMIJKHI FKFEOLEBIGO;

	public void FAGHHFMMNLH()
	{
		JFEHJPAMIKH = new global::IEPNIGCHIGN<EffectFx>(new GameObject("EffectFx").transform);
		FKFEOLEBIGO = new FJLLGMIJKHI(new GameObject("EffectRoot").transform);
	}

	public GameObject IDOCLMMMDFD(string AIAFJJENNMK)
	{
		if (string.IsNullOrEmpty(AIAFJJENNMK))
		{
			return null;
		}
		if (!AIAFJJENNMK.EndsWith(".prefab"))
		{
			AIAFJJENNMK += ".prefab";
		}
		return FKFEOLEBIGO.FFIDBACBGBP(AIAFJJENNMK);
	}

	public void EMJCCHEBJFC(EffectFx BPNAMLNEDMJ)
	{
		JFEHJPAMIKH.BCBFIPBDBGO(BPNAMLNEDMJ);
	}

	public EffectFx IFNOGMCLLNE(string AIAFJJENNMK)
	{
		if (string.IsNullOrEmpty(AIAFJJENNMK))
		{
			return null;
		}
		if (!AIAFJJENNMK.EndsWith(".prefab"))
		{
			AIAFJJENNMK += ".prefab";
		}
		return JFEHJPAMIKH.FFIDBACBGBP(AIAFJJENNMK);
	}

	public void ABMBEAOGANE(GameObject BPNAMLNEDMJ)
	{
		FKFEOLEBIGO.BCBFIPBDBGO(BPNAMLNEDMJ);
	}

	public void MHEEICBDOEE()
	{
		JFEHJPAMIKH.GCOIBHGFMOC();
		FKFEOLEBIGO.GCOIBHGFMOC();
	}
}

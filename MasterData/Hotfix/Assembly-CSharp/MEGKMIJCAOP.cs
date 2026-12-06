using System.Collections.Generic;
using CommonFrameWork;

public class MEGKMIJCAOP : Singleton<MEGKMIJCAOP>
{
	private List<int> KBNAGLOFHAD = new List<int>(5);

	public bool FFEOLGCCCBI(PIMBOIHDNAI DDMOBNCIEBJ, HNOIJIAPLAD PLIAKPIMEOB, bool GIFLJFLLLJF = false)
	{
		if (JBJLBJLFGEM(DDMOBNCIEBJ, PLIAKPIMEOB))
		{
			return false;
		}
		bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(DDMOBNCIEBJ);
		if (GIFLJFLLLJF && !flag)
		{
			MLKDHFOFLBM dataById = LKPKEOCIFAI.KLJENOKHPAH.GetDataById((uint)DDMOBNCIEBJ);
			if (dataById != null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(MHCKECCEIAH.HIGIFJNJEGD(dataById));
			}
		}
		return flag;
	}

	public bool JBJLBJLFGEM(PIMBOIHDNAI DDMOBNCIEBJ, HNOIJIAPLAD PLIAKPIMEOB)
	{
		if (PLIAKPIMEOB.JNLMCCGHBLL == null)
		{
			return false;
		}
		PLIAKPIMEOB.JNLMCCGHBLL.EPGKIGJBKOF(KBNAGLOFHAD);
		return KBNAGLOFHAD.Contains((int)DDMOBNCIEBJ);
	}
}

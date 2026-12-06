using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class MagicFieldDebugger : MonoBehaviour
{
	private List<FIAGOEOCIMH> AMJHBMLOHAO = new List<FIAGOEOCIMH>();

	private List<NCNLJOAEJGK> MJFNEJOOKOI = new List<NCNLJOAEJGK>();

	private Color? NDLAGPIBJPA;

	private NCNLJOAEJGK EPALLHNPMPK;

	public void LNNEDBICACL(long IHCHOJFOAAJ, List<NCNLJOAEJGK> FHPEIBHNCNJ)
	{
		AMJHBMLOHAO.Clear();
		EPALLHNPMPK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)IHCHOJFOAAJ);
		if (!NDLAGPIBJPA.HasValue)
		{
			NDLAGPIBJPA = DebugCenter.JNAOEIEMMII((int)IHCHOJFOAAJ);
		}
		MJFNEJOOKOI.AddRange(FHPEIBHNCNJ);
	}

	public void LNNEDBICACL(long IHCHOJFOAAJ, List<FIAGOEOCIMH> FHPEIBHNCNJ)
	{
		AMJHBMLOHAO.Clear();
		if (!NDLAGPIBJPA.HasValue)
		{
			NDLAGPIBJPA = DebugCenter.JNAOEIEMMII((int)IHCHOJFOAAJ);
		}
		AMJHBMLOHAO.AddRange(FHPEIBHNCNJ);
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace AVG3DSystem;

internal class AVG3DSoundPlayer : MonoBehaviour
{
	[CompilerGenerated]
	private string JHHEMJFIEMP__BackingField;

	[CompilerGenerated]
	private AVG3DSoundGroup CEJAJEOGDAL__BackingField;

	[CompilerGenerated]
	private AVG3DSoundAudio MINJFFOJJMC__BackingField;

	[CompilerGenerated]
	private bool CJBGIIENCEM__BackingField;

	[CompilerGenerated]
	private AVG3DSoundAudio AENIBMLNHIB__BackingField;

	[CompilerGenerated]
	private List<AVG3DSoundAudio> EDABEOLJECE__BackingField;

	[CompilerGenerated]
	private List<AVG3DSoundAudio> EJCMAGEBLKM__BackingField;

	internal string MJLOJFKOEED
	{
		[CompilerGenerated]
		get
		{
			return JHHEMJFIEMP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JHHEMJFIEMP__BackingField = value;
		}
	}

	internal AVG3DSoundGroup BJHCINKIEBB
	{
		[CompilerGenerated]
		get
		{
			return CEJAJEOGDAL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CEJAJEOGDAL__BackingField = value;
		}
	}

	public AVG3DSoundAudio PFMGBJIDGNE
	{
		[CompilerGenerated]
		get
		{
			return MINJFFOJJMC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MINJFFOJJMC__BackingField = value;
		}
	}

	public bool NOKINELJHBP
	{
		[CompilerGenerated]
		get
		{
			return CJBGIIENCEM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CJBGIIENCEM__BackingField = value;
		}
	}

	private AVG3DSoundAudio DPNAEAEKEEA
	{
		[CompilerGenerated]
		get
		{
			return AENIBMLNHIB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AENIBMLNHIB__BackingField = value;
		}
	}

	private List<AVG3DSoundAudio> APLKHDLPADD
	{
		[CompilerGenerated]
		get
		{
			return EDABEOLJECE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EDABEOLJECE__BackingField = value;
		}
	}

	private List<AVG3DSoundAudio> KDNDLMHFCJJ
	{
		[CompilerGenerated]
		get
		{
			return EJCMAGEBLKM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EJCMAGEBLKM__BackingField = value;
		}
	}

	public bool AGLPLKEPPKO()
	{
		foreach (AVG3DSoundAudio item in APLKHDLPADD)
		{
			if (item != null && item.AGLPLKEPPKO())
			{
				return true;
			}
		}
		return false;
	}

	public AVG3DSoundPlayer()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	internal void BPHECINOEEH(AVG3DSoundAudio GAOLLCBEAPP)
	{
		APLKHDLPADD.Remove(GAOLLCBEAPP);
		if ((BJHCINKIEBB.NBCBMNIBGHP && APLKHDLPADD.Count == 0) || NOKINELJHBP)
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	public bool OKFDBJHGNAO()
	{
		foreach (AVG3DSoundAudio item in APLKHDLPADD)
		{
			if (item != null && item.OKFDBJHGNAO())
			{
				return true;
			}
		}
		return false;
	}

	public void BMAMFLLFNLP(float BHPNAHLMIHE, float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		foreach (AVG3DSoundAudio item in APLKHDLPADD)
		{
			item.BMAMFLLFNLP(BHPNAHLMIHE, CCKHCDELPPB, LDFDKFBCNIF);
		}
	}

	public void EKELMLFAEFL()
	{
		foreach (AVG3DSoundAudio item in APLKHDLPADD)
		{
			if (!(item == null))
			{
				item.EKELMLFAEFL();
			}
		}
	}

	private void LAENHMMBIHP(JLBBEPHMIJN DMLAAAJAFLL, float GHPNFLGBKDD, float MKNABCFNJPM, Action NBMEINEPCOJ)
	{
		AVG3DSoundAudio aVG3DSoundAudio = OLFOEOAFMJG(DMLAAAJAFLL);
		aVG3DSoundAudio.PADJHECFOCO(GHPNFLGBKDD, MKNABCFNJPM, NBMEINEPCOJ);
		KDNDLMHFCJJ.Add(aVG3DSoundAudio);
	}

	internal void PADJHECFOCO(JLBBEPHMIJN DMLAAAJAFLL, float GHPNFLGBKDD, float MKNABCFNJPM, Action NBMEINEPCOJ)
	{
		switch (DMLAAAJAFLL.BOHFFMKFHDN)
		{
		case AVG3DSoundManager.EEBJNPFCLND.Add:
			LAENHMMBIHP(DMLAAAJAFLL, GHPNFLGBKDD, MKNABCFNJPM, NBMEINEPCOJ);
			break;
		case AVG3DSoundManager.EEBJNPFCLND.Replay:
			DHDDIAKBKOB(DMLAAAJAFLL, GHPNFLGBKDD, MKNABCFNJPM, GJFCGPGMKIB: true, NBMEINEPCOJ);
			break;
		case AVG3DSoundManager.EEBJNPFCLND.NotPlaySame:
			if (!(PFMGBJIDGNE != null) || !PFMGBJIDGNE.GCKEKIHDCJN(DMLAAAJAFLL))
			{
				DHDDIAKBKOB(DMLAAAJAFLL, GHPNFLGBKDD, MKNABCFNJPM, GJFCGPGMKIB: false, NBMEINEPCOJ);
			}
			break;
		}
	}

	private void LateUpdate()
	{
		KDNDLMHFCJJ.Clear();
	}

	internal void LPGHBBNLIFA(string NKBLLIDEIHL, AVG3DSoundGroup NLNIODAMACF)
	{
		BJHCINKIEBB = NLNIODAMACF;
		MJLOJFKOEED = NKBLLIDEIHL;
		APLKHDLPADD = new List<AVG3DSoundAudio>();
		KDNDLMHFCJJ = new List<AVG3DSoundAudio>();
	}

	public void OFCHJEBIIKP(float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		foreach (AVG3DSoundAudio item in APLKHDLPADD)
		{
			if (!(item == null))
			{
				item.JFDGPGHLCKL(CCKHCDELPPB, LDFDKFBCNIF);
			}
		}
	}

	public void DMMOAJKCDHA()
	{
		foreach (AVG3DSoundAudio item in APLKHDLPADD)
		{
			item.DMMOAJKCDHA();
		}
	}

	public bool MGINOGEMPHH()
	{
		foreach (AVG3DSoundAudio item in APLKHDLPADD)
		{
			if (item != null)
			{
				return false;
			}
		}
		return true;
	}

	public bool GCKEKIHDCJN()
	{
		foreach (AVG3DSoundAudio item in APLKHDLPADD)
		{
			if (item != null && item.GCKEKIHDCJN())
			{
				return true;
			}
		}
		return false;
	}

	public bool HFPDBGLJOMM()
	{
		foreach (AVG3DSoundAudio item in APLKHDLPADD)
		{
			if (item != null && item.HFPDBGLJOMM())
			{
				return true;
			}
		}
		return false;
	}

	private AVG3DSoundAudio OLFOEOAFMJG(JLBBEPHMIJN NLGDJMBOBMP)
	{
		AVG3DSoundAudio aVG3DSoundAudio = JGEJNDODHIP.DOGLFBDIPAA<AVG3DSoundAudio>(transform, NLGDJMBOBMP.CAHGGECFOEM);
		aVG3DSoundAudio.LPGHBBNLIFA(this, NLGDJMBOBMP);
		APLKHDLPADD.Add(aVG3DSoundAudio);
		return aVG3DSoundAudio;
	}

	public void FANBMNGPLKC()
	{
		foreach (AVG3DSoundAudio item in APLKHDLPADD)
		{
			if (!(item == null))
			{
				item.FANBMNGPLKC();
			}
		}
	}

	private void OnDestroy()
	{
		BJHCINKIEBB.BPHECINOEEH(MJLOJFKOEED);
	}

	private void DHDDIAKBKOB(JLBBEPHMIJN DMLAAAJAFLL, float GHPNFLGBKDD, float MKNABCFNJPM, bool GJFCGPGMKIB, Action NBMEINEPCOJ)
	{
		if (DPNAEAEKEEA != null)
		{
			UnityEngine.Object.Destroy(DPNAEAEKEEA.gameObject);
		}
		if (PFMGBJIDGNE == null)
		{
			PFMGBJIDGNE = OLFOEOAFMJG(DMLAAAJAFLL);
			PFMGBJIDGNE.PADJHECFOCO(GHPNFLGBKDD, MKNABCFNJPM, NBMEINEPCOJ);
			return;
		}
		DPNAEAEKEEA = PFMGBJIDGNE;
		PFMGBJIDGNE = OLFOEOAFMJG(DMLAAAJAFLL);
		DPNAEAEKEEA.JFDGPGHLCKL(MKNABCFNJPM);
		if (GJFCGPGMKIB)
		{
			PFMGBJIDGNE.PADJHECFOCO(GHPNFLGBKDD, MKNABCFNJPM, NBMEINEPCOJ);
		}
		else if (PFMGBJIDGNE != null)
		{
			PFMGBJIDGNE.PADJHECFOCO(GHPNFLGBKDD, MKNABCFNJPM, NBMEINEPCOJ);
		}
	}
}

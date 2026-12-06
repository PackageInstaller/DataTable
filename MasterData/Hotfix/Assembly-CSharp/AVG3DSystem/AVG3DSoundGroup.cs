using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;

namespace AVG3DSystem;

public class AVG3DSoundGroup : MonoBehaviour
{
	[CompilerGenerated]
	private CGHNMOHPFKI NPFPOFDCOPE__BackingField;

	private Dictionary<string, AVG3DSoundPlayer> FHMJHDJEAJL = new Dictionary<string, AVG3DSoundPlayer>();

	private bool NEAFPBPFDMG;

	[SerializeField]
	private bool autoDestoryPlayer;

	[SerializeField]
	[Range(0f, 1f)]
	private float groupVolume = 1f;

	[SerializeField]
	private float groupVolumeFadeTime = 1f;

	[SerializeField]
	private float groupVolumeFadeDelay;

	[CompilerGenerated]
	private float MCLHCLJOEOF__BackingField;

	private float MNBFCBMGJKL = 1f;

	internal AVG3DSoundManager EEIOAOJHJIA => EGEIOOFBADO.LNGKHKIHCPH;

	internal CGHNMOHPFKI EGEIOOFBADO
	{
		[CompilerGenerated]
		get
		{
			return NPFPOFDCOPE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NPFPOFDCOPE__BackingField = value;
		}
	}

	internal Dictionary<string, AVG3DSoundPlayer> POEBBEICKNG => FHMJHDJEAJL;

	public string MJCCJIAMGLI => gameObject.name;

	public bool BJJPADIPFIL
	{
		get
		{
			return NEAFPBPFDMG;
		}
		set
		{
			NEAFPBPFDMG = value;
		}
	}

	public bool NBCBMNIBGHP
	{
		get
		{
			return autoDestoryPlayer;
		}
		set
		{
			autoDestoryPlayer = value;
		}
	}

	public float CLIBLLMFLJM
	{
		get
		{
			return groupVolume;
		}
		set
		{
			groupVolume = value;
		}
	}

	public float JINLCONFANH
	{
		get
		{
			return groupVolumeFadeTime;
		}
		set
		{
			groupVolumeFadeTime = value;
		}
	}

	public float DALMFBNCJNJ
	{
		get
		{
			return groupVolumeFadeDelay;
		}
		set
		{
			groupVolumeFadeDelay = value;
		}
	}

	public float BDIPMLLOPCN
	{
		[CompilerGenerated]
		get
		{
			return MCLHCLJOEOF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MCLHCLJOEOF__BackingField = value;
		}
	}

	public bool CEGLHPJPGDC
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	private AVG3DSoundPlayer NJHDOCDINHM(string NKBLLIDEIHL, float MKNABCFNJPM, float LDFDKFBCNIF)
	{
		AVG3DSoundPlayer aVG3DSoundPlayer = LEFBEACJHPH(NKBLLIDEIHL);
		if (POEBBEICKNG.Count > 1)
		{
			foreach (KeyValuePair<string, AVG3DSoundPlayer> item in POEBBEICKNG)
			{
				if (item.Value != aVG3DSoundPlayer)
				{
					item.Value.OFCHJEBIIKP(MKNABCFNJPM, LDFDKFBCNIF);
				}
			}
		}
		return aVG3DSoundPlayer;
	}

	internal void HHBIKEHCDKD(float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		foreach (KeyValuePair<string, AVG3DSoundPlayer> item in POEBBEICKNG)
		{
			item.Value.NOKINELJHBP = true;
			item.Value.OFCHJEBIIKP(CCKHCDELPPB, LDFDKFBCNIF);
		}
	}

	internal void DMLEOFBFDDO(float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		foreach (KeyValuePair<string, AVG3DSoundPlayer> item in POEBBEICKNG)
		{
			if (item.Value.OKFDBJHGNAO())
			{
				item.Value.OFCHJEBIIKP(CCKHCDELPPB, LDFDKFBCNIF);
			}
		}
	}

	internal void HNCPBCJFBKI()
	{
		foreach (KeyValuePair<string, AVG3DSoundPlayer> item in POEBBEICKNG)
		{
			item.Value.FANBMNGPLKC();
		}
	}

	internal void BPHECINOEEH(string NKBLLIDEIHL)
	{
		POEBBEICKNG.Remove(NKBLLIDEIHL);
	}

	internal void LPGHBBNLIFA(CGHNMOHPFKI HJECMEBFPNO)
	{
		EGEIOOFBADO = HJECMEBFPNO;
		BDIPMLLOPCN = CLIBLLMFLJM;
		MNBFCBMGJKL = 1f;
		NBCBMNIBGHP = true;
	}

	internal void DMMOAJKCDHA(string NKBLLIDEIHL)
	{
		AVG3DSoundPlayer aVG3DSoundPlayer = NAICIBBJFEF(NKBLLIDEIHL);
		if (!(aVG3DSoundPlayer == null))
		{
			aVG3DSoundPlayer.DMMOAJKCDHA();
		}
	}

	internal bool AGLPLKEPPKO(string NKBLLIDEIHL)
	{
		AVG3DSoundPlayer aVG3DSoundPlayer = NAICIBBJFEF(NKBLLIDEIHL);
		if (aVG3DSoundPlayer == null)
		{
			return false;
		}
		return aVG3DSoundPlayer.AGLPLKEPPKO();
	}

	internal void LGMOBLADNLB(string NKBLLIDEIHL, float BHPNAHLMIHE, float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		AVG3DSoundPlayer aVG3DSoundPlayer = NAICIBBJFEF(NKBLLIDEIHL);
		if (aVG3DSoundPlayer == null)
		{
			LoggerHelper.Error("[AVG3D] AVG3DSoundGroup ChangeVolume label: " + NKBLLIDEIHL + ", player == null");
		}
		else
		{
			aVG3DSoundPlayer.BMAMFLLFNLP(BHPNAHLMIHE, CCKHCDELPPB, LDFDKFBCNIF);
		}
	}

	internal float PBIPNFIGHIA(string LCHEENAAGGA)
	{
		return BDIPMLLOPCN * EEIOAOJHJIA.IPJIKGHPDKK;
	}

	public void NIJCKENBIHJ()
	{
		//IL_0003: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0005: Stack underflow*/ <= ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	internal void PFKIDBMGDED()
	{
		foreach (KeyValuePair<string, AVG3DSoundPlayer> item in POEBBEICKNG)
		{
			item.Value.EKELMLFAEFL();
		}
	}

	private void EFLGOFBGFFH()
	{
	}

	internal void OFCHJEBIIKP(string NKBLLIDEIHL, float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		AVG3DSoundPlayer aVG3DSoundPlayer = NAICIBBJFEF(NKBLLIDEIHL);
		if (aVG3DSoundPlayer == null)
		{
			LoggerHelper.Info("[AVG3D] AVG3DSoundGroup Stop label: " + NKBLLIDEIHL + ", player == null");
		}
		else
		{
			aVG3DSoundPlayer.OFCHJEBIIKP(CCKHCDELPPB, LDFDKFBCNIF);
		}
	}

	private AVG3DSoundPlayer LEFBEACJHPH(string NKBLLIDEIHL)
	{
		AVG3DSoundPlayer aVG3DSoundPlayer = NAICIBBJFEF(NKBLLIDEIHL);
		if (aVG3DSoundPlayer == null)
		{
			aVG3DSoundPlayer = JGEJNDODHIP.DOGLFBDIPAA<AVG3DSoundPlayer>(transform, NKBLLIDEIHL);
			aVG3DSoundPlayer.LPGHBBNLIFA(NKBLLIDEIHL, this);
			POEBBEICKNG.Add(NKBLLIDEIHL, aVG3DSoundPlayer);
		}
		return aVG3DSoundPlayer;
	}

	internal bool GCKEKIHDCJN()
	{
		foreach (KeyValuePair<string, AVG3DSoundPlayer> item in POEBBEICKNG)
		{
			if (item.Value.GCKEKIHDCJN())
			{
				return true;
			}
		}
		return false;
	}

	private float KFMMBLOANJP(float FEJNILNCPEL, float BHPNAHLMIHE, float CCKHCDELPPB, ref float LDFDKFBCNIF, ref float BIMLBBMNGDF)
	{
		if (LDFDKFBCNIF > 0f)
		{
			LDFDKFBCNIF -= PDEDHBDBNJL.IMMHABCMKEK(JEBDHBBOHPO: true);
			return FEJNILNCPEL;
		}
		if (CCKHCDELPPB <= 0f)
		{
			BIMLBBMNGDF = 0f;
			return BHPNAHLMIHE;
		}
		if (Mathf.Abs(BHPNAHLMIHE - FEJNILNCPEL) < 0.001f)
		{
			BIMLBBMNGDF = 0f;
			return BHPNAHLMIHE;
		}
		return Mathf.SmoothDamp(FEJNILNCPEL, BHPNAHLMIHE, ref BIMLBBMNGDF, CCKHCDELPPB);
	}

	internal bool GCKEKIHDCJN(string NKBLLIDEIHL)
	{
		AVG3DSoundPlayer aVG3DSoundPlayer = NAICIBBJFEF(NKBLLIDEIHL);
		if (aVG3DSoundPlayer == null)
		{
			return false;
		}
		return aVG3DSoundPlayer.GCKEKIHDCJN();
	}

	private void Update()
	{
		BDIPMLLOPCN = KFMMBLOANJP(BDIPMLLOPCN, CLIBLLMFLJM, JINLCONFANH, ref groupVolumeFadeDelay, ref MNBFCBMGJKL);
	}

	internal bool DCPOFKMFLNL(string NKBLLIDEIHL)
	{
		AVG3DSoundPlayer aVG3DSoundPlayer = NAICIBBJFEF(NKBLLIDEIHL);
		if (aVG3DSoundPlayer == null)
		{
			return false;
		}
		return aVG3DSoundPlayer.HFPDBGLJOMM();
	}

	internal bool HFPDBGLJOMM(string NKBLLIDEIHL)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 5;
		/*Error near IL_0003: Unknown opcode: 0xB0*/;
	}

	internal void PADJHECFOCO(string NKBLLIDEIHL, JLBBEPHMIJN DMLAAAJAFLL, float GHPNFLGBKDD, float MKNABCFNJPM, Action NBMEINEPCOJ)
	{
		(BJJPADIPFIL ? LEFBEACJHPH(NKBLLIDEIHL) : NJHDOCDINHM(NKBLLIDEIHL, MKNABCFNJPM, 0f)).PADJHECFOCO(DMLAAAJAFLL, GHPNFLGBKDD, MKNABCFNJPM, NBMEINEPCOJ);
	}

	private AVG3DSoundPlayer NAICIBBJFEF(string NKBLLIDEIHL)
	{
		if (POEBBEICKNG.TryGetValue(NKBLLIDEIHL, out var value))
		{
			return value;
		}
		return null;
	}

	internal void MBPIIOJFANE(float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		foreach (KeyValuePair<string, AVG3DSoundPlayer> item in POEBBEICKNG)
		{
			if (!item.Value.OKFDBJHGNAO())
			{
				item.Value.OFCHJEBIIKP(CCKHCDELPPB, LDFDKFBCNIF);
			}
		}
	}

	internal bool OKFDBJHGNAO(string NKBLLIDEIHL)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 5;
		/*Error near IL_0003: Unknown opcode: 0xB0*/;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SkillTimeline;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class LDKCICAHGAK : PlayableBehaviour, NIAEJFHAPLL
{
	[CompilerGenerated]
	private OOLFENKMLPN FFOFOBKPMKD__BackingField;

	[CompilerGenerated]
	private BOKIHGAIAGG DHBKPJJECND__BackingField;

	[CompilerGenerated]
	private TimerRootAssets AFJAKHDMPMP__BackingField;

	[CompilerGenerated]
	private string CEJAJEOGDAL__BackingField;

	public double GKAJGGPDEPI
	{
		get
		{
			if (PDIGEBOOBDJ.Clip == null)
			{
				return 0.0;
			}
			return PDIGEBOOBDJ.Clip.start;
		}
	}

	public double CIHOBLAFLGL
	{
		get
		{
			if (PDIGEBOOBDJ.Clip == null)
			{
				return 0.0;
			}
			return PDIGEBOOBDJ.Clip.end;
		}
	}

	public OOLFENKMLPN BFNMHCFDELN
	{
		[CompilerGenerated]
		get
		{
			return FFOFOBKPMKD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FFOFOBKPMKD__BackingField = value;
		}
	}

	public BOKIHGAIAGG IMEHFOJFKKB
	{
		[CompilerGenerated]
		get
		{
			return DHBKPJJECND__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DHBKPJJECND__BackingField = value;
		}
	}

	public TimerRootAssets PDIGEBOOBDJ
	{
		[CompilerGenerated]
		get
		{
			return AFJAKHDMPMP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AFJAKHDMPMP__BackingField = value;
		}
	}

	public string BJHCINKIEBB
	{
		[CompilerGenerated]
		get
		{
			return CEJAJEOGDAL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CEJAJEOGDAL__BackingField = value;
		}
	}

	public virtual bool MFKHJAFHJLE
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public virtual IReadOnlyList<BFMOFAPDGPC> IIEHALINBPN
	{
		get
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool DDEIBPCGOLB(double KHKEMDLALPD)
	{
		if (KHKEMDLALPD >= GKAJGGPDEPI)
		{
			return KHKEMDLALPD <= CIHOBLAFLGL;
		}
		return false;
	}

	public void GCOIBHGFMOC()
	{
		if (IMEHFOJFKKB != null)
		{
			DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.EnableSkillTimelineLog);
			MHEEICBDOEE();
			IMEHFOJFKKB = null;
		}
	}

	public bool IHIOIBDDAHK(double KHKEMDLALPD)
	{
		return KHKEMDLALPD > CIHOBLAFLGL;
	}

	public virtual void ENMHGBMHIGA()
	{
	}

	protected virtual void CAMJNPBGFDO(double KHKEMDLALPD, float PHLIBECGKMO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
		}
		_ = 6;
		/*Error near IL_0003: Not a type handle*/;
	}

	public override void OnPlayableDestroy(Playable GJIMKFDJNAL)
	{
		base.OnPlayableDestroy(GJIMKFDJNAL);
		if (IMEHFOJFKKB != null)
		{
			OONPKLNIDAK();
		}
	}

	protected virtual void MHEEICBDOEE()
	{
	}

	public virtual void GMEIEHPGMKC()
	{
	}

	public void EJDAONADHHJ(double KHKEMDLALPD, float PHLIBECGKMO)
	{
		if (KFBANPMEPAI(KHKEMDLALPD))
		{
			KFNPOBNBJGA(KHKEMDLALPD, PHLIBECGKMO);
			BFNMHCFDELN = OOLFENKMLPN.Before;
			return;
		}
		if (DDEIBPCGOLB(KHKEMDLALPD))
		{
			if (BFNMHCFDELN != OOLFENKMLPN.Playing)
			{
				FDBKEEIEEFO(KHKEMDLALPD, PHLIBECGKMO);
				BFNMHCFDELN = OOLFENKMLPN.Playing;
			}
			JAEBAIJIJNN(KHKEMDLALPD, PHLIBECGKMO);
			return;
		}
		if (IHIOIBDDAHK(KHKEMDLALPD))
		{
			if (BFNMHCFDELN != OOLFENKMLPN.After)
			{
				CAMJNPBGFDO(KHKEMDLALPD, PHLIBECGKMO);
				BFNMHCFDELN = OOLFENKMLPN.After;
			}
			NCIJNCJAONK(KHKEMDLALPD, PHLIBECGKMO);
			return;
		}
		throw new Exception("预期外的时间处理！");
	}

	protected virtual void NCIJNCJAONK(double KHKEMDLALPD, float PHLIBECGKMO)
	{
	}

	public virtual void JCOAANCELMA()
	{
	}

	public string MGJHMHJCICJ(string EKKHGACDHMG, string CHLOOJCBMLD)
	{
		return $"frame-{DebugCenter.OAADOPOCHOI()} [SkillTimeline] [{DebugCenter.MGLFOJFLOKG(IMEHFOJFKKB.MEEDMDMIPFM.GetHashCode())} | {DebugCenter.MGLFOJFLOKG(GetHashCode())}] t = {IMEHFOJFKKB.EPMGGJIIBHF.time} <color=#FF5B0F>{EKKHGACDHMG}</color> {CHLOOJCBMLD}";
	}

	public string MGJHMHJCICJ(string EKKHGACDHMG)
	{
		return $"frame-{DebugCenter.OAADOPOCHOI()} [SkillTimeline] [{DebugCenter.MGLFOJFLOKG(IMEHFOJFKKB.MEEDMDMIPFM.GetHashCode())} | {DebugCenter.MGLFOJFLOKG(GetHashCode())}] t = {IMEHFOJFKKB.EPMGGJIIBHF.time} <color=#FF5B0F>{EKKHGACDHMG}</color>";
	}

	public bool KFBANPMEPAI(double KHKEMDLALPD)
	{
		return KHKEMDLALPD < GKAJGGPDEPI;
	}

	public void OONPKLNIDAK()
	{
		if (IMEHFOJFKKB != null)
		{
			DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.EnableSkillTimelineLog);
			IMEHFOJFKKB.BLMAMHKMKFB(this);
			GCOIBHGFMOC();
		}
	}

	public virtual void CBBMKKMGCCE()
	{
	}

	protected virtual void FDBKEEIEEFO(double KHKEMDLALPD, float PHLIBECGKMO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
		}
		_ = 6;
		/*Error near IL_0003: Not a type handle*/;
	}

	protected virtual void KFNPOBNBJGA(double KHKEMDLALPD, float PHLIBECGKMO)
	{
	}

	protected virtual void JAEBAIJIJNN(double KHKEMDLALPD, float PHLIBECGKMO)
	{
	}

	public void AJDJGIBPJBJ(BOKIHGAIAGG BJNGHCLFJAL, TimerRootAssets OKNBAOEBDKL)
	{
		IMEHFOJFKKB = BJNGHCLFJAL;
		PDIGEBOOBDJ = OKNBAOEBDKL;
		if (PDIGEBOOBDJ.Track.parent == null)
		{
			BJHCINKIEBB = "Root";
		}
		else if (PDIGEBOOBDJ.Track.parent is GroupTrack groupTrack)
		{
			BJHCINKIEBB = groupTrack.name;
		}
		else
		{
			BJHCINKIEBB = "Unknown";
		}
		IMEHFOJFKKB.BLEBNDFADNC(this);
		DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.EnableSkillTimelineLog);
	}
}

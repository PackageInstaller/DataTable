using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

public class LIFEHGFJCNN<T> : GBCMECOLOGJ, KALIPJLEPKH, BEKPHIPDJAC where T : IOBHBNNDEEP
{
	[CompilerGenerated]
	private global::KNKMJFCBJNF<T> HKDFNNNCFCJ__BackingField;

	private bool OIOADMGILPL;

	public global::KNKMJFCBJNF<T> KGDGBDKJEBD
	{
		[CompilerGenerated]
		get
		{
			return HKDFNNNCFCJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HKDFNNNCFCJ__BackingField = value;
		}
	}

	public bool MKBACBHADCP => OIOADMGILPL;

	public EventTriggerListener.MKKABAFOKPK BIHDECHKAAG => KGDGBDKJEBD.GIHKAGKCKEL.BIHDECHKAAG;

	public void Update(float LPEDLCHNPJK, float AANEOANGHGB)
	{
		KGDGBDKJEBD.Update(LPEDLCHNPJK, AANEOANGHGB);
	}

	public MBEJKDHHKPO[] BFKHNNMJJPK()
	{
		return KGDGBDKJEBD.GIHKAGKCKEL.BFKHNNMJJPK();
	}

	public void IABMEGMKBPA(GameObject PJIBLJBPEAO)
	{
		if (BIHDECHKAAG.EOAGPJHAOKC)
		{
			(KGDGBDKJEBD.LNIBOOHEIAD as global::JKIGNGNOBFA<T>).IABMEGMKBPA(PJIBLJBPEAO);
		}
	}

	public bool EHICIBDHHFP()
	{
		return KGDGBDKJEBD.GIHKAGKCKEL.EHICIBDHHFP();
	}

	public void JCFOHGPFPIK()
	{
		if (BIHDECHKAAG.EOAGPJHAOKC)
		{
			KGDGBDKJEBD.GIHKAGKCKEL.JCFOHGPFPIK();
		}
	}

	public void FIIGKKMPIFF(string JJHIEGJDPCP)
	{
		OIOADMGILPL = true;
	}

	public void KBCBLMDHENN(GameObject PJIBLJBPEAO)
	{
		if (BIHDECHKAAG.EOAGPJHAOKC)
		{
			(KGDGBDKJEBD.LNIBOOHEIAD as global::JKIGNGNOBFA<T>).KBCBLMDHENN(PJIBLJBPEAO);
		}
	}

	public void BGEOHDGJPOC()
	{
		BIHDECHKAAG.GGMBBFPLMHH();
		KGDGBDKJEBD.KDJGOAOGOLM();
	}

	public static global::LIFEHGFJCNN<T> CPHAJOBJLKL(T FPGEFLMBLHH, params global::JKIGNGNOBFA<T>[] BJFADKFHDDO)
	{
		if (FPGEFLMBLHH == null)
		{
			throw new Exception("FSM owner is invalid.");
		}
		if (BJFADKFHDDO == null || BJFADKFHDDO.Length < 1)
		{
			throw new Exception("FSM states is invalid.");
		}
		global::LIFEHGFJCNN<T> lIFEHGFJCNN = new global::LIFEHGFJCNN<T>();
		lIFEHGFJCNN.KGDGBDKJEBD = global::KNKMJFCBJNF<T>.CPHAJOBJLKL(FPGEFLMBLHH.MOLMKCBPIAH, FPGEFLMBLHH, null, BJFADKFHDDO);
		lIFEHGFJCNN.KGDGBDKJEBD.Start(BJFADKFHDDO[0].GetType());
		return lIFEHGFJCNN;
	}

	public void DMIMFOOJOOL()
	{
		Type type = KGDGBDKJEBD.GIHKAGKCKEL.OCJLBJGBANC();
		if (type != null && type != KGDGBDKJEBD.LNIBOOHEIAD.GetType())
		{
			BIHDECHKAAG.GGMBBFPLMHH();
			KGDGBDKJEBD.OBOONDNMPED(type);
		}
		OIOADMGILPL = false;
	}

	public void GHNPBJBDBLI()
	{
		try
		{
			(KGDGBDKJEBD.LNIBOOHEIAD as global::JKIGNGNOBFA<T>).GHNPBJBDBLI();
		}
		finally
		{
			BIHDECHKAAG.GGMBBFPLMHH();
		}
	}

	private LIFEHGFJCNN()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void OnDrag(object NAPOICNDPCB, GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO)
	{
		if (BIHDECHKAAG.DFNBBNLPCJJ(IKDKPBFGCLO))
		{
			(KGDGBDKJEBD.LNIBOOHEIAD as global::JKIGNGNOBFA<T>).OnDrag(NAPOICNDPCB, PJIBLJBPEAO, IKDKPBFGCLO);
		}
	}

	public string[] IIPICIKGKGI()
	{
		return KGDGBDKJEBD.GIHKAGKCKEL.IIPICIKGKGI();
	}

	public void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
	{
		(KGDGBDKJEBD.LNIBOOHEIAD as global::JKIGNGNOBFA<T>).LFOBCGNGCPB(PJIBLJBPEAO);
	}
}

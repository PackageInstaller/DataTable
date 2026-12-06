using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;

public class LCGMAOLJIFG
{
	[CompilerGenerated]
	private List<GJPCONOGLHH> BKBFFDEAHHP__BackingField = new List<GJPCONOGLHH>();

	[CompilerGenerated]
	private AMIDLGNGHOB BEACNBKNKAC__BackingField;

	public List<GJPCONOGLHH> GIEBMGMJLPN
	{
		[CompilerGenerated]
		get
		{
			return BKBFFDEAHHP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BKBFFDEAHHP__BackingField = value;
		}
	}

	public AMIDLGNGHOB INMCGGKAALA
	{
		[CompilerGenerated]
		get
		{
			return BEACNBKNKAC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BEACNBKNKAC__BackingField = value;
		}
	}

	public bool FLIEPILFIGO(out (uint, uint) IMBDBDFDNLH)
	{
		NIHDAEAFJCK gOCNNGIMMGI = NIHDAEAFJCK.DzCreateNum;
		foreach (GJPCONOGLHH item in GIEBMGMJLPN)
		{
			if (item.ODMLFPNCMDF(gOCNNGIMMGI))
			{
				IMBDBDFDNLH = item.FLKBJBNKNBD();
				return true;
			}
		}
		IMBDBDFDNLH = (0u, 0u);
		return false;
	}

	public static LCGMAOLJIFG LDKFHAONCEJ(HACMDALHJLM NKJEDOIIODA)
	{
		LCGMAOLJIFG lCGMAOLJIFG = new LCGMAOLJIFG();
		RepeatedField<int> repeatedField = NKJEDOIIODA.BNPJMIMLHEH;
		RepeatedField<int> repeatedField2 = NKJEDOIIODA.IIGPMGCOMDM;
		RepeatedField<int> repeatedField3 = NKJEDOIIODA.ANDJIDGGKCO;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			int pAPJDGEPNMB = repeatedField[i];
			uint kKLFMJKNCEE = (uint)repeatedField2[i];
			uint iNBEPFFJIJG = (uint)repeatedField3[i];
			GJPCONOGLHH item = GJPCONOGLHH.PLNLFKLHGAI(pAPJDGEPNMB, kKLFMJKNCEE, iNBEPFFJIJG);
			lCGMAOLJIFG.GIEBMGMJLPN.Add(item);
		}
		uint num = NKJEDOIIODA.FFHEKCLLDBA;
		if (num == 0)
		{
			num = 4101u;
		}
		lCGMAOLJIFG.INMCGGKAALA = LKPKEOCIFAI.HKCFHICMCBP.GetDataById(num);
		return lCGMAOLJIFG;
	}

	public bool GGGBDIJMKJM()
	{
		foreach (GJPCONOGLHH item in GIEBMGMJLPN)
		{
			if (!item.GGGBDIJMKJM())
			{
				return false;
			}
		}
		return true;
	}
}

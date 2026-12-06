using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class APCGOCOBAGA : NKCHBBDGJFC, MHENBDMLMAE, AGJJAJMOEEO, ADBLGNPIBCJ
{
	private List<uint> LBGBKFLAMOO = new List<uint>();

	private Dictionary<uint, uint> OAHBCAGLNPL = new Dictionary<uint, uint>();

	[CompilerGenerated]
	private int OFIOEFGOCAD__BackingField;

	public int NFGHAMMLEMD => LBGBKFLAMOO.Count;

	public int OGIHINODFMD
	{
		[CompilerGenerated]
		get
		{
			return OFIOEFGOCAD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OFIOEFGOCAD__BackingField = value;
		}
	}

	public void Clear()
	{
		LBGBKFLAMOO.Clear();
	}

	protected void KDDHKNKGMEJ(in FINLKBDLCHF FGALJPMBGHM, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in FGALJPMBGHM.NDLNINNCHLP, MLJAAIOBKGA);
		List<uint> lBGBKFLAMOO = MLJAAIOBKGA.HMAHCAJJIFG<List<uint>, uint>(FGALJPMBGHM.LBGBKFLAMOO);
		LBGBKFLAMOO = lBGBKFLAMOO;
		Dictionary<uint, uint> oAHBCAGLNPL = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<uint, uint>, uint, uint>(FGALJPMBGHM.OAHBCAGLNPL);
		OAHBCAGLNPL = oAHBCAGLNPL;
		OGIHINODFMD = FGALJPMBGHM.OGIHINODFMD;
	}

	public FINLKBDLCHF FCFDGLKJMJN(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new FINLKBDLCHF
		{
			NDLNINNCHLP = KKFNKCACDMM(MLJAAIOBKGA),
			LBGBKFLAMOO = MLJAAIOBKGA.JFMHLCOKBOA(LBGBKFLAMOO),
			OAHBCAGLNPL = MLJAAIOBKGA.LCFLIKEAFNJ(OAHBCAGLNPL),
			OGIHINODFMD = OGIHINODFMD
		};
	}

	public override void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		base.APPDBDPPKNO(HNHBCCDGDDP);
		HNHBCCDGDDP.CNCPCIANMPM<List<uint>, uint>(LBGBKFLAMOO);
		LBGBKFLAMOO = null;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<uint, uint>, uint, uint>(OAHBCAGLNPL);
		OAHBCAGLNPL = null;
		OGIHINODFMD = 0;
	}

	public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, FCFDGLKJMJN(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public bool EBAJJILEHDL(uint KAJCKBJBJPD, out uint CCFNJIAIHMB)
	{
		if (OAHBCAGLNPL.TryGetValue(KAJCKBJBJPD, out CCFNJIAIHMB))
		{
			return true;
		}
		CCFNJIAIHMB = 0u;
		return false;
	}

	public void LLMBEAALCLN(ICollection<uint> EMOHMHOOBGL)
	{
		LBGBKFLAMOO.Clear();
		LBGBKFLAMOO.AddRange(EMOHMHOOBGL);
		foreach (uint item in LBGBKFLAMOO)
		{
			BJCCDKFBOBG dataById = LKPKEOCIFAI.IOMBBGNFJHC.GetDataById(item);
			if (dataById != null)
			{
				if (OAHBCAGLNPL.ContainsKey(dataById.NLCEOGLCJCH))
				{
					OAHBCAGLNPL.get_Item(dataById.NLCEOGLCJCH)++;
				}
				else
				{
					OAHBCAGLNPL.set_Item(dataById.NLCEOGLCJCH, 1u);
				}
			}
		}
		foreach (KeyValuePair<uint, uint> item2 in OAHBCAGLNPL)
		{
			LNKFEICAGBN dataById2 = LKPKEOCIFAI.OKNGNKDDJCM.GetDataById(item2.Key);
			if (dataById2 == null)
			{
				continue;
			}
			foreach (uint item3 in dataById2.BJHIGAPDGBP)
			{
				LMAKDPECGDF dataById3 = LKPKEOCIFAI.EJPIJJLLGAF.GetDataById(item3);
				if (dataById3 != null && dataById3.INBEPFFJIJG <= item2.Value)
				{
					OGIHINODFMD++;
				}
			}
		}
	}

	public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<FINLKBDLCHF>(ICHKEFEMKFB), MLJAAIOBKGA);
	}
}

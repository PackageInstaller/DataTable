using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class BNKCODFJMHJ : global::ADDNAKLENFN<PGIDJFMDDPH.IBFLKBGCOKM.PGNDIBICFMI>
{
	public PGIDJFMDDPH.IBFLKBGCOKM.NGBCHKKAIEI BLMKHCDIEKN;

	public bool HMMGGHBHHGC;

	[CompilerGenerated]
	private DDFBCBCFPEC DMEGKNLNFMM__BackingField;

	[CompilerGenerated]
	private List<POJIACKEABB> LGPKCKHKDEO__BackingField = new List<POJIACKEABB>();

	[CompilerGenerated]
	private JFHHNKBHPLC JHEMLGNKMCC__BackingField;

	public uint MFAJEDINMLO => BGBGGKCDOJC.MCGAGLHLLPG;

	public uint CBLHHMLLKCE => (uint)BGBGGKCDOJC.CBLHHMLLKCE;

	public DDFBCBCFPEC EHOCJDMHENJ
	{
		[CompilerGenerated]
		get
		{
			return DMEGKNLNFMM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DMEGKNLNFMM__BackingField = value;
		}
	}

	public List<POJIACKEABB> HHJNNPJDEGC
	{
		[CompilerGenerated]
		get
		{
			return LGPKCKHKDEO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LGPKCKHKDEO__BackingField = value;
		}
	}

	public JFHHNKBHPLC LLJCOCNNEHL
	{
		[CompilerGenerated]
		get
		{
			return JHEMLGNKMCC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JHEMLGNKMCC__BackingField = value;
		}
	}

	public uint JMHHFJIDLAO => BGBGGKCDOJC.JMHHFJIDLAO;

	public int JLEPJJLANJG => BGBGGKCDOJC.IACDBJHPKJD;

	private void ELCHEFJJHDJ(PGIDJFMDDPH.IBFLKBGCOKM.PGNDIBICFMI KJDDLDEAPLD)
	{
		Dictionary<uint, bool> gGAGNBFFAGH = DMAIBPDOCDD.JOFCDBFLMNO.CMDBLAMBGPC.GGAGNBFFAGH;
		foreach (uint item in KJDDLDEAPLD.MKJHCCMEJFA)
		{
			if (gGAGNBFFAGH.ContainsKey(item))
			{
				gGAGNBFFAGH.set_Item(item, true);
			}
		}
		uint key = DMAIBPDOCDD.JOFCDBFLMNO.CMDBLAMBGPC.AJPJMJOIHAN.KPNGOLPJMBL.BJHIGAPDGBP;
		if (gGAGNBFFAGH.ContainsKey(key))
		{
			gGAGNBFFAGH.set_Item(key, KJDDLDEAPLD.IACDBJHPKJD != 1);
		}
	}

	public BNKCODFJMHJ(PGIDJFMDDPH.IBFLKBGCOKM.PGNDIBICFMI KJDDLDEAPLD)
	{
		EJNJEKKMDMC = KJDDLDEAPLD.BJHIGAPDGBP;
		BGBGGKCDOJC = KJDDLDEAPLD;
		BLMKHCDIEKN = new PGIDJFMDDPH.IBFLKBGCOKM.NGBCHKKAIEI();
		BLMKHCDIEKN.LPKNPCOLKDJ = KJDDLDEAPLD.LPKNPCOLKDJ;
		HMMGGHBHHGC = false;
		if (KJDDLDEAPLD.DIKIAIPKKEG != null)
		{
			foreach (BCPLHJFCHMC item2 in KJDDLDEAPLD.DIKIAIPKKEG)
			{
				POJIACKEABB item = KJCFAGMOBLF.CPHAJOBJLKL(item2);
				HHJNNPJDEGC.Add(item);
			}
		}
		EHOCJDMHENJ = LKPKEOCIFAI.OEJADHNKMHD.GetDataById(KJDDLDEAPLD.MCGAGLHLLPG);
		LLJCOCNNEHL = LKPKEOCIFAI.HHJJLGJJELF.GetDataById(EHOCJDMHENJ.GMKGJCEBHGC);
		ELCHEFJJHDJ(KJDDLDEAPLD);
	}
}

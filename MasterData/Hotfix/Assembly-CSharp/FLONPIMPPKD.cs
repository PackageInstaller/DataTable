using AVG3D.Common;
using AVG3DSystem;
using CommonFrameWork;
using LogEngine;

public class FLONPIMPPKD : MHBKGGJEDMD
{
	public AVG3DCommand_MiniGame CPAHAMJCKDF;

	public FLONPIMPPKD(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			CPAHAMJCKDF = KILDIENPFIK as AVG3DCommand_MiniGame;
		}
	}

	public override void EKELMLFAEFL(AVG3DEngine KABEFJGNOMD)
	{
		base.EKELMLFAEFL(KABEFJGNOMD);
	}

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		base.KOKDAPHLDLA(KABEFJGNOMD);
		return true;
	}

	public override void IOBOFNIBBHM(DCHOHJHIGOA JPOCADNPBHI)
	{
	}

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		if (KABEFJGNOMD.IBLHFEPPAHI.MetaData == null)
		{
			LoggerHelper.Error("AVG3D AVG3DCommandMiniGame engine.DataManager.MetaData == null.");
			return;
		}
		Singleton<ELCLECKEIGP>.Instance.JDNPODCNLOK(KABEFJGNOMD.BAECKMHJHKB.HPLPHLEFEFM.NCMJIKHFNFG.nextPageIds);
		KABEFJGNOMD.IBLHFEPPAHI.MetaData.IEIOOBBAIJF?.Invoke(default);
	}

	public override void FANBMNGPLKC(AVG3DEngine KABEFJGNOMD)
	{
		base.FANBMNGPLKC(KABEFJGNOMD);
	}
}

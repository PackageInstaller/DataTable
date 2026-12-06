using AVG3D.Common;
using AVG3DSystem;
using LogEngine;

public class DCNCDIKHOLM : MHBKGGJEDMD
{
	public AVG3DCommand_BGM IFHLDBMBOPN;

	public string EJNFOADDEGP;

	public float AILCFMBEOKJ;

	public float NGIIIJKBPKB;

	public float CBHJCKKCEJK;

	public DCNCDIKHOLM(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			IFHLDBMBOPN = KILDIENPFIK as AVG3DCommand_BGM;
			EJNFOADDEGP = IFHLDBMBOPN.bgmName;
			AILCFMBEOKJ = IFHLDBMBOPN.fadeInDuration;
			NGIIIJKBPKB = IFHLDBMBOPN.volume;
		}
	}

	public override void FANBMNGPLKC(AVG3DEngine KABEFJGNOMD)
	{
		base.FANBMNGPLKC(KABEFJGNOMD);
	}

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		string eJNFOADDEGP = EJNFOADDEGP;
		if (eJNFOADDEGP == null)
		{
			LoggerHelper.Error("AVG3DCommandBGM Audio data soundEffectName == Null");
			return;
		}
		AudioData audioData = NJBNJCGKAPF.GMBACJEEACH(eJNFOADDEGP);
		if (audioData != null)
		{
			LoggerHelper.Info("AVG3DCommandBGM Audio data " + eJNFOADDEGP + ": Title=" + audioData.Title + ", Type=" + audioData.Type + ", Dir=" + audioData.Dir + ", CueSheet=" + audioData.CueSheet + ", FileName=" + audioData.FileName);
			CriWareAudioController.DDLOPNNMMJE(audioData.CueSheet, audioData.Dir, audioData.Dir != "AVG");
			JLBBEPHMIJN nLGDJMBOBMP = new JLBBEPHMIJN(eJNFOADDEGP, AILCFMBEOKJ, 0.2f, NGIIIJKBPKB, EIJJJNEBLLN: true, audioData.Title, audioData.Type, audioData.Dir, audioData.CueSheet, audioData.FileName, "", AVG3DSoundManager.EEBJNPFCLND.Replay);
			KABEFJGNOMD.EEIOAOJHJIA.NBHMHMBKFDF(nLGDJMBOBMP, () =>
			{
			});
		}
		else
		{
			LoggerHelper.Error("AVG3DCommandBGM Audio data " + eJNFOADDEGP + ", data == null");
		}
	}

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0004: Stack underflow*/^ 5;
		/*Error near IL_0004: Not a type handle*/;
	}

	public override void EKELMLFAEFL(AVG3DEngine KABEFJGNOMD)
	{
		base.EKELMLFAEFL(KABEFJGNOMD);
	}
}

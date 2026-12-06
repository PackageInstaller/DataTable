using AVG3D.Common;
using AVG3DSystem;
using LogEngine;

public class MFGIKMBCELH : MHBKGGJEDMD
{
	private AVG3DCommand_SoundEffect DIHFABGELDL;

	public string MHCLLDKNEPE = "Se";

	public string KHJFIAMJMKI;

	public float AILCFMBEOKJ;

	public float FPCCDMFAOPC;

	public float DOEOEHEPAMB;

	public bool EIJJJNEBLLN;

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

	public MFGIKMBCELH(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			DIHFABGELDL = KILDIENPFIK as AVG3DCommand_SoundEffect;
			MHCLLDKNEPE = DIHFABGELDL.groupName;
			KHJFIAMJMKI = DIHFABGELDL.soundEffectName;
			AILCFMBEOKJ = DIHFABGELDL.fadeInDuration;
			FPCCDMFAOPC = 0.02f;
			DOEOEHEPAMB = DIHFABGELDL.volume;
			EIJJJNEBLLN = DIHFABGELDL.loop;
		}
	}

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		AudioData audioData = NJBNJCGKAPF.GMBACJEEACH(KHJFIAMJMKI);
		if (audioData != null)
		{
			LoggerHelper.Info("AVG3DCommandSoundEffect Audio data " + KHJFIAMJMKI + ": Title=" + audioData.Title + ", Type=" + audioData.Type + ", Dir=" + audioData.Dir + ", CueSheet=" + audioData.CueSheet + ", FileName=" + audioData.FileName);
			CriWareAudioController.DDLOPNNMMJE(audioData.CueSheet, audioData.Dir, audioData.Dir != "AVG");
			JLBBEPHMIJN nLGDJMBOBMP = new JLBBEPHMIJN(KHJFIAMJMKI, AILCFMBEOKJ, FPCCDMFAOPC, DOEOEHEPAMB, EIJJJNEBLLN, audioData.Title, audioData.Type, audioData.Dir, audioData.CueSheet, audioData.FileName, "", AVG3DSoundManager.EEBJNPFCLND.Add);
			KABEFJGNOMD.EEIOAOJHJIA.BMGCBKGGNKO(MHCLLDKNEPE, nLGDJMBOBMP, () =>
			{
			});
		}
		else
		{
			LoggerHelper.Error("AVG3DCommandSoundEffect Audio data " + KHJFIAMJMKI + ", data == null");
		}
	}
}

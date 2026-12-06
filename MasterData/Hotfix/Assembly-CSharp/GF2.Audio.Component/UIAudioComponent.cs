namespace GF2.Audio.Component;

public class UIAudioComponent : AudioComponent
{
	public override CBHBABBBDFO OGDHKENHNEN()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void NDCNOHEOFCA(HCJBCKHMBFB AEPEFAEPBBL)
	{
		PlayOption[] options = Options;
		for (int i = 0; i < options.Length; i++)
		{
			PlayOption playOption = options[i];
			if (playOption.whenToPlay == AEPEFAEPBBL)
			{
				ALEIBAKNOBM(playOption.AudioId);
			}
		}
	}

	private void ALEIBAKNOBM(int CFOJAGIBLJB)
	{
		CGBMGEDJEOK.GIHGGCIHBLK(CFOJAGIBLJB);
	}

	private void PPKBGDABLMA(int CFOJAGIBLJB)
	{
		PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(CFOJAGIBLJB);
		if (dataById != null)
		{
			CGBMGEDJEOK.MIIEONNGKPC(dataById.OALBLBHCHJH, null);
		}
	}
}

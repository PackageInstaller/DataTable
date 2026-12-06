using System;

public sealed class IJAEPLAONKP : LIJDINGJGME
{
	private readonly string BLHKFOPIGOA;

	private readonly LLFAHCMBBCK PBOELMFMLPA;

	public override string MOLMKCBPIAH()
	{
		return BLHKFOPIGOA;
	}

	public override KJDPLLNIBGE LNKGGAMBIDN(ENDHLKKDEPG JDNMKPCKAOB)
	{
		return PBOELMFMLPA.LNKGGAMBIDN(JDNMKPCKAOB);
	}

	public override string NLCEOGLCJCH()
	{
		return "script";
	}

	public IJAEPLAONKP(string LOFOELMBDBM, LLFAHCMBBCK BDLHBJEKCCJ)
	{
		PBOELMFMLPA = BDLHBJEKCCJ ?? throw new ArgumentNullException("impl");
		if (!string.IsNullOrWhiteSpace(LOFOELMBDBM))
		{
			BLHKFOPIGOA = LOFOELMBDBM;
			return;
		}
		string text = PBOELMFMLPA.MOLMKCBPIAH();
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new ArgumentException("name 与 impl.Name() 均为空，无法确定 ScriptTask 名称。", "name");
		}
		BLHKFOPIGOA = text;
	}

	public override void INBCAKGPCNG()
	{
		PBOELMFMLPA.INBCAKGPCNG();
	}

	public override void OCJDAILDBJO()
	{
		PBOELMFMLPA.OCJDAILDBJO();
	}
}

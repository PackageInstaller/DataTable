using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class PBFBCLDHPNC : IGKPLGMPOJP, NNACNGMGFBP
{
	private long JKLMLNPNGKI;

	private bool PBANEPGKCKB;

	private float AMBHKNMEEOP;

	private float CALPGCFCJPD;

	private bool ELLLJAFDMJG;

	private bool HKINHFDCNLF;

	public void GGMBBFPLMHH()
	{
	}

	public void KBIEPEIGKDF()
	{
	}

	public bool CHBHOPHEGHL()
	{
		return PBANEPGKCKB;
	}

	public PBFBCLDHPNC(long FGPMAENBCIF)
	{
		JKLMLNPNGKI = FGPMAENBCIF;
		CALPGCFCJPD = 30f;
		Singleton<MessageSystemEx>.Instance.AddListener(611u, ANDBHPJELFJ);
		if (LKPKEOCIFAI.CJBBBNEDPJE.JJEFJFIGFHM < 0)
		{
			Singleton<MessageSystemEx>.Instance.AddListener(609u, DIHENODJDBN);
			CALPGCFCJPD = 20f;
			ELLLJAFDMJG = true;
		}
		else
		{
			ELLLJAFDMJG = false;
			AMBHKNMEEOP = Mathf.RoundToInt((float)LKPKEOCIFAI.CJBBBNEDPJE.JJEFJFIGFHM / 60f);
		}
	}

	private void ANDBHPJELFJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!PBANEPGKCKB && DKMPBDOFJNA.PGLIFEADPLM is HCMEGELGGDA hCMEGELGGDA && JKLMLNPNGKI == hCMEGELGGDA.GPNEDNDNELJ)
		{
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.KOGKHLGEGIB((float)LKPKEOCIFAI.CJBBBNEDPJE.PLGCAJEIMFJ);
			Singleton<INILNBIPACN>.Instance.ACEIALCAGCA((float)LKPKEOCIFAI.CJBBBNEDPJE.PLGCAJEIMFJ);
			HKINHFDCNLF = true;
		}
	}

	public void CBBMKKMGCCE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(611u, ANDBHPJELFJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(609u, DIHENODJDBN);
	}

	public void Update()
	{
		if (HKINHFDCNLF && !ELLLJAFDMJG && AMBHKNMEEOP >= 0f)
		{
			AMBHKNMEEOP -= Time.deltaTime;
			if (AMBHKNMEEOP < 0f)
			{
				JKLLOCCCAJO();
			}
			return;
		}
		CALPGCFCJPD -= Time.deltaTime;
		if (CALPGCFCJPD < 0f)
		{
			NKPCJIMOOLG.HCACLDKOOCC("等待角色死亡超时!");
			JKLLOCCCAJO();
		}
	}

	private void JKLLOCCCAJO()
	{
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.KOGKHLGEGIB(1f);
		Singleton<INILNBIPACN>.Instance.ACEIALCAGCA(1f);
		PBANEPGKCKB = true;
	}

	private void DIHENODJDBN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.PGLIFEADPLM is HCMEGELGGDA hCMEGELGGDA && JKLMLNPNGKI == hCMEGELGGDA.GPNEDNDNELJ)
		{
			JKLLOCCCAJO();
		}
	}
}

using UnityEngine;

namespace MiniGames.TpsShoot;

public class Effect_Alarm : MonoBehaviour
{
	private Enemy FDBOFJCOJNC;

	public GameObject attackWarningStage1;

	public GameObject attackWarningStage2;

	public float stageScale1 = 1f;

	public float stageScale2 = 0.5f;

	public float stageScale3;

	private float HMBEIJFAPOJ = 3f;

	private float LDHGHLJKFGF = 2f;

	private float IGGJIGCDGHA;

	private bool KBMNKJKLGGN;

	private bool HDLJGJJMDAL;

	public void NHEJDCPOJNE(float NOKLNPIJLKN)
	{
		LDHGHLJKFGF = NOKLNPIJLKN;
		attackWarningStage1.SetActive(value: false);
		attackWarningStage2.SetActive(value: true);
		attackWarningStage2.transform.localScale = Vector3.one * stageScale2;
		HDLJGJJMDAL = true;
		IGGJIGCDGHA = 0f;
	}

	public void KFPGBENBMNM(Enemy LMCLLHKLKJH)
	{
		FDBOFJCOJNC = LMCLLHKLKJH;
	}

	public void LKOLLIOIEBI()
	{
		if (KBMNKJKLGGN)
		{
			transform.position = FDBOFJCOJNC.bindInfo.earlyWarning.position;
			IGGJIGCDGHA += Time.deltaTime;
			float num = Mathf.Lerp(stageScale1, stageScale2, IGGJIGCDGHA / HMBEIJFAPOJ);
			attackWarningStage1.transform.localScale = Vector3.one * num;
			if (IGGJIGCDGHA >= HMBEIJFAPOJ)
			{
				KBMNKJKLGGN = false;
			}
		}
		if (HDLJGJJMDAL)
		{
			transform.position = FDBOFJCOJNC.bindInfo.earlyWarning.position;
			IGGJIGCDGHA += Time.deltaTime;
			float num2 = Mathf.Lerp(stageScale2, stageScale3, IGGJIGCDGHA / LDHGHLJKFGF);
			attackWarningStage2.transform.localScale = Vector3.one * num2;
			if (IGGJIGCDGHA >= LDHGHLJKFGF)
			{
				HDLJGJJMDAL = false;
			}
		}
	}

	private void BELLNNCIPLI()
	{
		attackWarningStage1.SetActive(value: false);
		attackWarningStage2.SetActive(value: false);
		KBMNKJKLGGN = false;
		HDLJGJJMDAL = false;
	}

	public void ACINIKELACB(float KLMIMGKDMME)
	{
		HMBEIJFAPOJ = KLMIMGKDMME;
		attackWarningStage1.SetActive(value: true);
		attackWarningStage2.SetActive(value: false);
		attackWarningStage1.transform.localScale = Vector3.one * stageScale1;
		KBMNKJKLGGN = true;
		IGGJIGCDGHA = 0f;
	}
}

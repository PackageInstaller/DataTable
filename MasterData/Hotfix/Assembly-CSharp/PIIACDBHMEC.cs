using CommonFrameWork;
using GF2.Battle.Meta;
using UnityEngine;

public class PIIACDBHMEC : IJNDCEELCJK
{
	private DCDGFNLILCJ KKNCJOINMJC;

	public void KBIEPEIGKDF()
	{
	}

	public bool CHBHOPHEGHL()
	{
		if (KKNCJOINMJC != null)
		{
			return KKNCJOINMJC.EJDNGDNKGOK();
		}
		return true;
	}

	public PIIACDBHMEC(NAINFDGBLKH BKAAJALFCPE, GPHJIJCPCJP JOCEPIEBLOI, JNNOPMJGDFF DFDNKHNGMNH, bool FJNDMJNBEHF)
	{
		HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(DFDNKHNGMNH.AEBGIGLHENM);
		if (hCMEGELGGDA == null)
		{
			Debug.LogError($"预期产生位移的目标不存在 id = {new Unique(DFDNKHNGMNH.AEBGIGLHENM)}");
		}
		else if (hCMEGELGGDA.CIPDHFAMGLP)
		{
			Debug.LogError($"预期产生位移的目标已经死亡 id = {new Unique(DFDNKHNGMNH.AEBGIGLHENM)}");
		}
		else if (JOCEPIEBLOI == GPHJIJCPCJP.eNone || JOCEPIEBLOI == GPHJIJCPCJP.eFlash)
		{
			Debug.LogError($"预期外的EMovementType {JOCEPIEBLOI}");
		}
		else
		{
			KKNCJOINMJC = hCMEGELGGDA.EAPGFBMMDBA(DFDNKHNGMNH, FJNDMJNBEHF, JOCEPIEBLOI, BKAAJALFCPE);
		}
	}

	public void Update()
	{
	}
}

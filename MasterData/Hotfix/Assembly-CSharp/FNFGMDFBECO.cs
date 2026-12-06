using CommonFrameWork;
using GF2.Message;

public class FNFGMDFBECO : IGKPLGMPOJP, NNACNGMGFBP
{
	private bool PBANEPGKCKB;

	public bool CHBHOPHEGHL()
	{
		return PBANEPGKCKB;
	}

	public void KBIEPEIGKDF()
	{
	}

	public FNFGMDFBECO()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(614u, NLPCDMLGNFB);
	}

	private void NLPCDMLGNFB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		PBANEPGKCKB = true;
	}

	public void Update()
	{
	}

	public void CBBMKKMGCCE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(614u, NLPCDMLGNFB);
	}
}

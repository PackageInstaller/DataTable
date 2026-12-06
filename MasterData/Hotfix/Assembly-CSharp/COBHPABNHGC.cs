using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;

public class COBHPABNHGC
{
	public string MCCMPGBKPHE = string.Empty;

	private bool OOINDKLDALE;

	private VolumeProfile LFLBMMCOMGH;

	private VolumeProfile OMDNACAFJBG;

	private Volume ANEAIFJNFFJ;

	public void EGMMCIBDLBF()
	{
		if (OOINDKLDALE && ANEAIFJNFFJ != null)
		{
			ANEAIFJNFFJ.profile = OMDNACAFJBG;
			OOINDKLDALE = false;
		}
	}

	public void ONIIOOBGILM()
	{
		if (ANEAIFJNFFJ == null)
		{
			GameObject gameObject = GameObject.Find("_PostEffect");
			if (gameObject != null)
			{
				ANEAIFJNFFJ = gameObject.GetComponent<Volume>();
			}
		}
		if (OOINDKLDALE || !(ANEAIFJNFFJ != null))
		{
			return;
		}
		OMDNACAFJBG = ANEAIFJNFFJ.profile;
		if (!string.IsNullOrEmpty(MCCMPGBKPHE))
		{
			LFLBMMCOMGH = Singleton<JIHMNDGPNMF>.Instance.DBFEMBGJNLM(MCCMPGBKPHE);
			if (LFLBMMCOMGH != null)
			{
				ANEAIFJNFFJ.profile = LFLBMMCOMGH;
			}
		}
		OOINDKLDALE = true;
	}

	public void OONPKLNIDAK()
	{
		OMDNACAFJBG = null;
		if (LFLBMMCOMGH != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(LFLBMMCOMGH);
			LFLBMMCOMGH = null;
		}
	}
}

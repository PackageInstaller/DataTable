using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class ListItem9 : MonoBehaviour
{
	public Text mNameText;

	public Image mIcon;

	public Image mStarIcon;

	public Text mStarCount;

	public Text mDescText;

	public Color32 mRedStarColor = new Color32(236, 217, 103, byte.MaxValue);

	public Color32 mGrayStarColor = new Color32(215, 215, 215, byte.MaxValue);

	public Toggle mToggle;

	private int EMKCMBJDLPC = -1;

	private void NNOOAIPJDMF(bool EIPOGFFOLCB)
	{
		MNBPLMIIKNL mNBPLMIIKNL = DataSourceMgr.GMBACJEEACH.BIDHDBHGKKG(EMKCMBJDLPC);
		if (mNBPLMIIKNL != null)
		{
			mNBPLMIIKNL.MAHLFALBJDP = EIPOGFFOLCB;
		}
	}

	public void AGBIEHDPONB(MNBPLMIIKNL OEDJAIAEONJ, int FBLOLLOFEGM)
	{
		EMKCMBJDLPC = FBLOLLOFEGM;
		mNameText.text = OEDJAIAEONJ.IELMFHBLJPM;
		mDescText.text = OEDJAIAEONJ.JBPFKBMLMAK + "KB";
		mIcon.sprite = ResManager.GMBACJEEACH.MNCHKHJLMIC(OEDJAIAEONJ.HOFCDIINLMJ);
		MBABPGFBBAN(OEDJAIAEONJ.JNKDGFDHPIH);
		mToggle.isOn = OEDJAIAEONJ.MAHLFALBJDP;
	}

	public void LPGHBBNLIFA()
	{
		ClickEventListener.GMBACJEEACH(mStarIcon.gameObject).OLLIFGMIINN(MICBNCKIDHD);
		mToggle.onValueChanged.AddListener(NNOOAIPJDMF);
	}

	private void MICBNCKIDHD(GameObject BPNAMLNEDMJ)
	{
		MNBPLMIIKNL mNBPLMIIKNL = DataSourceMgr.GMBACJEEACH.BIDHDBHGKKG(EMKCMBJDLPC);
		if (mNBPLMIIKNL != null)
		{
			if (mNBPLMIIKNL.JNKDGFDHPIH == 5)
			{
				mNBPLMIIKNL.JNKDGFDHPIH = 0;
			}
			else
			{
				mNBPLMIIKNL.JNKDGFDHPIH++;
			}
			MBABPGFBBAN(mNBPLMIIKNL.JNKDGFDHPIH);
		}
	}

	public void MBABPGFBBAN(int CCFNJIAIHMB)
	{
		mStarCount.text = CCFNJIAIHMB.ToString();
		if (CCFNJIAIHMB == 0)
		{
			mStarIcon.color = mGrayStarColor;
		}
		else
		{
			mStarIcon.color = mRedStarColor;
		}
	}
}

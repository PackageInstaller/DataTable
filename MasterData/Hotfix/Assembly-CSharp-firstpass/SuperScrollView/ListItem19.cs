using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class ListItem19 : MonoBehaviour
{
	public Text mNameText;

	public Image mIcon;

	public Image mStarIcon;

	public Text mStarCount;

	public Text mRowText;

	public Text mColumnText;

	public Color32 mRedStarColor = new Color32(236, 217, 103, byte.MaxValue);

	public Color32 mGrayStarColor = new Color32(215, 215, 215, byte.MaxValue);

	public Toggle mToggle;

	private int EMKCMBJDLPC = -1;

	public void AGBIEHDPONB(MNBPLMIIKNL OEDJAIAEONJ, int FBLOLLOFEGM, int MBGNAOPMGKG, int EDKFLBJHOEB)
	{
		EMKCMBJDLPC = FBLOLLOFEGM;
		mNameText.text = OEDJAIAEONJ.IELMFHBLJPM;
		mRowText.text = "Row: " + MBGNAOPMGKG;
		mColumnText.text = "Column: " + EDKFLBJHOEB;
		mIcon.sprite = ResManager.GMBACJEEACH.MNCHKHJLMIC(OEDJAIAEONJ.HOFCDIINLMJ);
		MBABPGFBBAN(OEDJAIAEONJ.JNKDGFDHPIH);
		mToggle.isOn = OEDJAIAEONJ.MAHLFALBJDP;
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

	public void LPGHBBNLIFA()
	{
		ClickEventListener.GMBACJEEACH(mStarIcon.gameObject).OLLIFGMIINN(MICBNCKIDHD);
		mToggle.onValueChanged.AddListener(NNOOAIPJDMF);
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

	private void NNOOAIPJDMF(bool EIPOGFFOLCB)
	{
		MNBPLMIIKNL mNBPLMIIKNL = DataSourceMgr.GMBACJEEACH.BIDHDBHGKKG(EMKCMBJDLPC);
		if (mNBPLMIIKNL != null)
		{
			mNBPLMIIKNL.MAHLFALBJDP = EIPOGFFOLCB;
		}
	}
}

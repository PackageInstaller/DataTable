using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class ListItem3 : MonoBehaviour
{
	public Text mNameText;

	public Image mIcon;

	public Text mDescText;

	private int JFLHBHBBJJG = -1;

	public Toggle mToggle;

	public void LPGHBBNLIFA()
	{
		mToggle.onValueChanged.AddListener(NNOOAIPJDMF);
	}

	public void AGBIEHDPONB(MNBPLMIIKNL OEDJAIAEONJ, int FBLOLLOFEGM)
	{
		JFLHBHBBJJG = FBLOLLOFEGM;
		mNameText.text = OEDJAIAEONJ.IELMFHBLJPM;
		mDescText.text = OEDJAIAEONJ.LHKBGLLHPHO;
		mIcon.sprite = ResManager.GMBACJEEACH.MNCHKHJLMIC(OEDJAIAEONJ.HOFCDIINLMJ);
		mToggle.isOn = OEDJAIAEONJ.MAHLFALBJDP;
	}

	private void NNOOAIPJDMF(bool EIPOGFFOLCB)
	{
		MNBPLMIIKNL mNBPLMIIKNL = DataSourceMgr.GMBACJEEACH.BIDHDBHGKKG(JFLHBHBBJJG);
		if (mNBPLMIIKNL != null)
		{
			mNBPLMIIKNL.MAHLFALBJDP = EIPOGFFOLCB;
		}
	}
}

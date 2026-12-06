using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class ListItem4 : MonoBehaviour
{
	public Text mMsgText;

	public Image mMsgPic;

	public Image mIcon;

	public Image mItemBg;

	public Image mArrow;

	public Text mIndexText;

	private int JFLHBHBBJJG = -1;

	public int CKBCDPFIMLH => JFLHBHBBJJG;

	public void LPGHBBNLIFA()
	{
	}

	public void AGBIEHDPONB(GOMAMKBPEDM OEDJAIAEONJ, int FBLOLLOFEGM)
	{
		mIndexText.text = FBLOLLOFEGM.ToString();
		AHFDEPMDELP aHFDEPMDELP = ChatMsgDataSourceMgr.GMBACJEEACH.LKENLFBKCJG(OEDJAIAEONJ.MHDKHAHALFJ);
		JFLHBHBBJJG = FBLOLLOFEGM;
		if (OEDJAIAEONJ.FAFFEJFDDEC == LOILHDAELOJ.Str)
		{
			mMsgPic.gameObject.SetActive(value: false);
			mMsgText.gameObject.SetActive(value: true);
			mMsgText.text = OEDJAIAEONJ.GAKBJLDDCFA;
			mMsgText.GetComponent<ContentSizeFitter>().SetLayoutVertical();
			mIcon.sprite = ResManager.GMBACJEEACH.MNCHKHJLMIC(aHFDEPMDELP.DOJFCNDMCNB);
			Vector2 sizeDelta = mItemBg.GetComponent<RectTransform>().sizeDelta;
			sizeDelta.x = mMsgText.GetComponent<RectTransform>().sizeDelta.x + 20f;
			sizeDelta.y = mMsgText.GetComponent<RectTransform>().sizeDelta.y + 20f;
			mItemBg.GetComponent<RectTransform>().sizeDelta = sizeDelta;
			if (aHFDEPMDELP.HHIGMHJBDFC == 0)
			{
				mItemBg.color = new Color32(160, 231, 90, byte.MaxValue);
				mArrow.color = mItemBg.color;
			}
			else
			{
				mItemBg.color = Color.white;
				mArrow.color = mItemBg.color;
			}
			RectTransform component = gameObject.GetComponent<RectTransform>();
			float num = sizeDelta.y;
			if (num < 75f)
			{
				num = 75f;
			}
			component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num);
		}
		else
		{
			mMsgPic.gameObject.SetActive(value: true);
			mMsgText.gameObject.SetActive(value: false);
			mMsgPic.sprite = ResManager.GMBACJEEACH.MNCHKHJLMIC(OEDJAIAEONJ.MIFKMFMPDGL);
			mMsgPic.SetNativeSize();
			mIcon.sprite = ResManager.GMBACJEEACH.MNCHKHJLMIC(aHFDEPMDELP.DOJFCNDMCNB);
			Vector2 sizeDelta2 = mItemBg.GetComponent<RectTransform>().sizeDelta;
			sizeDelta2.x = mMsgPic.GetComponent<RectTransform>().sizeDelta.x + 20f;
			sizeDelta2.y = mMsgPic.GetComponent<RectTransform>().sizeDelta.y + 20f;
			mItemBg.GetComponent<RectTransform>().sizeDelta = sizeDelta2;
			if (aHFDEPMDELP.HHIGMHJBDFC == 0)
			{
				mItemBg.color = new Color32(160, 231, 90, byte.MaxValue);
				mArrow.color = mItemBg.color;
			}
			else
			{
				mItemBg.color = Color.white;
				mArrow.color = mItemBg.color;
			}
			RectTransform component2 = gameObject.GetComponent<RectTransform>();
			float num2 = sizeDelta2.y;
			if (num2 < 75f)
			{
				num2 = 75f;
			}
			component2.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num2);
		}
	}
}

using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class ListItem8 : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class OELILLBFEII
	{
		public int index;

		public ListItem8 _003C_003E4__this;

		public OELILLBFEII()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal void PDBCHIGAAGO(GameObject obj)
		{
			_003C_003E4__this.MICBNCKIDHD(index);
		}
	}

	public Text mNameText;

	public Image mIcon;

	public Image[] mStarArray;

	public Text mDescText;

	public GameObject mExpandContentRoot;

	public Text mClickTip;

	public Button mExpandBtn;

	public Color32 mRedStarColor = new Color32(249, 227, 101, byte.MaxValue);

	public Color32 mGrayStarColor = new Color32(215, 215, 215, byte.MaxValue);

	private int EMKCMBJDLPC = -1;

	private bool MDFDOPJPJCL;

	private void MICBNCKIDHD(int JFDBEBMJNEE)
	{
		MNBPLMIIKNL mNBPLMIIKNL = DataSourceMgr.GMBACJEEACH.BIDHDBHGKKG(EMKCMBJDLPC);
		if (mNBPLMIIKNL != null)
		{
			if (JFDBEBMJNEE == 0 && mNBPLMIIKNL.JNKDGFDHPIH == 1)
			{
				mNBPLMIIKNL.JNKDGFDHPIH = 0;
			}
			else
			{
				mNBPLMIIKNL.JNKDGFDHPIH = JFDBEBMJNEE + 1;
			}
			MBABPGFBBAN(mNBPLMIIKNL.JNKDGFDHPIH);
		}
	}

	private void CNCPOENIMON()
	{
		MNBPLMIIKNL mNBPLMIIKNL = DataSourceMgr.GMBACJEEACH.BIDHDBHGKKG(EMKCMBJDLPC);
		if (mNBPLMIIKNL != null)
		{
			MDFDOPJPJCL = !MDFDOPJPJCL;
			mNBPLMIIKNL.MDFDOPJPJCL = MDFDOPJPJCL;
			LFLICNOHBBB();
			LoopListViewItem2 component = gameObject.GetComponent<LoopListViewItem2>();
			component.OOMDAECOEBK.BCHFPAIGGDC(component.CKBCDPFIMLH);
		}
	}

	public void LPGHBBNLIFA()
	{
		for (int i = 0; i < mStarArray.Length; i++)
		{
			OELILLBFEII CS_0024_003C_003E8__locals4 = new OELILLBFEII();
			CS_0024_003C_003E8__locals4._003C_003E4__this = this;
			CS_0024_003C_003E8__locals4.index = i;
			ClickEventListener.GMBACJEEACH(mStarArray[i].gameObject).OLLIFGMIINN((GameObject obj) =>
			{
				CS_0024_003C_003E8__locals4._003C_003E4__this.MICBNCKIDHD(CS_0024_003C_003E8__locals4.index);
			});
		}
		mExpandBtn.onClick.AddListener(CNCPOENIMON);
	}

	public void LFLICNOHBBB()
	{
		RectTransform component = gameObject.GetComponent<RectTransform>();
		if (MDFDOPJPJCL)
		{
			component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 284f);
			mExpandContentRoot.SetActive(value: true);
			mClickTip.text = "Shrink";
		}
		else
		{
			component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 143f);
			mExpandContentRoot.SetActive(value: false);
			mClickTip.text = "Expand";
		}
	}

	public void AGBIEHDPONB(MNBPLMIIKNL OEDJAIAEONJ, int FBLOLLOFEGM)
	{
		EMKCMBJDLPC = FBLOLLOFEGM;
		mNameText.text = OEDJAIAEONJ.IELMFHBLJPM;
		mDescText.text = OEDJAIAEONJ.JBPFKBMLMAK + "KB";
		mIcon.sprite = ResManager.GMBACJEEACH.MNCHKHJLMIC(OEDJAIAEONJ.HOFCDIINLMJ);
		MBABPGFBBAN(OEDJAIAEONJ.JNKDGFDHPIH);
		MDFDOPJPJCL = OEDJAIAEONJ.MDFDOPJPJCL;
		LFLICNOHBBB();
	}

	public void MBABPGFBBAN(int CCFNJIAIHMB)
	{
		int i;
		for (i = 0; i < CCFNJIAIHMB; i++)
		{
			mStarArray[i].color = mRedStarColor;
		}
		for (; i < mStarArray.Length; i++)
		{
			mStarArray[i].color = mGrayStarColor;
		}
	}
}

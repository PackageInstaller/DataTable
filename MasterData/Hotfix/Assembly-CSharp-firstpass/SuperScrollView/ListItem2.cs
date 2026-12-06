using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class ListItem2 : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class EAJFKMFPPDH
	{
		public int index;

		public ListItem2 _003C_003E4__this;

		internal void PDBCHIGAAGO(GameObject obj)
		{
			_003C_003E4__this.MICBNCKIDHD(index);
		}

		public EAJFKMFPPDH()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}
	}

	public Text mNameText;

	public Image mIcon;

	public Image[] mStarArray;

	public Text mDescText;

	public Text mDescText2;

	public Color32 mRedStarColor = new Color32(249, 227, 101, byte.MaxValue);

	public Color32 mGrayStarColor = new Color32(215, 215, 215, byte.MaxValue);

	public GameObject mContentRootObj;

	private int EMKCMBJDLPC = -1;

	public LoopListView2 mLoopListView;

	public void AGBIEHDPONB(MNBPLMIIKNL OEDJAIAEONJ, int FBLOLLOFEGM)
	{
		EMKCMBJDLPC = FBLOLLOFEGM;
		mNameText.text = OEDJAIAEONJ.IELMFHBLJPM;
		mDescText.text = OEDJAIAEONJ.JBPFKBMLMAK + "KB";
		mDescText2.text = OEDJAIAEONJ.LHKBGLLHPHO;
		mIcon.sprite = ResManager.GMBACJEEACH.MNCHKHJLMIC(OEDJAIAEONJ.HOFCDIINLMJ);
		MBABPGFBBAN(OEDJAIAEONJ.JNKDGFDHPIH);
	}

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

	public void LPGHBBNLIFA()
	{
		for (int i = 0; i < mStarArray.Length; i++)
		{
			EAJFKMFPPDH CS_0024_003C_003E8__locals4 = new EAJFKMFPPDH();
			CS_0024_003C_003E8__locals4._003C_003E4__this = this;
			CS_0024_003C_003E8__locals4.index = i;
			ClickEventListener.GMBACJEEACH(mStarArray[i].gameObject).OLLIFGMIINN((GameObject obj) =>
			{
				CS_0024_003C_003E8__locals4._003C_003E4__this.MICBNCKIDHD(CS_0024_003C_003E8__locals4.index);
			});
		}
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

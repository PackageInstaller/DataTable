using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class SpinDatePickerDemoScript : MonoBehaviour
{
	public LoopListView2 mLoopListViewMonth;

	public LoopListView2 mLoopListViewDay;

	public LoopListView2 mLoopListViewHour;

	public Button mBackButton;

	private static int[] FMBKJCFAFIH = new int[12]
	{
		31, 28, 31, 30, 31, 30, 31, 31, 30, 31,
		30, 31
	};

	private static string[] BIKJCJLCANC = new string[12]
	{
		"Jan.", "Feb.", "Mar.", "Apr.", "May.", "Jun.", "Jul.", "Aug.", "Sep.", "Oct.",
		"Nov.", "Dec."
	};

	private int LJKGNGBGPDL = 2;

	private int MPLJPDDKEJE = 2;

	private int DFMACAFEOGK = 2;

	public int GPBCPCIAHDF => LJKGNGBGPDL;

	public int OJOFBFEMDEH => MPLJPDDKEJE;

	public int GEDPANPDPCL => DFMACAFEOGK;

	private void KEMKJGFDHFA()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 123 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private LoopListViewItem2 NEBBACKMKIH(LoopListView2 DEDMDADKINL, int JFDBEBMJNEE)
	{
		LoopListViewItem2 loopListViewItem = DEDMDADKINL.PIJCOLNPJJD("ItemPrefab1");
		ListItem7 component = loopListViewItem.GetComponent<ListItem7>();
		if (!loopListViewItem.LNNPDIMKPEC)
		{
			loopListViewItem.LNNPDIMKPEC = true;
			component.LPGHBBNLIFA();
		}
		int num = 1;
		int num2 = 24;
		int num3 = 0;
		num3 = ((JFDBEBMJNEE < 0) ? (num2 + (JFDBEBMJNEE + 1) % num2 - 1) : (JFDBEBMJNEE % num2));
		num3 = (component.DNKINNAGKKE = num3 + num);
		component.mText.text = num3.ToString();
		return loopListViewItem;
	}

	private void Start()
	{
		mLoopListViewMonth.mOnSnapNearestChanged = BAGMFNMKHEO;
		mLoopListViewDay.mOnSnapNearestChanged = GEACBFPJFFB;
		mLoopListViewHour.mOnSnapNearestChanged = PPHBMIODOLI;
		mLoopListViewMonth.HBHOBOKBGFC(-1, JDKPPCHOLCN);
		mLoopListViewDay.HBHOBOKBGFC(-1, NNBDNEEHKIO);
		mLoopListViewHour.HBHOBOKBGFC(-1, NEBBACKMKIH);
		mLoopListViewMonth.mOnSnapItemFinished = BPDJLCPIPMI;
		mBackButton.onClick.AddListener(KEMKJGFDHFA);
	}

	private void LGOEAAEIGJD(LoopListView2 DEDMDADKINL, int DAPLHMPBLLP)
	{
		int num = DEDMDADKINL.OPDDMFMMOIB;
		for (int i = 0; i < num; i++)
		{
			ListItem7 component = DEDMDADKINL.NJONHKLJOJP(i).GetComponent<ListItem7>();
			if (i == DAPLHMPBLLP)
			{
				component.mText.color = Color.red;
			}
			else
			{
				component.mText.color = Color.black;
			}
		}
	}

	private void GEACBFPJFFB(LoopListView2 DEDMDADKINL, LoopListViewItem2 OIAPNLFMIFI)
	{
		int num = DEDMDADKINL.KNILEAONNCH(OIAPNLFMIFI);
		if (num >= 0)
		{
			ListItem7 component = OIAPNLFMIFI.GetComponent<ListItem7>();
			MPLJPDDKEJE = component.DNKINNAGKKE;
			LGOEAAEIGJD(DEDMDADKINL, num);
		}
	}

	private void PPHBMIODOLI(LoopListView2 DEDMDADKINL, LoopListViewItem2 OIAPNLFMIFI)
	{
		int num = DEDMDADKINL.KNILEAONNCH(OIAPNLFMIFI);
		if (num >= 0)
		{
			ListItem7 component = OIAPNLFMIFI.GetComponent<ListItem7>();
			DFMACAFEOGK = component.DNKINNAGKKE;
			LGOEAAEIGJD(DEDMDADKINL, num);
		}
	}

	private void BPDJLCPIPMI(LoopListView2 DEDMDADKINL, LoopListViewItem2 OIAPNLFMIFI)
	{
		int cFGNBJFIDMI = mLoopListViewDay.NJONHKLJOJP(0).GetComponent<ListItem7>().DNKINNAGKKE - 1;
		mLoopListViewDay.KPDCMHCONBF(cFGNBJFIDMI);
	}

	private LoopListViewItem2 JDKPPCHOLCN(LoopListView2 DEDMDADKINL, int JFDBEBMJNEE)
	{
		LoopListViewItem2 loopListViewItem = DEDMDADKINL.PIJCOLNPJJD("ItemPrefab1");
		ListItem7 component = loopListViewItem.GetComponent<ListItem7>();
		if (!loopListViewItem.LNNPDIMKPEC)
		{
			loopListViewItem.LNNPDIMKPEC = true;
			component.LPGHBBNLIFA();
		}
		int num = 1;
		int num2 = 12;
		int num3 = 0;
		num3 = ((JFDBEBMJNEE < 0) ? (num2 + (JFDBEBMJNEE + 1) % num2 - 1) : (JFDBEBMJNEE % num2));
		num3 = (component.DNKINNAGKKE = num3 + num);
		component.mText.text = BIKJCJLCANC[num3 - 1];
		return loopListViewItem;
	}

	private LoopListViewItem2 NNBDNEEHKIO(LoopListView2 DEDMDADKINL, int JFDBEBMJNEE)
	{
		LoopListViewItem2 loopListViewItem = DEDMDADKINL.PIJCOLNPJJD("ItemPrefab1");
		ListItem7 component = loopListViewItem.GetComponent<ListItem7>();
		if (!loopListViewItem.LNNPDIMKPEC)
		{
			loopListViewItem.LNNPDIMKPEC = true;
			component.LPGHBBNLIFA();
		}
		int num = 1;
		int num2 = FMBKJCFAFIH[LJKGNGBGPDL - 1];
		int num3 = 0;
		num3 = ((JFDBEBMJNEE < 0) ? (num2 + (JFDBEBMJNEE + 1) % num2 - 1) : (JFDBEBMJNEE % num2));
		num3 = (component.DNKINNAGKKE = num3 + num);
		component.mText.text = num3.ToString();
		return loopListViewItem;
	}

	private void BAGMFNMKHEO(LoopListView2 DEDMDADKINL, LoopListViewItem2 OIAPNLFMIFI)
	{
		int num = DEDMDADKINL.KNILEAONNCH(OIAPNLFMIFI);
		if (num >= 0)
		{
			ListItem7 component = OIAPNLFMIFI.GetComponent<ListItem7>();
			LJKGNGBGPDL = component.DNKINNAGKKE;
			LGOEAAEIGJD(DEDMDADKINL, num);
		}
	}
}

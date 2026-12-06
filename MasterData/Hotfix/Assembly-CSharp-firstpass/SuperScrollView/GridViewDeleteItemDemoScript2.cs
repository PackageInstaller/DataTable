using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class GridViewDeleteItemDemoScript2 : MonoBehaviour
{
	public LoopGridView mLoopGridView;

	public Button mSelectAllButton;

	public Button mCancelAllButton;

	public Button mDeleteButton;

	public Button mBackButton;

	private void KCLAEBBFKLB()
	{
		if (DataSourceMgr.GMBACJEEACH.MCJEMHDEFLI())
		{
			mLoopGridView.FHFAPLPACHG(DataSourceMgr.GMBACJEEACH.HKCELMFCHDO, HAGCBPBCANE: false);
			mLoopGridView.KLIHPBHEEFL();
		}
	}

	private void IKEPOMPANBB()
	{
		DataSourceMgr.GMBACJEEACH.PLEDCHMGICN();
		mLoopGridView.KLIHPBHEEFL();
	}

	private void JLPIOEHBOBE()
	{
		DataSourceMgr.GMBACJEEACH.FCKMNGJCEGC();
		mLoopGridView.KLIHPBHEEFL();
	}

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

	private LoopGridViewItem NFDEBNOFKEH(LoopGridView CMPPNDPBHJB, int FBLOLLOFEGM, int MBGNAOPMGKG, int EDKFLBJHOEB)
	{
		MNBPLMIIKNL mNBPLMIIKNL = DataSourceMgr.GMBACJEEACH.BIDHDBHGKKG(FBLOLLOFEGM);
		if (mNBPLMIIKNL == null)
		{
			return null;
		}
		LoopGridViewItem loopGridViewItem = CMPPNDPBHJB.PIJCOLNPJJD("ItemPrefab0");
		ListItem19 component = loopGridViewItem.GetComponent<ListItem19>();
		if (!loopGridViewItem.LNNPDIMKPEC)
		{
			loopGridViewItem.LNNPDIMKPEC = true;
			component.LPGHBBNLIFA();
		}
		component.AGBIEHDPONB(mNBPLMIIKNL, FBLOLLOFEGM, MBGNAOPMGKG, EDKFLBJHOEB);
		return loopGridViewItem;
	}

	private void Start()
	{
		mLoopGridView.HFJOMIHNIOI(DataSourceMgr.GMBACJEEACH.HKCELMFCHDO, NFDEBNOFKEH);
		mBackButton.onClick.AddListener(KEMKJGFDHFA);
		mSelectAllButton.onClick.AddListener(JLPIOEHBOBE);
		mCancelAllButton.onClick.AddListener(IKEPOMPANBB);
		mDeleteButton.onClick.AddListener(KCLAEBBFKLB);
	}
}

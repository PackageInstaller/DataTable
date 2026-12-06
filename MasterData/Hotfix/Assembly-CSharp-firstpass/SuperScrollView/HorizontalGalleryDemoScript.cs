using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class HorizontalGalleryDemoScript : MonoBehaviour
{
	public LoopListView2 mLoopListView;

	private Button OODDCKHDNDP;

	private Button DGOOCEAAMCP;

	private Button BFMHDFNLGEN;

	private InputField LHDPDKMEHLK;

	private InputField KGDPKHMHALM;

	private InputField KJGOFKLHHBN;

	private Button LOACCADJNCH;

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

	private void LateUpdate()
	{
		mLoopListView.HCNHOGMNKDM();
		int num = mLoopListView.OPDDMFMMOIB;
		for (int i = 0; i < num; i++)
		{
			LoopListViewItem2 loopListViewItem = mLoopListView.NJONHKLJOJP(i);
			ListItem5 component = loopListViewItem.GetComponent<ListItem5>();
			float value = 1f - Mathf.Abs(loopListViewItem.NECFPCPBBNN) / 700f;
			value = Mathf.Clamp(value, 0.4f, 1f);
			component.mContentRootObj.GetComponent<CanvasGroup>().alpha = value;
			component.mContentRootObj.transform.localScale = new Vector3(value, value, 1f);
		}
	}

	private void IMLFHMBNBOJ()
	{
		if (mLoopListView.OKNMDDOCCPI < 0)
		{
			return;
		}
		int result = 0;
		if (int.TryParse(KGDPKHMHALM.text, out result))
		{
			result = mLoopListView.OKNMDDOCCPI + result;
			if (result >= 0 && result <= DataSourceMgr.GMBACJEEACH.HKCELMFCHDO)
			{
				mLoopListView.FHFAPLPACHG(result, HAGCBPBCANE: false);
			}
		}
	}

	private void BJFJAANHKHG()
	{
		int result = 0;
		if (int.TryParse(KJGOFKLHHBN.text, out result) && result >= 0 && result <= DataSourceMgr.GMBACJEEACH.HKCELMFCHDO)
		{
			mLoopListView.FHFAPLPACHG(result, HAGCBPBCANE: false);
		}
	}

	private void NBFPIDJHHGA()
	{
		int result = 0;
		if (int.TryParse(LHDPDKMEHLK.text, out result))
		{
			result -= 2;
			if (result < 0)
			{
				result = 0;
			}
			mLoopListView.NEAGEGMOMMB(result, 0f);
			mLoopListView.JMGKEPAKEFK();
		}
	}

	private void Start()
	{
		mLoopListView.HBHOBOKBGFC(DataSourceMgr.GMBACJEEACH.HKCELMFCHDO, EHDIKOPBBJD);
		BFMHDFNLGEN = GameObject.Find("ButtonPanel/buttonGroup1/SetCountButton").GetComponent<Button>();
		OODDCKHDNDP = GameObject.Find("ButtonPanel/buttonGroup2/ScrollToButton").GetComponent<Button>();
		DGOOCEAAMCP = GameObject.Find("ButtonPanel/buttonGroup3/AddItemButton").GetComponent<Button>();
		KJGOFKLHHBN = GameObject.Find("ButtonPanel/buttonGroup1/SetCountInputField").GetComponent<InputField>();
		LHDPDKMEHLK = GameObject.Find("ButtonPanel/buttonGroup2/ScrollToInputField").GetComponent<InputField>();
		KGDPKHMHALM = GameObject.Find("ButtonPanel/buttonGroup3/AddItemInputField").GetComponent<InputField>();
		OODDCKHDNDP.onClick.AddListener(NBFPIDJHHGA);
		DGOOCEAAMCP.onClick.AddListener(IMLFHMBNBOJ);
		BFMHDFNLGEN.onClick.AddListener(BJFJAANHKHG);
		LOACCADJNCH = GameObject.Find("ButtonPanel/BackButton").GetComponent<Button>();
		LOACCADJNCH.onClick.AddListener(KEMKJGFDHFA);
	}

	private unsafe LoopListViewItem2 EHDIKOPBBJD(LoopListView2 DEDMDADKINL, int JFDBEBMJNEE)
	{
		//IL_0003: Invalid comparison between Unknown and Obj
		//IL_003e: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between I4 and F8
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected I4, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013->IL0013: Incompatible stack heights: 1 vs 0
		//IL_0023->IL0049: Incompatible stack heights: 0 vs 1
		//IL_0026->IL0026: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			goto IL_0026;
		}
		if ((object)/*Error near IL_0008: Stack underflow*/ == DEDMDADKINL)
		{
			/*Error: Invalid branch target*/;
		}
		ushort num;
		if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
		{
			if (/*Error near IL_000e: Stack underflow*/ < /*Error near IL_000c: Stack underflow*// (/*Error near IL_000b: Stack underflow*/ % /*Error near IL_000b: Stack underflow*/))
			{
				_ = /*Error near IL_0042: Stack underflow*/% /*Error near IL_0040: Stack underflow*/;
				/*Error near IL_0042: Unknown opcode: 0xF6*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
			{
				if (/*Error near IL_0012: Stack underflow*/ >= /*Error near IL_0012: Stack underflow*/)
				{
					if ((int)/*Error near IL_003c: Stack underflow*/ < /*Error near IL_0039: Stack underflow*/% /*Error near IL_0039: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_003e: Stack underflow*/ >= /*Error near IL_003e: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0043: Stack underflow*/ < /*Error near IL_0043: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0045: Stack underflow*/ > /*Error near IL_0045: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0047: Stack underflow*/ >= /*Error near IL_0047: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					num = (ushort)(/*Error near IL_0048: Stack underflow*/ / /*Error near IL_0048: Stack underflow*/);
					goto IL_0049;
				}
				_ = 4;
			}
			if ((int)/*Error near IL_0019: Stack underflow*/ >= 5)
			{
				/*Error: Invalid branch target*/;
			}
			*(int*)(nint)/*Error near IL_001b: Stack underflow*/ = /*Error near IL_001a: Stack underflow*/% /*Error near IL_001a: Stack underflow*/;
			if (/*Error near IL_001d: Stack underflow*/ < /*Error near IL_001d: Stack underflow*/)
			{
				if (/*Error near IL_0050: Stack underflow*/ <= /*Error near IL_0050: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0050: Unknown opcode: 0xEC*/;
			}
			if (/*Error near IL_001f: Stack underflow*/ > /*Error near IL_001f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0021: Stack underflow*/ <= /*Error near IL_0021: Stack underflow*/)
			{
				if (/*Error near IL_0041: Stack underflow*/ < /*Error near IL_0041: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0042: Stack underflow*/% /*Error near IL_0042: Stack underflow*/;
				/*Error near IL_0042: Unknown opcode: 0xF6*/;
			}
			if (/*Error near IL_0023: Stack underflow*/ == /*Error near IL_0023: Stack underflow*/)
			{
				_ = *(byte*)49;
				goto IL_0026;
			}
		}
		else
		{
			if ((int)/*Error near IL_0043: Stack underflow*/ < 2)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0045: Stack underflow*/ > /*Error near IL_0045: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0047: Stack underflow*/ >= /*Error near IL_0047: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			num = (ushort)(/*Error near IL_0048: Stack underflow*/ / /*Error near IL_0048: Stack underflow*/);
		}
		goto IL_0049;
		IL_0026:
		checked
		{
			_ = (nint)/*Error near IL_0027: Stack underflow*/;
			/*Error near IL_0027: Invalid branch target*/;
		}
		IL_0049:
		if ((double)(int)num < 2.249576788435247E-116)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0056: Stack underflow*/ >= /*Error near IL_0056: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}

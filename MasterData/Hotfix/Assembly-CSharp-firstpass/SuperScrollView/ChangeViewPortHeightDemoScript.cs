using System;
using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class ChangeViewPortHeightDemoScript : MonoBehaviour
{
	public LoopListView2 mLoopListView;

	private Button OODDCKHDNDP;

	private InputField LHDPDKMEHLK;

	private Button LOACCADJNCH;

	private Button NLFNHNDPHME;

	public DragChangSizeScript mDragChangSizeScript;

	private void PIAKABEBAGB()
	{
		ChatMsgDataSourceMgr.GMBACJEEACH.GFKDKFMKPIA();
		mLoopListView.FHFAPLPACHG(ChatMsgDataSourceMgr.GMBACJEEACH.HKCELMFCHDO, HAGCBPBCANE: false);
		mLoopListView.NEAGEGMOMMB(ChatMsgDataSourceMgr.GMBACJEEACH.HKCELMFCHDO - 1, 0f);
	}

	private void NBFPIDJHHGA()
	{
		int result = 0;
		if (int.TryParse(LHDPDKMEHLK.text, out result) && result >= 0)
		{
			mLoopListView.NEAGEGMOMMB(result, 0f);
		}
	}

	private unsafe LoopListViewItem2 EHDIKOPBBJD(LoopListView2 DEDMDADKINL, int JFDBEBMJNEE)
	{
		//IL_0044: Invalid comparison between Unknown and I
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*OpCode not supported: DebugBreak*/;
			if ((int)/*Error near IL_0008: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
				{
					_ = (uint)(/*Error near IL_000b: Stack underflow*/ & /*Error near IL_000b: Stack underflow*/);
					_ = -8642375652151837134L;
					_ = 1597388342;
					/*Error near IL_001a: Unknown opcode: 0xF3*/;
				}
				/*Error near IL_003a: stloc 56 (out-of-bounds)*/;
				if (/*Error near IL_003e: Stack underflow*/ < /*Error near IL_003e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0042: Stack underflow*/ > /*Error near IL_003e: ldarga 76 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
			}
			*(_003F*)(nint)/*Error near IL_0043: Stack underflow*/ = /*Error near IL_0043: Stack underflow*/;
			if ((nint)/*Error near IL_0049: Stack underflow*/ == (nint)(*(IntPtr*)(nint)/*Error near IL_0044: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_004a: Stack underflow*/% /*Error near IL_004a: Stack underflow*/;
			/*Error near IL_004a: Unknown opcode: 0xB1*/;
		}
		/*Error near IL_0030: Invalid metadata token for ldtoken instruction.*/;
	}

	private void PHPNBHCKDIM()
	{
		mLoopListView.LEGFODDCFFP(HAGCBPBCANE: false);
	}

	private void Start()
	{
		mLoopListView.HBHOBOKBGFC(ChatMsgDataSourceMgr.GMBACJEEACH.HKCELMFCHDO, EHDIKOPBBJD);
		OODDCKHDNDP = GameObject.Find("ButtonPanel/buttonGroup2/ScrollToButton").GetComponent<Button>();
		LHDPDKMEHLK = GameObject.Find("ButtonPanel/buttonGroup2/ScrollToInputField").GetComponent<InputField>();
		OODDCKHDNDP.onClick.AddListener(NBFPIDJHHGA);
		LOACCADJNCH = GameObject.Find("ButtonPanel/BackButton").GetComponent<Button>();
		LOACCADJNCH.onClick.AddListener(KEMKJGFDHFA);
		NLFNHNDPHME = GameObject.Find("ButtonPanel/buttonGroup1/AppendButton").GetComponent<Button>();
		NLFNHNDPHME.onClick.AddListener(PIAKABEBAGB);
		mDragChangSizeScript.mOnDragEndAction = PHPNBHCKDIM;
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
}

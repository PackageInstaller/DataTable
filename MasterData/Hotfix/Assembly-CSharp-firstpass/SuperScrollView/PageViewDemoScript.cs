using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class PageViewDemoScript : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class JLFPBLFICKI
	{
		public int index;

		public PageViewDemoScript _003C_003E4__this;

		internal void CCLIBECDDGC(GameObject obj)
		{
			_003C_003E4__this.AHBOOEEMNIN(index);
		}

		public JLFPBLFICKI()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}
	}

	public LoopListView2 mLoopListView;

	private Button LOACCADJNCH;

	private int JBIHBIAANFH = 5;

	public Transform mDotsRootObj;

	private List<HBFNCPBMMPA> DJEEOAFFBKF = new List<HBFNCPBMMPA>();

	private void BONEDDNPILJ()
	{
	}

	private void AHBOOEEMNIN(int JFDBEBMJNEE)
	{
		int num = mLoopListView.FANOIANOPHH;
		if (num >= 0 && num < JBIHBIAANFH && JFDBEBMJNEE != num)
		{
			mLoopListView.EAAJOEAMNAK(JFDBEBMJNEE);
		}
	}

	private void DIHJNMIPNJM()
	{
		float x = mLoopListView.JCDPLPCPPDA.velocity.x;
		int num = mLoopListView.FANOIANOPHH;
		LoopListViewItem2 loopListViewItem = mLoopListView.HLGHJGFADJB(num);
		if (loopListViewItem == null)
		{
			mLoopListView.EDPABJKNDMA();
			return;
		}
		if (Mathf.Abs(x) < 50f)
		{
			mLoopListView.EAAJOEAMNAK(num);
			return;
		}
		Vector3 vector = mLoopListView.HKHKMNFAEMB(loopListViewItem, OCGHMIKPMEO.LeftTop);
		if (vector.x > 0f)
		{
			if (x > 0f)
			{
				mLoopListView.EAAJOEAMNAK(num - 1);
			}
			else
			{
				mLoopListView.EAAJOEAMNAK(num);
			}
		}
		else if (vector.x < 0f)
		{
			if (x > 0f)
			{
				mLoopListView.EAAJOEAMNAK(num);
			}
			else
			{
				mLoopListView.EAAJOEAMNAK(num + 1);
			}
		}
		else if (x > 0f)
		{
			mLoopListView.EAAJOEAMNAK(num - 1);
		}
		else
		{
			mLoopListView.EAAJOEAMNAK(num + 1);
		}
	}

	private void JOMGHBLKKJC()
	{
		int childCount = mDotsRootObj.childCount;
		for (int i = 0; i < childCount; i++)
		{
			JLFPBLFICKI CS_0024_003C_003E8__locals4 = new JLFPBLFICKI();
			CS_0024_003C_003E8__locals4._003C_003E4__this = this;
			Transform child = mDotsRootObj.GetChild(i);
			HBFNCPBMMPA hBFNCPBMMPA = new HBFNCPBMMPA();
			hBFNCPBMMPA.GLIJAOHGDGF = child.gameObject;
			hBFNCPBMMPA.POIFCLEHOIJ = child.Find("dotSmall").gameObject;
			hBFNCPBMMPA.PLHCINJMMAK = child.Find("dotBig").gameObject;
			ClickEventListener clickEventListener = ClickEventListener.GMBACJEEACH(hBFNCPBMMPA.GLIJAOHGDGF);
			CS_0024_003C_003E8__locals4.index = i;
			clickEventListener.OLLIFGMIINN((GameObject obj) =>
			{
				CS_0024_003C_003E8__locals4._003C_003E4__this.AHBOOEEMNIN(CS_0024_003C_003E8__locals4.index);
			});
			DJEEOAFFBKF.Add(hBFNCPBMMPA);
		}
	}

	private void EMONHKFNJKE()
	{
		int num = mLoopListView.FANOIANOPHH;
		if (num < 0 || num >= JBIHBIAANFH)
		{
			return;
		}
		int count = DJEEOAFFBKF.Count;
		if (num >= count)
		{
			return;
		}
		for (int i = 0; i < count; i++)
		{
			HBFNCPBMMPA hBFNCPBMMPA = DJEEOAFFBKF.get_Item(i);
			if (i != num)
			{
				hBFNCPBMMPA.POIFCLEHOIJ.SetActive(value: true);
				hBFNCPBMMPA.PLHCINJMMAK.SetActive(value: false);
			}
			else
			{
				hBFNCPBMMPA.POIFCLEHOIJ.SetActive(value: false);
				hBFNCPBMMPA.PLHCINJMMAK.SetActive(value: true);
			}
		}
	}

	private void JHHKBEGIHCL()
	{
	}

	private void HLDLAPMDKOL(LoopListView2 DEDMDADKINL, LoopListViewItem2 OIAPNLFMIFI)
	{
		EMONHKFNJKE();
	}

	private void Start()
	{
		JOMGHBLKKJC();
		KPEEOAMJDGM kPEEOAMJDGM = KPEEOAMJDGM.DCNEKOHECHI();
		kPEEOAMJDGM.IENEAMEGAEO = 99999f;
		mLoopListView.mOnBeginDragAction = BONEDDNPILJ;
		mLoopListView.mOnDragingAction = JHHKBEGIHCL;
		mLoopListView.mOnEndDragAction = DIHJNMIPNJM;
		mLoopListView.mOnSnapNearestChanged = HLDLAPMDKOL;
		mLoopListView.HBHOBOKBGFC(JBIHBIAANFH, EHDIKOPBBJD, kPEEOAMJDGM);
		LOACCADJNCH = GameObject.Find("ButtonPanel/BackButton").GetComponent<Button>();
		LOACCADJNCH.onClick.AddListener(KEMKJGFDHFA);
	}

	private LoopListViewItem2 EHDIKOPBBJD(LoopListView2 DEDMDADKINL, int NPIKBOHEJED)
	{
		if (NPIKBOHEJED < 0 || NPIKBOHEJED >= JBIHBIAANFH)
		{
			return null;
		}
		LoopListViewItem2 loopListViewItem = DEDMDADKINL.PIJCOLNPJJD("ItemPrefab1");
		ListItem14 component = loopListViewItem.GetComponent<ListItem14>();
		if (!loopListViewItem.LNNPDIMKPEC)
		{
			loopListViewItem.LNNPDIMKPEC = true;
			component.LPGHBBNLIFA();
		}
		List<OHAFDKKEBNK> mElemItemList = component.mElemItemList;
		int count = mElemItemList.Count;
		int num = NPIKBOHEJED * count;
		int i;
		for (i = 0; i < count; i++)
		{
			MNBPLMIIKNL mNBPLMIIKNL = DataSourceMgr.GMBACJEEACH.BIDHDBHGKKG(num + i);
			if (mNBPLMIIKNL == null)
			{
				break;
			}
			OHAFDKKEBNK oHAFDKKEBNK = mElemItemList.get_Item(i);
			oHAFDKKEBNK.ACJNKCJIGAD.SetActive(value: true);
			oHAFDKKEBNK.HOFCDIINLMJ.sprite = ResManager.GMBACJEEACH.MNCHKHJLMIC(mNBPLMIIKNL.HOFCDIINLMJ);
			oHAFDKKEBNK.IELMFHBLJPM.text = mNBPLMIIKNL.IELMFHBLJPM;
		}
		if (i < count)
		{
			for (; i < count; i++)
			{
				mElemItemList.get_Item(i).ACJNKCJIGAD.SetActive(value: false);
			}
		}
		return loopListViewItem;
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

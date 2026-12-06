using System.Collections.Generic;

public class ComScreenItemV2RepositoryDecompose : ComScreenItemV2
{
	public List<CELIGHEOLLK> _sortList = new List<CELIGHEOLLK>();

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (CELIGHEOLLK sort in _sortList)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(sort.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(sort.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == sort.BJHIGAPDGBP);
		}
	}

	public override void AKHPANHMLIF()
	{
		if (_sortList.Count > 0)
		{
			SortId = _sortList.get_Item(0).BJHIGAPDGBP;
			OIBPFMIJDFM(_sortList.get_Item(0));
		}
	}

	public override object FNOOFEDENDP()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF5*/;
	}

	public override void MPCNKJNKGOL()
	{
		IsDown = false;
		mBtn_TypeScreen.gameObject.SetActive(value: false);
		OCILDFPDHKJ.gameObject.SetActive(value: false);
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		LGCNDICBEGJ();
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		_sortList = (List<CELIGHEOLLK>)LCHDHKPOFMB;
		SortId = _sortList.get_Item(0).BJHIGAPDGBP;
		AKHPANHMLIF();
	}
}

using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ICLPCMFJFGL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<JIAEJPGPFDG> LEEPEHJECJC = new List<JIAEJPGPFDG>();

	private int AGABAINNCEO;

	private JIAEJPGPFDG JPDMCIPNIJO;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MKKIEBOAPAL;

	private SuperGridScrollerController IGBLNABFKPG;

	private Text MDPHBEDHNFI;

	private Text AEAEMNGPIFA;

	private Button GIEGAEPNHJM;

	private Button DBDKADPPKNK;

	private Animator KNLOEPNJDIK;

	private RectTransform ABDALNLHEPI;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void FLNDIBPJFCE(GameObject PJIBLJBPEAO)
	{
		AGABAINNCEO--;
		if (AGABAINNCEO < 0)
		{
			AGABAINNCEO = 0;
		}
		IPPHGLHMOEI();
		KNLOEPNJDIK.SetTrigger("InfoSwitch");
	}

	private void GKLOCCJHCMN(LoopGridViewItem BPNAMLNEDMJ)
	{
		BPNAMLNEDMJ.DMLAAAJAFLL = new ENIEEKGMMFI(BPNAMLNEDMJ.HEBBAPGFALO);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = FBPAOGFHBPE;
		MHCKECCEIAH.DCCGIKDBLPO(MKKIEBOAPAL).onClick = FBPAOGFHBPE;
		MHCKECCEIAH.DCCGIKDBLPO(GIEGAEPNHJM).onClick = FLNDIBPJFCE;
		MHCKECCEIAH.DCCGIKDBLPO(DBDKADPPKNK).onClick = IABCGFENFOM;
		IGBLNABFKPG.FNDPOPNPFMI = GKLOCCJHCMN;
		IGBLNABFKPG.PLPAJEHLGFB = LONFKADMIAH;
		LEEPEHJECJC = Singleton<BKEHAFOPMIA>.Instance.KJINHJOKLBH();
		AGABAINNCEO = LEEPEHJECJC.Count - 1;
		IPPHGLHMOEI();
	}

	private void IABCGFENFOM(GameObject PJIBLJBPEAO)
	{
		AGABAINNCEO++;
		if (AGABAINNCEO > LEEPEHJECJC.Count - 1)
		{
			AGABAINNCEO = LEEPEHJECJC.Count - 1;
		}
		IPPHGLHMOEI();
		KNLOEPNJDIK.SetTrigger("InfoSwitch");
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem BPNAMLNEDMJ)
	{
		(BPNAMLNEDMJ.DMLAAAJAFLL as ENIEEKGMMFI).PKBKGFGNFBL(JFDBEBMJNEE, JPDMCIPNIJO.JCMBEAOJKLB.get_Item(JFDBEBMJNEE));
	}

	public ICLPCMFJFGL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void FBPAOGFHBPE(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void IPPHGLHMOEI()
	{
		JPDMCIPNIJO = LEEPEHJECJC.get_Item(AGABAINNCEO);
		ABDALNLHEPI.KJKHOEOBEPE(JPDMCIPNIJO.JCMBEAOJKLB.Count <= 0);
		IGBLNABFKPG.KJKHOEOBEPE(JPDMCIPNIJO.JCMBEAOJKLB.Count > 0);
		if (JPDMCIPNIJO.JCMBEAOJKLB.Count > 0)
		{
			IGBLNABFKPG.NDHGHLJMJKB = JPDMCIPNIJO.JCMBEAOJKLB.Count;
			IGBLNABFKPG.OOBMAFNFHCM();
		}
		MDPHBEDHNFI.KJKHOEOBEPE(AGABAINNCEO == LEEPEHJECJC.Count - 1);
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(JPDMCIPNIJO.OLFFCCHBKAN);
		string arg = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(805064), dateTime.Month, dateTime.Day, dateTime.Hour.ToString("D2"), dateTime.Minute.ToString("D2"));
		DateTime dateTime2 = DKPKAKAEJLO.ODOGCFLNIEM(JPDMCIPNIJO.OLHCEDOOEKK);
		string arg2 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(805064), dateTime2.Month, dateTime2.Day, dateTime2.Hour.ToString("D2"), dateTime2.Minute.ToString("D2"));
		AEAEMNGPIFA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(805038), arg, arg2);
		GIEGAEPNHJM.transform.parent.KJKHOEOBEPE(AGABAINNCEO > 0);
		DBDKADPPKNK.transform.parent.KJKHOEOBEPE(AGABAINNCEO < LEEPEHJECJC.Count - 1);
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MKKIEBOAPAL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close1");
		IGBLNABFKPG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_List");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		GIEGAEPNHJM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLastWeek");
		DBDKADPPKNK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnNextWeek");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
	}
}

using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using XLua.LuaUiBind;

public class DBAPLLEPFNG : OHHIHILEOGG
{
	private class BPFFBNKLAFF
	{
		public ScrollListChild HELHNKHPJAG;

		public BPFFBNKLAFF(GameObject LLJMDMEOLKJ)
		{
			LuaBindingNew componentInChildren = LLJMDMEOLKJ.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			HELHNKHPJAG = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTabList");
		}
	}

	private Dictionary<int, IIALBDAFNCJ> AMMDCDGFOJP = new Dictionary<int, IIALBDAFNCJ>();

	private int MPCJCJHCFDP = -1;

	private uint PIKKLLGDAFK;

	private DIHPDNLGMIN.GNJLHHLJNPO CKNFLAKJNKG;

	private Action<uint, bool, DIHPDNLGMIN.GNJLHHLJNPO> DALNIJFAHFB;

	private BPFFBNKLAFF BBMNEBPFMPL;

	private IIALBDAFNCJ FAOKAHAEIDL()
	{
		if (0 > MPCJCJHCFDP || MPCJCJHCFDP >= AMMDCDGFOJP.Count)
		{
			return null;
		}
		return AMMDCDGFOJP.get_Item(MPCJCJHCFDP);
	}

	private void BLJFJJDBHPC(int NOJFJBHLKJJ, int MKPGMJGANEG)
	{
		IIALBDAFNCJ iIALBDAFNCJ = FAOKAHAEIDL();
		if (iIALBDAFNCJ == null)
		{
			LoggerHelper.Error("当前没有选中的Tab!");
		}
		else if (DALNIJFAHFB != null)
		{
			DALNIJFAHFB(iIALBDAFNCJ.PPOOJPHMDAB().IHCHOJFOAAJ, iIALBDAFNCJ.CPFDFBDLDFF(), CKNFLAKJNKG);
		}
	}

	public CPCBPKGPFOG OGGBAAEFBLP()
	{
		return FAOKAHAEIDL()?.PPOOJPHMDAB();
	}

	private void JANJCJEIHJC(int OFIODIIEEBC)
	{
		if (MPCJCJHCFDP == OFIODIIEEBC || OFIODIIEEBC < 0 || OFIODIIEEBC >= AMMDCDGFOJP.Count)
		{
			return;
		}
		IIALBDAFNCJ iIALBDAFNCJ = AMMDCDGFOJP.get_Item(OFIODIIEEBC);
		if (iIALBDAFNCJ == null || !Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE((int)iIALBDAFNCJ.EPONAAMJCHJ()))
		{
			if (0 <= MPCJCJHCFDP && MPCJCJHCFDP < AMMDCDGFOJP.Count)
			{
				AMMDCDGFOJP.get_Item(MPCJCJHCFDP).IGHBHNGFACP();
			}
			int mPCJCJHCFDP = MPCJCJHCFDP;
			MPCJCJHCFDP = OFIODIIEEBC;
			iIALBDAFNCJ?.MLOGMAKDOEA();
			Singleton<MessageSystemEx>.Instance.SendMessage(1430u, AMMDCDGFOJP.get_Item(MPCJCJHCFDP).PPOOJPHMDAB().IHCHOJFOAAJ);
			BLJFJJDBHPC(mPCJCJHCFDP, MPCJCJHCFDP);
		}
	}

	public void EFJCHNAHFOB(uint OKHENJMGFOB)
	{
		int num = PJIFLDGDCCN(OKHENJMGFOB);
		foreach (KeyValuePair<int, IIALBDAFNCJ> item in AMMDCDGFOJP)
		{
			item.Value.NGFHOCBBLPB(item.Key == num);
		}
		JANJCJEIHJC(num);
	}

	private int PJIFLDGDCCN(uint IEIBFCDKJDK)
	{
		if (IEIBFCDKJDK == 0)
		{
			if (MPCJCJHCFDP <= 0)
			{
				return 0;
			}
			return MPCJCJHCFDP;
		}
		for (int i = 0; i < AMMDCDGFOJP.Count; i++)
		{
			if (AMMDCDGFOJP.get_Item(i).PPOOJPHMDAB().IHCHOJFOAAJ == IEIBFCDKJDK)
			{
				return i;
			}
		}
		LoggerHelper.Error("当前没有找到Target tab index!");
		return 0;
	}

	public uint LOEBNMMOAFE()
	{
		return OGGBAAEFBLP().IHCHOJFOAAJ;
	}

	public DBAPLLEPFNG(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		BBMNEBPFMPL = new BPFFBNKLAFF(IIHMKDNGOAA.gameObject);
	}

	private int MAICNEBNBGA()
	{
		for (int i = 0; i < AMMDCDGFOJP.Count; i++)
		{
			if (AMMDCDGFOJP.get_Item(i).CPFDFBDLDFF() && AMMDCDGFOJP.get_Item(i).IGEOKNILOCF())
			{
				return i;
			}
		}
		return 0;
	}

	public override void GCOIBHGFMOC()
	{
		PIKKLLGDAFK = 0u;
		MPCJCJHCFDP = 0;
		DALNIJFAHFB = null;
		AMMDCDGFOJP = null;
	}

	public void PKBKGFGNFBL(uint PIKKLLGDAFK, uint OKHENJMGFOB, DIHPDNLGMIN.GNJLHHLJNPO CKNFLAKJNKG)
	{
		this.PIKKLLGDAFK = PIKKLLGDAFK;
		HNEMGGOKKKJ();
		this.CKNFLAKJNKG = CKNFLAKJNKG;
		int oFIODIIEEBC = PJIFLDGDCCN(OKHENJMGFOB);
		JANJCJEIHJC(oFIODIIEEBC);
	}

	private void HNEMGGOKKKJ()
	{
		MFPBCEEADJK dataById = LKPKEOCIFAI.JJLJKOKFEAD.GetDataById(PIKKLLGDAFK);
		if (dataById == null)
		{
			return;
		}
		HNPDKPBBNJF.CJJKNLKELKA(dataById.LGMKIGJKIKE);
		for (int i = 0; i < dataById.LGMKIGJKIKE.Count; i++)
		{
			int key = i;
			if (!AMMDCDGFOJP.ContainsKey(i))
			{
				RectTransform iIHMKDNGOAA = BBMNEBPFMPL.HELHNKHPJAG.AGKMMNILDEP();
				AMMDCDGFOJP.Add(key, new IIALBDAFNCJ(iIHMKDNGOAA));
			}
			IIALBDAFNCJ iIALBDAFNCJ = AMMDCDGFOJP.get_Item(key);
			iIALBDAFNCJ.PKBKGFGNFBL(dataById.LGMKIGJKIKE[i], i, JANJCJEIHJC);
			if (i == dataById.FBCOBKDKNDG.Count - 1)
			{
				iIALBDAFNCJ.GEDICHJCIBN(KGLHBNLBMMA: false);
			}
		}
		uint num = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(Singleton<AccountNetCmdHandler>.Instance.LCIGCPDIAJL());
		if (num == 0)
		{
			return;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.NHGMELIBPCD.GetDataById(num)?.BJHIGAPDGBP;
		if (repeatedField == null || !HOMJKCMHFCE.LCKCNCHCODK(repeatedField[0], HOMJKCMHFCE.AMIMOHLAOML.SuitGun))
		{
			return;
		}
		FKIMCGPHGID dataById2 = LKPKEOCIFAI.EMFJMALGIBD.GetDataById(repeatedField[0]);
		int num2 = PJIFLDGDCCN(dataById2.KKGANCLOMCD);
		foreach (KeyValuePair<int, IIALBDAFNCJ> item in AMMDCDGFOJP)
		{
			item.Value.NGFHOCBBLPB(item.Key == num2);
		}
	}

	public void HCAPIMBODIG(Action<uint, bool, DIHPDNLGMIN.GNJLHHLJNPO> JJKNCOLEFOO)
	{
		DALNIJFAHFB = JJKNCOLEFOO;
	}

	public void CIODAKDLDBJ()
	{
		foreach (KeyValuePair<int, IIALBDAFNCJ> item in AMMDCDGFOJP)
		{
			item.Value.NGFHOCBBLPB(KGLHBNLBMMA: false);
		}
	}

	public new void OOBMAFNFHCM()
	{
		bool flag = AMMDCDGFOJP.Count > 1;
		if (flag)
		{
			foreach (IIALBDAFNCJ value in AMMDCDGFOJP.Values)
			{
				value.OOBMAFNFHCM();
			}
		}
		FCHGPGONDMM(flag);
	}

	public void FALCDMCOLAO()
	{
		foreach (IIALBDAFNCJ value in AMMDCDGFOJP.Values)
		{
			value.GCOIBHGFMOC();
		}
		AMMDCDGFOJP.Clear();
		MPCJCJHCFDP = -1;
	}

	private int MBEPLMHOMNP(int CHKENMKECJN)
	{
		if (CHKENMKECJN == 0)
		{
			return MAICNEBNBGA();
		}
		for (int i = 0; i < AMMDCDGFOJP.Count; i++)
		{
			if (AMMDCDGFOJP.get_Item(i).PPOOJPHMDAB().IHCHOJFOAAJ == CHKENMKECJN)
			{
				return i;
			}
		}
		return MAICNEBNBGA();
	}
}

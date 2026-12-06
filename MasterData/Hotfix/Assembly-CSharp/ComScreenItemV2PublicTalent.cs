using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class ComScreenItemV2PublicTalent : ComScreenItemV2
{
	private int EINAHBABDDE;

	private List<PBABGDFGAPJ> HOFGKGNJOEP;

	private List<PBABGDFGAPJ> BKAFLBCFJAO;

	private List<LCLMBBDGPGD> MOFGHONMJLK;

	private PDHNMMKJDLN ODNDOLNHFGH;

	private int HDDMNKDINNM = 1;

	private new HIDInputBindPage JJGLLFPJOEI;

	private PDHNMMKJDLN JOAOPHOBHPD;

	public int DCPIPPLDOFG
	{
		get
		{
			return EINAHBABDDE;
		}
		set
		{
			EINAHBABDDE = value;
		}
	}

	public override void AKHPANHMLIF()
	{
		OIBPFMIJDFM(MOFGHONMJLK.get_Item(0));
		base.AKHPANHMLIF();
	}

	public void NDDKOMBIPDE(int PAPJDGEPNMB)
	{
		HDDMNKDINNM = PAPJDGEPNMB;
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		HOFGKGNJOEP = (List<PBABGDFGAPJ>)JPFCMHEDDEJ;
		BKAFLBCFJAO = HOFGKGNJOEP;
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		BKAFLBCFJAO.Sort((PBABGDFGAPJ ACCGGGPIHAM, PBABGDFGAPJ FMDHHEJLPML) =>
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(ACCGGGPIHAM.KOKKEMABOMA);
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(FMDHHEJLPML.KOKKEMABOMA);
			OIJFLKHENML dataById3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(ACCGGGPIHAM.KOKKEMABOMA);
			OIJFLKHENML dataById4 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(FMDHHEJLPML.KOKKEMABOMA);
			bool flag = dataById == null || dataById3 == null;
			bool flag2 = dataById2 == null || dataById4 == null;
			if (flag & flag2)
			{
				return 0;
			}
			if (flag)
			{
				return 1;
			}
			if (flag2)
			{
				return -1;
			}
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = false;
			if (HDDMNKDINNM == 1)
			{
				flag3 = Singleton<IPOOJMGOLIE>.Instance.BHGAAELCDKD(ACCGGGPIHAM.KOKKEMABOMA);
				flag4 = Singleton<IPOOJMGOLIE>.Instance.BHGAAELCDKD(FMDHHEJLPML.KOKKEMABOMA);
				if (flag3 != flag4)
				{
					if (!IsReverse)
					{
						return flag4.CompareTo(flag3);
					}
					return flag3.CompareTo(flag4);
				}
			}
			else if (HDDMNKDINNM == 2)
			{
				flag5 = Singleton<IPOOJMGOLIE>.Instance.JAMOMGFNONO(ACCGGGPIHAM.KOKKEMABOMA);
				flag6 = Singleton<IPOOJMGOLIE>.Instance.JAMOMGFNONO(FMDHHEJLPML.KOKKEMABOMA);
				int num = flag5.CompareTo(flag6);
				if (num != 0)
				{
					if (!IsReverse)
					{
						return -num;
					}
					return num;
				}
			}
			switch ((OEMNKDGHJKL)SortId)
			{
			case OEMNKDGHJKL.Rank:
				if (!dataById2.IILPPJKCLIO.Equals(dataById.IILPPJKCLIO))
				{
					return dataById2.IILPPJKCLIO.CompareTo(dataById.IILPPJKCLIO);
				}
				break;
			case OEMNKDGHJKL.GotTime:
				if (flag3)
				{
					ulong num2 = Singleton<IPOOJMGOLIE>.Instance.BEMOKHJJBCB(ACCGGGPIHAM.KOKKEMABOMA);
					ulong value = Singleton<IPOOJMGOLIE>.Instance.BEMOKHJJBCB(FMDHHEJLPML.KOKKEMABOMA);
					int num3 = num2.CompareTo(value);
					if (num3 != 0)
					{
						return num3;
					}
				}
				if (!dataById2.IILPPJKCLIO.Equals(dataById.IILPPJKCLIO))
				{
					return dataById2.IILPPJKCLIO.CompareTo(dataById.IILPPJKCLIO);
				}
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			return dataById.BJHIGAPDGBP.CompareTo(dataById2.BJHIGAPDGBP);
		});
		if (IsReverse)
		{
			BKAFLBCFJAO.Reverse();
		}
	}

	[CompilerGenerated]
	private int DDDPLNHENDJ(PBABGDFGAPJ ACCGGGPIHAM, PBABGDFGAPJ FMDHHEJLPML)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(ACCGGGPIHAM.KOKKEMABOMA);
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(FMDHHEJLPML.KOKKEMABOMA);
		OIJFLKHENML dataById3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(ACCGGGPIHAM.KOKKEMABOMA);
		OIJFLKHENML dataById4 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(FMDHHEJLPML.KOKKEMABOMA);
		bool flag = dataById == null || dataById3 == null;
		bool flag2 = dataById2 == null || dataById4 == null;
		if (flag & flag2)
		{
			return 0;
		}
		if (flag)
		{
			return 1;
		}
		if (flag2)
		{
			return -1;
		}
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = false;
		if (HDDMNKDINNM == 1)
		{
			flag3 = Singleton<IPOOJMGOLIE>.Instance.BHGAAELCDKD(ACCGGGPIHAM.KOKKEMABOMA);
			flag4 = Singleton<IPOOJMGOLIE>.Instance.BHGAAELCDKD(FMDHHEJLPML.KOKKEMABOMA);
			if (flag3 != flag4)
			{
				if (!IsReverse)
				{
					return flag4.CompareTo(flag3);
				}
				return flag3.CompareTo(flag4);
			}
		}
		else if (HDDMNKDINNM == 2)
		{
			flag5 = Singleton<IPOOJMGOLIE>.Instance.JAMOMGFNONO(ACCGGGPIHAM.KOKKEMABOMA);
			flag6 = Singleton<IPOOJMGOLIE>.Instance.JAMOMGFNONO(FMDHHEJLPML.KOKKEMABOMA);
			int num = flag5.CompareTo(flag6);
			if (num != 0)
			{
				if (!IsReverse)
				{
					return -num;
				}
				return num;
			}
		}
		switch ((OEMNKDGHJKL)SortId)
		{
		case OEMNKDGHJKL.Rank:
			if (!dataById2.IILPPJKCLIO.Equals(dataById.IILPPJKCLIO))
			{
				return dataById2.IILPPJKCLIO.CompareTo(dataById.IILPPJKCLIO);
			}
			break;
		case OEMNKDGHJKL.GotTime:
			if (flag3)
			{
				ulong num2 = Singleton<IPOOJMGOLIE>.Instance.BEMOKHJJBCB(ACCGGGPIHAM.KOKKEMABOMA);
				ulong value = Singleton<IPOOJMGOLIE>.Instance.BEMOKHJJBCB(FMDHHEJLPML.KOKKEMABOMA);
				int num3 = num2.CompareTo(value);
				if (num3 != 0)
				{
					return num3;
				}
			}
			if (!dataById2.IILPPJKCLIO.Equals(dataById.IILPPJKCLIO))
			{
				return dataById2.IILPPJKCLIO.CompareTo(dataById.IILPPJKCLIO);
			}
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		return dataById.BJHIGAPDGBP.CompareTo(dataById2.BJHIGAPDGBP);
	}

	public void EELEKGMLAGP()
	{
		AKHPANHMLIF();
		SortId = MOFGHONMJLK.get_Item(0).BJHIGAPDGBP;
		LGCNDICBEGJ();
	}

	public override object FNOOFEDENDP()
	{
		return BKAFLBCFJAO;
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		HDOBCLLKPOF(DOPNDNCHIAB: false);
		MOFGHONMJLK = new List<LCLMBBDGPGD>();
		foreach (OEMNKDGHJKL value in Enum.GetValues(typeof(OEMNKDGHJKL)))
		{
			MOFGHONMJLK.Add(new LCLMBBDGPGD
			{
				CFIJMDDIIEL = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
		}
		SortId = MOFGHONMJLK.get_Item(0).BJHIGAPDGBP;
	}

	protected override PDHNMMKJDLN HFAGKGFLKFJ()
	{
		if (MOFGHONMJLK == null)
		{
			return null;
		}
		return JOAOPHOBHPD;
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (LCLMBBDGPGD item in MOFGHONMJLK)
		{
			if (HDDMNKDINNM != 2 || item.CFIJMDDIIEL != OEMNKDGHJKL.GotTime)
			{
				PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
				pDHNMMKJDLN.OGFBBIAJFJN((int)item.CFIJMDDIIEL);
				pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
				pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
				pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.CFIJMDDIIEL);
				if (SortId == (int)item.CFIJMDDIIEL)
				{
					JOAOPHOBHPD = pDHNMMKJDLN;
				}
			}
		}
	}

	public override void FHOBNHJEANN()
	{
		base.FHOBNHJEANN();
		LGCNDICBEGJ();
	}
}

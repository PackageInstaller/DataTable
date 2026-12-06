using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

namespace Lobby.World.Interact;

public class LimitedInteractBinding : MonoBehaviour, IHHBMCADHEK
{
	[CompilerGenerated]
	private sealed class LOAGBJJOMCA
	{
		public bool isFirstEnter;

		public Action _003C_003E9__1;

		internal void IHJKOEOHDNB()
		{
			if (isFirstEnter)
			{
				CPCHHGOFGPK.DFPNIAJFIDH(87602);
			}
		}

		public LOAGBJJOMCA()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void JEMNHLMNPCK()
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGymLevelSelectPanel, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
			{
				if (isFirstEnter)
				{
					CPCHHGOFGPK.DFPNIAJFIDH(87602);
				}
			});
		}
	}

	public EKFEIILACBC _interData;

	public uint _limitedId;

	public uint _interactType;

	public uint _roomId;

	private ELGFJLBOJMN KOMNPOBAEKO;

	public GameObject GCOOLHFBGDC()
	{
		/*Error: Read out of bounds.*/;
	}

	public bool BGEKJGFPAPK()
	{
		return BNBIEELLEML.BGEKJGFPAPK(gameObject);
	}

	public uint IJGFCLHOGPL()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void PJGMCHGLMAD()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < _interData.ACFFDNHHDGH || num > _interData.GINCOJIAGKC)
		{
			PDOCNHDPILG.LMNJKPJOPIG(272001);
			KOMNPOBAEKO.GCOIBHGFMOC();
			return;
		}
		switch (_interactType)
		{
		case 801u:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyButtGamePanel);
			break;
		case 633u:
			if (Singleton<KILCFJOMFKF>.Instance.CPFDFBDLDFF())
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(42103);
			}
			break;
		case 803u:
			CMJFMIIAGPI();
			break;
		}
	}

	public bool DLIJLAAOKHN()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void CMJFMIIAGPI()
	{
		LOAGBJJOMCA CS_0024_003C_003E8__locals2 = new LOAGBJJOMCA();
		CS_0024_003C_003E8__locals2.isFirstEnter = !Singleton<ELCLECKEIGP>.Instance.LDFKILFNGJN(Singleton<ELCLECKEIGP>.Instance.FDBEKJBFDGB(ELCLECKEIGP.AKDIIHABLOL.Entry));
		Singleton<ELCLECKEIGP>.Instance.BOHCCBJECKE(ELCLECKEIGP.AKDIIHABLOL.Entry, () =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGymLevelSelectPanel, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
			{
				if (CS_0024_003C_003E8__locals2.isFirstEnter)
				{
					CPCHHGOFGPK.DFPNIAJFIDH(87602);
				}
			});
		});
	}

	public bool FKFCDGLNJPK()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void PKBKGFGNFBL(ELGFJLBOJMN NPAMJMLNCBB)
	{
		KOMNPOBAEKO = NPAMJMLNCBB;
		_interData = NPAMJMLNCBB.LLAFIOMCEOA;
		if (_interData != null)
		{
			_interactType = _interData.JDPLBAMGNAN;
			_limitedId = _interData.LKAOHFHADIF;
			_roomId = _interData.DFIEAENAOEP;
			EKNNGFCFAIJ();
		}
	}

	public List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		switch ((KLDJMLMACHB)_interactType)
		{
		case KLDJMLMACHB.MaylingProcurement:
		{
			if (!Singleton<KILCFJOMFKF>.Instance.CPFDFBDLDFF())
			{
				return null;
			}
			JJMMCMGCCEC item2 = new JJMMCMGCCEC(this, PJGMCHGLMAD, _interactType);
			item2.BCMCPCKOOIF = (AJKKMMHPADB.HHENLFHBAOA() ? LNMAFCEEAKK.WeeklyStoreOpen : LNMAFCEEAKK.None);
			return new List<JJMMCMGCCEC> { item2 };
		}
		case KLDJMLMACHB.GymGame:
		{
			if (!Singleton<ELCLECKEIGP>.Instance.MBHIACBCHMG())
			{
				return null;
			}
			bool flag = Singleton<ELCLECKEIGP>.Instance.IFCIBAHAFED();
			LNMAFCEEAKK bCMCPCKOOIF = LNMAFCEEAKK.None;
			if (flag)
			{
				bCMCPCKOOIF = LNMAFCEEAKK.NewRedPoint;
			}
			List<JJMMCMGCCEC> list = new List<JJMMCMGCCEC>();
			JJMMCMGCCEC item = new JJMMCMGCCEC(this, PJGMCHGLMAD, _interactType)
			{
				BCMCPCKOOIF = bCMCPCKOOIF
			};
			list.Add(item);
			return list;
		}
		default:
			return new List<JJMMCMGCCEC>
			{
				new JJMMCMGCCEC(this, PJGMCHGLMAD, _interactType)
			};
		}
	}

	public LimitedInteractBinding()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public uint ECPJNEDJIEA()
	{
		return _limitedId;
	}

	public void DMHKKDLPIBK()
	{
	}

	public void FNMCIBMKENJ(KIFAHDCJPML DKAFGABDJLJ)
	{
	}

	private void EKNNGFCFAIJ()
	{
		switch (_interactType)
		{
		case 801u:
			Singleton<ELCLECKEIGP>.Instance.PKGMJMIIMDO();
			break;
		case 803u:
			Singleton<ELCLECKEIGP>.Instance.GIGOMNOHCDO();
			break;
		}
	}

	public void BLPDIPMOJAA()
	{
	}
}

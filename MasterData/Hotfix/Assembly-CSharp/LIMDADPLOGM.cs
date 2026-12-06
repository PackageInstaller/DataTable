using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using UnityEngine;

public class LIMDADPLOGM : IMAPLBEMNJN
{
	[CompilerGenerated]
	private sealed class IHDFGHFJKAD
	{
		public ulong weaponId;

		public LIMDADPLOGM _003C_003E4__this;

		public Vector3 mousePos;

		public CCLIEPEBJPB weaponCmdData;

		public IHDFGHFJKAD()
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
	}

	[CompilerGenerated]
	private sealed class LGLFALDNPME
	{
		public int index;

		public IHDFGHFJKAD CS_0024_003C_003E8__locals1;

		public LGLFALDNPME()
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

		internal void MIKGKBDHAMK()
		{
			if (index >= 0)
			{
				if (CS_0024_003C_003E8__locals1._003C_003E4__this.AGABAINNCEO >= 0)
				{
					BKHADHNCDGC bKHADHNCDGC = MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.PNCLPLCGAAG(CS_0024_003C_003E8__locals1.mousePos);
					if (bKHADHNCDGC != null && bKHADHNCDGC.HGMCBKNLAEM != null && bKHADHNCDGC.HOHEFNPLCLH != 0L)
					{
						CCLIEPEBJPB cCLIEPEBJPB = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(bKHADHNCDGC.HOHEFNPLCLH);
						if (cCLIEPEBJPB != null)
						{
							MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.OJKBDANOAGH(CS_0024_003C_003E8__locals1._003C_003E4__this.AGABAINNCEO, bKHADHNCDGC.HGMCBKNLAEM, cCLIEPEBJPB.ANDKGHBJPCN, cCLIEPEBJPB.IHCHOJFOAAJ, FJLFIANPFOD: true);
						}
					}
				}
				MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.OJKBDANOAGH(index, CS_0024_003C_003E8__locals1.weaponCmdData.HGMCBKNLAEM, CS_0024_003C_003E8__locals1.weaponCmdData.ANDKGHBJPCN, CS_0024_003C_003E8__locals1.weaponCmdData.IHCHOJFOAAJ, FJLFIANPFOD: true);
			}
			else if (CS_0024_003C_003E8__locals1._003C_003E4__this.AGABAINNCEO >= 0)
			{
				MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.LELBAINCEDC(CS_0024_003C_003E8__locals1._003C_003E4__this.AGABAINNCEO);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(HNINAMFNFNN.WeaponRoomDragEnd, CS_0024_003C_003E8__locals1.mousePos, null);
		}

		internal void BPLENOBODEO()
		{
			Singleton<JAFOLEPKFME>.Instance.ANAEMPFJBPE(CS_0024_003C_003E8__locals1.weaponId);
			MIKGKBDHAMK();
		}
	}

	private int AGABAINNCEO;

	private RaycastHit[] BLPLCHDGCKA = new RaycastHit[1];

	private Camera KPADMDOFCMJ
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}
	}

	public void AIJNCAPLLCJ()
	{
		MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.MKOMLGCMJCB(HAGLNLAFGNA: false);
		if (AGABAINNCEO >= 0)
		{
			MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.IJHMDPLPOKG(AGABAINNCEO, JMIBAFKJDJF: true);
		}
	}

	public void EOGHFFGOFGL(Vector3 GPAMMKPMLML, ulong EICKOKPLAJM)
	{
		IHDFGHFJKAD iHDFGHFJKAD = new IHDFGHFJKAD();
		iHDFGHFJKAD.weaponId = EICKOKPLAJM;
		iHDFGHFJKAD._003C_003E4__this = this;
		iHDFGHFJKAD.mousePos = GPAMMKPMLML;
		MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.MKOMLGCMJCB(HAGLNLAFGNA: false);
		iHDFGHFJKAD.weaponCmdData = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(iHDFGHFJKAD.weaponId);
		if (iHDFGHFJKAD.weaponCmdData == null)
		{
			return;
		}
		LGLFALDNPME CS_0024_003C_003E8__locals10 = new LGLFALDNPME();
		CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1 = iHDFGHFJKAD;
		CS_0024_003C_003E8__locals10.index = MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.DOHCIBHOFFI(CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1.mousePos);
		if (CS_0024_003C_003E8__locals10.index == AGABAINNCEO)
		{
			if (AGABAINNCEO > -1)
			{
				MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.IJHMDPLPOKG(AGABAINNCEO, JMIBAFKJDJF: true);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(HNINAMFNFNN.WeaponRoomDragEnd, CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1.mousePos, null);
		}
		else if (Singleton<JAFOLEPKFME>.Instance.EEAFBDOGEIN(CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1.weaponId))
		{
			LobbyHelper.PEPIOKPKPDH(CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1.weaponId, () =>
			{
				Singleton<JAFOLEPKFME>.Instance.ANAEMPFJBPE(CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1.weaponId);
				CS_0024_003C_003E8__locals10.MIKGKBDHAMK();
			});
		}
		else
		{
			CS_0024_003C_003E8__locals10.MIKGKBDHAMK();
		}
	}

	public bool LPKLMNDLCLL(Vector3 GPAMMKPMLML, ulong EICKOKPLAJM)
	{
		MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.JJEMIAOJEJL(EICKOKPLAJM, out AGABAINNCEO);
		if (AGABAINNCEO >= 0)
		{
			MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.IJHMDPLPOKG(AGABAINNCEO, JMIBAFKJDJF: false);
		}
		CCLIEPEBJPB cCLIEPEBJPB = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(EICKOKPLAJM);
		if (cCLIEPEBJPB != null)
		{
			MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.NPEBDAGGJGE(cCLIEPEBJPB);
		}
		return true;
	}

	public void ACKHELIEMDB()
	{
	}

	public Vector3 KDLJBOAALLO(Vector3 OPADFCOKLIM)
	{
		if (Physics.RaycastNonAlloc(KPADMDOFCMJ.ScreenPointToRay(OPADFCOKLIM), BLPLCHDGCKA, 100f, 1 << KBEBLHEANKM.FPNKAKCJJOI) == 0)
		{
			return Vector3.zero;
		}
		return BLPLCHDGCKA[0].point;
	}

	public void HJLOFIINCIN(Vector3 GPAMMKPMLML)
	{
		Vector3 oPADFCOKLIM = KDLJBOAALLO(GPAMMKPMLML);
		MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.FNGNHNLNPNC(oPADFCOKLIM);
	}
}

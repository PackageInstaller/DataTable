using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AJDICLBNJGB : EHKDLBMHLFP
{
	[CompilerGenerated]
	private sealed class CBMIKPLAKPN
	{
		public uint activityId;

		public uint taskId;

		public int position;

		public AJDICLBNJGB _003C_003E4__this;

		public FPMEMJGMAJF _003C_003E9__2;

		public FPMEMJGMAJF _003C_003E9__1;

		public CBMIKPLAKPN()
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

		internal void NMAHMONNNKD(int msg2)
		{
			if (msg2 == -1000001)
			{
				_003C_003E4__this.CALAGKJPPDG = Singleton<EJIIEGCBHND>.Instance.DHACFFAHHDC(_003C_003E4__this.FJOHFBDLKDH.HADLJHNHFNC, _003C_003E4__this.FJOHFBDLKDH.NCJEBBJBGDG, _003C_003E4__this.FJOHFBDLKDH.BMPKMJAHGJB);
				_003C_003E4__this.DPHOHICLECI();
			}
		}

		internal void PPBDNNJEOJF(int msg)
		{
			if (msg != -1000001)
			{
				return;
			}
			Singleton<EJIIEGCBHND>.Instance.PEEIFBCHOEA((int num) =>
			{
				if (num == -1000001)
				{
					_003C_003E4__this.CALAGKJPPDG = Singleton<EJIIEGCBHND>.Instance.DHACFFAHHDC(_003C_003E4__this.FJOHFBDLKDH.HADLJHNHFNC, _003C_003E4__this.FJOHFBDLKDH.NCJEBBJBGDG, _003C_003E4__this.FJOHFBDLKDH.BMPKMJAHGJB);
					_003C_003E4__this.DPHOHICLECI();
				}
			});
		}

		internal void JEAGMIMLHNC(object o)
		{
			Singleton<EJIIEGCBHND>.Instance.DLLKDBKNEBA(activityId, taskId, position, (int msg) =>
			{
				if (msg == -1000001)
				{
					Singleton<EJIIEGCBHND>.Instance.PEEIFBCHOEA((int num) =>
					{
						if (num == -1000001)
						{
							_003C_003E4__this.CALAGKJPPDG = Singleton<EJIIEGCBHND>.Instance.DHACFFAHHDC(_003C_003E4__this.FJOHFBDLKDH.HADLJHNHFNC, _003C_003E4__this.FJOHFBDLKDH.NCJEBBJBGDG, _003C_003E4__this.FJOHFBDLKDH.BMPKMJAHGJB);
							_003C_003E4__this.DPHOHICLECI();
						}
					});
				}
			});
		}
	}

	[CompilerGenerated]
	private sealed class NOEHBMAIAAI
	{
		public uint activityId;

		public int position;

		public AJDICLBNJGB _003C_003E4__this;

		public FPMEMJGMAJF _003C_003E9__1;

		internal void NAKKGNBNJJD(int msg2)
		{
			AANFFCENJCJ CS_0024_003C_003E8__locals6 = new AANFFCENJCJ();
			CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1 = this;
			if (msg2 != -1000001)
			{
				return;
			}
			int num = Singleton<EJIIEGCBHND>.Instance.EAONIDPKABI(activityId);
			OMJOLDLEBEG oMJOLDLEBEG = Singleton<EJIIEGCBHND>.Instance.NHKAKKFEILA(activityId, position);
			CS_0024_003C_003E8__locals6.needHide = num > 0 && oMJOLDLEBEG != null && oMJOLDLEBEG.BFNMHCFDELN == KFPABHOKLIB.None;
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
			{
				if (CS_0024_003C_003E8__locals6.needHide)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(1851u, CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1._003C_003E4__this, CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1._003C_003E4__this.FJOHFBDLKDH.BMPKMJAHGJB);
				}
			});
			_003C_003E4__this.PCKJPNMNFNA();
			_003C_003E4__this.HBNFJMHDPCC = CS_0024_003C_003E8__locals6.needHide;
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDispatchDetailDialog);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}

		internal void HMGJKMOFANA(int msg)
		{
			if (msg != -1000001)
			{
				return;
			}
			Singleton<EJIIEGCBHND>.Instance.PEEIFBCHOEA((int num) =>
			{
				AANFFCENJCJ CS_0024_003C_003E8__locals6 = new AANFFCENJCJ();
				CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1 = this;
				if (num == -1000001)
				{
					int num2 = Singleton<EJIIEGCBHND>.Instance.EAONIDPKABI(activityId);
					OMJOLDLEBEG oMJOLDLEBEG = Singleton<EJIIEGCBHND>.Instance.NHKAKKFEILA(activityId, position);
					CS_0024_003C_003E8__locals6.needHide = num2 > 0 && oMJOLDLEBEG != null && oMJOLDLEBEG.BFNMHCFDELN == KFPABHOKLIB.None;
					PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
					{
						if (CS_0024_003C_003E8__locals6.needHide)
						{
							Singleton<MessageSystemEx>.Instance.SendMessage(1851u, CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1._003C_003E4__this, CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1._003C_003E4__this.FJOHFBDLKDH.BMPKMJAHGJB);
						}
					});
					_003C_003E4__this.PCKJPNMNFNA();
					_003C_003E4__this.HBNFJMHDPCC = CS_0024_003C_003E8__locals6.needHide;
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDispatchDetailDialog);
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
				}
			});
		}

		public NOEHBMAIAAI()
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
	private sealed class AANFFCENJCJ
	{
		public bool needHide;

		public NOEHBMAIAAI CS_0024_003C_003E8__locals1;

		public AANFFCENJCJ()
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

		internal void IKLPJHFGDBD()
		{
			if (needHide)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1851u, CS_0024_003C_003E8__locals1._003C_003E4__this, CS_0024_003C_003E8__locals1._003C_003E4__this.FJOHFBDLKDH.BMPKMJAHGJB);
			}
		}
	}

	private JIMKCJCHHHB FJOHFBDLKDH;

	private OMJOLDLEBEG CALAGKJPPDG;

	private KDEFEDEECNH LMJGMIONOOB;

	private LBLPFAPPIEE JONNAFCBCBN;

	private List<uint> DGENDJHBAOM = new List<uint>();

	private AJKNCHEJGEA POMJAFHMFNI;

	private bool HBNFJMHDPCC;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Text KBOMLNAKKAE;

	private Button MDOKDHOMPNJ;

	private RectTransform LGFKKNIPEPC;

	private RectTransform LLBOCHMFJID;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		PCKJPNMNFNA();
		LLBOCHMFJID.gameObject.SetActive(value: false);
		LGFKKNIPEPC.gameObject.SetActive(value: false);
		LMJGMIONOOB?.MHEEICBDOEE();
		JONNAFCBCBN?.MHEEICBDOEE();
	}

	private void DPHOHICLECI()
	{
		switch (CALAGKJPPDG.BFNMHCFDELN)
		{
		case KFPABHOKLIB.Doing:
			AMGIKDBPFKD();
			break;
		case KFPABHOKLIB.Done:
			KNLLMDPHDJC();
			break;
		case KFPABHOKLIB.End:
			break;
		case KFPABHOKLIB.None:
			LFGCAFNFNGJ();
			break;
		}
	}

	[CompilerGenerated]
	private void MMHLJEDFCFE(int IMCKMDKFCCE)
	{
		if (IMCKMDKFCCE == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDispatchDetailDialog);
			Singleton<MessageSystemEx>.Instance.SendMessage(1852u, this);
		}
	}

	private void KOIPPMIOJCC(uint HIBJHKBGELE)
	{
		LLBOCHMFJID.gameObject.SetActive(value: true);
		LGFKKNIPEPC.gameObject.SetActive(value: false);
		JONNAFCBCBN.PKBKGFGNFBL(FJOHFBDLKDH.HADLJHNHFNC, FJOHFBDLKDH.NCJEBBJBGDG, this);
		JONNAFCBCBN.CEAOGPBKIMD(KGLFMGDBCKA);
		JONNAFCBCBN.MOKJNFAAKFB(JJGFGPKFKGI);
	}

	private unsafe void KNLLMDPHDJC()
	{
		LLBOCHMFJID.gameObject.SetActive(value: false);
		LGFKKNIPEPC.gameObject.SetActive(value: true);
		DGENDJHBAOM.Clear();
		LMJGMIONOOB.PKBKGFGNFBL(this, FJOHFBDLKDH.HADLJHNHFNC, FJOHFBDLKDH.NCJEBBJBGDG, FJOHFBDLKDH.BMPKMJAHGJB);
		LMJGMIONOOB.NEAKAKJDMDP(() =>
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ >= (int)(*(uint*)(nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(IntPtr*)(nint)/*Error near IL_0008: Stack underflow*/;
			/*Error near IL_0008: Unknown opcode: 0xFF*/;
		});
		LMJGMIONOOB.EIKNAFAINBM(() =>
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ >= (int)(*(uint*)(nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(IntPtr*)(nint)/*Error near IL_0008: Stack underflow*/;
			/*Error near IL_0008: Unknown opcode: 0xFF*/;
		});
		LMJGMIONOOB.LGBMOLPPHBN(() =>
		{
			KJGHJGMAHDJ(FJOHFBDLKDH.HADLJHNHFNC, FJOHFBDLKDH.NCJEBBJBGDG, FJOHFBDLKDH.BMPKMJAHGJB);
		});
	}

	private void PCKJPNMNFNA()
	{
		if (POMJAFHMFNI != null)
		{
			POMJAFHMFNI.OFCHJEBIIKP();
			POMJAFHMFNI = null;
		}
	}

	[CompilerGenerated]
	private void DJPAKAPDKDO()
	{
		KJGHJGMAHDJ(FJOHFBDLKDH.HADLJHNHFNC, FJOHFBDLKDH.NCJEBBJBGDG, FJOHFBDLKDH.BMPKMJAHGJB);
	}

	[CompilerGenerated]
	private unsafe void PCOEHGDCJKM()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ >= (int)(*(uint*)(nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(IntPtr*)(nint)/*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: Unknown opcode: 0xFF*/;
	}

	[CompilerGenerated]
	private void OOPBOAPJOHI(int IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK != -1000001)
		{
			return;
		}
		Singleton<EJIIEGCBHND>.Instance.PEEIFBCHOEA((int IMCKMDKFCCE) =>
		{
			if (IMCKMDKFCCE == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDispatchDetailDialog);
				Singleton<MessageSystemEx>.Instance.SendMessage(1852u, this);
			}
		});
	}

	public List<uint> CBACMAKAJEF()
	{
		return DGENDJHBAOM;
	}

	public void JJGFGPKFKGI(List<uint> JPFCMHEDDEJ)
	{
		DGENDJHBAOM.Clear();
		for (int i = 0; i < JPFCMHEDDEJ.Count; i++)
		{
			DGENDJHBAOM.Add(JPFCMHEDDEJ.get_Item(i));
		}
		DPHOHICLECI();
		AKFBCJKBHIF();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		CALAGKJPPDG = Singleton<EJIIEGCBHND>.Instance.DHACFFAHHDC(FJOHFBDLKDH.HADLJHNHFNC, FJOHFBDLKDH.NCJEBBJBGDG, FJOHFBDLKDH.BMPKMJAHGJB);
		HBNFJMHDPCC = false;
		if (CALAGKJPPDG == null)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDispatchDetailDialog);
			return;
		}
		LMJGMIONOOB = new KDEFEDEECNH(LGFKKNIPEPC);
		JONNAFCBCBN = new LBLPFAPPIEE(LLBOCHMFJID);
		HLGMAHNPCOC();
		DPHOHICLECI();
		OJEBPCEDGBL();
	}

	private void AKFBCJKBHIF()
	{
		LMJGMIONOOB.LGIFONBLNEC(DGENDJHBAOM);
	}

	public void KGLFMGDBCKA()
	{
		DPHOHICLECI();
		AKFBCJKBHIF();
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

	[CompilerGenerated]
	private unsafe void NGPFPNCAJDL()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ >= (int)(*(uint*)(nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(IntPtr*)(nint)/*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: Unknown opcode: 0xFF*/;
	}

	private unsafe void AMGIKDBPFKD()
	{
		LLBOCHMFJID.gameObject.SetActive(value: false);
		LGFKKNIPEPC.gameObject.SetActive(value: true);
		DGENDJHBAOM.Clear();
		LMJGMIONOOB.PKBKGFGNFBL(this, FJOHFBDLKDH.HADLJHNHFNC, FJOHFBDLKDH.NCJEBBJBGDG, FJOHFBDLKDH.BMPKMJAHGJB);
		LMJGMIONOOB.EIKNAFAINBM(() =>
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ >= (int)(*(uint*)(nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(IntPtr*)(nint)/*Error near IL_0008: Stack underflow*/;
			/*Error near IL_0008: Unknown opcode: 0xFF*/;
		});
		LMJGMIONOOB.NEAKAKJDMDP(() =>
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ >= (int)(*(uint*)(nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(IntPtr*)(nint)/*Error near IL_0008: Stack underflow*/;
			/*Error near IL_0008: Unknown opcode: 0xFF*/;
		});
		LMJGMIONOOB.LGBMOLPPHBN(() =>
		{
			KJGHJGMAHDJ(FJOHFBDLKDH.HADLJHNHFNC, FJOHFBDLKDH.NCJEBBJBGDG, FJOHFBDLKDH.BMPKMJAHGJB);
		});
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
		if (HBNFJMHDPCC)
		{
			NMCLELOJNBE nMCLELOJNBE = new NMCLELOJNBE
			{
				BMPKMJAHGJB = FJOHFBDLKDH.BMPKMJAHGJB,
				FJCKNDEFDKB = false
			};
			Singleton<MessageSystemEx>.Instance.SendMessage(1853u, this, nMCLELOJNBE);
		}
		HBNFJMHDPCC = false;
	}

	protected override long DMOHGDOLALP()
	{
		return FJOHFBDLKDH.ONICPOLHFEP;
	}

	private void DHFADHJKPBA(uint BBADBPKMNDA, uint HNPMAKOFEGO, int OPADFCOKLIM)
	{
		CBMIKPLAKPN CS_0024_003C_003E8__locals12 = new CBMIKPLAKPN();
		CS_0024_003C_003E8__locals12.activityId = BBADBPKMNDA;
		CS_0024_003C_003E8__locals12.taskId = HNPMAKOFEGO;
		CS_0024_003C_003E8__locals12.position = OPADFCOKLIM;
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(3210018), HOMJKCMHFCE.OEFJKLGKDEC(260209), null, (object o) =>
		{
			Singleton<EJIIEGCBHND>.Instance.DLLKDBKNEBA(CS_0024_003C_003E8__locals12.activityId, CS_0024_003C_003E8__locals12.taskId, CS_0024_003C_003E8__locals12.position, (int msg) =>
			{
				if (msg == -1000001)
				{
					Singleton<EJIIEGCBHND>.Instance.PEEIFBCHOEA((int num) =>
					{
						if (num == -1000001)
						{
							CS_0024_003C_003E8__locals12._003C_003E4__this.CALAGKJPPDG = Singleton<EJIIEGCBHND>.Instance.DHACFFAHHDC(CS_0024_003C_003E8__locals12._003C_003E4__this.FJOHFBDLKDH.HADLJHNHFNC, CS_0024_003C_003E8__locals12._003C_003E4__this.FJOHFBDLKDH.NCJEBBJBGDG, CS_0024_003C_003E8__locals12._003C_003E4__this.FJOHFBDLKDH.BMPKMJAHGJB);
							CS_0024_003C_003E8__locals12._003C_003E4__this.DPHOHICLECI();
						}
					});
				}
			});
		});
	}

	private void GPHNFJHIPEF(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDispatchDetailDialog);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		KBOMLNAKKAE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleText");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		LGFKKNIPEPC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MissionDetail");
		LLBOCHMFJID = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChrSel");
	}

	private void LFGCAFNFNGJ()
	{
		LLBOCHMFJID.gameObject.SetActive(value: false);
		LGFKKNIPEPC.gameObject.SetActive(value: true);
		LMJGMIONOOB.PKBKGFGNFBL(this, FJOHFBDLKDH.HADLJHNHFNC, FJOHFBDLKDH.NCJEBBJBGDG, FJOHFBDLKDH.BMPKMJAHGJB);
		LMJGMIONOOB.LGBMOLPPHBN(() =>
		{
			KJGHJGMAHDJ(FJOHFBDLKDH.HADLJHNHFNC, FJOHFBDLKDH.NCJEBBJBGDG, FJOHFBDLKDH.BMPKMJAHGJB);
		});
		LMJGMIONOOB.PBKIGMIJOPD(KOIPPMIOJCC);
	}

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = GPHNFJHIPEF;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = GPHNFJHIPEF;
	}

	private void KJGHJGMAHDJ(uint BBADBPKMNDA, uint HNPMAKOFEGO, int OPADFCOKLIM)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		if (DGENDJHBAOM == null || DGENDJHBAOM.Count < 2)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260199));
			return;
		}
		if (Singleton<EJIIEGCBHND>.Instance.EAONIDPKABI(FJOHFBDLKDH.HADLJHNHFNC) <= 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260210));
			return;
		}
		Singleton<EJIIEGCBHND>.Instance.BJGGOJDLKON(BBADBPKMNDA, HNPMAKOFEGO, OPADFCOKLIM, DGENDJHBAOM, (int IHIJNGMLPPK) =>
		{
			if (IHIJNGMLPPK == -1000001)
			{
				Singleton<EJIIEGCBHND>.Instance.PEEIFBCHOEA((int IMCKMDKFCCE) =>
				{
					if (IMCKMDKFCCE == -1000001)
					{
						Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDispatchDetailDialog);
						Singleton<MessageSystemEx>.Instance.SendMessage(1852u, this);
					}
				});
			}
		});
	}

	private void HLGMAHNPCOC()
	{
		HDEJDLHBBAI dataById = LKPKEOCIFAI.GFAEJELGCMH.GetDataById(FJOHFBDLKDH.NCJEBBJBGDG);
		KBOMLNAKKAE.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.KAJOOPAHFKE);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private unsafe void CODIMCPLBMG()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ >= (int)(*(uint*)(nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(IntPtr*)(nint)/*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: Unknown opcode: 0xFF*/;
	}

	private void PENIAMPKBLL(uint BBADBPKMNDA, uint HNPMAKOFEGO, int OPADFCOKLIM)
	{
		NOEHBMAIAAI CS_0024_003C_003E8__locals14 = new NOEHBMAIAAI();
		CS_0024_003C_003E8__locals14.activityId = BBADBPKMNDA;
		CS_0024_003C_003E8__locals14.position = OPADFCOKLIM;
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		Singleton<EJIIEGCBHND>.Instance.LFFMKDKJBHD(CS_0024_003C_003E8__locals14.activityId, HNPMAKOFEGO, CS_0024_003C_003E8__locals14.position, (int msg) =>
		{
			if (msg == -1000001)
			{
				Singleton<EJIIEGCBHND>.Instance.PEEIFBCHOEA((int num) =>
				{
					AANFFCENJCJ CS_0024_003C_003E8__locals18 = new AANFFCENJCJ();
					CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals14;
					if (num == -1000001)
					{
						int num2 = Singleton<EJIIEGCBHND>.Instance.EAONIDPKABI(CS_0024_003C_003E8__locals14.activityId);
						OMJOLDLEBEG oMJOLDLEBEG = Singleton<EJIIEGCBHND>.Instance.NHKAKKFEILA(CS_0024_003C_003E8__locals14.activityId, CS_0024_003C_003E8__locals14.position);
						CS_0024_003C_003E8__locals18.needHide = num2 > 0 && oMJOLDLEBEG != null && oMJOLDLEBEG.BFNMHCFDELN == KFPABHOKLIB.None;
						PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
						{
							if (CS_0024_003C_003E8__locals18.needHide)
							{
								Singleton<MessageSystemEx>.Instance.SendMessage(1851u, CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1._003C_003E4__this, CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1._003C_003E4__this.FJOHFBDLKDH.BMPKMJAHGJB);
							}
						});
						CS_0024_003C_003E8__locals14._003C_003E4__this.PCKJPNMNFNA();
						CS_0024_003C_003E8__locals14._003C_003E4__this.HBNFJMHDPCC = CS_0024_003C_003E8__locals18.needHide;
						Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDispatchDetailDialog);
						Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
					}
				});
			}
		});
	}

	[CompilerGenerated]
	private unsafe void BOCBGFHOCMB()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ >= (int)(*(uint*)(nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(IntPtr*)(nint)/*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: Unknown opcode: 0xFF*/;
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public AJDICLBNJGB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			FJOHFBDLKDH = (JIMKCJCHHHB)BLBAOLKJKLI.CEGOMBCLFEM;
		}
	}

	[CompilerGenerated]
	private void PGCPDMCGOFJ()
	{
		KJGHJGMAHDJ(FJOHFBDLKDH.HADLJHNHFNC, FJOHFBDLKDH.NCJEBBJBGDG, FJOHFBDLKDH.BMPKMJAHGJB);
	}

	[CompilerGenerated]
	private void DLHIMAJLOOK()
	{
		KJGHJGMAHDJ(FJOHFBDLKDH.HADLJHNHFNC, FJOHFBDLKDH.NCJEBBJBGDG, FJOHFBDLKDH.BMPKMJAHGJB);
	}
}

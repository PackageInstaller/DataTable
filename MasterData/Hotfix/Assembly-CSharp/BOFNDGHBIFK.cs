using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BOFNDGHBIFK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class BLDLHGJONNI
	{
		public Dictionary<uint, GJGNLALBAMG> BJLHBOGENFC;

		public Action JJKNCOLEFOO;

		public bool JLFAEEENNAB;

		public BLDLHGJONNI()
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
	private sealed class KHKJHBJFNJL
	{
		public int disPatchCount;

		public BOFNDGHBIFK _003C_003E4__this;

		public Action _003C_003E9__1;

		public FPMEMJGMAJF _003C_003E9__0;

		public KHKJHBJFNJL()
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

		internal void EKEJBIPGDFD(int no)
		{
			if (no == -1000001)
			{
				disPatchCount++;
				if (disPatchCount == _003C_003E4__this.CFMBBPBGFEP.Count)
				{
					_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
					KHKGLKPGKBJ.MGPIDFNAHJN lCHDHKPOFMB = new KHKGLKPGKBJ.MGPIDFNAHJN
					{
						DPNKEELNENO = HOMJKCMHFCE.OEFJKLGKDEC(400047),
						FLENMJFHPKK = () =>
						{
							_003C_003E4__this.OBBAHOMKLNP();
						}
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlRoomAssessTipsDialog, lCHDHKPOFMB);
				}
			}
			else
			{
				_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
			}
		}

		internal void DAAMLCLGLPP()
		{
			_003C_003E4__this.OBBAHOMKLNP();
		}
	}

	private BLDLHGJONNI IDGJLKCJKIE;

	private Dictionary<uint, List<uint>> CFMBBPBGFEP;

	private LMDKLFMOGEB[] CNHCGPPJJBC;

	private LuaBindingNew EBPOFLJGDIC;

	private Button AHPKDCHMMLK;

	private Button OEBBOMKBAPE;

	private ScrollListChild FAALMOIFKAC;

	private void HBPKEFNHFNF()
	{
		int count = IDGJLKCJKIE.BJLHBOGENFC.Count;
		int num = 0;
		CNHCGPPJJBC = new LMDKLFMOGEB[count];
		HNPDKPBBNJF.ABABFFDGNDJ(FAALMOIFKAC.transform, ECACABAAFDJ: false);
		foreach (uint key in IDGJLKCJKIE.BJLHBOGENFC.Keys)
		{
			GJGNLALBAMG jPBAHHONBPO = IDGJLKCJKIE.BJLHBOGENFC.get_Item(key);
			Transform transform;
			if (num >= FAALMOIFKAC.transform.childCount)
			{
				transform = FAALMOIFKAC.GHHMGPGKEBD();
				transform.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else
			{
				transform = FAALMOIFKAC.transform.GetChild(num);
			}
			CNHCGPPJJBC[num] = new LMDKLFMOGEB(transform);
			CNHCGPPJJBC[num].AGBIEHDPONB(jPBAHHONBPO);
			CNHCGPPJJBC[num].AGHHMENBCAK(IDJOLHPECMD: true);
			num++;
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		IDGJLKCJKIE.JJKNCOLEFOO?.Invoke();
	}

	[CompilerGenerated]
	private void CMGOJNBDHEA(GameObject PJIBLJBPEAO)
	{
		KOOIJIFDHPC();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(AHPKDCHMMLK.gameObject).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIControlRoomDispatchSettlementPanel);
		};
		ButtonEventTriggerListener.GMBACJEEACH(OEBBOMKBAPE.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			KOOIJIFDHPC();
		};
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void KOOIJIFDHPC()
	{
		KHKJHBJFNJL CS_0024_003C_003E8__locals8 = new KHKJHBJFNJL();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.disPatchCount = 0;
		DLODMMBEMDK(NGADOECMJMP: false);
		foreach (KeyValuePair<uint, List<uint>> item in CFMBBPBGFEP)
		{
			Singleton<MAIACLPCDLN>.Instance.JHFGPIKHCJD(item.Key, item.Value, (int no) =>
			{
				if (no == -1000001)
				{
					CS_0024_003C_003E8__locals8.disPatchCount++;
					if (CS_0024_003C_003E8__locals8.disPatchCount == CS_0024_003C_003E8__locals8._003C_003E4__this.CFMBBPBGFEP.Count)
					{
						CS_0024_003C_003E8__locals8._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
						KHKGLKPGKBJ.MGPIDFNAHJN lCHDHKPOFMB = new KHKGLKPGKBJ.MGPIDFNAHJN
						{
							DPNKEELNENO = HOMJKCMHFCE.OEFJKLGKDEC(400047),
							FLENMJFHPKK = () =>
							{
								CS_0024_003C_003E8__locals8._003C_003E4__this.OBBAHOMKLNP();
							}
						};
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlRoomAssessTipsDialog, lCHDHKPOFMB);
					}
				}
				else
				{
					CS_0024_003C_003E8__locals8._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
				}
			});
		}
	}

	public BOFNDGHBIFK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		IDGJLKCJKIE = BLBAOLKJKLI.CEGOMBCLFEM as BLDLHGJONNI;
		CFMBBPBGFEP = new Dictionary<uint, List<uint>>();
		foreach (KeyValuePair<uint, GJGNLALBAMG> item in IDGJLKCJKIE.BJLHBOGENFC)
		{
			RepeatedField<uint> collection = item.Value.AJIKNEKEDEB.MBKDIPHKEFF;
			List<uint> list = new List<uint>();
			list.AddRange(collection);
			CFMBBPBGFEP.Add(item.Key, list);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
		HBPKEFNHFNF();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (IDGJLKCJKIE.JLFAEEENNAB)
		{
			KOOIJIFDHPC();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		OEBBOMKBAPE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnAgain");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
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
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;

public class BLDMLMLCDJM : IDFDOGBMKJG
{
	public struct IADHEJDBBCI
	{
		public int GMOHMDLLOMJ;

		public float BKAHDCCPEHL;

		public int EPDGPNPGJNM;

		public int PBMMEFLFCEK;

		public int DCLPHKFJKKP
		{
			get
			{
				return EPDGPNPGJNM;
			}
			set
			{
				EPDGPNPGJNM = value;
			}
		}
	}

	private IADHEJDBBCI LBMNHGJBMAN;

	private unsafe void FEFBEDJLMIM()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_003a: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)((sbyte[])/*Error near IL_0004: Stack underflow*/)[(short)/*Error near IL_0003: Stack underflow*/])
			{
				_ = *(int*)(nint)/*Error near IL_0007: Stack underflow*/;
				/*Error near IL_0007: Unknown opcode: 0xF6*/;
			}
			if ((int)/*Error near IL_003c: Stack underflow*/ <= (int)checked((short)/*Error near IL_003a: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0041: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0043: Stack underflow*/ > /*Error near IL_0043: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
		if (/*Error near IL_001d: Stack underflow*/ != /*Error near IL_001d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_001d: Unknown opcode: 0x24*/;
	}

	public override EAHFCLCHNPL.PDGBGJBODJB IBAJPAAAHLK()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override bool OEMJMBAPGAO()
	{
		if (LBMNHGJBMAN.GMOHMDLLOMJ != -1)
		{
			MNOONDPPABB(LBMNHGJBMAN.GMOHMDLLOMJ);
			if (Time.realtimeSinceStartup - LBMNHGJBMAN.BKAHDCCPEHL > 2f)
			{
				LBMNHGJBMAN.GMOHMDLLOMJ = -1;
			}
			return NGHOHKKMNAK != null;
		}
		if (PJEMKGCDFIG())
		{
			return true;
		}
		MDOEPDEILIN.mSuperGrid.ACJOBJIEFBO();
		if (MDOEPDEILIN.mSuperGrid.NBLENEFDOAL(0) == null)
		{
			MDOEPDEILIN.mSuperGrid.CHMBEHKCGJE(0);
			MDOEPDEILIN.mSuperGrid.HCGEOCMKBIB();
			return false;
		}
		LoopGridViewItem component = MDOEPDEILIN.mSuperGrid.NBLENEFDOAL(0).GetComponent<LoopGridViewItem>();
		if (component == null)
		{
			return false;
		}
		if (!MDOEPDEILIN.selectableHook.TryGetValue(component, out var value))
		{
			value = OCJLLDCGKIE(component);
		}
		if (value == null)
		{
			return false;
		}
		LBMNHGJBMAN.DCLPHKFJKKP = 0;
		HPLJKFPDDLE(value);
		return NGHOHKKMNAK != null;
	}

	private void GICJEMDACEI(LoopGridViewItem AOHGOJKEFLE)
	{
	}

	public override void IFDOLALENLD()
	{
		LBMNHGJBMAN.GMOHMDLLOMJ = -1;
		BFDEPMFKDGP = null;
	}

	public override void AFKAKMADGHJ()
	{
		MDOEPDEILIN.scrollRect = MDOEPDEILIN.mSuperGrid.KEDAMGPDDGJ()?.JCDPLPCPPDA;
		MDOEPDEILIN.mSuperGrid.GCCDNBOHKMK += MNOONDPPABB;
		MDOEPDEILIN.mSuperGrid.CGECMKLPJAO += FPNGEMBBPPJ;
		MDOEPDEILIN.mSuperGrid.NMECDPIEDPL += CKIKPJHJDEI;
		MDOEPDEILIN.mSuperGrid.KDNAGCJIADK += FEFBEDJLMIM;
		MDOEPDEILIN.mSuperGrid.LHHHPBKIBJF += GICJEMDACEI;
	}

	private void CKIKPJHJDEI()
	{
		if (LBMNHGJBMAN.DCLPHKFJKKP != -1)
		{
			MNOONDPPABB(LBMNHGJBMAN.DCLPHKFJKKP);
		}
	}

	public override bool CIOHBKBLNPK(MonoBehaviour MMMFCJKPJBP, int JINOKPDFADM, int HIHDCPBDGDB)
	{
		bool flag = false;
		if (MMMFCJKPJBP != null)
		{
			if (NGHOHKKMNAK is HIDInputBindPage && MMMFCJKPJBP != null && !(MMMFCJKPJBP is HIDInputBindPage))
			{
				return false;
			}
			flag = ((!(MMMFCJKPJBP is JOEAEEGDMCB jOEAEEGDMCB)) ? (MMMFCJKPJBP.GetComponentInParent<JOEAEEGDMCB>() == BHHDFGNPJGE) : (MMMFCJKPJBP.transform.parent.GetComponentInParent<JOEAEEGDMCB>() == BHHDFGNPJGE && jOEAEEGDMCB.PGMDNKJMHNG()));
		}
		if ((MMMFCJKPJBP != null && MMMFCJKPJBP != NGHOHKKMNAK) & flag)
		{
			bool flag2 = false;
			if (MDOEPDEILIN.reverseHook.TryGetValue(MMMFCJKPJBP, out var value))
			{
				if (value == null)
				{
					MDOEPDEILIN.reverseHook.Remove(MMMFCJKPJBP);
				}
				else
				{
					flag2 = true;
				}
			}
			if (!flag2)
			{
				value = MMMFCJKPJBP.GetComponentInParent<LoopGridViewItem>();
				if (value != null)
				{
					flag2 = true;
					MDOEPDEILIN.reverseHook.Add(MMMFCJKPJBP, value);
					if (MDOEPDEILIN.selectableHook.ContainsKey(value))
					{
						MDOEPDEILIN.selectableHook.set_Item(value, MMMFCJKPJBP);
					}
					else
					{
						MDOEPDEILIN.selectableHook.Add(value, MMMFCJKPJBP);
					}
				}
			}
			if (!flag2 || !value.GHBBPPICJHA)
			{
				return false;
			}
			LBMNHGJBMAN.DCLPHKFJKKP = MDOEPDEILIN.reverseHook.get_Item(MMMFCJKPJBP).CKBCDPFIMLH;
			HPLJKFPDDLE(MMMFCJKPJBP);
			return true;
		}
		if (MMMFCJKPJBP == null)
		{
			if (NGHOHKKMNAK is KDEBPFHJBLK kDEBPFHJBLK)
			{
				kDEBPFHJBLK.ENDKKJFALOP(JINOKPDFADM, HIHDCPBDGDB);
				return true;
			}
			return ONBCMGJJBOG(JINOKPDFADM, HIHDCPBDGDB);
		}
		return false;
	}

	private void MNOONDPPABB(int JFDBEBMJNEE)
	{
		if (!BHHDFGNPJGE.InUse)
		{
			return;
		}
		if (JFDBEBMJNEE != -1)
		{
			LBMNHGJBMAN.GMOHMDLLOMJ = JFDBEBMJNEE;
			LBMNHGJBMAN.DCLPHKFJKKP = JFDBEBMJNEE;
			LoopGridViewItem loopGridViewItem = MDOEPDEILIN.mSuperGrid.LKJODPPBHEN(JFDBEBMJNEE);
			if (loopGridViewItem != null && loopGridViewItem.gameObject != null && LBMNHGJBMAN.PBMMEFLFCEK != Time.frameCount)
			{
				LBMNHGJBMAN.GMOHMDLLOMJ = -1;
				MonoBehaviour oIAPNLFMIFI = OCJLLDCGKIE(loopGridViewItem);
				HPLJKFPDDLE(oIAPNLFMIFI);
			}
			else
			{
				LBMNHGJBMAN.BKAHDCCPEHL = Time.realtimeSinceStartup;
			}
		}
		else if (LBMNHGJBMAN.GMOHMDLLOMJ != -1)
		{
			LoopGridViewItem loopGridViewItem2 = MDOEPDEILIN.mSuperGrid.LKJODPPBHEN(LBMNHGJBMAN.GMOHMDLLOMJ);
			if (loopGridViewItem2 != null && loopGridViewItem2.gameObject != null)
			{
				MonoBehaviour oIAPNLFMIFI2 = OCJLLDCGKIE(loopGridViewItem2);
				HPLJKFPDDLE(oIAPNLFMIFI2);
			}
			LBMNHGJBMAN.GMOHMDLLOMJ = -1;
		}
		else
		{
			LoopGridViewItem loopGridViewItem3 = MDOEPDEILIN.mSuperGrid.LKJODPPBHEN(LBMNHGJBMAN.DCLPHKFJKKP);
			if (loopGridViewItem3 != null && loopGridViewItem3.gameObject != null)
			{
				MonoBehaviour oIAPNLFMIFI3 = OCJLLDCGKIE(loopGridViewItem3);
				HPLJKFPDDLE(oIAPNLFMIFI3);
			}
			else
			{
				OEMJMBAPGAO();
			}
		}
	}

	public override bool MNCIHCNFOFJ()
	{
		int num = MDOEPDEILIN.mSuperGrid.NDHGHLJMJKB;
		if (num > 0)
		{
			MDOEPDEILIN.mSuperGrid.CHMBEHKCGJE(num - 1);
			MDOEPDEILIN.mSuperGrid.HCGEOCMKBIB();
			return true;
		}
		return false;
	}

	private MonoBehaviour OCJLLDCGKIE(LoopGridViewItem BPNAMLNEDMJ)
	{
		MonoBehaviour monoBehaviour = null;
		HIDInputBindPage component = BPNAMLNEDMJ.gameObject.GetComponent<HIDInputBindPage>();
		monoBehaviour = ((!(component != null) || component.ActiveMode != CHPMMABNCFI.NavigableGrid) ? ((MonoBehaviour)BPNAMLNEDMJ.GetComponentInChildren<Selectable>()) : ((MonoBehaviour)component));
		if (monoBehaviour != null)
		{
			bool flag = false;
			if (MDOEPDEILIN.reverseHook.TryGetValue(monoBehaviour, out var value))
			{
				if (value == null)
				{
					MDOEPDEILIN.reverseHook.Remove(monoBehaviour);
				}
				else
				{
					flag = true;
				}
			}
			if (!flag && BPNAMLNEDMJ != null)
			{
				MDOEPDEILIN.reverseHook.Add(monoBehaviour, BPNAMLNEDMJ);
				if (MDOEPDEILIN.selectableHook.ContainsKey(BPNAMLNEDMJ))
				{
					MDOEPDEILIN.selectableHook.set_Item(BPNAMLNEDMJ, monoBehaviour);
				}
				else
				{
					MDOEPDEILIN.selectableHook.Add(BPNAMLNEDMJ, monoBehaviour);
				}
			}
		}
		return monoBehaviour;
	}

	private unsafe bool ONBCMGJJBOG(int JINOKPDFADM, int HIHDCPBDGDB)
	{
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0004: Invalid comparison between Unknown and F4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got I4
		//IL_0045: Invalid comparison between Unknown and F4
		//IL_009d: Invalid comparison between Unknown and I4
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		//IL_008b: Invalid comparison between Unknown and F4
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got I4
		//IL_0045: Invalid comparison between Unknown and F4
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Invalid comparison between Unknown and I4
		//IL_0051: Invalid comparison between Unknown and F8
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Invalid comparison between Unknown and I4
		//IL_0080->IL008b: Incompatible stack heights: 0 vs 1
		//IL_0097->IL0097: Incompatible stack heights: 1 vs 0
		//IL_00ae->IL00ae: Incompatible stack heights: 1 vs 0
		_003F val;
		float num;
		double num2;
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
			if ((float)/*Error near IL_0006: Stack underflow*/ == ((float[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
			{
				_ = 1.5392410403635198E-50;
				/*Error near IL_000f: Invalid branch target*/;
			}
			if (/*Error near IL_0040: Stack underflow*/ <= /*Error near IL_0040: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0042: Stack underflow*/ < /*Error near IL_0042: Stack underflow*/)
			{
				goto IL_0067;
			}
			Unsafe.Write((void*)(nint)/*Error near IL_0044: Stack underflow*/, (object)7);
			if ((float)/*Error near IL_0047: Stack underflow*/ == ((float[])/*Error near IL_0045: Stack underflow*/)[/*Error near IL_0045: Stack underflow*/])
			{
				goto IL_0047;
			}
		}
		else
		{
			if ((int)/*Error near IL_0022: Stack underflow*/ > (int)((short[])/*Error near IL_0020: Stack underflow*/)[/*Error near IL_0020: Stack underflow*/])
			{
				if (((long[])/*Error near IL_0062: Stack underflow*/)[/*Error near IL_0061: Stack underflow*/ | /*Error near IL_0061: Stack underflow*/] != 0L)
				{
					/*Error: Invalid branch target*/;
				}
				goto IL_0067;
			}
			if (/*Error near IL_0027: Stack underflow*/ > /*Error near IL_0027: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_002c: Stack underflow*/ == /*Error near IL_002c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_002e: Stack underflow*/ != /*Error near IL_002e: Stack underflow*/)
			{
				if (/*Error near IL_006a: Stack underflow*/ == /*Error near IL_006a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_006c: Stack underflow*/ != 0)
				{
					val = /*Error near IL_006d: Stack underflow*/+ /*Error near IL_006d: Stack underflow*/;
					goto IL_006d;
				}
				if ((int)/*Error near IL_0082: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0088: Stack underflow*/ < /*Error near IL_0083: Stack underflow*/% /*Error near IL_0083: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				num = ((float[])/*Error near IL_008b: Stack underflow*/)[(float)(/*Error near IL_0089: Stack underflow*/ + /*Error near IL_0089: Stack underflow*/)];
				goto IL_008b;
			}
			if ((int)/*Error near IL_0033: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0035: Stack underflow*/ > /*Error near IL_0035: Stack underflow*/)
			{
				if (/*Error near IL_0068: Stack underflow*/ == /*Error near IL_0068: Stack underflow*/|| /*Error near IL_006b: Stack underflow*/>= /*Error near IL_0068: Stack underflow*/)
				{
					goto IL_006b;
				}
				goto IL_0097;
			}
			if (/*Error near IL_0037: Stack underflow*/ > /*Error near IL_0037: Stack underflow*/)
			{
				if ((int)((float[])/*Error near IL_004b: Stack underflow*/)[/*Error near IL_004b: Stack underflow*/] != 0)
				{
					/*Error: Invalid branch target*/;
				}
				num2 = ((double[])/*Error near IL_0051: Stack underflow*/)[/*Error near IL_0051: Stack underflow*/];
				goto IL_0051;
			}
			if ((int)/*Error near IL_003c: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0041: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			Unsafe.Write((void*)(nint)/*Error near IL_0041: Stack underflow*/, (object)7);
			if ((float)/*Error near IL_0047: Stack underflow*/ == ((float[])/*Error near IL_0045: Stack underflow*/)[/*Error near IL_0045: Stack underflow*/])
			{
				goto IL_0047;
			}
		}
		goto IL_007c;
		IL_006d:
		if ((int)/*Error near IL_0070: Stack underflow*/ <= (int)((short[])/*Error near IL_006e: Stack underflow*/)[val])
		{
			if (/*Error near IL_0075: Stack underflow*/ == /*Error near IL_0075: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0077: Stack underflow*/ >= /*Error near IL_0077: Stack underflow*/)
			{
				*(_003F*)(nint)/*Error near IL_0078: Stack underflow*/ = /*Error near IL_0078: Stack underflow*/;
				*(_003F*)(nint)/*Error near IL_0079: Stack underflow*/ = /*Error near IL_0079: Stack underflow*/;
				if ((int)/*Error near IL_007c: Stack underflow*/ > (int)((sbyte[])/*Error near IL_007a: Stack underflow*/)[/*Error near IL_007a: Stack underflow*/])
				{
					goto IL_007c;
				}
				_ = ((sbyte[])/*Error near IL_00ae: Stack underflow*/)[/*Error near IL_00ae: Stack underflow*/];
			}
		}
		goto IL_00ae;
		IL_0047:
		if (/*Error near IL_0049: Stack underflow*/ <= /*Error near IL_0049: Stack underflow*/)
		{
			if ((int)((float[])/*Error near IL_004b: Stack underflow*/)[*(short*)(nint)/*Error near IL_004a: Stack underflow*/] != 0)
			{
				/*Error: Invalid branch target*/;
			}
			num2 = ((double[])/*Error near IL_0051: Stack underflow*/)[/*Error near IL_0051: Stack underflow*/];
			goto IL_0051;
		}
		if (((long[])/*Error near IL_00a3: Stack underflow*/)[/*Error near IL_00a2: Stack underflow*/ - /*Error near IL_00a1: Stack underflow*/% /*Error near IL_00a1: Stack underflow*/] != 0L)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_00ae: Stack underflow*/ >= JINOKPDFADM)
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_00ae;
		IL_0051:
		if ((double)/*Error near IL_0056: Stack underflow*/ == num2)
		{
			/*Error: Invalid branch target*/;
		}
		NEEPHDOAPOP nEEPHDOAPOP = (NEEPHDOAPOP)/*Error near IL_0057: Stack underflow*/;
		if ((int)(~/*Error near IL_0058: Stack underflow*/) != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0062: Stack underflow*/ <= /*Error near IL_0062: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0067: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_0067;
		IL_007c:
		if ((int)/*Error near IL_007c: ldloca 58 (out-of-bounds)*/ != 0)
		{
			if (/*Error near IL_0088: Stack underflow*/ < /*Error near IL_0083: Stack underflow*/% /*Error near IL_0080: ldarga 50 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			num = ((float[])/*Error near IL_008b: Stack underflow*/)[(float)(/*Error near IL_0089: Stack underflow*/ + /*Error near IL_0089: Stack underflow*/)];
		}
		goto IL_008b;
		IL_00ae:
		if (/*Error near IL_00b0: Stack underflow*/ <= /*Error near IL_00b0: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_00b5: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_00b7: Stack underflow*/ <= /*Error near IL_00b7: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_00b7: Read out of bounds.*/;
		IL_0097:
		if (/*Error near IL_009c: Stack underflow*/ == /*Error near IL_009c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_009f: Stack underflow*/ < (int)((sbyte[])/*Error near IL_009d: Stack underflow*/)[/*Error near IL_009d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_00a4: Stack underflow*/ == /*Error near IL_00a4: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_00a9: Stack underflow*/ < /*Error near IL_00a9: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_00ae: Stack underflow*/ >= /*Error near IL_00ae: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_00ae;
		IL_006b:
		val = /*Error near IL_006b: ldloc 88 (out-of-bounds)*/;
		goto IL_006d;
		IL_0067:
		if ((uint)JINOKPDFADM >= (uint)JINOKPDFADM)
		{
			goto IL_006b;
		}
		goto IL_0097;
		IL_008b:
		if ((float)/*Error near IL_0090: Stack underflow*/ == num)
		{
			/*Error: Invalid branch target*/;
		}
		if (nEEPHDOAPOP == NEEPHDOAPOP.Automatic)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((double[])/*Error near IL_0097: Stack underflow*/)[/*Error near IL_0093: Stack underflow*/ % 5];
		goto IL_0097;
	}

	public unsafe override bool NDHADJJPAMN(int JINOKPDFADM, int HIHDCPBDGDB)
	{
		//IL_0020: Invalid comparison between Unknown and I
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I8
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and F4
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_009a: Expected native int or pointer, but got Obj
		//IL_009e: Invalid comparison between Unknown and I4
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Invalid comparison between Unknown and I4
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_00bc: Invalid comparison between Unknown and I4
		//IL_00c9: Invalid comparison between Unknown and I
		//IL_00bc: Invalid comparison between Unknown and I4
		_003F val;
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			if ((long)/*Error near IL_0006: Stack underflow*/ > ((long[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/ & /*Error near IL_0003: Stack underflow*/])
			{
				goto IL_0036;
			}
			if ((int)/*Error near IL_0008: Stack underflow*/ == 0)
			{
				_ = /*Error near IL_0009: Stack underflow*/<< (int)/*Error near IL_0009: Stack underflow*/;
				/*Error near IL_0009: Invalid branch target*/;
			}
			if (((sbyte[])/*Error near IL_0025: Stack underflow*/)[*(float*)(nint)(/*Error near IL_0023: Stack underflow*/ * /*Error near IL_0023: Stack underflow*/)] != 0)
			{
				/*Error: Invalid branch target*/;
			}
			val = /*Error near IL_002b: Stack underflow*/+ /*Error near IL_002b: Stack underflow*/;
		}
		else
		{
			if ((int)/*Error near IL_001f: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0025: Stack underflow*/ == (nint)((IntPtr[])/*Error near IL_0020: Stack underflow*/)[/*Error near IL_0020: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_002a: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			val = /*Error near IL_002b: Stack underflow*/+ /*Error near IL_002b: Stack underflow*/;
		}
		if ((nint)/*Error near IL_0032: Stack underflow*/ == (nint)((IntPtr[])/*Error near IL_002d: Stack underflow*/)[/*Error near IL_002c: Stack underflow*/ + val])
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0033: Stack underflow*/ = /*Error near IL_0033: Stack underflow*/;
		if ((int)/*Error near IL_0036: Stack underflow*/ > (int)((byte[])/*Error near IL_0034: Stack underflow*/)[/*Error near IL_0034: Stack underflow*/])
		{
			goto IL_0036;
		}
		goto IL_006c;
		IL_006c:
		((float[])/*Error near IL_006d: Stack underflow*/)[/*Error near IL_006d: Stack underflow*/] = (float)/*Error near IL_006d: Stack underflow*/;
		if (/*Error near IL_006f: Stack underflow*/ > /*Error near IL_006f: Stack underflow*/)
		{
			if ((int)/*Error near IL_0074: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			goto IL_0074;
		}
		_ = /*Error near IL_00af: Stack underflow*/^ /*Error near IL_00af: Stack underflow*/;
		/*Error near IL_00af: Invalid branch target*/;
		IL_0048:
		if ((int)/*Error near IL_004b: Stack underflow*/ >= (int)((ushort[])/*Error near IL_0049: Stack underflow*/)[/*Error near IL_0049: Stack underflow*/])
		{
			if (/*Error near IL_0050: Stack underflow*/ > /*Error near IL_0050: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((float[])/*Error near IL_0053: Stack underflow*/)[/*Error near IL_0053: Stack underflow*/] = 5f;
			if (/*Error near IL_0055: Stack underflow*/ > /*Error near IL_0055: Stack underflow*/)
			{
				if ((int)/*Error near IL_005a: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				int num;
				if (JINOKPDFADM > -871222985)
				{
					if ((int)/*Error near IL_0065: Stack underflow*/ >= (int)((ushort[])/*Error near IL_0063: Stack underflow*/)[/*Error near IL_0063: Stack underflow*/])
					{
						if (/*Error near IL_006a: Stack underflow*/ > /*Error near IL_006a: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						*(short*)(nint)/*Error near IL_006c: Stack underflow*/ = 5;
						goto IL_006c;
					}
					if (/*Error near IL_00a6: Stack underflow*/ == /*Error near IL_00a6: Stack underflow*/)
					{
						_ = (ulong)/*Error near IL_00a7: Stack underflow*/;
						/*Error near IL_00a7: Unknown opcode: 0xAA*/;
					}
					((object[])/*Error near IL_00b8: Stack underflow*/)[/*Error near IL_00b8: Stack underflow*/] = (object)/*Error near IL_00b8: Stack underflow*/;
					if (/*Error near IL_00ba: Stack underflow*/ != /*Error near IL_00ba: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_00c1: Stack underflow*/ <= 21)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_00c6: Stack underflow*/ <= /*Error near IL_00c6: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					num = 94;
				}
				else
				{
					if (/*Error near IL_00b2: Stack underflow*/ < /*Error near IL_00b2: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (unchecked((nint)null) < 4)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_00bb: Stack underflow*/ <= /*Error near IL_00bb: Stack underflow*/)
					{
						if (/*Error near IL_00df: Stack underflow*/ >= /*Error near IL_00df: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_00e1: Stack underflow*/ >= /*Error near IL_00e1: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_00e3: Stack underflow*/ > /*Error near IL_00e3: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if ((int)/*Error near IL_00e8: Stack underflow*/ != 0)
						{
							/*Error: Invalid branch target*/;
						}
						if ((int)/*Error near IL_00e9: Stack underflow*/ != 0)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_00eb: Stack underflow*/ <= /*Error near IL_00eb: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error: End of method reached without returning.*/;
					}
					if ((int)/*Error near IL_00c1: Stack underflow*/ <= -1)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_00c6: Stack underflow*/ <= /*Error near IL_00c6: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					num = 94;
				}
				if ((nint)/*Error near IL_00ce: Stack underflow*/ == (nint)((IntPtr[])/*Error near IL_00c9: Stack underflow*/)[num])
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_00ce: Invalid branch target*/;
			}
			if ((int)/*Error near IL_00a0: Stack underflow*/ > (int)((byte[])/*Error near IL_009e: Stack underflow*/)[4843557714455045642L])
			{
				goto IL_00a0;
			}
		}
		else
		{
			if (/*Error near IL_008c: Stack underflow*/ == /*Error near IL_008c: Stack underflow*/)
			{
				Unsafe.Read<object>((void*)(nint)/*Error near IL_008d: Stack underflow*/);
				/*Error near IL_008d: Unknown opcode: 0xAA*/;
			}
			if ((int)/*Error near IL_00a0: Stack underflow*/ > (int)((byte[])/*Error near IL_009e: Stack underflow*/)[/*Error near IL_009e: Stack underflow*/])
			{
				goto IL_00a0;
			}
		}
		_ = /*Error near IL_00d2: Stack underflow*/- /*Error near IL_00d2: Stack underflow*/;
		/*Error near IL_00d2: Unknown opcode: 0xCC*/;
		IL_0074:
		if (/*Error near IL_0076: Stack underflow*/ <= /*Error near IL_0076: Stack underflow*/)
		{
			if ((int)/*Error near IL_007b: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			MonoBehaviour monoBehaviour = (MonoBehaviour)/*Error near IL_007c: Stack underflow*/;
			/*Error near IL_007c: Unknown opcode: 0x24*/;
		}
		if (/*Error near IL_00af: Stack underflow*/ == /*Error near IL_00af: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_00af: Invalid branch target*/;
		IL_00a0:
		if (/*Error near IL_00a5: Stack underflow*/ >= /*Error near IL_00a5: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_00a5: ldloc 110 (out-of-bounds)*/;
		/*Error near IL_00a7: Unknown opcode: 0xAA*/;
		IL_0036:
		if ((int)/*Error near IL_003b: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_003d: Stack underflow*/ <= /*Error near IL_003d: Stack underflow*/)
		{
			if (/*Error near IL_003f: Stack underflow*/ >= /*Error near IL_003f: Stack underflow*/)
			{
				if ((int)/*Error near IL_0041: Stack underflow*/ == 0)
				{
					if (!((float)/*Error near IL_0048: Stack underflow*/ <= -38323420f))
					{
						goto IL_0048;
					}
				}
				else if (/*Error near IL_0048: Stack underflow*/ > /*Error near IL_0044: ldloca 204 (out-of-bounds)*/)
				{
					goto IL_0048;
				}
				if (/*Error near IL_0099: Stack underflow*/ >= /*Error near IL_0099: Stack underflow*/)
				{
					/*Error near IL_009a: Not a type handle*/;
				}
				/*Error near IL_00d4: Unknown opcode: 0xCD*/;
			}
			goto IL_0074;
		}
		if (/*Error near IL_0072: Stack underflow*/ >= /*Error near IL_0072: Stack underflow*/)
		{
			_ = 3;
			/*Error near IL_0073: Unknown opcode: 0xCD*/;
		}
		if (/*Error near IL_00a1: Stack underflow*/ > /*Error near IL_00a1: Stack underflow*/)
		{
			_ = /*Error near IL_00a2: Stack underflow*/& /*Error near IL_00a2: Stack underflow*/;
			/*Error near IL_00a2: Unknown opcode: 0xBF*/;
		}
		if (/*Error near IL_00e4: Stack underflow*/ > /*Error near IL_00e4: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_00e6: Stack underflow*/ <= /*Error near IL_00e6: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (((sbyte[])/*Error near IL_00e8: Stack underflow*/)[*(ushort*)(nint)/*Error near IL_00e7: Stack underflow*/] != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_00eb: Stack underflow*/ <= /*Error near IL_00eb: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected override void EANFJGHKCNK()
	{
		LBMNHGJBMAN = default;
		if (MDOEPDEILIN != null && MDOEPDEILIN.mSuperGrid != null)
		{
			MDOEPDEILIN.mSuperGrid.GCCDNBOHKMK -= MNOONDPPABB;
			MDOEPDEILIN.mSuperGrid.CGECMKLPJAO -= FPNGEMBBPPJ;
			MDOEPDEILIN.mSuperGrid.NMECDPIEDPL -= CKIKPJHJDEI;
			MDOEPDEILIN.mSuperGrid.KDNAGCJIADK -= FEFBEDJLMIM;
			MDOEPDEILIN.mSuperGrid.LHHHPBKIBJF -= GICJEMDACEI;
		}
	}

	protected override bool LBJMPKKPCCN(MonoBehaviour IEELGIJIDAL)
	{
		Transform transform = BHHDFGNPJGE.transform;
		Transform transform2 = IEELGIJIDAL.transform;
		if (!(transform2 != transform) || !transform2.IsChildOf(transform))
		{
			return false;
		}
		if (IEELGIJIDAL is Selectable selectable && BHHDFGNPJGE.focusMode == NDLPBGGFIIO.BMIKAFKBLKO.Hover && !MJODOEDNLPK && !selectable.interactable)
		{
			return false;
		}
		bool flag = false;
		if (MDOEPDEILIN.reverseHook.TryGetValue(IEELGIJIDAL, out var value))
		{
			if (value == null)
			{
				MDOEPDEILIN.reverseHook.Remove(IEELGIJIDAL);
			}
			else
			{
				flag = true;
			}
		}
		if (!flag)
		{
			value = IEELGIJIDAL.GetComponentInParent<LoopGridViewItem>();
			if (value != null)
			{
				flag = true;
				MDOEPDEILIN.reverseHook.Add(IEELGIJIDAL, value);
				if (MDOEPDEILIN.selectableHook.ContainsKey(value))
				{
					MDOEPDEILIN.selectableHook.set_Item(value, IEELGIJIDAL);
				}
				else
				{
					MDOEPDEILIN.selectableHook.Add(value, IEELGIJIDAL);
				}
			}
		}
		if (!flag)
		{
			return false;
		}
		if (!value.GHBBPPICJHA)
		{
			return false;
		}
		return true;
	}

	public override LoopGridViewItem OGDIFOLALLN()
	{
		if (NGHOHKKMNAK != null && MDOEPDEILIN.reverseHook.TryGetValue(NGHOHKKMNAK, out var value))
		{
			return value;
		}
		return null;
	}

	public override void BPJPIHBMKKP(Transform CKFNLEDBAAG, bool MJCHDMEICGH = false)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)((double[])/*Error near IL_0006: Stack underflow*/)[(short)/*Error near IL_0005: Stack underflow*/] != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ >= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private unsafe void FPNGEMBBPPJ()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_003a: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)((sbyte[])/*Error near IL_0004: Stack underflow*/)[(short)/*Error near IL_0003: Stack underflow*/])
			{
				_ = *(int*)(nint)/*Error near IL_0007: Stack underflow*/;
				/*Error near IL_0007: Unknown opcode: 0xF6*/;
			}
			if ((int)/*Error near IL_003c: Stack underflow*/ <= (int)checked((short)/*Error near IL_003a: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0041: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0043: Stack underflow*/ > /*Error near IL_0043: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
		if (/*Error near IL_001d: Stack underflow*/ != /*Error near IL_001d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_001d: Unknown opcode: 0x24*/;
	}

	protected override void FAGHHFMMNLH(bool ADONHAJJFOE = false)
	{
		base.FAGHHFMMNLH();
		LBMNHGJBMAN.GMOHMDLLOMJ = -1;
		LBMNHGJBMAN.BKAHDCCPEHL = 0f;
		if (MDOEPDEILIN.mSuperGrid == null)
		{
			MDOEPDEILIN.mSuperGrid = BHHDFGNPJGE.gameObject.GetComponent<SuperGridScrollerController>();
		}
		MDOEPDEILIN.selectableHook = new Dictionary<LoopGridViewItem, MonoBehaviour>();
		MDOEPDEILIN.reverseHook = new Dictionary<MonoBehaviour, LoopGridViewItem>();
	}
}

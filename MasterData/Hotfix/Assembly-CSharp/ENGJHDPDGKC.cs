using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ENGJHDPDGKC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class FEJJDMMPOAE
	{
		public uint GFGAGCCCFNG;

		public int DPNKBFGMDAP = -1;
	}

	private enum OAGOAGJHIJD
	{
		Recipe,
		Produce
	}

	private class KGMHPNHPDHD
	{
		private readonly Image GCLAMIDCKEG;

		private readonly Text ALECGJNLLNK;

		public void PKBKGFGNFBL(uint KOKKEMABOMA, uint CCFNJIAIHMB)
		{
			PKBKGFGNFBL(KOKKEMABOMA, CCFNJIAIHMB, HGDBFLMFMEJ: false);
		}

		private static Transform CAJNLNBHCKM(Transform IIHMKDNGOAA, string LOFOELMBDBM)
		{
			if (IIHMKDNGOAA == null)
			{
				return null;
			}
			if (IIHMKDNGOAA.name == LOFOELMBDBM)
			{
				return IIHMKDNGOAA;
			}
			for (int i = 0; i < IIHMKDNGOAA.childCount; i++)
			{
				Transform transform = CAJNLNBHCKM(IIHMKDNGOAA.GetChild(i), LOFOELMBDBM);
				if (transform != null)
				{
					return transform;
				}
			}
			return null;
		}

		public KGMHPNHPDHD(Transform IIHMKDNGOAA)
		{
			if (!(IIHMKDNGOAA == null))
			{
				IIHMKDNGOAA.KJKHOEOBEPE(JLDANEKNAAH: true);
				Button component = IIHMKDNGOAA.GetComponent<Button>();
				if (component != null)
				{
					component.interactable = false;
				}
				Transform transform = CAJNLNBHCKM(IIHMKDNGOAA, "Img_Icon");
				Transform transform2 = CAJNLNBHCKM(IIHMKDNGOAA, "Text_Num");
				if (transform != null)
				{
					GCLAMIDCKEG = transform.GetComponent<Image>();
				}
				if (transform2 != null)
				{
					ALECGJNLLNK = transform2.GetComponent<Text>();
				}
			}
		}

		public void PKBKGFGNFBL(uint KOKKEMABOMA, uint CCFNJIAIHMB, bool HGDBFLMFMEJ)
		{
			GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(KOKKEMABOMA));
			if (HGDBFLMFMEJ)
			{
				ALECGJNLLNK.IADCEMBKBHK($"<color=#FF6637>{CCFNJIAIHMB}</color>");
			}
			else
			{
				ALECGJNLLNK.IADCEMBKBHK(CCFNJIAIHMB.ToString());
			}
		}
	}

	[CompilerGenerated]
	private sealed class OFAIPICLOAG
	{
		public ENGJHDPDGKC _003C_003E4__this;

		public uint slotIndex;

		public uint recipeId;

		public uint craftCount;

		public Action<Action> _003C_003E9__1;

		public Action _003C_003E9__2;

		internal void HCPHCDHGHEN()
		{
			_003C_003E4__this.JAJDCPANEDC(DOPNDNCHIAB: true);
		}

		internal void ILIOJCLJDBF(int ret)
		{
			if (ret != -1000001)
			{
				return;
			}
			_003C_003E4__this.JAJDCPANEDC(DOPNDNCHIAB: false);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(MHJIIPMGNOD.PGOLDNCBFOK((Action close) =>
			{
				KPLAPAEKPGB CS_0024_003C_003E8__locals4 = new KPLAPAEKPGB();
				CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1 = this;
				CS_0024_003C_003E8__locals4.close = close;
				Singleton<MHJIIPMGNOD>.Instance.HOKCELLBIOB(_003C_003E4__this.AIHEPMBNIJA, slotIndex, recipeId, craftCount, (int againRet) =>
				{
					if (againRet == -1000001)
					{
						CS_0024_003C_003E8__locals4.close?.Invoke();
						CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1._003C_003E4__this.ANKGKGKDJEC();
					}
				});
			}, () =>
			{
				_003C_003E4__this.JAJDCPANEDC(DOPNDNCHIAB: true);
			}));
			_003C_003E4__this.ANKGKGKDJEC();
		}

		public OFAIPICLOAG()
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

		internal void NOCHKDHHHBA(Action close)
		{
			KPLAPAEKPGB CS_0024_003C_003E8__locals4 = new KPLAPAEKPGB();
			CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals4.close = close;
			Singleton<MHJIIPMGNOD>.Instance.HOKCELLBIOB(_003C_003E4__this.AIHEPMBNIJA, slotIndex, recipeId, craftCount, (int againRet) =>
			{
				if (againRet == -1000001)
				{
					CS_0024_003C_003E8__locals4.close?.Invoke();
					CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1._003C_003E4__this.ANKGKGKDJEC();
				}
			});
		}
	}

	[CompilerGenerated]
	private sealed class KPLAPAEKPGB
	{
		public Action close;

		public OFAIPICLOAG CS_0024_003C_003E8__locals1;

		public KPLAPAEKPGB()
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

		internal void AKHEEPDOGFJ(int againRet)
		{
			if (againRet == -1000001)
			{
				close?.Invoke();
				CS_0024_003C_003E8__locals1._003C_003E4__this.ANKGKGKDJEC();
			}
		}
	}

	[CompilerGenerated]
	private sealed class KJFJKGEFKMP
	{
		public ENGJHDPDGKC _003C_003E4__this;

		public uint slotIndex;

		public uint fastNeedCount;

		internal void FPKBOBOKDDB()
		{
			_003C_003E4__this.DGINEMPPEAC(slotIndex, fastNeedCount);
		}

		public KJFJKGEFKMP()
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
	private sealed class AINJGDDDMNG
	{
		public uint needAtStart;

		public KJFJKGEFKMP CS_0024_003C_003E8__locals1;

		public AINJGDDDMNG()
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

		internal bool FIPIKCNDAJC()
		{
			return CS_0024_003C_003E8__locals1._003C_003E4__this.JJNAMKPIEKK(CS_0024_003C_003E8__locals1.slotIndex, needAtStart);
		}
	}

	[CompilerGenerated]
	private sealed class PFLBAAPNKBF
	{
		public ENGJHDPDGKC _003C_003E4__this;

		public uint slotIndex;

		public uint needAtStart;

		public uint fastNeedCount;

		internal void OIIAMOJHHEO()
		{
			_003C_003E4__this.DGINEMPPEAC(slotIndex, fastNeedCount);
		}

		internal bool IPEEBNFFCJB()
		{
			return _003C_003E4__this.JJNAMKPIEKK(slotIndex, needAtStart);
		}

		public PFLBAAPNKBF()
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
	private sealed class GGIKFKNPGBK
	{
		public ENGJHDPDGKC _003C_003E4__this;

		public uint slotIndex;

		public bool coverAll;

		public GGIKFKNPGBK()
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

		internal void MDFNBDJODCK(int ret)
		{
			if (ret == -1000001)
			{
				_003C_003E4__this.OIGNMNIONHH();
				long num = _003C_003E4__this.COJLFFBFADN(slotIndex);
				if ((num <= 0 || (coverAll && num <= 1)) && Singleton<MHJIIPMGNOD>.Instance.LJJHEOOGLID(_003C_003E4__this.AIHEPMBNIJA, slotIndex) && _003C_003E4__this.BBLPFOBLJDB(slotIndex, out var MAHPLAAOBNC, out var HHPGPDFHFCE))
				{
					_003C_003E4__this.NGFLMAINCMK(slotIndex, MAHPLAAOBNC, HHPGPDFHFCE);
				}
				else
				{
					_003C_003E4__this.OLJCGJECDMJ(slotIndex);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class CMMMAEEAGDK
	{
		public ENGJHDPDGKC _003C_003E4__this;

		public uint recipeId;

		public uint craftCount;

		public int slotIndex;

		public CMMMAEEAGDK()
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

		internal void MDMPFHADMNN()
		{
			_003C_003E4__this.DKBEMNDCLKE(recipeId, craftCount, slotIndex);
		}
	}

	[CompilerGenerated]
	private sealed class NANEDAOMGFN
	{
		public ENGJHDPDGKC _003C_003E4__this;

		public uint recipeId;

		public uint craftCount;

		public int slotIndex;

		internal void DOENMAIHLCA()
		{
			_003C_003E4__this.GAKHKLOLAHP(recipeId, craftCount, slotIndex);
		}

		public NANEDAOMGFN()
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
	private sealed class EMMHGNJKMDA
	{
		public ENGJHDPDGKC _003C_003E4__this;

		public uint recipeId;

		public uint craftCount;

		public int slotIndex;

		public EMMHGNJKMDA()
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

		internal void KELJHPBJKKC()
		{
			_003C_003E4__this.GAKHKLOLAHP(recipeId, craftCount, slotIndex);
		}
	}

	[CompilerGenerated]
	private sealed class CHGKIFJKGOL
	{
		public ENGJHDPDGKC _003C_003E4__this;

		public int slotIndex;

		public uint recipeId;

		public uint craftCount;

		public Action<Action> _003C_003E9__1;

		public Action _003C_003E9__2;

		internal void ICBOGHPAECK()
		{
			_003C_003E4__this.JAJDCPANEDC(DOPNDNCHIAB: true);
		}

		internal void DCOBKOCIEFN(int ret)
		{
			if (ret != -1000001)
			{
				return;
			}
			_003C_003E4__this.ACKMFHHPIBL();
			_003C_003E4__this.JAJDCPANEDC(DOPNDNCHIAB: false);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(MHJIIPMGNOD.PGOLDNCBFOK((Action close) =>
			{
				GJCNLALKGJC CS_0024_003C_003E8__locals5 = new GJCNLALKGJC();
				CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1 = this;
				CS_0024_003C_003E8__locals5.close = close;
				Singleton<MHJIIPMGNOD>.Instance.HOKCELLBIOB(_003C_003E4__this.AIHEPMBNIJA, (uint)slotIndex, recipeId, craftCount, (int againRet) =>
				{
					if (againRet == -1000001)
					{
						CS_0024_003C_003E8__locals5.close?.Invoke();
						CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1._003C_003E4__this.NMJLIDAOPGD(CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1.recipeId);
					}
				});
			}, () =>
			{
				_003C_003E4__this.JAJDCPANEDC(DOPNDNCHIAB: true);
			}));
			_003C_003E4__this.NMJLIDAOPGD(recipeId);
		}

		internal void BODCIGLMDOG(Action close)
		{
			GJCNLALKGJC CS_0024_003C_003E8__locals5 = new GJCNLALKGJC();
			CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals5.close = close;
			Singleton<MHJIIPMGNOD>.Instance.HOKCELLBIOB(_003C_003E4__this.AIHEPMBNIJA, (uint)slotIndex, recipeId, craftCount, (int againRet) =>
			{
				if (againRet == -1000001)
				{
					CS_0024_003C_003E8__locals5.close?.Invoke();
					CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1._003C_003E4__this.NMJLIDAOPGD(CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1.recipeId);
				}
			});
		}

		public CHGKIFJKGOL()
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
	private sealed class GJCNLALKGJC
	{
		public Action close;

		public CHGKIFJKGOL CS_0024_003C_003E8__locals1;

		public GJCNLALKGJC()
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

		internal void FCHOLAHIAJD(int againRet)
		{
			if (againRet == -1000001)
			{
				close?.Invoke();
				CS_0024_003C_003E8__locals1._003C_003E4__this.NMJLIDAOPGD(CS_0024_003C_003E8__locals1.recipeId);
			}
		}
	}

	[CompilerGenerated]
	private sealed class FDJJOLFBDFD
	{
		public ENGJHDPDGKC _003C_003E4__this;

		public uint recipeId;

		public uint craftCount;

		public int slotIndex;

		public FDJJOLFBDFD()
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

		internal void LKHOAIPEMFF()
		{
			_003C_003E4__this.HNMEHHCDMIP(recipeId, craftCount, slotIndex);
		}
	}

	[CompilerGenerated]
	private sealed class FNECGBMEMNA
	{
		public ENGJHDPDGKC _003C_003E4__this;

		public uint recipeId;

		public FNECGBMEMNA()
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

		internal void BKHAADPNBHD(int ret)
		{
			if (ret == -1000001)
			{
				_003C_003E4__this.ACKMFHHPIBL();
				_003C_003E4__this.BPMNMNPLFCA(recipeId);
				_003C_003E4__this.PEFHKMFGPMB();
				if (_003C_003E4__this.OPOCLCKCECG == OAGOAGJHIJD.Produce)
				{
					_003C_003E4__this.ANKGKGKDJEC();
					return;
				}
				_003C_003E4__this.PKMMCDDABCI(recipeId);
				_003C_003E4__this.NCLPLKOJENM();
			}
		}
	}

	[CompilerGenerated]
	private sealed class PINFALAFGPD
	{
		public bool anyJustFinished;

		public ENGJHDPDGKC _003C_003E4__this;

		public PINFALAFGPD()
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
	private sealed class PHGOLLJPDAN
	{
		public int itemIndex;

		public GJHAFBDILAB item;

		public PINFALAFGPD CS_0024_003C_003E8__locals1;

		public PHGOLLJPDAN()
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

		internal void IIIKCFPCBMO()
		{
			CS_0024_003C_003E8__locals1.anyJustFinished = true;
			if (CS_0024_003C_003E8__locals1._003C_003E4__this.FNABKCDNAAD == itemIndex)
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.KCBEMAEHEBH(item);
			}
		}
	}

	[CompilerGenerated]
	private sealed class EIKFEGMCENK
	{
		public uint itemId;

		public int needCount;

		public ENGJHDPDGKC _003C_003E4__this;

		public EIKFEGMCENK()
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

		internal void IILLKBACGGB(CBCGPNPIKAL _)
		{
			DBFKBDDGAPK CS_0024_003C_003E8__locals10 = new DBFKBDDGAPK();
			CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals10.currentRecipeId = _003C_003E4__this.NFJKJMEOMND();
			List<ulong> value = null;
			if (_003C_003E4__this.OOELPPKKOJC == CS_0024_003C_003E8__locals10.currentRecipeId)
			{
				_003C_003E4__this.AHNHIOCMPAI.TryGetValue(itemId, out value);
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESScienceComposeEquipChooseDialog, new DDMKOEDEEMA.AKJFBHIEOCD
			{
				KOKKEMABOMA = itemId,
				CLAJAFLEIKJ = needCount,
				FOOHLJKFGOH = value,
				FFEFOLFDGBN = (List<ulong> uuids) =>
				{
					if (CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.OOELPPKKOJC != CS_0024_003C_003E8__locals10.currentRecipeId)
					{
						CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.AHNHIOCMPAI.Clear();
						CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.OOELPPKKOJC = CS_0024_003C_003E8__locals10.currentRecipeId;
					}
					CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.AHNHIOCMPAI.set_Item(CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1.itemId, uuids);
				}
			});
		}
	}

	[CompilerGenerated]
	private sealed class DBFKBDDGAPK
	{
		public uint currentRecipeId;

		public EIKFEGMCENK CS_0024_003C_003E8__locals1;

		public DBFKBDDGAPK()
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

		internal void BMLNIOKFBDF(List<ulong> uuids)
		{
			if (CS_0024_003C_003E8__locals1._003C_003E4__this.OOELPPKKOJC != currentRecipeId)
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.AHNHIOCMPAI.Clear();
				CS_0024_003C_003E8__locals1._003C_003E4__this.OOELPPKKOJC = currentRecipeId;
			}
			CS_0024_003C_003E8__locals1._003C_003E4__this.AHNHIOCMPAI.set_Item(CS_0024_003C_003E8__locals1.itemId, uuids);
		}
	}

	private uint AIHEPMBNIJA;

	private OAGOAGJHIJD OPOCLCKCECG;

	private uint BCLIEEBGNBB;

	private List<uint> PEFLGPLOBNH = new List<uint>();

	private List<uint> ALEKOPLBOKO = new List<uint>();

	private int OILHKLLCFED;

	private int FNABKCDNAAD = -1;

	private uint BNCIBMDOKLB;

	private int HIEEGJFFPKD = -1;

	private int GNIKGDDNDFE = -1;

	private List<EIMAIKOFJIM> OPDGBAONPKL = new List<EIMAIKOFJIM>();

	private GJHAFBDILAB JCILLBANAAJ;

	private ComScreenItemV2ESScienceCompose BLHKGHIELEL;

	private AJKNCHEJGEA CLDDHKKPGKD;

	private bool OABCMEOKPJH;

	private int GKPNDCGCMFJ = 1;

	private int FEMNCKLMFDF = -1;

	private uint OOELPPKKOJC;

	private readonly Dictionary<uint, List<ulong>> AHNHIOCMPAI = new Dictionary<uint, List<ulong>>();

	private int KHLHMOAANEF = 1;

	private long IPFDMHIGGFF = -1L;

	private uint DMLHBKGBCOD;

	private const string KHOENBEBOBF = "ESScienceComposeUseDiamond";

	private bool GOFIIJMCNNF;

	private int AFJPOHKIGBL = -1;

	private int LBOEINPJGIM = 1;

	private int HPCOEFABCCH = -1;

	private int GFJMHKJOILF = 1;

	private bool CIAHJGFAOHN;

	private bool DJFCKAILNAL;

	private const string DMAPHCEDNNK = "ESScienceComposeQueueSpeedDiamond";

	private const string JOMGOEKEDAI = "ESScienceComposeQuickDiamond";

	private bool JNNJNBEFOIF;

	private const int KNNGHPAEFIM = 9701052;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private ScrollListChild FAALMOIFKAC;

	private Image DEAACEKKILK;

	private Text MDPHBEDHNFI;

	private Text IOLBCLBJONE;

	private Image GCLAMIDCKEG;

	private Text EPOJBJHJILL;

	private ScrollListChild LLKJNOPPFOK;

	private GFButton PKBFCEKHDCG;

	private GFButton GCBDCMNPMKK;

	private RectTransform NFKIDPLLFGA;

	private RectTransform KCLJHJBGHGG;

	private GFButton NAOJFEMEPIJ;

	private Text ALECGJNLLNK;

	private Text FAOBAFHICII;

	private Text OPKDOIKJPGK;

	private GFButton KPDLMCEPOBE;

	private GFButton PPCOHPNHNEA;

	private GFButton GEAFCHMAKOJ;

	private GFButton JFIFCCPHLEC;

	private Slider LCPCCHBPKFC;

	private ScrollListChild NLHOOFIKMGM;

	private Image NMFOIMIPLOG;

	private Text JHCIEFBJLGH;

	private RectTransform OHCDKHGNNFM;

	private Text AEAEMNGPIFA;

	private RectTransform MBMCIEDOFJP;

	private RectTransform DPNHKBFFPDN;

	private RectTransform GNKBEFFADIE;

	private Slider OONEBGHJFBO;

	private Text BNKGODPBAEC;

	private Button AIOCOLFELLP;

	private Button BLPMGMOFFJG;

	private GFButton JBJAAEBAGMJ;

	private Text KCAABJFCMHF;

	private Button GLJLECKEDLM;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Button MDOKDHOMPNJ;

	private ScrollListChild EIOLKJPFNDD;

	private RectTransform HCLKAEMHKOC;

	private Text JBCDNAGKMMF;

	private RectTransform HDNOCBKKKCH;

	private Text AGBDGKCMOPP;

	private Animator KNLOEPNJDIK;

	private ScrollListChild NHEMILNGKEG;

	private Button LKIFGAKLMPM;

	private Button PPOHJLACNOI;

	private Button HBGJGFFBIHF;

	private Button CGABIOMMAAM;

	private Image CCFCKOEBGHH;

	private Text PKADFMDEIIM;

	private Text CFOALFBLFGE;

	private GFButton FAAMEJDELJD;

	private GFButton GBAHKAHKALP;

	private GFButton DDBAIKKGJBO;

	private GFButton COMDFLJNPNM;

	private Slider KKGOLJHFAPN;

	private RectTransform FBBEOPFAFIP;

	private GFButton DFODLFLBFNC;

	private ScrollListChild NOEHEKMACPJ;

	private RectTransform KNPFIBNIFOI;

	private RectTransform HBJOOEGJGMF;

	private Text AGGHNLCKLMB;

	private Slider LOMFGLMGFBH;

	private Button CHKHIBECFIN;

	private void MAMELBONJGI(GameObject PJIBLJBPEAO)
	{
		if (JCILLBANAAJ != null && JCILLBANAAJ.MMJHOHOADHL)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESComHintItemDialog, new LGADMJBCICO.CFCFLGJIOCI
			{
				GDOKHMHOCKH = LGADMJBCICO.DOIHIGGIELH.CancelCraft,
				AIHEPMBNIJA = AIHEPMBNIJA,
				MFKPKHGPOCK = JCILLBANAAJ.DMPHBCMIKDG,
				MAHPLAAOBNC = JCILLBANAAJ.MAHPLAAOBNC,
				OBMMJFNAGLB = JCILLBANAAJ.IKBOIGNNMKI,
				OMIFNKBIAJJ = ANKGKGKDJEC
			});
		}
	}

	protected override void ALOHINJCNFG()
	{
		//IL_0004: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		if ((float)/*Error near IL_0006: Stack underflow*/ > ((float[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xC4*/;
	}

	private void JNGLOOGGIPF()
	{
		OIHAFDEAOGL(ref HPCOEFABCCH, LBOEINPJGIM);
		PKADFMDEIIM?.IADCEMBKBHK("1");
		CFOALFBLFGE?.IADCEMBKBHK(GFJMHKJOILF.ToString());
		if (GBAHKAHKALP != null)
		{
			GBAHKAHKALP.interactable = LBOEINPJGIM > 1;
		}
		if (FAAMEJDELJD != null)
		{
			FAAMEJDELJD.interactable = LBOEINPJGIM > 1;
		}
		if (DDBAIKKGJBO != null)
		{
			DDBAIKKGJBO.interactable = LBOEINPJGIM < GFJMHKJOILF;
		}
		if (COMDFLJNPNM != null)
		{
			COMDFLJNPNM.interactable = LBOEINPJGIM < GFJMHKJOILF;
		}
		PLHPFNFIPEF();
		DOACNGPACBE();
		LKKMJOEEMIA();
	}

	private bool EKMKPPNIPNL()
	{
		return DEFDFFMOGHB() >= 0;
	}

	[CompilerGenerated]
	private void CGDHHGBHBMN(GameObject BPHHALPPCME)
	{
		MOMEKNCAEFF(GFJMHKJOILF);
	}

	private void EPGADAEGJFO(bool OMMIICOEDPL, bool BGJFKMLBEHA, bool OFPAMCNLPGA)
	{
		MBMCIEDOFJP.KJKHOEOBEPE(OMMIICOEDPL);
		DPNHKBFFPDN.KJKHOEOBEPE(BGJFKMLBEHA);
		GNKBEFFADIE.KJKHOEOBEPE(OFPAMCNLPGA);
		if (!BGJFKMLBEHA)
		{
			IPFDMHIGGFF = -1L;
		}
	}

	[CompilerGenerated]
	private void GLJOGCCEGND(GameObject BPHHALPPCME)
	{
		GFBENNAMKPA();
	}

	private int OJLJGOHHNKE(long MGDKBABICII)
	{
		uint num = LKPKEOCIFAI.PBKDJDIEMAG.LMECAJKJNJF;
		int num2 = ((num != 0) ? Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num, 0L) : 0);
		if (num2 < 0)
		{
			num2 = 0;
		}
		int num3 = (int)DNJLHGGBCIF(MGDKBABICII);
		int num4 = (GOFIIJMCNNF ? num3 : Mathf.Min(num2, num3));
		if (num4 <= 0)
		{
			num4 = 1;
		}
		return num4;
	}

	private void NMJLIDAOPGD(uint MAHPLAAOBNC)
	{
		PEFHKMFGPMB();
		if (OPOCLCKCECG == OAGOAGJHIJD.Produce)
		{
			ANKGKGKDJEC();
			return;
		}
		PKMMCDDABCI(MAHPLAAOBNC);
		NCLPLKOJENM();
	}

	private void MOMEKNCAEFF(int CCFNJIAIHMB)
	{
		if (GFJMHKJOILF < 1)
		{
			GFJMHKJOILF = 1;
		}
		LBOEINPJGIM = Mathf.Clamp(CCFNJIAIHMB, 1, GFJMHKJOILF);
		KKGOLJHFAPN?.SetValueWithoutNotify(LBOEINPJGIM);
		JNGLOOGGIPF();
	}

	[CompilerGenerated]
	private void AGHIJLNDLPF(GameObject BPHHALPPCME)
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

	[CompilerGenerated]
	private void GKNJMJPGLBK(GameObject BPHHALPPCME)
	{
		IBPHGFOBLJB();
	}

	[CompilerGenerated]
	private void GEDMMOAACJE(GameObject BPHHALPPCME)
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

	private void PKFIEDHHJNM()
	{
		DMLHBKGBCOD = 0u;
		if (NHEMILNGKEG == null)
		{
			return;
		}
		NHEMILNGKEG.PNIJEOPHBEE();
		if (NHEMILNGKEG.childItem != null)
		{
			NHEMILNGKEG.childItem.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		uint num = NFJKJMEOMND();
		BFOOMNDFDBJ bFOOMNDFDBJ = ((num == 0) ? null : LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(num, ignoreEmpty: true));
		if (bFOOMNDFDBJ != null)
		{
			long num2 = GJHAFBDILAB.ABEEEEJLEPC(bFOOMNDFDBJ.APHEOMOOJKF, (uint)GKPNDCGCMFJ, AIHEPMBNIJA, bFOOMNDFDBJ.JFDCJHCLCCB);
			if (num2 < 1)
			{
				num2 = 1L;
			}
			DMLHBKGBCOD = DNJLHGGBCIF(num2);
			uint num3 = LKPKEOCIFAI.PBKDJDIEMAG.LMECAJKJNJF;
			int num4 = ((num3 != 0) ? Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num3, 0L) : 0);
			if (num4 < 0)
			{
				num4 = 0;
			}
			if (DMLHBKGBCOD == 0 || (num3 != 0 && (uint)num4 >= DMLHBKGBCOD))
			{
				if (DMLHBKGBCOD != 0)
				{
					BGKJMDKDODL(num3, DMLHBKGBCOD);
				}
			}
			else
			{
				uint num5 = (uint)num4;
				uint cPJJLEIGOBN = ((DMLHBKGBCOD > num5) ? (DMLHBKGBCOD - num5) : DMLHBKGBCOD);
				if (num5 != 0)
				{
					BGKJMDKDODL(num3, num5);
				}
				uint num6 = LGADMJBCICO.CPDDANLIACI(num3, cPJJLEIGOBN);
				if (num6 != 0)
				{
					BGKJMDKDODL(1u, num6);
				}
			}
		}
		bool flag = num != 0 && GKPNDCGCMFJ > 0 && Singleton<MHJIIPMGNOD>.Instance.ONHPBKPIILK(num) >= GKPNDCGCMFJ;
		EDPBFENHJLO(LKIFGAKLMPM, flag);
		EDPBFENHJLO(CGABIOMMAAM, !flag);
	}

	private void LKKMJOEEMIA(long MGDKBABICII, long ICNAKEEELJO)
	{
		long num = EAMFOJNHLAM(MGDKBABICII);
		if (AGGHNLCKLMB != null)
		{
			AGGHNLCKLMB.text = NJLJGIPKOMP.KCDFELMIFOO(num);
		}
		if (!(LOMFGLMGFBH == null))
		{
			if (ICNAKEEELJO <= 0)
			{
				ICNAKEEELJO = 1L;
			}
			LOMFGLMGFBH.wholeNumbers = true;
			LOMFGLMGFBH.minValue = 0f;
			LOMFGLMGFBH.maxValue = 100f;
			int num2 = ((num <= 0) ? 100 : Mathf.Clamp(Mathf.RoundToInt((1f - (float)num / (float)ICNAKEEELJO) * 100f), 1, 99));
			LOMFGLMGFBH.SetValueWithoutNotify(num2);
		}
	}

	public void BBAHFHJFANH(uint FILEGIMMGKF)
	{
		JCILLBANAAJ = null;
		OILHKLLCFED = 0;
		GHIJHNBBEBK();
		uint kJDLFBLHLIK = ((BNCIBMDOKLB != 0) ? BNCIBMDOKLB : NFJKJMEOMND());
		List<uint> list = PBEAKIPGELN(FILEGIMMGKF);
		if (BLHKGHIELEL != null)
		{
			BLHKGHIELEL.ELJBEGGFCNM(list);
			ALEKOPLBOKO = (BLHKGHIELEL.FNOOFEDENDP() as List<uint>) ?? new List<uint>();
		}
		else
		{
			ALEKOPLBOKO = list;
		}
		EBAMAAEIMCI(kJDLFBLHLIK);
	}

	private void PEFHKMFGPMB()
	{
		if (AGBDGKCMOPP == null)
		{
			return;
		}
		int num = Singleton<MHJIIPMGNOD>.Instance.IFOGBKOGMBJ((EBOAPJKHDLL)AIHEPMBNIJA);
		int num2 = 0;
		EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = Singleton<MHJIIPMGNOD>.Instance.FDLPCOMEKOB(AIHEPMBNIJA);
		for (int i = 0; i < num; i++)
		{
			if (lENOPOHNOGD != null && i < lENOPOHNOGD.CGEIPFNNNGC.Count && lENOPOHNOGD.CGEIPFNNNGC[i] != null && lENOPOHNOGD.CGEIPFNNNGC[i].PJANDAKLMFD != 0)
			{
				num2++;
			}
		}
		AGBDGKCMOPP.text = HOMJKCMHFCE.OEFJKLGKDEC(2018035) + $"({num2}/{num})";
	}

	private void BFFEIFJNLMK(GameObject PJIBLJBPEAO)
	{
		/*Error: ldloca 119 (out-of-bounds)*/;
		/*Error near IL_0002: Unknown opcode: 0xAC*/;
	}

	private void IBPHGFOBLJB()
	{
		if (OPOCLCKCECG == OAGOAGJHIJD.Recipe)
		{
			uint num = NFJKJMEOMND();
			if (num != 0)
			{
				BNCIBMDOKLB = num;
			}
		}
		JNNJNBEFOIF = OPOCLCKCECG != OAGOAGJHIJD.Produce && HIEEGJFFPKD < 0;
		OPOCLCKCECG = OAGOAGJHIJD.Produce;
		PKBFCEKHDCG.interactable = true;
		GCBDCMNPMKK.interactable = false;
		LLKJNOPPFOK.EJIOKCJNFOL(JMIBAFKJDJF: false);
		EIOLKJPFNDD.KJKHOEOBEPE(JLDANEKNAAH: false);
		ANKGKGKDJEC();
	}

	private void EPJDDCGAKOG(GameObject PJIBLJBPEAO)
	{
		GOFIIJMCNNF = !GOFIIJMCNNF;
		PGCDLFJOLEL.HOFNHGOGACB("ESScienceComposeUseDiamond", GOFIIJMCNNF);
		OFDABKCAHIM();
		NHCLFDIEDAP(GPKJDPGEOBF());
	}

	private void IIKKCAPIEGJ(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			if (JCILLBANAAJ != null && JCILLBANAAJ.CHBHOPHEGHL)
			{
				NGFLMAINCMK(JCILLBANAAJ.DMPHBCMIKDG, JCILLBANAAJ.MAHPLAAOBNC, JCILLBANAAJ.IKBOIGNNMKI);
			}
		}
	}

	public void JANJCJEIHJC(uint FILEGIMMGKF)
	{
		MDIENEFJLLE(FILEGIMMGKF, IIBGBIPFLDA: true);
	}

	private void FHEMNNIGIOP(float IMBDBDFDNLH)
	{
		if (!DJFCKAILNAL)
		{
			MOMEKNCAEFF(Mathf.RoundToInt(IMBDBDFDNLH));
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void OHNPEKMMLJP(int HIDMHKCBMGC)
	{
		LCPCCHBPKFC.onValueChanged.RemoveAllListeners();
		KHLHMOAANEF = HIDMHKCBMGC;
		LCPCCHBPKFC.minValue = 1f;
		LCPCCHBPKFC.maxValue = HIDMHKCBMGC;
		LCPCCHBPKFC.wholeNumbers = true;
		LCPCCHBPKFC.SetValueWithoutNotify(GKPNDCGCMFJ);
		FEMNCKLMFDF = GKPNDCGCMFJ;
		LCPCCHBPKFC.onValueChanged.AddListener(NLJIGLDADHG);
		MHCKECCEIAH.DCCGIKDBLPO(GEAFCHMAKOJ).onClick = (GameObject BPHHALPPCME) =>
		{
			PFDPAILJKPO();
		};
		MHCKECCEIAH.DCCGIKDBLPO(KPDLMCEPOBE).onClick = (GameObject BPHHALPPCME) =>
		{
			PDJOCPHAPEH();
		};
		MHCKECCEIAH.DCCGIKDBLPO(JFIFCCPHLEC).onClick = (GameObject BPHHALPPCME) =>
		{
			GFBENNAMKPA();
		};
		MHCKECCEIAH.DCCGIKDBLPO(PPCOHPNHNEA).onClick = (GameObject BPHHALPPCME) =>
		{
			MOLKJHEMNOG();
		};
	}

	private void KBOBDBFIFAF()
	{
		CLDDHKKPGKD?.OFCHJEBIIKP();
		CLDDHKKPGKD = null;
		HCLKAEMHKOC.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void PDJOCPHAPEH()
	{
		MAKPEDAGONG(-1);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GOFIIJMCNNF = PGCDLFJOLEL.HMJGALHBBFB("ESScienceComposeUseDiamond", false);
		OFDABKCAHIM();
		DLOFEACKEEJ();
		DOMEHIFGPFJ();
		GHIJHNBBEBK();
		PEFLGPLOBNH = Singleton<MHJIIPMGNOD>.Instance.DFMCGCKOEMD(AIHEPMBNIJA);
		HAFKPIKMHGI();
		if (GNIKGDDNDFE >= 0)
		{
			IBPHGFOBLJB();
		}
		else
		{
			FANMLACGNNE();
		}
		KCAABJFCMHF.text = HOMJKCMHFCE.OEFJKLGKDEC(2018030);
		HCLKAEMHKOC.KJKHOEOBEPE(JLDANEKNAAH: false);
		PEFHKMFGPMB();
		KLHIOAOOAKL(KOIOGLNOFPH: true);
		ANKHKMGHHOB.INOHKOKCDFB(MJNHLHOIFMD, ANKHKMGHHOB.JJPPFNCJNIA.Common, null);
	}

	private void MOLKJHEMNOG()
	{
		EHPFKCHDJJO(1);
	}

	private void PLHPFNFIPEF()
	{
		if (NOEHEKMACPJ == null)
		{
			return;
		}
		NOEHEKMACPJ.PNIJEOPHBEE();
		if (NOEHEKMACPJ.childItem != null)
		{
			NOEHEKMACPJ.childItem.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		uint num = LKPKEOCIFAI.PBKDJDIEMAG.LMECAJKJNJF;
		int num2 = ((num != 0) ? Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num, 0L) : 0);
		if (num2 < 0)
		{
			num2 = 0;
		}
		int num3 = ((LBOEINPJGIM < 1) ? 1 : LBOEINPJGIM);
		if (num != 0 && (!GOFIIJMCNNF || num2 > 0))
		{
			int num4 = ((GOFIIJMCNNF && num3 > num2) ? num2 : num3);
			BJNALODCINK(num, (uint)num4, num4 > num2);
		}
		if (GOFIIJMCNNF && num3 > num2)
		{
			uint cPJJLEIGOBN = (uint)(num3 - num2);
			uint num5 = LGADMJBCICO.CPDDANLIACI(num, cPJJLEIGOBN);
			if (num5 != 0)
			{
				BJNALODCINK(1u, num5, HGDBFLMFMEJ: false);
			}
		}
	}

	private bool BPMFKEEIPHB(out long FNCDCLDNEHD, out long ICNAKEEELJO)
	{
		FNCDCLDNEHD = 0L;
		ICNAKEEELJO = 0L;
		if (OPOCLCKCECG != OAGOAGJHIJD.Produce || FNABKCDNAAD < 0)
		{
			return false;
		}
		EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = Singleton<MHJIIPMGNOD>.Instance.FDLPCOMEKOB(AIHEPMBNIJA);
		if (lENOPOHNOGD == null || FNABKCDNAAD >= lENOPOHNOGD.CGEIPFNNNGC.Count)
		{
			return false;
		}
		EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG bJOFKALNDIG = lENOPOHNOGD.CGEIPFNNNGC[FNABKCDNAAD];
		if (bJOFKALNDIG == null || bJOFKALNDIG.PJANDAKLMFD == 0)
		{
			return false;
		}
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= bJOFKALNDIG.OLHCEDOOEKK)
		{
			return false;
		}
		FNCDCLDNEHD = bJOFKALNDIG.OLHCEDOOEKK;
		BFOOMNDFDBJ dataById = LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(bJOFKALNDIG.PJANDAKLMFD, ignoreEmpty: true);
		ICNAKEEELJO = ((dataById != null) ? GJHAFBDILAB.ABEEEEJLEPC(dataById.APHEOMOOJKF, bJOFKALNDIG.PLOJGEPEHHL, AIHEPMBNIJA, dataById.JFDCJHCLCCB) : 0);
		return true;
	}

	private void BGKJMDKDODL(uint KOKKEMABOMA, uint CCFNJIAIHMB)
	{
		if (!(NHEMILNGKEG == null) && KOKKEMABOMA != 0 && CCFNJIAIHMB != 0)
		{
			Transform transform = NHEMILNGKEG.JBJILGPFMHJ();
			if (!(transform == null))
			{
				new KGMHPNHPDHD(transform).PKBKGFGNFBL(KOKKEMABOMA, CCFNJIAIHMB);
			}
		}
	}

	private void EGCOBBMCEKJ(uint MFKPKHGPOCK, uint MAHPLAAOBNC, uint HHPGPDFHFCE, uint GGFCIBLINLA, uint DPCDMNPKHKD, uint CPJJLEIGOBN, uint MHJOODDGJAH)
	{
		PFLBAAPNKBF CS_0024_003C_003E8__locals13 = new PFLBAAPNKBF();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.slotIndex = MFKPKHGPOCK;
		CS_0024_003C_003E8__locals13.fastNeedCount = GGFCIBLINLA;
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(1L);
		OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(DPCDMNPKHKD);
		string text = ((oIJFLKHENML != null) ? oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE : string.Empty);
		string text2 = ((oIJFLKHENML2 != null) ? oIJFLKHENML2.LOFOELMBDBM.EFBNCCHMFCE : string.Empty);
		string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(2018071, text2, MHJOODDGJAH, text, CPJJLEIGOBN, text2);
		CS_0024_003C_003E8__locals13.needAtStart = FAAIABCLIIK(CS_0024_003C_003E8__locals13.slotIndex);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESComHintItemTodayTipsDialog, new OJFIFGCJIJE.NFDPMJGCJEJ
		{
			GDOKHMHOCKH = OJFIFGCJIJE.OOJGCFGGFNL.ConfirmTip,
			AIHEPMBNIJA = AIHEPMBNIJA,
			MFKPKHGPOCK = CS_0024_003C_003E8__locals13.slotIndex,
			MAHPLAAOBNC = MAHPLAAOBNC,
			OBMMJFNAGLB = HHPGPDFHFCE,
			GGFCIBLINLA = CS_0024_003C_003E8__locals13.fastNeedCount,
			FCMKJABEDAA = fCMKJABEDAA,
			HMCPPCEIBMN = "ESScienceComposeQueueSpeedDiamond",
			BOICJEFEJLN = () => CS_0024_003C_003E8__locals13._003C_003E4__this.JJNAMKPIEKK(CS_0024_003C_003E8__locals13.slotIndex, CS_0024_003C_003E8__locals13.needAtStart),
			OMIFNKBIAJJ = () =>
			{
				CS_0024_003C_003E8__locals13._003C_003E4__this.DGINEMPPEAC(CS_0024_003C_003E8__locals13.slotIndex, CS_0024_003C_003E8__locals13.fastNeedCount);
			}
		});
	}

	[CompilerGenerated]
	private void DGJLDCMOMFM(GameObject BPHHALPPCME)
	{
		PFDPAILJKPO();
	}

	private void DOMEHIFGPFJ()
	{
		CMKMNMPAKDE.FNDPOPNPFMI = LJAEMOLNDGB;
		CMKMNMPAKDE.PLPAJEHLGFB = HJHPOAFBECG;
	}

	public void HAFKPIKMHGI()
	{
		foreach (Transform item in LLKJNOPPFOK.transform)
		{
			if (item.gameObject.activeSelf)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
		OPDGBAONPKL.Clear();
		if (PBEAKIPGELN(0u).Count > 0)
		{
			EIMAIKOFJIM eIMAIKOFJIM = new EIMAIKOFJIM(LLKJNOPPFOK.GHHMGPGKEBD());
			eIMAIKOFJIM.PKBKGFGNFBL(0u, JANJCJEIHJC);
			OPDGBAONPKL.Add(eIMAIKOFJIM);
		}
		JIDKHMPHPCB dataById = LKPKEOCIFAI.KOCENLDCNGP.GetDataById(AIHEPMBNIJA, ignoreEmpty: true);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.BMBDJDKOKOD.Count; i++)
			{
				uint fILEGIMMGKF = dataById.BMBDJDKOKOD[i];
				if (PBEAKIPGELN(fILEGIMMGKF).Count != 0)
				{
					EIMAIKOFJIM eIMAIKOFJIM2 = new EIMAIKOFJIM(LLKJNOPPFOK.GHHMGPGKEBD());
					eIMAIKOFJIM2.PKBKGFGNFBL(fILEGIMMGKF, JANJCJEIHJC);
					OPDGBAONPKL.Add(eIMAIKOFJIM2);
				}
			}
		}
		if (OPDGBAONPKL.Count > 0)
		{
			MDIENEFJLLE(OPDGBAONPKL.get_Item(0).FILEGIMMGKF, IIBGBIPFLDA: false);
		}
	}

	private void LLHAEMJEDBJ(GameObject PJIBLJBPEAO)
	{
		FDJJOLFBDFD CS_0024_003C_003E8__locals16 = new FDJJOLFBDFD();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		CS_0024_003C_003E8__locals16.recipeId = NFJKJMEOMND();
		if (CS_0024_003C_003E8__locals16.recipeId == 0 || GKPNDCGCMFJ <= 0)
		{
			return;
		}
		CS_0024_003C_003E8__locals16.slotIndex = DEFDFFMOGHB();
		if (CS_0024_003C_003E8__locals16.slotIndex < 0)
		{
			return;
		}
		if (Singleton<MHJIIPMGNOD>.Instance.ONHPBKPIILK(CS_0024_003C_003E8__locals16.recipeId) < GKPNDCGCMFJ)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2005056));
			return;
		}
		CS_0024_003C_003E8__locals16.craftCount = (uint)GKPNDCGCMFJ;
		List<NJEDNGHNLKB> list = LJICHLOGJLN(CS_0024_003C_003E8__locals16.recipeId, CS_0024_003C_003E8__locals16.craftCount);
		if (list.Count > 0)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESComHintItemDialog, new LGADMJBCICO.CFCFLGJIOCI
			{
				GDOKHMHOCKH = LGADMJBCICO.DOIHIGGIELH.CraftEquipPlugin,
				JFFJCCMJNEJ = list,
				OMIFNKBIAJJ = () =>
				{
					CS_0024_003C_003E8__locals16._003C_003E4__this.HNMEHHCDMIP(CS_0024_003C_003E8__locals16.recipeId, CS_0024_003C_003E8__locals16.craftCount, CS_0024_003C_003E8__locals16.slotIndex);
				}
			});
		}
		else
		{
			HNMEHHCDMIP(CS_0024_003C_003E8__locals16.recipeId, CS_0024_003C_003E8__locals16.craftCount, CS_0024_003C_003E8__locals16.slotIndex);
		}
	}

	private void PKMMCDDABCI(uint MAHPLAAOBNC)
	{
		BFOOMNDFDBJ dataById = LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(MAHPLAAOBNC, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.HFECNFHCGGM, ignoreEmpty: true);
		if (dataById2 != null)
		{
			if (OPOCLCKCECG == OAGOAGJHIJD.Recipe && OOELPPKKOJC != MAHPLAAOBNC)
			{
				AHNHIOCMPAI.Clear();
				OOELPPKKOJC = MAHPLAAOBNC;
			}
			MDPHBEDHNFI.text = dataById2.MOLMKCBPIAH.EFBNCCHMFCE;
			GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(dataById.HFECNFHCGGM));
			DEAACEKKILK.color = APCFNMEIDEM.DIEPFFBDJAJ(dataById2.LLHOLOLDGHL);
			int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.HFECNFHCGGM, 0L);
			IOLBCLBJONE.text = HOMJKCMHFCE.OEFJKLGKDEC(2005035) + " " + num;
			int num2 = Singleton<MHJIIPMGNOD>.Instance.ONHPBKPIILK(MAHPLAAOBNC);
			if (num2 < 1)
			{
				num2 = 1;
			}
			uint num3 = dataById.POBDGBJCECK;
			if (num3 != 0 && num2 > num3)
			{
				num2 = (int)num3;
			}
			GKPNDCGCMFJ = 1;
			OHNPEKMMLJP(num2);
			MAKPEDAGONG(0);
		}
	}

	private void FANMLACGNNE()
	{
		if (OPOCLCKCECG == OAGOAGJHIJD.Produce)
		{
			HIEEGJFFPKD = FNABKCDNAAD;
		}
		OPOCLCKCECG = OAGOAGJHIJD.Recipe;
		PKBFCEKHDCG.interactable = false;
		GCBDCMNPMKK.interactable = true;
		LLKJNOPPFOK.EJIOKCJNFOL(JMIBAFKJDJF: true);
		EIOLKJPFNDD.KJKHOEOBEPE(JLDANEKNAAH: true);
		NFKIDPLLFGA.KJKHOEOBEPE(JLDANEKNAAH: false);
		KCLJHJBGHGG.KJKHOEOBEPE(JLDANEKNAAH: true);
		EPGADAEGJFO(OMMIICOEDPL: true, BGJFKMLBEHA: false, OFPAMCNLPGA: false);
		BBAHFHJFANH(BCLIEEBGNBB);
	}

	private void CAEKBFBOHGH()
	{
		if (OPOCLCKCECG == OAGOAGJHIJD.Recipe && !(BLHKGHIELEL == null))
		{
			ALEKOPLBOKO = (BLHKGHIELEL.FNOOFEDENDP() as List<uint>) ?? new List<uint>();
			EBAMAAEIMCI(0u);
		}
	}

	private bool GJLKLOLNJNN(uint MAHPLAAOBNC, uint HHPGPDFHFCE)
	{
		BFOOMNDFDBJ dataById = LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(MAHPLAAOBNC, ignoreEmpty: true);
		if (dataById == null || HHPGPDFHFCE == 0)
		{
			return false;
		}
		uint num = GJHAFBDILAB.JKDJEHCNDOC(dataById.HDCICCGPIGL, HHPGPDFHFCE, AIHEPMBNIJA, dataById.JFDCJHCLCCB);
		if (num == 0 || dataById.HFECNFHCGGM == 0)
		{
			return true;
		}
		Dictionary<uint, uint> bDLAGMNBAEL = new Dictionary<uint, uint> { { dataById.HFECNFHCGGM, num } };
		return Singleton<MHJIIPMGNOD>.Instance.HFMECIPLIPH(bDLAGMNBAEL);
	}

	private bool JILOCAEFDEA(out uint DPCDMNPKHKD, out uint CPJJLEIGOBN, out uint MHJOODDGJAH)
	{
		DPCDMNPKHKD = LKPKEOCIFAI.PBKDJDIEMAG.LMECAJKJNJF;
		CPJJLEIGOBN = 0u;
		MHJOODDGJAH = 0u;
		if (DMLHBKGBCOD == 0)
		{
			return false;
		}
		int num = ((DPCDMNPKHKD != 0) ? Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(DPCDMNPKHKD, 0L) : 0);
		if (num < 0)
		{
			num = 0;
		}
		if (DPCDMNPKHKD != 0 && (uint)num >= DMLHBKGBCOD)
		{
			return false;
		}
		uint num2 = (uint)num;
		CPJJLEIGOBN = ((DMLHBKGBCOD > num2) ? (DMLHBKGBCOD - num2) : DMLHBKGBCOD);
		if (CPJJLEIGOBN == 0)
		{
			return false;
		}
		MHJOODDGJAH = LGADMJBCICO.CPDDANLIACI(DPCDMNPKHKD, CPJJLEIGOBN);
		return MHJOODDGJAH != 0;
	}

	private void EBAMAAEIMCI(uint KJDLFBLHLIK)
	{
		JCILLBANAAJ = null;
		FNABKCDNAAD = -1;
		if (KJDLFBLHLIK != 0)
		{
			for (int i = 0; i < ALEKOPLBOKO.Count; i++)
			{
				if (ALEKOPLBOKO.get_Item(i) == KJDLFBLHLIK)
				{
					FNABKCDNAAD = i;
					break;
				}
			}
		}
		if (FNABKCDNAAD < 0)
		{
			FNABKCDNAAD = ((ALEKOPLBOKO.Count <= 0) ? (-1) : 0);
		}
		CMKMNMPAKDE.NDHGHLJMJKB = ALEKOPLBOKO.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
		if (FNABKCDNAAD > 0)
		{
			CMKMNMPAKDE.CHMBEHKCGJE(FNABKCDNAAD, IBNEEGGFFAD: false);
		}
		else
		{
			CMKMNMPAKDE.ABIEAFHLELM = 1f;
		}
		if (FNABKCDNAAD >= 0 && FNABKCDNAAD < ALEKOPLBOKO.Count)
		{
			BNCIBMDOKLB = ALEKOPLBOKO.get_Item(FNABKCDNAAD);
		}
		if (FNABKCDNAAD >= 0)
		{
			NFKIDPLLFGA.KJKHOEOBEPE(JLDANEKNAAH: false);
			KCLJHJBGHGG.KJKHOEOBEPE(JLDANEKNAAH: true);
			BFGNFBCANAI();
			PKMMCDDABCI(ALEKOPLBOKO.get_Item(FNABKCDNAAD));
			EPGADAEGJFO(OMMIICOEDPL: true, BGJFKMLBEHA: false, OFPAMCNLPGA: false);
		}
		else
		{
			NFKIDPLLFGA.KJKHOEOBEPE(JLDANEKNAAH: true);
			KCLJHJBGHGG.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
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
		};
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject BPHHALPPCME) =>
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
		};
		MHCKECCEIAH.DCCGIKDBLPO(PKBFCEKHDCG).onClick = (GameObject BPHHALPPCME) =>
		{
			FANMLACGNNE();
		};
		MHCKECCEIAH.DCCGIKDBLPO(GCBDCMNPMKK).onClick = (GameObject BPHHALPPCME) =>
		{
			IBPHGFOBLJB();
		};
		MHCKECCEIAH.DCCGIKDBLPO(NAOJFEMEPIJ).onClick = HGLLOKCPLEN;
		MHCKECCEIAH.DCCGIKDBLPO(HBGJGFFBIHF).onClick = LLHAEMJEDBJ;
		MHCKECCEIAH.DCCGIKDBLPO(PPOHJLACNOI).onClick = MAJACLPAIFC;
		MHCKECCEIAH.DCCGIKDBLPO(LKIFGAKLMPM).onClick = AKJMPDIAEHC;
		MHCKECCEIAH.DCCGIKDBLPO(CGABIOMMAAM).onClick = BFFEIFJNLMK;
		MHCKECCEIAH.DCCGIKDBLPO(JBJAAEBAGMJ).onClick = MDOKKPEHHGJ;
		MHCKECCEIAH.DCCGIKDBLPO(AIOCOLFELLP).onClick = MAMELBONJGI;
		MHCKECCEIAH.DCCGIKDBLPO(BLPMGMOFFJG).onClick = ALDFAMAPFNO;
		MHCKECCEIAH.DCCGIKDBLPO(CHKHIBECFIN).onClick = EJLJIDGJJED;
		MHCKECCEIAH.DCCGIKDBLPO(GLJLECKEDLM).onClick = IIKKCAPIEGJ;
		if (KKGOLJHFAPN != null)
		{
			KKGOLJHFAPN.onValueChanged.AddListener(FHEMNNIGIOP);
		}
		MHCKECCEIAH.DCCGIKDBLPO(DDBAIKKGJBO).onClick = (GameObject BPHHALPPCME) =>
		{
			ADMCCCLEOGH(1);
		};
		MHCKECCEIAH.DCCGIKDBLPO(FAAMEJDELJD).onClick = (GameObject BPHHALPPCME) =>
		{
			ADMCCCLEOGH(-1);
		};
		MHCKECCEIAH.DCCGIKDBLPO(COMDFLJNPNM).onClick = (GameObject BPHHALPPCME) =>
		{
			MOMEKNCAEFF(GFJMHKJOILF);
		};
		MHCKECCEIAH.DCCGIKDBLPO(GBAHKAHKALP).onClick = (GameObject BPHHALPPCME) =>
		{
			MOMEKNCAEFF(1);
		};
		MHCKECCEIAH.DCCGIKDBLPO(DFODLFLBFNC).onClick = EPJDDCGAKOG;
	}

	private void HACDHGFBCEG(int ODLGJBEFNKN)
	{
		OIHAFDEAOGL(ref FEMNCKLMFDF, ODLGJBEFNKN);
		FAOBAFHICII?.IADCEMBKBHK("1");
		OPKDOIKJPGK?.IADCEMBKBHK(KHLHMOAANEF.ToString());
		EPOJBJHJILL?.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(2005037, GKPNDCGCMFJ));
		PPCOHPNHNEA.interactable = true;
		KPDLMCEPOBE.interactable = true;
		GEAFCHMAKOJ.interactable = true;
		JFIFCCPHLEC.interactable = true;
		if (ODLGJBEFNKN == 1)
		{
			PPCOHPNHNEA.interactable = false;
			KPDLMCEPOBE.interactable = false;
		}
		if (ODLGJBEFNKN == KHLHMOAANEF)
		{
			GEAFCHMAKOJ.interactable = false;
			JFIFCCPHLEC.interactable = false;
		}
		ANDAEEIDDCN();
		NMPCALPGOAL();
		NGBFJJGCHGL();
		PKFIEDHHJNM();
		EMJHPNAIJDO();
	}

	private int DEFDFFMOGHB()
	{
		int num = Singleton<MHJIIPMGNOD>.Instance.IFOGBKOGMBJ((EBOAPJKHDLL)AIHEPMBNIJA);
		if (num <= 0)
		{
			return -1;
		}
		EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = Singleton<MHJIIPMGNOD>.Instance.FDLPCOMEKOB(AIHEPMBNIJA);
		for (int i = 0; i < num; i++)
		{
			if (lENOPOHNOGD == null || i >= lENOPOHNOGD.CGEIPFNNNGC.Count)
			{
				return i;
			}
			if (lENOPOHNOGD.CGEIPFNNNGC[i].PJANDAKLMFD == 0)
			{
				return i;
			}
		}
		return -1;
	}

	private static bool PNFKCFPKMGM(OIJFLKHENML GILIDLPDAJN)
	{
		if (GILIDLPDAJN == null)
		{
			return false;
		}
		if (GILIDLPDAJN.NLCEOGLCJCH != 305)
		{
			return GILIDLPDAJN.NLCEOGLCJCH == 306;
		}
		return true;
	}

	private void ALDFAMAPFNO(GameObject PJIBLJBPEAO)
	{
		KJFJKGEFKMP kJFJKGEFKMP = new KJFJKGEFKMP();
		kJFJKGEFKMP._003C_003E4__this = this;
		if (JCILLBANAAJ == null || !JCILLBANAAJ.MMJHOHOADHL)
		{
			return;
		}
		long mGDKBABICII = GPKJDPGEOBF();
		if (DNJLHGGBCIF(mGDKBABICII) == 0)
		{
			return;
		}
		int fastNeedCount = Mathf.Clamp(LBOEINPJGIM, 1, OJLJGOHHNKE(mGDKBABICII));
		kJFJKGEFKMP.fastNeedCount = (uint)fastNeedCount;
		kJFJKGEFKMP.slotIndex = JCILLBANAAJ.DMPHBCMIKDG;
		uint mAHPLAAOBNC = JCILLBANAAJ.MAHPLAAOBNC;
		uint hHPGPDFHFCE = JCILLBANAAJ.IKBOIGNNMKI;
		if (BCOIPKOFIGO(kJFJKGEFKMP.slotIndex))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2018050));
			return;
		}
		if (GBPNBAHNJKF(kJFJKGEFKMP.fastNeedCount, out var DPCDMNPKHKD, out var CPJJLEIGOBN, out var MHJOODDGJAH))
		{
			if (!MessageBox.GDEKMDCEAML("ESScienceComposeQueueSpeedDiamond"))
			{
				EGCOBBMCEKJ(kJFJKGEFKMP.slotIndex, mAHPLAAOBNC, hHPGPDFHFCE, kJFJKGEFKMP.fastNeedCount, DPCDMNPKHKD, CPJJLEIGOBN, MHJOODDGJAH);
				return;
			}
			double num = Singleton<JPNCPBHPNLA>.Instance.KMOBNOBDDKI();
			if (num < (double)MHJOODDGJAH)
			{
				AINJGDDDMNG CS_0024_003C_003E8__locals9 = new AINJGDDDMNG();
				CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1 = kJFJKGEFKMP;
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(DPCDMNPKHKD);
				string iIFKFKKDPAP = ((oIJFLKHENML != null) ? oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE : string.Empty);
				CS_0024_003C_003E8__locals9.needAtStart = FAAIABCLIIK(CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1.slotIndex);
				OJFIFGCJIJE.FHDIGCLAJLG((double)MHJOODDGJAH - num, CPJJLEIGOBN, iIFKFKKDPAP, () =>
				{
					CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1._003C_003E4__this.DGINEMPPEAC(CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1.slotIndex, CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1.fastNeedCount);
				}, () => CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1._003C_003E4__this.JJNAMKPIEKK(CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1.slotIndex, CS_0024_003C_003E8__locals9.needAtStart));
				return;
			}
		}
		DGINEMPPEAC(kJFJKGEFKMP.slotIndex, kJFJKGEFKMP.fastNeedCount);
	}

	private void NLJIGLDADHG(float IMBDBDFDNLH)
	{
		if (NFJKJMEOMND() != 0)
		{
			EHPFKCHDJJO(Mathf.Clamp(Mathf.RoundToInt(IMBDBDFDNLH), 1, KHLHMOAANEF), CDNKPPLJMJJ: false);
		}
	}

	private long EAMFOJNHLAM(long MGDKBABICII)
	{
		if (MGDKBABICII <= 0)
		{
			return 0L;
		}
		uint num = LKPKEOCIFAI.PBKDJDIEMAG.NKAGAMMKKFD;
		if (num == 0)
		{
			return MGDKBABICII;
		}
		int num2 = ((LBOEINPJGIM < 1) ? 1 : LBOEINPJGIM);
		long num3 = MGDKBABICII - num * num2;
		if (num3 >= 0)
		{
			return num3;
		}
		return 0L;
	}

	private void GLGNLKJHPJO()
	{
		if (!(KNLOEPNJDIK == null))
		{
			KNLOEPNJDIK.ResetTrigger("Switch");
			KNLOEPNJDIK.SetTrigger("Switch");
		}
	}

	private void ACKMFHHPIBL()
	{
		AHNHIOCMPAI.Clear();
	}

	private void KFHPMMKMDKG(long MGDKBABICII)
	{
		NHCLFDIEDAP(MGDKBABICII);
	}

	private static void EDPBFENHJLO(Button ILBHDFODPJI, bool ECACABAAFDJ)
	{
		if (!(ILBHDFODPJI == null))
		{
			ILBHDFODPJI.transform.parent.KJKHOEOBEPE(ECACABAAFDJ);
		}
	}

	private List<NJEDNGHNLKB> LJICHLOGJLN(uint MAHPLAAOBNC, uint OBMMJFNAGLB)
	{
		List<NJEDNGHNLKB> list = new List<NJEDNGHNLKB>();
		List<BMJKLEPDHBI> list2 = IFFLFPDJEKE(MAHPLAAOBNC, OBMMJFNAGLB);
		for (int i = 0; i < list2.Count; i++)
		{
			NJEDNGHNLKB nJEDNGHNLKB = AKLKEJOCJFD(list2.get_Item(i).ALPBFMIOKNP);
			if (OLMLEPHDMFO(nJEDNGHNLKB))
			{
				list.Add(nJEDNGHNLKB);
			}
		}
		return list;
	}

	private static NJEDNGHNLKB KIKIJEFMPNN(IList<JIBNNNKHFIB> NFKHNKCGMMP, ulong EBPECFDFKJL)
	{
		if (NFKHNKCGMMP == null)
		{
			return null;
		}
		for (int i = 0; i < NFKHNKCGMMP.Count; i++)
		{
			NJEDNGHNLKB nJEDNGHNLKB = NFKHNKCGMMP.get_Item(i)?.BBIPLPPPFFN;
			if (nJEDNGHNLKB != null && nJEDNGHNLKB.MEGFONCMLPG == EBPECFDFKJL)
			{
				return nJEDNGHNLKB;
			}
		}
		return null;
	}

	private void NCLPLKOJENM()
	{
		if (OPOCLCKCECG != OAGOAGJHIJD.Recipe)
		{
			return;
		}
		List<LoopGridViewItem> list = CMKMNMPAKDE.MPMPDFCPKKC();
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			LoopGridViewItem loopGridViewItem = list.get_Item(i);
			if (!(loopGridViewItem == null))
			{
				(loopGridViewItem.DMLAAAJAFLL as GJHAFBDILAB)?.CNDFNNPFBJL();
			}
		}
	}

	[CompilerGenerated]
	private void PBOLJFEMMDK(GameObject BPHHALPPCME)
	{
		ADMCCCLEOGH(1);
	}

	[CompilerGenerated]
	private void DOPAHBMKCCP(GameObject BPHHALPPCME)
	{
		MOLKJHEMNOG();
	}

	private void EJLJIDGJJED(GameObject PJIBLJBPEAO)
	{
		/*Error: ldloca 119 (out-of-bounds)*/;
		/*Error near IL_0002: Unknown opcode: 0xAC*/;
	}

	private void DKBEMNDCLKE(uint MAHPLAAOBNC, uint HHPGPDFHFCE, int MFKPKHGPOCK)
	{
		NANEDAOMGFN CS_0024_003C_003E8__locals14 = new NANEDAOMGFN();
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.recipeId = MAHPLAAOBNC;
		CS_0024_003C_003E8__locals14.craftCount = HHPGPDFHFCE;
		CS_0024_003C_003E8__locals14.slotIndex = MFKPKHGPOCK;
		uint dMLHBKGBCOD = DMLHBKGBCOD;
		if (JILOCAEFDEA(out var DPCDMNPKHKD, out var CPJJLEIGOBN, out var MHJOODDGJAH))
		{
			if (!MessageBox.GDEKMDCEAML("ESScienceComposeQuickDiamond"))
			{
				GCEHPMMPIKK(CS_0024_003C_003E8__locals14.recipeId, CS_0024_003C_003E8__locals14.craftCount, CS_0024_003C_003E8__locals14.slotIndex, dMLHBKGBCOD, DPCDMNPKHKD, CPJJLEIGOBN, MHJOODDGJAH);
				return;
			}
			double num = Singleton<JPNCPBHPNLA>.Instance.KMOBNOBDDKI();
			if (num < (double)MHJOODDGJAH)
			{
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(DPCDMNPKHKD);
				string iIFKFKKDPAP = ((oIJFLKHENML != null) ? oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE : string.Empty);
				OJFIFGCJIJE.FHDIGCLAJLG((double)MHJOODDGJAH - num, CPJJLEIGOBN, iIFKFKKDPAP, () =>
				{
					CS_0024_003C_003E8__locals14._003C_003E4__this.GAKHKLOLAHP(CS_0024_003C_003E8__locals14.recipeId, CS_0024_003C_003E8__locals14.craftCount, CS_0024_003C_003E8__locals14.slotIndex);
				});
				return;
			}
		}
		GAKHKLOLAHP(CS_0024_003C_003E8__locals14.recipeId, CS_0024_003C_003E8__locals14.craftCount, CS_0024_003C_003E8__locals14.slotIndex);
	}

	public List<uint> PBEAKIPGELN(uint FILEGIMMGKF)
	{
		List<uint> list = new List<uint>();
		for (int i = 0; i < PEFLGPLOBNH.Count; i++)
		{
			uint num = PEFLGPLOBNH.get_Item(i);
			if (FILEGIMMGKF == 0)
			{
				list.Add(num);
				continue;
			}
			BFOOMNDFDBJ dataById = LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(num);
			if (dataById != null && dataById.JFDCJHCLCCB == FILEGIMMGKF)
			{
				list.Add(num);
			}
		}
		return list;
	}

	[CompilerGenerated]
	private void PLHNCBAOCNN(GameObject BPHHALPPCME)
	{
		MOMEKNCAEFF(1);
	}

	private void MDOKKPEHHGJ(GameObject PJIBLJBPEAO)
	{
		uint num = LKPKEOCIFAI.PBKDJDIEMAG.LMECAJKJNJF;
		if (num != 0)
		{
			ANKHKMGHHOB.HPLJKFPDDLE(new ANKHKMGHHOB.HAMFMEHIKFN
			{
				NGIAFEBEBLH = JBJAAEBAGMJ.transform,
				ICEEOKIEEPA = new NJEDNGHNLKB
				{
					LPPNHNIELOA = num
				}
			});
		}
	}

	private void NMPCALPGOAL()
	{
		uint num = NFJKJMEOMND();
		if (num == 0)
		{
			return;
		}
		BFOOMNDFDBJ dataById = LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(num, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		foreach (Transform item in NLHOOFIKMGM.transform)
		{
			if (item.gameObject.activeSelf)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
		List<NJEDNGHNLKB> list = new List<NJEDNGHNLKB>(dataById.MOFGFHODELK.OMLJOLDNBOE.Count);
		for (int i = 0; i < dataById.MOFGFHODELK.OMLJOLDNBOE.Count; i++)
		{
			list.Add(new NJEDNGHNLKB
			{
				LPPNHNIELOA = dataById.MOFGFHODELK.OMLJOLDNBOE[i],
				PLOJGEPEHHL = (int)dataById.MOFGFHODELK.DNKINNAGKKE[i] * GKPNDCGCMFJ
			});
		}
		list.Sort((NJEDNGHNLKB a, NJEDNGHNLKB b) =>
		{
			//IL_0002: Invalid comparison between Unknown and I4
			//IL_0045: Invalid comparison between Unknown and I4
			if ((int)/*Error near IL_0004: Stack underflow*/ > 7)
			{
				if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000e: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000e: Metadata token must be either a methoddef, memberref or methodspec*/;
			}
			if (/*Error near IL_003e: Stack underflow*/ <= /*Error near IL_003e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0043: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*OpCode not supported: DebugBreak*/;
			if ((int)/*Error near IL_0047: Stack underflow*/ <= 2)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0049: Stack underflow*/ != /*Error near IL_0049: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_004b: Stack underflow*/ != /*Error near IL_004b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_004d: Stack underflow*/ >= /*Error near IL_004d: Stack underflow*/)
			{
				if ((int)/*Error near IL_0062: ldarg 51 (out-of-bounds)*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0066: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0066: Read out of bounds.*/;
			}
			if (/*Error near IL_004f: Stack underflow*/ <= /*Error near IL_004f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0051: Stack underflow*/ < /*Error near IL_0051: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0056: Stack underflow*/ == /*Error near IL_0056: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_005b: Stack underflow*/ > /*Error near IL_005b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_005d: Stack underflow*/ <= /*Error near IL_005d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			int num4 = (int)/*Error near IL_005e: Stack underflow*/;
			if (/*Error near IL_0063: Stack underflow*/ == /*Error near IL_0063: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0065: Stack underflow*/ != /*Error near IL_0065: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0066: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0066: Read out of bounds.*/;
		});
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			EIKFEGMCENK CS_0024_003C_003E8__locals14 = new EIKFEGMCENK();
			CS_0024_003C_003E8__locals14._003C_003E4__this = this;
			NJEDNGHNLKB nJEDNGHNLKB = list.get_Item(num2);
			CBCGPNPIKAL cBCGPNPIKAL = new CBCGPNPIKAL(NLHOOFIKMGM.GHHMGPGKEBD());
			cBCGPNPIKAL.FBLAPOADHKD(nJEDNGHNLKB);
			if (OPOCLCKCECG != OAGOAGJHIJD.Recipe)
			{
				continue;
			}
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(nJEDNGHNLKB.LPPNHNIELOA);
			int num3 = Singleton<MHJIIPMGNOD>.Instance.LEMMOOEPCDK(nJEDNGHNLKB.LPPNHNIELOA);
			if (!PNFKCFPKMGM(dataById2) || num3 <= nJEDNGHNLKB.PLOJGEPEHHL)
			{
				continue;
			}
			cBCGPNPIKAL.BPICAOAPCKP(IDJOLHPECMD: true);
			CS_0024_003C_003E8__locals14.itemId = nJEDNGHNLKB.LPPNHNIELOA;
			CS_0024_003C_003E8__locals14.needCount = nJEDNGHNLKB.PLOJGEPEHHL;
			cBCGPNPIKAL.BLIEONLPDPM((CBCGPNPIKAL _) =>
			{
				DBFKBDDGAPK CS_0024_003C_003E8__locals21 = new DBFKBDDGAPK();
				CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals14;
				CS_0024_003C_003E8__locals21.currentRecipeId = CS_0024_003C_003E8__locals14._003C_003E4__this.NFJKJMEOMND();
				List<ulong> value = null;
				if (CS_0024_003C_003E8__locals14._003C_003E4__this.OOELPPKKOJC == CS_0024_003C_003E8__locals21.currentRecipeId)
				{
					CS_0024_003C_003E8__locals14._003C_003E4__this.AHNHIOCMPAI.TryGetValue(CS_0024_003C_003E8__locals14.itemId, out value);
				}
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESScienceComposeEquipChooseDialog, new DDMKOEDEEMA.AKJFBHIEOCD
				{
					KOKKEMABOMA = CS_0024_003C_003E8__locals14.itemId,
					CLAJAFLEIKJ = CS_0024_003C_003E8__locals14.needCount,
					FOOHLJKFGOH = value,
					FFEFOLFDGBN = (List<ulong> uuids) =>
					{
						if (CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals1._003C_003E4__this.OOELPPKKOJC != CS_0024_003C_003E8__locals21.currentRecipeId)
						{
							CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals1._003C_003E4__this.AHNHIOCMPAI.Clear();
							CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals1._003C_003E4__this.OOELPPKKOJC = CS_0024_003C_003E8__locals21.currentRecipeId;
						}
						CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals1._003C_003E4__this.AHNHIOCMPAI.set_Item(CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals1.itemId, uuids);
					}
				});
			});
		}
	}

	private static bool OLMLEPHDMFO(NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return false;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(OIAPNLFMIFI.LPPNHNIELOA, ignoreEmpty: true);
		if (dataById == null || dataById.NLCEOGLCJCH != 305)
		{
			return false;
		}
		if (OIAPNLFMIFI.NMKNFHAPBBA != null && OIAPNLFMIFI.NMKNFHAPBBA.PNJDHEGNJDL.Count > 0)
		{
			return OIAPNLFMIFI.NMKNFHAPBBA.PNJDHEGNJDL[0] != 0;
		}
		return false;
	}

	private static bool JOPHJKNFANA(EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD NJEPEDIKENE, int MFKPKHGPOCK)
	{
		if (NJEPEDIKENE == null || MFKPKHGPOCK < 0 || MFKPKHGPOCK >= NJEPEDIKENE.CGEIPFNNNGC.Count)
		{
			return false;
		}
		EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG bJOFKALNDIG = NJEPEDIKENE.CGEIPFNNNGC[MFKPKHGPOCK];
		if (bJOFKALNDIG != null)
		{
			return bJOFKALNDIG.PJANDAKLMFD != 0;
		}
		return false;
	}

	private uint CPJADBBBKGL()
	{
		if (JCILLBANAAJ != null)
		{
			return JCILLBANAAJ.OHFFKFNEOPP;
		}
		if (FNABKCDNAAD < 0)
		{
			return 0u;
		}
		EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = Singleton<MHJIIPMGNOD>.Instance.FDLPCOMEKOB(AIHEPMBNIJA);
		if (lENOPOHNOGD == null || FNABKCDNAAD >= lENOPOHNOGD.CGEIPFNNNGC.Count)
		{
			return 0u;
		}
		return lENOPOHNOGD.CGEIPFNNNGC[FNABKCDNAAD]?.OHFFKFNEOPP ?? 0;
	}

	private void LJAEMOLNDGB(LoopGridViewItem FJBGLHBOJJI)
	{
		GJHAFBDILAB iMBDBDFDNLH = new GJHAFBDILAB(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void NHCLFDIEDAP(long MGDKBABICII)
	{
		if (!(KKGOLJHFAPN == null))
		{
			int gFJMHKJOILF = GFJMHKJOILF;
			bool flag = LBOEINPJGIM >= gFJMHKJOILF;
			GFJMHKJOILF = OJLJGOHHNKE(MGDKBABICII);
			if ((CIAHJGFAOHN || LBOEINPJGIM < 1 || LBOEINPJGIM > GFJMHKJOILF) | flag)
			{
				LBOEINPJGIM = GFJMHKJOILF;
			}
			CIAHJGFAOHN = false;
			DJFCKAILNAL = true;
			KKGOLJHFAPN.wholeNumbers = true;
			KKGOLJHFAPN.minValue = 1f;
			KKGOLJHFAPN.maxValue = GFJMHKJOILF;
			KKGOLJHFAPN.SetValueWithoutNotify(LBOEINPJGIM);
			HPCOEFABCCH = LBOEINPJGIM;
			DJFCKAILNAL = false;
			JNGLOOGGIPF();
		}
	}

	private long GPKJDPGEOBF()
	{
		long FNCDCLDNEHD;
		long ICNAKEEELJO;
		if (JCILLBANAAJ != null && JCILLBANAAJ.MMJHOHOADHL)
		{
			FNCDCLDNEHD = JCILLBANAAJ.PHGHMPLHCJJ;
		}
		else if (!BPMFKEEIPHB(out FNCDCLDNEHD, out ICNAKEEELJO))
		{
			return 0L;
		}
		long num = FNCDCLDNEHD - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num >= 0)
		{
			return num;
		}
		return 0L;
	}

	private void JMKPIFKPLPN(GJHAFBDILAB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null && !OIAPNLFMIFI.NFKODGGHKBI)
		{
			FNABKCDNAAD = OIAPNLFMIFI.DFGKEMAJING;
			if (OPOCLCKCECG == OAGOAGJHIJD.Recipe)
			{
				BNCIBMDOKLB = OIAPNLFMIFI.MAHPLAAOBNC;
			}
			else
			{
				HIEEGJFFPKD = OIAPNLFMIFI.DFGKEMAJING;
			}
			BFGNFBCANAI();
			JCILLBANAAJ = OIAPNLFMIFI;
			JCILLBANAAJ.OCJHPGDFPFE(AEGBDPPNNHC: true);
			PKMMCDDABCI(OIAPNLFMIFI.MAHPLAAOBNC);
			if (OPOCLCKCECG == OAGOAGJHIJD.Produce)
			{
				JILEODIIFLB();
			}
			else
			{
				EPGADAEGJFO(OMMIICOEDPL: true, BGJFKMLBEHA: false, OFPAMCNLPGA: false);
			}
		}
	}

	private static bool DJNIEFIKADK(long MGDKBABICII, uint PCGGPJCJDNJ)
	{
		uint num = LKPKEOCIFAI.PBKDJDIEMAG.NKAGAMMKKFD;
		if (MGDKBABICII <= 0 || num == 0 || PCGGPJCJDNJ == 0)
		{
			return false;
		}
		return (long)PCGGPJCJDNJ * (long)num >= MGDKBABICII;
	}

	private void NGFLMAINCMK(uint MFKPKHGPOCK, uint MAHPLAAOBNC, uint HHPGPDFHFCE)
	{
		OFAIPICLOAG CS_0024_003C_003E8__locals16 = new OFAIPICLOAG();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		CS_0024_003C_003E8__locals16.slotIndex = MFKPKHGPOCK;
		CS_0024_003C_003E8__locals16.recipeId = MAHPLAAOBNC;
		CS_0024_003C_003E8__locals16.craftCount = HHPGPDFHFCE;
		Singleton<MHJIIPMGNOD>.Instance.GGNAHOIANCI(AIHEPMBNIJA, CS_0024_003C_003E8__locals16.slotIndex, (int ret) =>
		{
			if (ret == -1000001)
			{
				CS_0024_003C_003E8__locals16._003C_003E4__this.JAJDCPANEDC(DOPNDNCHIAB: false);
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(MHJIIPMGNOD.PGOLDNCBFOK((Action close) =>
				{
					KPLAPAEKPGB CS_0024_003C_003E8__locals18 = new KPLAPAEKPGB();
					CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals16;
					CS_0024_003C_003E8__locals18.close = close;
					Singleton<MHJIIPMGNOD>.Instance.HOKCELLBIOB(CS_0024_003C_003E8__locals16._003C_003E4__this.AIHEPMBNIJA, CS_0024_003C_003E8__locals16.slotIndex, CS_0024_003C_003E8__locals16.recipeId, CS_0024_003C_003E8__locals16.craftCount, (int againRet) =>
					{
						if (againRet == -1000001)
						{
							CS_0024_003C_003E8__locals18.close?.Invoke();
							CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1._003C_003E4__this.ANKGKGKDJEC();
						}
					});
				}, () =>
				{
					CS_0024_003C_003E8__locals16._003C_003E4__this.JAJDCPANEDC(DOPNDNCHIAB: true);
				}));
				CS_0024_003C_003E8__locals16._003C_003E4__this.ANKGKGKDJEC();
			}
		});
	}

	public ENGJHDPDGKC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is FEJJDMMPOAE fEJJDMMPOAE)
		{
			AIHEPMBNIJA = fEJJDMMPOAE.GFGAGCCCFNG;
			GNIKGDDNDFE = fEJJDMMPOAE.DPNKBFGMDAP;
		}
	}

	private void AKJMPDIAEHC(GameObject PJIBLJBPEAO)
	{
		CMMMAEEAGDK CS_0024_003C_003E8__locals17 = new CMMMAEEAGDK();
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		CS_0024_003C_003E8__locals17.recipeId = NFJKJMEOMND();
		if (CS_0024_003C_003E8__locals17.recipeId == 0 || GKPNDCGCMFJ <= 0)
		{
			return;
		}
		CS_0024_003C_003E8__locals17.slotIndex = DEFDFFMOGHB();
		if (CS_0024_003C_003E8__locals17.slotIndex < 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2018046));
			return;
		}
		CS_0024_003C_003E8__locals17.craftCount = (uint)GKPNDCGCMFJ;
		if (!GJLKLOLNJNN(CS_0024_003C_003E8__locals17.recipeId, CS_0024_003C_003E8__locals17.craftCount))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2018049));
			return;
		}
		List<NJEDNGHNLKB> list = LJICHLOGJLN(CS_0024_003C_003E8__locals17.recipeId, CS_0024_003C_003E8__locals17.craftCount);
		if (list.Count > 0)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESComHintItemDialog, new LGADMJBCICO.CFCFLGJIOCI
			{
				GDOKHMHOCKH = LGADMJBCICO.DOIHIGGIELH.CraftEquipPlugin,
				JFFJCCMJNEJ = list,
				OMIFNKBIAJJ = () =>
				{
					CS_0024_003C_003E8__locals17._003C_003E4__this.DKBEMNDCLKE(CS_0024_003C_003E8__locals17.recipeId, CS_0024_003C_003E8__locals17.craftCount, CS_0024_003C_003E8__locals17.slotIndex);
				}
			});
		}
		else
		{
			DKBEMNDCLKE(CS_0024_003C_003E8__locals17.recipeId, CS_0024_003C_003E8__locals17.craftCount, CS_0024_003C_003E8__locals17.slotIndex);
		}
	}

	private void PFDPAILJKPO()
	{
		MAKPEDAGONG(1);
	}

	private long COJLFFBFADN(uint MFKPKHGPOCK)
	{
		EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = Singleton<MHJIIPMGNOD>.Instance.FDLPCOMEKOB(AIHEPMBNIJA);
		if (lENOPOHNOGD == null || MFKPKHGPOCK >= lENOPOHNOGD.CGEIPFNNNGC.Count)
		{
			return 0L;
		}
		EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG bJOFKALNDIG = lENOPOHNOGD.CGEIPFNNNGC[(int)MFKPKHGPOCK];
		if (bJOFKALNDIG == null || bJOFKALNDIG.PJANDAKLMFD == 0)
		{
			return 0L;
		}
		long num = bJOFKALNDIG.OLHCEDOOEKK - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num >= 0)
		{
			return num;
		}
		return 0L;
	}

	private void DGINEMPPEAC(uint MFKPKHGPOCK, uint PCGGPJCJDNJ)
	{
		GGIKFKNPGBK CS_0024_003C_003E8__locals18 = new GGIKFKNPGBK();
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		CS_0024_003C_003E8__locals18.slotIndex = MFKPKHGPOCK;
		if (BCOIPKOFIGO(CS_0024_003C_003E8__locals18.slotIndex))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2018050));
			return;
		}
		long mGDKBABICII = COJLFFBFADN(CS_0024_003C_003E8__locals18.slotIndex);
		CS_0024_003C_003E8__locals18.coverAll = DJNIEFIKADK(mGDKBABICII, PCGGPJCJDNJ);
		Singleton<MHJIIPMGNOD>.Instance.JDHBLKGAENH(AIHEPMBNIJA, CS_0024_003C_003E8__locals18.slotIndex, PCGGPJCJDNJ, (int ret) =>
		{
			if (ret == -1000001)
			{
				CS_0024_003C_003E8__locals18._003C_003E4__this.OIGNMNIONHH();
				long num = CS_0024_003C_003E8__locals18._003C_003E4__this.COJLFFBFADN(CS_0024_003C_003E8__locals18.slotIndex);
				if ((num <= 0 || (CS_0024_003C_003E8__locals18.coverAll && num <= 1)) && Singleton<MHJIIPMGNOD>.Instance.LJJHEOOGLID(CS_0024_003C_003E8__locals18._003C_003E4__this.AIHEPMBNIJA, CS_0024_003C_003E8__locals18.slotIndex) && CS_0024_003C_003E8__locals18._003C_003E4__this.BBLPFOBLJDB(CS_0024_003C_003E8__locals18.slotIndex, out var MAHPLAAOBNC, out var HHPGPDFHFCE))
				{
					CS_0024_003C_003E8__locals18._003C_003E4__this.NGFLMAINCMK(CS_0024_003C_003E8__locals18.slotIndex, MAHPLAAOBNC, HHPGPDFHFCE);
				}
				else
				{
					CS_0024_003C_003E8__locals18._003C_003E4__this.OLJCGJECDMJ(CS_0024_003C_003E8__locals18.slotIndex);
				}
			}
		});
	}

	private void ABPJJEFGFGH()
	{
		CIAHJGFAOHN = AFJPOHKIGBL != FNABKCDNAAD;
		AFJPOHKIGBL = FNABKCDNAAD;
		uint num = LKPKEOCIFAI.PBKDJDIEMAG.LMECAJKJNJF;
		if (num != 0)
		{
			CCFCKOEBGHH.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(num));
		}
	}

	private void EHPFKCHDJJO(int CCFNJIAIHMB, bool CDNKPPLJMJJ = true)
	{
		if (CCFNJIAIHMB != GKPNDCGCMFJ)
		{
			ACKMFHHPIBL();
		}
		GKPNDCGCMFJ = CCFNJIAIHMB;
		if (CDNKPPLJMJJ)
		{
			LCPCCHBPKFC?.SetValueWithoutNotify(GKPNDCGCMFJ);
		}
		HACDHGFBCEG(GKPNDCGCMFJ);
	}

	private void GAKHKLOLAHP(uint MAHPLAAOBNC, uint HHPGPDFHFCE, int MFKPKHGPOCK)
	{
		CHGKIFJKGOL CS_0024_003C_003E8__locals22 = new CHGKIFJKGOL();
		CS_0024_003C_003E8__locals22._003C_003E4__this = this;
		CS_0024_003C_003E8__locals22.slotIndex = MFKPKHGPOCK;
		CS_0024_003C_003E8__locals22.recipeId = MAHPLAAOBNC;
		CS_0024_003C_003E8__locals22.craftCount = HHPGPDFHFCE;
		Singleton<MHJIIPMGNOD>.Instance.AECJGEGPCJB(CS_0024_003C_003E8__locals22.recipeId, CS_0024_003C_003E8__locals22.craftCount, AIHEPMBNIJA, (uint)CS_0024_003C_003E8__locals22.slotIndex, NGFAJNGIJAP: true, IFFLFPDJEKE(CS_0024_003C_003E8__locals22.recipeId, CS_0024_003C_003E8__locals22.craftCount), (int ret) =>
		{
			if (ret == -1000001)
			{
				CS_0024_003C_003E8__locals22._003C_003E4__this.ACKMFHHPIBL();
				CS_0024_003C_003E8__locals22._003C_003E4__this.JAJDCPANEDC(DOPNDNCHIAB: false);
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(MHJIIPMGNOD.PGOLDNCBFOK((Action close) =>
				{
					GJCNLALKGJC CS_0024_003C_003E8__locals25 = new GJCNLALKGJC();
					CS_0024_003C_003E8__locals25.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals22;
					CS_0024_003C_003E8__locals25.close = close;
					Singleton<MHJIIPMGNOD>.Instance.HOKCELLBIOB(CS_0024_003C_003E8__locals22._003C_003E4__this.AIHEPMBNIJA, (uint)CS_0024_003C_003E8__locals22.slotIndex, CS_0024_003C_003E8__locals22.recipeId, CS_0024_003C_003E8__locals22.craftCount, (int againRet) =>
					{
						if (againRet == -1000001)
						{
							CS_0024_003C_003E8__locals25.close?.Invoke();
							CS_0024_003C_003E8__locals25.CS_0024_003C_003E8__locals1._003C_003E4__this.NMJLIDAOPGD(CS_0024_003C_003E8__locals25.CS_0024_003C_003E8__locals1.recipeId);
						}
					});
				}, () =>
				{
					CS_0024_003C_003E8__locals22._003C_003E4__this.JAJDCPANEDC(DOPNDNCHIAB: true);
				}));
				CS_0024_003C_003E8__locals22._003C_003E4__this.NMJLIDAOPGD(CS_0024_003C_003E8__locals22.recipeId);
			}
		});
	}

	private void JILEODIIFLB()
	{
		if (FNABKCDNAAD < 0)
		{
			EPGADAEGJFO(OMMIICOEDPL: true, BGJFKMLBEHA: false, OFPAMCNLPGA: false);
			return;
		}
		EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = Singleton<MHJIIPMGNOD>.Instance.FDLPCOMEKOB(AIHEPMBNIJA);
		EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG bJOFKALNDIG = null;
		if (lENOPOHNOGD != null && FNABKCDNAAD < lENOPOHNOGD.CGEIPFNNNGC.Count)
		{
			bJOFKALNDIG = lENOPOHNOGD.CGEIPFNNNGC[FNABKCDNAAD];
		}
		if (bJOFKALNDIG == null || bJOFKALNDIG.PJANDAKLMFD == 0)
		{
			EPGADAEGJFO(OMMIICOEDPL: true, BGJFKMLBEHA: false, OFPAMCNLPGA: false);
		}
		else if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < bJOFKALNDIG.OLHCEDOOEKK)
		{
			EPGADAEGJFO(OMMIICOEDPL: false, BGJFKMLBEHA: true, OFPAMCNLPGA: false);
			ABPJJEFGFGH();
			HGAJIEACDOK(KOIOGLNOFPH: true);
		}
		else
		{
			EPGADAEGJFO(OMMIICOEDPL: false, BGJFKMLBEHA: false, OFPAMCNLPGA: true);
		}
	}

	private bool BCOIPKOFIGO(uint MFKPKHGPOCK)
	{
		EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = Singleton<MHJIIPMGNOD>.Instance.FDLPCOMEKOB(AIHEPMBNIJA);
		if (lENOPOHNOGD == null || MFKPKHGPOCK >= lENOPOHNOGD.CGEIPFNNNGC.Count)
		{
			return false;
		}
		EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG bJOFKALNDIG = lENOPOHNOGD.CGEIPFNNNGC[(int)MFKPKHGPOCK];
		if (bJOFKALNDIG != null && bJOFKALNDIG.PJANDAKLMFD != 0)
		{
			return DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= bJOFKALNDIG.OLHCEDOOEKK;
		}
		return false;
	}

	private void GFBENNAMKPA()
	{
		EHPFKCHDJJO(KHLHMOAANEF);
	}

	private void OCECMDLIAAO(GJHAFBDILAB OIAPNLFMIFI)
	{
		bool num = OIAPNLFMIFI != null && !OIAPNLFMIFI.NFKODGGHKBI && OPOCLCKCECG == OAGOAGJHIJD.Recipe && FNABKCDNAAD != OIAPNLFMIFI.DFGKEMAJING;
		JMKPIFKPLPN(OIAPNLFMIFI);
		if (num)
		{
			GLGNLKJHPJO();
		}
	}

	public void OMBOBENFBBL(bool KGLHBNLBMMA)
	{
		if (JLEPJNOJLJG == null && MLLNNPOCEDM != null)
		{
			JLEPJNOJLJG = MMJCJHGDHGJ.ELKJBCBJPNG(MLLNNPOCEDM.transform, "GrpCurrency");
		}
		JLEPJNOJLJG.KJKHOEOBEPE(KGLHBNLBMMA);
	}

	private void EMJHPNAIJDO()
	{
		uint num = NFJKJMEOMND();
		bool flag = num != 0 && Singleton<MHJIIPMGNOD>.Instance.ONHPBKPIILK(num) >= 1;
		bool flag2 = EKMKPPNIPNL();
		if (OPOCLCKCECG == OAGOAGJHIJD.Recipe)
		{
			KNPFIBNIFOI.KJKHOEOBEPE(flag2);
			HBJOOEGJGMF.KJKHOEOBEPE(flag2);
		}
		EDPBFENHJLO(PPOHJLACNOI, !flag);
		if (!flag)
		{
			EDPBFENHJLO(HBGJGFFBIHF, ECACABAAFDJ: false);
			OHCDKHGNNFM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			EDPBFENHJLO(HBGJGFFBIHF, flag2);
			OHCDKHGNNFM.KJKHOEOBEPE(!flag2);
		}
	}

	private bool JJNAMKPIEKK(uint MFKPKHGPOCK, uint MABDMNAJLHI)
	{
		if (FAAIABCLIIK(MFKPKHGPOCK) == MABDMNAJLHI)
		{
			return true;
		}
		PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2018083));
		return false;
	}

	private void BPMNMNPLFCA(uint MAHPLAAOBNC)
	{
		BFOOMNDFDBJ dataById = LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(MAHPLAAOBNC, ignoreEmpty: true);
		OIJFLKHENML oIJFLKHENML = ((dataById != null) ? LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.CICBJAGANKJ, ignoreEmpty: true) : null);
		string text = ((oIJFLKHENML?.MOLMKCBPIAH != null) ? oIJFLKHENML.MOLMKCBPIAH.EFBNCCHMFCE : string.Empty);
		JBCDNAGKMMF.text = HOMJKCMHFCE.OEFJKLGKDEC(2018072, text);
		CLDDHKKPGKD?.OFCHJEBIIKP();
		HCLKAEMHKOC.KJKHOEOBEPE(JLDANEKNAAH: true);
		CLDDHKKPGKD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object BPHHALPPCME) =>
		{
			HCLKAEMHKOC.KJKHOEOBEPE(JLDANEKNAAH: false);
			CLDDHKKPGKD = null;
		});
	}

	private void MAKPEDAGONG(int LNMBPJHDCHD)
	{
		if (NFJKJMEOMND() != 0)
		{
			EHPFKCHDJJO(Mathf.Clamp(GKPNDCGCMFJ + LNMBPJHDCHD, 1, KHLHMOAANEF));
		}
	}

	private uint FAAIABCLIIK(uint MFKPKHGPOCK)
	{
		return DNJLHGGBCIF(COJLFFBFADN(MFKPKHGPOCK));
	}

	private void GHIJHNBBEBK()
	{
		if (!(BLHKGHIELEL != null) && !(EIOLKJPFNDD == null))
		{
			BLHKGHIELEL = Singleton<NNHAJKKJGGJ>.Instance.MJHGEDMBAPP(EIOLKJPFNDD.gameObject, new List<uint>(), CAEKBFBOHGH, MLLNNPOCEDM);
		}
	}

	private void BJNALODCINK(uint KOKKEMABOMA, uint CCFNJIAIHMB, bool HGDBFLMFMEJ)
	{
		if (!(NOEHEKMACPJ == null) && KOKKEMABOMA != 0 && CCFNJIAIHMB != 0)
		{
			Transform transform = NOEHEKMACPJ.JBJILGPFMHJ();
			if (!(transform == null))
			{
				new KGMHPNHPDHD(transform).PKBKGFGNFBL(KOKKEMABOMA, CCFNJIAIHMB, HGDBFLMFMEJ);
			}
		}
	}

	private void OIHAFDEAOGL(ref int JCIPIHIIBNL, int CCFNJIAIHMB)
	{
		if (JCIPIHIIBNL < 0 || JCIPIHIIBNL == CCFNJIAIHMB)
		{
			JCIPIHIIBNL = CCFNJIAIHMB;
			return;
		}
		JCIPIHIIBNL = CCFNJIAIHMB;
		CGBMGEDJEOK.GIHGGCIHBLK(9701052);
	}

	private void OIGNMNIONHH()
	{
		if (!(KNLOEPNJDIK == null))
		{
			KNLOEPNJDIK.ResetTrigger("FillBarTips");
			KNLOEPNJDIK.SetTrigger("FillBarTips");
		}
	}

	protected override void LKOLLIOIEBI()
	{
		PINFALAFGPD pINFALAFGPD = new PINFALAFGPD();
		pINFALAFGPD._003C_003E4__this = this;
		base.LKOLLIOIEBI();
		KLHIOAOOAKL();
		if (OPOCLCKCECG != OAGOAGJHIJD.Produce)
		{
			return;
		}
		List<LoopGridViewItem> list = CMKMNMPAKDE.MPMPDFCPKKC();
		pINFALAFGPD.anyJustFinished = false;
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				PHGOLLJPDAN CS_0024_003C_003E8__locals10 = new PHGOLLJPDAN();
				CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1 = pINFALAFGPD;
				LoopGridViewItem loopGridViewItem = list.get_Item(i);
				if (loopGridViewItem == null)
				{
					continue;
				}
				CS_0024_003C_003E8__locals10.item = loopGridViewItem.DMLAAAJAFLL as GJHAFBDILAB;
				if (CS_0024_003C_003E8__locals10.item == null)
				{
					continue;
				}
				CS_0024_003C_003E8__locals10.itemIndex = loopGridViewItem.CKBCDPFIMLH;
				CS_0024_003C_003E8__locals10.item.LKOLLIOIEBI(() =>
				{
					CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1.anyJustFinished = true;
					if (CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.FNABKCDNAAD == CS_0024_003C_003E8__locals10.itemIndex)
					{
						CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.KCBEMAEHEBH(CS_0024_003C_003E8__locals10.item);
					}
				});
			}
		}
		if (pINFALAFGPD.anyJustFinished)
		{
			CGBMGEDJEOK.GIHGGCIHBLK(9701029);
		}
		if (DPNHKBFFPDN != null && DPNHKBFFPDN.gameObject.activeSelf)
		{
			HGAJIEACDOK(KOIOGLNOFPH: false);
		}
	}

	private bool BBLPFOBLJDB(uint MFKPKHGPOCK, out uint MAHPLAAOBNC, out uint HHPGPDFHFCE)
	{
		MAHPLAAOBNC = 0u;
		HHPGPDFHFCE = 0u;
		EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = Singleton<MHJIIPMGNOD>.Instance.FDLPCOMEKOB(AIHEPMBNIJA);
		if (lENOPOHNOGD == null || MFKPKHGPOCK >= lENOPOHNOGD.CGEIPFNNNGC.Count)
		{
			return false;
		}
		EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG bJOFKALNDIG = lENOPOHNOGD.CGEIPFNNNGC[(int)MFKPKHGPOCK];
		if (bJOFKALNDIG == null || bJOFKALNDIG.PJANDAKLMFD == 0)
		{
			return false;
		}
		MAHPLAAOBNC = bJOFKALNDIG.PJANDAKLMFD;
		HHPGPDFHFCE = bJOFKALNDIG.PLOJGEPEHHL;
		return true;
	}

	private void LKKMJOEEMIA()
	{
		if (!BPMFKEEIPHB(out var FNCDCLDNEHD, out var ICNAKEEELJO))
		{
			if (JCILLBANAAJ == null || !JCILLBANAAJ.MMJHOHOADHL)
			{
				return;
			}
			FNCDCLDNEHD = JCILLBANAAJ.PHGHMPLHCJJ;
			ICNAKEEELJO = JCILLBANAAJ.DEJHDANKMGP;
		}
		long num = FNCDCLDNEHD - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < 0)
		{
			num = 0L;
		}
		if (ICNAKEEELJO <= 0)
		{
			ICNAKEEELJO = 1L;
		}
		LKKMJOEEMIA(num, ICNAKEEELJO);
	}

	protected override void FALCDMCOLAO()
	{
		KBOBDBFIFAF();
		if (BLHKGHIELEL != null)
		{
			BLHKGHIELEL.MHEEICBDOEE();
			BLHKGHIELEL = null;
		}
		base.FALCDMCOLAO();
		if (CMKMNMPAKDE != null)
		{
			CMKMNMPAKDE.NDHGHLJMJKB = 0;
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void GCEHPMMPIKK(uint MAHPLAAOBNC, uint HHPGPDFHFCE, int MFKPKHGPOCK, uint PCGGPJCJDNJ, uint DPCDMNPKHKD, uint CPJJLEIGOBN, uint MHJOODDGJAH)
	{
		EMMHGNJKMDA CS_0024_003C_003E8__locals11 = new EMMHGNJKMDA();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.recipeId = MAHPLAAOBNC;
		CS_0024_003C_003E8__locals11.craftCount = HHPGPDFHFCE;
		CS_0024_003C_003E8__locals11.slotIndex = MFKPKHGPOCK;
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(1L);
		OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(DPCDMNPKHKD);
		string text = ((oIJFLKHENML != null) ? oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE : string.Empty);
		string text2 = ((oIJFLKHENML2 != null) ? oIJFLKHENML2.LOFOELMBDBM.EFBNCCHMFCE : string.Empty);
		string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(2018071, text2, MHJOODDGJAH, text, CPJJLEIGOBN, text2);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESComHintItemTodayTipsDialog, new OJFIFGCJIJE.NFDPMJGCJEJ
		{
			GDOKHMHOCKH = OJFIFGCJIJE.OOJGCFGGFNL.ConfirmTip,
			AIHEPMBNIJA = AIHEPMBNIJA,
			MFKPKHGPOCK = (uint)CS_0024_003C_003E8__locals11.slotIndex,
			MAHPLAAOBNC = CS_0024_003C_003E8__locals11.recipeId,
			OBMMJFNAGLB = CS_0024_003C_003E8__locals11.craftCount,
			GGFCIBLINLA = PCGGPJCJDNJ,
			FCMKJABEDAA = fCMKJABEDAA,
			HMCPPCEIBMN = "ESScienceComposeQuickDiamond",
			OMIFNKBIAJJ = () =>
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.GAKHKLOLAHP(CS_0024_003C_003E8__locals11.recipeId, CS_0024_003C_003E8__locals11.craftCount, CS_0024_003C_003E8__locals11.slotIndex);
			}
		});
	}

	private void HGLLOKCPLEN(GameObject PJIBLJBPEAO)
	{
		uint num = NFJKJMEOMND();
		if (num != 0)
		{
			BFOOMNDFDBJ dataById = LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(num, ignoreEmpty: true);
			if (dataById != null)
			{
				ANKHKMGHHOB.HPLJKFPDDLE(new ANKHKMGHHOB.HAMFMEHIKFN
				{
					NGIAFEBEBLH = NAOJFEMEPIJ.transform,
					ICEEOKIEEPA = new NJEDNGHNLKB
					{
						LPPNHNIELOA = dataById.HFECNFHCGGM
					}
				});
			}
		}
	}

	private void DOACNGPACBE()
	{
		uint num = LKPKEOCIFAI.PBKDJDIEMAG.LMECAJKJNJF;
		int num2 = ((num != 0) ? Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num, 0L) : 0);
		if (num2 < 0)
		{
			num2 = 0;
		}
		int num3 = ((LBOEINPJGIM < 1) ? 1 : LBOEINPJGIM);
		bool flag = !GOFIIJMCNNF && num3 > num2;
		EDPBFENHJLO(CHKHIBECFIN, flag);
		EDPBFENHJLO(BLPMGMOFFJG, !flag);
	}

	private void HGAJIEACDOK(bool KOIOGLNOFPH)
	{
		if (!BPMFKEEIPHB(out var FNCDCLDNEHD, out var ICNAKEEELJO))
		{
			if (JCILLBANAAJ == null || !JCILLBANAAJ.MMJHOHOADHL)
			{
				return;
			}
			FNCDCLDNEHD = JCILLBANAAJ.PHGHMPLHCJJ;
			ICNAKEEELJO = JCILLBANAAJ.DEJHDANKMGP;
		}
		if (ICNAKEEELJO <= 0)
		{
			ICNAKEEELJO = 1L;
		}
		long num = FNCDCLDNEHD - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < 0)
		{
			num = 0L;
		}
		if (OONEBGHJFBO != null)
		{
			OONEBGHJFBO.wholeNumbers = true;
			OONEBGHJFBO.minValue = 0f;
			OONEBGHJFBO.maxValue = 100f;
			int value = Mathf.RoundToInt((1f - (float)num / (float)ICNAKEEELJO) * 100f);
			value = Mathf.Clamp(value, 1, 99);
			OONEBGHJFBO.SetValueWithoutNotify(value);
		}
		LKKMJOEEMIA(num, ICNAKEEELJO);
		if (KOIOGLNOFPH || num != IPFDMHIGGFF)
		{
			IPFDMHIGGFF = num;
			if (BNKGODPBAEC != null)
			{
				BNKGODPBAEC.text = NJLJGIPKOMP.KCDFELMIFOO(num);
			}
			KFHPMMKMDKG(num);
		}
	}

	[CompilerGenerated]
	private void HMECDHDMOCE(GameObject BPHHALPPCME)
	{
		ADMCCCLEOGH(-1);
	}

	private void OLJCGJECDMJ(uint MFKPKHGPOCK)
	{
		EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = Singleton<MHJIIPMGNOD>.Instance.FDLPCOMEKOB(AIHEPMBNIJA);
		if (lENOPOHNOGD == null || MFKPKHGPOCK >= lENOPOHNOGD.CGEIPFNNNGC.Count)
		{
			return;
		}
		EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG bJOFKALNDIG = lENOPOHNOGD.CGEIPFNNNGC[(int)MFKPKHGPOCK];
		if (bJOFKALNDIG == null || bJOFKALNDIG.PJANDAKLMFD == 0)
		{
			return;
		}
		List<LoopGridViewItem> list = CMKMNMPAKDE.MPMPDFCPKKC();
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				LoopGridViewItem loopGridViewItem = list.get_Item(i);
				if (!(loopGridViewItem == null) && loopGridViewItem.CKBCDPFIMLH == (int)MFKPKHGPOCK)
				{
					(loopGridViewItem.DMLAAAJAFLL as GJHAFBDILAB)?.CJAEKACFDDN(bJOFKALNDIG.OLHCEDOOEKK);
					break;
				}
			}
		}
		if (FNABKCDNAAD == (int)MFKPKHGPOCK)
		{
			if (COJLFFBFADN(MFKPKHGPOCK) <= 0)
			{
				JILEODIIFLB();
			}
			else
			{
				HGAJIEACDOK(KOIOGLNOFPH: true);
			}
		}
	}

	private void OFDABKCAHIM()
	{
		FBBEOPFAFIP.KJKHOEOBEPE(GOFIIJMCNNF);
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
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		DEAACEKKILK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityColor");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		IOLBCLBJONE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Stock");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		EPOJBJHJILL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ComposeNum");
		LLKJNOPPFOK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Tab");
		PKBFCEKHDCG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TabL");
		GCBDCMNPMKK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TabR");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		KCLJHJBGHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSel");
		NAOJFEMEPIJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Preview");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FAOBAFHICII = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ComposeMinValue");
		OPKDOIKJPGK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ComposeMaxValue");
		KPDLMCEPOBE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ComposeMinus");
		PPCOHPNHNEA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ComposeMin");
		GEAFCHMAKOJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ComposeAdd");
		JFIFCCPHLEC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ComposeMax");
		LCPCCHBPKFC = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_Compose");
		NLHOOFIKMGM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BottomContent");
		NMFOIMIPLOG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_CurrencyIcon");
		JHCIEFBJLGH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CurrencyNum");
		OHCDKHGNNFM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpMax");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		MBMCIEDOFJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Normal");
		DPNHKBFFPDN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Ing");
		GNKBEFFADIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish");
		OONEBGHJFBO = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_GrpSlider");
		BNKGODPBAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CountDown");
		AIOCOLFELLP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Stop");
		BLPMGMOFFJG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_FastCreate");
		JBJAAEBAGMJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_FastItem");
		KCAABJFCMHF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Finish");
		GLJLECKEDLM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Claim");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		EIOLKJPFNDD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen");
		HCLKAEMHKOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHint");
		JBCDNAGKMMF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_HintText");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		AGBDGKCMOPP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_QueueText");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		NHEMILNGKEG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrencyConsume");
		LKIFGAKLMPM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Quick");
		PPOHJLACNOI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Lack");
		HBGJGFFBIHF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Compose");
		CGABIOMMAAM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_QuickDisabled");
		CCFCKOEBGHH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon_quickItem");
		PKADFMDEIIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_QuickItemMinValue");
		CFOALFBLFGE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_QuickItemMaxValue");
		FAAMEJDELJD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_QuickItemMinus");
		GBAHKAHKALP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_QuickItemMin");
		DDBAIKKGJBO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_QuickItemAdd");
		COMDFLJNPNM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_QuickItemMax");
		KKGOLJHFAPN = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_QuickItem");
		FBBEOPFAFIP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UseDiamondSelet");
		DFODLFLBFNC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_UseDiamond");
		NOEHEKMACPJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrencyConsume_1");
		KNPFIBNIFOI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpQuick");
		HBJOOEGJGMF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCompose");
		AGGHNLCKLMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time_New");
		LOMFGLMGFBH = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_GrpSpeedup");
		CHKHIBECFIN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CreateDisabled");
	}

	private void BFGNFBCANAI()
	{
		List<LoopGridViewItem> list = CMKMNMPAKDE.MPMPDFCPKKC();
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			LoopGridViewItem loopGridViewItem = list.get_Item(i);
			if (!(loopGridViewItem == null) && loopGridViewItem.DMLAAAJAFLL is GJHAFBDILAB gJHAFBDILAB)
			{
				gJHAFBDILAB.OCJHPGDFPFE(loopGridViewItem.CKBCDPFIMLH == FNABKCDNAAD);
				if (loopGridViewItem.CKBCDPFIMLH == FNABKCDNAAD)
				{
					JCILLBANAAJ = gJHAFBDILAB;
				}
			}
		}
	}

	private void JAJDCPANEDC(bool DOPNDNCHIAB)
	{
		if (GDAFPBPJKPG != null)
		{
			GDAFPBPJKPG.enabled = DOPNDNCHIAB;
		}
	}

	private void HNMEHHCDMIP(uint MAHPLAAOBNC, uint HHPGPDFHFCE, int MFKPKHGPOCK)
	{
		FNECGBMEMNA CS_0024_003C_003E8__locals13 = new FNECGBMEMNA();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.recipeId = MAHPLAAOBNC;
		Singleton<MHJIIPMGNOD>.Instance.AECJGEGPCJB(CS_0024_003C_003E8__locals13.recipeId, HHPGPDFHFCE, AIHEPMBNIJA, (uint)MFKPKHGPOCK, NGFAJNGIJAP: false, IFFLFPDJEKE(CS_0024_003C_003E8__locals13.recipeId, HHPGPDFHFCE), (int ret) =>
		{
			if (ret == -1000001)
			{
				CS_0024_003C_003E8__locals13._003C_003E4__this.ACKMFHHPIBL();
				CS_0024_003C_003E8__locals13._003C_003E4__this.BPMNMNPLFCA(CS_0024_003C_003E8__locals13.recipeId);
				CS_0024_003C_003E8__locals13._003C_003E4__this.PEFHKMFGPMB();
				if (CS_0024_003C_003E8__locals13._003C_003E4__this.OPOCLCKCECG == OAGOAGJHIJD.Produce)
				{
					CS_0024_003C_003E8__locals13._003C_003E4__this.ANKGKGKDJEC();
				}
				else
				{
					CS_0024_003C_003E8__locals13._003C_003E4__this.PKMMCDDABCI(CS_0024_003C_003E8__locals13.recipeId);
					CS_0024_003C_003E8__locals13._003C_003E4__this.NCLPLKOJENM();
				}
			}
		});
	}

	private static NJEDNGHNLKB AKLKEJOCJFD(ulong EBPECFDFKJL)
	{
		if (EBPECFDFKJL == 0L)
		{
			return null;
		}
		MHJIIPMGNOD mHJIIPMGNOD = Singleton<MHJIIPMGNOD>.Instance;
		NJEDNGHNLKB nJEDNGHNLKB = KIKIJEFMPNN(mHJIIPMGNOD.HPEGFJANGJD, EBPECFDFKJL);
		if (nJEDNGHNLKB != null)
		{
			return nJEDNGHNLKB;
		}
		nJEDNGHNLKB = KIKIJEFMPNN(mHJIIPMGNOD.BHKAGMELBKC, EBPECFDFKJL);
		if (nJEDNGHNLKB != null)
		{
			return nJEDNGHNLKB;
		}
		return KIKIJEFMPNN(mHJIIPMGNOD.DBHFPEFLLHG, EBPECFDFKJL);
	}

	private void MAJACLPAIFC(GameObject PJIBLJBPEAO)
	{
		/*Error: ldloca 119 (out-of-bounds)*/;
		/*Error near IL_0002: Unknown opcode: 0xAC*/;
	}

	[CompilerGenerated]
	private void GKCKHGHIPNO(GameObject BPHHALPPCME)
	{
		FANMLACGNNE();
	}

	private void KLHIOAOOAKL(bool KOIOGLNOFPH = false)
	{
		if (!(HDNOCBKKKCH == null))
		{
			bool flag = Singleton<MHJIIPMGNOD>.Instance.FNJHNNGFJHA(AIHEPMBNIJA);
			if (KOIOGLNOFPH || flag != OABCMEOKPJH)
			{
				OABCMEOKPJH = flag;
				HDNOCBKKKCH.KJKHOEOBEPE(flag);
			}
		}
	}

	private void MDIENEFJLLE(uint FILEGIMMGKF, bool IIBGBIPFLDA)
	{
		uint num = NFJKJMEOMND();
		BCLIEEBGNBB = FILEGIMMGKF;
		foreach (EIMAIKOFJIM item in OPDGBAONPKL)
		{
			item.OCJHPGDFPFE(item.FILEGIMMGKF == FILEGIMMGKF);
		}
		if (OPOCLCKCECG != OAGOAGJHIJD.Recipe)
		{
			FANMLACGNNE();
		}
		else
		{
			BBAHFHJFANH(FILEGIMMGKF);
		}
		if (IIBGBIPFLDA)
		{
			uint num2 = NFJKJMEOMND();
			if (num2 != 0 && num2 != num)
			{
				GLGNLKJHPJO();
			}
		}
	}

	private static uint DNJLHGGBCIF(long MGDKBABICII)
	{
		uint num = LKPKEOCIFAI.PBKDJDIEMAG.NKAGAMMKKFD;
		if (MGDKBABICII <= 0 || num == 0)
		{
			return 0u;
		}
		uint num2 = (uint)(MGDKBABICII / num);
		if (MGDKBABICII % num != 0L)
		{
			num2++;
		}
		return num2;
	}

	private void NGBFJJGCHGL()
	{
		uint num = NFJKJMEOMND();
		if (num == 0)
		{
			return;
		}
		BFOOMNDFDBJ dataById = LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(num, ignoreEmpty: true);
		if (dataById != null)
		{
			long num2 = GJHAFBDILAB.ABEEEEJLEPC(dataById.APHEOMOOJKF, (uint)GKPNDCGCMFJ, AIHEPMBNIJA, dataById.JFDCJHCLCCB);
			if (num2 < 1)
			{
				num2 = 1L;
			}
			AEAEMNGPIFA.text = NJLJGIPKOMP.KCDFELMIFOO(num2);
		}
	}

	private void ADMCCCLEOGH(int LNMBPJHDCHD)
	{
		MOMEKNCAEFF(LBOEINPJGIM + LNMBPJHDCHD);
	}

	[CompilerGenerated]
	private void HMAKIKDGHCN(object BPHHALPPCME)
	{
		HCLKAEMHKOC.KJKHOEOBEPE(JLDANEKNAAH: false);
		CLDDHKKPGKD = null;
	}

	[CompilerGenerated]
	private void AMOFMGFIPOI(GameObject BPHHALPPCME)
	{
		PDJOCPHAPEH();
	}

	private void HJHPOAFBECG(int JFDBEBMJNEE, LoopGridViewItem FJBGLHBOJJI)
	{
		if (!(FJBGLHBOJJI.DMLAAAJAFLL is GJHAFBDILAB gJHAFBDILAB))
		{
			return;
		}
		if (OPOCLCKCECG == OAGOAGJHIJD.Recipe)
		{
			if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= ALEKOPLBOKO.Count)
			{
				return;
			}
			gJHAFBDILAB.PKBKGFGNFBL(ALEKOPLBOKO.get_Item(JFDBEBMJNEE), OCECMDLIAAO, AIHEPMBNIJA, JFDBEBMJNEE);
			gJHAFBDILAB.JHCLDGJNNAJ(0);
		}
		else
		{
			if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= OILHKLLCFED)
			{
				return;
			}
			EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = Singleton<MHJIIPMGNOD>.Instance.FDLPCOMEKOB(AIHEPMBNIJA);
			EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG cMGICGNOAJD = null;
			if (lENOPOHNOGD != null && JFDBEBMJNEE < lENOPOHNOGD.CGEIPFNNNGC.Count)
			{
				cMGICGNOAJD = lENOPOHNOGD.CGEIPFNNNGC[JFDBEBMJNEE];
			}
			gJHAFBDILAB.JGIKLODKMBM(OOCIJJKLLCI: true, (uint)JFDBEBMJNEE, cMGICGNOAJD, OCECMDLIAAO, AIHEPMBNIJA);
		}
		gJHAFBDILAB.OCJHPGDFPFE(JFDBEBMJNEE == FNABKCDNAAD);
		if (JFDBEBMJNEE == FNABKCDNAAD)
		{
			JCILLBANAAJ = gJHAFBDILAB;
		}
	}

	private uint NFJKJMEOMND()
	{
		if (OPOCLCKCECG == OAGOAGJHIJD.Recipe)
		{
			if (FNABKCDNAAD >= 0 && FNABKCDNAAD < ALEKOPLBOKO.Count)
			{
				return ALEKOPLBOKO.get_Item(FNABKCDNAAD);
			}
			return 0u;
		}
		if (JCILLBANAAJ != null && JCILLBANAAJ.MAHPLAAOBNC != 0)
		{
			return JCILLBANAAJ.MAHPLAAOBNC;
		}
		if (FNABKCDNAAD < 0)
		{
			return 0u;
		}
		EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = Singleton<MHJIIPMGNOD>.Instance.FDLPCOMEKOB(AIHEPMBNIJA);
		if (lENOPOHNOGD == null || FNABKCDNAAD >= lENOPOHNOGD.CGEIPFNNNGC.Count)
		{
			return 0u;
		}
		return lENOPOHNOGD.CGEIPFNNNGC[FNABKCDNAAD]?.PJANDAKLMFD ?? 0;
	}

	private void ANDAEEIDDCN()
	{
		uint num = NFJKJMEOMND();
		if (num != 0)
		{
			BFOOMNDFDBJ dataById = LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(num, ignoreEmpty: true);
			if (dataById != null)
			{
				uint num2 = ((OPOCLCKCECG == OAGOAGJHIJD.Produce) ? CPJADBBBKGL() : GJHAFBDILAB.JKDJEHCNDOC(dataById.HDCICCGPIGL, (uint)GKPNDCGCMFJ, AIHEPMBNIJA, dataById.JFDCJHCLCCB));
				ALECGJNLLNK.text = "×" + num2;
			}
		}
	}

	private void KCBEMAEHEBH(GJHAFBDILAB OIAPNLFMIFI)
	{
		JILEODIIFLB();
	}

	private bool GBPNBAHNJKF(uint GGFCIBLINLA, out uint DPCDMNPKHKD, out uint CPJJLEIGOBN, out uint MHJOODDGJAH)
	{
		DPCDMNPKHKD = LKPKEOCIFAI.PBKDJDIEMAG.LMECAJKJNJF;
		CPJJLEIGOBN = 0u;
		MHJOODDGJAH = 0u;
		if (GGFCIBLINLA == 0)
		{
			return false;
		}
		int num = ((DPCDMNPKHKD != 0) ? Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(DPCDMNPKHKD, 0L) : 0);
		if (num < 0)
		{
			num = 0;
		}
		if (DPCDMNPKHKD != 0 && (uint)num >= GGFCIBLINLA)
		{
			return false;
		}
		uint num2 = (uint)num;
		CPJJLEIGOBN = ((GGFCIBLINLA > num2) ? (GGFCIBLINLA - num2) : GGFCIBLINLA);
		if (CPJJLEIGOBN == 0)
		{
			return false;
		}
		MHJOODDGJAH = LGADMJBCICO.CPDDANLIACI(DPCDMNPKHKD, CPJJLEIGOBN);
		return MHJOODDGJAH != 0;
	}

	private List<BMJKLEPDHBI> IFFLFPDJEKE(uint MAHPLAAOBNC, uint OBMMJFNAGLB)
	{
		List<BMJKLEPDHBI> list = new List<BMJKLEPDHBI>();
		BFOOMNDFDBJ dataById = LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(MAHPLAAOBNC, ignoreEmpty: true);
		if (dataById == null || OBMMJFNAGLB == 0)
		{
			return list;
		}
		for (int i = 0; i < dataById.MOFGFHODELK.OMLJOLDNBOE.Count; i++)
		{
			uint num = dataById.MOFGFHODELK.OMLJOLDNBOE[i];
			int num2 = (int)dataById.MOFGFHODELK.DNKINNAGKKE[i];
			if (num2 <= 0 || !PNFKCFPKMGM(LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num, ignoreEmpty: true)))
			{
				continue;
			}
			long num3 = num2 * OBMMJFNAGLB;
			if (num3 > 0 && num3 <= int.MaxValue)
			{
				List<ulong> value = null;
				if (OOELPPKKOJC == MAHPLAAOBNC)
				{
					AHNHIOCMPAI.TryGetValue(num, out value);
				}
				DDMKOEDEEMA.EFBHMJPKEEN(num, (int)num3, value, list);
			}
		}
		return list;
	}

	public void ANKGKGKDJEC()
	{
		bool jNNJNBEFOIF = JNNJNBEFOIF;
		JNNJNBEFOIF = false;
		int hIEEGJFFPKD = HIEEGJFFPKD;
		JCILLBANAAJ = null;
		ALEKOPLBOKO.Clear();
		OILHKLLCFED = Singleton<MHJIIPMGNOD>.Instance.IFOGBKOGMBJ((EBOAPJKHDLL)AIHEPMBNIJA);
		EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = Singleton<MHJIIPMGNOD>.Instance.FDLPCOMEKOB(AIHEPMBNIJA);
		int num = -1;
		for (int i = 0; i < OILHKLLCFED; i++)
		{
			EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG bJOFKALNDIG = null;
			if (lENOPOHNOGD != null && i < lENOPOHNOGD.CGEIPFNNNGC.Count)
			{
				bJOFKALNDIG = lENOPOHNOGD.CGEIPFNNNGC[i];
			}
			if (bJOFKALNDIG != null && bJOFKALNDIG.PJANDAKLMFD != 0)
			{
				num = i;
				break;
			}
		}
		int gNIKGDDNDFE = GNIKGDDNDFE;
		GNIKGDDNDFE = -1;
		if (gNIKGDDNDFE >= 0 && gNIKGDDNDFE < OILHKLLCFED)
		{
			EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG bJOFKALNDIG2 = null;
			if (lENOPOHNOGD != null && gNIKGDDNDFE < lENOPOHNOGD.CGEIPFNNNGC.Count)
			{
				bJOFKALNDIG2 = lENOPOHNOGD.CGEIPFNNNGC[gNIKGDDNDFE];
			}
			if (bJOFKALNDIG2 != null && bJOFKALNDIG2.PJANDAKLMFD != 0)
			{
				FNABKCDNAAD = gNIKGDDNDFE;
			}
			else
			{
				FNABKCDNAAD = num;
			}
		}
		else if (!jNNJNBEFOIF && JOPHJKNFANA(lENOPOHNOGD, hIEEGJFFPKD))
		{
			FNABKCDNAAD = hIEEGJFFPKD;
		}
		else
		{
			FNABKCDNAAD = num;
		}
		HIEEGJFFPKD = FNABKCDNAAD;
		CMKMNMPAKDE.NDHGHLJMJKB = OILHKLLCFED;
		CMKMNMPAKDE.OOBMAFNFHCM();
		if (FNABKCDNAAD > 0)
		{
			CMKMNMPAKDE.CHMBEHKCGJE(FNABKCDNAAD, IBNEEGGFFAD: false);
		}
		else
		{
			CMKMNMPAKDE.ABIEAFHLELM = 1f;
		}
		bool flag = OILHKLLCFED == 0 || num < 0;
		NFKIDPLLFGA.KJKHOEOBEPE(flag);
		KCLJHJBGHGG.KJKHOEOBEPE(!flag);
		KLHIOAOOAKL(KOIOGLNOFPH: true);
		PEFHKMFGPMB();
		if (num < 0)
		{
			return;
		}
		BFGNFBCANAI();
		if (JCILLBANAAJ != null)
		{
			JMKPIFKPLPN(JCILLBANAAJ);
			return;
		}
		uint num2 = NFJKJMEOMND();
		if (num2 != 0)
		{
			PKMMCDDABCI(num2);
			JILEODIIFLB();
		}
	}
}

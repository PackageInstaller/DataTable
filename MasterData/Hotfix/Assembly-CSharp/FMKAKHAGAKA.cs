using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal sealed class FMKAKHAGAKA
{
	private readonly struct EGNGCKGOLJB
	{
		[CompilerGenerated]
		private readonly IIMIJKPMDCF GCPNKFNCLEB__BackingField;

		[CompilerGenerated]
		private readonly int CNDOBNCAPCH__BackingField;

		[CompilerGenerated]
		private readonly HIHIFAFGBPG LELKDKHLAIB__BackingField;

		[CompilerGenerated]
		private readonly uint EEHILFMHHOH__BackingField;

		[CompilerGenerated]
		private readonly ulong CBFMGDFICKJ__BackingField;

		public IIMIJKPMDCF LIBJANMBNBE
		{
			[CompilerGenerated]
			get
			{
				return GCPNKFNCLEB__BackingField;
			}
		}

		public int DMPHBCMIKDG
		{
			[CompilerGenerated]
			get
			{
				return CNDOBNCAPCH__BackingField;
			}
		}

		public HIHIFAFGBPG HLBEMDFFEFE
		{
			[CompilerGenerated]
			get
			{
				return LELKDKHLAIB__BackingField;
			}
		}

		public uint BJHIGAPDGBP
		{
			[CompilerGenerated]
			get
			{
				return EEHILFMHHOH__BackingField;
			}
		}

		public ulong ALPBFMIOKNP
		{
			[CompilerGenerated]
			get
			{
				return CBFMGDFICKJ__BackingField;
			}
		}

		public EGNGCKGOLJB(IIMIJKPMDCF OFDAEJFMPBG, int MFKPKHGPOCK, HIHIFAFGBPG OEDJAIAEONJ, uint IHCHOJFOAAJ = 0u, ulong IMPBIJAHPGH = 0uL)
		{
			GCPNKFNCLEB__BackingField = OFDAEJFMPBG;
			CNDOBNCAPCH__BackingField = MFKPKHGPOCK;
			LELKDKHLAIB__BackingField = OEDJAIAEONJ;
			EEHILFMHHOH__BackingField = IHCHOJFOAAJ;
			CBFMGDFICKJ__BackingField = IMPBIJAHPGH;
		}
	}

	private readonly struct DHFEKIODDAO
	{
		[CompilerGenerated]
		private readonly JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA CEHLBOLBODL__BackingField;

		[CompilerGenerated]
		private readonly JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA BPMFPIHFCPI__BackingField;

		[CompilerGenerated]
		private readonly HIHIFAFGBPG EINAODIBCAM__BackingField;

		[CompilerGenerated]
		private readonly bool AFKIIFMBMIH__BackingField;

		public JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA JIGEFNHJBBE
		{
			[CompilerGenerated]
			get
			{
				return CEHLBOLBODL__BackingField;
			}
		}

		public JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA KHCFIGIJBHG
		{
			[CompilerGenerated]
			get
			{
				return BPMFPIHFCPI__BackingField;
			}
		}

		public HIHIFAFGBPG BPALELNKPLE
		{
			[CompilerGenerated]
			get
			{
				return EINAODIBCAM__BackingField;
			}
		}

		public bool AFKJBAFMCGL
		{
			[CompilerGenerated]
			get
			{
				return AFKIIFMBMIH__BackingField;
			}
		}

		private DHFEKIODDAO(HIHIFAFGBPG HCHHAPOMAHK)
		{
			CEHLBOLBODL__BackingField = null;
			BPMFPIHFCPI__BackingField = null;
			EINAODIBCAM__BackingField = HCHHAPOMAHK;
			AFKIIFMBMIH__BackingField = true;
		}

		public static DHFEKIODDAO AEMDJNIFMFJ(HIHIFAFGBPG HCHHAPOMAHK)
		{
			return new DHFEKIODDAO(HCHHAPOMAHK);
		}

		public DHFEKIODDAO(JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA FEJNILNCPEL, JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA BHPNAHLMIHE, HIHIFAFGBPG HCHHAPOMAHK)
		{
			CEHLBOLBODL__BackingField = FEJNILNCPEL;
			BPMFPIHFCPI__BackingField = BHPNAHLMIHE;
			EINAODIBCAM__BackingField = HCHHAPOMAHK;
			AFKIIFMBMIH__BackingField = false;
		}
	}

	[CompilerGenerated]
	private sealed class OPNFBNAJMKD
	{
		public FMKAKHAGAKA _003C_003E4__this;

		public List<uint> requestIndices;

		public bool isLocked;

		public FPMEMJGMAJF callback;

		internal void JDEPDLOOMAE(int errorCode)
		{
			if (errorCode == -1000001)
			{
				_003C_003E4__this.HELLBIBBMOL(requestIndices, isLocked);
			}
			callback?.Invoke(errorCode);
		}

		public OPNFBNAJMKD()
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
	private sealed class DNIEFGBBMOM
	{
		public int excludedBackpackSlotIndex;

		internal bool GNDAKIDDAIJ(EGNGCKGOLJB context)
		{
			return context.DMPHBCMIKDG == excludedBackpackSlotIndex;
		}

		public DNIEFGBBMOM()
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
	private sealed class MCJMNONLCKF
	{
		public FMKAKHAGAKA _003C_003E4__this;

		public List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> exchanges;

		public FPMEMJGMAJF callback;

		public MCJMNONLCKF()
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

		internal void BLDDCEEGFIE(int ret)
		{
			if (ret == -1000001)
			{
				for (int i = 0; i < exchanges.Count; i++)
				{
					_003C_003E4__this.KIJLKNELPOF(exchanges.get_Item(i).JIGEFNHJBBE);
					_003C_003E4__this.KIJLKNELPOF(exchanges.get_Item(i).KHCFIGIJBHG);
				}
				List<int> list = new List<int>();
				for (int j = 0; j < _003C_003E4__this.HDIKOLFDLGJ.LCCIKPOOPAF(); j++)
				{
					list.Add(j);
				}
				_003C_003E4__this.JLPGGDEEOLO.EHGJGCALHOI(new ABHHGIOGEDA(HKEOPOAOJCC.Server, DIFLEPJDLGM.LocalMutation, null, list, GOLFFOFAPNI: false, FHAHABNOBFJ: false, JNPCNHGCBOL: false, DDAMGKKKNAA: false, _003C_003E4__this.PACMBCLHJKP.HBDANBCIAJM(_003C_003E4__this.PCLDBKKJPII.HJHMJBEOHGP)));
				_003C_003E4__this.LOLJKJMAKMM?.LPJAFAACCED(_003C_003E4__this.HDIKOLFDLGJ);
				_003C_003E4__this.LOLJKJMAKMM?.EBLFAAPMEPG();
			}
			callback?.Invoke(ret);
		}
	}

	[CompilerGenerated]
	private sealed class OLKCDBEPAJP
	{
		public FPMEMJGMAJF callback;

		public FMKAKHAGAKA _003C_003E4__this;

		public AEMMAGNNCEO source;

		public int sourceIndex;

		public HIHIFAFGBPG sourceItem;

		public EKOFJMJNECE target;

		public OLKCDBEPAJP()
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

		internal void DPOOBIIKFPN(int res)
		{
			EDBJGKGNGNB CS_0024_003C_003E8__locals5 = new EDBJGKGNGNB();
			CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1 = this;
			if (res != -1000001)
			{
				callback?.Invoke(res);
				return;
			}
			bool flag = _003C_003E4__this.PHKHNMFILHF(source, sourceIndex, sourceItem, out var LBAGFFMFJLC);
			CS_0024_003C_003E8__locals5.callbackInvoked = false;
			FPMEMJGMAJF jJKNCOLEFOO = (int errorCode) =>
			{
				CS_0024_003C_003E8__locals5.callbackInvoked = true;
				CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1.callback?.Invoke(errorCode);
			};
			bool flag2 = flag && MLFIILCEAFA(target) && _003C_003E4__this.HAPFNKJCCGA(LBAGFFMFJLC, target, jJKNCOLEFOO);
			int fKIIPJDABHC = (flag ? _003C_003E4__this.AICLHFHMNDP : (-10008));
			if (!flag2 && !CS_0024_003C_003E8__locals5.callbackInvoked)
			{
				callback?.Invoke(fKIIPJDABHC);
			}
		}
	}

	[CompilerGenerated]
	private sealed class EDBJGKGNGNB
	{
		public bool callbackInvoked;

		public OLKCDBEPAJP CS_0024_003C_003E8__locals1;

		public EDBJGKGNGNB()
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

		internal void FNOMJJILLBG(int errorCode)
		{
			callbackInvoked = true;
			CS_0024_003C_003E8__locals1.callback?.Invoke(errorCode);
		}
	}

	[CompilerGenerated]
	private sealed class MBIOOLDNGFP
	{
		public FPMEMJGMAJF callback;

		public FMKAKHAGAKA _003C_003E4__this;

		public DHFEKIODDAO unloadRequest;

		public EKOFJMJNECE target;

		public MEIPFEEBMBE slotType;

		public IKLFLDNFNEF unloadTargetFlashChange;

		public EGNGCKGOLJB sourceContext;

		public EGNGCKGOLJB targetContext;

		public int reloadNeedCount;

		internal void DAHOGJIOIFP(int errorCode)
		{
			if (errorCode != -1000001)
			{
				callback?.Invoke(errorCode);
				return;
			}
			_003C_003E4__this.AKAFNACBGAN(unloadRequest, target.DMPHBCMIKDG, slotType);
			MDFEJAAPECN(unloadTargetFlashChange);
			if (!_003C_003E4__this.PHKHNMFILHF(sourceContext, out var LBAGFFMFJLC) || !_003C_003E4__this.CGNCLELFPMJ(LBAGFFMFJLC, target, targetContext, reloadNeedCount, callback))
			{
				callback?.Invoke(-10008);
			}
		}

		public MBIOOLDNGFP()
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
	private sealed class LNMIONLIDLM
	{
		public FPMEMJGMAJF callback;

		public bool needChangeFillBullet;

		public FMKAKHAGAKA _003C_003E4__this;

		public EGNGCKGOLJB targetContext;

		public EGNGCKGOLJB sourceContext;

		public EKOFJMJNECE target;

		public FPMEMJGMAJF _003C_003E9__1;

		internal void HHIDPGGDDEG(int changeErrorCode)
		{
			if (changeErrorCode == -1000001)
			{
				_003C_003E4__this.FAFOJBGDMBF(target.DMPHBCMIKDG, targetContext.BJHIGAPDGBP, sourceContext.HLBEMDFFEFE);
			}
			callback?.Invoke(changeErrorCode);
		}

		public LNMIONLIDLM()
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

		internal void CJAGAHGBFBH(int transferErrorCode)
		{
			if (transferErrorCode != -1000001)
			{
				callback?.Invoke(transferErrorCode);
			}
			else if (!needChangeFillBullet)
			{
				callback?.Invoke(-1000001);
			}
			else if (!_003C_003E4__this.FHEDGNPCBHP(targetContext.BJHIGAPDGBP, sourceContext.HLBEMDFFEFE.KOKKEMABOMA, (int changeErrorCode) =>
			{
				if (changeErrorCode == -1000001)
				{
					_003C_003E4__this.FAFOJBGDMBF(target.DMPHBCMIKDG, targetContext.BJHIGAPDGBP, sourceContext.HLBEMDFFEFE);
				}
				callback?.Invoke(changeErrorCode);
			}))
			{
				callback?.Invoke(-10008);
			}
		}
	}

	[CompilerGenerated]
	private sealed class OHFKHOACOGN
	{
		public FMKAKHAGAKA _003C_003E4__this;

		public List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> exchangeItems;

		public FPMEMJGMAJF callback;

		internal void GDCPDCICLKO(int errorCode)
		{
			if (errorCode == -1000001)
			{
				_003C_003E4__this.EMKNHECCEBC(exchangeItems);
			}
			callback?.Invoke(errorCode);
		}

		public OHFKHOACOGN()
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
	private sealed class FLHNFJHBEHE
	{
		public FPMEMJGMAJF callback;

		public FMKAKHAGAKA _003C_003E4__this;

		public AEMMAGNNCEO splitSource;

		public int splitSourceIndex;

		public EKOFJMJNECE target;

		public FLHNFJHBEHE()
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

		internal void DKELDENJPNM(int errorCode)
		{
			EGNGCKGOLJB LBAGFFMFJLC;
			DHFEKIODDAO FAMFIJKJMEL;
			if (errorCode != -1000001)
			{
				callback?.Invoke(errorCode);
			}
			else if (!_003C_003E4__this.BHFOKKABOEF(splitSource, splitSourceIndex, out LBAGFFMFJLC) || !_003C_003E4__this.FFAIJCDDKGC(LBAGFFMFJLC, target, out FAMFIJKJMEL) || !_003C_003E4__this.LLHDOCMMPBF(FAMFIJKJMEL, callback))
			{
				callback?.Invoke(-10008);
			}
		}
	}

	[CompilerGenerated]
	private sealed class HDCLLMHKMGL
	{
		public FPMEMJGMAJF callback;

		public ICNKKIBOOAG.NMIEEMMOGEP operationSys;

		public FMKAKHAGAKA _003C_003E4__this;

		public int weaponSlotIndex;

		public uint gunId;

		public HIHIFAFGBPG sourceItem;

		internal void IFAFOPLOOGH(int errorCode)
		{
			uint GLMHFKJLMDP;
			if (errorCode != -1000001)
			{
				callback?.Invoke(errorCode);
			}
			else if (operationSys != IFDFPIGHBAG.JGOBFFOHCHL || !_003C_003E4__this.PCLDBKKJPII.JOLPNEKAHIL(weaponSlotIndex, out GLMHFKJLMDP) || GLMHFKJLMDP != gunId || !_003C_003E4__this.PDIDEBFIDGL(weaponSlotIndex, sourceItem) || _003C_003E4__this.CDOOFDINDDM(sourceItem.FJLPDJOIEAI, sourceItem.INBEPFFJIJG, 0u, callback) == 0)
			{
				callback?.Invoke(-10008);
			}
		}

		public HDCLLMHKMGL()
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
	private sealed class KBKCKNPJGEG
	{
		public FMKAKHAGAKA _003C_003E4__this;

		public DHFEKIODDAO request;

		public int weaponSlotIndex;

		public MEIPFEEBMBE slotType;

		public FPMEMJGMAJF callback;

		internal void GGKGKPDOKFH(int errorCode)
		{
			if (errorCode == -1000001)
			{
				_003C_003E4__this.AKAFNACBGAN(request, weaponSlotIndex, slotType);
			}
			callback?.Invoke(errorCode);
		}

		public KBKCKNPJGEG()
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
	private sealed class LBPMGLDAMMI
	{
		public List<IKLFLDNFNEF> flashChanges;

		public FPMEMJGMAJF callback;

		public LBPMGLDAMMI()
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

		internal void IGPCGKFIGCN(int errorCode)
		{
			if (errorCode == -1000001)
			{
				PADACPNNBKC(flashChanges);
			}
			callback?.Invoke(errorCode);
		}
	}

	[CompilerGenerated]
	private sealed class ADNIPAIOCHP
	{
		public FMKAKHAGAKA _003C_003E4__this;

		public uint itemId;

		public FPMEMJGMAJF callback;

		public ADNIPAIOCHP()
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

		internal void PLCCCDGPPDL(int errorCode)
		{
			if (errorCode == -1000001)
			{
				_003C_003E4__this.LOLJKJMAKMM?.OLHMOPNGLOC(_003C_003E4__this.HDIKOLFDLGJ, itemId);
			}
			callback?.Invoke(errorCode);
		}
	}

	[CompilerGenerated]
	private sealed class LJIMOPGFFEM
	{
		public bool applyBulletBagItemChange;

		public FMKAKHAGAKA _003C_003E4__this;

		public List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> requestItems;

		public FPMEMJGMAJF callback;

		public LJIMOPGFFEM()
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

		internal void JODIIAKLPCL(int sendMsg)
		{
			if (sendMsg == -1000001)
			{
				if (applyBulletBagItemChange)
				{
					_003C_003E4__this.CDALEODKFFP(requestItems);
				}
				_003C_003E4__this.AJHONBHHPAN(requestItems);
			}
			callback?.Invoke(sendMsg);
		}
	}

	[CompilerGenerated]
	private sealed class HNPGPJGDLMB
	{
		public bool completed;

		public List<IDFCKGJCCBC> tips;

		public FPMEMJGMAJF callback;

		internal void DCJJNLPIEHB(int errorCode)
		{
			if (!completed)
			{
				completed = true;
				if (errorCode == -1000001)
				{
					PDOCNHDPILG.DDKFNNNCHPN(new KOFFBNHDFKM(tips));
				}
				callback?.Invoke(errorCode);
			}
		}

		public HNPGPJGDLMB()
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

	private int AICLHFHMNDP = -10008;

	private readonly MNIPMAJMEDJ HDIKOLFDLGJ;

	private readonly BOCDOFLIAII PCLDBKKJPII;

	private readonly JJCICNFLNMA LOLJKJMAKMM;

	private readonly ALAOFCJOEMH HFOPLCOEOAL;

	private readonly ADJCDLBBFLM JLPGGDEEOLO;

	private readonly DGAFOAFEAEH PACMBCLHJKP;

	public static float KJAJPNBIDKD => (float)LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG;

	private bool EPIMOIFEGPH(EGNGCKGOLJB MNJMOCFIIIE, AEMMAGNNCEO FJDBBIIGJGH, FPMEMJGMAJF JJKNCOLEFOO)
	{
		if (NECJGFCEDCO(MNJMOCFIIIE, FJDBBIIGJGH, out var CKFJGBKGIFF))
		{
			return JLMHIBELCIG(CKFJGBKGIFF, JJKNCOLEFOO);
		}
		return false;
	}

	private bool EMJNHDAFMML(EGNGCKGOLJB MNJMOCFIIIE, int BCLIPLEFLPB, out List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> CKFJGBKGIFF)
	{
		CKFJGBKGIFF = new List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK>();
		if (!MNJMOCFIIIE.HLBEMDFFEFE.AFFJPPPMDLD || BCLIPLEFLPB <= 0 || MNJMOCFIIIE.HLBEMDFFEFE.INBEPFFJIJG < BCLIPLEFLPB || MNJMOCFIIIE.LIBJANMBNBE == IIMIJKPMDCF.PlayerBag)
		{
			return false;
		}
		if (MNJMOCFIIIE.LIBJANMBNBE != IIMIJKPMDCF.PlayerLockBag && MNJMOCFIIIE.LIBJANMBNBE != IIMIJKPMDCF.InteractBag)
		{
			return false;
		}
		EMDABIOCGGN(MNJMOCFIIIE, AEMMAGNNCEO.MainBag, CKFJGBKGIFF, 0, out var CDKPBIMLLOE);
		int num = (CDKPBIMLLOE.AFFJPPPMDLD ? CDKPBIMLLOE.INBEPFFJIJG : 0);
		if (MNJMOCFIIIE.HLBEMDFFEFE.INBEPFFJIJG - num < BCLIPLEFLPB)
		{
			CKFJGBKGIFF.Clear();
			return false;
		}
		return true;
	}

	private bool KBLAMPINMEL(int BGDOLMNJGOA, HIHIFAFGBPG HCHHAPOMAHK, out EGNGCKGOLJB MNJMOCFIIIE, out MEIPFEEBMBE KMGKMBGJOCK)
	{
		MNJMOCFIIIE = default;
		KMGKMBGJOCK = MEIPFEEBMBE.None;
		if (!PCLDBKKJPII.JOLPNEKAHIL(BGDOLMNJGOA, out var GLMHFKJLMDP))
		{
			return false;
		}
		if (OOJHJOOEOGN.JKICELBNAPJ(HCHHAPOMAHK))
		{
			if (!MDEKNDPCLJK(BGDOLMNJGOA, out var LCEDGKBNKBA))
			{
				return false;
			}
			KMGKMBGJOCK = MEIPFEEBMBE.Ammo;
			MNJMOCFIIIE = new EGNGCKGOLJB(IIMIJKPMDCF.BulletBag, 0, LCEDGKBNKBA, GLMHFKJLMDP, 0uL);
			return true;
		}
		if (!HCHHAPOMAHK.AFFJPPPMDLD || !OOJHJOOEOGN.HNDMAGKNFAL(HCHHAPOMAHK) || !LBIGAINNMMI(HCHHAPOMAHK, out var EMIODLNLOAI) || !HPDLAPLJAAE.ILMOFNHLDAB(HCHHAPOMAHK.KOKKEMABOMA, out var CGIPCBMGCGC) || !HPDLAPLJAAE.FIOGADJHHBI(CGIPCBMGCGC, out KMGKMBGJOCK))
		{
			return false;
		}
		MNJMOCFIIIE = new EGNGCKGOLJB(IIMIJKPMDCF.ModBag, EMIODLNLOAI, HCHHAPOMAHK, GLMHFKJLMDP, 0uL);
		return true;
	}

	private bool LIHLBPMPJEO(HIHIFAFGBPG HCHHAPOMAHK, out EGNGCKGOLJB LBAGFFMFJLC)
	{
		LBAGFFMFJLC = default;
		HIHIFAFGBPG oEDJAIAEONJ = HDIKOLFDLGJ.DFICFNPOFCB(HCHHAPOMAHK.JFDBEBMJNEE);
		if (!DAEFADBDKLO(oEDJAIAEONJ, HCHHAPOMAHK))
		{
			return false;
		}
		LBAGFFMFJLC = new EGNGCKGOLJB(IIMIJKPMDCF.InteractBag, HCHHAPOMAHK.JFDBEBMJNEE, oEDJAIAEONJ, PCLDBKKJPII.HJHMJBEOHGP, 0uL);
		return true;
	}

	private JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA HHEBKMGPCKM(int MFKPKHGPOCK, uint IMMJDDPMPDO)
	{
		return GKPJLDLKKED(IIMIJKPMDCF.PlayerHotbar, MFKPKHGPOCK, (IMMJDDPMPDO == 0) ? HIHIFAFGBPG.KCACOICILOO : new HIHIFAFGBPG(IMMJDDPMPDO, 1, 0L, -1, 0, 0, 0, 0, 0, 0, MDGMOALONOI: false, 0u, 0uL), 0u, 0uL);
	}

	private void AKAFNACBGAN(DHFEKIODDAO FAMFIJKJMEL, int BGDOLMNJGOA, MEIPFEEBMBE KMGKMBGJOCK)
	{
		PNBKFKIEIJI(FAMFIJKJMEL.JIGEFNHJBBE, BGDOLMNJGOA, KMGKMBGJOCK);
		KFEGIDDAADE(FAMFIJKJMEL.KHCFIGIJBHG);
	}

	private static bool GCIKFLHEOIG(EGNGCKGOLJB MNJMOCFIIIE, EGNGCKGOLJB POENJEOCIAO)
	{
		if (MNJMOCFIIIE.LIBJANMBNBE == POENJEOCIAO.LIBJANMBNBE && MNJMOCFIIIE.DMPHBCMIKDG == POENJEOCIAO.DMPHBCMIKDG)
		{
			return MNJMOCFIIIE.BJHIGAPDGBP == POENJEOCIAO.BJHIGAPDGBP;
		}
		return false;
	}

	private void FHGBMIIPFAD(EGNGCKGOLJB MNJMOCFIIIE, EGNGCKGOLJB POENJEOCIAO, out JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA FEJNILNCPEL, out JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA BHPNAHLMIHE)
	{
		HIHIFAFGBPG hIHIFAFGBPG = HADLOGGFKOB(POENJEOCIAO.HLBEMDFFEFE, MNJMOCFIIIE.HLBEMDFFEFE);
		HIHIFAFGBPG oEDJAIAEONJ = DBOJDGFJGJL(MNJMOCFIIIE.HLBEMDFFEFE, POENJEOCIAO.HLBEMDFFEFE, hIHIFAFGBPG);
		FEJNILNCPEL = GKPJLDLKKED(MNJMOCFIIIE.LIBJANMBNBE, MNJMOCFIIIE.DMPHBCMIKDG, oEDJAIAEONJ, MNJMOCFIIIE.BJHIGAPDGBP, MNJMOCFIIIE.ALPBFMIOKNP);
		BHPNAHLMIHE = GKPJLDLKKED(POENJEOCIAO.LIBJANMBNBE, POENJEOCIAO.DMPHBCMIKDG, hIHIFAFGBPG, POENJEOCIAO.BJHIGAPDGBP, POENJEOCIAO.ALPBFMIOKNP);
	}

	public bool KOFMLMCBLBA(int LIPINNENEHL, int PEGGKIICHKG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (LIPINNENEHL < 0 || LIPINNENEHL >= HDIKOLFDLGJ.LCCIKPOOPAF() || PEGGKIICHKG < 0 || PEGGKIICHKG >= HDIKOLFDLGJ.LCCIKPOOPAF())
		{
			return false;
		}
		if (LIPINNENEHL == PEGGKIICHKG)
		{
			JJKNCOLEFOO?.Invoke(-1000001);
			return true;
		}
		HDIKOLFDLGJ.GNFKABCONJI(LIPINNENEHL, out var OEDJAIAEONJ);
		HDIKOLFDLGJ.GNFKABCONJI(PEGGKIICHKG, out var OEDJAIAEONJ2);
		if (!OEDJAIAEONJ.AFFJPPPMDLD)
		{
			return false;
		}
		JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK item = CIFDILNLOBL(HHEBKMGPCKM(LIPINNENEHL, OEDJAIAEONJ2.KOKKEMABOMA), HHEBKMGPCKM(PEGGKIICHKG, OEDJAIAEONJ.KOKKEMABOMA));
		return EHPJKPLJHPM(new List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> { item }, JJKNCOLEFOO);
	}

	private static void MDFEJAAPECN(IKLFLDNFNEF CJEEBPIAIHK)
	{
		if (CJEEBPIAIHK.KKGEHCPMFDC.ENADOCEEBKN != AEMMAGNNCEO.None && CJEEBPIAIHK.KKGEHCPMFDC.DMPHBCMIKDG >= 0)
		{
			BHFJEOOGDDK.LGIMMOIAEJC.KPOBJBNKLJP(CJEEBPIAIHK);
		}
	}

	private static bool MKDOBDHICKJ(HIHIFAFGBPG OEDJAIAEONJ, out int EMIODLNLOAI)
	{
		EMIODLNLOAI = -1;
		if (!OEDJAIAEONJ.AFFJPPPMDLD || OOJHJOOEOGN.HLJCNGGINLH(OEDJAIAEONJ) || OOJHJOOEOGN.HNDMAGKNFAL(OEDJAIAEONJ))
		{
			return false;
		}
		KNAOGKHFFAI dataById = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(OEDJAIAEONJ.KOKKEMABOMA);
		if (dataById == null || dataById.PAPJDGEPNMB == 3 || dataById.PAPJDGEPNMB == 4)
		{
			return false;
		}
		EMIODLNLOAI = (int)(dataById.PAPJDGEPNMB - 1);
		return EMIODLNLOAI >= 0;
	}

	public ushort CDOOFDINDDM(long JNKBNOEMECF, int CCFNJIAIHMB = 1, uint ALOAMFEFOGN = 0u, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (JNKBNOEMECF <= 0 || CCFNJIAIHMB <= 0)
		{
			return 0;
		}
		return CJOJFLCFGBD(IFDFPIGHBAG.LBNEBCGOFEG<PBIJGBLNLHM>()?.FEFCMDCNIAL((ulong)JNKBNOEMECF, CCFNJIAIHMB, ALOAMFEFOGN, JJKNCOLEFOO).KACFPBGMEPG() ?? false);
	}

	private void PNBKFKIEIJI(JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA CJEEBPIAIHK, int BGDOLMNJGOA, MEIPFEEBMBE KMGKMBGJOCK)
	{
		if (CJEEBPIAIHK != null && BGDOLMNJGOA >= 0 && KMGKMBGJOCK != MEIPFEEBMBE.None)
		{
			HDIKOLFDLGJ.LCFAFBCHHEH(BGDOLMNJGOA, KMGKMBGJOCK, PCLDBKKJPII.NGOCFBCBFBJ(CJEEBPIAIHK.BBIPLPPPFFN));
			BHFJEOOGDDK.GAANNDBMILB.KPOBJBNKLJP(IFMPPNOEGIK.Weapon, BGDOLMNJGOA, KMGKMBGJOCK);
		}
	}

	private int PMLBKPFPDEK(uint KOKKEMABOMA)
	{
		for (int i = 0; i < HDIKOLFDLGJ.LCCIKPOOPAF(); i++)
		{
			if (HDIKOLFDLGJ.GNFKABCONJI(i, out var OEDJAIAEONJ) && OEDJAIAEONJ.KOKKEMABOMA == KOKKEMABOMA)
			{
				return i;
			}
		}
		return -1;
	}

	private static bool CJCPMHJMEHK(IFMPPNOEGIK CHKEMPKIOCP)
	{
		if (CHKEMPKIOCP != IFMPPNOEGIK.Backpack)
		{
			return CHKEMPKIOCP == IFMPPNOEGIK.SafeBox;
		}
		return true;
	}

	private void FAFOJBGDMBF(int BGDOLMNJGOA, uint GLMHFKJLMDP, HIHIFAFGBPG HCHHAPOMAHK)
	{
		if (BGDOLMNJGOA >= 0 && GLMHFKJLMDP != 0 && HCHHAPOMAHK.KOKKEMABOMA != 0)
		{
			HIHIFAFGBPG oEDJAIAEONJ = new HIHIFAFGBPG(HCHHAPOMAHK.KOKKEMABOMA, 0, 0L, -1, 0, 0, 0, 0, 0, 0, MDGMOALONOI: false, 0u, 0uL);
			HDIKOLFDLGJ.LCFAFBCHHEH(BGDOLMNJGOA, MEIPFEEBMBE.Ammo, oEDJAIAEONJ);
			PCLDBKKJPII.LGMPHIBHFJC(GLMHFKJLMDP, HCHHAPOMAHK.KOKKEMABOMA, 0u);
			BHFJEOOGDDK.GAANNDBMILB.KPOBJBNKLJP(IFMPPNOEGIK.Weapon, BGDOLMNJGOA, MEIPFEEBMBE.Ammo);
			DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.FNNLNJIPNOP?.FGLDMPLMKOK.KPOBJBNKLJP(BGDOLMNJGOA);
		}
	}

	private static int KJGNOAMFAMA(HIHIFAFGBPG OEDJAIAEONJ)
	{
		return Math.Max(0, GOMLGFAOPLL(OEDJAIAEONJ) - OEDJAIAEONJ.INBEPFFJIJG);
	}

	public bool LKIMMLJOJGD(List<int> NENKCIEMJFA, List<int> AGLKNKPCJLH, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (NENKCIEMJFA == null || AGLKNKPCJLH == null || NENKCIEMJFA.Count == 0 || NENKCIEMJFA.Count != AGLKNKPCJLH.Count)
		{
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> hashSet2 = new HashSet<int>();
		List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> list = new List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK>(NENKCIEMJFA.Count);
		for (int i = 0; i < NENKCIEMJFA.Count; i++)
		{
			int num = NENKCIEMJFA.get_Item(i);
			int num2 = AGLKNKPCJLH.get_Item(i);
			if (num < 0 || num2 < 0 || !hashSet.Add(num) || !hashSet2.Add(num2) || !CBCFBOANBBP(num, out var LBAGFFMFJLC) || !ECOFOGJBBEN(IFMPPNOEGIK.Backpack, LBAGFFMFJLC.HLBEMDFFEFE, num2, out var LBAGFFMFJLC2) || LBAGFFMFJLC2.HLBEMDFFEFE.AFFJPPPMDLD)
			{
				return false;
			}
			IHGIMAJPBGG(LBAGFFMFJLC, LBAGFFMFJLC2, out var FEJNILNCPEL, out var BHPNAHLMIHE);
			list.Add(CIFDILNLOBL(FEJNILNCPEL, BHPNAHLMIHE));
		}
		return JLMHIBELCIG(list, JJKNCOLEFOO, JEGIOGOIBPP: false);
	}

	public bool CLFAGIFFILF(int BGDOLMNJGOA, HIHIFAFGBPG HCHHAPOMAHK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HDCLLMHKMGL CS_0024_003C_003E8__locals26 = new HDCLLMHKMGL();
		CS_0024_003C_003E8__locals26.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals26._003C_003E4__this = this;
		CS_0024_003C_003E8__locals26.weaponSlotIndex = BGDOLMNJGOA;
		CS_0024_003C_003E8__locals26.sourceItem = HCHHAPOMAHK;
		if (!PDIDEBFIDGL(CS_0024_003C_003E8__locals26.weaponSlotIndex, CS_0024_003C_003E8__locals26.sourceItem) || !PCLDBKKJPII.JOLPNEKAHIL(CS_0024_003C_003E8__locals26.weaponSlotIndex, out CS_0024_003C_003E8__locals26.gunId) || !DHPJCMIMIPA(CS_0024_003C_003E8__locals26.weaponSlotIndex, HIHIFAFGBPG.KCACOICILOO, -1, out var LGOIBFJOLFH))
		{
			return false;
		}
		if (LGOIBFJOLFH.Count == 0)
		{
			return CDOOFDINDDM(CS_0024_003C_003E8__locals26.sourceItem.FJLPDJOIEAI, CS_0024_003C_003E8__locals26.sourceItem.INBEPFFJIJG, 0u, CS_0024_003C_003E8__locals26.callback) != 0;
		}
		CS_0024_003C_003E8__locals26.operationSys = IFDFPIGHBAG.JGOBFFOHCHL;
		return JLMHIBELCIG(LGOIBFJOLFH, (int errorCode) =>
		{
			uint GLMHFKJLMDP;
			if (errorCode != -1000001)
			{
				CS_0024_003C_003E8__locals26.callback?.Invoke(errorCode);
			}
			else if (CS_0024_003C_003E8__locals26.operationSys != IFDFPIGHBAG.JGOBFFOHCHL || !CS_0024_003C_003E8__locals26._003C_003E4__this.PCLDBKKJPII.JOLPNEKAHIL(CS_0024_003C_003E8__locals26.weaponSlotIndex, out GLMHFKJLMDP) || GLMHFKJLMDP != CS_0024_003C_003E8__locals26.gunId || !CS_0024_003C_003E8__locals26._003C_003E4__this.PDIDEBFIDGL(CS_0024_003C_003E8__locals26.weaponSlotIndex, CS_0024_003C_003E8__locals26.sourceItem) || CS_0024_003C_003E8__locals26._003C_003E4__this.CDOOFDINDDM(CS_0024_003C_003E8__locals26.sourceItem.FJLPDJOIEAI, CS_0024_003C_003E8__locals26.sourceItem.INBEPFFJIJG, 0u, CS_0024_003C_003E8__locals26.callback) == 0)
			{
				CS_0024_003C_003E8__locals26.callback?.Invoke(-10008);
			}
		}, JEGIOGOIBPP: false);
	}

	private bool EHPJKPLJHPM(List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> LGOIBFJOLFH, FPMEMJGMAJF JJKNCOLEFOO)
	{
		MCJMNONLCKF CS_0024_003C_003E8__locals17 = new MCJMNONLCKF();
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		CS_0024_003C_003E8__locals17.exchanges = LGOIBFJOLFH;
		CS_0024_003C_003E8__locals17.callback = JJKNCOLEFOO;
		return JLMHIBELCIG(CS_0024_003C_003E8__locals17.exchanges, (int ret) =>
		{
			if (ret == -1000001)
			{
				for (int i = 0; i < CS_0024_003C_003E8__locals17.exchanges.Count; i++)
				{
					CS_0024_003C_003E8__locals17._003C_003E4__this.KIJLKNELPOF(CS_0024_003C_003E8__locals17.exchanges.get_Item(i).JIGEFNHJBBE);
					CS_0024_003C_003E8__locals17._003C_003E4__this.KIJLKNELPOF(CS_0024_003C_003E8__locals17.exchanges.get_Item(i).KHCFIGIJBHG);
				}
				List<int> list = new List<int>();
				for (int j = 0; j < CS_0024_003C_003E8__locals17._003C_003E4__this.HDIKOLFDLGJ.LCCIKPOOPAF(); j++)
				{
					list.Add(j);
				}
				CS_0024_003C_003E8__locals17._003C_003E4__this.JLPGGDEEOLO.EHGJGCALHOI(new ABHHGIOGEDA(HKEOPOAOJCC.Server, DIFLEPJDLGM.LocalMutation, null, list, GOLFFOFAPNI: false, FHAHABNOBFJ: false, JNPCNHGCBOL: false, DDAMGKKKNAA: false, CS_0024_003C_003E8__locals17._003C_003E4__this.PACMBCLHJKP.HBDANBCIAJM(CS_0024_003C_003E8__locals17._003C_003E4__this.PCLDBKKJPII.HJHMJBEOHGP)));
				CS_0024_003C_003E8__locals17._003C_003E4__this.LOLJKJMAKMM?.LPJAFAACCED(CS_0024_003C_003E8__locals17._003C_003E4__this.HDIKOLFDLGJ);
				CS_0024_003C_003E8__locals17._003C_003E4__this.LOLJKJMAKMM?.EBLFAAPMEPG();
			}
			CS_0024_003C_003E8__locals17.callback?.Invoke(ret);
		}, JEGIOGOIBPP: false);
	}

	private bool EJABOIIGINE(EGNGCKGOLJB MNJMOCFIIIE, out List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> CKFJGBKGIFF)
	{
		CKFJGBKGIFF = new List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK>();
		AICLHFHMNDP = -10008;
		if (!OOJHJOOEOGN.JKICELBNAPJ(MNJMOCFIIIE.HLBEMDFFEFE))
		{
			return false;
		}
		IFKGKJIPCAB iFKGKJIPCAB = HDIKOLFDLGJ.NIPCPBBNHPI();
		if (iFKGKJIPCAB == null)
		{
			return false;
		}
		HIHIFAFGBPG CDKPBIMLLOE = MNJMOCFIIIE.HLBEMDFFEFE;
		bool flag = false;
		for (int i = 0; i < iFKGKJIPCAB.FJHJBJLCIOC.Count; i++)
		{
			if (!CDKPBIMLLOE.AFFJPPPMDLD)
			{
				break;
			}
			HIHIFAFGBPG hIHIFAFGBPG = HDIKOLFDLGJ.GLPFNMAOAEG(i);
			if (!hIHIFAFGBPG.AFFJPPPMDLD || !KOKBDCEHJKG.FPHKFMGEJNO(hIHIFAFGBPG.KOKKEMABOMA, MNJMOCFIIIE.HLBEMDFFEFE.KOKKEMABOMA) || !POGBEPLAJKF(new EKOFJMJNECE
			{
				ENADOCEEBKN = AEMMAGNNCEO.Weapon,
				DMPHBCMIKDG = i,
				BCMMAKBMAKL = MEIPFEEBMBE.Ammo
			}, out var LBAGFFMFJLC) || !PAHNHOCCLII(i, out var KDLOMEJEMLE))
			{
				continue;
			}
			LBAGFFMFJLC = AJNKGKMIMJE(LBAGFFMFJLC, i);
			HIHIFAFGBPG hIHIFAFGBPG2 = LBAGFFMFJLC.HLBEMDFFEFE;
			if (!MDHNEMBFMAB(hIHIFAFGBPG2) || hIHIFAFGBPG2.KOKKEMABOMA == MNJMOCFIIIE.HLBEMDFFEFE.KOKKEMABOMA)
			{
				int num = ((hIHIFAFGBPG2.KOKKEMABOMA == MNJMOCFIIIE.HLBEMDFFEFE.KOKKEMABOMA) ? Math.Max(0, hIHIFAFGBPG2.INBEPFFJIJG) : 0);
				int num2 = Math.Min(CDKPBIMLLOE.INBEPFFJIJG, KDLOMEJEMLE - num);
				if (num2 > 0)
				{
					HIHIFAFGBPG oEDJAIAEONJ = JGECAEDCJKP(CDKPBIMLLOE, hIHIFAFGBPG2, num + num2, num2);
					HIHIFAFGBPG hIHIFAFGBPG3 = FBNPEKGLNCJ(CDKPBIMLLOE, CDKPBIMLLOE.INBEPFFJIJG - num2);
					CKFJGBKGIFF.Add(CIFDILNLOBL(GKPJLDLKKED(MNJMOCFIIIE.LIBJANMBNBE, MNJMOCFIIIE.DMPHBCMIKDG, hIHIFAFGBPG3, MNJMOCFIIIE.BJHIGAPDGBP, 0uL), GKPJLDLKKED(LBAGFFMFJLC.LIBJANMBNBE, LBAGFFMFJLC.DMPHBCMIKDG, oEDJAIAEONJ, LBAGFFMFJLC.BJHIGAPDGBP, 0uL)));
					CDKPBIMLLOE = hIHIFAFGBPG3;
					flag = true;
				}
			}
		}
		if (flag && GGOIDONHBCD(MNJMOCFIIIE.LIBJANMBNBE))
		{
			return CKFJGBKGIFF.Count > 0;
		}
		if (!CDKPBIMLLOE.AFFJPPPMDLD)
		{
			return CKFJGBKGIFF.Count > 0;
		}
		if (CDKPBIMLLOE.AFFJPPPMDLD)
		{
			EGNGCKGOLJB mNJMOCFIIIE = new EGNGCKGOLJB(MNJMOCFIIIE.LIBJANMBNBE, MNJMOCFIIIE.DMPHBCMIKDG, CDKPBIMLLOE, MNJMOCFIIIE.BJHIGAPDGBP, 0uL);
			if (!NAKLBJLMHBL(MNJMOCFIIIE.LIBJANMBNBE, out var FJDBBIIGJGH) || !CBHOOKFFKBE(mNJMOCFIIIE, FJDBBIIGJGH, CDKPBIMLLOE.INBEPFFJIJG))
			{
				AICLHFHMNDP = -12502;
				return false;
			}
			if (!EMDABIOCGGN(mNJMOCFIIIE, FJDBBIIGJGH, CKFJGBKGIFF, out CDKPBIMLLOE))
			{
				return false;
			}
		}
		int num3;
		if (CKFJGBKGIFF.Count > 0)
		{
			num3 = ((!CDKPBIMLLOE.AFFJPPPMDLD) ? 1 : 0);
			if (num3 != 0)
			{
				goto IL_0290;
			}
		}
		else
		{
			num3 = 0;
		}
		if (CDKPBIMLLOE.AFFJPPPMDLD)
		{
			AICLHFHMNDP = -12502;
		}
		goto IL_0290;
		IL_0290:
		return (byte)num3 != 0;
	}

	private int PAAPHOCKBMH(HIHIFAFGBPG HCHHAPOMAHK)
	{
		List<HIHIFAFGBPG> list = HDIKOLFDLGJ.JBDADLICLPB();
		for (int i = 0; i < list.Count; i++)
		{
			HIHIFAFGBPG oICOHDOLLEI = list.get_Item(i);
			if (!oICOHDOLLEI.AFFJPPPMDLD || oICOHDOLLEI.DCNCKLOKFJM == JCGNEDCDKPI.Empty || CHCELDEANJO(oICOHDOLLEI, HCHHAPOMAHK))
			{
				return i;
			}
		}
		return -1;
	}

	private static bool GGOIDONHBCD(IIMIJKPMDCF OFDAEJFMPBG)
	{
		if (OFDAEJFMPBG != IIMIJKPMDCF.PlayerBag)
		{
			return OFDAEJFMPBG == IIMIJKPMDCF.PlayerLockBag;
		}
		return true;
	}

	private bool NPCFILDDAOD(HIHIFAFGBPG HCHHAPOMAHK, out EGNGCKGOLJB LBAGFFMFJLC)
	{
		LBAGFFMFJLC = default;
		IFKGKJIPCAB iFKGKJIPCAB = HDIKOLFDLGJ.NIPCPBBNHPI();
		if (iFKGKJIPCAB == null || !HCHHAPOMAHK.AFFJPPPMDLD)
		{
			return false;
		}
		for (int i = 0; i < iFKGKJIPCAB.EDCLJKGNOLE.Count; i++)
		{
			AIKPJLGPDMI aIKPJLGPDMI = iFKGKJIPCAB.EDCLJKGNOLE.get_Item(i);
			if (CHCELDEANJO(aIKPJLGPDMI.HLBEMDFFEFE, HCHHAPOMAHK))
			{
				return GCMENNJGKGC(IFMPPNOEGIK.Backpack, i, 0, aIKPJLGPDMI.HLBEMDFFEFE, out LBAGFFMFJLC);
			}
		}
		for (int j = 0; j < iFKGKJIPCAB.EDCLJKGNOLE.Count; j++)
		{
			if (!iFKGKJIPCAB.EDCLJKGNOLE.get_Item(j).HLBEMDFFEFE.AFFJPPPMDLD)
			{
				return GCMENNJGKGC(IFMPPNOEGIK.Backpack, j, 0, HIHIFAFGBPG.KCACOICILOO, out LBAGFFMFJLC);
			}
		}
		return false;
	}

	private List<IDFCKGJCCBC> IPLGBJKCBNJ(JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA CJEEBPIAIHK, Dictionary<(IIMIJKPMDCF, uint, uint), JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA> FBEPNMGECPC)
	{
		if (!PCLDBKKJPII.COHFGAHBFPN(CJEEBPIAIHK.BJHIGAPDGBP, out var MFKPKHGPOCK) || !HDIKOLFDLGJ.KKHGBCFMDOI(MFKPKHGPOCK, out var MJCKAFAFJCH) || MJCKAFAFJCH.OMPKIALFHKL != CJEEBPIAIHK.BJHIGAPDGBP || MJCKAFAFJCH.PPPBHNNFAHA != (long)CJEEBPIAIHK.ALPBFMIOKNP)
		{
			return null;
		}
		NECLILPFLMN[] array = new NECLILPFLMN[MJCKAFAFJCH.CGEIPFNNNGC.Count];
		for (int i = 0; i < array.Length; i++)
		{
			NECLILPFLMN nECLILPFLMN = MJCKAFAFJCH.CGEIPFNNNGC.get_Item(i);
			HIHIFAFGBPG oEDJAIAEONJ = (FBEPNMGECPC.TryGetValue((CJEEBPIAIHK.NLCEOGLCJCH, CJEEBPIAIHK.BJHIGAPDGBP, (uint)nECLILPFLMN.MHKODMDMAPH), out var value) ? PCLDBKKJPII.NGOCFBCBFBJ(value.BBIPLPPPFFN) : nECLILPFLMN.HLBEMDFFEFE);
			array[i] = new NECLILPFLMN(nECLILPFLMN.MHKODMDMAPH, oEDJAIAEONJ);
		}
		FGIOKKHPEEG jDOIPGEIBFH = new FGIOKKHPEEG(MJCKAFAFJCH.OMPKIALFHKL, MFKPKHGPOCK, MJCKAFAFJCH.PPPBHNNFAHA, array);
		return BMAGIIGKHFA.IPLGBJKCBNJ(MJCKAFAFJCH, jDOIPGEIBFH);
	}

	private void NDIBBMFJILO(JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA CJEEBPIAIHK)
	{
		if (CJEEBPIAIHK != null && CJEEBPIAIHK.NLCEOGLCJCH == IIMIJKPMDCF.ModBag && PCLDBKKJPII.JOLPNEKAHIL((int)CJEEBPIAIHK.DMPHBCMIKDG, out var GLMHFKJLMDP))
		{
			CJEEBPIAIHK.BJHIGAPDGBP = GLMHFKJLMDP;
		}
	}

	private bool OBCPBCBFENK(AEMMAGNNCEO FJDBBIIGJGH, out List<EGNGCKGOLJB> LJPBMCOIJFI)
	{
		LJPBMCOIJFI = new List<EGNGCKGOLJB>();
		switch (FJDBBIIGJGH)
		{
		case AEMMAGNNCEO.MainBag:
		{
			IFKGKJIPCAB iFKGKJIPCAB = HDIKOLFDLGJ.NIPCPBBNHPI();
			if (iFKGKJIPCAB == null)
			{
				return false;
			}
			for (int j = 0; j < iFKGKJIPCAB.EDCLJKGNOLE.Count; j++)
			{
				if (GCMENNJGKGC(IFMPPNOEGIK.Backpack, j, 0, iFKGKJIPCAB.EDCLJKGNOLE.get_Item(j).HLBEMDFFEFE, out var LBAGFFMFJLC))
				{
					LJPBMCOIJFI.Add(LBAGFFMFJLC);
				}
			}
			return LJPBMCOIJFI.Count > 0;
		}
		case AEMMAGNNCEO.TempBag:
		{
			List<HIHIFAFGBPG> list = HDIKOLFDLGJ.JBDADLICLPB();
			if (list == null)
			{
				return false;
			}
			for (int i = 0; i < list.Count; i++)
			{
				HIHIFAFGBPG oEDJAIAEONJ = list.get_Item(i);
				if (!oEDJAIAEONJ.AFFJPPPMDLD || oEDJAIAEONJ.DCNCKLOKFJM == JCGNEDCDKPI.Empty)
				{
					oEDJAIAEONJ = HIHIFAFGBPG.KCACOICILOO;
				}
				LJPBMCOIJFI.Add(new EGNGCKGOLJB(IIMIJKPMDCF.InteractBag, i, oEDJAIAEONJ, PCLDBKKJPII.HJHMJBEOHGP, 0uL));
			}
			return LJPBMCOIJFI.Count > 0;
		}
		default:
			return false;
		}
	}

	private bool PNBILGKMIFM(HIHIFAFGBPG HCHHAPOMAHK, EKOFJMJNECE IEELGIJIDAL, out EGNGCKGOLJB LBAGFFMFJLC)
	{
		if (IEELGIJIDAL.ENADOCEEBKN != AEMMAGNNCEO.WeaponPlugin)
		{
			return HKAOOHHNHMI(HCHHAPOMAHK, IEELGIJIDAL, out LBAGFFMFJLC);
		}
		return HJEKPEIKLON(IEELGIJIDAL.DMPHBCMIKDG, IEELGIJIDAL.MKFFCONPOEJ, out LBAGFFMFJLC);
	}

	private bool HAMDAKAGMNE(int MFKPKHGPOCK, out EGNGCKGOLJB LBAGFFMFJLC)
	{
		LBAGFFMFJLC = default;
		if (!HDIKOLFDLGJ.OHCCKNEHHPO(MFKPKHGPOCK, out var OEDJAIAEONJ))
		{
			return false;
		}
		return GCMENNJGKGC(IFMPPNOEGIK.Equipment, MFKPKHGPOCK, 0, OEDJAIAEONJ, out LBAGFFMFJLC);
	}

	private void BOPMJAMKAFC(EGNGCKGOLJB MNJMOCFIIIE, EGNGCKGOLJB POENJEOCIAO, int MNKENMOJKFI, bool OIHILOGMFIN, List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> CKFJGBKGIFF, int BNPOJOKKLBM, ref HIHIFAFGBPG CDKPBIMLLOE)
	{
		if (MNKENMOJKFI > 0 && CDKPBIMLLOE.AFFJPPPMDLD)
		{
			HIHIFAFGBPG hIHIFAFGBPG = FBNPEKGLNCJ(CDKPBIMLLOE, CDKPBIMLLOE.INBEPFFJIJG - MNKENMOJKFI);
			int cCFNJIAIHMB = BNPOJOKKLBM + (hIHIFAFGBPG.AFFJPPPMDLD ? hIHIFAFGBPG.INBEPFFJIJG : 0);
			HIHIFAFGBPG oEDJAIAEONJ = FBNPEKGLNCJ(MNJMOCFIIIE.HLBEMDFFEFE, cCFNJIAIHMB);
			HIHIFAFGBPG oEDJAIAEONJ2 = (OIHILOGMFIN ? FBNPEKGLNCJ(CDKPBIMLLOE, MNKENMOJKFI) : FBNPEKGLNCJ(POENJEOCIAO.HLBEMDFFEFE, POENJEOCIAO.HLBEMDFFEFE.INBEPFFJIJG + MNKENMOJKFI));
			if (OIHILOGMFIN && oEDJAIAEONJ.AFFJPPPMDLD)
			{
				oEDJAIAEONJ2.FJLPDJOIEAI = 0L;
			}
			CKFJGBKGIFF.Add(CIFDILNLOBL(GKPJLDLKKED(MNJMOCFIIIE.LIBJANMBNBE, MNJMOCFIIIE.DMPHBCMIKDG, oEDJAIAEONJ, MNJMOCFIIIE.BJHIGAPDGBP, 0uL), GKPJLDLKKED(POENJEOCIAO.LIBJANMBNBE, POENJEOCIAO.DMPHBCMIKDG, oEDJAIAEONJ2, POENJEOCIAO.BJHIGAPDGBP, 0uL)));
			CDKPBIMLLOE = hIHIFAFGBPG;
		}
	}

	private void CDALEODKFFP(List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> CKFJGBKGIFF)
	{
		foreach (JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK item in CKFJGBKGIFF)
		{
			if (item?.JIGEFNHJBBE != null && item.KHCFIGIJBHG?.BBIPLPPPFFN != null)
			{
				AEMMAGNNCEO aEMMAGNNCEO = ((item.JIGEFNHJBBE.NLCEOGLCJCH == IIMIJKPMDCF.PlayerBag) ? AEMMAGNNCEO.MainBag : AEMMAGNNCEO.TempBag);
				uint aFGIIBLMMGI = item.KHCFIGIJBHG.BBIPLPPPFFN.LPPNHNIELOA;
				uint num = item.JIGEFNHJBBE.DMPHBCMIKDG;
				if (JCFBEKBMEJI.AFHDFIAFOOI.KLEJLFBDNLN(aEMMAGNNCEO, (int)num, out var _, out var OEDJAIAEONJ))
				{
					DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.FNNLNJIPNOP.PHMJEBJLJOF(aEMMAGNNCEO, (int)num, aFGIIBLMMGI, (uint)OEDJAIAEONJ.INBEPFFJIJG);
					break;
				}
			}
		}
	}

	private static HIHIFAFGBPG FBNPEKGLNCJ(HIHIFAFGBPG OEDJAIAEONJ, int CCFNJIAIHMB)
	{
		if (!OEDJAIAEONJ.AFFJPPPMDLD || CCFNJIAIHMB <= 0)
		{
			return HIHIFAFGBPG.KCACOICILOO;
		}
		HIHIFAFGBPG result = OEDJAIAEONJ;
		result.INBEPFFJIJG = CCFNJIAIHMB;
		return result;
	}

	private int KFKOMFFPJPH(IFMPPNOEGIK CHKEMPKIOCP, HIHIFAFGBPG HCHHAPOMAHK)
	{
		List<AIKPJLGPDMI> list = ((CHKEMPKIOCP == IFMPPNOEGIK.SafeBox) ? HDIKOLFDLGJ.NIPCPBBNHPI().OGMLKCMLGDM : HDIKOLFDLGJ.NIPCPBBNHPI().EDCLJKGNOLE);
		for (int i = 0; i < list.Count; i++)
		{
			HIHIFAFGBPG hLBEMDFFEFE = list.get_Item(i).HLBEMDFFEFE;
			if (!hLBEMDFFEFE.AFFJPPPMDLD || CHCELDEANJO(hLBEMDFFEFE, HCHHAPOMAHK))
			{
				return i;
			}
		}
		return -1;
	}

	private bool ECOFOGJBBEN(IFMPPNOEGIK CHKEMPKIOCP, HIHIFAFGBPG HCHHAPOMAHK, int MFKPKHGPOCK, out EGNGCKGOLJB LBAGFFMFJLC)
	{
		LBAGFFMFJLC = default;
		int num = ((MFKPKHGPOCK >= 0) ? MFKPKHGPOCK : KFKOMFFPJPH(CHKEMPKIOCP, HCHHAPOMAHK));
		if (num < 0)
		{
			return false;
		}
		HIHIFAFGBPG oEDJAIAEONJ = ((CHKEMPKIOCP == IFMPPNOEGIK.SafeBox) ? HDIKOLFDLGJ.MMJDABKIFDE(num) : HDIKOLFDLGJ.KEEPONPOBJE(num));
		return GCMENNJGKGC(CHKEMPKIOCP, num, 0, oEDJAIAEONJ, out LBAGFFMFJLC);
	}

	private static int GOMLGFAOPLL(HIHIFAFGBPG OEDJAIAEONJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA8*/;
	}

	public bool DBKMJKFOEOA(AEMMAGNNCEO DLMFHEBBMOH, int ICEOAJDPPOH, HIHIFAFGBPG JLMKEKKGPFB, EKOFJMJNECE PCADKPKDEHK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!BHFOKKABOEF(DLMFHEBBMOH, ICEOAJDPPOH, out var LBAGFFMFJLC) || !LBAGFFMFJLC.HLBEMDFFEFE.AFFJPPPMDLD || !OOJHJOOEOGN.NEOOFCJACGA(LBAGFFMFJLC.HLBEMDFFEFE))
		{
			return false;
		}
		if (JLMKEKKGPFB.AFFJPPPMDLD && LBAGFFMFJLC.HLBEMDFFEFE.KOKKEMABOMA != JLMKEKKGPFB.KOKKEMABOMA)
		{
			return false;
		}
		if (!HKAOOHHNHMI(LBAGFFMFJLC.HLBEMDFFEFE, PCADKPKDEHK, out var LBAGFFMFJLC2) || !LBAGFFMFJLC2.HLBEMDFFEFE.AFFJPPPMDLD || !AKDFOIBPNNM.DEOOPCIMHII(LBAGFFMFJLC2.HLBEMDFFEFE, LBAGFFMFJLC.HLBEMDFFEFE))
		{
			return false;
		}
		JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA fEJNILNCPEL = GKPJLDLKKED(LBAGFFMFJLC.LIBJANMBNBE, LBAGFFMFJLC.DMPHBCMIKDG, HIHIFAFGBPG.KCACOICILOO, LBAGFFMFJLC.BJHIGAPDGBP, 0uL);
		JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA bHPNAHLMIHE = LMJOGGIOBJB(LBAGFFMFJLC2, LBAGFFMFJLC.HLBEMDFFEFE.KOKKEMABOMA);
		return LLHDOCMMPBF(new DHFEKIODDAO(fEJNILNCPEL, bHPNAHLMIHE, LBAGFFMFJLC.HLBEMDFFEFE), JJKNCOLEFOO);
	}

	private static HIHIFAFGBPG DBOJDGFJGJL(HIHIFAFGBPG HCHHAPOMAHK, HIHIFAFGBPG OICOHDOLLEI, HIHIFAFGBPG EOLDCHELNHF)
	{
		int num = EOLDCHELNHF.INBEPFFJIJG - OICOHDOLLEI.INBEPFFJIJG;
		int num2 = HCHHAPOMAHK.INBEPFFJIJG - num;
		if (num2 <= 0)
		{
			return HIHIFAFGBPG.KCACOICILOO;
		}
		return FBNPEKGLNCJ(HCHHAPOMAHK, num2);
	}

	private bool EEKFFHOCFPA(int FBGBLGMJDKI, out EGNGCKGOLJB LBAGFFMFJLC)
	{
		LBAGFFMFJLC = default;
		if (!HDIKOLFDLGJ.GNFKABCONJI(FBGBLGMJDKI, out var OEDJAIAEONJ) || !OEDJAIAEONJ.AFFJPPPMDLD)
		{
			return false;
		}
		LBAGFFMFJLC = new EGNGCKGOLJB(IIMIJKPMDCF.PlayerHotbar, FBGBLGMJDKI, OEDJAIAEONJ, 0u, 0uL);
		return true;
	}

	public bool ONJPNDPMKAN(int JHEDMNCMIJJ, HIHIFAFGBPG FMCFJLENJCD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!HDIKOLFDLGJ.PBIGBOGKJDO(JHEDMNCMIJJ, FMCFJLENJCD) || !CMPHMKFCEFG(FMCFJLENJCD, out var LBAGFFMFJLC))
		{
			return false;
		}
		EKOFJMJNECE iEELGIJIDAL = new EKOFJMJNECE
		{
			ENADOCEEBKN = AEMMAGNNCEO.QuickBar,
			DMPHBCMIKDG = JHEDMNCMIJJ
		};
		if (!DLGHBPDDAAC(LBAGFFMFJLC, iEELGIJIDAL, out var FAMFIJKJMEL))
		{
			return false;
		}
		return EHPJKPLJHPM(new List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> { CIFDILNLOBL(FAMFIJKJMEL.JIGEFNHJBBE, FAMFIJKJMEL.KHCFIGIJBHG) }, JJKNCOLEFOO);
	}

	private static int GNBMDJIHJNJ(HIHIFAFGBPG HCHHAPOMAHK, HIHIFAFGBPG OICOHDOLLEI, int KDLOMEJEMLE)
	{
		if (!HCHHAPOMAHK.AFFJPPPMDLD || KDLOMEJEMLE <= 0)
		{
			return 0;
		}
		int num = ((OICOHDOLLEI.KOKKEMABOMA == HCHHAPOMAHK.KOKKEMABOMA) ? Math.Max(0, OICOHDOLLEI.INBEPFFJIJG) : 0);
		return Math.Min(HCHHAPOMAHK.INBEPFFJIJG, Math.Max(0, KDLOMEJEMLE - num));
	}

	private bool BIEMHJJFDIO(MBIMBJGPBPH GCBOGPLLFPH, AEMMAGNNCEO IMJEPJKHLDA, LCBANOFJPJE LAHJKGHKMDI, EGNGCKGOLJB MNJMOCFIIIE, EKOFJMJNECE IEELGIJIDAL, EGNGCKGOLJB POENJEOCIAO)
	{
		if (IEELGIJIDAL.ENADOCEEBKN == AEMMAGNNCEO.WeaponPlugin && POENJEOCIAO.HLBEMDFFEFE.AFFJPPPMDLD && (!NBKCDFIJKDF(IEELGIJIDAL.DMPHBCMIKDG, out var INJCHNFONDA) || !BNGIIKOMADA.IGKJGOLKMEF(INJCHNFONDA, POENJEOCIAO.HLBEMDFFEFE.KOKKEMABOMA, out var LPKBAELNKLH) || LPKBAELNKLH.MHKODMDMAPH != IEELGIJIDAL.MKFFCONPOEJ))
		{
			return false;
		}
		return GCBOGPLLFPH switch
		{
			MBIMBJGPBPH.InstallWeaponPlugin => !POENJEOCIAO.HLBEMDFFEFE.AFFJPPPMDLD, 
			MBIMBJGPBPH.ReplaceWeaponPlugin => POENJEOCIAO.HLBEMDFFEFE.AFFJPPPMDLD, 
			MBIMBJGPBPH.UnloadWeaponPlugin => !POENJEOCIAO.HLBEMDFFEFE.AFFJPPPMDLD, 
			MBIMBJGPBPH.TransferWeaponPlugin => true, 
			_ => false, 
		};
	}

	private bool BPEIBDEHOAD(HIHIFAFGBPG HCHHAPOMAHK, IFMPPNOEGIK CHKEMPKIOCP, out EGNGCKGOLJB LBAGFFMFJLC)
	{
		LBAGFFMFJLC = default;
		IFKGKJIPCAB iFKGKJIPCAB = HDIKOLFDLGJ.NIPCPBBNHPI();
		if (iFKGKJIPCAB == null || !CJCPMHJMEHK(CHKEMPKIOCP))
		{
			return false;
		}
		List<AIKPJLGPDMI> list = ((CHKEMPKIOCP == IFMPPNOEGIK.SafeBox) ? iFKGKJIPCAB.OGMLKCMLGDM : iFKGKJIPCAB.EDCLJKGNOLE);
		for (int i = 0; i < list.Count; i++)
		{
			HIHIFAFGBPG hLBEMDFFEFE = list.get_Item(i).HLBEMDFFEFE;
			if (JOEFJCHHMFL(hLBEMDFFEFE, HCHHAPOMAHK) && GCMENNJGKGC(CHKEMPKIOCP, i, 0, hLBEMDFFEFE, out LBAGFFMFJLC))
			{
				return true;
			}
		}
		return false;
	}

	private bool OCKJHDHGGKO(int BGDOLMNJGOA, HIHIFAFGBPG HCHHAPOMAHK, EKOFJMJNECE IEELGIJIDAL, out DHFEKIODDAO FAMFIJKJMEL, out MEIPFEEBMBE KMGKMBGJOCK)
	{
		FAMFIJKJMEL = default;
		if (!KBLAMPINMEL(BGDOLMNJGOA, HCHHAPOMAHK, out var MNJMOCFIIIE, out KMGKMBGJOCK))
		{
			return false;
		}
		return OCKJHDHGGKO(MNJMOCFIIIE, IEELGIJIDAL, out FAMFIJKJMEL);
	}

	private FPMEMJGMAJF EKFIHLNAJAF(DHFEKIODDAO FAMFIJKJMEL, int BGDOLMNJGOA, MEIPFEEBMBE KMGKMBGJOCK, FPMEMJGMAJF JJKNCOLEFOO)
	{
		KBKCKNPJGEG kBKCKNPJGEG = new KBKCKNPJGEG();
		kBKCKNPJGEG._003C_003E4__this = this;
		kBKCKNPJGEG.request = FAMFIJKJMEL;
		kBKCKNPJGEG.weaponSlotIndex = BGDOLMNJGOA;
		kBKCKNPJGEG.slotType = KMGKMBGJOCK;
		kBKCKNPJGEG.callback = JJKNCOLEFOO;
		return (int errorCode) =>
		{
			if (errorCode == -1000001)
			{
				kBKCKNPJGEG._003C_003E4__this.AKAFNACBGAN(kBKCKNPJGEG.request, kBKCKNPJGEG.weaponSlotIndex, kBKCKNPJGEG.slotType);
			}
			kBKCKNPJGEG.callback?.Invoke(errorCode);
		};
	}

	private bool MHHGIBFMNGK(AEMMAGNNCEO IMJEPJKHLDA, int FPMDDOFEMNJ, out EGNGCKGOLJB LBAGFFMFJLC)
	{
		LBAGFFMFJLC = default;
		if (FPMDDOFEMNJ < 0)
		{
			return false;
		}
		if (IMJEPJKHLDA == AEMMAGNNCEO.TempBag)
		{
			List<HIHIFAFGBPG> list = HDIKOLFDLGJ.JBDADLICLPB();
			if (list == null || FPMDDOFEMNJ >= list.Count)
			{
				return false;
			}
			HIHIFAFGBPG hIHIFAFGBPG = list.get_Item(FPMDDOFEMNJ);
			HIHIFAFGBPG oEDJAIAEONJ = ((hIHIFAFGBPG.AFFJPPPMDLD && hIHIFAFGBPG.DCNCKLOKFJM != JCGNEDCDKPI.Empty) ? hIHIFAFGBPG : HIHIFAFGBPG.KCACOICILOO);
			LBAGFFMFJLC = new EGNGCKGOLJB(IIMIJKPMDCF.InteractBag, FPMDDOFEMNJ, oEDJAIAEONJ, PCLDBKKJPII.HJHMJBEOHGP, 0uL);
			return true;
		}
		if (!HDIKOLFDLGJ.LKBJPPDPODL(FPMDDOFEMNJ, out var OEDJAIAEONJ))
		{
			return false;
		}
		LBAGFFMFJLC = new EGNGCKGOLJB(IIMIJKPMDCF.PlayerBag, FPMDDOFEMNJ, OEDJAIAEONJ, 0u, 0uL);
		return true;
	}

	public bool HEAFGEADOEN(AEMMAGNNCEO IMJEPJKHLDA, int FBGBLGMJDKI, int FPMDDOFEMNJ, int NIEOJGPLBOD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (HKOIALCKGNJ(IMJEPJKHLDA, FBGBLGMJDKI, FPMDDOFEMNJ, NIEOJGPLBOD, out var FAMFIJKJMEL))
		{
			return LLHDOCMMPBF(FAMFIJKJMEL, JJKNCOLEFOO);
		}
		return false;
	}

	private bool FBAIIKNLCNI(HIHIFAFGBPG HCHHAPOMAHK, out EGNGCKGOLJB LBAGFFMFJLC)
	{
		LBAGFFMFJLC = default;
		List<HIHIFAFGBPG> list = HDIKOLFDLGJ.JBDADLICLPB();
		if (list == null)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			HIHIFAFGBPG oEDJAIAEONJ = list.get_Item(i);
			if (DAEFADBDKLO(oEDJAIAEONJ, HCHHAPOMAHK))
			{
				LBAGFFMFJLC = new EGNGCKGOLJB(IIMIJKPMDCF.InteractBag, i, oEDJAIAEONJ, PCLDBKKJPII.HJHMJBEOHGP, 0uL);
				return true;
			}
		}
		return false;
	}

	private bool DHPJCMIMIPA(int BGDOLMNJGOA, HIHIFAFGBPG EKACHFBBMIP, int CAEGKOGMAJH, out List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> LGOIBFJOLFH)
	{
		LGOIBFJOLFH = new List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK>();
		if (!HDIKOLFDLGJ.MNHLJHAFPFC(BGDOLMNJGOA, MEIPFEEBMBE.GunWeapon, out var OEDJAIAEONJ) || !OEDJAIAEONJ.AFFJPPPMDLD)
		{
			return false;
		}
		int num = DCHKBOEKEEF.KMFOGFIMAOB(OEDJAIAEONJ.KOKKEMABOMA, EKACHFBBMIP);
		if (APFFIIGPBCN(BGDOLMNJGOA, out var _, out var LMLEKCDDHDC) && LMLEKCDDHDC > num && (!MDEKNDPCLJK(BGDOLMNJGOA, out var LCEDGKBNKBA) || !KBLAMPINMEL(BGDOLMNJGOA, LCEDGKBNKBA, out var MNJMOCFIIIE, out var _) || !EMDABIOCGGN(MNJMOCFIIIE, AEMMAGNNCEO.MainBag, LGOIBFJOLFH, num, out var _, CAEGKOGMAJH)))
		{
			return false;
		}
		return true;
	}

	private void HELLBIBBMOL(IReadOnlyList<uint> GLFELOLAHJA, bool MDGMOALONOI)
	{
		List<ALMNMNOGBOG> list = new List<ALMNMNOGBOG>(GLFELOLAHJA.Count);
		List<int> list2 = new List<int>(GLFELOLAHJA.Count);
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < GLFELOLAHJA.Count; i++)
		{
			if (GLFELOLAHJA.get_Item(i) <= int.MaxValue)
			{
				int num = (int)GLFELOLAHJA.get_Item(i);
				if (hashSet.Add(num) && HDIKOLFDLGJ.OOFMMKKOGCC(num, MDGMOALONOI))
				{
					list.Add(new ALMNMNOGBOG(OEMMKKMNBFF.MainBag, num));
					list2.Add(num);
				}
			}
		}
		if (list.Count != 0)
		{
			JLPGGDEEOLO.EHGJGCALHOI(new ABHHGIOGEDA(HKEOPOAOJCC.Runtime, DIFLEPJDLGM.LocalMutation, list, null, GOLFFOFAPNI: false, FHAHABNOBFJ: false, JNPCNHGCBOL: false, DDAMGKKKNAA: false, PACMBCLHJKP.HBDANBCIAJM(PCLDBKKJPII.HJHMJBEOHGP)));
			for (int j = 0; j < list2.Count; j++)
			{
				LOLJKJMAKMM.ABJPHGNCBMP(HDIKOLFDLGJ, IFMPPNOEGIK.Backpack, list2.get_Item(j));
			}
		}
	}

	private List<IKLFLDNFNEF> JLDPFBJBGDJ(IReadOnlyList<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> CKFJGBKGIFF)
	{
		List<IKLFLDNFNEF> list = new List<IKLFLDNFNEF>();
		if (CKFJGBKGIFF == null)
		{
			return list;
		}
		for (int i = 0; i < CKFJGBKGIFF.Count; i++)
		{
			JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK iCMJFEEAAKK = CKFJGBKGIFF.get_Item(i);
			NHCMEIKNFEO(list, iCMJFEEAAKK?.JIGEFNHJBBE);
			NHCMEIKNFEO(list, iCMJFEEAAKK?.KHCFIGIJBHG);
		}
		return list;
	}

	private void EMKNHECCEBC(List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> CKFJGBKGIFF)
	{
		if (CKFJGBKGIFF != null)
		{
			for (int i = 0; i < CKFJGBKGIFF.Count; i++)
			{
				AIECBIAIJCI(CKFJGBKGIFF.get_Item(i)?.JIGEFNHJBBE);
				AIECBIAIJCI(CKFJGBKGIFF.get_Item(i)?.KHCFIGIJBHG);
			}
		}
	}

	private void KIJLKNELPOF(JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA CJEEBPIAIHK)
	{
		if (CJEEBPIAIHK != null && CJEEBPIAIHK.NLCEOGLCJCH == IIMIJKPMDCF.PlayerHotbar)
		{
			HDIKOLFDLGJ.HMECPKHIMKI((int)CJEEBPIAIHK.DMPHBCMIKDG, CJEEBPIAIHK.BBIPLPPPFFN?.LPPNHNIELOA ?? 0);
		}
	}

	private bool CECFBJIPPEI(HIHIFAFGBPG HCHHAPOMAHK, out EGNGCKGOLJB LBAGFFMFJLC)
	{
		LBAGFFMFJLC = default;
		if (HCHHAPOMAHK.FJLPDJOIEAI <= 0 || !HDIKOLFDLGJ.DENFFFGGLFF(HCHHAPOMAHK.FJLPDJOIEAI, out var CHKEMPKIOCP, out var MFKPKHGPOCK) || !CJCPMHJMEHK(CHKEMPKIOCP))
		{
			return false;
		}
		HIHIFAFGBPG oEDJAIAEONJ = ((CHKEMPKIOCP == IFMPPNOEGIK.SafeBox) ? HDIKOLFDLGJ.MMJDABKIFDE(MFKPKHGPOCK) : HDIKOLFDLGJ.KEEPONPOBJE(MFKPKHGPOCK));
		if (JOEFJCHHMFL(oEDJAIAEONJ, HCHHAPOMAHK))
		{
			return GCMENNJGKGC(CHKEMPKIOCP, MFKPKHGPOCK, 0, oEDJAIAEONJ, out LBAGFFMFJLC);
		}
		return false;
	}

	private static HIHIFAFGBPG JGECAEDCJKP(HIHIFAFGBPG HCHHAPOMAHK, HIHIFAFGBPG OICOHDOLLEI, int LMLEKCDDHDC, int MAHPPCCMHOO)
	{
		HIHIFAFGBPG result = FBNPEKGLNCJ(OICOHDOLLEI.AFFJPPPMDLD ? OICOHDOLLEI : HCHHAPOMAHK, LMLEKCDDHDC);
		if (!OICOHDOLLEI.AFFJPPPMDLD && HCHHAPOMAHK.INBEPFFJIJG > MAHPPCCMHOO)
		{
			result.FJLPDJOIEAI = 0L;
		}
		return result;
	}

	private bool FPEJKDHKCLP(DHFEKIODDAO FEKGKPGMNDD, AEMMAGNNCEO PJKCECCNPDC, int JGGMAHLCOOM, EKOFJMJNECE IEELGIJIDAL, FPMEMJGMAJF JJKNCOLEFOO)
	{
		FLHNFJHBEHE CS_0024_003C_003E8__locals14 = new FLHNFJHBEHE();
		CS_0024_003C_003E8__locals14.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.splitSource = PJKCECCNPDC;
		CS_0024_003C_003E8__locals14.splitSourceIndex = JGGMAHLCOOM;
		CS_0024_003C_003E8__locals14.target = IEELGIJIDAL;
		return LLHDOCMMPBF(FEKGKPGMNDD, (int errorCode) =>
		{
			EGNGCKGOLJB LBAGFFMFJLC;
			DHFEKIODDAO FAMFIJKJMEL;
			if (errorCode != -1000001)
			{
				CS_0024_003C_003E8__locals14.callback?.Invoke(errorCode);
			}
			else if (!CS_0024_003C_003E8__locals14._003C_003E4__this.BHFOKKABOEF(CS_0024_003C_003E8__locals14.splitSource, CS_0024_003C_003E8__locals14.splitSourceIndex, out LBAGFFMFJLC) || !CS_0024_003C_003E8__locals14._003C_003E4__this.FFAIJCDDKGC(LBAGFFMFJLC, CS_0024_003C_003E8__locals14.target, out FAMFIJKJMEL) || !CS_0024_003C_003E8__locals14._003C_003E4__this.LLHDOCMMPBF(FAMFIJKJMEL, CS_0024_003C_003E8__locals14.callback))
			{
				CS_0024_003C_003E8__locals14.callback?.Invoke(-10008);
			}
		});
	}

	private JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA GKPJLDLKKED(IIMIJKPMDCF OFDAEJFMPBG, int MFKPKHGPOCK, HIHIFAFGBPG OEDJAIAEONJ, uint IHCHOJFOAAJ = 0u, ulong IMPBIJAHPGH = 0uL)
	{
		return new JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA
		{
			NLCEOGLCJCH = OFDAEJFMPBG,
			BJHIGAPDGBP = IHCHOJFOAAJ,
			ALPBFMIOKNP = IMPBIJAHPGH,
			DMPHBCMIKDG = ((MFKPKHGPOCK >= 0) ? ((uint)MFKPKHGPOCK) : 0u),
			BBIPLPPPFFN = GAHKIJNJMED(OEDJAIAEONJ, OFDAEJFMPBG)
		};
	}

	public bool ELEFHMBMDMM(uint MIGBNCNBLDM, int FBGBLGMJDKI, HIHIFAFGBPG HCHHAPOMAHK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (MIGBNCNBLDM == 0 || FBGBLGMJDKI < 0 || !HCHHAPOMAHK.AFFJPPPMDLD)
		{
			return false;
		}
		EGNGCKGOLJB mNJMOCFIIIE = new EGNGCKGOLJB(IIMIJKPMDCF.InteractBag, FBGBLGMJDKI, HCHHAPOMAHK, MIGBNCNBLDM, 0uL);
		if (NECJGFCEDCO(mNJMOCFIIIE, AEMMAGNNCEO.MainBag, out var CKFJGBKGIFF))
		{
			return JLMHIBELCIG(CKFJGBKGIFF, JJKNCOLEFOO);
		}
		return false;
	}

	private JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK EPKFOIELBNO(EGNGCKGOLJB HFOKKFEBOGF, int JHEDMNCMIJJ, HIHIFAFGBPG ENAHKMBOKIK)
	{
		return CIFDILNLOBL(GKPJLDLKKED(HFOKKFEBOGF.LIBJANMBNBE, HFOKKFEBOGF.DMPHBCMIKDG, HFOKKFEBOGF.HLBEMDFFEFE, HFOKKFEBOGF.BJHIGAPDGBP, 0uL), HHEBKMGPCKM(JHEDMNCMIJJ, ENAHKMBOKIK.KOKKEMABOMA));
	}

	private bool JLMHIBELCIG(List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> CKFJGBKGIFF, FPMEMJGMAJF JJKNCOLEFOO, bool JEGIOGOIBPP = true)
	{
		LBPMGLDAMMI CS_0024_003C_003E8__locals4 = new LBPMGLDAMMI();
		CS_0024_003C_003E8__locals4.callback = JJKNCOLEFOO;
		if (CKFJGBKGIFF == null || CKFJGBKGIFF.Count == 0)
		{
			return false;
		}
		CS_0024_003C_003E8__locals4.flashChanges = JLDPFBJBGDJ(CKFJGBKGIFF);
		FPMEMJGMAJF jJKNCOLEFOO = (int errorCode) =>
		{
			if (errorCode == -1000001)
			{
				PADACPNNBKC(CS_0024_003C_003E8__locals4.flashChanges);
			}
			CS_0024_003C_003E8__locals4.callback?.Invoke(errorCode);
		};
		if (CKFJGBKGIFF.Count != 1)
		{
			return JFNAPOGCBLL(CKFJGBKGIFF, jJKNCOLEFOO, JEGIOGOIBPP);
		}
		return PKJCHKNMCDF(CKFJGBKGIFF.get_Item(0).JIGEFNHJBBE, CKFJGBKGIFF.get_Item(0).KHCFIGIJBHG, jJKNCOLEFOO);
	}

	private static bool GNDOFHFFHPL(HIHIFAFGBPG OIAPNLFMIFI, CMJBPEFDOOH MBAAGKLBEDO)
	{
		if (MBAAGKLBEDO != null && MBAAGKLBEDO.EOJFIBDOMOI)
		{
			if (OIAPNLFMIFI.AFFJPPPMDLD && OIAPNLFMIFI.KOKKEMABOMA == MBAAGKLBEDO.EEIHHPDOLBF && OIAPNLFMIFI.INBEPFFJIJG == MBAAGKLBEDO.JFDOOOPJLKG)
			{
				if (MBAAGKLBEDO.EEKPIJAHOFK > 0)
				{
					return OIAPNLFMIFI.FJLPDJOIEAI == MBAAGKLBEDO.EEKPIJAHOFK;
				}
				return true;
			}
			return false;
		}
		return !OIAPNLFMIFI.AFFJPPPMDLD;
	}

	private bool JBJAEODBCOI(EGNGCKGOLJB MNJMOCFIIIE, int BCLIPLEFLPB, FPMEMJGMAJF JJKNCOLEFOO)
	{
		OHFKHOACOGN CS_0024_003C_003E8__locals9 = new OHFKHOACOGN();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.callback = JJKNCOLEFOO;
		if (MNJMOCFIIIE.LIBJANMBNBE == IIMIJKPMDCF.PlayerBag)
		{
			CS_0024_003C_003E8__locals9.callback?.Invoke(-1000001);
			return true;
		}
		if (!EMJNHDAFMML(MNJMOCFIIIE, BCLIPLEFLPB, out CS_0024_003C_003E8__locals9.exchangeItems))
		{
			AICLHFHMNDP = -12502;
			CS_0024_003C_003E8__locals9.callback?.Invoke(AICLHFHMNDP);
			return false;
		}
		return JLMHIBELCIG(CS_0024_003C_003E8__locals9.exchangeItems, (int errorCode) =>
		{
			if (errorCode == -1000001)
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.EMKNHECCEBC(CS_0024_003C_003E8__locals9.exchangeItems);
			}
			CS_0024_003C_003E8__locals9.callback?.Invoke(errorCode);
		}, JEGIOGOIBPP: false);
	}

	private static bool MGPIMLGJCEM(EKOFJMJNECE IEELGIJIDAL)
	{
		if (IEELGIJIDAL.DMPHBCMIKDG < 0)
		{
			if (IEELGIJIDAL.ENADOCEEBKN != AEMMAGNNCEO.MainBag)
			{
				return IEELGIJIDAL.ENADOCEEBKN == AEMMAGNNCEO.TempBag;
			}
			return true;
		}
		return false;
	}

	public bool ABLNCMAMDPL(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		return IFDFPIGHBAG.LBNEBCGOFEG<FLKNPIJBCGB>()?.FEFCMDCNIAL(JJKNCOLEFOO).KACFPBGMEPG() ?? false;
	}

	public bool CFDJFFLJBAK(List<uint> GLFELOLAHJA, bool MDGMOALONOI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OPNFBNAJMKD CS_0024_003C_003E8__locals10 = new OPNFBNAJMKD();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.isLocked = MDGMOALONOI;
		CS_0024_003C_003E8__locals10.callback = JJKNCOLEFOO;
		if (GLFELOLAHJA == null || GLFELOLAHJA.Count == 0)
		{
			return false;
		}
		CS_0024_003C_003E8__locals10.requestIndices = new List<uint>(GLFELOLAHJA);
		return IFDFPIGHBAG.LBNEBCGOFEG<CFIENGNONEK>()?.FEFCMDCNIAL(CS_0024_003C_003E8__locals10.requestIndices, CS_0024_003C_003E8__locals10.isLocked, (int errorCode) =>
		{
			if (errorCode == -1000001)
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.HELLBIBBMOL(CS_0024_003C_003E8__locals10.requestIndices, CS_0024_003C_003E8__locals10.isLocked);
			}
			CS_0024_003C_003E8__locals10.callback?.Invoke(errorCode);
		}).KACFPBGMEPG() ?? false;
	}

	private bool BHONIFOOKGK(HIHIFAFGBPG HCHHAPOMAHK, int MFKPKHGPOCK, out EGNGCKGOLJB LBAGFFMFJLC)
	{
		LBAGFFMFJLC = default;
		int num = ((MFKPKHGPOCK >= 0) ? MFKPKHGPOCK : PAAPHOCKBMH(HCHHAPOMAHK));
		if (num < 0)
		{
			return false;
		}
		HIHIFAFGBPG oEDJAIAEONJ = HDIKOLFDLGJ.DFICFNPOFCB(num);
		if (!oEDJAIAEONJ.AFFJPPPMDLD || oEDJAIAEONJ.DCNCKLOKFJM == JCGNEDCDKPI.Empty)
		{
			oEDJAIAEONJ = HIHIFAFGBPG.KCACOICILOO;
		}
		LBAGFFMFJLC = new EGNGCKGOLJB(IIMIJKPMDCF.InteractBag, num, oEDJAIAEONJ, PCLDBKKJPII.HJHMJBEOHGP, 0uL);
		return true;
	}

	private void AJHONBHHPAN(List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> CKFJGBKGIFF)
	{
		if (CKFJGBKGIFF == null || CKFJGBKGIFF.Count == 0)
		{
			return;
		}
		HashSet<uint> hashSet = new HashSet<uint>();
		for (int i = 0; i < CKFJGBKGIFF.Count; i++)
		{
			JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK iCMJFEEAAKK = CKFJGBKGIFF.get_Item(i);
			if (HIFEDOILPHH(iCMJFEEAAKK?.JIGEFNHJBBE, iCMJFEEAAKK?.KHCFIGIJBHG, out var KOKKEMABOMA))
			{
				hashSet.Add(KOKKEMABOMA);
			}
		}
		foreach (uint item in hashSet)
		{
			LOLJKJMAKMM?.OLHMOPNGLOC(HDIKOLFDLGJ, item);
		}
	}

	private bool DLGHBPDDAAC(EGNGCKGOLJB MNJMOCFIIIE, EKOFJMJNECE IEELGIJIDAL, out DHFEKIODDAO FAMFIJKJMEL)
	{
		JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA fEJNILNCPEL = GKPJLDLKKED(MNJMOCFIIIE.LIBJANMBNBE, MNJMOCFIIIE.DMPHBCMIKDG, MNJMOCFIIIE.HLBEMDFFEFE, MNJMOCFIIIE.BJHIGAPDGBP, 0uL);
		JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA bHPNAHLMIHE = HHEBKMGPCKM(IEELGIJIDAL.DMPHBCMIKDG, MNJMOCFIIIE.HLBEMDFFEFE.KOKKEMABOMA);
		FAMFIJKJMEL = new DHFEKIODDAO(fEJNILNCPEL, bHPNAHLMIHE, MNJMOCFIIIE.HLBEMDFFEFE);
		return true;
	}

	private static bool MDHNEMBFMAB(HIHIFAFGBPG OEDJAIAEONJ)
	{
		return OEDJAIAEONJ.KOKKEMABOMA != 0;
	}

	private bool JFNAPOGCBLL(List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> CKFJGBKGIFF, FPMEMJGMAJF JJKNCOLEFOO = null, bool JEGIOGOIBPP = true)
	{
		LJIMOPGFFEM CS_0024_003C_003E8__locals13 = new LJIMOPGFFEM();
		CS_0024_003C_003E8__locals13.applyBulletBagItemChange = JEGIOGOIBPP;
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.callback = JJKNCOLEFOO;
		if (CKFJGBKGIFF == null || CKFJGBKGIFF.Count == 0)
		{
			return false;
		}
		CS_0024_003C_003E8__locals13.requestItems = new List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK>(CKFJGBKGIFF.Count);
		for (int i = 0; i < CKFJGBKGIFF.Count; i++)
		{
			JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK iCMJFEEAAKK = CKFJGBKGIFF.get_Item(i);
			if (iCMJFEEAAKK?.JIGEFNHJBBE == null || iCMJFEEAAKK.KHCFIGIJBHG == null)
			{
				return false;
			}
			CS_0024_003C_003E8__locals13.requestItems.Add(CIFDILNLOBL(PCNCDBKIGKE(iCMJFEEAAKK.JIGEFNHJBBE), PCNCDBKIGKE(iCMJFEEAAKK.KHCFIGIJBHG)));
		}
		return IFDFPIGHBAG.LBNEBCGOFEG<HJJEMHCOGCE>()?.FEFCMDCNIAL(CS_0024_003C_003E8__locals13.requestItems, BOMJJBJMGJB(CS_0024_003C_003E8__locals13.requestItems, (int sendMsg) =>
		{
			if (sendMsg == -1000001)
			{
				if (CS_0024_003C_003E8__locals13.applyBulletBagItemChange)
				{
					CS_0024_003C_003E8__locals13._003C_003E4__this.CDALEODKFFP(CS_0024_003C_003E8__locals13.requestItems);
				}
				CS_0024_003C_003E8__locals13._003C_003E4__this.AJHONBHHPAN(CS_0024_003C_003E8__locals13.requestItems);
			}
			CS_0024_003C_003E8__locals13.callback?.Invoke(sendMsg);
		})).KACFPBGMEPG() ?? false;
	}

	public bool IGNJBALKMGP(AEMMAGNNCEO IMJEPJKHLDA, int FBGBLGMJDKI, HIHIFAFGBPG HCHHAPOMAHK, EKOFJMJNECE IEELGIJIDAL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OLKCDBEPAJP CS_0024_003C_003E8__locals25 = new OLKCDBEPAJP();
		CS_0024_003C_003E8__locals25.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals25._003C_003E4__this = this;
		CS_0024_003C_003E8__locals25.source = IMJEPJKHLDA;
		CS_0024_003C_003E8__locals25.sourceIndex = FBGBLGMJDKI;
		CS_0024_003C_003E8__locals25.sourceItem = HCHHAPOMAHK;
		CS_0024_003C_003E8__locals25.target = IEELGIJIDAL;
		if (!PHKHNMFILHF(CS_0024_003C_003E8__locals25.source, CS_0024_003C_003E8__locals25.sourceIndex, CS_0024_003C_003E8__locals25.sourceItem, out var _))
		{
			CS_0024_003C_003E8__locals25.callback?.Invoke(-10008);
			return false;
		}
		IFDFPIGHBAG.GGJHMGFJIFA((int res) =>
		{
			EDBJGKGNGNB CS_0024_003C_003E8__locals27 = new EDBJGKGNGNB();
			CS_0024_003C_003E8__locals27.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals25;
			if (res != -1000001)
			{
				CS_0024_003C_003E8__locals25.callback?.Invoke(res);
			}
			else
			{
				bool flag = CS_0024_003C_003E8__locals25._003C_003E4__this.PHKHNMFILHF(CS_0024_003C_003E8__locals25.source, CS_0024_003C_003E8__locals25.sourceIndex, CS_0024_003C_003E8__locals25.sourceItem, out var LBAGFFMFJLC2);
				CS_0024_003C_003E8__locals27.callbackInvoked = false;
				FPMEMJGMAJF jJKNCOLEFOO = (int errorCode) =>
				{
					CS_0024_003C_003E8__locals27.callbackInvoked = true;
					CS_0024_003C_003E8__locals27.CS_0024_003C_003E8__locals1.callback?.Invoke(errorCode);
				};
				bool flag2 = flag && MLFIILCEAFA(CS_0024_003C_003E8__locals25.target) && CS_0024_003C_003E8__locals25._003C_003E4__this.HAPFNKJCCGA(LBAGFFMFJLC2, CS_0024_003C_003E8__locals25.target, jJKNCOLEFOO);
				int fKIIPJDABHC = (flag ? CS_0024_003C_003E8__locals25._003C_003E4__this.AICLHFHMNDP : (-10008));
				if (!flag2 && !CS_0024_003C_003E8__locals27.callbackInvoked)
				{
					CS_0024_003C_003E8__locals25.callback?.Invoke(fKIIPJDABHC);
				}
			}
		});
		return true;
	}

	public bool MFNKJOGFILP(ELAACOMKCBN OBEPKIONOOC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (OBEPKIONOOC == null || !OBEPKIONOOC.ENIDOJAPAJI || OBEPKIONOOC.ADOPHNNLEOI.Count == 0 || !OBEPKIONOOC.KKGEHCPMFDC.IAHBOAKDDCK || ((OBEPKIONOOC.FOGGPDJOKBP.MJIMGKGBCKN == OEMMKKMNBFF.TempBag || OBEPKIONOOC.KKGEHCPMFDC.MJIMGKGBCKN == OEMMKKMNBFF.TempBag) && OBEPKIONOOC.LFOBBMOAEMJ.FDINEFJJAFO != PCLDBKKJPII.HJHMJBEOHGP) || !BHFOKKABOEF((AEMMAGNNCEO)OBEPKIONOOC.FOGGPDJOKBP.MJIMGKGBCKN, OBEPKIONOOC.FOGGPDJOKBP.DMPHBCMIKDG, out var LBAGFFMFJLC) || !OBEPKIONOOC.LFOBBMOAEMJ.NGHAKBKGOLE(OBEPKIONOOC.FOGGPDJOKBP, out var LIIAEDJDEMG) || !GNDOFHFFHPL(LBAGFFMFJLC.HLBEMDFFEFE, LIIAEDJDEMG.BBIPLPPPFFN) || OBEPKIONOOC.JFDOOOPJLKG <= 0 || OBEPKIONOOC.JFDOOOPJLKG > LBAGFFMFJLC.HLBEMDFFEFE.INBEPFFJIJG)
		{
			return false;
		}
		HIHIFAFGBPG CDKPBIMLLOE = LBAGFFMFJLC.HLBEMDFFEFE;
		HashSet<ALMNMNOGBOG> hashSet = new HashSet<ALMNMNOGBOG>();
		List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> cKFJGBKGIFF = new List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK>(OBEPKIONOOC.ADOPHNNLEOI.Count);
		for (int i = 0; i < OBEPKIONOOC.ADOPHNNLEOI.Count; i++)
		{
			JJAPHODJEIO jJAPHODJEIO = OBEPKIONOOC.ADOPHNNLEOI.get_Item(i);
			EKOFJMJNECE iEELGIJIDAL = new EKOFJMJNECE
			{
				ENADOCEEBKN = (AEMMAGNNCEO)jJAPHODJEIO.KKGEHCPMFDC.MJIMGKGBCKN,
				DMPHBCMIKDG = jJAPHODJEIO.KKGEHCPMFDC.DMPHBCMIKDG
			};
			if (ALMNMNOGBOG.IBNIKKECHNI(jJAPHODJEIO.FOGGPDJOKBP, OBEPKIONOOC.FOGGPDJOKBP) || jJAPHODJEIO.KKGEHCPMFDC.MJIMGKGBCKN != OBEPKIONOOC.KKGEHCPMFDC.MJIMGKGBCKN || jJAPHODJEIO.KKGEHCPMFDC.IAHBOAKDDCK || !hashSet.Add(jJAPHODJEIO.KKGEHCPMFDC) || jJAPHODJEIO.JFDOOOPJLKG <= 0 || jJAPHODJEIO.JFDOOOPJLKG > CDKPBIMLLOE.INBEPFFJIJG || !OBEPKIONOOC.LFOBBMOAEMJ.NGHAKBKGOLE(jJAPHODJEIO.KKGEHCPMFDC, out var LIIAEDJDEMG2) || !HKAOOHHNHMI(LBAGFFMFJLC.HLBEMDFFEFE, iEELGIJIDAL, out var LBAGFFMFJLC2) || !GNDOFHFFHPL(LBAGFFMFJLC2.HLBEMDFFEFE, LIIAEDJDEMG2.BBIPLPPPFFN) || jJAPHODJEIO.HPJHGCMDJAB != (FBEDAGALAIO)(LIIAEDJDEMG2.FHLKDIACLAG ? 1 : 0))
			{
				return false;
			}
			BOPMJAMKAFC(LBAGFFMFJLC, LBAGFFMFJLC2, jJAPHODJEIO.JFDOOOPJLKG, !LIIAEDJDEMG2.FHLKDIACLAG, cKFJGBKGIFF, ref CDKPBIMLLOE);
		}
		if (LBAGFFMFJLC.HLBEMDFFEFE.INBEPFFJIJG - (CDKPBIMLLOE.AFFJPPPMDLD ? CDKPBIMLLOE.INBEPFFJIJG : 0) == OBEPKIONOOC.JFDOOOPJLKG)
		{
			return JLMHIBELCIG(cKFJGBKGIFF, JJKNCOLEFOO);
		}
		return false;
	}

	private FPMEMJGMAJF BOMJJBJMGJB(IReadOnlyList<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> LGOIBFJOLFH, FPMEMJGMAJF JJKNCOLEFOO)
	{
		HNPGPJGDLMB CS_0024_003C_003E8__locals10 = new HNPGPJGDLMB();
		CS_0024_003C_003E8__locals10.callback = JJKNCOLEFOO;
		Dictionary<(IIMIJKPMDCF, uint, uint), JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA> dictionary = new Dictionary<(IIMIJKPMDCF, uint, uint), JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA>();
		foreach (JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK item in LGOIBFJOLFH)
		{
			BLDLPNKFANG(item.JIGEFNHJBBE, item.KHCFIGIJBHG, dictionary);
			BLDLPNKFANG(item.KHCFIGIJBHG, item.JIGEFNHJBBE, dictionary);
		}
		CS_0024_003C_003E8__locals10.tips = new List<IDFCKGJCCBC>();
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA value in dictionary.Values)
		{
			HIHIFAFGBPG nDAPCHJMBGA = PCLDBKKJPII.NGOCFBCBFBJ(value.BBIPLPPPFFN);
			List<IDFCKGJCCBC> list = null;
			int MFKPKHGPOCK;
			MEIPFEEBMBE KMGKMBGJOCK;
			HIHIFAFGBPG OEDJAIAEONJ2;
			if (value.NLCEOGLCJCH == IIMIJKPMDCF.EquipBag && HDIKOLFDLGJ.OHCCKNEHHPO((int)value.DMPHBCMIKDG, out var OEDJAIAEONJ))
			{
				list = BMAGIIGKHFA.AINJOJFPFIP(OEDJAIAEONJ, nDAPCHJMBGA);
			}
			else if (value.NLCEOGLCJCH == IIMIJKPMDCF.ModBag && PCLDBKKJPII.COHFGAHBFPN(value.BJHIGAPDGBP, out MFKPKHGPOCK) && PABELFHAFMA.NEPLBBJDGHK((int)value.DMPHBCMIKDG, out KMGKMBGJOCK) && HDIKOLFDLGJ.MNHLJHAFPFC(MFKPKHGPOCK, KMGKMBGJOCK, out OEDJAIAEONJ2))
			{
				list = BMAGIIGKHFA.ADGJMFHKIGO(value.BJHIGAPDGBP, OEDJAIAEONJ2, nDAPCHJMBGA);
			}
			else if (value.NLCEOGLCJCH == IIMIJKPMDCF.ExclusiveWeaponBag && hashSet.Add(value.BJHIGAPDGBP))
			{
				list = IPLGBJKCBNJ(value, dictionary);
			}
			if (list != null)
			{
				CS_0024_003C_003E8__locals10.tips.AddRange(list);
			}
		}
		if (CS_0024_003C_003E8__locals10.tips.Count == 0)
		{
			return CS_0024_003C_003E8__locals10.callback;
		}
		CS_0024_003C_003E8__locals10.completed = false;
		return (int errorCode) =>
		{
			if (!CS_0024_003C_003E8__locals10.completed)
			{
				CS_0024_003C_003E8__locals10.completed = true;
				if (errorCode == -1000001)
				{
					PDOCNHDPILG.DDKFNNNCHPN(new KOFFBNHDFKM(CS_0024_003C_003E8__locals10.tips));
				}
				CS_0024_003C_003E8__locals10.callback?.Invoke(errorCode);
			}
		};
	}

	private bool LLHDOCMMPBF(DHFEKIODDAO FAMFIJKJMEL, FPMEMJGMAJF JJKNCOLEFOO)
	{
		return PKJCHKNMCDF(FAMFIJKJMEL.JIGEFNHJBBE, FAMFIJKJMEL.KHCFIGIJBHG, JJKNCOLEFOO);
	}

	private static bool KLADHIDBINE(EKOFJMJNECE IEELGIJIDAL)
	{
		if (IEELGIJIDAL.ENADOCEEBKN == AEMMAGNNCEO.Weapon && IEELGIJIDAL.BCMMAKBMAKL == MEIPFEEBMBE.Ammo)
		{
			return IEELGIJIDAL.DMPHBCMIKDG < 0;
		}
		return false;
	}

	private void NHCMEIKNFEO(List<IKLFLDNFNEF> FBEPNMGECPC, JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA CCOKOGCJIDF)
	{
		if (!MGOAHICIBKD(CCOKOGCJIDF, out var JDIGAJCKKAI))
		{
			return;
		}
		for (int i = 0; i < FBEPNMGECPC.Count; i++)
		{
			EKOFJMJNECE kKGEHCPMFDC = FBEPNMGECPC.get_Item(i).KKGEHCPMFDC;
			if (kKGEHCPMFDC.ENADOCEEBKN == JDIGAJCKKAI.KKGEHCPMFDC.ENADOCEEBKN && kKGEHCPMFDC.DMPHBCMIKDG == JDIGAJCKKAI.KKGEHCPMFDC.DMPHBCMIKDG && kKGEHCPMFDC.BCMMAKBMAKL == JDIGAJCKKAI.KKGEHCPMFDC.BCMMAKBMAKL)
			{
				return;
			}
		}
		FBEPNMGECPC.Add(JDIGAJCKKAI);
	}

	private bool CGNCLELFPMJ(EGNGCKGOLJB MNJMOCFIIIE, EKOFJMJNECE IEELGIJIDAL, EGNGCKGOLJB POENJEOCIAO, int BCLIPLEFLPB, FPMEMJGMAJF JJKNCOLEFOO)
	{
		LNMIONLIDLM CS_0024_003C_003E8__locals21 = new LNMIONLIDLM();
		CS_0024_003C_003E8__locals21.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals21._003C_003E4__this = this;
		CS_0024_003C_003E8__locals21.targetContext = POENJEOCIAO;
		CS_0024_003C_003E8__locals21.sourceContext = MNJMOCFIIIE;
		CS_0024_003C_003E8__locals21.target = IEELGIJIDAL;
		CS_0024_003C_003E8__locals21.needChangeFillBullet = CS_0024_003C_003E8__locals21.targetContext.HLBEMDFFEFE.KOKKEMABOMA != CS_0024_003C_003E8__locals21.sourceContext.HLBEMDFFEFE.KOKKEMABOMA;
		return JBJAEODBCOI(CS_0024_003C_003E8__locals21.sourceContext, BCLIPLEFLPB, (int transferErrorCode) =>
		{
			if (transferErrorCode != -1000001)
			{
				CS_0024_003C_003E8__locals21.callback?.Invoke(transferErrorCode);
			}
			else if (!CS_0024_003C_003E8__locals21.needChangeFillBullet)
			{
				CS_0024_003C_003E8__locals21.callback?.Invoke(-1000001);
			}
			else if (!CS_0024_003C_003E8__locals21._003C_003E4__this.FHEDGNPCBHP(CS_0024_003C_003E8__locals21.targetContext.BJHIGAPDGBP, CS_0024_003C_003E8__locals21.sourceContext.HLBEMDFFEFE.KOKKEMABOMA, (int changeErrorCode) =>
			{
				if (changeErrorCode == -1000001)
				{
					CS_0024_003C_003E8__locals21._003C_003E4__this.FAFOJBGDMBF(CS_0024_003C_003E8__locals21.target.DMPHBCMIKDG, CS_0024_003C_003E8__locals21.targetContext.BJHIGAPDGBP, CS_0024_003C_003E8__locals21.sourceContext.HLBEMDFFEFE);
				}
				CS_0024_003C_003E8__locals21.callback?.Invoke(changeErrorCode);
			}))
			{
				CS_0024_003C_003E8__locals21.callback?.Invoke(-10008);
			}
		});
	}

	private bool EMDABIOCGGN(EGNGCKGOLJB MNJMOCFIIIE, AEMMAGNNCEO FJDBBIIGJGH, List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> CKFJGBKGIFF, int BNPOJOKKLBM, out HIHIFAFGBPG CDKPBIMLLOE, int MCJMIFDPAMB = -1)
	{
		DNIEFGBBMOM CS_0024_003C_003E8__locals3 = new DNIEFGBBMOM();
		CS_0024_003C_003E8__locals3.excludedBackpackSlotIndex = MCJMIFDPAMB;
		CDKPBIMLLOE = MNJMOCFIIIE.HLBEMDFFEFE;
		if (!CDKPBIMLLOE.AFFJPPPMDLD || CKFJGBKGIFF == null || BNPOJOKKLBM < 0 || BNPOJOKKLBM >= MNJMOCFIIIE.HLBEMDFFEFE.INBEPFFJIJG || !OBCPBCBFENK(FJDBBIIGJGH, out var LJPBMCOIJFI))
		{
			return false;
		}
		HIHIFAFGBPG CDKPBIMLLOE2 = FBNPEKGLNCJ(MNJMOCFIIIE.HLBEMDFFEFE, MNJMOCFIIIE.HLBEMDFFEFE.INBEPFFJIJG - BNPOJOKKLBM);
		if (FJDBBIIGJGH == AEMMAGNNCEO.MainBag && CS_0024_003C_003E8__locals3.excludedBackpackSlotIndex >= 0)
		{
			LJPBMCOIJFI.RemoveAll((EGNGCKGOLJB context) => context.DMPHBCMIKDG == CS_0024_003C_003E8__locals3.excludedBackpackSlotIndex);
		}
		for (int num = 0; num < LJPBMCOIJFI.Count; num++)
		{
			if (!CDKPBIMLLOE2.AFFJPPPMDLD)
			{
				break;
			}
			EGNGCKGOLJB pOENJEOCIAO = LJPBMCOIJFI.get_Item(num);
			if (!GCIKFLHEOIG(MNJMOCFIIIE, pOENJEOCIAO) && CHCELDEANJO(pOENJEOCIAO.HLBEMDFFEFE, CDKPBIMLLOE2))
			{
				int mNKENMOJKFI = Math.Min(CDKPBIMLLOE2.INBEPFFJIJG, KJGNOAMFAMA(pOENJEOCIAO.HLBEMDFFEFE));
				BOPMJAMKAFC(MNJMOCFIIIE, pOENJEOCIAO, mNKENMOJKFI, OIHILOGMFIN: false, CKFJGBKGIFF, BNPOJOKKLBM, ref CDKPBIMLLOE2);
			}
		}
		for (int num2 = 0; num2 < LJPBMCOIJFI.Count; num2++)
		{
			if (!CDKPBIMLLOE2.AFFJPPPMDLD)
			{
				break;
			}
			EGNGCKGOLJB pOENJEOCIAO2 = LJPBMCOIJFI.get_Item(num2);
			if (!GCIKFLHEOIG(MNJMOCFIIIE, pOENJEOCIAO2) && !pOENJEOCIAO2.HLBEMDFFEFE.AFFJPPPMDLD)
			{
				int mNKENMOJKFI2 = Math.Min(CDKPBIMLLOE2.INBEPFFJIJG, GOMLGFAOPLL(CDKPBIMLLOE2));
				BOPMJAMKAFC(MNJMOCFIIIE, pOENJEOCIAO2, mNKENMOJKFI2, OIHILOGMFIN: true, CKFJGBKGIFF, BNPOJOKKLBM, ref CDKPBIMLLOE2);
			}
		}
		int cCFNJIAIHMB = BNPOJOKKLBM + (CDKPBIMLLOE2.AFFJPPPMDLD ? CDKPBIMLLOE2.INBEPFFJIJG : 0);
		CDKPBIMLLOE = FBNPEKGLNCJ(MNJMOCFIIIE.HLBEMDFFEFE, cCFNJIAIHMB);
		return !CDKPBIMLLOE2.AFFJPPPMDLD;
	}

	private bool GCMENNJGKGC(IFMPPNOEGIK CHKEMPKIOCP, int FBGBLGMJDKI, int BGDOLMNJGOA, HIHIFAFGBPG OEDJAIAEONJ, out EGNGCKGOLJB LBAGFFMFJLC)
	{
		LBAGFFMFJLC = default;
		MEIPFEEBMBE hKDEECIGINJ = ((CHKEMPKIOCP == IFMPPNOEGIK.Weapon) ? ((MEIPFEEBMBE)BGDOLMNJGOA) : MEIPFEEBMBE.None);
		if (!HFOPLCOEOAL.JFLINFKDKOM(CHKEMPKIOCP, FBGBLGMJDKI, hKDEECIGINJ, out var OPADFCOKLIM))
		{
			return false;
		}
		LBAGFFMFJLC = new EGNGCKGOLJB(OPADFCOKLIM.NLCEOGLCJCH, OPADFCOKLIM.DMPHBCMIKDG, OEDJAIAEONJ, OPADFCOKLIM.AHAEDOHAKAD, 0uL);
		return true;
	}

	private bool NECJGFCEDCO(EGNGCKGOLJB MNJMOCFIIIE, AEMMAGNNCEO FJDBBIIGJGH, out List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> CKFJGBKGIFF)
	{
		CKFJGBKGIFF = new List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK>();
		if (EMDABIOCGGN(MNJMOCFIIIE, FJDBBIIGJGH, CKFJGBKGIFF, out var CDKPBIMLLOE) && !CDKPBIMLLOE.AFFJPPPMDLD)
		{
			return CKFJGBKGIFF.Count > 0;
		}
		return false;
	}

	private static int CIGDPGPEGAN(int GOGJIKLCEGG, int? BKBLEEBPCHI)
	{
		if (BKBLEEBPCHI.HasValue)
		{
			return BKBLEEBPCHI.Value;
		}
		float num = KJAJPNBIDKD;
		if (GOGJIKLCEGG <= 0 || num <= 0f)
		{
			return 0;
		}
		double num2 = Math.Ceiling((double)GOGJIKLCEGG / (double)num);
		if (!(num2 >= 2147483647.0))
		{
			return (int)num2;
		}
		return int.MaxValue;
	}

	private static void PADACPNNBKC(IReadOnlyList<IKLFLDNFNEF> FBEPNMGECPC)
	{
		if (FBEPNMGECPC != null)
		{
			for (int i = 0; i < FBEPNMGECPC.Count; i++)
			{
				MDFEJAAPECN(FBEPNMGECPC.get_Item(i));
			}
		}
	}

	private bool EOAKIMPBEML(AEMMAGNNCEO IMJEPJKHLDA, int FBGBLGMJDKI, int FPMDDOFEMNJ, int NIEOJGPLBOD, out EGNGCKGOLJB MNJMOCFIIIE, out EGNGCKGOLJB POENJEOCIAO)
	{
		MNJMOCFIIIE = default;
		POENJEOCIAO = default;
		if (NIEOJGPLBOD <= 0)
		{
			return false;
		}
		if (!BHFOKKABOEF(IMJEPJKHLDA, FBGBLGMJDKI, out MNJMOCFIIIE))
		{
			return false;
		}
		if (!FICNFGOIFIP(MNJMOCFIIIE, NIEOJGPLBOD))
		{
			return false;
		}
		if (!MHHGIBFMNGK(IMJEPJKHLDA, FPMDDOFEMNJ, out POENJEOCIAO))
		{
			return false;
		}
		if (!POENJEOCIAO.HLBEMDFFEFE.AFFJPPPMDLD)
		{
			return true;
		}
		return false;
	}

	private static bool HHHLOFIIONF(HIHIFAFGBPG OEDJAIAEONJ)
	{
		if (MDHNEMBFMAB(OEDJAIAEONJ) && OEDJAIAEONJ.INBEPFFJIJG <= 0)
		{
			return OOJHJOOEOGN.JKICELBNAPJ(OEDJAIAEONJ.KOKKEMABOMA);
		}
		return false;
	}

	private static bool CHCELDEANJO(HIHIFAFGBPG OICOHDOLLEI, HIHIFAFGBPG HCHHAPOMAHK)
	{
		if (OICOHDOLLEI.AFFJPPPMDLD && HCHHAPOMAHK.AFFJPPPMDLD && OICOHDOLLEI.KOKKEMABOMA == HCHHAPOMAHK.KOKKEMABOMA)
		{
			return KJGNOAMFAMA(OICOHDOLLEI) > 0;
		}
		return false;
	}

	private bool EPFGKKPFKAJ(int BGDOLMNJGOA, DHFEKIODDAO FAMFIJKJMEL, FPMEMJGMAJF JJKNCOLEFOO)
	{
		if (FAMFIJKJMEL.AFKJBAFMCGL)
		{
			return true;
		}
		HIHIFAFGBPG eKACHFBBMIP = PCLDBKKJPII.NGOCFBCBFBJ(FAMFIJKJMEL.KHCFIGIJBHG.BBIPLPPPFFN);
		int cAEGKOGMAJH = ((FAMFIJKJMEL.JIGEFNHJBBE.NLCEOGLCJCH == IIMIJKPMDCF.PlayerBag) ? ((int)FAMFIJKJMEL.JIGEFNHJBBE.DMPHBCMIKDG) : (-1));
		if (!DHPJCMIMIPA(BGDOLMNJGOA, eKACHFBBMIP, cAEGKOGMAJH, out var LGOIBFJOLFH))
		{
			return false;
		}
		LGOIBFJOLFH.Add(CIFDILNLOBL(FAMFIJKJMEL.JIGEFNHJBBE, FAMFIJKJMEL.KHCFIGIJBHG));
		return JLMHIBELCIG(LGOIBFJOLFH, JJKNCOLEFOO, JEGIOGOIBPP: false);
	}

	public bool FDEGGKDKKKA(MBIMBJGPBPH GCBOGPLLFPH, AEMMAGNNCEO IMJEPJKHLDA, int FBGBLGMJDKI, LCBANOFJPJE LAHJKGHKMDI, HIHIFAFGBPG HCHHAPOMAHK, EKOFJMJNECE IEELGIJIDAL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!OAFLIAJLKKK(GCBOGPLLFPH, IMJEPJKHLDA, IEELGIJIDAL.ENADOCEEBKN) || !BPPLGKGILCO(IMJEPJKHLDA, FBGBLGMJDKI, LAHJKGHKMDI, out var LBAGFFMFJLC) || !FDNKAFDFIHD(LBAGFFMFJLC.HLBEMDFFEFE, HCHHAPOMAHK) || (IMJEPJKHLDA != AEMMAGNNCEO.WeaponPlugin && !BNGIIKOMADA.ODDGPKCJGLP(LBAGFFMFJLC.HLBEMDFFEFE.KOKKEMABOMA)) || !PNBILGKMIFM(LBAGFFMFJLC.HLBEMDFFEFE, IEELGIJIDAL, out var LBAGFFMFJLC2) || !BIEMHJJFDIO(GCBOGPLLFPH, IMJEPJKHLDA, LAHJKGHKMDI, LBAGFFMFJLC, IEELGIJIDAL, LBAGFFMFJLC2))
		{
			return false;
		}
		if (IEELGIJIDAL.ENADOCEEBKN == AEMMAGNNCEO.WeaponPlugin && (!NBKCDFIJKDF(IEELGIJIDAL.DMPHBCMIKDG, out var INJCHNFONDA) || !BNGIIKOMADA.IGKJGOLKMEF(INJCHNFONDA, LBAGFFMFJLC.HLBEMDFFEFE.KOKKEMABOMA, out var LPKBAELNKLH) || LPKBAELNKLH.MHKODMDMAPH != IEELGIJIDAL.MKFFCONPOEJ || !BNGIIKOMADA.AAALHOPFBBL(INJCHNFONDA, IEELGIJIDAL.MKFFCONPOEJ, out var _)))
		{
			return false;
		}
		IHGIMAJPBGG(LBAGFFMFJLC, LBAGFFMFJLC2, out var FEJNILNCPEL, out var BHPNAHLMIHE);
		return LLHDOCMMPBF(new DHFEKIODDAO(FEJNILNCPEL, BHPNAHLMIHE, LBAGFFMFJLC.HLBEMDFFEFE), JJKNCOLEFOO);
	}

	private static bool HIFEDOILPHH(JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA FEJNILNCPEL, JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA BHPNAHLMIHE, out uint KOKKEMABOMA)
	{
		KOKKEMABOMA = 0u;
		if (FEJNILNCPEL == null || BHPNAHLMIHE?.BBIPLPPPFFN == null || FEJNILNCPEL.NLCEOGLCJCH == IIMIJKPMDCF.PlayerBag || BHPNAHLMIHE.NLCEOGLCJCH != IIMIJKPMDCF.PlayerBag || BHPNAHLMIHE.BBIPLPPPFFN.LPPNHNIELOA == 0)
		{
			return false;
		}
		KOKKEMABOMA = BHPNAHLMIHE.BBIPLPPPFFN.LPPNHNIELOA;
		return true;
	}

	private bool PAHNHOCCLII(int BGDOLMNJGOA, out int KDLOMEJEMLE)
	{
		return DCHKBOEKEEF.PLEBBJMIJHN(HDIKOLFDLGJ, BGDOLMNJGOA, out KDLOMEJEMLE);
	}

	private bool ALOCCLPNOMG(EGNGCKGOLJB MNJMOCFIIIE, EKOFJMJNECE IEELGIJIDAL, FPMEMJGMAJF JJKNCOLEFOO)
	{
		if (MNJMOCFIIIE.LIBJANMBNBE == IIMIJKPMDCF.PlayerHotbar)
		{
			return KOFMLMCBLBA(MNJMOCFIIIE.DMPHBCMIKDG, IEELGIJIDAL.DMPHBCMIKDG, JJKNCOLEFOO);
		}
		if (!BOPILEMLDEO(MNJMOCFIIIE, IEELGIJIDAL, out var FAMFIJKJMEL))
		{
			return false;
		}
		if (MNJMOCFIIIE.LIBJANMBNBE == IIMIJKPMDCF.PlayerBag)
		{
			int num = PMLBKPFPDEK(MNJMOCFIIIE.HLBEMDFFEFE.KOKKEMABOMA);
			if (num == IEELGIJIDAL.DMPHBCMIKDG)
			{
				JJKNCOLEFOO?.Invoke(-1000001);
				return true;
			}
			if (num >= 0)
			{
				return KOFMLMCBLBA(num, IEELGIJIDAL.DMPHBCMIKDG, JJKNCOLEFOO);
			}
			return EHPJKPLJHPM(new List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> { CIFDILNLOBL(FAMFIJKJMEL.JIGEFNHJBBE, FAMFIJKJMEL.KHCFIGIJBHG) }, JJKNCOLEFOO);
		}
		if ((MNJMOCFIIIE.LIBJANMBNBE != IIMIJKPMDCF.PlayerLockBag && MNJMOCFIIIE.LIBJANMBNBE != IIMIJKPMDCF.InteractBag) || !NPCFILDDAOD(MNJMOCFIIIE.HLBEMDFFEFE, out var LBAGFFMFJLC))
		{
			return false;
		}
		bool flag = !LBAGFFMFJLC.HLBEMDFFEFE.AFFJPPPMDLD;
		int num2 = Math.Min(MNJMOCFIIIE.HLBEMDFFEFE.INBEPFFJIJG, flag ? GOMLGFAOPLL(MNJMOCFIIIE.HLBEMDFFEFE) : KJGNOAMFAMA(LBAGFFMFJLC.HLBEMDFFEFE));
		if (num2 <= 0)
		{
			return false;
		}
		HIHIFAFGBPG hIHIFAFGBPG = (flag ? FBNPEKGLNCJ(MNJMOCFIIIE.HLBEMDFFEFE, num2) : FBNPEKGLNCJ(LBAGFFMFJLC.HLBEMDFFEFE, LBAGFFMFJLC.HLBEMDFFEFE.INBEPFFJIJG + num2));
		if (flag && num2 < MNJMOCFIIIE.HLBEMDFFEFE.INBEPFFJIJG)
		{
			hIHIFAFGBPG.FJLPDJOIEAI = 0L;
		}
		EGNGCKGOLJB hFOKKFEBOGF = new EGNGCKGOLJB(IIMIJKPMDCF.PlayerBag, LBAGFFMFJLC.DMPHBCMIKDG, hIHIFAFGBPG, LBAGFFMFJLC.BJHIGAPDGBP, 0uL);
		List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> list = new List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK>();
		HIHIFAFGBPG CDKPBIMLLOE = MNJMOCFIIIE.HLBEMDFFEFE;
		BOPMJAMKAFC(MNJMOCFIIIE, LBAGFFMFJLC, num2, flag, list, ref CDKPBIMLLOE);
		int num3 = PMLBKPFPDEK(MNJMOCFIIIE.HLBEMDFFEFE.KOKKEMABOMA);
		if (num3 >= 0 && num3 != IEELGIJIDAL.DMPHBCMIKDG)
		{
			HDIKOLFDLGJ.GNFKABCONJI(IEELGIJIDAL.DMPHBCMIKDG, out var OEDJAIAEONJ);
			list.Add(CIFDILNLOBL(HHEBKMGPCKM(num3, OEDJAIAEONJ.KOKKEMABOMA), HHEBKMGPCKM(IEELGIJIDAL.DMPHBCMIKDG, MNJMOCFIIIE.HLBEMDFFEFE.KOKKEMABOMA)));
		}
		else if (num3 < 0)
		{
			list.Add(EPKFOIELBNO(hFOKKFEBOGF, IEELGIJIDAL.DMPHBCMIKDG, hIHIFAFGBPG));
		}
		return EHPJKPLJHPM(list, JJKNCOLEFOO);
	}

	private bool LKOIBFOEPAH(EGNGCKGOLJB MNJMOCFIIIE, int NIEOJGPLBOD, out DHFEKIODDAO FAMFIJKJMEL, out AEMMAGNNCEO PJKCECCNPDC, out int JGGMAHLCOOM)
	{
		FAMFIJKJMEL = default;
		PJKCECCNPDC = AEMMAGNNCEO.None;
		JGGMAHLCOOM = -1;
		if (!FICNFGOIFIP(MNJMOCFIIIE, NIEOJGPLBOD) || !CEBEMPLIEEI(MNJMOCFIIIE, out var POENJEOCIAO, out PJKCECCNPDC, out JGGMAHLCOOM))
		{
			return false;
		}
		FAMFIJKJMEL = GLFLFHGJLNM(MNJMOCFIIIE, POENJEOCIAO, NIEOJGPLBOD);
		return true;
	}

	private bool POGBEPLAJKF(EKOFJMJNECE IEELGIJIDAL, out EGNGCKGOLJB LBAGFFMFJLC)
	{
		LBAGFFMFJLC = default;
		if (IEELGIJIDAL.DMPHBCMIKDG < 0 || IEELGIJIDAL.BCMMAKBMAKL == MEIPFEEBMBE.None || !HDIKOLFDLGJ.MNHLJHAFPFC(IEELGIJIDAL.DMPHBCMIKDG, IEELGIJIDAL.BCMMAKBMAKL, out var OEDJAIAEONJ))
		{
			return false;
		}
		return GCMENNJGKGC(IFMPPNOEGIK.Weapon, IEELGIJIDAL.DMPHBCMIKDG, (int)IEELGIJIDAL.BCMMAKBMAKL, OEDJAIAEONJ, out LBAGFFMFJLC);
	}

	private void KFEGIDDAADE(JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA CJEEBPIAIHK)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/&& /*Error near IL_0004: Stack underflow*/>= /*Error near IL_0004: Stack underflow*/)
		{
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error near IL_0006: Unknown opcode: 0xE8*/;
			}
			if (/*Error near IL_005e: Stack underflow*/ > /*Error near IL_005e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_005e: Unknown opcode: 0xF2*/;
		}
		if (/*Error near IL_001e: Stack underflow*/ <= /*Error near IL_001e: Stack underflow*/)
		{
			if (/*Error near IL_0020: Stack underflow*/ <= /*Error near IL_0020: Stack underflow*/)
			{
				/*Error near IL_0020: Unknown opcode: 0xE7*/;
			}
			if (/*Error near IL_007b: Stack underflow*/ > /*Error near IL_007b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_007b: Unknown opcode: 0xE2*/;
		}
		_ = ((uint[])/*Error near IL_0058: Stack underflow*/)[/*Error near IL_0058: Stack underflow*/];
		/*Error near IL_0058: Invalid field token*/;
	}

	private void IHGIMAJPBGG(EGNGCKGOLJB MNJMOCFIIIE, EGNGCKGOLJB POENJEOCIAO, out JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA FEJNILNCPEL, out JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA BHPNAHLMIHE)
	{
		EGNGCKGOLJB pOENJEOCIAO = CKNHLMLJMIB(MNJMOCFIIIE, POENJEOCIAO);
		if (CHCELDEANJO(pOENJEOCIAO.HLBEMDFFEFE, MNJMOCFIIIE.HLBEMDFFEFE))
		{
			FHGBMIIPFAD(MNJMOCFIIIE, pOENJEOCIAO, out FEJNILNCPEL, out BHPNAHLMIHE);
		}
		else
		{
			INIGIMGCKNE(MNJMOCFIIIE, pOENJEOCIAO, out FEJNILNCPEL, out BHPNAHLMIHE);
		}
	}

	private static bool FICNFGOIFIP(EGNGCKGOLJB LBAGFFMFJLC, int NIEOJGPLBOD)
	{
		if (LBAGFFMFJLC.HLBEMDFFEFE.AFFJPPPMDLD && LBAGFFMFJLC.LIBJANMBNBE != IIMIJKPMDCF.PlayerHotbar)
		{
			return LBAGFFMFJLC.HLBEMDFFEFE.INBEPFFJIJG > NIEOJGPLBOD;
		}
		return false;
	}

	private bool MPGHJHNAKGI(HIHIFAFGBPG HCHHAPOMAHK, out EGNGCKGOLJB LBAGFFMFJLC)
	{
		LBAGFFMFJLC = default;
		List<HIHIFAFGBPG> list = HDIKOLFDLGJ.JBDADLICLPB();
		if (HCHHAPOMAHK.FJLPDJOIEAI <= 0 || list == null)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			HIHIFAFGBPG oEDJAIAEONJ = list.get_Item(i);
			if (DAEFADBDKLO(oEDJAIAEONJ, HCHHAPOMAHK))
			{
				LBAGFFMFJLC = new EGNGCKGOLJB(IIMIJKPMDCF.InteractBag, i, oEDJAIAEONJ, PCLDBKKJPII.HJHMJBEOHGP, 0uL);
				return true;
			}
		}
		return false;
	}

	private bool EMDABIOCGGN(EGNGCKGOLJB MNJMOCFIIIE, AEMMAGNNCEO FJDBBIIGJGH, List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> CKFJGBKGIFF, out HIHIFAFGBPG CDKPBIMLLOE)
	{
		return EMDABIOCGGN(MNJMOCFIIIE, FJDBBIIGJGH, CKFJGBKGIFF, 0, out CDKPBIMLLOE);
	}

	private bool APLFLMKLBHG(EGNGCKGOLJB MNJMOCFIIIE, EKOFJMJNECE IEELGIJIDAL, out DHFEKIODDAO FAMFIJKJMEL)
	{
		FAMFIJKJMEL = default;
		if (IEELGIJIDAL.ENADOCEEBKN == AEMMAGNNCEO.Weapon && IEELGIJIDAL.BCMMAKBMAKL == MEIPFEEBMBE.Ammo && OOJHJOOEOGN.JKICELBNAPJ(MNJMOCFIIIE.HLBEMDFFEFE))
		{
			return FFAIJCDDKGC(MNJMOCFIIIE, IEELGIJIDAL, out FAMFIJKJMEL);
		}
		if (!HKAOOHHNHMI(MNJMOCFIIIE.HLBEMDFFEFE, IEELGIJIDAL, out var LBAGFFMFJLC))
		{
			return false;
		}
		if (GCIKFLHEOIG(MNJMOCFIIIE, LBAGFFMFJLC))
		{
			FAMFIJKJMEL = DHFEKIODDAO.AEMDJNIFMFJ(MNJMOCFIIIE.HLBEMDFFEFE);
			return true;
		}
		IHGIMAJPBGG(MNJMOCFIIIE, LBAGFFMFJLC, out var FEJNILNCPEL, out var BHPNAHLMIHE);
		FAMFIJKJMEL = new DHFEKIODDAO(FEJNILNCPEL, BHPNAHLMIHE, MNJMOCFIIIE.HLBEMDFFEFE);
		return true;
	}

	private bool FFAIJCDDKGC(EGNGCKGOLJB MNJMOCFIIIE, EKOFJMJNECE IEELGIJIDAL, out DHFEKIODDAO FAMFIJKJMEL)
	{
		FAMFIJKJMEL = default;
		if (!POGBEPLAJKF(IEELGIJIDAL, out var LBAGFFMFJLC) || !PAHNHOCCLII(IEELGIJIDAL.DMPHBCMIKDG, out var KDLOMEJEMLE) || KDLOMEJEMLE <= 0)
		{
			return false;
		}
		LBAGFFMFJLC = AJNKGKMIMJE(LBAGFFMFJLC, IEELGIJIDAL.DMPHBCMIKDG);
		HIHIFAFGBPG hIHIFAFGBPG = LBAGFFMFJLC.HLBEMDFFEFE;
		if (MDHNEMBFMAB(hIHIFAFGBPG) && hIHIFAFGBPG.KOKKEMABOMA != MNJMOCFIIIE.HLBEMDFFEFE.KOKKEMABOMA)
		{
			if (MNJMOCFIIIE.HLBEMDFFEFE.INBEPFFJIJG > KDLOMEJEMLE)
			{
				return false;
			}
			INIGIMGCKNE(MNJMOCFIIIE, LBAGFFMFJLC, out var FEJNILNCPEL, out var BHPNAHLMIHE);
			FAMFIJKJMEL = new DHFEKIODDAO(FEJNILNCPEL, BHPNAHLMIHE, MNJMOCFIIIE.HLBEMDFFEFE);
			return true;
		}
		int num = ((hIHIFAFGBPG.KOKKEMABOMA == MNJMOCFIIIE.HLBEMDFFEFE.KOKKEMABOMA) ? Math.Max(0, hIHIFAFGBPG.INBEPFFJIJG) : 0);
		int num2 = Math.Min(MNJMOCFIIIE.HLBEMDFFEFE.INBEPFFJIJG, KDLOMEJEMLE - num);
		if (num2 <= 0)
		{
			return false;
		}
		HIHIFAFGBPG oEDJAIAEONJ = FBNPEKGLNCJ(MNJMOCFIIIE.HLBEMDFFEFE, MNJMOCFIIIE.HLBEMDFFEFE.INBEPFFJIJG - num2);
		HIHIFAFGBPG oEDJAIAEONJ2 = JGECAEDCJKP(MNJMOCFIIIE.HLBEMDFFEFE, hIHIFAFGBPG, num + num2, num2);
		JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA fEJNILNCPEL = GKPJLDLKKED(MNJMOCFIIIE.LIBJANMBNBE, MNJMOCFIIIE.DMPHBCMIKDG, oEDJAIAEONJ, MNJMOCFIIIE.BJHIGAPDGBP, 0uL);
		JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA bHPNAHLMIHE = GKPJLDLKKED(LBAGFFMFJLC.LIBJANMBNBE, LBAGFFMFJLC.DMPHBCMIKDG, oEDJAIAEONJ2, LBAGFFMFJLC.BJHIGAPDGBP, 0uL);
		FAMFIJKJMEL = new DHFEKIODDAO(fEJNILNCPEL, bHPNAHLMIHE, MNJMOCFIIIE.HLBEMDFFEFE);
		return true;
	}

	private bool HAPFNKJCCGA(EGNGCKGOLJB MNJMOCFIIIE, EKOFJMJNECE IEELGIJIDAL, FPMEMJGMAJF JJKNCOLEFOO)
	{
		AICLHFHMNDP = -10008;
		if (!POGBEPLAJKF(IEELGIJIDAL, out var LBAGFFMFJLC) || !PAHNHOCCLII(IEELGIJIDAL.DMPHBCMIKDG, out var KDLOMEJEMLE) || KDLOMEJEMLE <= 0)
		{
			return false;
		}
		LBAGFFMFJLC = AJNKGKMIMJE(LBAGFFMFJLC, IEELGIJIDAL.DMPHBCMIKDG);
		HIHIFAFGBPG oEDJAIAEONJ = LBAGFFMFJLC.HLBEMDFFEFE;
		if (!MNJMOCFIIIE.HLBEMDFFEFE.AFFJPPPMDLD)
		{
			return false;
		}
		if (MDHNEMBFMAB(oEDJAIAEONJ) && oEDJAIAEONJ.KOKKEMABOMA != MNJMOCFIIIE.HLBEMDFFEFE.KOKKEMABOMA)
		{
			return BLMALACEEHJ(MNJMOCFIIIE, IEELGIJIDAL, LBAGFFMFJLC, 1, JJKNCOLEFOO);
		}
		return CGNCLELFPMJ(MNJMOCFIIIE, IEELGIJIDAL, LBAGFFMFJLC, 1, JJKNCOLEFOO);
	}

	private bool NBKCDFIJKDF(int BGDOLMNJGOA, out uint INJCHNFONDA)
	{
		INJCHNFONDA = 0u;
		if (!HDIKOLFDLGJ.MNHLJHAFPFC(BGDOLMNJGOA, MEIPFEEBMBE.GunWeapon, out var OEDJAIAEONJ) || !OEDJAIAEONJ.AFFJPPPMDLD)
		{
			return false;
		}
		INJCHNFONDA = OEDJAIAEONJ.KOKKEMABOMA;
		return true;
	}

	private bool JDPJKECBMMN(DHFEKIODDAO FAMFIJKJMEL, FPMEMJGMAJF JJKNCOLEFOO)
	{
		if (FAMFIJKJMEL.AFKJBAFMCGL)
		{
			return true;
		}
		return LLHDOCMMPBF(FAMFIJKJMEL, JJKNCOLEFOO);
	}

	private bool BPPLGKGILCO(AEMMAGNNCEO IMJEPJKHLDA, int FBGBLGMJDKI, LCBANOFJPJE LAHJKGHKMDI, out EGNGCKGOLJB LBAGFFMFJLC)
	{
		if (IMJEPJKHLDA != AEMMAGNNCEO.WeaponPlugin)
		{
			return BHFOKKABOEF(IMJEPJKHLDA, FBGBLGMJDKI, out LBAGFFMFJLC);
		}
		return HJEKPEIKLON(FBGBLGMJDKI, LAHJKGHKMDI, out LBAGFFMFJLC);
	}

	private bool CBHOOKFFKBE(EGNGCKGOLJB MNJMOCFIIIE, AEMMAGNNCEO FJDBBIIGJGH, int PLDMCHLBBHH)
	{
		if (!MNJMOCFIIIE.HLBEMDFFEFE.AFFJPPPMDLD || PLDMCHLBBHH <= 0 || !OBCPBCBFENK(FJDBBIIGJGH, out var LJPBMCOIJFI))
		{
			return false;
		}
		long num = 0L;
		for (int i = 0; i < LJPBMCOIJFI.Count; i++)
		{
			EGNGCKGOLJB pOENJEOCIAO = LJPBMCOIJFI.get_Item(i);
			if (!GCIKFLHEOIG(MNJMOCFIIIE, pOENJEOCIAO))
			{
				HIHIFAFGBPG hIHIFAFGBPG = pOENJEOCIAO.HLBEMDFFEFE;
				if (!hIHIFAFGBPG.AFFJPPPMDLD)
				{
					num += GOMLGFAOPLL(MNJMOCFIIIE.HLBEMDFFEFE);
				}
				else if (CHCELDEANJO(hIHIFAFGBPG, MNJMOCFIIIE.HLBEMDFFEFE))
				{
					num += KJGNOAMFAMA(hIHIFAFGBPG);
				}
				if (num >= PLDMCHLBBHH)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool OCKJHDHGGKO(EGNGCKGOLJB MNJMOCFIIIE, EKOFJMJNECE IEELGIJIDAL, out DHFEKIODDAO FAMFIJKJMEL)
	{
		FAMFIJKJMEL = default;
		if ((IEELGIJIDAL.ENADOCEEBKN != AEMMAGNNCEO.MainBag && IEELGIJIDAL.ENADOCEEBKN != AEMMAGNNCEO.TempBag) || !HKAOOHHNHMI(MNJMOCFIIIE.HLBEMDFFEFE, IEELGIJIDAL, out var LBAGFFMFJLC))
		{
			return false;
		}
		IHGIMAJPBGG(MNJMOCFIIIE, LBAGFFMFJLC, out var FEJNILNCPEL, out var BHPNAHLMIHE);
		FAMFIJKJMEL = new DHFEKIODDAO(FEJNILNCPEL, BHPNAHLMIHE, MNJMOCFIIIE.HLBEMDFFEFE);
		return true;
	}

	public bool CMPKOBBNLGF(int BGDOLMNJGOA, HIHIFAFGBPG HCHHAPOMAHK, EKOFJMJNECE IEELGIJIDAL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (OOJHJOOEOGN.JKICELBNAPJ(HCHHAPOMAHK.KOKKEMABOMA))
		{
			if (!MDEKNDPCLJK(BGDOLMNJGOA, out var LCEDGKBNKBA) || LCEDGKBNKBA.KOKKEMABOMA != HCHHAPOMAHK.KOKKEMABOMA)
			{
				JJKNCOLEFOO?.Invoke(-10008);
				return false;
			}
			HCHHAPOMAHK = LCEDGKBNKBA;
		}
		if (!OCKJHDHGGKO(BGDOLMNJGOA, HCHHAPOMAHK, IEELGIJIDAL, out var FAMFIJKJMEL, out var KMGKMBGJOCK))
		{
			return false;
		}
		FPMEMJGMAJF jJKNCOLEFOO = EKFIHLNAJAF(FAMFIJKJMEL, BGDOLMNJGOA, KMGKMBGJOCK, JJKNCOLEFOO);
		if (KMGKMBGJOCK != MEIPFEEBMBE.Magazine)
		{
			return JDPJKECBMMN(FAMFIJKJMEL, jJKNCOLEFOO);
		}
		if (!IOLLJIABFAP(BGDOLMNJGOA, FAMFIJKJMEL, out var LGOIBFJOLFH))
		{
			return false;
		}
		return JLMHIBELCIG(LGOIBFJOLFH, jJKNCOLEFOO, JEGIOGOIBPP: false);
	}

	private static bool DAEFADBDKLO(HIHIFAFGBPG OEDJAIAEONJ, HIHIFAFGBPG HCHHAPOMAHK)
	{
		if (OEDJAIAEONJ.DCNCKLOKFJM == JCGNEDCDKPI.Revealed)
		{
			return JOEFJCHHMFL(OEDJAIAEONJ, HCHHAPOMAHK);
		}
		return false;
	}

	private bool BHFOKKABOEF(AEMMAGNNCEO IMJEPJKHLDA, int FBGBLGMJDKI, out EGNGCKGOLJB LBAGFFMFJLC)
	{
		LBAGFFMFJLC = default;
		if (FBGBLGMJDKI < 0)
		{
			return false;
		}
		return IMJEPJKHLDA switch
		{
			AEMMAGNNCEO.TempBag => CBCFBOANBBP(FBGBLGMJDKI, out LBAGFFMFJLC), 
			AEMMAGNNCEO.QuickBar => EEKFFHOCFPA(FBGBLGMJDKI, out LBAGFFMFJLC), 
			AEMMAGNNCEO.MainBag => GCMENNJGKGC(IFMPPNOEGIK.Backpack, FBGBLGMJDKI, 0, HDIKOLFDLGJ.KEEPONPOBJE(FBGBLGMJDKI), out LBAGFFMFJLC), 
			AEMMAGNNCEO.SafeBox => GCMENNJGKGC(IFMPPNOEGIK.SafeBox, FBGBLGMJDKI, 0, HDIKOLFDLGJ.MMJDABKIFDE(FBGBLGMJDKI), out LBAGFFMFJLC), 
			AEMMAGNNCEO.Equipment => GCMENNJGKGC(IFMPPNOEGIK.Equipment, FBGBLGMJDKI, 0, HDIKOLFDLGJ.NBLDGKEGGKI(FBGBLGMJDKI), out LBAGFFMFJLC), 
			AEMMAGNNCEO.Weapon => GCMENNJGKGC(IFMPPNOEGIK.Weapon, FBGBLGMJDKI, 0, HDIKOLFDLGJ.GLPFNMAOAEG(FBGBLGMJDKI), out LBAGFFMFJLC), 
			_ => false, 
		};
	}

	private static bool PLNIJEFHDKM(HIHIFAFGBPG HCHHAPOMAHK, EGNGCKGOLJB POENJEOCIAO, out IIMIJKPMDCF OFDAEJFMPBG, out int EMIODLNLOAI)
	{
		OFDAEJFMPBG = POENJEOCIAO.LIBJANMBNBE;
		EMIODLNLOAI = POENJEOCIAO.DMPHBCMIKDG;
		switch (POENJEOCIAO.LIBJANMBNBE)
		{
		case IIMIJKPMDCF.BulletBag:
			EMIODLNLOAI = 0;
			return OOJHJOOEOGN.JKICELBNAPJ(HCHHAPOMAHK);
		case IIMIJKPMDCF.EquipBag:
			if (POENJEOCIAO.BJHIGAPDGBP == 0)
			{
				return MKDOBDHICKJ(HCHHAPOMAHK, out EMIODLNLOAI);
			}
			return false;
		case IIMIJKPMDCF.ModBag:
			return LBIGAINNMMI(HCHHAPOMAHK, out EMIODLNLOAI);
		default:
			return false;
		}
	}

	private bool MDEKNDPCLJK(int BGDOLMNJGOA, out HIHIFAFGBPG LCEDGKBNKBA)
	{
		LCEDGKBNKBA = HIHIFAFGBPG.KCACOICILOO;
		if (!HDIKOLFDLGJ.MNHLJHAFPFC(BGDOLMNJGOA, MEIPFEEBMBE.Ammo, out var OEDJAIAEONJ) || !MDHNEMBFMAB(OEDJAIAEONJ) || !APFFIIGPBCN(BGDOLMNJGOA, out var AFGIIBLMMGI, out var LMLEKCDDHDC) || AFGIIBLMMGI != OEDJAIAEONJ.KOKKEMABOMA || LMLEKCDDHDC <= 0)
		{
			return false;
		}
		OEDJAIAEONJ.INBEPFFJIJG = LMLEKCDDHDC;
		LCEDGKBNKBA = OEDJAIAEONJ;
		return true;
	}

	private bool FHEDGNPCBHP(uint GLMHFKJLMDP, uint AFGIIBLMMGI, FPMEMJGMAJF JJKNCOLEFOO)
	{
		if (GLMHFKJLMDP == 0)
		{
			return false;
		}
		return IFDFPIGHBAG.LBNEBCGOFEG<CNHMKFGPFFE>()?.FEFCMDCNIAL(GLMHFKJLMDP, AFGIIBLMMGI, JJKNCOLEFOO).KACFPBGMEPG() ?? false;
	}

	private bool CBCFBOANBBP(int FBGBLGMJDKI, out EGNGCKGOLJB LBAGFFMFJLC)
	{
		LBAGFFMFJLC = default;
		HIHIFAFGBPG oEDJAIAEONJ = HDIKOLFDLGJ.DFICFNPOFCB(FBGBLGMJDKI);
		if (!oEDJAIAEONJ.AFFJPPPMDLD || oEDJAIAEONJ.DCNCKLOKFJM != JCGNEDCDKPI.Revealed)
		{
			return false;
		}
		LBAGFFMFJLC = new EGNGCKGOLJB(IIMIJKPMDCF.InteractBag, FBGBLGMJDKI, oEDJAIAEONJ, PCLDBKKJPII.HJHMJBEOHGP, 0uL);
		return true;
	}

	private static void IAAJGLFANLG(HIHIFAFGBPG OEDJAIAEONJ, IIMIJKPMDCF OFDAEJFMPBG, NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return;
		}
		if (OEDJAIAEONJ.BICJJKIHNMA != 0L || BNGIIKOMADA.ODDGPKCJGLP(OEDJAIAEONJ.KOKKEMABOMA))
		{
			OIAPNLFMIFI.ABDIEBIMDKP = new NHJCFLGKPOG
			{
				PDOLPJECFBP = OEDJAIAEONJ.BICJJKIHNMA
			};
		}
		else if (OEDJAIAEONJ.EBIIFENCKDE > 0)
		{
			OIAPNLFMIFI.NJDLDFPBDAJ = new JEHNPJJNCFH
			{
				MIHBFNAANKJ = Math.Max(0, OEDJAIAEONJ.EBIIFENCKDE)
			};
		}
		else
		{
			if (!OEDJAIAEONJ.BKBLEEBPCHI.HasValue && !OEDJAIAEONJ.BJAIEDGGCDM.HasValue && OEDJAIAEONJ.GOGJIKLCEGG <= 0 && OEDJAIAEONJ.FDPOEANBGEB <= 0 && OEDJAIAEONJ.MFEDIPDEJIO <= 0 && OEDJAIAEONJ.JJDBINEHHEK <= 0 && OEDJAIAEONJ.MLMJINPDLGI == 0)
			{
				return;
			}
			if (OOJHJOOEOGN.DNGPJHHNOCE(OEDJAIAEONJ, out var _) || OEDJAIAEONJ.MLMJINPDLGI != 0)
			{
				MBOFAAMLEDF mBOFAAMLEDF = new MBOFAAMLEDF
				{
					FGJNLDPGLHB = CIGDPGPEGAN(OEDJAIAEONJ.GOGJIKLCEGG, OEDJAIAEONJ.BKBLEEBPCHI),
					ODKBLGEPPDD = CIGDPGPEGAN(OEDJAIAEONJ.FDPOEANBGEB, OEDJAIAEONJ.BJAIEDGGCDM)
				};
				if (OEDJAIAEONJ.MLMJINPDLGI != 0)
				{
					mBOFAAMLEDF.PNJDHEGNJDL.Add(OEDJAIAEONJ.MLMJINPDLGI);
				}
				OIAPNLFMIFI.NMKNFHAPBBA = mBOFAAMLEDF;
			}
			else if (JEGBFMEECLD(OEDJAIAEONJ, OFDAEJFMPBG))
			{
				OIAPNLFMIFI.PEHCALJNMGF = new HEKAMPMHNIM
				{
					FGJNLDPGLHB = CIGDPGPEGAN(OEDJAIAEONJ.GOGJIKLCEGG, OEDJAIAEONJ.BKBLEEBPCHI),
					ODKBLGEPPDD = CIGDPGPEGAN(OEDJAIAEONJ.FDPOEANBGEB, OEDJAIAEONJ.BJAIEDGGCDM),
					GEHDGIPELJC = (uint)Math.Max(0, OEDJAIAEONJ.MFEDIPDEJIO),
					CBLHHMLLKCE = (uint)Math.Max(0, OEDJAIAEONJ.JJDBINEHHEK)
				};
			}
			else
			{
				OIAPNLFMIFI.CGAPMPDELHE = new NLFFOLNPMHP
				{
					FGJNLDPGLHB = CIGDPGPEGAN(OEDJAIAEONJ.GOGJIKLCEGG, OEDJAIAEONJ.BKBLEEBPCHI),
					ODKBLGEPPDD = CIGDPGPEGAN(OEDJAIAEONJ.FDPOEANBGEB, OEDJAIAEONJ.BJAIEDGGCDM)
				};
			}
		}
	}

	private static JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK CIFDILNLOBL(JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA FEJNILNCPEL, JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA BHPNAHLMIHE)
	{
		return new JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK
		{
			JIGEFNHJBBE = FEJNILNCPEL,
			KHCFIGIJBHG = BHPNAHLMIHE
		};
	}

	private int LOPPKMKPOPD(IFMPPNOEGIK CHKEMPKIOCP)
	{
		List<AIKPJLGPDMI> list = ((CHKEMPKIOCP == IFMPPNOEGIK.SafeBox) ? HDIKOLFDLGJ.NIPCPBBNHPI().OGMLKCMLGDM : HDIKOLFDLGJ.NIPCPBBNHPI().EDCLJKGNOLE);
		for (int i = 0; i < list.Count; i++)
		{
			if (!list.get_Item(i).HLBEMDFFEFE.AFFJPPPMDLD)
			{
				return i;
			}
		}
		return -1;
	}

	private DHFEKIODDAO GLFLFHGJLNM(EGNGCKGOLJB MNJMOCFIIIE, EGNGCKGOLJB POENJEOCIAO, int NIEOJGPLBOD)
	{
		HIHIFAFGBPG oEDJAIAEONJ = FBNPEKGLNCJ(MNJMOCFIIIE.HLBEMDFFEFE, MNJMOCFIIIE.HLBEMDFFEFE.INBEPFFJIJG - NIEOJGPLBOD);
		HIHIFAFGBPG oEDJAIAEONJ2 = FBNPEKGLNCJ(MNJMOCFIIIE.HLBEMDFFEFE, NIEOJGPLBOD);
		oEDJAIAEONJ2.FJLPDJOIEAI = 0L;
		JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA fEJNILNCPEL = GKPJLDLKKED(MNJMOCFIIIE.LIBJANMBNBE, MNJMOCFIIIE.DMPHBCMIKDG, oEDJAIAEONJ, MNJMOCFIIIE.BJHIGAPDGBP, 0uL);
		JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA bHPNAHLMIHE = GKPJLDLKKED(POENJEOCIAO.LIBJANMBNBE, POENJEOCIAO.DMPHBCMIKDG, oEDJAIAEONJ2, POENJEOCIAO.BJHIGAPDGBP, 0uL);
		return new DHFEKIODDAO(fEJNILNCPEL, bHPNAHLMIHE, MNJMOCFIIIE.HLBEMDFFEFE);
	}

	private bool BLMALACEEHJ(EGNGCKGOLJB MNJMOCFIIIE, EKOFJMJNECE IEELGIJIDAL, EGNGCKGOLJB POENJEOCIAO, int BCLIPLEFLPB, FPMEMJGMAJF JJKNCOLEFOO)
	{
		MBIOOLDNGFP CS_0024_003C_003E8__locals34 = new MBIOOLDNGFP();
		CS_0024_003C_003E8__locals34.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals34._003C_003E4__this = this;
		CS_0024_003C_003E8__locals34.target = IEELGIJIDAL;
		CS_0024_003C_003E8__locals34.sourceContext = MNJMOCFIIIE;
		CS_0024_003C_003E8__locals34.targetContext = POENJEOCIAO;
		CS_0024_003C_003E8__locals34.reloadNeedCount = BCLIPLEFLPB;
		HIHIFAFGBPG hIHIFAFGBPG = CS_0024_003C_003E8__locals34.targetContext.HLBEMDFFEFE;
		if (!MDHNEMBFMAB(hIHIFAFGBPG) || hIHIFAFGBPG.KOKKEMABOMA == CS_0024_003C_003E8__locals34.sourceContext.HLBEMDFFEFE.KOKKEMABOMA)
		{
			return false;
		}
		if (HHHLOFIIONF(hIHIFAFGBPG))
		{
			return CGNCLELFPMJ(CS_0024_003C_003E8__locals34.sourceContext, CS_0024_003C_003E8__locals34.target, CS_0024_003C_003E8__locals34.targetContext, CS_0024_003C_003E8__locals34.reloadNeedCount, CS_0024_003C_003E8__locals34.callback);
		}
		if (!OCKJHDHGGKO(CS_0024_003C_003E8__locals34.target.DMPHBCMIKDG, hIHIFAFGBPG, -1, out CS_0024_003C_003E8__locals34.unloadRequest, out CS_0024_003C_003E8__locals34.slotType))
		{
			CS_0024_003C_003E8__locals34.callback?.Invoke(-12502);
			return false;
		}
		MGOAHICIBKD(CS_0024_003C_003E8__locals34.unloadRequest.KHCFIGIJBHG, out CS_0024_003C_003E8__locals34.unloadTargetFlashChange);
		return LLHDOCMMPBF(CS_0024_003C_003E8__locals34.unloadRequest, (int errorCode) =>
		{
			if (errorCode != -1000001)
			{
				CS_0024_003C_003E8__locals34.callback?.Invoke(errorCode);
			}
			else
			{
				CS_0024_003C_003E8__locals34._003C_003E4__this.AKAFNACBGAN(CS_0024_003C_003E8__locals34.unloadRequest, CS_0024_003C_003E8__locals34.target.DMPHBCMIKDG, CS_0024_003C_003E8__locals34.slotType);
				MDFEJAAPECN(CS_0024_003C_003E8__locals34.unloadTargetFlashChange);
				if (!CS_0024_003C_003E8__locals34._003C_003E4__this.PHKHNMFILHF(CS_0024_003C_003E8__locals34.sourceContext, out var LBAGFFMFJLC) || !CS_0024_003C_003E8__locals34._003C_003E4__this.CGNCLELFPMJ(LBAGFFMFJLC, CS_0024_003C_003E8__locals34.target, CS_0024_003C_003E8__locals34.targetContext, CS_0024_003C_003E8__locals34.reloadNeedCount, CS_0024_003C_003E8__locals34.callback))
				{
					CS_0024_003C_003E8__locals34.callback?.Invoke(-10008);
				}
			}
		});
	}

	private static bool FDNKAFDFIHD(HIHIFAFGBPG JOCLPKEJGPM, HIHIFAFGBPG MJCKAFAFJCH)
	{
		if (JOCLPKEJGPM.AFFJPPPMDLD)
		{
			if (MJCKAFAFJCH.AFFJPPPMDLD)
			{
				if (JOCLPKEJGPM.KOKKEMABOMA == MJCKAFAFJCH.KOKKEMABOMA)
				{
					if (MJCKAFAFJCH.FJLPDJOIEAI > 0)
					{
						return JOCLPKEJGPM.FJLPDJOIEAI == MJCKAFAFJCH.FJLPDJOIEAI;
					}
					return true;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private void INIGIMGCKNE(EGNGCKGOLJB MNJMOCFIIIE, EGNGCKGOLJB POENJEOCIAO, out JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA FEJNILNCPEL, out JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA BHPNAHLMIHE)
	{
		FEJNILNCPEL = GKPJLDLKKED(MNJMOCFIIIE.LIBJANMBNBE, MNJMOCFIIIE.DMPHBCMIKDG, POENJEOCIAO.HLBEMDFFEFE, MNJMOCFIIIE.BJHIGAPDGBP, MNJMOCFIIIE.ALPBFMIOKNP);
		BHPNAHLMIHE = GKPJLDLKKED(POENJEOCIAO.LIBJANMBNBE, POENJEOCIAO.DMPHBCMIKDG, MNJMOCFIIIE.HLBEMDFFEFE, POENJEOCIAO.BJHIGAPDGBP, POENJEOCIAO.ALPBFMIOKNP);
	}

	private static EGNGCKGOLJB CKNHLMLJMIB(EGNGCKGOLJB MNJMOCFIIIE, EGNGCKGOLJB POENJEOCIAO)
	{
		if (!PLNIJEFHDKM(MNJMOCFIIIE.HLBEMDFFEFE, POENJEOCIAO, out var OFDAEJFMPBG, out var EMIODLNLOAI))
		{
			return POENJEOCIAO;
		}
		return new EGNGCKGOLJB(OFDAEJFMPBG, EMIODLNLOAI, POENJEOCIAO.HLBEMDFFEFE, POENJEOCIAO.BJHIGAPDGBP, POENJEOCIAO.ALPBFMIOKNP);
	}

	private bool HJEKPEIKLON(int BGDOLMNJGOA, LCBANOFJPJE KMGKMBGJOCK, out EGNGCKGOLJB LBAGFFMFJLC)
	{
		LBAGFFMFJLC = default;
		if (BGDOLMNJGOA < 0 || KMGKMBGJOCK == LCBANOFJPJE.None || !PCLDBKKJPII.JOLPNEKAHIL(BGDOLMNJGOA, out var GLMHFKJLMDP) || !HDIKOLFDLGJ.KKHGBCFMDOI(BGDOLMNJGOA, out var MJCKAFAFJCH) || MJCKAFAFJCH.OMPKIALFHKL != GLMHFKJLMDP || MJCKAFAFJCH.PPPBHNNFAHA == 0L || !MJCKAFAFJCH.NGHAKBKGOLE(KMGKMBGJOCK, out var MJCKAFAFJCH2))
		{
			return false;
		}
		LBAGFFMFJLC = new EGNGCKGOLJB(IIMIJKPMDCF.ExclusiveWeaponBag, (int)KMGKMBGJOCK, MJCKAFAFJCH2.HLBEMDFFEFE, GLMHFKJLMDP, (ulong)MJCKAFAFJCH.PPPBHNNFAHA);
		return true;
	}

	private static bool GJCCMMNAADC(EGNGCKGOLJB MNJMOCFIIIE, EKOFJMJNECE IEELGIJIDAL)
	{
		if (IEELGIJIDAL.ENADOCEEBKN == AEMMAGNNCEO.Weapon && IEELGIJIDAL.BCMMAKBMAKL == MEIPFEEBMBE.Ammo)
		{
			return OOJHJOOEOGN.JKICELBNAPJ(MNJMOCFIIIE.HLBEMDFFEFE);
		}
		return false;
	}

	public FMKAKHAGAKA(MNIPMAJMEDJ OOBAGENFGBB, BOCDOFLIAII DAOMEEDMMHG, JJCICNFLNMA OPLFIBFFBJF, ALAOFCJOEMH FCEHMEHHHBA, ADJCDLBBFLM HHHLOOEHIOI, DGAFOAFEAEH NABFKOOIJNK)
	{
		HDIKOLFDLGJ = OOBAGENFGBB;
		PCLDBKKJPII = DAOMEEDMMHG;
		LOLJKJMAKMM = OPLFIBFFBJF;
		HFOPLCOEOAL = FCEHMEHHHBA ?? throw new ArgumentNullException("positionMapper");
		JLPGGDEEOLO = HHHLOOEHIOI ?? throw new ArgumentNullException("stateTransactions");
		PACMBCLHJKP = NABFKOOIJNK ?? throw new ArgumentNullException("stateProjection");
	}

	private bool PDIDEBFIDGL(int BGDOLMNJGOA, HIHIFAFGBPG HCHHAPOMAHK)
	{
		if (HCHHAPOMAHK.AFFJPPPMDLD && HCHHAPOMAHK.FJLPDJOIEAI > 0 && HDIKOLFDLGJ.MNHLJHAFPFC(BGDOLMNJGOA, MEIPFEEBMBE.Magazine, out var OEDJAIAEONJ) && OEDJAIAEONJ.AFFJPPPMDLD && OEDJAIAEONJ.FJLPDJOIEAI == HCHHAPOMAHK.FJLPDJOIEAI && OEDJAIAEONJ.KOKKEMABOMA == HCHHAPOMAHK.KOKKEMABOMA)
		{
			return OEDJAIAEONJ.INBEPFFJIJG == HCHHAPOMAHK.INBEPFFJIJG;
		}
		return false;
	}

	public bool OGLBNJGILNA(AEMMAGNNCEO IMJEPJKHLDA, int FBGBLGMJDKI, EKOFJMJNECE IEELGIJIDAL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!BHFOKKABOEF(IMJEPJKHLDA, FBGBLGMJDKI, out var LBAGFFMFJLC))
		{
			return false;
		}
		AEMMAGNNCEO aEMMAGNNCEO = IEELGIJIDAL.ENADOCEEBKN;
		if (aEMMAGNNCEO == AEMMAGNNCEO.QuickBar)
		{
			return ALOCCLPNOMG(LBAGFFMFJLC, IEELGIJIDAL, JJKNCOLEFOO);
		}
		if (KLADHIDBINE(IEELGIJIDAL))
		{
			return false;
		}
		if (MGPIMLGJCEM(IEELGIJIDAL))
		{
			return EPIMOIFEGPH(LBAGFFMFJLC, IEELGIJIDAL.ENADOCEEBKN, JJKNCOLEFOO);
		}
		if (GJCCMMNAADC(LBAGFFMFJLC, IEELGIJIDAL))
		{
			return HAPFNKJCCGA(LBAGFFMFJLC, IEELGIJIDAL, JJKNCOLEFOO);
		}
		if (!APLFLMKLBHG(LBAGFFMFJLC, IEELGIJIDAL, out var FAMFIJKJMEL))
		{
			return false;
		}
		if (IEELGIJIDAL.ENADOCEEBKN == AEMMAGNNCEO.Weapon && PABELFHAFMA.GKCIBCALDKA(IEELGIJIDAL.BCMMAKBMAKL))
		{
			if (IEELGIJIDAL.BCMMAKBMAKL == MEIPFEEBMBE.Magazine)
			{
				return EPFGKKPFKAJ(IEELGIJIDAL.DMPHBCMIKDG, FAMFIJKJMEL, JJKNCOLEFOO);
			}
			return JDPJKECBMMN(FAMFIJKJMEL, JJKNCOLEFOO);
		}
		if (!FAMFIJKJMEL.AFKJBAFMCGL)
		{
			return LLHDOCMMPBF(FAMFIJKJMEL, JJKNCOLEFOO);
		}
		return true;
	}

	private bool HOLBBMHMOKE(HIHIFAFGBPG HCHHAPOMAHK, out EGNGCKGOLJB LBAGFFMFJLC)
	{
		LBAGFFMFJLC = default;
		if (!OOJHJOOEOGN.JKICELBNAPJ(HCHHAPOMAHK))
		{
			return false;
		}
		if (HCHHAPOMAHK.JFDBEBMJNEE >= 0 && LIHLBPMPJEO(HCHHAPOMAHK, out LBAGFFMFJLC))
		{
			return true;
		}
		if (HCHHAPOMAHK.FJLPDJOIEAI > 0 && CECFBJIPPEI(HCHHAPOMAHK, out LBAGFFMFJLC))
		{
			return true;
		}
		if (HCHHAPOMAHK.FJLPDJOIEAI > 0 && MPGHJHNAKGI(HCHHAPOMAHK, out LBAGFFMFJLC))
		{
			return true;
		}
		if (!BPEIBDEHOAD(HCHHAPOMAHK, IFMPPNOEGIK.Backpack, out LBAGFFMFJLC) && !BPEIBDEHOAD(HCHHAPOMAHK, IFMPPNOEGIK.SafeBox, out LBAGFFMFJLC))
		{
			return FBAIIKNLCNI(HCHHAPOMAHK, out LBAGFFMFJLC);
		}
		return true;
	}

	private static bool OAFLIAJLKKK(MBIMBJGPBPH GCBOGPLLFPH, AEMMAGNNCEO IMJEPJKHLDA, AEMMAGNNCEO IEELGIJIDAL)
	{
		switch (GCBOGPLLFPH)
		{
		case MBIMBJGPBPH.InstallWeaponPlugin:
		case MBIMBJGPBPH.ReplaceWeaponPlugin:
			if (IMJEPJKHLDA != AEMMAGNNCEO.WeaponPlugin)
			{
				return IEELGIJIDAL == AEMMAGNNCEO.WeaponPlugin;
			}
			return false;
		case MBIMBJGPBPH.UnloadWeaponPlugin:
			if (IMJEPJKHLDA == AEMMAGNNCEO.WeaponPlugin)
			{
				return IEELGIJIDAL != AEMMAGNNCEO.WeaponPlugin;
			}
			return false;
		case MBIMBJGPBPH.TransferWeaponPlugin:
			if (IMJEPJKHLDA == AEMMAGNNCEO.WeaponPlugin)
			{
				return IEELGIJIDAL == AEMMAGNNCEO.WeaponPlugin;
			}
			return false;
		default:
			return false;
		}
	}

	private bool HKOIALCKGNJ(AEMMAGNNCEO IMJEPJKHLDA, int FBGBLGMJDKI, int FPMDDOFEMNJ, int NIEOJGPLBOD, out DHFEKIODDAO FAMFIJKJMEL)
	{
		FAMFIJKJMEL = default;
		if (!EOAKIMPBEML(IMJEPJKHLDA, FBGBLGMJDKI, FPMDDOFEMNJ, NIEOJGPLBOD, out var MNJMOCFIIIE, out var POENJEOCIAO))
		{
			return false;
		}
		FAMFIJKJMEL = GLFLFHGJLNM(MNJMOCFIIIE, POENJEOCIAO, NIEOJGPLBOD);
		return true;
	}

	private bool OCKJHDHGGKO(int BGDOLMNJGOA, HIHIFAFGBPG HCHHAPOMAHK, int FPMDDOFEMNJ, out DHFEKIODDAO FAMFIJKJMEL, out MEIPFEEBMBE KMGKMBGJOCK)
	{
		return OCKJHDHGGKO(BGDOLMNJGOA, HCHHAPOMAHK, new EKOFJMJNECE
		{
			ENADOCEEBKN = AEMMAGNNCEO.MainBag,
			DMPHBCMIKDG = FPMDDOFEMNJ
		}, out FAMFIJKJMEL, out KMGKMBGJOCK);
	}

	private void AIECBIAIJCI(JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA CJEEBPIAIHK)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/&& /*Error near IL_0004: Stack underflow*/>= /*Error near IL_0004: Stack underflow*/)
		{
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error near IL_0006: Unknown opcode: 0xE8*/;
			}
			if (/*Error near IL_005e: Stack underflow*/ > /*Error near IL_005e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_005e: Unknown opcode: 0xF2*/;
		}
		if (/*Error near IL_001e: Stack underflow*/ <= /*Error near IL_001e: Stack underflow*/)
		{
			if (/*Error near IL_0020: Stack underflow*/ <= /*Error near IL_0020: Stack underflow*/)
			{
				/*Error near IL_0020: Unknown opcode: 0xE7*/;
			}
			if (/*Error near IL_007b: Stack underflow*/ > /*Error near IL_007b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_007b: Unknown opcode: 0xE2*/;
		}
		_ = ((uint[])/*Error near IL_0058: Stack underflow*/)[/*Error near IL_0058: Stack underflow*/];
		/*Error near IL_0058: Invalid field token*/;
	}

	private bool IOLLJIABFAP(int BGDOLMNJGOA, DHFEKIODDAO FAMFIJKJMEL, out List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> LGOIBFJOLFH)
	{
		HIHIFAFGBPG eKACHFBBMIP = PCLDBKKJPII.NGOCFBCBFBJ(FAMFIJKJMEL.JIGEFNHJBBE.BBIPLPPPFFN);
		int cAEGKOGMAJH = ((FAMFIJKJMEL.KHCFIGIJBHG.NLCEOGLCJCH == IIMIJKPMDCF.PlayerBag) ? ((int)FAMFIJKJMEL.KHCFIGIJBHG.DMPHBCMIKDG) : (-1));
		if (!DHPJCMIMIPA(BGDOLMNJGOA, eKACHFBBMIP, cAEGKOGMAJH, out LGOIBFJOLFH))
		{
			return false;
		}
		LGOIBFJOLFH.Add(CIFDILNLOBL(FAMFIJKJMEL.JIGEFNHJBBE, FAMFIJKJMEL.KHCFIGIJBHG));
		return true;
	}

	private int OELEMHADCOB()
	{
		List<HIHIFAFGBPG> list = HDIKOLFDLGJ.JBDADLICLPB();
		for (int i = 0; i < list.Count; i++)
		{
			if (!list.get_Item(i).AFFJPPPMDLD || list.get_Item(i).DCNCKLOKFJM == JCGNEDCDKPI.Empty)
			{
				return i;
			}
		}
		return -1;
	}

	public bool NMLPFEIAKBD(int PJIBKBDENMB, MEIPFEEBMBE AGFPNGJLDJN, HIHIFAFGBPG HCHHAPOMAHK, EKOFJMJNECE IEELGIJIDAL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!PABELFHAFMA.GKCIBCALDKA(AGFPNGJLDJN) || IEELGIJIDAL.ENADOCEEBKN != AEMMAGNNCEO.Weapon || !PABELFHAFMA.GKCIBCALDKA(IEELGIJIDAL.BCMMAKBMAKL) || PJIBKBDENMB == IEELGIJIDAL.DMPHBCMIKDG || !HDIKOLFDLGJ.MNHLJHAFPFC(PJIBKBDENMB, AGFPNGJLDJN, out var OEDJAIAEONJ) || !OEDJAIAEONJ.AFFJPPPMDLD || OEDJAIAEONJ.KOKKEMABOMA != HCHHAPOMAHK.KOKKEMABOMA || (HCHHAPOMAHK.FJLPDJOIEAI > 0 && OEDJAIAEONJ.FJLPDJOIEAI != HCHHAPOMAHK.FJLPDJOIEAI) || !GCMENNJGKGC(IFMPPNOEGIK.Weapon, PJIBKBDENMB, (int)AGFPNGJLDJN, OEDJAIAEONJ, out var LBAGFFMFJLC) || !POGBEPLAJKF(IEELGIJIDAL, out var LBAGFFMFJLC2))
		{
			return false;
		}
		IHGIMAJPBGG(LBAGFFMFJLC, LBAGFFMFJLC2, out var FEJNILNCPEL, out var BHPNAHLMIHE);
		DHFEKIODDAO fAMFIJKJMEL = new DHFEKIODDAO(FEJNILNCPEL, BHPNAHLMIHE, OEDJAIAEONJ);
		return JDPJKECBMMN(fAMFIJKJMEL, JJKNCOLEFOO);
	}

	private bool FEIMKAJNJKM(EGNGCKGOLJB MNJMOCFIIIE, int FPMDDOFEMNJ, out DHFEKIODDAO FAMFIJKJMEL)
	{
		return OCKJHDHGGKO(MNJMOCFIIIE, new EKOFJMJNECE
		{
			ENADOCEEBKN = AEMMAGNNCEO.MainBag,
			DMPHBCMIKDG = FPMDDOFEMNJ
		}, out FAMFIJKJMEL);
	}

	private void BOPMJAMKAFC(EGNGCKGOLJB MNJMOCFIIIE, EGNGCKGOLJB POENJEOCIAO, int MNKENMOJKFI, bool OIHILOGMFIN, List<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> CKFJGBKGIFF, ref HIHIFAFGBPG CDKPBIMLLOE)
	{
		BOPMJAMKAFC(MNJMOCFIIIE, POENJEOCIAO, MNKENMOJKFI, OIHILOGMFIN, CKFJGBKGIFF, 0, ref CDKPBIMLLOE);
	}

	private bool CEBEMPLIEEI(EGNGCKGOLJB MNJMOCFIIIE, out EGNGCKGOLJB POENJEOCIAO, out AEMMAGNNCEO PJKCECCNPDC, out int JGGMAHLCOOM)
	{
		POENJEOCIAO = default;
		PJKCECCNPDC = AEMMAGNNCEO.None;
		JGGMAHLCOOM = -1;
		switch (MNJMOCFIIIE.LIBJANMBNBE)
		{
		case IIMIJKPMDCF.PlayerBag:
			PJKCECCNPDC = AEMMAGNNCEO.MainBag;
			JGGMAHLCOOM = LOPPKMKPOPD(IFMPPNOEGIK.Backpack);
			if (JGGMAHLCOOM >= 0)
			{
				return GCMENNJGKGC(IFMPPNOEGIK.Backpack, JGGMAHLCOOM, 0, HIHIFAFGBPG.KCACOICILOO, out POENJEOCIAO);
			}
			return false;
		case IIMIJKPMDCF.PlayerLockBag:
			PJKCECCNPDC = AEMMAGNNCEO.SafeBox;
			JGGMAHLCOOM = LOPPKMKPOPD(IFMPPNOEGIK.SafeBox);
			if (JGGMAHLCOOM >= 0)
			{
				return GCMENNJGKGC(IFMPPNOEGIK.SafeBox, JGGMAHLCOOM, 0, HIHIFAFGBPG.KCACOICILOO, out POENJEOCIAO);
			}
			return false;
		case IIMIJKPMDCF.InteractBag:
			PJKCECCNPDC = AEMMAGNNCEO.TempBag;
			JGGMAHLCOOM = OELEMHADCOB();
			if (JGGMAHLCOOM < 0)
			{
				return false;
			}
			POENJEOCIAO = new EGNGCKGOLJB(IIMIJKPMDCF.InteractBag, JGGMAHLCOOM, HIHIFAFGBPG.KCACOICILOO, MNJMOCFIIIE.BJHIGAPDGBP, 0uL);
			return true;
		default:
			return false;
		}
	}

	private bool MGOAHICIBKD(JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA CCOKOGCJIDF, out IKLFLDNFNEF JDIGAJCKKAI)
	{
		JDIGAJCKKAI = default;
		if (CCOKOGCJIDF == null || CCOKOGCJIDF.DMPHBCMIKDG < 0)
		{
			return false;
		}
		int num = (int)CCOKOGCJIDF.DMPHBCMIKDG;
		EKOFJMJNECE eKOFJMJNECE = EKOFJMJNECE.GBAGCEGMLIF;
		HIHIFAFGBPG OEDJAIAEONJ = HIHIFAFGBPG.KCACOICILOO;
		switch (CCOKOGCJIDF.NLCEOGLCJCH)
		{
		case IIMIJKPMDCF.PlayerBag:
			eKOFJMJNECE = new EKOFJMJNECE
			{
				ENADOCEEBKN = AEMMAGNNCEO.MainBag,
				DMPHBCMIKDG = num
			};
			OEDJAIAEONJ = HDIKOLFDLGJ.KEEPONPOBJE(num);
			break;
		case IIMIJKPMDCF.PlayerLockBag:
			eKOFJMJNECE = new EKOFJMJNECE
			{
				ENADOCEEBKN = AEMMAGNNCEO.SafeBox,
				DMPHBCMIKDG = num
			};
			OEDJAIAEONJ = HDIKOLFDLGJ.MMJDABKIFDE(num);
			break;
		case IIMIJKPMDCF.InteractBag:
			eKOFJMJNECE = new EKOFJMJNECE
			{
				ENADOCEEBKN = AEMMAGNNCEO.TempBag,
				DMPHBCMIKDG = num
			};
			OEDJAIAEONJ = HDIKOLFDLGJ.DFICFNPOFCB(num);
			break;
		case IIMIJKPMDCF.PlayerHotbar:
			eKOFJMJNECE = new EKOFJMJNECE
			{
				ENADOCEEBKN = AEMMAGNNCEO.QuickBar,
				DMPHBCMIKDG = num
			};
			HDIKOLFDLGJ.AGBGKLKLNHB(num, out OEDJAIAEONJ);
			break;
		default:
			return false;
		}
		JDIGAJCKKAI = new IKLFLDNFNEF(eKOFJMJNECE, NNECEICMGNO: true, OEDJAIAEONJ);
		return true;
	}

	private static bool MLFIILCEAFA(EKOFJMJNECE IEELGIJIDAL)
	{
		if (IEELGIJIDAL.ENADOCEEBKN == AEMMAGNNCEO.Weapon && IEELGIJIDAL.BCMMAKBMAKL == MEIPFEEBMBE.Ammo)
		{
			return IEELGIJIDAL.DMPHBCMIKDG >= 0;
		}
		return false;
	}

	private static bool LBIGAINNMMI(HIHIFAFGBPG OEDJAIAEONJ, out int EMIODLNLOAI)
	{
		EMIODLNLOAI = -1;
		if (!OEDJAIAEONJ.AFFJPPPMDLD || !HPDLAPLJAAE.ILMOFNHLDAB(OEDJAIAEONJ.KOKKEMABOMA, out var CGIPCBMGCGC) || CGIPCBMGCGC == 0)
		{
			return false;
		}
		CEOHFCPIPCK dataById = LKPKEOCIFAI.HPIIFCLODME.GetDataById(CGIPCBMGCGC);
		if (dataById == null)
		{
			return false;
		}
		EMIODLNLOAI = int.Parse(dataById.HMAMJFBDMBD) - 1;
		return true;
	}

	private bool PKJCHKNMCDF(JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA FEJNILNCPEL, JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA BHPNAHLMIHE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ADNIPAIOCHP CS_0024_003C_003E8__locals8 = new ADNIPAIOCHP();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.callback = JJKNCOLEFOO;
		if (FEJNILNCPEL == null || BHPNAHLMIHE == null)
		{
			return false;
		}
		JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA fEJNILNCPEL = PCNCDBKIGKE(FEJNILNCPEL);
		JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA bHPNAHLMIHE = PCNCDBKIGKE(BHPNAHLMIHE);
		FPMEMJGMAJF jJKNCOLEFOO = CS_0024_003C_003E8__locals8.callback;
		if (HIFEDOILPHH(fEJNILNCPEL, bHPNAHLMIHE, out CS_0024_003C_003E8__locals8.itemId))
		{
			jJKNCOLEFOO = (int errorCode) =>
			{
				if (errorCode == -1000001)
				{
					CS_0024_003C_003E8__locals8._003C_003E4__this.LOLJKJMAKMM?.OLHMOPNGLOC(CS_0024_003C_003E8__locals8._003C_003E4__this.HDIKOLFDLGJ, CS_0024_003C_003E8__locals8.itemId);
				}
				CS_0024_003C_003E8__locals8.callback?.Invoke(errorCode);
			};
		}
		jJKNCOLEFOO = BOMJJBJMGJB(new JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK[1] { CIFDILNLOBL(fEJNILNCPEL, bHPNAHLMIHE) }, jJKNCOLEFOO);
		return IFDFPIGHBAG.LBNEBCGOFEG<PIBMKIHOMKK>()?.FEFCMDCNIAL(fEJNILNCPEL, bHPNAHLMIHE, jJKNCOLEFOO).KACFPBGMEPG() ?? false;
	}

	private static ushort CJOJFLCFGBD(bool DMABCFMOFHP)
	{
		if (!DMABCFMOFHP)
		{
			return 0;
		}
		return 1;
	}

	private bool APFFIIGPBCN(int BGDOLMNJGOA, out uint AFGIIBLMMGI, out int LMLEKCDDHDC)
	{
		return DCHKBOEKEEF.BIIDHNMIEIL(HDIKOLFDLGJ, BGDOLMNJGOA, out AFGIIBLMMGI, out LMLEKCDDHDC);
	}

	private static HIHIFAFGBPG HADLOGGFKOB(HIHIFAFGBPG OICOHDOLLEI, HIHIFAFGBPG HCHHAPOMAHK)
	{
		HIHIFAFGBPG result = OICOHDOLLEI;
		result.INBEPFFJIJG += Math.Min(HCHHAPOMAHK.INBEPFFJIJG, KJGNOAMFAMA(OICOHDOLLEI));
		return result;
	}

	private static bool NAKLBJLMHBL(IIMIJKPMDCF LIJEIJNMLDH, out AEMMAGNNCEO FJDBBIIGJGH)
	{
		switch (LIJEIJNMLDH)
		{
		case IIMIJKPMDCF.PlayerBag:
		case IIMIJKPMDCF.PlayerLockBag:
			FJDBBIIGJGH = AEMMAGNNCEO.TempBag;
			return true;
		case IIMIJKPMDCF.InteractBag:
			FJDBBIIGJGH = AEMMAGNNCEO.MainBag;
			return true;
		default:
			FJDBBIIGJGH = AEMMAGNNCEO.None;
			return false;
		}
	}

	private EGNGCKGOLJB AJNKGKMIMJE(EGNGCKGOLJB LBAGFFMFJLC, int BGDOLMNJGOA)
	{
		HIHIFAFGBPG oEDJAIAEONJ = LBAGFFMFJLC.HLBEMDFFEFE;
		if (!MDHNEMBFMAB(oEDJAIAEONJ) || !APFFIIGPBCN(BGDOLMNJGOA, out var AFGIIBLMMGI, out var LMLEKCDDHDC))
		{
			return LBAGFFMFJLC;
		}
		if (LMLEKCDDHDC <= 0)
		{
			oEDJAIAEONJ.INBEPFFJIJG = 0;
			return new EGNGCKGOLJB(LBAGFFMFJLC.LIBJANMBNBE, LBAGFFMFJLC.DMPHBCMIKDG, oEDJAIAEONJ, LBAGFFMFJLC.BJHIGAPDGBP, 0uL);
		}
		if (AFGIIBLMMGI != oEDJAIAEONJ.KOKKEMABOMA)
		{
			return LBAGFFMFJLC;
		}
		oEDJAIAEONJ.INBEPFFJIJG = LMLEKCDDHDC;
		return new EGNGCKGOLJB(LBAGFFMFJLC.LIBJANMBNBE, LBAGFFMFJLC.DMPHBCMIKDG, oEDJAIAEONJ, LBAGFFMFJLC.BJHIGAPDGBP, 0uL);
	}

	private bool PHKHNMFILHF(EGNGCKGOLJB MNJMOCFIIIE, out EGNGCKGOLJB LBAGFFMFJLC)
	{
		LBAGFFMFJLC = default;
		if (!OOJHJOOEOGN.JKICELBNAPJ(MNJMOCFIIIE.HLBEMDFFEFE))
		{
			return false;
		}
		switch (MNJMOCFIIIE.LIBJANMBNBE)
		{
		case IIMIJKPMDCF.PlayerBag:
			if (GCMENNJGKGC(IFMPPNOEGIK.Backpack, MNJMOCFIIIE.DMPHBCMIKDG, 0, HDIKOLFDLGJ.KEEPONPOBJE(MNJMOCFIIIE.DMPHBCMIKDG), out LBAGFFMFJLC))
			{
				return JOEFJCHHMFL(LBAGFFMFJLC.HLBEMDFFEFE, MNJMOCFIIIE.HLBEMDFFEFE);
			}
			return false;
		case IIMIJKPMDCF.PlayerLockBag:
			if (GCMENNJGKGC(IFMPPNOEGIK.SafeBox, MNJMOCFIIIE.DMPHBCMIKDG, 0, HDIKOLFDLGJ.MMJDABKIFDE(MNJMOCFIIIE.DMPHBCMIKDG), out LBAGFFMFJLC))
			{
				return JOEFJCHHMFL(LBAGFFMFJLC.HLBEMDFFEFE, MNJMOCFIIIE.HLBEMDFFEFE);
			}
			return false;
		case IIMIJKPMDCF.InteractBag:
			if (CBCFBOANBBP(MNJMOCFIIIE.DMPHBCMIKDG, out LBAGFFMFJLC))
			{
				return JOEFJCHHMFL(LBAGFFMFJLC.HLBEMDFFEFE, MNJMOCFIIIE.HLBEMDFFEFE);
			}
			return false;
		default:
			return HOLBBMHMOKE(MNJMOCFIIIE.HLBEMDFFEFE, out LBAGFFMFJLC);
		}
	}

	public NJEDNGHNLKB GAHKIJNJMED(HIHIFAFGBPG OEDJAIAEONJ, IIMIJKPMDCF OFDAEJFMPBG = IIMIJKPMDCF.PlayerBag)
	{
		if (!OEDJAIAEONJ.AFFJPPPMDLD)
		{
			return null;
		}
		NJEDNGHNLKB nJEDNGHNLKB = new NJEDNGHNLKB
		{
			LPPNHNIELOA = OEDJAIAEONJ.KOKKEMABOMA,
			PLOJGEPEHHL = OEDJAIAEONJ.INBEPFFJIJG,
			MEGFONCMLPG = (ulong)OEDJAIAEONJ.FJLPDJOIEAI
		};
		IAAJGLFANLG(OEDJAIAEONJ, OFDAEJFMPBG, nJEDNGHNLKB);
		return nJEDNGHNLKB;
	}

	private bool HKAOOHHNHMI(HIHIFAFGBPG HCHHAPOMAHK, EKOFJMJNECE IEELGIJIDAL, out EGNGCKGOLJB LBAGFFMFJLC)
	{
		LBAGFFMFJLC = default;
		if (!HCHHAPOMAHK.AFFJPPPMDLD)
		{
			return false;
		}
		return IEELGIJIDAL.ENADOCEEBKN switch
		{
			AEMMAGNNCEO.MainBag => ECOFOGJBBEN(IFMPPNOEGIK.Backpack, HCHHAPOMAHK, IEELGIJIDAL.DMPHBCMIKDG, out LBAGFFMFJLC), 
			AEMMAGNNCEO.SafeBox => ECOFOGJBBEN(IFMPPNOEGIK.SafeBox, HCHHAPOMAHK, IEELGIJIDAL.DMPHBCMIKDG, out LBAGFFMFJLC), 
			AEMMAGNNCEO.TempBag => BHONIFOOKGK(HCHHAPOMAHK, IEELGIJIDAL.DMPHBCMIKDG, out LBAGFFMFJLC), 
			AEMMAGNNCEO.Equipment => HAMDAKAGMNE(IEELGIJIDAL.DMPHBCMIKDG, out LBAGFFMFJLC), 
			AEMMAGNNCEO.Weapon => POGBEPLAJKF(IEELGIJIDAL, out LBAGFFMFJLC), 
			_ => false, 
		};
	}

	private bool CBPDLKMIBKN(EGNGCKGOLJB MNJMOCFIIIE, FPMEMJGMAJF JJKNCOLEFOO)
	{
		if (EJABOIIGINE(MNJMOCFIIIE, out var CKFJGBKGIFF))
		{
			return JLMHIBELCIG(CKFJGBKGIFF, JJKNCOLEFOO);
		}
		return false;
	}

	private bool CMPHMKFCEFG(HIHIFAFGBPG OKKIHFKEMHE, out EGNGCKGOLJB LBAGFFMFJLC)
	{
		LBAGFFMFJLC = default;
		if (!OKKIHFKEMHE.AFFJPPPMDLD || !HDIKOLFDLGJ.DENFFFGGLFF(OKKIHFKEMHE.FJLPDJOIEAI, out var CHKEMPKIOCP, out var MFKPKHGPOCK) || CHKEMPKIOCP != IFMPPNOEGIK.Backpack)
		{
			return false;
		}
		HIHIFAFGBPG oEDJAIAEONJ = HDIKOLFDLGJ.KEEPONPOBJE(MFKPKHGPOCK);
		if (oEDJAIAEONJ.AFFJPPPMDLD && oEDJAIAEONJ.FJLPDJOIEAI == OKKIHFKEMHE.FJLPDJOIEAI)
		{
			return GCMENNJGKGC(IFMPPNOEGIK.Backpack, MFKPKHGPOCK, 0, oEDJAIAEONJ, out LBAGFFMFJLC);
		}
		return false;
	}

	private static void BLDLPNKFANG(JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA CJEEBPIAIHK, JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA FAGMGGJEEDO, Dictionary<(IIMIJKPMDCF, uint, uint), JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA> FBEPNMGECPC)
	{
		if (CJEEBPIAIHK != null && (CJEEBPIAIHK.NLCEOGLCJCH == IIMIJKPMDCF.EquipBag || CJEEBPIAIHK.NLCEOGLCJCH == IIMIJKPMDCF.ModBag || CJEEBPIAIHK.NLCEOGLCJCH == IIMIJKPMDCF.ExclusiveWeaponBag) && (CJEEBPIAIHK.NLCEOGLCJCH != IIMIJKPMDCF.EquipBag || CJEEBPIAIHK.BJHIGAPDGBP == 0) && (CJEEBPIAIHK.NLCEOGLCJCH != IIMIJKPMDCF.ModBag || (!OOJHJOOEOGN.HLJCNGGINLH(CJEEBPIAIHK.BBIPLPPPFFN?.LPPNHNIELOA ?? 0) && !OOJHJOOEOGN.HLJCNGGINLH(FAGMGGJEEDO?.BBIPLPPPFFN?.LPPNHNIELOA ?? 0))))
		{
			FBEPNMGECPC.set_Item((CJEEBPIAIHK.NLCEOGLCJCH, CJEEBPIAIHK.BJHIGAPDGBP, CJEEBPIAIHK.DMPHBCMIKDG), CJEEBPIAIHK);
		}
	}

	private bool BOPILEMLDEO(EGNGCKGOLJB MNJMOCFIIIE, EKOFJMJNECE IEELGIJIDAL, out DHFEKIODDAO FAMFIJKJMEL)
	{
		FAMFIJKJMEL = default;
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(MNJMOCFIIIE.HLBEMDFFEFE.KOKKEMABOMA);
		if (dataById == null || dataById.GJFCJGGJDFM == 0 || IEELGIJIDAL.DMPHBCMIKDG < 0 || IEELGIJIDAL.DMPHBCMIKDG >= HDIKOLFDLGJ.LCCIKPOOPAF())
		{
			return false;
		}
		return DLGHBPDDAAC(MNJMOCFIIIE, IEELGIJIDAL, out FAMFIJKJMEL);
	}

	private JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA LMJOGGIOBJB(EGNGCKGOLJB POENJEOCIAO, uint KHMDFGMAGBG)
	{
		HIHIFAFGBPG hIHIFAFGBPG = POENJEOCIAO.HLBEMDFFEFE;
		NJEDNGHNLKB nJEDNGHNLKB = new NJEDNGHNLKB
		{
			LPPNHNIELOA = hIHIFAFGBPG.KOKKEMABOMA,
			PLOJGEPEHHL = hIHIFAFGBPG.INBEPFFJIJG,
			MEGFONCMLPG = (ulong)hIHIFAFGBPG.FJLPDJOIEAI
		};
		MBOFAAMLEDF mBOFAAMLEDF = new MBOFAAMLEDF
		{
			FGJNLDPGLHB = CIGDPGPEGAN(hIHIFAFGBPG.GOGJIKLCEGG, hIHIFAFGBPG.BKBLEEBPCHI),
			ODKBLGEPPDD = CIGDPGPEGAN(hIHIFAFGBPG.FDPOEANBGEB, hIHIFAFGBPG.BJAIEDGGCDM)
		};
		mBOFAAMLEDF.PNJDHEGNJDL.Add(KHMDFGMAGBG);
		nJEDNGHNLKB.NMKNFHAPBBA = mBOFAAMLEDF;
		return new JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA
		{
			NLCEOGLCJCH = POENJEOCIAO.LIBJANMBNBE,
			BJHIGAPDGBP = POENJEOCIAO.BJHIGAPDGBP,
			DMPHBCMIKDG = ((POENJEOCIAO.DMPHBCMIKDG >= 0) ? ((uint)POENJEOCIAO.DMPHBCMIKDG) : 0u),
			BBIPLPPPFFN = nJEDNGHNLKB
		};
	}

	private static bool JOEFJCHHMFL(HIHIFAFGBPG OEDJAIAEONJ, HIHIFAFGBPG HCHHAPOMAHK)
	{
		if (!OEDJAIAEONJ.AFFJPPPMDLD || !HCHHAPOMAHK.AFFJPPPMDLD || OEDJAIAEONJ.KOKKEMABOMA != HCHHAPOMAHK.KOKKEMABOMA)
		{
			return false;
		}
		if (HCHHAPOMAHK.FJLPDJOIEAI <= 0)
		{
			return OEDJAIAEONJ.INBEPFFJIJG == HCHHAPOMAHK.INBEPFFJIJG;
		}
		return OEDJAIAEONJ.FJLPDJOIEAI == HCHHAPOMAHK.FJLPDJOIEAI;
	}

	public bool HBEGJABMAOG(int BGDOLMNJGOA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!MDEKNDPCLJK(BGDOLMNJGOA, out var LCEDGKBNKBA))
		{
			JJKNCOLEFOO?.Invoke(-10008);
			return false;
		}
		return CDOOFDINDDM(LCEDGKBNKBA.FJLPDJOIEAI, LCEDGKBNKBA.INBEPFFJIJG, 0u, JJKNCOLEFOO) != 0;
	}

	private JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA PCNCDBKIGKE(JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA CJEEBPIAIHK)
	{
		if (CJEEBPIAIHK == null)
		{
			return null;
		}
		JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA nHLDMJHKJBA = CJEEBPIAIHK.Clone();
		if (nHLDMJHKJBA.BJHIGAPDGBP != 0)
		{
			return nHLDMJHKJBA;
		}
		if (nHLDMJHKJBA.NLCEOGLCJCH == IIMIJKPMDCF.InteractBag)
		{
			nHLDMJHKJBA.BJHIGAPDGBP = PCLDBKKJPII.HJHMJBEOHGP;
			return nHLDMJHKJBA;
		}
		NDIBBMFJILO(nHLDMJHKJBA);
		return nHLDMJHKJBA;
	}

	private bool PHKHNMFILHF(AEMMAGNNCEO IMJEPJKHLDA, int FBGBLGMJDKI, HIHIFAFGBPG HCHHAPOMAHK, out EGNGCKGOLJB LBAGFFMFJLC)
	{
		LBAGFFMFJLC = default;
		if (!OOJHJOOEOGN.JKICELBNAPJ(HCHHAPOMAHK))
		{
			return false;
		}
		if (IMJEPJKHLDA != AEMMAGNNCEO.None && FBGBLGMJDKI >= 0 && BHFOKKABOEF(IMJEPJKHLDA, FBGBLGMJDKI, out LBAGFFMFJLC) && JOEFJCHHMFL(LBAGFFMFJLC.HLBEMDFFEFE, HCHHAPOMAHK))
		{
			return true;
		}
		return HOLBBMHMOKE(HCHHAPOMAHK, out LBAGFFMFJLC);
	}

	private static bool JEGBFMEECLD(HIHIFAFGBPG OEDJAIAEONJ, IIMIJKPMDCF OFDAEJFMPBG)
	{
		if (OEDJAIAEONJ.MFEDIPDEJIO <= 0 && OEDJAIAEONJ.JJDBINEHHEK <= 0 && OFDAEJFMPBG != IIMIJKPMDCF.EquipBag && OFDAEJFMPBG != IIMIJKPMDCF.ModBag && OFDAEJFMPBG != IIMIJKPMDCF.BulletBag)
		{
			return OOJHJOOEOGN.HLJCNGGINLH(OEDJAIAEONJ);
		}
		return true;
	}
}

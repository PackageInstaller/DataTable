using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.BattleRecorder;
using GF2.Message;
using UnityEngine;

public class LEAHAPGBFFJ : EJGHMOFIPOM, GBGKODMIKAO
{
	[CompilerGenerated]
	private sealed class OGKGICJNOFH
	{
		public LEAHAPGBFFJ _003C_003E4__this;

		public EGBMAKFBMOC snapshotItem;

		internal void PALICILCKLF(IABCJINPGJE core)
		{
			core.NCHAOPMPIGE().MAOLDPLIAMO(core, snapshotItem.IEBJBCIMBDM, snapshotItem.KKKCENBMFKI, snapshotItem.OKDJILPKGKL);
		}

		internal void GHABEOFJDLF(IBNIPDLJNJP snapshotPB)
		{
			_003C_003E4__this.IBALODHIMME(snapshotPB);
			_003C_003E4__this.IGJAOFPNNHD();
			_003C_003E4__this.IBCOJLMIPBO.OIDGFPIENGH((IABCJINPGJE core) =>
			{
				core.NCHAOPMPIGE().MAOLDPLIAMO(core, snapshotItem.IEBJBCIMBDM, snapshotItem.KKKCENBMFKI, snapshotItem.OKDJILPKGKL);
			});
			_003C_003E4__this.IBCOJLMIPBO.PKLCIDMAGMO();
			_003C_003E4__this.HGJIPLMPAOC = false;
			_003C_003E4__this.IOEBDPIJEJC?.Invoke();
			_003C_003E4__this.IOEBDPIJEJC = null;
		}

		internal void DAOCDNKCCAO(IBNIPDLJNJP snapshotPB)
		{
			Singleton<LCKEFILLOCC>.Instance.LDLOOKIHCMO(new HGIEFHMOHPM((IBNIPDLJNJP aJKBHEEDADB) =>
			{
				_003C_003E4__this.IBALODHIMME(aJKBHEEDADB);
				_003C_003E4__this.IGJAOFPNNHD();
				_003C_003E4__this.IBCOJLMIPBO.OIDGFPIENGH((IABCJINPGJE core) =>
				{
					core.NCHAOPMPIGE().MAOLDPLIAMO(core, snapshotItem.IEBJBCIMBDM, snapshotItem.KKKCENBMFKI, snapshotItem.OKDJILPKGKL);
				});
				_003C_003E4__this.IBCOJLMIPBO.PKLCIDMAGMO();
				_003C_003E4__this.HGJIPLMPAOC = false;
				_003C_003E4__this.IOEBDPIJEJC?.Invoke();
				_003C_003E4__this.IOEBDPIJEJC = null;
			}, snapshotPB));
		}

		public OGKGICJNOFH()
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

	private COFKOADEIAK MILIFDHCLGK;

	private FPKJNKJODNN IBCOJLMIPBO;

	private DANHNIGMMNI HOMMHBGMEMF;

	private bool HGJIPLMPAOC;

	private Action IOEBDPIJEJC;

	public void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
		HBAIILIHCID(LBAGFFMFJLC.LEADNIFHFPD as COFKOADEIAK);
	}

	public void OKJBIBAAOOG(NBCOP OBAIPGKGPAH)
	{
		IABCJINPGJE iABCJINPGJE = MILIFDHCLGK.AKKOFPMMLNN;
		iABCJINPGJE.NMMPIBKFIDE(OBAIPGKGPAH);
		NBCOP oBAIPGKGPAH = KMBLEOHDFEL.JOJBONMNLOD(StageSide.Player1);
		iABCJINPGJE.NMMPIBKFIDE(oBAIPGKGPAH);
	}

	public LEAHAPGBFFJ()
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

	public void Release()
	{
	}

	private void IBALODHIMME(IBNIPDLJNJP AJKBHEEDADB)
	{
		HOMMHBGMEMF.FDCHEKJPFDJ(AJKBHEEDADB);
	}

	[CompilerGenerated]
	internal static void LAKOGMEKLDH()
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xF3*/;
	}

	public void NNLJBEHKEOJ(EGBMAKFBMOC CGPBNGADNMA, Action ECEEOMFCHKE)
	{
		OGKGICJNOFH CS_0024_003C_003E8__locals13 = new OGKGICJNOFH();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.snapshotItem = CGPBNGADNMA;
		if (HGJIPLMPAOC)
		{
			Debug.LogError("[Replay] Do not apply snapshot! m_IsRunning = true");
			return;
		}
		HGJIPLMPAOC = true;
		IOEBDPIJEJC = ECEEOMFCHKE;
		IMFHDICFGFH iMFHDICFGFH = new IMFHDICFGFH();
		iMFHDICFGFH.LPGHBBNLIFA(CS_0024_003C_003E8__locals13.snapshotItem, (IBNIPDLJNJP snapshotPB) =>
		{
			Singleton<LCKEFILLOCC>.Instance.LDLOOKIHCMO(new HGIEFHMOHPM((IBNIPDLJNJP aJKBHEEDADB) =>
			{
				CS_0024_003C_003E8__locals13._003C_003E4__this.IBALODHIMME(aJKBHEEDADB);
				CS_0024_003C_003E8__locals13._003C_003E4__this.IGJAOFPNNHD();
				CS_0024_003C_003E8__locals13._003C_003E4__this.IBCOJLMIPBO.OIDGFPIENGH((IABCJINPGJE core) =>
				{
					core.NCHAOPMPIGE().MAOLDPLIAMO(core, CS_0024_003C_003E8__locals13.snapshotItem.IEBJBCIMBDM, CS_0024_003C_003E8__locals13.snapshotItem.KKKCENBMFKI, CS_0024_003C_003E8__locals13.snapshotItem.OKDJILPKGKL);
				});
				CS_0024_003C_003E8__locals13._003C_003E4__this.IBCOJLMIPBO.PKLCIDMAGMO();
				CS_0024_003C_003E8__locals13._003C_003E4__this.HGJIPLMPAOC = false;
				CS_0024_003C_003E8__locals13._003C_003E4__this.IOEBDPIJEJC?.Invoke();
				CS_0024_003C_003E8__locals13._003C_003E4__this.IOEBDPIJEJC = null;
			}, snapshotPB));
		});
		IBCOJLMIPBO.EOFFLOAGNEJ(iMFHDICFGFH);
	}

	private void HBAIILIHCID(COFKOADEIAK HBDENOOILBE)
	{
		MILIFDHCLGK = HBDENOOILBE;
		IBCOJLMIPBO = MILIFDHCLGK.AKKOFPMMLNN;
		MGGFGBMODLB lBAGFFMFJLC = MILIFDHCLGK.EMLACPILNKI() as MGGFGBMODLB;
		HOMMHBGMEMF = new DANHNIGMMNI(lBAGFFMFJLC);
	}

	private void IGJAOFPNNHD()
	{
		BACPBJAAMDE bACPBJAAMDE = Singleton<BACPBJAAMDE>.Instance;
		bACPBJAAMDE.IPKFIHBCGGK();
		bACPBJAAMDE.BDPEEKGNCAP();
		bACPBJAAMDE.KGLBMNBHBCE();
		bACPBJAAMDE.FOCODIFONDK();
		if (Singleton<OGNDAJIEOHA>.Instance.CEBLJALDKEF)
		{
			Singleton<OGNDAJIEOHA>.Instance.CEBLJALDKEF = false;
			Singleton<KOOODOBOGBA>.Instance.GCMPDPMGDHN(7);
			Singleton<MessageSystemEx>.Instance.SendMessage(686u, null);
			LAKOGMEKLDH();
		}
		else
		{
			CriWareAudioController.GACMDMABEHK();
		}
	}
}

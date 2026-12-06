using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AVG3DSystem;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using Lobby.World;
using LogEngine;
using UnityEngine;

public class KGMCKCGNLHH
{
	public enum BMBABILIBMH
	{
		None,
		Plot,
		Dialogue,
		Levels,
		Interaction,
		FurnitureAnima,
		TakePhoto,
		UnlockFurniture,
		OpenDoor
	}

	public enum LJHICHKABBF
	{
		NotAvailable,
		InProgress,
		Completed
	}

	[CompilerGenerated]
	private sealed class APFGIEAHMAO
	{
		public List<uint> completedNodeIDs;

		internal bool LGMHOGBILDP(uint preNodeId)
		{
			return completedNodeIDs.Contains(preNodeId);
		}

		public APFGIEAHMAO()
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
	private sealed class GKNJEHNHKOI
	{
		public List<uint> completedNodeIDs;

		internal bool JLCANOOPJKK(uint preNodeId)
		{
			return completedNodeIDs.Contains(preNodeId);
		}

		public GKNJEHNHKOI()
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
	private sealed class OGFECBHDHKB
	{
		public KGMCKCGNLHH node;

		public BIMHIAPDNGO avg3DMetaData;

		public Action _003C_003E9__1;

		internal void MBCOCDPCMKA()
		{
			AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(avg3DMetaData);
		}

		internal void HKIKMNCAELE()
		{
			if (node.CNLMPCFIHMD.FDDMBOMMIPI == MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH)
			{
				AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(avg3DMetaData);
				return;
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(node.CNLMPCFIHMD.FDDMBOMMIPI, () =>
			{
				AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(avg3DMetaData);
			});
		}

		public OGFECBHDHKB()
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
	private sealed class AEMAAJANDDP
	{
		public Vector3 pos;

		public Vector3 rot;

		public OGFECBHDHKB CS_0024_003C_003E8__locals1;

		public Action _003C_003E9__3;

		internal void JHIKAGIJBFD()
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FJOCHNHAOLH(pos, rot);
			AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(CS_0024_003C_003E8__locals1.avg3DMetaData);
		}

		public AEMAAJANDDP()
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

		internal void KJDOMFCMEMB()
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(CS_0024_003C_003E8__locals1.node.CNLMPCFIHMD.FDDMBOMMIPI, () =>
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FJOCHNHAOLH(pos, rot);
				AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(CS_0024_003C_003E8__locals1.avg3DMetaData);
			});
		}
	}

	[CompilerGenerated]
	private sealed class BACODPCELLL
	{
		public List<uint> result;

		public KGMCKCGNLHH node;

		public Action _003C_003E9__2;

		internal void OHBDMJODJFC()
		{
			if (AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IBLHFEPPAHI.MetaData != null)
			{
				AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IBLHFEPPAHI.MetaData.JAGIHOMJNHF(() =>
				{
					HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(result.get_Item(1));
					Singleton<FBMILMFLJFI>.Instance.NEKNNKFCHEE(dataById);
				});
			}
			AVG3DMainSystem.IMEHFOJFKKB.ALDDGIOOJEO();
		}

		internal void HPNJAHOFHBG()
		{
			HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(result.get_Item(1));
			Singleton<FBMILMFLJFI>.Instance.NEKNNKFCHEE(dataById);
		}

		internal void AMEJJLFOCBG(DNJBEJGCEKM message)
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			JHAHJABMMEK(node);
			Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DFinalEnd, AMEJJLFOCBG);
		}

		public BACODPCELLL()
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

		internal void HCIPBEEBNAM()
		{
			Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DFinalEnd, (DNJBEJGCEKM message) =>
			{
				// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
				JHAHJABMMEK(node);
				Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DFinalEnd, AMEJJLFOCBG);
			});
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(node.JGFKLLAKFCA);
			AVG3DMainSystem.IMEHFOJFKKB.ALDDGIOOJEO();
		}
	}

	[CompilerGenerated]
	private LJHICHKABBF MMAIFGMFCDC__BackingField;

	public List<uint> JMHKANMJGPN = new List<uint>();

	[CompilerGenerated]
	private FABGOFMBMNJ IMEHKFILEPB__BackingField;

	[CompilerGenerated]
	private IPBKBCBBFKC DKOGKEAHNPO__BackingField;

	[CompilerGenerated]
	private uint PEDFKLGKANA__BackingField;

	[CompilerGenerated]
	private BMBABILIBMH JEBOLGKONBE__BackingField;

	[CompilerGenerated]
	private string PFIDMDGMFON__BackingField;

	[CompilerGenerated]
	private uint NHBGEHGGCPB__BackingField;

	[CompilerGenerated]
	private List<uint> ICLFPOMDBKP__BackingField = new List<uint>();

	private IHHBMCADHEK JGFKLLAKFCA;

	[CompilerGenerated]
	private bool MPIHHDKMBFI__BackingField;

	[CompilerGenerated]
	private List<uint> CALADDPDLHM__BackingField = new List<uint>();

	[CompilerGenerated]
	private uint OHEEOBJHPCE__BackingField;

	[CompilerGenerated]
	private bool HJPOFMJMMME__BackingField;

	[CompilerGenerated]
	private IPBGIBFCFKC FEOACMKMOID__BackingField;

	private Dictionary<BMBABILIBMH, Func<KGMCKCGNLHH, bool>> ABLNPOMAGGO = new Dictionary<BMBABILIBMH, Func<KGMCKCGNLHH, bool>>
	{
		{
			BMBABILIBMH.None,
			DCMEBNKEIEL
		},
		{
			BMBABILIBMH.Plot,
			PFLADPFDOJA
		},
		{
			BMBABILIBMH.Dialogue,
			FEIMNKOJIOM
		},
		{
			BMBABILIBMH.Levels,
			NODCMNKDBDG
		},
		{
			BMBABILIBMH.Interaction,
			EKLGOLNNIAC
		},
		{
			BMBABILIBMH.FurnitureAnima,
			GMLHCFILDMH
		},
		{
			BMBABILIBMH.TakePhoto,
			CLJCMBEFKEJ
		},
		{
			BMBABILIBMH.UnlockFurniture,
			EAODIAGDDHD
		},
		{
			BMBABILIBMH.OpenDoor,
			CAJPHDPEHGD
		}
	};

	private Dictionary<BMBABILIBMH, Func<KGMCKCGNLHH, bool>> NJDMHDFHKEJ = new Dictionary<BMBABILIBMH, Func<KGMCKCGNLHH, bool>>
	{
		{
			BMBABILIBMH.None,
			HELOLCEIOJN
		},
		{
			BMBABILIBMH.Plot,
			EKFALFEIHIP
		},
		{
			BMBABILIBMH.Dialogue,
			PMJPHEBDAFA
		},
		{
			BMBABILIBMH.Levels,
			JHAHJABMMEK
		},
		{
			BMBABILIBMH.Interaction,
			INGJPBLMMLB
		},
		{
			BMBABILIBMH.FurnitureAnima,
			JGNHHJPIHOF
		},
		{
			BMBABILIBMH.TakePhoto,
			ABMKOILFDPH
		},
		{
			BMBABILIBMH.UnlockFurniture,
			JKILDGPPHAL
		},
		{
			BMBABILIBMH.OpenDoor,
			EEKKPFBHFEI
		}
	};

	public bool NFPHIGDBHBG => ANOIKEDAKMM.Count == 0;

	public bool JBEKNFMMCIM => JMHKANMJGPN.Count == 0;

	public LJHICHKABBF PFHPKCEANMK
	{
		[CompilerGenerated]
		get
		{
			return MMAIFGMFCDC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MMAIFGMFCDC__BackingField = value;
		}
	}

	public FABGOFMBMNJ INNBNOIPPKJ
	{
		[CompilerGenerated]
		get
		{
			return IMEHKFILEPB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IMEHKFILEPB__BackingField = value;
		}
	}

	public IPBKBCBBFKC CNLMPCFIHMD
	{
		[CompilerGenerated]
		get
		{
			return DKOGKEAHNPO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DKOGKEAHNPO__BackingField = value;
		}
	}

	public uint HLONONMPEDJ
	{
		[CompilerGenerated]
		get
		{
			return PEDFKLGKANA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PEDFKLGKANA__BackingField = value;
		}
	}

	public BMBABILIBMH IHAAMANEKNM
	{
		[CompilerGenerated]
		get
		{
			return JEBOLGKONBE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JEBOLGKONBE__BackingField = value;
		}
	}

	public string EKAKCJAOLPC
	{
		[CompilerGenerated]
		get
		{
			return PFIDMDGMFON__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PFIDMDGMFON__BackingField = value;
		}
	}

	public uint OMLLHNECHED
	{
		[CompilerGenerated]
		get
		{
			return NHBGEHGGCPB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NHBGEHGGCPB__BackingField = value;
		}
	}

	public List<uint> ANOIKEDAKMM
	{
		[CompilerGenerated]
		get
		{
			return ICLFPOMDBKP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ICLFPOMDBKP__BackingField = value;
		}
	}

	public bool PHPJGBJPAHG
	{
		[CompilerGenerated]
		get
		{
			return MPIHHDKMBFI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MPIHHDKMBFI__BackingField = value;
		}
	}

	public List<uint> ECFJFBLICDK
	{
		[CompilerGenerated]
		get
		{
			return CALADDPDLHM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CALADDPDLHM__BackingField = value;
		}
	}

	public uint HGIDIBJHFPF
	{
		[CompilerGenerated]
		get
		{
			return OHEEOBJHPCE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OHEEOBJHPCE__BackingField = value;
		}
	}

	public bool CPJGDLIENFE
	{
		[CompilerGenerated]
		get
		{
			return HJPOFMJMMME__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HJPOFMJMMME__BackingField = value;
		}
	}

	public IPBGIBFCFKC PMIMGMNDPCG
	{
		[CompilerGenerated]
		get
		{
			return FEOACMKMOID__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FEOACMKMOID__BackingField = value;
		}
	}

	public DLEOGHBDLKE AIDIDKCIKEC
	{
		get
		{
			AADILEOKBAK aADILEOKBAK = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.OMOJADDIPLE(OMLLHNECHED);
			if (aADILEOKBAK != null)
			{
				return aADILEOKBAK.PMIMGMNDPCG;
			}
			AFNDNLGEJBF aFNDNLGEJBF = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.BMPKOJIDJHP(OMLLHNECHED);
			if (aFNDNLGEJBF != null)
			{
				return aFNDNLGEJBF.PMIMGMNDPCG;
			}
			if (IHAAMANEKNM == BMBABILIBMH.OpenDoor)
			{
				string[] array = CNLMPCFIHMD.GKDNIPBPBFM.Split(':');
				if (array.Length != 2)
				{
					return null;
				}
				uint.TryParse(array[0], out var result);
				uint.TryParse(array[1], out var result2);
				if (result == 0 || result2 == 0)
				{
					return null;
				}
				if (result2 == MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH)
				{
					OOCMCAKJEOO oOCMCAKJEOO = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.HIBMCMKMJAK(result);
					if (oOCMCAKJEOO != null && oOCMCAKJEOO.AHEBHOMJNII(out var _))
					{
						return oOCMCAKJEOO.PMIMGMNDPCG;
					}
				}
			}
			return null;
		}
	}

	private void LOKMLHNNGEA(BIMHIAPDNGO OCOBNKEAJOB)
	{
		OCOBNKEAJOB.KCNCLIHDLKJ = true;
		OCOBNKEAJOB.EMHLEDFNBBD = CNLMPCFIHMD.FDDMBOMMIPI;
		LHKHOGACALG(OCOBNKEAJOB);
		OCOBNKEAJOB.KEJBAKJOBOF();
	}

	private static bool NODCMNKDBDG(KGMCKCGNLHH NMHIDLMLBHE)
	{
		List<uint> list = NMHIDLMLBHE.INNBNOIPPKJ.ICKBDJJLNEH;
		if (list.Count != 2)
		{
			LoggerHelper.Error($"[LobbyPartyMission] [Node] LevelsChecker NodeId: {NMHIDLMLBHE.OMLLHNECHED} NodeParam: {NMHIDLMLBHE.EKAKCJAOLPC}");
			return false;
		}
		if (Singleton<ELCLECKEIGP>.Instance.AHDPAHGJGJH && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE)
		{
			if (Singleton<ELCLECKEIGP>.Instance.FGBMOCJPJBP.Count != 0 && NMHIDLMLBHE != null && NMHIDLMLBHE.INNBNOIPPKJ != null && Singleton<ELCLECKEIGP>.Instance.FGBMOCJPJBP.Contains(list.get_Item(1)))
			{
				if (NMHIDLMLBHE.JGFKLLAKFCA != null)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(NMHIDLMLBHE.JGFKLLAKFCA);
				}
				if (NMHIDLMLBHE.INNBNOIPPKJ != null && NMHIDLMLBHE.INNBNOIPPKJ.LKDFBOPCJFK != null)
				{
					NMHIDLMLBHE.INNBNOIPPKJ.LKDFBOPCJFK.NIJCKENBIHJ();
				}
				return true;
			}
		}
		else if (Singleton<ELCLECKEIGP>.Instance.IIFGOEHAMLF && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE)
		{
			if (Singleton<ELCLECKEIGP>.Instance.HAFPLPKFECL.Count != 0 && NMHIDLMLBHE != null && NMHIDLMLBHE.INNBNOIPPKJ != null && Singleton<ELCLECKEIGP>.Instance.HAFPLPKFECL.Contains(list.get_Item(1)))
			{
				if (NMHIDLMLBHE.JGFKLLAKFCA != null)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(NMHIDLMLBHE.JGFKLLAKFCA);
				}
				if (NMHIDLMLBHE.INNBNOIPPKJ != null && NMHIDLMLBHE.INNBNOIPPKJ.LKDFBOPCJFK != null)
				{
					NMHIDLMLBHE.INNBNOIPPKJ.LKDFBOPCJFK.NIJCKENBIHJ();
				}
				return true;
			}
		}
		else if (Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE && Singleton<BNCAOIBMLMO>.Instance.FGBMOCJPJBP.Count != 0 && NMHIDLMLBHE != null && NMHIDLMLBHE.INNBNOIPPKJ != null && Singleton<BNCAOIBMLMO>.Instance.FGBMOCJPJBP.Contains(list.get_Item(1)))
		{
			if (NMHIDLMLBHE.JGFKLLAKFCA != null)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(NMHIDLMLBHE.JGFKLLAKFCA);
			}
			if (NMHIDLMLBHE.INNBNOIPPKJ != null && NMHIDLMLBHE.INNBNOIPPKJ.LKDFBOPCJFK != null)
			{
				NMHIDLMLBHE.INNBNOIPPKJ.LKDFBOPCJFK.NIJCKENBIHJ();
			}
			return true;
		}
		return false;
	}

	private static bool CLJCMBEFKEJ(KGMCKCGNLHH NMHIDLMLBHE)
	{
		if (NMHIDLMLBHE.INNBNOIPPKJ.ICKBDJJLNEH.Count != 1)
		{
			LoggerHelper.Error($"[LobbyPartyMission] [Node] InteractionChecker NodeId: {NMHIDLMLBHE.OMLLHNECHED} NodeParam: {NMHIDLMLBHE.EKAKCJAOLPC}");
			return false;
		}
		if (Singleton<ELCLECKEIGP>.Instance.KGGPDLFJIFG)
		{
			return true;
		}
		return false;
	}

	public bool FKOJLNCAIDB()
	{
		if (CNLMPCFIHMD.LFKFLCEBIGO != null)
		{
			return CNLMPCFIHMD.LFKFLCEBIGO.Count > 0;
		}
		return false;
	}

	private static bool HELOLCEIOJN(KGMCKCGNLHH NMHIDLMLBHE)
	{
		return true;
	}

	private static bool GMLHCFILDMH(KGMCKCGNLHH NMHIDLMLBHE)
	{
		List<uint> list = NMHIDLMLBHE.INNBNOIPPKJ.ICKBDJJLNEH;
		if (list.Count != 2)
		{
			LoggerHelper.Error($"[LobbyPartyMission] [Node] InteractionChecker NodeId: {NMHIDLMLBHE.OMLLHNECHED} NodeParam: {NMHIDLMLBHE.EKAKCJAOLPC}");
			return false;
		}
		if (Singleton<ELCLECKEIGP>.Instance.AHDPAHGJGJH && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE)
		{
			if (Singleton<ELCLECKEIGP>.Instance.JFGKBJCHKBP.ContainsKey(list.get_Item(0)) && NMHIDLMLBHE != null && NMHIDLMLBHE.INNBNOIPPKJ != null && Singleton<ELCLECKEIGP>.Instance.JFGKBJCHKBP.get_Item(list.get_Item(0)) == (BGJNMJNAADG)list.get_Item(1))
			{
				return true;
			}
		}
		else if (Singleton<ELCLECKEIGP>.Instance.IIFGOEHAMLF && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE)
		{
			if (Singleton<ELCLECKEIGP>.Instance.KDAOBDCMGHP.ContainsKey(list.get_Item(0)) && NMHIDLMLBHE != null && NMHIDLMLBHE.INNBNOIPPKJ != null && Singleton<ELCLECKEIGP>.Instance.KDAOBDCMGHP.get_Item(list.get_Item(0)) == (BGJNMJNAADG)list.get_Item(1))
			{
				return true;
			}
		}
		else if (Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE && Singleton<BNCAOIBMLMO>.Instance.JFGKBJCHKBP.ContainsKey(list.get_Item(0)) && NMHIDLMLBHE != null && NMHIDLMLBHE.INNBNOIPPKJ != null && Singleton<BNCAOIBMLMO>.Instance.JFGKBJCHKBP.get_Item(list.get_Item(0)) == (BGJNMJNAADG)list.get_Item(1))
		{
			return true;
		}
		return false;
	}

	private static bool FEIMNKOJIOM(KGMCKCGNLHH NMHIDLMLBHE)
	{
		List<uint> list = NMHIDLMLBHE.INNBNOIPPKJ.ICKBDJJLNEH;
		if (list.Count != 1)
		{
			LoggerHelper.Error($"[LobbyPartyMission] [Node] DialogueChecker NodeId: {NMHIDLMLBHE.OMLLHNECHED} NodeParam: {NMHIDLMLBHE.EKAKCJAOLPC}");
			return false;
		}
		if (Singleton<ELCLECKEIGP>.Instance.AHDPAHGJGJH && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE)
		{
			if (Singleton<ELCLECKEIGP>.Instance.OHEBLLNOIKM.Count != 0 && NMHIDLMLBHE != null && NMHIDLMLBHE.INNBNOIPPKJ != null)
			{
				if (Singleton<ELCLECKEIGP>.Instance.OHEBLLNOIKM.Contains(list.get_Item(0)))
				{
					if (NMHIDLMLBHE.JGFKLLAKFCA != null)
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(NMHIDLMLBHE.JGFKLLAKFCA);
					}
					return true;
				}
				foreach (uint item in Singleton<ELCLECKEIGP>.Instance.KHCDMBADBCC(list.get_Item(0)))
				{
					if (Singleton<ELCLECKEIGP>.Instance.OHEBLLNOIKM.Contains(item))
					{
						if (NMHIDLMLBHE.JGFKLLAKFCA != null)
						{
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(NMHIDLMLBHE.JGFKLLAKFCA);
						}
						return true;
					}
				}
			}
		}
		else if (Singleton<ELCLECKEIGP>.Instance.IIFGOEHAMLF && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE)
		{
			if (Singleton<ELCLECKEIGP>.Instance.KJDBJJLILGE.Count != 0 && NMHIDLMLBHE != null && NMHIDLMLBHE.INNBNOIPPKJ != null)
			{
				if (Singleton<ELCLECKEIGP>.Instance.KJDBJJLILGE.Contains(list.get_Item(0)))
				{
					if (NMHIDLMLBHE.JGFKLLAKFCA != null)
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(NMHIDLMLBHE.JGFKLLAKFCA);
					}
					return true;
				}
				foreach (uint item2 in Singleton<ELCLECKEIGP>.Instance.KHCDMBADBCC(list.get_Item(0)))
				{
					if (Singleton<ELCLECKEIGP>.Instance.KJDBJJLILGE.Contains(item2))
					{
						if (NMHIDLMLBHE.JGFKLLAKFCA != null)
						{
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(NMHIDLMLBHE.JGFKLLAKFCA);
						}
						return true;
					}
				}
			}
		}
		else if (Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE && Singleton<BNCAOIBMLMO>.Instance.OHEBLLNOIKM.Count != 0 && NMHIDLMLBHE != null && NMHIDLMLBHE.INNBNOIPPKJ != null)
		{
			if (Singleton<BNCAOIBMLMO>.Instance.OHEBLLNOIKM.Contains(list.get_Item(0)))
			{
				if (NMHIDLMLBHE.JGFKLLAKFCA != null)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(NMHIDLMLBHE.JGFKLLAKFCA);
				}
				return true;
			}
			foreach (uint item3 in Singleton<ELCLECKEIGP>.Instance.KHCDMBADBCC(list.get_Item(0)))
			{
				if (Singleton<BNCAOIBMLMO>.Instance.OHEBLLNOIKM.Contains(item3))
				{
					if (NMHIDLMLBHE.JGFKLLAKFCA != null)
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(NMHIDLMLBHE.JGFKLLAKFCA);
					}
					return true;
				}
			}
		}
		return false;
	}

	private static bool EAODIAGDDHD(KGMCKCGNLHH NMHIDLMLBHE)
	{
		if (NMHIDLMLBHE.INNBNOIPPKJ.ICKBDJJLNEH.Count != 2)
		{
			LoggerHelper.Error($"[LobbyPartyMission] [Node] TakeUnlockFurnitureChecker NodeId: {NMHIDLMLBHE.OMLLHNECHED} NodeParam: {NMHIDLMLBHE.EKAKCJAOLPC}");
			return false;
		}
		if (Singleton<ELCLECKEIGP>.Instance.AHDPAHGJGJH && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE)
		{
			if (Singleton<ELCLECKEIGP>.Instance.OMILAFPFGGL.Count != 0 && NMHIDLMLBHE != null && NMHIDLMLBHE.INNBNOIPPKJ != null && Singleton<ELCLECKEIGP>.Instance.OMILAFPFGGL.Contains(NMHIDLMLBHE.OMLLHNECHED))
			{
				return true;
			}
		}
		else if (Singleton<ELCLECKEIGP>.Instance.IIFGOEHAMLF && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE && Singleton<ELCLECKEIGP>.Instance.PIICILCOPLD.Count != 0 && NMHIDLMLBHE != null && NMHIDLMLBHE.INNBNOIPPKJ != null && Singleton<ELCLECKEIGP>.Instance.PIICILCOPLD.Contains(NMHIDLMLBHE.OMLLHNECHED))
		{
			return true;
		}
		return false;
	}

	public void IKIFJCDLHLG()
	{
		Vector3 hIBJHKBGELE = new Vector3((float)INNBNOIPPKJ.BNIGNOEECPP[0], (float)INNBNOIPPKJ.BNIGNOEECPP[1], (float)INNBNOIPPKJ.BNIGNOEECPP[2]);
		PMIMGMNDPCG = new IPBGIBFCFKC();
		PMIMGMNDPCG.MPCNKJNKGOL(this, hIBJHKBGELE);
	}

	public KGMCKCGNLHH(uint LCOENBNFJBE)
	{
		CNLMPCFIHMD = LKPKEOCIFAI.BKAOPPINNMM.GetDataById(LCOENBNFJBE);
		HLONONMPEDJ = CNLMPCFIHMD.BBANDAPNOLB;
		IHAAMANEKNM = (BMBABILIBMH)CNLMPCFIHMD.IHAAMANEKNM;
		EKAKCJAOLPC = CNLMPCFIHMD.EKAKCJAOLPC;
		OMLLHNECHED = CNLMPCFIHMD.OMLLHNECHED;
		ANOIKEDAKMM = CNLMPCFIHMD.NKJHPHCGMPI.ToList();
		PFHPKCEANMK = LJHICHKABBF.NotAvailable;
		INNBNOIPPKJ = new FABGOFMBMNJ(CNLMPCFIHMD);
		HGIDIBJHFPF = CNLMPCFIHMD.HGIDIBJHFPF;
		if (IHAAMANEKNM != BMBABILIBMH.Dialogue && IHAAMANEKNM != BMBABILIBMH.Levels)
		{
			return;
		}
		LOAFHNPIJMJ dataById = LKPKEOCIFAI.GOLJKKHFKPG.GetDataById(INNBNOIPPKJ.ICKBDJJLNEH.get_Item(0));
		if (dataById == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item in dataById.BFJEKCGNOEN)
		{
			ECFJFBLICDK.Add(item.Key);
		}
	}

	private void LHKHOGACALG(BIMHIAPDNGO OCOBNKEAJOB)
	{
		bool hAMJCPFIONN = (MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.LobbySceneManager)?.OKDEINLHNMG(CNLMPCFIHMD.FDDMBOMMIPI) ?? false;
		OCOBNKEAJOB.NDNGOGPFFFI(hAMJCPFIONN);
	}

	public void GGMPJJACEKC(bool JBALBELFHBF = false)
	{
		if (PFHPKCEANMK != LJHICHKABBF.InProgress)
		{
			LoggerHelper.Info($"[LobbyPartyMission] [Node] CompletedNode NodeId: {OMLLHNECHED}, NodeStatus: {PFHPKCEANMK}");
			return;
		}
		PFHPKCEANMK = LJHICHKABBF.Completed;
		PHPJGBJPAHG = false;
		uint mJBLFKOOPJB = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ.MJBLFKOOPJB;
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyNodeFinish, null, OMLLHNECHED);
		if (CPJGDLIENFE)
		{
			Singleton<BNCAOIBMLMO>.Instance.PNAIMMKAJPN(Singleton<BNCAOIBMLMO>.Instance.EHOAAJOFOMF, HLONONMPEDJ, OMLLHNECHED);
		}
		else if (JBALBELFHBF)
		{
			Singleton<ELCLECKEIGP>.Instance.MKGCDBEIKNG(mJBLFKOOPJB, HLONONMPEDJ, OMLLHNECHED);
		}
		else
		{
			Singleton<ELCLECKEIGP>.Instance.NNJFNLFOKIO(mJBLFKOOPJB, HLONONMPEDJ, OMLLHNECHED);
		}
		JHOEBPHBJKH();
		NEBLODIIIEM();
		LoggerHelper.Info($"[LobbyPartyMission] [Node] CompletedNode NodeId: {OMLLHNECHED} Completed!");
	}

	private static bool JKILDGPPHAL(KGMCKCGNLHH NMHIDLMLBHE)
	{
		if (NMHIDLMLBHE.INNBNOIPPKJ.ICKBDJJLNEH.Count != 2)
		{
			LoggerHelper.Error($"[LobbyPartyMission] [Node] TakeUnlockFurnitureRunner NodeId: {NMHIDLMLBHE.OMLLHNECHED} NodeParam: {NMHIDLMLBHE.EKAKCJAOLPC}");
			return false;
		}
		Singleton<ELCLECKEIGP>.Instance.ACJDCAEBMMF();
		if (NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA != null && NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA.Count == 3)
		{
			Vector3 oPADFCOKLIM = new Vector3((float)NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA[0], (float)NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA[1], (float)NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA[2]);
			Vector3 gNGPBFGMHDI = new Vector3((float)NMHIDLMLBHE.INNBNOIPPKJ.HLOBBFGOMMH[0], (float)NMHIDLMLBHE.INNBNOIPPKJ.HLOBBFGOMMH[1], (float)NMHIDLMLBHE.INNBNOIPPKJ.HLOBBFGOMMH[2]);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NDKFGHNPKDA(NMHIDLMLBHE.CNLMPCFIHMD.FDDMBOMMIPI, oPADFCOKLIM, gNGPBFGMHDI, null, EECHJBEKAJE: false);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f, null, Ease.Linear, EECHJBEKAJE: false);
		}
		return true;
	}

	public bool KALMNFALCDB(List<uint> EKPKGIMNCGI)
	{
		APFGIEAHMAO CS_0024_003C_003E8__locals2 = new APFGIEAHMAO();
		CS_0024_003C_003E8__locals2.completedNodeIDs = EKPKGIMNCGI;
		return ANOIKEDAKMM.All((uint preNodeId) => CS_0024_003C_003E8__locals2.completedNodeIDs.Contains(preNodeId));
	}

	public void ADBIPOAJEPO()
	{
		if (JGFKLLAKFCA != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(JGFKLLAKFCA);
		}
		if (INNBNOIPPKJ != null && INNBNOIPPKJ.LKDFBOPCJFK != null)
		{
			INNBNOIPPKJ.LKDFBOPCJFK.NIJCKENBIHJ();
		}
	}

	private static bool CAJPHDPEHGD(KGMCKCGNLHH NMHIDLMLBHE)
	{
		if (NMHIDLMLBHE.INNBNOIPPKJ.ICKBDJJLNEH.Count != 2)
		{
			LoggerHelper.Error($"[LobbyPartyMission] [Node] TakeOpenDoorChecker NodeId: {NMHIDLMLBHE.OMLLHNECHED} NodeParam: {NMHIDLMLBHE.EKAKCJAOLPC}");
			return false;
		}
		if (Singleton<ELCLECKEIGP>.Instance.KJGKBFAIOOH)
		{
			return true;
		}
		return false;
	}

	public void LHKHOGACALG()
	{
		if (INNBNOIPPKJ != null && INNBNOIPPKJ.LKDFBOPCJFK != null)
		{
			LHKHOGACALG(INNBNOIPPKJ.LKDFBOPCJFK);
		}
	}

	private static bool PMJPHEBDAFA(KGMCKCGNLHH NMHIDLMLBHE)
	{
		List<uint> list = NMHIDLMLBHE.INNBNOIPPKJ.ICKBDJJLNEH;
		if (list.Count != 1)
		{
			LoggerHelper.Error($"[LobbyPartyMission] [Node] DialogueRunner NodeId: {NMHIDLMLBHE.OMLLHNECHED} NodeParam: {NMHIDLMLBHE.EKAKCJAOLPC}");
			return false;
		}
		BIMHIAPDNGO.PHBOCIGOKEC pHBOCIGOKEC = new BIMHIAPDNGO.PHBOCIGOKEC(new Vector3((float)NMHIDLMLBHE.INNBNOIPPKJ.BNIGNOEECPP[0], (float)NMHIDLMLBHE.INNBNOIPPKJ.BNIGNOEECPP[1], (float)NMHIDLMLBHE.INNBNOIPPKJ.BNIGNOEECPP[2]), Quaternion.Euler((float)NMHIDLMLBHE.INNBNOIPPKJ.JNEIKAAOKFK[0], (float)NMHIDLMLBHE.INNBNOIPPKJ.JNEIKAAOKFK[1], (float)NMHIDLMLBHE.INNBNOIPPKJ.JNEIKAAOKFK[2]), new Vector3(1f, 1f, 1f));
		pHBOCIGOKEC.PPJGFEAOAKE = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.CDAJKAKDJLP;
		BIMHIAPDNGO bIMHIAPDNGO = new BIMHIAPDNGO(list.get_Item(0), pHBOCIGOKEC);
		NMHIDLMLBHE.INNBNOIPPKJ.JILAOJOCHLL(bIMHIAPDNGO);
		bIMHIAPDNGO.FOPAOAMGKIC = "PartyMissionPlotRunner";
		bIMHIAPDNGO.PMKMNHMBHOP = true;
		bIMHIAPDNGO.HPPLELFEEAN = false;
		bIMHIAPDNGO.BCOELJGOHMO = true;
		NMHIDLMLBHE.LOKMLHNNGEA(bIMHIAPDNGO);
		NMHIDLMLBHE.IKIFJCDLHLG();
		if (NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA != null && NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA.Count == 3)
		{
			Vector3 oPADFCOKLIM = new Vector3((float)NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA[0], (float)NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA[1], (float)NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA[2]);
			Vector3 gNGPBFGMHDI = new Vector3((float)NMHIDLMLBHE.INNBNOIPPKJ.HLOBBFGOMMH[0], (float)NMHIDLMLBHE.INNBNOIPPKJ.HLOBBFGOMMH[1], (float)NMHIDLMLBHE.INNBNOIPPKJ.HLOBBFGOMMH[2]);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NDKFGHNPKDA(NMHIDLMLBHE.CNLMPCFIHMD.FDDMBOMMIPI, oPADFCOKLIM, gNGPBFGMHDI, null, EECHJBEKAJE: false);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f, null, Ease.Linear, EECHJBEKAJE: false);
		}
		NMHIDLMLBHE.JGFKLLAKFCA = new AJAHCDDHMJJ(NMHIDLMLBHE, bIMHIAPDNGO);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.CHICLJNEOAB(NMHIDLMLBHE.JGFKLLAKFCA);
		return true;
	}

	public void JOKCNLLPJHK(LJHICHKABBF ILNNHDBMNMF, NDOLFDMGNHD JOIJOILJLBF = null)
	{
		PFHPKCEANMK = ILNNHDBMNMF;
		if (JOIJOILJLBF != null && JOIJOILJLBF.OCMKMMFMIAG)
		{
			PFHPKCEANMK = LJHICHKABBF.Completed;
		}
	}

	private static bool JGNHHJPIHOF(KGMCKCGNLHH NMHIDLMLBHE)
	{
		if (NMHIDLMLBHE.INNBNOIPPKJ.ICKBDJJLNEH.Count != 2)
		{
			LoggerHelper.Error($"[LobbyPartyMission] [Node] FurnitureActionRunner NodeId: {NMHIDLMLBHE.OMLLHNECHED} NodeParam: {NMHIDLMLBHE.EKAKCJAOLPC}");
			return false;
		}
		Singleton<ELCLECKEIGP>.Instance.OCOHDNINMFN();
		if (NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA != null && NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA.Count == 3)
		{
			Vector3 oPADFCOKLIM = new Vector3((float)NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA[0], (float)NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA[1], (float)NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA[2]);
			Vector3 gNGPBFGMHDI = new Vector3((float)NMHIDLMLBHE.INNBNOIPPKJ.HLOBBFGOMMH[0], (float)NMHIDLMLBHE.INNBNOIPPKJ.HLOBBFGOMMH[1], (float)NMHIDLMLBHE.INNBNOIPPKJ.HLOBBFGOMMH[2]);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NDKFGHNPKDA(NMHIDLMLBHE.CNLMPCFIHMD.FDDMBOMMIPI, oPADFCOKLIM, gNGPBFGMHDI, null, EECHJBEKAJE: false);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f, null, Ease.Linear, EECHJBEKAJE: false);
		}
		return true;
	}

	public void JFNPINMPGEB()
	{
		LoggerHelper.Info($"[LobbyPartyMission] [Node] StartNode NodeId: {OMLLHNECHED}");
		if (PFHPKCEANMK != LJHICHKABBF.NotAvailable)
		{
			LoggerHelper.Info("[LobbyPartyMission] [Node] StartNode NodeStatus != MissionNodeStatus.NotAvailable " + $"NodeId: {OMLLHNECHED}, NodeStatus: {PFHPKCEANMK}");
		}
		PFHPKCEANMK = LJHICHKABBF.InProgress;
		if (NJDMHDFHKEJ.ContainsKey(IHAAMANEKNM))
		{
			LoggerHelper.Info($"[LobbyPartyMission] [Node] StartNode NodeId: {OMLLHNECHED} run runner.");
			NJDMHDFHKEJ.get_Item(IHAAMANEKNM)(this);
		}
		else
		{
			LoggerHelper.Error($"[LobbyPartyMission] [Node] StartNode NodeId: {OMLLHNECHED} do not find runner.");
		}
	}

	private static bool EKLGOLNNIAC(KGMCKCGNLHH NMHIDLMLBHE)
	{
		if (NMHIDLMLBHE.INNBNOIPPKJ.ICKBDJJLNEH.Count != 2)
		{
			LoggerHelper.Error($"[LobbyPartyMission] [Node] InteractionChecker NodeId: {NMHIDLMLBHE.OMLLHNECHED} NodeParam: {NMHIDLMLBHE.EKAKCJAOLPC}");
			return false;
		}
		if (Singleton<ELCLECKEIGP>.Instance.AHDPAHGJGJH && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE)
		{
			if (Singleton<ELCLECKEIGP>.Instance.MDNKBACHGFO.Count != 0 && NMHIDLMLBHE != null && NMHIDLMLBHE.INNBNOIPPKJ != null && Singleton<ELCLECKEIGP>.Instance.MDNKBACHGFO.Contains(NMHIDLMLBHE.OMLLHNECHED))
			{
				if (NMHIDLMLBHE.JGFKLLAKFCA != null)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(NMHIDLMLBHE.JGFKLLAKFCA);
				}
				return true;
			}
		}
		else if (Singleton<ELCLECKEIGP>.Instance.IIFGOEHAMLF && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE)
		{
			if (Singleton<ELCLECKEIGP>.Instance.FFHPCAIKGFO.Count != 0 && NMHIDLMLBHE != null && NMHIDLMLBHE.INNBNOIPPKJ != null && Singleton<ELCLECKEIGP>.Instance.FFHPCAIKGFO.Contains(NMHIDLMLBHE.OMLLHNECHED))
			{
				return true;
			}
		}
		else if (Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE && Singleton<BNCAOIBMLMO>.Instance.MDNKBACHGFO.Count != 0 && NMHIDLMLBHE != null && NMHIDLMLBHE.INNBNOIPPKJ != null && Singleton<BNCAOIBMLMO>.Instance.MDNKBACHGFO.Contains(NMHIDLMLBHE.OMLLHNECHED))
		{
			return true;
		}
		return false;
	}

	private static bool INGJPBLMMLB(KGMCKCGNLHH NMHIDLMLBHE)
	{
		if (NMHIDLMLBHE.INNBNOIPPKJ.ICKBDJJLNEH.Count != 2)
		{
			LoggerHelper.Error($"[LobbyPartyMission] [Node] InteractionRunner NodeId: {NMHIDLMLBHE.OMLLHNECHED} NodeParam: {NMHIDLMLBHE.EKAKCJAOLPC}");
			return false;
		}
		if (NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA != null && NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA.Count == 3)
		{
			Vector3 oPADFCOKLIM = new Vector3((float)NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA[0], (float)NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA[1], (float)NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA[2]);
			Vector3 gNGPBFGMHDI = new Vector3((float)NMHIDLMLBHE.INNBNOIPPKJ.HLOBBFGOMMH[0], (float)NMHIDLMLBHE.INNBNOIPPKJ.HLOBBFGOMMH[1], (float)NMHIDLMLBHE.INNBNOIPPKJ.HLOBBFGOMMH[2]);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NDKFGHNPKDA(NMHIDLMLBHE.CNLMPCFIHMD.FDDMBOMMIPI, oPADFCOKLIM, gNGPBFGMHDI, null, EECHJBEKAJE: false);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f, null, Ease.Linear, EECHJBEKAJE: false);
		}
		return true;
	}

	private static bool EEKKPFBHFEI(KGMCKCGNLHH NMHIDLMLBHE)
	{
		if (NMHIDLMLBHE.INNBNOIPPKJ.ICKBDJJLNEH.Count != 2)
		{
			LoggerHelper.Error($"[LobbyPartyMission] [Node] TakeOpenDoorRunner NodeId: {NMHIDLMLBHE.OMLLHNECHED} NodeParam: {NMHIDLMLBHE.EKAKCJAOLPC}");
			return false;
		}
		Singleton<ELCLECKEIGP>.Instance.IOEGGHABODE();
		if (NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA != null && NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA.Count == 3)
		{
			Vector3 oPADFCOKLIM = new Vector3((float)NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA[0], (float)NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA[1], (float)NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA[2]);
			Vector3 gNGPBFGMHDI = new Vector3((float)NMHIDLMLBHE.INNBNOIPPKJ.HLOBBFGOMMH[0], (float)NMHIDLMLBHE.INNBNOIPPKJ.HLOBBFGOMMH[1], (float)NMHIDLMLBHE.INNBNOIPPKJ.HLOBBFGOMMH[2]);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NDKFGHNPKDA(NMHIDLMLBHE.CNLMPCFIHMD.FDDMBOMMIPI, oPADFCOKLIM, gNGPBFGMHDI, null, EECHJBEKAJE: false);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f, null, Ease.Linear, EECHJBEKAJE: false);
		}
		return true;
	}

	private static bool ABMKOILFDPH(KGMCKCGNLHH NMHIDLMLBHE)
	{
		if (NMHIDLMLBHE.INNBNOIPPKJ.ICKBDJJLNEH.Count != 1)
		{
			LoggerHelper.Error($"[LobbyPartyMission] [Node] TakePhotoRunner NodeId: {NMHIDLMLBHE.OMLLHNECHED} NodeParam: {NMHIDLMLBHE.EKAKCJAOLPC}");
			return false;
		}
		Singleton<ELCLECKEIGP>.Instance.ADEKGOIIGFD();
		if (NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA != null && NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA.Count == 3)
		{
			Vector3 gNGPBFGMHDI = new Vector3((float)NMHIDLMLBHE.INNBNOIPPKJ.HLOBBFGOMMH[0], (float)NMHIDLMLBHE.INNBNOIPPKJ.HLOBBFGOMMH[1], (float)NMHIDLMLBHE.INNBNOIPPKJ.HLOBBFGOMMH[2]);
			Vector3 oPADFCOKLIM = new Vector3((float)NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA[0], (float)NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA[1], (float)NMHIDLMLBHE.INNBNOIPPKJ.EMBLEKBBENA[2]);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NDKFGHNPKDA(NMHIDLMLBHE.CNLMPCFIHMD.FDDMBOMMIPI, oPADFCOKLIM, gNGPBFGMHDI, null, EECHJBEKAJE: false);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f, null, Ease.Linear, EECHJBEKAJE: false);
		}
		return true;
	}

	public bool OEIILKPCOBO()
	{
		if (PFHPKCEANMK != LJHICHKABBF.InProgress)
		{
			LoggerHelper.Info("[LobbyPartyMission] [Node] CheckCanCompleteNode NodeStatus != InProgress " + $"NodeId: {OMLLHNECHED}, NodeStatus: {PFHPKCEANMK}");
			return false;
		}
		if (ABLNPOMAGGO.ContainsKey(IHAAMANEKNM))
		{
			LoggerHelper.Info($"[LobbyPartyMission] [Node] CheckCanCompleteNode NodeId: {OMLLHNECHED} run checker.");
			return ABLNPOMAGGO.get_Item(IHAAMANEKNM)(this);
		}
		LoggerHelper.Info($"[LobbyPartyMission] [Node] CheckCanCompleteNode NodeId: {OMLLHNECHED} do not find checker.");
		return false;
	}

	public KGMCKCGNLHH(uint LCOENBNFJBE, bool CCFPDJBKFBM)
		: this(LCOENBNFJBE)
	{
		CPJGDLIENFE = CCFPDJBKFBM;
	}

	public bool AMHIFMFDCJD()
	{
		return PFHPKCEANMK == LJHICHKABBF.InProgress;
	}

	private static bool DCMEBNKEIEL(KGMCKCGNLHH NMHIDLMLBHE)
	{
		return true;
	}

	public bool ANCLLGMIGPE()
	{
		return PFHPKCEANMK == LJHICHKABBF.Completed;
	}

	public bool ADFMHFHKBBE(List<uint> EKPKGIMNCGI)
	{
		GKNJEHNHKOI CS_0024_003C_003E8__locals2 = new GKNJEHNHKOI();
		CS_0024_003C_003E8__locals2.completedNodeIDs = EKPKGIMNCGI;
		return JMHKANMJGPN.All((uint preNodeId) => CS_0024_003C_003E8__locals2.completedNodeIDs.Contains(preNodeId));
	}

	private static bool JHAHJABMMEK(KGMCKCGNLHH NMHIDLMLBHE)
	{
		BACODPCELLL CS_0024_003C_003E8__locals33 = new BACODPCELLL();
		CS_0024_003C_003E8__locals33.node = NMHIDLMLBHE;
		CS_0024_003C_003E8__locals33.result = CS_0024_003C_003E8__locals33.node.INNBNOIPPKJ.ICKBDJJLNEH;
		if (CS_0024_003C_003E8__locals33.result.Count != 2)
		{
			LoggerHelper.Error($"[LobbyPartyMission] [Node] LevelsRunner NodeId: {CS_0024_003C_003E8__locals33.node.OMLLHNECHED} NodeParam: {CS_0024_003C_003E8__locals33.node.EKAKCJAOLPC}");
			return false;
		}
		BIMHIAPDNGO.PHBOCIGOKEC pHBOCIGOKEC = new BIMHIAPDNGO.PHBOCIGOKEC(new Vector3((float)CS_0024_003C_003E8__locals33.node.INNBNOIPPKJ.BNIGNOEECPP[0], (float)CS_0024_003C_003E8__locals33.node.INNBNOIPPKJ.BNIGNOEECPP[1], (float)CS_0024_003C_003E8__locals33.node.INNBNOIPPKJ.BNIGNOEECPP[2]), Quaternion.Euler((float)CS_0024_003C_003E8__locals33.node.INNBNOIPPKJ.JNEIKAAOKFK[0], (float)CS_0024_003C_003E8__locals33.node.INNBNOIPPKJ.JNEIKAAOKFK[1], (float)CS_0024_003C_003E8__locals33.node.INNBNOIPPKJ.JNEIKAAOKFK[2]), new Vector3(1f, 1f, 1f));
		pHBOCIGOKEC.PPJGFEAOAKE = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.CDAJKAKDJLP;
		BIMHIAPDNGO bIMHIAPDNGO = new BIMHIAPDNGO(CS_0024_003C_003E8__locals33.result.get_Item(0), pHBOCIGOKEC);
		CS_0024_003C_003E8__locals33.node.INNBNOIPPKJ.JILAOJOCHLL(bIMHIAPDNGO);
		bIMHIAPDNGO.FOPAOAMGKIC = "PartyMissionPlotRunner";
		bIMHIAPDNGO.PMKMNHMBHOP = true;
		bIMHIAPDNGO.HPPLELFEEAN = false;
		if (CS_0024_003C_003E8__locals33.node.INNBNOIPPKJ.EMBLEKBBENA != null && CS_0024_003C_003E8__locals33.node.INNBNOIPPKJ.EMBLEKBBENA.Count == 3 && !NODCMNKDBDG(CS_0024_003C_003E8__locals33.node))
		{
			Vector3 oPADFCOKLIM = new Vector3((float)CS_0024_003C_003E8__locals33.node.INNBNOIPPKJ.EMBLEKBBENA[0], (float)CS_0024_003C_003E8__locals33.node.INNBNOIPPKJ.EMBLEKBBENA[1], (float)CS_0024_003C_003E8__locals33.node.INNBNOIPPKJ.EMBLEKBBENA[2]);
			Vector3 gNGPBFGMHDI = new Vector3((float)CS_0024_003C_003E8__locals33.node.INNBNOIPPKJ.HLOBBFGOMMH[0], (float)CS_0024_003C_003E8__locals33.node.INNBNOIPPKJ.HLOBBFGOMMH[1], (float)CS_0024_003C_003E8__locals33.node.INNBNOIPPKJ.HLOBBFGOMMH[2]);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NDKFGHNPKDA(CS_0024_003C_003E8__locals33.node.CNLMPCFIHMD.FDDMBOMMIPI, oPADFCOKLIM, gNGPBFGMHDI, null, EECHJBEKAJE: false);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f, null, Ease.Linear, EECHJBEKAJE: false);
		}
		Sprite iFECOKPIPNB = APCFNMEIDEM.PLFANNNABBO(LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(512L).KGEGBMIBGFD);
		List<BIMHIAPDNGO.CGOOJLLCNAG> list = new List<BIMHIAPDNGO.CGOOJLLCNAG>();
		list.Add(new BIMHIAPDNGO.CGOOJLLCNAG("Test", () =>
		{
			if (AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IBLHFEPPAHI.MetaData != null)
			{
				AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IBLHFEPPAHI.MetaData.JAGIHOMJNHF(() =>
				{
					HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(CS_0024_003C_003E8__locals33.result.get_Item(1));
					Singleton<FBMILMFLJFI>.Instance.NEKNNKFCHEE(dataById);
				});
			}
			AVG3DMainSystem.IMEHFOJFKKB.ALDDGIOOJEO();
		}, iFECOKPIPNB, 1u));
		list.Add(new BIMHIAPDNGO.CGOOJLLCNAG("Test", () =>
		{
			Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DFinalEnd, (DNJBEJGCEKM message) =>
			{
				// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
				JHAHJABMMEK(CS_0024_003C_003E8__locals33.node);
				Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DFinalEnd, CS_0024_003C_003E8__locals33.AMEJJLFOCBG);
			});
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(CS_0024_003C_003E8__locals33.node.JGFKLLAKFCA);
			AVG3DMainSystem.IMEHFOJFKKB.ALDDGIOOJEO();
		}));
		bIMHIAPDNGO.MANDJJAKHKB(0u, list);
		CS_0024_003C_003E8__locals33.node.LOKMLHNNGEA(bIMHIAPDNGO);
		CS_0024_003C_003E8__locals33.node.IKIFJCDLHLG();
		CS_0024_003C_003E8__locals33.node.JGFKLLAKFCA = new AJAHCDDHMJJ(CS_0024_003C_003E8__locals33.node, bIMHIAPDNGO);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.CHICLJNEOAB(CS_0024_003C_003E8__locals33.node.JGFKLLAKFCA);
		return true;
	}

	private static bool EKFALFEIHIP(KGMCKCGNLHH NMHIDLMLBHE)
	{
		OGFECBHDHKB CS_0024_003C_003E8__locals42 = new OGFECBHDHKB();
		CS_0024_003C_003E8__locals42.node = NMHIDLMLBHE;
		List<uint> list = CS_0024_003C_003E8__locals42.node.INNBNOIPPKJ.ICKBDJJLNEH;
		if (list.Count != 1)
		{
			LoggerHelper.Error($"[LobbyPartyMission] [Node] PlotRunner NodeId: {CS_0024_003C_003E8__locals42.node.OMLLHNECHED} NodeParam: {CS_0024_003C_003E8__locals42.node.EKAKCJAOLPC}");
			return false;
		}
		BIMHIAPDNGO.PHBOCIGOKEC pHBOCIGOKEC = new BIMHIAPDNGO.PHBOCIGOKEC(new Vector3((float)CS_0024_003C_003E8__locals42.node.INNBNOIPPKJ.BNIGNOEECPP[0], (float)CS_0024_003C_003E8__locals42.node.INNBNOIPPKJ.BNIGNOEECPP[1], (float)CS_0024_003C_003E8__locals42.node.INNBNOIPPKJ.BNIGNOEECPP[2]), Quaternion.Euler((float)CS_0024_003C_003E8__locals42.node.INNBNOIPPKJ.JNEIKAAOKFK[0], (float)CS_0024_003C_003E8__locals42.node.INNBNOIPPKJ.JNEIKAAOKFK[1], (float)CS_0024_003C_003E8__locals42.node.INNBNOIPPKJ.JNEIKAAOKFK[2]), new Vector3(1f, 1f, 1f));
		pHBOCIGOKEC.PPJGFEAOAKE = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.CDAJKAKDJLP;
		CS_0024_003C_003E8__locals42.avg3DMetaData = new BIMHIAPDNGO(list.get_Item(0), pHBOCIGOKEC);
		CS_0024_003C_003E8__locals42.node.INNBNOIPPKJ.JILAOJOCHLL(CS_0024_003C_003E8__locals42.avg3DMetaData);
		CS_0024_003C_003E8__locals42.avg3DMetaData.FOPAOAMGKIC = "PartyMissionPlotRunner";
		CS_0024_003C_003E8__locals42.avg3DMetaData.PMKMNHMBHOP = true;
		CS_0024_003C_003E8__locals42.avg3DMetaData.HPPLELFEEAN = false;
		CS_0024_003C_003E8__locals42.avg3DMetaData.BCOELJGOHMO = true;
		CS_0024_003C_003E8__locals42.avg3DMetaData.LOBDJJIGDGJ = false;
		CS_0024_003C_003E8__locals42.avg3DMetaData.HADJFCGNIDN = true;
		CS_0024_003C_003E8__locals42.avg3DMetaData.PDGKCDAHKLK = true;
		if (list.get_Item(0) == 10750401)
		{
			CS_0024_003C_003E8__locals42.avg3DMetaData.CGKAGBHOMPH = true;
		}
		CS_0024_003C_003E8__locals42.node.LOKMLHNNGEA(CS_0024_003C_003E8__locals42.avg3DMetaData);
		if (CS_0024_003C_003E8__locals42.node.INNBNOIPPKJ.EMBLEKBBENA == null || CS_0024_003C_003E8__locals42.node.INNBNOIPPKJ.EMBLEKBBENA.Count != 3)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(1f, () =>
			{
				if (CS_0024_003C_003E8__locals42.node.CNLMPCFIHMD.FDDMBOMMIPI == MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH)
				{
					AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(CS_0024_003C_003E8__locals42.avg3DMetaData);
				}
				else
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(CS_0024_003C_003E8__locals42.node.CNLMPCFIHMD.FDDMBOMMIPI, () =>
					{
						AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(CS_0024_003C_003E8__locals42.avg3DMetaData);
					});
				}
			}, Ease.Linear, EECHJBEKAJE: false);
		}
		else
		{
			AEMAAJANDDP CS_0024_003C_003E8__locals45 = new AEMAAJANDDP();
			CS_0024_003C_003E8__locals45.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals42;
			CS_0024_003C_003E8__locals45.pos = new Vector3((float)CS_0024_003C_003E8__locals45.CS_0024_003C_003E8__locals1.node.INNBNOIPPKJ.EMBLEKBBENA[0], (float)CS_0024_003C_003E8__locals45.CS_0024_003C_003E8__locals1.node.INNBNOIPPKJ.EMBLEKBBENA[1], (float)CS_0024_003C_003E8__locals45.CS_0024_003C_003E8__locals1.node.INNBNOIPPKJ.EMBLEKBBENA[2]);
			CS_0024_003C_003E8__locals45.rot = new Vector3((float)CS_0024_003C_003E8__locals45.CS_0024_003C_003E8__locals1.node.INNBNOIPPKJ.HLOBBFGOMMH[0], (float)CS_0024_003C_003E8__locals45.CS_0024_003C_003E8__locals1.node.INNBNOIPPKJ.HLOBBFGOMMH[1], (float)CS_0024_003C_003E8__locals45.CS_0024_003C_003E8__locals1.node.INNBNOIPPKJ.HLOBBFGOMMH[2]);
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(1f, () =>
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(CS_0024_003C_003E8__locals45.CS_0024_003C_003E8__locals1.node.CNLMPCFIHMD.FDDMBOMMIPI, () =>
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FJOCHNHAOLH(CS_0024_003C_003E8__locals45.pos, CS_0024_003C_003E8__locals45.rot);
					AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(CS_0024_003C_003E8__locals45.CS_0024_003C_003E8__locals1.avg3DMetaData);
				});
			}, Ease.Linear, EECHJBEKAJE: false);
		}
		CS_0024_003C_003E8__locals42.node.PHPJGBJPAHG = true;
		return true;
	}

	private void NEBLODIIIEM()
	{
		LoggerHelper.Info($"[LobbyPartyMission] [Node] ShowNodeCompletedDialog NodeId: {OMLLHNECHED}");
		Singleton<MessageSystemEx>.Instance.SendMessage(41309u, null);
		if (FKOJLNCAIDB())
		{
			Dictionary<uint, uint> hCOFFINLOJP = new Dictionary<uint, uint>(CNLMPCFIHMD.LFKFLCEBIGO);
			LEPGKKFNMGO.DFMFNLNODJI lCHDHKPOFMB = new LEPGKKFNMGO.DFMFNLNODJI
			{
				HCOFFINLOJP = hCOFFINLOJP,
				LCOENBNFJBE = OMLLHNECHED
			};
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f, null, Ease.Linear, EECHJBEKAJE: false);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyComReceiveSDialog, lCHDHKPOFMB);
		}
	}

	private static bool PFLADPFDOJA(KGMCKCGNLHH NMHIDLMLBHE)
	{
		List<uint> list = NMHIDLMLBHE.INNBNOIPPKJ.ICKBDJJLNEH;
		if (list.Count != 1)
		{
			LoggerHelper.Error($"[LobbyPartyMission] [Node] PlotChecker NodeId: {NMHIDLMLBHE.OMLLHNECHED} NodeParam: {NMHIDLMLBHE.EKAKCJAOLPC}");
			return false;
		}
		if (Singleton<ELCLECKEIGP>.Instance.AHDPAHGJGJH && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE)
		{
			if (Singleton<ELCLECKEIGP>.Instance.OHEBLLNOIKM.Count != 0 && NMHIDLMLBHE != null && NMHIDLMLBHE.INNBNOIPPKJ != null)
			{
				List<uint> list2 = Singleton<ELCLECKEIGP>.Instance.KHCDMBADBCC(list.get_Item(0));
				if (Singleton<ELCLECKEIGP>.Instance.OHEBLLNOIKM.Contains(list.get_Item(0)))
				{
					return true;
				}
				foreach (uint item in list2)
				{
					if (Singleton<ELCLECKEIGP>.Instance.OHEBLLNOIKM.Contains(item))
					{
						return true;
					}
				}
			}
		}
		else if (Singleton<ELCLECKEIGP>.Instance.IIFGOEHAMLF && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE)
		{
			if (Singleton<ELCLECKEIGP>.Instance.KJDBJJLILGE.Count != 0 && NMHIDLMLBHE != null && NMHIDLMLBHE.INNBNOIPPKJ != null)
			{
				List<uint> list3 = Singleton<ELCLECKEIGP>.Instance.KHCDMBADBCC(list.get_Item(0));
				if (Singleton<ELCLECKEIGP>.Instance.KJDBJJLILGE.Contains(list.get_Item(0)))
				{
					return true;
				}
				foreach (uint item2 in list3)
				{
					if (Singleton<ELCLECKEIGP>.Instance.KJDBJJLILGE.Contains(item2))
					{
						return true;
					}
				}
			}
		}
		else if (Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE && Singleton<BNCAOIBMLMO>.Instance.OHEBLLNOIKM.Count != 0 && NMHIDLMLBHE != null && NMHIDLMLBHE.INNBNOIPPKJ != null)
		{
			List<uint> list4 = Singleton<ELCLECKEIGP>.Instance.KHCDMBADBCC(list.get_Item(0));
			if (Singleton<BNCAOIBMLMO>.Instance.OHEBLLNOIKM.Contains(list.get_Item(0)))
			{
				return true;
			}
			foreach (uint item3 in list4)
			{
				if (Singleton<BNCAOIBMLMO>.Instance.OHEBLLNOIKM.Contains(item3))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void JHOEBPHBJKH()
	{
		if (PMIMGMNDPCG != null)
		{
			PMIMGMNDPCG.BGEOHDGJPOC();
			PMIMGMNDPCG = null;
		}
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World;
using Lobby.World.Cameras;
using Lobby.World.Furniture;
using Lobby.World.Interact;
using LogEngine;
using UnityEngine;

public class JDMKLIPEKKE : PNIJFNJEHDI
{
	private struct FLCNCCAKGDM
	{
		public float AONBOMAEOHM;

		public float IPECNGCHNGO;

		public float GBOCHNIMIFF;

		public float KNANNLAAHBJ;

		public float NPGHDHCADLC;

		public float FEJKEEJAKIO;

		public bool AFFJPPPMDLD
		{
			get
			{
				if (AONBOMAEOHM < IPECNGCHNGO && GBOCHNIMIFF < KNANNLAAHBJ)
				{
					return NPGHDHCADLC < FEJKEEJAKIO;
				}
				return false;
			}
		}

		public Vector3 LLNFIDOBHCG => new Vector3((AONBOMAEOHM + IPECNGCHNGO) * 0.5f, (GBOCHNIMIFF + KNANNLAAHBJ) * 0.5f, (NPGHDHCADLC + FEJKEEJAKIO) * 0.5f);

		public Vector3 OCIPEFDNGOB => new Vector3(IPECNGCHNGO - AONBOMAEOHM, KNANNLAAHBJ - GBOCHNIMIFF, FEJKEEJAKIO - NPGHDHCADLC);
	}

	private struct AIPOBJFNOMO
	{
		public Vector3 OEKBDIEELED;

		public Vector3 HGBPFHBHDFG;

		public Vector3 EKIMNHAKOGA;

		public Vector3 LPJDOBEEDAF;

		public Vector3 GFJLMPOGPAJ;
	}

	private struct CNCIOIMNMLC
	{
		public uint FGCKOBMEKBH;

		public uint IOFIAEPHKGL;

		public Vector2Int CKCAOMJBIKB;

		public Vector3 NMKNAJPAIIM;

		public int GPMJNEKMNGG;

		public uint MDCJADGDMAD;

		public Vector3 AKIKKOHOLIM;

		public int NPIFJINBMEG;

		public uint ANMNDKFBGLL;
	}

	[CompilerGenerated]
	private sealed class LDHEIAJJLPD
	{
		public int pendingCount;

		public JDMKLIPEKKE _003C_003E4__this;

		public uint roomId;

		public List<PJOLOJOBHBJ> placements;

		public LDHEIAJJLPD()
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
	private sealed class GNJEPHOJEKN
	{
		public PJOLOJOBHBJ placement;

		public LDHEIAJJLPD CS_0024_003C_003E8__locals1;

		public GNJEPHOJEKN()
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

		internal void KLKCMEOBHFF()
		{
			int num = CS_0024_003C_003E8__locals1.pendingCount;
			CS_0024_003C_003E8__locals1.pendingCount = num - 1;
			if (!CS_0024_003C_003E8__locals1._003C_003E4__this.GMGJGICNBJH.ContainsKey(placement.FGGOFDJBDKM))
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.PAIMPECKCHM.Remove(CS_0024_003C_003E8__locals1.roomId);
				return;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomDynamicFurnitureLoaded, CS_0024_003C_003E8__locals1._003C_003E4__this, new uint[2] { placement.FGGOFDJBDKM, placement.FCPGFIFHLFO });
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomSingleFurnitureLoaded, CS_0024_003C_003E8__locals1._003C_003E4__this, new uint[2] { placement.FGGOFDJBDKM, placement.FCPGFIFHLFO });
			if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FHBLCJGIGMF(CS_0024_003C_003E8__locals1.roomId))
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, CS_0024_003C_003E8__locals1._003C_003E4__this, CS_0024_003C_003E8__locals1.roomId);
			}
			if (CS_0024_003C_003E8__locals1.pendingCount <= 0)
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.PAIMPECKCHM.Remove(CS_0024_003C_003E8__locals1.roomId);
				CS_0024_003C_003E8__locals1._003C_003E4__this.KIIPALGAGBO(CS_0024_003C_003E8__locals1.roomId);
				CS_0024_003C_003E8__locals1._003C_003E4__this.NAIKMPDLJKF(CS_0024_003C_003E8__locals1.roomId);
				CS_0024_003C_003E8__locals1._003C_003E4__this.KAMHFNPIAGN();
				LoggerHelper.Info($"[CustomEdit] 从 PlacementCore 加载房间 {CS_0024_003C_003E8__locals1.roomId} 数据完成，共 {CS_0024_003C_003E8__locals1.placements.Count} 件物品");
			}
		}
	}

	[CompilerGenerated]
	private sealed class PJDCPDFGFIN
	{
		public bool completed;

		public int version;

		public JDMKLIPEKKE _003C_003E4__this;

		public Action saveSuccess;

		public uint themeGroup;

		public uint roomId;

		public FPMEMJGMAJF saveFinished;

		internal void DIKKPIKJBLC(int errCode)
		{
			if (!completed && version == _003C_003E4__this.FICCEDJAOOO)
			{
				completed = true;
				_003C_003E4__this.MABNPLEAKPK = false;
				if (errCode == -1000001)
				{
					_003C_003E4__this.GIHAIHINJEE = false;
					_003C_003E4__this.NONFDNLGBFC = 0u;
					saveSuccess?.Invoke();
					LoggerHelper.Info($"[CustomEdit] 应用主题 {themeGroup} 到房间 {roomId} 成功");
				}
				else
				{
					LoggerHelper.Error($"[CustomEdit] 应用主题 {themeGroup} 失败，错误码: {errCode}");
				}
				saveFinished?.Invoke(errCode);
			}
		}

		public PJDCPDFGFIN()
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
	private sealed class PGIHIPCEINC
	{
		public int pendingCount;

		public JDMKLIPEKKE _003C_003E4__this;

		public uint roomId;

		public bool isOutfitChange;

		public uint themeGroup;

		public List<PJOLOJOBHBJ> placements;

		public PGIHIPCEINC()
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
	private sealed class JGJOGLIEHLN
	{
		public PJOLOJOBHBJ placement;

		public PGIHIPCEINC CS_0024_003C_003E8__locals1;

		public JGJOGLIEHLN()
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

		internal void BOIINBOFHJJ()
		{
			int num = CS_0024_003C_003E8__locals1.pendingCount;
			CS_0024_003C_003E8__locals1.pendingCount = num - 1;
			if (!CS_0024_003C_003E8__locals1._003C_003E4__this.GMGJGICNBJH.ContainsKey(placement.FGGOFDJBDKM))
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.PAIMPECKCHM.Remove(CS_0024_003C_003E8__locals1.roomId);
				return;
			}
			if (!CS_0024_003C_003E8__locals1.isOutfitChange)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomDynamicFurnitureLoaded, CS_0024_003C_003E8__locals1._003C_003E4__this, new uint[2] { placement.FGGOFDJBDKM, placement.FCPGFIFHLFO });
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomSingleFurnitureLoaded, CS_0024_003C_003E8__locals1._003C_003E4__this, new uint[2] { placement.FGGOFDJBDKM, placement.FCPGFIFHLFO });
				if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FHBLCJGIGMF(CS_0024_003C_003E8__locals1.roomId))
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, CS_0024_003C_003E8__locals1._003C_003E4__this, CS_0024_003C_003E8__locals1.roomId);
				}
			}
			if (CS_0024_003C_003E8__locals1.pendingCount <= 0)
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.PAIMPECKCHM.Remove(CS_0024_003C_003E8__locals1.roomId);
				CS_0024_003C_003E8__locals1._003C_003E4__this.NAIKMPDLJKF(CS_0024_003C_003E8__locals1.roomId);
				CS_0024_003C_003E8__locals1._003C_003E4__this.KAMHFNPIAGN();
				LoggerHelper.Info($"[CustomEdit] 主题 {CS_0024_003C_003E8__locals1.themeGroup} 加载完成，房间 {CS_0024_003C_003E8__locals1.roomId} 共 {CS_0024_003C_003E8__locals1.placements.Count} 件家具");
			}
		}
	}

	[CompilerGenerated]
	private sealed class CLJMJJECELA
	{
		public int version;

		public JDMKLIPEKKE _003C_003E4__this;

		public uint roomId;

		public Dictionary<uint, IDPELMDLEKL> changedItems;

		public List<uint> uninstallUids;

		public FPMEMJGMAJF callback;

		internal void FCNIOKFIMIA(int errCode)
		{
			if (version == _003C_003E4__this.FICCEDJAOOO)
			{
				if (errCode == -1000001)
				{
					Singleton<ELCLECKEIGP>.Instance.AJKPEKOPCGH(roomId, changedItems, uninstallUids);
					LoggerHelper.Info($"[CustomEdit] 保存房间 {roomId} 成功");
				}
				else
				{
					LoggerHelper.Error($"[CustomEdit] 保存房间 {roomId} 失败，错误码: {errCode}");
				}
				callback?.Invoke(errCode);
			}
		}

		public CLJMJJECELA()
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
	private sealed class DFDFBEDABLO
	{
		public bool completed;

		public int version;

		public JDMKLIPEKKE _003C_003E4__this;

		public uint roomId;

		public bool removeSelected;

		public uint placementId;

		public DFDFBEDABLO()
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

		internal void JLMLLMIIPEK(int errCode)
		{
			if (completed || version != _003C_003E4__this.FICCEDJAOOO)
			{
				return;
			}
			completed = true;
			_003C_003E4__this.MABNPLEAKPK = false;
			bool oMKDCEKDPNK = _003C_003E4__this.OMKDCEKDPNK;
			_003C_003E4__this.OMKDCEKDPNK = false;
			if (errCode != -1000001)
			{
				if (oMKDCEKDPNK)
				{
					_003C_003E4__this.LAIOBHLENIB(AIDNDBJEMIK: false, roomId);
				}
				return;
			}
			if (removeSelected)
			{
				_003C_003E4__this.NHNNIHDMJJB(roomId, placementId);
				_003C_003E4__this.LDAJEIHECAE = 0u;
			}
			_003C_003E4__this.LAIOBHLENIB(AIDNDBJEMIK: true, roomId);
			Singleton<FHBNACNALEO>.Instance.IJMPKCOGDNG();
		}
	}

	[CompilerGenerated]
	private sealed class GIPIKACMENG
	{
		public uint surfacePlacementId;

		public OEOHBJGGFKH grid;

		public float followWorldY;

		public JDMKLIPEKKE _003C_003E4__this;

		public uint roomId;

		internal bool MMEANBHBMKB(List<Vector2Int> checkCells)
		{
			if (surfacePlacementId == 0)
			{
				return grid.DLHGLOECPMF(checkCells, followWorldY);
			}
			return grid.DLHGLOECPMF(checkCells);
		}

		public GIPIKACMENG()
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
	private sealed class MNOHABOHDDF
	{
		public bool checkHeight;

		public GIPIKACMENG CS_0024_003C_003E8__locals1;

		public MNOHABOHDDF()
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

		internal float? CAINMNLINFO(Vector2Int cand)
		{
			if (!checkHeight)
			{
				return null;
			}
			return CS_0024_003C_003E8__locals1._003C_003E4__this.MKKKEPGPOIB(CS_0024_003C_003E8__locals1.grid.ECODGCKNFCL(cand), CS_0024_003C_003E8__locals1.roomId);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct NJNKONLGALN
	{
		public int bestDistSq;

		public List<Vector2Int> cells;

		public AFFKAAPDEDD wallGrid;

		public int n;

		public Vector2Int localPivot;

		public Vector2Int pivotGrid;
	}

	[CompilerGenerated]
	private sealed class GJLPIEFDPOJ
	{
		public JDMKLIPEKKE _003C_003E4__this;

		public PJOLOJOBHBJ placement;

		public uint colliderCacheId;

		public Action onComplete;

		internal void JPLJDFADGIB(string path, UnityEngine.Object obj, object userData)
		{
			GameObject gameObject = obj as GameObject;
			if (gameObject != null)
			{
				FLAGLEKCAHO(gameObject.transform, NACKOCGAGBE.KPDAGMPMJAM);
			}
			_003C_003E4__this.JFJHNPDPCNC(placement, gameObject, colliderCacheId, onComplete);
			_003C_003E4__this.CILHFCICPHD(gameObject);
		}

		public GJLPIEFDPOJ()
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

		internal void PGBPKKMJIJP(string path, UnityEngine.Object obj, object userData)
		{
			GameObject gameObject = obj as GameObject;
			if (gameObject != null)
			{
				FLAGLEKCAHO(gameObject.transform, NACKOCGAGBE.KPDAGMPMJAM);
			}
			_003C_003E4__this.JFJHNPDPCNC(placement, gameObject, colliderCacheId, onComplete);
			_003C_003E4__this.CILHFCICPHD(gameObject);
		}

		internal void DNDNLCCAOFH(string path, UnityEngine.Object obj, object userData)
		{
			GameObject gameObject = obj as GameObject;
			if (gameObject != null)
			{
				FLAGLEKCAHO(gameObject.transform, NACKOCGAGBE.KPDAGMPMJAM);
			}
			_003C_003E4__this.JFJHNPDPCNC(placement, gameObject, colliderCacheId, onComplete);
			_003C_003E4__this.CILHFCICPHD(gameObject);
		}

		internal void NKEBAAHJCOD(GameObject go)
		{
			_003C_003E4__this.JFJHNPDPCNC(placement, go, colliderCacheId, onComplete);
		}
	}

	[CompilerGenerated]
	private sealed class EMHIAPLAHMM
	{
		public PJOLOJOBHBJ placement;

		public string commanderName;

		public PGCFGCPGOCP emojiData;

		public string spineName;

		internal void GCKCNJBGPCE(string path, UnityEngine.Object o, object u)
		{
			GameObject gameObject = (GameObject)o;
			if (gameObject == null)
			{
				return;
			}
			if (placement.MMNLLHAPPOH == null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				return;
			}
			Transform transform = placement.MMNLLHAPPOH.transform.Find("FG");
			if (transform == null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				return;
			}
			gameObject.transform.SetParent(transform, worldPositionStays: false);
			placement.IKCIEIGEMJB.Add(gameObject);
		}

		internal void MECOEEMDBNA(string path, UnityEngine.Object o, object u)
		{
			GameObject gameObject = (GameObject)o;
			if (gameObject == null)
			{
				return;
			}
			if (placement.MMNLLHAPPOH == null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				return;
			}
			Transform transform = placement.MMNLLHAPPOH.transform.Find("LeftSpine");
			if (transform == null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				return;
			}
			gameObject.transform.SetParent(transform, worldPositionStays: false);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.layer = KBEBLHEANKM.HFBHJCMDEBI;
			GFSpine component = gameObject.GetComponent<GFSpine>();
			component.DFGBMGNIAOB(NMBFAHLNFFF: true);
			component.PBEDHJLFBHF(spineName);
			component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
			component.GCOMOJDHOPL(IGFSpine.PPLAIOHHFIO.Left);
			placement.IKCIEIGEMJB.Add(gameObject);
		}

		public EMHIAPLAHMM()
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

		internal void KGCHCAPDECD(string path, UnityEngine.Object o, object u)
		{
			GameObject gameObject = (GameObject)o;
			if (gameObject == null)
			{
				return;
			}
			if (placement.MMNLLHAPPOH == null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				return;
			}
			Transform transform = placement.MMNLLHAPPOH.transform.Find("RightSpine");
			if (transform == null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				return;
			}
			gameObject.transform.SetParent(transform, worldPositionStays: false);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.layer = KBEBLHEANKM.HFBHJCMDEBI;
			GFSpine component = gameObject.GetComponent<GFSpine>();
			component.DFGBMGNIAOB(NMBFAHLNFFF: true);
			component.PBEDHJLFBHF(commanderName);
			component.PADJHECFOCO(0, "idle", EIJJJNEBLLN: true);
			if (emojiData != null)
			{
				component.PADJHECFOCO(1, emojiData.EILNLHFLFDP, EIJJJNEBLLN: true);
			}
			placement.IKCIEIGEMJB.Add(gameObject);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct OEJHLHJBOHI
	{
		public List<Vector2> poly;

		public int n;

		public Vector2 b0;

		public Vector2 b1;

		public Vector2 b2;

		public Vector2 b3;
	}

	[CompilerGenerated]
	private sealed class HPGDLDGPMPH
	{
		public JDMKLIPEKKE _003C_003E4__this;

		public PJOLOJOBHBJ placement;

		public uint roomId;

		public RaycastHit hit;

		internal void DALEAPGMJAN()
		{
			if (_003C_003E4__this.GMGJGICNBJH.ContainsKey(placement.FGGOFDJBDKM))
			{
				_003C_003E4__this.BBAIDCGJIAF(roomId, placement.FGCKOBMEKBH);
				_003C_003E4__this.PPFEDCHKAEK(DOPNDNCHIAB: true);
				_003C_003E4__this.EBENAPOBIBF(roomId, _003C_003E4__this.LDAJEIHECAE);
				placement.GPMJNEKMNGG = ((placement.IBABPPPKDJB != MLNEPHKNBIG.WallOrnament) ? _003C_003E4__this.LIAFOIADGNL(hit.point) : 0);
				_003C_003E4__this.NLBCOCOPMOI(roomId, _003C_003E4__this.LDAJEIHECAE, hit, default, CNDFIBEEAAN: false);
				_003C_003E4__this.FEOCPEJHPHK(roomId, placement);
			}
		}

		public HPGDLDGPMPH()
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
	private sealed class BIABEFDLBCF
	{
		public JDMKLIPEKKE _003C_003E4__this;

		public PJOLOJOBHBJ placement;

		public uint roomId;

		public RaycastHit hit;

		public BIABEFDLBCF()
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

		internal void HMFJEOOANMF()
		{
			if (_003C_003E4__this.GMGJGICNBJH.ContainsKey(placement.FGGOFDJBDKM))
			{
				_003C_003E4__this.BBAIDCGJIAF(roomId, placement.FGCKOBMEKBH);
				_003C_003E4__this.PPFEDCHKAEK(DOPNDNCHIAB: true);
				_003C_003E4__this.EBENAPOBIBF(roomId, _003C_003E4__this.LDAJEIHECAE);
				placement.GPMJNEKMNGG = ((placement.IBABPPPKDJB != MLNEPHKNBIG.WallOrnament) ? _003C_003E4__this.LIAFOIADGNL(hit.point, GNPHKCDCKGO: true) : 0);
				_003C_003E4__this.NLBCOCOPMOI(roomId, _003C_003E4__this.LDAJEIHECAE, hit, default, CNDFIBEEAAN: false);
				_003C_003E4__this.FEOCPEJHPHK(roomId, placement);
			}
		}
	}

	[CompilerGenerated]
	private sealed class JHHLHOJKFFH
	{
		public bool isOnGround;

		public Vector3 worldPos;

		public JHHLHOJKFFH()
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

		internal float? FEIPCOBODFA(Vector2Int _)
		{
			if (!isOnGround)
			{
				return null;
			}
			return worldPos.y;
		}
	}

	[CompilerGenerated]
	private sealed class HOOLJBOGENE
	{
		public JDMKLIPEKKE _003C_003E4__this;

		public uint roomId;

		public PJOLOJOBHBJ placement;

		internal bool HPNPEDEJLIN(uint occupantId)
		{
			if (_003C_003E4__this.MIJJBCDJAMC(roomId, occupantId, out var FGBBNAOCOJJ))
			{
				return _003C_003E4__this.BLFOEJILJML.AHIKBHGHAMB(FGBBNAOCOJJ, placement);
			}
			return false;
		}

		public HOOLJBOGENE()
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct NOHBKOJELLP
	{
		public int bestDistSq;

		public Vector2Int pivotGrid;

		public Func<Vector2Int, float?> resolveCheckY;

		public List<Vector2Int> cells;

		public OEOHBJGGFKH grid;

		public int n;

		public Vector2Int localPivot;
	}

	private static readonly List<PJOLOJOBHBJ> LLGMMFINNHA = new List<PJOLOJOBHBJ>();

	private const float OEHNDJHMNMK = 0.05f;

	private const float NHGCDIEAJMF = 0.1f;

	private readonly Dictionary<uint, OEOHBJGGFKH> ADFBFBNKJEA = new Dictionary<uint, OEOHBJGGFKH>();

	private readonly Dictionary<uint, Dictionary<uint, AFFKAAPDEDD>> HEEOHINBOOF = new Dictionary<uint, Dictionary<uint, AFFKAAPDEDD>>();

	private readonly Dictionary<uint, List<PJOLOJOBHBJ>> GMGJGICNBJH = new Dictionary<uint, List<PJOLOJOBHBJ>>();

	private readonly Dictionary<uint, Dictionary<uint, PJOLOJOBHBJ>> EFKECIKECGC = new Dictionary<uint, Dictionary<uint, PJOLOJOBHBJ>>();

	private readonly Dictionary<uint, KLLDMIMADFA> DKJOPGJNBBI = new Dictionary<uint, KLLDMIMADFA>();

	private readonly Dictionary<uint, LCGEBHBODNI> MHLHGALFKMI = new Dictionary<uint, LCGEBHBODNI>();

	private readonly List<Vector2Int> GPHIMGNENMO = new List<Vector2Int>(1);

	private readonly Dictionary<uint, Dictionary<GameObject, uint>> NDNPEBEAHGG = new Dictionary<uint, Dictionary<GameObject, uint>>();

	private readonly Dictionary<uint, bool> PAIMPECKCHM = new Dictionary<uint, bool>();

	[CompilerGenerated]
	private uint ABOEPMAGEHO__BackingField;

	[CompilerGenerated]
	private PJOLOJOBHBJ MNKNNHFANKK__BackingField;

	private MDMFKPKEGDA BLFOEJILJML;

	private readonly RaycastHit[] BNPKJFJIMOE = new RaycastHit[20];

	private readonly RaycastHit[] AGGODAOOLPL = new RaycastHit[20];

	private bool PBINGCFPCND;

	private const float MEICGMMBOCO = 0.01f;

	private GCCJCEPFECO HIPOOHAOPAA;

	private readonly Dictionary<uint, Dictionary<Vector2Int, float>> INEKLLCAHMF = new Dictionary<uint, Dictionary<Vector2Int, float>>();

	private readonly Dictionary<uint, Dictionary<Vector2Int, float>> FLBDGGEEHMF = new Dictionary<uint, Dictionary<Vector2Int, float>>();

	private readonly Dictionary<uint, Dictionary<Vector2Int, float>> GFPLDDHIGPH = new Dictionary<uint, Dictionary<Vector2Int, float>>();

	private readonly Dictionary<uint, HashSet<Vector2Int>> EIMKGNEANAF = new Dictionary<uint, HashSet<Vector2Int>>();

	private readonly Dictionary<uint, HashSet<Vector2Int>> KEABEDELFDO = new Dictionary<uint, HashSet<Vector2Int>>();

	private readonly Dictionary<uint, HashSet<Vector2Int>> MJEDNDMFLEN = new Dictionary<uint, HashSet<Vector2Int>>();

	public const uint ALHAFIKAMJN = 10000000u;

	public const uint IFCPNBAPEMM = 20000000u;

	private readonly HashSet<uint> LPHHNIBDMEN = new HashSet<uint> { 14u };

	private readonly Dictionary<uint, List<(Vector3 localCenter, Vector3 localSize)>> IHLJLCDMAGC = new Dictionary<uint, List<(Vector3, Vector3)>>();

	private readonly Dictionary<uint, List<(Vector3 localCenter, Vector3 localSize)>> NBAMIEPAAKB = new Dictionary<uint, List<(Vector3, Vector3)>>();

	private readonly Dictionary<uint, List<FLCNCCAKGDM>> HEAFJPBAECB = new Dictionary<uint, List<FLCNCCAKGDM>>();

	private readonly Dictionary<uint, List<(Vector3 localCenter, Vector3 localSize)>> FNGMDPLCANJ = new Dictionary<uint, List<(Vector3, Vector3)>>();

	private readonly Dictionary<uint, List<(Vector3 localCenter, Vector3 localSize)>> EBFCADANPGK = new Dictionary<uint, List<(Vector3, Vector3)>>();

	private readonly Dictionary<uint, List<(Vector3 localCenter, Vector3 boxSize, Matrix4x4 localToRoot)>> IDDNDIGPBKA = new Dictionary<uint, List<(Vector3, Vector3, Matrix4x4)>>();

	private readonly Dictionary<uint, List<(Vector3 localCenter, Vector3 localSize)>> FMHLFPAJPFP = new Dictionary<uint, List<(Vector3, Vector3)>>();

	private readonly Dictionary<uint, List<(Vector3 localCenter, Vector3 localSize)>> LLNIIKDCPPD = new Dictionary<uint, List<(Vector3, Vector3)>>();

	private readonly Dictionary<uint, List<(Vector3 localCenter, Vector3 localSize)>> COFICGINBML = new Dictionary<uint, List<(Vector3, Vector3)>>();

	private readonly List<(Vector3, Vector3)> LLBKNFMLBBO = new List<(Vector3, Vector3)>();

	private readonly List<AIPOBJFNOMO> JHBMEIGIAHM = new List<AIPOBJFNOMO>();

	private readonly List<AIPOBJFNOMO> NOENDFPFJGF = new List<AIPOBJFNOMO>();

	private bool EBIEOOABMCM;

	private bool MABNPLEAKPK;

	private bool OMKDCEKDPNK;

	private int FICCEDJAOOO;

	private uint LDAJEIHECAE;

	private bool GKOFHGKBKPG;

	private bool KIAPCEPAPIJ;

	private List<Vector2Int> AJGHBNAHEMP;

	private List<Vector2Int> DHDNNHFGKOG;

	private List<Vector2Int> DOLBHGDLPKH;

	private Dictionary<Vector2Int, float> GIJICNMMOOJ;

	private bool ONJCPKBONCB;

	private bool HFOGOCBENEA;

	private Vector3 KLHFMPLKLCA;

	private uint INLEHDKDJKJ;

	private List<CNCIOIMNMLC> CALDNJCJGMD;

	private HashSet<uint> KALPBCDPADD;

	private bool GIHAIHINJEE;

	private uint NONFDNLGBFC;

	private uint NJJKDANACJE;

	private uint DDJHAHIEMIB;

	private const float EBLLBCNBCIN = 0.1f;

	public const float MEAEFLHLMKG = 0.2f;

	public const float EOFCENFPMLE = 0.05f;

	public uint PIEELHAFJED
	{
		[CompilerGenerated]
		get
		{
			return ABOEPMAGEHO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ABOEPMAGEHO__BackingField = value;
		}
	}

	public PJOLOJOBHBJ NLJEKPCFGBG
	{
		[CompilerGenerated]
		get
		{
			return MNKNNHFANKK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MNKNNHFANKK__BackingField = value;
		}
	}

	public bool AEELHJEDCJC
	{
		get
		{
			if (DOLBHGDLPKH != null)
			{
				return DOLBHGDLPKH.Count == 0;
			}
			return false;
		}
	}

	public bool KLLCEPDFNLB => EBIEOOABMCM;

	public bool ONDMAEANHEA => MABNPLEAKPK;

	public bool FKEMMBDLNLJ => ONJCPKBONCB;

	private List<FLCNCCAKGDM> DNFDNGHNEGB(PJOLOJOBHBJ FGBBNAOCOJJ)
	{
		List<FLCNCCAKGDM> list = new List<FLCNCCAKGDM>();
		if (!NBAMIEPAAKB.TryGetValue(FGBBNAOCOJJ.FCPGFIFHLFO, out List<(Vector3, Vector3)> value))
		{
			return list;
		}
		Vector3 nMKNAJPAIIM = FGBBNAOCOJJ.NMKNAJPAIIM;
		int gPMJNEKMNGG = FGBBNAOCOJJ.GPMJNEKMNGG;
		foreach (var item3 in value)
		{
			Vector3 item = item3.Item1;
			Vector3 item2 = item3.Item2;
			Vector3 vector = LGIHGEDOHDE(item, gPMJNEKMNGG);
			Vector3 vector2 = IDOGJLFNNGO(item2, gPMJNEKMNGG);
			Vector3 vector3 = nMKNAJPAIIM + vector;
			Vector3 vector4 = vector2 * 0.5f;
			list.Add(new FLCNCCAKGDM
			{
				AONBOMAEOHM = vector3.x - vector4.x,
				IPECNGCHNGO = vector3.x + vector4.x,
				GBOCHNIMIFF = vector3.y - vector4.y,
				KNANNLAAHBJ = vector3.y + vector4.y,
				NPGHDHCADLC = vector3.z - vector4.z,
				FEJKEEJAKIO = vector3.z + vector4.z
			});
		}
		return list;
	}

	private static AFFKAAPDEDD DKLMKCMHPGP(BoxCollider PEOMDIHIEGP, uint IOFIAEPHKGL)
	{
		Vector3 center = PEOMDIHIEGP.center;
		Vector3 size = PEOMDIHIEGP.size;
		Transform transform = PEOMDIHIEGP.transform;
		float nAHINAHLMEK = OEOHBJGGFKH.NAHINAHLMEK;
		Vector3 vector = transform.TransformPoint(new Vector3(center.x - size.x * 0.5f, center.y - size.y * 0.5f, center.z + size.z * 0.5f));
		Vector3 vector2 = transform.TransformPoint(new Vector3(center.x + size.x * 0.5f, center.y - size.y * 0.5f, center.z + size.z * 0.5f));
		Vector3 vector3 = transform.TransformPoint(new Vector3(center.x - size.x * 0.5f, center.y + size.y * 0.5f, center.z + size.z * 0.5f));
		Vector3 lLIALCNKGJD = vector2 - vector;
		Vector3 mJLBEBJGNJF = vector3 - vector;
		float magnitude = lLIALCNKGJD.magnitude;
		float magnitude2 = mJLBEBJGNJF.magnitude;
		if (magnitude < 0.0001f || magnitude2 < 0.0001f)
		{
			return null;
		}
		int gJENEDKFPHB = Mathf.Max(1, Mathf.CeilToInt(magnitude / nAHINAHLMEK - 0.0001f));
		int jAIBHNIGLJH = Mathf.Max(1, Mathf.CeilToInt(magnitude2 / nAHINAHLMEK - 0.0001f));
		return new AFFKAAPDEDD(IOFIAEPHKGL, vector, lLIALCNKGJD, mJLBEBJGNJF, gJENEDKFPHB, jAIBHNIGLJH);
	}

	private HashSet<Vector2Int> MFLCDFMHEDE(OEOHBJGGFKH JCMPGFFGENB, uint FCPGFIFHLFO, Vector3 MJKKFAGFKPA, int GPMJNEKMNGG)
	{
		HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
		if (CLDDMALOPNE(FCPGFIFHLFO))
		{
			foreach (Vector2Int item in AGMJKAMCOGM(JCMPGFFGENB, FCPGFIFHLFO, MJKKFAGFKPA, GPMJNEKMNGG))
			{
				hashSet.Add(item);
			}
		}
		if (PLPCOGANDBI(FCPGFIFHLFO))
		{
			foreach (Vector2Int item2 in APCOGAEKFFN(JCMPGFFGENB, FCPGFIFHLFO, MJKKFAGFKPA, GPMJNEKMNGG))
			{
				hashSet.Add(item2);
			}
		}
		return hashSet;
	}

	private void MAHELGBMIGH(uint FGGOFDJBDKM, uint FGCKOBMEKBH)
	{
		if (EFKECIKECGC.TryGetValue(FGGOFDJBDKM, out var value))
		{
			value.Remove(FGCKOBMEKBH);
		}
	}

	private bool GLIPBEKHHFL(uint NOCNOKBDFDD)
	{
		CICEIHNEBKK dataById = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(NOCNOKBDFDD);
		if (dataById == null)
		{
			return false;
		}
		uint num = dataById.DBBILEEFMPI;
		DOCDMBPHLAF dataById2 = LKPKEOCIFAI.IDMBAGBLMNC.GetDataById(num);
		if (dataById2 == null || dataById2.BJHIGAPDGBP.Count == 0)
		{
			return false;
		}
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		foreach (uint item in dataById2.BJHIGAPDGBP)
		{
			MFLBMHINIFA dataById3 = LKPKEOCIFAI.MOOIJAEABAI.GetDataById(item);
			if (dataById3 != null)
			{
				uint key = dataById3.EMFLAKIJLKP;
				if (!dictionary.ContainsKey(key))
				{
					dictionary.set_Item(key, 0);
				}
				dictionary.get_Item(key)++;
			}
		}
		foreach (KeyValuePair<uint, int> item2 in dictionary)
		{
			uint key2 = item2.Key;
			int value = item2.Value;
			LEHLFIHMDPK dataById4 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(key2);
			if (dataById4 != null)
			{
				uint num2 = dataById4.CICBJAGANKJ;
				if (num2 != 0 && Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(num2, MDNIILLFDAD: false, 0L) < value)
				{
					LoggerHelper.Error($"数量不足，无法应用该主题。themeGroup={NOCNOKBDFDD}");
					return false;
				}
			}
		}
		return true;
	}

	private void NLBCOCOPMOI(uint FGGOFDJBDKM, uint FGCKOBMEKBH, RaycastHit HCAMKFEPJJI, Vector3 CLCCKHCNGFP = default(Vector3), bool CNDFIBEEAAN = true)
	{
		GIPIKACMENG gIPIKACMENG = new GIPIKACMENG();
		gIPIKACMENG._003C_003E4__this = this;
		gIPIKACMENG.roomId = FGGOFDJBDKM;
		gIPIKACMENG.grid = FIKODBJHGOF(gIPIKACMENG.roomId);
		MIJJBCDJAMC(gIPIKACMENG.roomId, FGCKOBMEKBH, out var FGBBNAOCOJJ);
		if (gIPIKACMENG.grid == null || FGBBNAOCOJJ == null)
		{
			return;
		}
		if (FGBBNAOCOJJ.IBABPPPKDJB == MLNEPHKNBIG.WallOrnament)
		{
			POPMONAKHIB(gIPIKACMENG.roomId, FGCKOBMEKBH, HCAMKFEPJJI);
			return;
		}
		Vector3 mJKKFAGFKPA = HCAMKFEPJJI.point + OKCGLIACPLG(CLCCKHCNGFP, HCAMKFEPJJI);
		Vector2Int vector2Int = gIPIKACMENG.grid.ECKIIOJOJLF(mJKKFAGFKPA);
		if (vector2Int.x < 0 || vector2Int.x >= gIPIKACMENG.grid.EJIPGJNPBFF.x || vector2Int.y < 0 || vector2Int.y >= gIPIKACMENG.grid.EJIPGJNPBFF.y)
		{
			vector2Int = new Vector2Int(Mathf.Clamp(vector2Int.x, 0, gIPIKACMENG.grid.EJIPGJNPBFF.x - 1), Mathf.Clamp(vector2Int.y, 0, gIPIKACMENG.grid.EJIPGJNPBFF.y - 1));
		}
		(uint, float, float, string, bool) tuple = JJEMKKKNELK(gIPIKACMENG.roomId, FGCKOBMEKBH, HCAMKFEPJJI, FGBBNAOCOJJ.LCFFDOIJLOM, FGBBNAOCOJJ.IBABPPPKDJB, gIPIKACMENG.grid);
		string eKIIHHPDCDG;
		(gIPIKACMENG.surfacePlacementId, _, gIPIKACMENG.followWorldY, eKIIHHPDCDG, _) = tuple;
		if (tuple.Item5 & CNDFIBEEAAN)
		{
			return;
		}
		Vector3 mJKKFAGFKPA2 = gIPIKACMENG.grid.ECODGCKNFCL(vector2Int);
		if (gIPIKACMENG.surfacePlacementId == 0)
		{
			gIPIKACMENG.followWorldY = MKKKEPGPOIB(mJKKFAGFKPA2, gIPIKACMENG.roomId);
		}
		List<Vector2Int> list = GAFPJBHMIDK(NMKNAJPAIIM: new Vector3(mJKKFAGFKPA2.x, gIPIKACMENG.followWorldY, mJKKFAGFKPA2.z), JCMPGFFGENB: gIPIKACMENG.grid, FCPGFIFHLFO: FGBBNAOCOJJ.FCPGFIFHLFO, GPMJNEKMNGG: FGBBNAOCOJJ.GPMJNEKMNGG);
		if (!gIPIKACMENG.MMEANBHBMKB(list))
		{
			MNOHABOHDDF CS_0024_003C_003E8__locals15 = new MNOHABOHDDF();
			CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1 = gIPIKACMENG;
			CS_0024_003C_003E8__locals15.checkHeight = CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.surfacePlacementId == 0;
			Func<Vector2Int, float?> kAOLBHPPGLB = (Vector2Int cand) => (!CS_0024_003C_003E8__locals15.checkHeight) ? ((float?)null) : new float?(CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1._003C_003E4__this.MKKKEPGPOIB(CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.grid.ECODGCKNFCL(cand), CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.roomId));
			if (!JDPINJPBHLP(CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.grid, list, vector2Int, kAOLBHPPGLB, out var IJMGJLKFNMD, out var BNMOKNLOMOF) && !AAFOHGHDGOJ(CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.grid, list, vector2Int, kAOLBHPPGLB, out IJMGJLKFNMD, BNMOKNLOMOF))
			{
				if (CNDFIBEEAAN)
				{
					return;
				}
			}
			else
			{
				vector2Int = IJMGJLKFNMD;
				mJKKFAGFKPA2 = CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.grid.ECODGCKNFCL(vector2Int);
				if (CS_0024_003C_003E8__locals15.checkHeight)
				{
					CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.followWorldY = MKKKEPGPOIB(mJKKFAGFKPA2, CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.roomId);
				}
				list = GAFPJBHMIDK(NMKNAJPAIIM: new Vector3(mJKKFAGFKPA2.x, CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.followWorldY, mJKKFAGFKPA2.z), JCMPGFFGENB: CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.grid, FCPGFIFHLFO: FGBBNAOCOJJ.FCPGFIFHLFO, GPMJNEKMNGG: FGBBNAOCOJJ.GPMJNEKMNGG);
			}
		}
		if (HCAMKFEPJJI.collider == null)
		{
			Ray pFBDLDGDKLI = new Ray(new Vector3(mJKKFAGFKPA2.x, HCAMKFEPJJI.point.y, mJKKFAGFKPA2.z), Vector3.down);
			if (BDGKONKNBKK(pFBDLDGDKLI, out var PLDNADKNAIA, out var _))
			{
				(uint surfaceId, float surfaceHitY, float worldY, string surfaceTag, bool blockedByNonStackable) tuple3 = JJEMKKKNELK(gIPIKACMENG.roomId, FGCKOBMEKBH, PLDNADKNAIA, FGBBNAOCOJJ.LCFFDOIJLOM, FGBBNAOCOJJ.IBABPPPKDJB, gIPIKACMENG.grid);
				var (surfacePlacementId, _, followWorldY, text, _) = tuple3;
				if (!tuple3.blockedByNonStackable)
				{
					gIPIKACMENG.surfacePlacementId = surfacePlacementId;
					eKIIHHPDCDG = text;
					gIPIKACMENG.followWorldY = followWorldY;
				}
			}
		}
		if (gIPIKACMENG.surfacePlacementId == 0)
		{
			gIPIKACMENG.followWorldY = MKKKEPGPOIB(mJKKFAGFKPA2, gIPIKACMENG.roomId);
		}
		Vector3 vector = new Vector3(mJKKFAGFKPA2.x, gIPIKACMENG.followWorldY, mJKKFAGFKPA2.z);
		if ((AJGHBNAHEMP != null && AJGHBNAHEMP.Count == list.Count) & CNDFIBEEAAN)
		{
			bool flag = true;
			for (int num = 0; num < list.Count; num++)
			{
				if (list.get_Item(num) != AJGHBNAHEMP.get_Item(num))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return;
			}
		}
		AJGHBNAHEMP = list;
		FGBBNAOCOJJ.CKCAOMJBIKB = gIPIKACMENG.grid.ECKIIOJOJLF(vector);
		FGBBNAOCOJJ.NMKNAJPAIIM = vector;
		LBMLPDBDJLC(FGBBNAOCOJJ);
		HJPFOPJMCCP(gIPIKACMENG.roomId, FGBBNAOCOJJ, NCOMLPIBNOA: false);
		OCJCAMOPJOA(gIPIKACMENG.roomId, gIPIKACMENG.grid, FGBBNAOCOJJ, list, vector, gIPIKACMENG.followWorldY, gIPIKACMENG.surfacePlacementId, eKIIHHPDCDG);
	}

	private HashSet<uint> BBAIDCGJIAF(uint FGGOFDJBDKM, uint FGCKOBMEKBH)
	{
		MIJJBCDJAMC(FGGOFDJBDKM, FGCKOBMEKBH, out var FGBBNAOCOJJ);
		if (FGBBNAOCOJJ == null || !FGBBNAOCOJJ.EMBMPACLNEE)
		{
			return new HashSet<uint>();
		}
		NLJEKPCFGBG = FGBBNAOCOJJ;
		NJACMCMNJEO(FGBBNAOCOJJ, GFDABLKFBKG: true);
		if (FGBBNAOCOJJ.MMNLLHAPPOH != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.GEEKAHDOMJH(FGBBNAOCOJJ.MMNLLHAPPOH);
		}
		MonoSingleton<LobbyCameraFirstPersonController>.IMEHFOJFKKB.FMMNBNNIBKL(NLJEKPCFGBG.DIFPDBHBDAA != 0 || NLJEKPCFGBG.IBABPPPKDJB == MLNEPHKNBIG.WallOrnament);
		return new HashSet<uint> { FGCKOBMEKBH };
	}

	private void POPMONAKHIB(uint FGGOFDJBDKM, uint FGCKOBMEKBH, RaycastHit HCAMKFEPJJI)
	{
		MIJJBCDJAMC(FGGOFDJBDKM, FGCKOBMEKBH, out var FGBBNAOCOJJ);
		if (FGBBNAOCOJJ == null)
		{
			return;
		}
		RaycastHit JKHBCNNBLHB;
		uint num;
		if (HCAMKFEPJJI.collider != null && HCAMKFEPJJI.collider.gameObject.layer == NACKOCGAGBE.PJHLADMGOIM)
		{
			JKHBCNNBLHB = HCAMKFEPJJI;
			num = OJDMIHPMFGA(HCAMKFEPJJI.collider.gameObject.name);
		}
		else if (IFNCGBKGKIA(out JKHBCNNBLHB))
		{
			num = OJDMIHPMFGA(JKHBCNNBLHB.collider.gameObject.name);
		}
		else
		{
			if (FGBBNAOCOJJ.IOFIAEPHKGL == 0)
			{
				return;
			}
			AFFKAAPDEDD aFFKAAPDEDD = GIHEODFDNDO(FGGOFDJBDKM, FGBBNAOCOJJ.IOFIAEPHKGL);
			if (aFFKAAPDEDD == null || !EGMFGGCACGL(aFFKAAPDEDD, out var PLBJLNMMDCI))
			{
				return;
			}
			JKHBCNNBLHB = new RaycastHit
			{
				point = PLBJLNMMDCI
			};
			num = FGBBNAOCOJJ.IOFIAEPHKGL;
		}
		AFFKAAPDEDD aFFKAAPDEDD2 = GIHEODFDNDO(FGGOFDJBDKM, num);
		if (aFFKAAPDEDD2 == null)
		{
			return;
		}
		Vector2Int vector2Int = LLCOFGOGICB(aFFKAAPDEDD2, aFFKAAPDEDD2.ECKIIOJOJLF(JKHBCNNBLHB.point));
		Vector3 vector = aFFKAAPDEDD2.ECODGCKNFCL(vector2Int);
		List<Vector2Int> list = FDDKFMBCJDH(aFFKAAPDEDD2, FGBBNAOCOJJ.FCPGFIFHLFO, vector, FGBBNAOCOJJ.GPMJNEKMNGG);
		if (!aFFKAAPDEDD2.DLHGLOECPMF(list) || ECIMLGGIMED(aFFKAAPDEDD2, list))
		{
			if (NALLEJMOGIO(aFFKAAPDEDD2, list, vector2Int, out var IJMGJLKFNMD))
			{
				vector2Int = IJMGJLKFNMD;
				vector = aFFKAAPDEDD2.ECODGCKNFCL(vector2Int);
				list = FDDKFMBCJDH(aFFKAAPDEDD2, FGBBNAOCOJJ.FCPGFIFHLFO, vector, FGBBNAOCOJJ.GPMJNEKMNGG);
			}
			else
			{
				vector2Int = FGBBNAOCOJJ.CKCAOMJBIKB;
				vector = FGBBNAOCOJJ.NMKNAJPAIIM;
				list = FDDKFMBCJDH(aFFKAAPDEDD2, FGBBNAOCOJJ.FCPGFIFHLFO, vector, FGBBNAOCOJJ.GPMJNEKMNGG);
			}
		}
		if (FGBBNAOCOJJ.IOFIAEPHKGL != num || !JFOMOMKEIBN(AJGHBNAHEMP, list))
		{
			AJGHBNAHEMP = list;
			FGBBNAOCOJJ.IOFIAEPHKGL = num;
			FGBBNAOCOJJ.CKCAOMJBIKB = vector2Int;
			FGBBNAOCOJJ.NMKNAJPAIIM = vector;
			LBMLPDBDJLC(FGBBNAOCOJJ);
			INLEHDKDJKJ = 0u;
			(bool valid, List<Vector2Int> validCells, List<Vector2Int> invalidCells) tuple = OFNGPGDNBOB(FGGOFDJBDKM, FGBBNAOCOJJ, aFFKAAPDEDD2, list, vector, FGBBNAOCOJJ.GPMJNEKMNGG);
			List<Vector2Int> item = tuple.validCells;
			List<Vector2Int> item2 = tuple.invalidCells;
			JCOJELDNILL(FGGOFDJBDKM, aFFKAAPDEDD2, item, item2);
		}
	}

	private void EJHAIPCHEFG(uint FGGOFDJBDKM, Dictionary<uint, HGOCGFLJGEH> IIBEDHBCDBG, bool PKFIGKGMJCJ)
	{
		LDHEIAJJLPD lDHEIAJJLPD = new LDHEIAJJLPD();
		lDHEIAJJLPD._003C_003E4__this = this;
		lDHEIAJJLPD.roomId = FGGOFDJBDKM;
		if (IIBEDHBCDBG == null || IIBEDHBCDBG.Count == 0)
		{
			LoggerHelper.Error("[CustomEdit] PlacementCore 缓存为空，跳过加载");
			return;
		}
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(lDHEIAJJLPD.roomId);
		if (oEOHBJGGFKH == null)
		{
			LoggerHelper.Error($"[CustomEdit] 房间 {lDHEIAJJLPD.roomId} 网格未初始化，无法加载 cores 数据");
			return;
		}
		if (PAIMPECKCHM.ContainsKey(PIEELHAFJED))
		{
			LoggerHelper.Error($"[CustomEdit] 房间 {PIEELHAFJED} 正在加载家具，无法加载 cores 数据");
			return;
		}
		GBJJMOJLKNP(lDHEIAJJLPD.roomId);
		lDHEIAJJLPD.placements = GMGJGICNBJH.get_Item(lDHEIAJJLPD.roomId);
		if (lDHEIAJJLPD.placements == null)
		{
			lDHEIAJJLPD.placements = new List<PJOLOJOBHBJ>();
			GMGJGICNBJH.set_Item(lDHEIAJJLPD.roomId, lDHEIAJJLPD.placements);
		}
		KLLDMIMADFA kLLDMIMADFA = GMEPIMBOOLN(lDHEIAJJLPD.roomId);
		foreach (HGOCGFLJGEH value in IIBEDHBCDBG.Values)
		{
			uint fCPGFIFHLFO = value.FCPGFIFHLFO;
			uint dIFPDBHBDAA = value.DIFPDBHBDAA;
			uint nOBEINPNNLE = value.NOBEINPNNLE;
			uint lCFFDOIJLOM = 0u;
			MLNEPHKNBIG iBABPPPKDJB = MLNEPHKNBIG.None;
			if (nOBEINPNNLE != 0)
			{
				iBABPPPKDJB = MLNEPHKNBIG.WallOrnament;
			}
			else if (dIFPDBHBDAA != 0)
			{
				iBABPPPKDJB = ((value.IOFIAEPHKGL == 0) ? ((MLNEPHKNBIG)(LKPKEOCIFAI.AKBPJDNDBLC.GetDataById(dIFPDBHBDAA)?.PAPJDGEPNMB ?? 0)) : MLNEPHKNBIG.WallOrnament);
			}
			else if (fCPGFIFHLFO != 0)
			{
				LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(fCPGFIFHLFO);
				if (dataById != null)
				{
					lCFFDOIJLOM = PHKJMGHOLCD(dataById);
				}
			}
			AFFKAAPDEDD aFFKAAPDEDD = ((value.IOFIAEPHKGL != 0) ? GIHEODFDNDO(lDHEIAJJLPD.roomId, value.IOFIAEPHKGL) : null);
			Vector3 nMKNAJPAIIM;
			if (aFFKAAPDEDD != null)
			{
				nMKNAJPAIIM = aFFKAAPDEDD.ECODGCKNFCL(value.CKCAOMJBIKB);
			}
			else
			{
				Vector3 vector = oEOHBJGGFKH.ECODGCKNFCL(value.CKCAOMJBIKB);
				nMKNAJPAIIM = new Vector3(vector.x, value.IIDLNHFNHMB, vector.z);
			}
			PJOLOJOBHBJ pJOLOJOBHBJ = new PJOLOJOBHBJ
			{
				FMIMJPGEAEL = value.MIAONEDPMMA(),
				NMKNAJPAIIM = nMKNAJPAIIM,
				LCFFDOIJLOM = lCFFDOIJLOM,
				IBABPPPKDJB = iBABPPPKDJB,
				EMBMPACLNEE = true
			};
			lDHEIAJJLPD.placements.Add(pJOLOJOBHBJ);
			PFHOFEBNAKL(lDHEIAJJLPD.roomId, pJOLOJOBHBJ);
			if (value.MDCJADGDMAD != 0 && kLLDMIMADFA != null && !kLLDMIMADFA.EGHPPCJIHKA(value.FGCKOBMEKBH, value.MDCJADGDMAD))
			{
				value.MDCJADGDMAD = 0u;
				pJOLOJOBHBJ.MDCJADGDMAD = 0u;
			}
		}
		foreach (PJOLOJOBHBJ item in lDHEIAJJLPD.placements)
		{
			item.HGBPLFLCJFI.Clear();
		}
		foreach (PJOLOJOBHBJ item2 in lDHEIAJJLPD.placements)
		{
			if (item2.MDCJADGDMAD != 0)
			{
				MIJJBCDJAMC(lDHEIAJJLPD.roomId, item2.MDCJADGDMAD, out var FGBBNAOCOJJ);
				if (FGBBNAOCOJJ != null)
				{
					FGBBNAOCOJJ.HGBPLFLCJFI.Add(item2.FGCKOBMEKBH);
					BDKPMCMIMPI(item2, FGBBNAOCOJJ);
				}
			}
		}
		lDHEIAJJLPD.pendingCount = 0;
		PAIMPECKCHM.set_Item(lDHEIAJJLPD.roomId, true);
		using (List<PJOLOJOBHBJ>.Enumerator enumerator2 = lDHEIAJJLPD.placements.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				GNJEPHOJEKN CS_0024_003C_003E8__locals31 = new GNJEPHOJEKN();
				CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1 = lDHEIAJJLPD;
				CS_0024_003C_003E8__locals31.placement = enumerator2.Current;
				if (!CS_0024_003C_003E8__locals31.placement.EMBMPACLNEE)
				{
					continue;
				}
				int num = CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.pendingCount;
				CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.pendingCount = num + 1;
				IJNDAOGJKKD(CS_0024_003C_003E8__locals31.placement, PKFIGKGMJCJ, () =>
				{
					int num2 = CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.pendingCount;
					CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.pendingCount = num2 - 1;
					if (!CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1._003C_003E4__this.GMGJGICNBJH.ContainsKey(CS_0024_003C_003E8__locals31.placement.FGGOFDJBDKM))
					{
						CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1._003C_003E4__this.PAIMPECKCHM.Remove(CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.roomId);
					}
					else
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomDynamicFurnitureLoaded, CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1._003C_003E4__this, new uint[2]
						{
							CS_0024_003C_003E8__locals31.placement.FGGOFDJBDKM,
							CS_0024_003C_003E8__locals31.placement.FCPGFIFHLFO
						});
						Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomSingleFurnitureLoaded, CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1._003C_003E4__this, new uint[2]
						{
							CS_0024_003C_003E8__locals31.placement.FGGOFDJBDKM,
							CS_0024_003C_003E8__locals31.placement.FCPGFIFHLFO
						});
						if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FHBLCJGIGMF(CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.roomId))
						{
							Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1._003C_003E4__this, CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.roomId);
						}
						if (CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.pendingCount <= 0)
						{
							CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1._003C_003E4__this.PAIMPECKCHM.Remove(CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.roomId);
							CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1._003C_003E4__this.KIIPALGAGBO(CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.roomId);
							CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1._003C_003E4__this.NAIKMPDLJKF(CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.roomId);
							CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1._003C_003E4__this.KAMHFNPIAGN();
							LoggerHelper.Info($"[CustomEdit] 从 PlacementCore 加载房间 {CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.roomId} 数据完成，共 {CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.placements.Count} 件物品");
						}
					}
				});
			}
		}
		if (lDHEIAJJLPD.pendingCount <= 0)
		{
			KIIPALGAGBO(lDHEIAJJLPD.roomId);
			NAIKMPDLJKF(lDHEIAJJLPD.roomId);
			KAMHFNPIAGN();
			LoggerHelper.Info($"[CustomEdit] 从 PlacementCore 加载房间 {lDHEIAJJLPD.roomId} 数据完成，共 {lDHEIAJJLPD.placements.Count} 件物品");
		}
	}

	private void PCPPNEAFIMO(PJOLOJOBHBJ FGBBNAOCOJJ)
	{
		GameObject mMNLLHAPPOH = FGBBNAOCOJJ.MMNLLHAPPOH;
		if (mMNLLHAPPOH == null)
		{
			return;
		}
		Transform transform = mMNLLHAPPOH.transform.Find("[EdgeColliders]");
		if (transform == null)
		{
			return;
		}
		for (int num = transform.childCount - 1; num >= 0; num--)
		{
			Transform child = transform.GetChild(num);
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(child.gameObject);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(child.gameObject);
			}
		}
	}

	public void NELHFGFAIKG()
	{
		PJOLOJOBHBJ pJOLOJOBHBJ = ABMLFDKNFGL();
		if (pJOLOJOBHBJ == null || EBIEOOABMCM)
		{
			return;
		}
		EBIEOOABMCM = true;
		BBAIDCGJIAF(PIEELHAFJED, pJOLOJOBHBJ.FGCKOBMEKBH);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyEditInfoPanel);
		LDAJEIHECAE = pJOLOJOBHBJ.FGCKOBMEKBH;
		NMECKHPHPFH(PIEELHAFJED, pJOLOJOBHBJ.FGCKOBMEKBH);
		GKOFHGKBKPG = false;
		KIAPCEPAPIJ = false;
		PPFEDCHKAEK(DOPNDNCHIAB: true);
		KAMHFNPIAGN();
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(PIEELHAFJED);
		if (oEOHBJGGFKH == null)
		{
			return;
		}
		if (pJOLOJOBHBJ.EMNLNGLKPEI)
		{
			AFFKAAPDEDD iHOACKPBDOB = GIHEODFDNDO(PIEELHAFJED, pJOLOJOBHBJ.IOFIAEPHKGL);
			LPGELACICNH(PIEELHAFJED, iHOACKPBDOB, pJOLOJOBHBJ);
			LBMLPDBDJLC(pJOLOJOBHBJ);
			return;
		}
		PPFEDCHKAEK(DOPNDNCHIAB: false);
		Vector3 nMKNAJPAIIM = pJOLOJOBHBJ.NMKNAJPAIIM;
		Vector3 origin = new Vector3(nMKNAJPAIIM.x, nMKNAJPAIIM.y + 0.5f, nMKNAJPAIIM.z);
		Ray pFBDLDGDKLI = new Ray(origin, Vector3.down);
		if (BDGKONKNBKK(pFBDLDGDKLI, out var PLDNADKNAIA, out var _))
		{
			EBENAPOBIBF(PIEELHAFJED, pJOLOJOBHBJ.FGCKOBMEKBH);
			KIIPALGAGBO(PIEELHAFJED, pJOLOJOBHBJ.FGCKOBMEKBH);
			NLBCOCOPMOI(PIEELHAFJED, pJOLOJOBHBJ.FGCKOBMEKBH, PLDNADKNAIA, default, CNDFIBEEAAN: false);
			FEOCPEJHPHK(PIEELHAFJED, pJOLOJOBHBJ);
		}
		PPFEDCHKAEK(DOPNDNCHIAB: true);
		DJNGFNFEGLB(PIEELHAFJED, oEOHBJGGFKH, pJOLOJOBHBJ);
		LBMLPDBDJLC(pJOLOJOBHBJ);
		KLLDMIMADFA kLLDMIMADFA = GMEPIMBOOLN(PIEELHAFJED);
		if (kLLDMIMADFA == null)
		{
			return;
		}
		foreach (uint item in kLLDMIMADFA.NEBOHADLHOC(pJOLOJOBHBJ.FGCKOBMEKBH))
		{
			if (item != pJOLOJOBHBJ.FGCKOBMEKBH)
			{
				MIJJBCDJAMC(PIEELHAFJED, item, out var FGBBNAOCOJJ);
				if (FGBBNAOCOJJ != null)
				{
					LBMLPDBDJLC(FGBBNAOCOJJ);
				}
			}
		}
	}

	private void DJNGFNFEGLB(uint FGGOFDJBDKM, OEOHBJGGFKH JCMPGFFGENB, PJOLOJOBHBJ FGBBNAOCOJJ)
	{
		if (JCMPGFFGENB != null && FGBBNAOCOJJ != null && FGBBNAOCOJJ.EMBMPACLNEE)
		{
			Vector3 nMKNAJPAIIM = FGBBNAOCOJJ.NMKNAJPAIIM;
			List<Vector2Int> cGNLLOMBNLC = (AJGHBNAHEMP = GAFPJBHMIDK(JCMPGFFGENB, FGBBNAOCOJJ.FCPGFIFHLFO, nMKNAJPAIIM, FGBBNAOCOJJ.GPMJNEKMNGG));
			PPFEDCHKAEK(DOPNDNCHIAB: false);
			Vector3 origin = new Vector3(nMKNAJPAIIM.x, nMKNAJPAIIM.y + 0.5f, nMKNAJPAIIM.z);
			Ray pFBDLDGDKLI = new Ray(origin, Vector3.down);
			uint eJNKFINALPF = 0u;
			string eKIIHHPDCDG = null;
			float jPJBLCEMMHJ;
			if (BDGKONKNBKK(pFBDLDGDKLI, out var PLDNADKNAIA, out var _))
			{
				(eJNKFINALPF, _, jPJBLCEMMHJ, eKIIHHPDCDG, _) = JJEMKKKNELK(FGGOFDJBDKM, FGBBNAOCOJJ.FGCKOBMEKBH, PLDNADKNAIA, FGBBNAOCOJJ.LCFFDOIJLOM, FGBBNAOCOJJ.IBABPPPKDJB, JCMPGFFGENB);
			}
			else
			{
				jPJBLCEMMHJ = MKKKEPGPOIB(nMKNAJPAIIM, FGGOFDJBDKM);
			}
			PPFEDCHKAEK(DOPNDNCHIAB: true);
			OCJCAMOPJOA(FGGOFDJBDKM, JCMPGFFGENB, FGBBNAOCOJJ, cGNLLOMBNLC, nMKNAJPAIIM, jPJBLCEMMHJ, eJNKFINALPF, eKIIHHPDCDG);
		}
	}

	private static bool CDHGCMKMIMP(FLCNCCAKGDM ACCGGGPIHAM, FLCNCCAKGDM FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.AONBOMAEOHM < FMDHHEJLPML.IPECNGCHNGO && ACCGGGPIHAM.IPECNGCHNGO > FMDHHEJLPML.AONBOMAEOHM && ACCGGGPIHAM.GBOCHNIMIFF < FMDHHEJLPML.KNANNLAAHBJ && ACCGGGPIHAM.KNANNLAAHBJ > FMDHHEJLPML.GBOCHNIMIFF && ACCGGGPIHAM.NPGHDHCADLC < FMDHHEJLPML.FEJKEEJAKIO)
		{
			return ACCGGGPIHAM.FEJKEEJAKIO > FMDHHEJLPML.NPGHDHCADLC;
		}
		return false;
	}

	private void FMNKLCKGFBC(uint DIFPDBHBDAA, uint OONNDCBCALE, RaycastHit? OFPFJGLCIKI = null, bool KDIAEAAKCAP = false, bool MLGIENCJGCN = false)
	{
		BIABEFDLBCF CS_0024_003C_003E8__locals37 = new BIABEFDLBCF();
		CS_0024_003C_003E8__locals37._003C_003E4__this = this;
		if (DIFPDBHBDAA == 0)
		{
			return;
		}
		CS_0024_003C_003E8__locals37.roomId = PIEELHAFJED;
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(CS_0024_003C_003E8__locals37.roomId);
		if (oEOHBJGGFKH == null)
		{
			return;
		}
		MLNEPHKNBIG iBABPPPKDJB;
		if (MLGIENCJGCN)
		{
			if (LKPKEOCIFAI.DAMPFBEGHME.GetDataById(DIFPDBHBDAA) == null)
			{
				return;
			}
			iBABPPPKDJB = MLNEPHKNBIG.WallOrnament;
		}
		else
		{
			CNMMKFNGAMN dataById = LKPKEOCIFAI.AKBPJDNDBLC.GetDataById(DIFPDBHBDAA);
			if (dataById == null)
			{
				return;
			}
			iBABPPPKDJB = (MLNEPHKNBIG)dataById.PAPJDGEPNMB;
		}
		if (MLGIENCJGCN)
		{
			bool flag = false;
			if (!OFPFJGLCIKI.HasValue || !(OFPFJGLCIKI.Value.collider != null) || OFPFJGLCIKI.Value.collider.gameObject.layer != NACKOCGAGBE.PJHLADMGOIM)
			{
				flag = (OFPFJGLCIKI.HasValue && IFNCGBKGKIA(out CS_0024_003C_003E8__locals37.hit)) || INBMGDPGNMG(out CS_0024_003C_003E8__locals37.hit);
			}
			else
			{
				CS_0024_003C_003E8__locals37.hit = OFPFJGLCIKI.Value;
				flag = true;
			}
			if (!flag)
			{
				if (!KDIAEAAKCAP)
				{
					PDOCNHDPILG.LMNJKPJOPIG(810179);
				}
				return;
			}
		}
		else if (OFPFJGLCIKI.HasValue)
		{
			CS_0024_003C_003E8__locals37.hit = OFPFJGLCIKI.Value;
		}
		else if (!HEMOBGEALBK(out CS_0024_003C_003E8__locals37.hit))
		{
			if (!KDIAEAAKCAP)
			{
				PDOCNHDPILG.LMNJKPJOPIG(810179);
			}
			return;
		}
		EBIEOOABMCM = true;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyEditInfoPanel);
		Vector3 nMKNAJPAIIM = oEOHBJGGFKH.ECODGCKNFCL(new Vector2Int(0, 0));
		uint fGCKOBMEKBH = PMAGECBKKJO(CS_0024_003C_003E8__locals37.roomId);
		HGOCGFLJGEH fMIMJPGEAEL = new HGOCGFLJGEH
		{
			FGGOFDJBDKM = CS_0024_003C_003E8__locals37.roomId,
			FGCKOBMEKBH = fGCKOBMEKBH,
			FCPGFIFHLFO = (MLGIENCJGCN ? (DIFPDBHBDAA + 20000000) : (DIFPDBHBDAA + 10000000)),
			DIFPDBHBDAA = ((!MLGIENCJGCN) ? DIFPDBHBDAA : 0u),
			ALOAMFEFOGN = ((!MLGIENCJGCN) ? OONNDCBCALE : 0u),
			NOBEINPNNLE = (MLGIENCJGCN ? DIFPDBHBDAA : 0u),
			DMNBBFLEDNA = (MLGIENCJGCN ? OONNDCBCALE : 0u),
			CKCAOMJBIKB = new Vector2Int(0, 0)
		};
		CS_0024_003C_003E8__locals37.placement = new PJOLOJOBHBJ
		{
			FMIMJPGEAEL = fMIMJPGEAEL,
			NMKNAJPAIIM = nMKNAJPAIIM,
			IBABPPPKDJB = iBABPPPKDJB,
			EMBMPACLNEE = true
		};
		KDJHGPCBHLB(CS_0024_003C_003E8__locals37.roomId).Add(CS_0024_003C_003E8__locals37.placement);
		PFHOFEBNAKL(CS_0024_003C_003E8__locals37.roomId, CS_0024_003C_003E8__locals37.placement);
		LDAJEIHECAE = CS_0024_003C_003E8__locals37.placement.FGCKOBMEKBH;
		GKOFHGKBKPG = false;
		KIAPCEPAPIJ = true;
		IJNDAOGJKKD(CS_0024_003C_003E8__locals37.placement, NGDDOAACBCM: false, () =>
		{
			if (CS_0024_003C_003E8__locals37._003C_003E4__this.GMGJGICNBJH.ContainsKey(CS_0024_003C_003E8__locals37.placement.FGGOFDJBDKM))
			{
				CS_0024_003C_003E8__locals37._003C_003E4__this.BBAIDCGJIAF(CS_0024_003C_003E8__locals37.roomId, CS_0024_003C_003E8__locals37.placement.FGCKOBMEKBH);
				CS_0024_003C_003E8__locals37._003C_003E4__this.PPFEDCHKAEK(DOPNDNCHIAB: true);
				CS_0024_003C_003E8__locals37._003C_003E4__this.EBENAPOBIBF(CS_0024_003C_003E8__locals37.roomId, CS_0024_003C_003E8__locals37._003C_003E4__this.LDAJEIHECAE);
				CS_0024_003C_003E8__locals37.placement.GPMJNEKMNGG = ((CS_0024_003C_003E8__locals37.placement.IBABPPPKDJB != MLNEPHKNBIG.WallOrnament) ? CS_0024_003C_003E8__locals37._003C_003E4__this.LIAFOIADGNL(CS_0024_003C_003E8__locals37.hit.point, GNPHKCDCKGO: true) : 0);
				CS_0024_003C_003E8__locals37._003C_003E4__this.NLBCOCOPMOI(CS_0024_003C_003E8__locals37.roomId, CS_0024_003C_003E8__locals37._003C_003E4__this.LDAJEIHECAE, CS_0024_003C_003E8__locals37.hit, default, CNDFIBEEAAN: false);
				CS_0024_003C_003E8__locals37._003C_003E4__this.FEOCPEJHPHK(CS_0024_003C_003E8__locals37.roomId, CS_0024_003C_003E8__locals37.placement);
			}
		});
	}

	private List<(FLCNCCAKGDM box, int sourceIndex)> LELKAMCGNKB(PJOLOJOBHBJ OOBJFINMGEN, List<PJOLOJOBHBJ> AMNHCHMKAJO)
	{
		List<FLCNCCAKGDM> list = DNFDNGHNEGB(OOBJFINMGEN);
		if (list.Count == 0)
		{
			return new List<(FLCNCCAKGDM, int)>();
		}
		HashSet<uint> hashSet = GMEPIMBOOLN(OOBJFINMGEN.FGGOFDJBDKM)?.CBAGHKMLOBO(OOBJFINMGEN.FGCKOBMEKBH);
		List<List<FLCNCCAKGDM>> list2 = new List<List<FLCNCCAKGDM>>();
		foreach (PJOLOJOBHBJ item in AMNHCHMKAJO)
		{
			if (item.FGCKOBMEKBH != OOBJFINMGEN.FGCKOBMEKBH && item.EMBMPACLNEE && (hashSet == null || !hashSet.Contains(item.FGCKOBMEKBH)))
			{
				List<FLCNCCAKGDM> list3 = DNFDNGHNEGB(item);
				if (list3.Count > 0)
				{
					list2.Add(list3);
				}
			}
		}
		if (EHMHFKFLLII(OOBJFINMGEN.FGGOFDJBDKM))
		{
			list2.Add(CPBNPPEBGKM(OOBJFINMGEN.FGGOFDJBDKM));
		}
		return FBOOAMNEBDB(list, list2);
	}

	private void LBMLPDBDJLC(PJOLOJOBHBJ FGBBNAOCOJJ)
	{
		if (FGBBNAOCOJJ.MMNLLHAPPOH == null)
		{
			return;
		}
		Vector3 nMKNAJPAIIM = FGBBNAOCOJJ.NMKNAJPAIIM;
		if (EBIEOOABMCM && DJCOJFEEDGA(FGBBNAOCOJJ.FGCKOBMEKBH))
		{
			if (FGBBNAOCOJJ.EMNLNGLKPEI)
			{
				AFFKAAPDEDD aFFKAAPDEDD = GIHEODFDNDO(FGBBNAOCOJJ.FGGOFDJBDKM, FGBBNAOCOJJ.IOFIAEPHKGL);
				if (aFFKAAPDEDD != null)
				{
					nMKNAJPAIIM += aFFKAAPDEDD.FKJELPKBGIJ * new Vector3(0f, 0f, 0.05f);
				}
			}
			else
			{
				nMKNAJPAIIM.y += 0.2f;
			}
		}
		FGBBNAOCOJJ.MMNLLHAPPOH.transform.position = nMKNAJPAIIM;
		if (FGBBNAOCOJJ.EMNLNGLKPEI)
		{
			AFFKAAPDEDD aFFKAAPDEDD2 = GIHEODFDNDO(FGBBNAOCOJJ.FGGOFDJBDKM, FGBBNAOCOJJ.IOFIAEPHKGL);
			if (aFFKAAPDEDD2 != null)
			{
				FGBBNAOCOJJ.MMNLLHAPPOH.transform.rotation = aFFKAAPDEDD2.FKJELPKBGIJ * Quaternion.Euler(0f, 0f, FGBBNAOCOJJ.GPMJNEKMNGG);
				return;
			}
		}
		FGBBNAOCOJJ.MMNLLHAPPOH.transform.localEulerAngles = new Vector3(0f, FGBBNAOCOJJ.GPMJNEKMNGG, 0f);
	}

	private float KGOJCKKDFGP(uint FGGOFDJBDKM, Vector2Int HPFIIAAENEO)
	{
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(FGGOFDJBDKM);
		if (oEOHBJGGFKH == null)
		{
			return 0f;
		}
		if (INEKLLCAHMF.TryGetValue(FGGOFDJBDKM, out var value) && value.TryGetValue(HPFIIAAENEO, out var value2))
		{
			return value2;
		}
		return oEOHBJGGFKH.JMMOANKCCOK.y;
	}

	private static FLCNCCAKGDM MMMCAOKHEFA(FLCNCCAKGDM ACCGGGPIHAM, FLCNCCAKGDM FMDHHEJLPML)
	{
		return new FLCNCCAKGDM
		{
			AONBOMAEOHM = Mathf.Max(ACCGGGPIHAM.AONBOMAEOHM, FMDHHEJLPML.AONBOMAEOHM),
			IPECNGCHNGO = Mathf.Min(ACCGGGPIHAM.IPECNGCHNGO, FMDHHEJLPML.IPECNGCHNGO),
			GBOCHNIMIFF = Mathf.Max(ACCGGGPIHAM.GBOCHNIMIFF, FMDHHEJLPML.GBOCHNIMIFF),
			KNANNLAAHBJ = Mathf.Min(ACCGGGPIHAM.KNANNLAAHBJ, FMDHHEJLPML.KNANNLAAHBJ),
			NPGHDHCADLC = Mathf.Max(ACCGGGPIHAM.NPGHDHCADLC, FMDHHEJLPML.NPGHDHCADLC),
			FEJKEEJAKIO = Mathf.Min(ACCGGGPIHAM.FEJKEEJAKIO, FMDHHEJLPML.FEJKEEJAKIO)
		};
	}

	private uint FOJKGGKGMLI(uint FGGOFDJBDKM, uint LMFDJJGDDGA, Vector2Int HPFIIAAENEO, uint GNGOHPHCCAI = 0u)
	{
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(FGGOFDJBDKM);
		if (oEOHBJGGFKH == null)
		{
			return LMFDJJGDDGA;
		}
		HashSet<uint> hashSet = null;
		if (GNGOHPHCCAI != 0)
		{
			hashSet = GMEPIMBOOLN(FGGOFDJBDKM)?.NEBOHADLHOC(GNGOHPHCCAI) ?? new HashSet<uint> { GNGOHPHCCAI };
		}
		uint num = LMFDJJGDDGA;
		HashSet<uint> hashSet2 = new HashSet<uint> { LMFDJJGDDGA };
		bool flag;
		do
		{
			flag = false;
			MIJJBCDJAMC(FGGOFDJBDKM, num, out var FGBBNAOCOJJ);
			if (FGBBNAOCOJJ == null)
			{
				break;
			}
			foreach (uint item in FGBBNAOCOJJ.HGBPLFLCJFI)
			{
				if ((hashSet == null || !hashSet.Contains(item)) && !hashSet2.Contains(item))
				{
					MIJJBCDJAMC(FGGOFDJBDKM, item, out var FGBBNAOCOJJ2);
					if (FGBBNAOCOJJ2 != null && FGBBNAOCOJJ2.EMBMPACLNEE && GAFPJBHMIDK(oEOHBJGGFKH, FGBBNAOCOJJ2.FCPGFIFHLFO, FGBBNAOCOJJ2.NMKNAJPAIIM, FGBBNAOCOJJ2.GPMJNEKMNGG).Contains(HPFIIAAENEO))
					{
						hashSet2.Add(item);
						num = item;
						flag = true;
						break;
					}
				}
			}
		}
		while (flag);
		return num;
	}

	private void MGIOJLDDMJB(bool NIJCKHAIDPB = false)
	{
		DFDFBEDABLO CS_0024_003C_003E8__locals25 = new DFDFBEDABLO();
		CS_0024_003C_003E8__locals25._003C_003E4__this = this;
		CS_0024_003C_003E8__locals25.removeSelected = NIJCKHAIDPB;
		if (!EBIEOOABMCM || MABNPLEAKPK)
		{
			return;
		}
		CS_0024_003C_003E8__locals25.roomId = PIEELHAFJED;
		CS_0024_003C_003E8__locals25.placementId = LDAJEIHECAE;
		CS_0024_003C_003E8__locals25.version = ++FICCEDJAOOO;
		MABNPLEAKPK = true;
		OMKDCEKDPNK = false;
		ONJCPKBONCB = false;
		HFOGOCBENEA = false;
		PPFEDCHKAEK(DOPNDNCHIAB: true);
		CS_0024_003C_003E8__locals25.completed = false;
		FPMEMJGMAJF fPMEMJGMAJF = (int errCode) =>
		{
			if (!CS_0024_003C_003E8__locals25.completed && CS_0024_003C_003E8__locals25.version == CS_0024_003C_003E8__locals25._003C_003E4__this.FICCEDJAOOO)
			{
				CS_0024_003C_003E8__locals25.completed = true;
				CS_0024_003C_003E8__locals25._003C_003E4__this.MABNPLEAKPK = false;
				bool oMKDCEKDPNK = CS_0024_003C_003E8__locals25._003C_003E4__this.OMKDCEKDPNK;
				CS_0024_003C_003E8__locals25._003C_003E4__this.OMKDCEKDPNK = false;
				if (errCode != -1000001)
				{
					if (oMKDCEKDPNK)
					{
						CS_0024_003C_003E8__locals25._003C_003E4__this.LAIOBHLENIB(AIDNDBJEMIK: false, CS_0024_003C_003E8__locals25.roomId);
					}
				}
				else
				{
					if (CS_0024_003C_003E8__locals25.removeSelected)
					{
						CS_0024_003C_003E8__locals25._003C_003E4__this.NHNNIHDMJJB(CS_0024_003C_003E8__locals25.roomId, CS_0024_003C_003E8__locals25.placementId);
						CS_0024_003C_003E8__locals25._003C_003E4__this.LDAJEIHECAE = 0u;
					}
					CS_0024_003C_003E8__locals25._003C_003E4__this.LAIOBHLENIB(AIDNDBJEMIK: true, CS_0024_003C_003E8__locals25.roomId);
					Singleton<FHBNACNALEO>.Instance.IJMPKCOGDNG();
				}
			}
		};
		try
		{
			CBGHPMPKNPH(CS_0024_003C_003E8__locals25.roomId, fPMEMJGMAJF, CS_0024_003C_003E8__locals25.removeSelected ? CS_0024_003C_003E8__locals25.placementId : 0u);
		}
		catch (Exception ex)
		{
			Debug.LogError("[CustomEdit] Failed to save editor draft: " + ex);
			fPMEMJGMAJF(-1000002);
		}
	}

	private bool EHMHFKFLLII(uint FGGOFDJBDKM)
	{
		if (HEAFJPBAECB.TryGetValue(FGGOFDJBDKM, out var value))
		{
			return value.Count > 0;
		}
		return false;
	}

	private void CILHFCICPHD(GameObject PJIBLJBPEAO)
	{
		LODGroup component = PJIBLJBPEAO.GetComponent<LODGroup>();
		if (component != null)
		{
			LOD[] lODs = component.GetLODs();
			if (lODs.Length >= 2)
			{
				lODs[0].screenRelativeTransitionHeight = 0.01f;
				lODs[1].screenRelativeTransitionHeight = 0f;
			}
			component.SetLODs(lODs);
			component.RecalculateBounds();
		}
	}

	private List<FLCNCCAKGDM> CPBNPPEBGKM(uint FGGOFDJBDKM)
	{
		HEAFJPBAECB.TryGetValue(FGGOFDJBDKM, out var value);
		return value;
	}

	private static bool DEKONGGKPEJ(AIPOBJFNOMO ACCGGGPIHAM, AIPOBJFNOMO FMDHHEJLPML, Vector3 GIANBBJADPH, Vector3 FIHIOPAOCIP)
	{
		float sqrMagnitude = FIHIOPAOCIP.sqrMagnitude;
		if (sqrMagnitude < 1E-10f)
		{
			return false;
		}
		Vector3 rhs = FIHIOPAOCIP * (1f / Mathf.Sqrt(sqrMagnitude));
		float num = ACCGGGPIHAM.GFJLMPOGPAJ.x * Mathf.Abs(Vector3.Dot(ACCGGGPIHAM.HGBPFHBHDFG, rhs)) + ACCGGGPIHAM.GFJLMPOGPAJ.y * Mathf.Abs(Vector3.Dot(ACCGGGPIHAM.EKIMNHAKOGA, rhs)) + ACCGGGPIHAM.GFJLMPOGPAJ.z * Mathf.Abs(Vector3.Dot(ACCGGGPIHAM.LPJDOBEEDAF, rhs));
		float num2 = FMDHHEJLPML.GFJLMPOGPAJ.x * Mathf.Abs(Vector3.Dot(FMDHHEJLPML.HGBPFHBHDFG, rhs)) + FMDHHEJLPML.GFJLMPOGPAJ.y * Mathf.Abs(Vector3.Dot(FMDHHEJLPML.EKIMNHAKOGA, rhs)) + FMDHHEJLPML.GFJLMPOGPAJ.z * Mathf.Abs(Vector3.Dot(FMDHHEJLPML.LPJDOBEEDAF, rhs));
		return Mathf.Abs(Vector3.Dot(GIANBBJADPH, rhs)) > num + num2 + 1E-05f;
	}

	private List<Vector2Int> FKANNDGPPCA(OEOHBJGGFKH JCMPGFFGENB, uint FCPGFIFHLFO, Vector3 NMKNAJPAIIM, int GPMJNEKMNGG)
	{
		List<(Vector3, Vector3)> list = DEHMLEBNDGM(FCPGFIFHLFO);
		if (list.Count <= 0)
		{
			return new List<Vector2Int>();
		}
		return FMAEOCPINLB(JCMPGFFGENB, list, NMKNAJPAIIM, GPMJNEKMNGG);
	}

	private void NIIHAGBPMBM(uint FGGOFDJBDKM, PJOLOJOBHBJ FGBBNAOCOJJ, uint ODPNAAOKHMD)
	{
		uint num = FGBBNAOCOJJ.MDCJADGDMAD;
		if (num == ODPNAAOKHMD)
		{
			return;
		}
		KLLDMIMADFA kLLDMIMADFA = GMEPIMBOOLN(FGGOFDJBDKM);
		if (num != 0)
		{
			MIJJBCDJAMC(FGGOFDJBDKM, num, out var FGBBNAOCOJJ2);
			FGBBNAOCOJJ2?.HGBPLFLCJFI.Remove(FGBBNAOCOJJ.FGCKOBMEKBH);
			kLLDMIMADFA?.MHMNHHGDGPL(FGBBNAOCOJJ.FGCKOBMEKBH);
		}
		if (ODPNAAOKHMD != 0)
		{
			MIJJBCDJAMC(FGGOFDJBDKM, ODPNAAOKHMD, out var FGBBNAOCOJJ3);
			if (FGBBNAOCOJJ3 != null)
			{
				if (kLLDMIMADFA != null && !kLLDMIMADFA.EGHPPCJIHKA(FGBBNAOCOJJ.FGCKOBMEKBH, ODPNAAOKHMD))
				{
					FGBBNAOCOJJ.MDCJADGDMAD = 0u;
					return;
				}
				FGBBNAOCOJJ.MDCJADGDMAD = ODPNAAOKHMD;
				FGBBNAOCOJJ3.HGBPLFLCJFI.Add(FGBBNAOCOJJ.FGCKOBMEKBH);
				BDKPMCMIMPI(FGBBNAOCOJJ, FGBBNAOCOJJ3);
			}
			else
			{
				FGBBNAOCOJJ.MDCJADGDMAD = 0u;
			}
		}
		else
		{
			FGBBNAOCOJJ.MDCJADGDMAD = 0u;
		}
	}

	private int BPDLGEILPPL(uint DIFPDBHBDAA)
	{
		return BPDLGEILPPL(PIEELHAFJED, DIFPDBHBDAA);
	}

	private bool AAFOHGHDGOJ(OEOHBJGGFKH JCMPGFFGENB, List<Vector2Int> CGNLLOMBNLC, Vector2Int AAGOOECPHIL, Func<Vector2Int, float?> KAOLBHPPGLB, out Vector2Int IJMGJLKFNMD, int BMFLAAAMNMA = 1)
	{
		NOHBKOJELLP nOHBKOJELLP = default;
		nOHBKOJELLP.pivotGrid = AAGOOECPHIL;
		nOHBKOJELLP.resolveCheckY = KAOLBHPPGLB;
		nOHBKOJELLP.cells = CGNLLOMBNLC;
		nOHBKOJELLP.grid = JCMPGFFGENB;
		nOHBKOJELLP.localPivot = nOHBKOJELLP.pivotGrid;
		IJMGJLKFNMD = nOHBKOJELLP.pivotGrid;
		if (nOHBKOJELLP.cells.Count == 0)
		{
			return false;
		}
		nOHBKOJELLP.n = nOHBKOJELLP.cells.Count;
		int num = nOHBKOJELLP.grid.EJIPGJNPBFF.x + nOHBKOJELLP.grid.EJIPGJNPBFF.y;
		nOHBKOJELLP.bestDistSq = int.MaxValue;
		for (int i = BMFLAAAMNMA; i <= num; i++)
		{
			bool flag = false;
			for (int j = -i; j <= i; j++)
			{
				if (JAKPJBGFOHC(j, -i, ref nOHBKOJELLP))
				{
					flag = true;
				}
				if (JAKPJBGFOHC(j, i, ref nOHBKOJELLP))
				{
					flag = true;
				}
			}
			for (int k = -i + 1; k <= i - 1; k++)
			{
				if (JAKPJBGFOHC(-i, k, ref nOHBKOJELLP))
				{
					flag = true;
				}
				if (JAKPJBGFOHC(i, k, ref nOHBKOJELLP))
				{
					flag = true;
				}
			}
			if (flag)
			{
				break;
			}
		}
		if (nOHBKOJELLP.bestDistSq == int.MaxValue)
		{
			return false;
		}
		IJMGJLKFNMD = nOHBKOJELLP.localPivot;
		return true;
	}

	private void ONPECEMFMIC(PJOLOJOBHBJ FGBBNAOCOJJ, List<(FLCNCCAKGDM box, int sourceIndex)> HLCHFNAGENN)
	{
		GameObject mMNLLHAPPOH = FGBBNAOCOJJ.MMNLLHAPPOH;
		if (mMNLLHAPPOH == null)
		{
			return;
		}
		PCPPNEAFIMO(FGBBNAOCOJJ);
		if (HLCHFNAGENN.Count == 0)
		{
			return;
		}
		Transform parent = LDBEAPOOFOM(mMNLLHAPPOH);
		Quaternion quaternion = Quaternion.Inverse(Quaternion.Euler(0f, FGBBNAOCOJJ.GPMJNEKMNGG, 0f));
		Vector3 nMKNAJPAIIM = FGBBNAOCOJJ.NMKNAJPAIIM;
		foreach (var item2 in HLCHFNAGENN)
		{
			FLCNCCAKGDM item = item2.box;
			if (item.AFFJPPPMDLD)
			{
				Vector3 vector = item.LLNFIDOBHCG;
				Vector3 vector2 = item.OCIPEFDNGOB;
				Vector3 center = quaternion * (vector - nMKNAJPAIIM);
				Vector3 size = quaternion * vector2;
				size.x = Mathf.Abs(size.x);
				size.y = Mathf.Abs(size.y);
				size.z = Mathf.Abs(size.z);
				if (!(size.x < 0.001f) && !(size.y < 0.001f) && !(size.z < 0.001f))
				{
					GameObject gameObject = new GameObject("EdgeCollider");
					gameObject.transform.SetParent(parent);
					gameObject.transform.localPosition = Vector3.zero;
					gameObject.transform.localRotation = Quaternion.identity;
					gameObject.transform.localScale = Vector3.one;
					gameObject.layer = NACKOCGAGBE.KFEPNBEHGIC;
					BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
					boxCollider.center = center;
					boxCollider.size = size;
				}
			}
		}
	}

	private AFFKAAPDEDD GIHEODFDNDO(uint FGGOFDJBDKM, uint IOFIAEPHKGL)
	{
		if (IOFIAEPHKGL == 0)
		{
			return null;
		}
		if (!HEEOHINBOOF.TryGetValue(FGGOFDJBDKM, out var value))
		{
			return null;
		}
		value.TryGetValue(IOFIAEPHKGL, out var value2);
		return value2;
	}

	private static Vector3 DIPPDBBHCKM(Vector3 JIHAKLJLEHM, int GPMJNEKMNGG)
	{
		GPMJNEKMNGG = (GPMJNEKMNGG % 360 + 360) % 360;
		return GPMJNEKMNGG switch
		{
			0 => JIHAKLJLEHM, 
			90 => new Vector3(0f - JIHAKLJLEHM.y, JIHAKLJLEHM.x, JIHAKLJLEHM.z), 
			180 => new Vector3(0f - JIHAKLJLEHM.x, 0f - JIHAKLJLEHM.y, JIHAKLJLEHM.z), 
			270 => new Vector3(JIHAKLJLEHM.y, 0f - JIHAKLJLEHM.x, JIHAKLJLEHM.z), 
			_ => JIHAKLJLEHM, 
		};
	}

	public void OJHJMOMDMGM()
	{
		if (!EBIEOOABMCM || MABNPLEAKPK || LDAJEIHECAE == 0 || (DOLBHGDLPKH != null && DOLBHGDLPKH.Count > 0))
		{
			return;
		}
		uint num = PIEELHAFJED;
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(num);
		MIJJBCDJAMC(num, LDAJEIHECAE, out var FGBBNAOCOJJ);
		if (oEOHBJGGFKH == null || FGBBNAOCOJJ == null)
		{
			return;
		}
		List<HGOCGFLJGEH> list = new List<HGOCGFLJGEH>();
		foreach (KeyValuePair<uint, Dictionary<uint, HGOCGFLJGEH>> item in Singleton<ELCLECKEIGP>.Instance.DAFNBMLAGDC())
		{
			if (item.Key != num)
			{
				list.AddRange(item.Value.Values);
			}
		}
		foreach (PJOLOJOBHBJ item2 in KDJHGPCBHLB(num))
		{
			if (item2.EMBMPACLNEE || item2.FGCKOBMEKBH == LDAJEIHECAE)
			{
				list.Add(item2.FMIMJPGEAEL);
			}
		}
		if (!Singleton<EFGLCGLPMEC>.Instance.APNPAEAPAGO(num, list))
		{
			return;
		}
		oEOHBJGGFKH.BDLNBOKOBPN(LDAJEIHECAE);
		HJPFOPJMCCP(num, FGBBNAOCOJJ);
		FEOCPEJHPHK(num, FGBBNAOCOJJ);
		NIIHAGBPMBM(num, FGBBNAOCOJJ, INLEHDKDJKJ);
		if (FGBBNAOCOJJ.MDCJADGDMAD != 0)
		{
			MIJJBCDJAMC(num, FGBBNAOCOJJ.MDCJADGDMAD, out var FGBBNAOCOJJ2);
			if (FGBBNAOCOJJ2 != null)
			{
				BDKPMCMIMPI(FGBBNAOCOJJ, FGBBNAOCOJJ2);
			}
		}
		GOGGOFFBCEM();
	}

	private (List<Vector2Int> validCells, List<Vector2Int> invalidCells, bool samePlane) GKKDFAACMGA(uint FGGOFDJBDKM, List<Vector2Int> CGNLLOMBNLC, PJOLOJOBHBJ FGBBNAOCOJJ, HashSet<uint> HMNKCGEMEOP = null, Dictionary<Vector2Int, HashSet<uint>> AEHJFIKHCDK = null)
	{
		List<Vector2Int> list = new List<Vector2Int>();
		List<Vector2Int> list2 = new List<Vector2Int>();
		Dictionary<Vector2Int, float> dictionary = new Dictionary<Vector2Int, float>();
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(FGGOFDJBDKM);
		if (oEOHBJGGFKH == null || CGNLLOMBNLC.Count == 0)
		{
			return (validCells: list, invalidCells: list2, samePlane: true);
		}
		float num = float.MaxValue;
		float num2 = float.MinValue;
		foreach (Vector2Int item2 in CGNLLOMBNLC)
		{
			float num3 = KGOJCKKDFGP(FGGOFDJBDKM, item2);
			dictionary.set_Item(item2, num3);
			if (num3 < num)
			{
				num = num3;
			}
			if (num3 > num2)
			{
				num2 = num3;
			}
		}
		bool item = num2 - num <= 0.1f;
		Func<uint, bool> cLFHAKLGMDM = OKCHFIEPGON(FGGOFDJBDKM, FGBBNAOCOJJ);
		foreach (Vector2Int item3 in CGNLLOMBNLC)
		{
			bool flag = oEOHBJGGFKH.PGJAFPOIEAG(item3);
			bool flag2 = !oEOHBJGGFKH.FHLKDIACLAG(item3, FGBBNAOCOJJ.FGCKOBMEKBH, 0u, HMNKCGEMEOP, AEHJFIKHCDK, cLFHAKLGMDM);
			bool flag3 = !oEOHBJGGFKH.GPINJKGCFKN(item3);
			if (flag & flag2 & flag3)
			{
				list.Add(item3);
			}
			else
			{
				list2.Add(item3);
			}
		}
		return (validCells: list, invalidCells: list2, samePlane: item);
	}

	private bool CLDDMALOPNE(uint FCPGFIFHLFO)
	{
		if (FNGMDPLCANJ.TryGetValue(FCPGFIFHLFO, out List<(Vector3, Vector3)> value))
		{
			return value.Count > 0;
		}
		return false;
	}

	private static bool AAMIFAPCCIB(float NHENLLJEMLJ, float LHMIEBBDLPL, Vector3 ACCGGGPIHAM, Vector3 FMDHHEJLPML, Vector3 EPCMFJADIGC, Vector3 GLMFLEDLPEK)
	{
		bool GBDHKHJAKJH = true;
		bool LBPLBIPCDML = true;
		PCIENELLBEA(NHENLLJEMLJ, LHMIEBBDLPL, ACCGGGPIHAM, FMDHHEJLPML, ref GBDHKHJAKJH, ref LBPLBIPCDML);
		PCIENELLBEA(NHENLLJEMLJ, LHMIEBBDLPL, FMDHHEJLPML, EPCMFJADIGC, ref GBDHKHJAKJH, ref LBPLBIPCDML);
		PCIENELLBEA(NHENLLJEMLJ, LHMIEBBDLPL, EPCMFJADIGC, GLMFLEDLPEK, ref GBDHKHJAKJH, ref LBPLBIPCDML);
		PCIENELLBEA(NHENLLJEMLJ, LHMIEBBDLPL, GLMFLEDLPEK, ACCGGGPIHAM, ref GBDHKHJAKJH, ref LBPLBIPCDML);
		return GBDHKHJAKJH | LBPLBIPCDML;
	}

	private bool EENJAJMMHJO(uint FGGOFDJBDKM, PJOLOJOBHBJ FGBBNAOCOJJ, uint LOBBNIKCDDF, Vector3 NMKNAJPAIIM, int GPMJNEKMNGG)
	{
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(FGGOFDJBDKM);
		if (oEOHBJGGFKH == null)
		{
			return false;
		}
		HashSet<Vector2Int> hashSet = BNJEPLMMHOD(oEOHBJGGFKH, FGBBNAOCOJJ.FCPGFIFHLFO, NMKNAJPAIIM, GPMJNEKMNGG);
		if (hashSet.Count == 0)
		{
			return false;
		}
		KLLDMIMADFA kLLDMIMADFA = GMEPIMBOOLN(FGGOFDJBDKM);
		HashSet<uint> hashSet2 = ((kLLDMIMADFA != null) ? kLLDMIMADFA.NEBOHADLHOC(FGBBNAOCOJJ.FGCKOBMEKBH) : new HashSet<uint> { FGBBNAOCOJJ.FGCKOBMEKBH });
		uint num = LOBBNIKCDDF;
		while (num != 0 && !hashSet2.Contains(num))
		{
			hashSet2.Add(num);
			if (!MIJJBCDJAMC(FGGOFDJBDKM, num, out var FGBBNAOCOJJ2) || FGBBNAOCOJJ2 == null)
			{
				break;
			}
			num = FGBBNAOCOJJ2.MDCJADGDMAD;
		}
		foreach (Vector2Int item in hashSet)
		{
			IReadOnlyCollection<uint> readOnlyCollection = oEOHBJGGFKH.IGALNINIBBD(item);
			if (readOnlyCollection == null)
			{
				continue;
			}
			foreach (uint item2 in readOnlyCollection)
			{
				if (!hashSet2.Contains(item2) && MIJJBCDJAMC(FGGOFDJBDKM, item2, out var FGBBNAOCOJJ3) && FGBBNAOCOJJ3 != null && FGBBNAOCOJJ3.EMBMPACLNEE && !(Mathf.Abs(FGBBNAOCOJJ3.NMKNAJPAIIM.y - NMKNAJPAIIM.y) > 0.1f) && OGBHCJNIPIB(FGBBNAOCOJJ3.FCPGFIFHLFO) && BNJEPLMMHOD(oEOHBJGGFKH, FGBBNAOCOJJ3.FCPGFIFHLFO, FGBBNAOCOJJ3.NMKNAJPAIIM, FGBBNAOCOJJ3.GPMJNEKMNGG).Contains(item))
				{
					return true;
				}
			}
		}
		return false;
	}

	private List<Vector2Int> GAFPJBHMIDK(OEOHBJGGFKH JCMPGFFGENB, uint FCPGFIFHLFO, Vector3 NMKNAJPAIIM, int GPMJNEKMNGG)
	{
		if (!FMHLFPAJPFP.TryGetValue(FCPGFIFHLFO, out List<(Vector3, Vector3)> value) || value.Count == 0)
		{
			return new List<Vector2Int>();
		}
		float lIDANIJKCKD = ((FCPGFIFHLFO >= 10000000) ? 0f : 0.1f);
		return FMAEOCPINLB(JCMPGFFGENB, value, NMKNAJPAIIM, GPMJNEKMNGG, lIDANIJKCKD);
	}

	private bool NALLEJMOGIO(AFFKAAPDEDD IHOACKPBDOB, List<Vector2Int> CGNLLOMBNLC, Vector2Int AAGOOECPHIL, out Vector2Int IJMGJLKFNMD)
	{
		NJNKONLGALN nJNKONLGALN = default;
		nJNKONLGALN.cells = CGNLLOMBNLC;
		nJNKONLGALN.wallGrid = IHOACKPBDOB;
		nJNKONLGALN.pivotGrid = AAGOOECPHIL;
		nJNKONLGALN.localPivot = nJNKONLGALN.pivotGrid;
		IJMGJLKFNMD = nJNKONLGALN.pivotGrid;
		if (nJNKONLGALN.cells.Count == 0)
		{
			return false;
		}
		nJNKONLGALN.n = nJNKONLGALN.cells.Count;
		int num = nJNKONLGALN.wallGrid.EJIPGJNPBFF.x + nJNKONLGALN.wallGrid.EJIPGJNPBFF.y;
		nJNKONLGALN.bestDistSq = int.MaxValue;
		for (int i = 1; i <= num; i++)
		{
			bool flag = false;
			for (int j = -i; j <= i; j++)
			{
				if (HLCMBEJFBHP(j, -i, ref nJNKONLGALN))
				{
					flag = true;
				}
				if (HLCMBEJFBHP(j, i, ref nJNKONLGALN))
				{
					flag = true;
				}
			}
			for (int k = -i + 1; k <= i - 1; k++)
			{
				if (HLCMBEJFBHP(-i, k, ref nJNKONLGALN))
				{
					flag = true;
				}
				if (HLCMBEJFBHP(i, k, ref nJNKONLGALN))
				{
					flag = true;
				}
			}
			if (flag)
			{
				break;
			}
		}
		if (nJNKONLGALN.bestDistSq == int.MaxValue)
		{
			return false;
		}
		IJMGJLKFNMD = nJNKONLGALN.localPivot;
		return true;
	}

	private void EBENAPOBIBF(uint FGGOFDJBDKM, uint FGCKOBMEKBH)
	{
		FIKODBJHGOF(FGGOFDJBDKM)?.BDLNBOKOBPN(FGCKOBMEKBH);
		IReadOnlyDictionary<uint, AFFKAAPDEDD> readOnlyDictionary = JFHLFOGIKPD(FGGOFDJBDKM);
		if (readOnlyDictionary == null)
		{
			return;
		}
		foreach (AFFKAAPDEDD value in readOnlyDictionary.Values)
		{
			value.BDLNBOKOBPN(FGCKOBMEKBH);
		}
	}

	private void NAFPANNHAJO(uint FCPGFIFHLFO, Vector3 MJKKFAGFKPA, int GPMJNEKMNGG, out float PFFIOILDCDB, out float LCHDAMLLOII)
	{
		List<(Vector3, Vector3)> list = DEHMLEBNDGM(FCPGFIFHLFO);
		PFFIOILDCDB = float.MinValue;
		LCHDAMLLOII = float.MaxValue;
		if (list.Count == 0)
		{
			PFFIOILDCDB = MJKKFAGFKPA.y;
			LCHDAMLLOII = MJKKFAGFKPA.y;
			return;
		}
		foreach (var item3 in list)
		{
			Vector3 item = item3.Item1;
			Vector3 item2 = item3.Item2;
			Vector3 vector = LGIHGEDOHDE(item, GPMJNEKMNGG);
			Vector3 vector2 = MJKKFAGFKPA + vector;
			float num = item2.y / 2f;
			float num2 = vector2.y + num;
			float num3 = vector2.y - num;
			if (num2 > PFFIOILDCDB)
			{
				PFFIOILDCDB = num2;
			}
			if (num3 < LCHDAMLLOII)
			{
				LCHDAMLLOII = num3;
			}
		}
	}

	private void CDCKPPAEEAE(uint FGGOFDJBDKM, OEOHBJGGFKH JCMPGFFGENB)
	{
		if (JCMPGFFGENB != null)
		{
			HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
			EEBBPMJAPBO(hashSet, EIMKGNEANAF, FGGOFDJBDKM);
			EEBBPMJAPBO(hashSet, KEABEDELFDO, FGGOFDJBDKM);
			EEBBPMJAPBO(hashSet, MJEDNDMFLEN, FGGOFDJBDKM);
			JCMPGFFGENB.HEHNJKIAEDI((hashSet.Count > 0) ? hashSet : null);
			KAMHFNPIAGN();
		}
	}

	[CompilerGenerated]
	private List<Vector2Int> BPJHLELLADF(OEOHBJGGFKH JCMPGFFGENB, PJOLOJOBHBJ PDHMIFOADMN)
	{
		if (!KIFAAHLMFBM(PDHMIFOADMN.FCPGFIFHLFO))
		{
			return new List<Vector2Int>();
		}
		return FKANNDGPPCA(JCMPGFFGENB, PDHMIFOADMN.FCPGFIFHLFO, PDHMIFOADMN.NMKNAJPAIIM, PDHMIFOADMN.GPMJNEKMNGG);
	}

	private static void FLAGLEKCAHO(Transform IIHMKDNGOAA, int MOOIAKONNFG)
	{
		Stack<Transform> stack = new Stack<Transform>();
		stack.Push(IIHMKDNGOAA);
		while (stack.Count != 0)
		{
			Transform transform = stack.Pop();
			if (transform.CompareTag("Reflection"))
			{
				continue;
			}
			transform.gameObject.layer = MOOIAKONNFG;
			foreach (Transform item in transform)
			{
				stack.Push(item);
			}
		}
	}

	private bool POEDKCPBPIO(uint FGGOFDJBDKM, PJOLOJOBHBJ FGBBNAOCOJJ)
	{
		AFFKAAPDEDD aFFKAAPDEDD = GIHEODFDNDO(FGGOFDJBDKM, FGBBNAOCOJJ.IOFIAEPHKGL);
		if (aFFKAAPDEDD == null)
		{
			return false;
		}
		FGBBNAOCOJJ.GPMJNEKMNGG = (FGBBNAOCOJJ.GPMJNEKMNGG + 90) % 360;
		List<Vector2Int> cGNLLOMBNLC = FDDKFMBCJDH(aFFKAAPDEDD, FGBBNAOCOJJ.FCPGFIFHLFO, FGBBNAOCOJJ.NMKNAJPAIIM, FGBBNAOCOJJ.GPMJNEKMNGG);
		if (!aFFKAAPDEDD.DLHGLOECPMF(cGNLLOMBNLC) || ECIMLGGIMED(aFFKAAPDEDD, cGNLLOMBNLC))
		{
			Vector2Int aAGOOECPHIL = aFFKAAPDEDD.ECKIIOJOJLF(FGBBNAOCOJJ.NMKNAJPAIIM);
			if (NALLEJMOGIO(aFFKAAPDEDD, cGNLLOMBNLC, aAGOOECPHIL, out var IJMGJLKFNMD))
			{
				FGBBNAOCOJJ.CKCAOMJBIKB = IJMGJLKFNMD;
				FGBBNAOCOJJ.NMKNAJPAIIM = aFFKAAPDEDD.ECODGCKNFCL(IJMGJLKFNMD);
			}
		}
		EBENAPOBIBF(FGGOFDJBDKM, FGBBNAOCOJJ.FGCKOBMEKBH);
		FEOCPEJHPHK(FGGOFDJBDKM, FGBBNAOCOJJ);
		LBMLPDBDJLC(FGBBNAOCOJJ);
		LPGELACICNH(FGGOFDJBDKM, aFFKAAPDEDD, FGBBNAOCOJJ);
		return true;
	}

	private bool PGECOFJOKDH(uint FGGOFDJBDKM, PJOLOJOBHBJ FGBBNAOCOJJ, Vector3 MJKKFAGFKPA, Quaternion IIPIOOOFEIJ)
	{
		if (!IHLJLCDMAGC.TryGetValue(FGBBNAOCOJJ.FCPGFIFHLFO, out List<(Vector3, Vector3)> value) || value.Count == 0)
		{
			return false;
		}
		HJGOEJJDJBH(IHLJLCDMAGC, FGBBNAOCOJJ.FCPGFIFHLFO, MJKKFAGFKPA, IIPIOOOFEIJ, JHBMEIGIAHM);
		if (JHBMEIGIAHM.Count == 0)
		{
			return false;
		}
		bool flag = FGBBNAOCOJJ.EMNLNGLKPEI;
		foreach (PJOLOJOBHBJ item in KDJHGPCBHLB(FGGOFDJBDKM))
		{
			if (item.FGCKOBMEKBH == FGBBNAOCOJJ.FGCKOBMEKBH || !item.EMBMPACLNEE || item.EMNLNGLKPEI == flag || !IHLJLCDMAGC.TryGetValue(item.FCPGFIFHLFO, out List<(Vector3, Vector3)> value2) || value2.Count == 0)
			{
				continue;
			}
			Quaternion iIPIOOOFEIJ = DDDOEJBNMOH(item);
			HJGOEJJDJBH(IHLJLCDMAGC, item.FCPGFIFHLFO, item.NMKNAJPAIIM, iIPIOOOFEIJ, NOENDFPFJGF);
			bool flag2 = false;
			for (int i = 0; i < JHBMEIGIAHM.Count; i++)
			{
				if (flag2)
				{
					break;
				}
				for (int j = 0; j < NOENDFPFJGF.Count; j++)
				{
					if (PMCFMCMKBFN(JHBMEIGIAHM.get_Item(i), NOENDFPFJGF.get_Item(j)))
					{
						flag2 = true;
						break;
					}
				}
			}
			if (flag2)
			{
				return true;
			}
		}
		return false;
	}

	private static IDPELMDLEKL FMFHJPGMBEM(PJOLOJOBHBJ PDHMIFOADMN)
	{
		IDPELMDLEKL iDPELMDLEKL = new IDPELMDLEKL
		{
			PLEEDILDINE = PPJPNGAGGNA(PDHMIFOADMN.CKCAOMJBIKB.x, PDHMIFOADMN.CKCAOMJBIKB.y, PDHMIFOADMN.GPMJNEKMNGG, PDHMIFOADMN.IOFIAEPHKGL),
			AOHJHBNOAIM = PDHMIFOADMN.NMKNAJPAIIM.y,
			MFIOLNEKLBA = PDHMIFOADMN.MDCJADGDMAD
		};
		if (PDHMIFOADMN.NOBEINPNNLE != 0 || PDHMIFOADMN.DMNBBFLEDNA != 0)
		{
			if (PDHMIFOADMN.DMNBBFLEDNA != 0)
			{
				iDPELMDLEKL.NLCEOGLCJCH = ELHLBADIADN.MayMagnet;
				iDPELMDLEKL.GAGOFEBALGB = new IDPELMDLEKL.MOAJAJNHDAJ.GGDGEIAABBI
				{
					ACIBPBNJPFD = PDHMIFOADMN.DMNBBFLEDNA
				};
			}
			else
			{
				iDPELMDLEKL.NLCEOGLCJCH = ELHLBADIADN.Magnet;
				iDPELMDLEKL.FLCNJMLKNBP = new IDPELMDLEKL.MOAJAJNHDAJ.FEJOGPDJJGB
				{
					BHKLIAFGFBL = PDHMIFOADMN.NOBEINPNNLE
				};
			}
		}
		else if (PDHMIFOADMN.DIFPDBHBDAA != 0 || PDHMIFOADMN.ALOAMFEFOGN != 0)
		{
			if (PDHMIFOADMN.ALOAMFEFOGN != 0)
			{
				iDPELMDLEKL.NLCEOGLCJCH = ELHLBADIADN.WhiteHandmade;
				iDPELMDLEKL.ABAMODMLFOF = new IDPELMDLEKL.MOAJAJNHDAJ.HENHBNLODJL
				{
					ACIBPBNJPFD = PDHMIFOADMN.ALOAMFEFOGN
				};
			}
			else
			{
				iDPELMDLEKL.NLCEOGLCJCH = ELHLBADIADN.Handmade;
				iDPELMDLEKL.ONGIJBPKOLF = new IDPELMDLEKL.MOAJAJNHDAJ.FHNJGMNJNPD
				{
					GCOIMLPPGIH = PDHMIFOADMN.DIFPDBHBDAA
				};
			}
		}
		else
		{
			iDPELMDLEKL.NLCEOGLCJCH = ELHLBADIADN.Furiture;
			iDPELMDLEKL.HFJNDOENKJK = new IDPELMDLEKL.MOAJAJNHDAJ.GFEAFOGAONO
			{
				IPHJHNCCIPG = PDHMIFOADMN.FCPGFIFHLFO,
				CBNANIEIDMO = PDHMIFOADMN.ANMNDKFBGLL
			};
		}
		return iDPELMDLEKL;
	}

	public void AFHHJHGCGGL(uint FGCKOBMEKBH)
	{
		if (EBIEOOABMCM)
		{
			return;
		}
		MIJJBCDJAMC(PIEELHAFJED, FGCKOBMEKBH, out var FGBBNAOCOJJ);
		if (FGBBNAOCOJJ != null && FGBBNAOCOJJ.EMBMPACLNEE)
		{
			if (!HEMOBGEALBK(out var HCAMKFEPJJI))
			{
				PDOCNHDPILG.LMNJKPJOPIG(810179);
				return;
			}
			EBIEOOABMCM = true;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyEditInfoPanel);
			BBAIDCGJIAF(PIEELHAFJED, FGCKOBMEKBH);
			LDAJEIHECAE = FGCKOBMEKBH;
			NMECKHPHPFH(PIEELHAFJED, FGCKOBMEKBH);
			GKOFHGKBKPG = false;
			KIAPCEPAPIJ = false;
			PPFEDCHKAEK(DOPNDNCHIAB: true);
			KAMHFNPIAGN();
			FIKODBJHGOF(PIEELHAFJED);
			EBENAPOBIBF(PIEELHAFJED, FGCKOBMEKBH);
			KIIPALGAGBO(PIEELHAFJED, FGCKOBMEKBH);
			NLBCOCOPMOI(PIEELHAFJED, FGCKOBMEKBH, HCAMKFEPJJI, default, CNDFIBEEAAN: false);
			FEOCPEJHPHK(PIEELHAFJED, FGBBNAOCOJJ);
		}
	}

	public void ELHIKJDIPJP(MapField<uint, uint> AADGPCEGBNP = null, Action LKKOIGKDIKB = null, FPMEMJGMAJF CDFGANPDOGF = null)
	{
		PJDCPDFGFIN CS_0024_003C_003E8__locals22 = new PJDCPDFGFIN();
		CS_0024_003C_003E8__locals22._003C_003E4__this = this;
		CS_0024_003C_003E8__locals22.saveSuccess = LKKOIGKDIKB;
		CS_0024_003C_003E8__locals22.saveFinished = CDFGANPDOGF;
		if (!GIHAIHINJEE || MABNPLEAKPK)
		{
			CS_0024_003C_003E8__locals22.saveFinished?.Invoke(-1000002);
			return;
		}
		CS_0024_003C_003E8__locals22.roomId = PIEELHAFJED;
		CS_0024_003C_003E8__locals22.themeGroup = NONFDNLGBFC;
		CS_0024_003C_003E8__locals22.version = ++FICCEDJAOOO;
		MABNPLEAKPK = true;
		CS_0024_003C_003E8__locals22.completed = false;
		FPMEMJGMAJF fPMEMJGMAJF = (int errCode) =>
		{
			if (!CS_0024_003C_003E8__locals22.completed && CS_0024_003C_003E8__locals22.version == CS_0024_003C_003E8__locals22._003C_003E4__this.FICCEDJAOOO)
			{
				CS_0024_003C_003E8__locals22.completed = true;
				CS_0024_003C_003E8__locals22._003C_003E4__this.MABNPLEAKPK = false;
				if (errCode == -1000001)
				{
					CS_0024_003C_003E8__locals22._003C_003E4__this.GIHAIHINJEE = false;
					CS_0024_003C_003E8__locals22._003C_003E4__this.NONFDNLGBFC = 0u;
					CS_0024_003C_003E8__locals22.saveSuccess?.Invoke();
					LoggerHelper.Info($"[CustomEdit] 应用主题 {CS_0024_003C_003E8__locals22.themeGroup} 到房间 {CS_0024_003C_003E8__locals22.roomId} 成功");
				}
				else
				{
					LoggerHelper.Error($"[CustomEdit] 应用主题 {CS_0024_003C_003E8__locals22.themeGroup} 失败，错误码: {errCode}");
				}
				CS_0024_003C_003E8__locals22.saveFinished?.Invoke(errCode);
			}
		};
		try
		{
			Singleton<ELCLECKEIGP>.Instance.FELFLDCNHFD(CS_0024_003C_003E8__locals22.roomId, CS_0024_003C_003E8__locals22.themeGroup, AADGPCEGBNP, fPMEMJGMAJF);
		}
		catch (Exception ex)
		{
			Debug.LogError("[CustomEdit] Failed to save theme: " + ex);
			fPMEMJGMAJF(-1000002);
		}
	}

	private static bool KKGFGPADBNN(Vector3 EDMLKCMJGCP, Vector3 PLBJLNMMDCI, float JAGEDBIJEOJ, float IAPJHHPIOKF, out float BOMFNOBHNJA)
	{
		BOMFNOBHNJA = PLBJLNMMDCI.y + ((0f - EDMLKCMJGCP.x) * (JAGEDBIJEOJ - PLBJLNMMDCI.x) - EDMLKCMJGCP.z * (IAPJHHPIOKF - PLBJLNMMDCI.z)) / EDMLKCMJGCP.y;
		return true;
	}

	private static bool IKDILBEDJLM(Vector3 MJKKFAGFKPA, int GPMJNEKMNGG, Vector3 KHILNMLJJBN, Vector3 KNDIDKCCPCJ, Matrix4x4 JMPNJBLDDMC, bool KKBGODCHDNP, out Vector3 NEJOGHFLELD, out Vector3 FLCHFMLAKHE, out Vector3 IDFFHLDMBCL, out Vector3 DHJCDCCAMOA, out Vector3 MMDAOCFNNBE, out Vector3 GLNHIDAOGFN)
	{
		Quaternion quaternion = Quaternion.Euler(0f, GPMJNEKMNGG, 0f);
		Vector3 vector = MJKKFAGFKPA + quaternion * KHILNMLJJBN;
		Quaternion quaternion2 = quaternion * JMPNJBLDDMC.rotation;
		Vector3 vector2 = new Vector3(JMPNJBLDDMC.GetColumn(0).magnitude, JMPNJBLDDMC.GetColumn(1).magnitude, JMPNJBLDDMC.GetColumn(2).magnitude);
		float num = KNDIDKCCPCJ.x * 0.5f * vector2.x;
		float num2 = KNDIDKCCPCJ.y * 0.5f * vector2.y;
		float num3 = KNDIDKCCPCJ.z * 0.5f * vector2.z;
		(Vector3, Vector3, Vector3, float, Vector3, float)[] array = new (Vector3, Vector3, Vector3, float, Vector3, float)[6]
		{
			(new Vector3(0f, 0f, num3), new Vector3(0f, 0f, 1f), new Vector3(1f, 0f, 0f), num, new Vector3(0f, 1f, 0f), num2),
			(new Vector3(0f, 0f, 0f - num3), new Vector3(0f, 0f, -1f), new Vector3(1f, 0f, 0f), num, new Vector3(0f, 1f, 0f), num2),
			(new Vector3(0f, num2, 0f), new Vector3(0f, 1f, 0f), new Vector3(1f, 0f, 0f), num, new Vector3(0f, 0f, 1f), num3),
			(new Vector3(0f, 0f - num2, 0f), new Vector3(0f, -1f, 0f), new Vector3(1f, 0f, 0f), num, new Vector3(0f, 0f, 1f), num3),
			(new Vector3(num, 0f, 0f), new Vector3(1f, 0f, 0f), new Vector3(0f, 0f, 1f), num3, new Vector3(0f, 1f, 0f), num2),
			(new Vector3(0f - num, 0f, 0f), new Vector3(-1f, 0f, 0f), new Vector3(0f, 0f, 1f), num3, new Vector3(0f, 1f, 0f), num2)
		};
		int num4 = -1;
		float num5 = (KKBGODCHDNP ? float.MaxValue : float.MinValue);
		for (int i = 0; i < array.Length; i++)
		{
			float y = (quaternion2 * array[i].Item2).y;
			if (KKBGODCHDNP ? (y < num5) : (y > num5))
			{
				num5 = y;
				num4 = i;
			}
		}
		if (num4 < 0)
		{
			NEJOGHFLELD = Vector3.zero;
			FLCHFMLAKHE = Vector3.zero;
			IDFFHLDMBCL = (DHJCDCCAMOA = (MMDAOCFNNBE = (GLNHIDAOGFN = Vector3.zero)));
			return false;
		}
		(Vector3, Vector3, Vector3, float, Vector3, float) tuple = array[num4];
		Vector3 vector3 = vector + quaternion2 * tuple.Item1;
		IDFFHLDMBCL = vector3 + quaternion2 * (-tuple.Item3 * tuple.Item4 - tuple.Item5 * tuple.Item6);
		DHJCDCCAMOA = vector3 + quaternion2 * (tuple.Item3 * tuple.Item4 - tuple.Item5 * tuple.Item6);
		MMDAOCFNNBE = vector3 + quaternion2 * (tuple.Item3 * tuple.Item4 + tuple.Item5 * tuple.Item6);
		GLNHIDAOGFN = vector3 + quaternion2 * (-tuple.Item3 * tuple.Item4 + tuple.Item5 * tuple.Item6);
		NEJOGHFLELD = Vector3.Cross(DHJCDCCAMOA - IDFFHLDMBCL, GLNHIDAOGFN - IDFFHLDMBCL);
		if (Mathf.Abs(NEJOGHFLELD.y) < 1E-05f)
		{
			FLCHFMLAKHE = Vector3.zero;
			return false;
		}
		if (KKBGODCHDNP && NEJOGHFLELD.y > 0f)
		{
			NEJOGHFLELD = -NEJOGHFLELD;
		}
		if (!KKBGODCHDNP && NEJOGHFLELD.y < 0f)
		{
			NEJOGHFLELD = -NEJOGHFLELD;
		}
		FLCHFMLAKHE = IDFFHLDMBCL;
		return true;
	}

	private bool PEBFDBNPLCN(uint FGGOFDJBDKM, uint FGCKOBMEKBH)
	{
		List<PJOLOJOBHBJ> list = KDJHGPCBHLB(FGGOFDJBDKM);
		MIJJBCDJAMC(FGGOFDJBDKM, FGCKOBMEKBH, out var FGBBNAOCOJJ);
		if (FGBBNAOCOJJ == null)
		{
			return false;
		}
		List<uint> list2 = new List<uint>();
		if (OHKHLPLOAMP(FGBBNAOCOJJ.FCPGFIFHLFO))
		{
			foreach (PJOLOJOBHBJ item in list)
			{
				if (item.FGCKOBMEKBH != FGCKOBMEKBH && item.EMBMPACLNEE && IBNDAEDDMID(FGBBNAOCOJJ, item))
				{
					list2.Add(item.FGCKOBMEKBH);
				}
			}
		}
		KLLDMIMADFA kLLDMIMADFA = GMEPIMBOOLN(FGGOFDJBDKM);
		FIKODBJHGOF(FGGOFDJBDKM);
		kLLDMIMADFA?.MHMNHHGDGPL(FGCKOBMEKBH);
		EBENAPOBIBF(FGGOFDJBDKM, FGCKOBMEKBH);
		if (FGBBNAOCOJJ.MMNLLHAPPOH != null)
		{
			AGIGLACNJLN(FGGOFDJBDKM, FGBBNAOCOJJ);
			if (FGBBNAOCOJJ.ELMFNGIGAFA != null)
			{
				FGBBNAOCOJJ.ELMFNGIGAFA.MHEEICBDOEE();
			}
			GOMJMDDNNKN(FGBBNAOCOJJ);
			FGBBNAOCOJJ.MMNLLHAPPOH.KJKHOEOBEPE(JLDANEKNAAH: false);
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(FGBBNAOCOJJ.MMNLLHAPPOH);
			FGBBNAOCOJJ.MMNLLHAPPOH = null;
		}
		FGBBNAOCOJJ.EMBMPACLNEE = false;
		list.Remove(FGBBNAOCOJJ);
		MAHELGBMIGH(FGGOFDJBDKM, FGCKOBMEKBH);
		if (NLJEKPCFGBG == FGBBNAOCOJJ)
		{
			NLJEKPCFGBG = null;
		}
		foreach (uint item2 in list2)
		{
			if (!MIJJBCDJAMC(FGGOFDJBDKM, item2, out var FGBBNAOCOJJ2) || !FGBBNAOCOJJ2.EMBMPACLNEE || !(FGBBNAOCOJJ2.MMNLLHAPPOH != null))
			{
				continue;
			}
			List<PJOLOJOBHBJ> list3 = new List<PJOLOJOBHBJ>();
			foreach (PJOLOJOBHBJ item3 in list)
			{
				if (item3.FGCKOBMEKBH != item2 && item3.EMBMPACLNEE)
				{
					list3.Add(item3);
				}
			}
			List<(FLCNCCAKGDM, int)> hLCHFNAGENN = LELKAMCGNKB(FGBBNAOCOJJ2, list3);
			ONPECEMFMIC(FGBBNAOCOJJ2, hLCHFNAGENN);
		}
		DBOBBBLDNEB(FGGOFDJBDKM);
		return true;
	}

	private int AHGKOAKOIKI(uint FGGOFDJBDKM, uint OONNDCBCALE)
	{
		int num = 0;
		foreach (PJOLOJOBHBJ item in KDJHGPCBHLB(FGGOFDJBDKM))
		{
			if (item.EMBMPACLNEE && item.ALOAMFEFOGN == OONNDCBCALE)
			{
				num++;
			}
		}
		return num;
	}

	private void JFJHNPDPCNC(PJOLOJOBHBJ FGBBNAOCOJJ, GameObject PJIBLJBPEAO, uint DMMONDGHBDM, Action NBMEINEPCOJ)
	{
		if (PJIBLJBPEAO == null)
		{
			NBMEINEPCOJ?.Invoke();
			return;
		}
		if (!GMGJGICNBJH.ContainsKey(FGBBNAOCOJJ.FGGOFDJBDKM))
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PJIBLJBPEAO);
			NBMEINEPCOJ?.Invoke();
			return;
		}
		PJIBLJBPEAO.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.DBMIKNOKFJC);
		FGBBNAOCOJJ.MMNLLHAPPOH = PJIBLJBPEAO;
		LBMLPDBDJLC(FGBBNAOCOJJ);
		if (FGBBNAOCOJJ.ALOAMFEFOGN != 0)
		{
			HandmadeInteractBinding handmadeInteractBinding = FGBBNAOCOJJ.MMNLLHAPPOH.GGIKAPJFCNL<HandmadeInteractBinding>();
			EHHOIKPPCHM oEDJAIAEONJ = Singleton<OCOKBDONLOK>.Instance.ICKJCAGKHFN(FGBBNAOCOJJ.ALOAMFEFOGN);
			handmadeInteractBinding.PKBKGFGNFBL(oEDJAIAEONJ);
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr != null)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.CHICLJNEOAB(handmadeInteractBinding);
			}
		}
		if (FGBBNAOCOJJ.DMNBBFLEDNA != 0)
		{
			EFOIFOKMIAE(FGBBNAOCOJJ);
		}
		AGLHGEDOMDP(DMMONDGHBDM, FGBBNAOCOJJ);
		if (FMHLFPAJPFP.TryGetValue(DMMONDGHBDM, out List<(Vector3, Vector3)> value) && value.Count > 0 && FIKODBJHGOF(FGBBNAOCOJJ.FGGOFDJBDKM) != null)
		{
			EBENAPOBIBF(FGBBNAOCOJJ.FGGOFDJBDKM, FGBBNAOCOJJ.FGCKOBMEKBH);
			FEOCPEJHPHK(FGBBNAOCOJJ.FGGOFDJBDKM, FGBBNAOCOJJ);
		}
		JHEDIPCCBCN(FGBBNAOCOJJ.FGGOFDJBDKM, FGBBNAOCOJJ);
		FurnitureBinding component = PJIBLJBPEAO.GetComponent<FurnitureBinding>();
		if (component != null)
		{
			component.DAEMAIHIPAL(FGBBNAOCOJJ.FGGOFDJBDKM, FGBBNAOCOJJ.FCPGFIFHLFO, NNDKKKIIBOH: true, FGBBNAOCOJJ);
			FGBBNAOCOJJ.ELMFNGIGAFA = component.FurnitureEntity;
			FGBBNAOCOJJ.ELMFNGIGAFA?.HGHLFDPBKGO(FGBBNAOCOJJ.ANMNDKFBGLL);
		}
		if ((NLJEKPCFGBG != null && NLJEKPCFGBG.FGCKOBMEKBH == FGBBNAOCOJJ.FGCKOBMEKBH) || !FGBBNAOCOJJ.EMBMPACLNEE)
		{
			NJACMCMNJEO(FGBBNAOCOJJ, GFDABLKFBKG: true);
		}
		else
		{
			NJACMCMNJEO(FGBBNAOCOJJ, GFDABLKFBKG: false);
		}
		GameObject gameObject = FGBBNAOCOJJ.ELMFNGIGAFA?.GBNCDMBLKMC();
		((gameObject != null) ? gameObject : PJIBLJBPEAO).KJKHOEOBEPE(BEKOKNFLFAP(FGBBNAOCOJJ));
		FGBBNAOCOJJ.ELMFNGIGAFA?.LCEFKAIFIOK();
		NBMEINEPCOJ?.Invoke();
	}

	private bool IFNCGBKGKIA(out RaycastHit JKHBCNNBLHB)
	{
		JKHBCNNBLHB = default;
		Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
		if (camera == null)
		{
			return false;
		}
		int num = Physics.RaycastNonAlloc(camera.ScreenPointToRay(Input.mousePosition), BNPKJFJIMOE, 100f, 1 << NACKOCGAGBE.PJHLADMGOIM);
		float num2 = float.MaxValue;
		bool result = false;
		for (int i = 0; i < num; i++)
		{
			if (!(BNPKJFJIMOE[i].collider == null) && BNPKJFJIMOE[i].distance < num2)
			{
				num2 = BNPKJFJIMOE[i].distance;
				JKHBCNNBLHB = BNPKJFJIMOE[i];
				result = true;
			}
		}
		return result;
	}

	public static uint BFLHAAGGJGM(uint IOFIAEPHKGL)
	{
		LKPKEOCIFAI.NNDLPOBBOPC.ForcePreLoadAll();
		List<GKAEIFINIKB> list = LKPKEOCIFAI.NNDLPOBBOPC.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			GKAEIFINIKB gKAEIFINIKB = list.get_Item(i);
			if (gKAEIFINIKB.MNMFEKNDHKC == IOFIAEPHKGL)
			{
				return gKAEIFINIKB.ONFNKGIOIAH;
			}
		}
		return 0u;
	}

	private bool HEMOBGEALBK(out RaycastHit HCAMKFEPJJI)
	{
		HCAMKFEPJJI = default;
		Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
		if (camera == null)
		{
			return false;
		}
		Vector3 position = camera.transform.position + camera.transform.forward * 2f;
		Vector3 pos = camera.WorldToScreenPoint(position);
		Ray pFBDLDGDKLI = camera.ScreenPointToRay(pos);
		BDGKONKNBKK(pFBDLDGDKLI, out HCAMKFEPJJI, out var MBPBNIDPBIF);
		return MBPBNIDPBIF;
	}

	private void HJPFOPJMCCP(uint FGGOFDJBDKM, PJOLOJOBHBJ NMMILDIJDLE, bool NCOMLPIBNOA = true, HashSet<uint> LGIDOBOFPCG = null)
	{
		if (LGIDOBOFPCG == null)
		{
			LGIDOBOFPCG = new HashSet<uint>();
		}
		if (!LGIDOBOFPCG.Add(NMMILDIJDLE.FGCKOBMEKBH))
		{
			return;
		}
		KLLDMIMADFA kLLDMIMADFA = GMEPIMBOOLN(FGGOFDJBDKM);
		if (kLLDMIMADFA == null)
		{
			return;
		}
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(FGGOFDJBDKM);
		List<uint> list = kLLDMIMADFA.AHMJCJFPLKE(NMMILDIJDLE.FGCKOBMEKBH);
		Quaternion quaternion = Quaternion.Euler(0f, NMMILDIJDLE.GPMJNEKMNGG, 0f);
		foreach (uint item in list)
		{
			MIJJBCDJAMC(FGGOFDJBDKM, item, out var FGBBNAOCOJJ);
			if (FGBBNAOCOJJ != null && FGBBNAOCOJJ.EMBMPACLNEE)
			{
				Vector3 vector = NMMILDIJDLE.NMKNAJPAIIM + quaternion * FGBBNAOCOJJ.AKIKKOHOLIM;
				int num = (NMMILDIJDLE.GPMJNEKMNGG + FGBBNAOCOJJ.NPIFJINBMEG) % 360;
				if (num < 0)
				{
					num += 360;
				}
				if (NCOMLPIBNOA)
				{
					EBENAPOBIBF(FGGOFDJBDKM, item);
				}
				FGBBNAOCOJJ.NMKNAJPAIIM = vector;
				FGBBNAOCOJJ.GPMJNEKMNGG = num;
				FGBBNAOCOJJ.CKCAOMJBIKB = oEOHBJGGFKH?.ECKIIOJOJLF(vector) ?? FGBBNAOCOJJ.CKCAOMJBIKB;
				if (NCOMLPIBNOA)
				{
					FEOCPEJHPHK(FGGOFDJBDKM, FGBBNAOCOJJ);
				}
				LBMLPDBDJLC(FGBBNAOCOJJ);
				HJPFOPJMCCP(FGGOFDJBDKM, FGBBNAOCOJJ, NCOMLPIBNOA, LGIDOBOFPCG);
			}
		}
	}

	private bool KIFAAHLMFBM(uint FCPGFIFHLFO)
	{
		if (!CLDDMALOPNE(FCPGFIFHLFO))
		{
			return HLBIHGJDJOE(FCPGFIFHLFO);
		}
		return true;
	}

	private bool AINFPDOBEKD(uint FGGOFDJBDKM, uint FGCKOBMEKBH)
	{
		MIJJBCDJAMC(FGGOFDJBDKM, FGCKOBMEKBH, out var FGBBNAOCOJJ);
		if (FGBBNAOCOJJ == null || !FGBBNAOCOJJ.EMBMPACLNEE)
		{
			return false;
		}
		if (FGBBNAOCOJJ.EMNLNGLKPEI)
		{
			return POEDKCPBPIO(FGGOFDJBDKM, FGBBNAOCOJJ);
		}
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(FGGOFDJBDKM);
		FGBBNAOCOJJ.GPMJNEKMNGG = (FGBBNAOCOJJ.GPMJNEKMNGG + 90) % 360;
		if (oEOHBJGGFKH != null)
		{
			HCIJJAOJMHF(oEOHBJGGFKH, FGBBNAOCOJJ);
		}
		EBENAPOBIBF(FGGOFDJBDKM, FGCKOBMEKBH);
		FEOCPEJHPHK(FGGOFDJBDKM, FGBBNAOCOJJ);
		LBMLPDBDJLC(FGBBNAOCOJJ);
		HJPFOPJMCCP(FGGOFDJBDKM, FGBBNAOCOJJ);
		KAMHFNPIAGN();
		DJNGFNFEGLB(FGGOFDJBDKM, oEOHBJGGFKH, FGBBNAOCOJJ);
		return true;
	}

	public void KBPPGLKLELA()
	{
		PBINGCFPCND = !PBINGCFPCND;
		if (EBIEOOABMCM)
		{
			KAMHFNPIAGN();
			HAHELJLCDCF();
		}
	}

	private void HCIJJAOJMHF(OEOHBJGGFKH JCMPGFFGENB, PJOLOJOBHBJ FGBBNAOCOJJ)
	{
		JHHLHOJKFFH CS_0024_003C_003E8__locals9 = new JHHLHOJKFFH();
		CS_0024_003C_003E8__locals9.worldPos = FGBBNAOCOJJ.NMKNAJPAIIM;
		List<Vector2Int> list = GAFPJBHMIDK(JCMPGFFGENB, FGBBNAOCOJJ.FCPGFIFHLFO, CS_0024_003C_003E8__locals9.worldPos, FGBBNAOCOJJ.GPMJNEKMNGG);
		if (list.Count == 0)
		{
			return;
		}
		CS_0024_003C_003E8__locals9.isOnGround = HGKIGKNAENL(FGBBNAOCOJJ) == 0;
		if (CS_0024_003C_003E8__locals9.isOnGround)
		{
			if (JCMPGFFGENB.DLHGLOECPMF(list, CS_0024_003C_003E8__locals9.worldPos.y))
			{
				return;
			}
		}
		else if (JCMPGFFGENB.DLHGLOECPMF(list))
		{
			return;
		}
		Vector2Int aAGOOECPHIL = JCMPGFFGENB.ECKIIOJOJLF(CS_0024_003C_003E8__locals9.worldPos);
		if (AAFOHGHDGOJ(JCMPGFFGENB, list, aAGOOECPHIL, (Vector2Int _) => (!CS_0024_003C_003E8__locals9.isOnGround) ? ((float?)null) : new float?(CS_0024_003C_003E8__locals9.worldPos.y), out var IJMGJLKFNMD))
		{
			Vector3 vector = JCMPGFFGENB.ECODGCKNFCL(IJMGJLKFNMD);
			FGBBNAOCOJJ.NMKNAJPAIIM = new Vector3(vector.x, CS_0024_003C_003E8__locals9.worldPos.y, vector.z);
			FGBBNAOCOJJ.CKCAOMJBIKB = IJMGJLKFNMD;
		}
	}

	public int MBJACPHLNGN(uint LCFFDOIJLOM)
	{
		return AKAONGMGPAB(PIEELHAFJED)?.JALFBFGIGMI(LCFFDOIJLOM) ?? 0;
	}

	[CompilerGenerated]
	internal static bool JAKPJBGFOHC(int GHPNBMEBIJD, int IAOMHNNIPFC, ref NOHBKOJELLP P_2)
	{
		int num = GHPNBMEBIJD * GHPNBMEBIJD + IAOMHNNIPFC * IAOMHNNIPFC;
		if (num >= P_2.bestDistSq)
		{
			return false;
		}
		Vector2Int vector2Int = new Vector2Int(P_2.pivotGrid.x + GHPNBMEBIJD, P_2.pivotGrid.y + IAOMHNNIPFC);
		float? num2 = P_2.resolveCheckY(vector2Int);
		for (int i = 0; i < P_2.n; i++)
		{
			Vector2Int hPFIIAAENEO = new Vector2Int(P_2.cells.get_Item(i).x + GHPNBMEBIJD, P_2.cells.get_Item(i).y + IAOMHNNIPFC);
			if (!(num2.HasValue ? P_2.grid.PGJAFPOIEAG(hPFIIAAENEO, num2.Value) : P_2.grid.PGJAFPOIEAG(hPFIIAAENEO)))
			{
				return false;
			}
		}
		P_2.bestDistSq = num;
		P_2.localPivot = vector2Int;
		return true;
	}

	private static string AGCNOPJPKOH(AIGPGMOFHLN GFOFAFBDNJA)
	{
		FPKJKNCBJOL dataById = LKPKEOCIFAI.NBKCLOPILAE.GetDataById(GFOFAFBDNJA.AJKLCLDAEGD, ignoreEmpty: true);
		if (dataById == null)
		{
			return GFOFAFBDNJA.DMLMEKCKICG;
		}
		if (Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() != CKAPHICAFCE.Female)
		{
			return dataById.KLDCPADPDLH;
		}
		return dataById.JJFOMLMDIKM;
	}

	public bool MLLCDGKFFJC(uint OONNDCBCALE)
	{
		int num = Singleton<OCOKBDONLOK>.Instance.ICKJCAGKHFN(OONNDCBCALE)?.MPHHMBBAMOB ?? 0;
		int num2 = AHGKOAKOIKI(OONNDCBCALE);
		if (num - num2 <= 0)
		{
			return false;
		}
		return true;
	}

	private static List<Vector2Int> FMAEOCPINLB(OEOHBJGGFKH JCMPGFFGENB, List<(Vector3, Vector3)> HCPEGCJLEOB, Vector3 NMKNAJPAIIM, int GPMJNEKMNGG, float LIDANIJKCKD = 0.1f)
	{
		List<Vector2Int> list = new List<Vector2Int>();
		JABIOJCCEBH(JCMPGFFGENB, HCPEGCJLEOB, NMKNAJPAIIM, GPMJNEKMNGG, list, LIDANIJKCKD);
		return list;
	}

	public bool HNBCIAONNAF(uint PDLHEPLPHIB)
	{
		if (!Singleton<EFGLCGLPMEC>.Instance.FKOBAHKLGFP)
		{
			return false;
		}
		int num = Singleton<EFGLCGLPMEC>.Instance.NEMKKMIPBEL(PDLHEPLPHIB).NIIHMGGLEBH;
		int num2 = LIIJNDHIBNN(PDLHEPLPHIB);
		if (num - num2 <= 0)
		{
			return false;
		}
		return true;
	}

	private static void HJGOEJJDJBH(Dictionary<uint, List<(Vector3, Vector3)>> MFEGNJHOFCM, uint FCPGFIFHLFO, Vector3 MJKKFAGFKPA, Quaternion IIPIOOOFEIJ, List<AIPOBJFNOMO> KECPAHCJPGA)
	{
		KECPAHCJPGA.Clear();
		if (MFEGNJHOFCM.TryGetValue(FCPGFIFHLFO, out var value) && value.Count != 0)
		{
			HJGOEJJDJBH(value, MJKKFAGFKPA, IIPIOOOFEIJ, KECPAHCJPGA);
		}
	}

	private void IJNDAOGJKKD(PJOLOJOBHBJ FGBBNAOCOJJ, bool NGDDOAACBCM, Action NBMEINEPCOJ = null)
	{
		GJLPIEFDPOJ CS_0024_003C_003E8__locals58 = new GJLPIEFDPOJ();
		CS_0024_003C_003E8__locals58._003C_003E4__this = this;
		CS_0024_003C_003E8__locals58.placement = FGBBNAOCOJJ;
		CS_0024_003C_003E8__locals58.onComplete = NBMEINEPCOJ;
		if (CS_0024_003C_003E8__locals58.placement.MMNLLHAPPOH != null)
		{
			LBMLPDBDJLC(CS_0024_003C_003E8__locals58.placement);
			CS_0024_003C_003E8__locals58.placement.MMNLLHAPPOH.KJKHOEOBEPE(BEKOKNFLFAP(CS_0024_003C_003E8__locals58.placement));
			CS_0024_003C_003E8__locals58.onComplete?.Invoke();
			return;
		}
		string cLPIBAHMDDP;
		if (CS_0024_003C_003E8__locals58.placement.DIFPDBHBDAA != 0)
		{
			string text;
			int num;
			if (CS_0024_003C_003E8__locals58.placement.IBABPPPKDJB == MLNEPHKNBIG.WallOrnament)
			{
				AIGPGMOFHLN dataById = LKPKEOCIFAI.DAMPFBEGHME.GetDataById(CS_0024_003C_003E8__locals58.placement.DIFPDBHBDAA);
				if (dataById == null)
				{
					CS_0024_003C_003E8__locals58.onComplete?.Invoke();
					return;
				}
				text = AGCNOPJPKOH(dataById);
				num = 101;
			}
			else
			{
				CNMMKFNGAMN dataById2 = LKPKEOCIFAI.AKBPJDNDBLC.GetDataById(CS_0024_003C_003E8__locals58.placement.DIFPDBHBDAA);
				if (dataById2 == null)
				{
					CS_0024_003C_003E8__locals58.onComplete?.Invoke();
					return;
				}
				text = dataById2.DMLMEKCKICG;
				num = (int)dataById2.PAPJDGEPNMB;
			}
			if (string.IsNullOrEmpty(text))
			{
				CS_0024_003C_003E8__locals58.onComplete?.Invoke();
				return;
			}
			cLPIBAHMDDP = text;
			CS_0024_003C_003E8__locals58.colliderCacheId = CS_0024_003C_003E8__locals58.placement.FCPGFIFHLFO;
			switch (num)
			{
			case 1:
				if (NGDDOAACBCM)
				{
					Singleton<JIHMNDGPNMF>.Instance.DACEMNPMOMI(cLPIBAHMDDP, (string path, UnityEngine.Object obj, object userData) =>
					{
						GameObject gameObject4 = obj as GameObject;
						if (gameObject4 != null)
						{
							FLAGLEKCAHO(gameObject4.transform, NACKOCGAGBE.KPDAGMPMJAM);
						}
						CS_0024_003C_003E8__locals58._003C_003E4__this.JFJHNPDPCNC(CS_0024_003C_003E8__locals58.placement, gameObject4, CS_0024_003C_003E8__locals58.colliderCacheId, CS_0024_003C_003E8__locals58.onComplete);
						CS_0024_003C_003E8__locals58._003C_003E4__this.CILHFCICPHD(gameObject4);
					});
				}
				else
				{
					GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.NHPFPPALJGE(cLPIBAHMDDP);
					if (gameObject != null)
					{
						FLAGLEKCAHO(gameObject.transform, NACKOCGAGBE.KPDAGMPMJAM);
					}
					JFJHNPDPCNC(CS_0024_003C_003E8__locals58.placement, gameObject, CS_0024_003C_003E8__locals58.colliderCacheId, CS_0024_003C_003E8__locals58.onComplete);
					CILHFCICPHD(gameObject);
				}
				break;
			case 2:
			case 101:
				if (NGDDOAACBCM)
				{
					Singleton<JIHMNDGPNMF>.Instance.AMBJMMHHOBL(cLPIBAHMDDP, (string path, UnityEngine.Object obj, object userData) =>
					{
						GameObject gameObject4 = obj as GameObject;
						if (gameObject4 != null)
						{
							FLAGLEKCAHO(gameObject4.transform, NACKOCGAGBE.KPDAGMPMJAM);
						}
						CS_0024_003C_003E8__locals58._003C_003E4__this.JFJHNPDPCNC(CS_0024_003C_003E8__locals58.placement, gameObject4, CS_0024_003C_003E8__locals58.colliderCacheId, CS_0024_003C_003E8__locals58.onComplete);
						CS_0024_003C_003E8__locals58._003C_003E4__this.CILHFCICPHD(gameObject4);
					});
				}
				else
				{
					GameObject gameObject2 = Singleton<JIHMNDGPNMF>.Instance.MNIKJNGBCJJ(cLPIBAHMDDP);
					if (gameObject2 != null)
					{
						FLAGLEKCAHO(gameObject2.transform, NACKOCGAGBE.KPDAGMPMJAM);
					}
					JFJHNPDPCNC(CS_0024_003C_003E8__locals58.placement, gameObject2, CS_0024_003C_003E8__locals58.colliderCacheId, CS_0024_003C_003E8__locals58.onComplete);
					CILHFCICPHD(gameObject2);
				}
				break;
			default:
				CS_0024_003C_003E8__locals58.onComplete?.Invoke();
				break;
			}
			return;
		}
		if (CS_0024_003C_003E8__locals58.placement.NOBEINPNNLE != 0)
		{
			AIGPGMOFHLN dataById3 = LKPKEOCIFAI.DAMPFBEGHME.GetDataById(CS_0024_003C_003E8__locals58.placement.NOBEINPNNLE);
			if (dataById3 == null || string.IsNullOrEmpty(dataById3.DMLMEKCKICG))
			{
				CS_0024_003C_003E8__locals58.onComplete?.Invoke();
				return;
			}
			cLPIBAHMDDP = AGCNOPJPKOH(dataById3);
			CS_0024_003C_003E8__locals58.colliderCacheId = CS_0024_003C_003E8__locals58.placement.FCPGFIFHLFO;
			if (NGDDOAACBCM)
			{
				Singleton<JIHMNDGPNMF>.Instance.AMBJMMHHOBL(cLPIBAHMDDP, (string path, UnityEngine.Object obj, object userData) =>
				{
					GameObject gameObject4 = obj as GameObject;
					if (gameObject4 != null)
					{
						FLAGLEKCAHO(gameObject4.transform, NACKOCGAGBE.KPDAGMPMJAM);
					}
					CS_0024_003C_003E8__locals58._003C_003E4__this.JFJHNPDPCNC(CS_0024_003C_003E8__locals58.placement, gameObject4, CS_0024_003C_003E8__locals58.colliderCacheId, CS_0024_003C_003E8__locals58.onComplete);
					CS_0024_003C_003E8__locals58._003C_003E4__this.CILHFCICPHD(gameObject4);
				});
			}
			else
			{
				GameObject gameObject3 = Singleton<JIHMNDGPNMF>.Instance.MNIKJNGBCJJ(cLPIBAHMDDP);
				if (gameObject3 != null)
				{
					FLAGLEKCAHO(gameObject3.transform, NACKOCGAGBE.KPDAGMPMJAM);
				}
				JFJHNPDPCNC(CS_0024_003C_003E8__locals58.placement, gameObject3, CS_0024_003C_003E8__locals58.colliderCacheId, CS_0024_003C_003E8__locals58.onComplete);
				CILHFCICPHD(gameObject3);
			}
			return;
		}
		LEHLFIHMDPK dataById4 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(CS_0024_003C_003E8__locals58.placement.FCPGFIFHLFO);
		if (dataById4 == null || string.IsNullOrEmpty(dataById4.KBBFODEPNLK))
		{
			CS_0024_003C_003E8__locals58.onComplete?.Invoke();
			return;
		}
		cLPIBAHMDDP = dataById4.KBBFODEPNLK;
		CS_0024_003C_003E8__locals58.colliderCacheId = CS_0024_003C_003E8__locals58.placement.FCPGFIFHLFO;
		if (NGDDOAACBCM)
		{
			Singleton<JIHMNDGPNMF>.Instance.OJLLFBELLFB(cLPIBAHMDDP, (GameObject go) =>
			{
				CS_0024_003C_003E8__locals58._003C_003E4__this.JFJHNPDPCNC(CS_0024_003C_003E8__locals58.placement, go, CS_0024_003C_003E8__locals58.colliderCacheId, CS_0024_003C_003E8__locals58.onComplete);
			});
		}
		else
		{
			GameObject pJIBLJBPEAO = Singleton<JIHMNDGPNMF>.Instance.DHEMOHEABAG(cLPIBAHMDDP);
			JFJHNPDPCNC(CS_0024_003C_003E8__locals58.placement, pJIBLJBPEAO, CS_0024_003C_003E8__locals58.colliderCacheId, CS_0024_003C_003E8__locals58.onComplete);
		}
	}

	private List<(FLCNCCAKGDM box, int sourceIndex)> DDJGLLNHJPI(uint FGGOFDJBDKM)
	{
		List<FLCNCCAKGDM> list = CPBNPPEBGKM(FGGOFDJBDKM);
		if (list == null || list.Count == 0)
		{
			return new List<(FLCNCCAKGDM, int)>();
		}
		List<List<FLCNCCAKGDM>> list2 = new List<List<FLCNCCAKGDM>>();
		foreach (PJOLOJOBHBJ item in KDJHGPCBHLB(FGGOFDJBDKM))
		{
			if (item.EMBMPACLNEE)
			{
				List<FLCNCCAKGDM> list3 = DNFDNGHNEGB(item);
				if (list3.Count > 0)
				{
					list2.Add(list3);
				}
			}
		}
		return FBOOAMNEBDB(list, list2);
	}

	private static void EKFMKAGLICB(OEOHBJGGFKH JCMPGFFGENB, Vector3 MJKKFAGFKPA, int GPMJNEKMNGG, List<(Vector3 localCenter, Vector3 boxSize, Matrix4x4 localToRoot)> HCPEGCJLEOB, Dictionary<Vector2Int, float> IJDGMPKIIEJ)
	{
		float num = OEOHBJGGFKH.NAHINAHLMEK * 0.5f;
		List<Vector2Int> list = new List<Vector2Int>();
		foreach (var (kHILNMLJJBN, kNDIDKCCPCJ, jMPNJBLDDMC) in HCPEGCJLEOB)
		{
			if (!IKDILBEDJLM(MJKKFAGFKPA, GPMJNEKMNGG, kHILNMLJJBN, kNDIDKCCPCJ, jMPNJBLDDMC, KKBGODCHDNP: true, out var NEJOGHFLELD, out var FLCHFMLAKHE, out var IDFFHLDMBCL, out var DHJCDCCAMOA, out var MMDAOCFNNBE, out var GLNHIDAOGFN))
			{
				continue;
			}
			MGNHHCGFIGF(JCMPGFFGENB, IDFFHLDMBCL, DHJCDCCAMOA, MMDAOCFNNBE, GLNHIDAOGFN, list);
			foreach (Vector2Int item in list)
			{
				Vector3 vector = JCMPGFFGENB.ECODGCKNFCL(item);
				float num2 = vector.x + num;
				float num3 = vector.z + num;
				if (AAMIFAPCCIB(num2, num3, IDFFHLDMBCL, DHJCDCCAMOA, MMDAOCFNNBE, GLNHIDAOGFN) && KKGFGPADBNN(NEJOGHFLELD, FLCHFMLAKHE, num2, num3, out var BOMFNOBHNJA) && (!IJDGMPKIIEJ.TryGetValue(item, out var value) || BOMFNOBHNJA < value))
				{
					IJDGMPKIIEJ.set_Item(item, BOMFNOBHNJA);
				}
			}
		}
	}

	private List<Vector2Int> FDDKFMBCJDH(AFFKAAPDEDD IHOACKPBDOB, uint FCPGFIFHLFO, Vector3 NMKNAJPAIIM, int GPMJNEKMNGG)
	{
		if (!FMHLFPAJPFP.TryGetValue(FCPGFIFHLFO, out List<(Vector3, Vector3)> value) || value.Count == 0)
		{
			return new List<Vector2Int>();
		}
		float lIDANIJKCKD = ((FCPGFIFHLFO >= 10000000) ? 0f : 0.1f);
		return AENDIPLKFOO(IHOACKPBDOB, value, NMKNAJPAIIM, GPMJNEKMNGG, lIDANIJKCKD);
	}

	private void JHDHPCGILDM(uint FCPGFIFHLFO, Vector3 MJKKFAGFKPA, int GPMJNEKMNGG, out float PFFIOILDCDB, out float LCHDAMLLOII)
	{
		ENDGNNNKGDF(EBFCADANPGK, FCPGFIFHLFO, MJKKFAGFKPA, GPMJNEKMNGG, out PFFIOILDCDB, out LCHDAMLLOII);
	}

	public bool IODKJCOJAAJ(uint PLGKJGGPCEE)
	{
		if (!Singleton<EFGLCGLPMEC>.Instance.FKOBAHKLGFP)
		{
			return false;
		}
		NIEGLFOPNPO nIEGLFOPNPO = Singleton<EFGLCGLPMEC>.Instance.ECNAEJFBLOH(PLGKJGGPCEE);
		if (nIEGLFOPNPO != null)
		{
			return LIIJNDHIBNN(nIEGLFOPNPO.GCOIMLPPGIH, PLGKJGGPCEE) == 0;
		}
		return false;
	}

	private static bool ANFJCGJJKCG(PJOLOJOBHBJ PDHMIFOADMN, HGOCGFLJGEH FMIMJPGEAEL)
	{
		if (PDHMIFOADMN == null || FMIMJPGEAEL == null)
		{
			return false;
		}
		if (PDHMIFOADMN.DIFPDBHBDAA == 0 && PDHMIFOADMN.NOBEINPNNLE == 0 && PDHMIFOADMN.FCPGFIFHLFO != FMIMJPGEAEL.FCPGFIFHLFO)
		{
			return false;
		}
		if (PDHMIFOADMN.DIFPDBHBDAA != FMIMJPGEAEL.DIFPDBHBDAA)
		{
			return false;
		}
		if (PDHMIFOADMN.ALOAMFEFOGN != FMIMJPGEAEL.ALOAMFEFOGN)
		{
			return false;
		}
		if (PDHMIFOADMN.NOBEINPNNLE != FMIMJPGEAEL.NOBEINPNNLE)
		{
			return false;
		}
		if (PDHMIFOADMN.DMNBBFLEDNA != FMIMJPGEAEL.DMNBBFLEDNA)
		{
			return false;
		}
		if (PDHMIFOADMN.ANMNDKFBGLL != FMIMJPGEAEL.ANMNDKFBGLL)
		{
			return false;
		}
		if (PDHMIFOADMN.CKCAOMJBIKB != FMIMJPGEAEL.CKCAOMJBIKB)
		{
			return false;
		}
		if (!Mathf.Approximately(PDHMIFOADMN.NMKNAJPAIIM.y, FMIMJPGEAEL.IIDLNHFNHMB))
		{
			return false;
		}
		if (PDHMIFOADMN.GPMJNEKMNGG != FMIMJPGEAEL.GPMJNEKMNGG)
		{
			return false;
		}
		if (PDHMIFOADMN.IOFIAEPHKGL != FMIMJPGEAEL.IOFIAEPHKGL)
		{
			return false;
		}
		if (PDHMIFOADMN.MDCJADGDMAD != FMIMJPGEAEL.MDCJADGDMAD)
		{
			return false;
		}
		return true;
	}

	private void FFHLPFFKGBN(uint FGGOFDJBDKM, List<Vector2Int> BDFBDEOHGBC, List<Vector2Int> BGHHBGOGMBG, Dictionary<Vector2Int, float> MJNFADKAIBN = null)
	{
		if (!EBIEOOABMCM || FGGOFDJBDKM == 0)
		{
			return;
		}
		DHDNNHFGKOG = BDFBDEOHGBC;
		DOLBHGDLPKH = BGHHBGOGMBG;
		GIJICNMMOOJ = MJNFADKAIBN;
		if (PBINGCFPCND)
		{
			HIPOOHAOPAA?.AOIJFOGADFD();
			if (HIPOOHAOPAA != null)
			{
				OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(FGGOFDJBDKM);
				if (oEOHBJGGFKH != null)
				{
					HIPOOHAOPAA.BOBPGFOHIIE(oEOHBJGGFKH.JMMOANKCCOK, BDFBDEOHGBC, BGHHBGOGMBG, OEOHBJGGFKH.NAHINAHLMEK, MJNFADKAIBN);
				}
			}
		}
		else if (HIPOOHAOPAA != null)
		{
			HIPOOHAOPAA.CDGJJAKMHGI();
			MIJJBCDJAMC(FGGOFDJBDKM, LDAJEIHECAE, out var FGBBNAOCOJJ);
			OEOHBJGGFKH oEOHBJGGFKH2 = FIKODBJHGOF(FGGOFDJBDKM);
			if (FGBBNAOCOJJ?.MMNLLHAPPOH != null && oEOHBJGGFKH2 != null)
			{
				HIPOOHAOPAA.EJGLOOPEIKB(FGBBNAOCOJJ.MMNLLHAPPOH.transform, FGBBNAOCOJJ.NMKNAJPAIIM, FGBBNAOCOJJ.GPMJNEKMNGG, oEOHBJGGFKH2.JMMOANKCCOK, OEOHBJGGFKH.NAHINAHLMEK, BDFBDEOHGBC, BGHHBGOGMBG);
			}
		}
	}

	private bool DDCBKGALFAI(uint FGGOFDJBDKM, PJOLOJOBHBJ FGBBNAOCOJJ, Vector3 MJKKFAGFKPA, int GPMJNEKMNGG)
	{
		if (FGBBNAOCOJJ.EMNLNGLKPEI)
		{
			return false;
		}
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(FGGOFDJBDKM);
		if (oEOHBJGGFKH == null)
		{
			return false;
		}
		HashSet<uint> hashSet = GMEPIMBOOLN(FGGOFDJBDKM)?.NEBOHADLHOC(FGBBNAOCOJJ.FGCKOBMEKBH) ?? new HashSet<uint> { FGBBNAOCOJJ.FGCKOBMEKBH };
		Dictionary<Vector2Int, float> dictionary = new Dictionary<Vector2Int, float>();
		if (FNGMDPLCANJ.TryGetValue(FGBBNAOCOJJ.FCPGFIFHLFO, out List<(Vector3, Vector3)> value))
		{
			MFKCPCEGAJC(oEOHBJGGFKH, MJKKFAGFKPA, GPMJNEKMNGG, value, dictionary, null);
		}
		if (IDDNDIGPBKA.TryGetValue(FGBBNAOCOJJ.FCPGFIFHLFO, out List<(Vector3, Vector3, Matrix4x4)> value2))
		{
			EKFMKAGLICB(oEOHBJGGFKH, MJKKFAGFKPA, GPMJNEKMNGG, value2, dictionary);
		}
		foreach (uint item in hashSet)
		{
			if (item != FGBBNAOCOJJ.FGCKOBMEKBH && MIJJBCDJAMC(FGGOFDJBDKM, item, out var FGBBNAOCOJJ2) && FGBBNAOCOJJ2 != null)
			{
				if (FNGMDPLCANJ.TryGetValue(FGBBNAOCOJJ2.FCPGFIFHLFO, out List<(Vector3, Vector3)> value3))
				{
					MFKCPCEGAJC(oEOHBJGGFKH, FGBBNAOCOJJ2.NMKNAJPAIIM, FGBBNAOCOJJ2.GPMJNEKMNGG, value3, dictionary, null);
				}
				if (IDDNDIGPBKA.TryGetValue(FGBBNAOCOJJ2.FCPGFIFHLFO, out List<(Vector3, Vector3, Matrix4x4)> value4))
				{
					EKFMKAGLICB(oEOHBJGGFKH, FGBBNAOCOJJ2.NMKNAJPAIIM, FGBBNAOCOJJ2.GPMJNEKMNGG, value4, dictionary);
				}
			}
		}
		if (dictionary.Count == 0)
		{
			return false;
		}
		Dictionary<uint, Dictionary<Vector2Int, float>> dictionary2 = new Dictionary<uint, Dictionary<Vector2Int, float>>();
		foreach (KeyValuePair<Vector2Int, float> item2 in dictionary)
		{
			IReadOnlyCollection<uint> readOnlyCollection = oEOHBJGGFKH.IGALNINIBBD(item2.Key);
			if (readOnlyCollection == null)
			{
				continue;
			}
			foreach (uint item3 in readOnlyCollection)
			{
				if (!hashSet.Contains(item3) && MIJJBCDJAMC(FGGOFDJBDKM, item3, out var FGBBNAOCOJJ3) && FGBBNAOCOJJ3 != null && FGBBNAOCOJJ3.EMBMPACLNEE)
				{
					if (!dictionary2.TryGetValue(item3, out var value5))
					{
						value5 = NGMLICPJDKO(oEOHBJGGFKH, FGGOFDJBDKM, FGBBNAOCOJJ3.FGCKOBMEKBH, FGBBNAOCOJJ3.FCPGFIFHLFO, FGBBNAOCOJJ3.NMKNAJPAIIM, FGBBNAOCOJJ3.GPMJNEKMNGG);
						dictionary2.Add(item3, value5);
					}
					if (value5.TryGetValue(item2.Key, out var value6) && !(FGBBNAOCOJJ3.NMKNAJPAIIM.y >= item2.Value) && value6 > item2.Value)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private static Vector3 ECBLJDFEKCN(Vector3 JFGLJJPHMKM, int GPMJNEKMNGG)
	{
		if (GPMJNEKMNGG % 180 != 0)
		{
			return new Vector3(JFGLJJPHMKM.y, JFGLJJPHMKM.x, JFGLJJPHMKM.z);
		}
		return JFGLJJPHMKM;
	}

	public static uint JINJBFLIJIB(uint FGGOFDJBDKM, uint FCPGFIFHLFO)
	{
		LKPKEOCIFAI.NNDLPOBBOPC.ForcePreLoadAll();
		List<GKAEIFINIKB> list = LKPKEOCIFAI.NNDLPOBBOPC.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			GKAEIFINIKB gKAEIFINIKB = list.get_Item(i);
			if (gKAEIFINIKB.DFIEAENAOEP == FGGOFDJBDKM && gKAEIFINIKB.ONFNKGIOIAH == FCPGFIFHLFO)
			{
				return gKAEIFINIKB.MNMFEKNDHKC;
			}
		}
		return 0u;
	}

	private static void OJKNPMHFBIL(GameObject GPILDGNGHBE)
	{
		if (GPILDGNGHBE == null)
		{
			return;
		}
		Transform transform = GPILDGNGHBE.transform.Find("[SceneEdgeColliders]");
		if (transform == null)
		{
			return;
		}
		for (int num = transform.childCount - 1; num >= 0; num--)
		{
			Transform child = transform.GetChild(num);
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(child.gameObject);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(child.gameObject);
			}
		}
	}

	private bool EGMFGGCACGL(AFFKAAPDEDD IHOACKPBDOB, out Vector3 PLBJLNMMDCI)
	{
		PLBJLNMMDCI = Vector3.zero;
		Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
		if (camera == null)
		{
			return false;
		}
		Ray ray = camera.ScreenPointToRay(Input.mousePosition);
		float num = Vector3.Dot(ray.direction, IHOACKPBDOB.KNKFIMGAHNG);
		if (Mathf.Abs(num) < 1E-05f)
		{
			return false;
		}
		float num2 = Vector3.Dot(IHOACKPBDOB.JMMOANKCCOK - ray.origin, IHOACKPBDOB.KNKFIMGAHNG) / num;
		if (num2 < 0f)
		{
			return false;
		}
		PLBJLNMMDCI = ray.origin + ray.direction * num2;
		return true;
	}

	private int LIAFOIADGNL(Vector3 NMKNAJPAIIM, bool GNPHKCDCKGO = false)
	{
		Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
		if (camera == null)
		{
			return 0;
		}
		Vector3 vector = camera.transform.position - NMKNAJPAIIM;
		vector.y = 0f;
		if (vector.sqrMagnitude < 0.0001f)
		{
			return 0;
		}
		float num = ((!GNPHKCDCKGO) ? Mathf.Atan2(0f - vector.z, vector.x) : Mathf.Atan2(vector.x, vector.z));
		return ODFPBAOGLBG(Mathf.RoundToInt(num * 57.29578f));
	}

	private bool JDPINJPBHLP(OEOHBJGGFKH JCMPGFFGENB, List<Vector2Int> CGNLLOMBNLC, Vector2Int AAGOOECPHIL, Func<Vector2Int, float?> KAOLBHPPGLB, out Vector2Int IJMGJLKFNMD, out int BNMOKNLOMOF)
	{
		BNMOKNLOMOF = 1;
		IJMGJLKFNMD = AAGOOECPHIL;
		int count = CGNLLOMBNLC.Count;
		if (count == 0)
		{
			return false;
		}
		int num = int.MaxValue;
		int num2 = int.MinValue;
		int num3 = int.MaxValue;
		int num4 = int.MinValue;
		for (int i = 0; i < count; i++)
		{
			Vector2Int vector2Int = CGNLLOMBNLC.get_Item(i);
			if (vector2Int.x < num)
			{
				num = vector2Int.x;
			}
			if (vector2Int.x > num2)
			{
				num2 = vector2Int.x;
			}
			if (vector2Int.y < num3)
			{
				num3 = vector2Int.y;
			}
			if (vector2Int.y > num4)
			{
				num4 = vector2Int.y;
			}
		}
		int num5 = 0;
		int num6 = 0;
		if (num < 0)
		{
			if (num2 >= JCMPGFFGENB.EJIPGJNPBFF.x)
			{
				return false;
			}
			num5 = -num;
		}
		else if (num2 >= JCMPGFFGENB.EJIPGJNPBFF.x)
		{
			num5 = JCMPGFFGENB.EJIPGJNPBFF.x - 1 - num2;
		}
		if (num3 < 0)
		{
			if (num4 >= JCMPGFFGENB.EJIPGJNPBFF.y)
			{
				return false;
			}
			num6 = -num3;
		}
		else if (num4 >= JCMPGFFGENB.EJIPGJNPBFF.y)
		{
			num6 = JCMPGFFGENB.EJIPGJNPBFF.y - 1 - num4;
		}
		BNMOKNLOMOF = Mathf.Max(1, Mathf.Max(Mathf.Abs(num5), Mathf.Abs(num6)));
		if (num5 == 0 && num6 == 0)
		{
			return false;
		}
		Vector2Int vector2Int2 = new Vector2Int(AAGOOECPHIL.x + num5, AAGOOECPHIL.y + num6);
		float? num7 = KAOLBHPPGLB(vector2Int2);
		for (int j = 0; j < count; j++)
		{
			Vector2Int hPFIIAAENEO = new Vector2Int(CGNLLOMBNLC.get_Item(j).x + num5, CGNLLOMBNLC.get_Item(j).y + num6);
			if (!(num7.HasValue ? JCMPGFFGENB.PGJAFPOIEAG(hPFIIAAENEO, num7.Value) : JCMPGFFGENB.PGJAFPOIEAG(hPFIIAAENEO)))
			{
				return false;
			}
		}
		IJMGJLKFNMD = vector2Int2;
		return true;
	}

	private void EOIGLOHCKIK()
	{
		uint fGGOFDJBDKM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
		if (LobbyHelper.LFOGANBBAFE(fGGOFDJBDKM))
		{
			GJHMNCBLMLO(fGGOFDJBDKM, PKFIGKGMJCJ: false);
		}
	}

	[CompilerGenerated]
	private List<Vector2Int> LEHHBLHHPOM(OEOHBJGGFKH JCMPGFFGENB, PJOLOJOBHBJ PDHMIFOADMN)
	{
		List<Vector2Int> list = new List<Vector2Int>();
		if (CLDDMALOPNE(PDHMIFOADMN.FCPGFIFHLFO))
		{
			list.AddRange(AGMJKAMCOGM(JCMPGFFGENB, PDHMIFOADMN.FCPGFIFHLFO, PDHMIFOADMN.NMKNAJPAIIM, PDHMIFOADMN.GPMJNEKMNGG));
		}
		if (PLPCOGANDBI(PDHMIFOADMN.FCPGFIFHLFO))
		{
			list.AddRange(APCOGAEKFFN(JCMPGFFGENB, PDHMIFOADMN.FCPGFIFHLFO, PDHMIFOADMN.NMKNAJPAIIM, PDHMIFOADMN.GPMJNEKMNGG));
		}
		return list;
	}

	private void LBCDPCDFMCC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (EBIEOOABMCM)
		{
			return;
		}
		foreach (uint item in new List<uint>(GMGJGICNBJH.Keys))
		{
			AMFNOFCPGAJ(item);
		}
	}

	public bool NHJNEJPGOPL(uint DIFPDBHBDAA)
	{
		int num = Singleton<OCOKBDONLOK>.Instance.AHFJGHKCOEB(DIFPDBHBDAA)?.MPHHMBBAMOB ?? 0;
		int num2 = BPDLGEILPPL(DIFPDBHBDAA);
		if (num - num2 <= 0)
		{
			return false;
		}
		return true;
	}

	public int LIIJNDHIBNN(uint DIFPDBHBDAA, uint OONNDCBCALE = 0u)
	{
		int num = Singleton<ELCLECKEIGP>.Instance.JAHLBJLHEGH(DIFPDBHBDAA, OONNDCBCALE, PIEELHAFJED) + Singleton<EFGLCGLPMEC>.Instance.FDKFJNGLNEI(DIFPDBHBDAA, OONNDCBCALE);
		(uint, uint) tuple = Singleton<EFGLCGLPMEC>.Instance.AKAJPMODIMI(DIFPDBHBDAA, OONNDCBCALE);
		foreach (PJOLOJOBHBJ item in KDJHGPCBHLB(PIEELHAFJED))
		{
			if (!item.EMBMPACLNEE || (item.NOBEINPNNLE == 0 && item.DMNBBFLEDNA == 0))
			{
				continue;
			}
			(uint, uint) tuple2 = Singleton<EFGLCGLPMEC>.Instance.AKAJPMODIMI(item.NOBEINPNNLE, item.DMNBBFLEDNA);
			(uint, uint) tuple3 = tuple;
			if (tuple2.Item1 == tuple3.Item1 && tuple2.Item2 == tuple3.Item2)
			{
				tuple3 = tuple;
				if (tuple3.Item1 != 0 || tuple3.Item2 != 0 || item.NOBEINPNNLE == DIFPDBHBDAA)
				{
					num++;
				}
			}
		}
		return num;
	}

	private int AHGKOAKOIKI(uint OONNDCBCALE)
	{
		return AHGKOAKOIKI(PIEELHAFJED, OONNDCBCALE);
	}

	private List<Vector2Int> OAKNOFCHPJN(OEOHBJGGFKH JCMPGFFGENB, uint FCPGFIFHLFO, Vector3 NMKNAJPAIIM, int GPMJNEKMNGG)
	{
		if (!EBFCADANPGK.TryGetValue(FCPGFIFHLFO, out List<(Vector3, Vector3)> value) || value.Count == 0)
		{
			return new List<Vector2Int>();
		}
		return FMAEOCPINLB(JCMPGFFGENB, value, NMKNAJPAIIM, GPMJNEKMNGG);
	}

	public void NHNNIHDMJJB()
	{
		if (EBIEOOABMCM && !MABNPLEAKPK && LDAJEIHECAE != 0)
		{
			if (KIAPCEPAPIJ)
			{
				GOGGOFFBCEM(PLIBKCEDOMA: false);
			}
			else
			{
				MGIOJLDDMJB(NIJCKHAIDPB: true);
			}
		}
	}

	private static bool PGMONPGBMAA(PJOLOJOBHBJ FGBBNAOCOJJ)
	{
		if (FGBBNAOCOJJ.IBABPPPKDJB != MLNEPHKNBIG.WallOrnament)
		{
			return false;
		}
		if (FGBBNAOCOJJ.DMNBBFLEDNA != 0)
		{
			return Singleton<EFGLCGLPMEC>.Instance.ECNAEJFBLOH(FGBBNAOCOJJ.DMNBBFLEDNA)?.DLNKGDOLBNG != null;
		}
		uint num = ((FGBBNAOCOJJ.NOBEINPNNLE != 0) ? FGBBNAOCOJJ.NOBEINPNNLE : FGBBNAOCOJJ.DIFPDBHBDAA);
		if (num == 0)
		{
			return false;
		}
		AIGPGMOFHLN dataById = LKPKEOCIFAI.DAMPFBEGHME.GetDataById(num);
		if (dataById != null)
		{
			return LKPKEOCIFAI.NBKCLOPILAE.GetDataById(dataById.AJKLCLDAEGD, ignoreEmpty: true) != null;
		}
		return false;
	}

	private static void NJACMCMNJEO(PJOLOJOBHBJ FGBBNAOCOJJ, bool GFDABLKFBKG)
	{
		if (FGBBNAOCOJJ.MMNLLHAPPOH != null && FGBBNAOCOJJ.ELJKDCCILJM != null)
		{
			BoxCollider[] eLJKDCCILJM = FGBBNAOCOJJ.ELJKDCCILJM;
			for (int i = 0; i < eLJKDCCILJM.Length; i++)
			{
				eLJKDCCILJM[i].enabled = !GFDABLKFBKG;
			}
		}
	}

	[CompilerGenerated]
	private List<Vector2Int> JPDFKNFLDJF(OEOHBJGGFKH JCMPGFFGENB, PJOLOJOBHBJ PDHMIFOADMN)
	{
		if (!HLBIHGJDJOE(PDHMIFOADMN.FCPGFIFHLFO))
		{
			return new List<Vector2Int>();
		}
		return OAKNOFCHPJN(JCMPGFFGENB, PDHMIFOADMN.FCPGFIFHLFO, PDHMIFOADMN.NMKNAJPAIIM, PDHMIFOADMN.GPMJNEKMNGG);
	}

	private static void JABIOJCCEBH(OEOHBJGGFKH JCMPGFFGENB, List<(Vector3, Vector3)> HCPEGCJLEOB, Vector3 NMKNAJPAIIM, int GPMJNEKMNGG, List<Vector2Int> OAKHPJHMNBI, float LIDANIJKCKD = 0.1f)
	{
		OAKHPJHMNBI.Clear();
		HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
		float nAHINAHLMEK = OEOHBJGGFKH.NAHINAHLMEK;
		float num = NMKNAJPAIIM.x - JCMPGFFGENB.JMMOANKCCOK.x;
		float num2 = NMKNAJPAIIM.z - JCMPGFFGENB.JMMOANKCCOK.z;
		foreach (var item3 in HCPEGCJLEOB)
		{
			Vector3 item = item3.Item1;
			Vector3 item2 = item3.Item2;
			Vector3 vector = LGIHGEDOHDE(item, GPMJNEKMNGG);
			Vector3 vector2 = IDOGJLFNNGO(item2, GPMJNEKMNGG);
			float num3 = num + vector.x;
			float num4 = num2 + vector.z;
			float num5 = vector2.x / 2f;
			float num6 = vector2.z / 2f;
			int num7 = Mathf.FloorToInt((num3 - num5) / nAHINAHLMEK + 0.0001f);
			int num8 = Mathf.CeilToInt((num3 + num5) / nAHINAHLMEK - 0.0001f) - 1;
			int num9 = Mathf.FloorToInt((num4 - num6) / nAHINAHLMEK + 0.0001f);
			int num10 = Mathf.CeilToInt((num4 + num6) / nAHINAHLMEK - 0.0001f) - 1;
			float aFBHENJHHNF = num3 - num5;
			float lMENAFJAEOG = num3 + num5;
			float jGMNGHMOMJM = num4 - num6;
			float hFPKHIMDAPH = num4 + num6;
			for (int i = num7; i <= num8; i++)
			{
				for (int j = num9; j <= num10; j++)
				{
					float num11 = (float)i * nAHINAHLMEK;
					float num12 = (float)j * nAHINAHLMEK;
					if (IJLPCIKAINA(num11, num12, num11 + nAHINAHLMEK, num12 + nAHINAHLMEK, aFBHENJHHNF, jGMNGHMOMJM, lMENAFJAEOG, hFPKHIMDAPH, nAHINAHLMEK, LIDANIJKCKD))
					{
						hashSet.Add(new Vector2Int(i, j));
					}
				}
			}
		}
		foreach (Vector2Int item4 in hashSet)
		{
			OAKHPJHMNBI.Add(item4);
		}
	}

	private void AGIGLACNJLN(uint FGGOFDJBDKM, PJOLOJOBHBJ FGBBNAOCOJJ)
	{
		if (FGBBNAOCOJJ == null || FGBBNAOCOJJ.MMNLLHAPPOH == null)
		{
			return;
		}
		if (NDNPEBEAHGG.TryGetValue(FGGOFDJBDKM, out var value))
		{
			value.Remove(FGBBNAOCOJJ.MMNLLHAPPOH);
		}
		if (FGBBNAOCOJJ.ALOAMFEFOGN != 0)
		{
			HandmadeInteractBinding component = FGBBNAOCOJJ.MMNLLHAPPOH.GetComponent<HandmadeInteractBinding>();
			if (component != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr != null)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(component);
			}
		}
	}

	private void JCOJELDNILL(uint FGGOFDJBDKM, AFFKAAPDEDD IHOACKPBDOB, List<Vector2Int> BDFBDEOHGBC, List<Vector2Int> BGHHBGOGMBG)
	{
		DHDNNHFGKOG = BDFBDEOHGBC;
		DOLBHGDLPKH = BGHHBGOGMBG;
		GIJICNMMOOJ = null;
		if (HIPOOHAOPAA == null)
		{
			return;
		}
		if (PBINGCFPCND)
		{
			HIPOOHAOPAA.AOIJFOGADFD();
			if (IHOACKPBDOB != null)
			{
				HIPOOHAOPAA.NGIONLCMCDL(IHOACKPBDOB.FKJELPKBGIJ, IHOACKPBDOB.JMMOANKCCOK, BDFBDEOHGBC, BGHHBGOGMBG, OEOHBJGGFKH.NAHINAHLMEK);
			}
			return;
		}
		HIPOOHAOPAA.CDGJJAKMHGI();
		MIJJBCDJAMC(FGGOFDJBDKM, LDAJEIHECAE, out var FGBBNAOCOJJ);
		if (IHOACKPBDOB != null && FGBBNAOCOJJ?.MMNLLHAPPOH != null)
		{
			HIPOOHAOPAA.KCJDNDFFFND(FGBBNAOCOJJ.MMNLLHAPPOH.transform, FGBBNAOCOJJ.NMKNAJPAIIM, IHOACKPBDOB.FKJELPKBGIJ, FGBBNAOCOJJ.GPMJNEKMNGG, IHOACKPBDOB.JMMOANKCCOK, OEOHBJGGFKH.NAHINAHLMEK, BDFBDEOHGBC, BGHHBGOGMBG);
		}
	}

	public void HDGAGCFDHJB(uint FCPGFIFHLFO = 0u, uint DIFPDBHBDAA = 0u, uint OONNDCBCALE = 0u, RaycastHit? OFPFJGLCIKI = null, bool KDIAEAAKCAP = false, bool MLGIENCJGCN = false)
	{
		if (EBIEOOABMCM || (FCPGFIFHLFO == 0 && DIFPDBHBDAA == 0 && OONNDCBCALE == 0) || !HADJDBPECPI(!KDIAEAAKCAP))
		{
			return;
		}
		if (FCPGFIFHLFO != 0)
		{
			if (!KGLOKCNOGGJ(FCPGFIFHLFO))
			{
				if (!KDIAEAAKCAP)
				{
					PDOCNHDPILG.LMNJKPJOPIG(810171);
				}
			}
			else if (!FMLACKCNCPM(FCPGFIFHLFO))
			{
				if (!KDIAEAAKCAP)
				{
					PDOCNHDPILG.LMNJKPJOPIG(810170);
				}
			}
			else
			{
				DPENNBCBHIJ(FCPGFIFHLFO, OFPFJGLCIKI, KDIAEAAKCAP);
			}
		}
		else
		{
			if (DIFPDBHBDAA == 0 && OONNDCBCALE == 0)
			{
				return;
			}
			if (MLGIENCJGCN)
			{
				if (!Singleton<EFGLCGLPMEC>.Instance.CINABNAOGDB(KDIAEAAKCAP))
				{
					return;
				}
				uint dIFPDBHBDAA;
				uint oONNDCBCALE;
				if (OONNDCBCALE != 0)
				{
					if (!IODKJCOJAAJ(OONNDCBCALE))
					{
						if (!KDIAEAAKCAP)
						{
							PDOCNHDPILG.LMNJKPJOPIG(810171);
						}
						return;
					}
					dIFPDBHBDAA = Singleton<EFGLCGLPMEC>.Instance.ECNAEJFBLOH(OONNDCBCALE).GCOIMLPPGIH;
					oONNDCBCALE = OONNDCBCALE;
				}
				else
				{
					if (!HNBCIAONNAF(DIFPDBHBDAA))
					{
						if (!KDIAEAAKCAP)
						{
							PDOCNHDPILG.LMNJKPJOPIG(810171);
						}
						return;
					}
					dIFPDBHBDAA = DIFPDBHBDAA;
					oONNDCBCALE = 0u;
				}
				FMNKLCKGFBC(dIFPDBHBDAA, oONNDCBCALE, OFPFJGLCIKI, KDIAEAAKCAP, MLGIENCJGCN: true);
				return;
			}
			uint dIFPDBHBDAA2;
			uint oONNDCBCALE2;
			if (OONNDCBCALE != 0)
			{
				if (!MLLCDGKFFJC(OONNDCBCALE))
				{
					if (!KDIAEAAKCAP)
					{
						PDOCNHDPILG.LMNJKPJOPIG(810171);
					}
					return;
				}
				dIFPDBHBDAA2 = Singleton<OCOKBDONLOK>.Instance.ICKJCAGKHFN(OONNDCBCALE).GCOIMLPPGIH;
				oONNDCBCALE2 = OONNDCBCALE;
			}
			else
			{
				if (!NHJNEJPGOPL(DIFPDBHBDAA))
				{
					if (!KDIAEAAKCAP)
					{
						PDOCNHDPILG.LMNJKPJOPIG(810171);
					}
					return;
				}
				dIFPDBHBDAA2 = DIFPDBHBDAA;
				oONNDCBCALE2 = 0u;
			}
			FMNKLCKGFBC(dIFPDBHBDAA2, oONNDCBCALE2, OFPFJGLCIKI, KDIAEAAKCAP);
		}
	}

	private void PFHOFEBNAKL(uint FGGOFDJBDKM, PJOLOJOBHBJ PDHMIFOADMN)
	{
		if (!EFKECIKECGC.TryGetValue(FGGOFDJBDKM, out var value))
		{
			value = new Dictionary<uint, PJOLOJOBHBJ>();
			EFKECIKECGC.set_Item(FGGOFDJBDKM, value);
		}
		value.set_Item(PDHMIFOADMN.FGCKOBMEKBH, PDHMIFOADMN);
	}

	private static List<Vector2Int> AENDIPLKFOO(AFFKAAPDEDD IHOACKPBDOB, List<(Vector3, Vector3)> HCPEGCJLEOB, Vector3 MJKKFAGFKPA, int GPMJNEKMNGG, float LIDANIJKCKD = 0.1f)
	{
		List<Vector2Int> list = new List<Vector2Int>();
		HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
		float nAHINAHLMEK = OEOHBJGGFKH.NAHINAHLMEK;
		Vector3 vector = Quaternion.Inverse(IHOACKPBDOB.FKJELPKBGIJ) * (MJKKFAGFKPA - IHOACKPBDOB.JMMOANKCCOK);
		float x = vector.x;
		float y = vector.y;
		foreach (var item3 in HCPEGCJLEOB)
		{
			Vector3 item = item3.Item1;
			Vector3 item2 = item3.Item2;
			Vector3 vector2 = DIPPDBBHCKM(item, GPMJNEKMNGG);
			Vector3 vector3 = ECBLJDFEKCN(item2, GPMJNEKMNGG);
			float num = x + vector2.x;
			float num2 = y + vector2.y;
			float num3 = vector3.x * 0.5f;
			float num4 = vector3.y * 0.5f;
			int num5 = Mathf.FloorToInt((num - num3) / nAHINAHLMEK + 0.0001f);
			int num6 = Mathf.CeilToInt((num + num3) / nAHINAHLMEK - 0.0001f) - 1;
			int num7 = Mathf.FloorToInt((num2 - num4) / nAHINAHLMEK + 0.0001f);
			int num8 = Mathf.CeilToInt((num2 + num4) / nAHINAHLMEK - 0.0001f) - 1;
			float aFBHENJHHNF = num - num3;
			float lMENAFJAEOG = num + num3;
			float jGMNGHMOMJM = num2 - num4;
			float hFPKHIMDAPH = num2 + num4;
			for (int i = num5; i <= num6; i++)
			{
				for (int j = num7; j <= num8; j++)
				{
					float num9 = (float)i * nAHINAHLMEK;
					float num10 = (float)j * nAHINAHLMEK;
					if (IJLPCIKAINA(num9, num10, num9 + nAHINAHLMEK, num10 + nAHINAHLMEK, aFBHENJHHNF, jGMNGHMOMJM, lMENAFJAEOG, hFPKHIMDAPH, nAHINAHLMEK, LIDANIJKCKD))
					{
						hashSet.Add(new Vector2Int(i, j));
					}
				}
			}
		}
		foreach (Vector2Int item4 in hashSet)
		{
			list.Add(item4);
		}
		return list;
	}

	private void EFHMDPMMDJG(uint FGGOFDJBDKM, List<Vector2Int> CGNLLOMBNLC, PJOLOJOBHBJ FGBBNAOCOJJ, Vector3 MJKKFAGFKPA, Dictionary<Vector2Int, HashSet<uint>> AEHJFIKHCDK)
	{
		if (AEHJFIKHCDK == null || CGNLLOMBNLC == null || CGNLLOMBNLC.Count == 0)
		{
			return;
		}
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(FGGOFDJBDKM);
		if (oEOHBJGGFKH == null)
		{
			return;
		}
		HashSet<uint> hashSet = GMEPIMBOOLN(FGGOFDJBDKM)?.NEBOHADLHOC(FGBBNAOCOJJ.FGCKOBMEKBH) ?? new HashSet<uint> { FGBBNAOCOJJ.FGCKOBMEKBH };
		foreach (Vector2Int item in CGNLLOMBNLC)
		{
			IReadOnlyCollection<uint> readOnlyCollection = oEOHBJGGFKH.IGALNINIBBD(item);
			if (readOnlyCollection == null || readOnlyCollection.Count == 0)
			{
				continue;
			}
			foreach (uint item2 in readOnlyCollection)
			{
				if (!hashSet.Contains(item2) && (!AEHJFIKHCDK.TryGetValue(item, out var value) || !value.Contains(item2)) && MIJJBCDJAMC(FGGOFDJBDKM, item2, out var FGBBNAOCOJJ2) && FGBBNAOCOJJ2 != null && FGBBNAOCOJJ2.EMBMPACLNEE && Mathf.Abs(FGBBNAOCOJJ2.NMKNAJPAIIM.y - MJKKFAGFKPA.y) > 0.1f)
				{
					if (!AEHJFIKHCDK.TryGetValue(item, out var value2))
					{
						value2 = new HashSet<uint>();
						AEHJFIKHCDK.set_Item(item, value2);
					}
					value2.Add(item2);
				}
			}
		}
	}

	private KLLDMIMADFA GMEPIMBOOLN(uint FGGOFDJBDKM)
	{
		DKJOPGJNBBI.TryGetValue(FGGOFDJBDKM, out var value);
		return value;
	}

	public PJOLOJOBHBJ ABMLFDKNFGL(uint MFDNJLLCCLG = 0u)
	{
		Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
		if (camera == null)
		{
			return null;
		}
		uint num = PIEELHAFJED;
		if (!EFKECIKECGC.TryGetValue(num, out var value) || value.Count == 0)
		{
			return null;
		}
		int num2 = Physics.RaycastNonAlloc(camera.ScreenPointToRay(Input.mousePosition), AGGODAOOLPL, 100f, (1 << NACKOCGAGBE.KPDAGMPMJAM) | (1 << NACKOCGAGBE.GPBPDJEFFOC));
		PJOLOJOBHBJ result = null;
		float num3 = float.MaxValue;
		for (int i = 0; i < num2; i++)
		{
			RaycastHit raycastHit = AGGODAOOLPL[i];
			if (raycastHit.collider == null || raycastHit.collider.isTrigger)
			{
				continue;
			}
			uint num4 = OEMPGGDNJGP(num, raycastHit.collider.gameObject);
			if (num4 == 0)
			{
				continue;
			}
			value.TryGetValue(num4, out var value2);
			if (value2 == null || !value2.EMBMPACLNEE)
			{
				continue;
			}
			if (MFDNJLLCCLG != 0)
			{
				if (MFDNJLLCCLG == num4)
				{
					return value2;
				}
			}
			else if (raycastHit.distance < num3)
			{
				num3 = raycastHit.distance;
				result = value2;
			}
		}
		return result;
	}

	private float BBDPNHIAHAG(uint FGGOFDJBDKM, OEOHBJGGFKH JCMPGFFGENB, PJOLOJOBHBJ PDHMIFOADMN, List<Vector2Int> CGNLLOMBNLC)
	{
		if (PDHMIFOADMN.MDCJADGDMAD != 0)
		{
			return PDHMIFOADMN.NMKNAJPAIIM.y;
		}
		if (INEKLLCAHMF.TryGetValue(FGGOFDJBDKM, out var value) && value.TryGetValue(CGNLLOMBNLC.get_Item(0), out var value2))
		{
			return value2;
		}
		return JCMPGFFGENB.JMMOANKCCOK.y;
	}

	private static float BNBFBIPCCGD(AIPOBJFNOMO ADFCPIHMONO, Vector3 AINAKKLMPEA)
	{
		return ADFCPIHMONO.GFJLMPOGPAJ.x * Mathf.Abs(Vector3.Dot(ADFCPIHMONO.HGBPFHBHDFG, AINAKKLMPEA)) + ADFCPIHMONO.GFJLMPOGPAJ.y * Mathf.Abs(Vector3.Dot(ADFCPIHMONO.EKIMNHAKOGA, AINAKKLMPEA)) + ADFCPIHMONO.GFJLMPOGPAJ.z * Mathf.Abs(Vector3.Dot(ADFCPIHMONO.LPJDOBEEDAF, AINAKKLMPEA));
	}

	private void LLEIPNICEPE(uint FGGOFDJBDKM, uint FGCKOBMEKBH, HashSet<uint> IOOHGDONIAA = null)
	{
		MIJJBCDJAMC(FGGOFDJBDKM, FGCKOBMEKBH, out var FGBBNAOCOJJ);
		if (FGBBNAOCOJJ != null)
		{
			FGBBNAOCOJJ.EMBMPACLNEE = true;
			NJACMCMNJEO(FGBBNAOCOJJ, GFDABLKFBKG: false);
			KLLDMIMADFA kLLDMIMADFA = GMEPIMBOOLN(FGGOFDJBDKM);
			if (kLLDMIMADFA != null)
			{
				foreach (uint item in kLLDMIMADFA.NEBOHADLHOC(FGCKOBMEKBH))
				{
					if (item != FGCKOBMEKBH)
					{
						MIJJBCDJAMC(FGGOFDJBDKM, item, out var FGBBNAOCOJJ2);
						if (FGBBNAOCOJJ2 != null && FGBBNAOCOJJ2.MMNLLHAPPOH != null)
						{
							NJACMCMNJEO(FGBBNAOCOJJ2, GFDABLKFBKG: false);
						}
					}
				}
			}
			NLJEKPCFGBG = null;
		}
		KIIPALGAGBO(FGGOFDJBDKM);
		MHKKAAOAJGF(FGGOFDJBDKM, FGCKOBMEKBH, IOOHGDONIAA);
	}

	private void GBJJMOJLKNP(uint FGGOFDJBDKM)
	{
		if (GMGJGICNBJH.TryGetValue(FGGOFDJBDKM, out var value))
		{
			foreach (PJOLOJOBHBJ item in value)
			{
				if (!(item.MMNLLHAPPOH == null))
				{
					AGIGLACNJLN(FGGOFDJBDKM, item);
					if (item.ELMFNGIGAFA != null)
					{
						item.ELMFNGIGAFA.MHEEICBDOEE();
					}
					GOMJMDDNNKN(item);
					item.MMNLLHAPPOH.KJKHOEOBEPE(JLDANEKNAAH: false);
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.MMNLLHAPPOH);
					item.MMNLLHAPPOH = null;
				}
			}
			value.Clear();
			ACEGAGILICD(FGGOFDJBDKM);
		}
		FIKODBJHGOF(FGGOFDJBDKM)?.NIJCKENBIHJ();
		GMEPIMBOOLN(FGGOFDJBDKM)?.NIJCKENBIHJ();
		IReadOnlyDictionary<uint, AFFKAAPDEDD> readOnlyDictionary = JFHLFOGIKPD(FGGOFDJBDKM);
		if (readOnlyDictionary == null)
		{
			return;
		}
		foreach (AFFKAAPDEDD value2 in readOnlyDictionary.Values)
		{
			value2.NIJCKENBIHJ();
		}
	}

	public int CCDLKBCPGPE(uint FGGOFDJBDKM, uint LCFFDOIJLOM)
	{
		int num = 0;
		foreach (PJOLOJOBHBJ item in KDJHGPCBHLB(FGGOFDJBDKM))
		{
			if (item.EMBMPACLNEE && item.LCFFDOIJLOM == LCFFDOIJLOM)
			{
				num++;
			}
		}
		return num;
	}

	private HashSet<uint> BDALAOACKJN(uint FGGOFDJBDKM, HashSet<Vector2Int> IOHNFOMBAMC, uint FGCIJJMNNPJ)
	{
		return EFIHMLDBAHA(FGGOFDJBDKM, IOHNFOMBAMC, FGCIJJMNNPJ, (OEOHBJGGFKH JCMPGFFGENB, PJOLOJOBHBJ PDHMIFOADMN) => (!HLBIHGJDJOE(PDHMIFOADMN.FCPGFIFHLFO)) ? new List<Vector2Int>() : OAKNOFCHPJN(JCMPGFFGENB, PDHMIFOADMN.FCPGFIFHLFO, PDHMIFOADMN.NMKNAJPAIIM, PDHMIFOADMN.GPMJNEKMNGG));
	}

	private void NAIKMPDLJKF(uint FGGOFDJBDKM)
	{
		List<PJOLOJOBHBJ> list = KDJHGPCBHLB(FGGOFDJBDKM);
		foreach (PJOLOJOBHBJ item in list)
		{
			if (!item.EMBMPACLNEE || item.MMNLLHAPPOH == null || !OHKHLPLOAMP(item.FCPGFIFHLFO))
			{
				continue;
			}
			List<PJOLOJOBHBJ> list2 = new List<PJOLOJOBHBJ>();
			foreach (PJOLOJOBHBJ item2 in list)
			{
				if (item2.FGCKOBMEKBH != item.FGCKOBMEKBH && item2.EMBMPACLNEE)
				{
					list2.Add(item2);
				}
			}
			List<(FLCNCCAKGDM, int)> hLCHFNAGENN = LELKAMCGNKB(item, list2);
			ONPECEMFMIC(item, hLCHFNAGENN);
		}
		DBOBBBLDNEB(FGGOFDJBDKM);
	}

	private Dictionary<Vector2Int, HashSet<uint>> JAIBPIJPEGL(uint FGGOFDJBDKM, uint FCPGFIFHLFO, Vector3 NMKNAJPAIIM, int GPMJNEKMNGG, uint FGCIJJMNNPJ)
	{
		Dictionary<Vector2Int, HashSet<uint>> dictionary = new Dictionary<Vector2Int, HashSet<uint>>();
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(FGGOFDJBDKM);
		if (oEOHBJGGFKH == null)
		{
			return dictionary;
		}
		HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
		if (CLDDMALOPNE(FCPGFIFHLFO))
		{
			foreach (Vector2Int item in AGMJKAMCOGM(oEOHBJGGFKH, FCPGFIFHLFO, NMKNAJPAIIM, GPMJNEKMNGG))
			{
				hashSet.Add(item);
			}
		}
		if (PLPCOGANDBI(FCPGFIFHLFO))
		{
			foreach (Vector2Int item2 in APCOGAEKFFN(oEOHBJGGFKH, FCPGFIFHLFO, NMKNAJPAIIM, GPMJNEKMNGG))
			{
				hashSet.Add(item2);
			}
		}
		if (hashSet.Count == 0)
		{
			return dictionary;
		}
		foreach (PJOLOJOBHBJ item3 in KDJHGPCBHLB(FGGOFDJBDKM))
		{
			if (item3.FGCKOBMEKBH == FGCIJJMNNPJ || !item3.EMBMPACLNEE)
			{
				continue;
			}
			foreach (Vector2Int item4 in GAFPJBHMIDK(oEOHBJGGFKH, item3.FCPGFIFHLFO, item3.NMKNAJPAIIM, item3.GPMJNEKMNGG))
			{
				if (hashSet.Contains(item4))
				{
					if (!dictionary.TryGetValue(item4, out var value))
					{
						value = new HashSet<uint>();
						dictionary.set_Item(item4, value);
					}
					value.Add(item3.FGCKOBMEKBH);
				}
			}
		}
		return dictionary;
	}

	public void CEDPMEGJPOA()
	{
		if (GIHAIHINJEE && !MABNPLEAKPK)
		{
			uint num = PIEELHAFJED;
			GIHAIHINJEE = false;
			NONFDNLGBFC = 0u;
			GBJJMOJLKNP(num);
			GJHMNCBLMLO(num, PKFIGKGMJCJ: false);
			LoggerHelper.Info($"[CustomEdit] 取消主题模板预览，房间 {num} 已还原");
		}
	}

	private Func<uint, bool> OKCHFIEPGON(uint FGGOFDJBDKM, PJOLOJOBHBJ FGBBNAOCOJJ)
	{
		HOOLJBOGENE hOOLJBOGENE = new HOOLJBOGENE();
		hOOLJBOGENE._003C_003E4__this = this;
		hOOLJBOGENE.roomId = FGGOFDJBDKM;
		hOOLJBOGENE.placement = FGBBNAOCOJJ;
		return (uint occupantId) => hOOLJBOGENE._003C_003E4__this.MIJJBCDJAMC(hOOLJBOGENE.roomId, occupantId, out var FGBBNAOCOJJ2) && hOOLJBOGENE._003C_003E4__this.BLFOEJILJML.AHIKBHGHAMB(FGBBNAOCOJJ2, hOOLJBOGENE.placement);
	}

	private bool NHNNIHDMJJB(uint FGGOFDJBDKM, uint FGCKOBMEKBH)
	{
		MIJJBCDJAMC(FGGOFDJBDKM, FGCKOBMEKBH, out var FGBBNAOCOJJ);
		if (FGBBNAOCOJJ == null)
		{
			return false;
		}
		KLLDMIMADFA kLLDMIMADFA = GMEPIMBOOLN(FGGOFDJBDKM);
		if (kLLDMIMADFA != null)
		{
			HashSet<uint> hashSet = kLLDMIMADFA.NEBOHADLHOC(FGCKOBMEKBH);
			List<uint> list = new List<uint>();
			foreach (uint item in hashSet)
			{
				if (item != FGCKOBMEKBH)
				{
					list.Add(item);
				}
			}
			foreach (uint item2 in list)
			{
				MIJJBCDJAMC(FGGOFDJBDKM, item2, out var FGBBNAOCOJJ2);
				if (FGBBNAOCOJJ2 != null)
				{
					PEBFDBNPLCN(FGGOFDJBDKM, item2);
				}
			}
		}
		PEBFDBNPLCN(FGGOFDJBDKM, FGCKOBMEKBH);
		KIIPALGAGBO(FGGOFDJBDKM);
		KAMHFNPIAGN();
		return true;
	}

	private uint OEMPGGDNJGP(uint FGGOFDJBDKM, GameObject PJIBLJBPEAO)
	{
		if (PJIBLJBPEAO == null)
		{
			return 0u;
		}
		if (!NDNPEBEAHGG.TryGetValue(FGGOFDJBDKM, out var value))
		{
			return 0u;
		}
		Transform transform = PJIBLJBPEAO.transform;
		while (transform != null)
		{
			if (value.TryGetValue(transform.gameObject, out var value2))
			{
				return value2;
			}
			transform = transform.parent;
		}
		return 0u;
	}

	private int BPDLGEILPPL(uint FGGOFDJBDKM, uint DIFPDBHBDAA)
	{
		int num = 0;
		foreach (PJOLOJOBHBJ item in KDJHGPCBHLB(FGGOFDJBDKM))
		{
			if (item.EMBMPACLNEE && item.DIFPDBHBDAA == DIFPDBHBDAA)
			{
				num++;
			}
		}
		return num;
	}

	private bool FOAIAPPNHPD(uint FGGOFDJBDKM, PJOLOJOBHBJ FGBBNAOCOJJ, List<Vector2Int> CGNLLOMBNLC, uint LOBBNIKCDDF, Vector3 NMKNAJPAIIM, int GPMJNEKMNGG)
	{
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(FGGOFDJBDKM);
		if (oEOHBJGGFKH == null)
		{
			return false;
		}
		KLLDMIMADFA kLLDMIMADFA = GMEPIMBOOLN(FGGOFDJBDKM);
		HashSet<uint> hashSet = ((kLLDMIMADFA != null) ? kLLDMIMADFA.NEBOHADLHOC(FGBBNAOCOJJ.FGCKOBMEKBH) : new HashSet<uint> { FGBBNAOCOJJ.FGCKOBMEKBH });
		uint num = LOBBNIKCDDF;
		while (num != 0 && !hashSet.Contains(num))
		{
			hashSet.Add(num);
			if (!MIJJBCDJAMC(FGGOFDJBDKM, num, out var FGBBNAOCOJJ2) || FGBBNAOCOJJ2 == null)
			{
				break;
			}
			num = FGBBNAOCOJJ2.MDCJADGDMAD;
		}
		HashSet<Vector2Int> hashSet2 = null;
		if (LLNIIKDCPPD.ContainsKey(FGBBNAOCOJJ.FCPGFIFHLFO))
		{
			hashSet2 = KNILDBGBLFI(oEOHBJGGFKH, FGBBNAOCOJJ.FCPGFIFHLFO, NMKNAJPAIIM, GPMJNEKMNGG);
		}
		foreach (Vector2Int item in CGNLLOMBNLC)
		{
			bool flag = hashSet2?.Contains(item) ?? false;
			IReadOnlyCollection<uint> readOnlyCollection = oEOHBJGGFKH.IGALNINIBBD(item);
			if (readOnlyCollection == null)
			{
				continue;
			}
			foreach (uint item2 in readOnlyCollection)
			{
				if (!hashSet.Contains(item2) && MIJJBCDJAMC(FGGOFDJBDKM, item2, out var FGBBNAOCOJJ3) && FGBBNAOCOJJ3 != null && FGBBNAOCOJJ3.EMBMPACLNEE && (!oEOHBJGGFKH.NOEEMIOGMAI(item, item2) || !BLFOEJILJML.AHIKBHGHAMB(FGBBNAOCOJJ3, FGBBNAOCOJJ)) && (!flag || !BLFOEJILJML.AHIKBHGHAMB(FGBBNAOCOJJ, FGBBNAOCOJJ3)) && LPHHNIBDMEN.Contains(FGBBNAOCOJJ3.LCFFDOIJLOM))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static void HJGOEJJDJBH(List<(Vector3, Vector3)> HCPEGCJLEOB, Vector3 MJKKFAGFKPA, Quaternion IIPIOOOFEIJ, List<AIPOBJFNOMO> KECPAHCJPGA)
	{
		KECPAHCJPGA.Clear();
		if (HCPEGCJLEOB == null || HCPEGCJLEOB.Count == 0)
		{
			return;
		}
		Vector3 hGBPFHBHDFG = IIPIOOOFEIJ * Vector3.right;
		Vector3 eKIMNHAKOGA = IIPIOOOFEIJ * Vector3.up;
		Vector3 lPJDOBEEDAF = IIPIOOOFEIJ * Vector3.forward;
		foreach (var (vector, vector2) in HCPEGCJLEOB)
		{
			KECPAHCJPGA.Add(new AIPOBJFNOMO
			{
				OEKBDIEELED = MJKKFAGFKPA + IIPIOOOFEIJ * vector,
				HGBPFHBHDFG = hGBPFHBHDFG,
				EKIMNHAKOGA = eKIMNHAKOGA,
				LPJDOBEEDAF = lPJDOBEEDAF,
				GFJLMPOGPAJ = vector2 * 0.5f
			});
		}
	}

	private void KGMHJINBNED()
	{
		foreach (KeyValuePair<uint, OEOHBJGGFKH> item in ADFBFBNKJEA)
		{
			item.Value.NIJCKENBIHJ();
		}
		ADFBFBNKJEA.Clear();
		HEEOHINBOOF.Clear();
		DKJOPGJNBBI.Clear();
		MHLHGALFKMI.Clear();
		GMGJGICNBJH.Clear();
		EFKECIKECGC.Clear();
		NDNPEBEAHGG.Clear();
		IHLJLCDMAGC.Clear();
		NBAMIEPAAKB.Clear();
		HEAFJPBAECB.Clear();
		FMHLFPAJPFP.Clear();
		LLNIIKDCPPD.Clear();
		COFICGINBML.Clear();
		FNGMDPLCANJ.Clear();
		EBFCADANPGK.Clear();
		IDDNDIGPBKA.Clear();
		FLBDGGEEHMF.Clear();
		GFPLDDHIGPH.Clear();
		NJJKDANACJE = 0u;
		DDJHAHIEMIB = 0u;
		if (HIPOOHAOPAA != null)
		{
			HIPOOHAOPAA.BGEOHDGJPOC();
			HIPOOHAOPAA = null;
		}
		NLJEKPCFGBG = null;
		PIEELHAFJED = 0u;
		EBIEOOABMCM = false;
		MABNPLEAKPK = false;
		GIHAIHINJEE = false;
		NONFDNLGBFC = 0u;
		OMKDCEKDPNK = false;
		FICCEDJAOOO++;
		Singleton<ELCLECKEIGP>.Instance.CEHNFOBPDHN();
	}

	private static void GOMJMDDNNKN(PJOLOJOBHBJ FGBBNAOCOJJ)
	{
		if (FGBBNAOCOJJ.IKCIEIGEMJB == null || FGBBNAOCOJJ.IKCIEIGEMJB.Count == 0)
		{
			return;
		}
		foreach (GameObject item in FGBBNAOCOJJ.IKCIEIGEMJB)
		{
			if (item != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
			}
		}
		FGBBNAOCOJJ.IKCIEIGEMJB.Clear();
	}

	private void AMFNOFCPGAJ(uint FGGOFDJBDKM)
	{
		if (!GMGJGICNBJH.TryGetValue(FGGOFDJBDKM, out var value))
		{
			return;
		}
		bool flag = false;
		foreach (PJOLOJOBHBJ item in value)
		{
			if (!(item.MMNLLHAPPOH == null) && PGMONPGBMAA(item))
			{
				IHLJLCDMAGC.Remove(item.FCPGFIFHLFO);
				NBAMIEPAAKB.Remove(item.FCPGFIFHLFO);
				FMHLFPAJPFP.Remove(item.FCPGFIFHLFO);
				LLNIIKDCPPD.Remove(item.FCPGFIFHLFO);
				COFICGINBML.Remove(item.FCPGFIFHLFO);
				FNGMDPLCANJ.Remove(item.FCPGFIFHLFO);
				EBFCADANPGK.Remove(item.FCPGFIFHLFO);
				IDDNDIGPBKA.Remove(item.FCPGFIFHLFO);
				AGIGLACNJLN(FGGOFDJBDKM, item);
				if (item.ELMFNGIGAFA != null)
				{
					item.ELMFNGIGAFA.MHEEICBDOEE();
				}
				GOMJMDDNNKN(item);
				item.MMNLLHAPPOH.KJKHOEOBEPE(JLDANEKNAAH: false);
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.MMNLLHAPPOH);
				item.MMNLLHAPPOH = null;
				IJNDAOGJKKD(item, NGDDOAACBCM: false);
				flag = true;
			}
		}
		if (flag)
		{
			NAIKMPDLJKF(FGGOFDJBDKM);
		}
	}

	private bool DJCOJFEEDGA(uint FGCKOBMEKBH)
	{
		if (LDAJEIHECAE == 0)
		{
			return false;
		}
		if (FGCKOBMEKBH == LDAJEIHECAE)
		{
			return true;
		}
		return GMEPIMBOOLN(PIEELHAFJED)?.NEBOHADLHOC(LDAJEIHECAE).Contains(FGCKOBMEKBH) ?? false;
	}

	private static bool ECIMLGGIMED(AFFKAAPDEDD IHOACKPBDOB, List<Vector2Int> CGNLLOMBNLC)
	{
		if (CGNLLOMBNLC == null)
		{
			return false;
		}
		foreach (Vector2Int item in CGNLLOMBNLC)
		{
			if (IHOACKPBDOB.GPINJKGCFKN(item))
			{
				return true;
			}
		}
		return false;
	}

	private void BIACKKABCNB(uint FCPGFIFHLFO, Vector3 MJKKFAGFKPA, int GPMJNEKMNGG, out float PFFIOILDCDB, out float LCHDAMLLOII)
	{
		ENDGNNNKGDF(FNGMDPLCANJ, FCPGFIFHLFO, MJKKFAGFKPA, GPMJNEKMNGG, out PFFIOILDCDB, out LCHDAMLLOII);
	}

	public override void CLOLOIGJNFF()
	{
		base.CLOLOIGJNFF();
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, ANINNJHFKPP);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnLobbyChangeRoleSex, LBCDPCDFMCC);
		BLFOEJILJML = new MDMFKPKEGDA();
	}

	private bool OGBHCJNIPIB(uint FCPGFIFHLFO)
	{
		if (COFICGINBML.TryGetValue(FCPGFIFHLFO, out List<(Vector3, Vector3)> value))
		{
			return value.Count > 0;
		}
		return false;
	}

	private HashSet<uint> DAKJGEHHELC(uint FGGOFDJBDKM, HashSet<uint> DBIAKCDAOLL)
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		if (DBIAKCDAOLL == null || DBIAKCDAOLL.Count == 0)
		{
			return hashSet;
		}
		List<PJOLOJOBHBJ> list = KDJHGPCBHLB(FGGOFDJBDKM);
		foreach (uint item in DBIAKCDAOLL)
		{
			if (!MIJJBCDJAMC(FGGOFDJBDKM, item, out var FGBBNAOCOJJ) || !OHKHLPLOAMP(FGBBNAOCOJJ.FCPGFIFHLFO))
			{
				continue;
			}
			foreach (PJOLOJOBHBJ item2 in list)
			{
				if (!DBIAKCDAOLL.Contains(item2.FGCKOBMEKBH) && item2.EMBMPACLNEE && IBNDAEDDMID(FGBBNAOCOJJ, item2))
				{
					hashSet.Add(item2.FGCKOBMEKBH);
				}
			}
		}
		return hashSet;
	}

	private static Vector3 IDOGJLFNNGO(Vector3 JFGLJJPHMKM, int GPMJNEKMNGG)
	{
		if (GPMJNEKMNGG % 180 != 0)
		{
			return new Vector3(JFGLJJPHMKM.z, JFGLJJPHMKM.y, JFGLJJPHMKM.x);
		}
		return JFGLJJPHMKM;
	}

	private void JHEDIPCCBCN(uint FGGOFDJBDKM, PJOLOJOBHBJ FGBBNAOCOJJ)
	{
		if (FGBBNAOCOJJ != null && !(FGBBNAOCOJJ.MMNLLHAPPOH == null))
		{
			if (!NDNPEBEAHGG.TryGetValue(FGGOFDJBDKM, out var value))
			{
				value = new Dictionary<GameObject, uint>();
				NDNPEBEAHGG.set_Item(FGGOFDJBDKM, value);
			}
			value.set_Item(FGBBNAOCOJJ.MMNLLHAPPOH, FGBBNAOCOJJ.FGCKOBMEKBH);
		}
	}

	public void CJFJCEABFJG(uint FGGOFDJBDKM)
	{
		if (NJJKDANACJE == FGGOFDJBDKM)
		{
			NJJKDANACJE = 0u;
			DDJHAHIEMIB = 0u;
		}
		if (GMGJGICNBJH.TryGetValue(FGGOFDJBDKM, out var value))
		{
			foreach (PJOLOJOBHBJ item in value)
			{
				if (item.MMNLLHAPPOH != null)
				{
					AGIGLACNJLN(FGGOFDJBDKM, item);
					if (item.ELMFNGIGAFA != null)
					{
						item.ELMFNGIGAFA.MHEEICBDOEE();
					}
					GOMJMDDNNKN(item);
					item.MMNLLHAPPOH.KJKHOEOBEPE(JLDANEKNAAH: false);
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.MMNLLHAPPOH);
					item.MMNLLHAPPOH = null;
				}
			}
			value.Clear();
			ACEGAGILICD(FGGOFDJBDKM);
		}
		if (ADFBFBNKJEA.TryGetValue(FGGOFDJBDKM, out var value2))
		{
			value2.NIJCKENBIHJ();
			ADFBFBNKJEA.Remove(FGGOFDJBDKM);
		}
		if (HEEOHINBOOF.TryGetValue(FGGOFDJBDKM, out var value3))
		{
			foreach (AFFKAAPDEDD value4 in value3.Values)
			{
				value4.NIJCKENBIHJ();
			}
			HEEOHINBOOF.Remove(FGGOFDJBDKM);
		}
		DKJOPGJNBBI.Remove(FGGOFDJBDKM);
		MHLHGALFKMI.Remove(FGGOFDJBDKM);
		GMGJGICNBJH.Remove(FGGOFDJBDKM);
		INEKLLCAHMF.Remove(FGGOFDJBDKM);
		FLBDGGEEHMF.Remove(FGGOFDJBDKM);
		GFPLDDHIGPH.Remove(FGGOFDJBDKM);
		EIMKGNEANAF.Remove(FGGOFDJBDKM);
		KEABEDELFDO.Remove(FGGOFDJBDKM);
		MJEDNDMFLEN.Remove(FGGOFDJBDKM);
		NDNPEBEAHGG.Remove(FGGOFDJBDKM);
		HEAFJPBAECB.Remove(FGGOFDJBDKM);
		if (HIPOOHAOPAA != null)
		{
			HIPOOHAOPAA.MAILNAJLFAO();
			HIPOOHAOPAA.BNMIMODLHDJ();
		}
		if (PIEELHAFJED == FGGOFDJBDKM)
		{
			PIEELHAFJED = 0u;
			NLJEKPCFGBG = null;
		}
	}

	private List<Vector2Int> APCOGAEKFFN(OEOHBJGGFKH JCMPGFFGENB, uint FCPGFIFHLFO, Vector3 NMKNAJPAIIM, int GPMJNEKMNGG)
	{
		if (!IDDNDIGPBKA.TryGetValue(FCPGFIFHLFO, out List<(Vector3, Vector3, Matrix4x4)> value) || value.Count == 0)
		{
			return new List<Vector2Int>();
		}
		List<Vector2Int> list = new List<Vector2Int>();
		HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
		List<Vector2Int> list2 = new List<Vector2Int>();
		foreach (var (kHILNMLJJBN, kNDIDKCCPCJ, jMPNJBLDDMC) in value)
		{
			if (!IKDILBEDJLM(NMKNAJPAIIM, GPMJNEKMNGG, kHILNMLJJBN, kNDIDKCCPCJ, jMPNJBLDDMC, KKBGODCHDNP: true, out var _, out var _, out var IDFFHLDMBCL, out var DHJCDCCAMOA, out var MMDAOCFNNBE, out var GLNHIDAOGFN))
			{
				continue;
			}
			MGNHHCGFIGF(JCMPGFFGENB, IDFFHLDMBCL, DHJCDCCAMOA, MMDAOCFNNBE, GLNHIDAOGFN, list2);
			foreach (Vector2Int item in list2)
			{
				if (hashSet.Add(item))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public void ABLGEEGDFHK()
	{
		uint num = PIEELHAFJED;
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(num);
		if (oEOHBJGGFKH == null)
		{
			return;
		}
		HJFIHDFHLNM furnitureMgr = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr;
		if (furnitureMgr == null)
		{
			return;
		}
		HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
		foreach (KOALNCOOKKG item in furnitureMgr.FCNNFCGKCED(num))
		{
			if (item != null && !item.MLLIOADHKLB)
			{
				GameObject gameObject = item.GBNCDMBLKMC();
				if (!(gameObject == null))
				{
					BoxCollider[] componentsInChildren = gameObject.GetComponentsInChildren<BoxCollider>();
					GHMFGPAPLBC(oEOHBJGGFKH, componentsInChildren, hashSet);
				}
			}
		}
		MJEDNDMFLEN.set_Item(num, hashSet);
		CDCKPPAEEAE(num, oEOHBJGGFKH);
		LoggerHelper.Info($"[CustomEdit] 刷新房间 {num} 家具禁止放置格完成，家具来源 {hashSet.Count} 格，合计 {oEOHBJGGFKH.BHENDBGFAAG?.Count ?? 0} 格");
	}

	private HashSet<uint> BEAEMEGODMJ(uint FGGOFDJBDKM)
	{
		uint num = ((LDAJEIHECAE != 0) ? LDAJEIHECAE : (NLJEKPCFGBG?.FGCKOBMEKBH ?? 0));
		return GMEPIMBOOLN(FGGOFDJBDKM)?.NEBOHADLHOC(num) ?? new HashSet<uint> { num };
	}

	public List<PJOLOJOBHBJ> KDJHGPCBHLB(uint FGGOFDJBDKM)
	{
		if (GMGJGICNBJH.TryGetValue(FGGOFDJBDKM, out var value))
		{
			return value;
		}
		return LLGMMFINNHA;
	}

	[CompilerGenerated]
	internal static bool DDGMGKAALFG(Vector2 AINAKKLMPEA, ref OEJHLHJBOHI P_1)
	{
		float num = float.MaxValue;
		float num2 = float.MinValue;
		for (int i = 0; i < P_1.n; i++)
		{
			float num3 = P_1.poly.get_Item(i).x * AINAKKLMPEA.x + P_1.poly.get_Item(i).y * AINAKKLMPEA.y;
			if (num3 < num)
			{
				num = num3;
			}
			if (num3 > num2)
			{
				num2 = num3;
			}
		}
		float num4 = float.MaxValue;
		float num5 = float.MinValue;
		float a = P_1.b0.x * AINAKKLMPEA.x + P_1.b0.y * AINAKKLMPEA.y;
		float b = P_1.b1.x * AINAKKLMPEA.x + P_1.b1.y * AINAKKLMPEA.y;
		float a2 = P_1.b2.x * AINAKKLMPEA.x + P_1.b2.y * AINAKKLMPEA.y;
		float b2 = P_1.b3.x * AINAKKLMPEA.x + P_1.b3.y * AINAKKLMPEA.y;
		num4 = Mathf.Min(Mathf.Min(a, b), Mathf.Min(a2, b2));
		num5 = Mathf.Max(Mathf.Max(a, b), Mathf.Max(a2, b2));
		if (!(num2 < num4 - 1E-05f))
		{
			return num5 < num - 1E-05f;
		}
		return true;
	}

	private static List<(FLCNCCAKGDM box, int sourceIndex)> FBOOAMNEBDB(List<FLCNCCAKGDM> MCHLPFBGEIF, List<List<FLCNCCAKGDM>> LDNEILOCPFO)
	{
		List<(FLCNCCAKGDM, int)> list = new List<(FLCNCCAKGDM, int)>();
		if (MCHLPFBGEIF == null || MCHLPFBGEIF.Count == 0)
		{
			return list;
		}
		for (int i = 0; i < MCHLPFBGEIF.Count; i++)
		{
			list.Add((MCHLPFBGEIF.get_Item(i), i));
		}
		if (LDNEILOCPFO == null)
		{
			return list;
		}
		foreach (List<FLCNCCAKGDM> item2 in LDNEILOCPFO)
		{
			if (item2 == null || item2.Count == 0)
			{
				continue;
			}
			foreach (FLCNCCAKGDM item3 in item2)
			{
				List<(FLCNCCAKGDM, int)> list2 = new List<(FLCNCCAKGDM, int)>();
				foreach (var (fLCNCCAKGDM, item) in list)
				{
					if (CDHGCMKMIMP(fLCNCCAKGDM, item3))
					{
						FLCNCCAKGDM eLJNDMCNCHD = MMMCAOKHEFA(fLCNCCAKGDM, item3);
						foreach (FLCNCCAKGDM item4 in LCEEDIMHIGG(fLCNCCAKGDM, eLJNDMCNCHD))
						{
							list2.Add((item4, item));
						}
					}
					else
					{
						list2.Add((fLCNCCAKGDM, item));
					}
				}
				list = list2;
			}
		}
		return list;
	}

	private bool LIMPLOJPCMF(uint FGGOFDJBDKM, List<Vector2Int> CGNLLOMBNLC, uint FGCKOBMEKBH, uint FCPGFIFHLFO, Vector3 MJKKFAGFKPA, int GPMJNEKMNGG, out Dictionary<Vector2Int, HashSet<uint>> AEHJFIKHCDK)
	{
		OEOHBJGGFKH jCMPGFFGENB = FIKODBJHGOF(FGGOFDJBDKM);
		HashSet<Vector2Int> iOHNFOMBAMC = new HashSet<Vector2Int>(CGNLLOMBNLC);
		HashSet<uint> hashSet = PKPDPLPPOGK(FGGOFDJBDKM, iOHNFOMBAMC, FGCKOBMEKBH);
		AEHJFIKHCDK = JAIBPIJPEGL(FGGOFDJBDKM, FCPGFIFHLFO, MJKKFAGFKPA, GPMJNEKMNGG, FGCKOBMEKBH);
		HashSet<uint> hashSet2 = BDALAOACKJN(FGGOFDJBDKM, iOHNFOMBAMC, FGCKOBMEKBH);
		HashSet<uint> hashSet3 = FENBJONMKCA(FGGOFDJBDKM, FCPGFIFHLFO, MJKKFAGFKPA, GPMJNEKMNGG, FGCKOBMEKBH);
		if (hashSet.Count <= 0 && hashSet2.Count <= 0 && hashSet3.Count <= 0)
		{
			return false;
		}
		if (FLBDGGEEHMF.TryGetValue(FGGOFDJBDKM, out var value) && value != null)
		{
			HashSet<Vector2Int> hashSet4 = MFLCDFMHEDE(jCMPGFFGENB, FCPGFIFHLFO, MJKKFAGFKPA, GPMJNEKMNGG);
			Dictionary<Vector2Int, float> dictionary = NGMLICPJDKO(jCMPGFFGENB, FGGOFDJBDKM, FGCKOBMEKBH, FCPGFIFHLFO, MJKKFAGFKPA, GPMJNEKMNGG);
			foreach (Vector2Int item in CGNLLOMBNLC)
			{
				if (!hashSet4.Contains(item) && value.TryGetValue(item, out var value2) && dictionary.TryGetValue(item, out var value3) && !(MJKKFAGFKPA.y >= value2) && value3 > value2)
				{
					return true;
				}
			}
			IMDDDKELJLJ(FGGOFDJBDKM, jCMPGFFGENB, CGNLLOMBNLC, FGCKOBMEKBH, MJKKFAGFKPA, hashSet, value, AEHJFIKHCDK);
		}
		return false;
	}

	private static Vector2Int LLCOFGOGICB(AFFKAAPDEDD IHOACKPBDOB, Vector2Int HPFIIAAENEO)
	{
		return new Vector2Int(Mathf.Clamp(HPFIIAAENEO.x, 0, IHOACKPBDOB.EJIPGJNPBFF.x - 1), Mathf.Clamp(HPFIIAAENEO.y, 0, IHOACKPBDOB.EJIPGJNPBFF.y - 1));
	}

	private uint HGKIGKNAENL(PJOLOJOBHBJ FGBBNAOCOJJ)
	{
		if (FGBBNAOCOJJ == null)
		{
			return 0u;
		}
		if (EBIEOOABMCM && FGBBNAOCOJJ.FGCKOBMEKBH == LDAJEIHECAE)
		{
			return INLEHDKDJKJ;
		}
		return FGBBNAOCOJJ.MDCJADGDMAD;
	}

	private void DBOBBBLDNEB(uint FGGOFDJBDKM)
	{
		if (EHMHFKFLLII(FGGOFDJBDKM) && !(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr?.KGBAPEODOEK(FGGOFDJBDKM) == null))
		{
			List<(FLCNCCAKGDM, int)> hLCHFNAGENN = DDJGLLNHJPI(FGGOFDJBDKM);
			IMLNKILGOGO(FGGOFDJBDKM, hLCHFNAGENN);
		}
	}

	private void LAIOBHLENIB(bool AIDNDBJEMIK, uint FGGOFDJBDKM)
	{
		uint lDAJEIHECAE = LDAJEIHECAE;
		if (AIDNDBJEMIK && lDAJEIHECAE != 0)
		{
			HashSet<uint> iOOHGDONIAA = (KIAPCEPAPIJ ? null : KALPBCDPADD);
			LLEIPNICEPE(FGGOFDJBDKM, lDAJEIHECAE, iOOHGDONIAA);
		}
		EBIEOOABMCM = false;
		LDAJEIHECAE = 0u;
		if (!AIDNDBJEMIK)
		{
			Singleton<ELCLECKEIGP>.Instance.CEHNFOBPDHN();
			if (lDAJEIHECAE != 0)
			{
				if (KIAPCEPAPIJ)
				{
					NHNNIHDMJJB(FGGOFDJBDKM, lDAJEIHECAE);
				}
				else
				{
					ICFONINLBIK(FGGOFDJBDKM);
				}
			}
		}
		else if (lDAJEIHECAE != 0)
		{
			foreach (uint item in GMEPIMBOOLN(FGGOFDJBDKM)?.NEBOHADLHOC(lDAJEIHECAE) ?? new HashSet<uint> { lDAJEIHECAE })
			{
				MIJJBCDJAMC(FGGOFDJBDKM, item, out var FGBBNAOCOJJ);
				if (FGBBNAOCOJJ != null)
				{
					LBMLPDBDJLC(FGBBNAOCOJJ);
				}
			}
		}
		NLJEKPCFGBG = null;
		CALDNJCJGMD = null;
		KALPBCDPADD = null;
		ONJCPKBONCB = false;
		KAMHFNPIAGN();
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyEditInfoPanel);
		LDAJEIHECAE = 0u;
		GKOFHGKBKPG = false;
		KIAPCEPAPIJ = false;
		HAJFNILLIAA(FGGOFDJBDKM);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LGDHPDCJOEI();
		MonoSingleton<LobbyCameraFirstPersonController>.IMEHFOJFKKB.FMMNBNNIBKL(LDBDNHNOCFN: false);
	}

	public bool ADNBLFLDLEO(uint FCPGFIFHLFO = 0u, uint DIFPDBHBDAA = 0u, uint OONNDCBCALE = 0u, bool MLGIENCJGCN = false)
	{
		if (MABNPLEAKPK)
		{
			return false;
		}
		Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
		if (camera == null)
		{
			return false;
		}
		Ray pFBDLDGDKLI = camera.ScreenPointToRay(Input.mousePosition);
		if (!BDGKONKNBKK(pFBDLDGDKLI, out var PLDNADKNAIA, out var _))
		{
			return false;
		}
		uint fGGOFDJBDKM = PIEELHAFJED;
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(fGGOFDJBDKM);
		if (oEOHBJGGFKH == null)
		{
			return false;
		}
		if (!EBIEOOABMCM)
		{
			HDGAGCFDHJB(FCPGFIFHLFO, DIFPDBHBDAA, OONNDCBCALE, PLDNADKNAIA, KDIAEAAKCAP: true, MLGIENCJGCN);
			if (LDAJEIHECAE == 0)
			{
				return false;
			}
			PPFEDCHKAEK(DOPNDNCHIAB: false);
			EBENAPOBIBF(fGGOFDJBDKM, LDAJEIHECAE);
			if (HIPOOHAOPAA != null)
			{
				if (PBINGCFPCND && oEOHBJGGFKH != null)
				{
					JFFENFMHHMM(fGGOFDJBDKM, oEOHBJGGFKH, HIPOOHAOPAA, BEAEMEGODMJ(fGGOFDJBDKM));
				}
				else
				{
					HIPOOHAOPAA.HABAIEHCGBL();
				}
			}
			ONJCPKBONCB = true;
			HFOGOCBENEA = true;
		}
		else if (ONJCPKBONCB && LDAJEIHECAE != 0)
		{
			MIJJBCDJAMC(fGGOFDJBDKM, LDAJEIHECAE, out var FGBBNAOCOJJ);
			if (FGBBNAOCOJJ != null && FGBBNAOCOJJ.EMBMPACLNEE && FGBBNAOCOJJ.MMNLLHAPPOH != null)
			{
				NLBCOCOPMOI(fGGOFDJBDKM, LDAJEIHECAE, PLDNADKNAIA);
			}
		}
		return true;
	}

	private float MKKKEPGPOIB(Vector3 MJKKFAGFKPA, uint FGGOFDJBDKM)
	{
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(FGGOFDJBDKM);
		if (INEKLLCAHMF.TryGetValue(FGGOFDJBDKM, out var value))
		{
			Vector2Int key = oEOHBJGGFKH.ECKIIOJOJLF(MJKKFAGFKPA);
			if (value.TryGetValue(key, out var value2))
			{
				return value2;
			}
		}
		return oEOHBJGGFKH?.JMMOANKCCOK.y ?? MJKKFAGFKPA.y;
	}

	private void NMECKHPHPFH(uint FGGOFDJBDKM, uint FGCKOBMEKBH)
	{
		HashSet<uint> hashSet = GMEPIMBOOLN(FGGOFDJBDKM)?.NEBOHADLHOC(FGCKOBMEKBH) ?? new HashSet<uint> { FGCKOBMEKBH };
		List<CNCIOIMNMLC> list = new List<CNCIOIMNMLC>();
		foreach (uint item in hashSet)
		{
			MIJJBCDJAMC(FGGOFDJBDKM, item, out var FGBBNAOCOJJ);
			if (FGBBNAOCOJJ != null)
			{
				list.Add(new CNCIOIMNMLC
				{
					FGCKOBMEKBH = FGBBNAOCOJJ.FGCKOBMEKBH,
					IOFIAEPHKGL = FGBBNAOCOJJ.IOFIAEPHKGL,
					CKCAOMJBIKB = FGBBNAOCOJJ.CKCAOMJBIKB,
					NMKNAJPAIIM = FGBBNAOCOJJ.NMKNAJPAIIM,
					GPMJNEKMNGG = FGBBNAOCOJJ.GPMJNEKMNGG,
					MDCJADGDMAD = FGBBNAOCOJJ.MDCJADGDMAD,
					AKIKKOHOLIM = FGBBNAOCOJJ.AKIKKOHOLIM,
					NPIFJINBMEG = FGBBNAOCOJJ.NPIFJINBMEG,
					ANMNDKFBGLL = FGBBNAOCOJJ.ANMNDKFBGLL
				});
			}
		}
		CALDNJCJGMD = list;
		KALPBCDPADD = DAKJGEHHELC(FGGOFDJBDKM, hashSet);
	}

	private bool INBMGDPGNMG(out RaycastHit JKHBCNNBLHB)
	{
		JKHBCNNBLHB = default;
		Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
		if (camera == null)
		{
			return false;
		}
		Vector3 position = camera.transform.position + camera.transform.forward * 2f;
		Vector3 pos = camera.WorldToScreenPoint(position);
		int num = Physics.RaycastNonAlloc(camera.ScreenPointToRay(pos), BNPKJFJIMOE, 100f, 1 << NACKOCGAGBE.PJHLADMGOIM);
		float num2 = float.MaxValue;
		bool result = false;
		for (int i = 0; i < num; i++)
		{
			if (!(BNPKJFJIMOE[i].collider == null) && BNPKJFJIMOE[i].distance < num2)
			{
				num2 = BNPKJFJIMOE[i].distance;
				JKHBCNNBLHB = BNPKJFJIMOE[i];
				result = true;
			}
		}
		return result;
	}

	private bool CDCMKJECODP(uint FGGOFDJBDKM, PJOLOJOBHBJ FGBBNAOCOJJ, Vector3 MJKKFAGFKPA, Quaternion IIPIOOOFEIJ, HashSet<uint> GAGPDPBACKL)
	{
		if (GAGPDPBACKL == null || GAGPDPBACKL.Count == 0)
		{
			return false;
		}
		HJGOEJJDJBH(IHLJLCDMAGC, FGBBNAOCOJJ.FCPGFIFHLFO, MJKKFAGFKPA, IIPIOOOFEIJ, JHBMEIGIAHM);
		if (JHBMEIGIAHM.Count == 0)
		{
			return false;
		}
		HashSet<uint> hashSet = GMEPIMBOOLN(FGGOFDJBDKM)?.NEBOHADLHOC(FGBBNAOCOJJ.FGCKOBMEKBH) ?? new HashSet<uint> { FGBBNAOCOJJ.FGCKOBMEKBH };
		foreach (uint item in GAGPDPBACKL)
		{
			if (hashSet.Contains(item) || !MIJJBCDJAMC(FGGOFDJBDKM, item, out var FGBBNAOCOJJ2) || FGBBNAOCOJJ2 == null || !FGBBNAOCOJJ2.EMBMPACLNEE || !KIFAAHLMFBM(FGBBNAOCOJJ2.FCPGFIFHLFO))
			{
				continue;
			}
			Quaternion iIPIOOOFEIJ = DDDOEJBNMOH(FGBBNAOCOJJ2);
			HJGOEJJDJBH(DEHMLEBNDGM(FGBBNAOCOJJ2.FCPGFIFHLFO), FGBBNAOCOJJ2.NMKNAJPAIIM, iIPIOOOFEIJ, NOENDFPFJGF);
			if (NOENDFPFJGF.Count == 0)
			{
				continue;
			}
			for (int i = 0; i < NOENDFPFJGF.Count; i++)
			{
				AIPOBJFNOMO value = NOENDFPFJGF.get_Item(i);
				value.GFJLMPOGPAJ.y = Mathf.Max(0f, value.GFJLMPOGPAJ.y - 0.05f);
				NOENDFPFJGF.set_Item(i, value);
			}
			for (int j = 0; j < JHBMEIGIAHM.Count; j++)
			{
				for (int k = 0; k < NOENDFPFJGF.Count; k++)
				{
					if (PMCFMCMKBFN(JHBMEIGIAHM.get_Item(j), NOENDFPFJGF.get_Item(k)) && ANHHFOIHMNM(JHBMEIGIAHM.get_Item(j), NOENDFPFJGF.get_Item(k)))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public override void DBACAELENFL()
	{
		base.DBACAELENFL();
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, ANINNJHFKPP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnLobbyChangeRoleSex, LBCDPCDFMCC);
		KGMHJINBNED();
	}

	private void AEHLCJHOJEB()
	{
		uint num = PIEELHAFJED;
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(num);
		if (oEOHBJGGFKH != null)
		{
			HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
			Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.transform.Find("[LobbyItemRoot]");
			if (transform != null)
			{
				BoxCollider[] componentsInChildren = transform.GetComponentsInChildren<BoxCollider>();
				GHMFGPAPLBC(oEOHBJGGFKH, componentsInChildren, hashSet);
			}
			KEABEDELFDO.set_Item(num, hashSet);
			CDCKPPAEEAE(num, oEOHBJGGFKH);
			LoggerHelper.Info($"[CustomEdit] 刷新房间 {num} 禁止放置格完成，ItemRoot 来源 {hashSet.Count} 格，合计 {oEOHBJGGFKH.BHENDBGFAAG?.Count ?? 0} 格");
		}
	}

	public override void HIMGLOBHPPI()
	{
		base.HIMGLOBHPPI();
		BHDMEMBCLND();
	}

	private bool PLPCOGANDBI(uint FCPGFIFHLFO)
	{
		if (IDDNDIGPBKA.TryGetValue(FCPGFIFHLFO, out List<(Vector3, Vector3, Matrix4x4)> value))
		{
			return value.Count > 0;
		}
		return false;
	}

	private static uint PPJPNGAGGNA(int FABHKIENPEK, int FLEKCGFLJIA, int GPMJNEKMNGG, uint IOFIAEPHKGL = 0u)
	{
		GPMJNEKMNGG = ODFPBAOGLBG(GPMJNEKMNGG);
		int num = Mathf.RoundToInt((float)(GPMJNEKMNGG % 360) / 3f) & 0x7F;
		return ((IOFIAEPHKGL & 0x1F) << 27) | (uint)(num << 20) | (uint)((FLEKCGFLJIA & 0x3FF) << 10) | (uint)(FABHKIENPEK & 0x3FF);
	}

	private HashSet<Vector2Int> BNJEPLMMHOD(OEOHBJGGFKH JCMPGFFGENB, uint FCPGFIFHLFO, Vector3 NMKNAJPAIIM, int GPMJNEKMNGG)
	{
		HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
		if (!COFICGINBML.TryGetValue(FCPGFIFHLFO, out List<(Vector3, Vector3)> value) || value.Count == 0)
		{
			return hashSet;
		}
		float lIDANIJKCKD = ((FCPGFIFHLFO >= 10000000) ? 0f : 0.1f);
		foreach (Vector2Int item in FMAEOCPINLB(JCMPGFFGENB, value, NMKNAJPAIIM, GPMJNEKMNGG, lIDANIJKCKD))
		{
			hashSet.Add(item);
		}
		return hashSet;
	}

	private bool HADJDBPECPI()
	{
		return HADJDBPECPI(HFLIAMGHFBJ: true);
	}

	private void HAHELJLCDCF()
	{
		if (!EBIEOOABMCM || LDAJEIHECAE == 0)
		{
			return;
		}
		uint fGGOFDJBDKM = PIEELHAFJED;
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(fGGOFDJBDKM);
		MIJJBCDJAMC(fGGOFDJBDKM, LDAJEIHECAE, out var FGBBNAOCOJJ);
		if (oEOHBJGGFKH != null && FGBBNAOCOJJ != null && FGBBNAOCOJJ.EMBMPACLNEE)
		{
			if (FGBBNAOCOJJ.EMNLNGLKPEI)
			{
				AFFKAAPDEDD iHOACKPBDOB = GIHEODFDNDO(fGGOFDJBDKM, FGBBNAOCOJJ.IOFIAEPHKGL);
				LPGELACICNH(fGGOFDJBDKM, iHOACKPBDOB, FGBBNAOCOJJ);
			}
			else if (DHDNNHFGKOG != null && DOLBHGDLPKH != null)
			{
				List<Vector2Int> aJGHBNAHEMP = GAFPJBHMIDK(oEOHBJGGFKH, FGBBNAOCOJJ.FCPGFIFHLFO, FGBBNAOCOJJ.NMKNAJPAIIM, FGBBNAOCOJJ.GPMJNEKMNGG);
				AJGHBNAHEMP = aJGHBNAHEMP;
				FFHLPFFKGBN(fGGOFDJBDKM, DHDNNHFGKOG, DOLBHGDLPKH, GIJICNMMOOJ);
			}
			else
			{
				DJNGFNFEGLB(fGGOFDJBDKM, oEOHBJGGFKH, FGBBNAOCOJJ);
			}
		}
	}

	private bool OHKHLPLOAMP(uint FCPGFIFHLFO)
	{
		if (NBAMIEPAAKB.TryGetValue(FCPGFIFHLFO, out List<(Vector3, Vector3)> value))
		{
			return value.Count > 0;
		}
		return false;
	}

	public int CCDLKBCPGPE(uint LCFFDOIJLOM)
	{
		return CCDLKBCPGPE(PIEELHAFJED, LCFFDOIJLOM);
	}

	private void BHDMEMBCLND()
	{
		if (!EBIEOOABMCM || MABNPLEAKPK)
		{
			return;
		}
		Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
		if (camera == null)
		{
			return;
		}
		uint fGGOFDJBDKM = PIEELHAFJED;
		if (LDAJEIHECAE == 0)
		{
			return;
		}
		if (!ONJCPKBONCB && Input.GetKeyDown(KeyCode.R))
		{
			AINFPDOBEKD();
		}
		if (Input.GetMouseButtonDown(0))
		{
			HFOGOCBENEA = ABMLFDKNFGL(LDAJEIHECAE) != null;
		}
		if (Input.GetMouseButton(0) && HFOGOCBENEA && !ONJCPKBONCB)
		{
			ONJCPKBONCB = true;
			PPFEDCHKAEK(DOPNDNCHIAB: false);
			MIJJBCDJAMC(fGGOFDJBDKM, LDAJEIHECAE, out var FGBBNAOCOJJ);
			if (FGBBNAOCOJJ != null)
			{
				Ray pFBDLDGDKLI = camera.ScreenPointToRay(Input.mousePosition);
				if (BDGKONKNBKK(pFBDLDGDKLI, out var PLDNADKNAIA, out var _))
				{
					float num = Mathf.Abs(FGBBNAOCOJJ.NMKNAJPAIIM.y - PLDNADKNAIA.point.y);
					ENDGNNNKGDF(IHLJLCDMAGC, FGBBNAOCOJJ.FCPGFIFHLFO, FGBBNAOCOJJ.NMKNAJPAIIM, FGBBNAOCOJJ.GPMJNEKMNGG, out var PFFIOILDCDB, out var _);
					if (num > PFFIOILDCDB - FGBBNAOCOJJ.NMKNAJPAIIM.y)
					{
						KLHFMPLKLCA = Vector3.zero;
					}
					else
					{
						KLHFMPLKLCA = new Vector3(FGBBNAOCOJJ.NMKNAJPAIIM.x - PLDNADKNAIA.point.x, 0f, FGBBNAOCOJJ.NMKNAJPAIIM.z - PLDNADKNAIA.point.z);
					}
				}
			}
			OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(fGGOFDJBDKM);
			oEOHBJGGFKH?.BDLNBOKOBPN(LDAJEIHECAE);
			KLLDMIMADFA kLLDMIMADFA = GMEPIMBOOLN(fGGOFDJBDKM);
			if (kLLDMIMADFA != null)
			{
				foreach (uint item in kLLDMIMADFA.NEBOHADLHOC(LDAJEIHECAE))
				{
					if (item != LDAJEIHECAE)
					{
						EBENAPOBIBF(fGGOFDJBDKM, item);
					}
				}
			}
			if (HIPOOHAOPAA != null)
			{
				if (PBINGCFPCND && oEOHBJGGFKH != null)
				{
					JFFENFMHHMM(fGGOFDJBDKM, oEOHBJGGFKH, HIPOOHAOPAA, BEAEMEGODMJ(fGGOFDJBDKM));
				}
				else
				{
					HIPOOHAOPAA.HABAIEHCGBL();
				}
			}
		}
		if (ONJCPKBONCB)
		{
			MIJJBCDJAMC(fGGOFDJBDKM, LDAJEIHECAE, out var FGBBNAOCOJJ2);
			if (FGBBNAOCOJJ2 != null && FGBBNAOCOJJ2.EMBMPACLNEE && FGBBNAOCOJJ2.MMNLLHAPPOH != null)
			{
				Ray pFBDLDGDKLI2 = camera.ScreenPointToRay(Input.mousePosition);
				if (BDGKONKNBKK(pFBDLDGDKLI2, out var PLDNADKNAIA2, out var _))
				{
					NLBCOCOPMOI(fGGOFDJBDKM, LDAJEIHECAE, PLDNADKNAIA2, KLHFMPLKLCA);
				}
			}
		}
		if (!Input.GetMouseButtonUp(0))
		{
			return;
		}
		if (ONJCPKBONCB)
		{
			ONJCPKBONCB = false;
			KLHFMPLKLCA = Vector3.zero;
			PPFEDCHKAEK(DOPNDNCHIAB: true);
			OEOHBJGGFKH oEOHBJGGFKH2 = FIKODBJHGOF(fGGOFDJBDKM);
			MIJJBCDJAMC(fGGOFDJBDKM, LDAJEIHECAE, out var FGBBNAOCOJJ3);
			if (oEOHBJGGFKH2 != null && FGBBNAOCOJJ3 != null)
			{
				HJPFOPJMCCP(fGGOFDJBDKM, FGBBNAOCOJJ3);
				FEOCPEJHPHK(fGGOFDJBDKM, FGBBNAOCOJJ3);
			}
			KAMHFNPIAGN();
			HAHELJLCDCF();
		}
		HFOGOCBENEA = false;
	}

	private static float GILJGDNMANM(Vector2 BPHHALPPCME, Vector2 ACCGGGPIHAM, Vector2 FMDHHEJLPML)
	{
		if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Invalid branch target*/;
	}

	private static List<FLCNCCAKGDM> LCEEDIMHIGG(FLCNCCAKGDM PEOMDIHIEGP, FLCNCCAKGDM ELJNDMCNCHD)
	{
		List<FLCNCCAKGDM> list = new List<FLCNCCAKGDM>();
		float num = Mathf.Max(PEOMDIHIEGP.AONBOMAEOHM, ELJNDMCNCHD.AONBOMAEOHM);
		float num2 = Mathf.Min(PEOMDIHIEGP.IPECNGCHNGO, ELJNDMCNCHD.IPECNGCHNGO);
		float num3 = Mathf.Max(PEOMDIHIEGP.NPGHDHCADLC, ELJNDMCNCHD.NPGHDHCADLC);
		float num4 = Mathf.Min(PEOMDIHIEGP.FEJKEEJAKIO, ELJNDMCNCHD.FEJKEEJAKIO);
		if (num >= num2 || num3 >= num4)
		{
			list.Add(PEOMDIHIEGP);
			return list;
		}
		float gBOCHNIMIFF = ELJNDMCNCHD.GBOCHNIMIFF;
		if (gBOCHNIMIFF >= PEOMDIHIEGP.KNANNLAAHBJ)
		{
			list.Add(PEOMDIHIEGP);
			return list;
		}
		float num5 = PEOMDIHIEGP.IPECNGCHNGO - PEOMDIHIEGP.AONBOMAEOHM;
		float num6 = PEOMDIHIEGP.FEJKEEJAKIO - PEOMDIHIEGP.NPGHDHCADLC;
		float num7;
		float num8;
		float num9;
		float num10;
		if (num5 <= num6)
		{
			num7 = PEOMDIHIEGP.AONBOMAEOHM;
			num8 = PEOMDIHIEGP.IPECNGCHNGO;
			num9 = num3;
			num10 = num4;
		}
		else
		{
			num7 = num;
			num8 = num2;
			num9 = PEOMDIHIEGP.NPGHDHCADLC;
			num10 = PEOMDIHIEGP.FEJKEEJAKIO;
		}
		float gBOCHNIMIFF2 = gBOCHNIMIFF;
		float kNANNLAAHBJ = PEOMDIHIEGP.KNANNLAAHBJ;
		if (gBOCHNIMIFF > PEOMDIHIEGP.GBOCHNIMIFF)
		{
			FLCNCCAKGDM item = new FLCNCCAKGDM
			{
				AONBOMAEOHM = PEOMDIHIEGP.AONBOMAEOHM,
				IPECNGCHNGO = PEOMDIHIEGP.IPECNGCHNGO,
				GBOCHNIMIFF = PEOMDIHIEGP.GBOCHNIMIFF,
				KNANNLAAHBJ = gBOCHNIMIFF,
				NPGHDHCADLC = PEOMDIHIEGP.NPGHDHCADLC,
				FEJKEEJAKIO = PEOMDIHIEGP.FEJKEEJAKIO
			};
			if (item.AFFJPPPMDLD)
			{
				list.Add(item);
			}
		}
		if (num7 > PEOMDIHIEGP.AONBOMAEOHM)
		{
			FLCNCCAKGDM item2 = new FLCNCCAKGDM
			{
				AONBOMAEOHM = PEOMDIHIEGP.AONBOMAEOHM,
				IPECNGCHNGO = num7,
				GBOCHNIMIFF = gBOCHNIMIFF2,
				KNANNLAAHBJ = kNANNLAAHBJ,
				NPGHDHCADLC = PEOMDIHIEGP.NPGHDHCADLC,
				FEJKEEJAKIO = PEOMDIHIEGP.FEJKEEJAKIO
			};
			if (item2.AFFJPPPMDLD)
			{
				list.Add(item2);
			}
		}
		if (num8 < PEOMDIHIEGP.IPECNGCHNGO)
		{
			FLCNCCAKGDM item3 = new FLCNCCAKGDM
			{
				AONBOMAEOHM = num8,
				IPECNGCHNGO = PEOMDIHIEGP.IPECNGCHNGO,
				GBOCHNIMIFF = gBOCHNIMIFF2,
				KNANNLAAHBJ = kNANNLAAHBJ,
				NPGHDHCADLC = PEOMDIHIEGP.NPGHDHCADLC,
				FEJKEEJAKIO = PEOMDIHIEGP.FEJKEEJAKIO
			};
			if (item3.AFFJPPPMDLD)
			{
				list.Add(item3);
			}
		}
		if (num9 > PEOMDIHIEGP.NPGHDHCADLC)
		{
			FLCNCCAKGDM item4 = new FLCNCCAKGDM
			{
				AONBOMAEOHM = num7,
				IPECNGCHNGO = num8,
				GBOCHNIMIFF = gBOCHNIMIFF2,
				KNANNLAAHBJ = kNANNLAAHBJ,
				NPGHDHCADLC = PEOMDIHIEGP.NPGHDHCADLC,
				FEJKEEJAKIO = num9
			};
			if (item4.AFFJPPPMDLD)
			{
				list.Add(item4);
			}
		}
		if (num10 < PEOMDIHIEGP.FEJKEEJAKIO)
		{
			FLCNCCAKGDM item5 = new FLCNCCAKGDM
			{
				AONBOMAEOHM = num7,
				IPECNGCHNGO = num8,
				GBOCHNIMIFF = gBOCHNIMIFF2,
				KNANNLAAHBJ = kNANNLAAHBJ,
				NPGHDHCADLC = num10,
				FEJKEEJAKIO = PEOMDIHIEGP.FEJKEEJAKIO
			};
			if (item5.AFFJPPPMDLD)
			{
				list.Add(item5);
			}
		}
		return list;
	}

	public void LHFEAMGLIGG(uint NOCNOKBDFDD, bool CKPAPHCMEBP = true, bool CEFDHKJFFEE = false)
	{
		if (MABNPLEAKPK)
		{
			return;
		}
		if (PAIMPECKCHM.ContainsKey(PIEELHAFJED))
		{
			LoggerHelper.Error($"[CustomEdit] 房间 {PIEELHAFJED} 正在加载家具，无法预览主题 {NOCNOKBDFDD}");
			return;
		}
		uint num = PIEELHAFJED;
		if (EBIEOOABMCM)
		{
			Singleton<ELCLECKEIGP>.Instance.CEHNFOBPDHN();
			EBIEOOABMCM = false;
			CALDNJCJGMD = null;
			KALPBCDPADD = null;
			ONJCPKBONCB = false;
			LDAJEIHECAE = 0u;
			GKOFHGKBKPG = false;
			KIAPCEPAPIJ = false;
			HAJFNILLIAA(num);
		}
		if (NOCNOKBDFDD == 0)
		{
			GBJJMOJLKNP(num);
			KAMHFNPIAGN();
			GIHAIHINJEE = true;
			NONFDNLGBFC = NOCNOKBDFDD;
			LoggerHelper.Info($"[CustomEdit] themeGroup=0，已清除房间 {num} 现有放置");
		}
		else if ((!CKPAPHCMEBP || GLIPBEKHHFL(NOCNOKBDFDD)) && LGIPNHLBNPD(num, NOCNOKBDFDD, PKFIGKGMJCJ: false, CEFDHKJFFEE))
		{
			GIHAIHINJEE = true;
			NONFDNLGBFC = NOCNOKBDFDD;
			LoggerHelper.Info($"[CustomEdit] 主题 {NOCNOKBDFDD} 预览加载到房间 {num} 完成（未保存）");
		}
	}

	private static int ODFPBAOGLBG(int GPMJNEKMNGG)
	{
		GPMJNEKMNGG = (GPMJNEKMNGG % 360 + 360) % 360;
		return Mathf.RoundToInt((float)GPMJNEKMNGG / 90f) * 90 % 360;
	}

	private void MHKKAAOAJGF(uint FGGOFDJBDKM, uint FGCKOBMEKBH, HashSet<uint> IOOHGDONIAA = null)
	{
		if (!MIJJBCDJAMC(FGGOFDJBDKM, FGCKOBMEKBH, out var FGBBNAOCOJJ) || FGBBNAOCOJJ.MMNLLHAPPOH == null || !OHKHLPLOAMP(FGBBNAOCOJJ.FCPGFIFHLFO))
		{
			return;
		}
		List<PJOLOJOBHBJ> list = KDJHGPCBHLB(FGGOFDJBDKM);
		HashSet<uint> hashSet = new HashSet<uint> { FGCKOBMEKBH };
		if (IOOHGDONIAA != null)
		{
			hashSet.UnionWith(IOOHGDONIAA);
		}
		foreach (PJOLOJOBHBJ item in list)
		{
			if (item.FGCKOBMEKBH != FGCKOBMEKBH && item.EMBMPACLNEE && IBNDAEDDMID(FGBBNAOCOJJ, item))
			{
				hashSet.Add(item.FGCKOBMEKBH);
			}
		}
		foreach (uint item2 in hashSet)
		{
			if (!MIJJBCDJAMC(FGGOFDJBDKM, item2, out var FGBBNAOCOJJ2) || FGBBNAOCOJJ2.MMNLLHAPPOH == null)
			{
				continue;
			}
			List<PJOLOJOBHBJ> list2 = new List<PJOLOJOBHBJ>();
			foreach (PJOLOJOBHBJ item3 in list)
			{
				if (item3.FGCKOBMEKBH != item2 && item3.EMBMPACLNEE)
				{
					list2.Add(item3);
				}
			}
			List<(FLCNCCAKGDM, int)> hLCHFNAGENN = LELKAMCGNKB(FGBBNAOCOJJ2, list2);
			ONPECEMFMIC(FGBBNAOCOJJ2, hLCHFNAGENN);
		}
		DBOBBBLDNEB(FGGOFDJBDKM);
	}

	[CompilerGenerated]
	internal static bool HLCMBEJFBHP(int GHPNBMEBIJD, int PKNACLIIGBC, ref NJNKONLGALN P_2)
	{
		int num = GHPNBMEBIJD * GHPNBMEBIJD + PKNACLIIGBC * PKNACLIIGBC;
		if (num >= P_2.bestDistSq)
		{
			return false;
		}
		for (int i = 0; i < P_2.n; i++)
		{
			Vector2Int hPFIIAAENEO = new Vector2Int(P_2.cells.get_Item(i).x + GHPNBMEBIJD, P_2.cells.get_Item(i).y + PKNACLIIGBC);
			if (!P_2.wallGrid.PGJAFPOIEAG(hPFIIAAENEO) || P_2.wallGrid.GPINJKGCFKN(hPFIIAAENEO))
			{
				return false;
			}
		}
		P_2.bestDistSq = num;
		P_2.localPivot = new Vector2Int(P_2.pivotGrid.x + GHPNBMEBIJD, P_2.pivotGrid.y + PKNACLIIGBC);
		return true;
	}

	private uint PMAGECBKKJO(uint FGGOFDJBDKM)
	{
		uint num = FGGOFDJBDKM * 1000 + 1;
		uint num2 = (FGGOFDJBDKM + 1) * 1000;
		if (EFKECIKECGC.TryGetValue(FGGOFDJBDKM, out var value))
		{
			for (uint num3 = num; num3 <= num2; num3++)
			{
				if (!value.ContainsKey(num3))
				{
					return num3;
				}
			}
		}
		return num;
	}

	public void EKDGFLEHEPL(uint FGGOFDJBDKM, uint IOFIAEPHKGL)
	{
		NJJKDANACJE = ((IOFIAEPHKGL != 0) ? FGGOFDJBDKM : 0u);
		DDJHAHIEMIB = IOFIAEPHKGL;
		foreach (PJOLOJOBHBJ item in KDJHGPCBHLB(FGGOFDJBDKM))
		{
			if (item.MMNLLHAPPOH != null)
			{
				item.MMNLLHAPPOH.KJKHOEOBEPE(BEKOKNFLFAP(item));
			}
		}
	}

	private RaycastHit POFKJIPDGIC(RaycastHit IMJEPJKHLDA)
	{
		return new RaycastHit
		{
			point = IMJEPJKHLDA.point,
			normal = IMJEPJKHLDA.normal,
			distance = IMJEPJKHLDA.distance
		};
	}

	private static bool BIBPJFPJPGN(BoxCollider PEOMDIHIEGP, out Vector3 NEJOGHFLELD, out Vector3 FLCHFMLAKHE, out Vector3 IDFFHLDMBCL, out Vector3 DHJCDCCAMOA, out Vector3 MMDAOCFNNBE, out Vector3 GLNHIDAOGFN)
	{
		Vector3 center = PEOMDIHIEGP.center;
		float num = PEOMDIHIEGP.size.x * 0.5f;
		float num2 = PEOMDIHIEGP.size.y * 0.5f;
		float num3 = PEOMDIHIEGP.size.z * 0.5f;
		Transform transform = PEOMDIHIEGP.transform;
		(Vector3, Vector3, Vector3, float, Vector3, float)[] array = new (Vector3, Vector3, Vector3, float, Vector3, float)[6]
		{
			(new Vector3(center.x, center.y, center.z + num3), new Vector3(0f, 0f, 1f), new Vector3(1f, 0f, 0f), num, new Vector3(0f, 1f, 0f), num2),
			(new Vector3(center.x, center.y, center.z - num3), new Vector3(0f, 0f, -1f), new Vector3(1f, 0f, 0f), num, new Vector3(0f, 1f, 0f), num2),
			(new Vector3(center.x, center.y + num2, center.z), new Vector3(0f, 1f, 0f), new Vector3(1f, 0f, 0f), num, new Vector3(0f, 0f, 1f), num3),
			(new Vector3(center.x, center.y - num2, center.z), new Vector3(0f, -1f, 0f), new Vector3(1f, 0f, 0f), num, new Vector3(0f, 0f, 1f), num3),
			(new Vector3(center.x + num, center.y, center.z), new Vector3(1f, 0f, 0f), new Vector3(0f, 0f, 1f), num3, new Vector3(0f, 1f, 0f), num2),
			(new Vector3(center.x - num, center.y, center.z), new Vector3(-1f, 0f, 0f), new Vector3(0f, 0f, 1f), num3, new Vector3(0f, 1f, 0f), num2)
		};
		int num4 = -1;
		float num5 = float.MaxValue;
		for (int i = 0; i < array.Length; i++)
		{
			float y = transform.TransformDirection(array[i].Item2).y;
			if (y < num5)
			{
				num5 = y;
				num4 = i;
			}
		}
		if (num4 < 0)
		{
			NEJOGHFLELD = Vector3.zero;
			FLCHFMLAKHE = Vector3.zero;
			IDFFHLDMBCL = (DHJCDCCAMOA = (MMDAOCFNNBE = (GLNHIDAOGFN = Vector3.zero)));
			return false;
		}
		(Vector3, Vector3, Vector3, float, Vector3, float) tuple = array[num4];
		Vector3 item = tuple.Item1;
		IDFFHLDMBCL = transform.TransformPoint(item - tuple.Item3 * tuple.Item4 - tuple.Item5 * tuple.Item6);
		DHJCDCCAMOA = transform.TransformPoint(item + tuple.Item3 * tuple.Item4 - tuple.Item5 * tuple.Item6);
		MMDAOCFNNBE = transform.TransformPoint(item + tuple.Item3 * tuple.Item4 + tuple.Item5 * tuple.Item6);
		GLNHIDAOGFN = transform.TransformPoint(item - tuple.Item3 * tuple.Item4 + tuple.Item5 * tuple.Item6);
		NEJOGHFLELD = Vector3.Cross(DHJCDCCAMOA - IDFFHLDMBCL, GLNHIDAOGFN - IDFFHLDMBCL);
		if (Mathf.Abs(NEJOGHFLELD.y) < 1E-05f)
		{
			FLCHFMLAKHE = Vector3.zero;
			return false;
		}
		if (NEJOGHFLELD.y > 0f)
		{
			NEJOGHFLELD = -NEJOGHFLELD;
		}
		FLCHFMLAKHE = IDFFHLDMBCL;
		return true;
	}

	private static void OBOMLHLAMMG(BoxCollider PEOMDIHIEGP, out float AONBOMAEOHM, out float IPECNGCHNGO, out float GBOCHNIMIFF, out float KNANNLAAHBJ, out float NPGHDHCADLC, out float FEJKEEJAKIO)
	{
		Vector3 center = PEOMDIHIEGP.center;
		Vector3 vector = PEOMDIHIEGP.size * 0.5f;
		Transform transform = PEOMDIHIEGP.transform;
		AONBOMAEOHM = (GBOCHNIMIFF = (NPGHDHCADLC = float.MaxValue));
		IPECNGCHNGO = (KNANNLAAHBJ = (FEJKEEJAKIO = float.MinValue));
		for (int i = -1; i <= 1; i += 2)
		{
			for (int j = -1; j <= 1; j += 2)
			{
				for (int k = -1; k <= 1; k += 2)
				{
					Vector3 position = center + new Vector3(vector.x * (float)i, vector.y * (float)j, vector.z * (float)k);
					Vector3 vector2 = transform.TransformPoint(position);
					if (vector2.x < AONBOMAEOHM)
					{
						AONBOMAEOHM = vector2.x;
					}
					if (vector2.x > IPECNGCHNGO)
					{
						IPECNGCHNGO = vector2.x;
					}
					if (vector2.y < GBOCHNIMIFF)
					{
						GBOCHNIMIFF = vector2.y;
					}
					if (vector2.y > KNANNLAAHBJ)
					{
						KNANNLAAHBJ = vector2.y;
					}
					if (vector2.z < NPGHDHCADLC)
					{
						NPGHDHCADLC = vector2.z;
					}
					if (vector2.z > FEJKEEJAKIO)
					{
						FEJKEEJAKIO = vector2.z;
					}
				}
			}
		}
	}

	private static void EEBBPMJAPBO(HashSet<Vector2Int> IEELGIJIDAL, Dictionary<uint, HashSet<Vector2Int>> IMJEPJKHLDA, uint FGGOFDJBDKM)
	{
		if (!IMJEPJKHLDA.TryGetValue(FGGOFDJBDKM, out var value) || value == null)
		{
			return;
		}
		foreach (Vector2Int item in value)
		{
			IEELGIJIDAL.Add(item);
		}
	}

	private static List<Vector2Int> CCLMHFKIMHM(OEOHBJGGFKH JCMPGFFGENB, Dictionary<uint, List<(Vector3 localCenter, Vector3 localSize)>> MFEGNJHOFCM, uint FCPGFIFHLFO, Vector3 NMKNAJPAIIM, int GPMJNEKMNGG, float? JPJBLCEMMHJ)
	{
		if (!MFEGNJHOFCM.TryGetValue(FCPGFIFHLFO, out List<(Vector3, Vector3)> value) || value.Count == 0)
		{
			return new List<Vector2Int>();
		}
		if (!JPJBLCEMMHJ.HasValue)
		{
			return FMAEOCPINLB(JCMPGFFGENB, value, NMKNAJPAIIM, GPMJNEKMNGG);
		}
		List<Vector2Int> list = new List<Vector2Int>();
		HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
		foreach (var item3 in value)
		{
			Vector3 item = item3.Item1;
			Vector3 item2 = item3.Item2;
			Vector3 vector = LGIHGEDOHDE(item, GPMJNEKMNGG);
			if (Mathf.Abs(NMKNAJPAIIM.y + vector.y + item2.y * 0.5f - JPJBLCEMMHJ.Value) > 0.1f)
			{
				continue;
			}
			List<(Vector3, Vector3)> hCPEGCJLEOB = new List<(Vector3, Vector3)> { (item, item2) };
			foreach (Vector2Int item4 in FMAEOCPINLB(JCMPGFFGENB, hCPEGCJLEOB, NMKNAJPAIIM, GPMJNEKMNGG))
			{
				if (hashSet.Add(item4))
				{
					list.Add(item4);
				}
			}
		}
		return list;
	}

	private static uint OJDMIHPMFGA(string LOFOELMBDBM)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			return 0u;
		}
		int num = LOFOELMBDBM.LastIndexOf('_');
		if (num < 0 || num >= LOFOELMBDBM.Length - 1)
		{
			return 0u;
		}
		if (!uint.TryParse(LOFOELMBDBM.Substring(num + 1), out var result))
		{
			return 0u;
		}
		return result;
	}

	private void OCJCAMOPJOA(uint FGGOFDJBDKM, OEOHBJGGFKH JCMPGFFGENB, PJOLOJOBHBJ FGBBNAOCOJJ, List<Vector2Int> CGNLLOMBNLC, Vector3 NMKNAJPAIIM, float JPJBLCEMMHJ, uint EJNKFINALPF, string EKIIHHPDCDG)
	{
		var (flag, flag2, hMNKCGEMEOP, aEHJFIKHCDK) = HDOJGLLDBFJ(FGGOFDJBDKM, FGBBNAOCOJJ, CGNLLOMBNLC, NMKNAJPAIIM, FGBBNAOCOJJ.GPMJNEKMNGG, EJNKFINALPF, EKIIHHPDCDG);
		if (!flag)
		{
			Dictionary<Vector2Int, float> dictionary = new Dictionary<Vector2Int, float>();
			foreach (Vector2Int item in CGNLLOMBNLC)
			{
				dictionary.set_Item(item, JPJBLCEMMHJ);
			}
			FFHLPFFKGBN(FGGOFDJBDKM, new List<Vector2Int>(), new List<Vector2Int>(CGNLLOMBNLC), dictionary);
			return;
		}
		INLEHDKDJKJ = EJNKFINALPF;
		if (EJNKFINALPF != 0)
		{
			MIJJBCDJAMC(FGGOFDJBDKM, EJNKFINALPF, out var FGBBNAOCOJJ2);
			if (FGBBNAOCOJJ2 != null)
			{
				HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>(DBENNGEMGGM(JCMPGFFGENB, FGBBNAOCOJJ2.FCPGFIFHLFO, FGBBNAOCOJJ2.NMKNAJPAIIM, FGBBNAOCOJJ2.GPMJNEKMNGG, EKIIHHPDCDG, JPJBLCEMMHJ));
				List<Vector2Int> list = new List<Vector2Int>();
				List<Vector2Int> list2 = new List<Vector2Int>();
				Dictionary<Vector2Int, float> dictionary2 = new Dictionary<Vector2Int, float>();
				Func<uint, bool> cLFHAKLGMDM = OKCHFIEPGON(FGGOFDJBDKM, FGBBNAOCOJJ);
				foreach (Vector2Int item2 in CGNLLOMBNLC)
				{
					dictionary2.set_Item(item2, JPJBLCEMMHJ);
					bool flag3 = JCMPGFFGENB.PGJAFPOIEAG(item2);
					bool flag4 = hashSet.Contains(item2);
					bool flag5 = !JCMPGFFGENB.FHLKDIACLAG(item2, FGBBNAOCOJJ.FGCKOBMEKBH, EJNKFINALPF, hMNKCGEMEOP, aEHJFIKHCDK, cLFHAKLGMDM);
					bool flag6 = !flag2;
					bool flag7 = !JCMPGFFGENB.GPINJKGCFKN(item2);
					if (flag3 & flag4 & flag5 & flag6 & flag7)
					{
						list.Add(item2);
					}
					else
					{
						list2.Add(item2);
					}
				}
				FFHLPFFKGBN(FGGOFDJBDKM, list, list2, dictionary2);
			}
			else
			{
				HAJFNILLIAA(FGGOFDJBDKM);
			}
			return;
		}
		List<Vector2Int> bDFBDEOHGBC;
		List<Vector2Int> bGHHBGOGMBG;
		if (flag2)
		{
			bDFBDEOHGBC = new List<Vector2Int>();
			bGHHBGOGMBG = new List<Vector2Int>(CGNLLOMBNLC);
		}
		else
		{
			(List<Vector2Int> validCells, List<Vector2Int> invalidCells, bool samePlane) tuple2 = GKKDFAACMGA(FGGOFDJBDKM, CGNLLOMBNLC, FGBBNAOCOJJ, hMNKCGEMEOP, aEHJFIKHCDK);
			var (list3, list4, _) = tuple2;
			if (!tuple2.samePlane)
			{
				list3.Clear();
				list4 = new List<Vector2Int>(CGNLLOMBNLC);
			}
			bDFBDEOHGBC = list3;
			bGHHBGOGMBG = list4;
		}
		Dictionary<Vector2Int, float> dictionary3 = new Dictionary<Vector2Int, float>();
		foreach (Vector2Int item3 in CGNLLOMBNLC)
		{
			dictionary3.set_Item(item3, JPJBLCEMMHJ);
		}
		FFHLPFFKGBN(FGGOFDJBDKM, bDFBDEOHGBC, bGHHBGOGMBG, dictionary3);
	}

	private void ENDGNNNKGDF(Dictionary<uint, List<(Vector3, Vector3)>> MFEGNJHOFCM, uint FCPGFIFHLFO, Vector3 MJKKFAGFKPA, int GPMJNEKMNGG, out float PFFIOILDCDB, out float LCHDAMLLOII)
	{
		PFFIOILDCDB = float.MinValue;
		LCHDAMLLOII = float.MaxValue;
		if (!MFEGNJHOFCM.TryGetValue(FCPGFIFHLFO, out var value) || value.Count == 0)
		{
			PFFIOILDCDB = MJKKFAGFKPA.y;
			LCHDAMLLOII = MJKKFAGFKPA.y;
			return;
		}
		foreach (var item3 in value)
		{
			Vector3 item = item3.Item1;
			Vector3 item2 = item3.Item2;
			Vector3 vector = LGIHGEDOHDE(item, GPMJNEKMNGG);
			Vector3 vector2 = MJKKFAGFKPA + vector;
			float num = item2.y / 2f;
			float num2 = vector2.y + num;
			float num3 = vector2.y - num;
			if (num2 > PFFIOILDCDB)
			{
				PFFIOILDCDB = num2;
			}
			if (num3 < LCHDAMLLOII)
			{
				LCHDAMLLOII = num3;
			}
		}
	}

	private int EJEJOOFOBNJ(uint FGGOFDJBDKM)
	{
		int num = 0;
		foreach (PJOLOJOBHBJ item in KDJHGPCBHLB(FGGOFDJBDKM))
		{
			if (item.EMBMPACLNEE)
			{
				num++;
			}
		}
		return num;
	}

	private void KIIPALGAGBO(uint FGGOFDJBDKM, uint FGCIJJMNNPJ = 0u)
	{
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(FGGOFDJBDKM);
		if (oEOHBJGGFKH == null)
		{
			return;
		}
		HashSet<uint> hashSet = null;
		if (FGCIJJMNNPJ != 0)
		{
			hashSet = GMEPIMBOOLN(FGGOFDJBDKM)?.NEBOHADLHOC(FGCIJJMNNPJ) ?? new HashSet<uint> { FGCIJJMNNPJ };
		}
		Dictionary<Vector2Int, float> dictionary = new Dictionary<Vector2Int, float>();
		foreach (PJOLOJOBHBJ item in KDJHGPCBHLB(FGGOFDJBDKM))
		{
			if (item.EMBMPACLNEE && (hashSet == null || !hashSet.Contains(item.FGCKOBMEKBH)))
			{
				if (FNGMDPLCANJ.TryGetValue(item.FCPGFIFHLFO, out List<(Vector3, Vector3)> value))
				{
					MFKCPCEGAJC(oEOHBJGGFKH, item.NMKNAJPAIIM, item.GPMJNEKMNGG, value, dictionary, null);
				}
				if (IDDNDIGPBKA.TryGetValue(item.FCPGFIFHLFO, out List<(Vector3, Vector3, Matrix4x4)> value2))
				{
					EKFMKAGLICB(oEOHBJGGFKH, item.NMKNAJPAIIM, item.GPMJNEKMNGG, value2, dictionary);
				}
			}
		}
		FLBDGGEEHMF.set_Item(FGGOFDJBDKM, (dictionary.Count > 0) ? dictionary : null);
	}

	public IReadOnlyDictionary<uint, AFFKAAPDEDD> JFHLFOGIKPD(uint FGGOFDJBDKM)
	{
		HEEOHINBOOF.TryGetValue(FGGOFDJBDKM, out var value);
		return value;
	}

	private void KAMHFNPIAGN()
	{
		if (HIPOOHAOPAA == null)
		{
			return;
		}
		if (!EBIEOOABMCM)
		{
			HIPOOHAOPAA.BNMIMODLHDJ();
			return;
		}
		uint num = PIEELHAFJED;
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(num);
		if (oEOHBJGGFKH == null)
		{
			return;
		}
		HIPOOHAOPAA.NFPCBJLKFBL = true;
		HIPOOHAOPAA.NJBLMEGDADC = PBINGCFPCND;
		if (PBINGCFPCND)
		{
			if (INEKLLCAHMF.TryGetValue(num, out var value))
			{
				HIPOOHAOPAA.MGIAEPKCEDB(oEOHBJGGFKH.JMMOANKCCOK, oEOHBJGGFKH.EJIPGJNPBFF.x, oEOHBJGGFKH.EJIPGJNPBFF.y, OEOHBJGGFKH.NAHINAHLMEK, Color.green, value, oEOHBJGGFKH.LNJDJOEIKEE);
			}
			IReadOnlyDictionary<uint, AFFKAAPDEDD> readOnlyDictionary = JFHLFOGIKPD(num);
			if (readOnlyDictionary != null)
			{
				foreach (AFFKAAPDEDD value5 in readOnlyDictionary.Values)
				{
					HIPOOHAOPAA.HNLFMLCOPGH(value5.FKJELPKBGIJ, value5.JMMOANKCCOK, value5.EJIPGJNPBFF, OEOHBJGGFKH.NAHINAHLMEK, Color.green, value5.BHENDBGFAAG, Color.red);
				}
			}
			if (oEOHBJGGFKH.BHENDBGFAAG != null)
			{
				foreach (Vector2Int item5 in oEOHBJGGFKH.BHENDBGFAAG)
				{
					GPHIMGNENMO.Clear();
					GPHIMGNENMO.Add(item5);
					float gFNACGMBLFM = KGOJCKKDFGP(num, item5) + 0.01f;
					HIPOOHAOPAA.JLKIOHNNANJ(oEOHBJGGFKH.JMMOANKCCOK, GPHIMGNENMO, OEOHBJGGFKH.NAHINAHLMEK, gFNACGMBLFM, Color.red);
				}
			}
			HashSet<uint> hashSet = BEAEMEGODMJ(num);
			JFFENFMHHMM(num, oEOHBJGGFKH, HIPOOHAOPAA, hashSet);
			{
				foreach (PJOLOJOBHBJ item6 in KDJHGPCBHLB(num))
				{
					if (!item6.EMBMPACLNEE || hashSet.Contains(item6.FGCKOBMEKBH))
					{
						continue;
					}
					if (FNGMDPLCANJ.TryGetValue(item6.FCPGFIFHLFO, out List<(Vector3, Vector3)> value2))
					{
						foreach (var item7 in value2)
						{
							Vector3 item = item7.Item1;
							Vector3 item2 = item7.Item2;
							List<(Vector3, Vector3)> hCPEGCJLEOB = new List<(Vector3, Vector3)> { (item, item2) };
							List<Vector2Int> list = FMAEOCPINLB(oEOHBJGGFKH, hCPEGCJLEOB, item6.NMKNAJPAIIM, item6.GPMJNEKMNGG);
							if (list.Count != 0)
							{
								Vector3 vector = LGIHGEDOHDE(item, item6.GPMJNEKMNGG);
								float gFNACGMBLFM2 = item6.NMKNAJPAIIM.y + vector.y + item2.y / 2f;
								HIPOOHAOPAA.JLKIOHNNANJ(oEOHBJGGFKH.JMMOANKCCOK, list, OEOHBJGGFKH.NAHINAHLMEK, gFNACGMBLFM2, Color.cyan);
							}
						}
					}
					if (EBFCADANPGK.TryGetValue(item6.FCPGFIFHLFO, out List<(Vector3, Vector3)> value3))
					{
						foreach (var item8 in value3)
						{
							Vector3 item3 = item8.Item1;
							Vector3 item4 = item8.Item2;
							List<(Vector3, Vector3)> hCPEGCJLEOB2 = new List<(Vector3, Vector3)> { (item3, item4) };
							List<Vector2Int> list2 = FMAEOCPINLB(oEOHBJGGFKH, hCPEGCJLEOB2, item6.NMKNAJPAIIM, item6.GPMJNEKMNGG);
							if (list2.Count != 0)
							{
								Vector3 vector2 = LGIHGEDOHDE(item3, item6.GPMJNEKMNGG);
								float gFNACGMBLFM3 = item6.NMKNAJPAIIM.y + vector2.y + item4.y / 2f;
								HIPOOHAOPAA.JLKIOHNNANJ(oEOHBJGGFKH.JMMOANKCCOK, list2, OEOHBJGGFKH.NAHINAHLMEK, gFNACGMBLFM3, Color.yellow);
							}
						}
					}
					if (!IDDNDIGPBKA.TryGetValue(item6.FCPGFIFHLFO, out List<(Vector3, Vector3, Matrix4x4)> value4))
					{
						continue;
					}
					float num2 = OEOHBJGGFKH.NAHINAHLMEK * 0.5f;
					List<Vector2Int> list3 = new List<Vector2Int>(1) { Vector2Int.zero };
					List<Vector2Int> list4 = new List<Vector2Int>();
					foreach (var (kHILNMLJJBN, kNDIDKCCPCJ, jMPNJBLDDMC) in value4)
					{
						if (!IKDILBEDJLM(item6.NMKNAJPAIIM, item6.GPMJNEKMNGG, kHILNMLJJBN, kNDIDKCCPCJ, jMPNJBLDDMC, KKBGODCHDNP: true, out var NEJOGHFLELD, out var FLCHFMLAKHE, out var IDFFHLDMBCL, out var DHJCDCCAMOA, out var MMDAOCFNNBE, out var GLNHIDAOGFN))
						{
							continue;
						}
						MGNHHCGFIGF(oEOHBJGGFKH, IDFFHLDMBCL, DHJCDCCAMOA, MMDAOCFNNBE, GLNHIDAOGFN, list4);
						foreach (Vector2Int item9 in list4)
						{
							Vector3 vector3 = oEOHBJGGFKH.ECODGCKNFCL(item9);
							float num3 = vector3.x + num2;
							float num4 = vector3.z + num2;
							if (AAMIFAPCCIB(num3, num4, IDFFHLDMBCL, DHJCDCCAMOA, MMDAOCFNNBE, GLNHIDAOGFN) && KKGFGPADBNN(NEJOGHFLELD, FLCHFMLAKHE, num3, num4, out var BOMFNOBHNJA))
							{
								list3.set_Item(0, item9);
								HIPOOHAOPAA.JLKIOHNNANJ(oEOHBJGGFKH.JMMOANKCCOK, list3, OEOHBJGGFKH.NAHINAHLMEK, BOMFNOBHNJA, Color.magenta);
							}
						}
					}
				}
				return;
			}
		}
		HIPOOHAOPAA.BMGILNMDLDM();
		HIPOOHAOPAA.HABAIEHCGBL();
		HIPOOHAOPAA.NDKFIFFLFEE();
	}

	private float AIMEEJPMCMM()
	{
		return FIKODBJHGOF(PIEELHAFJED)?.JMMOANKCCOK.y ?? 0f;
	}

	private static void PCIENELLBEA(float NHENLLJEMLJ, float LHMIEBBDLPL, Vector3 GIEMMNCDJGJ, Vector3 DPBPJPFBNLN, ref bool GBDHKHJAKJH, ref bool LBPLBIPCDML)
	{
		float num = (DPBPJPFBNLN.x - GIEMMNCDJGJ.x) * (LHMIEBBDLPL - GIEMMNCDJGJ.z) - (DPBPJPFBNLN.z - GIEMMNCDJGJ.z) * (NHENLLJEMLJ - GIEMMNCDJGJ.x);
		if (num > 1E-05f)
		{
			LBPLBIPCDML = false;
		}
		if (num < -1E-05f)
		{
			GBDHKHJAKJH = false;
		}
	}

	public bool MIJJBCDJAMC(uint FGGOFDJBDKM, uint FGCKOBMEKBH, out PJOLOJOBHBJ FGBBNAOCOJJ)
	{
		if (EFKECIKECGC.TryGetValue(FGGOFDJBDKM, out var value))
		{
			return value.TryGetValue(FGCKOBMEKBH, out FGBBNAOCOJJ);
		}
		FGBBNAOCOJJ = null;
		return false;
	}

	private static bool JFOMOMKEIBN(List<Vector2Int> ACCGGGPIHAM, List<Vector2Int> FMDHHEJLPML)
	{
		if (ACCGGGPIHAM == null || FMDHHEJLPML == null)
		{
			return false;
		}
		if (ACCGGGPIHAM.Count != FMDHHEJLPML.Count)
		{
			return false;
		}
		for (int i = 0; i < ACCGGGPIHAM.Count; i++)
		{
			if (ACCGGGPIHAM.get_Item(i) != FMDHHEJLPML.get_Item(i))
			{
				return false;
			}
		}
		return true;
	}

	private static List<Vector2Int> PFMHGDMGOLK(AFFKAAPDEDD IHOACKPBDOB, BoxCollider PEOMDIHIEGP)
	{
		List<Vector2Int> list = new List<Vector2Int>();
		Vector3 center = PEOMDIHIEGP.center;
		Vector3 size = PEOMDIHIEGP.size;
		Transform transform = PEOMDIHIEGP.transform;
		Vector3 vector = IHOACKPBDOB.JMMOANKCCOK;
		Vector3 rhs = IHOACKPBDOB.BPCFJMHHOME;
		Vector3 rhs2 = IHOACKPBDOB.OFCFCINJNFK;
		float nAHINAHLMEK = OEOHBJGGFKH.NAHINAHLMEK;
		List<Vector2> list2 = new List<Vector2>(8);
		float num = float.MaxValue;
		float num2 = float.MinValue;
		float num3 = float.MaxValue;
		float num4 = float.MinValue;
		for (int i = -1; i <= 1; i += 2)
		{
			for (int j = -1; j <= 1; j += 2)
			{
				for (int k = -1; k <= 1; k += 2)
				{
					Vector3 lhs = transform.TransformPoint(center + new Vector3(size.x * 0.5f * (float)i, size.y * 0.5f * (float)j, size.z * 0.5f * (float)k)) - vector;
					float num5 = Vector3.Dot(lhs, rhs);
					float num6 = Vector3.Dot(lhs, rhs2);
					list2.Add(new Vector2(num5, num6));
					if (num5 < num)
					{
						num = num5;
					}
					if (num5 > num2)
					{
						num2 = num5;
					}
					if (num6 < num3)
					{
						num3 = num6;
					}
					if (num6 > num4)
					{
						num4 = num6;
					}
				}
			}
		}
		List<Vector2> list3 = GOBPINOHCEA(list2);
		int num7 = Mathf.FloorToInt(num / nAHINAHLMEK + 0.0001f);
		int num8 = Mathf.CeilToInt(num2 / nAHINAHLMEK - 0.0001f) - 1;
		int num9 = Mathf.FloorToInt(num3 / nAHINAHLMEK + 0.0001f);
		int num10 = Mathf.CeilToInt(num4 / nAHINAHLMEK - 0.0001f) - 1;
		for (int l = num7; l <= num8; l++)
		{
			for (int m = num9; m <= num10; m++)
			{
				float num11 = (float)l * nAHINAHLMEK;
				float num12 = (float)m * nAHINAHLMEK;
				if ((list3.Count < 3) ? IJLPCIKAINA(num11, num12, num11 + nAHINAHLMEK, num12 + nAHINAHLMEK, num, num3, num2, num4, nAHINAHLMEK, 0f) : OLHCLHOIJBB(list3, num11, num12, num11 + nAHINAHLMEK, num12 + nAHINAHLMEK))
				{
					list.Add(new Vector2Int(l, m));
				}
			}
		}
		return list;
	}

	public bool FHBLCJGIGMF(uint FGGOFDJBDKM)
	{
		return PAIMPECKCHM.ContainsKey(FGGOFDJBDKM);
	}

	public static IDPELMDLEKL FBNEDHCJPGN(HGOCGFLJGEH FMIMJPGEAEL)
	{
		IDPELMDLEKL iDPELMDLEKL = new IDPELMDLEKL
		{
			PLEEDILDINE = PPJPNGAGGNA(FMIMJPGEAEL.CKCAOMJBIKB.x, FMIMJPGEAEL.CKCAOMJBIKB.y, FMIMJPGEAEL.GPMJNEKMNGG, FMIMJPGEAEL.IOFIAEPHKGL),
			AOHJHBNOAIM = FMIMJPGEAEL.IIDLNHFNHMB,
			MFIOLNEKLBA = FMIMJPGEAEL.MDCJADGDMAD
		};
		if (FMIMJPGEAEL.NOBEINPNNLE != 0 || FMIMJPGEAEL.DMNBBFLEDNA != 0)
		{
			if (FMIMJPGEAEL.DMNBBFLEDNA != 0)
			{
				iDPELMDLEKL.NLCEOGLCJCH = ELHLBADIADN.MayMagnet;
				iDPELMDLEKL.GAGOFEBALGB = new IDPELMDLEKL.MOAJAJNHDAJ.GGDGEIAABBI
				{
					ACIBPBNJPFD = FMIMJPGEAEL.DMNBBFLEDNA
				};
			}
			else
			{
				iDPELMDLEKL.NLCEOGLCJCH = ELHLBADIADN.Magnet;
				iDPELMDLEKL.FLCNJMLKNBP = new IDPELMDLEKL.MOAJAJNHDAJ.FEJOGPDJJGB
				{
					BHKLIAFGFBL = FMIMJPGEAEL.NOBEINPNNLE
				};
			}
		}
		else if (FMIMJPGEAEL.DIFPDBHBDAA != 0 || FMIMJPGEAEL.ALOAMFEFOGN != 0)
		{
			if (FMIMJPGEAEL.ALOAMFEFOGN != 0)
			{
				iDPELMDLEKL.NLCEOGLCJCH = ELHLBADIADN.WhiteHandmade;
				iDPELMDLEKL.ABAMODMLFOF = new IDPELMDLEKL.MOAJAJNHDAJ.HENHBNLODJL
				{
					ACIBPBNJPFD = FMIMJPGEAEL.ALOAMFEFOGN
				};
			}
			else
			{
				iDPELMDLEKL.NLCEOGLCJCH = ELHLBADIADN.Handmade;
				iDPELMDLEKL.ONGIJBPKOLF = new IDPELMDLEKL.MOAJAJNHDAJ.FHNJGMNJNPD
				{
					GCOIMLPPGIH = FMIMJPGEAEL.DIFPDBHBDAA
				};
			}
		}
		else
		{
			iDPELMDLEKL.NLCEOGLCJCH = ELHLBADIADN.Furiture;
			iDPELMDLEKL.HFJNDOENKJK = new IDPELMDLEKL.MOAJAJNHDAJ.GFEAFOGAONO
			{
				IPHJHNCCIPG = FMIMJPGEAEL.FCPGFIFHLFO,
				CBNANIEIDMO = FMIMJPGEAEL.ANMNDKFBGLL
			};
		}
		return iDPELMDLEKL;
	}

	private static void MGNHHCGFIGF(OEOHBJGGFKH JCMPGFFGENB, Vector3 IDFFHLDMBCL, Vector3 DHJCDCCAMOA, Vector3 MMDAOCFNNBE, Vector3 GLNHIDAOGFN, List<Vector2Int> OAKHPJHMNBI)
	{
		OAKHPJHMNBI.Clear();
		HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
		float nAHINAHLMEK = OEOHBJGGFKH.NAHINAHLMEK;
		float x = JCMPGFFGENB.JMMOANKCCOK.x;
		float z = JCMPGFFGENB.JMMOANKCCOK.z;
		float num = Mathf.Min(Mathf.Min(IDFFHLDMBCL.x, DHJCDCCAMOA.x), Mathf.Min(MMDAOCFNNBE.x, GLNHIDAOGFN.x));
		float num2 = Mathf.Max(Mathf.Max(IDFFHLDMBCL.x, DHJCDCCAMOA.x), Mathf.Max(MMDAOCFNNBE.x, GLNHIDAOGFN.x));
		float num3 = Mathf.Min(Mathf.Min(IDFFHLDMBCL.z, DHJCDCCAMOA.z), Mathf.Min(MMDAOCFNNBE.z, GLNHIDAOGFN.z));
		float num4 = Mathf.Max(Mathf.Max(IDFFHLDMBCL.z, DHJCDCCAMOA.z), Mathf.Max(MMDAOCFNNBE.z, GLNHIDAOGFN.z));
		float num5 = num - x;
		float num6 = num2 - x;
		float num7 = num3 - z;
		float num8 = num4 - z;
		int num9 = Mathf.FloorToInt(num5 / nAHINAHLMEK + 0.0001f);
		int num10 = Mathf.CeilToInt(num6 / nAHINAHLMEK - 0.0001f) - 1;
		int num11 = Mathf.FloorToInt(num7 / nAHINAHLMEK + 0.0001f);
		int num12 = Mathf.CeilToInt(num8 / nAHINAHLMEK - 0.0001f) - 1;
		for (int i = num9; i <= num10; i++)
		{
			for (int j = num11; j <= num12; j++)
			{
				float num13 = (float)i * nAHINAHLMEK;
				float num14 = (float)j * nAHINAHLMEK;
				if (IJLPCIKAINA(num13, num14, num13 + nAHINAHLMEK, num14 + nAHINAHLMEK, num5, num7, num6, num8, nAHINAHLMEK))
				{
					hashSet.Add(new Vector2Int(i, j));
				}
			}
		}
		foreach (Vector2Int item in hashSet)
		{
			OAKHPJHMNBI.Add(item);
		}
	}

	private static Transform LDBEAPOOFOM(GameObject PJIBLJBPEAO)
	{
		Transform transform = PJIBLJBPEAO.transform.Find("[EdgeColliders]");
		if (transform == null)
		{
			GameObject gameObject = new GameObject("[EdgeColliders]");
			gameObject.transform.SetParent(PJIBLJBPEAO.transform);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localScale = Vector3.one;
			gameObject.layer = NACKOCGAGBE.KFEPNBEHGIC;
			transform = gameObject.transform;
		}
		return transform;
	}

	public static (int gridX, int gridZ, int rotationY, uint wallId) KDJBPEBBJKF(uint HKFBJEGBBKO)
	{
		uint item = HKFBJEGBBKO & 0x3FF;
		int item2 = (int)((HKFBJEGBBKO >> 10) & 0x3FF);
		uint num = (HKFBJEGBBKO >> 20) & 0x7F;
		uint item3 = (HKFBJEGBBKO >> 27) & 0x1F;
		int gPMJNEKMNGG = (int)(num * 3);
		gPMJNEKMNGG = ODFPBAOGLBG(gPMJNEKMNGG);
		return (gridX: (int)item, gridZ: item2, rotationY: gPMJNEKMNGG, wallId: item3);
	}

	public int CPADODAAEEB(uint FGGOFDJBDKM, uint FCPGFIFHLFO)
	{
		int num = 0;
		foreach (PJOLOJOBHBJ item in KDJHGPCBHLB(FGGOFDJBDKM))
		{
			if (item.EMBMPACLNEE && item.FCPGFIFHLFO == FCPGFIFHLFO)
			{
				num++;
			}
		}
		return num;
	}

	private (bool valid, List<Vector2Int> validCells, List<Vector2Int> invalidCells) OFNGPGDNBOB(uint FGGOFDJBDKM, PJOLOJOBHBJ FGBBNAOCOJJ, AFFKAAPDEDD IHOACKPBDOB, List<Vector2Int> CGNLLOMBNLC, Vector3 MJKKFAGFKPA, int JJGGIBBNKMB)
	{
		List<Vector2Int> list = new List<Vector2Int>();
		List<Vector2Int> list2 = new List<Vector2Int>();
		Quaternion iIPIOOOFEIJ = IHOACKPBDOB.FKJELPKBGIJ * Quaternion.Euler(0f, 0f, JJGGIBBNKMB);
		bool flag = PGECOFJOKDH(FGGOFDJBDKM, FGBBNAOCOJJ, MJKKFAGFKPA, iIPIOOOFEIJ);
		HashSet<Vector2Int> hashSet = IHOACKPBDOB.KEBEACIBPEA(CGNLLOMBNLC, FGBBNAOCOJJ.FGCKOBMEKBH);
		bool flag2 = flag;
		if (!flag2)
		{
			foreach (Vector2Int item in CGNLLOMBNLC)
			{
				if (!IHOACKPBDOB.PGJAFPOIEAG(item) || hashSet.Contains(item) || IHOACKPBDOB.GPINJKGCFKN(item))
				{
					flag2 = true;
					break;
				}
			}
		}
		if (CGNLLOMBNLC.Count > 0 && !flag2)
		{
			list.AddRange(CGNLLOMBNLC);
		}
		else
		{
			list2.AddRange(CGNLLOMBNLC);
		}
		return (valid: CGNLLOMBNLC.Count > 0 && !flag2, validCells: list, invalidCells: list2);
	}

	private void FHAEDDGDNME(uint FGGOFDJBDKM, List<Vector2Int> CGNLLOMBNLC, PJOLOJOBHBJ FGBBNAOCOJJ, Vector3 MJKKFAGFKPA, int GPMJNEKMNGG, Dictionary<Vector2Int, HashSet<uint>> AEHJFIKHCDK)
	{
		if (AEHJFIKHCDK == null || CGNLLOMBNLC == null || CGNLLOMBNLC.Count == 0 || !LLNIIKDCPPD.ContainsKey(FGBBNAOCOJJ.FCPGFIFHLFO))
		{
			return;
		}
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(FGGOFDJBDKM);
		if (oEOHBJGGFKH == null)
		{
			return;
		}
		HashSet<Vector2Int> hashSet = KNILDBGBLFI(oEOHBJGGFKH, FGBBNAOCOJJ.FCPGFIFHLFO, MJKKFAGFKPA, GPMJNEKMNGG);
		if (hashSet.Count == 0)
		{
			return;
		}
		foreach (Vector2Int item in CGNLLOMBNLC)
		{
			if (!hashSet.Contains(item))
			{
				continue;
			}
			IReadOnlyCollection<uint> readOnlyCollection = oEOHBJGGFKH.IGALNINIBBD(item);
			if (readOnlyCollection == null || readOnlyCollection.Count == 0)
			{
				continue;
			}
			if (!AEHJFIKHCDK.TryGetValue(item, out var value))
			{
				value = new HashSet<uint>();
				AEHJFIKHCDK.set_Item(item, value);
			}
			foreach (uint item2 in readOnlyCollection)
			{
				if (item2 != FGBBNAOCOJJ.FGCKOBMEKBH && MIJJBCDJAMC(FGGOFDJBDKM, item2, out var FGBBNAOCOJJ2) && FGBBNAOCOJJ2 != null && BLFOEJILJML.AHIKBHGHAMB(FGBBNAOCOJJ, FGBBNAOCOJJ2))
				{
					value.Add(item2);
				}
			}
		}
	}

	private Vector3 OKCGLIACPLG(Vector3 CLCCKHCNGFP, RaycastHit HCAMKFEPJJI)
	{
		if (HCAMKFEPJJI.collider != null)
		{
			return CLCCKHCNGFP;
		}
		Vector3 normal = HCAMKFEPJJI.normal;
		normal.y = 0f;
		if (normal.sqrMagnitude <= 1E-05f)
		{
			return CLCCKHCNGFP;
		}
		normal.Normalize();
		Vector3 vector = new Vector3(CLCCKHCNGFP.x, 0f, CLCCKHCNGFP.z);
		return vector - Vector3.Project(vector, normal);
	}

	private List<(Vector3, Vector3)> DEHMLEBNDGM(uint FCPGFIFHLFO)
	{
		LLBKNFMLBBO.Clear();
		if (FNGMDPLCANJ.TryGetValue(FCPGFIFHLFO, out List<(Vector3, Vector3)> value))
		{
			LLBKNFMLBBO.AddRange(value);
		}
		if (EBFCADANPGK.TryGetValue(FCPGFIFHLFO, out List<(Vector3, Vector3)> value2))
		{
			LLBKNFMLBBO.AddRange(value2);
		}
		return LLBKNFMLBBO;
	}

	private void PPFEDCHKAEK(bool DOPNDNCHIAB)
	{
		if (LDAJEIHECAE == 0)
		{
			return;
		}
		uint fGGOFDJBDKM = PIEELHAFJED;
		MIJJBCDJAMC(fGGOFDJBDKM, LDAJEIHECAE, out var FGBBNAOCOJJ);
		if (FGBBNAOCOJJ == null)
		{
			return;
		}
		NJACMCMNJEO(FGBBNAOCOJJ, !DOPNDNCHIAB);
		KLLDMIMADFA kLLDMIMADFA = GMEPIMBOOLN(fGGOFDJBDKM);
		if (kLLDMIMADFA == null)
		{
			return;
		}
		foreach (uint item in kLLDMIMADFA.NEBOHADLHOC(LDAJEIHECAE))
		{
			if (item != LDAJEIHECAE)
			{
				MIJJBCDJAMC(fGGOFDJBDKM, item, out var FGBBNAOCOJJ2);
				if (FGBBNAOCOJJ2 != null)
				{
					NJACMCMNJEO(FGBBNAOCOJJ2, !DOPNDNCHIAB);
				}
			}
		}
	}

	private void KDMLGFIFMBL(uint FGGOFDJBDKM, List<BoxCollider> BMJKAOIDCPA, List<BoxCollider> CPOANGDHHJB)
	{
		Dictionary<uint, AFFKAAPDEDD> dictionary = new Dictionary<uint, AFFKAAPDEDD>();
		if (BMJKAOIDCPA != null)
		{
			foreach (BoxCollider item in BMJKAOIDCPA)
			{
				if (item == null)
				{
					continue;
				}
				uint num = OJDMIHPMFGA(item.gameObject.name);
				if (num == 0)
				{
					LoggerHelper.Error("[LobbyEdit] 墙面碰撞体命名无法解析 wallId，已跳过：" + item.gameObject.name);
					continue;
				}
				if (dictionary.ContainsKey(num))
				{
					LoggerHelper.Error($"[LobbyEdit] 重复的墙面 wallId={num}，已跳过后者：{item.gameObject.name}");
					continue;
				}
				AFFKAAPDEDD aFFKAAPDEDD = DKLMKCMHPGP(item, num);
				if (aFFKAAPDEDD != null)
				{
					dictionary.set_Item(num, aFFKAAPDEDD);
				}
			}
		}
		HEEOHINBOOF.set_Item(FGGOFDJBDKM, dictionary);
		if (CPOANGDHHJB != null && CPOANGDHHJB.Count > 0)
		{
			foreach (BoxCollider item2 in CPOANGDHHJB)
			{
				if (item2 == null)
				{
					continue;
				}
				uint num2 = OJDMIHPMFGA(item2.gameObject.name);
				if (num2 != 0 && dictionary.TryGetValue(num2, out var value) && value != null)
				{
					List<Vector2Int> list = PFMHGDMGOLK(value, item2);
					if (list.Count > 0)
					{
						value.NEFGNEKFKPH(list);
					}
				}
			}
		}
		LoggerHelper.Info($"[LobbyEdit] 房间 {FGGOFDJBDKM} 墙面网格初始化完成，共 {dictionary.Count} 面可放置墙");
	}

	public void GOGGOFFBCEM(bool PLIBKCEDOMA = true)
	{
		if (!EBIEOOABMCM)
		{
			return;
		}
		if (MABNPLEAKPK)
		{
			if (!PLIBKCEDOMA)
			{
				OMKDCEKDPNK = true;
			}
		}
		else if (PLIBKCEDOMA)
		{
			MGIOJLDDMJB();
		}
		else
		{
			LAIOBHLENIB(AIDNDBJEMIK: false, PIEELHAFJED);
		}
	}

	private HashSet<uint> FENBJONMKCA(uint FGGOFDJBDKM, uint FCPGFIFHLFO, Vector3 NMKNAJPAIIM, int GPMJNEKMNGG, uint FGCIJJMNNPJ)
	{
		if (!HLBIHGJDJOE(FCPGFIFHLFO))
		{
			return new HashSet<uint>();
		}
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(FGGOFDJBDKM);
		if (oEOHBJGGFKH == null)
		{
			return new HashSet<uint>();
		}
		HashSet<Vector2Int> oAALBPAJCIM = new HashSet<Vector2Int>(OAKNOFCHPJN(oEOHBJGGFKH, FCPGFIFHLFO, NMKNAJPAIIM, GPMJNEKMNGG));
		return IFAIBJKBEAL(FGGOFDJBDKM, oAALBPAJCIM, FGCIJJMNNPJ);
	}

	public void NGBFBDFHFKG()
	{
		foreach (KeyValuePair<uint, List<PJOLOJOBHBJ>> item in GMGJGICNBJH)
		{
			uint key = item.Key;
			bool flag = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.KIAFHMOCHGL(key);
			foreach (PJOLOJOBHBJ item2 in item.Value)
			{
				if (item2.MMNLLHAPPOH != null)
				{
					item2.MMNLLHAPPOH.KJKHOEOBEPE(flag && BEKOKNFLFAP(item2));
				}
			}
		}
	}

	private static Transform PGHCFFBAEOI(GameObject GPILDGNGHBE)
	{
		Transform transform = GPILDGNGHBE.transform.Find("[SceneEdgeColliders]");
		if (transform == null)
		{
			GameObject gameObject = new GameObject("[SceneEdgeColliders]");
			gameObject.transform.SetParent(GPILDGNGHBE.transform);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localScale = Vector3.one;
			gameObject.layer = NACKOCGAGBE.KFEPNBEHGIC;
			transform = gameObject.transform;
		}
		return transform;
	}

	public bool FMLACKCNCPM(uint FCPGFIFHLFO)
	{
		LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(FCPGFIFHLFO);
		if (dataById == null)
		{
			return false;
		}
		LCGEBHBODNI lCGEBHBODNI = AKAONGMGPAB(PIEELHAFJED);
		if (lCGEBHBODNI == null)
		{
			return true;
		}
		uint lCFFDOIJLOM = PHKJMGHOLCD(dataById);
		int gPBFNMIBNGM = CCDLKBCPGPE(PIEELHAFJED, lCFFDOIJLOM);
		return lCGEBHBODNI.CKKAJFLFFAP(lCFFDOIJLOM, gPBFNMIBNGM);
	}

	private void IMLNKILGOGO(uint FGGOFDJBDKM, List<(FLCNCCAKGDM box, int sourceIndex)> HLCHFNAGENN)
	{
		GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr?.KGBAPEODOEK(FGGOFDJBDKM);
		if (gameObject == null)
		{
			return;
		}
		OJKNPMHFBIL(gameObject);
		if (HLCHFNAGENN == null || HLCHFNAGENN.Count == 0)
		{
			return;
		}
		Transform parent = PGHCFFBAEOI(gameObject);
		foreach (var item2 in HLCHFNAGENN)
		{
			FLCNCCAKGDM item = item2.box;
			if (item.AFFJPPPMDLD)
			{
				Vector3 size = item.OCIPEFDNGOB;
				if (!(size.x < 0.001f) && !(size.y < 0.001f) && !(size.z < 0.001f))
				{
					GameObject gameObject2 = new GameObject("SceneEdgeCollider");
					gameObject2.transform.SetParent(parent);
					gameObject2.transform.localPosition = item.LLNFIDOBHCG;
					gameObject2.transform.localRotation = Quaternion.identity;
					gameObject2.transform.localScale = Vector3.one;
					gameObject2.layer = NACKOCGAGBE.KFEPNBEHGIC;
					BoxCollider boxCollider = gameObject2.AddComponent<BoxCollider>();
					boxCollider.center = Vector3.zero;
					boxCollider.size = size;
				}
			}
		}
	}

	private static bool IJLPCIKAINA(float MFNHCDPOJEF, float FAEIJDNBMIJ, float AIDDCCNDDOM, float FNPIKJJFPFK, float AFBHENJHHNF, float JGMNGHMOMJM, float LMENAFJAEOG, float HFPKHIMDAPH, float GNPBLFGJKDM, float LIDANIJKCKD = 0.1f)
	{
		float num = Math.Max(0f, Math.Min(AIDDCCNDDOM, LMENAFJAEOG) - Math.Max(MFNHCDPOJEF, AFBHENJHHNF));
		float num2 = Math.Max(0f, Math.Min(FNPIKJJFPFK, HFPKHIMDAPH) - Math.Max(FAEIJDNBMIJ, JGMNGHMOMJM));
		float num3 = num * num2;
		if (LIDANIJKCKD <= 0f)
		{
			return num3 > 0f;
		}
		float num4 = GNPBLFGJKDM * GNPBLFGJKDM;
		return num3 >= num4 * LIDANIJKCKD;
	}

	private bool IMFJBJMAPKC(Ray PFBDLDGDKLI, out RaycastHit PLDNADKNAIA)
	{
		PLDNADKNAIA = default;
		Vector3 direction = PFBDLDGDKLI.direction;
		if (Mathf.Abs(direction.y) < 1E-05f)
		{
			return false;
		}
		float num = (AIMEEJPMCMM() - PFBDLDGDKLI.origin.y) / direction.y;
		if (num < 0f)
		{
			return false;
		}
		PLDNADKNAIA = new RaycastHit
		{
			point = PFBDLDGDKLI.origin + direction * num,
			normal = Vector3.up,
			distance = num
		};
		return true;
	}

	private HashSet<Vector2Int> KNILDBGBLFI(OEOHBJGGFKH JCMPGFFGENB, uint FCPGFIFHLFO, Vector3 NMKNAJPAIIM, int GPMJNEKMNGG)
	{
		HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
		if (!LLNIIKDCPPD.TryGetValue(FCPGFIFHLFO, out List<(Vector3, Vector3)> value) || value.Count == 0)
		{
			return hashSet;
		}
		float lIDANIJKCKD = ((FCPGFIFHLFO >= 10000000) ? 0f : 0.1f);
		foreach (Vector2Int item in FMAEOCPINLB(JCMPGFFGENB, value, NMKNAJPAIIM, GPMJNEKMNGG, lIDANIJKCKD))
		{
			hashSet.Add(item);
		}
		return hashSet;
	}

	private Dictionary<Vector2Int, float> NGMLICPJDKO(OEOHBJGGFKH JCMPGFFGENB, uint FGGOFDJBDKM, uint FGCKOBMEKBH, uint FCPGFIFHLFO, Vector3 MJKKFAGFKPA, int GPMJNEKMNGG)
	{
		Dictionary<Vector2Int, float> dictionary = new Dictionary<Vector2Int, float>();
		if (IHLJLCDMAGC.TryGetValue(FCPGFIFHLFO, out List<(Vector3, Vector3)> value))
		{
			MFKCPCEGAJC(JCMPGFFGENB, MJKKFAGFKPA, GPMJNEKMNGG, value, null, dictionary);
		}
		foreach (uint item in GMEPIMBOOLN(FGGOFDJBDKM)?.NEBOHADLHOC(FGCKOBMEKBH) ?? new HashSet<uint>())
		{
			if (item != FGCKOBMEKBH)
			{
				MIJJBCDJAMC(FGGOFDJBDKM, item, out var FGBBNAOCOJJ);
				if (FGBBNAOCOJJ != null && IHLJLCDMAGC.TryGetValue(FGBBNAOCOJJ.FCPGFIFHLFO, out List<(Vector3, Vector3)> value2))
				{
					MFKCPCEGAJC(JCMPGFFGENB, FGBBNAOCOJJ.NMKNAJPAIIM, FGBBNAOCOJJ.GPMJNEKMNGG, value2, null, dictionary);
				}
			}
		}
		return dictionary;
	}

	private HashSet<uint> EFIHMLDBAHA(uint FGGOFDJBDKM, HashSet<Vector2Int> IOHNFOMBAMC, uint FGCIJJMNNPJ, Func<OEOHBJGGFKH, PJOLOJOBHBJ, List<Vector2Int>> JIFAALHAAPH)
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(FGGOFDJBDKM);
		if (oEOHBJGGFKH == null)
		{
			return hashSet;
		}
		foreach (PJOLOJOBHBJ item in KDJHGPCBHLB(FGGOFDJBDKM))
		{
			if (item.FGCKOBMEKBH == FGCIJJMNNPJ || !item.EMBMPACLNEE)
			{
				continue;
			}
			List<Vector2Int> list = JIFAALHAAPH(oEOHBJGGFKH, item);
			if (list.Count == 0)
			{
				continue;
			}
			foreach (Vector2Int item2 in list)
			{
				if (IOHNFOMBAMC.Contains(item2))
				{
					hashSet.Add(item.FGCKOBMEKBH);
					break;
				}
			}
		}
		return hashSet;
	}

	private void ANINNJHFKPP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((uint)DKMPBDOFJNA.NGKDJOAJPGD == PIEELHAFJED)
		{
			ABLGEEGDFHK();
		}
	}

	private void LPGELACICNH(uint FGGOFDJBDKM, AFFKAAPDEDD IHOACKPBDOB, PJOLOJOBHBJ FGBBNAOCOJJ)
	{
		if (IHOACKPBDOB != null && FGBBNAOCOJJ != null && FGBBNAOCOJJ.EMBMPACLNEE)
		{
			(bool valid, List<Vector2Int> validCells, List<Vector2Int> invalidCells) tuple = OFNGPGDNBOB(FGGOFDJBDKM, FGBBNAOCOJJ, IHOACKPBDOB, AJGHBNAHEMP = FDDKFMBCJDH(IHOACKPBDOB, FGBBNAOCOJJ.FCPGFIFHLFO, FGBBNAOCOJJ.NMKNAJPAIIM, FGBBNAOCOJJ.GPMJNEKMNGG), FGBBNAOCOJJ.NMKNAJPAIIM, FGBBNAOCOJJ.GPMJNEKMNGG);
			List<Vector2Int> item = tuple.validCells;
			List<Vector2Int> item2 = tuple.invalidCells;
			JCOJELDNILL(FGGOFDJBDKM, IHOACKPBDOB, item, item2);
		}
	}

	private HashSet<uint> PKPDPLPPOGK(uint FGGOFDJBDKM, HashSet<Vector2Int> IOHNFOMBAMC, uint FGCIJJMNNPJ)
	{
		return EFIHMLDBAHA(FGGOFDJBDKM, IOHNFOMBAMC, FGCIJJMNNPJ, (OEOHBJGGFKH JCMPGFFGENB, PJOLOJOBHBJ PDHMIFOADMN) =>
		{
			List<Vector2Int> list = new List<Vector2Int>();
			if (CLDDMALOPNE(PDHMIFOADMN.FCPGFIFHLFO))
			{
				list.AddRange(AGMJKAMCOGM(JCMPGFFGENB, PDHMIFOADMN.FCPGFIFHLFO, PDHMIFOADMN.NMKNAJPAIIM, PDHMIFOADMN.GPMJNEKMNGG));
			}
			if (PLPCOGANDBI(PDHMIFOADMN.FCPGFIFHLFO))
			{
				list.AddRange(APCOGAEKFFN(JCMPGFFGENB, PDHMIFOADMN.FCPGFIFHLFO, PDHMIFOADMN.NMKNAJPAIIM, PDHMIFOADMN.GPMJNEKMNGG));
			}
			return list;
		});
	}

	private bool BEKOKNFLFAP(PJOLOJOBHBJ FGBBNAOCOJJ)
	{
		if (DDJHAHIEMIB == 0 || FGBBNAOCOJJ.FGGOFDJBDKM != NJJKDANACJE)
		{
			return true;
		}
		if (FGBBNAOCOJJ.EMNLNGLKPEI && FGBBNAOCOJJ.IOFIAEPHKGL == DDJHAHIEMIB)
		{
			return true;
		}
		if (EBIEOOABMCM)
		{
			return DJCOJFEEDGA(FGBBNAOCOJJ.FGCKOBMEKBH);
		}
		return false;
	}

	private bool NFNFKPJGFBN(uint FGGOFDJBDKM, out OEOHBJGGFKH JCMPGFFGENB)
	{
		JCMPGFFGENB = null;
		GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr?.KGBAPEODOEK(FGGOFDJBDKM);
		if (gameObject == null)
		{
			return false;
		}
		BoxCollider[] componentsInChildren = gameObject.GetComponentsInChildren<BoxCollider>();
		if (componentsInChildren == null || componentsInChildren.Length == 0)
		{
			return false;
		}
		int mGNENLOPPMO = NACKOCGAGBE.MGNENLOPPMO;
		int kFEPNBEHGIC = NACKOCGAGBE.KFEPNBEHGIC;
		int gPBPDJEFFOC = NACKOCGAGBE.GPBPDJEFFOC;
		List<(float, float, float, float, float)> list = new List<(float, float, float, float, float)>();
		float num = float.MaxValue;
		float num2 = float.MinValue;
		float num3 = float.MaxValue;
		float num4 = float.MinValue;
		float num5 = float.MaxValue;
		List<BoxCollider> list2 = new List<BoxCollider>();
		List<BoxCollider> list3 = new List<BoxCollider>();
		List<BoxCollider> list4 = new List<BoxCollider>();
		List<BoxCollider> list5 = new List<BoxCollider>();
		List<FLCNCCAKGDM> list6 = new List<FLCNCCAKGDM>();
		BoxCollider[] array = componentsInChildren;
		foreach (BoxCollider boxCollider in array)
		{
			if (boxCollider == null)
			{
				continue;
			}
			if (boxCollider.gameObject.layer == NACKOCGAGBE.NHMNKCHKFHM)
			{
				OBOMLHLAMMG(boxCollider, out var AONBOMAEOHM, out var IPECNGCHNGO, out var GBOCHNIMIFF, out var KNANNLAAHBJ, out var NPGHDHCADLC, out var FEJKEEJAKIO);
				list6.Add(new FLCNCCAKGDM
				{
					AONBOMAEOHM = AONBOMAEOHM,
					IPECNGCHNGO = IPECNGCHNGO,
					GBOCHNIMIFF = GBOCHNIMIFF,
					KNANNLAAHBJ = KNANNLAAHBJ,
					NPGHDHCADLC = NPGHDHCADLC,
					FEJKEEJAKIO = FEJKEEJAKIO
				});
				boxCollider.enabled = false;
			}
			else if (boxCollider.gameObject.layer == kFEPNBEHGIC)
			{
				list2.Add(boxCollider);
			}
			else if (boxCollider.gameObject.layer == mGNENLOPPMO)
			{
				if (boxCollider.gameObject.CompareTag("Ground"))
				{
					OBOMLHLAMMG(boxCollider, out var AONBOMAEOHM2, out var IPECNGCHNGO2, out var _, out var KNANNLAAHBJ2, out var NPGHDHCADLC2, out var FEJKEEJAKIO2);
					list.Add((AONBOMAEOHM2, IPECNGCHNGO2, NPGHDHCADLC2, FEJKEEJAKIO2, KNANNLAAHBJ2));
					if (AONBOMAEOHM2 < num)
					{
						num = AONBOMAEOHM2;
					}
					if (IPECNGCHNGO2 > num2)
					{
						num2 = IPECNGCHNGO2;
					}
					if (NPGHDHCADLC2 < num3)
					{
						num3 = NPGHDHCADLC2;
					}
					if (FEJKEEJAKIO2 > num4)
					{
						num4 = FEJKEEJAKIO2;
					}
					if (KNANNLAAHBJ2 < num5)
					{
						num5 = KNANNLAAHBJ2;
					}
				}
			}
			else if (boxCollider.gameObject.layer == gPBPDJEFFOC)
			{
				if (boxCollider.gameObject.CompareTag("Cover"))
				{
					list4.Add(boxCollider);
				}
			}
			else if (boxCollider.gameObject.layer == NACKOCGAGBE.PJHLADMGOIM)
			{
				list5.Add(boxCollider);
			}
			else if (boxCollider.gameObject.layer == NACKOCGAGBE.MMILFPFPGFO && OJDMIHPMFGA(boxCollider.gameObject.name) != 0)
			{
				list3.Add(boxCollider);
			}
		}
		if (list.Count == 0)
		{
			return false;
		}
		float num6 = (float)LKPKEOCIFAI.IHMIGPPBMCB.PAPPPLONBEG;
		Vector3 fPCBBCBABEO = new Vector3(num, num5, num3);
		int iPECNGCHNGO = Mathf.CeilToInt((num2 - num) / num6);
		int fEJKEEJAKIO = Mathf.CeilToInt((num4 - num3) / num6);
		JCMPGFFGENB = new OEOHBJGGFKH(fPCBBCBABEO, iPECNGCHNGO, fEJKEEJAKIO);
		HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
		Dictionary<Vector2Int, float> dictionary = new Dictionary<Vector2Int, float>();
		foreach (var item6 in list)
		{
			float item = item6.Item1;
			float item2 = item6.Item2;
			float item3 = item6.Item3;
			float item4 = item6.Item4;
			float item5 = item6.Item5;
			Vector2Int vector2Int = JCMPGFFGENB.ECKIIOJOJLF(new Vector3(item, 0f, item3));
			Vector2Int vector2Int2 = JCMPGFFGENB.ECKIIOJOJLF(new Vector3(item2, 0f, item4));
			for (int j = vector2Int.x; j <= vector2Int2.x; j++)
			{
				for (int k = vector2Int.y; k <= vector2Int2.y; k++)
				{
					Vector2Int vector2Int3 = new Vector2Int(j, k);
					Vector3 vector = JCMPGFFGENB.ECODGCKNFCL(vector2Int3);
					if (IJLPCIKAINA(vector.x, vector.z, vector.x + OEOHBJGGFKH.NAHINAHLMEK, vector.z + OEOHBJGGFKH.NAHINAHLMEK, item, item3, item2, item4, OEOHBJGGFKH.NAHINAHLMEK))
					{
						hashSet.Add(vector2Int3);
						if (!dictionary.TryGetValue(vector2Int3, out var value) || item5 > value)
						{
							dictionary.set_Item(vector2Int3, item5);
						}
					}
				}
			}
		}
		JCMPGFFGENB.PLBJGAJODDM(hashSet);
		JCMPGFFGENB.PMGMLNJBOPA(dictionary);
		HashSet<Vector2Int> hashSet2 = new HashSet<Vector2Int>();
		if (list2.Count > 0)
		{
			GHMFGPAPLBC(JCMPGFFGENB, list2.ToArray(), hashSet2);
		}
		EIMKGNEANAF.set_Item(FGGOFDJBDKM, hashSet2);
		CDCKPPAEEAE(FGGOFDJBDKM, JCMPGFFGENB);
		INEKLLCAHMF.set_Item(FGGOFDJBDKM, dictionary);
		if (list4.Count > 0)
		{
			Dictionary<Vector2Int, float> dictionary2 = new Dictionary<Vector2Int, float>();
			float num7 = OEOHBJGGFKH.NAHINAHLMEK * 0.5f;
			foreach (BoxCollider item7 in list4)
			{
				if (!BIBPJFPJPGN(item7, out var NEJOGHFLELD, out var FLCHFMLAKHE, out var IDFFHLDMBCL, out var DHJCDCCAMOA, out var MMDAOCFNNBE, out var GLNHIDAOGFN))
				{
					continue;
				}
				OBOMLHLAMMG(item7, out var AONBOMAEOHM3, out var IPECNGCHNGO3, out var _, out var _, out var NPGHDHCADLC3, out var FEJKEEJAKIO3);
				Vector2Int vector2Int4 = JCMPGFFGENB.ECKIIOJOJLF(new Vector3(AONBOMAEOHM3, 0f, NPGHDHCADLC3));
				Vector2Int vector2Int5 = JCMPGFFGENB.ECKIIOJOJLF(new Vector3(IPECNGCHNGO3, 0f, FEJKEEJAKIO3));
				for (int l = vector2Int4.x; l <= vector2Int5.x; l++)
				{
					for (int m = vector2Int4.y; m <= vector2Int5.y; m++)
					{
						Vector2Int vector2Int6 = new Vector2Int(l, m);
						if (!JCMPGFFGENB.PGJAFPOIEAG(vector2Int6))
						{
							continue;
						}
						Vector3 vector2 = JCMPGFFGENB.ECODGCKNFCL(vector2Int6);
						if (IJLPCIKAINA(vector2.x, vector2.z, vector2.x + OEOHBJGGFKH.NAHINAHLMEK, vector2.z + OEOHBJGGFKH.NAHINAHLMEK, AONBOMAEOHM3, NPGHDHCADLC3, IPECNGCHNGO3, FEJKEEJAKIO3, OEOHBJGGFKH.NAHINAHLMEK))
						{
							float num8 = vector2.x + num7;
							float num9 = vector2.z + num7;
							if (AAMIFAPCCIB(num8, num9, IDFFHLDMBCL, DHJCDCCAMOA, MMDAOCFNNBE, GLNHIDAOGFN) && KKGFGPADBNN(NEJOGHFLELD, FLCHFMLAKHE, num8, num9, out var BOMFNOBHNJA) && (!dictionary2.TryGetValue(vector2Int6, out var value2) || BOMFNOBHNJA < value2))
							{
								dictionary2.set_Item(vector2Int6, BOMFNOBHNJA);
							}
						}
					}
				}
			}
			GFPLDDHIGPH.set_Item(FGGOFDJBDKM, (dictionary2.Count > 0) ? dictionary2 : null);
		}
		KDMLGFIFMBL(FGGOFDJBDKM, list5, list3);
		HEAFJPBAECB.set_Item(FGGOFDJBDKM, list6);
		return true;
	}

	public int CPADODAAEEB(uint FCPGFIFHLFO)
	{
		return CPADODAAEEB(PIEELHAFJED, FCPGFIFHLFO);
	}

	private static void GHMFGPAPLBC(OEOHBJGGFKH JCMPGFFGENB, BoxCollider[] ELJKDCCILJM, HashSet<Vector2Int> FFAAFGKBBDH)
	{
		if (ELJKDCCILJM == null)
		{
			return;
		}
		foreach (BoxCollider boxCollider in ELJKDCCILJM)
		{
			if (boxCollider == null || boxCollider.CompareTag("Transparent"))
			{
				continue;
			}
			OBOMLHLAMMG(boxCollider, out var AONBOMAEOHM, out var IPECNGCHNGO, out var _, out var _, out var NPGHDHCADLC, out var FEJKEEJAKIO);
			Vector2Int vector2Int = JCMPGFFGENB.ECKIIOJOJLF(new Vector3(AONBOMAEOHM, 0f, NPGHDHCADLC));
			Vector2Int vector2Int2 = JCMPGFFGENB.ECKIIOJOJLF(new Vector3(IPECNGCHNGO, 0f, FEJKEEJAKIO));
			for (int j = vector2Int.x; j <= vector2Int2.x; j++)
			{
				for (int k = vector2Int.y; k <= vector2Int2.y; k++)
				{
					Vector2Int vector2Int3 = new Vector2Int(j, k);
					Vector3 vector = JCMPGFFGENB.ECODGCKNFCL(vector2Int3);
					if (IJLPCIKAINA(vector.x, vector.z, vector.x + OEOHBJGGFKH.NAHINAHLMEK, vector.z + OEOHBJGGFKH.NAHINAHLMEK, AONBOMAEOHM, NPGHDHCADLC, IPECNGCHNGO, FEJKEEJAKIO, OEOHBJGGFKH.NAHINAHLMEK))
					{
						FFAAFGKBBDH.Add(vector2Int3);
					}
				}
			}
		}
	}

	private static void MFKCPCEGAJC(OEOHBJGGFKH JCMPGFFGENB, Vector3 MJKKFAGFKPA, int GPMJNEKMNGG, List<(Vector3 localCenter, Vector3 localSize)> HCPEGCJLEOB, Dictionary<Vector2Int, float> IJDGMPKIIEJ, Dictionary<Vector2Int, float> LNAHBEPBEOE)
	{
		foreach (var item3 in HCPEGCJLEOB)
		{
			Vector3 item = item3.localCenter;
			Vector3 item2 = item3.localSize;
			List<(Vector3, Vector3)> hCPEGCJLEOB = new List<(Vector3, Vector3)> { (item, item2) };
			List<Vector2Int> list = FMAEOCPINLB(JCMPGFFGENB, hCPEGCJLEOB, MJKKFAGFKPA, GPMJNEKMNGG);
			if (list.Count == 0)
			{
				continue;
			}
			Vector3 vector = LGIHGEDOHDE(item, GPMJNEKMNGG);
			float num = item2.y / 2f;
			float num2 = MJKKFAGFKPA.y + vector.y + num;
			float num3 = MJKKFAGFKPA.y + vector.y - num;
			foreach (Vector2Int item4 in list)
			{
				if (IJDGMPKIIEJ != null && (!IJDGMPKIIEJ.TryGetValue(item4, out var value) || num3 < value))
				{
					IJDGMPKIIEJ.set_Item(item4, num3);
				}
				if (LNAHBEPBEOE != null && (!LNAHBEPBEOE.TryGetValue(item4, out var value2) || num2 > value2))
				{
					LNAHBEPBEOE.set_Item(item4, num2);
				}
			}
		}
	}

	private LCGEBHBODNI AKAONGMGPAB(uint FGGOFDJBDKM)
	{
		MHLHGALFKMI.TryGetValue(FGGOFDJBDKM, out var value);
		return value;
	}

	private bool HLBIHGJDJOE(uint FCPGFIFHLFO)
	{
		if (EBFCADANPGK.TryGetValue(FCPGFIFHLFO, out List<(Vector3, Vector3)> value))
		{
			return value.Count > 0;
		}
		return false;
	}

	public List<Vector2Int> DBENNGEMGGM(OEOHBJGGFKH JCMPGFFGENB, uint FCPGFIFHLFO, Vector3 NMKNAJPAIIM, int GPMJNEKMNGG, string EKIIHHPDCDG, float? JPJBLCEMMHJ = null)
	{
		switch (EKIIHHPDCDG)
		{
		case "Ground":
			return CCLMHFKIMHM(JCMPGFFGENB, FNGMDPLCANJ, FCPGFIFHLFO, NMKNAJPAIIM, GPMJNEKMNGG, JPJBLCEMMHJ);
		case "Cover":
			return CCLMHFKIMHM(JCMPGFFGENB, EBFCADANPGK, FCPGFIFHLFO, NMKNAJPAIIM, GPMJNEKMNGG, JPJBLCEMMHJ);
		case "Respawn":
			return APCOGAEKFFN(JCMPGFFGENB, FCPGFIFHLFO, NMKNAJPAIIM, GPMJNEKMNGG);
		default:
		{
			List<Vector2Int> list = CCLMHFKIMHM(JCMPGFFGENB, FNGMDPLCANJ, FCPGFIFHLFO, NMKNAJPAIIM, GPMJNEKMNGG, JPJBLCEMMHJ);
			List<Vector2Int> list2 = CCLMHFKIMHM(JCMPGFFGENB, EBFCADANPGK, FCPGFIFHLFO, NMKNAJPAIIM, GPMJNEKMNGG, JPJBLCEMMHJ);
			List<Vector2Int> list3 = new List<Vector2Int>(list.Count + list2.Count);
			HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
			foreach (Vector2Int item in list)
			{
				if (hashSet.Add(item))
				{
					list3.Add(item);
				}
			}
			{
				foreach (Vector2Int item2 in list2)
				{
					if (hashSet.Add(item2))
					{
						list3.Add(item2);
					}
				}
				return list3;
			}
		}
		}
	}

	private HashSet<uint> IFAIBJKBEAL(uint FGGOFDJBDKM, HashSet<Vector2Int> OAALBPAJCIM, uint FGCIJJMNNPJ)
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		if (OAALBPAJCIM.Count == 0)
		{
			return hashSet;
		}
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(FGGOFDJBDKM);
		if (oEOHBJGGFKH == null)
		{
			return hashSet;
		}
		foreach (PJOLOJOBHBJ item in KDJHGPCBHLB(FGGOFDJBDKM))
		{
			if (item.FGCKOBMEKBH == FGCIJJMNNPJ || !item.EMBMPACLNEE)
			{
				continue;
			}
			foreach (Vector2Int item2 in GAFPJBHMIDK(oEOHBJGGFKH, item.FCPGFIFHLFO, item.NMKNAJPAIIM, item.GPMJNEKMNGG))
			{
				if (OAALBPAJCIM.Contains(item2))
				{
					hashSet.Add(item.FGCKOBMEKBH);
					break;
				}
			}
		}
		return hashSet;
	}

	private void JFFENFMHHMM(uint FGGOFDJBDKM, OEOHBJGGFKH EALHLNCLHFO, GCCJCEPFECO OBMBFMMGLLE, HashSet<uint> GCOKCEEJGBB)
	{
		OBMBFMMGLLE.HABAIEHCGBL();
		foreach (PJOLOJOBHBJ item in KDJHGPCBHLB(FGGOFDJBDKM))
		{
			if (!item.EMBMPACLNEE || GCOKCEEJGBB.Contains(item.FGCKOBMEKBH))
			{
				continue;
			}
			if (item.EMNLNGLKPEI)
			{
				AFFKAAPDEDD aFFKAAPDEDD = GIHEODFDNDO(item.FGGOFDJBDKM, item.IOFIAEPHKGL);
				if (aFFKAAPDEDD != null)
				{
					List<Vector2Int> list = FDDKFMBCJDH(aFFKAAPDEDD, item.FCPGFIFHLFO, item.NMKNAJPAIIM, item.GPMJNEKMNGG);
					if (list.Count > 0)
					{
						OBMBFMMGLLE.EBNMLMKECEF(aFFKAAPDEDD.FKJELPKBGIJ, aFFKAAPDEDD.JMMOANKCCOK, list, OEOHBJGGFKH.NAHINAHLMEK);
					}
				}
			}
			else
			{
				List<Vector2Int> list2 = GAFPJBHMIDK(EALHLNCLHFO, item.FCPGFIFHLFO, item.NMKNAJPAIIM, item.GPMJNEKMNGG);
				if (list2.Count != 0)
				{
					float iIDLNHFNHMB = BBDPNHIAHAG(FGGOFDJBDKM, EALHLNCLHFO, item, list2);
					OBMBFMMGLLE.EBBNIEECDBA(EALHLNCLHFO.JMMOANKCCOK, list2, OEOHBJGGFKH.NAHINAHLMEK, iIDLNHFNHMB);
				}
			}
		}
	}

	private static bool ANHHFOIHMNM(AIPOBJFNOMO ACCGGGPIHAM, AIPOBJFNOMO FMDHHEJLPML)
	{
		float num = BNBFBIPCCGD(ACCGGGPIHAM, Vector3.right);
		float num2 = BNBFBIPCCGD(ACCGGGPIHAM, Vector3.forward);
		float num3 = BNBFBIPCCGD(FMDHHEJLPML, Vector3.right);
		float num4 = BNBFBIPCCGD(FMDHHEJLPML, Vector3.forward);
		float num5 = Mathf.Min(ACCGGGPIHAM.OEKBDIEELED.x + num, FMDHHEJLPML.OEKBDIEELED.x + num3) - Mathf.Max(ACCGGGPIHAM.OEKBDIEELED.x - num, FMDHHEJLPML.OEKBDIEELED.x - num3);
		float num6 = Mathf.Min(ACCGGGPIHAM.OEKBDIEELED.z + num2, FMDHHEJLPML.OEKBDIEELED.z + num4) - Mathf.Max(ACCGGGPIHAM.OEKBDIEELED.z - num2, FMDHHEJLPML.OEKBDIEELED.z - num4);
		if (num5 <= 0f || num6 <= 0f)
		{
			return false;
		}
		float num7 = OEOHBJGGFKH.NAHINAHLMEK * OEOHBJGGFKH.NAHINAHLMEK;
		return num5 * num6 >= num7 * 0.1f;
	}

	private bool BDGKONKNBKK(Ray PFBDLDGDKLI, out RaycastHit PLDNADKNAIA, out bool MBPBNIDPBIF)
	{
		PLDNADKNAIA = default;
		MBPBNIDPBIF = false;
		int num = Physics.RaycastNonAlloc(PFBDLDGDKLI, BNPKJFJIMOE, 100f, (1 << NACKOCGAGBE.MGNENLOPPMO) | (1 << NACKOCGAGBE.KPDAGMPMJAM) | (1 << NACKOCGAGBE.GPBPDJEFFOC));
		bool flag = false;
		float num2 = float.MaxValue;
		bool flag2 = false;
		float num3 = float.MaxValue;
		RaycastHit raycastHit = default;
		bool flag3 = false;
		float num4 = float.MaxValue;
		RaycastHit iMJEPJKHLDA = default;
		for (int i = 0; i < num; i++)
		{
			RaycastHit raycastHit2 = BNPKJFJIMOE[i];
			if (raycastHit2.collider == null)
			{
				continue;
			}
			int layer = raycastHit2.collider.gameObject.layer;
			if (layer == NACKOCGAGBE.KPDAGMPMJAM)
			{
				if ((raycastHit2.collider.CompareTag("Ground") || raycastHit2.collider.CompareTag("Cover")) && raycastHit2.distance < num2)
				{
					num2 = raycastHit2.distance;
					PLDNADKNAIA = raycastHit2;
					flag = true;
				}
			}
			else if (layer == NACKOCGAGBE.MGNENLOPPMO)
			{
				if (raycastHit2.collider.CompareTag("Ground") && raycastHit2.distance < num3)
				{
					num3 = raycastHit2.distance;
					raycastHit = raycastHit2;
					flag2 = true;
				}
			}
			else if (raycastHit2.distance < num4)
			{
				num4 = raycastHit2.distance;
				iMJEPJKHLDA = raycastHit2;
				flag3 = true;
			}
		}
		MBPBNIDPBIF = flag | flag2;
		if (flag)
		{
			return true;
		}
		if (flag2)
		{
			PLDNADKNAIA = raycastHit;
			return true;
		}
		if (flag3)
		{
			PLDNADKNAIA = POFKJIPDGIC(iMJEPJKHLDA);
			return true;
		}
		return IMFJBJMAPKC(PFBDLDGDKLI, out PLDNADKNAIA);
	}

	private void FEOCPEJHPHK(uint FGGOFDJBDKM, PJOLOJOBHBJ FGBBNAOCOJJ)
	{
		if (FGBBNAOCOJJ.EMNLNGLKPEI)
		{
			AFFKAAPDEDD aFFKAAPDEDD = GIHEODFDNDO(FGGOFDJBDKM, FGBBNAOCOJJ.IOFIAEPHKGL);
			if (aFFKAAPDEDD != null)
			{
				List<Vector2Int> cGNLLOMBNLC = FDDKFMBCJDH(aFFKAAPDEDD, FGBBNAOCOJJ.FCPGFIFHLFO, FGBBNAOCOJJ.NMKNAJPAIIM, FGBBNAOCOJJ.GPMJNEKMNGG);
				aFFKAAPDEDD.FMHAAPLBFOP(FGBBNAOCOJJ.FGCKOBMEKBH, cGNLLOMBNLC);
			}
			return;
		}
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(FGGOFDJBDKM);
		if (oEOHBJGGFKH != null)
		{
			List<Vector2Int> cGNLLOMBNLC2 = GAFPJBHMIDK(oEOHBJGGFKH, FGBBNAOCOJJ.FCPGFIFHLFO, FGBBNAOCOJJ.NMKNAJPAIIM, FGBBNAOCOJJ.GPMJNEKMNGG);
			HashSet<Vector2Int> oNEFPEBAOCF = KNILDBGBLFI(oEOHBJGGFKH, FGBBNAOCOJJ.FCPGFIFHLFO, FGBBNAOCOJJ.NMKNAJPAIIM, FGBBNAOCOJJ.GPMJNEKMNGG);
			oEOHBJGGFKH.FMHAAPLBFOP(FGBBNAOCOJJ.FGCKOBMEKBH, cGNLLOMBNLC2, oNEFPEBAOCF);
		}
	}

	private bool IBNDAEDDMID(PJOLOJOBHBJ ACCGGGPIHAM, PJOLOJOBHBJ FMDHHEJLPML)
	{
		List<FLCNCCAKGDM> list = DNFDNGHNEGB(ACCGGGPIHAM);
		List<FLCNCCAKGDM> list2 = DNFDNGHNEGB(FMDHHEJLPML);
		if (list.Count == 0 || list2.Count == 0)
		{
			return false;
		}
		foreach (FLCNCCAKGDM item in list)
		{
			foreach (FLCNCCAKGDM item2 in list2)
			{
				if (CDHGCMKMIMP(item, item2))
				{
					return true;
				}
			}
		}
		return false;
	}

	private OEOHBJGGFKH FIKODBJHGOF(uint FGGOFDJBDKM)
	{
		ADFBFBNKJEA.TryGetValue(FGGOFDJBDKM, out var value);
		return value;
	}

	private static bool OLHCLHOIJBB(List<Vector2> CMANIMBPOBM, float MFNHCDPOJEF, float KFJGAHANAIL, float AIDDCCNDDOM, float OAAGOLGLOKD)
	{
		OEJHLHJBOHI oEJHLHJBOHI = default;
		oEJHLHJBOHI.poly = CMANIMBPOBM;
		oEJHLHJBOHI.n = oEJHLHJBOHI.poly.Count;
		oEJHLHJBOHI.b0 = new Vector2(MFNHCDPOJEF, KFJGAHANAIL);
		oEJHLHJBOHI.b1 = new Vector2(AIDDCCNDDOM, KFJGAHANAIL);
		oEJHLHJBOHI.b2 = new Vector2(AIDDCCNDDOM, OAAGOLGLOKD);
		oEJHLHJBOHI.b3 = new Vector2(MFNHCDPOJEF, OAAGOLGLOKD);
		if (DDGMGKAALFG(new Vector2(1f, 0f), ref oEJHLHJBOHI))
		{
			return false;
		}
		if (DDGMGKAALFG(new Vector2(0f, 1f), ref oEJHLHJBOHI))
		{
			return false;
		}
		for (int i = 0; i < oEJHLHJBOHI.n; i++)
		{
			Vector2 vector = oEJHLHJBOHI.poly.get_Item((i + 1) % oEJHLHJBOHI.n) - oEJHLHJBOHI.poly.get_Item(i);
			Vector2 aINAKKLMPEA = new Vector2(0f - vector.y, vector.x);
			if (!(aINAKKLMPEA.sqrMagnitude < 1E-10f) && DDGMGKAALFG(aINAKKLMPEA, ref oEJHLHJBOHI))
			{
				return false;
			}
		}
		return true;
	}

	private HashSet<uint> JCLCECMEKLG(uint FGGOFDJBDKM, HashSet<Vector2Int> IOHNFOMBAMC, uint FGCIJJMNNPJ)
	{
		return EFIHMLDBAHA(FGGOFDJBDKM, IOHNFOMBAMC, FGCIJJMNNPJ, (OEOHBJGGFKH JCMPGFFGENB, PJOLOJOBHBJ PDHMIFOADMN) => (!KIFAAHLMFBM(PDHMIFOADMN.FCPGFIFHLFO)) ? new List<Vector2Int>() : FKANNDGPPCA(JCMPGFFGENB, PDHMIFOADMN.FCPGFIFHLFO, PDHMIFOADMN.NMKNAJPAIIM, PDHMIFOADMN.GPMJNEKMNGG));
	}

	private (uint surfaceId, float surfaceHitY, float worldY, string surfaceTag, bool blockedByNonStackable) JJEMKKKNELK(uint FGGOFDJBDKM, uint GNGOHPHCCAI, RaycastHit HCAMKFEPJJI, uint LCFFDOIJLOM, MLNEPHKNBIG IBABPPPKDJB, OEOHBJGGFKH JCMPGFFGENB)
	{
		uint num = 0u;
		float y = HCAMKFEPJJI.point.y;
		bool flag = false;
		string item = null;
		if (HCAMKFEPJJI.collider != null && HCAMKFEPJJI.collider.gameObject.layer == NACKOCGAGBE.KPDAGMPMJAM)
		{
			flag = true;
			if (HCAMKFEPJJI.collider.CompareTag("Ground") || HCAMKFEPJJI.collider.CompareTag("Cover"))
			{
				num = OEMPGGDNJGP(FGGOFDJBDKM, HCAMKFEPJJI.collider.gameObject);
				item = HCAMKFEPJJI.collider.tag;
			}
		}
		if (num == GNGOHPHCCAI)
		{
			num = 0u;
		}
		bool item2 = false;
		float item3;
		if (num != 0)
		{
			item3 = y;
		}
		else if (!flag)
		{
			item3 = ((!(Vector3.Dot(HCAMKFEPJJI.normal, Vector3.up) < 0.5f) || IBABPPPKDJB != MLNEPHKNBIG.WallOrnament) ? MKKKEPGPOIB(HCAMKFEPJJI.point, FGGOFDJBDKM) : HCAMKFEPJJI.point.y);
		}
		else
		{
			item3 = y;
			item2 = true;
		}
		return (surfaceId: num, surfaceHitY: y, worldY: item3, surfaceTag: item, blockedByNonStackable: item2);
	}

	private void ACEGAGILICD(uint FGGOFDJBDKM)
	{
		if (EFKECIKECGC.TryGetValue(FGGOFDJBDKM, out var value))
		{
			value.Clear();
		}
	}

	private Quaternion DDDOEJBNMOH(PJOLOJOBHBJ PDHMIFOADMN)
	{
		if (PDHMIFOADMN.EMNLNGLKPEI)
		{
			AFFKAAPDEDD aFFKAAPDEDD = GIHEODFDNDO(PDHMIFOADMN.FGGOFDJBDKM, PDHMIFOADMN.IOFIAEPHKGL);
			if (aFFKAAPDEDD != null)
			{
				return aFFKAAPDEDD.FKJELPKBGIJ * Quaternion.Euler(0f, 0f, PDHMIFOADMN.GPMJNEKMNGG);
			}
		}
		return Quaternion.Euler(0f, PDHMIFOADMN.GPMJNEKMNGG, 0f);
	}

	public bool KGLOKCNOGGJ(uint FCPGFIFHLFO)
	{
		LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(FCPGFIFHLFO);
		if (dataById == null)
		{
			return false;
		}
		uint num = dataById.CICBJAGANKJ;
		if (num == 0)
		{
			return true;
		}
		int num2 = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(num, MDNIILLFDAD: false, 0L);
		int num3 = CPADODAAEEB(FCPGFIFHLFO);
		if (num2 - num3 <= 0)
		{
			return false;
		}
		return true;
	}

	private bool IKJPNAFIKJC(uint FGGOFDJBDKM, uint FGCKOBMEKBH, uint FCPGFIFHLFO, Vector3 MJKKFAGFKPA, int GPMJNEKMNGG, List<Vector2Int> CGNLLOMBNLC)
	{
		if (!GFPLDDHIGPH.TryGetValue(FGGOFDJBDKM, out var value) || value == null)
		{
			return false;
		}
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(FGGOFDJBDKM);
		if (oEOHBJGGFKH == null)
		{
			return false;
		}
		Dictionary<Vector2Int, float> dictionary = NGMLICPJDKO(oEOHBJGGFKH, FGGOFDJBDKM, FGCKOBMEKBH, FCPGFIFHLFO, MJKKFAGFKPA, GPMJNEKMNGG);
		if (dictionary.Count == 0)
		{
			return false;
		}
		foreach (Vector2Int item in CGNLLOMBNLC)
		{
			if (value.TryGetValue(item, out var value2) && dictionary.TryGetValue(item, out var value3) && value3 > value2)
			{
				return true;
			}
		}
		return false;
	}

	public void GJHMNCBLMLO(uint FGGOFDJBDKM, bool PKFIGKGMJCJ)
	{
		uint num = Singleton<ELCLECKEIGP>.Instance.LLLDLHFLGLP(FGGOFDJBDKM);
		if (num != 0)
		{
			LoggerHelper.Info($"[CustomEdit] 房间 {FGGOFDJBDKM} 存在主题 {num}，按主题模板加载");
			LGIPNHLBNPD(FGGOFDJBDKM, num, PKFIGKGMJCJ);
			return;
		}
		Dictionary<uint, HGOCGFLJGEH> dictionary = Singleton<ELCLECKEIGP>.Instance.KLGAMOKFHJJ(FGGOFDJBDKM);
		if (dictionary == null || dictionary.Count == 0)
		{
			GBJJMOJLKNP(FGGOFDJBDKM);
			LoggerHelper.Info($"[CustomEdit] Cleared room {FGGOFDJBDKM}: no cached placements.");
		}
		else
		{
			LoggerHelper.Info($"[CustomEdit] 从 PlacementCore 缓存加载房间 {FGGOFDJBDKM} 自定义数据");
			EJHAIPCHEFG(FGGOFDJBDKM, dictionary, PKFIGKGMJCJ);
		}
	}

	private void AGLHGEDOMDP(uint FCPGFIFHLFO, PJOLOJOBHBJ FGBBNAOCOJJ)
	{
		BoxCollider[] componentsInChildren = FGBBNAOCOJJ.MMNLLHAPPOH.GetComponentsInChildren<BoxCollider>();
		if (componentsInChildren.Length == 0)
		{
			return;
		}
		Transform transform = FGBBNAOCOJJ.MMNLLHAPPOH.transform;
		List<BoxCollider> list = new List<BoxCollider>(componentsInChildren.Length);
		bool flag = !IHLJLCDMAGC.ContainsKey(FCPGFIFHLFO);
		List<(Vector3, Vector3)> list2 = null;
		List<(Vector3, Vector3)> list3 = null;
		List<(Vector3, Vector3)> list4 = null;
		List<(Vector3, Vector3)> list5 = null;
		List<(Vector3, Vector3)> list6 = null;
		List<(Vector3, Vector3)> list7 = null;
		List<(Vector3, Vector3)> list8 = null;
		List<(Vector3, Vector3, Matrix4x4)> list9 = null;
		if (flag)
		{
			list2 = new List<(Vector3, Vector3)>();
			list3 = new List<(Vector3, Vector3)>();
			list4 = new List<(Vector3, Vector3)>();
			list5 = new List<(Vector3, Vector3)>();
			list6 = new List<(Vector3, Vector3)>();
			list7 = new List<(Vector3, Vector3)>();
			list8 = new List<(Vector3, Vector3)>();
			list9 = new List<(Vector3, Vector3, Matrix4x4)>();
		}
		BoxCollider[] array = componentsInChildren;
		foreach (BoxCollider boxCollider in array)
		{
			if (boxCollider == null)
			{
				continue;
			}
			if (boxCollider.gameObject.layer == NACKOCGAGBE.NHMNKCHKFHM)
			{
				if (flag)
				{
					Transform transform2 = boxCollider.transform;
					Vector3 item = transform.InverseTransformPoint(transform2.TransformPoint(boxCollider.center));
					Vector3 item2 = transform.InverseTransformVector(transform2.TransformVector(boxCollider.size));
					item2.x = Mathf.Abs(item2.x);
					item2.y = Mathf.Abs(item2.y);
					item2.z = Mathf.Abs(item2.z);
					list3.Add((item, item2));
				}
				boxCollider.enabled = false;
				continue;
			}
			list.Add(boxCollider);
			if (!flag || (boxCollider.gameObject.layer != NACKOCGAGBE.KPDAGMPMJAM && boxCollider.gameObject.layer != NACKOCGAGBE.CEAKBECLLFN))
			{
				continue;
			}
			Transform transform3 = boxCollider.transform;
			Vector3 item3 = transform.InverseTransformPoint(transform3.TransformPoint(boxCollider.center));
			Vector3 item4 = transform.InverseTransformVector(transform3.TransformVector(boxCollider.size));
			item4.x = Mathf.Abs(item4.x);
			item4.y = Mathf.Abs(item4.y);
			item4.z = Mathf.Abs(item4.z);
			if (boxCollider.isTrigger)
			{
				boxCollider.gameObject.layer = NACKOCGAGBE.GPBPDJEFFOC;
				list4.Add((item3, item4));
				if (boxCollider.CompareTag("Transparent"))
				{
					list5.Add((item3, item4));
				}
				else if (boxCollider.CompareTag("DarkInteractiveTarget"))
				{
					list6.Add((item3, item4));
				}
				continue;
			}
			list2.Add((item3, item4));
			if (boxCollider.CompareTag("Ground"))
			{
				list7.Add((item3, item4));
			}
			else if (boxCollider.CompareTag("Cover"))
			{
				list8.Add((item3, item4));
			}
			else if (boxCollider.CompareTag("Respawn"))
			{
				Matrix4x4 item5 = transform.worldToLocalMatrix * transform3.localToWorldMatrix;
				list9.Add((item3, boxCollider.size, item5));
			}
		}
		FGBBNAOCOJJ.ELJKDCCILJM = list.ToArray();
		if (flag)
		{
			NBAMIEPAAKB.set_Item(FCPGFIFHLFO, list3);
			IHLJLCDMAGC.set_Item(FCPGFIFHLFO, list2);
			FMHLFPAJPFP.set_Item(FCPGFIFHLFO, (list4.Count > 0) ? list4 : list2);
			if (list5.Count > 0)
			{
				LLNIIKDCPPD.set_Item(FCPGFIFHLFO, list5);
			}
			if (list6.Count > 0)
			{
				COFICGINBML.set_Item(FCPGFIFHLFO, list6);
			}
			if (list7.Count > 0)
			{
				FNGMDPLCANJ.set_Item(FCPGFIFHLFO, list7);
			}
			if (list8.Count > 0)
			{
				EBFCADANPGK.set_Item(FCPGFIFHLFO, list8);
			}
			if (list9.Count > 0)
			{
				IDDNDIGPBKA.set_Item(FCPGFIFHLFO, list9);
			}
		}
	}

	private List<Vector2Int> AGMJKAMCOGM(OEOHBJGGFKH JCMPGFFGENB, uint FCPGFIFHLFO, Vector3 NMKNAJPAIIM, int GPMJNEKMNGG)
	{
		if (!FNGMDPLCANJ.TryGetValue(FCPGFIFHLFO, out List<(Vector3, Vector3)> value) || value.Count == 0)
		{
			return new List<Vector2Int>();
		}
		return FMAEOCPINLB(JCMPGFFGENB, value, NMKNAJPAIIM, GPMJNEKMNGG);
	}

	private int EJEJOOFOBNJ()
	{
		return EJEJOOFOBNJ(PIEELHAFJED);
	}

	private static uint PHKJMGHOLCD(LEHLFIHMDPK DMLAAAJAFLL)
	{
		return DMLAAAJAFLL?.ICHENGEAMGJ ?? 0;
	}

	private void BDKPMCMIMPI(PJOLOJOBHBJ IIFNEBFEMAN, PJOLOJOBHBJ NMMILDIJDLE)
	{
		if (NMMILDIJDLE != null && IIFNEBFEMAN != null)
		{
			Quaternion rotation = Quaternion.Euler(0f, NMMILDIJDLE.GPMJNEKMNGG, 0f);
			IIFNEBFEMAN.AKIKKOHOLIM = Quaternion.Inverse(rotation) * (IIFNEBFEMAN.NMKNAJPAIIM - NMMILDIJDLE.NMKNAJPAIIM);
			IIFNEBFEMAN.NPIFJINBMEG = IIFNEBFEMAN.GPMJNEKMNGG - NMMILDIJDLE.GPMJNEKMNGG;
		}
	}

	public void AINFPDOBEKD()
	{
		if (EBIEOOABMCM && !MABNPLEAKPK && LDAJEIHECAE != 0)
		{
			AINFPDOBEKD(PIEELHAFJED, LDAJEIHECAE);
		}
	}

	private void ICFONINLBIK(uint FGGOFDJBDKM)
	{
		if (CALDNJCJGMD == null || CALDNJCJGMD.Count == 0)
		{
			return;
		}
		FIKODBJHGOF(FGGOFDJBDKM);
		foreach (CNCIOIMNMLC item in CALDNJCJGMD)
		{
			MIJJBCDJAMC(FGGOFDJBDKM, item.FGCKOBMEKBH, out var FGBBNAOCOJJ);
			if (FGBBNAOCOJJ != null)
			{
				FGBBNAOCOJJ.IOFIAEPHKGL = item.IOFIAEPHKGL;
				FGBBNAOCOJJ.CKCAOMJBIKB = item.CKCAOMJBIKB;
				FGBBNAOCOJJ.NMKNAJPAIIM = item.NMKNAJPAIIM;
				FGBBNAOCOJJ.GPMJNEKMNGG = item.GPMJNEKMNGG;
				NIIHAGBPMBM(FGGOFDJBDKM, FGBBNAOCOJJ, item.MDCJADGDMAD);
				FGBBNAOCOJJ.AKIKKOHOLIM = item.AKIKKOHOLIM;
				FGBBNAOCOJJ.NPIFJINBMEG = item.NPIFJINBMEG;
				FGBBNAOCOJJ.ANMNDKFBGLL = item.ANMNDKFBGLL;
				LBMLPDBDJLC(FGBBNAOCOJJ);
				NJACMCMNJEO(FGBBNAOCOJJ, GFDABLKFBKG: false);
				EBENAPOBIBF(FGGOFDJBDKM, FGBBNAOCOJJ.FGCKOBMEKBH);
				if (FGBBNAOCOJJ.EMBMPACLNEE)
				{
					FEOCPEJHPHK(FGGOFDJBDKM, FGBBNAOCOJJ);
				}
			}
		}
		KIIPALGAGBO(FGGOFDJBDKM);
	}

	private void IMDDDKELJLJ(uint FGGOFDJBDKM, OEOHBJGGFKH JCMPGFFGENB, List<Vector2Int> CGNLLOMBNLC, uint FGCKOBMEKBH, Vector3 MJKKFAGFKPA, HashSet<uint> GLHNPANKPOC, Dictionary<Vector2Int, float> IKJGMLFHHLL, Dictionary<Vector2Int, HashSet<uint>> AEHJFIKHCDK)
	{
		foreach (Vector2Int item in CGNLLOMBNLC)
		{
			if (!IKJGMLFHHLL.TryGetValue(item, out var value))
			{
				continue;
			}
			bool flag = MJKKFAGFKPA.y >= value;
			IReadOnlyCollection<uint> readOnlyCollection = JCMPGFFGENB.IGALNINIBBD(item);
			if (readOnlyCollection == null || readOnlyCollection.Count == 0)
			{
				continue;
			}
			foreach (uint item2 in readOnlyCollection)
			{
				if (item2 == FGCKOBMEKBH || (AEHJFIKHCDK.TryGetValue(item, out var value2) && value2.Contains(item2)) || !MIJJBCDJAMC(FGGOFDJBDKM, item2, out var FGBBNAOCOJJ) || FGBBNAOCOJJ == null || !FGBBNAOCOJJ.EMBMPACLNEE)
				{
					continue;
				}
				bool num = !flag && GLHNPANKPOC != null && GLHNPANKPOC.Contains(item2);
				bool flag2 = FGBBNAOCOJJ.NMKNAJPAIIM.y >= value != flag;
				if (num | flag2)
				{
					if (!AEHJFIKHCDK.TryGetValue(item, out var value3))
					{
						value3 = new HashSet<uint>();
						AEHJFIKHCDK.set_Item(item, value3);
					}
					value3.Add(item2);
				}
			}
		}
	}

	private void CBGHPMPKNPH(uint FGGOFDJBDKM, FPMEMJGMAJF JJKNCOLEFOO = null, uint HEFNPNIBFMA = 0u)
	{
		CLJMJJECELA CS_0024_003C_003E8__locals32 = new CLJMJJECELA();
		CS_0024_003C_003E8__locals32._003C_003E4__this = this;
		CS_0024_003C_003E8__locals32.roomId = FGGOFDJBDKM;
		CS_0024_003C_003E8__locals32.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals32.version = FICCEDJAOOO;
		List<PJOLOJOBHBJ> list = KDJHGPCBHLB(CS_0024_003C_003E8__locals32.roomId);
		if (FIKODBJHGOF(CS_0024_003C_003E8__locals32.roomId) == null)
		{
			LoggerHelper.Error("[CustomEdit] 网格未初始化，无法保存");
			CS_0024_003C_003E8__locals32.callback?.Invoke(-1000002);
			return;
		}
		Dictionary<uint, HGOCGFLJGEH> dictionary = Singleton<ELCLECKEIGP>.Instance.KLGAMOKFHJJ(CS_0024_003C_003E8__locals32.roomId);
		HashSet<uint> hashSet = new HashSet<uint>();
		if (dictionary != null)
		{
			foreach (uint key in dictionary.Keys)
			{
				hashSet.Add(key);
			}
		}
		List<PJOLOJOBHBJ> list2 = new List<PJOLOJOBHBJ>();
		HashSet<uint> hashSet2 = new HashSet<uint>();
		HashSet<uint> hashSet3 = ((HEFNPNIBFMA == 0) ? new HashSet<uint>() : (GMEPIMBOOLN(CS_0024_003C_003E8__locals32.roomId)?.NEBOHADLHOC(HEFNPNIBFMA) ?? new HashSet<uint>()));
		if (HEFNPNIBFMA != 0)
		{
			hashSet3.Add(HEFNPNIBFMA);
		}
		foreach (PJOLOJOBHBJ item in list)
		{
			if (item.EMBMPACLNEE && !hashSet3.Contains(item.FGCKOBMEKBH))
			{
				list2.Add(item);
				hashSet2.Add(item.FGCKOBMEKBH);
			}
		}
		CS_0024_003C_003E8__locals32.uninstallUids = new List<uint>();
		foreach (uint item2 in hashSet)
		{
			if (!hashSet2.Contains(item2))
			{
				CS_0024_003C_003E8__locals32.uninstallUids.Add(item2);
			}
		}
		CS_0024_003C_003E8__locals32.changedItems = new Dictionary<uint, IDPELMDLEKL>();
		foreach (PJOLOJOBHBJ item3 in list2)
		{
			IDPELMDLEKL value = FMFHJPGMBEM(item3);
			if (dictionary == null || !dictionary.TryGetValue(item3.FGCKOBMEKBH, out var value2))
			{
				CS_0024_003C_003E8__locals32.changedItems.set_Item(item3.FGCKOBMEKBH, value);
			}
			else if (!ANFJCGJJKCG(item3, value2))
			{
				CS_0024_003C_003E8__locals32.changedItems.set_Item(item3.FGCKOBMEKBH, value);
			}
		}
		if (CS_0024_003C_003E8__locals32.uninstallUids.Count == 0 && CS_0024_003C_003E8__locals32.changedItems.Count == 0)
		{
			LoggerHelper.Info($"[CustomEdit] 房间 {CS_0024_003C_003E8__locals32.roomId} 无变化，跳过保存");
			CS_0024_003C_003E8__locals32.callback?.Invoke(-1000001);
			return;
		}
		LoggerHelper.Info($"[CustomEdit] 保存房间 {CS_0024_003C_003E8__locals32.roomId} 差量: 变更 {CS_0024_003C_003E8__locals32.changedItems.Count} 件, 卸载 {CS_0024_003C_003E8__locals32.uninstallUids.Count} 件");
		Singleton<ELCLECKEIGP>.Instance.LEAFFABBPPO(CS_0024_003C_003E8__locals32.roomId, CS_0024_003C_003E8__locals32.changedItems, CS_0024_003C_003E8__locals32.uninstallUids, (int errCode) =>
		{
			if (CS_0024_003C_003E8__locals32.version == CS_0024_003C_003E8__locals32._003C_003E4__this.FICCEDJAOOO)
			{
				if (errCode == -1000001)
				{
					Singleton<ELCLECKEIGP>.Instance.AJKPEKOPCGH(CS_0024_003C_003E8__locals32.roomId, CS_0024_003C_003E8__locals32.changedItems, CS_0024_003C_003E8__locals32.uninstallUids);
					LoggerHelper.Info($"[CustomEdit] 保存房间 {CS_0024_003C_003E8__locals32.roomId} 成功");
				}
				else
				{
					LoggerHelper.Error($"[CustomEdit] 保存房间 {CS_0024_003C_003E8__locals32.roomId} 失败，错误码: {errCode}");
				}
				CS_0024_003C_003E8__locals32.callback?.Invoke(errCode);
			}
		});
	}

	private bool HADJDBPECPI(bool HFLIAMGHFBJ)
	{
		uint num = LKPKEOCIFAI.IHMIGPPBMCB.GBLJPGOKNFC;
		if (num == 0)
		{
			return true;
		}
		if (EJEJOOFOBNJ() >= (int)num)
		{
			if (HFLIAMGHFBJ)
			{
				PDOCNHDPILG.LMNJKPJOPIG(810185);
			}
			return false;
		}
		return true;
	}

	private void HAJFNILLIAA(uint FGGOFDJBDKM)
	{
		AJGHBNAHEMP = null;
		DHDNNHFGKOG = null;
		DOLBHGDLPKH = null;
		GIJICNMMOOJ = null;
		if (HIPOOHAOPAA != null)
		{
			HIPOOHAOPAA.AOIJFOGADFD();
			HIPOOHAOPAA.CDGJJAKMHGI();
		}
	}

	private void EFOIFOKMIAE(PJOLOJOBHBJ FGBBNAOCOJJ)
	{
		EMHIAPLAHMM CS_0024_003C_003E8__locals23 = new EMHIAPLAHMM();
		CS_0024_003C_003E8__locals23.placement = FGBBNAOCOJJ;
		NIEGLFOPNPO nIEGLFOPNPO = Singleton<EFGLCGLPMEC>.Instance.ECNAEJFBLOH(CS_0024_003C_003E8__locals23.placement.DMNBBFLEDNA);
		if (nIEGLFOPNPO == null || nIEGLFOPNPO.DLNKGDOLBNG == null)
		{
			return;
		}
		RepeatedField<uint> repeatedField = nIEGLFOPNPO.DLNKGDOLBNG.DDFILLABJKL;
		PGCFGCPGOCP dataById = LKPKEOCIFAI.PLFAJKCKDAA.GetDataById((repeatedField.Count > 1) ? repeatedField[1] : 0);
		MeshRenderer meshRenderer = CS_0024_003C_003E8__locals23.placement.MMNLLHAPPOH.transform.Find("BG")?.GetComponent<MeshRenderer>();
		if (dataById != null && meshRenderer != null)
		{
			meshRenderer.sharedMaterial = Singleton<JIHMNDGPNMF>.Instance.CJBMOAEAKCN(dataById.OCFKANJMKOG);
		}
		PGCFGCPGOCP dataById2 = LKPKEOCIFAI.PLFAJKCKDAA.GetDataById((repeatedField.Count > 3) ? repeatedField[3] : 0);
		if (dataById2 != null)
		{
			if (CS_0024_003C_003E8__locals23.placement.NOBEINPNNLE == 20022)
			{
				Singleton<JIHMNDGPNMF>.Instance.BKBJOJBOPPC(dataById2.OCFKANJMKOG, (string path, UnityEngine.Object o, object u) =>
				{
					GameObject gameObject = (GameObject)o;
					if (!(gameObject == null))
					{
						if (CS_0024_003C_003E8__locals23.placement.MMNLLHAPPOH == null)
						{
							Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
						}
						else
						{
							Transform transform = CS_0024_003C_003E8__locals23.placement.MMNLLHAPPOH.transform.Find("FG");
							if (transform == null)
							{
								Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
							}
							else
							{
								gameObject.transform.SetParent(transform, worldPositionStays: false);
								CS_0024_003C_003E8__locals23.placement.IKCIEIGEMJB.Add(gameObject);
							}
						}
					}
				});
			}
			else
			{
				MeshRenderer meshRenderer2 = CS_0024_003C_003E8__locals23.placement.MMNLLHAPPOH.transform.Find("FG")?.GetComponent<MeshRenderer>();
				if (meshRenderer2 != null)
				{
					meshRenderer2.sharedMaterial = Singleton<JIHMNDGPNMF>.Instance.CJBMOAEAKCN(dataById2.OCFKANJMKOG);
				}
			}
		}
		CS_0024_003C_003E8__locals23.emojiData = LKPKEOCIFAI.PLFAJKCKDAA.GetDataById((repeatedField.Count > 2) ? repeatedField[2] : 0);
		CS_0024_003C_003E8__locals23.commanderName = ((Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Male) ? "Player_M" : "Player_F");
		Singleton<JIHMNDGPNMF>.Instance.HDJBHLLKGNP(CS_0024_003C_003E8__locals23.commanderName, (string path, UnityEngine.Object o, object u) =>
		{
			GameObject gameObject = (GameObject)o;
			if (!(gameObject == null))
			{
				if (CS_0024_003C_003E8__locals23.placement.MMNLLHAPPOH == null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
				else
				{
					Transform transform = CS_0024_003C_003E8__locals23.placement.MMNLLHAPPOH.transform.Find("RightSpine");
					if (transform == null)
					{
						Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
					}
					else
					{
						gameObject.transform.SetParent(transform, worldPositionStays: false);
						gameObject.transform.localPosition = Vector3.zero;
						gameObject.layer = KBEBLHEANKM.HFBHJCMDEBI;
						GFSpine component = gameObject.GetComponent<GFSpine>();
						component.DFGBMGNIAOB(NMBFAHLNFFF: true);
						component.PBEDHJLFBHF(CS_0024_003C_003E8__locals23.commanderName);
						component.PADJHECFOCO(0, "idle", EIJJJNEBLLN: true);
						if (CS_0024_003C_003E8__locals23.emojiData != null)
						{
							component.PADJHECFOCO(1, CS_0024_003C_003E8__locals23.emojiData.EILNLHFLFDP, EIJJJNEBLLN: true);
						}
						CS_0024_003C_003E8__locals23.placement.IKCIEIGEMJB.Add(gameObject);
					}
				}
			}
		});
		PCODPEIDJAH dataById3 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById((repeatedField.Count > 0) ? repeatedField[0] : 0);
		CLHFHGJABNF cLHFHGJABNF = ((dataById3 != null) ? LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(dataById3.HFEHAIICHFN) : null);
		if (cLHFHGJABNF == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals23.spineName = cLHFHGJABNF.ENLMGGLOEFO;
		Singleton<JIHMNDGPNMF>.Instance.HDJBHLLKGNP(CS_0024_003C_003E8__locals23.spineName, (string path, UnityEngine.Object o, object u) =>
		{
			GameObject gameObject = (GameObject)o;
			if (!(gameObject == null))
			{
				if (CS_0024_003C_003E8__locals23.placement.MMNLLHAPPOH == null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
				else
				{
					Transform transform = CS_0024_003C_003E8__locals23.placement.MMNLLHAPPOH.transform.Find("LeftSpine");
					if (transform == null)
					{
						Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
					}
					else
					{
						gameObject.transform.SetParent(transform, worldPositionStays: false);
						gameObject.transform.localPosition = Vector3.zero;
						gameObject.layer = KBEBLHEANKM.HFBHJCMDEBI;
						GFSpine component = gameObject.GetComponent<GFSpine>();
						component.DFGBMGNIAOB(NMBFAHLNFFF: true);
						component.PBEDHJLFBHF(CS_0024_003C_003E8__locals23.spineName);
						component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
						component.GCOMOJDHOPL(IGFSpine.PPLAIOHHFIO.Left);
						CS_0024_003C_003E8__locals23.placement.IKCIEIGEMJB.Add(gameObject);
					}
				}
			}
		});
	}

	private static List<Vector2> GOBPINOHCEA(List<Vector2> NGIFFMKPDGO)
	{
		if (NGIFFMKPDGO.Count <= 2)
		{
			return new List<Vector2>(NGIFFMKPDGO);
		}
		List<Vector2> list = new List<Vector2>(NGIFFMKPDGO);
		list.Sort((Vector2 a, Vector2 b) =>
		{
			if (a.x < b.x)
			{
				return -1;
			}
			if (a.x > b.x)
			{
				return 1;
			}
			if (a.y < b.y)
			{
				return -1;
			}
			return (a.y > b.y) ? 1 : 0;
		});
		List<Vector2> list2 = new List<Vector2>();
		for (int num = 0; num < list.Count; num++)
		{
			if (num == 0 || list.get_Item(num) != list.get_Item(num - 1))
			{
				list2.Add(list.get_Item(num));
			}
		}
		if (list2.Count <= 2)
		{
			return list2;
		}
		List<Vector2> list3 = new List<Vector2>();
		for (int num2 = 0; num2 < list2.Count; num2++)
		{
			Vector2 vector = list2.get_Item(num2);
			while (list3.Count >= 2 && GILJGDNMANM(list3.get_Item(list3.Count - 2), list3.get_Item(list3.Count - 1), vector) <= 0f)
			{
				list3.RemoveAt(list3.Count - 1);
			}
			list3.Add(vector);
		}
		int num3 = list3.Count + 1;
		for (int num4 = list2.Count - 2; num4 >= 0; num4--)
		{
			Vector2 vector2 = list2.get_Item(num4);
			while (list3.Count >= num3 && GILJGDNMANM(list3.get_Item(list3.Count - 2), list3.get_Item(list3.Count - 1), vector2) <= 0f)
			{
				list3.RemoveAt(list3.Count - 1);
			}
			list3.Add(vector2);
		}
		list3.RemoveAt(list3.Count - 1);
		return list3;
	}

	private void DPENNBCBHIJ(uint FCPGFIFHLFO, RaycastHit? OFPFJGLCIKI = null, bool KDIAEAAKCAP = false)
	{
		HPGDLDGPMPH CS_0024_003C_003E8__locals34 = new HPGDLDGPMPH();
		CS_0024_003C_003E8__locals34._003C_003E4__this = this;
		if (FCPGFIFHLFO == 0)
		{
			return;
		}
		CS_0024_003C_003E8__locals34.roomId = PIEELHAFJED;
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(CS_0024_003C_003E8__locals34.roomId);
		if (oEOHBJGGFKH == null)
		{
			return;
		}
		LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(FCPGFIFHLFO);
		if (dataById == null)
		{
			return;
		}
		if (OFPFJGLCIKI.HasValue)
		{
			CS_0024_003C_003E8__locals34.hit = OFPFJGLCIKI.Value;
		}
		else if (!HEMOBGEALBK(out CS_0024_003C_003E8__locals34.hit))
		{
			if (!KDIAEAAKCAP)
			{
				PDOCNHDPILG.LMNJKPJOPIG(810179);
			}
			return;
		}
		EBIEOOABMCM = true;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyEditInfoPanel);
		Vector3 nMKNAJPAIIM = oEOHBJGGFKH.ECODGCKNFCL(new Vector2Int(0, 0));
		uint fGCKOBMEKBH = PMAGECBKKJO(CS_0024_003C_003E8__locals34.roomId);
		HGOCGFLJGEH fMIMJPGEAEL = new HGOCGFLJGEH
		{
			FGGOFDJBDKM = CS_0024_003C_003E8__locals34.roomId,
			FGCKOBMEKBH = fGCKOBMEKBH,
			FCPGFIFHLFO = FCPGFIFHLFO,
			CKCAOMJBIKB = new Vector2Int(0, 0)
		};
		CS_0024_003C_003E8__locals34.placement = new PJOLOJOBHBJ
		{
			FMIMJPGEAEL = fMIMJPGEAEL,
			NMKNAJPAIIM = nMKNAJPAIIM,
			LCFFDOIJLOM = PHKJMGHOLCD(dataById),
			EMBMPACLNEE = true
		};
		KDJHGPCBHLB(CS_0024_003C_003E8__locals34.roomId).Add(CS_0024_003C_003E8__locals34.placement);
		PFHOFEBNAKL(CS_0024_003C_003E8__locals34.roomId, CS_0024_003C_003E8__locals34.placement);
		LDAJEIHECAE = CS_0024_003C_003E8__locals34.placement.FGCKOBMEKBH;
		GKOFHGKBKPG = false;
		KIAPCEPAPIJ = true;
		IJNDAOGJKKD(CS_0024_003C_003E8__locals34.placement, NGDDOAACBCM: false, () =>
		{
			if (CS_0024_003C_003E8__locals34._003C_003E4__this.GMGJGICNBJH.ContainsKey(CS_0024_003C_003E8__locals34.placement.FGGOFDJBDKM))
			{
				CS_0024_003C_003E8__locals34._003C_003E4__this.BBAIDCGJIAF(CS_0024_003C_003E8__locals34.roomId, CS_0024_003C_003E8__locals34.placement.FGCKOBMEKBH);
				CS_0024_003C_003E8__locals34._003C_003E4__this.PPFEDCHKAEK(DOPNDNCHIAB: true);
				CS_0024_003C_003E8__locals34._003C_003E4__this.EBENAPOBIBF(CS_0024_003C_003E8__locals34.roomId, CS_0024_003C_003E8__locals34._003C_003E4__this.LDAJEIHECAE);
				CS_0024_003C_003E8__locals34.placement.GPMJNEKMNGG = ((CS_0024_003C_003E8__locals34.placement.IBABPPPKDJB != MLNEPHKNBIG.WallOrnament) ? CS_0024_003C_003E8__locals34._003C_003E4__this.LIAFOIADGNL(CS_0024_003C_003E8__locals34.hit.point) : 0);
				CS_0024_003C_003E8__locals34._003C_003E4__this.NLBCOCOPMOI(CS_0024_003C_003E8__locals34.roomId, CS_0024_003C_003E8__locals34._003C_003E4__this.LDAJEIHECAE, CS_0024_003C_003E8__locals34.hit, default, CNDFIBEEAAN: false);
				CS_0024_003C_003E8__locals34._003C_003E4__this.FEOCPEJHPHK(CS_0024_003C_003E8__locals34.roomId, CS_0024_003C_003E8__locals34.placement);
			}
		});
	}

	public void MFBBGOHOBAC(uint FGGOFDJBDKM)
	{
		if (ADFBFBNKJEA.ContainsKey(FGGOFDJBDKM))
		{
			return;
		}
		if (!NFNFKPJGFBN(FGGOFDJBDKM, out var JCMPGFFGENB))
		{
			LoggerHelper.Error($"[LobbyEdit] InitRoomGrid failed: no Ground colliders found for room {FGGOFDJBDKM}");
			return;
		}
		ADFBFBNKJEA.set_Item(FGGOFDJBDKM, JCMPGFFGENB);
		KLLDMIMADFA value = new KLLDMIMADFA();
		DKJOPGJNBBI.set_Item(FGGOFDJBDKM, value);
		BLFOEJILJML.IIHOPEBECLA(FGGOFDJBDKM);
		LCGEBHBODNI value2 = new LCGEBHBODNI(JCMPGFFGENB, this, BLFOEJILJML);
		MHLHGALFKMI.set_Item(FGGOFDJBDKM, value2);
		GMGJGICNBJH.set_Item(FGGOFDJBDKM, new List<PJOLOJOBHBJ>());
		EFKECIKECGC.set_Item(FGGOFDJBDKM, new Dictionary<uint, PJOLOJOBHBJ>());
		if (HIPOOHAOPAA == null)
		{
			HIPOOHAOPAA = new GCCJCEPFECO(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.transform);
			HIPOOHAOPAA.BNMIMODLHDJ();
		}
		PIEELHAFJED = FGGOFDJBDKM;
	}

	private static Vector3 LGIHGEDOHDE(Vector3 JIHAKLJLEHM, int GPMJNEKMNGG)
	{
		GPMJNEKMNGG = (GPMJNEKMNGG % 360 + 360) % 360;
		return GPMJNEKMNGG switch
		{
			0 => JIHAKLJLEHM, 
			90 => new Vector3(JIHAKLJLEHM.z, JIHAKLJLEHM.y, 0f - JIHAKLJLEHM.x), 
			180 => new Vector3(0f - JIHAKLJLEHM.x, JIHAKLJLEHM.y, 0f - JIHAKLJLEHM.z), 
			270 => new Vector3(0f - JIHAKLJLEHM.z, JIHAKLJLEHM.y, JIHAKLJLEHM.x), 
			_ => JIHAKLJLEHM, 
		};
	}

	private (bool valid, bool groundCheckFailed, HashSet<uint> allAllowedIds, Dictionary<Vector2Int, HashSet<uint>> perCellAllowedIds) HDOJGLLDBFJ(uint FGGOFDJBDKM, PJOLOJOBHBJ FGBBNAOCOJJ, List<Vector2Int> CGNLLOMBNLC, Vector3 NMKNAJPAIIM, int GPMJNEKMNGG, uint LOBBNIKCDDF, string EKIIHHPDCDG)
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		if (!FGBBNAOCOJJ.EMNLNGLKPEI)
		{
			Quaternion iIPIOOOFEIJ = Quaternion.Euler(0f, GPMJNEKMNGG, 0f);
			if (PGECOFJOKDH(FGGOFDJBDKM, FGBBNAOCOJJ, NMKNAJPAIIM, iIPIOOOFEIJ))
			{
				return (valid: false, groundCheckFailed: false, allAllowedIds: hashSet, perCellAllowedIds: null);
			}
			if (LOBBNIKCDDF != 0)
			{
				HashSet<uint> hashSet2 = JCLCECMEKLG(FGGOFDJBDKM, new HashSet<Vector2Int>(CGNLLOMBNLC), FGBBNAOCOJJ.FGCKOBMEKBH);
				hashSet2.Add(LOBBNIKCDDF);
				if (CDCMKJECODP(FGGOFDJBDKM, FGBBNAOCOJJ, NMKNAJPAIIM, iIPIOOOFEIJ, hashSet2))
				{
					return (valid: false, groundCheckFailed: false, allAllowedIds: hashSet, perCellAllowedIds: null);
				}
			}
		}
		if (!FGBBNAOCOJJ.EMNLNGLKPEI && LPHHNIBDMEN.Contains(FGBBNAOCOJJ.LCFFDOIJLOM) && FOAIAPPNHPD(FGGOFDJBDKM, FGBBNAOCOJJ, CGNLLOMBNLC, LOBBNIKCDDF, NMKNAJPAIIM, GPMJNEKMNGG))
		{
			return (valid: false, groundCheckFailed: false, allAllowedIds: hashSet, perCellAllowedIds: null);
		}
		if (!FGBBNAOCOJJ.EMNLNGLKPEI && OGBHCJNIPIB(FGBBNAOCOJJ.FCPGFIFHLFO) && EENJAJMMHJO(FGGOFDJBDKM, FGBBNAOCOJJ, LOBBNIKCDDF, NMKNAJPAIIM, GPMJNEKMNGG))
		{
			return (valid: false, groundCheckFailed: false, allAllowedIds: hashSet, perCellAllowedIds: null);
		}
		bool item = LIMPLOJPCMF(FGGOFDJBDKM, CGNLLOMBNLC, FGBBNAOCOJJ.FGCKOBMEKBH, FGBBNAOCOJJ.FCPGFIFHLFO, NMKNAJPAIIM, GPMJNEKMNGG, out var AEHJFIKHCDK);
		if (DDCBKGALFAI(FGGOFDJBDKM, FGBBNAOCOJJ, NMKNAJPAIIM, GPMJNEKMNGG))
		{
			return (valid: false, groundCheckFailed: item, allAllowedIds: hashSet, perCellAllowedIds: AEHJFIKHCDK);
		}
		if (IKJPNAFIKJC(FGGOFDJBDKM, FGBBNAOCOJJ.FGCKOBMEKBH, FGBBNAOCOJJ.FCPGFIFHLFO, NMKNAJPAIIM, GPMJNEKMNGG, CGNLLOMBNLC))
		{
			return (valid: false, groundCheckFailed: item, allAllowedIds: hashSet, perCellAllowedIds: AEHJFIKHCDK);
		}
		KLLDMIMADFA kLLDMIMADFA = GMEPIMBOOLN(FGGOFDJBDKM);
		if (kLLDMIMADFA != null)
		{
			foreach (uint item2 in kLLDMIMADFA.NEBOHADLHOC(FGBBNAOCOJJ.FGCKOBMEKBH))
			{
				if (item2 != FGBBNAOCOJJ.FGCKOBMEKBH)
				{
					hashSet.Add(item2);
				}
			}
		}
		if (LOBBNIKCDDF != 0 && MIJJBCDJAMC(FGGOFDJBDKM, LOBBNIKCDDF, out var FGBBNAOCOJJ2))
		{
			uint num = FGBBNAOCOJJ2.MDCJADGDMAD;
			while (num != 0)
			{
				hashSet.Add(num);
				if (!MIJJBCDJAMC(FGGOFDJBDKM, num, out var FGBBNAOCOJJ3))
				{
					break;
				}
				num = FGBBNAOCOJJ3.MDCJADGDMAD;
			}
		}
		if (LOBBNIKCDDF != 0)
		{
			EFHMDPMMDJG(FGGOFDJBDKM, CGNLLOMBNLC, FGBBNAOCOJJ, NMKNAJPAIIM, AEHJFIKHCDK);
		}
		FHAEDDGDNME(FGGOFDJBDKM, CGNLLOMBNLC, FGBBNAOCOJJ, NMKNAJPAIIM, GPMJNEKMNGG, AEHJFIKHCDK);
		LCGEBHBODNI lCGEBHBODNI = AKAONGMGPAB(FGGOFDJBDKM);
		if (lCGEBHBODNI != null)
		{
			uint iMBDBDFDNLH = FGBBNAOCOJJ.MDCJADGDMAD;
			FGBBNAOCOJJ.MDCJADGDMAD = LOBBNIKCDDF;
			bool flag = lCGEBHBODNI.NLIJKJNPNLF(FGGOFDJBDKM, FGBBNAOCOJJ, CGNLLOMBNLC, KDJHGPCBHLB(FGGOFDJBDKM), hashSet, EKIIHHPDCDG, AEHJFIKHCDK);
			FGBBNAOCOJJ.MDCJADGDMAD = iMBDBDFDNLH;
			if (!flag)
			{
				return (valid: false, groundCheckFailed: item, allAllowedIds: hashSet, perCellAllowedIds: AEHJFIKHCDK);
			}
		}
		return (valid: true, groundCheckFailed: item, allAllowedIds: hashSet, perCellAllowedIds: AEHJFIKHCDK);
	}

	private bool LGIPNHLBNPD(uint FGGOFDJBDKM, uint NOCNOKBDFDD, bool PKFIGKGMJCJ, bool CEFDHKJFFEE = false)
	{
		PGIHIPCEINC pGIHIPCEINC = new PGIHIPCEINC();
		pGIHIPCEINC._003C_003E4__this = this;
		pGIHIPCEINC.roomId = FGGOFDJBDKM;
		pGIHIPCEINC.isOutfitChange = CEFDHKJFFEE;
		pGIHIPCEINC.themeGroup = NOCNOKBDFDD;
		OEOHBJGGFKH oEOHBJGGFKH = FIKODBJHGOF(pGIHIPCEINC.roomId);
		if (oEOHBJGGFKH == null)
		{
			LoggerHelper.Error($"[CustomEdit] 房间 {pGIHIPCEINC.roomId} 网格未初始化，无法加载主题 {pGIHIPCEINC.themeGroup}");
			return false;
		}
		CICEIHNEBKK dataById = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(pGIHIPCEINC.themeGroup);
		if (dataById == null)
		{
			LoggerHelper.Error($"[CustomEdit] 找不到主题配置 theme_group={pGIHIPCEINC.themeGroup}");
			return false;
		}
		uint num = 0u;
		uint num2 = 0u;
		if (dataById.APLNPAKBEMJ != 0)
		{
			CICEIHNEBKK dataById2 = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(dataById.APLNPAKBEMJ);
			if (dataById2 == null)
			{
				LoggerHelper.Error("[CustomEdit] 找不到父主题配置 theme_group=" + dataById.APLNPAKBEMJ);
				return false;
			}
			num = dataById2.DBBILEEFMPI;
			num2 = dataById.EDCONHJIDOF;
		}
		else
		{
			num = dataById.DBBILEEFMPI;
		}
		DOCDMBPHLAF dataById3 = LKPKEOCIFAI.IDMBAGBLMNC.GetDataById(num);
		if (dataById3 == null || dataById3.BJHIGAPDGBP.Count == 0)
		{
			LoggerHelper.Error($"[CustomEdit] 主题 {pGIHIPCEINC.themeGroup} 的 pile_relation={num} 无对应 pile 配置");
			return false;
		}
		KLLDMIMADFA kLLDMIMADFA = GMEPIMBOOLN(pGIHIPCEINC.roomId);
		GBJJMOJLKNP(pGIHIPCEINC.roomId);
		if (!GMGJGICNBJH.TryGetValue(pGIHIPCEINC.roomId, out pGIHIPCEINC.placements))
		{
			pGIHIPCEINC.placements = new List<PJOLOJOBHBJ>();
			GMGJGICNBJH.set_Item(pGIHIPCEINC.roomId, pGIHIPCEINC.placements);
		}
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		Dictionary<uint, MFLBMHINIFA> dictionary2 = new Dictionary<uint, MFLBMHINIFA>();
		foreach (uint item in dataById3.BJHIGAPDGBP)
		{
			MFLBMHINIFA dataById4 = LKPKEOCIFAI.MOOIJAEABAI.GetDataById(item);
			if (dataById4 == null)
			{
				LoggerHelper.Error($"[CustomEdit] 主题 {pGIHIPCEINC.themeGroup} pile 配置 id={item} 缺失，跳过");
				continue;
			}
			uint num3 = dataById4.EMFLAKIJLKP;
			LEHLFIHMDPK dataById5 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(num3);
			if (dataById5 == null)
			{
				LoggerHelper.Error($"[CustomEdit] 主题 {pGIHIPCEINC.themeGroup} pile {item} 家具 {num3} 配置缺失，跳过");
				continue;
			}
			uint aNMNDKFBGLL = 0u;
			NCKCOELMFJL dataById6 = LKPKEOCIFAI.NBGBAELAJDE.GetDataById(dataById5.LEJCBAAFINL, ignoreEmpty: true);
			if (dataById6 != null)
			{
				foreach (uint item2 in dataById6.CBNANIEIDMO)
				{
					if (LKPKEOCIFAI.HENHKMNDKJH.GetDataById(item2).EDCONHJIDOF == num2)
					{
						aNMNDKFBGLL = item2;
						break;
					}
				}
			}
			Vector3 vector = oEOHBJGGFKH.JMMOANKCCOK;
			if (dataById4.CIFGCLAPDHI != null && dataById4.CIFGCLAPDHI.Count >= 3)
			{
				vector = new Vector3((float)dataById4.CIFGCLAPDHI[0], (float)dataById4.CIFGCLAPDHI[1], (float)dataById4.CIFGCLAPDHI[2]);
			}
			Vector3 vector2 = vector - oEOHBJGGFKH.JMMOANKCCOK;
			int x = Mathf.RoundToInt(vector2.x / OEOHBJGGFKH.NAHINAHLMEK);
			int y = Mathf.RoundToInt(vector2.z / OEOHBJGGFKH.NAHINAHLMEK);
			Vector2Int vector2Int = new Vector2Int(x, y);
			Vector3 nMKNAJPAIIM = oEOHBJGGFKH.ECODGCKNFCL(vector2Int);
			nMKNAJPAIIM.y = vector.y;
			int gPMJNEKMNGG = ODFPBAOGLBG(Mathf.RoundToInt((float)dataById4.LLKOLAIIBDB));
			uint fGCKOBMEKBH = PMAGECBKKJO(pGIHIPCEINC.roomId);
			HGOCGFLJGEH fMIMJPGEAEL = new HGOCGFLJGEH
			{
				FGGOFDJBDKM = pGIHIPCEINC.roomId,
				FGCKOBMEKBH = fGCKOBMEKBH,
				FCPGFIFHLFO = num3,
				ANMNDKFBGLL = aNMNDKFBGLL,
				CKCAOMJBIKB = vector2Int,
				IIDLNHFNHMB = nMKNAJPAIIM.y,
				GPMJNEKMNGG = gPMJNEKMNGG
			};
			PJOLOJOBHBJ pJOLOJOBHBJ = new PJOLOJOBHBJ
			{
				FMIMJPGEAEL = fMIMJPGEAEL,
				NMKNAJPAIIM = nMKNAJPAIIM,
				LCFFDOIJLOM = PHKJMGHOLCD(dataById5),
				EMBMPACLNEE = true
			};
			pGIHIPCEINC.placements.Add(pJOLOJOBHBJ);
			PFHOFEBNAKL(pGIHIPCEINC.roomId, pJOLOJOBHBJ);
			dictionary.set_Item(item, pJOLOJOBHBJ.FGCKOBMEKBH);
			dictionary2.set_Item(item, dataById4);
		}
		foreach (KeyValuePair<uint, uint> item3 in dictionary)
		{
			MFLBMHINIFA mFLBMHINIFA = dictionary2.get_Item(item3.Key);
			if (mFLBMHINIFA.NMMILDIJDLE == 0 || !dictionary.TryGetValue(mFLBMHINIFA.NMMILDIJDLE, out var value))
			{
				continue;
			}
			MIJJBCDJAMC(pGIHIPCEINC.roomId, item3.Value, out var FGBBNAOCOJJ);
			MIJJBCDJAMC(pGIHIPCEINC.roomId, value, out var FGBBNAOCOJJ2);
			if (FGBBNAOCOJJ != null && FGBBNAOCOJJ2 != null)
			{
				if (kLLDMIMADFA != null && !kLLDMIMADFA.EGHPPCJIHKA(FGBBNAOCOJJ.FGCKOBMEKBH, value))
				{
					FGBBNAOCOJJ.MDCJADGDMAD = 0u;
					continue;
				}
				FGBBNAOCOJJ.MDCJADGDMAD = value;
				FGBBNAOCOJJ2.HGBPLFLCJFI.Add(FGBBNAOCOJJ.FGCKOBMEKBH);
				BDKPMCMIMPI(FGBBNAOCOJJ, FGBBNAOCOJJ2);
			}
		}
		pGIHIPCEINC.pendingCount = 0;
		PAIMPECKCHM.set_Item(pGIHIPCEINC.roomId, true);
		using (List<PJOLOJOBHBJ>.Enumerator enumerator4 = pGIHIPCEINC.placements.GetEnumerator())
		{
			while (enumerator4.MoveNext())
			{
				JGJOGLIEHLN CS_0024_003C_003E8__locals31 = new JGJOGLIEHLN();
				CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1 = pGIHIPCEINC;
				CS_0024_003C_003E8__locals31.placement = enumerator4.Current;
				if (!CS_0024_003C_003E8__locals31.placement.EMBMPACLNEE)
				{
					continue;
				}
				int num4 = CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.pendingCount;
				CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.pendingCount = num4 + 1;
				IJNDAOGJKKD(CS_0024_003C_003E8__locals31.placement, PKFIGKGMJCJ, () =>
				{
					int num5 = CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.pendingCount;
					CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.pendingCount = num5 - 1;
					if (!CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1._003C_003E4__this.GMGJGICNBJH.ContainsKey(CS_0024_003C_003E8__locals31.placement.FGGOFDJBDKM))
					{
						CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1._003C_003E4__this.PAIMPECKCHM.Remove(CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.roomId);
					}
					else
					{
						if (!CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.isOutfitChange)
						{
							Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomDynamicFurnitureLoaded, CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1._003C_003E4__this, new uint[2]
							{
								CS_0024_003C_003E8__locals31.placement.FGGOFDJBDKM,
								CS_0024_003C_003E8__locals31.placement.FCPGFIFHLFO
							});
							Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomSingleFurnitureLoaded, CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1._003C_003E4__this, new uint[2]
							{
								CS_0024_003C_003E8__locals31.placement.FGGOFDJBDKM,
								CS_0024_003C_003E8__locals31.placement.FCPGFIFHLFO
							});
							if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FHBLCJGIGMF(CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.roomId))
							{
								Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1._003C_003E4__this, CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.roomId);
							}
						}
						if (CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.pendingCount <= 0)
						{
							CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1._003C_003E4__this.PAIMPECKCHM.Remove(CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.roomId);
							CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1._003C_003E4__this.NAIKMPDLJKF(CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.roomId);
							CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1._003C_003E4__this.KAMHFNPIAGN();
							LoggerHelper.Info($"[CustomEdit] 主题 {CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.themeGroup} 加载完成，房间 {CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.roomId} 共 {CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.placements.Count} 件家具");
						}
					}
				});
			}
		}
		if (pGIHIPCEINC.pendingCount <= 0)
		{
			NAIKMPDLJKF(pGIHIPCEINC.roomId);
			KAMHFNPIAGN();
			LoggerHelper.Info($"[CustomEdit] 主题 {pGIHIPCEINC.themeGroup} 加载完成，房间 {pGIHIPCEINC.roomId} 共 {pGIHIPCEINC.placements.Count} 件家具");
		}
		return true;
	}

	private static bool PMCFMCMKBFN(AIPOBJFNOMO ACCGGGPIHAM, AIPOBJFNOMO FMDHHEJLPML)
	{
		Vector3 gIANBBJADPH = FMDHHEJLPML.OEKBDIEELED - ACCGGGPIHAM.OEKBDIEELED;
		if (DEKONGGKPEJ(ACCGGGPIHAM, FMDHHEJLPML, gIANBBJADPH, ACCGGGPIHAM.HGBPFHBHDFG))
		{
			return false;
		}
		if (DEKONGGKPEJ(ACCGGGPIHAM, FMDHHEJLPML, gIANBBJADPH, ACCGGGPIHAM.EKIMNHAKOGA))
		{
			return false;
		}
		if (DEKONGGKPEJ(ACCGGGPIHAM, FMDHHEJLPML, gIANBBJADPH, ACCGGGPIHAM.LPJDOBEEDAF))
		{
			return false;
		}
		if (DEKONGGKPEJ(ACCGGGPIHAM, FMDHHEJLPML, gIANBBJADPH, FMDHHEJLPML.HGBPFHBHDFG))
		{
			return false;
		}
		if (DEKONGGKPEJ(ACCGGGPIHAM, FMDHHEJLPML, gIANBBJADPH, FMDHHEJLPML.EKIMNHAKOGA))
		{
			return false;
		}
		if (DEKONGGKPEJ(ACCGGGPIHAM, FMDHHEJLPML, gIANBBJADPH, FMDHHEJLPML.LPJDOBEEDAF))
		{
			return false;
		}
		if (DEKONGGKPEJ(ACCGGGPIHAM, FMDHHEJLPML, gIANBBJADPH, Vector3.Cross(ACCGGGPIHAM.HGBPFHBHDFG, FMDHHEJLPML.HGBPFHBHDFG)))
		{
			return false;
		}
		if (DEKONGGKPEJ(ACCGGGPIHAM, FMDHHEJLPML, gIANBBJADPH, Vector3.Cross(ACCGGGPIHAM.HGBPFHBHDFG, FMDHHEJLPML.EKIMNHAKOGA)))
		{
			return false;
		}
		if (DEKONGGKPEJ(ACCGGGPIHAM, FMDHHEJLPML, gIANBBJADPH, Vector3.Cross(ACCGGGPIHAM.HGBPFHBHDFG, FMDHHEJLPML.LPJDOBEEDAF)))
		{
			return false;
		}
		if (DEKONGGKPEJ(ACCGGGPIHAM, FMDHHEJLPML, gIANBBJADPH, Vector3.Cross(ACCGGGPIHAM.EKIMNHAKOGA, FMDHHEJLPML.HGBPFHBHDFG)))
		{
			return false;
		}
		if (DEKONGGKPEJ(ACCGGGPIHAM, FMDHHEJLPML, gIANBBJADPH, Vector3.Cross(ACCGGGPIHAM.EKIMNHAKOGA, FMDHHEJLPML.EKIMNHAKOGA)))
		{
			return false;
		}
		if (DEKONGGKPEJ(ACCGGGPIHAM, FMDHHEJLPML, gIANBBJADPH, Vector3.Cross(ACCGGGPIHAM.EKIMNHAKOGA, FMDHHEJLPML.LPJDOBEEDAF)))
		{
			return false;
		}
		if (DEKONGGKPEJ(ACCGGGPIHAM, FMDHHEJLPML, gIANBBJADPH, Vector3.Cross(ACCGGGPIHAM.LPJDOBEEDAF, FMDHHEJLPML.HGBPFHBHDFG)))
		{
			return false;
		}
		if (DEKONGGKPEJ(ACCGGGPIHAM, FMDHHEJLPML, gIANBBJADPH, Vector3.Cross(ACCGGGPIHAM.LPJDOBEEDAF, FMDHHEJLPML.EKIMNHAKOGA)))
		{
			return false;
		}
		if (DEKONGGKPEJ(ACCGGGPIHAM, FMDHHEJLPML, gIANBBJADPH, Vector3.Cross(ACCGGGPIHAM.LPJDOBEEDAF, FMDHHEJLPML.LPJDOBEEDAF)))
		{
			return false;
		}
		return true;
	}
}

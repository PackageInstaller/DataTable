using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.Darkov.BadgeDisplay;
using Lobby.Darkov.LootDisplay;
using Lobby.World;
using Lobby.World.Furniture;
using Lobby.World.Furniture.InteractDoor;
using LogEngine;
using Sirenix.Utilities;
using UnityEngine;

public class HJFIHDFHLNM : PNIJFNJEHDI
{
	public enum MFGCJEJKJNM
	{
		NoFurniture,
		HaveFurniture,
		Interacting
	}

	[CompilerGenerated]
	private sealed class LHAKNCNOPNG
	{
		public uint furnitureId;

		public LHAKNCNOPNG()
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

		internal int FNIFOBAGALC(MFIGHDBBMCJ arg)
		{
			if (!Singleton<ELCLECKEIGP>.Instance.LJHHGGIOGCN(furnitureId))
			{
				return 0;
			}
			return 1;
		}
	}

	[CompilerGenerated]
	private sealed class DCEHLNPKINH
	{
		public int loadDoorNum;

		public HJFIHDFHLNM _003C_003E4__this;

		public uint roomId;

		public DCEHLNPKINH()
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
	private sealed class KCKPAMEOBJE
	{
		public Camera mainCamera;

		public DCEHLNPKINH CS_0024_003C_003E8__locals1;

		public KCKPAMEOBJE()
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

		internal int OMBJDDOFKBF(uint a, uint b)
		{
			IMDMKIDNBDE dataById = LKPKEOCIFAI.FKIBPNEIPHK.GetDataById(a);
			if (dataById == null)
			{
				return 1;
			}
			IMDMKIDNBDE dataById2 = LKPKEOCIFAI.FKIBPNEIPHK.GetDataById(b);
			if (dataById2 == null)
			{
				return -1;
			}
			Vector3 b2 = dataById.FKJCIEMPALK;
			Vector3 b3 = dataById2.FKJCIEMPALK;
			return Vector3.Distance(mainCamera.transform.position, b2).CompareTo(Vector3.Distance(mainCamera.transform.position, b3));
		}
	}

	[CompilerGenerated]
	private sealed class AMLEGBMGOFO
	{
		public uint doorId;

		public KCKPAMEOBJE CS_0024_003C_003E8__locals2;

		public AMLEGBMGOFO()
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
	private sealed class DBCEMAPDFON
	{
		public IMDMKIDNBDE door;

		public OOCMCAKJEOO doorEntity;

		public AMLEGBMGOFO CS_0024_003C_003E8__locals3;

		public DBCEMAPDFON()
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

		internal void MMABNDBIJCL(GameObject doorGo)
		{
			int num;
			if (doorGo == null)
			{
				num = CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.loadDoorNum;
				CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.loadDoorNum = num - 1;
				if (CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.loadDoorNum <= 0)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomAllDoorLoaded, CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this, CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId);
				}
				return;
			}
			if (!CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.MNMDEDKFMBN.ContainsKey(CS_0024_003C_003E8__locals3.doorId))
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(doorGo);
				num = CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.loadDoorNum;
				CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.loadDoorNum = num - 1;
				if (CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.loadDoorNum <= 0)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomAllDoorLoaded, CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this, CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId);
				}
				return;
			}
			doorGo.transform.SetParent(CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.NGPMBOKDBKH);
			doorGo.transform.position = door.FKJCIEMPALK;
			doorGo.transform.localEulerAngles = door.NNIBKKIJDIO;
			doorGo.gameObject.name += $"_{CS_0024_003C_003E8__locals3.doorId}";
			LobbyDoor component = doorGo.GetComponent<LobbyDoor>();
			if (component != null)
			{
				doorEntity.FAGHHFMMNLH(component);
				doorEntity.PKBKGFGNFBL(CS_0024_003C_003E8__locals3.doorId);
			}
			num = CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.loadDoorNum;
			CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.loadDoorNum = num - 1;
			if (CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.loadDoorNum <= 0)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomAllDoorLoaded, CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this, CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId);
			}
		}
	}

	[CompilerGenerated]
	private sealed class DMEELCDNPOO
	{
		public Camera mainCamera;

		public HJFIHDFHLNM _003C_003E4__this;

		public uint roomId;

		public DMEELCDNPOO()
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

		internal int HNNJEALKPGB(LEHLFIHMDPK a, LEHLFIHMDPK b)
		{
			Vector3 b2 = a.KHIIAHDOGJN;
			Vector3 b3 = b.KHIIAHDOGJN;
			return Vector3.Distance(mainCamera.transform.position, b2).CompareTo(Vector3.Distance(mainCamera.transform.position, b3));
		}
	}

	[CompilerGenerated]
	private sealed class AGGNDEEIIPL
	{
		public LEHLFIHMDPK furnitureData;

		public DMEELCDNPOO CS_0024_003C_003E8__locals1;

		public AGGNDEEIIPL()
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
	private sealed class LFFLCAPNKDO
	{
		public bool isLoaded;

		public uint furnitureId;

		public AGGNDEEIIPL CS_0024_003C_003E8__locals2;

		public LFFLCAPNKDO()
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

		internal void OJNMCBELAHG(GameObject furnitureGo)
		{
			if (furnitureGo == null)
			{
				isLoaded = true;
				return;
			}
			if (!CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.LKBMIDOCGPH.ContainsKey(CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId) || CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.GKHHJOOGEEO.ContainsKey(furnitureId))
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(furnitureGo);
				isLoaded = true;
				return;
			}
			furnitureGo.transform.SetParent(CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.ABGHMLAENDC);
			furnitureGo.transform.position = CS_0024_003C_003E8__locals2.furnitureData.KHIIAHDOGJN;
			furnitureGo.transform.localEulerAngles = CS_0024_003C_003E8__locals2.furnitureData.CAEKEIIOBAJ;
			FurnitureBinding component = furnitureGo.GetComponent<FurnitureBinding>();
			KOALNCOOKKG kOALNCOOKKG = null;
			if (component != null)
			{
				component.DAEMAIHIPAL(CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId, furnitureId, NNDKKKIIBOH: true);
				kOALNCOOKKG = component.FurnitureEntity;
				CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.GKHHJOOGEEO.Add(furnitureId, kOALNCOOKKG);
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.IFMEGGNPICA(CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId, furnitureId);
			if (kOALNCOOKKG != null)
			{
				bool jLDANEKNAAH = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.KIAFHMOCHGL(CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId) && !CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.EABIFKGEJOK.Contains(furnitureId);
				kOALNCOOKKG.PBGFKLPHAOP(jLDANEKNAAH);
				kOALNCOOKKG.LCEFKAIFIOK();
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.NNMHAHDJIGK(CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId, furnitureId);
			CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.EENLEOJHMGF(furnitureGo);
			isLoaded = true;
		}
	}

	[CompilerGenerated]
	private sealed class FLMIKPLDMHI : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HJFIHDFHLNM _003C_003E4__this;

		public uint roomId;

		public List<uint> furnitureIds;

		private DMEELCDNPOO _003C_003E8__1;

		private LFFLCAPNKDO _003C_003E8__2;

		private List<LEHLFIHMDPK> _003CrangeFurnitureDatas_003E5__2;

		private List<LEHLFIHMDPK>.Enumerator _003C_003E7__wrap2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (1 == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (1 == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap2/*cast due to constrained. prefix*/).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		public FLMIKPLDMHI(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		private bool MoveNext()
		{
			bool result;
			try
			{
				int num = _003C_003E1__state;
				HJFIHDFHLNM hJFIHDFHLNM = _003C_003E4__this;
				if (num == 0)
				{
					_003C_003E1__state = -1;
					_003C_003E8__1 = new DMEELCDNPOO();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.roomId = roomId;
					Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN();
					List<LEHLFIHMDPK> list = new List<LEHLFIHMDPK>();
					_003CrangeFurnitureDatas_003E5__2 = new List<LEHLFIHMDPK>();
					List<uint> list2 = new List<uint>();
					foreach (uint item in hJFIHDFHLNM.DKJKLJPFDBN(_003C_003E8__1.roomId, furnitureIds))
					{
						LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item);
						if (dataById == null)
						{
							continue;
						}
						if ((dataById.JIIPDDKNOML == 1 || dataById.JIIPDDKNOML == 2) && dataById.PKIOIDKPECP != MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curSelFlowerRoomId)
						{
							list2.Add(item);
							continue;
						}
						list.Add(dataById);
						if (transform != null)
						{
							Vector3 b = dataById.KHIIAHDOGJN;
							if (Vector3.Distance(transform.position, b) <= AFNAEDFAIAI.AJNMNFHPCLH)
							{
								_003CrangeFurnitureDatas_003E5__2.Add(dataById);
							}
						}
					}
					if (list2.Count > 0)
					{
						foreach (uint item2 in list2)
						{
							if (hJFIHDFHLNM.GKHHJOOGEEO.TryGetValue(item2, out var value))
							{
								value.MHEEICBDOEE();
								hJFIHDFHLNM.GKHHJOOGEEO.Remove(item2);
							}
						}
					}
					if (_003CrangeFurnitureDatas_003E5__2.Count <= 0)
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomRangeDynamicFurnitureLoaded, hJFIHDFHLNM, _003C_003E8__1.roomId);
					}
					_003C_003E8__1.mainCamera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
					if (_003C_003E8__1.mainCamera != null)
					{
						list.Sort((LEHLFIHMDPK a, LEHLFIHMDPK lEHLFIHMDPK) =>
						{
							Vector3 b2 = a.KHIIAHDOGJN;
							Vector3 b3 = lEHLFIHMDPK.KHIIAHDOGJN;
							return Vector3.Distance(_003C_003E8__1.mainCamera.transform.position, b2).CompareTo(Vector3.Distance(_003C_003E8__1.mainCamera.transform.position, b3));
						});
					}
					_003C_003E7__wrap2 = list.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_04ff;
				}
				if (num == 1)
				{
					_003C_003E1__state = -3;
					goto IL_03ec;
				}
				result = false;
				goto end_IL_0000;
				IL_04ff:
				while (true)
				{
					if (_003C_003E7__wrap2.MoveNext())
					{
						AGGNDEEIIPL aGGNDEEIIPL = new AGGNDEEIIPL();
						aGGNDEEIIPL.CS_0024_003C_003E8__locals1 = _003C_003E8__1;
						aGGNDEEIIPL.furnitureData = _003C_003E7__wrap2.Current;
						_003C_003E8__2 = new LFFLCAPNKDO();
						_003C_003E8__2.CS_0024_003C_003E8__locals2 = aGGNDEEIIPL;
						if (!hJFIHDFHLNM.LKBMIDOCGPH.ContainsKey(_003C_003E8__2.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId))
						{
							result = false;
							CFLOAMBEKHM();
							break;
						}
						_003C_003E8__2.furnitureId = _003C_003E8__2.CS_0024_003C_003E8__locals2.furnitureData.ONFNKGIOIAH;
						if (hJFIHDFHLNM.GKHHJOOGEEO.ContainsKey(_003C_003E8__2.furnitureId) || MFOJJCADFLK.FNGCCMMKDEK(_003C_003E8__2.CS_0024_003C_003E8__locals2.furnitureData.KBBFODEPNLK))
						{
							if (_003CrangeFurnitureDatas_003E5__2.Remove(_003C_003E8__2.CS_0024_003C_003E8__locals2.furnitureData) && _003CrangeFurnitureDatas_003E5__2.Count == 0)
							{
								Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomRangeDynamicFurnitureLoaded, hJFIHDFHLNM, _003C_003E8__2.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId);
							}
							continue;
						}
						_003C_003E8__2.isLoaded = false;
						string lOFOELMBDBM = ((_003C_003E8__2.CS_0024_003C_003E8__locals2.furnitureData.JOFIAMOEKMI == 3) ? (_003C_003E8__2.CS_0024_003C_003E8__locals2.furnitureData.KBBFODEPNLK + BNBIEELLEML.GAFDJMEFEJO()) : _003C_003E8__2.CS_0024_003C_003E8__locals2.furnitureData.KBBFODEPNLK);
						Singleton<JIHMNDGPNMF>.Instance.OJLLFBELLFB(lOFOELMBDBM, (GameObject furnitureGo) =>
						{
							if (furnitureGo == null)
							{
								_003C_003E8__2.isLoaded = true;
							}
							else if (!_003C_003E8__2.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.LKBMIDOCGPH.ContainsKey(_003C_003E8__2.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId) || _003C_003E8__2.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.GKHHJOOGEEO.ContainsKey(_003C_003E8__2.furnitureId))
							{
								Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(furnitureGo);
								_003C_003E8__2.isLoaded = true;
							}
							else
							{
								furnitureGo.transform.SetParent(_003C_003E8__2.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.ABGHMLAENDC);
								furnitureGo.transform.position = _003C_003E8__2.CS_0024_003C_003E8__locals2.furnitureData.KHIIAHDOGJN;
								furnitureGo.transform.localEulerAngles = _003C_003E8__2.CS_0024_003C_003E8__locals2.furnitureData.CAEKEIIOBAJ;
								FurnitureBinding component = furnitureGo.GetComponent<FurnitureBinding>();
								KOALNCOOKKG kOALNCOOKKG = null;
								if (component != null)
								{
									component.DAEMAIHIPAL(_003C_003E8__2.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId, _003C_003E8__2.furnitureId, NNDKKKIIBOH: true);
									kOALNCOOKKG = component.FurnitureEntity;
									_003C_003E8__2.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.GKHHJOOGEEO.Add(_003C_003E8__2.furnitureId, kOALNCOOKKG);
								}
								MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.IFMEGGNPICA(_003C_003E8__2.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId, _003C_003E8__2.furnitureId);
								if (kOALNCOOKKG != null)
								{
									bool jLDANEKNAAH = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.KIAFHMOCHGL(_003C_003E8__2.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId) && !_003C_003E8__2.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.EABIFKGEJOK.Contains(_003C_003E8__2.furnitureId);
									kOALNCOOKKG.PBGFKLPHAOP(jLDANEKNAAH);
									kOALNCOOKKG.LCEFKAIFIOK();
								}
								MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.NNMHAHDJIGK(_003C_003E8__2.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId, _003C_003E8__2.furnitureId);
								_003C_003E8__2.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.EENLEOJHMGF(furnitureGo);
								_003C_003E8__2.isLoaded = true;
							}
						});
						goto IL_03ec;
					}
					CFLOAMBEKHM();
					_003C_003E7__wrap2 = default;
					if (hJFIHDFHLNM.LKBMIDOCGPH.ContainsKey(_003C_003E8__1.roomId))
					{
						hJFIHDFHLNM.LKBMIDOCGPH.Remove(_003C_003E8__1.roomId);
					}
					if (LobbyHelper.LFOGANBBAFE(_003C_003E8__1.roomId))
					{
						if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.FHBLCJGIGMF(_003C_003E8__1.roomId))
						{
							Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, hJFIHDFHLNM, _003C_003E8__1.roomId);
						}
					}
					else
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, hJFIHDFHLNM, _003C_003E8__1.roomId);
					}
					result = false;
					break;
				}
				goto end_IL_0000;
				IL_03ec:
				if (_003C_003E8__2.isLoaded)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomDynamicFurnitureLoaded, hJFIHDFHLNM, new uint[2]
					{
						_003C_003E8__2.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId,
						_003C_003E8__2.furnitureId
					});
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomSingleFurnitureLoaded, hJFIHDFHLNM, new uint[2]
					{
						_003C_003E8__2.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId,
						_003C_003E8__2.furnitureId
					});
					if (hJFIHDFHLNM.IEIAFCGFBHG(_003C_003E8__2.furnitureId) != null)
					{
						hJFIHDFHLNM.AIGBAHKCGGD(_003C_003E8__2.furnitureId);
					}
					if (_003CrangeFurnitureDatas_003E5__2.Remove(_003C_003E8__2.CS_0024_003C_003E8__locals2.furnitureData) && _003CrangeFurnitureDatas_003E5__2.Count == 0)
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomRangeDynamicFurnitureLoaded, hJFIHDFHLNM, _003C_003E8__2.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId);
					}
					_003C_003E8__2 = null;
					goto IL_04ff;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				result = true;
				end_IL_0000:;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
			return result;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					CFLOAMBEKHM();
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class PPMINNEEDKE
	{
		public Action callback;

		public HJFIHDFHLNM _003C_003E4__this;

		public uint roomId;

		public PPMINNEEDKE()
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

		internal void KNAGKBPFIGI()
		{
			callback?.Invoke();
			_003C_003E4__this.CEDFFFFACIA(roomId);
		}
	}

	[CompilerGenerated]
	private sealed class AEPFJGOCCFJ
	{
		public uint roomId;

		public HJFIHDFHLNM _003C_003E4__this;

		public bool isLoaded;

		internal void ANCLMBBANIF(GameObject obj)
		{
			obj.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.transform, worldPositionStays: false);
			bool jLDANEKNAAH = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.KIAFHMOCHGL(roomId) && !_003C_003E4__this.DODBMBLGMGN.Contains(roomId);
			obj.KJKHOEOBEPE(jLDANEKNAAH);
			_003C_003E4__this.PNMIPPBJDJL.set_Item(roomId, obj);
			isLoaded = true;
		}

		public AEPFJGOCCFJ()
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
	private sealed class AKMLDJBDKMA : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public uint roomId;

		public HJFIHDFHLNM _003C_003E4__this;

		public string path;

		private AEPFJGOCCFJ _003C_003E8__1;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0002: ldloc 0 (out-of-bounds)*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0002: ldloc 0 (out-of-bounds)*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public AKMLDJBDKMA(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			HJFIHDFHLNM hJFIHDFHLNM = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003C_003E8__1 = new AEPFJGOCCFJ();
				_003C_003E8__1.roomId = roomId;
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				_003C_003E8__1.isLoaded = false;
				if (hJFIHDFHLNM.PNMIPPBJDJL.TryGetValue(_003C_003E8__1.roomId, out var _))
				{
					_003C_003E8__1.isLoaded = true;
					break;
				}
				Singleton<JIHMNDGPNMF>.Instance.FMKIMMPOMEK(path, (GameObject obj) =>
				{
					obj.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.transform, worldPositionStays: false);
					bool jLDANEKNAAH = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.KIAFHMOCHGL(_003C_003E8__1.roomId) && !_003C_003E8__1._003C_003E4__this.DODBMBLGMGN.Contains(_003C_003E8__1.roomId);
					obj.KJKHOEOBEPE(jLDANEKNAAH);
					_003C_003E8__1._003C_003E4__this.PNMIPPBJDJL.set_Item(_003C_003E8__1.roomId, obj);
					_003C_003E8__1.isLoaded = true;
				});
				break;
			}
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (!_003C_003E8__1.isLoaded)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class JDEELPFPDPM
	{
		public Transform player;

		public JDEELPFPDPM()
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

		internal float OEMAKDNGHFA(IHHBMCADHEK x)
		{
			uint num = x.IJGFCLHOGPL();
			if (num == 0)
			{
				return float.MaxValue;
			}
			KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(num);
			if (dataById == null)
			{
				return float.MaxValue;
			}
			if (x.GCOOLHFBGDC() == null)
			{
				return float.MaxValue;
			}
			Vector3 b = x.GCOOLHFBGDC().transform.TransformPoint(NFDAGKBGOFP(dataById));
			return Vector3.Distance(player.position, b);
		}
	}

	[CompilerGenerated]
	private sealed class MNLEHIAJJDH
	{
		public Transform player;

		internal int DEACJANBOMM(KOALNCOOKKG a, KOALNCOOKKG b)
		{
			GameObject gameObject = a.GBNCDMBLKMC();
			GameObject gameObject2 = b.GBNCDMBLKMC();
			if (gameObject == null)
			{
				return 1;
			}
			if (gameObject2 == null)
			{
				return -1;
			}
			Vector3 position = gameObject.transform.position;
			Vector3 position2 = gameObject2.transform.position;
			return Vector3.Distance(player.position, position).CompareTo(Vector3.Distance(player.position, position2));
		}

		public MNLEHIAJJDH()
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

	public static string JPLLGNKKCMN = "Assets/Config/Lobby/Data/Furniture/FurnitureSpotLocalData.json";

	private static Dictionary<uint, AnchorInfo> OBGHEBMEIAA = new Dictionary<uint, AnchorInfo>();

	private Transform NGPMBOKDBKH;

	private Transform ABGHMLAENDC;

	private Transform KOLMKJBPFKK;

	private List<uint> KIHGMIIOCAF = new List<uint>();

	[CompilerGenerated]
	private uint GIGBBDNGOCE__BackingField;

	[CompilerGenerated]
	private KLDJMLMACHB CADGFFCDKMH__BackingField;

	public MFGCJEJKJNM ODNLJCLKNAI;

	private Dictionary<uint, KOALNCOOKKG> PLBJOMJBDEL = new Dictionary<uint, KOALNCOOKKG>();

	private List<IHHBMCADHEK> AOKBIHGLJLN = new List<IHHBMCADHEK>();

	private List<PNHHNAFLGMA> HNNOFNFGJAP = new List<PNHHNAFLGMA>();

	private Dictionary<uint, List<uint>> EGMMNLENLCP = new Dictionary<uint, List<uint>>();

	private Dictionary<uint, OOCMCAKJEOO> MNMDEDKFMBN = new Dictionary<uint, OOCMCAKJEOO>();

	private Dictionary<uint, List<uint>> GIDOFIFPLDM = new Dictionary<uint, List<uint>>();

	private Dictionary<uint, KOALNCOOKKG> GKHHJOOGEEO = new Dictionary<uint, KOALNCOOKKG>();

	private Dictionary<uint, IEnumerator> LKBMIDOCGPH = new Dictionary<uint, IEnumerator>();

	private HashSet<uint> EABIFKGEJOK = new HashSet<uint>();

	private Dictionary<uint, GameObject> PNMIPPBJDJL = new Dictionary<uint, GameObject>();

	private Dictionary<uint, IEnumerator> FLDLJLBHHGD = new Dictionary<uint, IEnumerator>();

	private HashSet<uint> DODBMBLGMGN = new HashSet<uint>();

	private uint DGAGJHJNKBK;

	private HashSet<IHHBMCADHEK> HIPCFDMHBKC = new HashSet<IHHBMCADHEK>();

	private List<uint> FJHHHGOEBFH = new List<uint>();

	private List<uint> LOHGNPGHEOC = new List<uint>();

	private DarkovLootSceneBinding KDKGAOMKDCC;

	private uint? ILAOIEBHGFE;

	private KDLPIMMJOOH BPDJAFJGMPJ;

	private bool MOMPELBLMNI;

	private bool PFLILBFHNEM = true;

	private DarkovBadgeDisplayBinding DNFMMHEBKBF;

	public Transform FBNHHAFOGMH => ABGHMLAENDC;

	public Transform DBMIKNOKFJC => KOLMKJBPFKK;

	public uint JFEMACNFDFG
	{
		[CompilerGenerated]
		get
		{
			return GIGBBDNGOCE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GIGBBDNGOCE__BackingField = value;
		}
	}

	public KLDJMLMACHB FJKJLKDANFK
	{
		[CompilerGenerated]
		get
		{
			return CADGFFCDKMH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CADGFFCDKMH__BackingField = value;
		}
	}

	private void HEIKJFMGCLA(uint FGGOFDJBDKM)
	{
		if (LKBMIDOCGPH.TryGetValue(FGGOFDJBDKM, out var value))
		{
			GameRoot.Instance.StopCoroutine(value);
			LKBMIDOCGPH.Remove(FGGOFDJBDKM);
		}
		if (GIDOFIFPLDM.TryGetValue(FGGOFDJBDKM, out var value2))
		{
			LKBMIDOCGPH.set_Item(FGGOFDJBDKM, CCEIFPJNHDL(FGGOFDJBDKM, value2));
			GameRoot.Instance.StartCoroutine(LKBMIDOCGPH.get_Item(FGGOFDJBDKM));
			return;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomRangeDynamicFurnitureLoaded, this, FGGOFDJBDKM);
		if (LobbyHelper.LFOGANBBAFE(FGGOFDJBDKM))
		{
			if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.FHBLCJGIGMF(FGGOFDJBDKM))
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, this, FGGOFDJBDKM);
			}
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, this, FGGOFDJBDKM);
		}
	}

	private void IKLLHIKDFFH()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.RoomDynamicFurnitureLoaded, PMONCLIBCDJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.DarkovLootSnapshotChanged, HGMFCNDJEMM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.DarkovBadgeDisplayChanged, LBMBNKJGGNH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(5000u, LAJACJMPJAI);
		foreach (BGKPBIPLNAN item in LKPKEOCIFAI.IPJACOGDCJK.GetList())
		{
			Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ(DIMDDAKHCEB.BKPOIONBKOK(item.NEHAAJCANMG));
		}
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/Lobby/DarkovBadge");
		KDKGAOMKDCC?.KDGFGLDKNDP(PPDKKLPAAIC: false);
		KDKGAOMKDCC = null;
		ILAOIEBHGFE = null;
		BPDJAFJGMPJ = null;
		MOMPELBLMNI = false;
		PFLILBFHNEM = true;
		DNFMMHEBKBF = null;
	}

	public static bool DMAJDNGIHPD(GPDCPOHFKPD FPGEFLMBLHH, out float MEEPBPJJGMN)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LNMFLPBIOAN)
		{
			MEEPBPJJGMN = float.MaxValue;
			return false;
		}
		MEEPBPJJGMN = float.MaxValue;
		GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ();
		if (null == gameObject)
		{
			return false;
		}
		float num = LKPKEOCIFAI.IHMIGPPBMCB.MJHJDFCMLIO;
		Transform transform = null;
		transform = ((FPGEFLMBLHH.CJGMPBIJDOL != BMBAMAFMGMP.Path && FPGEFLMBLHH.CJGMPBIJDOL != BMBAMAFMGMP.IdleAnim) ? FPGEFLMBLHH.PPJGFEAOAKE : FPGEFLMBLHH.MFACLPCMNHE());
		if (transform == null)
		{
			return false;
		}
		MEEPBPJJGMN = Vector3.Distance(transform.position, gameObject.transform.position);
		if (MEEPBPJJGMN > num)
		{
			return false;
		}
		double num2 = LKPKEOCIFAI.IHMIGPPBMCB.LONNLAJADIN;
		Vector3 normalized = (gameObject.transform.position - transform.position).normalized;
		Vector3 normalized2 = new Vector3(normalized.x, 0f, normalized.z).normalized;
		float num3 = Vector3.Angle(new Vector3(transform.up.x, 0f, transform.up.z).normalized, normalized2);
		if ((double)num3 > num2 / 2.0)
		{
			return false;
		}
		if (Vector3.Dot(gameObject.transform.forward, transform.position - gameObject.transform.position) > 0f)
		{
			num3 = Vector3.Angle(gameObject.transform.forward, transform.position - gameObject.transform.position);
			num2 = LKPKEOCIFAI.IHMIGPPBMCB.JGMKLMGHFHK;
			if ((double)num3 > num2 * 0.5)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private void JOJIMFDKECB()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.RoomDynamicFurnitureLoaded, PMONCLIBCDJ);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.DarkovLootSnapshotChanged, HGMFCNDJEMM);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.DarkovBadgeDisplayChanged, LBMBNKJGGNH);
		Singleton<MessageSystemEx>.Instance.AddListener(5000u, LAJACJMPJAI);
		BPDJAFJGMPJ = Singleton<ELCLECKEIGP>.Instance.GNPDCFPAEPP;
		LKPKEOCIFAI.IPJACOGDCJK.ForcePreLoadAll();
		foreach (BGKPBIPLNAN item in LKPKEOCIFAI.IPJACOGDCJK.GetList())
		{
			string jOKMLKMJMFD = DIMDDAKHCEB.BKPOIONBKOK(item.NEHAAJCANMG);
			Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(jOKMLKMJMFD, MPMMHGCLPLD, 0u, BPKBEEDKILM: false, item.NEHAAJCANMG);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(jOKMLKMJMFD);
		}
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Lobby/DarkovBadge", JHOEFLPMFGI);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Lobby/DarkovBadge");
	}

	private void FACDDABNPNG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = DKMPBDOFJNA.NGKDJOAJPGD.ToString().KBPCOLMMOPB();
		if (num == 0 || LKPKEOCIFAI.BKAOPPINNMM.GetDataById(num) == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, KOALNCOOKKG> item in PLBJOMJBDEL)
		{
			item.Value.DDADKNNALBM();
		}
	}

	private void AIIBJKFCJGB(uint FGGOFDJBDKM)
	{
		if (LKBMIDOCGPH.TryGetValue(FGGOFDJBDKM, out var value))
		{
			GameRoot.Instance.StopCoroutine(value);
			LKBMIDOCGPH.Remove(FGGOFDJBDKM);
		}
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, KOALNCOOKKG> item in GKHHJOOGEEO)
		{
			if (item.Value.FGGOFDJBDKM == FGGOFDJBDKM)
			{
				list.Add(item.Key);
			}
		}
		foreach (uint item2 in list)
		{
			GFJMAAEDKFA(item2);
		}
	}

	internal void OGIMELBPMAF()
	{
		foreach (KOALNCOOKKG value in PLBJOMJBDEL.Values)
		{
			if (!value.MLLIOADHKLB)
			{
				value.OGIMELBPMAF();
			}
		}
		LobbyHelper lobbyHelper = MonoSingleton<LobbyHelper>.IMEHFOJFKKB;
		List<uint> fJFOIGBJBOF = lobbyHelper.LobbySceneManager.FJFOIGBJBOF;
		if (fJFOIGBJBOF == null)
		{
			return;
		}
		foreach (uint item in fJFOIGBJBOF)
		{
			foreach (PJOLOJOBHBJ item2 in lobbyHelper.CustomEditMgr.KDJHGPCBHLB(item))
			{
				item2.ELMFNGIGAFA?.OGIMELBPMAF();
			}
		}
	}

	public static Vector3 NFDAGKBGOFP(KIFAHDCJPML DKAFGABDJLJ)
	{
		if (DKAFGABDJLJ == null)
		{
			return Vector3.zero;
		}
		KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(DKAFGABDJLJ.ELMFPICBGKN);
		if (OBGHEBMEIAA.TryGetValue(DKAFGABDJLJ.ENJFAHGNLKK, out var value) && value != null)
		{
			return value.OIOBNKFMFLF();
		}
		if (kOALNCOOKKG == null || kOALNCOOKKG.GBNCDMBLKMC() == null)
		{
			return DKAFGABDJLJ.KHIIAHDOGJN;
		}
		FurnitureSpot furnitureSpot = kOALNCOOKKG.KCGOKEBMBGA;
		if (furnitureSpot == null)
		{
			return DKAFGABDJLJ.KHIIAHDOGJN;
		}
		return furnitureSpot.KMHHBACAMJP(DKAFGABDJLJ.IEFEGJGGKMH)?.SpotLocation ?? DKAFGABDJLJ.KHIIAHDOGJN;
	}

	public void CHICLJNEOAB(IHHBMCADHEK KNCFMAMBNIP)
	{
		if (!AOKBIHGLJLN.Contains(KNCFMAMBNIP))
		{
			AOKBIHGLJLN.Add(KNCFMAMBNIP);
			if (KNCFMAMBNIP is PNHHNAFLGMA)
			{
				HNNOFNFGJAP.Add(KNCFMAMBNIP as PNHHNAFLGMA);
			}
		}
	}

	public void FPAHJNMANEB()
	{
		ODNLJCLKNAI = MFGCJEJKJNM.NoFurniture;
	}

	private void FGIFJLHKNOM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint key = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		if (PLBJOMJBDEL.TryGetValue(key, out var value))
		{
			value.DDADKNNALBM();
		}
	}

	private bool FFJJAMGKPKG(bool LJAEDIOCCLB)
	{
		if (KDKGAOMKDCC == null)
		{
			return false;
		}
		KDLPIMMJOOH kDLPIMMJOOH = Singleton<ELCLECKEIGP>.Instance.GNPDCFPAEPP;
		KDKGAOMKDCC.DLIJGDDBLJC(kDLPIMMJOOH);
		if (kDLPIMMJOOH == null || kDLPIMMJOOH.JICINJDPCJL == 0)
		{
			return false;
		}
		if (!JHHAMJHEILC.LFADEGHMJCH(kDLPIMMJOOH.JICINJDPCJL, out var LPKBAELNKLH, out var PGJKIKKCAPJ))
		{
			LoggerHelper.Error(PGJKIKKCAPJ);
			return false;
		}
		uint num = ILAOIEBHGFE ?? kDLPIMMJOOH.EAEOPJLJAPA;
		if (!LPKBAELNKLH.GDKHJELEOOO(num, out var _))
		{
			LoggerHelper.Error($"Invalid Darkov loot wall {num} for season {LPKBAELNKLH.NEHAAJCANMG}; expected 0 or {LPKBAELNKLH.HFECNFHCGGM}.");
			return false;
		}
		return KDKGAOMKDCC.KLFOPOFAHDH(LPKBAELNKLH, num, LJAEDIOCCLB);
	}

	private void PBOCAPDEOKF()
	{
		LKPKEOCIFAI.JIBMJKOPLEJ.GetList().ForEach((NGGBAOMODNK roomData) =>
		{
			if (roomData.DJGPIFCAILJ == 3)
			{
				using (IEnumerator<uint> enumerator = LKPKEOCIFAI.AGKFOALJKCC.GetDataById(roomData.PKIOIDKPECP).HGDCIDANMCL.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						LHAKNCNOPNG CS_0024_003C_003E8__locals4 = new LHAKNCNOPNG();
						CS_0024_003C_003E8__locals4.furnitureId = enumerator.Current;
						LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(CS_0024_003C_003E8__locals4.furnitureId);
						if (dataById != null && dataById.ICHENGEAMGJ > 1)
						{
							Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(DIMDDAKHCEB.EOBABICHDEA(dataById.ICHENGEAMGJ, CS_0024_003C_003E8__locals4.furnitureId), (MFIGHDBBMCJ arg) => Singleton<ELCLECKEIGP>.Instance.LJHHGGIOGCN(CS_0024_003C_003E8__locals4.furnitureId) ? 1 : 0);
						}
					}
				}
			}
		});
	}

	private void LAJACJMPJAI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("Main/Lobby/DarkovLoot");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Lobby/DarkovBadge");
		KDKGAOMKDCC?.DLIJGDDBLJC(Singleton<ELCLECKEIGP>.Instance.GNPDCFPAEPP);
	}

	private void LMMOEOFNFJO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DIIPMHFOPOD dIIPMHFOPOD = (DIIPMHFOPOD)DKMPBDOFJNA.NGKDJOAJPGD;
		PFJHLGOENLG(dIIPMHFOPOD.HGDCIDANMCL);
	}

	public List<KOALNCOOKKG> FCNNFCGKCED(uint FGGOFDJBDKM)
	{
		List<KOALNCOOKKG> list = new List<KOALNCOOKKG>();
		foreach (KeyValuePair<uint, KOALNCOOKKG> item in PLBJOMJBDEL)
		{
			KOALNCOOKKG value = item.Value;
			if (value.FGGOFDJBDKM == FGGOFDJBDKM)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public void HJHOFADOCIJ(KOALNCOOKKG DKCCIKDMMLJ)
	{
		if (PLBJOMJBDEL.ContainsKey(DKCCIKDMMLJ.FCPGFIFHLFO))
		{
			if (!DKCCIKDMMLJ.MLLIOADHKLB)
			{
				LoggerHelper.Error($"有重复的furnitureId添加:{DKCCIKDMMLJ.FCPGFIFHLFO}");
			}
			PLBJOMJBDEL.set_Item(DKCCIKDMMLJ.FCPGFIFHLFO, DKCCIKDMMLJ);
		}
		else
		{
			PLBJOMJBDEL.Add(DKCCIKDMMLJ.FCPGFIFHLFO, DKCCIKDMMLJ);
		}
	}

	private void IFDACBKKICN(uint FGGOFDJBDKM)
	{
		if (!EGMMNLENLCP.TryGetValue(FGGOFDJBDKM, out var value))
		{
			return;
		}
		foreach (uint item in value)
		{
			if (MNMDEDKFMBN.TryGetValue(item, out var value2))
			{
				value2.NMGJODNHENG(FGGOFDJBDKM);
				if (value2.LJDLJALIBHE() <= 0)
				{
					MNMDEDKFMBN.Remove(item);
					value2.MHEEICBDOEE();
				}
			}
		}
	}

	private void AHGKPPGFPCD()
	{
		JDEELPFPDPM CS_0024_003C_003E8__locals3 = new JDEELPFPDPM();
		if (ODNLJCLKNAI == MFGCJEJKJNM.Interacting)
		{
			return;
		}
		HIPCFDMHBKC.Clear();
		uint num = 0u;
		for (int num2 = AOKBIHGLJLN.Count - 1; num2 >= 0; num2--)
		{
			IHHBMCADHEK iHHBMCADHEK = AOKBIHGLJLN.get_Item(num2);
			if (iHHBMCADHEK == null || (iHHBMCADHEK is UnityEngine.Object obj && obj == null))
			{
				AOKBIHGLJLN.RemoveAt(num2);
			}
			else
			{
				if (iHHBMCADHEK is KODADNOCELN kODADNOCELN)
				{
					kODADNOCELN.Update();
				}
				if (iHHBMCADHEK.BGEKJGFPAPK())
				{
					HIPCFDMHBKC.Add(iHHBMCADHEK);
					num += iHHBMCADHEK.ECPJNEDJIEA();
				}
			}
		}
		if (num == DGAGJHJNKBK)
		{
			return;
		}
		DGAGJHJNKBK = num;
		ODNLJCLKNAI = ((num != 0) ? MFGCJEJKJNM.HaveFurniture : MFGCJEJKJNM.NoFurniture);
		CS_0024_003C_003E8__locals3.player = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN();
		if (CS_0024_003C_003E8__locals3.player != null)
		{
			HIPCFDMHBKC = HIPCFDMHBKC.OrderBy((IHHBMCADHEK x) =>
			{
				uint num3 = x.IJGFCLHOGPL();
				if (num3 == 0)
				{
					return float.MaxValue;
				}
				KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(num3);
				if (dataById == null)
				{
					return float.MaxValue;
				}
				if (x.GCOOLHFBGDC() == null)
				{
					return float.MaxValue;
				}
				Vector3 b = x.GCOOLHFBGDC().transform.TransformPoint(NFDAGKBGOFP(dataById));
				return Vector3.Distance(CS_0024_003C_003E8__locals3.player.position, b);
			}).ToHashSet();
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.SwitchInteractBtn, null, null);
	}

	[IteratorStateMachine(typeof(AKMLDJBDKMA))]
	private IEnumerator HFKJOLHBJNE(uint FGGOFDJBDKM, string LJOKKHADJFE)
	{
		//yield-return decompiler failed: Could not find currentField
		return new AKMLDJBDKMA(0)
		{
			_003C_003E4__this = this,
			roomId = FGGOFDJBDKM,
			path = LJOKKHADJFE
		};
	}

	private void CKPMMBDLCLO(uint FGGOFDJBDKM, bool MBAENNILLCJ = false)
	{
		KeyValuePair<uint, KOALNCOOKKG>[] array;
		if (MBAENNILLCJ)
		{
			AIIBJKFCJGB(FGGOFDJBDKM);
			array = PLBJOMJBDEL.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				KeyValuePair<uint, KOALNCOOKKG> keyValuePair = array[i];
				if (keyValuePair.Value.FGGOFDJBDKM == FGGOFDJBDKM && keyValuePair.Value.NNDKKKIIBOH)
				{
					keyValuePair.Value.MHEEICBDOEE();
				}
			}
			return;
		}
		AIIBJKFCJGB(FGGOFDJBDKM);
		array = PLBJOMJBDEL.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			KeyValuePair<uint, KOALNCOOKKG> keyValuePair2 = array[i];
			if (keyValuePair2.Value.FGGOFDJBDKM == FGGOFDJBDKM)
			{
				keyValuePair2.Value.MHEEICBDOEE();
			}
		}
	}

	public OOCMCAKJEOO HIBMCMKMJAK(uint BADOOEGGGPL)
	{
		if (MNMDEDKFMBN.TryGetValue(BADOOEGGGPL, out var value))
		{
			return value;
		}
		return null;
	}

	public KOALNCOOKKG OLGBGCACILC(GameObject GHANAMBOLCM)
	{
		foreach (KeyValuePair<uint, KOALNCOOKKG> item in PLBJOMJBDEL)
		{
			KOALNCOOKKG value = item.Value;
			if (value.GBNCDMBLKMC() == GHANAMBOLCM)
			{
				return value;
			}
		}
		return null;
	}

	public bool HBEJLFBHLGG(uint GHBFIPLHELO)
	{
		if (GHBFIPLHELO == 0)
		{
			return false;
		}
		KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(GHBFIPLHELO);
		if (dataById == null)
		{
			return false;
		}
		return Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(dataById.PMCABJDFNDH);
	}

	private List<uint> DKJKLJPFDBN(uint FGGOFDJBDKM, List<uint> BAEJGIJFPIC)
	{
		if (FGGOFDJBDKM == LKPKEOCIFAI.IHMIGPPBMCB.KDAHAMNMLNL && !Singleton<KCCEOAPFOEH>.Instance.IMHNCFKCHPE(FGGOFDJBDKM))
		{
			List<uint> list = new List<uint>(BAEJGIJFPIC);
			{
				foreach (HDPEHEPCJPD item in Singleton<KCCEOAPFOEH>.Instance.MFKAPPGOHIP())
				{
					list.AddRange(item.BFIBADGAMAD);
					FKLOFBNCMEI(item);
				}
				return list;
			}
		}
		return BAEJGIJFPIC;
	}

	private void PMONCLIBCDJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(DKMPBDOFJNA.NGKDJOAJPGD is uint[] array) || array.Length < 2)
		{
			return;
		}
		uint num = array[1];
		if (num == LKPKEOCIFAI.IHMIGPPBMCB.GLJAGLGIPEG)
		{
			FurnitureBinding furnitureBinding = IEIAFCGFBHG(num)?.NGDDIIBGNLA;
			Transform transform = ((furnitureBinding != null) ? furnitureBinding.transform.Find("Root") : null);
			if (transform == null)
			{
				LoggerHelper.Error($"Darkov loot furniture {num} is missing its Root node.");
				return;
			}
			KDKGAOMKDCC = transform.GGIKAPJFCNL<DarkovLootSceneBinding>();
			KDKGAOMKDCC.KPAFNCHFKMG(PFLILBFHNEM);
			KDKGAOMKDCC.KDGFGLDKNDP(MOMPELBLMNI);
			FFJJAMGKPKG(LJAEDIOCCLB: false);
		}
		else
		{
			if (num != LKPKEOCIFAI.IHMIGPPBMCB.ADJAKOLGEJE)
			{
				return;
			}
			FurnitureBinding furnitureBinding2 = IEIAFCGFBHG(num)?.NGDDIIBGNLA;
			if (furnitureBinding2 == null)
			{
				LoggerHelper.Error($"[DarkovBadge] Furniture {num} is missing FurnitureBinding.");
				return;
			}
			DarkovBadgeDisplayBinding darkovBadgeDisplayBinding = furnitureBinding2.transform.GGIKAPJFCNL<DarkovBadgeDisplayBinding>();
			if (!darkovBadgeDisplayBinding.AODPJCLNLKF(ELCLECKEIGP.GKNNCBJCCNG(), out var PGJKIKKCAPJ))
			{
				LoggerHelper.Error("[DarkovBadge] " + PGJKIKKCAPJ);
				return;
			}
			DNFMMHEBKBF = darkovBadgeDisplayBinding;
			ELADOGPBEGP();
		}
	}

	public bool MDMPMNLHGDD(uint FCPGFIFHLFO)
	{
		RepeatedField<uint> repeatedField = PNCFPKEEJFH(FCPGFIFHLFO);
		if (repeatedField != null && repeatedField.IndexOf(612u) > -1)
		{
			return true;
		}
		return false;
	}

	public void EENLEOJHMGF(GameObject GHANAMBOLCM)
	{
		if (GHANAMBOLCM == null)
		{
			return;
		}
		DynamicBone[] componentsInChildren = GHANAMBOLCM.GetComponentsInChildren<DynamicBone>();
		if (componentsInChildren == null)
		{
			return;
		}
		DynamicBone[] array = componentsInChildren;
		foreach (DynamicBone dynamicBone in array)
		{
			if (dynamicBone.m_Colliders == null)
			{
				dynamicBone.m_Colliders = new List<DynamicBoneColliderBase>();
			}
			dynamicBone.m_Colliders.Add(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FPCONPIFEKA());
		}
	}

	public override void PFLEIHMKPJB()
	{
		base.PFLEIHMKPJB();
		AHGKPPGFPCD();
	}

	public List<KOALNCOOKKG> INPKPAIDFMK(uint FGGOFDJBDKM)
	{
		MNLEHIAJJDH CS_0024_003C_003E8__locals4 = new MNLEHIAJJDH();
		List<KOALNCOOKKG> list = new List<KOALNCOOKKG>();
		foreach (KeyValuePair<uint, KOALNCOOKKG> item in PLBJOMJBDEL)
		{
			KOALNCOOKKG value = item.Value;
			if (value.FGGOFDJBDKM == FGGOFDJBDKM)
			{
				list.Add(value);
			}
		}
		CS_0024_003C_003E8__locals4.player = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN();
		if (CS_0024_003C_003E8__locals4.player == null)
		{
			return list;
		}
		list.Sort((KOALNCOOKKG a, KOALNCOOKKG b) =>
		{
			GameObject gameObject = a.GBNCDMBLKMC();
			GameObject gameObject2 = b.GBNCDMBLKMC();
			if (gameObject == null)
			{
				return 1;
			}
			if (gameObject2 == null)
			{
				return -1;
			}
			Vector3 position = gameObject.transform.position;
			Vector3 position2 = gameObject2.transform.position;
			return Vector3.Distance(CS_0024_003C_003E8__locals4.player.position, position).CompareTo(Vector3.Distance(CS_0024_003C_003E8__locals4.player.position, position2));
		});
		return list;
	}

	private void JLEFDLCFIBH(uint FGGOFDJBDKM)
	{
		JDMKLIPEKKE customEditMgr = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr;
		customEditMgr.MFBBGOHOBAC(FGGOFDJBDKM);
		bool pKFIGKGMJCJ = false;
		foreach (OOCMCAKJEOO item in OLPFBCODHBE(FGGOFDJBDKM))
		{
			if (item.JBOMIDILOMG != PJGBHLNFILI.Close)
			{
				pKFIGKGMJCJ = true;
				break;
			}
		}
		customEditMgr.GJHMNCBLMLO(FGGOFDJBDKM, pKFIGKGMJCJ);
	}

	private void NIGEHDOHJHF()
	{
		LKDDAOIDCAO();
	}

	public static bool FKPEFDKAEOP(Vector3 HIBJHKBGELE, out float MEEPBPJJGMN)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LNMFLPBIOAN)
		{
			MEEPBPJJGMN = float.MaxValue;
			return false;
		}
		MEEPBPJJGMN = float.MaxValue;
		GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ();
		if (null == gameObject)
		{
			return false;
		}
		float num = LKPKEOCIFAI.IHMIGPPBMCB.MJHJDFCMLIO;
		MEEPBPJJGMN = Vector3.Distance(HIBJHKBGELE, gameObject.transform.position);
		if (MEEPBPJJGMN > num)
		{
			return false;
		}
		float num2 = 0f;
		if (Vector3.Dot(gameObject.transform.forward, HIBJHKBGELE - gameObject.transform.position) > 0f)
		{
			num2 = Vector3.Angle(gameObject.transform.forward, HIBJHKBGELE - gameObject.transform.position);
			uint num3 = LKPKEOCIFAI.IHMIGPPBMCB.JGMKLMGHFHK;
			if ((double)num2 > (double)num3 * 0.5)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public void MJIAGJILPKJ(bool KGLHBNLBMMA)
	{
		PFLILBFHNEM = KGLHBNLBMMA;
		KDKGAOMKDCC?.KPAFNCHFKMG(KGLHBNLBMMA);
	}

	private void GNLMHAGPIHL(uint FGGOFDJBDKM)
	{
		DCEHLNPKINH dCEHLNPKINH = new DCEHLNPKINH();
		dCEHLNPKINH._003C_003E4__this = this;
		dCEHLNPKINH.roomId = FGGOFDJBDKM;
		dCEHLNPKINH.loadDoorNum = 0;
		if (EGMMNLENLCP.TryGetValue(dCEHLNPKINH.roomId, out var value))
		{
			KCKPAMEOBJE CS_0024_003C_003E8__locals23 = new KCKPAMEOBJE();
			CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1 = dCEHLNPKINH;
			CS_0024_003C_003E8__locals23.mainCamera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
			if (CS_0024_003C_003E8__locals23.mainCamera != null)
			{
				value.Sort((uint a, uint b) =>
				{
					IMDMKIDNBDE dataById = LKPKEOCIFAI.FKIBPNEIPHK.GetDataById(a);
					if (dataById == null)
					{
						return 1;
					}
					IMDMKIDNBDE dataById2 = LKPKEOCIFAI.FKIBPNEIPHK.GetDataById(b);
					if (dataById2 == null)
					{
						return -1;
					}
					Vector3 b2 = dataById.FKJCIEMPALK;
					Vector3 b3 = dataById2.FKJCIEMPALK;
					return Vector3.Distance(CS_0024_003C_003E8__locals23.mainCamera.transform.position, b2).CompareTo(Vector3.Distance(CS_0024_003C_003E8__locals23.mainCamera.transform.position, b3));
				});
			}
			using List<uint>.Enumerator enumerator = value.GetEnumerator();
			while (enumerator.MoveNext())
			{
				AMLEGBMGOFO aMLEGBMGOFO = new AMLEGBMGOFO();
				aMLEGBMGOFO.CS_0024_003C_003E8__locals2 = CS_0024_003C_003E8__locals23;
				aMLEGBMGOFO.doorId = enumerator.Current;
				DBCEMAPDFON CS_0024_003C_003E8__locals47 = new DBCEMAPDFON();
				CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3 = aMLEGBMGOFO;
				if (MNMDEDKFMBN.TryGetValue(CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.doorId, out var value2))
				{
					value2.DNJPKDKJPIE(CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId);
					continue;
				}
				CS_0024_003C_003E8__locals47.door = LKPKEOCIFAI.FKIBPNEIPHK.GetDataById(CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.doorId);
				if (CS_0024_003C_003E8__locals47.door == null || MFOJJCADFLK.FNGCCMMKDEK(CS_0024_003C_003E8__locals47.door.KBBFODEPNLK))
				{
					continue;
				}
				CS_0024_003C_003E8__locals47.doorEntity = new OOCMCAKJEOO();
				CS_0024_003C_003E8__locals47.doorEntity.FMGFJKMEOMF();
				CS_0024_003C_003E8__locals47.doorEntity.DNJPKDKJPIE(CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId);
				MNMDEDKFMBN.Add(CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.doorId, CS_0024_003C_003E8__locals47.doorEntity);
				int num = CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.loadDoorNum;
				CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.loadDoorNum = num + 1;
				Singleton<JIHMNDGPNMF>.Instance.OJLLFBELLFB(CS_0024_003C_003E8__locals47.door.KBBFODEPNLK, (GameObject doorGo) =>
				{
					if (doorGo == null)
					{
						int num2 = CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.loadDoorNum;
						CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.loadDoorNum = num2 - 1;
						if (CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.loadDoorNum <= 0)
						{
							Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomAllDoorLoaded, CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this, CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId);
						}
					}
					else if (!CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.MNMDEDKFMBN.ContainsKey(CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.doorId))
					{
						Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(doorGo);
						int num2 = CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.loadDoorNum;
						CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.loadDoorNum = num2 - 1;
						if (CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.loadDoorNum <= 0)
						{
							Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomAllDoorLoaded, CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this, CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId);
						}
					}
					else
					{
						doorGo.transform.SetParent(CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.NGPMBOKDBKH);
						doorGo.transform.position = CS_0024_003C_003E8__locals47.door.FKJCIEMPALK;
						doorGo.transform.localEulerAngles = CS_0024_003C_003E8__locals47.door.NNIBKKIJDIO;
						doorGo.gameObject.name += $"_{CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.doorId}";
						LobbyDoor component = doorGo.GetComponent<LobbyDoor>();
						if (component != null)
						{
							CS_0024_003C_003E8__locals47.doorEntity.FAGHHFMMNLH(component);
							CS_0024_003C_003E8__locals47.doorEntity.PKBKGFGNFBL(CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.doorId);
						}
						int num2 = CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.loadDoorNum;
						CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.loadDoorNum = num2 - 1;
						if (CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.loadDoorNum <= 0)
						{
							Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomAllDoorLoaded, CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this, CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId);
						}
					}
				});
			}
		}
		if (dCEHLNPKINH.loadDoorNum <= 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomAllDoorLoaded, this, dCEHLNPKINH.roomId);
		}
	}

	public static KIFAHDCJPML EAOCCMFDAEM(List<KIFAHDCJPML> NDMIOAPAKIA)
	{
		if (NDMIOAPAKIA == null || NDMIOAPAKIA.Count == 0)
		{
			return null;
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ() == null)
		{
			return null;
		}
		KIFAHDCJPML result = null;
		float num = float.MaxValue;
		foreach (KIFAHDCJPML NDMIOAPAKIum in NDMIOAPAKIA)
		{
			if (NDMIOAPAKIum != null && PDBKILLJELK(NDMIOAPAKIum, out var MEEPBPJJGMN) && MEEPBPJJGMN < num)
			{
				num = MEEPBPJJGMN;
				result = NDMIOAPAKIum;
			}
		}
		return result;
	}

	public static bool PDBKILLJELK(KIFAHDCJPML JNDFOMBONDE, out float MEEPBPJJGMN)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LNMFLPBIOAN)
		{
			MEEPBPJJGMN = float.MaxValue;
			return false;
		}
		MEEPBPJJGMN = float.MaxValue;
		if (JNDFOMBONDE == null)
		{
			return false;
		}
		GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ();
		if (null == gameObject)
		{
			return false;
		}
		Vector3 position = gameObject.transform.position;
		Vector3 to = NFDAGKBGOFP(JNDFOMBONDE) - position;
		MEEPBPJJGMN = to.magnitude;
		float num = LKPKEOCIFAI.IHMIGPPBMCB.FPBOHBPJEIK;
		if (JNDFOMBONDE.CDLGKICCMHO > (double)Mathf.Epsilon)
		{
			num = (float)JNDFOMBONDE.CDLGKICCMHO;
		}
		if (MEEPBPJJGMN > num)
		{
			return false;
		}
		float num2 = Vector3.Angle(gameObject.transform.forward, to);
		double num3 = LKPKEOCIFAI.IHMIGPPBMCB.JGMKLMGHFHK;
		if (JNDFOMBONDE.KPJPAJKPJBK != 0.0)
		{
			num3 = JNDFOMBONDE.KPJPAJKPJBK;
		}
		if ((double)num2 > num3)
		{
			return false;
		}
		return true;
	}

	public void DMJLHNABCBM(bool PLGIJFDHLDK)
	{
		KDKGAOMKDCC?.AAEDPLEKPPD(PLGIJFDHLDK);
	}

	public static bool OBNDIEJOCPI(uint GHBFIPLHELO, out Vector3 NMKNAJPAIIM, out Vector3 PCBCGFPMMGI)
	{
		NMKNAJPAIIM = Vector3.zero;
		PCBCGFPMMGI = Vector3.zero;
		KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(GHBFIPLHELO);
		if (dataById != null)
		{
			Vector3 OPADFCOKLIM = Vector3.zero;
			Quaternion LLKOLAIIBDB = Quaternion.identity;
			Vector3 LEHHNMHJKJO = Vector3.one;
			LEHLFIHMDPK dataById2 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dataById.PMCABJDFNDH);
			if (dataById2.JOFIAMOEKMI == 1)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.AGNCCFGDBEO(dataById2.ONFNKGIOIAH, out OPADFCOKLIM, out LLKOLAIIBDB, out LEHHNMHJKJO);
			}
			else
			{
				if (dataById2.JOFIAMOEKMI != 2)
				{
					return false;
				}
				OPADFCOKLIM = dataById2.KHIIAHDOGJN;
				LLKOLAIIBDB = Quaternion.Euler(dataById2.CAEKEIIOBAJ);
			}
			Vector3 a = NFDAGKBGOFP(dataById);
			NMKNAJPAIIM = OPADFCOKLIM + LLKOLAIIBDB * Vector3.Scale(a, LEHHNMHJKJO);
			Vector3 vector = JHBLCFGLNKI(dataById);
			PCBCGFPMMGI = LLKOLAIIBDB.eulerAngles + vector;
			return true;
		}
		return false;
	}

	public List<OOCMCAKJEOO> OLPFBCODHBE(uint FGGOFDJBDKM)
	{
		List<OOCMCAKJEOO> list = new List<OOCMCAKJEOO>();
		foreach (KeyValuePair<uint, OOCMCAKJEOO> item in MNMDEDKFMBN)
		{
			if (item.Value.ABENNHPNFKF(FGGOFDJBDKM))
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	private int MPMMHGCLPLD(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		if (!(CBJNHMPKKCN.LCHDHKPOFMB is uint aCOMAGONNML) || !JHHAMJHEILC.LFADEGHMJCH(aCOMAGONNML, out var LPKBAELNKLH, out var _))
		{
			return 0;
		}
		return PFNMEBCKAPD.BFOLNCIBOCC(Singleton<ELCLECKEIGP>.Instance.GNPDCFPAEPP, LPKBAELNKLH, (uint itemId) =>
		{
			/*Error near IL_0001: Not a type handle*/;
		});
	}

	public void AIGBAHKCGGD(uint OOJOGCOECGI)
	{
		if (JFEMACNFDFG != 0 && JFEMACNFDFG == OOJOGCOECGI)
		{
			IEIAFCGFBHG(OOJOGCOECGI)?.MALGHODLJGG(FJKJLKDANFK);
			JFEMACNFDFG = 0u;
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.8f, (object o) =>
			{
				_ = 6;
				/*Error near IL_0001: Unknown opcode: 0xE5*/;
			});
		}
	}

	private void DPKCBILKBKC()
	{
		foreach (KeyValuePair<uint, OOCMCAKJEOO> item in MNMDEDKFMBN)
		{
			OOCMCAKJEOO value = item.Value;
			bool jLDANEKNAAH = false;
			foreach (uint item2 in value.NJFBIJCLKNB)
			{
				if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.KIAFHMOCHGL(item2))
				{
					jLDANEKNAAH = true;
					break;
				}
			}
			value.PBGFKLPHAOP(jLDANEKNAAH);
		}
	}

	private void BEFIHIKOGLM()
	{
		TextAsset textAsset = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<TextAsset>(JPLLGNKKCMN);
		if (textAsset != null)
		{
			OBGHEBMEIAA = JsonUtility.FromJson<AnchorDataWrapper>(textAsset.text).KBFLBPNCODD();
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(textAsset);
		}
		else
		{
			UnityEngine.Debug.LogWarning("Anchor data file not found: " + JPLLGNKKCMN);
			OBGHEBMEIAA = new Dictionary<uint, AnchorInfo>();
		}
	}

	private void CEDFFFFACIA(uint FGGOFDJBDKM)
	{
		if (FLDLJLBHHGD.TryGetValue(FGGOFDJBDKM, out var value))
		{
			GameRoot.Instance.StopCoroutine(value);
			FLDLJLBHHGD.Remove(FGGOFDJBDKM);
		}
		if (PNMIPPBJDJL.TryGetValue(FGGOFDJBDKM, out var value2))
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(value2);
			PNMIPPBJDJL.Remove(FGGOFDJBDKM);
		}
		if (FGGOFDJBDKM != LKPKEOCIFAI.IHMIGPPBMCB.KDAHAMNMLNL)
		{
			return;
		}
		LKPKEOCIFAI.CNKNPJCJGFH.ForcePreLoadAll();
		foreach (HDPEHEPCJPD item in LKPKEOCIFAI.CNKNPJCJGFH.GetList())
		{
			uint pGKGENFFKAE = Singleton<KCCEOAPFOEH>.Instance.LMJAAFOOIML(item);
			FMAENCNIFIH(pGKGENFFKAE);
		}
	}

	public void FMAENCNIFIH(uint PGKGENFFKAE)
	{
		if (FLDLJLBHHGD.TryGetValue(PGKGENFFKAE, out var value))
		{
			GameRoot.Instance.StopCoroutine(value);
			FLDLJLBHHGD.Remove(PGKGENFFKAE);
		}
		if (PNMIPPBJDJL.TryGetValue(PGKGENFFKAE, out var value2))
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(value2);
			PNMIPPBJDJL.Remove(PGKGENFFKAE);
		}
	}

	public void ICDJMJGGENH(uint FGGOFDJBDKM, Action JJKNCOLEFOO)
	{
		PPMINNEEDKE CS_0024_003C_003E8__locals9 = new PPMINNEEDKE();
		CS_0024_003C_003E8__locals9.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.roomId = FGGOFDJBDKM;
		if (PNMIPPBJDJL.TryGetValue(CS_0024_003C_003E8__locals9.roomId, out var value))
		{
			value.GGIKAPJFCNL<FurnitureEffectController>().FABCPIFDHNL(() =>
			{
				CS_0024_003C_003E8__locals9.callback?.Invoke();
				CS_0024_003C_003E8__locals9._003C_003E4__this.CEDFFFFACIA(CS_0024_003C_003E8__locals9.roomId);
			});
		}
		else
		{
			CS_0024_003C_003E8__locals9.callback?.Invoke();
			CEDFFFFACIA(CS_0024_003C_003E8__locals9.roomId);
		}
	}

	public void GHJCBCFCJMO(bool PPDKKLPAAIC)
	{
		MOMPELBLMNI = PPDKKLPAAIC;
		KDKGAOMKDCC?.KDGFGLDKNDP(PPDKKLPAAIC);
		if (!PPDKKLPAAIC)
		{
			MJIAGJILPKJ(KGLHBNLBMMA: true);
			PAELKFMKHEM();
		}
		if (PPDKKLPAAIC && KDKGAOMKDCC?.EMPNNJAAKIN?.LGDNAJAPDHE == null)
		{
			KOALNCOOKKG kOALNCOOKKG = IEIAFCGFBHG(LKPKEOCIFAI.IHMIGPPBMCB.GLJAGLGIPEG);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BCHKHEDHPCK(kOALNCOOKKG?.HPNNKKAJCHP());
		}
	}

	public static GameObject CAEKIPKPGBH(GameObject ADDMHAFDBCI, LEHLFIHMDPK PGLMLJODELL, uint ANMNDKFBGLL)
	{
		if (ANMNDKFBGLL == 0)
		{
			return ADDMHAFDBCI;
		}
		GameObject result = ADDMHAFDBCI;
		CONDFODNIPL dataById = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(ANMNDKFBGLL);
		if (!string.IsNullOrEmpty(dataById.FAJGLAIKEKK))
		{
			string lOFOELMBDBM = dataById.FAJGLAIKEKK;
			GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.DHEMOHEABAG(lOFOELMBDBM);
			if (gameObject == null)
			{
				return result;
			}
			gameObject.transform.SetParent(ADDMHAFDBCI.transform.parent);
			gameObject.transform.position = ADDMHAFDBCI.transform.position;
			gameObject.transform.localEulerAngles = ADDMHAFDBCI.transform.localEulerAngles;
			result = gameObject;
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(ADDMHAFDBCI);
		}
		if (!string.IsNullOrEmpty(dataById.EHPDAKJDAPA))
		{
			MeshRenderer[] componentsInChildren = ADDMHAFDBCI.GetComponentsInChildren<MeshRenderer>();
			string text = dataById.EHPDAKJDAPA;
			uint num = PGLMLJODELL.JOFIAMOEKMI;
			string[] array = text.Split(',');
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				Match match = Regex.Match(componentsInChildren[i].name, "_(\\d{2})");
				if (!match.Success)
				{
					continue;
				}
				int num2 = int.Parse(match.Groups.get_Item(1).Value) - 1;
				if (num2 < array.Length && num2 >= 0)
				{
					switch (num)
					{
					case 1u:
					{
						Material material2 = Singleton<JIHMNDGPNMF>.Instance.CAIABEJGCGI(array[num2]);
						componentsInChildren[i].material = material2;
						break;
					}
					case 2u:
					{
						Material material = Singleton<JIHMNDGPNMF>.Instance.PBKOGBDEILC(array[num2]);
						componentsInChildren[i].material = material;
						break;
					}
					}
				}
			}
		}
		return result;
	}

	public static Vector3 JALAHGAEDAE(KIFAHDCJPML DKAFGABDJLJ, uint GLMHFKJLMDP)
	{
		if (DKAFGABDJLJ == null)
		{
			return Vector3.zero;
		}
		KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(DKAFGABDJLJ.ELMFPICBGKN);
		if (kOALNCOOKKG == null || kOALNCOOKKG.GBNCDMBLKMC() == null)
		{
			return Vector3.zero;
		}
		FurnitureSpot furnitureSpot = kOALNCOOKKG.KCGOKEBMBGA;
		if (furnitureSpot == null)
		{
			return Vector3.zero;
		}
		return furnitureSpot.KMHHBACAMJP(DKAFGABDJLJ.IEFEGJGGKMH)?.BMJJHIJBMPN(GLMHFKJLMDP) ?? Vector3.zero;
	}

	private void EDHBFFDMGGF()
	{
		foreach (KeyValuePair<uint, GameObject> item in PNMIPPBJDJL)
		{
			uint key = item.Key;
			GameObject value = item.Value;
			bool jLDANEKNAAH = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.KIAFHMOCHGL(key) && !DODBMBLGMGN.Contains(key);
			value.KJKHOEOBEPE(jLDANEKNAAH);
		}
	}

	private void MLFDDCJFJMM(uint FGGOFDJBDKM, bool MJGPOGGHDLM)
	{
		if (MJGPOGGHDLM)
		{
			IFDACBKKICN(FGGOFDJBDKM);
			CKPMMBDLCLO(FGGOFDJBDKM);
		}
		if (LobbyHelper.LFOGANBBAFE(FGGOFDJBDKM))
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr?.CJFJCEABFJG(FGGOFDJBDKM);
		}
		CEDFFFFACIA(FGGOFDJBDKM);
		LKDDAOIDCAO();
	}

	private void HGMFCNDJEMM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("Main/Lobby/DarkovLoot");
		KDLPIMMJOOH kDLPIMMJOOH = Singleton<ELCLECKEIGP>.Instance.GNPDCFPAEPP;
		if (BPDJAFJGMPJ == null || BPDJAFJGMPJ.JICINJDPCJL != kDLPIMMJOOH.JICINJDPCJL || BPDJAFJGMPJ.EAEOPJLJAPA != kDLPIMMJOOH.EAEOPJLJAPA)
		{
			ILAOIEBHGFE = null;
			if (KDKGAOMKDCC != null)
			{
				KDKGAOMKDCC.KNFFFHIGLHF = false;
			}
		}
		BPDJAFJGMPJ = kDLPIMMJOOH;
		FFJJAMGKPKG(LJAEDIOCCLB: false);
	}

	private void FBGMIBFGNEH(uint FGGOFDJBDKM)
	{
		if (Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(FGGOFDJBDKM))
		{
			return;
		}
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
		if (dataById != null && dataById.PNJMIMJCBGI != "")
		{
			if (FLDLJLBHHGD.TryGetValue(FGGOFDJBDKM, out var value))
			{
				GameRoot.Instance.StopCoroutine(value);
				FLDLJLBHHGD.Remove(FGGOFDJBDKM);
			}
			FLDLJLBHHGD.set_Item(FGGOFDJBDKM, HFKJOLHBJNE(FGGOFDJBDKM, dataById.PNJMIMJCBGI));
			GameRoot.Instance.StartCoroutine(FLDLJLBHHGD.get_Item(FGGOFDJBDKM));
		}
		if (FGGOFDJBDKM != LKPKEOCIFAI.IHMIGPPBMCB.KDAHAMNMLNL)
		{
			return;
		}
		foreach (HDPEHEPCJPD item in Singleton<KCCEOAPFOEH>.Instance.MFKAPPGOHIP())
		{
			if (!MFOJJCADFLK.FNGCCMMKDEK(item.JOABHHBCAIP))
			{
				uint num = Singleton<KCCEOAPFOEH>.Instance.LMJAAFOOIML(item);
				if (FLDLJLBHHGD.TryGetValue(num, out var value2))
				{
					GameRoot.Instance.StopCoroutine(value2);
					FLDLJLBHHGD.Remove(num);
				}
				FLDLJLBHHGD.set_Item(num, HFKJOLHBJNE(num, item.JOABHHBCAIP));
				GameRoot.Instance.StartCoroutine(FLDLJLBHHGD.get_Item(num));
			}
		}
	}

	public static KIFAHDCJPML HDMNNELDEAG(Transform EFLHKIKFGFN, List<KIFAHDCJPML> NDMIOAPAKIA)
	{
		if (NDMIOAPAKIA == null || NDMIOAPAKIA.Count == 0)
		{
			return null;
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ() == null)
		{
			return null;
		}
		KIFAHDCJPML result = null;
		float num = float.MaxValue;
		foreach (KIFAHDCJPML NDMIOAPAKIum in NDMIOAPAKIA)
		{
			if (NDMIOAPAKIum != null && JPGGJIDOMLD(EFLHKIKFGFN, NDMIOAPAKIum, out var MEEPBPJJGMN) && MEEPBPJJGMN < num)
			{
				num = MEEPBPJJGMN;
				result = NDMIOAPAKIum;
			}
		}
		return result;
	}

	public void HGHLFDPBKGO(uint FCPGFIFHLFO, uint ANMNDKFBGLL)
	{
		if (PLBJOMJBDEL.TryGetValue(FCPGFIFHLFO, out var value))
		{
			if (ANMNDKFBGLL == 0)
			{
				value.BNNFCDLNJCN();
			}
			else
			{
				value.HGHLFDPBKGO(ANMNDKFBGLL);
			}
		}
	}

	private void LBMBNKJGGNH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ELADOGPBEGP();
	}

	public void HLDPJGJBNNC()
	{
		ODNLJCLKNAI = MFGCJEJKJNM.Interacting;
	}

	private void LKDDAOIDCAO()
	{
		JANPFHJAHIG();
		EDHBFFDMGGF();
		DPKCBILKBKC();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr?.NGBFBDFHFKG();
	}

	private void JCCMNPLFPCL()
	{
		LKPKEOCIFAI.FKIBPNEIPHK.ForcePreLoadAll();
		foreach (IMDMKIDNBDE item in LKPKEOCIFAI.FKIBPNEIPHK.GetList())
		{
			if (MNMDEDKFMBN.ContainsKey(item.ONFNKGIOIAH))
			{
				continue;
			}
			string[] array = item.KFNMDMCJOCD.Split(',');
			uint result = 0u;
			uint result2 = 0u;
			if (array.Length != 0)
			{
				uint.TryParse(array[0], out result);
			}
			if (array.Length > 1)
			{
				uint.TryParse(array[1], out result2);
			}
			if (result != 0)
			{
				if (!EGMMNLENLCP.ContainsKey(result))
				{
					EGMMNLENLCP.Add(result, new List<uint>());
				}
				if (!EGMMNLENLCP.get_Item(result).Contains(item.ONFNKGIOIAH))
				{
					EGMMNLENLCP.get_Item(result).Add(item.ONFNKGIOIAH);
				}
			}
			if (result2 != 0)
			{
				if (!EGMMNLENLCP.ContainsKey(result2))
				{
					EGMMNLENLCP.Add(result2, new List<uint>());
				}
				if (!EGMMNLENLCP.get_Item(result2).Contains(item.ONFNKGIOIAH))
				{
					EGMMNLENLCP.get_Item(result2).Add(item.ONFNKGIOIAH);
				}
			}
		}
		foreach (KeyValuePair<uint, List<uint>> item2 in EGMMNLENLCP)
		{
			item2.Value.Sort();
		}
	}

	public void LLAFGECPEEC(IHHBMCADHEK KNCFMAMBNIP)
	{
		if (AOKBIHGLJLN.Contains(KNCFMAMBNIP))
		{
			AOKBIHGLJLN.Remove(KNCFMAMBNIP);
		}
		if (KNCFMAMBNIP is PNHHNAFLGMA && HNNOFNFGJAP.Contains(KNCFMAMBNIP as PNHHNAFLGMA))
		{
			HNNOFNFGJAP.Remove(KNCFMAMBNIP as PNHHNAFLGMA);
		}
		if (KNCFMAMBNIP.BGEKJGFPAPK())
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.SwitchInteractBtn, null, null);
		}
	}

	public bool HMOPLIDHJCP(uint FCPGFIFHLFO)
	{
		return KIHGMIIOCAF.Contains(FCPGFIFHLFO);
	}

	public override void DBACAELENFL()
	{
		base.DBACAELENFL();
		IKLLHIKDFFH();
		KeyValuePair<uint, KOALNCOOKKG>[] array = PLBJOMJBDEL.ToArray();
		foreach (KeyValuePair<uint, KOALNCOOKKG> keyValuePair in array)
		{
			keyValuePair.Value.MHEEICBDOEE();
		}
		foreach (KeyValuePair<uint, OOCMCAKJEOO> item in MNMDEDKFMBN)
		{
			if (item.Value != null)
			{
				item.Value.MHEEICBDOEE();
			}
		}
		PLBJOMJBDEL.Clear();
		MNMDEDKFMBN.Clear();
		EGMMNLENLCP.Clear();
		EABIFKGEJOK.Clear();
		DODBMBLGMGN.Clear();
		foreach (KeyValuePair<uint, IEnumerator> item2 in LKBMIDOCGPH)
		{
			GameRoot.Instance.StopCoroutine(item2.Value);
		}
		LKBMIDOCGPH.Clear();
		foreach (KeyValuePair<uint, IEnumerator> item3 in FLDLJLBHHGD)
		{
			GameRoot.Instance.StopCoroutine(item3.Value);
		}
		FLDLJLBHHGD.Clear();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.GBMLOPPDCKN -= GBMLOPPDCKN;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.MLFDDCJFJMM -= MLFDDCJFJMM;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NIGEHDOHJHF -= NIGEHDOHJHF;
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.UpdateFurniture, FGIFJLHKNOM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1045u, GEGEMPGPNBN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnClickLobbyInteraction, LMMOEOFNFJO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.PartyChangeNodeId, FACDDABNPNG);
	}

	public static GameObject CAEKIPKPGBH(GameObject ADDMHAFDBCI, uint FCPGFIFHLFO, uint ANMNDKFBGLL)
	{
		LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(FCPGFIFHLFO);
		if (dataById == null)
		{
			return null;
		}
		return CAEKIPKPGBH(ADDMHAFDBCI, dataById, ANMNDKFBGLL);
	}

	private void JANPFHJAHIG()
	{
		foreach (KeyValuePair<uint, KOALNCOOKKG> item in GKHHJOOGEEO)
		{
			KOALNCOOKKG value = item.Value;
			bool jLDANEKNAAH = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.KIAFHMOCHGL(value.FGGOFDJBDKM) && !EABIFKGEJOK.Contains(item.Key);
			value.PBGFKLPHAOP(jLDANEKNAAH);
		}
	}

	public void HGHLFDPBKGO(KLPCHEMNJHA PGLMLJODELL, uint ANMNDKFBGLL)
	{
		if (PGLMLJODELL.GMOJKPOMCNN)
		{
			foreach (LEHLFIHMDPK item in PGLMLJODELL.IJAGNJHKLFA)
			{
				if (ANMNDKFBGLL == 0)
				{
					HGHLFDPBKGO(item.ONFNKGIOIAH, ANMNDKFBGLL);
				}
				else
				{
					foreach (uint item2 in LKPKEOCIFAI.NBGBAELAJDE.GetDataById(item.LEJCBAAFINL).CBNANIEIDMO)
					{
						if (LKPKEOCIFAI.HENHKMNDKJH.GetDataById(item2).EBGDFPKGDBA == ANMNDKFBGLL)
						{
							HGHLFDPBKGO(item.ONFNKGIOIAH, item2);
							break;
						}
					}
				}
			}
			return;
		}
		HGHLFDPBKGO(PGLMLJODELL.HGDCIDANMCL, ANMNDKFBGLL);
	}

	public static List<KIFAHDCJPML> IBFBHCPJHPP(uint NFABACBFJHL)
	{
		List<KIFAHDCJPML> list = new List<KIFAHDCJPML>();
		if (NFABACBFJHL == 0)
		{
			return list;
		}
		NBCKIMFGDHN dataById = LKPKEOCIFAI.FLPCOBADCDF.GetDataById(NFABACBFJHL);
		if (dataById == null)
		{
			return list;
		}
		foreach (uint item in dataById.IEFEGJGGKMH)
		{
			KIFAHDCJPML dataById2 = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(item);
			if (dataById2 != null)
			{
				list.Add(dataById2);
			}
		}
		return list;
	}

	public void NHNNIHDMJJB(KOALNCOOKKG DKCCIKDMMLJ)
	{
		if (PLBJOMJBDEL.ContainsKey(DKCCIKDMMLJ.FCPGFIFHLFO) && PLBJOMJBDEL.get_Item(DKCCIKDMMLJ.FCPGFIFHLFO) == DKCCIKDMMLJ)
		{
			PLBJOMJBDEL.Remove(DKCCIKDMMLJ.FCPGFIFHLFO);
			FNEMCHEANKH(DKCCIKDMMLJ);
		}
	}

	private List<uint> DBCFLDLCECL()
	{
		List<uint> list = new List<uint>();
		string[] array = PGCDLFJOLEL.IEHPKLPNECJ("LobbyAlInteractionFurnitureIds").Split(',');
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(uint.Parse(text));
			}
		}
		return list;
	}

	public KODADNOCELN AHNICMNKCCP(uint FCPGFIFHLFO)
	{
		foreach (IHHBMCADHEK item in AOKBIHGLJLN)
		{
			if (item.ECPJNEDJIEA() == FCPGFIFHLFO && item is KODADNOCELN result)
			{
				return result;
			}
		}
		return null;
	}

	public List<KOALNCOOKKG> JPEOFADCGHK()
	{
		List<KOALNCOOKKG> list = new List<KOALNCOOKKG>();
		foreach (KeyValuePair<uint, KOALNCOOKKG> item in PLBJOMJBDEL)
		{
			if (item.Value.FGHPJNKLJLD)
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	public bool PDICEIHONLG()
	{
		return ODNLJCLKNAI == MFGCJEJKJNM.Interacting;
	}

	public void IDLGIOCPGGO(bool JMIBAFKJDJF)
	{
		foreach (KeyValuePair<uint, KOALNCOOKKG> item in PLBJOMJBDEL)
		{
			item.Value.IDLGIOCPGGO(JMIBAFKJDJF);
		}
	}

	private void FNEMCHEANKH(KOALNCOOKKG DKCCIKDMMLJ)
	{
		if (DKCCIKDMMLJ == null)
		{
			return;
		}
		if (DKCCIKDMMLJ.FCPGFIFHLFO == LKPKEOCIFAI.IHMIGPPBMCB.GLJAGLGIPEG)
		{
			KDKGAOMKDCC?.KDGFGLDKNDP(PPDKKLPAAIC: false);
			KDKGAOMKDCC = null;
			ILAOIEBHGFE = null;
			MOMPELBLMNI = false;
			PFLILBFHNEM = true;
			if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(82823))
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyEditESTrophiePanel);
			}
		}
		else if (DKCCIKDMMLJ.FCPGFIFHLFO == LKPKEOCIFAI.IHMIGPPBMCB.ADJAKOLGEJE)
		{
			Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LODPNJFOIBN.UILobbyESMedalShowPanel);
			DNFMMHEBKBF = null;
		}
	}

	private void KHBIMBMPNKA()
	{
		LKPKEOCIFAI.AKFPNKIJMND.ForcePreLoadAll();
		foreach (LEHLFIHMDPK item in LKPKEOCIFAI.AKFPNKIJMND.GetList())
		{
			if (item.ICHENGEAMGJ == 0 && (item.JOFIAMOEKMI == 2 || item.JOFIAMOEKMI == 3))
			{
				if (!GIDOFIFPLDM.ContainsKey(item.PKIOIDKPECP))
				{
					GIDOFIFPLDM.Add(item.PKIOIDKPECP, new List<uint>());
				}
				GIDOFIFPLDM.get_Item(item.PKIOIDKPECP).Add(item.ONFNKGIOIAH);
			}
		}
	}

	public HashSet<IHHBMCADHEK> FPHNIPLIJBK()
	{
		return new HashSet<IHHBMCADHEK>(HIPCFDMHBKC);
	}

	public override void CLOLOIGJNFF()
	{
		base.CLOLOIGJNFF();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.GBMLOPPDCKN += GBMLOPPDCKN;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.MLFDDCJFJMM += MLFDDCJFJMM;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NIGEHDOHJHF += NIGEHDOHJHF;
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.UpdateFurniture, FGIFJLHKNOM);
		Singleton<MessageSystemEx>.Instance.AddListener(1045u, GEGEMPGPNBN);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnClickLobbyInteraction, LMMOEOFNFJO);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.PartyChangeNodeId, FACDDABNPNG);
		GameObject gameObject = new GameObject("[InteractDoor]");
		NGPMBOKDBKH = gameObject.transform;
		NGPMBOKDBKH.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.transform, worldPositionStays: false);
		GameObject gameObject2 = new GameObject("[DynamicFurniture]");
		ABGHMLAENDC = gameObject2.transform;
		ABGHMLAENDC.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.transform, worldPositionStays: false);
		GameObject gameObject3 = new GameObject("[CustomizeFurniture]");
		KOLMKJBPFKK = gameObject3.transform;
		KOLMKJBPFKK.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.transform, worldPositionStays: false);
		JCCMNPLFPCL();
		KHBIMBMPNKA();
		BEFIHIKOGLM();
		KIHGMIIOCAF = DBCFLDLCECL();
		PBOCAPDEOKF();
		JOJIMFDKECB();
	}

	public static bool DMAJDNGIHPD(Transform EFLHKIKFGFN, KIFAHDCJPML JNDFOMBONDE, uint PAKJNBLLJEJ, out float MEEPBPJJGMN)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LNMFLPBIOAN)
		{
			MEEPBPJJGMN = float.MaxValue;
			return false;
		}
		MEEPBPJJGMN = float.MaxValue;
		if (JNDFOMBONDE == null)
		{
			return false;
		}
		GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ();
		if (null == gameObject)
		{
			return false;
		}
		if (PAKJNBLLJEJ == 0)
		{
			return false;
		}
		Vector3 position = gameObject.transform.position;
		float num = LKPKEOCIFAI.IHMIGPPBMCB.MJHJDFCMLIO;
		GPDCPOHFKPD gPDCPOHFKPD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.ILFCCCHKGHN(PAKJNBLLJEJ);
		if (gPDCPOHFKPD == null || null == gPDCPOHFKPD.LLJMDMEOLKJ)
		{
			return false;
		}
		MEEPBPJJGMN = Vector3.Distance(gPDCPOHFKPD.PPJGFEAOAKE.position, gameObject.transform.position);
		if (MEEPBPJJGMN > num)
		{
			return false;
		}
		double num2 = LKPKEOCIFAI.IHMIGPPBMCB.LONNLAJADIN;
		Vector3 normalized = (position - gPDCPOHFKPD.PPJGFEAOAKE.position).normalized;
		Vector3 normalized2 = new Vector3(normalized.x, 0f, normalized.z).normalized;
		float num3 = Vector3.Angle(new Vector3(gPDCPOHFKPD.PPJGFEAOAKE.forward.x, 0f, gPDCPOHFKPD.PPJGFEAOAKE.forward.z).normalized, normalized2);
		if ((double)num3 > num2 / 2.0)
		{
			return false;
		}
		if (Vector3.Dot(gameObject.transform.forward, gPDCPOHFKPD.PPJGFEAOAKE.position - gameObject.transform.position) > 0f)
		{
			num3 = Vector3.Angle(gameObject.transform.forward, gPDCPOHFKPD.PPJGFEAOAKE.position - gameObject.transform.position);
			num2 = LKPKEOCIFAI.IHMIGPPBMCB.JGMKLMGHFHK;
			if ((double)num3 > num2 * 0.5)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public void HBOGOAJHBLN(bool JMIBAFKJDJF)
	{
		foreach (KeyValuePair<uint, KOALNCOOKKG> item in PLBJOMJBDEL)
		{
			item.Value.HBOGOAJHBLN(JMIBAFKJDJF);
		}
	}

	private void GBMLOPPDCKN(uint FGGOFDJBDKM, bool NMKBPEICFOB)
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.HEKDAKMJOPG = false;
		LoggerHelper.Info($"===SetIsFinishSetGuns {MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.HEKDAKMJOPG}");
		foreach (KOALNCOOKKG item in FCNNFCGKCED(FGGOFDJBDKM))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.RoomSingleFurnitureLoaded, this, new uint[2] { FGGOFDJBDKM, item.FCPGFIFHLFO });
		}
		GNLMHAGPIHL(FGGOFDJBDKM);
		HEIKJFMGCLA(FGGOFDJBDKM);
		if (LobbyHelper.LFOGANBBAFE(FGGOFDJBDKM))
		{
			JLEFDLCFIBH(FGGOFDJBDKM);
		}
		FBGMIBFGNEH(FGGOFDJBDKM);
		LKDDAOIDCAO();
	}

	public static Vector3 JHBLCFGLNKI(KIFAHDCJPML DKAFGABDJLJ)
	{
		if (DKAFGABDJLJ == null)
		{
			return Vector3.zero;
		}
		KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(DKAFGABDJLJ.ELMFPICBGKN);
		if (OBGHEBMEIAA.TryGetValue(DKAFGABDJLJ.ENJFAHGNLKK, out var value) && value != null)
		{
			return value.NHIGDEIGOCO();
		}
		if (kOALNCOOKKG == null || kOALNCOOKKG.GBNCDMBLKMC() == null)
		{
			return DKAFGABDJLJ.CAEKEIIOBAJ;
		}
		FurnitureSpot furnitureSpot = kOALNCOOKKG.KCGOKEBMBGA;
		if (furnitureSpot == null)
		{
			return DKAFGABDJLJ.CAEKEIIOBAJ;
		}
		return furnitureSpot.KMHHBACAMJP(DKAFGABDJLJ.IEFEGJGGKMH)?.SpotRotation ?? DKAFGABDJLJ.CAEKEIIOBAJ;
	}

	public override void HIMGLOBHPPI()
	{
		base.HIMGLOBHPPI();
		foreach (KeyValuePair<uint, KOALNCOOKKG> item in PLBJOMJBDEL)
		{
			item.Value.LKOLLIOIEBI();
		}
		foreach (KeyValuePair<uint, OOCMCAKJEOO> item2 in MNMDEDKFMBN)
		{
			item2.Value.LKOLLIOIEBI();
		}
	}

	public void OMNMHBJHDPF(uint FGGOFDJBDKM, bool FHPIAMLBEAD = true)
	{
		List<KOALNCOOKKG> list = FCNNFCGKCED(FGGOFDJBDKM);
		foreach (KOALNCOOKKG item in list)
		{
			if (FHPIAMLBEAD)
			{
				item.BNNFCDLNJCN();
			}
		}
		Dictionary<uint, uint> oFPNBJBKEOG = Singleton<ELCLECKEIGP>.Instance.OFPNBJBKEOG;
		foreach (KOALNCOOKKG item2 in list)
		{
			if (!oFPNBJBKEOG.ContainsKey(item2.FCPGFIFHLFO))
			{
				oFPNBJBKEOG.Add(item2.FCPGFIFHLFO, 0u);
			}
			else
			{
				oFPNBJBKEOG.set_Item(item2.FCPGFIFHLFO, 0u);
			}
		}
	}

	public bool MBFGIIKJHPL(uint IOFIAEPHKGL, bool JAPFHAKIJPH = false)
	{
		KDLPIMMJOOH kDLPIMMJOOH = Singleton<ELCLECKEIGP>.Instance.GNPDCFPAEPP;
		if (KDKGAOMKDCC == null || !JHHAMJHEILC.LFADEGHMJCH(kDLPIMMJOOH.JICINJDPCJL, out var LPKBAELNKLH, out var PGJKIKKCAPJ) || !LPKBAELNKLH.GDKHJELEOOO(IOFIAEPHKGL, out PGJKIKKCAPJ))
		{
			return false;
		}
		ILAOIEBHGFE = IOFIAEPHKGL;
		KDKGAOMKDCC.KNFFFHIGLHF = JAPFHAKIJPH;
		return FFJJAMGKPKG(LJAEDIOCCLB: false);
	}

	private void PFJHLGOENLG(uint FCPGFIFHLFO)
	{
		string text = "";
		if (!KIHGMIIOCAF.Contains(FCPGFIFHLFO))
		{
			KIHGMIIOCAF.Add(FCPGFIFHLFO);
		}
		KIHGMIIOCAF.Sort();
		foreach (uint item in KIHGMIIOCAF)
		{
			text = text + item + ",";
		}
		PGCDLFJOLEL.IAJOODHADFC("LobbyAlInteractionFurnitureIds", text);
	}

	private void FKLOFBNCMEI(HDPEHEPCJPD BNKOGPOBLLN)
	{
		if (BNKOGPOBLLN.EHMIMCKGNEO.Count <= 0)
		{
			return;
		}
		foreach (uint item in BNKOGPOBLLN.EHMIMCKGNEO)
		{
			if (item == 0)
			{
				continue;
			}
			uint num = LKPKEOCIFAI.IHMIGPPBMCB.PDFHPIAEBFP;
			if (LKPKEOCIFAI.EIFIJOAHBNO.GetDataById(item) == null)
			{
				continue;
			}
			foreach (uint item2 in LKPKEOCIFAI.IHHMNNLBKKK.GetDataById(num).CBNANIEIDMO)
			{
				CONDFODNIPL dataById = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(item2);
				foreach (uint item3 in LKPKEOCIFAI.DNLBEKCAKKN.GetDataById(dataById.LEJCBAAFINL).HGDCIDANMCL)
				{
					Singleton<ELCLECKEIGP>.Instance.OFPNBJBKEOG.set_Item(item3, item2);
					if (Singleton<ELCLECKEIGP>.Instance.OFPNBJBKEOG.ContainsKey(item3))
					{
						Singleton<ELCLECKEIGP>.Instance.OFPNBJBKEOG.set_Item(item3, item2);
					}
					else
					{
						Singleton<ELCLECKEIGP>.Instance.OFPNBJBKEOG.Add(item3, item2);
					}
				}
			}
		}
	}

	private void ELADOGPBEGP()
	{
		if (DNFMMHEBKBF != null && !DNFMMHEBKBF.OKNGHGBOJFD)
		{
			DNFMMHEBKBF.DLIJGDDBLJC(Singleton<ELCLECKEIGP>.Instance.MPGMELHCDOP);
		}
	}

	public KODADNOCELN DGJOIGGJLJK(uint FCPGFIFHLFO)
	{
		foreach (IHHBMCADHEK item in AOKBIHGLJLN)
		{
			if (item is KODADNOCELN kODADNOCELN && kODADNOCELN.FCPGFIFHLFO == FCPGFIFHLFO)
			{
				return kODADNOCELN;
			}
		}
		return null;
	}

	public void FKLOFBNCMEI()
	{
		foreach (HDPEHEPCJPD item in Singleton<KCCEOAPFOEH>.Instance.MFKAPPGOHIP())
		{
			FKLOFBNCMEI(item);
		}
	}

	public void DEGPFNPAGPP(uint BADOOEGGGPL)
	{
		HIBMCMKMJAK(BADOOEGGGPL)?.FFMIJBGKHMK()?.DEGPFNPAGPP();
	}

	public List<PNHHNAFLGMA> OLMIDOJAIAJ()
	{
		return HNNOFNFGJAP;
	}

	public bool FHBLCJGIGMF(uint FGGOFDJBDKM)
	{
		return LKBMIDOCGPH.ContainsKey(FGGOFDJBDKM);
	}

	[IteratorStateMachine(typeof(FLMIKPLDMHI))]
	private IEnumerator CCEIFPJNHDL(uint FGGOFDJBDKM, List<uint> BAEJGIJFPIC)
	{
		//yield-return decompiler failed: Could not find currentField
		return new FLMIKPLDMHI(0)
		{
			_003C_003E4__this = this,
			roomId = FGGOFDJBDKM,
			furnitureIds = BAEJGIJFPIC
		};
	}

	public RepeatedField<uint> PNCFPKEEJFH(uint FCPGFIFHLFO)
	{
		LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(FCPGFIFHLFO, ignoreEmpty: true);
		if (dataById != null)
		{
			NBCKIMFGDHN dataById2 = LKPKEOCIFAI.FLPCOBADCDF.GetDataById(dataById.PMCABJDFNDH, ignoreEmpty: true);
			if (dataById2 != null)
			{
				foreach (uint item in dataById2.IEFEGJGGKMH)
				{
					KIFAHDCJPML dataById3 = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(item);
					if (dataById3 != null)
					{
						return BNBIEELLEML.BAPPFLKMIFO(dataById3);
					}
				}
			}
		}
		return null;
	}

	public bool IPMMIKHDOIJ()
	{
		return FFJJAMGKPKG(LJAEDIOCCLB: true);
	}

	private int JHOEFLPMFGI(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		int num = 0;
		foreach (NPBOBPCDFKG item in Singleton<ELCLECKEIGP>.Instance.FNOJPDJNBPP())
		{
			if (!PGCDLFJOLEL.HMJGALHBBFB("DarkovBadgeSeen_{0}", false, item.HFECNFHCGGM))
			{
				num++;
			}
		}
		return num;
	}

	public bool PAELKFMKHEM()
	{
		ILAOIEBHGFE = null;
		if (KDKGAOMKDCC != null)
		{
			KDKGAOMKDCC.KNFFFHIGLHF = false;
		}
		return FFJJAMGKPKG(LJAEDIOCCLB: false);
	}

	public void GFJMAAEDKFA(uint FCPGFIFHLFO)
	{
		if (GKHHJOOGEEO.TryGetValue(FCPGFIFHLFO, out var value))
		{
			value.MHEEICBDOEE();
			GKHHJOOGEEO.Remove(FCPGFIFHLFO);
		}
	}

	public List<IHHBMCADHEK> LPENCKMAIMM()
	{
		return AOKBIHGLJLN;
	}

	public KOALNCOOKKG FFLLLENLIGG()
	{
		foreach (KeyValuePair<uint, KOALNCOOKKG> item in PLBJOMJBDEL)
		{
			KOALNCOOKKG value = item.Value;
			if (value.PCBHIJOLLKJ())
			{
				return value;
			}
		}
		return null;
	}

	public KOALNCOOKKG IEIAFCGFBHG(uint FCPGFIFHLFO)
	{
		if (PLBJOMJBDEL.TryGetValue(FCPGFIFHLFO, out var value))
		{
			return value;
		}
		return null;
	}

	public bool IFLDCGAGFPD(uint ACOMAGONNML, uint IOFIAEPHKGL)
	{
		if (KDKGAOMKDCC != null && !KDKGAOMKDCC.CEGLHPJPGDC && KDKGAOMKDCC.EMPNNJAAKIN != null && KDKGAOMKDCC.NEHAAJCANMG == ACOMAGONNML)
		{
			return KDKGAOMKDCC.FELJPPCKCLO == IOFIAEPHKGL;
		}
		return false;
	}

	public void JDDGMJBPFFE()
	{
		DGAGJHJNKBK = 0u;
	}

	public void FFDJACMGAHP(uint FGGOFDJBDKM, bool BLHNJHGKCPH)
	{
		if (BLHNJHGKCPH ? DODBMBLGMGN.Add(FGGOFDJBDKM) : DODBMBLGMGN.Remove(FGGOFDJBDKM))
		{
			EDHBFFDMGGF();
		}
	}

	private void GEGEMPGPNBN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((uint)DKMPBDOFJNA.NGKDJOAJPGD < 44001)
		{
			return;
		}
		foreach (KeyValuePair<uint, KOALNCOOKKG> item in PLBJOMJBDEL)
		{
			item.Value.EKAIALCAEOO();
			item.Value.DDADKNNALBM();
		}
	}

	public KOALNCOOKKG FHAHOJDBBBO()
	{
		foreach (KeyValuePair<uint, KOALNCOOKKG> item in PLBJOMJBDEL)
		{
			KOALNCOOKKG value = item.Value;
			if (value.LFCCHPJMAED())
			{
				return value;
			}
		}
		return null;
	}

	public static bool JPGGJIDOMLD(Transform EFLHKIKFGFN, KIFAHDCJPML JNDFOMBONDE, out float MEEPBPJJGMN, bool DNOPAAGIMCB = false)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LNMFLPBIOAN && !DNOPAAGIMCB)
		{
			MEEPBPJJGMN = float.MaxValue;
			return false;
		}
		MEEPBPJJGMN = float.MaxValue;
		if (JNDFOMBONDE == null)
		{
			return false;
		}
		GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ();
		if (null == gameObject)
		{
			return false;
		}
		Vector3 position = gameObject.transform.position;
		Vector3 vector = EFLHKIKFGFN.TransformPoint(NFDAGKBGOFP(JNDFOMBONDE));
		MEEPBPJJGMN = (vector - position).magnitude;
		float num = LKPKEOCIFAI.IHMIGPPBMCB.FPBOHBPJEIK;
		KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(JNDFOMBONDE.PMCABJDFNDH);
		if (kOALNCOOKKG != null && kOALNCOOKKG.FGHPJNKLJLD)
		{
			if (JNDFOMBONDE.CDLGKICCMHO > (double)Mathf.Epsilon)
			{
				num = (float)JNDFOMBONDE.CDLGKICCMHO;
			}
		}
		else if (JNDFOMBONDE.NBFHGIEOHAO > (double)Mathf.Epsilon)
		{
			num = (float)JNDFOMBONDE.NBFHGIEOHAO;
		}
		else if (JNDFOMBONDE.CDLGKICCMHO > (double)Mathf.Epsilon)
		{
			num = (float)JNDFOMBONDE.CDLGKICCMHO;
		}
		if (MEEPBPJJGMN > num)
		{
			return false;
		}
		float num2 = 0f;
		if (Vector3.Dot(gameObject.transform.forward, vector - gameObject.transform.position) > 0f)
		{
			num2 = Vector3.Angle(gameObject.transform.forward, vector - gameObject.transform.position);
			double num3 = LKPKEOCIFAI.IHMIGPPBMCB.JGMKLMGHFHK;
			if ((double)num2 > num3 * 0.5)
			{
				return false;
			}
			num2 = Vector3.Angle(EFLHKIKFGFN.TransformDirection((Quaternion.Euler(JHBLCFGLNKI(JNDFOMBONDE)) * Vector3.forward).normalized), gameObject.transform.position - vector);
			num3 = LKPKEOCIFAI.IHMIGPPBMCB.EEPDOBOLKOJ;
			if (JNDFOMBONDE.KPJPAJKPJBK != 0.0)
			{
				num3 = JNDFOMBONDE.KPJPAJKPJBK;
			}
			if ((double)num2 > num3 * 0.5)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public static bool IGNMLHMBPNO(GameObject DCCDFAPMDGF, out float MEEPBPJJGMN)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LNMFLPBIOAN)
		{
			MEEPBPJJGMN = float.MaxValue;
			return false;
		}
		MEEPBPJJGMN = float.MaxValue;
		GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ();
		if (null == gameObject)
		{
			return false;
		}
		float num = LKPKEOCIFAI.IHMIGPPBMCB.MJHJDFCMLIO;
		MEEPBPJJGMN = Vector3.Distance(DCCDFAPMDGF.transform.position, gameObject.transform.position);
		if (MEEPBPJJGMN > num)
		{
			return false;
		}
		float num2 = 0f;
		if (Vector3.Dot(gameObject.transform.forward, DCCDFAPMDGF.transform.position - gameObject.transform.position) > 0f)
		{
			num2 = Vector3.Angle(gameObject.transform.forward, DCCDFAPMDGF.transform.position - gameObject.transform.position);
			uint num3 = LKPKEOCIFAI.IHMIGPPBMCB.JGMKLMGHFHK;
			if ((double)num2 > (double)num3 * 0.5)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public void PLANLOGKJEG(uint BADOOEGGGPL)
	{
		HIBMCMKMJAK(BADOOEGGGPL)?.FFMIJBGKHMK()?.PLANLOGKJEG();
	}

	public void GHOFNBAKNFO(IList<uint> BAEJGIJFPIC, bool BLHNJHGKCPH)
	{
		if (BAEJGIJFPIC == null)
		{
			return;
		}
		bool flag = false;
		foreach (uint item in BAEJGIJFPIC)
		{
			flag |= (BLHNJHGKCPH ? EABIFKGEJOK.Add(item) : EABIFKGEJOK.Remove(item));
		}
		if (flag)
		{
			JANPFHJAHIG();
		}
	}
}

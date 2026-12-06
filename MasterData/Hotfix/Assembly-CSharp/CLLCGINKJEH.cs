using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using AVG3DSystem;
using CommonFrameWork;
using DG.Tweening;
using DynamicWorld;
using GF2.Message;
using Lobby.World;
using Lobby.World.Cameras;
using LogEngine;
using Sirenix.Utilities;
using UnityEngine;

public class CLLCGINKJEH : PNIJFNJEHDI
{
	public enum BNFNKEIIKJC
	{
		Single,
		Adjoin,
		PreloadByDoor
	}

	[CompilerGenerated]
	private sealed class JBKKFHKFMFA
	{
		public Action<uint> callback;

		public uint roomId;

		internal void IMHEDFPHBPO()
		{
			callback?.Invoke(roomId);
		}

		public JBKKFHKFMFA()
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
	private sealed class JHFPDFFIIHN
	{
		public uint roomId;

		public CLLCGINKJEH _003C_003E4__this;

		public Vector3 position;

		public Vector3 eularAngles;

		public Action callback;

		public float enterTime;

		public Action<object> _003C_003E9__1;

		public Action _003C_003E9__3;

		public Action _003C_003E9__5;

		public Action<object> _003C_003E9__4;

		public Action _003C_003E9__2;

		internal void BKAIAAELMOC()
		{
			_ = 8;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}

		internal void ABJBMFDELMH(object o)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FJOCHNHAOLH(position, eularAngles);
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.2f);
			callback?.Invoke();
		}

		internal void GCPMINJBINF()
		{
			_ = 8;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}

		internal void AONKHIFBDDL()
		{
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH == roomId)
			{
				_003C_003E4__this.OEHCDMCIJFB?.OFCHJEBIIKP();
				_003C_003E4__this.OEHCDMCIJFB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.6f, (object o) =>
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FJOCHNHAOLH(position, eularAngles);
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.2f);
					callback?.Invoke();
				});
				return;
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(roomId, position, eularAngles, () =>
			{
				float num = Time.time - enterTime;
				if (num >= 1.8f)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.MNMGCPLPKFL(() =>
					{
						_ = 8;
						/*Error near IL_0001: Unknown opcode: 0xEC*/;
					});
				}
				else
				{
					_003C_003E4__this.OEHCDMCIJFB?.OFCHJEBIIKP();
					_003C_003E4__this.OEHCDMCIJFB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.8f - num, (object o) =>
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.MNMGCPLPKFL(() =>
						{
							_ = 8;
							/*Error near IL_0001: Unknown opcode: 0xEC*/;
						});
					});
				}
			});
		}

		public JHFPDFFIIHN()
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

		internal void CBALGDJMDJC(object o)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.MNMGCPLPKFL(() =>
			{
				_ = 8;
				/*Error near IL_0001: Unknown opcode: 0xEC*/;
			});
		}

		internal void HIKBNHOPMGO()
		{
			float num = Time.time - enterTime;
			if (num >= 1.8f)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.MNMGCPLPKFL(() =>
				{
					_ = 8;
					/*Error near IL_0001: Unknown opcode: 0xEC*/;
				});
				return;
			}
			_003C_003E4__this.OEHCDMCIJFB?.OFCHJEBIIKP();
			_003C_003E4__this.OEHCDMCIJFB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.8f - num, (object o) =>
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.MNMGCPLPKFL(() =>
				{
					_ = 8;
					/*Error near IL_0001: Unknown opcode: 0xEC*/;
				});
			});
		}
	}

	[CompilerGenerated]
	private sealed class FLIKIGIPNBB
	{
		public Action callback;

		public Action _003C_003E9__1;

		internal void NKJCKBLDNPD()
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.MNMGCPLPKFL(() =>
			{
				callback?.Invoke();
			});
		}

		public FLIKIGIPNBB()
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

		internal void EBGILCAAPGM()
		{
			callback?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class BGOJPLOMEKK
	{
		public uint enterRoomId;

		public bool autoCloseBlack;

		public Action callback;

		public Action _003C_003E9__1;

		internal void DOLFFAHFPMN()
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(enterRoomId, () =>
			{
				if (autoCloseBlack)
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.2f, null, Ease.Linear, EECHJBEKAJE: false);
				}
				callback?.Invoke();
			});
		}

		internal void EOLDOLFPFDN()
		{
			if (autoCloseBlack)
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.2f, null, Ease.Linear, EECHJBEKAJE: false);
			}
			callback?.Invoke();
		}

		public BGOJPLOMEKK()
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
	private sealed class LGAHADFOALD
	{
		public bool closeAllUI;

		public CLLCGINKJEH _003C_003E4__this;

		public uint enterRoomId;

		public Action callback;

		internal void LELCFBCGIFJ()
		{
			GIPHKNNFEHM CS_0024_003C_003E8__locals5 = new GIPHKNNFEHM();
			CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1 = this;
			if (closeAllUI)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EGNMIPOPOII();
			}
			_003C_003E4__this.JANGLOIEOCC = 0u;
			CS_0024_003C_003E8__locals5.enterTime = Time.time;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(enterRoomId, () =>
			{
				GameRoot.Instance.StartCoroutine(CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1._003C_003E4__this.NHPIFIDKIOB(CS_0024_003C_003E8__locals5.enterTime, CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1.callback));
			});
		}

		public LGAHADFOALD()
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
	private sealed class GIPHKNNFEHM
	{
		public float enterTime;

		public LGAHADFOALD CS_0024_003C_003E8__locals1;

		internal void KIDPFCNODNI()
		{
			GameRoot.Instance.StartCoroutine(CS_0024_003C_003E8__locals1._003C_003E4__this.NHPIFIDKIOB(enterTime, CS_0024_003C_003E8__locals1.callback));
		}

		public GIPHKNNFEHM()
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
	private sealed class HECIHABKNPD : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float enterTime;

		public Action callback;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE9*/;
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
				/*Error near IL_0002: Unknown opcode: 0xE9*/;
			}
		}

		[DebuggerHidden]
		public HECIHABKNPD(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				goto IL_003b;
			case 1:
				_003C_003E1__state = -1;
				goto IL_003b;
			case 2:
				{
					_003C_003E1__state = -1;
					MonoSingleton<LobbyCameraFreeController>.IMEHFOJFKKB?.IFHHAKAMGGF();
					callback?.Invoke();
					return false;
				}
				IL_003b:
				if (Time.time - enterTime < (float)LKPKEOCIFAI.IHMIGPPBMCB.AFCLKNFHGGF * 0.001f)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyLoadingPanel, KOOODOBOGBA.OFPKOLFGBEM.SystemLoadScene, KOIOGLNOFPH: true);
				_003C_003E2__current = new WaitForSeconds(0.33f);
				_003C_003E1__state = 2;
				return true;
			}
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
	private sealed class APFBHFOKENI
	{
		public int roomsRemaining;

		public CLLCGINKJEH _003C_003E4__this;

		public uint enterRoomId;

		public List<uint> relatedRoomIds;

		public Action callback;

		public APFBHFOKENI()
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

		internal void AGKMNBCIDEP()
		{
			roomsRemaining--;
			if (roomsRemaining > 0)
			{
				return;
			}
			_003C_003E4__this.KDHEPADAPJG(enterRoomId, NFOJHCCOJED: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FFFPIHNNEOK(enterRoomId);
			foreach (uint item in _003C_003E4__this.AKAKBIJFPMK.ToHashSet())
			{
				if (relatedRoomIds.Contains(item))
				{
					continue;
				}
				List<uint> list = _003C_003E4__this.CFLELMOBDMH(item);
				foreach (uint item2 in list)
				{
					if (!relatedRoomIds.Contains(item2))
					{
						_003C_003E4__this.HDMNIAHHIHG(item2, null, list);
					}
				}
			}
			callback?.Invoke();
			try
			{
				_003C_003E4__this.NGDOHCBPJHH?.Invoke(enterRoomId);
			}
			catch (Exception message)
			{
				LoggerHelper.Error(message);
			}
		}
	}

	[CompilerGenerated]
	private sealed class PFHGFBNGKKG
	{
		public int roomsRemaining;

		public CLLCGINKJEH _003C_003E4__this;

		public uint enterRoomId;

		public Vector3 position;

		public Vector3 eularAngles;

		public List<uint> relatedRoomIds;

		public Action callback;

		internal void AGKMNBCIDEP()
		{
			roomsRemaining--;
			if (roomsRemaining > 0)
			{
				return;
			}
			_003C_003E4__this.KDHEPADAPJG(enterRoomId, NFOJHCCOJED: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FJOCHNHAOLH(position, eularAngles);
			foreach (uint item in _003C_003E4__this.AKAKBIJFPMK.ToHashSet())
			{
				if (relatedRoomIds.Contains(item))
				{
					continue;
				}
				List<uint> list = _003C_003E4__this.CFLELMOBDMH(item);
				foreach (uint item2 in list)
				{
					if (!relatedRoomIds.Contains(item2))
					{
						_003C_003E4__this.HDMNIAHHIHG(item2, null, list);
					}
				}
			}
			callback?.Invoke();
			try
			{
				_003C_003E4__this.NGDOHCBPJHH?.Invoke(enterRoomId);
			}
			catch (Exception message)
			{
				LoggerHelper.Error(message);
			}
		}

		public PFHGFBNGKKG()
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
	private sealed class COOHAOBOCJF
	{
		public int roomsRemaining;

		public Action<bool> callback;

		public bool isForceOpenDoor;

		public CLLCGINKJEH _003C_003E4__this;

		public uint enterRoomId;

		internal void JODFGCFHAJL()
		{
			roomsRemaining--;
			if (roomsRemaining > 0)
			{
				return;
			}
			callback?.Invoke(obj: true);
			if (!isForceOpenDoor)
			{
				try
				{
					_003C_003E4__this.GNLNCPBEFCH?.Invoke(enterRoomId);
				}
				catch (Exception message)
				{
					LoggerHelper.Error(message);
				}
			}
		}

		public COOHAOBOCJF()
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
	private sealed class OFEJINKKLFC
	{
		public int roomsRemaining;

		public Action<bool> callback;

		internal void OCDMMDKMCPF()
		{
			roomsRemaining--;
			if (roomsRemaining <= 0)
			{
				callback?.Invoke(obj: true);
			}
		}

		public OFEJINKKLFC()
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
	private sealed class FKAAGALPKBC
	{
		public uint roomId;

		public bool isTargetRoom;

		public CLLCGINKJEH _003C_003E4__this;

		public Action callback;

		public FKAAGALPKBC()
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

		internal void CJJADFLKAOI()
		{
			LoggerHelper.Info($"LobbySceneManager.LoadRoomById:{roomId} success, isTargetRoom:{isTargetRoom}");
			_003C_003E4__this.IFMPNOGDOKM(roomId);
			callback?.Invoke();
			_003C_003E4__this.GBMLOPPDCKN(roomId, isTargetRoom);
		}
	}

	[CompilerGenerated]
	private sealed class EFJNCGFGNMI
	{
		public uint roomId;

		public bool isAllRelease;

		public Action onReleasingStartCallback;

		public CLLCGINKJEH _003C_003E4__this;

		public EFJNCGFGNMI()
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

		internal void HHIIOGPGCGH()
		{
			LoggerHelper.Info($"LobbySceneManager.ReleaseRoomById:{roomId} success, isAllRelease:{isAllRelease}");
			onReleasingStartCallback?.Invoke();
			_003C_003E4__this.MLFDDCJFJMM(roomId, isAllRelease);
		}
	}

	[CompilerGenerated]
	private sealed class GJDHBDGPBMF
	{
		public CLLCGINKJEH _003C_003E4__this;

		public Action<bool> callback;

		public uint roomId;

		public string newPath;

		internal void PHHKADFMGCJ()
		{
			BEKKNLHGMPE CS_0024_003C_003E8__locals14 = new BEKKNLHGMPE();
			CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1 = this;
			_003C_003E4__this.CHHMFJLNNHL = callback;
			CS_0024_003C_003E8__locals14.position = Vector3.zero;
			CS_0024_003C_003E8__locals14.commanderCtrlTrans = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN();
			if (CS_0024_003C_003E8__locals14.commanderCtrlTrans != null)
			{
				CS_0024_003C_003E8__locals14.position = CS_0024_003C_003E8__locals14.commanderCtrlTrans.position;
			}
			_003C_003E4__this.EEHFNENLADN(roomId, MJGPOGGHDLM: true, null, () =>
			{
				AimoDynamicWorldSubSceneParams gHOJPMBOCMK = new AimoDynamicWorldSubSceneParams
				{
					roomId = CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1.roomId,
					path = CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1.newPath
				};
				CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1._003C_003E4__this.PMKCPOPNIFD(gHOJPMBOCMK, () =>
				{
					CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1._003C_003E4__this.AIEDLIEOKEG(CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1.roomId, NMKBPEICFOB: true, () =>
					{
						LobbyHelper.isSceneReloading = false;
						if (CS_0024_003C_003E8__locals14.commanderCtrlTrans != null)
						{
							CS_0024_003C_003E8__locals14.commanderCtrlTrans.position = CS_0024_003C_003E8__locals14.position;
						}
					});
				});
			}, LPCNPPJJLEI: true);
		}

		internal void LPJHIFAGLHB()
		{
			callback?.Invoke(obj: false);
		}

		public GJDHBDGPBMF()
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
	private sealed class BEKKNLHGMPE
	{
		public Transform commanderCtrlTrans;

		public Vector3 position;

		public GJDHBDGPBMF CS_0024_003C_003E8__locals1;

		public Action _003C_003E9__3;

		public Action _003C_003E9__2;

		public BEKKNLHGMPE()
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

		internal void BKGLPIAIHMO()
		{
			LobbyHelper.isSceneReloading = false;
			if (commanderCtrlTrans != null)
			{
				commanderCtrlTrans.position = position;
			}
		}

		internal void CBCDEHEELNH()
		{
			AimoDynamicWorldSubSceneParams gHOJPMBOCMK = new AimoDynamicWorldSubSceneParams
			{
				roomId = CS_0024_003C_003E8__locals1.roomId,
				path = CS_0024_003C_003E8__locals1.newPath
			};
			CS_0024_003C_003E8__locals1._003C_003E4__this.PMKCPOPNIFD(gHOJPMBOCMK, () =>
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.AIEDLIEOKEG(CS_0024_003C_003E8__locals1.roomId, NMKBPEICFOB: true, () =>
				{
					LobbyHelper.isSceneReloading = false;
					if (commanderCtrlTrans != null)
					{
						commanderCtrlTrans.position = position;
					}
				});
			});
		}

		internal void JGJFCKBOGIC()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.AIEDLIEOKEG(CS_0024_003C_003E8__locals1.roomId, NMKBPEICFOB: true, () =>
			{
				LobbyHelper.isSceneReloading = false;
				if (commanderCtrlTrans != null)
				{
					commanderCtrlTrans.position = position;
				}
			});
		}
	}

	[CompilerGenerated]
	private sealed class NFGEELBPEPH
	{
		public CLLCGINKJEH _003C_003E4__this;

		public uint defaultRoomId;

		public Action callback;

		internal void FBNNJKOPBBL()
		{
			List<uint> list = _003C_003E4__this.CFLELMOBDMH(defaultRoomId);
			foreach (uint item in _003C_003E4__this.FJFOIGBJBOF)
			{
				if (!list.Contains(item))
				{
					_003C_003E4__this.BKGMJLNGGBO(item, JLDANEKNAAH: false);
				}
			}
			callback?.Invoke();
		}

		public NFGEELBPEPH()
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
	private JLJFLDJLIGF HCDBDJKFBHF__BackingField;

	private Dictionary<uint, List<uint>> NAFKALBOEDH = new Dictionary<uint, List<uint>>();

	private Dictionary<uint, int> DJACDMGMCAP = new Dictionary<uint, int>();

	public HashSet<uint> AKAKBIJFPMK = new HashSet<uint>();

	private bool CHODNBDLJEF = true;

	private Action<bool> CHHMFJLNNHL;

	private uint AGIFFGJBKHA;

	private AJKNCHEJGEA OEHCDMCIJFB;

	private GameObject MACEAGDBDHK;

	private GameObject OGKAGOAALEL;

	private Dictionary<uint, Light> DJCKBKOFANB = new Dictionary<uint, Light>();

	public static BNFNKEIIKJC CBJIBDCPLKA = BNFNKEIIKJC.PreloadByDoor;

	public static float NDFGOHBGBLE = 10f;

	public static bool NDKGKPBLJDE = false;

	public static List<uint> OMKOJPEJGDH = new List<uint> { 101u, 102u, 103u, 104u };

	private uint MEFIHLOFAKF;

	private uint MDFGBMIDPPF;

	[CompilerGenerated]
	private uint CDIEKDGFONM__BackingField;

	private uint JANGLOIEOCC;

	public List<uint> FJFOIGBJBOF;

	public JLJFLDJLIGF ECMGFKMDJDM
	{
		[CompilerGenerated]
		get
		{
			return HCDBDJKFBHF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HCDBDJKFBHF__BackingField = value;
		}
	}

	public uint EEIEEAHLPLH
	{
		[CompilerGenerated]
		get
		{
			return CDIEKDGFONM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CDIEKDGFONM__BackingField = value;
		}
	}

	public event PKJAJIPLPFG GBMLOPPDCKN;

	public event MMEPDLAICAM MLFDDCJFJMM;

	public event CFDABKPBFLB NGDOHCBPJHH;

	public event CFDABKPBFLB GNLNCPBEFCH;

	public event MAFHNOBJPKP DDDDOPHFLOI;

	public event Action NIGEHDOHJHF;

	public bool OKDEINLHNMG(uint FGGOFDJBDKM)
	{
		uint num = Singleton<KCCEOAPFOEH>.Instance.GDDHBCKBBFJ(FGGOFDJBDKM);
		if (num != 0)
		{
			FGGOFDJBDKM = num;
		}
		if (ECMGFKMDJDM == null)
		{
			return false;
		}
		return ECMGFKMDJDM.LOBPHOPAMIL(FGGOFDJBDKM) == JMGOEJFFKIB.Loaded;
	}

	private void NAICMKLIOHB()
	{
		MEFIHLOFAKF = 0u;
		MDFGBMIDPPF = 0u;
	}

	public uint HFMHDBAGBCM()
	{
		return MDFGBMIDPPF;
	}

	public bool AGNCCFGDBEO(uint FCPGFIFHLFO, out Vector3 OPADFCOKLIM, out Quaternion LLKOLAIIBDB, out Vector3 LEHHNMHJKJO)
	{
		return ECMGFKMDJDM.AGNCCFGDBEO(FCPGFIFHLFO, out OPADFCOKLIM, out LLKOLAIIBDB, out LEHHNMHJKJO);
	}

	public void AIEDLIEOKEG(uint FGGOFDJBDKM, bool NMKBPEICFOB = true, Action JJKNCOLEFOO = null)
	{
		FKAAGALPKBC CS_0024_003C_003E8__locals18 = new FKAAGALPKBC();
		CS_0024_003C_003E8__locals18.roomId = FGGOFDJBDKM;
		CS_0024_003C_003E8__locals18.isTargetRoom = NMKBPEICFOB;
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		CS_0024_003C_003E8__locals18.callback = JJKNCOLEFOO;
		LoggerHelper.Info($"LobbySceneManager.LoadRoomById:{CS_0024_003C_003E8__locals18.roomId} begin, isTargetRoom:{CS_0024_003C_003E8__locals18.isTargetRoom}");
		ECMGFKMDJDM.AIEDLIEOKEG(CS_0024_003C_003E8__locals18.roomId, () =>
		{
			LoggerHelper.Info($"LobbySceneManager.LoadRoomById:{CS_0024_003C_003E8__locals18.roomId} success, isTargetRoom:{CS_0024_003C_003E8__locals18.isTargetRoom}");
			CS_0024_003C_003E8__locals18._003C_003E4__this.IFMPNOGDOKM(CS_0024_003C_003E8__locals18.roomId);
			CS_0024_003C_003E8__locals18.callback?.Invoke();
			CS_0024_003C_003E8__locals18._003C_003E4__this.GBMLOPPDCKN(CS_0024_003C_003E8__locals18.roomId, CS_0024_003C_003E8__locals18.isTargetRoom);
		}, GJBCKFKEPIM: false, CHODNBDLJEF);
		CHODNBDLJEF = false;
		if (!AKAKBIJFPMK.Contains(CS_0024_003C_003E8__locals18.roomId))
		{
			AKAKBIJFPMK.Add(CS_0024_003C_003E8__locals18.roomId);
			BKGMJLNGGBO(CS_0024_003C_003E8__locals18.roomId, JLDANEKNAAH: true);
			NIGEHDOHJHF?.Invoke();
		}
	}

	public void FHGLCNABDNM()
	{
		PKIHAKCLDMC(EEIEEAHLPLH);
	}

	private void HEMECAOBAEP(uint HEFNDHNDOCP, uint CPODAAABELI)
	{
		PKIHAKCLDMC(CPODAAABELI);
		OPDHIKGEPBG();
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.KIAFHMOCHGL(HEFNDHNDOCP))
		{
			return;
		}
		List<uint> list = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.CFLELMOBDMH(HEFNDHNDOCP);
		for (int i = 0; i < list.Count; i++)
		{
			List<GPDCPOHFKPD> list2 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OOGCBONFKLF(list.get_Item(i));
			if (list2 != null)
			{
				for (int j = 0; j < list2.Count; j++)
				{
					list2.get_Item(j).FJCKNDEFDKB(KGLHBNLBMMA: false);
				}
			}
		}
	}

	private void PMKCPOPNIFD(AimoDynamicWorldSubSceneParams GHOJPMBOCMK, Action JJKNCOLEFOO = null)
	{
		ECMGFKMDJDM.PMKCPOPNIFD(GHOJPMBOCMK, JJKNCOLEFOO);
	}

	public List<uint> CFLELMOBDMH(uint FGGOFDJBDKM)
	{
		List<uint> list = new List<uint>();
		list.Add(FGGOFDJBDKM);
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
		if (dataById != null && NAFKALBOEDH.TryGetValue(dataById.LJAAFBOIPLJ, out var value))
		{
			foreach (uint item in value)
			{
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public void GGGKOKBOFLH(uint HEFNDHNDOCP, uint GIGHBJDICDN, Action<bool> JJKNCOLEFOO = null, bool FEALILACDIL = false)
	{
		OFEJINKKLFC CS_0024_003C_003E8__locals6 = new OFEJINKKLFC();
		CS_0024_003C_003E8__locals6.callback = JJKNCOLEFOO;
		List<uint> list = CFLELMOBDMH(HEFNDHNDOCP);
		if (list.Contains(GIGHBJDICDN))
		{
			CS_0024_003C_003E8__locals6.callback?.Invoke(obj: false);
			if (!FEALILACDIL)
			{
				try
				{
					DDDDOPHFLOI?.Invoke(HEFNDHNDOCP, GIGHBJDICDN);
					return;
				}
				catch (Exception message)
				{
					LoggerHelper.Error(message);
					return;
				}
			}
			return;
		}
		CS_0024_003C_003E8__locals6.roomsRemaining = list.Count;
		Action jJKNCOLEFOO = () =>
		{
			CS_0024_003C_003E8__locals6.roomsRemaining--;
			if (CS_0024_003C_003E8__locals6.roomsRemaining <= 0)
			{
				CS_0024_003C_003E8__locals6.callback?.Invoke(obj: true);
			}
		};
		foreach (uint item in list)
		{
			HDMNIAHHIHG(item, jJKNCOLEFOO, list);
		}
		if (FEALILACDIL)
		{
			return;
		}
		try
		{
			DDDDOPHFLOI?.Invoke(HEFNDHNDOCP, GIGHBJDICDN);
		}
		catch (Exception message2)
		{
			LoggerHelper.Error(message2);
		}
	}

	public void OPDHIKGEPBG()
	{
		BHCPPIICEPK bHCPPIICEPK = LobbyHelper.NMCLGDJLOOG();
		if (bHCPPIICEPK == null)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		HashSet<string> hashSet2 = new HashSet<string>();
		foreach (uint item in AKAKBIJFPMK)
		{
			NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(item);
			if (dataById != null)
			{
				if (!string.IsNullOrEmpty(dataById.NBLFANHBDJI))
				{
					hashSet.Add(dataById.NBLFANHBDJI);
				}
				if (!string.IsNullOrEmpty(dataById.IKPNDIKOGIO) && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.OLDKOFAEHDK(item))
				{
					hashSet2.Add(dataById.IKPNDIKOGIO);
				}
			}
		}
		foreach (uint item2 in FJFOIGBJBOF)
		{
			NGGBAOMODNK dataById2 = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(item2);
			if (dataById2 != null)
			{
				if (!string.IsNullOrEmpty(dataById2.NBLFANHBDJI))
				{
					bHCPPIICEPK.GBFFNNMCGIO(item2, hashSet.Contains(dataById2.NBLFANHBDJI));
				}
				if (!string.IsNullOrEmpty(dataById2.IKPNDIKOGIO))
				{
					bHCPPIICEPK.EOCEEDOAGPE(item2, hashSet2.Contains(dataById2.IKPNDIKOGIO));
				}
			}
		}
	}

	[IteratorStateMachine(typeof(HECIHABKNPD))]
	private IEnumerator NHPIFIDKIOB(float JJBDBCJPHGF, Action JJKNCOLEFOO)
	{
		//yield-return decompiler failed: Could not find currentField
		return new HECIHABKNPD(0)
		{
			enterTime = JJBDBCJPHGF,
			callback = JJKNCOLEFOO
		};
	}

	public void LKJIOCONNNG(uint CPODAAABELI, Action JJKNCOLEFOO = null, bool IFNGNIFODLE = true)
	{
		BGOJPLOMEKK CS_0024_003C_003E8__locals6 = new BGOJPLOMEKK();
		CS_0024_003C_003E8__locals6.enterRoomId = CPODAAABELI;
		CS_0024_003C_003E8__locals6.autoCloseBlack = IFNGNIFODLE;
		CS_0024_003C_003E8__locals6.callback = JJKNCOLEFOO;
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.2f, () =>
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(CS_0024_003C_003E8__locals6.enterRoomId, () =>
			{
				if (CS_0024_003C_003E8__locals6.autoCloseBlack)
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.2f, null, Ease.Linear, EECHJBEKAJE: false);
				}
				CS_0024_003C_003E8__locals6.callback?.Invoke();
			});
		}, Ease.Linear, EECHJBEKAJE: false);
	}

	public void PEFPLNCPHAG(uint HEFNDHNDOCP, uint CPODAAABELI, Action<bool> JJKNCOLEFOO = null, bool PCBPJHILJJL = false)
	{
		COOHAOBOCJF CS_0024_003C_003E8__locals15 = new COOHAOBOCJF();
		CS_0024_003C_003E8__locals15.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals15.isForceOpenDoor = PCBPJHILJJL;
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		CS_0024_003C_003E8__locals15.enterRoomId = CPODAAABELI;
		List<uint> list = CFLELMOBDMH(CS_0024_003C_003E8__locals15.enterRoomId);
		if (list.Contains(HEFNDHNDOCP))
		{
			CS_0024_003C_003E8__locals15.callback?.Invoke(obj: false);
			if (!CS_0024_003C_003E8__locals15.isForceOpenDoor)
			{
				try
				{
					GNLNCPBEFCH?.Invoke(CS_0024_003C_003E8__locals15.enterRoomId);
					return;
				}
				catch (Exception message)
				{
					LoggerHelper.Error(message);
					return;
				}
			}
			return;
		}
		CS_0024_003C_003E8__locals15.roomsRemaining = list.Count;
		Action jJKNCOLEFOO = () =>
		{
			CS_0024_003C_003E8__locals15.roomsRemaining--;
			if (CS_0024_003C_003E8__locals15.roomsRemaining <= 0)
			{
				CS_0024_003C_003E8__locals15.callback?.Invoke(obj: true);
				if (!CS_0024_003C_003E8__locals15.isForceOpenDoor)
				{
					try
					{
						CS_0024_003C_003E8__locals15._003C_003E4__this.GNLNCPBEFCH?.Invoke(CS_0024_003C_003E8__locals15.enterRoomId);
					}
					catch (Exception message2)
					{
						LoggerHelper.Error(message2);
					}
				}
			}
		};
		foreach (uint item in list)
		{
			LJLMDAKIKKJ(item, jJKNCOLEFOO, list);
		}
	}

	public void MLNGNDGKCJP(uint GLMHFKJLMDP, Action<uint> JJKNCOLEFOO = null)
	{
		JBKKFHKFMFA CS_0024_003C_003E8__locals10 = new JBKKFHKFMFA();
		CS_0024_003C_003E8__locals10.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals10.roomId = Singleton<FHBNACNALEO>.Instance.KGDAIKBLKFF(GLMHFKJLMDP);
		if (CS_0024_003C_003E8__locals10.roomId == 0)
		{
			return;
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH == CS_0024_003C_003E8__locals10.roomId)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OINIOEJHLNJ(CS_0024_003C_003E8__locals10.roomId);
			CS_0024_003C_003E8__locals10.callback?.Invoke(CS_0024_003C_003E8__locals10.roomId);
		}
		else
		{
			NGNMKJHNLLJ(CS_0024_003C_003E8__locals10.roomId, FHLHNHNONFG: false, () =>
			{
				CS_0024_003C_003E8__locals10.callback?.Invoke(CS_0024_003C_003E8__locals10.roomId);
			});
		}
	}

	private void HPEJOOGCCJI(uint FGGOFDJBDKM)
	{
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
		if (dataById != null && dataById.HONGFOKOCBH == 0)
		{
			BOPLODIKBHE(0u);
		}
		List<GPDCPOHFKPD> list = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OOGCBONFKLF(FGGOFDJBDKM);
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				list.get_Item(i).FJCKNDEFDKB(KGLHBNLBMMA: true);
			}
		}
	}

	public void KDHEPADAPJG(uint FGGOFDJBDKM, bool NFOJHCCOJED)
	{
		if (FGGOFDJBDKM != EEIEEAHLPLH && FGGOFDJBDKM != 0)
		{
			EEIEEAHLPLH = FGGOFDJBDKM;
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyRoomChanged, FGGOFDJBDKM, null);
			if (!NFOJHCCOJED)
			{
				PKIHAKCLDMC(FGGOFDJBDKM);
			}
		}
	}

	private void PKIHAKCLDMC(uint FGGOFDJBDKM)
	{
		BHCPPIICEPK bHCPPIICEPK = LobbyHelper.NMCLGDJLOOG();
		if (bHCPPIICEPK != null)
		{
			NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
			if (dataById != null)
			{
				bHCPPIICEPK.BOPLODIKBHE(dataById.HONGFOKOCBH);
			}
		}
	}

	public uint GGCGPPDNLDH()
	{
		return MEFIHLOFAKF;
	}

	private void IGJIKBPIKEN(uint FGGOFDJBDKM, bool MJGPOGGHDLM)
	{
		BKGMJLNGGBO(FGGOFDJBDKM, JLDANEKNAAH: false);
		DJCKBKOFANB.Remove(FGGOFDJBDKM);
		if (FGGOFDJBDKM == 102)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PDPOILAAKJN();
		}
		OPDHIKGEPBG();
	}

	private void IHLDELEEGNP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((INLAKKOIMAP)DKMPBDOFJNA.NGKDJOAJPGD != null)
		{
			PKIHAKCLDMC(EEIEEAHLPLH);
		}
	}

	public bool KIAFHMOCHGL(uint FGGOFDJBDKM)
	{
		uint num = Singleton<KCCEOAPFOEH>.Instance.GDDHBCKBBFJ(FGGOFDJBDKM);
		if (num == 0)
		{
			return AKAKBIJFPMK.Contains(FGGOFDJBDKM);
		}
		return AKAKBIJFPMK.Contains(num);
	}

	private void LBCDPCDFMCC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
		{
			Singleton<EFGLCGLPMEC>.Instance.BGJNNLCBGFK();
		}
	}

	private void HDMNIAHHIHG(uint FGGOFDJBDKM, Action JJKNCOLEFOO = null, List<uint> LINLKIPHNBG = null)
	{
		try
		{
			if (CBJIBDCPLKA == BNFNKEIIKJC.Adjoin && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
			{
				List<uint> first = NMIFKNAKHGL(FGGOFDJBDKM);
				List<uint> second = NMIFKNAKHGL(EEIEEAHLPLH);
				List<uint> list = first.Except(second).ToList();
				if (list.Contains(FGGOFDJBDKM))
				{
					if (NDKGKPBLJDE && OMKOJPEJGDH.Contains(FGGOFDJBDKM))
					{
						MLFDDCJFJMM(FGGOFDJBDKM, MJGPOGGHDLM: false);
					}
					else
					{
						EEHFNENLADN(FGGOFDJBDKM, MJGPOGGHDLM: true, JJKNCOLEFOO);
					}
				}
				else
				{
					MLFDDCJFJMM(FGGOFDJBDKM, MJGPOGGHDLM: false);
				}
				{
					foreach (uint item in list)
					{
						if (item != FGGOFDJBDKM && item != EEIEEAHLPLH && (LINLKIPHNBG == null || !LINLKIPHNBG.Contains(item)))
						{
							if (NDKGKPBLJDE && OMKOJPEJGDH.Contains(item))
							{
								MLFDDCJFJMM(item, MJGPOGGHDLM: false);
							}
							else
							{
								EEHFNENLADN(item);
							}
						}
					}
					return;
				}
			}
			if (NDKGKPBLJDE && OMKOJPEJGDH.Contains(FGGOFDJBDKM))
			{
				MLFDDCJFJMM(FGGOFDJBDKM, MJGPOGGHDLM: false);
			}
			else
			{
				EEHFNENLADN(FGGOFDJBDKM, MJGPOGGHDLM: true, JJKNCOLEFOO);
			}
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
	}

	public void NDKFGHNPKDA(uint FGGOFDJBDKM, Vector3 OPADFCOKLIM, Vector3 GNGPBFGMHDI, Action JJKNCOLEFOO = null, bool EECHJBEKAJE = true)
	{
		JHFPDFFIIHN CS_0024_003C_003E8__locals18 = new JHFPDFFIIHN();
		CS_0024_003C_003E8__locals18.roomId = FGGOFDJBDKM;
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		CS_0024_003C_003E8__locals18.position = OPADFCOKLIM;
		CS_0024_003C_003E8__locals18.eularAngles = GNGPBFGMHDI;
		CS_0024_003C_003E8__locals18.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals18.enterTime = Time.time;
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.2f, () =>
		{
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH == CS_0024_003C_003E8__locals18.roomId)
			{
				CS_0024_003C_003E8__locals18._003C_003E4__this.OEHCDMCIJFB?.OFCHJEBIIKP();
				CS_0024_003C_003E8__locals18._003C_003E4__this.OEHCDMCIJFB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.6f, (object o) =>
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FJOCHNHAOLH(CS_0024_003C_003E8__locals18.position, CS_0024_003C_003E8__locals18.eularAngles);
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.2f);
					CS_0024_003C_003E8__locals18.callback?.Invoke();
				});
			}
			else
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(CS_0024_003C_003E8__locals18.roomId, CS_0024_003C_003E8__locals18.position, CS_0024_003C_003E8__locals18.eularAngles, () =>
				{
					float num = Time.time - CS_0024_003C_003E8__locals18.enterTime;
					if (num >= 1.8f)
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.MNMGCPLPKFL(() =>
						{
							_ = 8;
							/*Error near IL_0001: Unknown opcode: 0xEC*/;
						});
					}
					else
					{
						CS_0024_003C_003E8__locals18._003C_003E4__this.OEHCDMCIJFB?.OFCHJEBIIKP();
						CS_0024_003C_003E8__locals18._003C_003E4__this.OEHCDMCIJFB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.8f - num, (object o) =>
						{
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.MNMGCPLPKFL(() =>
							{
								_ = 8;
								/*Error near IL_0001: Unknown opcode: 0xEC*/;
							});
						});
					}
				});
			}
		}, Ease.Linear, EECHJBEKAJE);
	}

	private void BOPLODIKBHE(uint PAPJDGEPNMB)
	{
		LobbyHelper.NMCLGDJLOOG()?.BOPLODIKBHE(PAPJDGEPNMB);
	}

	public override void HDHBPLBCFEH()
	{
		base.HDHBPLBCFEH();
		NAICMKLIOHB();
	}

	private void IFMPNOGDOKM(uint FGGOFDJBDKM)
	{
		List<GameObject> list = ECMGFKMDJDM.OOMBMLBPIIJ(FGGOFDJBDKM);
		if (list == null || list.Count == 0)
		{
			return;
		}
		Light light = null;
		foreach (GameObject item in list)
		{
			if (item == null)
			{
				continue;
			}
			if (item.transform.parent.name == "_SceneEffect")
			{
				Light[] componentsInChildren = item.GetComponentsInChildren<Light>(includeInactive: true);
				foreach (Light light2 in componentsInChildren)
				{
					if (light2 != null && light2.gameObject.name == "main_light_other")
					{
						light = light2;
						break;
					}
				}
			}
			if (light != null)
			{
				break;
			}
		}
		if (light != null)
		{
			DJCKBKOFANB.set_Item(FGGOFDJBDKM, light);
		}
		else
		{
			DJCKBKOFANB.Remove(FGGOFDJBDKM);
		}
	}

	public void BKGMJLNGGBO(uint FGGOFDJBDKM, bool JLDANEKNAAH)
	{
		ECMGFKMDJDM.BKGMJLNGGBO(FGGOFDJBDKM, JLDANEKNAAH);
	}

	private void ANINNJHFKPP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((uint)DKMPBDOFJNA.NGKDJOAJPGD == AGIFFGJBKHA)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.3f, null, Ease.Linear, EECHJBEKAJE: false);
			Action<bool> cHHMFJLNNHL = CHHMFJLNNHL;
			CHHMFJLNNHL = null;
			AGIFFGJBKHA = 0u;
			cHHMFJLNNHL?.Invoke(obj: false);
		}
	}

	public void MIEBCLPOBFI(uint FGGOFDJBDKM, bool NMBFAHLNFFF)
	{
		if (DJCKBKOFANB.TryGetValue(FGGOFDJBDKM, out var value) && value != null)
		{
			value.KJKHOEOBEPE(NMBFAHLNFFF);
		}
	}

	public void LANPFADCPIO(uint FGGOFDJBDKM, Action<bool> JJKNCOLEFOO = null)
	{
		GJDHBDGPBMF CS_0024_003C_003E8__locals25 = new GJDHBDGPBMF();
		CS_0024_003C_003E8__locals25._003C_003E4__this = this;
		CS_0024_003C_003E8__locals25.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals25.roomId = FGGOFDJBDKM;
		if (LobbyHelper.isSceneDayNightSwitching || LobbyHelper.isSceneReloading)
		{
			return;
		}
		CS_0024_003C_003E8__locals25.newPath = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.MPDFJBEHBOF(CS_0024_003C_003E8__locals25.roomId);
		BMLKEHOHLGO bMLKEHOHLGO = ECMGFKMDJDM.DDKOMKCAOOK(CS_0024_003C_003E8__locals25.roomId);
		if (bMLKEHOHLGO != null && bMLKEHOHLGO.LJOKKHADJFE == CS_0024_003C_003E8__locals25.newPath)
		{
			CS_0024_003C_003E8__locals25.callback?.Invoke(obj: true);
		}
		else if (KIAFHMOCHGL(CS_0024_003C_003E8__locals25.roomId))
		{
			AGIFFGJBKHA = CS_0024_003C_003E8__locals25.roomId;
			LobbyHelper.isSceneReloading = true;
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.1f, () =>
			{
				BEKKNLHGMPE CS_0024_003C_003E8__locals33 = new BEKKNLHGMPE();
				CS_0024_003C_003E8__locals33.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals25;
				CS_0024_003C_003E8__locals25._003C_003E4__this.CHHMFJLNNHL = CS_0024_003C_003E8__locals25.callback;
				CS_0024_003C_003E8__locals33.position = Vector3.zero;
				CS_0024_003C_003E8__locals33.commanderCtrlTrans = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN();
				if (CS_0024_003C_003E8__locals33.commanderCtrlTrans != null)
				{
					CS_0024_003C_003E8__locals33.position = CS_0024_003C_003E8__locals33.commanderCtrlTrans.position;
				}
				CS_0024_003C_003E8__locals25._003C_003E4__this.EEHFNENLADN(CS_0024_003C_003E8__locals25.roomId, MJGPOGGHDLM: true, null, () =>
				{
					AimoDynamicWorldSubSceneParams gHOJPMBOCMK = new AimoDynamicWorldSubSceneParams
					{
						roomId = CS_0024_003C_003E8__locals33.CS_0024_003C_003E8__locals1.roomId,
						path = CS_0024_003C_003E8__locals33.CS_0024_003C_003E8__locals1.newPath
					};
					CS_0024_003C_003E8__locals33.CS_0024_003C_003E8__locals1._003C_003E4__this.PMKCPOPNIFD(gHOJPMBOCMK, () =>
					{
						CS_0024_003C_003E8__locals33.CS_0024_003C_003E8__locals1._003C_003E4__this.AIEDLIEOKEG(CS_0024_003C_003E8__locals33.CS_0024_003C_003E8__locals1.roomId, NMKBPEICFOB: true, () =>
						{
							LobbyHelper.isSceneReloading = false;
							if (CS_0024_003C_003E8__locals33.commanderCtrlTrans != null)
							{
								CS_0024_003C_003E8__locals33.commanderCtrlTrans.position = CS_0024_003C_003E8__locals33.position;
							}
						});
					});
				}, LPCNPPJJLEI: true);
			}, Ease.Linear, EECHJBEKAJE: false);
		}
		else
		{
			AimoDynamicWorldSubSceneParams aimoDynamicWorldSubSceneParams = new AimoDynamicWorldSubSceneParams();
			aimoDynamicWorldSubSceneParams.roomId = CS_0024_003C_003E8__locals25.roomId;
			aimoDynamicWorldSubSceneParams.path = CS_0024_003C_003E8__locals25.newPath;
			PMKCPOPNIFD(aimoDynamicWorldSubSceneParams, () =>
			{
				CS_0024_003C_003E8__locals25.callback?.Invoke(obj: false);
			});
		}
	}

	public void EEHFNENLADN(uint FGGOFDJBDKM, bool MJGPOGGHDLM = true, Action AEEFCCNPBBG = null, Action FMGKIEHMEFO = null, bool LPCNPPJJLEI = false)
	{
		EFJNCGFGNMI CS_0024_003C_003E8__locals17 = new EFJNCGFGNMI();
		CS_0024_003C_003E8__locals17.roomId = FGGOFDJBDKM;
		CS_0024_003C_003E8__locals17.isAllRelease = MJGPOGGHDLM;
		CS_0024_003C_003E8__locals17.onReleasingStartCallback = AEEFCCNPBBG;
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		LoggerHelper.Info($"LobbySceneManager.ReleaseRoomById:{CS_0024_003C_003E8__locals17.roomId} begin, isAllRelease:{CS_0024_003C_003E8__locals17.isAllRelease}");
		ECMGFKMDJDM.EEHFNENLADN(CS_0024_003C_003E8__locals17.roomId, () =>
		{
			LoggerHelper.Info($"LobbySceneManager.ReleaseRoomById:{CS_0024_003C_003E8__locals17.roomId} success, isAllRelease:{CS_0024_003C_003E8__locals17.isAllRelease}");
			CS_0024_003C_003E8__locals17.onReleasingStartCallback?.Invoke();
			CS_0024_003C_003E8__locals17._003C_003E4__this.MLFDDCJFJMM(CS_0024_003C_003E8__locals17.roomId, CS_0024_003C_003E8__locals17.isAllRelease);
		}, FMGKIEHMEFO, LPCNPPJJLEI);
		if (CS_0024_003C_003E8__locals17.isAllRelease && AKAKBIJFPMK.Contains(CS_0024_003C_003E8__locals17.roomId))
		{
			AKAKBIJFPMK.Remove(CS_0024_003C_003E8__locals17.roomId);
			BKGMJLNGGBO(CS_0024_003C_003E8__locals17.roomId, JLDANEKNAAH: false);
			NIGEHDOHJHF?.Invoke();
		}
	}

	public void JMBKNGKJEBM(uint KHDLPNAEHEJ, BHCPPIICEPK CKJCOAFNHGA, Action JJKNCOLEFOO = null)
	{
		NFGEELBPEPH CS_0024_003C_003E8__locals10 = new NFGEELBPEPH();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.defaultRoomId = KHDLPNAEHEJ;
		CS_0024_003C_003E8__locals10.callback = JJKNCOLEFOO;
		LKPKEOCIFAI.JIBMJKOPLEJ.ForcePreLoadAll();
		List<NGGBAOMODNK> list = LKPKEOCIFAI.JIBMJKOPLEJ.GetList();
		List<AimoDynamicWorldSubSceneParams> list2 = new List<AimoDynamicWorldSubSceneParams>();
		for (int i = 0; i < list.Count; i++)
		{
			NGGBAOMODNK nGGBAOMODNK = list.get_Item(i);
			string text = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.MPDFJBEHBOF(nGGBAOMODNK.FDKMFJFIDEI);
			if (!MFOJJCADFLK.FNGCCMMKDEK(text))
			{
				if (Singleton<AHLDGDCHIPA>.Instance.AJNDINDCNLL(text))
				{
					list2.Add(new AimoDynamicWorldSubSceneParams
					{
						path = text,
						roomId = nGGBAOMODNK.FDKMFJFIDEI
					});
				}
				else
				{
					LoggerHelper.Error($"房间{nGGBAOMODNK.FDKMFJFIDEI}的场景数据不存在:{text}");
				}
			}
		}
		PFGFDCINJIC eABKAOABJKM = new PFGFDCINJIC
		{
			INAOKBCHBJF = list2.ToArray(),
			NKAPEHMHMDB = Camera.main,
			GCMJDPMOHGA = CKJCOAFNHGA.MKNEBOECPAG
		};
		ECMGFKMDJDM.JMBKNGKJEBM(eABKAOABJKM);
		FJFOIGBJBOF = ECMGFKMDJDM.BBOAPCNCBEE.Keys.OrderBy((uint result) => result).ToList();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(CS_0024_003C_003E8__locals10.defaultRoomId, () =>
		{
			List<uint> list3 = CS_0024_003C_003E8__locals10._003C_003E4__this.CFLELMOBDMH(CS_0024_003C_003E8__locals10.defaultRoomId);
			foreach (uint item in CS_0024_003C_003E8__locals10._003C_003E4__this.FJFOIGBJBOF)
			{
				if (!list3.Contains(item))
				{
					CS_0024_003C_003E8__locals10._003C_003E4__this.BKGMJLNGGBO(item, JLDANEKNAAH: false);
				}
			}
			CS_0024_003C_003E8__locals10.callback?.Invoke();
		});
		if (!NDKGKPBLJDE)
		{
			return;
		}
		foreach (uint item2 in OMKOJPEJGDH)
		{
			if (item2 != CS_0024_003C_003E8__locals10.defaultRoomId)
			{
				AIEDLIEOKEG(item2, NMKBPEICFOB: false);
			}
		}
	}

	public override void CLOLOIGJNFF()
	{
		base.CLOLOIGJNFF();
		ECMGFKMDJDM = new JLJFLDJLIGF();
		LKPKEOCIFAI.JIBMJKOPLEJ.ForcePreLoadAll();
		foreach (NGGBAOMODNK item in LKPKEOCIFAI.JIBMJKOPLEJ.GetList())
		{
			if (item.LJAAFBOIPLJ != 0)
			{
				if (!NAFKALBOEDH.ContainsKey(item.LJAAFBOIPLJ))
				{
					NAFKALBOEDH.Add(item.LJAAFBOIPLJ, new List<uint>());
				}
				NAFKALBOEDH.get_Item(item.LJAAFBOIPLJ).Add(item.FDKMFJFIDEI);
			}
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.GBMLOPPDCKN += PFJPEOAKNBN;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.MLFDDCJFJMM += IGJIKBPIKEN;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.GNLNCPBEFCH += HPEJOOGCCJI;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.DDDDOPHFLOI += HEMECAOBAEP;
		Singleton<MessageSystemEx>.Instance.AddListener(400000u, LLHJIAMAHKO);
		Singleton<MessageSystemEx>.Instance.AddListener(400003u, IHLDELEEGNP);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, ANINNJHFKPP);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnLobbyChangeRoleSex, LBCDPCDFMCC);
	}

	public void PLAKOPLDFLN(uint CPODAAABELI, Action JJKNCOLEFOO = null)
	{
		APFBHFOKENI CS_0024_003C_003E8__locals22 = new APFBHFOKENI();
		CS_0024_003C_003E8__locals22._003C_003E4__this = this;
		CS_0024_003C_003E8__locals22.enterRoomId = CPODAAABELI;
		CS_0024_003C_003E8__locals22.callback = JJKNCOLEFOO;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.HEKDAKMJOPG = false;
		LobbyHelper.NMCLGDJLOOG()?.OCCEEPFALPO();
		CS_0024_003C_003E8__locals22.relatedRoomIds = CFLELMOBDMH(CS_0024_003C_003E8__locals22.enterRoomId);
		CS_0024_003C_003E8__locals22.roomsRemaining = CS_0024_003C_003E8__locals22.relatedRoomIds.Count;
		Action jJKNCOLEFOO = () =>
		{
			CS_0024_003C_003E8__locals22.roomsRemaining--;
			if (CS_0024_003C_003E8__locals22.roomsRemaining <= 0)
			{
				CS_0024_003C_003E8__locals22._003C_003E4__this.KDHEPADAPJG(CS_0024_003C_003E8__locals22.enterRoomId, NFOJHCCOJED: false);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FFFPIHNNEOK(CS_0024_003C_003E8__locals22.enterRoomId);
				foreach (uint item in CS_0024_003C_003E8__locals22._003C_003E4__this.AKAKBIJFPMK.ToHashSet())
				{
					if (!CS_0024_003C_003E8__locals22.relatedRoomIds.Contains(item))
					{
						List<uint> list = CS_0024_003C_003E8__locals22._003C_003E4__this.CFLELMOBDMH(item);
						foreach (uint item2 in list)
						{
							if (!CS_0024_003C_003E8__locals22.relatedRoomIds.Contains(item2))
							{
								CS_0024_003C_003E8__locals22._003C_003E4__this.HDMNIAHHIHG(item2, null, list);
							}
						}
					}
				}
				CS_0024_003C_003E8__locals22.callback?.Invoke();
				try
				{
					CS_0024_003C_003E8__locals22._003C_003E4__this.NGDOHCBPJHH?.Invoke(CS_0024_003C_003E8__locals22.enterRoomId);
				}
				catch (Exception message)
				{
					LoggerHelper.Error(message);
				}
			}
		};
		foreach (uint item3 in CS_0024_003C_003E8__locals22.relatedRoomIds)
		{
			LJLMDAKIKKJ(item3, jJKNCOLEFOO, CS_0024_003C_003E8__locals22.relatedRoomIds);
		}
	}

	private void LLHJIAMAHKO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((CJABGJDPIJP)DKMPBDOFJNA.NGKDJOAJPGD != null)
		{
			BOPLODIKBHE(0u);
		}
	}

	private void LJLMDAKIKKJ(uint FGGOFDJBDKM, Action JJKNCOLEFOO = null, List<uint> LINLKIPHNBG = null)
	{
		try
		{
			AIEDLIEOKEG(FGGOFDJBDKM, NMKBPEICFOB: true, JJKNCOLEFOO);
			if (CBJIBDCPLKA != BNFNKEIIKJC.Adjoin || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
			{
				return;
			}
			foreach (uint item in NMIFKNAKHGL(FGGOFDJBDKM))
			{
				if (item != FGGOFDJBDKM && item != EEIEEAHLPLH && (LINLKIPHNBG == null || !LINLKIPHNBG.Contains(item)))
				{
					AIEDLIEOKEG(item, NMKBPEICFOB: false);
				}
			}
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
	}

	public override void HIMGLOBHPPI()
	{
		base.HIMGLOBHPPI();
		ECMGFKMDJDM?.Update(Time.deltaTime);
		DEGKCOCDFIG();
		FOLAPHCMELC();
	}

	public void AHPCCILCBIB()
	{
		MEFIHLOFAKF++;
	}

	private void PFJPEOAKNBN(uint FGGOFDJBDKM, bool NMKBPEICFOB)
	{
		BKGMJLNGGBO(FGGOFDJBDKM, NMKBPEICFOB);
		if (FGGOFDJBDKM == 102)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CMDAMLKPOOI();
		}
		OPDHIKGEPBG();
	}

	private void DEGKCOCDFIG()
	{
		if (CBJIBDCPLKA != BNFNKEIIKJC.PreloadByDoor || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
		{
			return;
		}
		Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN();
		if (!(transform != null) || !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.NFPCBJLKFBL)
		{
			return;
		}
		List<OOCMCAKJEOO> list = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.OLPFBCODHBE(EEIEEAHLPLH);
		if (list == null || list.Count <= 0)
		{
			return;
		}
		foreach (OOCMCAKJEOO item in list)
		{
			if (!item.EBCDNLHHEFJ || item.JBOMIDILOMG != PJGBHLNFILI.Close)
			{
				continue;
			}
			uint num = item.HLIBNGJOGAG(EEIEEAHLPLH);
			if (num == 0 || (NDKGKPBLJDE && OMKOJPEJGDH.Contains(num)))
			{
				continue;
			}
			float num2 = Vector3.Distance(transform.position, item.GBNCDMBLKMC().transform.position);
			if (num2 < NDFGOHBGBLE)
			{
				JMGOEJFFKIB jMGOEJFFKIB = ECMGFKMDJDM.LOBPHOPAMIL(num);
				if (jMGOEJFFKIB == JMGOEJFFKIB.None || jMGOEJFFKIB == JMGOEJFFKIB.Preload)
				{
					int num3 = (int)Mathf.Round((1f - num2 / NDFGOHBGBLE) * 100f);
					num3 = num3 / 10 * 10;
					if (num3 > 0 && (!DJACDMGMCAP.TryGetValue(num, out var value) || value != num3))
					{
						ECMGFKMDJDM.JCGNNBHNDED(num, (float)num3 * 0.01f);
						DJACDMGMCAP.set_Item(num, num3);
					}
				}
			}
			else if (DJACDMGMCAP.ContainsKey(num))
			{
				EEHFNENLADN(num);
				DJACDMGMCAP.Remove(num);
			}
		}
		foreach (uint item2 in DJACDMGMCAP.Keys.ToList())
		{
			bool flag = false;
			foreach (OOCMCAKJEOO item3 in list)
			{
				if (item3.ABENNHPNFKF(item2))
				{
					flag = true;
					break;
				}
			}
			if (!flag && ECMGFKMDJDM.LOBPHOPAMIL(item2) == JMGOEJFFKIB.Preload)
			{
				EEHFNENLADN(item2);
				DJACDMGMCAP.Remove(item2);
			}
		}
	}

	public List<uint> NMIFKNAKHGL(uint FGGOFDJBDKM)
	{
		List<uint> list = new List<uint>();
		list.Add(FGGOFDJBDKM);
		LKPKEOCIFAI.FKIBPNEIPHK.ForcePreLoadAll();
		foreach (IMDMKIDNBDE item in LKPKEOCIFAI.FKIBPNEIPHK.GetList())
		{
			List<KIFAHDCJPML> list2 = HJFIHDFHLNM.IBFBHCPJHPP(item.PMCABJDFNDH);
			if (list2.Count <= 0 || BNBIEELLEML.BAPPFLKMIFO(list2.get_Item(0)).IndexOf(302u) <= -1)
			{
				continue;
			}
			string[] array = item.KFNMDMCJOCD.Split(',');
			uint num = 0u;
			uint num2 = 0u;
			if (array.Length != 0)
			{
				num = uint.Parse(array[0]);
			}
			if (array.Length > 1)
			{
				num2 = uint.Parse(array[1]);
			}
			if (num == 0 || num2 == 0)
			{
				continue;
			}
			if (num == FGGOFDJBDKM)
			{
				if (!list.Contains(num2))
				{
					list.Add(num2);
				}
			}
			else if (num2 == FGGOFDJBDKM && !list.Contains(num))
			{
				list.Add(num);
			}
		}
		return list;
	}

	public List<uint> MIPIGJNHMBK()
	{
		return AKAKBIJFPMK.ToList();
	}

	public void JAINKKKOMDH(uint FGGOFDJBDKM, Vector3 OPADFCOKLIM, Vector3 GNGPBFGMHDI, Action JJKNCOLEFOO = null)
	{
		FLIKIGIPNBB CS_0024_003C_003E8__locals3 = new FLIKIGIPNBB();
		CS_0024_003C_003E8__locals3.callback = JJKNCOLEFOO;
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH == FGGOFDJBDKM)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FJOCHNHAOLH(OPADFCOKLIM, GNGPBFGMHDI);
			CS_0024_003C_003E8__locals3.callback?.Invoke();
			return;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(FGGOFDJBDKM, OPADFCOKLIM, GNGPBFGMHDI, () =>
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.MNMGCPLPKFL(() =>
			{
				CS_0024_003C_003E8__locals3.callback?.Invoke();
			});
		});
	}

	public void PLAKOPLDFLN(uint CPODAAABELI, Vector3 OPADFCOKLIM, Vector3 GNGPBFGMHDI, Action JJKNCOLEFOO = null)
	{
		PFHGFBNGKKG CS_0024_003C_003E8__locals25 = new PFHGFBNGKKG();
		CS_0024_003C_003E8__locals25._003C_003E4__this = this;
		CS_0024_003C_003E8__locals25.enterRoomId = CPODAAABELI;
		CS_0024_003C_003E8__locals25.position = OPADFCOKLIM;
		CS_0024_003C_003E8__locals25.eularAngles = GNGPBFGMHDI;
		CS_0024_003C_003E8__locals25.callback = JJKNCOLEFOO;
		LobbyHelper.NMCLGDJLOOG()?.OCCEEPFALPO();
		CS_0024_003C_003E8__locals25.relatedRoomIds = CFLELMOBDMH(CS_0024_003C_003E8__locals25.enterRoomId);
		CS_0024_003C_003E8__locals25.roomsRemaining = CS_0024_003C_003E8__locals25.relatedRoomIds.Count;
		Action jJKNCOLEFOO = () =>
		{
			CS_0024_003C_003E8__locals25.roomsRemaining--;
			if (CS_0024_003C_003E8__locals25.roomsRemaining <= 0)
			{
				CS_0024_003C_003E8__locals25._003C_003E4__this.KDHEPADAPJG(CS_0024_003C_003E8__locals25.enterRoomId, NFOJHCCOJED: false);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FJOCHNHAOLH(CS_0024_003C_003E8__locals25.position, CS_0024_003C_003E8__locals25.eularAngles);
				foreach (uint item in CS_0024_003C_003E8__locals25._003C_003E4__this.AKAKBIJFPMK.ToHashSet())
				{
					if (!CS_0024_003C_003E8__locals25.relatedRoomIds.Contains(item))
					{
						List<uint> list = CS_0024_003C_003E8__locals25._003C_003E4__this.CFLELMOBDMH(item);
						foreach (uint item2 in list)
						{
							if (!CS_0024_003C_003E8__locals25.relatedRoomIds.Contains(item2))
							{
								CS_0024_003C_003E8__locals25._003C_003E4__this.HDMNIAHHIHG(item2, null, list);
							}
						}
					}
				}
				CS_0024_003C_003E8__locals25.callback?.Invoke();
				try
				{
					CS_0024_003C_003E8__locals25._003C_003E4__this.NGDOHCBPJHH?.Invoke(CS_0024_003C_003E8__locals25.enterRoomId);
				}
				catch (Exception message)
				{
					LoggerHelper.Error(message);
				}
			}
		};
		foreach (uint item3 in CS_0024_003C_003E8__locals25.relatedRoomIds)
		{
			LJLMDAKIKKJ(item3, jJKNCOLEFOO, CS_0024_003C_003E8__locals25.relatedRoomIds);
		}
	}

	public void OHCOMPCBDGE()
	{
		MDFGBMIDPPF++;
	}

	private void FOLAPHCMELC()
	{
		if (EEIEEAHLPLH != JANGLOIEOCC && !AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.PKDGPAJBEAC && !(Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL(KOOODOBOGBA.OFPKOLFGBEM.SystemLoadScene) is HEMNFIMJION) && Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() is MLICAFOJDLO mLICAFOJDLO && mLICAFOJDLO.MLLNNPOCEDM.activeInHierarchy)
		{
			INDNGCLJBCG.IJLKCDGLNJB(EEIEEAHLPLH);
			JANGLOIEOCC = EEIEEAHLPLH;
		}
	}

	public void NGNMKJHNLLJ(uint CPODAAABELI, bool FHLHNHNONFG = false, Action JJKNCOLEFOO = null)
	{
		LGAHADFOALD CS_0024_003C_003E8__locals12 = new LGAHADFOALD();
		CS_0024_003C_003E8__locals12.closeAllUI = FHLHNHNONFG;
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.enterRoomId = CPODAAABELI;
		CS_0024_003C_003E8__locals12.callback = JJKNCOLEFOO;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyLoadingPanel, new HEMNFIMJION.JBMACPPOBDO(CS_0024_003C_003E8__locals12.enterRoomId), 0u, KOOODOBOGBA.OFPKOLFGBEM.SystemLoadScene, null, () =>
		{
			GIPHKNNFEHM CS_0024_003C_003E8__locals15 = new GIPHKNNFEHM();
			CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals12;
			if (CS_0024_003C_003E8__locals12.closeAllUI)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EGNMIPOPOII();
			}
			CS_0024_003C_003E8__locals12._003C_003E4__this.JANGLOIEOCC = 0u;
			CS_0024_003C_003E8__locals15.enterTime = Time.time;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(CS_0024_003C_003E8__locals12.enterRoomId, () =>
			{
				GameRoot.Instance.StartCoroutine(CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1._003C_003E4__this.NHPIFIDKIOB(CS_0024_003C_003E8__locals15.enterTime, CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.callback));
			});
		});
	}

	public override void DBACAELENFL()
	{
		base.DBACAELENFL();
		ECMGFKMDJDM?.GCOIBHGFMOC();
		NAFKALBOEDH.Clear();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.GBMLOPPDCKN -= PFJPEOAKNBN;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.MLFDDCJFJMM -= IGJIKBPIKEN;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.GNLNCPBEFCH -= HPEJOOGCCJI;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.DDDDOPHFLOI -= HEMECAOBAEP;
		Singleton<MessageSystemEx>.Instance.RemoveListener(400000u, LLHJIAMAHKO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(400003u, IHLDELEEGNP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, ANINNJHFKPP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnLobbyChangeRoleSex, LBCDPCDFMCC);
	}
}

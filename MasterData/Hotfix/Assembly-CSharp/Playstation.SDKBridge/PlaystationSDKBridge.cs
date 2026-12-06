using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using LitJson;
using UnityEngine;
using UnityEngine.Networking;

namespace Playstation.SDKBridge;

public class PlaystationSDKBridge : MonoBehaviour
{
	public enum BMFIDNPKPBC
	{
		Ok = 0,
		YesNo = 1,
		None = 2,
		OkCancel = 3,
		Wait = 5,
		WaitCancel = 6,
		YesNoFocusNo = 7,
		OkCancelFocusCancel = 8,
		CustomButtons = 9
	}

	public enum CIGDAPFDIIF
	{
		Failed = 1,
		Success
	}

	[CompilerGenerated]
	private sealed class IJBCKACGEJB : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlaystationSDKBridge _003C_003E4__this;

		private UnityWebRequest _003CwebRequest_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					_ = (nuint)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xF9*/;
				}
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
				checked
				{
					_ = (nuint)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xF9*/;
				}
			}
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				PlaystationSDKBridge playstationSDKBridge = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					if (MFOJJCADFLK.FNGCCMMKDEK(playstationSDKBridge.GFGIGGCGMCC()))
					{
						return false;
					}
					_003CwebRequest_003E5__2 = UnityWebRequest.Get(playstationSDKBridge.GFGIGGCGMCC());
					_003C_003E1__state = -3;
					_003C_003E2__current = _003CwebRequest_003E5__2.SendWebRequest();
					_003C_003E1__state = 1;
					return true;
				case 1:
					_003C_003E1__state = -3;
					if (_003CwebRequest_003E5__2.isNetworkError || _003CwebRequest_003E5__2.isHttpError)
					{
						UnityEngine.Debug.LogError("Request RestAPI Error: " + _003CwebRequest_003E5__2.error);
					}
					else
					{
						JsonData jsonData = JsonMapper.ToObject(_003CwebRequest_003E5__2.downloadHandler.text).get_Item("data");
						if (jsonData != null)
						{
							playstationSDKBridge.RestAPI_psn_code_refresh_url = jsonData.get_Item("psn_code_refresh_url").String;
							playstationSDKBridge.RestAPI_psn_me_blocked_url = jsonData.get_Item("psn_me_blocked_url").String;
							playstationSDKBridge.RestAPI_psn_me_blocks_url = jsonData.get_Item("psn_me_blocks_url").String;
							playstationSDKBridge.IHIBPNHHJLB = true;
						}
						else
						{
							UnityEngine.Debug.LogError("Request RestAPI Format Error: " + _003CwebRequest_003E5__2.downloadHandler.text);
						}
					}
					CFLOAMBEKHM();
					_003CwebRequest_003E5__2 = null;
					return false;
				}
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			if (_003CwebRequest_003E5__2 != null)
			{
				((IDisposable)_003CwebRequest_003E5__2).Dispose();
			}
		}

		[DebuggerHidden]
		public IJBCKACGEJB(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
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

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class DAFHMBOJPMG
	{
		public Action<CIGDAPFDIIF> origin;

		public CIGDAPFDIIF result;

		internal void KHNGCOIKPGN()
		{
			origin?.Invoke(result);
		}

		public DAFHMBOJPMG()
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
	private sealed class PAGAJJACHDM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlaystationSDKBridge _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					_ = /*Error near IL_0003: Stack underflow*/- /*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xF9*/;
				}
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					_ = /*Error near IL_0003: Stack underflow*/- /*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xF9*/;
				}
			}
		}

		[DebuggerHidden]
		public PAGAJJACHDM(int _003C_003E1__state)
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
			PlaystationSDKBridge playstationSDKBridge = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (playstationSDKBridge.IMIDGIFIIIN == null)
				{
					return false;
				}
				if (!playstationSDKBridge.IMIDGIFIIIN.BDCKOOBCFFG())
				{
					return false;
				}
				_003C_003E2__current = playstationSDKBridge.IMIDGIFIIIN.HGBIIEICLDA();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				return false;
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
	private sealed class ELJKGOBMBEI : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlaystationSDKBridge _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid branch target*/;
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
				/*Error near IL_0002: Invalid branch target*/;
			}
		}

		[DebuggerHidden]
		public ELJKGOBMBEI(int _003C_003E1__state)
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
			PlaystationSDKBridge playstationSDKBridge = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			case 2:
				_003C_003E1__state = -1;
				break;
			case 3:
				_003C_003E1__state = -1;
				break;
			case 4:
				_003C_003E1__state = -1;
				break;
			}
			while (playstationSDKBridge.DMAJPKPOKNI.Count > 0)
			{
				playstationSDKBridge.DMAJPKPOKNI.TryDequeue(out var result);
				switch (result.EKKHGACDHMG)
				{
				case IFKMACBKLKN.ActivityEnd:
					_003C_003E2__current = playstationSDKBridge.LHPAPCAMGGC(result.IHCHOJFOAAJ, result.BJCKOHCHADL);
					_003C_003E1__state = 1;
					return true;
				case IFKMACBKLKN.ActivityStart:
					_003C_003E2__current = playstationSDKBridge.CIHPEPBOBMN(result.IHCHOJFOAAJ);
					_003C_003E1__state = 2;
					return true;
				case IFKMACBKLKN.ActivityTerminate:
					_003C_003E2__current = playstationSDKBridge.JJOJHLEDICG();
					_003C_003E1__state = 3;
					return true;
				case IFKMACBKLKN.ActivityAvailabilityChange:
					_003C_003E2__current = playstationSDKBridge.LHJOINGDFGK(result.OLNPBKKENJJ);
					_003C_003E1__state = 4;
					return true;
				}
			}
			playstationSDKBridge.MNHIAFBKJIE = null;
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
	private sealed class GNHGAEDDEDH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlaystationSDKBridge _003C_003E4__this;

		public string id;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xC1*/;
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
				/*Error near IL_0002: Unknown opcode: 0xC1*/;
			}
		}

		[DebuggerHidden]
		public GNHGAEDDEDH(int _003C_003E1__state)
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
			PlaystationSDKBridge playstationSDKBridge = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (!playstationSDKBridge.LJJLHIAGCCK())
				{
					return false;
				}
				_003C_003E2__current = playstationSDKBridge.IMIDGIFIIIN.JDFKFEIJMHO(id);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				return false;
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
	private sealed class JAEEMOCLGFC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlaystationSDKBridge _003C_003E4__this;

		public OPOFAINEIKD endState;

		public string id;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xC5*/;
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
				/*Error near IL_0002: Unknown opcode: 0xC5*/;
			}
		}

		[DebuggerHidden]
		public JAEEMOCLGFC(int _003C_003E1__state)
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
			PlaystationSDKBridge playstationSDKBridge = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (!playstationSDKBridge.LJJLHIAGCCK())
				{
					return false;
				}
				switch (endState)
				{
				case OPOFAINEIKD.Abandoned:
					_003C_003E2__current = playstationSDKBridge.IMIDGIFIIIN.DEECHOOHOFK(id, "abandoned");
					_003C_003E1__state = 1;
					return true;
				case OPOFAINEIKD.Completed:
					_003C_003E2__current = playstationSDKBridge.IMIDGIFIIIN.DEECHOOHOFK(id, "completed");
					_003C_003E1__state = 2;
					return true;
				case OPOFAINEIKD.Failed:
					_003C_003E2__current = playstationSDKBridge.IMIDGIFIIIN.DEECHOOHOFK(id, "failed");
					_003C_003E1__state = 3;
					return true;
				}
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			case 2:
				_003C_003E1__state = -1;
				break;
			case 3:
				_003C_003E1__state = -1;
				break;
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
	private sealed class KKBBKAHOHCM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlaystationSDKBridge _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xCA*/;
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
				/*Error near IL_0002: Unknown opcode: 0xCA*/;
			}
		}

		[DebuggerHidden]
		public KKBBKAHOHCM(int _003C_003E1__state)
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
			PlaystationSDKBridge playstationSDKBridge = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (!playstationSDKBridge.LJJLHIAGCCK())
				{
					return false;
				}
				_003C_003E2__current = playstationSDKBridge.IMIDGIFIIIN.MFJEFFFGBJB();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				return false;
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
	private sealed class OCHFBLMJNDP : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlaystationSDKBridge _003C_003E4__this;

		public string[] activities;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xCD*/;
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
				/*Error near IL_0002: Unknown opcode: 0xCD*/;
			}
		}

		[DebuggerHidden]
		public OCHFBLMJNDP(int _003C_003E1__state)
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
			PlaystationSDKBridge playstationSDKBridge = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (!playstationSDKBridge.LJJLHIAGCCK())
				{
					return false;
				}
				_003C_003E2__current = playstationSDKBridge.IMIDGIFIIIN.GFECKLCKGPD(activities);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				return false;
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

	private string MPJNMLJHLLP;

	private string NICMCKBIHPH;

	private float PLJLIIMAKMC = 600f;

	private float LODHOJEBGLB;

	public string RestAPI_psn_code_refresh_url;

	public string RestAPI_psn_me_blocked_url;

	public string RestAPI_psn_me_blocks_url;

	private bool IHIBPNHHJLB;

	private bool NOOEHAADBEK;

	private bool BGPHPIIMMIP;

	private HashSet<ulong> MGJCHHDAPND = new HashSet<ulong>();

	private List<ulong> LICJAKMBFGN = new List<ulong>();

	private HashSet<ulong> EJNEMEPHOPA = new HashSet<ulong>();

	private HashSet<ulong> EDCEJNJIHGJ = new HashSet<ulong>();

	private ConcurrentQueue<COHNDGLKMON> BKHDEEIFECK = new ConcurrentQueue<COHNDGLKMON>();

	private CIGDAPFDIIF KKJFAEMOAHF = CIGDAPFDIIF.Failed;

	private ConcurrentQueue<Action> DABPHAOCMJO = new ConcurrentQueue<Action>();

	private bool IEMEHCLKAOH = true;

	private EPHLLBEACKJ IMIDGIFIIIN;

	private ConcurrentQueue<CHCOLLAIICM> DMAJPKPOKNI = new ConcurrentQueue<CHCOLLAIICM>();

	private Coroutine MNHIAFBKJIE;

	private static PlaystationSDKBridge DLFFJDGAKOM;

	private int GJCMNEOAFGE;

	private bool GMGOIDMFEID;

	public string JIKEGFMPGMP => "";

	public string GHNLJHIPANG
	{
		get
		{
			if (Time.time - LODHOJEBGLB > PLJLIIMAKMC)
			{
				UnityEngine.Debug.LogError($"AuthCode Force to Null {Time.time} {LODHOJEBGLB}");
				MPJNMLJHLLP = string.Empty;
				return MPJNMLJHLLP;
			}
			return MPJNMLJHLLP;
		}
	}

	public string EJPBACMEIHH
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xAC*/;
		}
	}

	public string BHPCJKCBDKD => NICMCKBIHPH;

	public List<ulong> LNOGCGEPFIJ => LICJAKMBFGN;

	public CIGDAPFDIIF DMMNFHPBLFB => KKJFAEMOAHF;

	public int IHACDHKHCBK => GJCMNEOAFGE;

	public bool IIIIEDEGGIB => GMGOIDMFEID;

	public static PlaystationSDKBridge IMEHFOJFKKB
	{
		get
		{
			if (DLFFJDGAKOM == null)
			{
				GameObject gameObject = new GameObject("PlaystationSDKBridge");
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				DLFFJDGAKOM = gameObject.AddComponent<PlaystationSDKBridge>();
			}
			return DLFFJDGAKOM;
		}
	}

	public void HEHOFDIKEDP(int DONIJOKCEHD, Action<EPHLLBEACKJ.MHKGDPFJICH> JJKNCOLEFOO)
	{
		IMIDGIFIIIN.HEHOFDIKEDP(DONIJOKCEHD, JJKNCOLEFOO);
	}

	public void DIMGGLNGCPF(string HPOMGDJKFMH, uint LCKLOEHMEMM)
	{
		if (IMIDGIFIIIN != null && IMIDGIFIIIN.BDCKOOBCFFG())
		{
			IMIDGIFIIIN.DIMGGLNGCPF(HPOMGDJKFMH, LCKLOEHMEMM);
		}
	}

	public void GIEPJKEJDDG()
	{
	}

	public void EPJFBEGCNHC(FANGAPKCDGL BFJLIJLCNDM)
	{
	}

	public void INPJIIPKICP(Action JJKNCOLEFOO)
	{
	}

	public void NEMFBNNLEJB(string FMBBPDFFBOA)
	{
	}

	private void JGCAIPNDIBC()
	{
		StartCoroutine(FFFKFAKGPAG());
	}

	public void FCICFKPPDCF()
	{
		while (!DABPHAOCMJO.IsEmpty)
		{
			DABPHAOCMJO.TryDequeue(out var result);
			if (result != null)
			{
				result?.Invoke();
			}
		}
	}

	public void FIJILDBFJND(List<ulong> AKDNKBAOPEK, Action EMOKKBAOCPE)
	{
		COHNDGLKMON item = EAMHIBHCDCA.PIFPLKNKNLG().NBOBHIMFKJC(NPAOCLHLMBK.PIFPLKNKNLG(CPILKODBCFC())).NBOBHIMFKJC(ADJJBFHEBDO.PIFPLKNKNLG(AKDNKBAOPEK, EMOKKBAOCPE));
		BKHDEEIFECK.Enqueue(item);
	}

	public void MFJEFFFGBJB()
	{
		DMAJPKPOKNI.Enqueue(new CHCOLLAIICM
		{
			EKKHGACDHMG = IFKMACBKLKN.ActivityTerminate
		});
	}

	public void DEECHOOHOFK(string IHCHOJFOAAJ, OPOFAINEIKD BJCKOHCHADL)
	{
		DMAJPKPOKNI.Enqueue(new CHCOLLAIICM
		{
			EKKHGACDHMG = IFKMACBKLKN.ActivityEnd,
			IHCHOJFOAAJ = IHCHOJFOAAJ,
			BJCKOHCHADL = BJCKOHCHADL
		});
	}

	public bool LILELAOEFJL(ulong FJLPDJOIEAI)
	{
		if (!KBEBLHEANKM.JMCMDBIOGOP())
		{
			return false;
		}
		return EJNEMEPHOPA.Contains(FJLPDJOIEAI);
	}

	private void NFOPPEKNGHE()
	{
		IMIDGIFIIIN = new EPHLLBEACKJ();
	}

	public void BGBKPCHGHON(Action<bool, string, string, string, int> JJKNCOLEFOO)
	{
		try
		{
			if (MFOJJCADFLK.FNGCCMMKDEK(JIKEGFMPGMP))
			{
				JJKNCOLEFOO?.Invoke(arg1: false, string.Empty, string.Empty, string.Empty, 0);
				UnityEngine.Debug.LogError("RefreshOAuth: ClientID is null");
			}
		}
		catch (Exception arg)
		{
			UnityEngine.Debug.LogError($"RefreshOAuth Error {arg}");
		}
	}

	public void PIBNBIBAALI(List<ulong> FMMAPFLDJAD)
	{
		MGJCHHDAPND.Clear();
		LICJAKMBFGN.Clear();
		foreach (ulong item in FMMAPFLDJAD)
		{
			LICJAKMBFGN.Add(item);
			MGJCHHDAPND.Add(item);
		}
	}

	public void LPENKHBLPIK(DMKMMCGGAKC EBOFIGNEOAO, string EFBNCCHMFCE, Action<bool, string> JJKNCOLEFOO)
	{
		if (!GMGOIDMFEID)
		{
			JJKNCOLEFOO?.Invoke(arg1: true, EFBNCCHMFCE);
			return;
		}
		BCNPCGLDKJF(EBOFIGNEOAO);
		JJKNCOLEFOO?.Invoke(arg1: true, EFBNCCHMFCE);
	}

	[IteratorStateMachine(typeof(IJBCKACGEJB))]
	private IEnumerator FFFKFAKGPAG()
	{
		//yield-return decompiler failed: Could not find currentField
		return new IJBCKACGEJB(0)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(OCHFBLMJNDP))]
	private IEnumerator LHJOINGDFGK(string[] OLNPBKKENJJ)
	{
		//yield-return decompiler failed: Could not find currentField
		return new OCHFBLMJNDP(0)
		{
			_003C_003E4__this = this,
			activities = OLNPBKKENJJ
		};
	}

	private void BJBBBNFNOAE(Action<CIGDAPFDIIF> FPCBBCBABEO, CIGDAPFDIIF PLDNADKNAIA)
	{
		DAFHMBOJPMG CS_0024_003C_003E8__locals4 = new DAFHMBOJPMG();
		CS_0024_003C_003E8__locals4.origin = FPCBBCBABEO;
		CS_0024_003C_003E8__locals4.result = PLDNADKNAIA;
		DABPHAOCMJO.Enqueue(() =>
		{
			CS_0024_003C_003E8__locals4.origin?.Invoke(CS_0024_003C_003E8__locals4.result);
		});
	}

	public void MBBJCBGPEMG()
	{
	}

	private string CPILKODBCFC()
	{
		return "";
	}

	public void KOMEEIJAPKB(Action EMOKKBAOCPE)
	{
		COHNDGLKMON item = EAMHIBHCDCA.PIFPLKNKNLG().NBOBHIMFKJC(NPAOCLHLMBK.PIFPLKNKNLG(CPILKODBCFC())).NBOBHIMFKJC(MOOOHEDHPHB.PIFPLKNKNLG(EMOKKBAOCPE));
		BKHDEEIFECK.Enqueue(item);
	}

	[IteratorStateMachine(typeof(ELJKGOBMBEI))]
	private IEnumerator POPPCEFMANC()
	{
		//yield-return decompiler failed: Could not find currentField
		return new ELJKGOBMBEI(0)
		{
			_003C_003E4__this = this
		};
	}

	public void INMHNKBFBCD(Action EMOKKBAOCPE)
	{
		COHNDGLKMON item = HBACIBFBHAJ.PIFPLKNKNLG(EMOKKBAOCPE);
		BKHDEEIFECK.Enqueue(item);
	}

	public void PKCNHIIPMFK(string NIMADAFKPDC)
	{
		NICMCKBIHPH = NIMADAFKPDC;
	}

	public bool LJJLHIAGCCK()
	{
		if (IMIDGIFIIIN == null)
		{
			return false;
		}
		if (!IMIDGIFIIIN.BDCKOOBCFFG())
		{
			return false;
		}
		return true;
	}

	public void EJIKPMBMJAD(string EBIKBKEKOHI, string EFKLPICPEEE, int IMBDBDFDNLH)
	{
		if (IMIDGIFIIIN != null && IMIDGIFIIIN.BDCKOOBCFFG())
		{
			IMIDGIFIIIN.EJIKPMBMJAD(EBIKBKEKOHI, EFKLPICPEEE, IMBDBDFDNLH);
		}
	}

	public void CDCMOABGELG(Action<CIGDAPFDIIF> PLMHMFLBDJA)
	{
		if (!GMGOIDMFEID)
		{
			PLMHMFLBDJA?.Invoke(CIGDAPFDIIF.Success);
			return;
		}
		try
		{
			PLMHMFLBDJA?.Invoke(CIGDAPFDIIF.Success);
		}
		catch (Exception arg)
		{
			UnityEngine.Debug.LogError($"CommunicationControl Error {arg}");
		}
	}

	private void LDBGDCPGDOG()
	{
	}

	private void HNKGLIGCPHL()
	{
	}

	public void OBBFGHGHGON(BMFIDNPKPBC NMNBBPJFOJE, string FCMKJABEDAA, Action JJKNCOLEFOO = null, string GJLMBIAACPN = "", string BJCDOJOJFDD = "")
	{
	}

	public void NPDMGKJOMDO(int PIAMDHFALPF)
	{
		GJCMNEOAFGE = PIAMDHFALPF;
		GMGOIDMFEID = true;
		NFOPPEKNGHE();
		JGCAIPNDIBC();
	}

	public void JDFKFEIJMHO(string IHCHOJFOAAJ)
	{
		DMAJPKPOKNI.Enqueue(new CHCOLLAIICM
		{
			EKKHGACDHMG = IFKMACBKLKN.ActivityStart,
			IHCHOJFOAAJ = IHCHOJFOAAJ
		});
	}

	public bool IANGCKNKCFN(ulong FJLPDJOIEAI)
	{
		if (!KBEBLHEANKM.JMCMDBIOGOP())
		{
			return false;
		}
		return MGJCHHDAPND.Contains(FJLPDJOIEAI);
	}

	private void MCBJJEJGMGC()
	{
		if (IHACDHKHCBK != 0 && IEMEHCLKAOH)
		{
			StartCoroutine(IMIDGIFIIIN.LOOMLOOODPL());
			IEMEHCLKAOH = false;
		}
		CLBNLKLCMPI();
	}

	public void DNKFPLMJIPA()
	{
		IMIDGIFIIIN.DNKFPLMJIPA();
	}

	public string BCNPCGLDKJF(DMKMMCGGAKC NGKAGGJBFEO)
	{
		return NGKAGGJBFEO switch
		{
			DMKMMCGGAKC.CN => "zh-Hans,zh-Hant", 
			DMKMMCGGAKC.ZH_TC => "zh-Hans,zh-Hant", 
			DMKMMCGGAKC.DE_DE => "de-DE", 
			DMKMMCGGAKC.JA_JP => "ja-JP", 
			DMKMMCGGAKC.EN_US => "en-US", 
			DMKMMCGGAKC.ES_ES => "es-ES", 
			DMKMMCGGAKC.FR_FR => "fr-FR", 
			DMKMMCGGAKC.KO_KR => "ko-KR", 
			DMKMMCGGAKC.PT_PT => "pt-PT", 
			DMKMMCGGAKC.TH_TH => "th-TH", 
			_ => "en-US", 
		};
	}

	[IteratorStateMachine(typeof(GNHGAEDDEDH))]
	private IEnumerator CIHPEPBOBMN(string IHCHOJFOAAJ)
	{
		//yield-return decompiler failed: Could not find currentField
		return new GNHGAEDDEDH(0)
		{
			_003C_003E4__this = this,
			id = IHCHOJFOAAJ
		};
	}

	public void Update()
	{
		try
		{
			if (KBEBLHEANKM.JMCMDBIOGOP())
			{
				MCBJJEJGMGC();
				FCICFKPPDCF();
				IHFKEHIJPBH();
				HNKGLIGCPHL();
			}
		}
		catch (Exception arg)
		{
			UnityEngine.Debug.LogError($"Update PlaystationSDKBridge Error {arg}");
		}
	}

	public void GFECKLCKGPD(string[] OLNPBKKENJJ)
	{
		DMAJPKPOKNI.Enqueue(new CHCOLLAIICM
		{
			EKKHGACDHMG = IFKMACBKLKN.ActivityAvailabilityChange,
			OLNPBKKENJJ = OLNPBKKENJJ
		});
	}

	public void LBBPHMBHMPF(string NIMADAFKPDC, bool OAONPMIMEJA)
	{
		MPJNMLJHLLP = NIMADAFKPDC;
		if (OAONPMIMEJA)
		{
			LODHOJEBGLB = Time.time;
		}
	}

	[IteratorStateMachine(typeof(JAEEMOCLGFC))]
	private IEnumerator LHPAPCAMGGC(string IHCHOJFOAAJ, OPOFAINEIKD BJCKOHCHADL)
	{
		//yield-return decompiler failed: Could not find currentField
		return new JAEEMOCLGFC(0)
		{
			_003C_003E4__this = this,
			id = IHCHOJFOAAJ,
			endState = BJCKOHCHADL
		};
	}

	public void ECHJIFGFGKJ(int JJBOOINMMLI, Action<EPHLLBEACKJ.AALHPEELKAL> JJKNCOLEFOO)
	{
		IMIDGIFIIIN.ECHJIFGFGKJ(JJBOOINMMLI, JJKNCOLEFOO);
	}

	public void HNFNLMLFOGB(Action<EPHLLBEACKJ.BNIFNDMPNPM> JJKNCOLEFOO)
	{
		IMIDGIFIIIN.HNFNLMLFOGB(JJKNCOLEFOO);
	}

	[IteratorStateMachine(typeof(KKBBKAHOHCM))]
	private IEnumerator JJOJHLEDICG()
	{
		//yield-return decompiler failed: Could not find currentField
		return new KKBBKAHOHCM(0)
		{
			_003C_003E4__this = this
		};
	}

	private string GFGIGGCGMCC()
	{
		return "";
	}

	public void CLKKPNODEHC(List<ulong> FMMAPFLDJAD, List<ulong> GHMHHCLNAGH)
	{
		foreach (ulong item in FMMAPFLDJAD)
		{
			EJNEMEPHOPA.Add(item);
		}
		foreach (ulong item2 in GHMHHCLNAGH)
		{
			EDCEJNJIHGJ.Add(item2);
		}
	}

	public void KEKCJPHLDAL(List<ulong> AKDNKBAOPEK, Action EMOKKBAOCPE)
	{
		COHNDGLKMON item = MCOKFBIEEGE.PIFPLKNKNLG(AKDNKBAOPEK, EMOKKBAOCPE);
		BKHDEEIFECK.Enqueue(item);
	}

	[IteratorStateMachine(typeof(PAGAJJACHDM))]
	public IEnumerator HGBIIEICLDA()
	{
		//yield-return decompiler failed: Could not find currentField
		return new PAGAJJACHDM(0)
		{
			_003C_003E4__this = this
		};
	}

	private void Start()
	{
		LDBGDCPGDOG();
	}

	public void BICHMCNPMGM(string EBIKBKEKOHI, string EFKLPICPEEE, uint IMBDBDFDNLH)
	{
		if (IMIDGIFIIIN != null && IMIDGIFIIIN.BDCKOOBCFFG())
		{
			IMIDGIFIIIN.BICHMCNPMGM(EBIKBKEKOHI, EFKLPICPEEE, IMBDBDFDNLH);
		}
	}

	public void LDEMAEODPNK(string EBIKBKEKOHI, HDFPBNANNCL GDFKNGDGPMK)
	{
		if (IMIDGIFIIIN != null && IMIDGIFIIIN.BDCKOOBCFFG())
		{
			IMIDGIFIIIN.LDEMAEODPNK(EBIKBKEKOHI, GDFKNGDGPMK);
		}
	}

	private void IHFKEHIJPBH()
	{
		if (!IHIBPNHHJLB || !BKHDEEIFECK.TryPeek(out var result))
		{
			return;
		}
		if (result.BMPNJPBGDOI == HONHLOHHEBI.Waiting)
		{
			result.CDDIIKKOFHM();
			return;
		}
		switch (result.DGFCIHCNDKP())
		{
		case HONHLOHHEBI.Failed:
		{
			BKHDEEIFECK.TryDequeue(out var _);
			break;
		}
		case HONHLOHHEBI.Success:
		{
			COHNDGLKMON cOHNDGLKMON = result.HDCAGPMFKHI();
			if (cOHNDGLKMON != null)
			{
				BKHDEEIFECK.TryDequeue(out var _);
				BKHDEEIFECK.Enqueue(cOHNDGLKMON);
			}
			else
			{
				BKHDEEIFECK.TryDequeue(out var _);
			}
			break;
		}
		}
	}

	private void CLBNLKLCMPI()
	{
		if (MNHIAFBKJIE == null && LJJLHIAGCCK() && DMAJPKPOKNI.Count > 0)
		{
			MNHIAFBKJIE = StartCoroutine(POPPCEFMANC());
		}
	}
}

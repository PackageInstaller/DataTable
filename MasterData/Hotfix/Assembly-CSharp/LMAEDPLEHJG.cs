using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DynamicWorld;
using Lobby.World.Furniture;
using LogEngine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public abstract class LMAEDPLEHJG<TDynamicWorldSettings, TSubSceneParams> where TDynamicWorldSettings : global::NCEKKOPOPFK<TSubSceneParams> where TSubSceneParams : DynamicWorldSubSceneParams
{
	[CompilerGenerated]
	private sealed class LOFNCBAHLDM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public global::LMAEDPLEHJG<TDynamicWorldSettings, TSubSceneParams> _003C_003E4__this;

		public TDynamicWorldSettings settingData;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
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
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public LOFNCBAHLDM(int _003C_003E1__state)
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
			global::LMAEDPLEHJG<TDynamicWorldSettings, TSubSceneParams> lMAEDPLEHJG = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				lMAEDPLEHJG.NKNEIOMHCII(settingData);
				_003C_003E2__current = lMAEDPLEHJG.LBJMCAFFDOH(settingData);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				lMAEDPLEHJG.IJHPBKNBFOC();
				lMAEDPLEHJG.INCFIHLLOAK = lMAEDPLEHJG.IKHAPCFFJFC(lMAEDPLEHJG.BDPFLEGLEPK());
				lMAEDPLEHJG.KICLCIGJLAH();
				lMAEDPLEHJG.BHKGNAJANCA();
				lMAEDPLEHJG.HBEMINHNHFF = true;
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
	private sealed class IKJFJEGKENH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public global::LMAEDPLEHJG<TDynamicWorldSettings, TSubSceneParams> _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = ((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				/*Error near IL_0003: Unknown opcode: 0xE3*/;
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
				_ = ((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				/*Error near IL_0003: Unknown opcode: 0xE3*/;
			}
		}

		[DebuggerHidden]
		public IKJFJEGKENH(int _003C_003E1__state)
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
			global::LMAEDPLEHJG<TDynamicWorldSettings, TSubSceneParams> lMAEDPLEHJG = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				lMAEDPLEHJG.JBIDECBEEII = DateTime.Now.Ticks;
				break;
			case 1:
				_003C_003E1__state = -1;
				lMAEDPLEHJG.JBIDECBEEII = DateTime.Now.Ticks;
				break;
			}
			while (lMAEDPLEHJG.APIGPEMABDD)
			{
				bool flag = true;
				HKCJGGPOCBM hKCJGGPOCBM = lMAEDPLEHJG.EBJDCHAGEEO();
				if (hKCJGGPOCBM != null)
				{
					flag = false;
					lMAEDPLEHJG.MKJOIKMIHIF(hKCJGGPOCBM);
				}
				HKCJGGPOCBM hKCJGGPOCBM2 = lMAEDPLEHJG.FMOPFBEECLL();
				if (hKCJGGPOCBM2 != null)
				{
					flag = false;
					lMAEDPLEHJG.EKNLMAHKJJJ(hKCJGGPOCBM2);
				}
				IKNOCIGCPDI iKNOCIGCPDI = lMAEDPLEHJG.BBHDNDKLNJE(lMAEDPLEHJG.JBIDECBEEII);
				if (iKNOCIGCPDI != null)
				{
					flag = false;
					lMAEDPLEHJG.NFLHANJNNDP(iKNOCIGCPDI);
					lMAEDPLEHJG.LBHMPCELNMH(iKNOCIGCPDI);
				}
				if (!flag && DateTime.Now.Ticks - lMAEDPLEHJG.OHPENDJMNBG > 10000000)
				{
					lMAEDPLEHJG.OHPENDJMNBG = DateTime.Now.Ticks;
					LoggerHelper.Info("[Dynamic World] _AsyncProcess is running.");
				}
				if (flag || lMAEDPLEHJG.GKOPICEKMKA())
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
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
	private sealed class CFLHIPGFAHP : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TDynamicWorldSettings settingData;

		public global::LMAEDPLEHJG<TDynamicWorldSettings, TSubSceneParams> _003C_003E4__this;

		private int _003Ci_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = ((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				/*Error near IL_0003: Unknown opcode: 0xE3*/;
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
				_ = ((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				/*Error near IL_0003: Unknown opcode: 0xE3*/;
			}
		}

		[DebuggerHidden]
		public CFLHIPGFAHP(int _003C_003E1__state)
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
			global::LMAEDPLEHJG<TDynamicWorldSettings, TSubSceneParams> lMAEDPLEHJG = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Ci_003E5__2 = 0;
				break;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				_003Ci_003E5__2++;
				break;
			}
			if (_003Ci_003E5__2 < settingData.INAOKBCHBJF.Length)
			{
				TSubSceneParams gHOJPMBOCMK = settingData.INAOKBCHBJF[_003Ci_003E5__2];
				_003C_003E2__current = lMAEDPLEHJG.JBAJEOJMECC(gHOJPMBOCMK);
				_003C_003E1__state = 1;
				return true;
			}
			lMAEDPLEHJG.EOIMHBAMLPL(settingData);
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
	private sealed class NDJBGCHOMFB : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public global::LMAEDPLEHJG<TDynamicWorldSettings, TSubSceneParams> _003C_003E4__this;

		public TSubSceneParams subSceneParams;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (IntPtr)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xE3*/;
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
				((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (IntPtr)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xE3*/;
			}
		}

		[DebuggerHidden]
		public NDJBGCHOMFB(int _003C_003E1__state)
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
			global::LMAEDPLEHJG<TDynamicWorldSettings, TSubSceneParams> lMAEDPLEHJG = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = lMAEDPLEHJG.JMONEJINMLP(subSceneParams);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				lMAEDPLEHJG.NCDPAPGMCGH(subSceneParams);
				lMAEDPLEHJG.CDEFKLDLHCP(subSceneParams);
				lMAEDPLEHJG.OJKCPAMCIAD();
				_003C_003E2__current = lMAEDPLEHJG.JKAICEGGKPB(subSceneParams);
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				_003C_003E2__current = lMAEDPLEHJG.FBEHIHODOAO(subSceneParams);
				_003C_003E1__state = 3;
				return true;
			case 3:
				_003C_003E1__state = -1;
				lMAEDPLEHJG.LFCIOJHCGDN(subSceneParams);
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
	private sealed class IILJCDCHPBI : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TSubSceneParams subSceneParams;

		public global::LMAEDPLEHJG<TDynamicWorldSettings, TSubSceneParams> _003C_003E4__this;

		private string _003CsubScenePath_003E5__2;

		private DynamicWorldSubSceneData _003Casset_003E5__3;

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
					_ = (byte)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xE3*/;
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
					_ = (byte)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xE3*/;
				}
			}
		}

		[DebuggerHidden]
		public IILJCDCHPBI(int _003C_003E1__state)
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
			global::LMAEDPLEHJG<TDynamicWorldSettings, TSubSceneParams> lMAEDPLEHJG = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003CsubScenePath_003E5__2 = subSceneParams.path;
				if (!lMAEDPLEHJG.LAGCKNELFOB.TryGetValue(_003CsubScenePath_003E5__2, out var _))
				{
					_003Casset_003E5__3 = lMAEDPLEHJG.EOOJPPCBNLE<DynamicWorldSubSceneData>(_003CsubScenePath_003E5__2);
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_00ea;
			}
			case 1:
			{
				_003C_003E1__state = -1;
				lMAEDPLEHJG.MBAEEKNOBDC.Add(_003Casset_003E5__3);
				DynamicWorldSubSceneData dynamicWorldSubSceneData = lMAEDPLEHJG.HNGMIPAOACC(_003Casset_003E5__3);
				lMAEDPLEHJG.LAGCKNELFOB.Add(_003CsubScenePath_003E5__2, dynamicWorldSubSceneData);
				if (dynamicWorldSubSceneData.lightingData.lightmapsPath != null && dynamicWorldSubSceneData.lightingData.lightmapsPath.Length > 0)
				{
					lMAEDPLEHJG.DDPNMAENBOB.DIMIACPONEP = dynamicWorldSubSceneData.lightingData.lightmapsMode;
				}
				_003Casset_003E5__3 = null;
				goto IL_00ea;
			}
			case 2:
				{
					_003C_003E1__state = -1;
					return false;
				}
				IL_00ea:
				_003C_003E2__current = null;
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
	private sealed class CGFDDOFLODE : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TSubSceneParams subSceneParams;

		public global::LMAEDPLEHJG<TDynamicWorldSettings, TSubSceneParams> _003C_003E4__this;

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
					/*Error near IL_0003: Unknown opcode: 0xE3*/;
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
					/*Error near IL_0003: Unknown opcode: 0xE3*/;
				}
			}
		}

		[DebuggerHidden]
		public CGFDDOFLODE(int _003C_003E1__state)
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
			global::LMAEDPLEHJG<TDynamicWorldSettings, TSubSceneParams> lMAEDPLEHJG = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				string path = subSceneParams.path;
				if (lMAEDPLEHJG.LAGCKNELFOB.TryGetValue(path, out var value))
				{
					Dictionary<int, int> dictionary = new Dictionary<int, int>();
					string[] lightmapsPath = value.lightingData.lightmapsPath;
					for (int i = 0; i < lightmapsPath.Length; i++)
					{
						string gHDLJILDMIB = lightmapsPath[i];
						if (!dictionary.ContainsKey(i))
						{
							int num2 = lMAEDPLEHJG.DDPNMAENBOB.OHOHFNFHNGP(gHDLJILDMIB);
							if (num2 >= 0)
							{
								dictionary.Add(i, num2);
							}
						}
					}
					DynamicWorldSceneObject[] sceneObjects = value.sceneObjects;
					foreach (DynamicWorldSceneObject aJCECMHHPDG in sceneObjects)
					{
						lMAEDPLEHJG.EBKCHBPHJAJ(aJCECMHHPDG, dictionary);
					}
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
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
	private sealed class OBAFNGOEODC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TSubSceneParams subSceneParams;

		public global::LMAEDPLEHJG<TDynamicWorldSettings, TSubSceneParams> _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = ((Array)/*Error near IL_0003: Stack underflow*/).LongLength;
				/*Error near IL_0003: Unknown opcode: 0xE3*/;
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
				_ = ((Array)/*Error near IL_0003: Stack underflow*/).LongLength;
				/*Error near IL_0003: Unknown opcode: 0xE3*/;
			}
		}

		[DebuggerHidden]
		public OBAFNGOEODC(int _003C_003E1__state)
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
			global::LMAEDPLEHJG<TDynamicWorldSettings, TSubSceneParams> lMAEDPLEHJG = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				string path = subSceneParams.path;
				if (lMAEDPLEHJG.LAGCKNELFOB.TryGetValue(path, out var value))
				{
					lMAEDPLEHJG.OEOEHHODOMN.PGMKHNAPILE(subSceneParams, value);
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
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

	protected global::FOKFJENHPAN<TSubSceneParams> OEOEHHODOMN;

	[CompilerGenerated]
	private Camera CGIJCPNBKGK__BackingField;

	[CompilerGenerated]
	private GameObject KGGGDAMIFPD__BackingField;

	protected long JBIDECBEEII;

	protected bool APIGPEMABDD;

	protected bool HBEMINHNHFF;

	protected long CGDPDPKBHHK = 30000000L;

	protected float PPHKFHFJGHE;

	protected long OHPENDJMNBG;

	protected Coroutine DBJCGMKAEBJ;

	protected Coroutine INCFIHLLOAK;

	protected Queue<HKCJGGPOCBM> KOPONIJKAPL = new Queue<HKCJGGPOCBM>();

	protected Queue<HKCJGGPOCBM>[] ABGJACMKEDG;

	protected LinkedList<uint> GJKIBNLLJBK = new LinkedList<uint>();

	protected Dictionary<uint, HAPIHPBIJLG> HLMGFOFOMCL = new Dictionary<uint, HAPIHPBIJLG>();

	protected global::NIIFNJBPFGG<HKCJGGPOCBM> CHJPPFCFKII = new global::NIIFNJBPFGG<HKCJGGPOCBM>(-1);

	protected global::NIIFNJBPFGG<HAPIHPBIJLG> EAKBHNNDICE = new global::NIIFNJBPFGG<HAPIHPBIJLG>(-1);

	protected HashSet<uint> ABKCJBOAGIN = new HashSet<uint>();

	protected Texture2D[] ILHLIPGFOJC;

	protected Texture2D[] IKPJKOEHJKC;

	protected bool[] CDFMOJGEODH;

	protected LightmapData[] PONGCBDMDEC;

	protected Dictionary<int, int> FMOPFHFDGPP = new Dictionary<int, int>();

	protected string KEIBNGKJPFN = string.Empty;

	protected int PBKDMGDAEAO;

	protected Dictionary<string, Transform> EMFIEHCPEEP = new Dictionary<string, Transform>();

	protected LightProbes AFNCDAGIAPO;

	protected const long JCOFJECJPKP = 60000L;

	protected const float NKCOBJJABML = 0.2f;

	protected const long OJBOELCLCDG = 30000000L;

	protected const string LJLMKKJHGLH = "/_ArtNode/_Environment";

	protected const string EAPCNKPCBEF = "/_ArtNode/_Environment_GFMB";

	protected const string KDKEIHPGADD = "/_ArtNode/_Environment_GFPC";

	protected const long NLKNKHDDPLG = 10000000L;

	protected static readonly LayerMask MEMNBOEEDNJ = LayerMask.NameToLayer("TransparentEnvironment");

	protected static readonly string GLCDLKFJHIN = "TransparentHigh";

	protected static readonly string HJLEAJNGCAM = "Transparent";

	protected List<MeshRenderer> IPKLGKBHEKA = new List<MeshRenderer>(5);

	protected List<DynamicWorldSubSceneData> MBAEEKNOBDC = new List<DynamicWorldSubSceneData>();

	protected Dictionary<string, DynamicWorldSubSceneData> LAGCKNELFOB = new Dictionary<string, DynamicWorldSubSceneData>();

	protected Dictionary<string, List<GameObject>> PNDKFEIIMCF = new Dictionary<string, List<GameObject>>();

	protected JADIJAPIAKC DDPNMAENBOB = new JADIJAPIAKC();

	public Camera IDIFDAKBCOE
	{
		[CompilerGenerated]
		get
		{
			return CGIJCPNBKGK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CGIJCPNBKGK__BackingField = value;
		}
	}

	public GameObject OAKCLNHAKFA
	{
		[CompilerGenerated]
		get
		{
			return KGGGDAMIFPD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KGGGDAMIFPD__BackingField = value;
		}
	}

	protected abstract global::FOKFJENHPAN<TSubSceneParams> HICAIJLGHEP { get; }

	protected bool BPPMBDJCKDF(int CLHNCJEBHKA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ < /*Error near IL_0002: ldarg 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Unknown opcode: 0xCC*/;
	}

	protected void BDKJCLNIFDN(HKCJGGPOCBM MFKMEHDOAHM, bool JJBNLNLGIHJ = false)
	{
		if (MFKMEHDOAHM != null)
		{
			if (JJBNLNLGIHJ)
			{
				GHHCLDDNJHG(MFKMEHDOAHM.OEOKDLCHBEC);
			}
			MFKMEHDOAHM.GGMBBFPLMHH();
			CHJPPFCFKII.HCCMAMLINFC(MFKMEHDOAHM);
		}
	}

	protected bool LPBMCFJHPOB(IKNOCIGCPDI OEOKDLCHBEC)
	{
		if (!(OEOKDLCHBEC.PDPDNNHGBML != null))
		{
			return OEOKDLCHBEC.FMFEGLDFNON == EIAOKMNMOJK.ColliderNode;
		}
		return true;
	}

	protected void LPIGDEPLAHA(HKCJGGPOCBM MFKMEHDOAHM)
	{
		if (CEBHOKCPBFK(MFKMEHDOAHM.OEOKDLCHBEC))
		{
			ABGJACMKEDG[MFKMEHDOAHM.OFEAMDIDEMG].Enqueue(MFKMEHDOAHM);
			return;
		}
		bool flag = MFKMEHDOAHM.OEOKDLCHBEC.PDPDNNHGBML == null;
		if (flag)
		{
			LoggerHelper.Error("[Dynamic World] GameObject asset is null! path:" + MFKMEHDOAHM.OEOKDLCHBEC.AJCECMHHPDG.assetPath);
		}
		BDKJCLNIFDN(MFKMEHDOAHM, flag);
	}

	public void NMNCAAENCJI(float GBCDHGCNHLD)
	{
		CGDPDPKBHHK = (long)(GBCDHGCNHLD * 10000000f);
	}

	protected virtual GameObject DLGIAKNOIHA(DynamicWorldSceneObject AJCECMHHPDG, Transform NMMILDIJDLE)
	{
		GameObject gameObject = new GameObject(AJCECMHHPDG.name);
		gameObject.transform.SetParent(NMMILDIJDLE);
		gameObject.transform.position = AJCECMHHPDG.position;
		gameObject.transform.rotation = AJCECMHHPDG.rotation;
		gameObject.transform.localScale = AJCECMHHPDG.localScale;
		gameObject.tag = AJCECMHHPDG.tag;
		gameObject.layer = AJCECMHHPDG.layer;
		return gameObject;
	}

	protected void EKNLMAHKJJJ(HKCJGGPOCBM MFKMEHDOAHM)
	{
		IKNOCIGCPDI oEOKDLCHBEC = MFKMEHDOAHM.OEOKDLCHBEC;
		EIAOKMNMOJK fMFEGLDFNON = oEOKDLCHBEC.FMFEGLDFNON;
		switch (fMFEGLDFNON)
		{
		case EIAOKMNMOJK.Normal:
		case EIAOKMNMOJK.Floor:
		case EIAOKMNMOJK.DynamicDeport:
		case EIAOKMNMOJK.FurnitureBinding:
		{
			DynamicWorldSceneObject aJCECMHHPDG2 = oEOKDLCHBEC.AJCECMHHPDG;
			Transform nMMILDIJDLE = BNJAAPHKMFI(oEOKDLCHBEC.PKCDOAMKGCI);
			GameObject gameObject = HNGMIPAOACC(oEOKDLCHBEC.PDPDNNHGBML as GameObject, nMMILDIJDLE, DEOFNMNBAKN: false);
			if (gameObject == null)
			{
				LoggerHelper.Error("[Dynamic World] GameObject asset is null! path:" + oEOKDLCHBEC.AJCECMHHPDG.assetPath);
				BDKJCLNIFDN(MFKMEHDOAHM, JJBNLNLGIHJ: true);
				break;
			}
			gameObject.name = aJCECMHHPDG2.name;
			gameObject.transform.position = aJCECMHHPDG2.position + oEOKDLCHBEC.NGGJIPMKALB;
			gameObject.transform.rotation = aJCECMHHPDG2.rotation;
			gameObject.transform.localScale = aJCECMHHPDG2.localScale;
			if (fMFEGLDFNON != EIAOKMNMOJK.DynamicDeport)
			{
				IPKLGKBHEKA?.Clear();
				gameObject.GetComponentsInChildren(IPKLGKBHEKA);
				List<MeshRenderer> iPKLGKBHEKA = IPKLGKBHEKA;
				for (int i = 0; i < iPKLGKBHEKA.Count; i++)
				{
					try
					{
						DynamicWorldSubObject dynamicWorldSubObject = aJCECMHHPDG2.subObjects[i];
						MeshRenderer meshRenderer = iPKLGKBHEKA.get_Item(i);
						if (BPPMBDJCKDF(dynamicWorldSubObject.lightmapIndex))
						{
							meshRenderer.lightmapIndex = dynamicWorldSubObject.lightmapIndex + PBKDMGDAEAO;
							meshRenderer.lightmapScaleOffset = dynamicWorldSubObject.lightmapScaleOffset;
							if (PHELEHOEKKE(dynamicWorldSubObject.lightmapIndex))
							{
								meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
							}
							else
							{
								meshRenderer.shadowCastingMode = dynamicWorldSubObject.shadowCastingMode;
							}
						}
					}
					catch (Exception)
					{
					}
				}
				DynamicWorldBoxCollider[] boxColliders = aJCECMHHPDG2.boxColliders;
				if (boxColliders != null)
				{
					for (int j = 0; j < boxColliders.Length; j++)
					{
						DynamicWorldBoxCollider dynamicWorldBoxCollider2 = aJCECMHHPDG2.boxColliders[j];
						Transform transform2 = ((!dynamicWorldBoxCollider2.path.Equals(string.Empty)) ? gameObject.transform.Find(dynamicWorldBoxCollider2.path) : gameObject.transform);
						if (transform2 != null)
						{
							BoxCollider boxCollider2 = transform2.gameObject.AddComponent<BoxCollider>();
							boxCollider2.center = dynamicWorldBoxCollider2.center;
							boxCollider2.size = dynamicWorldBoxCollider2.size;
							transform2.gameObject.layer = dynamicWorldBoxCollider2.layer;
							transform2.gameObject.tag = dynamicWorldBoxCollider2.tag;
						}
					}
				}
				if (!oEOKDLCHBEC.KINKNJLFFAH)
				{
					oEOKDLCHBEC.KINKNJLFFAH = true;
					oEOKDLCHBEC.IEELGIJIDAL = JFHJBNCJMBK(gameObject.transform.parent);
				}
			}
			NJFDBKNHGFN(oEOKDLCHBEC, gameObject, MFKMEHDOAHM);
			BDKJCLNIFDN(MFKMEHDOAHM);
			break;
		}
		case EIAOKMNMOJK.ColliderNode:
		{
			DynamicWorldSceneObject aJCECMHHPDG = oEOKDLCHBEC.AJCECMHHPDG;
			Transform transform = BNJAAPHKMFI(oEOKDLCHBEC.PKCDOAMKGCI);
			if (transform != null)
			{
				if (aJCECMHHPDG.boxColliders.Length != 0)
				{
					DynamicWorldBoxCollider dynamicWorldBoxCollider = aJCECMHHPDG.boxColliders[0];
					BoxCollider boxCollider = transform.gameObject.AddComponent<BoxCollider>();
					boxCollider.center = dynamicWorldBoxCollider.center + oEOKDLCHBEC.NGGJIPMKALB;
					boxCollider.size = dynamicWorldBoxCollider.size;
					transform.gameObject.layer = dynamicWorldBoxCollider.layer;
					transform.gameObject.tag = dynamicWorldBoxCollider.tag;
					oEOKDLCHBEC.PDPDNNHGBML = boxCollider;
				}
				oEOKDLCHBEC.IEELGIJIDAL = transform;
				NJFDBKNHGFN(oEOKDLCHBEC, null, MFKMEHDOAHM);
			}
			BDKJCLNIFDN(MFKMEHDOAHM);
			break;
		}
		default:
			LoggerHelper.Error($"[Dynamic World] Resource type {fMFEGLDFNON} invalid!");
			BDKJCLNIFDN(MFKMEHDOAHM, JJBNLNLGIHJ: true);
			break;
		}
	}

	protected bool GKOPICEKMKA()
	{
		return DateTime.Now.Ticks - JBIDECBEEII > NFKCDNFBHPN();
	}

	protected HKCJGGPOCBM FMOPFBEECLL()
	{
		for (int num = ABGJACMKEDG.Length - 1; num >= 0; num--)
		{
			Queue<HKCJGGPOCBM> queue = ABGJACMKEDG[num];
			while (queue.Count > 0)
			{
				HKCJGGPOCBM hKCJGGPOCBM = queue.Dequeue();
				if (CEBHOKCPBFK(hKCJGGPOCBM.OEOKDLCHBEC))
				{
					return hKCJGGPOCBM;
				}
				bool flag = hKCJGGPOCBM.OEOKDLCHBEC.PDPDNNHGBML == null;
				if (flag)
				{
					LoggerHelper.Error("[Dynamic World] GameObject asset is null! path:" + hKCJGGPOCBM.OEOKDLCHBEC.AJCECMHHPDG.assetPath);
				}
				BDKJCLNIFDN(hKCJGGPOCBM, flag);
			}
		}
		return null;
	}

	[IteratorStateMachine(typeof(global::LMAEDPLEHJG<, >.NDJBGCHOMFB))]
	protected IEnumerator JBAJEOJMECC(TSubSceneParams GHOJPMBOCMK)
	{
		//yield-return decompiler failed: Could not find currentField
		return new NDJBGCHOMFB(0)
		{
			_003C_003E4__this = this,
			subSceneParams = GHOJPMBOCMK
		};
	}

	protected void NCDPAPGMCGH(TSubSceneParams GHOJPMBOCMK)
	{
		string path = GHOJPMBOCMK.path;
		if (!LAGCKNELFOB.TryGetValue(path, out var value))
		{
			return;
		}
		uint[] artNodeIds = value.artNodeIds;
		if (artNodeIds == null || artNodeIds.Length == 0)
		{
			return;
		}
		uint[] artNodeIds2 = value.artNodeIds;
		foreach (uint num in artNodeIds2)
		{
			DynamicWorldSceneObject dynamicWorldSceneObject = value.sceneObjects[num];
			string hierarchyPath = dynamicWorldSceneObject.hierarchyPath;
			Transform transform = BNJAAPHKMFI(hierarchyPath, OAPGLONEPEF: true);
			if (transform != null && !transform.Find(dynamicWorldSceneObject.name))
			{
				GameObject item = DLGIAKNOIHA(dynamicWorldSceneObject, transform);
				if (!PNDKFEIIMCF.ContainsKey(path))
				{
					PNDKFEIIMCF.Add(path, new List<GameObject>());
				}
				PNDKFEIIMCF.get_Item(path).Add(item);
			}
		}
	}

	[IteratorStateMachine(typeof(global::LMAEDPLEHJG<, >.OBAFNGOEODC))]
	protected IEnumerator FBEHIHODOAO(TSubSceneParams GHOJPMBOCMK)
	{
		//yield-return decompiler failed: Could not find currentField
		return new OBAFNGOEODC(0)
		{
			_003C_003E4__this = this,
			subSceneParams = GHOJPMBOCMK
		};
	}

	protected void DEAGFOOGAHP(IKNOCIGCPDI OEOKDLCHBEC)
	{
		if (OEOKDLCHBEC == null)
		{
			return;
		}
		if (OEOKDLCHBEC.FMFEGLDFNON == EIAOKMNMOJK.ColliderNode)
		{
			DynamicWorldSceneObject aJCECMHHPDG = OEOKDLCHBEC.AJCECMHHPDG;
			if (aJCECMHHPDG != null && OEOKDLCHBEC.IEELGIJIDAL != null && HBFMGDOMLEN(aJCECMHHPDG))
			{
				Singleton<IMMEAJFCEDG>.Instance.JDBOBCBBAIE(OEOKDLCHBEC.IEELGIJIDAL.gameObject);
			}
			KHOGOMNDGLM(OEOKDLCHBEC.PDPDNNHGBML);
		}
		else
		{
			if (OEOKDLCHBEC.PKLHLHFFCLD == NOOPBJAPMDP.Instantiated && (OEOKDLCHBEC.FMFEGLDFNON == EIAOKMNMOJK.Normal || OEOKDLCHBEC.FMFEGLDFNON == EIAOKMNMOJK.Floor || OEOKDLCHBEC.FMFEGLDFNON == EIAOKMNMOJK.FurnitureBinding))
			{
				DynamicWorldSubObject[] subObjects = OEOKDLCHBEC.AJCECMHHPDG.subObjects;
				foreach (DynamicWorldSubObject dynamicWorldSubObject in subObjects)
				{
					FIPGNLKIBMH(dynamicWorldSubObject.lightmapIndex);
				}
			}
			DEAGFOOGAHP(OEOKDLCHBEC.PDPDNNHGBML);
		}
		OEOKDLCHBEC.PDPDNNHGBML = null;
		OEOKDLCHBEC.IEELGIJIDAL = null;
	}

	protected virtual void EBKCHBPHJAJ(DynamicWorldSceneObject AJCECMHHPDG, Dictionary<int, int> BLIDOPKGHDK)
	{
		if (BPPMBDJCKDF(AJCECMHHPDG.lightmapIndex) && BLIDOPKGHDK.TryGetValue(AJCECMHHPDG.lightmapIndex, out var value))
		{
			AJCECMHHPDG.lightmapIndex = value;
		}
		DynamicWorldSubObject[] subObjects = AJCECMHHPDG.subObjects;
		foreach (DynamicWorldSubObject dynamicWorldSubObject in subObjects)
		{
			if (BPPMBDJCKDF(dynamicWorldSubObject.lightmapIndex) && BLIDOPKGHDK.TryGetValue(dynamicWorldSubObject.lightmapIndex, out var value2))
			{
				dynamicWorldSubObject.lightmapIndex = value2;
			}
		}
	}

	[IteratorStateMachine(typeof(global::LMAEDPLEHJG<, >.LOFNCBAHLDM))]
	protected IEnumerator ADIJEJKCPMO(TDynamicWorldSettings EABKAOABJKM)
	{
		//yield-return decompiler failed: Could not find currentField
		return new LOFNCBAHLDM(0)
		{
			_003C_003E4__this = this,
			settingData = EABKAOABJKM
		};
	}

	protected void OGELGHBDDGK(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		HKCJGGPOCBM hKCJGGPOCBM = LCHDHKPOFMB as HKCJGGPOCBM;
		if (BPNAMLNEDMJ != null)
		{
			if (APIGPEMABDD)
			{
				IKNOCIGCPDI oEOKDLCHBEC = hKCJGGPOCBM.OEOKDLCHBEC;
				oEOKDLCHBEC.PKLHLHFFCLD = NOOPBJAPMDP.Loaded;
				oEOKDLCHBEC.PDPDNNHGBML = BPNAMLNEDMJ;
				LPIGDEPLAHA(hKCJGGPOCBM);
			}
			else
			{
				hKCJGGPOCBM.OEOKDLCHBEC.PKLHLHFFCLD = NOOPBJAPMDP.None;
				DEAGFOOGAHP(BPNAMLNEDMJ);
			}
		}
		else
		{
			LoggerHelper.Error("[Dynamic World] Load scene object asset failed! Path: " + LJOKKHADJFE);
			BIMEGHFAGCM(hKCJGGPOCBM);
			hKCJGGPOCBM.OEOKDLCHBEC.PKLHLHFFCLD = NOOPBJAPMDP.Failed;
			BDKJCLNIFDN(hKCJGGPOCBM);
		}
	}

	protected virtual void NFLHANJNNDP(IKNOCIGCPDI OEOKDLCHBEC)
	{
	}

	protected void LBFNCAODMPL(HKCJGGPOCBM MFKMEHDOAHM)
	{
		KOPONIJKAPL.Enqueue(MFKMEHDOAHM);
	}

	protected virtual void BHKGNAJANCA()
	{
	}

	public abstract void Update(float PHLIBECGKMO);

	protected virtual void DEAGFOOGAHP(UnityEngine.Object BPNAMLNEDMJ)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xEF*/;
	}

	[CompilerGenerated]
	private void PPJINHAHAHM(string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object KBPOAHCNKOE)
	{
		if (BPHHALPPCME != null)
		{
			if (APIGPEMABDD)
			{
				AFNCDAGIAPO = BPHHALPPCME as LightProbes;
				LightmapSettings.lightProbes = AFNCDAGIAPO;
				LightProbes.TetrahedralizeAsync();
			}
			else
			{
				DEAGFOOGAHP(AFNCDAGIAPO);
			}
		}
	}

	protected void DHJFKGNGOPP(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		if (!(BPNAMLNEDMJ != null))
		{
			return;
		}
		Texture2D texture2D = (Texture2D)BPNAMLNEDMJ;
		int num = (int)LCHDHKPOFMB;
		if (APIGPEMABDD && FMOPFHFDGPP.get_Item(num) > 0)
		{
			LightmapData lightmapData = PONGCBDMDEC[num + PBKDMGDAEAO];
			if (LightmapSettings.lightmapsMode == LightmapsMode.NonDirectional)
			{
				lightmapData.lightmapColor = texture2D;
			}
			else
			{
				lightmapData.lightmapDir = texture2D;
			}
			LightmapData lightmapData2 = PONGCBDMDEC[0];
			if (lightmapData2.lightmapColor == null && lightmapData2.lightmapDir == null)
			{
				lightmapData2.lightmapColor = lightmapData.lightmapColor;
				lightmapData2.lightmapDir = lightmapData.lightmapDir;
			}
			LightmapSettings.lightmaps = PONGCBDMDEC;
			ILHLIPGFOJC[num] = texture2D;
		}
		else
		{
			DEAGFOOGAHP(BPNAMLNEDMJ);
			if (CDFMOJGEODH != null)
			{
				CDFMOJGEODH[num] = false;
			}
		}
	}

	protected virtual void GAJCAICABIB<T>(string LJOKKHADJFE, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null) where T : UnityEngine.Object
	{
		if (!string.IsNullOrEmpty(LJOKKHADJFE))
		{
			Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<T>(LJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
		}
	}

	protected bool OCNFLODLIEG(IKNOCIGCPDI OEOKDLCHBEC)
	{
		return OEOKDLCHBEC.PKLHLHFFCLD == NOOPBJAPMDP.WaitForLoading;
	}

	protected void NJFDBKNHGFN(IKNOCIGCPDI OEOKDLCHBEC, GameObject BJNGHCLFJAL, HKCJGGPOCBM MFKMEHDOAHM)
	{
		OEOKDLCHBEC.BJNGHCLFJAL = BJNGHCLFJAL;
		OEOKDLCHBEC.PKLHLHFFCLD = NOOPBJAPMDP.Instantiated;
		DMDIHDFOCLC(OEOKDLCHBEC);
	}

	protected virtual bool LMHEGDMDFIO(string HMJBFGGCMLI)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ < (int)(uint)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Invalid branch target*/;
	}

	protected virtual void NKNEIOMHCII(TDynamicWorldSettings EABKAOABJKM)
	{
		PPHKFHFJGHE = float.MaxValue;
		APIGPEMABDD = true;
		IDIFDAKBCOE = EABKAOABJKM.NKAPEHMHMDB;
		OAKCLNHAKFA = EABKAOABJKM.GCMJDPMOHGA;
	}

	protected virtual string LLGAKHHCONO()
	{
		return string.Empty;
	}

	protected virtual long NFKCDNFBHPN()
	{
		return 60000L;
	}

	protected void LBHMPCELNMH(IKNOCIGCPDI OEOKDLCHBEC)
	{
		if (OEOKDLCHBEC == null)
		{
			return;
		}
		NOOPBJAPMDP pKLHLHFFCLD = OEOKDLCHBEC.PKLHLHFFCLD;
		if (pKLHLHFFCLD != NOOPBJAPMDP.Loaded && pKLHLHFFCLD != NOOPBJAPMDP.Instantiated)
		{
			return;
		}
		GameObject bJNGHCLFJAL = OEOKDLCHBEC.BJNGHCLFJAL;
		if (bJNGHCLFJAL != null)
		{
			if (OEOKDLCHBEC.IEELGIJIDAL != null)
			{
				Singleton<IMMEAJFCEDG>.Instance.JDBOBCBBAIE(OEOKDLCHBEC.IEELGIJIDAL.gameObject);
			}
			KHOGOMNDGLM(bJNGHCLFJAL);
			OEOKDLCHBEC.BJNGHCLFJAL = null;
		}
		DEAGFOOGAHP(OEOKDLCHBEC);
		OEOKDLCHBEC.PKLHLHFFCLD = NOOPBJAPMDP.None;
		OEOKDLCHBEC.EPLCIGLPGNK = false;
		DGGAFGMMMEG(OEOKDLCHBEC, pKLHLHFFCLD);
	}

	protected void EIDMLGPOCPH(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		if (BPNAMLNEDMJ != null)
		{
			Texture2D texture2D = (Texture2D)BPNAMLNEDMJ;
			int num = (int)LCHDHKPOFMB;
			if (APIGPEMABDD && FMOPFHFDGPP.get_Item(num) > 0)
			{
				PONGCBDMDEC[num + PBKDMGDAEAO].shadowMask = texture2D;
				LightmapSettings.lightmaps = PONGCBDMDEC;
				IKPJKOEHJKC[num] = texture2D;
			}
			else
			{
				DEAGFOOGAHP(BPNAMLNEDMJ);
			}
		}
	}

	[IteratorStateMachine(typeof(global::LMAEDPLEHJG<, >.CGFDDOFLODE))]
	protected IEnumerator JKAICEGGKPB(TSubSceneParams GHOJPMBOCMK)
	{
		//yield-return decompiler failed: Could not find currentField
		return new CGFDDOFLODE(0)
		{
			_003C_003E4__this = this,
			subSceneParams = GHOJPMBOCMK
		};
	}

	protected virtual void EOIMHBAMLPL(TDynamicWorldSettings EABKAOABJKM)
	{
	}

	[IteratorStateMachine(typeof(global::LMAEDPLEHJG<, >.CFLHIPGFAHP))]
	protected IEnumerator LBJMCAFFDOH(TDynamicWorldSettings EABKAOABJKM)
	{
		//yield-return decompiler failed: Could not find currentField
		return new CFLHIPGFAHP(0)
		{
			_003C_003E4__this = this,
			settingData = EABKAOABJKM
		};
	}

	protected bool DBNHGJIGFKF(int NFLDKNHFPHP)
	{
		if (NFLDKNHFPHP < FMOPFHFDGPP.Count && FMOPFHFDGPP.get_Item(NFLDKNHFPHP) > 0)
		{
			FMOPFHFDGPP.get_Item(NFLDKNHFPHP)--;
			return true;
		}
		return false;
	}

	protected void MKJOIKMIHIF(HKCJGGPOCBM MFKMEHDOAHM)
	{
		IKNOCIGCPDI oEOKDLCHBEC = MFKMEHDOAHM.OEOKDLCHBEC;
		oEOKDLCHBEC.PKLHLHFFCLD = NOOPBJAPMDP.Loading;
		DynamicWorldSceneObject aJCECMHHPDG = oEOKDLCHBEC.AJCECMHHPDG;
		GAJCAICABIB<GameObject>(aJCECMHHPDG.assetPath, OGELGHBDDGK, MFKMEHDOAHM);
	}

	public void JMBKNGKJEBM(TDynamicWorldSettings EABKAOABJKM)
	{
		if (!HBEMINHNHFF)
		{
			OEOEHHODOMN = HICAIJLGHEP;
			if (OEOEHHODOMN == null)
			{
				throw new NotImplementedException();
			}
			LoggerHelper.Info("[Dynamic World] Loading.");
			DBJCGMKAEBJ = IKHAPCFFJFC(ADIJEJKCPMO(EABKAOABJKM));
		}
	}

	protected virtual T HNGMIPAOACC<T>(T PLCBPNIOECB) where T : UnityEngine.Object
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x77*/;
	}

	protected virtual void LFCIOJHCGDN(TSubSceneParams GHOJPMBOCMK)
	{
	}

	protected void GHHCLDDNJHG(IKNOCIGCPDI OEOKDLCHBEC, bool GIKMCMAKBPP = false)
	{
		OEOKDLCHBEC.EPLCIGLPGNK = true;
		uint iHCHOJFOAAJ = OEOKDLCHBEC.IHCHOJFOAAJ;
		if (GIKMCMAKBPP)
		{
			if (HLMGFOFOMCL.TryGetValue(iHCHOJFOAAJ, out var value))
			{
				GJKIBNLLJBK.Remove(value.ILFFKAOMCNN);
				HLMGFOFOMCL.Remove(iHCHOJFOAAJ);
				EAKBHNNDICE.HCCMAMLINFC(value);
			}
			ABKCJBOAGIN.Add(iHCHOJFOAAJ);
			return;
		}
		long ticks = DateTime.Now.Ticks;
		ABKCJBOAGIN.Remove(iHCHOJFOAAJ);
		if (HLMGFOFOMCL.TryGetValue(iHCHOJFOAAJ, out var value2))
		{
			value2.KHHCKKJBDGL = ticks;
			GJKIBNLLJBK.Remove(value2.ILFFKAOMCNN);
			GJKIBNLLJBK.AddLast(value2.ILFFKAOMCNN);
			return;
		}
		value2 = EAKBHNNDICE.JCOAMEFCCJG();
		if (value2.ILFFKAOMCNN == null)
		{
			value2.ILFFKAOMCNN = new LinkedListNode<uint>(iHCHOJFOAAJ);
		}
		value2.ILFFKAOMCNN.Value = iHCHOJFOAAJ;
		value2.KHHCKKJBDGL = ticks;
		value2.JAMKKMFGNAI = iHCHOJFOAAJ;
		GJKIBNLLJBK.AddLast(value2.ILFFKAOMCNN);
		HLMGFOFOMCL.Add(iHCHOJFOAAJ, value2);
	}

	protected bool PHELEHOEKKE(int NFLDKNHFPHP)
	{
		JADIJAPIAKC dDPNMAENBOB = DDPNMAENBOB;
		if (ILHLIPGFOJC == null)
		{
			LightmapData[] lightmaps = LightmapSettings.lightmaps;
			LightmapSettings.lightmapsMode = dDPNMAENBOB.DIMIACPONEP;
			ILHLIPGFOJC = new Texture2D[dDPNMAENBOB.ELCAAHLFOIA.Count];
			IKPJKOEHJKC = new Texture2D[dDPNMAENBOB.DKIGPOGNBIG.Count];
			CDFMOJGEODH = new bool[dDPNMAENBOB.ELCAAHLFOIA.Count];
			PONGCBDMDEC = new LightmapData[dDPNMAENBOB.ELCAAHLFOIA.Count + PBKDMGDAEAO];
			for (int i = 0; i < PBKDMGDAEAO; i++)
			{
				PONGCBDMDEC[i] = lightmaps[i];
			}
			for (int j = PBKDMGDAEAO; j < PONGCBDMDEC.Length; j++)
			{
				PONGCBDMDEC[j] = new LightmapData();
				FMOPFHFDGPP.Add(j - PBKDMGDAEAO, 0);
			}
		}
		if (ILHLIPGFOJC.Length < dDPNMAENBOB.ELCAAHLFOIA.Count)
		{
			Texture2D[] array = new Texture2D[dDPNMAENBOB.ELCAAHLFOIA.Count];
			Texture2D[] array2 = new Texture2D[dDPNMAENBOB.DKIGPOGNBIG.Count];
			bool[] array3 = new bool[dDPNMAENBOB.ELCAAHLFOIA.Count];
			LightmapData[] array4 = new LightmapData[dDPNMAENBOB.ELCAAHLFOIA.Count + PBKDMGDAEAO];
			for (int k = 0; k < ILHLIPGFOJC.Length; k++)
			{
				array[k] = ILHLIPGFOJC[k];
			}
			for (int l = 0; l < IKPJKOEHJKC.Length; l++)
			{
				array2[l] = IKPJKOEHJKC[l];
			}
			for (int m = 0; m < CDFMOJGEODH.Length; m++)
			{
				array3[m] = CDFMOJGEODH[m];
			}
			for (int n = 0; n < PONGCBDMDEC.Length; n++)
			{
				array4[n] = PONGCBDMDEC[n];
			}
			for (int num = PONGCBDMDEC.Length; num < array4.Length; num++)
			{
				array4[num] = new LightmapData();
				FMOPFHFDGPP.Add(num - PBKDMGDAEAO, 0);
			}
			ILHLIPGFOJC = array;
			IKPJKOEHJKC = array2;
			CDFMOJGEODH = array3;
			PONGCBDMDEC = array4;
		}
		bool flag = IECKAILGAKP(NFLDKNHFPHP);
		if (flag && ILHLIPGFOJC[NFLDKNHFPHP] == null && !CDFMOJGEODH[NFLDKNHFPHP])
		{
			GAJCAICABIB<Texture2D>(dDPNMAENBOB.ELCAAHLFOIA.get_Item(NFLDKNHFPHP), DHJFKGNGOPP, NFLDKNHFPHP);
			GAJCAICABIB<Texture2D>(dDPNMAENBOB.DKIGPOGNBIG.get_Item(NFLDKNHFPHP), EIDMLGPOCPH, NFLDKNHFPHP);
			CDFMOJGEODH[NFLDKNHFPHP] = true;
		}
		return flag;
	}

	protected bool CEBHOKCPBFK(IKNOCIGCPDI OEOKDLCHBEC)
	{
		if (!OEOKDLCHBEC.EPLCIGLPGNK && OEOKDLCHBEC.PKLHLHFFCLD == NOOPBJAPMDP.Loaded)
		{
			return LPBMCFJHPOB(OEOKDLCHBEC);
		}
		return false;
	}

	protected IKNOCIGCPDI BBHDNDKLNJE(long KHKEMDLALPD)
	{
		using (HashSet<uint>.Enumerator enumerator = ABKCJBOAGIN.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				uint current = enumerator.Current;
				OEOEHHODOMN.EDDLDJKCKNA(current, out var OEOKDLCHBEC);
				DFOEBHCHGIL(current);
				return OEOKDLCHBEC;
			}
		}
		long num = BCPJIAGNIPB();
		LinkedListNode<uint> linkedListNode = GJKIBNLLJBK.First;
		while (linkedListNode != null)
		{
			uint value = linkedListNode.Value;
			if (HLMGFOFOMCL.TryGetValue(value, out var value2))
			{
				if (KHKEMDLALPD - value2.KHHCKKJBDGL > num)
				{
					OEOEHHODOMN.EDDLDJKCKNA(value, out var OEOKDLCHBEC2);
					DFOEBHCHGIL(value);
					return OEOKDLCHBEC2;
				}
				return null;
			}
			linkedListNode = linkedListNode.Next;
			DFOEBHCHGIL(value);
		}
		return null;
	}

	protected virtual void DMDIHDFOCLC(IKNOCIGCPDI OEOKDLCHBEC)
	{
	}

	[IteratorStateMachine(typeof(global::LMAEDPLEHJG<, >.IILJCDCHPBI))]
	protected IEnumerator JMONEJINMLP(TSubSceneParams GHOJPMBOCMK)
	{
		//yield-return decompiler failed: Could not find currentField
		return new IILJCDCHPBI(0)
		{
			_003C_003E4__this = this,
			subSceneParams = GHOJPMBOCMK
		};
	}

	protected virtual long BCPJIAGNIPB()
	{
		return CGDPDPKBHHK;
	}

	protected void DFOEBHCHGIL(uint JAMKKMFGNAI)
	{
		HAPIHPBIJLG value;
		if (ABKCJBOAGIN.Contains(JAMKKMFGNAI))
		{
			ABKCJBOAGIN.Remove(JAMKKMFGNAI);
		}
		else if (HLMGFOFOMCL.TryGetValue(JAMKKMFGNAI, out value))
		{
			GJKIBNLLJBK.Remove(value.ILFFKAOMCNN);
			HLMGFOFOMCL.Remove(JAMKKMFGNAI);
			EAKBHNNDICE.HCCMAMLINFC(value);
		}
	}

	protected virtual Coroutine IKHAPCFFJFC(IEnumerator EEPBANFOHEC)
	{
		//IL_0001: Invalid comparison between Unknown and I4
		//IL_000e: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0003: Stack underflow*/ > 8)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000d: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ < 7)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ <= /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ != /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0014: Unknown opcode: 0xE9*/;
	}

	protected HKCJGGPOCBM EBJDCHAGEEO()
	{
		while (KOPONIJKAPL.Count > 0)
		{
			HKCJGGPOCBM hKCJGGPOCBM = KOPONIJKAPL.Dequeue();
			if (OCNFLODLIEG(hKCJGGPOCBM.OEOKDLCHBEC))
			{
				return hKCJGGPOCBM;
			}
			BDKJCLNIFDN(hKCJGGPOCBM);
		}
		return null;
	}

	protected bool IECKAILGAKP(int NFLDKNHFPHP)
	{
		if (NFLDKNHFPHP < FMOPFHFDGPP.Count)
		{
			FMOPFHFDGPP.get_Item(NFLDKNHFPHP)++;
			return true;
		}
		return false;
	}

	protected Transform JFHJBNCJMBK(Transform IIHMKDNGOAA)
	{
		if (IIHMKDNGOAA != null)
		{
			if (IIHMKDNGOAA.gameObject.layer == (int)MEMNBOEEDNJ && (IIHMKDNGOAA.CompareTag(GLCDLKFJHIN) || IIHMKDNGOAA.CompareTag(HJLEAJNGCAM)))
			{
				return IIHMKDNGOAA;
			}
			return JFHJBNCJMBK(IIHMKDNGOAA.parent);
		}
		return null;
	}

	protected bool KDHCHCNCHNK()
	{
		return KEIBNGKJPFN == SceneManager.GetActiveScene().name;
	}

	protected virtual void BIMEGHFAGCM(HKCJGGPOCBM MFKMEHDOAHM)
	{
	}

	protected bool FIPGNLKIBMH(int NFLDKNHFPHP, bool EFAMAGKGPHI = false)
	{
		if (!BPPMBDJCKDF(NFLDKNHFPHP))
		{
			return false;
		}
		if (ILHLIPGFOJC == null || NFLDKNHFPHP >= ILHLIPGFOJC.Length)
		{
			LoggerHelper.Error("[Dynamic World] Lighting data is null!");
			return false;
		}
		if (!EFAMAGKGPHI)
		{
			DBNHGJIGFKF(NFLDKNHFPHP);
		}
		if ((FMOPFHFDGPP.get_Item(NFLDKNHFPHP) <= 0 && ILHLIPGFOJC[NFLDKNHFPHP] != null) | EFAMAGKGPHI)
		{
			LightmapData lightmapData = PONGCBDMDEC[NFLDKNHFPHP + PBKDMGDAEAO];
			if (KDHCHCNCHNK())
			{
				LightmapData lightmapData2 = PONGCBDMDEC[0];
				if (lightmapData2.lightmapColor == null || (lightmapData2.lightmapColor != null && lightmapData2.lightmapColor == lightmapData.lightmapColor))
				{
					for (int i = 1; i < PONGCBDMDEC.Length; i++)
					{
						if (i != NFLDKNHFPHP)
						{
							LightmapData lightmapData3 = PONGCBDMDEC[i];
							if (lightmapData3.lightmapColor != null || lightmapData3.lightmapDir != null)
							{
								PONGCBDMDEC[0].lightmapColor = lightmapData3.lightmapColor;
								PONGCBDMDEC[0].lightmapDir = lightmapData3.lightmapDir;
								PONGCBDMDEC[0].shadowMask = lightmapData3.shadowMask;
							}
						}
					}
				}
				lightmapData.lightmapColor = null;
				lightmapData.lightmapDir = null;
				lightmapData.shadowMask = null;
				LightmapSettings.lightmaps = PONGCBDMDEC;
				DEAGFOOGAHP(ILHLIPGFOJC[NFLDKNHFPHP]);
				DEAGFOOGAHP(IKPJKOEHJKC[NFLDKNHFPHP]);
				ILHLIPGFOJC[NFLDKNHFPHP] = null;
				IKPJKOEHJKC[NFLDKNHFPHP] = null;
				CDFMOJGEODH[NFLDKNHFPHP] = false;
			}
			else
			{
				LightmapData[] lightmaps = LightmapSettings.lightmaps;
				if (lightmaps.Length >= NFLDKNHFPHP + PBKDMGDAEAO && lightmaps[NFLDKNHFPHP + PBKDMGDAEAO] != null)
				{
					LightmapData lightmapData4 = lightmaps[NFLDKNHFPHP + PBKDMGDAEAO];
					if (lightmapData4.lightmapColor == lightmapData.lightmapColor && lightmapData4.lightmapDir == lightmapData.lightmapDir && lightmapData4.shadowMask == lightmapData.shadowMask)
					{
						lightmapData4.lightmapColor = null;
						lightmapData4.lightmapDir = null;
						lightmapData4.shadowMask = null;
						LightmapSettings.lightmaps = lightmaps;
					}
				}
				lightmapData.lightmapColor = null;
				lightmapData.lightmapDir = null;
				lightmapData.shadowMask = null;
				DEAGFOOGAHP(ILHLIPGFOJC[NFLDKNHFPHP]);
				DEAGFOOGAHP(IKPJKOEHJKC[NFLDKNHFPHP]);
				ILHLIPGFOJC[NFLDKNHFPHP] = null;
				IKPJKOEHJKC[NFLDKNHFPHP] = null;
				CDFMOJGEODH[NFLDKNHFPHP] = false;
			}
		}
		return true;
	}

	protected virtual T EOOJPPCBNLE<T>(string LJOKKHADJFE) where T : UnityEngine.Object
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000c: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000c: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public virtual void KICLCIGJLAH()
	{
		if (AFNCDAGIAPO == null)
		{
			string text = LLGAKHHCONO();
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			GAJCAICABIB<LightProbes>(text, (string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object KBPOAHCNKOE) =>
			{
				if (BPHHALPPCME != null)
				{
					if (APIGPEMABDD)
					{
						AFNCDAGIAPO = BPHHALPPCME as LightProbes;
						LightmapSettings.lightProbes = AFNCDAGIAPO;
						LightProbes.TetrahedralizeAsync();
					}
					else
					{
						DEAGFOOGAHP(AFNCDAGIAPO);
					}
				}
			});
		}
		else
		{
			LightmapSettings.lightProbes = AFNCDAGIAPO;
			LightProbes.TetrahedralizeAsync();
		}
	}

	protected virtual GameObject HNGMIPAOACC(GameObject PLCBPNIOECB)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldloc 101 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ < /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000d: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public virtual void GCOIBHGFMOC()
	{
		if (!HBEMINHNHFF)
		{
			return;
		}
		APIGPEMABDD = false;
		HBEMINHNHFF = false;
		OMLLIAFNJAH(DBJCGMKAEBJ);
		DBJCGMKAEBJ = null;
		OMLLIAFNJAH(INCFIHLLOAK);
		INCFIHLLOAK = null;
		foreach (IKNOCIGCPDI item in OEOEHHODOMN)
		{
			LBHMPCELNMH(item);
		}
		Queue<HKCJGGPOCBM>[] aBGJACMKEDG = ABGJACMKEDG;
		for (int i = 0; i < aBGJACMKEDG.Length; i++)
		{
			foreach (HKCJGGPOCBM item2 in aBGJACMKEDG[i])
			{
				BDKJCLNIFDN(item2);
			}
		}
		ABGJACMKEDG = null;
		GJKIBNLLJBK.Clear();
		HLMGFOFOMCL.Clear();
		ABKCJBOAGIN.Clear();
		EMFIEHCPEEP.Clear();
		if (ILHLIPGFOJC != null)
		{
			for (int j = 0; j < ILHLIPGFOJC.Length; j++)
			{
				FIPGNLKIBMH(j, EFAMAGKGPHI: true);
			}
		}
		ILHLIPGFOJC = null;
		IKPJKOEHJKC = null;
		PONGCBDMDEC = null;
		CDFMOJGEODH = null;
		FMOPFHFDGPP.Clear();
		PBKDMGDAEAO = 0;
		DDPNMAENBOB.NIJCKENBIHJ();
		foreach (DynamicWorldSubSceneData value in LAGCKNELFOB.Values)
		{
			KHOGOMNDGLM(value);
		}
		foreach (DynamicWorldSubSceneData item3 in MBAEEKNOBDC)
		{
			DEAGFOOGAHP(item3);
		}
		LAGCKNELFOB.Clear();
		MBAEEKNOBDC.Clear();
		PNDKFEIIMCF.Clear();
		OEOEHHODOMN = null;
		if (AFNCDAGIAPO != null)
		{
			DEAGFOOGAHP(AFNCDAGIAPO);
		}
		KEIBNGKJPFN = string.Empty;
	}

	protected virtual GameObject HNGMIPAOACC(GameObject PLCBPNIOECB, Transform NMMILDIJDLE, bool DEOFNMNBAKN)
	{
		if (PLCBPNIOECB == null)
		{
			return null;
		}
		return UnityEngine.Object.Instantiate(PLCBPNIOECB, NMMILDIJDLE, DEOFNMNBAKN);
	}

	protected virtual void OMLLIAFNJAH(Coroutine EEPBANFOHEC)
	{
		if (EEPBANFOHEC != null)
		{
			if (GameRoot.Instance != null)
			{
				GameRoot.Instance.OFDOEHKHDFF(EEPBANFOHEC);
			}
			else
			{
				LoggerHelper.Error("[Dynamic World] GameRoot is null!");
			}
		}
	}

	protected virtual void DGGAFGMMMEG(IKNOCIGCPDI OEOKDLCHBEC, NOOPBJAPMDP LCGMONBCEJL)
	{
	}

	protected virtual void KHOGOMNDGLM(UnityEngine.Object BPNAMLNEDMJ)
	{
		if (!(BPNAMLNEDMJ != null))
		{
			return;
		}
		if (BPNAMLNEDMJ is GameObject gameObject)
		{
			FurnitureBinding component = gameObject.GetComponent<FurnitureBinding>();
			if (component != null)
			{
				component.JLEHICNDCCM();
			}
		}
		UnityEngine.Object.Destroy(BPNAMLNEDMJ);
	}

	protected void CDEFKLDLHCP(TSubSceneParams GHOJPMBOCMK)
	{
		KEIBNGKJPFN = SceneManager.GetActiveScene().name;
		string path = GHOJPMBOCMK.path;
		if (LAGCKNELFOB.TryGetValue(path, out var value))
		{
			DDPNMAENBOB.KEBEGKMBCCP(value.lightingData);
		}
	}

	protected void IJHPBKNBFOC()
	{
		if (ILHLIPGFOJC == null)
		{
			LightmapData[] lightmaps = LightmapSettings.lightmaps;
			if (lightmaps != null && lightmaps.Length != 0)
			{
				PBKDMGDAEAO = lightmaps.Length;
			}
		}
	}

	protected virtual bool ELKMOPIACNN(IKNOCIGCPDI OEOKDLCHBEC, int PEAPCMAPBDM, Vector3 OGLFKDNGCMG)
	{
		if (!JGHJELEKCBD(OGLFKDNGCMG, OEOKDLCHBEC))
		{
			switch (OEOKDLCHBEC.PKLHLHFFCLD)
			{
			case NOOPBJAPMDP.WaitForLoading:
				OEOKDLCHBEC.PKLHLHFFCLD = NOOPBJAPMDP.None;
				break;
			case NOOPBJAPMDP.Loading:
			case NOOPBJAPMDP.Loaded:
			case NOOPBJAPMDP.Instantiated:
				GHHCLDDNJHG(OEOKDLCHBEC);
				break;
			}
		}
		else
		{
			HKCJGGPOCBM hKCJGGPOCBM = null;
			if (OEOKDLCHBEC.PKLHLHFFCLD == NOOPBJAPMDP.None || OEOKDLCHBEC.PKLHLHFFCLD == NOOPBJAPMDP.Loaded)
			{
				hKCJGGPOCBM = CHJPPFCFKII.JCOAMEFCCJG();
				hKCJGGPOCBM.OFEAMDIDEMG = PEAPCMAPBDM;
				hKCJGGPOCBM.OEOKDLCHBEC = OEOKDLCHBEC;
			}
			if (OEOKDLCHBEC.EPLCIGLPGNK)
			{
				OEOKDLCHBEC.EPLCIGLPGNK = false;
				DFOEBHCHGIL(OEOKDLCHBEC.IHCHOJFOAAJ);
				if (OEOKDLCHBEC.PKLHLHFFCLD == NOOPBJAPMDP.Loaded)
				{
					LPIGDEPLAHA(hKCJGGPOCBM);
					return true;
				}
			}
			switch (OEOKDLCHBEC.PKLHLHFFCLD)
			{
			case NOOPBJAPMDP.None:
				if (hKCJGGPOCBM.OEOKDLCHBEC.FMFEGLDFNON == EIAOKMNMOJK.ColliderNode)
				{
					OEOKDLCHBEC.PKLHLHFFCLD = NOOPBJAPMDP.Loaded;
					LPIGDEPLAHA(hKCJGGPOCBM);
					return true;
				}
				OEOKDLCHBEC.PKLHLHFFCLD = NOOPBJAPMDP.WaitForLoading;
				LBFNCAODMPL(hKCJGGPOCBM);
				return true;
			}
		}
		return false;
	}

	[IteratorStateMachine(typeof(global::LMAEDPLEHJG<, >.IKJFJEGKENH))]
	protected IEnumerator BDPFLEGLEPK()
	{
		//yield-return decompiler failed: Could not find currentField
		return new IKJFJEGKENH(0)
		{
			_003C_003E4__this = this
		};
	}

	protected abstract bool JGHJELEKCBD(Vector3 OGLFKDNGCMG, IKNOCIGCPDI OEOKDLCHBEC);

	protected bool HBFMGDOMLEN(DynamicWorldSceneObject AJCECMHHPDG)
	{
		string tag = AJCECMHHPDG.tag;
		if (AJCECMHHPDG.layer == (int)MEMNBOEEDNJ)
		{
			if (!(tag == GLCDLKFJHIN))
			{
				return tag == HJLEAJNGCAM;
			}
			return true;
		}
		return false;
	}

	protected abstract void OJKCPAMCIAD();

	protected Transform BNJAAPHKMFI(string HMJBFGGCMLI, bool OAPGLONEPEF = false)
	{
		if (string.IsNullOrEmpty(HMJBFGGCMLI) || OAKCLNHAKFA == null)
		{
			return null;
		}
		if (!EMFIEHCPEEP.TryGetValue(HMJBFGGCMLI, out var value))
		{
			Transform transform = null;
			transform = OAKCLNHAKFA.transform.Find(HMJBFGGCMLI);
			if (transform != null)
			{
				value = transform;
				EMFIEHCPEEP.Add(HMJBFGGCMLI, value);
			}
		}
		if ((value == null) & OAPGLONEPEF)
		{
			string[] array = HMJBFGGCMLI.Split(FOLNGIKNDAM.CKOIMEADDLI);
			if (array.Length > 1)
			{
				GameObject gameObject = null;
				Transform transform2 = OAKCLNHAKFA.transform.Find(array[1]);
				gameObject = ((!(transform2 == null)) ? transform2.gameObject : new GameObject(array[1]));
				value = gameObject.transform;
				for (int i = 2; i < array.Length; i++)
				{
					string text = array[i];
					Transform transform3 = value.Find(text);
					if (transform3 == null)
					{
						transform3 = new GameObject(text).transform;
						transform3.SetParent(value);
					}
					value = transform3;
				}
				EMFIEHCPEEP.Add(HMJBFGGCMLI, value);
			}
		}
		return value;
	}
}

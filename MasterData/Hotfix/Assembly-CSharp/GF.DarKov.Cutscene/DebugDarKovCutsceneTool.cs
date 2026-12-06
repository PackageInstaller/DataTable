using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using GF.DarKov.LevelFlow;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GF.DarKov.Cutscene;

[DisallowMultipleComponent]
public sealed class DebugDarKovCutsceneTool : DarKovMonoDebugBase<DebugDarKovCutsceneTool>
{
	private sealed class OKDLKNJNPJL
	{
		public uint IHCHOJFOAAJ;

		public string NKBLLIDEIHL;

		public string KNKJMHBELEA;

		public OKDLKNJNPJL()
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

	private sealed class EMNMMAGELMB : BLHGIGHMEFO, EPPILKFCACI, LOBAECJLGKH
	{
		private readonly HashSet<ulong> BFKPFNEDBGN = new HashSet<ulong>();

		public int IMHENBBBJFO = -1;

		public string CFPBHHDDMMF = "-";

		public event Action<int> EDCPCIDKIPD;

		public void BKKIOOPFPOI(int KHBKALDNBCJ)
		{
			IMHENBBBJFO = KHBKALDNBCJ;
		}

		public void DANNJKEKLGK()
		{
			IMHENBBBJFO = -1;
		}

		public void KGMHJINBNED()
		{
			BFKPFNEDBGN.Clear();
		}

		private static ulong MDMDEEPPIJM(uint MOFINOEMDNB, uint DHIALHLNLFH)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid branch target*/;
		}

		public void HLHCCPFOKEO(uint MOFINOEMDNB, uint DHIALHLNLFH)
		{
			BFKPFNEDBGN.Add(MDMDEEPPIJM(MOFINOEMDNB, DHIALHLNLFH));
		}

		public void CKCGGIJPCEO(DarKovLevelStopData OAFLBHNHBCL, int KHBKALDNBCJ)
		{
			if (OAFLBHNHBCL == null)
			{
				CFPBHHDDMMF = "第" + KHBKALDNBCJ + "站:空数据";
				return;
			}
			CFPBHHDDMMF = "第" + KHBKALDNBCJ + "站 地图=" + OAFLBHNHBCL.mapId + " 演出=" + OAFLBHNHBCL.openingCutsceneId;
		}

		public bool MAFBADKFEKK()
		{
			if (IMHENBBBJFO < 0 || EDCPCIDKIPD == null)
			{
				return false;
			}
			EDCPCIDKIPD(IMHENBBBJFO);
			return true;
		}

		public bool IFCHGHOONKM(uint MOFINOEMDNB, uint DHIALHLNLFH)
		{
			return BFKPFNEDBGN.Contains(MDMDEEPPIJM(MOFINOEMDNB, DHIALHLNLFH));
		}
	}

	[CompilerGenerated]
	private sealed class KAMAGOBHAPG : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DebugDarKovCutsceneTool _003C_003E4__this;

		private int _003Ci_003E5__2;

		private MADPHEKFNMM _003Csys_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (byte)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xAE*/;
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
				_ = (byte)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xAE*/;
			}
		}

		[DebuggerHidden]
		public KAMAGOBHAPG(int _003C_003E1__state)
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
			DebugDarKovCutsceneTool debugDarKovCutsceneTool = _003C_003E4__this;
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
				_003Csys_003E5__3 = MADPHEKFNMM.IMEHFOJFKKB;
				goto IL_00cf;
			case 2:
				_003C_003E1__state = -1;
				goto IL_00cf;
			case 3:
				{
					_003C_003E1__state = -1;
					_003Csys_003E5__3 = null;
					_003Ci_003E5__2++;
					break;
				}
				IL_00cf:
				if (_003Csys_003E5__3 != null && _003Csys_003E5__3.EPMGGJIIBHF != null)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				_003C_003E2__current = new WaitForSecondsRealtime(0.5f);
				_003C_003E1__state = 3;
				return true;
			}
			if (_003Ci_003E5__2 < debugDarKovCutsceneTool.POEEIJICKCL.Count)
			{
				debugDarKovCutsceneTool.LLCFHNLCHIG(debugDarKovCutsceneTool.POEEIJICKCL.get_Item(_003Ci_003E5__2).IHCHOJFOAAJ, NIPAFJAKPOJ: true, "连播 " + (_003Ci_003E5__2 + 1) + "/" + debugDarKovCutsceneTool.POEEIJICKCL.Count);
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			debugDarKovCutsceneTool.MGAKKHAHGAA = null;
			debugDarKovCutsceneTool.lastOperation = "连播完成,共 " + debugDarKovCutsceneTool.POEEIJICKCL.Count + " 段";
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
	private sealed class FDLHMNMGDJK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DebugDarKovCutsceneTool _003C_003E4__this;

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
					_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xAE*/;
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
					_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xAE*/;
				}
			}
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				DebugDarKovCutsceneTool debugDarKovCutsceneTool = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					debugDarKovCutsceneTool.BEAOLGECKPA = true;
					debugDarKovCutsceneTool.DPEGHAOBHGP = 0;
					debugDarKovCutsceneTool.OJBBFMEBICD.Clear();
					_003C_003E1__state = -3;
					_003C_003E2__current = debugDarKovCutsceneTool.JBFLMFKAAOB();
					_003C_003E1__state = 1;
					return true;
				case 1:
					_003C_003E1__state = -3;
					debugDarKovCutsceneTool.lastOperation = "Battle cases finished; failed=" + debugDarKovCutsceneTool.DPEGHAOBHGP;
					CFLOAMBEKHM();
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

		[DebuggerHidden]
		public FDLHMNMGDJK(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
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

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			DebugDarKovCutsceneTool debugDarKovCutsceneTool = _003C_003E4__this;
			debugDarKovCutsceneTool.BEAOLGECKPA = false;
			debugDarKovCutsceneTool.OJHGAFLCGFF();
		}
	}

	[CompilerGenerated]
	private sealed class FKADCACJCNL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DebugDarKovCutsceneTool _003C_003E4__this;

		private bool _003Crequested_003E5__2;

		private int _003Cscenario_003E5__3;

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
					/*Error near IL_0003: Unknown opcode: 0xAE*/;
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
					/*Error near IL_0003: Unknown opcode: 0xAE*/;
				}
			}
		}

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			if (_003Crequested_003E5__2)
			{
				ANONFFFAHIH.GCOIBHGFMOC(CBDAOOCJGCJ.Debug);
			}
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 2)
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

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				DebugDarKovCutsceneTool debugDarKovCutsceneTool = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003Cscenario_003E5__3 = 0;
					goto IL_006e;
				case 1:
					_003C_003E1__state = -1;
					_003Cscenario_003E5__3++;
					goto IL_006e;
				case 2:
					{
						_003C_003E1__state = -3;
						debugDarKovCutsceneTool.LIPKEHPIPDP("Battle preserves other freeze owner", ANONFFFAHIH.PIGFPGOIMDG(CBDAOOCJGCJ.Debug), "Debug source must remain held");
						CFLOAMBEKHM();
						return false;
					}
					IL_006e:
					if (_003Cscenario_003E5__3 < 5)
					{
						_003C_003E2__current = debugDarKovCutsceneTool.FMPPFJFIFAJ(_003Cscenario_003E5__3);
						_003C_003E1__state = 1;
						return true;
					}
					_003Crequested_003E5__2 = !ANONFFFAHIH.PIGFPGOIMDG(CBDAOOCJGCJ.Debug);
					_003C_003E1__state = -3;
					if (_003Crequested_003E5__2)
					{
						ANONFFFAHIH.KNENHEMPCIB(CBDAOOCJGCJ.Debug);
					}
					_003C_003E2__current = debugDarKovCutsceneTool.FMPPFJFIFAJ(0);
					_003C_003E1__state = 2;
					return true;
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

		[DebuggerHidden]
		public FKADCACJCNL(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class GLJNIALHINB
	{
		public int callbacks;

		public int scenario;

		public MADPHEKFNMM sys;

		public MNEBNGBPJIN args;

		public DebugDarKovCutsceneTool _003C_003E4__this;

		public Action<KAJAAOODPAK> _003C_003E9__1;

		internal void KDGIMEEBIJA(KAJAAOODPAK next)
		{
			callbacks++;
			_003C_003E4__this.DBEJBCDDBJO(next);
		}

		public GLJNIALHINB()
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

		internal void IKMFBGBDHAD(KAJAAOODPAK result)
		{
			callbacks++;
			if (scenario == 4 && callbacks == 1)
			{
				sys.PADJHECFOCO(in args, (KAJAAOODPAK next) =>
				{
					callbacks++;
					_003C_003E4__this.DBEJBCDDBJO(next);
				});
			}
			else
			{
				_003C_003E4__this.DBEJBCDDBJO(result);
			}
		}
	}

	[CompilerGenerated]
	private sealed class OLLFNANHLJB : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int scenario;

		public DebugDarKovCutsceneTool _003C_003E4__this;

		private GLJNIALHINB _003C_003E8__1;

		private float _003Celapsed_003E5__2;

		private bool _003Coperated_003E5__3;

		private bool _003CsawFreezeAndHide_003E5__4;

		private bool _003CpauseHeld_003E5__5;

		private float _003Cbefore_003E5__6;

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

		private bool MoveNext()
		{
			bool result;
			try
			{
				int num = _003C_003E1__state;
				DebugDarKovCutsceneTool debugDarKovCutsceneTool = _003C_003E4__this;
				switch (num)
				{
				default:
					result = false;
					break;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E8__1 = new GLJNIALHINB();
					_003C_003E8__1.scenario = scenario;
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.sys = MADPHEKFNMM.IMEHFOJFKKB;
					if (_003C_003E8__1.sys == null)
					{
						debugDarKovCutsceneTool.LIPKEHPIPDP("Battle lifecycle " + _003C_003E8__1.scenario, IFNKOGPEFBM: false, "Cutscene system unavailable");
						result = false;
						break;
					}
					debugDarKovCutsceneTool.LBHOMADOMJC = false;
					_003C_003E8__1.args = new MNEBNGBPJIN
					{
						BBMEMCDLKCO = 900201u,
						DGFNHEKFACP = true
					};
					_003C_003E8__1.callbacks = 0;
					_003C_003E8__1.sys.PADJHECFOCO(in _003C_003E8__1.args, (KAJAAOODPAK pLDNADKNAIA) =>
					{
						_003C_003E8__1.callbacks++;
						if (_003C_003E8__1.scenario == 4 && _003C_003E8__1.callbacks == 1)
						{
							_003C_003E8__1.sys.PADJHECFOCO(in _003C_003E8__1.args, (KAJAAOODPAK next) =>
							{
								_003C_003E8__1.callbacks++;
								_003C_003E8__1._003C_003E4__this.DBEJBCDDBJO(next);
							});
						}
						else
						{
							_003C_003E8__1._003C_003E4__this.DBEJBCDDBJO(pLDNADKNAIA);
						}
					});
					_003Celapsed_003E5__2 = 0f;
					_003Coperated_003E5__3 = false;
					_003CsawFreezeAndHide_003E5__4 = false;
					_003CpauseHeld_003E5__5 = true;
					_003C_003E1__state = -3;
					goto IL_0313;
				case 1:
					_003C_003E1__state = -3;
					_003CpauseHeld_003E5__5 = _003C_003E8__1.sys.GABIINNFGKN && Mathf.Approximately(_003Cbefore_003E5__6, _003C_003E8__1.sys.EPMGGJIIBHF.EIFCJHCHMBO);
					_003C_003E8__1.sys.DNGKFEIIPPF(0.05f);
					_003CpauseHeld_003E5__5 &= _003C_003E8__1.sys.GABIINNFGKN && _003C_003E8__1.sys.EPMGGJIIBHF.EIFCJHCHMBO > _003Cbefore_003E5__6;
					_003C_003E8__1.sys.EKELMLFAEFL();
					goto IL_02e4;
				case 2:
					_003C_003E1__state = -3;
					_003Celapsed_003E5__2 += Time.unscaledDeltaTime;
					goto IL_0313;
				case 3:
					{
						_003C_003E1__state = -3;
						IHNJFIOKOIH jJGGKLDDBJN = ((_003C_003E8__1.scenario == 1) ? IHNJFIOKOIH.Skipped : ((_003C_003E8__1.scenario == 2) ? IHNJFIOKOIH.Aborted : IHNJFIOKOIH.Completed));
						bool flag = debugDarKovCutsceneTool.BJPINIHJIBF(_003C_003E8__1.sys, jJGGKLDDBJN, 0, 0, out var GLGNFCLLIKL);
						flag &= ((_003C_003E8__1.callbacks == ((_003C_003E8__1.scenario != 4) ? 1 : 2)) & _003CsawFreezeAndHide_003E5__4 & _003CpauseHeld_003E5__5) && !_003C_003E8__1.sys.DBLGDPELFAF.LKHEGHDHKDB && !ANONFFFAHIH.PIGFPGOIMDG(CBDAOOCJGCJ.Cutscene);
						debugDarKovCutsceneTool.LIPKEHPIPDP("Battle lifecycle " + _003C_003E8__1.scenario, flag, GLGNFCLLIKL + " callbacks=" + _003C_003E8__1.callbacks + " freezeAndHide=" + _003CsawFreezeAndHide_003E5__4.ToString() + " pause=" + _003CpauseHeld_003E5__5.ToString());
						CFLOAMBEKHM();
						result = false;
						break;
					}
					IL_02e4:
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					result = true;
					break;
					IL_0313:
					if (!debugDarKovCutsceneTool.LBHOMADOMJC && _003Celapsed_003E5__2 < 15f)
					{
						_003CsawFreezeAndHide_003E5__4 |= _003C_003E8__1.sys.DBLGDPELFAF.LKHEGHDHKDB && ANONFFFAHIH.CEAMMALAAJH(CBDAOOCJGCJ.Cutscene);
						if (!_003Coperated_003E5__3 && _003Celapsed_003E5__2 >= 0.8f)
						{
							_003Coperated_003E5__3 = true;
							if (_003C_003E8__1.scenario == 1)
							{
								_003C_003E8__1.sys.IMCEAAIMCFL();
								_003C_003E8__1.sys.IMCEAAIMCFL();
							}
							else if (_003C_003E8__1.scenario == 2)
							{
								_003C_003E8__1.sys.CMDIPCEEPHO(HPJBDJAJMHL.External);
							}
							else if (_003C_003E8__1.scenario == 3)
							{
								_003C_003E8__1.sys.FANBMNGPLKC();
								_003Cbefore_003E5__6 = _003C_003E8__1.sys.EPMGGJIIBHF.EIFCJHCHMBO;
								_003C_003E2__current = new WaitForSecondsRealtime(0.2f);
								_003C_003E1__state = 1;
								result = true;
								break;
							}
						}
						goto IL_02e4;
					}
					if (!debugDarKovCutsceneTool.LBHOMADOMJC)
					{
						_003C_003E8__1.sys.CMDIPCEEPHO(HPJBDJAJMHL.External);
						debugDarKovCutsceneTool.LIPKEHPIPDP("Battle lifecycle " + _003C_003E8__1.scenario, IFNKOGPEFBM: false, "Timed out");
						result = false;
						CFLOAMBEKHM();
					}
					else
					{
						_003C_003E2__current = null;
						_003C_003E1__state = 3;
						result = true;
					}
					break;
				}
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
		public OLLFNANHLJB(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			if (_003C_003E8__1.sys.LMCOHIDCKJK == 900201)
			{
				_003C_003E8__1.sys.CMDIPCEEPHO(HPJBDJAJMHL.External);
			}
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || (uint)(num - 1) <= 2u)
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
	private sealed class KGFLGPHMFPC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DebugDarKovCutsceneTool _003C_003E4__this;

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
				/*Error near IL_0002: Unknown opcode: 0xCF*/;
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
				/*Error near IL_0002: Unknown opcode: 0xCF*/;
			}
		}

		[DebuggerHidden]
		public KGFLGPHMFPC(int _003C_003E1__state)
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
			DebugDarKovCutsceneTool debugDarKovCutsceneTool = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				debugDarKovCutsceneTool.BEAOLGECKPA = true;
				debugDarKovCutsceneTool.DPEGHAOBHGP = 0;
				debugDarKovCutsceneTool.OJBBFMEBICD.Clear();
				debugDarKovCutsceneTool.caseReport = "跑批中...";
				if (debugDarKovCutsceneTool.POEEIJICKCL == null)
				{
					debugDarKovCutsceneTool.KMMJLNLLLLO();
				}
				_003Ci_003E5__2 = 0;
				goto IL_013d;
			case 1:
				_003C_003E1__state = -1;
				goto IL_012b;
			case 2:
				_003C_003E1__state = -1;
				_003C_003E2__current = debugDarKovCutsceneTool.FHDIJMMEDCC();
				_003C_003E1__state = 3;
				return true;
			case 3:
				_003C_003E1__state = -1;
				_003C_003E2__current = debugDarKovCutsceneTool.JHGKGKOFGIG();
				_003C_003E1__state = 4;
				return true;
			case 4:
				_003C_003E1__state = -1;
				_003C_003E2__current = debugDarKovCutsceneTool.MMDMFHMBGLO();
				_003C_003E1__state = 5;
				return true;
			case 5:
				_003C_003E1__state = -1;
				_003C_003E2__current = debugDarKovCutsceneTool.EHGGGOELAEG();
				_003C_003E1__state = 6;
				return true;
			case 6:
				_003C_003E1__state = -1;
				_003C_003E2__current = debugDarKovCutsceneTool.IKEKBEAOBAK();
				_003C_003E1__state = 7;
				return true;
			case 7:
				_003C_003E1__state = -1;
				_003Ci_003E5__2 = 1;
				goto IL_026b;
			case 8:
				_003C_003E1__state = -1;
				_003Ci_003E5__2++;
				goto IL_026b;
			case 9:
				_003C_003E1__state = -1;
				debugDarKovCutsceneTool.JFLDFAGJPFC();
				_003C_003E2__current = debugDarKovCutsceneTool.EMJKNEMINGI();
				_003C_003E1__state = 10;
				return true;
			case 10:
				_003C_003E1__state = -1;
				_003C_003E2__current = debugDarKovCutsceneTool.AKEOAGPGOCF();
				_003C_003E1__state = 11;
				return true;
			case 11:
				_003C_003E1__state = -1;
				_003C_003E2__current = debugDarKovCutsceneTool.MNCBHEANFNO();
				_003C_003E1__state = 12;
				return true;
			case 12:
				_003C_003E1__state = -1;
				_003C_003E2__current = debugDarKovCutsceneTool.DOMGELKEJMH();
				_003C_003E1__state = 13;
				return true;
			case 13:
				{
					_003C_003E1__state = -1;
					debugDarKovCutsceneTool.OJBBFMEBICD.Insert(0, "局内用例: " + ((debugDarKovCutsceneTool.DPEGHAOBHGP == 0) ? "全部通过" : ("失败 " + debugDarKovCutsceneTool.DPEGHAOBHGP + " 例")) + "\n");
					debugDarKovCutsceneTool.caseReport = debugDarKovCutsceneTool.OJBBFMEBICD.ToString();
					debugDarKovCutsceneTool.lastOperation = ((debugDarKovCutsceneTool.DPEGHAOBHGP == 0) ? "跑批完成:全部通过" : ("跑批完成:失败 " + debugDarKovCutsceneTool.DPEGHAOBHGP + " 例"));
					debugDarKovCutsceneTool.BEAOLGECKPA = false;
					debugDarKovCutsceneTool.OJHGAFLCGFF();
					return false;
				}
				IL_012b:
				_003Ci_003E5__2++;
				goto IL_013d;
				IL_026b:
				if (_003Ci_003E5__2 <= 3)
				{
					_003C_003E2__current = debugDarKovCutsceneTool.GNFKDPIDCNA("连播压力 900003 第" + _003Ci_003E5__2 + "遍", 900003u, -1f, IHNJFIOKOIH.Completed, 0, 0);
					_003C_003E1__state = 8;
					return true;
				}
				_003C_003E2__current = debugDarKovCutsceneTool.JBFLMFKAAOB();
				_003C_003E1__state = 9;
				return true;
				IL_013d:
				if (_003Ci_003E5__2 < debugDarKovCutsceneTool.POEEIJICKCL.Count)
				{
					uint iHCHOJFOAAJ = debugDarKovCutsceneTool.POEEIJICKCL.get_Item(_003Ci_003E5__2).IHCHOJFOAAJ;
					if (iHCHOJFOAAJ == 900006)
					{
						debugDarKovCutsceneTool.OJBBFMEBICD.Append("[跳过] 冒烟 ").Append(iHCHOJFOAAJ).Append(" 需人工推进剧情,手动验\n");
						goto IL_012b;
					}
					float aMCHKJKKLGG = ((iHCHOJFOAAJ == 900007) ? 5f : (-1f));
					IHNJFIOKOIH jJGGKLDDBJN = ((iHCHOJFOAAJ == 900007) ? IHNJFIOKOIH.Skipped : IHNJFIOKOIH.Completed);
					_003C_003E2__current = debugDarKovCutsceneTool.GNFKDPIDCNA("冒烟 " + iHCHOJFOAAJ, iHCHOJFOAAJ, aMCHKJKKLGG, jJGGKLDDBJN, -1, -1);
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003E2__current = debugDarKovCutsceneTool.GNFKDPIDCNA("坏配置计数 900008", 900008u, -1f, IHNJFIOKOIH.Completed, 3, 1);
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
	private sealed class HPLMICAEODL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DebugDarKovCutsceneTool _003C_003E4__this;

		public string caseName;

		public uint id;

		public float skipAt;

		public IHNJFIOKOIH expectReason;

		public int expectCast;

		public int expectMark;

		private MADPHEKFNMM _003Csys_003E5__2;

		private float _003Celapsed_003E5__3;

		private bool _003CskipRequested_003E5__4;

		private bool _003CmidChecked_003E5__5;

		private bool _003CmidTakingOver_003E5__6;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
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
				if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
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
		public HPLMICAEODL(int _003C_003E1__state)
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
			DebugDarKovCutsceneTool debugDarKovCutsceneTool = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003Csys_003E5__2 = MADPHEKFNMM.IMEHFOJFKKB;
				if (_003Csys_003E5__2 == null)
				{
					debugDarKovCutsceneTool.LIPKEHPIPDP(caseName, IFNKOGPEFBM: false, "局外无演出系统");
					return false;
				}
				debugDarKovCutsceneTool.LBHOMADOMJC = false;
				MNEBNGBPJIN FJOHFBDLKDH = new MNEBNGBPJIN
				{
					BBMEMCDLKCO = id,
					DGFNHEKFACP = true,
					IMGJCKONECM = null
				};
				_003Csys_003E5__2.PADJHECFOCO(in FJOHFBDLKDH, debugDarKovCutsceneTool.DBEJBCDDBJO);
				_003Celapsed_003E5__3 = 0f;
				_003CskipRequested_003E5__4 = false;
				_003CmidChecked_003E5__5 = false;
				_003CmidTakingOver_003E5__6 = true;
				goto IL_014c;
			}
			case 1:
				_003C_003E1__state = -1;
				_003Celapsed_003E5__3 += Time.unscaledDeltaTime;
				goto IL_014c;
			case 2:
			{
				_003C_003E1__state = -1;
				bool iFNKOGPEFBM = debugDarKovCutsceneTool.BJPINIHJIBF(_003Csys_003E5__2, expectReason, expectCast, expectMark, out var GLGNFCLLIKL);
				if (_003CmidChecked_003E5__5 && !_003CmidTakingOver_003E5__6)
				{
					iFNKOGPEFBM = false;
					GLGNFCLLIKL = "播放中接管未生效; " + GLGNFCLLIKL;
				}
				debugDarKovCutsceneTool.LIPKEHPIPDP(caseName, iFNKOGPEFBM, GLGNFCLLIKL);
				_003C_003E2__current = new WaitForSecondsRealtime(0.5f);
				_003C_003E1__state = 3;
				return true;
			}
			case 3:
				{
					_003C_003E1__state = -1;
					return false;
				}
				IL_014c:
				if (!debugDarKovCutsceneTool.LBHOMADOMJC && _003Celapsed_003E5__3 < 45f)
				{
					if (!_003CmidChecked_003E5__5 && _003Celapsed_003E5__3 >= 0.3f)
					{
						_003CmidChecked_003E5__5 = true;
						_003CmidTakingOver_003E5__6 = _003Csys_003E5__2.CPHCKPEJOIO;
					}
					if (!_003CskipRequested_003E5__4 && skipAt >= 0f && _003Celapsed_003E5__3 >= skipAt)
					{
						_003CskipRequested_003E5__4 = true;
						_003Csys_003E5__2.IMCEAAIMCFL();
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				if (!debugDarKovCutsceneTool.LBHOMADOMJC)
				{
					_003Csys_003E5__2.CMDIPCEEPHO(HPJBDJAJMHL.External);
					debugDarKovCutsceneTool.LIPKEHPIPDP(caseName, IFNKOGPEFBM: false, "45 秒未收场,已强制中止");
					return false;
				}
				_003C_003E2__current = debugDarKovCutsceneTool.BLALKONEFNH(_003Csys_003E5__2);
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
	private sealed class DFNOEJAELIE
	{
		public bool firstEnded;

		public KAJAAOODPAK firstResult;

		internal void PIEOPHKOEKA(KAJAAOODPAK result)
		{
			firstEnded = true;
			firstResult = result;
		}

		public DFNOEJAELIE()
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
	private sealed class JCHHNLNAJJH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DebugDarKovCutsceneTool _003C_003E4__this;

		private DFNOEJAELIE _003C_003E8__1;

		private MADPHEKFNMM _003Csys_003E5__2;

		private bool _003CpreemptOk_003E5__3;

		private float _003Celapsed_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Read out of bounds.*/;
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
				/*Error near IL_0002: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public JCHHNLNAJJH(int _003C_003E1__state)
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
			DebugDarKovCutsceneTool debugDarKovCutsceneTool = _003C_003E4__this;
			bool flag;
			string GLGNFCLLIKL;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003C_003E8__1 = new DFNOEJAELIE();
				_003Csys_003E5__2 = MADPHEKFNMM.IMEHFOJFKKB;
				if (_003Csys_003E5__2 == null)
				{
					debugDarKovCutsceneTool.LIPKEHPIPDP("抢占", IFNKOGPEFBM: false, "局外无演出系统");
					return false;
				}
				_003C_003E8__1.firstEnded = false;
				_003C_003E8__1.firstResult = default;
				MNEBNGBPJIN FJOHFBDLKDH2 = new MNEBNGBPJIN
				{
					BBMEMCDLKCO = 900003u,
					DGFNHEKFACP = true,
					IMGJCKONECM = null
				};
				_003Csys_003E5__2.PADJHECFOCO(in FJOHFBDLKDH2, (KAJAAOODPAK result) =>
				{
					_003C_003E8__1.firstEnded = true;
					_003C_003E8__1.firstResult = result;
				});
				_003C_003E2__current = new WaitForSecondsRealtime(1f);
				_003C_003E1__state = 1;
				return true;
			}
			case 1:
			{
				_003C_003E1__state = -1;
				debugDarKovCutsceneTool.LBHOMADOMJC = false;
				MNEBNGBPJIN FJOHFBDLKDH = new MNEBNGBPJIN
				{
					BBMEMCDLKCO = 900001u,
					DGFNHEKFACP = true,
					IMGJCKONECM = null
				};
				_003Csys_003E5__2.PADJHECFOCO(in FJOHFBDLKDH, debugDarKovCutsceneTool.DBEJBCDDBJO);
				_003CpreemptOk_003E5__3 = _003C_003E8__1.firstEnded && _003C_003E8__1.firstResult.MAAHNFPPCKM == IHNJFIOKOIH.Aborted;
				_003Celapsed_003E5__4 = 0f;
				goto IL_018a;
			}
			case 2:
				_003C_003E1__state = -1;
				_003Celapsed_003E5__4 += Time.unscaledDeltaTime;
				goto IL_018a;
			case 3:
				_003C_003E1__state = -1;
				flag = debugDarKovCutsceneTool.BJPINIHJIBF(_003Csys_003E5__2, IHNJFIOKOIH.Completed, -1, -1, out GLGNFCLLIKL);
				goto IL_01e6;
			case 4:
				{
					_003C_003E1__state = -1;
					return false;
				}
				IL_01e6:
				if (!_003CpreemptOk_003E5__3)
				{
					GLGNFCLLIKL = string.Concat("旧段回调 ended=", _003C_003E8__1.firstEnded.ToString(), " reason=", _003C_003E8__1.firstResult.MAAHNFPPCKM, "(期望 Aborted); ", GLGNFCLLIKL);
				}
				debugDarKovCutsceneTool.LIPKEHPIPDP("抢占:旧段中止新段照播", _003CpreemptOk_003E5__3 & flag, GLGNFCLLIKL);
				_003C_003E2__current = new WaitForSecondsRealtime(0.5f);
				_003C_003E1__state = 4;
				return true;
				IL_018a:
				if (!debugDarKovCutsceneTool.LBHOMADOMJC && _003Celapsed_003E5__4 < 45f)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				GLGNFCLLIKL = "新段未收场";
				flag = false;
				if (debugDarKovCutsceneTool.LBHOMADOMJC)
				{
					_003C_003E2__current = debugDarKovCutsceneTool.BLALKONEFNH(_003Csys_003E5__2);
					_003C_003E1__state = 3;
					return true;
				}
				goto IL_01e6;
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
	private sealed class EPCBFCFIBAA : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DebugDarKovCutsceneTool _003C_003E4__this;

		private MADPHEKFNMM _003Csys_003E5__2;

		private MNEBNGBPJIN _003Cargs_003E5__3;

		private float _003Celapsed_003E5__4;

		private bool _003CskipRequested_003E5__5;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				return (object)/*Error near IL_0003: Stack underflow*/;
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
				return (object)/*Error near IL_0003: Stack underflow*/;
			}
		}

		[DebuggerHidden]
		public EPCBFCFIBAA(int _003C_003E1__state)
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
			DebugDarKovCutsceneTool debugDarKovCutsceneTool = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Csys_003E5__2 = MADPHEKFNMM.IMEHFOJFKKB;
				if (_003Csys_003E5__2 == null)
				{
					debugDarKovCutsceneTool.LIPKEHPIPDP("跳过等价", IFNKOGPEFBM: false, "局外无演出系统");
					return false;
				}
				debugDarKovCutsceneTool.LBHOMADOMJC = false;
				debugDarKovCutsceneTool.FBMINDPPIFJ.NIJCKENBIHJ();
				_003Cargs_003E5__3 = new MNEBNGBPJIN
				{
					BBMEMCDLKCO = 900003u,
					DGFNHEKFACP = true,
					IMGJCKONECM = null
				};
				_003Csys_003E5__2.PADJHECFOCO(in _003Cargs_003E5__3, debugDarKovCutsceneTool.DBEJBCDDBJO);
				debugDarKovCutsceneTool.FBMINDPPIFJ.CGDNPJJCJBK(_003Csys_003E5__2);
				_003Celapsed_003E5__4 = 0f;
				goto IL_0100;
			case 1:
				_003C_003E1__state = -1;
				_003Celapsed_003E5__4 += Time.unscaledDeltaTime;
				goto IL_0100;
			case 2:
				_003C_003E1__state = -1;
				if (!debugDarKovCutsceneTool.KFNIDDMCNMK.HBMCALPKHKA(_003Csys_003E5__2, debugDarKovCutsceneTool.FBMINDPPIFJ))
				{
					debugDarKovCutsceneTool.LIPKEHPIPDP("跳过等价", IFNKOGPEFBM: false, "基准快照失败");
					return false;
				}
				_003C_003E2__current = new WaitForSecondsRealtime(0.5f);
				_003C_003E1__state = 3;
				return true;
			case 3:
				_003C_003E1__state = -1;
				debugDarKovCutsceneTool.LBHOMADOMJC = false;
				debugDarKovCutsceneTool.FBMINDPPIFJ.NIJCKENBIHJ();
				_003Csys_003E5__2.PADJHECFOCO(in _003Cargs_003E5__3, debugDarKovCutsceneTool.DBEJBCDDBJO);
				debugDarKovCutsceneTool.FBMINDPPIFJ.CGDNPJJCJBK(_003Csys_003E5__2);
				_003Celapsed_003E5__4 = 0f;
				_003CskipRequested_003E5__5 = false;
				goto IL_0242;
			case 4:
				_003C_003E1__state = -1;
				_003Celapsed_003E5__4 += Time.unscaledDeltaTime;
				goto IL_0242;
			case 5:
			{
				_003C_003E1__state = -1;
				if (!debugDarKovCutsceneTool.IAOGLLPHLGP.HBMCALPKHKA(_003Csys_003E5__2, debugDarKovCutsceneTool.FBMINDPPIFJ))
				{
					debugDarKovCutsceneTool.LIPKEHPIPDP("跳过等价", IFNKOGPEFBM: false, "当前快照失败");
					return false;
				}
				debugDarKovCutsceneTool.LEKOACBCJOE.Clear();
				int num2 = debugDarKovCutsceneTool.IAOGLLPHLGP.DKOHKGJGLEF(debugDarKovCutsceneTool.KFNIDDMCNMK, debugDarKovCutsceneTool.LEKOACBCJOE);
				debugDarKovCutsceneTool.LIPKEHPIPDP("跳过等价:终态快照零差异", num2 == 0, (num2 == 0) ? string.Empty : ("差异 " + num2 + " 条,详见快照比对栏"));
				debugDarKovCutsceneTool.diffText = debugDarKovCutsceneTool.LEKOACBCJOE.ToString();
				_003C_003E2__current = new WaitForSecondsRealtime(0.5f);
				_003C_003E1__state = 6;
				return true;
			}
			case 6:
				{
					_003C_003E1__state = -1;
					return false;
				}
				IL_0100:
				if (!debugDarKovCutsceneTool.LBHOMADOMJC && _003Celapsed_003E5__4 < 45f)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				if (!debugDarKovCutsceneTool.LBHOMADOMJC)
				{
					debugDarKovCutsceneTool.LIPKEHPIPDP("跳过等价", IFNKOGPEFBM: false, "完整播未收场");
					return false;
				}
				_003C_003E2__current = debugDarKovCutsceneTool.BLALKONEFNH(_003Csys_003E5__2);
				_003C_003E1__state = 2;
				return true;
				IL_0242:
				if (!debugDarKovCutsceneTool.LBHOMADOMJC && _003Celapsed_003E5__4 < 45f)
				{
					if (!_003CskipRequested_003E5__5 && _003Celapsed_003E5__4 >= 2f)
					{
						_003CskipRequested_003E5__5 = true;
						_003Csys_003E5__2.IMCEAAIMCFL();
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 4;
					return true;
				}
				if (!debugDarKovCutsceneTool.LBHOMADOMJC)
				{
					debugDarKovCutsceneTool.LIPKEHPIPDP("跳过等价", IFNKOGPEFBM: false, "跳过播未收场");
					return false;
				}
				_003C_003E2__current = debugDarKovCutsceneTool.BLALKONEFNH(_003Csys_003E5__2);
				_003C_003E1__state = 5;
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
	private sealed class PIMADFHGGGP : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DebugDarKovCutsceneTool _003C_003E4__this;

		private MADPHEKFNMM _003Csys_003E5__2;

		private float _003Celapsed_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldloc 175 (out-of-bounds)*/)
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
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldloc 175 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public PIMADFHGGGP(int _003C_003E1__state)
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
			DebugDarKovCutsceneTool debugDarKovCutsceneTool = _003C_003E4__this;
			string GLGNFCLLIKL;
			bool iFNKOGPEFBM;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003Csys_003E5__2 = MADPHEKFNMM.IMEHFOJFKKB;
				if (_003Csys_003E5__2 == null)
				{
					debugDarKovCutsceneTool.LIPKEHPIPDP("墙钟超时", IFNKOGPEFBM: false, "局外无演出系统");
					return false;
				}
				debugDarKovCutsceneTool.LBHOMADOMJC = false;
				MNEBNGBPJIN FJOHFBDLKDH = new MNEBNGBPJIN
				{
					BBMEMCDLKCO = 900003u,
					DGFNHEKFACP = true,
					IMGJCKONECM = null
				};
				_003Csys_003E5__2.PADJHECFOCO(in FJOHFBDLKDH, debugDarKovCutsceneTool.DBEJBCDDBJO);
				_003C_003E2__current = new WaitForSecondsRealtime(1f);
				_003C_003E1__state = 1;
				return true;
			}
			case 1:
			{
				_003C_003E1__state = -1;
				OFKOAKFOKKD oFKOAKFOKKD = _003Csys_003E5__2.EPMGGJIIBHF;
				if (oFKOAKFOKKD == null)
				{
					debugDarKovCutsceneTool.LIPKEHPIPDP("墙钟超时", debugDarKovCutsceneTool.LBHOMADOMJC, "起播 1 秒后执行器已不在,无法前拨");
					return false;
				}
				oFKOAKFOKKD.OOJNFIDNMJJ(301f);
				_003Celapsed_003E5__3 = 0f;
				goto IL_0122;
			}
			case 2:
				_003C_003E1__state = -1;
				_003Celapsed_003E5__3 += Time.unscaledDeltaTime;
				goto IL_0122;
			case 3:
				{
					_003C_003E1__state = -1;
					return false;
				}
				IL_0122:
				if (!debugDarKovCutsceneTool.LBHOMADOMJC && _003Celapsed_003E5__3 < 10f)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				GLGNFCLLIKL = "前拨后 10 秒仍未收场";
				iFNKOGPEFBM = false;
				if (debugDarKovCutsceneTool.LBHOMADOMJC)
				{
					iFNKOGPEFBM = debugDarKovCutsceneTool.BJPINIHJIBF(_003Csys_003E5__2, IHNJFIOKOIH.Timeout, -1, -1, out GLGNFCLLIKL);
				}
				debugDarKovCutsceneTool.LIPKEHPIPDP("墙钟超时兜底", iFNKOGPEFBM, GLGNFCLLIKL);
				_003C_003E2__current = new WaitForSecondsRealtime(0.5f);
				_003C_003E1__state = 3;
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
	private sealed class DOLKCFDNPCF : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DebugDarKovCutsceneTool _003C_003E4__this;

		private MADPHEKFNMM _003Csys_003E5__2;

		private bool _003Crejected_003E5__3;

		private float _003Cwaited_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 0;
				/*Error near IL_0003: Unknown opcode: 0xAF*/;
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
				_ = 0;
				/*Error near IL_0003: Unknown opcode: 0xAF*/;
			}
		}

		[DebuggerHidden]
		public DOLKCFDNPCF(int _003C_003E1__state)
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
			DebugDarKovCutsceneTool debugDarKovCutsceneTool = _003C_003E4__this;
			string GLGNFCLLIKL;
			bool flag;
			bool iFNKOGPEFBM;
			string gLGNFCLLIKL;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003Csys_003E5__2 = MADPHEKFNMM.IMEHFOJFKKB;
				if (_003Csys_003E5__2 == null)
				{
					debugDarKovCutsceneTool.LIPKEHPIPDP("禁跳过", IFNKOGPEFBM: false, "局外无演出系统");
					return false;
				}
				debugDarKovCutsceneTool.LBHOMADOMJC = false;
				MNEBNGBPJIN FJOHFBDLKDH = new MNEBNGBPJIN
				{
					BBMEMCDLKCO = 900007u,
					DGFNHEKFACP = false,
					IMGJCKONECM = null
				};
				_003Csys_003E5__2.PADJHECFOCO(in FJOHFBDLKDH, debugDarKovCutsceneTool.DBEJBCDDBJO);
				_003C_003E2__current = new WaitForSecondsRealtime(1f);
				_003C_003E1__state = 1;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
				_003Csys_003E5__2.IMCEAAIMCFL();
				_003C_003E2__current = new WaitForSecondsRealtime(0.5f);
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				_003Crejected_003E5__3 = !debugDarKovCutsceneTool.LBHOMADOMJC && _003Csys_003E5__2.GCKEKIHDCJN;
				_003Csys_003E5__2.CMDIPCEEPHO(HPJBDJAJMHL.External);
				_003Cwaited_003E5__4 = 0f;
				goto IL_0147;
			case 3:
				_003C_003E1__state = -1;
				_003Cwaited_003E5__4 += Time.unscaledDeltaTime;
				goto IL_0147;
			case 4:
				{
					_003C_003E1__state = -1;
					return false;
				}
				IL_0147:
				if (!debugDarKovCutsceneTool.LBHOMADOMJC && _003Cwaited_003E5__4 < 5f)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 3;
					return true;
				}
				GLGNFCLLIKL = "中止后未收场";
				flag = false;
				if (debugDarKovCutsceneTool.LBHOMADOMJC)
				{
					flag = debugDarKovCutsceneTool.BJPINIHJIBF(_003Csys_003E5__2, IHNJFIOKOIH.Aborted, -1, -1, out GLGNFCLLIKL);
				}
				iFNKOGPEFBM = _003Crejected_003E5__3 & flag;
				if (_003Crejected_003E5__3)
				{
					gLGNFCLLIKL = (flag ? string.Empty : GLGNFCLLIKL);
				}
				else
				{
					gLGNFCLLIKL = "跳过没有被拒,演出被跳掉了";
				}
				debugDarKovCutsceneTool.LIPKEHPIPDP("禁跳过:跳过被拒后可中止", iFNKOGPEFBM, gLGNFCLLIKL);
				_003C_003E2__current = new WaitForSecondsRealtime(0.5f);
				_003C_003E1__state = 4;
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
	private sealed class JGDKKOAHCLM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DebugDarKovCutsceneTool _003C_003E4__this;

		private MADPHEKFNMM _003Csys_003E5__2;

		private float _003Cwaited_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 6;
				/*Error near IL_0003: Unknown opcode: 0xAF*/;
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
				_ = 6;
				/*Error near IL_0003: Unknown opcode: 0xAF*/;
			}
		}

		[DebuggerHidden]
		public JGDKKOAHCLM(int _003C_003E1__state)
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
			DebugDarKovCutsceneTool debugDarKovCutsceneTool = _003C_003E4__this;
			string GLGNFCLLIKL;
			bool iFNKOGPEFBM;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003Csys_003E5__2 = MADPHEKFNMM.IMEHFOJFKKB;
				if (_003Csys_003E5__2 == null)
				{
					debugDarKovCutsceneTool.LIPKEHPIPDP("外部中止", IFNKOGPEFBM: false, "局外无演出系统");
					return false;
				}
				debugDarKovCutsceneTool.LBHOMADOMJC = false;
				MNEBNGBPJIN FJOHFBDLKDH = new MNEBNGBPJIN
				{
					BBMEMCDLKCO = 900003u,
					DGFNHEKFACP = true,
					IMGJCKONECM = null
				};
				_003Csys_003E5__2.PADJHECFOCO(in FJOHFBDLKDH, debugDarKovCutsceneTool.DBEJBCDDBJO);
				_003C_003E2__current = new WaitForSecondsRealtime(1f);
				_003C_003E1__state = 1;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
				_003Csys_003E5__2.CMDIPCEEPHO(HPJBDJAJMHL.External);
				_003Cwaited_003E5__3 = 0f;
				goto IL_00fc;
			case 2:
				_003C_003E1__state = -1;
				_003Cwaited_003E5__3 += Time.unscaledDeltaTime;
				goto IL_00fc;
			case 3:
				{
					_003C_003E1__state = -1;
					return false;
				}
				IL_00fc:
				if (!debugDarKovCutsceneTool.LBHOMADOMJC && _003Cwaited_003E5__3 < 5f)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				GLGNFCLLIKL = "中止后 5 秒未收场";
				iFNKOGPEFBM = false;
				if (debugDarKovCutsceneTool.LBHOMADOMJC)
				{
					iFNKOGPEFBM = debugDarKovCutsceneTool.BJPINIHJIBF(_003Csys_003E5__2, IHNJFIOKOIH.Aborted, -1, -1, out GLGNFCLLIKL);
				}
				debugDarKovCutsceneTool.LIPKEHPIPDP("外部中止收场干净", iFNKOGPEFBM, GLGNFCLLIKL);
				_003C_003E2__current = new WaitForSecondsRealtime(0.5f);
				_003C_003E1__state = 3;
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
	private sealed class PCPONINHNGI
	{
		public List<string> received;

		public PCPONINHNGI()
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

		internal void KOMNHBFLKGC(string signal)
		{
			received.Add(signal);
		}
	}

	[CompilerGenerated]
	private sealed class GEDBJOPLMJB : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DebugDarKovCutsceneTool _003C_003E4__this;

		private PCPONINHNGI _003C_003E8__1;

		private MADPHEKFNMM _003Csys_003E5__2;

		private Action<string> _003Chandler_003E5__3;

		private float _003Cwaited_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0003: Unknown opcode: 0xAF*/;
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
				/*Error near IL_0003: Unknown opcode: 0xAF*/;
			}
		}

		[DebuggerHidden]
		public GEDBJOPLMJB(int _003C_003E1__state)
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
			DebugDarKovCutsceneTool debugDarKovCutsceneTool = _003C_003E4__this;
			bool flag;
			bool flag2;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003C_003E8__1 = new PCPONINHNGI();
				_003Csys_003E5__2 = MADPHEKFNMM.IMEHFOJFKKB;
				if (_003Csys_003E5__2 == null)
				{
					debugDarKovCutsceneTool.LIPKEHPIPDP("信号埋点", IFNKOGPEFBM: false, "局外无演出系统");
					return false;
				}
				_003C_003E8__1.received = new List<string>();
				_003Chandler_003E5__3 = (string signal) =>
				{
					_003C_003E8__1.received.Add(signal);
				};
				_003Csys_003E5__2.HJGMCKLGAOD += _003Chandler_003E5__3;
				debugDarKovCutsceneTool.LBHOMADOMJC = false;
				MNEBNGBPJIN FJOHFBDLKDH = new MNEBNGBPJIN
				{
					BBMEMCDLKCO = 900005u,
					DGFNHEKFACP = true,
					IMGJCKONECM = null
				};
				_003Csys_003E5__2.PADJHECFOCO(in FJOHFBDLKDH, debugDarKovCutsceneTool.DBEJBCDDBJO);
				_003Cwaited_003E5__4 = 0f;
				goto IL_010f;
			}
			case 1:
				_003C_003E1__state = -1;
				_003Cwaited_003E5__4 += Time.unscaledDeltaTime;
				goto IL_010f;
			case 2:
				{
					_003C_003E1__state = -1;
					return false;
				}
				IL_010f:
				if (!debugDarKovCutsceneTool.LBHOMADOMJC && _003Cwaited_003E5__4 < 45f)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				_003Csys_003E5__2.HJGMCKLGAOD -= _003Chandler_003E5__3;
				flag = _003C_003E8__1.received.Contains("cutscene.test.start");
				flag2 = _003C_003E8__1.received.Contains("cutscene.test.end");
				debugDarKovCutsceneTool.LIPKEHPIPDP("信号埋点首尾必达", debugDarKovCutsceneTool.LBHOMADOMJC & flag & flag2, "收到 " + _003C_003E8__1.received.Count + " 条, start=" + flag.ToString() + " end=" + flag2.ToString());
				_003C_003E2__current = new WaitForSecondsRealtime(0.5f);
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
	private sealed class CHCHLJIKGPJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DebugDarKovCutsceneTool _003C_003E4__this;

		private MADPHEKFNMM _003Csys_003E5__2;

		private bool _003Cfrozen_003E5__3;

		private float _003Cwaited_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: ldloc 3 (out-of-bounds)*/;
				/*Error near IL_0003: Unknown opcode: 0xAF*/;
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
				/*Error near IL_0002: ldloc 3 (out-of-bounds)*/;
				/*Error near IL_0003: Unknown opcode: 0xAF*/;
			}
		}

		[DebuggerHidden]
		public CHCHLJIKGPJ(int _003C_003E1__state)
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
			DebugDarKovCutsceneTool debugDarKovCutsceneTool = _003C_003E4__this;
			bool flag;
			string GLGNFCLLIKL;
			bool iFNKOGPEFBM;
			string gLGNFCLLIKL;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Csys_003E5__2 = MADPHEKFNMM.IMEHFOJFKKB;
				if (_003Csys_003E5__2 == null)
				{
					debugDarKovCutsceneTool.LIPKEHPIPDP("时停下推进", IFNKOGPEFBM: false, "局外无演出系统");
					return false;
				}
				ANONFFFAHIH.KNENHEMPCIB(CBDAOOCJGCJ.Debug);
				_003C_003E2__current = new WaitForSecondsRealtime(0.3f);
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				_003Cfrozen_003E5__3 = ANONFFFAHIH.EJCBMNDMHIE;
				debugDarKovCutsceneTool.LBHOMADOMJC = false;
				MNEBNGBPJIN FJOHFBDLKDH = new MNEBNGBPJIN
				{
					BBMEMCDLKCO = 900001u,
					DGFNHEKFACP = true,
					IMGJCKONECM = null
				};
				_003Csys_003E5__2.PADJHECFOCO(in FJOHFBDLKDH, debugDarKovCutsceneTool.DBEJBCDDBJO);
				_003Cwaited_003E5__4 = 0f;
				goto IL_0105;
			}
			case 2:
				_003C_003E1__state = -1;
				_003Cwaited_003E5__4 += Time.unscaledDeltaTime;
				goto IL_0105;
			case 3:
				_003C_003E1__state = -1;
				flag = debugDarKovCutsceneTool.BJPINIHJIBF(_003Csys_003E5__2, IHNJFIOKOIH.Completed, -1, -1, out GLGNFCLLIKL);
				goto IL_0166;
			case 4:
				{
					_003C_003E1__state = -1;
					return false;
				}
				IL_0105:
				if (!debugDarKovCutsceneTool.LBHOMADOMJC && _003Cwaited_003E5__4 < 15f)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				ANONFFFAHIH.GCOIBHGFMOC(CBDAOOCJGCJ.Debug);
				GLGNFCLLIKL = "时停中演出没能结束";
				flag = false;
				if (debugDarKovCutsceneTool.LBHOMADOMJC)
				{
					_003C_003E2__current = debugDarKovCutsceneTool.BLALKONEFNH(_003Csys_003E5__2);
					_003C_003E1__state = 3;
					return true;
				}
				goto IL_0166;
				IL_0166:
				iFNKOGPEFBM = _003Cfrozen_003E5__3 & flag;
				if (_003Cfrozen_003E5__3)
				{
					gLGNFCLLIKL = (flag ? string.Empty : GLGNFCLLIKL);
				}
				else
				{
					gLGNFCLLIKL = "时停未生效,该用例前提不成立";
				}
				debugDarKovCutsceneTool.LIPKEHPIPDP("时停下演出照常播完", iFNKOGPEFBM, gLGNFCLLIKL);
				_003C_003E2__current = new WaitForSecondsRealtime(0.5f);
				_003C_003E1__state = 4;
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
	private sealed class FNPNEIFKHDL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DebugDarKovCutsceneTool _003C_003E4__this;

		private JAMOCAFPCMF _003CcaseRunner_003E5__2;

		private float _003Cwaited_003E5__3;

		private bool _003CfirstPlayed_003E5__4;

		private float _003CwaitedSecond_003E5__5;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarga 175 (out-of-bounds)*/)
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
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarga 175 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public FNPNEIFKHDL(int _003C_003E1__state)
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
			DebugDarKovCutsceneTool debugDarKovCutsceneTool = _003C_003E4__this;
			bool flag;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				if (MADPHEKFNMM.IMEHFOJFKKB == null)
				{
					debugDarKovCutsceneTool.LIPKEHPIPDP("编排记账", IFNKOGPEFBM: false, "局外无演出系统");
					return false;
				}
				_003CcaseRunner_003E5__2 = new JAMOCAFPCMF(new DMKPIGEOJHI());
				debugDarKovCutsceneTool.LEAMDCBDJGF.KGMHJINBNED();
				_003CcaseRunner_003E5__2.ODGCIDHODOG(debugDarKovCutsceneTool.LEAMDCBDJGF);
				DarKovLevelFlowData darKovLevelFlowData = new DarKovLevelFlowData
				{
					flowId = 999009u,
					flowName = "case"
				};
				darKovLevelFlowData.stops.Add(new DarKovLevelStopData
				{
					mapId = 901u,
					openingCutsceneId = 900001u,
					onlyFirstTime = true,
					canSkip = true
				});
				_003CcaseRunner_003E5__2.MHGHPJNGJJK(darKovLevelFlowData, debugDarKovCutsceneTool.LEAMDCBDJGF, debugDarKovCutsceneTool.LEAMDCBDJGF);
				debugDarKovCutsceneTool.LBHOMADOMJC = false;
				_003CcaseRunner_003E5__2.EOKPEDGDFEN(debugDarKovCutsceneTool.DBEJBCDDBJO);
				_003Cwaited_003E5__3 = 0f;
				goto IL_012f;
			}
			case 1:
				_003C_003E1__state = -1;
				_003Cwaited_003E5__3 += Time.unscaledDeltaTime;
				goto IL_012f;
			case 2:
				_003C_003E1__state = -1;
				_003CwaitedSecond_003E5__5 += Time.unscaledDeltaTime;
				goto IL_01b7;
			case 3:
				{
					_003C_003E1__state = -1;
					return false;
				}
				IL_01b7:
				if (!debugDarKovCutsceneTool.LBHOMADOMJC && _003CwaitedSecond_003E5__5 < 5f)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				flag = debugDarKovCutsceneTool.LBHOMADOMJC && debugDarKovCutsceneTool.ODDOBEMEHFM.MAAHNFPPCKM == IHNJFIOKOIH.Skipped;
				_003CcaseRunner_003E5__2.LBABNBMEFHP();
				debugDarKovCutsceneTool.LIPKEHPIPDP("编排记账:首播记账二次跳过", _003CfirstPlayed_003E5__4 & flag, "首播完成=" + _003CfirstPlayed_003E5__4 + " 二次跳过=" + flag);
				_003C_003E2__current = new WaitForSecondsRealtime(0.5f);
				_003C_003E1__state = 3;
				return true;
				IL_012f:
				if (!debugDarKovCutsceneTool.LBHOMADOMJC && _003Cwaited_003E5__3 < 15f)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				_003CfirstPlayed_003E5__4 = debugDarKovCutsceneTool.LBHOMADOMJC && debugDarKovCutsceneTool.ODDOBEMEHFM.MAAHNFPPCKM == IHNJFIOKOIH.Completed;
				debugDarKovCutsceneTool.LBHOMADOMJC = false;
				_003CcaseRunner_003E5__2.EOKPEDGDFEN(debugDarKovCutsceneTool.DBEJBCDDBJO);
				_003CwaitedSecond_003E5__5 = 0f;
				goto IL_01b7;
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
	private sealed class MGJDJKNJEOH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DebugDarKovCutsceneTool _003C_003E4__this;

		private MADPHEKFNMM _003Csys_003E5__2;

		private float _003CstartAt_003E5__3;

		private float _003Cwaited_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (double)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xAF*/;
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
				_ = (double)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xAF*/;
			}
		}

		[DebuggerHidden]
		public MGJDJKNJEOH(int _003C_003E1__state)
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
			DebugDarKovCutsceneTool debugDarKovCutsceneTool = _003C_003E4__this;
			float num2;
			string GLGNFCLLIKL;
			bool flag;
			bool flag2;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003Csys_003E5__2 = MADPHEKFNMM.IMEHFOJFKKB;
				if (_003Csys_003E5__2 == null)
				{
					debugDarKovCutsceneTool.LIPKEHPIPDP("剧情错误路径", IFNKOGPEFBM: false, "局外无演出系统");
					return false;
				}
				_003CstartAt_003E5__3 = Time.realtimeSinceStartup;
				debugDarKovCutsceneTool.LBHOMADOMJC = false;
				MNEBNGBPJIN FJOHFBDLKDH = new MNEBNGBPJIN
				{
					BBMEMCDLKCO = 900009u,
					DGFNHEKFACP = true,
					IMGJCKONECM = null
				};
				_003Csys_003E5__2.PADJHECFOCO(in FJOHFBDLKDH, debugDarKovCutsceneTool.DBEJBCDDBJO);
				_003Cwaited_003E5__4 = 0f;
				goto IL_00d7;
			}
			case 1:
				_003C_003E1__state = -1;
				_003Cwaited_003E5__4 += Time.unscaledDeltaTime;
				goto IL_00d7;
			case 2:
				{
					_003C_003E1__state = -1;
					return false;
				}
				IL_00d7:
				if (!debugDarKovCutsceneTool.LBHOMADOMJC && _003Cwaited_003E5__4 < 15f)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				num2 = Time.realtimeSinceStartup - _003CstartAt_003E5__3;
				GLGNFCLLIKL = "15 秒未收场";
				flag = false;
				if (debugDarKovCutsceneTool.LBHOMADOMJC)
				{
					flag = debugDarKovCutsceneTool.BJPINIHJIBF(_003Csys_003E5__2, IHNJFIOKOIH.Completed, -1, -1, out GLGNFCLLIKL);
				}
				flag2 = num2 < 8f;
				debugDarKovCutsceneTool.LIPKEHPIPDP("剧情错误路径即刻收场", flag & flag2, "耗时 " + num2.ToString("F1") + "s" + (flag ? string.Empty : ("; " + GLGNFCLLIKL)));
				_003C_003E2__current = new WaitForSecondsRealtime(0.5f);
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
	private sealed class BGLOJNHPJAA : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MADPHEKFNMM sys;

		private float _003Cwaited_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid field token*/;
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
				/*Error near IL_0002: Invalid field token*/;
			}
		}

		[DebuggerHidden]
		public BGLOJNHPJAA(int _003C_003E1__state)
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
				_003Cwaited_003E5__2 = 0f;
				break;
			case 1:
				_003C_003E1__state = -1;
				_003Cwaited_003E5__2 += Time.unscaledDeltaTime;
				break;
			}
			if (!sys.EMLBADKLGKB && _003Cwaited_003E5__2 < 1f)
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

	private const string OKJPHLBLAMI = "一、播放";

	private const string NGHHBEKGBID = "二、运行状态";

	private const string OOBDFGMBLJN = "三、终态快照验收";

	private const string GCINKEFKAOF = "四、恢复与自救";

	private const string LCIBLCBCJBG = "五、接管与黑幕(手动)";

	private const string OLOPOFJFEKP = "六、用例跑批(局内)";

	private const string DMPGPNAGIMB = "失败:局外无演出系统";

	public uint cutsceneId;

	[JDIMOFDFJIA]
	public string selectedInfo = "-";

	public bool canSkip = true;

	public HPJBDJAJMHL abortSource;

	public bool autoRefresh = true;

	public float refreshInterval = 0.25f;

	public string statusText = "点\"刷新状态\"查看";

	public string lastOperation = "-";

	public string lastResult = "-";

	public string baselineText = "尚未录制快照";

	public string diffText = "-";

	public float fadeSeconds = 0.5f;

	public string caseReport = "点\"跑全部局内用例\"开始。期间不要操作面板。";

	private readonly StringBuilder LEKOACBCJOE = new StringBuilder(1024);

	private readonly JKJNPNMHMAL FBMINDPPIFJ = new JKJNPNMHMAL();

	private readonly AGCAGFEIJEG KFNIDDMCNMK = new AGCAGFEIJEG();

	private readonly AGCAGFEIJEG IAOGLLPHLGP = new AGCAGFEIJEG();

	private readonly EMNMMAGELMB LEAMDCBDJGF = new EMNMMAGELMB();

	private uint JKKDAJJIANE;

	private bool HFNGDFFNFPB;

	private float BPHIIJKBFCD;

	private List<OKDLKNJNPJL> POEEIJICKCL;

	private ValueDropdownList<uint> HKEEPHEAEFP;

	private Coroutine MGAKKHAHGAA;

	public float pauseStepSeconds = 0.033f;

	private bool BEAOLGECKPA;

	private bool LBHOMADOMJC;

	private KAJAAOODPAK ODDOBEMEHFM;

	private int DPEGHAOBHGP;

	private readonly StringBuilder OJBBFMEBICD = new StringBuilder(1024);

	private void OBNHEEPJKIL()
	{
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM == null)
		{
			lastOperation = "失败:局外无演出系统";
			return;
		}
		mADPHEKFNMM.DEKDPDMLLGF(0f);
		lastOperation = "黑幕立即清除";
	}

	[IteratorStateMachine(typeof(MGJDJKNJEOH))]
	private IEnumerator MNCBHEANFNO()
	{
		//yield-return decompiler failed: Could not find currentField
		return new MGJDJKNJEOH(0)
		{
			_003C_003E4__this = this
		};
	}

	private void AIIKDNKLJIF()
	{
		if (!BEAOLGECKPA && MADPHEKFNMM.IMEHFOJFKKB != null)
		{
			StartCoroutine(JGGMAGHENLB());
		}
	}

	private void HAOGCFADCPI()
	{
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM == null)
		{
			lastOperation = "失败:局外无演出系统";
			return;
		}
		mADPHEKFNMM.JMFEDLNECDO(FMKJNONMHDE.Hud);
		lastOperation = "释放主界面位";
		OJHGAFLCGFF();
	}

	private void DDBNNFBOOOH()
	{
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM == null)
		{
			lastOperation = "失败:局外无演出系统";
			return;
		}
		mADPHEKFNMM.GCMBALLGABB(FMKJNONMHDE.Hud);
		lastOperation = "取回主界面位";
		OJHGAFLCGFF();
	}

	private void MHHAELMJBHD(MADPHEKFNMM JEHJMALFIAP)
	{
		LEKOACBCJOE.Append("[执行器] ");
		OFKOAKFOKKD oFKOAKFOKKD = JEHJMALFIAP.EPMGGJIIBHF;
		if (oFKOAKFOKKD == null)
		{
			LEKOACBCJOE.Append("无演出在播 id=").Append(JEHJMALFIAP.LMCOHIDCKJK);
			LEKOACBCJOE.Append('\n');
			return;
		}
		LEKOACBCJOE.Append(oFKOAKFOKKD.KBDOGMLBANG());
		LEKOACBCJOE.Append(" 进度=").Append(oFKOAKFOKKD.BEECOFBHHJL.ToString("F2"));
		LEKOACBCJOE.Append(" 可跳过=").Append(oFKOAKFOKKD.DGFNHEKFACP);
		LEKOACBCJOE.Append(" 时间轴 t=").Append(oFKOAKFOKKD.EIFCJHCHMBO.ToString("F2"));
		if (oFKOAKFOKKD.GABIINNFGKN)
		{
			LEKOACBCJOE.Append("(暂停中)");
		}
		LEKOACBCJOE.Append('\n');
	}

	private void JIFALNCMGLH(KAJAAOODPAK PLDNADKNAIA)
	{
		LEKOACBCJOE.Clear();
		LEKOACBCJOE.Append("id=").Append(PLDNADKNAIA.BBMEMCDLKCO);
		LEKOACBCJOE.Append(" 原因=").Append(PLDNADKNAIA.MAAHNFPPCKM.ToString());
		LEKOACBCJOE.Append(" 耗时=").Append(PLDNADKNAIA.EIDGGGEBAME.ToString("F2")).Append('s');
		if (!string.IsNullOrEmpty(PLDNADKNAIA.HCACLDKOOCC))
		{
			LEKOACBCJOE.Append(" err=").Append(PLDNADKNAIA.HCACLDKOOCC);
		}
		lastResult = LEKOACBCJOE.ToString();
	}

	[IteratorStateMachine(typeof(BGLOJNHPJAA))]
	private IEnumerator BLALKONEFNH(MADPHEKFNMM JEHJMALFIAP)
	{
		//yield-return decompiler failed: Could not find currentField
		return new BGLOJNHPJAA(0)
		{
			sys = JEHJMALFIAP
		};
	}

	private void FBCMMKAHJHH()
	{
		if (MGAKKHAHGAA == null)
		{
			lastOperation = "连播未在进行";
			return;
		}
		StopCoroutine(MGAKKHAHGAA);
		MGAKKHAHGAA = null;
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM != null && mADPHEKFNMM.GCKEKIHDCJN)
		{
			mADPHEKFNMM.CMDIPCEEPHO(abortSource);
		}
		lastOperation = "连播已停止";
		OJHGAFLCGFF();
	}

	private void KMMJLNLLLLO()
	{
		POEEIJICKCL = new List<OKDLKNJNPJL>();
		HKEEPHEAEFP = null;
		if (POEEIJICKCL.Count > 0 && GNGFBGCMNIG(cutsceneId) == null)
		{
			cutsceneId = POEEIJICKCL.get_Item(0).IHCHOJFOAAJ;
		}
		FIMFMMJHHDJ();
	}

	[IteratorStateMachine(typeof(FKADCACJCNL))]
	private IEnumerator JBFLMFKAAOB()
	{
		//yield-return decompiler failed: Could not find currentField
		return new FKADCACJCNL(0)
		{
			_003C_003E4__this = this
		};
	}

	private void JFDGPGHLCKL()
	{
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM == null)
		{
			lastOperation = "失败:局外无演出系统";
			return;
		}
		mADPHEKFNMM.HODFOHABHAM(0f, fadeSeconds);
		lastOperation = "淡出黑幕";
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	private void MINKILANODD()
	{
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM == null)
		{
			lastOperation = "失败:局外无演出系统";
			return;
		}
		uint num = JMGOLJBGOIG();
		if (num == 0)
		{
			lastOperation = "失败:还没播过任何演出,先播一次所选演出";
			return;
		}
		mADPHEKFNMM.HGDALGEFPNM();
		LLCFHNLCHIG(num, (JKKDAJJIANE == num) ? HFNGDFFNFPB : canSkip, "清缓存后重播");
	}

	private void NKLJNENCDHB()
	{
		uint num = JMGOLJBGOIG();
		if (num == 0)
		{
			lastOperation = "失败:还没播过任何演出,先播一次所选演出";
		}
		else
		{
			LLCFHNLCHIG(num, (JKKDAJJIANE == num) ? HFNGDFFNFPB : canSkip, "原地重播");
		}
	}

	private void Update()
	{
		if (autoRefresh)
		{
			BPHIIJKBFCD += Time.unscaledDeltaTime;
			float num = Mathf.Max(0.25f, refreshInterval);
			if (!(BPHIIJKBFCD < num))
			{
				BPHIIJKBFCD = 0f;
				OJHGAFLCGFF();
			}
		}
	}

	private OKDLKNJNPJL GNGFBGCMNIG(uint IHCHOJFOAAJ)
	{
		if (POEEIJICKCL == null)
		{
			return null;
		}
		for (int i = 0; i < POEEIJICKCL.Count; i++)
		{
			if (POEEIJICKCL.get_Item(i).IHCHOJFOAAJ == IHCHOJFOAAJ)
			{
				return POEEIJICKCL.get_Item(i);
			}
		}
		return null;
	}

	private void NBJOAGPFDNA()
	{
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM == null)
		{
			lastOperation = "失败:局外无演出系统";
			return;
		}
		if (!mADPHEKFNMM.GABIINNFGKN)
		{
			lastOperation = "失败:仅暂停态可步进,先点\"暂停/继续\"";
			return;
		}
		mADPHEKFNMM.DNGKFEIIPPF(pauseStepSeconds);
		OFKOAKFOKKD oFKOAKFOKKD = mADPHEKFNMM.EPMGGJIIBHF;
		lastOperation = "已步进 " + pauseStepSeconds.ToString("F3") + "s,时间轴 t=" + ((oFKOAKFOKKD != null) ? oFKOAKFOKKD.EIFCJHCHMBO.ToString("F2") : "已收场");
		OJHGAFLCGFF();
	}

	private void IJEGDFLNCFH()
	{
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM == null)
		{
			lastOperation = "失败:局外无演出系统";
			return;
		}
		if (!mADPHEKFNMM.GCKEKIHDCJN)
		{
			lastOperation = "没有演出在播";
			return;
		}
		mADPHEKFNMM.CMDIPCEEPHO(abortSource);
		lastOperation = string.Concat("已按 ", abortSource, " 中止");
		OJHGAFLCGFF();
	}

	private void FIMFMMJHHDJ()
	{
		OKDLKNJNPJL oKDLKNJNPJL = GNGFBGCMNIG(cutsceneId);
		selectedInfo = ((oKDLKNJNPJL != null) ? oKDLKNJNPJL.KNKJMHBELEA : ("编号 " + cutsceneId + " 不在目录里"));
	}

	[IteratorStateMachine(typeof(FNPNEIFKHDL))]
	private IEnumerator AKEOAGPGOCF()
	{
		//yield-return decompiler failed: Could not find currentField
		return new FNPNEIFKHDL(0)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(KGFLGPHMFPC))]
	private IEnumerator BGMEJCLKOKI()
	{
		//yield-return decompiler failed: Could not find currentField
		return new KGFLGPHMFPC(0)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(FDLHMNMGDJK))]
	private IEnumerator JGGMAGHENLB()
	{
		//yield-return decompiler failed: Could not find currentField
		return new FDLHMNMGDJK(0)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(OLLFNANHLJB))]
	private IEnumerator FMPPFJFIFAJ(int NMLOGDNDIPP)
	{
		//yield-return decompiler failed: Could not find currentField
		return new OLLFNANHLJB(0)
		{
			_003C_003E4__this = this,
			scenario = NMLOGDNDIPP
		};
	}

	[IteratorStateMachine(typeof(EPCBFCFIBAA))]
	private IEnumerator JHGKGKOFGIG()
	{
		//yield-return decompiler failed: Could not find currentField
		return new EPCBFCFIBAA(0)
		{
			_003C_003E4__this = this
		};
	}

	private void LLCFHNLCHIG(uint IHCHOJFOAAJ, bool NIPAFJAKPOJ, string LCHEENAAGGA)
	{
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM == null)
		{
			lastOperation = "失败:局外无演出系统";
			return;
		}
		if (IHCHOJFOAAJ == 0)
		{
			lastOperation = "失败:演出编号为 0";
			return;
		}
		FBMINDPPIFJ.NIJCKENBIHJ();
		JKKDAJJIANE = IHCHOJFOAAJ;
		HFNGDFFNFPB = NIPAFJAKPOJ;
		lastResult = "播放中...";
		MNEBNGBPJIN FJOHFBDLKDH = new MNEBNGBPJIN
		{
			BBMEMCDLKCO = IHCHOJFOAAJ,
			DGFNHEKFACP = NIPAFJAKPOJ,
			IMGJCKONECM = null
		};
		mADPHEKFNMM.PADJHECFOCO(in FJOHFBDLKDH, JIFALNCMGLH);
		FBMINDPPIFJ.CGDNPJJCJBK(mADPHEKFNMM);
		lastOperation = LCHEENAAGGA + " id=" + IHCHOJFOAAJ + " 可跳过=" + NIPAFJAKPOJ.ToString();
		OJHGAFLCGFF();
	}

	private void EMHJEMOBMEG()
	{
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM == null)
		{
			lastOperation = "失败:局外无演出系统";
			return;
		}
		bool flag = mADPHEKFNMM.GBMPFCJKPDP();
		lastOperation = (flag ? "巡检:发现残留并已归还" : "巡检:无残留");
		OJHGAFLCGFF();
	}

	private void MGCNAAPIDBP()
	{
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM == null)
		{
			lastOperation = "失败:局外无演出系统";
			return;
		}
		if (!IAOGLLPHLGP.HBMCALPKHKA(mADPHEKFNMM, FBMINDPPIFJ))
		{
			lastOperation = "抓取当前状态失败";
			return;
		}
		LEKOACBCJOE.Clear();
		int num = IAOGLLPHLGP.DKOHKGJGLEF(KFNIDDMCNMK, LEKOACBCJOE);
		diffText = LEKOACBCJOE.ToString();
		if (num < 0)
		{
			lastOperation = "比对未执行:缺基准快照";
		}
		else
		{
			lastOperation = ((num == 0) ? "比对通过:零差异" : ("比对不通过:差异 " + num + " 条"));
		}
	}

	private void EPCHKIFMMMO()
	{
		KMMJLNLLLLO();
		lastOperation = "已重扫目录,共 " + ((POEEIJICKCL != null) ? POEEIJICKCL.Count : 0) + " 段";
	}

	private void LIPKEHPIPDP(string NNEPJJMJJNK, bool IFNKOGPEFBM, string GLGNFCLLIKL)
	{
		if (!IFNKOGPEFBM)
		{
			DPEGHAOBHGP++;
		}
		OJBBFMEBICD.Append(IFNKOGPEFBM ? "[通过] " : "[失败] ").Append(NNEPJJMJJNK);
		if (!string.IsNullOrEmpty(GLGNFCLLIKL))
		{
			OJBBFMEBICD.Append("  ").Append(GLGNFCLLIKL);
		}
		OJBBFMEBICD.Append('\n');
		caseReport = OJBBFMEBICD.ToString();
	}

	[IteratorStateMachine(typeof(JGDKKOAHCLM))]
	private IEnumerator EHGGGOELAEG()
	{
		//yield-return decompiler failed: Could not find currentField
		return new JGDKKOAHCLM(0)
		{
			_003C_003E4__this = this
		};
	}

	private ValueDropdownList<uint> PPKJENFCBDK()
	{
		if (POEEIJICKCL == null)
		{
			KMMJLNLLLLO();
		}
		if (HKEEPHEAEFP != null)
		{
			return HKEEPHEAEFP;
		}
		HKEEPHEAEFP = new ValueDropdownList<uint>();
		for (int i = 0; i < POEEIJICKCL.Count; i++)
		{
			HKEEPHEAEFP.Add(POEEIJICKCL.get_Item(i).NKBLLIDEIHL, POEEIJICKCL.get_Item(i).IHCHOJFOAAJ);
		}
		if (HKEEPHEAEFP.Count == 0)
		{
			HKEEPHEAEFP.Add("目录为空或真机环境,展开后直接改数值", cutsceneId);
		}
		return HKEEPHEAEFP;
	}

	public override string NFOHNMBCPAM()
	{
		return "演出运行时测试";
	}

	private void NHCNPHHFMAH()
	{
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM == null)
		{
			lastOperation = "失败:局外无演出系统";
			return;
		}
		if (!KFNIDDMCNMK.HBMCALPKHKA(mADPHEKFNMM, FBMINDPPIFJ))
		{
			lastOperation = "录制失败";
			return;
		}
		LEKOACBCJOE.Clear();
		KFNIDDMCNMK.EFEFPEOJNDN(LEKOACBCJOE);
		baselineText = LEKOACBCJOE.ToString();
		lastOperation = "已录制基准快照,演员 " + FBMINDPPIFJ.PLOJGEPEHHL + " 名";
	}

	private void INNAPHHKOHL(MADPHEKFNMM JEHJMALFIAP)
	{
		LEKOACBCJOE.Append("[剧情等待器] ");
		NACICFNIJMH nACICFNIJMH = JEHJMALFIAP.PEGMPOECNFA;
		LEKOACBCJOE.Append((nACICFNIJMH != null) ? nACICFNIJMH.KBDOGMLBANG() : "无等待器");
		LEKOACBCJOE.Append('\n');
	}

	private void DFDGLBKDCCA()
	{
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM == null)
		{
			lastOperation = "失败:局外无演出系统";
			return;
		}
		mADPHEKFNMM.GDJFKOEJAHC();
		lastOperation = "归还全部";
		OJHGAFLCGFF();
	}

	private void JFLDFAGJPFC()
	{
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM == null)
		{
			LIPKEHPIPDP("手动接管", IFNKOGPEFBM: false, "局外无演出系统");
			return;
		}
		mADPHEKFNMM.EMCNHEBDBNI(FMKJNONMHDE.Hud | FMKJNONMHDE.PlayerInput | FMKJNONMHDE.Crosshair | FMKJNONMHDE.MoveBypass);
		bool flag = mADPHEKFNMM.CPHCKPEJOIO;
		bool flag2 = !mADPHEKFNMM.GBMPFCJKPDP();
		bool flag3 = mADPHEKFNMM.CPHCKPEJOIO;
		mADPHEKFNMM.GDJFKOEJAHC();
		bool flag4 = !mADPHEKFNMM.CPHCKPEJOIO;
		LIPKEHPIPDP("手动接管:登记/巡检不误伤/归还", flag & flag2 & flag3 & flag4, "登记=" + flag + " 巡检误收=" + !flag2 + " 归还=" + flag4);
	}

	private void OBGFHNHMAKN()
	{
		LLCFHNLCHIG(cutsceneId, canSkip, "播放所选");
	}

	private void KHHEPMLBDCO(MADPHEKFNMM JEHJMALFIAP)
	{
		LEKOACBCJOE.Append("[接管] ").Append(JEHJMALFIAP.KBDOGMLBANG()).Append('\n');
	}

	private void BGKNNGICKDE()
	{
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM == null)
		{
			lastOperation = "失败:局外无演出系统";
			return;
		}
		OFKOAKFOKKD oFKOAKFOKKD = mADPHEKFNMM.EPMGGJIIBHF;
		if (oFKOAKFOKKD == null)
		{
			lastOperation = "没有演出在播,先起播一段再触发";
			return;
		}
		float gBCDHGCNHLD = 301f;
		oFKOAKFOKKD.OOJNFIDNMJJ(gBCDHGCNHLD);
		lastOperation = "已把墙钟起点前拨 " + gBCDHGCNHLD.ToString("F0") + "s,下一帧应判超时收场";
		OJHGAFLCGFF();
	}

	private bool BJPINIHJIBF(MADPHEKFNMM JEHJMALFIAP, IHNJFIOKOIH JJGGKLDDBJN, int BGADEOMNPFA, int KMGKJELGLBG, out string GLGNFCLLIKL)
	{
		List<string> list = new List<string>();
		if (ODDOBEMEHFM.MAAHNFPPCKM != JJGGKLDDBJN)
		{
			list.Add(string.Concat("原因 ", ODDOBEMEHFM.MAAHNFPPCKM, "(期望 ", JJGGKLDDBJN, ")"));
		}
		if (BGADEOMNPFA >= 0 && ODDOBEMEHFM.CPHCLHMGLEO != BGADEOMNPFA)
		{
			list.Add("演员失败 " + ODDOBEMEHFM.CPHCLHMGLEO + "(期望 " + BGADEOMNPFA + ")");
		}
		if (KMGKJELGLBG >= 0 && ODDOBEMEHFM.KMJOAHBFNNE != KMGKJELGLBG)
		{
			list.Add("标记失败 " + ODDOBEMEHFM.KMJOAHBFNNE + "(期望 " + KMGKJELGLBG + ")");
		}
		if (JEHJMALFIAP.CPHCKPEJOIO)
		{
			list.Add("接管未归还");
		}
		if (JEHJMALFIAP.ABAPIPHCEKF > 0.01f)
		{
			list.Add("黑幕未清 alpha=" + JEHJMALFIAP.ABAPIPHCEKF.ToString("F2"));
		}
		if (JEHJMALFIAP.GCKEKIHDCJN)
		{
			list.Add("执行器仍在播");
		}
		if (list.Count == 0)
		{
			GLGNFCLLIKL = "演员失败 " + ODDOBEMEHFM.CPHCLHMGLEO + " 标记失败 " + ODDOBEMEHFM.KMJOAHBFNNE + " 耗时 " + ODDOBEMEHFM.EIDGGGEBAME.ToString("F1") + "s";
			return true;
		}
		GLGNFCLLIKL = string.Join("; ", list.ToArray());
		return false;
	}

	private void DBEJBCDDBJO(KAJAAOODPAK PLDNADKNAIA)
	{
		LBHOMADOMJC = true;
		ODDOBEMEHFM = PLDNADKNAIA;
	}

	[IteratorStateMachine(typeof(DOLKCFDNPCF))]
	private IEnumerator MMDMFHMBGLO()
	{
		//yield-return decompiler failed: Could not find currentField
		return new DOLKCFDNPCF(0)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(GEDBJOPLMJB))]
	private IEnumerator IKEKBEAOBAK()
	{
		//yield-return decompiler failed: Could not find currentField
		return new GEDBJOPLMJB(0)
		{
			_003C_003E4__this = this
		};
	}

	private void BLOBALMLHGG()
	{
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM == null)
		{
			lastOperation = "失败:局外无演出系统";
			return;
		}
		mADPHEKFNMM.EMCNHEBDBNI(FMKJNONMHDE.Hud | FMKJNONMHDE.PlayerInput | FMKJNONMHDE.Crosshair | FMKJNONMHDE.MoveBypass);
		lastOperation = "接管全部";
		OJHGAFLCGFF();
	}

	private void OJHGAFLCGFF()
	{
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM == null)
		{
			statusText = "局外:演出系统不存在,本面板只在暗区局内工作";
			FBMINDPPIFJ.NIJCKENBIHJ();
			return;
		}
		FBMINDPPIFJ.CGDNPJJCJBK(mADPHEKFNMM);
		LEKOACBCJOE.Clear();
		MHHAELMJBHD(mADPHEKFNMM);
		KHHEPMLBDCO(mADPHEKFNMM);
		FPEEDCOKFKH(mADPHEKFNMM);
		CLGODMDJDKP(mADPHEKFNMM);
		INNAPHHKOHL(mADPHEKFNMM);
		AAPCJCANAHO();
		statusText = LEKOACBCJOE.ToString();
	}

	[IteratorStateMachine(typeof(KAMAGOBHAPG))]
	private IEnumerator BPMALPBMHFJ()
	{
		//yield-return decompiler failed: Could not find currentField
		return new KAMAGOBHAPG(0)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(JCHHNLNAJJH))]
	private IEnumerator FHDIJMMEDCC()
	{
		//yield-return decompiler failed: Could not find currentField
		return new JCHHNLNAJJH(0)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(HPLMICAEODL))]
	private IEnumerator GNFKDPIDCNA(string NNEPJJMJJNK, uint IHCHOJFOAAJ, float AMCHKJKKLGG, IHNJFIOKOIH JJGGKLDDBJN, int BGADEOMNPFA, int KMGKJELGLBG)
	{
		//yield-return decompiler failed: Could not find currentField
		return new HPLMICAEODL(0)
		{
			_003C_003E4__this = this,
			caseName = NNEPJJMJJNK,
			id = IHCHOJFOAAJ,
			skipAt = AMCHKJKKLGG,
			expectReason = JJGGKLDDBJN,
			expectCast = BGADEOMNPFA,
			expectMark = KMGKJELGLBG
		};
	}

	private void FPEEDCOKFKH(MADPHEKFNMM JEHJMALFIAP)
	{
		LEKOACBCJOE.Append("[黑幕] alpha=").Append(JEHJMALFIAP.ABAPIPHCEKF.ToString("F2"));
		LEKOACBCJOE.Append(" 过渡结束=").Append(JEHJMALFIAP.EMLBADKLGKB);
		LEKOACBCJOE.Append('\n');
	}

	private uint JMGOLJBGOIG()
	{
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM != null && mADPHEKFNMM.LMCOHIDCKJK != 0)
		{
			return mADPHEKFNMM.LMCOHIDCKJK;
		}
		if (JKKDAJJIANE == 0)
		{
			return cutsceneId;
		}
		return JKKDAJJIANE;
	}

	[IteratorStateMachine(typeof(PIMADFHGGGP))]
	private IEnumerator DOMGELKEJMH()
	{
		//yield-return decompiler failed: Could not find currentField
		return new PIMADFHGGGP(0)
		{
			_003C_003E4__this = this
		};
	}

	private void CLGIGBJFFBF()
	{
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM == null)
		{
			lastOperation = "失败:局外无演出系统";
			return;
		}
		mADPHEKFNMM.GDJFKOEJAHC();
		mADPHEKFNMM.DEKDPDMLLGF(0f);
		lastOperation = "已强制归还接管并清黑幕";
		OJHGAFLCGFF();
	}

	private void EFLFNAMGCNP()
	{
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM == null)
		{
			lastOperation = "失败:局外无演出系统";
			return;
		}
		if (!mADPHEKFNMM.GCKEKIHDCJN)
		{
			lastOperation = "没有演出在播";
			return;
		}
		mADPHEKFNMM.IMCEAAIMCFL();
		lastOperation = "已请求跳过(不允许跳过的段会被拒)";
		OJHGAFLCGFF();
	}

	private void LNHPFPFEJKC()
	{
		if (POEEIJICKCL == null)
		{
			KMMJLNLLLLO();
		}
		if (POEEIJICKCL.Count == 0)
		{
			lastOperation = "目录里没扫到演出(真机不支持扫描)";
			return;
		}
		if (MGAKKHAHGAA != null)
		{
			StopCoroutine(MGAKKHAHGAA);
		}
		MGAKKHAHGAA = StartCoroutine(BPMALPBMHFJ());
	}

	[IteratorStateMachine(typeof(CHCHLJIKGPJ))]
	private IEnumerator EMJKNEMINGI()
	{
		//yield-return decompiler failed: Could not find currentField
		return new CHCHLJIKGPJ(0)
		{
			_003C_003E4__this = this
		};
	}

	private void CLGODMDJDKP(MADPHEKFNMM JEHJMALFIAP)
	{
		LEKOACBCJOE.Append("[相机] ");
		FADFKMOAJAG fADFKMOAJAG = JEHJMALFIAP.LFNEJHCPPCK;
		LEKOACBCJOE.Append((fADFKMOAJAG != null) ? fADFKMOAJAG.KBDOGMLBANG() : "无相机装置");
		LEKOACBCJOE.Append('\n');
	}

	private void ENFNEPEBGHE()
	{
		if (BEAOLGECKPA)
		{
			lastOperation = "跑批进行中,别重复点";
		}
		else if (MADPHEKFNMM.IMEHFOJFKKB == null)
		{
			lastOperation = "失败:局外无演出系统";
		}
		else
		{
			StartCoroutine(BGMEJCLKOKI());
		}
	}

	private void MPKIOALGDII()
	{
		KFNIDDMCNMK.NIJCKENBIHJ();
		IAOGLLPHLGP.NIJCKENBIHJ();
		FBMINDPPIFJ.NIJCKENBIHJ();
		baselineText = "尚未录制快照";
		diffText = "-";
		lastOperation = "已清空快照与演员名册";
	}

	private void EKPALGJNNIE()
	{
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM == null)
		{
			lastOperation = "失败:局外无演出系统";
			return;
		}
		mADPHEKFNMM.HODFOHABHAM(1f, fadeSeconds);
		lastOperation = "淡入黑幕";
	}

	private void AAPCJCANAHO()
	{
		JAMOCAFPCMF jAMOCAFPCMF = DMAIBPDOCDD.GAHKHDMPEMM?.FMJCAMCFCAI;
		LEKOACBCJOE.Append("[编排] 运行中=").Append(jAMOCAFPCMF?.PKDGPAJBEAC ?? false);
		LEKOACBCJOE.Append(" 当前站=").Append(jAMOCAFPCMF?.NPLAJJKJPOK ?? (-1));
		DarKovLevelStopData darKovLevelStopData = jAMOCAFPCMF?.DLDPGBEIKFD;
		if (darKovLevelStopData != null)
		{
			LEKOACBCJOE.Append(" 地图=").Append(darKovLevelStopData.mapId);
			LEKOACBCJOE.Append(" 开场演出=").Append(darKovLevelStopData.openingCutsceneId);
		}
		LEKOACBCJOE.Append(" 已武装站=").Append(LEAMDCBDJGF.IMHENBBBJFO);
		LEKOACBCJOE.Append(" 最近进关请求=").Append(LEAMDCBDJGF.CFPBHHDDMMF);
		LEKOACBCJOE.Append('\n');
	}

	private void BKDBFMLKAOK()
	{
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM == null)
		{
			lastOperation = "失败:局外无演出系统";
			return;
		}
		if (mADPHEKFNMM.EPMGGJIIBHF == null)
		{
			lastOperation = "没有演出在播";
			return;
		}
		if (mADPHEKFNMM.GABIINNFGKN)
		{
			mADPHEKFNMM.EKELMLFAEFL();
			lastOperation = "已继续时间轴";
		}
		else
		{
			mADPHEKFNMM.FANBMNGPLKC();
			lastOperation = (mADPHEKFNMM.GABIINNFGKN ? "已暂停时间轴(演员动画不冻,可在Scene里微调)" : "暂停未生效:当前状态不可暂停");
		}
		OJHGAFLCGFF();
	}
}

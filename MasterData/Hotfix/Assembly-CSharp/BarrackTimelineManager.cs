using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cinemachine;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class BarrackTimelineManager : BarrackManagerBase
{
	private enum AJIJDNNPMBF
	{
		None,
		LevelUp,
		Break
	}

	public enum FJDHLMIJDGC
	{
		Started,
		WillEnd,
		FadeOut,
		LastFrame,
		Length
	}

	[CompilerGenerated]
	private sealed class NJAHPLGBJCF
	{
		public BarrackTimelineManager _003C_003E4__this;

		public EOICOPLMKAL gunCmdData;

		public Action<BarrackTrainingTimelineBase.PNBBIBINLHI, FJDHLMIJDGC> callback;

		public Action<object> _003C_003E9__1;

		internal void ADKIGHFJIHJ(bool suc)
		{
			if (suc)
			{
				_003C_003E4__this.KJFAMHBNHNH = gunCmdData;
				_003C_003E4__this.MCGDKFNOFDP = AJIJDNNPMBF.LevelUp;
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.MBBOJKDDNPL(1f);
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.3f, (object data) =>
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.CCCEDIBMMAM(0.2f);
					_003C_003E4__this.CBGOKKKGPNB = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.NABDDFLGIAJ();
					_003C_003E4__this.JBKEEDJHAOI = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.AMJFNAGLFNM();
					BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.GBKHGDPKADD(NMBFAHLNFFF: false);
					BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.CKDHDGEKOMO(NMBFAHLNFFF: false);
					BarrackHelper.JPLAOKPLEJF.GFACLPLLHLM(0.5f);
					BarrackHelper.JPLAOKPLEJF.CPGHEMHCFMA(CinemachineBlendDefinition.Style.Cut);
					_003C_003E4__this.BJGEDBBAEDA = BarrackHelper.JPLAOKPLEJF.HCLHKANHJGB.usePhysicalProperties;
					_003C_003E4__this.BJHBKFJNPLM = BarrackHelper.JPLAOKPLEJF.HCLHKANHJGB.gateFit;
					_003C_003E4__this.DIJFDNFDMBB(2, callback);
				});
			}
		}

		internal void NOHJFFIDBFJ(object data)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.CCCEDIBMMAM(0.2f);
			_003C_003E4__this.CBGOKKKGPNB = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.NABDDFLGIAJ();
			_003C_003E4__this.JBKEEDJHAOI = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.AMJFNAGLFNM();
			BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.GBKHGDPKADD(NMBFAHLNFFF: false);
			BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.CKDHDGEKOMO(NMBFAHLNFFF: false);
			BarrackHelper.JPLAOKPLEJF.GFACLPLLHLM(0.5f);
			BarrackHelper.JPLAOKPLEJF.CPGHEMHCFMA(CinemachineBlendDefinition.Style.Cut);
			_003C_003E4__this.BJGEDBBAEDA = BarrackHelper.JPLAOKPLEJF.HCLHKANHJGB.usePhysicalProperties;
			_003C_003E4__this.BJHBKFJNPLM = BarrackHelper.JPLAOKPLEJF.HCLHKANHJGB.gateFit;
			_003C_003E4__this.DIJFDNFDMBB(2, callback);
		}

		public NJAHPLGBJCF()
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
	private sealed class NPEPFNGEHKC
	{
		public BarrackTimelineManager _003C_003E4__this;

		public EOICOPLMKAL gunCmdData;

		public Action<BarrackTrainingTimelineBase.PNBBIBINLHI, FJDHLMIJDGC> callback;

		internal void JPKECFOJGIN(bool suc)
		{
			if (suc)
			{
				_003C_003E4__this.KJFAMHBNHNH = gunCmdData;
				_003C_003E4__this.MCGDKFNOFDP = AJIJDNNPMBF.LevelUp;
				_003C_003E4__this.DIJFDNFDMBB(0, callback);
			}
		}

		public NPEPFNGEHKC()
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
	private sealed class NMLIIPGOAGE
	{
		public TaskCompletionSource<bool> cts;

		internal void HHHMFONOCMI(bool suc)
		{
			if (suc)
			{
				cts.TrySetResult(result: true);
			}
		}

		public NMLIIPGOAGE()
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
	private sealed class AMLIBCBKJHI
	{
		public BarrackTimelineManager _003C_003E4__this;

		public EOICOPLMKAL gunCmdData;

		public Action<BarrackTrainingTimelineBase.PNBBIBINLHI, FJDHLMIJDGC> callback;

		public Action<object> _003C_003E9__1;

		internal void IGJMPOKOCIG(bool suc)
		{
			if (suc)
			{
				_003C_003E4__this.KJFAMHBNHNH = gunCmdData;
				_003C_003E4__this.MCGDKFNOFDP = AJIJDNNPMBF.Break;
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.MBBOJKDDNPL(1f);
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.3f, (object data) =>
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.CCCEDIBMMAM(0.2f);
					_003C_003E4__this.CBGOKKKGPNB = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.NABDDFLGIAJ();
					_003C_003E4__this.JBKEEDJHAOI = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.AMJFNAGLFNM();
					BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.GBKHGDPKADD(NMBFAHLNFFF: false);
					BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.CKDHDGEKOMO(NMBFAHLNFFF: false);
					BarrackHelper.JPLAOKPLEJF.GFACLPLLHLM(0.5f);
					BarrackHelper.JPLAOKPLEJF.CPGHEMHCFMA(CinemachineBlendDefinition.Style.Cut);
					_003C_003E4__this.DIJFDNFDMBB(2, callback);
				});
			}
		}

		internal void NMMJFNBAFLL(object data)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.CCCEDIBMMAM(0.2f);
			_003C_003E4__this.CBGOKKKGPNB = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.NABDDFLGIAJ();
			_003C_003E4__this.JBKEEDJHAOI = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.AMJFNAGLFNM();
			BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.GBKHGDPKADD(NMBFAHLNFFF: false);
			BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.CKDHDGEKOMO(NMBFAHLNFFF: false);
			BarrackHelper.JPLAOKPLEJF.GFACLPLLHLM(0.5f);
			BarrackHelper.JPLAOKPLEJF.CPGHEMHCFMA(CinemachineBlendDefinition.Style.Cut);
			_003C_003E4__this.DIJFDNFDMBB(2, callback);
		}

		public AMLIBCBKJHI()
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
	private sealed class HDLHOPAEDKO
	{
		public BarrackTimelineManager _003C_003E4__this;

		public EOICOPLMKAL gunCmdData;

		public Action<BarrackTrainingTimelineBase.PNBBIBINLHI, FJDHLMIJDGC> callback;

		internal void CPGJOJFFPHJ(bool suc)
		{
			if (suc)
			{
				_003C_003E4__this.KJFAMHBNHNH = gunCmdData;
				_003C_003E4__this.MCGDKFNOFDP = AJIJDNNPMBF.Break;
				_003C_003E4__this.DIJFDNFDMBB(0, callback);
			}
		}

		public HDLHOPAEDKO()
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
	private sealed class GKAFHPDOCGH
	{
		public TaskCompletionSource<bool> cts;

		public GKAFHPDOCGH()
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

		internal void ABCHIHKOABD(bool suc)
		{
			if (suc)
			{
				cts.TrySetResult(result: true);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ILGPNEGNHBL
	{
		public BarrackTimelineManager _003C_003E4__this;

		public bool isToOverview;
	}

	[CompilerGenerated]
	private sealed class DJALDLPJADM
	{
		public Action<BarrackTrainingTimelineBase.PNBBIBINLHI, FJDHLMIJDGC> callback;

		public BarrackTimelineManager _003C_003E4__this;

		public int index;

		public Action<object> _003C_003E9__4;

		internal void MFLCJBMAFKL(FJDHLMIJDGC timingType)
		{
			callback?.Invoke(_003C_003E4__this.JJAFPGLGCAG[index].APDEAGJFCDI, timingType);
			switch (timingType)
			{
			case FJDHLMIJDGC.Started:
				_003C_003E4__this.BJGEDBBAEDA = BarrackHelper.JPLAOKPLEJF.HCLHKANHJGB.usePhysicalProperties;
				_003C_003E4__this.BJHBKFJNPLM = BarrackHelper.JPLAOKPLEJF.HCLHKANHJGB.gateFit;
				BarrackHelper.JPLAOKPLEJF.HCLHKANHJGB.usePhysicalProperties = true;
				BarrackHelper.JPLAOKPLEJF.HCLHKANHJGB.gateFit = Camera.GateFitMode.Vertical;
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.CCCEDIBMMAM(0.2f);
				BarrackHelper.JPLAOKPLEJF.JGLDCKNIBKH(KGLHBNLBMMA: false);
				BarrackHelper.JPLAOKPLEJF.CPGHEMHCFMA(CinemachineBlendDefinition.Style.Cut);
				Singleton<MBHDLHCPHHN>.Instance.EAFKOLJEMLL(OPAIOHOAACK.Training);
				_003C_003E4__this.JNJMDIEADNP(ECACABAAFDJ: true);
				break;
			case FJDHLMIJDGC.FadeOut:
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.AKPGFBCHOBE(0.15f);
				break;
			case FJDHLMIJDGC.LastFrame:
				_003C_003E4__this.JNJMDIEADNP(ECACABAAFDJ: false);
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.MBBOJKDDNPL(1f);
				Singleton<MBHDLHCPHHN>.Instance.EAFKOLJEMLL(OPAIOHOAACK.Barrack);
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.3f, (object data) =>
				{
					_003C_003E4__this.DIJFDNFDMBB(++index, callback);
					Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object obj) =>
					{
						Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.CCCEDIBMMAM(0.2f);
					});
				});
				break;
			}
		}

		internal void OEGNBHOGDHI(FJDHLMIJDGC timingType)
		{
			callback?.Invoke(_003C_003E4__this.JJAFPGLGCAG[index].APDEAGJFCDI, timingType);
		}

		internal void CIFPDGLFIFA(FJDHLMIJDGC timingType)
		{
			callback?.Invoke(_003C_003E4__this.JJAFPGLGCAG[index].APDEAGJFCDI, timingType);
			switch (timingType)
			{
			case FJDHLMIJDGC.Started:
				_003C_003E4__this.CBGOKKKGPNB = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.NABDDFLGIAJ();
				_003C_003E4__this.JBKEEDJHAOI = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.AMJFNAGLFNM();
				BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.GBKHGDPKADD(NMBFAHLNFFF: false);
				BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.CKDHDGEKOMO(NMBFAHLNFFF: false);
				BarrackHelper.JPLAOKPLEJF.GFACLPLLHLM(0.5f);
				break;
			case FJDHLMIJDGC.FadeOut:
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.AKPGFBCHOBE(0.15f);
				break;
			case FJDHLMIJDGC.LastFrame:
				_003C_003E4__this.DIJFDNFDMBB(++index, callback);
				break;
			}
		}

		public DJALDLPJADM()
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

		internal void MIODENDFBKJ(object data)
		{
			_003C_003E4__this.DIJFDNFDMBB(++index, callback);
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object obj) =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.CCCEDIBMMAM(0.2f);
			});
		}

		internal void HDHOELBBACB(FJDHLMIJDGC timingType)
		{
			BarrackHelper.JPLAOKPLEJF.JGLDCKNIBKH(KGLHBNLBMMA: false);
			callback?.Invoke(_003C_003E4__this.JJAFPGLGCAG[index].APDEAGJFCDI, timingType);
			if (timingType == FJDHLMIJDGC.LastFrame)
			{
				_003C_003E4__this.DIJFDNFDMBB(++index, callback);
			}
		}
	}

	[CompilerGenerated]
	private sealed class IMKGEPCEMBO
	{
		public Action<FJDHLMIJDGC> callback;

		internal void MOIACLENCKF(bool suc)
		{
			callback?.Invoke(FJDHLMIJDGC.Started);
		}

		internal void PLONMLAGACN(bool suc)
		{
			callback?.Invoke(FJDHLMIJDGC.WillEnd);
		}

		public IMKGEPCEMBO()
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

		internal void PECGNCNBCLP(bool suc)
		{
			callback?.Invoke(FJDHLMIJDGC.FadeOut);
		}

		internal void GDACEPDOEBM(bool suc)
		{
			callback?.Invoke(FJDHLMIJDGC.LastFrame);
		}
	}

	[CompilerGenerated]
	private sealed class DICBEHEMEHI
	{
		public Action<bool> onWillEnd;

		public Action<bool> onLastFrame;

		internal void FMAAJGINNAB(object data)
		{
			onWillEnd?.Invoke(obj: true);
			onLastFrame?.Invoke(obj: true);
		}

		public DICBEHEMEHI()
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
	private sealed class HICAPDONAIF
	{
		public BarrackTimelineManager _003C_003E4__this;

		public Action<bool> onLoadEnd;

		public string trainingPath;

		public EOICOPLMKAL gunCmdData;

		public Action<bool> _003C_003E9__5;

		public Action<bool> _003C_003E9__6;

		public Action<bool> _003C_003E9__7;

		public Action<bool> _003C_003E9__8;

		public HICAPDONAIF()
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

		internal void BBGHOGPHBAB(bool suc)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFC*/;
		}

		internal void CAFLHENMBCJ(string path, UnityEngine.Object unityObject, object userData)
		{
			if (!(unityObject is GameObject gameObject))
			{
				return;
			}
			EnemyEntryTimelineBehaviour enemyEntryTimelineBehaviour = gameObject.AddComponent<EnemyEntryTimelineBehaviour>();
			_003C_003E4__this.JJAFPGLGCAG[0] = enemyEntryTimelineBehaviour;
			enemyEntryTimelineBehaviour.FDLJEHIMFAD((bool suc) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xFC*/;
			});
			enemyEntryTimelineBehaviour.transform.SetParent(_003C_003E4__this.transform);
		}

		internal void OJLDKCFFEFK(bool suc)
		{
			LoggerHelper.Info($"[BarrackTimelineManager.cs:570] 整备室TL:preLoadTimeline4{trainingPath} t={Time.realtimeSinceStartup:F3}");
			_003C_003E4__this.KHLFODKNLBB++;
			if (_003C_003E4__this.KHLFODKNLBB == _003C_003E4__this.CAKAEFKKIDL)
			{
				onLoadEnd?.Invoke(obj: true);
			}
		}

		internal void BIOABLOMEFG(bool suc)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFC*/;
		}

		internal void IGACLLPLLBD(string path, UnityEngine.Object unityObject, object userData)
		{
			if (!(unityObject is GameObject gameObject))
			{
				return;
			}
			LoggerHelper.Info($"[BarrackTimelineManager.cs:562] 整备室TL:preLoadTimeline3{trainingPath} t={Time.realtimeSinceStartup:F3}");
			DisableLightSetting.FGABEMPBKIO(NMBFAHLNFFF: false);
			_003C_003E4__this.JNJMDIEADNP(ECACABAAFDJ: false);
			TrainingTimelineBehaviour trainingTimelineBehaviour = gameObject.AddComponent<TrainingTimelineBehaviour>();
			_003C_003E4__this.JJAFPGLGCAG[1] = trainingTimelineBehaviour;
			trainingTimelineBehaviour.transform.SetParent(_003C_003E4__this.transform);
			trainingTimelineBehaviour.FDLJEHIMFAD(gunCmdData, (bool suc) =>
			{
				LoggerHelper.Info($"[BarrackTimelineManager.cs:570] 整备室TL:preLoadTimeline4{trainingPath} t={Time.realtimeSinceStartup:F3}");
				_003C_003E4__this.KHLFODKNLBB++;
				if (_003C_003E4__this.KHLFODKNLBB == _003C_003E4__this.CAKAEFKKIDL)
				{
					onLoadEnd?.Invoke(obj: true);
				}
			});
		}

		internal void EDIEBKILCFO()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFC*/;
		}

		internal void EAACHOHMMLK(string path, UnityEngine.Object unityObject, object userData)
		{
			if (!(unityObject is GameObject gameObject))
			{
				return;
			}
			DisableLightSetting.FGABEMPBKIO(NMBFAHLNFFF: false);
			_003C_003E4__this.JNJMDIEADNP(ECACABAAFDJ: false);
			EndingIdleTimelineBehaviour endingIdleTimelineBehaviour = gameObject.AddComponent<EndingIdleTimelineBehaviour>();
			_003C_003E4__this.JJAFPGLGCAG[3] = endingIdleTimelineBehaviour;
			endingIdleTimelineBehaviour.transform.SetParent(_003C_003E4__this.transform);
			endingIdleTimelineBehaviour.FDLJEHIMFAD((bool suc) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xFC*/;
			});
		}

		internal void FMCLKPDKGEG(bool suc)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFC*/;
		}

		internal void PAGJAMCKHKE(string path, UnityEngine.Object unityObject, object userData)
		{
			if (!(unityObject is GameObject gameObject))
			{
				return;
			}
			DisableLightSetting.FGABEMPBKIO(NMBFAHLNFFF: false);
			_003C_003E4__this.JNJMDIEADNP(ECACABAAFDJ: false);
			EndingTimelineBehaviour endingTimelineBehaviour = gameObject.AddComponent<EndingTimelineBehaviour>();
			_003C_003E4__this.JJAFPGLGCAG[2] = endingTimelineBehaviour;
			endingTimelineBehaviour.transform.SetParent(_003C_003E4__this.transform);
			endingTimelineBehaviour.FDLJEHIMFAD((bool suc) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xFC*/;
			});
		}
	}

	[SerializeField]
	private float cameraTimelineTimeScale = 1.8f;

	private readonly BarrackTrainingTimelineBase[] JJAFPGLGCAG = new BarrackTrainingTimelineBase[4];

	private BarrackTrainingTimelineBase JOCLPKEJGPM;

	private uint KHLFODKNLBB;

	private uint CAKAEFKKIDL;

	private EOICOPLMKAL KJFAMHBNHNH;

	private AJIJDNNPMBF MCGDKFNOFDP;

	private bool BJGEDBBAEDA;

	private Camera.GateFitMode BJHBKFJNPLM;

	private bool JBKEEDJHAOI;

	private bool CBGOKKKGPNB;

	public bool NCHMMOFLNFG => JOCLPKEJGPM != null;

	private void LJEDLFKGKGJ(string JDHPEPFLEBM, string OCMONALENML, string AENLDJHAGBC, string DFBIILENHIM, EOICOPLMKAL HFFBNOLPGEK, Action<bool> FLPANAKLCEF)
	{
		HICAPDONAIF CS_0024_003C_003E8__locals27 = new HICAPDONAIF();
		CS_0024_003C_003E8__locals27._003C_003E4__this = this;
		CS_0024_003C_003E8__locals27.onLoadEnd = FLPANAKLCEF;
		CS_0024_003C_003E8__locals27.trainingPath = OCMONALENML;
		CS_0024_003C_003E8__locals27.gunCmdData = HFFBNOLPGEK;
		CAKAEFKKIDL = 0u;
		KHLFODKNLBB = 0u;
		LoggerHelper.Info($"[BarrackTimelineManager.cs:532] 整备室TL:preLoadTimeline{CS_0024_003C_003E8__locals27.trainingPath} t={Time.realtimeSinceStartup:F3}");
		if (!string.IsNullOrEmpty(JDHPEPFLEBM))
		{
			CAKAEFKKIDL++;
			Singleton<JIHMNDGPNMF>.Instance.BCFLJCAGOOP(JDHPEPFLEBM, (string path, UnityEngine.Object unityObject, object userData) =>
			{
				if (unityObject is GameObject gameObject)
				{
					EnemyEntryTimelineBehaviour enemyEntryTimelineBehaviour = gameObject.AddComponent<EnemyEntryTimelineBehaviour>();
					CS_0024_003C_003E8__locals27._003C_003E4__this.JJAFPGLGCAG[0] = enemyEntryTimelineBehaviour;
					enemyEntryTimelineBehaviour.FDLJEHIMFAD((bool suc) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0002: Unknown opcode: 0xFC*/;
					});
					enemyEntryTimelineBehaviour.transform.SetParent(CS_0024_003C_003E8__locals27._003C_003E4__this.transform);
				}
			});
		}
		if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals27.trainingPath))
		{
			CAKAEFKKIDL++;
			LoggerHelper.Info($"[BarrackTimelineManager.cs:557] 整备室TL:preLoadTimeline2{CS_0024_003C_003E8__locals27.trainingPath} t={Time.realtimeSinceStartup:F3}");
			Singleton<JIHMNDGPNMF>.Instance.BCFLJCAGOOP(CS_0024_003C_003E8__locals27.trainingPath, (string path, UnityEngine.Object unityObject, object userData) =>
			{
				if (unityObject is GameObject gameObject)
				{
					LoggerHelper.Info($"[BarrackTimelineManager.cs:562] 整备室TL:preLoadTimeline3{CS_0024_003C_003E8__locals27.trainingPath} t={Time.realtimeSinceStartup:F3}");
					DisableLightSetting.FGABEMPBKIO(NMBFAHLNFFF: false);
					CS_0024_003C_003E8__locals27._003C_003E4__this.JNJMDIEADNP(ECACABAAFDJ: false);
					TrainingTimelineBehaviour trainingTimelineBehaviour = gameObject.AddComponent<TrainingTimelineBehaviour>();
					CS_0024_003C_003E8__locals27._003C_003E4__this.JJAFPGLGCAG[1] = trainingTimelineBehaviour;
					trainingTimelineBehaviour.transform.SetParent(CS_0024_003C_003E8__locals27._003C_003E4__this.transform);
					trainingTimelineBehaviour.FDLJEHIMFAD(CS_0024_003C_003E8__locals27.gunCmdData, (bool suc) =>
					{
						LoggerHelper.Info($"[BarrackTimelineManager.cs:570] 整备室TL:preLoadTimeline4{CS_0024_003C_003E8__locals27.trainingPath} t={Time.realtimeSinceStartup:F3}");
						CS_0024_003C_003E8__locals27._003C_003E4__this.KHLFODKNLBB = CS_0024_003C_003E8__locals27._003C_003E4__this.KHLFODKNLBB + 1;
						if (CS_0024_003C_003E8__locals27._003C_003E4__this.KHLFODKNLBB == CS_0024_003C_003E8__locals27._003C_003E4__this.CAKAEFKKIDL)
						{
							CS_0024_003C_003E8__locals27.onLoadEnd?.Invoke(obj: true);
						}
					});
				}
			});
		}
		if (!string.IsNullOrEmpty(AENLDJHAGBC))
		{
			CAKAEFKKIDL++;
			Singleton<JIHMNDGPNMF>.Instance.BCFLJCAGOOP(AENLDJHAGBC, (string path, UnityEngine.Object unityObject, object userData) =>
			{
				if (unityObject is GameObject gameObject)
				{
					DisableLightSetting.FGABEMPBKIO(NMBFAHLNFFF: false);
					CS_0024_003C_003E8__locals27._003C_003E4__this.JNJMDIEADNP(ECACABAAFDJ: false);
					EndingTimelineBehaviour endingTimelineBehaviour = gameObject.AddComponent<EndingTimelineBehaviour>();
					CS_0024_003C_003E8__locals27._003C_003E4__this.JJAFPGLGCAG[2] = endingTimelineBehaviour;
					endingTimelineBehaviour.transform.SetParent(CS_0024_003C_003E8__locals27._003C_003E4__this.transform);
					endingTimelineBehaviour.FDLJEHIMFAD((bool suc) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0002: Unknown opcode: 0xFC*/;
					});
				}
			});
		}
		if (!string.IsNullOrEmpty(DFBIILENHIM))
		{
			CAKAEFKKIDL++;
			Singleton<JIHMNDGPNMF>.Instance.BCFLJCAGOOP(DFBIILENHIM, (string path, UnityEngine.Object unityObject, object userData) =>
			{
				if (unityObject is GameObject gameObject)
				{
					DisableLightSetting.FGABEMPBKIO(NMBFAHLNFFF: false);
					CS_0024_003C_003E8__locals27._003C_003E4__this.JNJMDIEADNP(ECACABAAFDJ: false);
					EndingIdleTimelineBehaviour endingIdleTimelineBehaviour = gameObject.AddComponent<EndingIdleTimelineBehaviour>();
					CS_0024_003C_003E8__locals27._003C_003E4__this.JJAFPGLGCAG[3] = endingIdleTimelineBehaviour;
					endingIdleTimelineBehaviour.transform.SetParent(CS_0024_003C_003E8__locals27._003C_003E4__this.transform);
					endingIdleTimelineBehaviour.FDLJEHIMFAD((bool suc) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0002: Unknown opcode: 0xFC*/;
					});
				}
			});
		}
		CAKAEFKKIDL++;
		BarrackHelper.GMOEDEAPDJM.NNBNHLNDGJO(() =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFC*/;
		});
	}

	public void EIKMKGDHDGJ(EOICOPLMKAL HFFBNOLPGEK, Action<BarrackTrainingTimelineBase.PNBBIBINLHI, FJDHLMIJDGC> JJKNCOLEFOO = null)
	{
		NJAHPLGBJCF CS_0024_003C_003E8__locals15 = new NJAHPLGBJCF();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		CS_0024_003C_003E8__locals15.gunCmdData = HFFBNOLPGEK;
		CS_0024_003C_003E8__locals15.callback = JJKNCOLEFOO;
		if (CS_0024_003C_003E8__locals15.gunCmdData == null)
		{
			return;
		}
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(CS_0024_003C_003E8__locals15.gunCmdData.BOHJCMEPBHO);
		if (dataById == null)
		{
			return;
		}
		string aENLDJHAGBC = string.Format("{0}/c_{0}_Ending", dataById.KLDKNABOGDF);
		string dFBIILENHIM = string.Format("{0}/c_{0}_EndingIdle", dataById.KLDKNABOGDF);
		LJEDLFKGKGJ(null, null, aENLDJHAGBC, dFBIILENHIM, CS_0024_003C_003E8__locals15.gunCmdData, (bool suc) =>
		{
			if (suc)
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.KJFAMHBNHNH = CS_0024_003C_003E8__locals15.gunCmdData;
				CS_0024_003C_003E8__locals15._003C_003E4__this.MCGDKFNOFDP = AJIJDNNPMBF.LevelUp;
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.MBBOJKDDNPL(1f);
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.3f, (object data) =>
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.CCCEDIBMMAM(0.2f);
					CS_0024_003C_003E8__locals15._003C_003E4__this.CBGOKKKGPNB = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.NABDDFLGIAJ();
					CS_0024_003C_003E8__locals15._003C_003E4__this.JBKEEDJHAOI = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.AMJFNAGLFNM();
					BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.GBKHGDPKADD(NMBFAHLNFFF: false);
					BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.CKDHDGEKOMO(NMBFAHLNFFF: false);
					BarrackHelper.JPLAOKPLEJF.GFACLPLLHLM(0.5f);
					BarrackHelper.JPLAOKPLEJF.CPGHEMHCFMA(CinemachineBlendDefinition.Style.Cut);
					CS_0024_003C_003E8__locals15._003C_003E4__this.BJGEDBBAEDA = BarrackHelper.JPLAOKPLEJF.HCLHKANHJGB.usePhysicalProperties;
					CS_0024_003C_003E8__locals15._003C_003E4__this.BJHBKFJNPLM = BarrackHelper.JPLAOKPLEJF.HCLHKANHJGB.gateFit;
					CS_0024_003C_003E8__locals15._003C_003E4__this.DIJFDNFDMBB(2, CS_0024_003C_003E8__locals15.callback);
				});
			}
		});
	}

	private void PJKFPBLIOGL(BarrackTrainingTimelineBase DGOIAPBFBHD, Action<FJDHLMIJDGC> JJKNCOLEFOO = null)
	{
		IMKGEPCEMBO CS_0024_003C_003E8__locals5 = new IMKGEPCEMBO();
		CS_0024_003C_003E8__locals5.callback = JJKNCOLEFOO;
		PJKFPBLIOGL(DGOIAPBFBHD, (bool suc) =>
		{
			CS_0024_003C_003E8__locals5.callback?.Invoke(FJDHLMIJDGC.Started);
		}, (bool suc) =>
		{
			CS_0024_003C_003E8__locals5.callback?.Invoke(FJDHLMIJDGC.WillEnd);
		}, (bool suc) =>
		{
			CS_0024_003C_003E8__locals5.callback?.Invoke(FJDHLMIJDGC.FadeOut);
		}, (bool suc) =>
		{
			CS_0024_003C_003E8__locals5.callback?.Invoke(FJDHLMIJDGC.LastFrame);
		});
	}

	public async Task HILGLCBBJNB(EOICOPLMKAL HFFBNOLPGEK)
	{
		GKAFHPDOCGH CS_0024_003C_003E8__locals3 = new GKAFHPDOCGH();
		if (HFFBNOLPGEK == null)
		{
			return;
		}
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(HFFBNOLPGEK.BOHJCMEPBHO);
		if (dataById == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals3.cts = new TaskCompletionSource<bool>();
		string jDHPEPFLEBM = LKPKEOCIFAI.HLLJDFHBBKI.GetDataById(dataById.DHHOFLAJEIH).ANBHJGHJIJM;
		string oCMONALENML = string.Format("{0}/c_{0}_Class", dataById.KLDKNABOGDF);
		string aENLDJHAGBC = string.Format("{0}/c_{0}_Ending", dataById.KLDKNABOGDF);
		string dFBIILENHIM = string.Format("{0}/c_{0}_EndingIdle", dataById.KLDKNABOGDF);
		LJEDLFKGKGJ(jDHPEPFLEBM, oCMONALENML, aENLDJHAGBC, dFBIILENHIM, HFFBNOLPGEK, (bool suc) =>
		{
			if (suc)
			{
				CS_0024_003C_003E8__locals3.cts.TrySetResult(result: true);
			}
		});
		await CS_0024_003C_003E8__locals3.cts.Task;
	}

	public double PDNJDHNIIGA(string LJOKKHADJFE, KIBBHKACAFD FPGEFLMBLHH = null)
	{
		if (string.IsNullOrEmpty(LJOKKHADJFE))
		{
			return 0.0;
		}
		if ((FPGEFLMBLHH ?? BarrackHelper.JNODPEICECO.HAFOJLFGHPJ) == null)
		{
			return 0.0;
		}
		ChangeClothesTimelineBehaviour changeClothesTimelineBehaviour = Singleton<JIHMNDGPNMF>.Instance.JLBDBEKGABD(LJOKKHADJFE, transform).AddComponent<ChangeClothesTimelineBehaviour>();
		changeClothesTimelineBehaviour.PADJHECFOCO();
		return changeClothesTimelineBehaviour.FPLLBKMMGMJ();
	}

	public async Task IBPIGMINGLN(EOICOPLMKAL HFFBNOLPGEK)
	{
		NMLIIPGOAGE CS_0024_003C_003E8__locals3 = new NMLIIPGOAGE();
		if (HFFBNOLPGEK == null)
		{
			return;
		}
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(HFFBNOLPGEK.BOHJCMEPBHO);
		if (dataById == null)
		{
			return;
		}
		LHADPNKPPBN dataById2 = LKPKEOCIFAI.HLLJDFHBBKI.GetDataById(dataById.DHHOFLAJEIH);
		if (dataById2 == null)
		{
			return;
		}
		BarrackHelper.GMOEDEAPDJM.CKOAPLCJGHH(dataById.DHHOFLAJEIH);
		CS_0024_003C_003E8__locals3.cts = new TaskCompletionSource<bool>();
		string jDHPEPFLEBM = dataById2.PJCPEMPEAOA;
		string oCMONALENML = string.Format("{0}/c_{0}_Upgrade", dataById.KLDKNABOGDF);
		string aENLDJHAGBC = string.Format("{0}/c_{0}_Ending", dataById.KLDKNABOGDF);
		string dFBIILENHIM = string.Format("{0}/c_{0}_EndingIdle", dataById.KLDKNABOGDF);
		LJEDLFKGKGJ(jDHPEPFLEBM, oCMONALENML, aENLDJHAGBC, dFBIILENHIM, HFFBNOLPGEK, (bool suc) =>
		{
			if (suc)
			{
				CS_0024_003C_003E8__locals3.cts.TrySetResult(result: true);
			}
		});
		await CS_0024_003C_003E8__locals3.cts.Task;
	}

	private void PJKFPBLIOGL(BarrackTrainingTimelineBase DGOIAPBFBHD, Action<bool> ELNELOIKKMB, Action<bool> MEFOFNCONJB = null, Action<bool> KBDEPBOIKAL = null, Action<bool> ACMCJCLEPDC = null)
	{
		DICBEHEMEHI CS_0024_003C_003E8__locals6 = new DICBEHEMEHI();
		CS_0024_003C_003E8__locals6.onWillEnd = MEFOFNCONJB;
		CS_0024_003C_003E8__locals6.onLastFrame = ACMCJCLEPDC;
		if (DGOIAPBFBHD == null)
		{
			ELNELOIKKMB?.Invoke(obj: true);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object data) =>
			{
				CS_0024_003C_003E8__locals6.onWillEnd?.Invoke(obj: true);
				CS_0024_003C_003E8__locals6.onLastFrame?.Invoke(obj: true);
			});
			LoggerHelper.Error($"Timeline{(int)DGOIAPBFBHD.APDEAGJFCDI}阶段没有资源, 空跑2秒!");
		}
		else
		{
			if ((bool)JOCLPKEJGPM)
			{
				JOCLPKEJGPM.ILLIIPANEOH();
			}
			JOCLPKEJGPM = DGOIAPBFBHD;
			DGOIAPBFBHD.PADJHECFOCO(ELNELOIKKMB, CS_0024_003C_003E8__locals6.onWillEnd, KBDEPBOIKAL, CS_0024_003C_003E8__locals6.onLastFrame);
		}
	}

	public void LNCECJOKICP(EOICOPLMKAL HFFBNOLPGEK, Action<BarrackTrainingTimelineBase.PNBBIBINLHI, FJDHLMIJDGC> JJKNCOLEFOO = null)
	{
		HDLHOPAEDKO CS_0024_003C_003E8__locals11 = new HDLHOPAEDKO();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.gunCmdData = HFFBNOLPGEK;
		CS_0024_003C_003E8__locals11.callback = JJKNCOLEFOO;
		if (CS_0024_003C_003E8__locals11.gunCmdData == null)
		{
			return;
		}
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(CS_0024_003C_003E8__locals11.gunCmdData.BOHJCMEPBHO);
		if (dataById == null)
		{
			return;
		}
		string jDHPEPFLEBM = LKPKEOCIFAI.HLLJDFHBBKI.GetDataById(dataById.DHHOFLAJEIH).ANBHJGHJIJM;
		string oCMONALENML = string.Format("{0}/c_{0}_Class", dataById.KLDKNABOGDF);
		string aENLDJHAGBC = string.Format("{0}/c_{0}_Ending", dataById.KLDKNABOGDF);
		string dFBIILENHIM = string.Format("{0}/c_{0}_EndingIdle", dataById.KLDKNABOGDF);
		LJEDLFKGKGJ(jDHPEPFLEBM, oCMONALENML, aENLDJHAGBC, dFBIILENHIM, CS_0024_003C_003E8__locals11.gunCmdData, (bool suc) =>
		{
			if (suc)
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.KJFAMHBNHNH = CS_0024_003C_003E8__locals11.gunCmdData;
				CS_0024_003C_003E8__locals11._003C_003E4__this.MCGDKFNOFDP = AJIJDNNPMBF.Break;
				CS_0024_003C_003E8__locals11._003C_003E4__this.DIJFDNFDMBB(0, CS_0024_003C_003E8__locals11.callback);
			}
		});
	}

	public void HMNCOEBNBIF()
	{
		if (!(JOCLPKEJGPM == null))
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.3f, (object DMLAAAJAFLL) =>
			{
				JOCLPKEJGPM.AAFDDMEGGNE();
			});
		}
	}

	public void EKELMLFAEFL(bool MBCINFLIBIN = true, bool IIDABAFDPJF = false)
	{
		ILGPNEGNHBL iLGPNEGNHBL = default;
		iLGPNEGNHBL._003C_003E4__this = this;
		iLGPNEGNHBL.isToOverview = IIDABAFDPJF;
		JOCLPKEJGPM.ILLIIPANEOH();
		BarrackHelper.JPLAOKPLEJF.JGLDCKNIBKH(KGLHBNLBMMA: true);
		BarrackHelper.JPLAOKPLEJF.IIALALKEMKB();
		BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.CIAEDPEJOJI(FFNJFLLKPJB.BarrackUpgradeToIdle.ToString());
		BarrackHelper.JPLAOKPLEJF.MKEDPJAADAG = cameraTimelineTimeScale;
		double num = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.IOMCDIOJKEI("ToIdle");
		if (num == 0.0)
		{
			LoggerHelper.Error("ToIdle animator length is 0!, 请检查当前角色是否有ToIdle结尾的动画!!!!!");
		}
		FIJKPEKEJFN(ref iLGPNEGNHBL);
		if (MBCINFLIBIN)
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL((float)num, (object data) =>
			{
				string aDFAFGDMBLM = FFNJFLLKPJB.BarrackIdle.ToString();
				BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.CIAEDPEJOJI(aDFAFGDMBLM);
			});
		}
	}

	private void LOAGBAMHKGN()
	{
		KHLFODKNLBB = 0u;
		CAKAEFKKIDL = 0u;
		JOCLPKEJGPM = null;
		KJFAMHBNHNH = null;
		MCGDKFNOFDP = AJIJDNNPMBF.None;
		BarrackTrainingTimelineBase[] jJAFPGLGCAG = JJAFPGLGCAG;
		foreach (BarrackTrainingTimelineBase barrackTrainingTimelineBase in jJAFPGLGCAG)
		{
			if ((bool)barrackTrainingTimelineBase)
			{
				barrackTrainingTimelineBase.GCOIBHGFMOC();
			}
		}
		Array.Clear(JJAFPGLGCAG, 0, JJAFPGLGCAG.Length);
	}

	[CompilerGenerated]
	private void FIJKPEKEJFN(ref ILGPNEGNHBL P_0)
	{
		switch (MCGDKFNOFDP)
		{
		case AJIJDNNPMBF.LevelUp:
		{
			BKKAJGFFAHG pAPJDGEPNMB2 = ((KJFAMHBNHNH.JDIGKDIDPMG | P_0.isToOverview) ? BKKAJGFFAHG.SettlementToOverview : BKKAJGFFAHG.SettlementToUpgrade);
			BarrackHelper.JPLAOKPLEJF.DECCGFMOFKA(pAPJDGEPNMB2);
			break;
		}
		case AJIJDNNPMBF.Break:
		{
			BKKAJGFFAHG pAPJDGEPNMB = ((KJFAMHBNHNH.JDIGKDIDPMG | P_0.isToOverview) ? BKKAJGFFAHG.SettlementToOverview : BKKAJGFFAHG.SettlementToUpgrade);
			BarrackHelper.JPLAOKPLEJF.DECCGFMOFKA(pAPJDGEPNMB);
			break;
		}
		default:
			throw new ArgumentOutOfRangeException();
		case AJIJDNNPMBF.None:
			break;
		}
		BarrackHelper.JPLAOKPLEJF.MKEDPJAADAG = 1f;
		BarrackHelper.JPLAOKPLEJF.IIALALKEMKB();
		BarrackHelper.JPLAOKPLEJF.HCLHKANHJGB.usePhysicalProperties = BJGEDBBAEDA;
		BarrackHelper.JPLAOKPLEJF.HCLHKANHJGB.gateFit = BJHBKFJNPLM;
		BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.GBKHGDPKADD(CBGOKKKGPNB);
		BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.CKDHDGEKOMO(JBKEEDJHAOI);
		LOAGBAMHKGN();
	}

	public void BPCLJDOEMON(EOICOPLMKAL HFFBNOLPGEK, Action<BarrackTrainingTimelineBase.PNBBIBINLHI, FJDHLMIJDGC> JJKNCOLEFOO = null)
	{
		AMLIBCBKJHI CS_0024_003C_003E8__locals13 = new AMLIBCBKJHI();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.gunCmdData = HFFBNOLPGEK;
		CS_0024_003C_003E8__locals13.callback = JJKNCOLEFOO;
		if (CS_0024_003C_003E8__locals13.gunCmdData == null)
		{
			return;
		}
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(CS_0024_003C_003E8__locals13.gunCmdData.BOHJCMEPBHO);
		if (dataById == null)
		{
			return;
		}
		string aENLDJHAGBC = string.Format("{0}/c_{0}_Ending", dataById.KLDKNABOGDF);
		string dFBIILENHIM = string.Format("{0}/c_{0}_EndingIdle", dataById.KLDKNABOGDF);
		LJEDLFKGKGJ(null, null, aENLDJHAGBC, dFBIILENHIM, CS_0024_003C_003E8__locals13.gunCmdData, (bool suc) =>
		{
			if (suc)
			{
				CS_0024_003C_003E8__locals13._003C_003E4__this.KJFAMHBNHNH = CS_0024_003C_003E8__locals13.gunCmdData;
				CS_0024_003C_003E8__locals13._003C_003E4__this.MCGDKFNOFDP = AJIJDNNPMBF.Break;
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.MBBOJKDDNPL(1f);
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.3f, (object data) =>
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.CCCEDIBMMAM(0.2f);
					CS_0024_003C_003E8__locals13._003C_003E4__this.CBGOKKKGPNB = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.NABDDFLGIAJ();
					CS_0024_003C_003E8__locals13._003C_003E4__this.JBKEEDJHAOI = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.AMJFNAGLFNM();
					BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.GBKHGDPKADD(NMBFAHLNFFF: false);
					BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.CKDHDGEKOMO(NMBFAHLNFFF: false);
					BarrackHelper.JPLAOKPLEJF.GFACLPLLHLM(0.5f);
					BarrackHelper.JPLAOKPLEJF.CPGHEMHCFMA(CinemachineBlendDefinition.Style.Cut);
					CS_0024_003C_003E8__locals13._003C_003E4__this.DIJFDNFDMBB(2, CS_0024_003C_003E8__locals13.callback);
				});
			}
		});
	}

	public void DHOHNEGDCJL(EOICOPLMKAL HFFBNOLPGEK, Action<BarrackTrainingTimelineBase.PNBBIBINLHI, FJDHLMIJDGC> JJKNCOLEFOO = null)
	{
		KJFAMHBNHNH = HFFBNOLPGEK;
		MCGDKFNOFDP = AJIJDNNPMBF.LevelUp;
		DIJFDNFDMBB(0, JJKNCOLEFOO);
	}

	public void OCDDFHLJECI(EOICOPLMKAL HFFBNOLPGEK, Action<BarrackTrainingTimelineBase.PNBBIBINLHI, FJDHLMIJDGC> JJKNCOLEFOO = null)
	{
		NPEPFNGEHKC CS_0024_003C_003E8__locals11 = new NPEPFNGEHKC();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.gunCmdData = HFFBNOLPGEK;
		CS_0024_003C_003E8__locals11.callback = JJKNCOLEFOO;
		if (CS_0024_003C_003E8__locals11.gunCmdData == null)
		{
			return;
		}
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(CS_0024_003C_003E8__locals11.gunCmdData.BOHJCMEPBHO);
		if (dataById == null)
		{
			return;
		}
		LHADPNKPPBN dataById2 = LKPKEOCIFAI.HLLJDFHBBKI.GetDataById(dataById.DHHOFLAJEIH);
		if (dataById2 == null)
		{
			return;
		}
		BarrackHelper.GMOEDEAPDJM.CKOAPLCJGHH(dataById.DHHOFLAJEIH);
		string jDHPEPFLEBM = dataById2.PJCPEMPEAOA;
		string oCMONALENML = string.Format("{0}/c_{0}_Upgrade", dataById.KLDKNABOGDF);
		string aENLDJHAGBC = string.Format("{0}/c_{0}_Ending", dataById.KLDKNABOGDF);
		string dFBIILENHIM = string.Format("{0}/c_{0}_EndingIdle", dataById.KLDKNABOGDF);
		LJEDLFKGKGJ(jDHPEPFLEBM, oCMONALENML, aENLDJHAGBC, dFBIILENHIM, CS_0024_003C_003E8__locals11.gunCmdData, (bool suc) =>
		{
			if (suc)
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.KJFAMHBNHNH = CS_0024_003C_003E8__locals11.gunCmdData;
				CS_0024_003C_003E8__locals11._003C_003E4__this.MCGDKFNOFDP = AJIJDNNPMBF.LevelUp;
				CS_0024_003C_003E8__locals11._003C_003E4__this.DIJFDNFDMBB(0, CS_0024_003C_003E8__locals11.callback);
			}
		});
	}

	public void DOEBGNKJAKH(EOICOPLMKAL HFFBNOLPGEK, Action<BarrackTrainingTimelineBase.PNBBIBINLHI, FJDHLMIJDGC> JJKNCOLEFOO = null)
	{
		KJFAMHBNHNH = HFFBNOLPGEK;
		MCGDKFNOFDP = AJIJDNNPMBF.Break;
		DIJFDNFDMBB(0, JJKNCOLEFOO);
	}

	[CompilerGenerated]
	private void MECHHLEILAL(object DMLAAAJAFLL)
	{
		JOCLPKEJGPM.AAFDDMEGGNE();
	}

	private void JNJMDIEADNP(bool ECACABAAFDJ)
	{
		DisableLightSetting.PFLIODAFLGI(ECACABAAFDJ);
		BarrackHelper.GMOEDEAPDJM.BLEDBPMJELC(!ECACABAAFDJ);
		BarrackHelper.GMOEDEAPDJM.AJIIJPEMKEM(ECACABAAFDJ);
	}

	private void DIJFDNFDMBB(int JFDBEBMJNEE, Action<BarrackTrainingTimelineBase.PNBBIBINLHI, FJDHLMIJDGC> JJKNCOLEFOO = null)
	{
		DJALDLPJADM CS_0024_003C_003E8__locals40 = new DJALDLPJADM();
		CS_0024_003C_003E8__locals40.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals40._003C_003E4__this = this;
		CS_0024_003C_003E8__locals40.index = JFDBEBMJNEE;
		if (CS_0024_003C_003E8__locals40.index < 0 || CS_0024_003C_003E8__locals40.index >= JJAFPGLGCAG.Length)
		{
			return;
		}
		if (CS_0024_003C_003E8__locals40.index == 0)
		{
			PJKFPBLIOGL(JJAFPGLGCAG[CS_0024_003C_003E8__locals40.index], (FJDHLMIJDGC timingType) =>
			{
				CS_0024_003C_003E8__locals40.callback?.Invoke(CS_0024_003C_003E8__locals40._003C_003E4__this.JJAFPGLGCAG[CS_0024_003C_003E8__locals40.index].APDEAGJFCDI, timingType);
				switch (timingType)
				{
				case FJDHLMIJDGC.Started:
					CS_0024_003C_003E8__locals40._003C_003E4__this.CBGOKKKGPNB = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.NABDDFLGIAJ();
					CS_0024_003C_003E8__locals40._003C_003E4__this.JBKEEDJHAOI = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.AMJFNAGLFNM();
					BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.GBKHGDPKADD(NMBFAHLNFFF: false);
					BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.CKDHDGEKOMO(NMBFAHLNFFF: false);
					BarrackHelper.JPLAOKPLEJF.GFACLPLLHLM(0.5f);
					break;
				case FJDHLMIJDGC.FadeOut:
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.AKPGFBCHOBE(0.15f);
					break;
				case FJDHLMIJDGC.LastFrame:
					CS_0024_003C_003E8__locals40._003C_003E4__this.DIJFDNFDMBB(++CS_0024_003C_003E8__locals40.index, CS_0024_003C_003E8__locals40.callback);
					break;
				}
			});
		}
		else if (CS_0024_003C_003E8__locals40.index == 1)
		{
			PJKFPBLIOGL(JJAFPGLGCAG[CS_0024_003C_003E8__locals40.index], (FJDHLMIJDGC timingType) =>
			{
				CS_0024_003C_003E8__locals40.callback?.Invoke(CS_0024_003C_003E8__locals40._003C_003E4__this.JJAFPGLGCAG[CS_0024_003C_003E8__locals40.index].APDEAGJFCDI, timingType);
				switch (timingType)
				{
				case FJDHLMIJDGC.Started:
					CS_0024_003C_003E8__locals40._003C_003E4__this.BJGEDBBAEDA = BarrackHelper.JPLAOKPLEJF.HCLHKANHJGB.usePhysicalProperties;
					CS_0024_003C_003E8__locals40._003C_003E4__this.BJHBKFJNPLM = BarrackHelper.JPLAOKPLEJF.HCLHKANHJGB.gateFit;
					BarrackHelper.JPLAOKPLEJF.HCLHKANHJGB.usePhysicalProperties = true;
					BarrackHelper.JPLAOKPLEJF.HCLHKANHJGB.gateFit = Camera.GateFitMode.Vertical;
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.CCCEDIBMMAM(0.2f);
					BarrackHelper.JPLAOKPLEJF.JGLDCKNIBKH(KGLHBNLBMMA: false);
					BarrackHelper.JPLAOKPLEJF.CPGHEMHCFMA(CinemachineBlendDefinition.Style.Cut);
					Singleton<MBHDLHCPHHN>.Instance.EAFKOLJEMLL(OPAIOHOAACK.Training);
					CS_0024_003C_003E8__locals40._003C_003E4__this.JNJMDIEADNP(ECACABAAFDJ: true);
					break;
				case FJDHLMIJDGC.FadeOut:
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.AKPGFBCHOBE(0.15f);
					break;
				case FJDHLMIJDGC.LastFrame:
					CS_0024_003C_003E8__locals40._003C_003E4__this.JNJMDIEADNP(ECACABAAFDJ: false);
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.MBBOJKDDNPL(1f);
					Singleton<MBHDLHCPHHN>.Instance.EAFKOLJEMLL(OPAIOHOAACK.Barrack);
					Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.3f, (object data) =>
					{
						CS_0024_003C_003E8__locals40._003C_003E4__this.DIJFDNFDMBB(++CS_0024_003C_003E8__locals40.index, CS_0024_003C_003E8__locals40.callback);
						Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object obj) =>
						{
							Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.CCCEDIBMMAM(0.2f);
						});
					});
					break;
				}
			});
		}
		else if (CS_0024_003C_003E8__locals40.index == 2)
		{
			PJKFPBLIOGL(JJAFPGLGCAG[CS_0024_003C_003E8__locals40.index], (FJDHLMIJDGC timingType) =>
			{
				BarrackHelper.JPLAOKPLEJF.JGLDCKNIBKH(KGLHBNLBMMA: false);
				CS_0024_003C_003E8__locals40.callback?.Invoke(CS_0024_003C_003E8__locals40._003C_003E4__this.JJAFPGLGCAG[CS_0024_003C_003E8__locals40.index].APDEAGJFCDI, timingType);
				if (timingType == FJDHLMIJDGC.LastFrame)
				{
					CS_0024_003C_003E8__locals40._003C_003E4__this.DIJFDNFDMBB(++CS_0024_003C_003E8__locals40.index, CS_0024_003C_003E8__locals40.callback);
				}
			});
		}
		else if (CS_0024_003C_003E8__locals40.index == 3)
		{
			PJKFPBLIOGL(JJAFPGLGCAG[CS_0024_003C_003E8__locals40.index], (FJDHLMIJDGC timingType) =>
			{
				CS_0024_003C_003E8__locals40.callback?.Invoke(CS_0024_003C_003E8__locals40._003C_003E4__this.JJAFPGLGCAG[CS_0024_003C_003E8__locals40.index].APDEAGJFCDI, timingType);
			});
		}
	}
}

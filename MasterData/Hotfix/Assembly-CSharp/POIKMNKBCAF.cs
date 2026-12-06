using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Threading;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;

public class POIKMNKBCAF : global::MMAJNENNFBA<POIKMNKBCAF>
{
	public class KECEDMOGPBC : IKLPOKMGCBC
	{
		private struct ECOHHHBNNMD(uint DONIJOKCEHD, uint PAPNJOHELJJ, Action<bool> HNLPNIFPNNG)
		{
			public readonly uint NIGNAOPNOIE = DONIJOKCEHD;

			public readonly uint GICFPAGICGE = PAPNJOHELJJ;

			public readonly Action<bool> JBOIJIJMKMO = HNLPNIFPNNG;
		}

		[CompilerGenerated]
		private sealed class DAEBAAJLBHA
		{
			public uint groupId;

			public DAEBAAJLBHA()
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

			internal void AECNBAJFPKI(bool result)
			{
				if (result)
				{
					Singleton<BPEPFPEMNPD>.Instance.MNGDGJKNOMC(groupId, ADMOHHHBPKL.Battle);
				}
			}
		}

		[CompilerGenerated]
		private sealed class DHODNNOODPA
		{
			public KECEDMOGPBC _003C_003E4__this;

			public Action<bool> onCompleted;

			internal void IBKCGPEIGLP()
			{
				_003C_003E4__this.LMJOHLCNKHD = false;
				onCompleted?.Invoke(obj: true);
				_003C_003E4__this.MGKICJFHEEK();
			}

			public DHODNNOODPA()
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
		private struct BAOGCDPDOEF : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public KECEDMOGPBC _003C_003E4__this;

			private UniTask<bool>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				KECEDMOGPBC kECEDMOGPBC = _003C_003E4__this;
				bool result;
				try
				{
					UniTask<bool>.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = kECEDMOGPBC.HLFGEPBBDKN().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					result = awaiter.GetResult();
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(result);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[CompilerGenerated]
		private uint MIICDNONFCJ__BackingField;

		private readonly Queue<ECOHHHBNNMD> CHLHMMNOBFB = new Queue<ECOHHHBNNMD>();

		private readonly Queue<ECOHHHBNNMD> EPBFDIDJDOI = new Queue<ECOHHHBNNMD>();

		private readonly HashSet<uint> IGABICBOGEA = new HashSet<uint>();

		private bool KHBAFLKCOOP;

		public bool BJDBHIDHPNO
		{
			get
			{
				return KHBAFLKCOOP;
			}
			set
			{
				if (KHBAFLKCOOP != value)
				{
					KHBAFLKCOOP = value;
					Singleton<KOOODOBOGBA>.Instance.JNCAIEFNEGJ(KHBAFLKCOOP);
				}
			}
		}

		public uint GBFIMNMDFEB
		{
			[CompilerGenerated]
			get
			{
				return MIICDNONFCJ__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				MIICDNONFCJ__BackingField = value;
			}
		}

		protected override ADMOHHHBPKL INDEKEJGNPI => ADMOHHHBPKL.Battle;

		public bool IBOHPKLMKFC(uint DDDBJCFCICI)
		{
			if (DDDBJCFCICI == 0)
			{
				return false;
			}
			MJFKAMLINCE dataById = LKPKEOCIFAI.OAOGOPAEODE.GetDataById(DDDBJCFCICI);
			if (dataById == null)
			{
				return false;
			}
			return Singleton<POIKMNKBCAF>.Instance.CHBHOPHEGHL(INDEKEJGNPI, dataById.BJHCINKIEBB);
		}

		private void EPNAEFOJCLN(uint PAPNJOHELJJ, Action<bool> HNLPNIFPNNG)
		{
			EPBFDIDJDOI.Enqueue(new ECOHHHBNNMD(0u, PAPNJOHELJJ, HNLPNIFPNNG));
		}

		private void DAGDMJINCKM(uint DONIJOKCEHD, Action<bool> HNLPNIFPNNG)
		{
			if (DONIJOKCEHD != 0)
			{
				CHLHMMNOBFB.Enqueue(new ECOHHHBNNMD(DONIJOKCEHD, 0u, HNLPNIFPNNG));
			}
		}

		protected override void MEEHJJFKBKB()
		{
			base.MEEHJJFKBKB();
			Singleton<KOOODOBOGBA>.Instance.JNCAIEFNEGJ(NMBFAHLNFFF: false);
		}

		protected override void BMJDJBAKBBG()
		{
			GBFIMNMDFEB = 0u;
			GCIAFBBNHAA gCIAFBBNHAA = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<GCIAFBBNHAA>(LODPNJFOIBN.UIBattleTutorialDialog, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
			if (gCIAFBBNHAA != null)
			{
				gCIAFBBNHAA.HMOFOGPNMMH();
				gCIAFBBNHAA.FCHGPGONDMM(KGLHBNLBMMA: false);
			}
		}

		protected override void OIONLIMGJOB()
		{
			CHLHMMNOBFB.Clear();
			EPBFDIDJDOI.Clear();
			IGABICBOGEA.Clear();
		}

		[DebuggerHidden]
		[CompilerGenerated]
		private UniTask<bool> HLFGEPBBDKN()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		protected override bool HKMICDNABKM(uint DONIJOKCEHD)
		{
			if (!base.HKMICDNABKM(DONIJOKCEHD))
			{
				return false;
			}
			return Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.JNPLIJFMHMB != JNPLIJFMHMB.Reconnecting;
		}

		[AsyncStateMachine(typeof(BAOGCDPDOEF))]
		protected override UniTask<bool> FLOHEBIJEHN()
		{
			BAOGCDPDOEF stateMachine = default;
			stateMachine._003C_003E4__this = this;
			stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			stateMachine._003C_003E1__state = -1;
			AsyncUniTaskMethodBuilder<bool> asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
			asyncUniTaskMethodBuilder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		protected override void OEGDMIHDHKG()
		{
			uint num = OOFIIEMNJEE;
			GCIAFBBNHAA gCIAFBBNHAA = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<GCIAFBBNHAA>(LODPNJFOIBN.UIBattleTutorialDialog, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
			if (gCIAFBBNHAA == null)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattleTutorialDialog, num, 0u, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
				return;
			}
			gCIAFBBNHAA.PKBKGFGNFBL(num);
			gCIAFBBNHAA.POCADIOFKLJ();
		}

		public bool NAHGHDNBJKN(PAOIJNAMCPC DHFKMBNCLCI, uint PAPNJOHELJJ, Action<bool> HNLPNIFPNNG, uint BGHNGDJOPPC = 0u)
		{
			try
			{
				if (DHFKMBNCLCI == PAOIJNAMCPC.SlgStageset)
				{
					return ECICPFNLNBM(PAPNJOHELJJ, HNLPNIFPNNG);
				}
				uint dONIJOKCEHD = DKPNBBJHLJC(DHFKMBNCLCI, PAPNJOHELJJ, BGHNGDJOPPC);
				bool flag = PEJPHLNAGGN(dONIJOKCEHD, HNLPNIFPNNG, default);
				if (flag)
				{
					GBFIMNMDFEB = (uint)DHFKMBNCLCI;
				}
				return flag;
			}
			catch (Exception arg)
			{
				LoggerHelper.Error($"<color=red>[Tutorial - {INDEKEJGNPI}] {arg} </color>");
				HNLPNIFPNNG?.Invoke(obj: false);
				return false;
			}
		}

		public bool CHAMDGAHPOG(uint DDDBJCFCICI)
		{
			return IGABICBOGEA.Contains(DDDBJCFCICI);
		}

		private bool ECICPFNLNBM(uint PAPNJOHELJJ, Action<bool> HNLPNIFPNNG)
		{
			DAEBAAJLBHA CS_0024_003C_003E8__locals7 = new DAEBAAJLBHA();
			if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.JNPLIJFMHMB == JNPLIJFMHMB.Reconnecting)
			{
				HNLPNIFPNNG?.Invoke(obj: true);
				return false;
			}
			HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(PAPNJOHELJJ);
			CS_0024_003C_003E8__locals7.groupId = dataById.OJPEGHCNPIP;
			if (CS_0024_003C_003E8__locals7.groupId != 0)
			{
				GBIGMCDLEOB dataById2 = LKPKEOCIFAI.CFLGKPAAOHC.GetDataById(CS_0024_003C_003E8__locals7.groupId);
				if (dataById2 != null && dataById2.MEMPOFNAOKJ != 0)
				{
					if (dataById2.MEMPOFNAOKJ == 1)
					{
						if (Singleton<BPEPFPEMNPD>.Instance.CHBHOPHEGHL(ADMOHHHBPKL.Battle, CS_0024_003C_003E8__locals7.groupId))
						{
							LoggerHelper.Info($"[Tutorial] PPT完成, 不再触发. GroupId:{CS_0024_003C_003E8__locals7.groupId}");
							HNLPNIFPNNG?.Invoke(obj: false);
							return false;
						}
						HNLPNIFPNNG = (Action<bool>)Delegate.Combine(HNLPNIFPNNG, (Action<bool>)((bool result) =>
						{
							if (result)
							{
								Singleton<BPEPFPEMNPD>.Instance.MNGDGJKNOMC(CS_0024_003C_003E8__locals7.groupId, ADMOHHHBPKL.Battle);
							}
						}));
					}
					OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(PAPNJOHELJJ, NOFFPLPFIDD: false);
					if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG > 0)
					{
						HNLPNIFPNNG?.Invoke(obj: false);
						return false;
					}
					if (HOMJKCMHFCE.GGIAHDKKBIE((int)CS_0024_003C_003E8__locals7.groupId).Count == 0)
					{
						HNLPNIFPNNG?.Invoke(obj: false);
						return false;
					}
				}
			}
			DELCPDLHGMJ(PAPNJOHELJJ, HNLPNIFPNNG);
			return true;
		}

		protected override bool MGKICJFHEEK()
		{
			if (LMJOHLCNKHD)
			{
				return false;
			}
			if (CHLHMMNOBFB.Count != 0)
			{
				ECOHHHBNNMD eCOHHHBNNMD = CHLHMMNOBFB.Dequeue();
				return PEJPHLNAGGN(eCOHHHBNNMD.NIGNAOPNOIE, eCOHHHBNNMD.JBOIJIJMKMO, default);
			}
			if (EPBFDIDJDOI.Count != 0)
			{
				ECOHHHBNNMD eCOHHHBNNMD2 = EPBFDIDJDOI.Dequeue();
				DELCPDLHGMJ(eCOHHHBNNMD2.GICFPAGICGE, eCOHHHBNNMD2.JBOIJIJMKMO);
				return true;
			}
			return false;
		}

		public void BOJEGKAKNCB()
		{
			IGABICBOGEA.Clear();
		}

		protected override void OPFHMCCCAEC(uint DDDBJCFCICI)
		{
			IGABICBOGEA.Add(DDDBJCFCICI);
		}

		private void DELCPDLHGMJ(uint PAPNJOHELJJ, Action<bool> HNLPNIFPNNG)
		{
			DHODNNOODPA CS_0024_003C_003E8__locals6 = new DHODNNOODPA();
			CS_0024_003C_003E8__locals6._003C_003E4__this = this;
			CS_0024_003C_003E8__locals6.onCompleted = HNLPNIFPNNG;
			if (LMJOHLCNKHD)
			{
				EPNAEFOJCLN(PAPNJOHELJJ, CS_0024_003C_003E8__locals6.onCompleted);
				return;
			}
			LMJOHLCNKHD = true;
			DLHAOHNLNBL dLHAOHNLNBL = new DLHAOHNLNBL();
			dLHAOHNLNBL.GICFPAGICGE = (int)PAPNJOHELJJ;
			dLHAOHNLNBL.EKNGGLBKLLF = () =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.LMJOHLCNKHD = false;
				CS_0024_003C_003E8__locals6.onCompleted?.Invoke(obj: true);
				CS_0024_003C_003E8__locals6._003C_003E4__this.MGKICJFHEEK();
			};
			HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dLHAOHNLNBL.GICFPAGICGE);
			if (dataById != null && dataById.AELHPPBOCHM != 0)
			{
				_ = dataById.AELHPPBOCHM;
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComGuideDialogV2PPT, dLHAOHNLNBL, 0u, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
		}

		internal uint DKPNBBJHLJC(PAOIJNAMCPC DHFKMBNCLCI, uint PAPNJOHELJJ, uint BGHNGDJOPPC = 0u)
		{
			MAJEGMPHHME dataById = LKPKEOCIFAI.ECPDAAEAFLB.GetDataById((long)DHFKMBNCLCI, ignoreEmpty: true);
			if (dataById == null)
			{
				return 0u;
			}
			List<GBIGMCDLEOB> list = new List<GBIGMCDLEOB>();
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				list.Add(LKPKEOCIFAI.CFLGKPAAOHC.GetDataById(item));
			}
			foreach (GBIGMCDLEOB item2 in list.OrderBy((GBIGMCDLEOB x) => x.OFEAMDIDEMG))
			{
				switch ((int)DHFKMBNCLCI)
				{
				case 4:
					if (PAPNJOHELJJ != item2.FJPEDDJOIPP[0])
					{
						continue;
					}
					break;
				case 7:
					if (PAPNJOHELJJ != item2.FJPEDDJOIPP[0])
					{
						continue;
					}
					break;
				case 30:
					if (PAPNJOHELJJ != item2.FJPEDDJOIPP[0])
					{
						continue;
					}
					break;
				case 31:
					if (PAPNJOHELJJ != item2.FJPEDDJOIPP[0])
					{
						continue;
					}
					break;
				case 33:
					if (PAPNJOHELJJ != item2.FJPEDDJOIPP[0])
					{
						continue;
					}
					break;
				case 34:
					if (PAPNJOHELJJ != item2.FJPEDDJOIPP[0])
					{
						continue;
					}
					break;
				case 35:
					if (BGHNGDJOPPC != item2.FJPEDDJOIPP[0])
					{
						continue;
					}
					break;
				}
				if (PAPNJOHELJJ == item2.BENJNNMJKNG)
				{
					OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(PAPNJOHELJJ, NOFFPLPFIDD: false);
					if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG > 0)
					{
						return 0u;
					}
					return item2.IHCHOJFOAAJ;
				}
				if (item2.MEMPOFNAOKJ == 0)
				{
					return item2.IHCHOJFOAAJ;
				}
				if (!Singleton<BPEPFPEMNPD>.Instance.CHBHOPHEGHL(INDEKEJGNPI, item2.IHCHOJFOAAJ))
				{
					return item2.IHCHOJFOAAJ;
				}
			}
			return 0u;
		}

		public override bool PEJPHLNAGGN(uint DONIJOKCEHD, Action<bool> HNLPNIFPNNG = null, IDLMFADLPEJ GAOOALCOPGM = default(IDLMFADLPEJ))
		{
			try
			{
				if (LMJOHLCNKHD)
				{
					DAGDMJINCKM(DONIJOKCEHD, HNLPNIFPNNG);
					return false;
				}
				return base.PEJPHLNAGGN(DONIJOKCEHD, HNLPNIFPNNG, GAOOALCOPGM);
			}
			catch (Exception arg)
			{
				LoggerHelper.Error($"<color=red>[Tutorial - {INDEKEJGNPI}] {arg} </color>");
				HNLPNIFPNNG?.Invoke(obj: false);
				return false;
			}
		}
	}

	public class KCLEMFKJBNE : IKLPOKMGCBC
	{
		private struct DGCDICOEEBD(HBBJNLLIFLC DHFKMBNCLCI, Action<bool> HNLPNIFPNNG, uint LBHDPFNPEJD, object CDEPJCBIHMP, params uint[] DALPAJMDLLF)
		{
			public readonly HBBJNLLIFLC ILKEIGIOPIK = DHFKMBNCLCI;

			public readonly Action<bool> JBOIJIJMKMO = HNLPNIFPNNG;

			public readonly object DFKGBNLMMCG = CDEPJCBIHMP;

			public readonly uint[] KBOGLGFGMPJ = DALPAJMDLLF;

			public readonly uint LNFNEMEPAHK = LBHDPFNPEJD;
		}

		public class AFIJNMCLIHK
		{
			public readonly uint NBEHNODMOJC;

			public readonly HBBJNLLIFLC ILKEIGIOPIK;

			public readonly object DFKGBNLMMCG;

			public readonly uint[] KBOGLGFGMPJ;

			public readonly uint NIGNAOPNOIE;

			public AFIJNMCLIHK(uint BKKFAHBKMGN, uint DONIJOKCEHD, object CDEPJCBIHMP, uint[] DALPAJMDLLF)
			{
				NBEHNODMOJC = BKKFAHBKMGN;
				NIGNAOPNOIE = DONIJOKCEHD;
				DFKGBNLMMCG = CDEPJCBIHMP;
				KBOGLGFGMPJ = DALPAJMDLLF;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct GNOFAKIPEPF
		{
			public KCLEMFKJBNE _003C_003E4__this;

			public object objParam;

			public uint[] uintParams;

			public Action<bool> onCompleted;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct FAHADKONOAL
		{
			public uint timingId;

			public uint groupId;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct NHFMLCHAAFM : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public KCLEMFKJBNE _003C_003E4__this;

			private UniTask<bool>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				KCLEMFKJBNE kCLEMFKJBNE = _003C_003E4__this;
				bool result;
				try
				{
					UniTask<bool>.Awaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00cd;
					}
					JPMKEFJFDCO dataById = LKPKEOCIFAI.ECLMFOMNIKG.GetDataById(kCLEMFKJBNE.OOFIIEMNJEE);
					if (dataById != null)
					{
						dataById.KBOHHHCGPCA.Add(kCLEMFKJBNE.OOFIIEMNJEE);
						Singleton<BPEPFPEMNPD>.Instance.BPHNMCHFPIF(dataById.KBOHHHCGPCA, kCLEMFKJBNE.INDEKEJGNPI);
						awaiter = kCLEMFKJBNE.HLFGEPBBDKN().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00cd;
					}
					LoggerHelper.Error($"[Tutorial - {kCLEMFKJBNE.INDEKEJGNPI}] tutorialGroupData is null!");
					result = false;
					goto end_IL_000e;
					IL_00cd:
					result = awaiter.GetResult();
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(result);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct NAHIDPIOKCE : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public uint groupId;

			public KCLEMFKJBNE _003C_003E4__this;

			private void MoveNext()
			{
				KCLEMFKJBNE kCLEMFKJBNE = _003C_003E4__this;
				bool result;
				try
				{
					if (groupId == 0)
					{
						LoggerHelper.Error($"[Tutorial - {kCLEMFKJBNE.INDEKEJGNPI}] 尝试GroupId为0时触发onForceComplete!");
						result = true;
					}
					else
					{
						List<uint> list = LKPKEOCIFAI.ECLMFOMNIKG.GetDataById(kCLEMFKJBNE.OOFIIEMNJEE).KBOHHHCGPCA.ToList();
						list.Add(kCLEMFKJBNE.OOFIIEMNJEE);
						Singleton<BPEPFPEMNPD>.Instance.BPHNMCHFPIF(list, kCLEMFKJBNE.INDEKEJGNPI);
						result = true;
					}
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(result);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[CompilerGenerated]
		private AFIJNMCLIHK FLMNIENICLK__BackingField;

		private readonly Dictionary<HBBJNLLIFLC, CGEEEAEGONG> HMGFOCALONM = new Dictionary<HBBJNLLIFLC, CGEEEAEGONG>();

		private readonly Dictionary<HBBJNLLIFLC, List<KPBFDANOODK>> HLALBJOLHPN = new Dictionary<HBBJNLLIFLC, List<KPBFDANOODK>>();

		private readonly Queue<DGCDICOEEBD> HNECOKKJNDB = new Queue<DGCDICOEEBD>();

		private bool GHDOEOOOMFP;

		public AFIJNMCLIHK HBAJFIIFCIK
		{
			[CompilerGenerated]
			get
			{
				return FLMNIENICLK__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				FLMNIENICLK__BackingField = value;
			}
		}

		protected override ADMOHHHBPKL INDEKEJGNPI
		{
			get
			{
				/*Error: Invalid branch target*/;
			}
		}

		public bool IBOHPKLMKFC(uint DDDBJCFCICI)
		{
			AJIBGCKPDAN dataById = LKPKEOCIFAI.DPCJDFICLPI.GetDataById(DDDBJCFCICI);
			if (dataById == null)
			{
				return false;
			}
			return Singleton<POIKMNKBCAF>.Instance.CHBHOPHEGHL(INDEKEJGNPI, dataById.BJHCINKIEBB);
		}

		private uint FPMICHOCKKP(HBBJNLLIFLC DHFKMBNCLCI, object CDEPJCBIHMP, params uint[] DALPAJMDLLF)
		{
			if (!HLALBJOLHPN.ContainsKey(DHFKMBNCLCI))
			{
				return 0u;
			}
			foreach (KPBFDANOODK item in HLALBJOLHPN.get_Item(DHFKMBNCLCI))
			{
				if (item.BKOOEELFODE(CDEPJCBIHMP, DALPAJMDLLF))
				{
					return item.NBEHNODMOJC;
				}
			}
			return 0u;
		}

		private bool LMNBOOHHLGJ(JPMKEFJFDCO DMLAAAJAFLL)
		{
			if (DMLAAAJAFLL.AGEFEIHNPDF == null || DMLAAAJAFLL.AGEFEIHNPDF.Count == 0)
			{
				return true;
			}
			foreach (uint item in DMLAAAJAFLL.AGEFEIHNPDF)
			{
				OPEHAHIEAIG dataById = LKPKEOCIFAI.FDAKGFDCDLN.GetDataById(item);
				uint num = dataById.PAPJDGEPNMB;
				if (num == 1)
				{
					if (!uint.TryParse(dataById.EIJHCFIFEOE, out var result))
					{
						LoggerHelper.Error(string.Format("[Tutorial - {0}] {1}: {2}解析错误, DarkZoneClientConditionId:{3}的type字段!", INDEKEJGNPI, "type", dataById.PAPJDGEPNMB, dataById.IHCHOJFOAAJ));
						return false;
					}
					if (KNOHAFAPDHF.LKLDADOPLKM() <= result)
					{
						return false;
					}
				}
			}
			return true;
		}

		private string LJGIGIFLMLG()
		{
			return $"Main:{Singleton<OLOPEGPBALI>.Instance?.AAGNOLEPHPC(OLOPEGPBALI.JIIHPOBAENM.Main)}    Dark:{Singleton<OLOPEGPBALI>.Instance?.AAGNOLEPHPC(OLOPEGPBALI.JIIHPOBAENM.DarkZone)}";
		}

		[AsyncStateMachine(typeof(NHFMLCHAAFM))]
		protected override UniTask<bool> FLOHEBIJEHN()
		{
			NHFMLCHAAFM stateMachine = default;
			stateMachine._003C_003E4__this = this;
			stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			stateMachine._003C_003E1__state = -1;
			AsyncUniTaskMethodBuilder<bool> asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
			asyncUniTaskMethodBuilder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		protected override bool MGKICJFHEEK()
		{
			if (LMJOHLCNKHD)
			{
				return false;
			}
			if (HNECOKKJNDB.Count == 0)
			{
				return false;
			}
			bool flag = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.Default).IDLOKGAFPPL;
			bool flag2 = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI).IDLOKGAFPPL;
			if (flag | flag2)
			{
				return false;
			}
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.DKCPHICJHPE();
			if (mCCHHLJGDBF != null && mCCHHLJGDBF.BDMIKEEGEHP)
			{
				return false;
			}
			try
			{
				while (HNECOKKJNDB.Count > 0)
				{
					DGCDICOEEBD dGCDICOEEBD = HNECOKKJNDB.Dequeue();
					if (DCFDHMKJEAE(dGCDICOEEBD.ILKEIGIOPIK, dGCDICOEEBD.JBOIJIJMKMO, dGCDICOEEBD.LNFNEMEPAHK + 1, dGCDICOEEBD.DFKGBNLMMCG, dGCDICOEEBD.KBOGLGFGMPJ))
					{
						return true;
					}
				}
			}
			catch (StackOverflowException arg)
			{
				LoggerHelper.Error($"[Tutorial - {INDEKEJGNPI}] TaskQueue.Count: {HNECOKKJNDB.Count} {arg}");
				HNECOKKJNDB.Clear();
			}
			return false;
		}

		private bool OFDEKCNJJML(HBBJNLLIFLC DHFKMBNCLCI, Action<bool> HNLPNIFPNNG = null, uint LBHDPFNPEJD = 0u, object CDEPJCBIHMP = null, params uint[] DALPAJMDLLF)
		{
			if (DHFKMBNCLCI == HBBJNLLIFLC.OnPlayerPositionAt)
			{
				return false;
			}
			uint bKKFAHBKMGN = FPMICHOCKKP(DHFKMBNCLCI, CDEPJCBIHMP, DALPAJMDLLF);
			if (ICJGAPAMNBJ(bKKFAHBKMGN) == 0)
			{
				return false;
			}
			LoggerHelper.Info($"[Tutorial - {INDEKEJGNPI}] 添加到AddTutorialTask   timingType: {DHFKMBNCLCI}");
			DGCDICOEEBD item = new DGCDICOEEBD(DHFKMBNCLCI, HNLPNIFPNNG, LBHDPFNPEJD, CDEPJCBIHMP, DALPAJMDLLF);
			HNECOKKJNDB.Enqueue(item);
			return true;
		}

		[AsyncStateMachine(typeof(NAHIDPIOKCE))]
		protected override UniTask<bool> IJANODCBOOD(uint DONIJOKCEHD)
		{
			NAHIDPIOKCE stateMachine = default;
			stateMachine._003C_003E4__this = this;
			stateMachine.groupId = DONIJOKCEHD;
			stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			stateMachine._003C_003E1__state = -1;
			AsyncUniTaskMethodBuilder<bool> asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
			asyncUniTaskMethodBuilder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		protected override void GHEIALLOOPL()
		{
			if (!Singleton<FBMILMFLJFI>.Instance.PPENOKDBFHC())
			{
				return;
			}
			foreach (BDMBBEEBBJP item in DMAIBPDOCDD.LJDOEGJAKGD.OMPFPPMJLMA())
			{
				switch (item.EOOGFICNNAN)
				{
				case CCPAMCMKACC.Monster:
					DCFDHMKJEAE(HBBJNLLIFLC.OnFirstMonsterTypeEnterScreen, null, 0u, item);
					if (item.BEFNDFPBKPC.EHOCJDMHENJ.PMIAPCHHLIP != 0)
					{
						DCFDHMKJEAE(HBBJNLLIFLC.OnFirstAiTypeEnterScreen, null, 0u, item);
					}
					break;
				case CCPAMCMKACC.InteractObj:
					DCFDHMKJEAE(HBBJNLLIFLC.OnFirstInteractableTypeEnterScreen, null, 0u, item);
					break;
				}
			}
			DCFDHMKJEAE(HBBJNLLIFLC.OnGlobalEventTrigger, null, 0u, null);
		}

		protected override void OIONLIMGJOB()
		{
			HBAJFIIFCIK = null;
			GHDOEOOOMFP = false;
			HLALBJOLHPN.Clear();
			HNECOKKJNDB.Clear();
		}

		public bool NOEGJMCGKOA(uint BKKFAHBKMGN, object CDEPJCBIHMP, params uint[] DALPAJMDLLF)
		{
			PMEECNPJFAJ dataById = LKPKEOCIFAI.FPOPOIMKGMN.GetDataById(BKKFAHBKMGN);
			if (dataById == null)
			{
				return false;
			}
			if (!HLALBJOLHPN.ContainsKey(dataById.NLCEOGLCJCH))
			{
				return false;
			}
			foreach (KPBFDANOODK item in HLALBJOLHPN.get_Item(dataById.NLCEOGLCJCH))
			{
				if (item.NBEHNODMOJC == BKKFAHBKMGN)
				{
					return item.BKOOEELFODE(CDEPJCBIHMP, DALPAJMDLLF);
				}
			}
			return false;
		}

		[CompilerGenerated]
		private void KDMFOBMJDDG(ref GNOFAKIPEPF P_0, ref FAHADKONOAL P_1)
		{
			HBAJFIIFCIK = new AFIJNMCLIHK(P_1.timingId, P_1.groupId, P_0.objParam, P_0.uintParams);
			APEHIHPGCHC(P_1.groupId, P_0.onCompleted);
		}

		protected override void OEGDMIHDHKG()
		{
			uint num = OOFIIEMNJEE;
			JPMKEFJFDCO dataById = LKPKEOCIFAI.ECLMFOMNIKG.GetDataById(num);
			if (dataById == null)
			{
				LoggerHelper.Error($"[Tutorial - {INDEKEJGNPI}] groupId: {num} 在DarkTutorialGroup表中没有找到 ");
				return;
			}
			bool flag = !dataById.OMLHGIEEFKI;
			if (!flag)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1000079u, null);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(1000087u, flag, CPNPJMDIHLD.DarkZoneTutorial);
			Singleton<MessageSystemEx>.Instance.SendMessage(301057u, null);
			LoggerHelper.Info($"[Tutorial - {INDEKEJGNPI}] IsPause: {dataById.BJOCDONIKOC}    IsWasdBanned: {dataById.OMLHGIEEFKI}    groupId: {num}");
			DLKPJOLEHHC dLKPJOLEHHC = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<DLKPJOLEHHC>(LODPNJFOIBN.UIDarkZoneTutorialDialog, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
			if (dLKPJOLEHHC == null)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkZoneTutorialDialog, num, 0u, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
				return;
			}
			dLKPJOLEHHC.PKBKGFGNFBL(num);
			dLKPJOLEHHC.POCADIOFKLJ();
		}

		protected override void BMJDJBAKBBG()
		{
			HBAJFIIFCIK = null;
			Singleton<MessageSystemEx>.Instance.SendMessage(1000087u, true, CPNPJMDIHLD.DarkZoneTutorial);
			if (DMAIBPDOCDD.CNEGNMJOJDI != null)
			{
				if (!DMAIBPDOCDD.CNEGNMJOJDI.PNKEDPKNGDA(MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO.Tutorial))
				{
					LoggerHelper.Info($"[Tutorial - {INDEKEJGNPI}] 当前暗区不在时停中!");
				}
				DMAIBPDOCDD.CNEGNMJOJDI.MMPMEHFGKDJ(KCILNKKMMAA: false, MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO.Tutorial);
				LoggerHelper.Info($"[Tutorial - {INDEKEJGNPI}] 引导取消时停!   当前网络状态 {LJGIGIFLMLG()}");
			}
			DLKPJOLEHHC dLKPJOLEHHC = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<DLKPJOLEHHC>(LODPNJFOIBN.UIDarkZoneTutorialDialog, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
			if (dLKPJOLEHHC != null)
			{
				dLKPJOLEHHC.HMOFOGPNMMH();
				dLKPJOLEHHC.FCHGPGONDMM(KGLHBNLBMMA: false);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(301058u, null);
		}

		private void DKKPNLKKCLA()
		{
			foreach (PMEECNPJFAJ item in LKPKEOCIFAI.FPOPOIMKGMN.GetList())
			{
				if (!HLALBJOLHPN.ContainsKey(item.NLCEOGLCJCH))
				{
					HLALBJOLHPN.set_Item(item.NLCEOGLCJCH, new List<KPBFDANOODK>());
				}
				if (!HMGFOCALONM.ContainsKey(item.PAPJDGEPNMB))
				{
					LoggerHelper.Error($"[Tutorial - {INDEKEJGNPI}] TimingCondition存在没有解析器的TimingType!  TimingType:{item.PAPJDGEPNMB}");
					continue;
				}
				KPBFDANOODK kPBFDANOODK = HMGFOCALONM.get_Item(item.NLCEOGLCJCH).EOKMEBKMKNC(item.IHCHOJFOAAJ);
				if (kPBFDANOODK != null)
				{
					HLALBJOLHPN.get_Item(item.NLCEOGLCJCH).Add(kPBFDANOODK);
				}
			}
		}

		[DebuggerHidden]
		[CompilerGenerated]
		private UniTask<bool> HLFGEPBBDKN()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		public bool DCFDHMKJEAE(HBBJNLLIFLC DHFKMBNCLCI, Action<bool> HNLPNIFPNNG = null, uint LBHDPFNPEJD = 0u, object CDEPJCBIHMP = null, params uint[] DALPAJMDLLF)
		{
			GNOFAKIPEPF gNOFAKIPEPF = default;
			gNOFAKIPEPF._003C_003E4__this = this;
			gNOFAKIPEPF.objParam = CDEPJCBIHMP;
			gNOFAKIPEPF.uintParams = DALPAJMDLLF;
			gNOFAKIPEPF.onCompleted = HNLPNIFPNNG;
			try
			{
				if (!DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzGame))
				{
					gNOFAKIPEPF.onCompleted?.Invoke(obj: false);
					return false;
				}
				if (LBHDPFNPEJD > 5)
				{
					LoggerHelper.Error("[Tutorial] 暗区缓存引导5次都没有能执行!  舍弃掉");
					gNOFAKIPEPF.onCompleted?.Invoke(obj: false);
					return false;
				}
				if (DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle))
				{
					_ = 1;
					gNOFAKIPEPF.onCompleted?.Invoke(obj: false);
					return false;
				}
				bool flag = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.Default).IDLOKGAFPPL;
				bool flag2 = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI).IDLOKGAFPPL;
				if (flag | flag2)
				{
					if (!OFDEKCNJJML(DHFKMBNCLCI, gNOFAKIPEPF.onCompleted, LBHDPFNPEJD, gNOFAKIPEPF.objParam, gNOFAKIPEPF.uintParams))
					{
						gNOFAKIPEPF.onCompleted?.Invoke(obj: false);
					}
					return false;
				}
				KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.DKCPHICJHPE();
				if (mCCHHLJGDBF != null && mCCHHLJGDBF.BDMIKEEGEHP)
				{
					if (!OFDEKCNJJML(DHFKMBNCLCI, gNOFAKIPEPF.onCompleted, LBHDPFNPEJD, gNOFAKIPEPF.objParam, gNOFAKIPEPF.uintParams))
					{
						gNOFAKIPEPF.onCompleted?.Invoke(obj: false);
					}
					return false;
				}
				if (LMJOHLCNKHD)
				{
					if (!OFDEKCNJJML(DHFKMBNCLCI, gNOFAKIPEPF.onCompleted, LBHDPFNPEJD, gNOFAKIPEPF.objParam, gNOFAKIPEPF.uintParams))
					{
						gNOFAKIPEPF.onCompleted?.Invoke(obj: false);
					}
					return false;
				}
				if (ADGLFOOBIFD())
				{
					if (!OFDEKCNJJML(DHFKMBNCLCI, gNOFAKIPEPF.onCompleted, LBHDPFNPEJD, gNOFAKIPEPF.objParam, gNOFAKIPEPF.uintParams))
					{
						gNOFAKIPEPF.onCompleted?.Invoke(obj: false);
					}
					return false;
				}
				if (!HKMICDNABKM())
				{
					gNOFAKIPEPF.onCompleted?.Invoke(obj: false);
					return false;
				}
				if (!GHDOEOOOMFP)
				{
					GHDOEOOOMFP = true;
					DKKPNLKKCLA();
				}
				FAHADKONOAL fAHADKONOAL = default;
				fAHADKONOAL.timingId = FPMICHOCKKP(DHFKMBNCLCI, gNOFAKIPEPF.objParam, gNOFAKIPEPF.uintParams);
				if (fAHADKONOAL.timingId == 0)
				{
					gNOFAKIPEPF.onCompleted?.Invoke(obj: false);
					return false;
				}
				fAHADKONOAL.groupId = ICJGAPAMNBJ(fAHADKONOAL.timingId);
				if (fAHADKONOAL.groupId == 0)
				{
					gNOFAKIPEPF.onCompleted?.Invoke(obj: false);
					return false;
				}
				JPMKEFJFDCO dataById = LKPKEOCIFAI.ECLMFOMNIKG.GetDataById(fAHADKONOAL.groupId);
				if (dataById == null)
				{
					LoggerHelper.Error($"[Tutorial - {INDEKEJGNPI}] groupId: {fAHADKONOAL.groupId} 在DarkTutorialGroup表中没有找到 ");
					gNOFAKIPEPF.onCompleted?.Invoke(obj: false);
					return false;
				}
				if (dataById.BJOCDONIKOC)
				{
					if (!DMAIBPDOCDD.CNEGNMJOJDI.PNKEDPKNGDA(MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO.Tutorial))
					{
						LoggerHelper.Info($"[Tutorial - {INDEKEJGNPI}] 开始时停!   当前网络状态 {LJGIGIFLMLG()}");
						DMAIBPDOCDD.CNEGNMJOJDI.MMPMEHFGKDJ(KCILNKKMMAA: true, MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO.Tutorial);
						if (true)
						{
							KDMFOBMJDDG(ref gNOFAKIPEPF, ref fAHADKONOAL);
						}
						else
						{
							LoggerHelper.Error($"<color=red>[Tutorial - {INDEKEJGNPI}] 时停失败加入引导任务队列</color>");
							if (!OFDEKCNJJML(DHFKMBNCLCI, gNOFAKIPEPF.onCompleted, LBHDPFNPEJD, gNOFAKIPEPF.objParam, gNOFAKIPEPF.uintParams))
							{
								gNOFAKIPEPF.onCompleted?.Invoke(obj: false);
							}
						}
					}
					else
					{
						gNOFAKIPEPF.onCompleted?.Invoke(obj: false);
						LoggerHelper.Error($"<color=red>[Tutorial - {INDEKEJGNPI}] 尝试在[引导暂停中]再次触发[引导暂停]</color>");
					}
				}
				else
				{
					KDMFOBMJDDG(ref gNOFAKIPEPF, ref fAHADKONOAL);
				}
				return true;
			}
			catch (Exception arg)
			{
				LoggerHelper.Error($"[Tutorial - {INDEKEJGNPI}] {arg}");
				gNOFAKIPEPF.onCompleted?.Invoke(obj: false);
				return false;
			}
		}

		protected override void LOKBNOPNJOO()
		{
			HMGFOCALONM.Clear();
		}

		private uint ICJGAPAMNBJ(uint BKKFAHBKMGN)
		{
			if (BKKFAHBKMGN == 0)
			{
				return 0u;
			}
			MFEFCINODBM dataById = LKPKEOCIFAI.POHBHAAIAPE.GetDataById(BKKFAHBKMGN, ignoreEmpty: true);
			if (dataById == null)
			{
				return 0u;
			}
			List<JPMKEFJFDCO> list = new List<JPMKEFJFDCO>();
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				list.Add(LKPKEOCIFAI.ECLMFOMNIKG.GetDataById(item));
			}
			foreach (JPMKEFJFDCO item2 in list.OrderBy((JPMKEFJFDCO x) => x.OFEAMDIDEMG))
			{
				if (!Singleton<BPEPFPEMNPD>.Instance.CHBHOPHEGHL(INDEKEJGNPI, item2.IHCHOJFOAAJ) && Singleton<MGBNOPPFPEK>.Instance.HMHAJAKMNKF(item2.FJPEDDJOIPP) && !Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(item2.BENJNNMJKNG) && LMNBOOHHLGJ(item2))
				{
					return item2.IHCHOJFOAAJ;
				}
			}
			return 0u;
		}

		protected override void GALKEBDBJLI()
		{
			HMGFOCALONM.Add(HBBJNLLIFLC.OnUiShow, new MJBPGFHMGBN());
			HMGFOCALONM.Add(HBBJNLLIFLC.OnFirstMonsterTypeEnterScreen, new DBDOLLIKLDI());
			HMGFOCALONM.Add(HBBJNLLIFLC.OnFirstInteractableTypeEnterScreen, new AEJMHGAIIFA());
			HMGFOCALONM.Add(HBBJNLLIFLC.OnFirstEnterDarkzoneMap, new AEFHFNAEIPH());
			HMGFOCALONM.Add(HBBJNLLIFLC.OnFirstAiTypeEnterScreen, new OKECEHFIJHP());
			HMGFOCALONM.Add(HBBJNLLIFLC.OnPlayerPropertyChangeToValue, new GGHDLAHDJJB());
			HMGFOCALONM.Add(HBBJNLLIFLC.OnPlayerPropertyChangeDelta, new NPJPNPNFLNG());
			HMGFOCALONM.Add(HBBJNLLIFLC.OnGunPropertyChangeToValue, new MNEIPHFNLLI());
			HMGFOCALONM.Add(HBBJNLLIFLC.OnGunPropertyChangeDelta, new MKMAKFIGLCI());
			HMGFOCALONM.Add(HBBJNLLIFLC.OnPlayerPositionAt, new OOAGGLONNDG());
			HMGFOCALONM.Add(HBBJNLLIFLC.OnEnterRoomCutsceneEnd, new DAIBEKALEEM());
			HMGFOCALONM.Add(HBBJNLLIFLC.OnInteractStateChangeTo, new DOLCCMCFNPD());
			HMGFOCALONM.Add(HBBJNLLIFLC.OnGlobalVigilantChangeTo, new MBMAPGHGDBJ());
			HMGFOCALONM.Add(HBBJNLLIFLC.OnGlobalEventTrigger, new HELOPJKANIJ());
			HMGFOCALONM.Add(HBBJNLLIFLC.OnPlayerDiscardItem, new BBKDJDNMFPJ());
			HMGFOCALONM.Add(HBBJNLLIFLC.OnShowBossAppear, new FGBOFHDDMKM());
			HMGFOCALONM.Add(HBBJNLLIFLC.OnLoaderPositionAt, new HIFDPLHJNEB());
			HMGFOCALONM.Add(HBBJNLLIFLC.OnLoaderChangeToValue, new PILILOMJGFC());
			HMGFOCALONM.Add(HBBJNLLIFLC.OnLoaderLoadValueAt, new APAKIPJMLMF());
		}

		protected override bool HKMICDNABKM()
		{
			if (!DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle))
			{
				return base.HKMICDNABKM();
			}
			return false;
		}

		public void LIBEDECCIJM()
		{
			HNECOKKJNDB.Clear();
		}
	}

	public class OODHCMKPKKK
	{
		public class CNGGGMNLDFK
		{
			private readonly Action FPMOHCOMAPC;

			private AJKNCHEJGEA IGGJIGCDGHA;

			private ELFHGMIKNKC INAFIINNHDI;

			private bool ONIGCJKNCPL;

			private bool JOGFHAGBKMP;

			public bool PKDGPAJBEAC
			{
				get
				{
					if (IGGJIGCDGHA == null)
					{
						return INAFIINNHDI != null;
					}
					return true;
				}
			}

			private void BEHPOLEDEPF(object DMLAAAJAFLL)
			{
				JOGFHAGBKMP = true;
				DCNMNKGLBMK();
			}

			private void DCNMNKGLBMK()
			{
				if (ONIGCJKNCPL && JOGFHAGBKMP)
				{
					OFCHJEBIIKP();
					FPMOHCOMAPC?.Invoke();
				}
			}

			private void KDPHPBJGHHI(object DMLAAAJAFLL)
			{
				ONIGCJKNCPL = true;
				DCNMNKGLBMK();
			}

			public CNGGGMNLDFK(Action FPMOHCOMAPC)
			{
				this.FPMOHCOMAPC = FPMOHCOMAPC;
			}

			public void Start()
			{
				OFCHJEBIIKP();
				ONIGCJKNCPL = false;
				JOGFHAGBKMP = false;
				IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(10f, KDPHPBJGHHI);
				INAFIINNHDI = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(120, BEHPOLEDEPF);
			}

			public void OFCHJEBIIKP()
			{
				IGGJIGCDGHA?.OFCHJEBIIKP();
				IGGJIGCDGHA = null;
				INAFIINNHDI?.OFCHJEBIIKP();
				INAFIINNHDI = null;
				ONIGCJKNCPL = false;
				JOGFHAGBKMP = false;
			}
		}

		private const int EKBHLHACOJD = 120;

		private const int FCLKDPPGIHC = 10000;

		private const int OLNKANHMHDN = 20;

		private int HICDADAOKIL;

		private bool LELMHODPBLN;

		private bool FOODLHFMIGN;

		private readonly CNGGGMNLDFK GPHMLNBPOHI;

		private GameObject KGILFKJGMPF;

		private readonly CNGGGMNLDFK KJCKHNCDJCI;

		public int EPFFDDPADLE => 10000;

		public void DFIHOGBGGCL()
		{
			FOODLHFMIGN = true;
		}

		public void KABDKCMGNEC()
		{
			FOODLHFMIGN = false;
			LELMHODPBLN = false;
			HICDADAOKIL = 0;
			GPHMLNBPOHI.OFCHJEBIIKP();
			LoggerHelper.Info("[Tutorial] 容错遮挡计数重置");
		}

		public void AGPKIANAALG()
		{
			KGILFKJGMPF = null;
			KJCKHNCDJCI.OFCHJEBIIKP();
		}

		private void FKHMNGANMDA()
		{
			LELMHODPBLN = true;
			LoggerHelper.Info($"[Tutorial] 点击遮挡宽限期结束, 开始计数    Frame:{Time.frameCount}");
		}

		public void AIGDFCCINAJ()
		{
			if (!FOODLHFMIGN)
			{
				return;
			}
			if (!LELMHODPBLN)
			{
				if (!GPHMLNBPOHI.PKDGPAJBEAC)
				{
					GPHMLNBPOHI.Start();
				}
				return;
			}
			HICDADAOKIL++;
			LoggerHelper.Info($"[Tutorial] 点击遮挡计数: {HICDADAOKIL}, {20}后触发容错机制!");
			if (HICDADAOKIL > 20)
			{
				Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"引导阻挡次数大于{20}！");
			}
		}

		private void PEBEGPPNKOA()
		{
			GameObject kGILFKJGMPF = KGILFKJGMPF;
			AGPKIANAALG();
			if (!BJFDOJOFELG.GHAAGJAKKKI(kGILFKJGMPF))
			{
				Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"触发容错机制，过了一定时间后GoTarget不可见！   {ENGMGLPAKGK.LFABLBHJIIM(kGILFKJGMPF)}    Frame:{Time.frameCount}");
			}
			else
			{
				LoggerHelper.Info($"[Tutorial] GoTarget可见, 容错计时取消   {ENGMGLPAKGK.LFABLBHJIIM(kGILFKJGMPF)}    Frame:{Time.frameCount}");
			}
		}

		public OODHCMKPKKK()
		{
			GPHMLNBPOHI = new CNGGGMNLDFK(FKHMNGANMDA);
			KJCKHNCDJCI = new CNGGGMNLDFK(PEBEGPPNKOA);
		}

		public void MEJOIDPEHDG(GameObject KMACLHNAHAC)
		{
			AGPKIANAALG();
			if ((bool)KMACLHNAHAC && !KECMOMBLHJL.DDKKIEHMBEG)
			{
				LoggerHelper.Info($"[Tutorial] 容错计时开始   {ENGMGLPAKGK.LFABLBHJIIM(KMACLHNAHAC)}    Frame:{Time.frameCount}");
				KGILFKJGMPF = KMACLHNAHAC;
				KJCKHNCDJCI.Start();
			}
		}
	}

	public class GMFHKMDFNNL : IKLPOKMGCBC
	{
		private enum IAABHFCFANM
		{
			None,
			ReadyBlocked,
			OtherBlocked
		}

		private struct IPLJOLPOFEI(uint BKKFAHBKMGN, Action<bool> HNLPNIFPNNG)
		{
			public readonly uint NBEHNODMOJC = BKKFAHBKMGN;

			public readonly Action<bool> JBOIJIJMKMO = HNLPNIFPNNG;
		}

		[CompilerGenerated]
		private sealed class OKJNAGALFBI
		{
			public GMFHKMDFNNL _003C_003E4__this;

			public uint timingId;

			internal void DLMCFFPMNMK()
			{
				_003C_003E4__this.KMGCKGFIOMM(timingId);
			}

			public OKJNAGALFBI()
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
		private struct ODFOCGFLGPO : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public GMFHKMDFNNL _003C_003E4__this;

			public uint groupId;

			private UniTask<bool>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				GMFHKMDFNNL gMFHKMDFNNL = _003C_003E4__this;
				bool result;
				try
				{
					UniTask<bool>.Awaiter awaiter;
					if (num != 0)
					{
						gMFHKMDFNNL.IPHPEKGJPCE.Clear();
						awaiter = gMFHKMDFNNL.AIHAFIJOANP(groupId).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					result = awaiter.GetResult();
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(result);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[CompilerGenerated]
		private sealed class PEFEAIGAIAK
		{
			public DKOELFLDODN tutorialMainData;

			public GMFHKMDFNNL _003C_003E4__this;

			public uint groupId;

			public int stackCount;

			public PEFEAIGAIAK()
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

			internal void KBEGOGPEKEE()
			{
				if (tutorialMainData.IHCHOJFOAAJ != 2)
				{
					return;
				}
				LoggerHelper.Error("<color=red>[Tutorial] 尝试自动普抽池单抽!!!</color>");
				CAAEMOBIIPM dKMPBDOFJNA = new CAAEMOBIIPM
				{
					BCHKCJMBCJF = 1001u
				};
				Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, (int gachaCode) =>
				{
					LoggerHelper.Error($"<color=red>[Tutorial] 单抽服务器返回值:{gachaCode}</color>");
					bool flag = Singleton<AccountNetCmdHandler>.Instance.IsLogin();
					bool flag2 = Singleton<AccountNetCmdHandler>.Instance.PJKOKGNGKFF == AccountNetCmdHandler.BKPJNFMKPHD.eLogOut;
					if (!flag | flag2)
					{
						LoggerHelper.Error($"[Tutorial] 当前不在登录状态：isLogin={flag}  isLogout={flag2}");
					}
					else
					{
						if (!Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(1022u))
						{
							if (!gachaCode.PDGJBGCPCDD())
							{
								LoggerHelper.Error("<color=red>[Tutorial] 抽卡失败, 尝试再次抽卡!</color>");
								_003C_003E4__this.AIHAFIJOANP(groupId, ++stackCount);
								return;
							}
						}
						else
						{
							LoggerHelper.Error("<color=red>[Tutorial] 已获得了克罗利科</color>");
						}
						LoggerHelper.Error("<color=red>[Tutorial] 服务器确认普抽池单抽成功!!!</color>");
						Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
						Singleton<BPEPFPEMNPD>.Instance.BPHNMCHFPIF(tutorialMainData.KHFGLHBFLCD, _003C_003E4__this.INDEKEJGNPI, null, IGFDKGHPMNP: true);
						foreach (UniTaskCompletionSource<bool> item in _003C_003E4__this.IPHPEKGJPCE)
						{
							item.TrySetResult(result: true);
						}
						_003C_003E4__this.IPHPEKGJPCE.Clear();
						KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN();
						if (mCCHHLJGDBF != null)
						{
							if (mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 563 || mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 586)
							{
								LoggerHelper.Error("<color=red>[Tutorial] 自动回到主界面</color>");
								Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
							}
							else
							{
								LoggerHelper.Error($"<color=red>[Tutorial] [QA请提bug] 抽卡容错时玩家在其他界面？{mCCHHLJGDBF}</color>");
							}
						}
					}
				});
			}

			internal void BANEEMMKDPO(int gachaCode)
			{
				LoggerHelper.Error($"<color=red>[Tutorial] 单抽服务器返回值:{gachaCode}</color>");
				bool flag = Singleton<AccountNetCmdHandler>.Instance.IsLogin();
				bool flag2 = Singleton<AccountNetCmdHandler>.Instance.PJKOKGNGKFF == AccountNetCmdHandler.BKPJNFMKPHD.eLogOut;
				if (!flag | flag2)
				{
					LoggerHelper.Error($"[Tutorial] 当前不在登录状态：isLogin={flag}  isLogout={flag2}");
					return;
				}
				if (!Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(1022u))
				{
					if (!gachaCode.PDGJBGCPCDD())
					{
						LoggerHelper.Error("<color=red>[Tutorial] 抽卡失败, 尝试再次抽卡!</color>");
						_003C_003E4__this.AIHAFIJOANP(groupId, ++stackCount);
						return;
					}
				}
				else
				{
					LoggerHelper.Error("<color=red>[Tutorial] 已获得了克罗利科</color>");
				}
				LoggerHelper.Error("<color=red>[Tutorial] 服务器确认普抽池单抽成功!!!</color>");
				Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
				Singleton<BPEPFPEMNPD>.Instance.BPHNMCHFPIF(tutorialMainData.KHFGLHBFLCD, _003C_003E4__this.INDEKEJGNPI, null, IGFDKGHPMNP: true);
				foreach (UniTaskCompletionSource<bool> item in _003C_003E4__this.IPHPEKGJPCE)
				{
					item.TrySetResult(result: true);
				}
				_003C_003E4__this.IPHPEKGJPCE.Clear();
				KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN();
				if (mCCHHLJGDBF != null)
				{
					if (mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 563 || mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 586)
					{
						LoggerHelper.Error("<color=red>[Tutorial] 自动回到主界面</color>");
						Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
					}
					else
					{
						LoggerHelper.Error($"<color=red>[Tutorial] [QA请提bug] 抽卡容错时玩家在其他界面？{mCCHHLJGDBF}</color>");
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class INDHHFADMKO
		{
			public uint pageId;

			public PEFEAIGAIAK CS_0024_003C_003E8__locals1;

			public INDHHFADMKO()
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
		private sealed class FPGNCGNDELD
		{
			public NGMJHIMHDBK pageData;

			public INDHHFADMKO CS_0024_003C_003E8__locals2;

			internal void HIBHLMLDGLJ(int resultCode)
			{
				LoggerHelper.Error($"<color=red>[Tutorial] 道具领取服务器返回值:{resultCode}</color>");
				bool flag = Singleton<AccountNetCmdHandler>.Instance.IsLogin();
				bool flag2 = Singleton<AccountNetCmdHandler>.Instance.PJKOKGNGKFF == AccountNetCmdHandler.BKPJNFMKPHD.eLogOut;
				if (!flag | flag2)
				{
					LoggerHelper.Error($"[Tutorial] 当前不在登录状态：isLogin={flag}  isLogout={flag2}");
					return;
				}
				if (resultCode.PDGJBGCPCDD())
				{
					LoggerHelper.Error("<color=red>[Tutorial] 服务器确认引导发放道具!     " + ((object)pageData.DLJJIPNKNOD).NGIDNAJGJGE() + "</color>");
					Singleton<BPEPFPEMNPD>.Instance.FMFJJJCMFHN(CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.INDEKEJGNPI, CS_0024_003C_003E8__locals2.pageId);
				}
				if (!Singleton<BPEPFPEMNPD>.Instance.PDFNJAHLJND(CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.INDEKEJGNPI, CS_0024_003C_003E8__locals2.pageId))
				{
					if (!resultCode.PDGJBGCPCDD())
					{
						LoggerHelper.Error($"[Tutorial] 领取道具失败, 尝试再次领取!    pageId:{CS_0024_003C_003E8__locals2.pageId}");
						GMFHKMDFNNL gMFHKMDFNNL = CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this;
						uint dONIJOKCEHD = CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.groupId;
						int num = CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.stackCount + 1;
						CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.stackCount = num;
						gMFHKMDFNNL.AIHAFIJOANP(dONIJOKCEHD, num);
						return;
					}
				}
				else
				{
					LoggerHelper.Error("<color=red>[Tutorial] 通过界面请求获得了道具</color>");
				}
				if (Singleton<BPEPFPEMNPD>.Instance.CHBHOPHEGHL(CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.INDEKEJGNPI, CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.tutorialMainData.KHFGLHBFLCD))
				{
					LoggerHelper.Error($"<color=red>[Tutorial] 完成后无视后续回调  {CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.tutorialMainData}</color>");
					foreach (UniTaskCompletionSource<bool> item in CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.IPHPEKGJPCE)
					{
						item.TrySetResult(result: true);
					}
					CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.IPHPEKGJPCE.Clear();
					return;
				}
				if (CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.tutorialMainData.IHCHOJFOAAJ == 2)
				{
					CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.KBEGOGPEKEE();
					return;
				}
				foreach (uint item2 in CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.tutorialMainData.GIEDGHCPHFO)
				{
					if (Singleton<BPEPFPEMNPD>.Instance.PDFNJAHLJND(CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.INDEKEJGNPI, item2))
					{
						CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.DIFPJDGPKCA.Add(item2);
					}
				}
				if (!CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.DIFPJDGPKCA.SetEquals(CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.tutorialMainData.GIEDGHCPHFO))
				{
					return;
				}
				Singleton<BPEPFPEMNPD>.Instance.BPHNMCHFPIF(CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.tutorialMainData.KHFGLHBFLCD, CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.INDEKEJGNPI, null, IGFDKGHPMNP: true);
				foreach (UniTaskCompletionSource<bool> item3 in CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.IPHPEKGJPCE)
				{
					item3.TrySetResult(result: true);
				}
				CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.IPHPEKGJPCE.Clear();
				CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.DIFPJDGPKCA.Clear();
			}

			public FPGNCGNDELD()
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
		private struct DDCJEAHJJHC : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public GMFHKMDFNNL _003C_003E4__this;

			private UniTask<bool>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				GMFHKMDFNNL gMFHKMDFNNL = _003C_003E4__this;
				bool result;
				try
				{
					UniTask<bool>.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = gMFHKMDFNNL.AIHAFIJOANP(gMFHKMDFNNL.OOFIIEMNJEE).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					result = awaiter.GetResult();
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(result);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct NKBHNEDCPAP : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

			public NKLPIPAEHCL systemGuideCmdData;

			public bool needThrow;

			public GMFHKMDFNNL _003C_003E4__this;

			public CancellationToken cts;

			public bool waitForReady;

			private UniTask<GameObject>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				GMFHKMDFNNL gMFHKMDFNNL = _003C_003E4__this;
				GameObject result;
				try
				{
					try
					{
						UniTask<GameObject>.Awaiter awaiter;
						if (num != 0)
						{
							awaiter = LKICLAMJBMO.MKGJHOMCNJL(systemGuideCmdData, needThrow, gMFHKMDFNNL.INDEKEJGNPI, cts, waitForReady).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						else
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
						}
						result = awaiter.GetResult();
					}
					catch (OperationCanceledException)
					{
						throw;
					}
					catch (Exception ex2)
					{
						gMFHKMDFNNL.PLNEBECHPPC(ex2.ToString());
						result = null;
					}
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(result);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[CompilerGenerated]
		private uint MIICDNONFCJ__BackingField;

		[CompilerGenerated]
		private uint DAMGBFEDBJI__BackingField;

		private readonly Dictionary<uint, FFPKNODIGDP> LHGOGKOFDKP = new Dictionary<uint, FFPKNODIGDP>();

		private readonly Queue<IPLJOLPOFEI> CHLHMMNOBFB = new Queue<IPLJOLPOFEI>();

		private uint EFGIGNOPAKD;

		private AKDLOBBNMIM[] OEDAHHDGKNK = new AKDLOBBNMIM[40];

		private readonly Dictionary<uint, AKDLOBBNMIM> HAIAIJKHHGC = new Dictionary<uint, AKDLOBBNMIM>();

		private readonly HashSet<uint> JLADENJJELF = new HashSet<uint>();

		private readonly HashSet<uint> KFBFAIGCHBG = new HashSet<uint>();

		private readonly List<UniTaskCompletionSource<bool>> IPHPEKGJPCE = new List<UniTaskCompletionSource<bool>>();

		private readonly HashSet<uint> DIFPJDGPKCA = new HashSet<uint>();

		private readonly EKNANLHNNJD FPHEKLDDPNM = new EKNANLHNNJD();

		private bool POKCHNOHNHO;

		private bool BFIJJKFBFFI;

		public uint GBFIMNMDFEB
		{
			[CompilerGenerated]
			get
			{
				return MIICDNONFCJ__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				MIICDNONFCJ__BackingField = value;
			}
		}

		public uint HHOLJIDFHFL
		{
			[CompilerGenerated]
			get
			{
				return DAMGBFEDBJI__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				DAMGBFEDBJI__BackingField = value;
			}
		}

		protected override ADMOHHHBPKL INDEKEJGNPI
		{
			get
			{
				/*Error: Stack underflow*/;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}
		}

		private bool LMNBOOHHLGJ(OBDMFLALOEH DMLAAAJAFLL)
		{
			if (DMLAAAJAFLL.AGEFEIHNPDF == null || DMLAAAJAFLL.AGEFEIHNPDF.Count == 0)
			{
				return true;
			}
			foreach (uint item in DMLAAAJAFLL.AGEFEIHNPDF)
			{
				BOACEKDIAHJ dataById = LKPKEOCIFAI.ILBNGCHFPGJ.GetDataById(item);
				switch (dataById.PAPJDGEPNMB)
				{
				case 1u:
				{
					if (!uint.TryParse(dataById.EIJHCFIFEOE, out var result2))
					{
						LoggerHelper.Error(string.Format("[Tutorial - {0}] {1}: {2}解析错误, 请检查表格SystemClientConditionId:{3}的type字段!", INDEKEJGNPI, "type", dataById.PAPJDGEPNMB, dataById.IHCHOJFOAAJ));
						return false;
					}
					EOICOPLMKAL eOICOPLMKAL2 = Singleton<JPNCPBHPNLA>.Instance.EGJIMMJDCPM();
					if (eOICOPLMKAL2 == null)
					{
						LoggerHelper.Error("gunCmdData is null!");
						return false;
					}
					if (eOICOPLMKAL2.IHCHOJFOAAJ != result2)
					{
						return false;
					}
					break;
				}
				case 2u:
				{
					EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(BarrackHelper.JNODPEICECO.AOGLCINKCFP);
					if (eOICOPLMKAL == null)
					{
						LoggerHelper.Error($"gunCmdData is null! GunId: {BarrackHelper.JNODPEICECO.AOGLCINKCFP}");
						return false;
					}
					if (eOICOPLMKAL.GOOJKACKHMK == null)
					{
						LoggerHelper.Error($"gunCmdData.WeaponData is null! GunId: {BarrackHelper.JNODPEICECO.AOGLCINKCFP}");
						return false;
					}
					if (eOICOPLMKAL.GOOJKACKHMK.BNNAFAOJJNA == null)
					{
						LoggerHelper.Error($"gunCmdData.WeaponData.WeaponPartList is null! GunId: {BarrackHelper.JNODPEICECO.AOGLCINKCFP}");
						return false;
					}
					if (eOICOPLMKAL.GOOJKACKHMK.BNNAFAOJJNA.Count == 0)
					{
						return false;
					}
					if (eOICOPLMKAL.GOOJKACKHMK.BNNAFAOJJNA.get_Item(0) == null)
					{
						return false;
					}
					break;
				}
				case 3u:
				{
					if (!int.TryParse(dataById.BGHNGDJOPPC, out var result5))
					{
						LoggerHelper.Error($"[Tutorial - {INDEKEJGNPI}] clientConditionData.param1 解析错误! id: {dataById.IHCHOJFOAAJ}");
						return false;
					}
					if (Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM == 0)
					{
						LoggerHelper.Error("[Tutorial] 当前主界面背景Id == 0！");
						return false;
					}
					if (Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM != result5)
					{
						return false;
					}
					break;
				}
				case 4u:
				{
					List<EOICOPLMKAL> list = Singleton<JPNCPBHPNLA>.Instance.AIHNOHMJAKL;
					bool flag = false;
					foreach (EOICOPLMKAL item2 in list)
					{
						flag |= item2.GOOJKACKHMK.NEJDNEKNEOL();
						if (flag)
						{
							break;
						}
					}
					if (flag)
					{
						return false;
					}
					break;
				}
				case 5u:
				{
					long num3 = BarrackHelper.JNODPEICECO.AOGLCINKCFP;
					if (!Singleton<HGEHPKLBIDM>.Instance.FECKALODODI((uint)num3))
					{
						return false;
					}
					break;
				}
				case 6u:
				{
					long num5 = BarrackHelper.JNODPEICECO.AOGLCINKCFP;
					if (!Singleton<HGEHPKLBIDM>.Instance.FLHJDEMNJOP((uint)num5))
					{
						return false;
					}
					break;
				}
				case 7u:
				{
					long num4 = BarrackHelper.JNODPEICECO.AOGLCINKCFP;
					EOICOPLMKAL eOICOPLMKAL3 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num4);
					if (!Singleton<HGEHPKLBIDM>.Instance.IHKJMAOKMFO((uint)num4, (uint)(eOICOPLMKAL3.JJDBINEHHEK + 1)))
					{
						return false;
					}
					break;
				}
				case 9u:
				{
					int num = Singleton<KOBBPNOHLFJ>.Instance.EMGAKHHAMOA()?.Count ?? 0;
					uint num2 = PLNOKHGIEKN.AODEFIIINDE(LGKMAACCKOO.GunWeapon);
					if (num >= num2)
					{
						return false;
					}
					break;
				}
				case 10u:
				{
					if (!uint.TryParse(dataById.BGHNGDJOPPC, out var result3))
					{
						LoggerHelper.Error($"[Tutorial - {INDEKEJGNPI}] clientConditionData.param1 解析错误! id: {dataById.IHCHOJFOAAJ}");
						return false;
					}
					if (!uint.TryParse(dataById.MLFAICGELIL, out var result4))
					{
						LoggerHelper.Error($"[Tutorial - {INDEKEJGNPI}] clientConditionData.param2 解析错误! id: {dataById.IHCHOJFOAAJ}");
						return false;
					}
					List<uint> list2 = Singleton<LCHCJLPEHJI>.Instance.GMAAPHPKCEL();
					if (list2 == null || list2.Count == 0)
					{
						return false;
					}
					if (!list2.Contains(result3))
					{
						return false;
					}
					if ((long)Singleton<NAPNGFEDADM>.Instance.DKBLOCMJINJ(result3) != result4)
					{
						return false;
					}
					break;
				}
				case 12u:
				{
					if (!uint.TryParse(dataById.BGHNGDJOPPC, out var result))
					{
						LoggerHelper.Error($"[Tutorial - {INDEKEJGNPI}] clientConditionData.param1 解析错误! id: {dataById.IHCHOJFOAAJ}");
						return false;
					}
					if (result == 1)
					{
						if (!Singleton<BGOLELMCJCK>.Instance.JOOBFFIAAOM())
						{
							return false;
						}
						break;
					}
					LoggerHelper.Error($"[Tutorial - {INDEKEJGNPI}] clientConditionData.param1 未定义的id: {dataById.IHCHOJFOAAJ}");
					return false;
				}
				case 13u:
					if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() != 0)
					{
						return false;
					}
					break;
				default:
					LoggerHelper.Error(string.Format("[Tutorial - {0}] clientConditionId: {1} 未实现{2}:{3}类型!", INDEKEJGNPI, dataById.IHCHOJFOAAJ, "type", dataById.PAPJDGEPNMB));
					return false;
				case 8u:
					break;
				}
			}
			return true;
		}

		protected override bool MGKICJFHEEK()
		{
			if (LMJOHLCNKHD)
			{
				return false;
			}
			if (CHLHMMNOBFB.Count == 0)
			{
				return false;
			}
			IPLJOLPOFEI iPLJOLPOFEI = CHLHMMNOBFB.Dequeue();
			return NAHGHDNBJKN(iPLJOLPOFEI.NBEHNODMOJC, iPLJOLPOFEI.JBOIJIJMKMO);
		}

		public GameObject MKGJHOMCNJL(List<KeyValuePair<string, int>> LOOCCIJLAMI, bool PJPIKNJBDFN = true)
		{
			return LKICLAMJBMO.MKGJHOMCNJL(LOOCCIJLAMI, PJPIKNJBDFN, INDEKEJGNPI);
		}

		public bool FNBAFEHNDMP(uint NEJIDECLNML)
		{
			OIDFOGCIPKO();
			if (!LHGOGKOFDKP.ContainsKey(NEJIDECLNML))
			{
				return false;
			}
			HHOLJIDFHFL = NEJIDECLNML;
			uint bKKFAHBKMGN = LHGOGKOFDKP.get_Item(NEJIDECLNML).IHCHOJFOAAJ;
			bool flag = NAHGHDNBJKN(bKKFAHBKMGN);
			if (!flag)
			{
				HHOLJIDFHFL = 0u;
			}
			return flag;
		}

		[AsyncStateMachine(typeof(ODFOCGFLGPO))]
		protected override UniTask<bool> IJANODCBOOD(uint DONIJOKCEHD)
		{
			ODFOCGFLGPO stateMachine = default;
			stateMachine._003C_003E4__this = this;
			stateMachine.groupId = DONIJOKCEHD;
			stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			stateMachine._003C_003E1__state = -1;
			AsyncUniTaskMethodBuilder<bool> asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
			asyncUniTaskMethodBuilder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		protected override void GHEIALLOOPL()
		{
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI) ?? Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
			if (mCCHHLJGDBF == null)
			{
				LoggerHelper.Error(string.Format("[Tutorial - {0}] {1} is null!", INDEKEJGNPI, "topUI"));
			}
			else
			{
				if (Singleton<POIKMNKBCAF>.Instance.HJPGMAACCHJ)
				{
					return;
				}
				if (EFGIGNOPAKD == mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG && MGGFODJGNNK != 202)
				{
					KCNOJELENCL dataById = LKPKEOCIFAI.HHLGOKBEMOE.GetDataById((int)MGGFODJGNNK);
					if (dataById == null)
					{
						return;
					}
					bool flag = false;
					foreach (uint item in dataById.BJHIGAPDGBP)
					{
						NGMJHIMHDBK dataById2 = LKPKEOCIFAI.HGLGBJNGGHP.GetDataById(item);
						flag |= dataById2.MAFCOOCCNNC == 1;
					}
					if (!flag)
					{
						return;
					}
				}
				bool flag2 = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.Default).IDLOKGAFPPL;
				bool flag3 = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI).IDLOKGAFPPL;
				if (!(flag2 | flag3) && !mCCHHLJGDBF.BDMIKEEGEHP)
				{
					FNBAFEHNDMP((uint)mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG);
				}
			}
		}

		private bool KMGCKGFIOMM(uint BKKFAHBKMGN, Action<bool> HNLPNIFPNNG = null)
		{
			try
			{
				if (!HKMICDNABKM())
				{
					HNLPNIFPNNG?.Invoke(obj: false);
					return false;
				}
				uint num = DLJNHPNLECH(BKKFAHBKMGN);
				OBDMFLALOEH dataById = LKPKEOCIFAI.HNBLPIIEGGP.GetDataById(num, ignoreEmpty: true);
				bool flag = false;
				if (dataById != null)
				{
					IDLMFADLPEJ gAOOALCOPGM = new IDLMFADLPEJ
					{
						PHEPEJHFIEA = dataById.KHFANCPCPFE
					};
					flag = PEJPHLNAGGN(num, HNLPNIFPNNG, gAOOALCOPGM);
				}
				if (flag)
				{
					GBFIMNMDFEB = BKKFAHBKMGN;
				}
				else
				{
					HNLPNIFPNNG?.Invoke(obj: false);
				}
				return flag;
			}
			catch (Exception ex)
			{
				HNLPNIFPNNG?.Invoke(obj: false);
				Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC(ex.ToString());
				return false;
			}
		}

		protected override bool HKMICDNABKM()
		{
			return MCDAAMNIFIB() == IAABHFCFANM.None;
		}

		protected override void OPFHMCCCAEC(uint DDDBJCFCICI)
		{
			try
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(301106u, DDDBJCFCICI);
			}
			catch (Exception arg)
			{
				LoggerHelper.Error($"[Tutorial - System] 报错：GuideEvent.SystemTutorialShowTutorialPage {arg}");
			}
		}

		public bool HIDCCJGIKLP()
		{
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN(KOOODOBOGBA.OFPKOLFGBEM.BattleUI) ?? Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN();
			if (mCCHHLJGDBF == null)
			{
				return false;
			}
			OIDFOGCIPKO();
			NGEPOGMOPDI();
			uint nHKPCEKHMKG = (uint)mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG;
			if (!JLADENJJELF.Contains(nHKPCEKHMKG))
			{
				return false;
			}
			if (!HKMICDNABKM())
			{
				return false;
			}
			if (!LHGOGKOFDKP.ContainsKey(nHKPCEKHMKG))
			{
				return false;
			}
			HHOLJIDFHFL = nHKPCEKHMKG;
			uint kABNCFELFCB = LHGOGKOFDKP.get_Item(nHKPCEKHMKG).IHCHOJFOAAJ;
			uint dONIJOKCEHD = DLJNHPNLECH(kABNCFELFCB);
			return GKADGEHJNBE(dONIJOKCEHD);
		}

		protected override void OIONLIMGJOB()
		{
			KFBFAIGCHBG.Clear();
			foreach (UniTaskCompletionSource<bool> item in IPHPEKGJPCE)
			{
				item.TrySetCanceled();
			}
			IPHPEKGJPCE.Clear();
			DIFPJDGPKCA.Clear();
			GBFIMNMDFEB = 0u;
			HHOLJIDFHFL = 0u;
			EFGIGNOPAKD = 0u;
			CHLHMMNOBFB.Clear();
			LHGOGKOFDKP.Clear();
			HAIAIJKHHGC.Clear();
			JLADENJJELF.Clear();
			Array.Clear(OEDAHHDGKNK, 0, OEDAHHDGKNK.Length);
			POKCHNOHNHO = false;
			BFIJJKFBFFI = false;
			FPHEKLDDPNM.CIHOBLAFLGL();
		}

		private IAABHFCFANM MCDAAMNIFIB()
		{
			if (!base.HKMICDNABKM())
			{
				return IAABHFCFANM.OtherBlocked;
			}
			if (Singleton<POIKMNKBCAF>.Instance.HJPGMAACCHJ)
			{
				return IAABHFCFANM.OtherBlocked;
			}
			if (KECMOMBLHJL.DDKKIEHMBEG)
			{
				return IAABHFCFANM.OtherBlocked;
			}
			if (Singleton<FBMILMFLJFI>.Instance.KJOAHIMOBKN)
			{
				return IAABHFCFANM.OtherBlocked;
			}
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN(KOOODOBOGBA.OFPKOLFGBEM.BattleUI) ?? Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN();
			if (mCCHHLJGDBF == null)
			{
				return IAABHFCFANM.OtherBlocked;
			}
			if (mCCHHLJGDBF.HHGKCNAGDMH)
			{
				return IAABHFCFANM.OtherBlocked;
			}
			if (!mCCHHLJGDBF.INENOKDFMBI())
			{
				return IAABHFCFANM.ReadyBlocked;
			}
			return IAABHFCFANM.None;
		}

		public override bool PEJPHLNAGGN(uint DONIJOKCEHD, Action<bool> HNLPNIFPNNG = null, IDLMFADLPEJ GAOOALCOPGM = default(IDLMFADLPEJ))
		{
			KCNOJELENCL dataById = LKPKEOCIFAI.HHLGOKBEMOE.GetDataById(DONIJOKCEHD, ignoreEmpty: true);
			if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
			{
				return false;
			}
			if (new NKLPIPAEHCL(LKPKEOCIFAI.HGLGBJNGGHP.GetDataById(dataById.BJHIGAPDGBP[0])).OOKEJGOGFFC == NBMNIIABCEE.ClickUiHighlight && dataById.BJHIGAPDGBP.Count > 1)
			{
				LoggerHelper.Error($"[Tutorial - {INDEKEJGNPI}] 弱引导只能有一个Page  GroupId: {DONIJOKCEHD}");
			}
			if (DONIJOKCEHD != 0 && KFBFAIGCHBG.Contains(DONIJOKCEHD))
			{
				PLNEBECHPPC($"尝试触发已经执行过的引导！   groupId:{DONIJOKCEHD}");
				return false;
			}
			OBDMFLALOEH dataById2 = LKPKEOCIFAI.HNBLPIIEGGP.GetDataById(DONIJOKCEHD);
			if (dataById2 != null && dataById2.ELNMBEAJDIH)
			{
				GAOOALCOPGM = new IDLMFADLPEJ
				{
					PHEPEJHFIEA = true,
					MMIFIKPLGBF = true,
					BNJFFKPALHN = true
				};
			}
			return base.PEJPHLNAGGN(DONIJOKCEHD, HNLPNIFPNNG, GAOOALCOPGM);
		}

		private bool EOFIJADENJD(uint DONIJOKCEHD)
		{
			if (DONIJOKCEHD == 0)
			{
				return false;
			}
			KCNOJELENCL dataById = LKPKEOCIFAI.HHLGOKBEMOE.GetDataById(DONIJOKCEHD);
			if (dataById == null)
			{
				return false;
			}
			bool flag = false;
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				NGMJHIMHDBK dataById2 = LKPKEOCIFAI.HGLGBJNGGHP.GetDataById(item);
				if (dataById2 != null)
				{
					flag |= dataById2.OOKEJGOGFFC == NBMNIIABCEE.ClickUiHighlight;
				}
			}
			if (flag && dataById.BJHIGAPDGBP.Count > 1)
			{
				LoggerHelper.Error($"[Tutorial - {INDEKEJGNPI}] [策划bug] 弱引导在一个Group中只能有一个Page    GroupId:{DONIJOKCEHD}");
				return false;
			}
			return flag;
		}

		public bool POHNFEPEGPG(uint DONIJOKCEHD)
		{
			return HBPFDOJLPLH(DONIJOKCEHD)?.JJOHADAKGIM ?? false;
		}

		private void NGEPOGMOPDI()
		{
			if (BFIJJKFBFFI || LKPKEOCIFAI.HNBLPIIEGGP == null)
			{
				return;
			}
			foreach (OBDMFLALOEH item in LKPKEOCIFAI.HNBLPIIEGGP.GetList())
			{
				if (EOFIJADENJD(item.IHCHOJFOAAJ))
				{
					FFPKNODIGDP dataById = LKPKEOCIFAI.HIPGKIOHBAP.GetDataById(item.KABNCFELFCB);
					if (dataById != null && dataById.PKEGLMIMGBJ != 0)
					{
						JLADENJJELF.Add(dataById.PKEGLMIMGBJ);
					}
				}
			}
			BFIJJKFBFFI = true;
		}

		protected override void BMJDJBAKBBG()
		{
			if (OOFIIEMNJEE != 0 && !EOFIJADENJD(OOFIIEMNJEE) && !HCOFMDLCOBC.PHEPEJHFIEA)
			{
				KFBFAIGCHBG.Add(OOFIIEMNJEE);
			}
			EFGIGNOPAKD = HHOLJIDFHFL;
			GBFIMNMDFEB = 0u;
			HHOLJIDFHFL = 0u;
			ECKABBNBPNG eCKABBNBPNG = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<ECKABBNBPNG>(LODPNJFOIBN.UISystemTutorialDialog, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
			if (eCKABBNBPNG != null)
			{
				eCKABBNBPNG.HMOFOGPNMMH();
				eCKABBNBPNG.FCHGPGONDMM(KGLHBNLBMMA: false);
			}
		}

		public bool NCPLKGODLOH()
		{
			return EOFIJADENJD(OOFIIEMNJEE);
		}

		public bool GHAAGJAKKKI(GameObject NMOLHGOHBMJ)
		{
			if (NMOLHGOHBMJ == null)
			{
				LoggerHelper.Info("[Tutorial] CheckTargetVisible target为空!");
				return false;
			}
			if (!NMOLHGOHBMJ.activeInHierarchy)
			{
				LoggerHelper.Info("[Tutorial] CheckTargetVisible target未激活状态activeInHierarchy");
				return false;
			}
			if (Singleton<KOOODOBOGBA>.Instance.NHBKFPJPKDB())
			{
				LoggerHelper.Info("[Tutorial] CheckTargetVisible IsLoadingOpen");
				return false;
			}
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			string text = ENGMGLPAKGK.LFABLBHJIIM(NMOLHGOHBMJ);
			if (mCCHHLJGDBF == null || !text.Contains(mCCHHLJGDBF.MLLNNPOCEDM.name))
			{
				mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
				if (mCCHHLJGDBF == null || !text.Contains(mCCHHLJGDBF.MLLNNPOCEDM.name))
				{
					LoggerHelper.Info("[Tutorial] CheckTargetVisible target不在TopUI");
					return false;
				}
			}
			RectTransform component = Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.GetComponent<RectTransform>();
			Vector3 vector = Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.worldCamera.WorldToScreenPoint(NMOLHGOHBMJ.transform.position);
			if (!RectTransformUtility.RectangleContainsScreenPoint(component, vector, Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.worldCamera))
			{
				LoggerHelper.Info("[Tutorial] CheckTargetVisible target不在屏幕内");
				return false;
			}
			return true;
		}

		public bool GKADGEHJNBE(uint DONIJOKCEHD, Action<bool> HNLPNIFPNNG = null)
		{
			KCNOJELENCL dataById = LKPKEOCIFAI.HHLGOKBEMOE.GetDataById(DONIJOKCEHD, ignoreEmpty: true);
			if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
			{
				return false;
			}
			NKLPIPAEHCL nKLPIPAEHCL = new NKLPIPAEHCL(LKPKEOCIFAI.HGLGBJNGGHP.GetDataById(dataById.BJHIGAPDGBP[0]));
			if (nKLPIPAEHCL.OOKEJGOGFFC != NBMNIIABCEE.ClickUiHighlight)
			{
				return false;
			}
			if (dataById.BJHIGAPDGBP.Count > 1)
			{
				LoggerHelper.Error($"[Tutorial - {INDEKEJGNPI}] 弱引导只能有一个Page  GroupId: {DONIJOKCEHD}");
				return false;
			}
			GameObject result = MKGJHOMCNJL(nKLPIPAEHCL, PJPIKNJBDFN: true, default, DDPIONCKECG: false).GetAwaiter().GetResult();
			if (!GHAAGJAKKKI(result))
			{
				return false;
			}
			return base.PEJPHLNAGGN(DONIJOKCEHD, HNLPNIFPNNG, default);
		}

		[AsyncStateMachine(typeof(DDCJEAHJJHC))]
		protected override UniTask<bool> FLOHEBIJEHN()
		{
			DDCJEAHJJHC stateMachine = default;
			stateMachine._003C_003E4__this = this;
			stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			stateMachine._003C_003E1__state = -1;
			AsyncUniTaskMethodBuilder<bool> asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
			asyncUniTaskMethodBuilder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		protected override bool BMHFCOKDIBM(uint DONIJOKCEHD)
		{
			DKOELFLDODN dKOELFLDODN = HBPFDOJLPLH(DONIJOKCEHD);
			if (dKOELFLDODN == null)
			{
				return true;
			}
			return !dKOELFLDODN.JJOHADAKGIM;
		}

		public bool HODBFFCJGJI()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xC0*/;
		}

		public DKOELFLDODN HBPFDOJLPLH(uint DONIJOKCEHD)
		{
			if (DONIJOKCEHD == 0)
			{
				return null;
			}
			foreach (DKOELFLDODN item in LKPKEOCIFAI.CNOEODGIBLL.GetList())
			{
				foreach (uint item2 in item.KHFGLHBFLCD)
				{
					if (DONIJOKCEHD == item2)
					{
						return item;
					}
				}
			}
			if (!HCOFMDLCOBC.MMIFIKPLGBF)
			{
				LoggerHelper.Error($"<color=red>[Tutorial - {INDEKEJGNPI}] 当前GroupId不存在Main表里   GroupId:{DONIJOKCEHD}</color>");
			}
			return null;
		}

		private UniTask<bool> AIHAFIJOANP(uint DONIJOKCEHD, int LBHDPFNPEJD = 0)
		{
			PEFEAIGAIAK pEFEAIGAIAK = new PEFEAIGAIAK();
			pEFEAIGAIAK._003C_003E4__this = this;
			pEFEAIGAIAK.groupId = DONIJOKCEHD;
			pEFEAIGAIAK.stackCount = LBHDPFNPEJD;
			if (HCOFMDLCOBC.MMIFIKPLGBF)
			{
				return UniTask.FromResult(value: false);
			}
			if (pEFEAIGAIAK.groupId == 0)
			{
				LoggerHelper.Error($"<color=red>[Tutorial - {INDEKEJGNPI}] 跳过或容错失败!  尝试容错GroupId=0的引导</color>");
				return UniTask.FromResult(value: false);
			}
			if (pEFEAIGAIAK.stackCount >= 5)
			{
				LoggerHelper.Error($"<color=red>[Tutorial - {INDEKEJGNPI}] 跳过或容错失败!  尝试{pEFEAIGAIAK.stackCount}次数后也没能收到服务器正确消息!</color>");
			}
			if (pEFEAIGAIAK.stackCount == 0)
			{
				IPHPEKGJPCE.Clear();
				DIFPJDGPKCA.Clear();
			}
			pEFEAIGAIAK.tutorialMainData = HBPFDOJLPLH(pEFEAIGAIAK.groupId);
			if (pEFEAIGAIAK.tutorialMainData == null)
			{
				return UniTask.FromResult(value: true);
			}
			if (pEFEAIGAIAK.tutorialMainData.JJOHADAKGIM)
			{
				LoggerHelper.Error($"<color=red>[Tutorial - {INDEKEJGNPI}] 此引导不可跳过或容错  GroupId:{pEFEAIGAIAK.groupId}   MainId:{pEFEAIGAIAK.tutorialMainData.IHCHOJFOAAJ}</color>");
				return UniTask.FromResult(value: false);
			}
			using (IEnumerator<uint> enumerator = pEFEAIGAIAK.tutorialMainData.GIEDGHCPHFO.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					INDHHFADMKO iNDHHFADMKO = new INDHHFADMKO();
					iNDHHFADMKO.CS_0024_003C_003E8__locals1 = pEFEAIGAIAK;
					iNDHHFADMKO.pageId = enumerator.Current;
					FPGNCGNDELD CS_0024_003C_003E8__locals37 = new FPGNCGNDELD();
					CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2 = iNDHHFADMKO;
					if (Singleton<BPEPFPEMNPD>.Instance.PDFNJAHLJND(INDEKEJGNPI, CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.pageId))
					{
						if (CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.tutorialMainData.IHCHOJFOAAJ == 2)
						{
							CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.KBEGOGPEKEE();
						}
						continue;
					}
					CS_0024_003C_003E8__locals37.pageData = LKPKEOCIFAI.HGLGBJNGGHP.GetDataById(CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.pageId);
					if (CS_0024_003C_003E8__locals37.pageData != null)
					{
						LoggerHelper.Error("<color=red>[Tutorial] 尝试发送道具给玩家!     " + ((object)CS_0024_003C_003E8__locals37.pageData.DLJJIPNKNOD).NGIDNAJGJGE() + "</color>");
						Singleton<BPEPFPEMNPD>.Instance.GIDJHHNGOFP(CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.pageId, INDEKEJGNPI, (int resultCode) =>
						{
							LoggerHelper.Error($"<color=red>[Tutorial] 道具领取服务器返回值:{resultCode}</color>");
							bool flag4 = Singleton<AccountNetCmdHandler>.Instance.IsLogin();
							bool flag5 = Singleton<AccountNetCmdHandler>.Instance.PJKOKGNGKFF == AccountNetCmdHandler.BKPJNFMKPHD.eLogOut;
							if (!flag4 | flag5)
							{
								LoggerHelper.Error($"[Tutorial] 当前不在登录状态：isLogin={flag4}  isLogout={flag5}");
							}
							else
							{
								if (resultCode.PDGJBGCPCDD())
								{
									LoggerHelper.Error("<color=red>[Tutorial] 服务器确认引导发放道具!     " + ((object)CS_0024_003C_003E8__locals37.pageData.DLJJIPNKNOD).NGIDNAJGJGE() + "</color>");
									Singleton<BPEPFPEMNPD>.Instance.FMFJJJCMFHN(CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.INDEKEJGNPI, CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.pageId);
								}
								if (!Singleton<BPEPFPEMNPD>.Instance.PDFNJAHLJND(CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.INDEKEJGNPI, CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.pageId))
								{
									if (!resultCode.PDGJBGCPCDD())
									{
										LoggerHelper.Error($"[Tutorial] 领取道具失败, 尝试再次领取!    pageId:{CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.pageId}");
										GMFHKMDFNNL gMFHKMDFNNL = CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this;
										uint dONIJOKCEHD = CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.groupId;
										int num = CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.stackCount + 1;
										CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.stackCount = num;
										gMFHKMDFNNL.AIHAFIJOANP(dONIJOKCEHD, num);
										return;
									}
								}
								else
								{
									LoggerHelper.Error("<color=red>[Tutorial] 通过界面请求获得了道具</color>");
								}
								if (Singleton<BPEPFPEMNPD>.Instance.CHBHOPHEGHL(CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.INDEKEJGNPI, CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.tutorialMainData.KHFGLHBFLCD))
								{
									LoggerHelper.Error($"<color=red>[Tutorial] 完成后无视后续回调  {CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.tutorialMainData}</color>");
									foreach (UniTaskCompletionSource<bool> item in CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.IPHPEKGJPCE)
									{
										item.TrySetResult(result: true);
									}
									CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.IPHPEKGJPCE.Clear();
								}
								else if (CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.tutorialMainData.IHCHOJFOAAJ == 2)
								{
									CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.KBEGOGPEKEE();
								}
								else
								{
									foreach (uint item2 in CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.tutorialMainData.GIEDGHCPHFO)
									{
										if (Singleton<BPEPFPEMNPD>.Instance.PDFNJAHLJND(CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.INDEKEJGNPI, item2))
										{
											CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.DIFPJDGPKCA.Add(item2);
										}
									}
									if (CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.DIFPJDGPKCA.SetEquals(CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.tutorialMainData.GIEDGHCPHFO))
									{
										Singleton<BPEPFPEMNPD>.Instance.BPHNMCHFPIF(CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.tutorialMainData.KHFGLHBFLCD, CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.INDEKEJGNPI, null, IGFDKGHPMNP: true);
										foreach (UniTaskCompletionSource<bool> item3 in CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.IPHPEKGJPCE)
										{
											item3.TrySetResult(result: true);
										}
										CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.IPHPEKGJPCE.Clear();
										CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.DIFPJDGPKCA.Clear();
									}
								}
							}
						});
					}
					else
					{
						LoggerHelper.Error($"<color=red>[Tutorial] 发送道具失败!!!   PageId未找到:{CS_0024_003C_003E8__locals37.CS_0024_003C_003E8__locals2.pageId}</color>");
					}
				}
			}
			if (pEFEAIGAIAK.tutorialMainData.IHCHOJFOAAJ == 2)
			{
				bool flag = Singleton<BPEPFPEMNPD>.Instance.KNBALCNJLCL(INDEKEJGNPI, pEFEAIGAIAK.tutorialMainData.GIEDGHCPHFO);
				bool flag2 = Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(1022u);
				if (flag & flag2)
				{
					Singleton<BPEPFPEMNPD>.Instance.BPHNMCHFPIF(pEFEAIGAIAK.tutorialMainData.KHFGLHBFLCD, INDEKEJGNPI, null, IGFDKGHPMNP: true);
					return UniTask.FromResult(value: true);
				}
				UniTaskCompletionSource<bool> uniTaskCompletionSource = new UniTaskCompletionSource<bool>();
				IPHPEKGJPCE.Add(uniTaskCompletionSource);
				return uniTaskCompletionSource.Task;
			}
			bool flag3 = Singleton<BPEPFPEMNPD>.Instance.KNBALCNJLCL(INDEKEJGNPI, pEFEAIGAIAK.tutorialMainData.GIEDGHCPHFO);
			if ((pEFEAIGAIAK.tutorialMainData.GIEDGHCPHFO.Count == 0) | flag3)
			{
				Singleton<BPEPFPEMNPD>.Instance.BPHNMCHFPIF(pEFEAIGAIAK.tutorialMainData.KHFGLHBFLCD, INDEKEJGNPI, null, IGFDKGHPMNP: true);
				return UniTask.FromResult(value: true);
			}
			UniTaskCompletionSource<bool> uniTaskCompletionSource2 = new UniTaskCompletionSource<bool>();
			IPHPEKGJPCE.Add(uniTaskCompletionSource2);
			return uniTaskCompletionSource2.Task;
		}

		protected override bool HKMICDNABKM(uint DONIJOKCEHD)
		{
			if (KFBFAIGCHBG.Contains(DONIJOKCEHD))
			{
				return false;
			}
			return base.HKMICDNABKM(DONIJOKCEHD);
		}

		public bool MPNMIMPOMDG()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xC0*/;
		}

		public bool NAHGHDNBJKN(uint BKKFAHBKMGN, Action<bool> HNLPNIFPNNG = null)
		{
			if (MCDAAMNIFIB() == IAABHFCFANM.ReadyBlocked && NGBPAGLBCNE(BKKFAHBKMGN))
			{
				LoggerHelper.Info($"[Tutorial][GroupReadyAwaiter] ReadyBlocked, defer to group ready waiter    TimingId:{BKKFAHBKMGN}    Frame:{Time.frameCount}");
				HNLPNIFPNNG?.Invoke(obj: false);
				return false;
			}
			return KMGCKGFIOMM(BKKFAHBKMGN, HNLPNIFPNNG);
		}

		private uint DLJNHPNLECH(uint KABNCFELFCB)
		{
			FGEHGNJANEJ dataById = LKPKEOCIFAI.CKAHKMJOENA.GetDataById(KABNCFELFCB, ignoreEmpty: true);
			if (dataById == null)
			{
				return 0u;
			}
			Array.Clear(OEDAHHDGKNK, 0, OEDAHHDGKNK.Length);
			if (dataById.BJHIGAPDGBP.Count > OEDAHHDGKNK.Length)
			{
				Array.Resize(ref OEDAHHDGKNK, OEDAHHDGKNK.Length * 2);
				DLJNHPNLECH(KABNCFELFCB);
			}
			int count = dataById.BJHIGAPDGBP.Count;
			for (int i = 0; i < count; i++)
			{
				uint num = dataById.BJHIGAPDGBP[i];
				if (!HAIAIJKHHGC.ContainsKey(num))
				{
					OBDMFLALOEH dataById2 = LKPKEOCIFAI.HNBLPIIEGGP.GetDataById(num);
					AKDLOBBNMIM value = new AKDLOBBNMIM(dataById2);
					HAIAIJKHHGC.Add(dataById2.IHCHOJFOAAJ, value);
				}
				OEDAHHDGKNK[i] = HAIAIJKHHGC.get_Item(num);
			}
			Array.Sort(OEDAHHDGKNK, (AKDLOBBNMIM l, AKDLOBBNMIM r) =>
			{
				if (l != null && r != null)
				{
					return (int)(l.CPBEPKJCFKG.OFEAMDIDEMG - r.CPBEPKJCFKG.OFEAMDIDEMG);
				}
				if (l != null)
				{
					return -1;
				}
				return (r != null) ? 1 : 0;
			});
			AKDLOBBNMIM[] oEDAHHDGKNK = OEDAHHDGKNK;
			foreach (AKDLOBBNMIM aKDLOBBNMIM in oEDAHHDGKNK)
			{
				if (aKDLOBBNMIM == null)
				{
					break;
				}
				OBDMFLALOEH cPBEPKJCFKG = aKDLOBBNMIM.CPBEPKJCFKG;
				if ((cPBEPKJCFKG.KHFANCPCPFE || !Singleton<BPEPFPEMNPD>.Instance.CHBHOPHEGHL(INDEKEJGNPI, cPBEPKJCFKG.IHCHOJFOAAJ)) && Singleton<MGBNOPPFPEK>.Instance.HMHAJAKMNKF(cPBEPKJCFKG.FJPEDDJOIPP) && !Singleton<MGBNOPPFPEK>.Instance.JILPJOLLMOG(cPBEPKJCFKG.LFJHLFKGBLG) && Singleton<BPEPFPEMNPD>.Instance.CHBHOPHEGHL(INDEKEJGNPI, cPBEPKJCFKG.IPGDKBBHHFL) && LMNBOOHHLGJ(cPBEPKJCFKG) && MGDLDGMAMDM(aKDLOBBNMIM) && !NAHLDNEMANJ.IHNNCPLEABJ(cPBEPKJCFKG.PCJBIFGDDLO) && NAHLDNEMANJ.AHAMAFFNNPC(cPBEPKJCFKG.CNIJGDLNLKK))
				{
					return cPBEPKJCFKG.IHCHOJFOAAJ;
				}
			}
			return 0u;
		}

		public bool IBOHPKLMKFC(uint DDDBJCFCICI)
		{
			NGMJHIMHDBK dataById = LKPKEOCIFAI.HGLGBJNGGHP.GetDataById(DDDBJCFCICI);
			if (dataById == null)
			{
				return false;
			}
			return Singleton<POIKMNKBCAF>.Instance.CHBHOPHEGHL(INDEKEJGNPI, dataById.BJHCINKIEBB);
		}

		private void DAGDMJINCKM(uint BKKFAHBKMGN, Action<bool> HNLPNIFPNNG)
		{
			CHLHMMNOBFB.Enqueue(new IPLJOLPOFEI(BKKFAHBKMGN, HNLPNIFPNNG));
		}

		private bool MGDLDGMAMDM(AKDLOBBNMIM LCBLMPPBLGC)
		{
			uint num = LCBLMPPBLGC.CPBEPKJCFKG.JBALMEAODIK;
			if (num == 0)
			{
				return true;
			}
			GlobalTab globalTab = GlobalTab.BNMGLCDJFAD(num);
			if (globalTab == null)
			{
				return false;
			}
			Button componentInChildren = globalTab.gameObject.GetComponentInChildren<Button>(includeInactive: true);
			if (!componentInChildren)
			{
				LoggerHelper.Error($"[Tutorial - {INDEKEJGNPI}] 页签下没有Button组件, GroupId:{LCBLMPPBLGC.CPBEPKJCFKG.IHCHOJFOAAJ}    GlobalTabId:{num}");
				return false;
			}
			return !componentInChildren.interactable;
		}

		[AsyncStateMachine(typeof(NKBHNEDCPAP))]
		public UniTask<GameObject> MKGJHOMCNJL(NKLPIPAEHCL PEALIMKGOEH, bool PJPIKNJBDFN = true, CancellationToken OILFKMOCMON = default(CancellationToken), bool DDPIONCKECG = true)
		{
			NKBHNEDCPAP stateMachine = default;
			stateMachine._003C_003E4__this = this;
			stateMachine.systemGuideCmdData = PEALIMKGOEH;
			stateMachine.needThrow = PJPIKNJBDFN;
			stateMachine.cts = OILFKMOCMON;
			stateMachine.waitForReady = DDPIONCKECG;
			stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<GameObject>.Create();
			stateMachine._003C_003E1__state = -1;
			AsyncUniTaskMethodBuilder<GameObject> asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
			asyncUniTaskMethodBuilder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		public GameObject MKGJHOMCNJL(IGFFDCCPLPI BCBGBNNBOLM, bool PJPIKNJBDFN = true)
		{
			return LKICLAMJBMO.MKGJHOMCNJL(BCBGBNNBOLM.KNDPEKIAGEO, PJPIKNJBDFN, INDEKEJGNPI);
		}

		protected override void OEGDMIHDHKG()
		{
			FPHEKLDDPNM.CIHOBLAFLGL();
			uint num = OOFIIEMNJEE;
			ECKABBNBPNG eCKABBNBPNG = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<ECKABBNBPNG>(LODPNJFOIBN.UISystemTutorialDialog, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
			if (eCKABBNBPNG == null)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISystemTutorialDialog, num, 0u, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
				return;
			}
			eCKABBNBPNG.PKBKGFGNFBL(num);
			eCKABBNBPNG.POCADIOFKLJ();
		}

		private bool NGBPAGLBCNE(uint BKKFAHBKMGN)
		{
			OKJNAGALFBI CS_0024_003C_003E8__locals6 = new OKJNAGALFBI();
			CS_0024_003C_003E8__locals6._003C_003E4__this = this;
			CS_0024_003C_003E8__locals6.timingId = BKKFAHBKMGN;
			FFPKNODIGDP dataById = LKPKEOCIFAI.HIPGKIOHBAP.GetDataById(CS_0024_003C_003E8__locals6.timingId);
			if (dataById == null || dataById.PKEGLMIMGBJ == 0)
			{
				return false;
			}
			if (DLJNHPNLECH(CS_0024_003C_003E8__locals6.timingId) == 0)
			{
				return false;
			}
			uint nEJIDECLNML = dataById.PKEGLMIMGBJ;
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF>((int)nEJIDECLNML, KOOODOBOGBA.OFPKOLFGBEM.BattleUI) ?? Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF>((int)nEJIDECLNML);
			if (mCCHHLJGDBF == null || mCCHHLJGDBF.BDMIKEEGEHP)
			{
				return false;
			}
			FPHEKLDDPNM.DPKIFEBIKEK(nEJIDECLNML, () =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.KMGCKGFIOMM(CS_0024_003C_003E8__locals6.timingId);
			});
			return true;
		}

		private void OIDFOGCIPKO()
		{
			if (POKCHNOHNHO || LKPKEOCIFAI.HIPGKIOHBAP == null)
			{
				return;
			}
			foreach (FFPKNODIGDP item in from data in LKPKEOCIFAI.HIPGKIOHBAP.GetList()
				where data.PKEGLMIMGBJ != 0
				select data)
			{
				LHGOGKOFDKP.set_Item(item.PKEGLMIMGBJ, item);
			}
			POKCHNOHNHO = true;
		}

		public bool KGPLOILCJGM()
		{
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN(KOOODOBOGBA.OFPKOLFGBEM.BattleUI) ?? Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN();
			if (mCCHHLJGDBF == null)
			{
				return false;
			}
			uint nHKPCEKHMKG = (uint)mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG;
			return FNBAFEHNDMP(nHKPCEKHMKG);
		}
	}

	public abstract class IKLPOKMGCBC
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct DBBONPJOAII : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public IKLPOKMGCBC _003C_003E4__this;

			public string desc;

			public Exception exception;

			private UniTask.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				IKLPOKMGCBC iKLPOKMGCBC = _003C_003E4__this;
				try
				{
					UniTask.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = iKLPOKMGCBC.PLNEBECHPPC(iKLPOKMGCBC.OOFIIEMNJEE, desc, exception).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					awaiter.GetResult();
				}
				catch (Exception ex)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(ex);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct PENCMOKJCJO : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public uint groupId;

			public IKLPOKMGCBC _003C_003E4__this;

			public string desc;

			public Exception exception;

			private object _003C_003E7__wrap1;

			private int _003C_003E7__wrap2;

			private UniTask<bool>.Awaiter _003C_003Eu__1;

			private UniTask.Awaiter _003C_003Eu__2;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				IKLPOKMGCBC iKLPOKMGCBC = _003C_003E4__this;
				try
				{
					if (num == 0)
					{
						goto IL_00af;
					}
					UniTask.Awaiter awaiter;
					if (num == 1)
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01d4;
					}
					if (groupId != 0)
					{
						if (!iKLPOKMGCBC.BMHFCOKDIBM(groupId))
						{
							LoggerHelper.Error($"<color=red>[Tutorial - {iKLPOKMGCBC.INDEKEJGNPI}] 此引导不可跳过或容错   GroupId:{iKLPOKMGCBC.OOFIIEMNJEE}   Frame:{Time.frameCount}   </color>原因: {desc}\n{exception}");
						}
						else if (!iKLPOKMGCBC.EFEIOLMAKFN)
						{
							iKLPOKMGCBC.EFEIOLMAKFN = true;
							_003C_003E7__wrap1 = null;
							_003C_003E7__wrap2 = 0;
							goto IL_00af;
						}
					}
					goto end_IL_000e;
					IL_01d4:
					awaiter.GetResult();
					object obj = _003C_003E7__wrap1;
					if (obj != null)
					{
						ExceptionDispatchInfo.Capture((obj as Exception) ?? throw obj).Throw();
					}
					_003C_003E7__wrap1 = null;
					goto end_IL_000e;
					IL_00af:
					try
					{
						try
						{
							UniTask<bool>.Awaiter awaiter2;
							if (num != 0)
							{
								awaiter2 = iKLPOKMGCBC.IJANODCBOOD(groupId).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = awaiter2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
							}
							else
							{
								awaiter2 = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								num = (_003C_003E1__state = -1);
							}
							awaiter2.GetResult();
						}
						catch (OperationCanceledException)
						{
							LoggerHelper.Error($"<color=red>[Tutorial - {iKLPOKMGCBC.INDEKEJGNPI}] 容错取消！</color>");
						}
						catch (Exception arg)
						{
							LoggerHelper.Error($"[Tutorial - {iKLPOKMGCBC.INDEKEJGNPI}] {arg}");
						}
					}
					catch (object obj2)
					{
						_003C_003E7__wrap1 = obj2;
					}
					iKLPOKMGCBC.EFEIOLMAKFN = false;
					awaiter = iKLPOKMGCBC.LADMJKGGDBJ(desc, exception).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_01d4;
					end_IL_000e:;
				}
				catch (Exception ex2)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(ex2);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct IDJECJHFOHG : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public IKLPOKMGCBC _003C_003E4__this;

			public string desc;

			public Exception exception;

			private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				IKLPOKMGCBC iKLPOKMGCBC = _003C_003E4__this;
				try
				{
					Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00db;
					}
					if (!iKLPOKMGCBC.LGGNCKEMFDN)
					{
						iKLPOKMGCBC.LGGNCKEMFDN = true;
						LoggerHelper.Error($"<color=red>[Tutorial - {iKLPOKMGCBC.INDEKEJGNPI}] 引导强制结束!!!  GroupId:{iKLPOKMGCBC.OOFIIEMNJEE}   PageId:{iKLPOKMGCBC.AIBPKPMGBCD}   Frame:{Time.frameCount}</color>    原因: {desc}\n{exception}");
						awaiter = UniTask.Yield(PlayerLoopTiming.Update).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00db;
					}
					goto end_IL_000e;
					IL_00db:
					awaiter.GetResult();
					iKLPOKMGCBC.LGGNCKEMFDN = false;
					iKLPOKMGCBC.IJDMNONJGDJ();
					iKLPOKMGCBC.MEEHJJFKBKB();
					end_IL_000e:;
				}
				catch (Exception ex)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(ex);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct OCECINEJOIN : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			private void MoveNext()
			{
				bool result;
				try
				{
					result = true;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(result);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct FLNFAHDHOCE : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			private void MoveNext()
			{
				bool result;
				try
				{
					result = true;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(result);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[CompilerGenerated]
		private IDLMFADLPEJ MMEINKGPMDC__BackingField;

		[CompilerGenerated]
		private uint JFJBFPLLKBK__BackingField;

		[CompilerGenerated]
		private uint MDMFKJALOFP__BackingField;

		protected uint MGGFODJGNNK;

		private readonly List<uint> FKBAOBMDJDI = new List<uint>();

		private Action<bool> HNLPNIFPNNG;

		private bool DFJBJJAJCDH;

		private bool LGGNCKEMFDN;

		private bool EFEIOLMAKFN;

		private bool HEACHGHPCDA;

		private bool HAPHGCDJKBI;

		public bool LMJOHLCNKHD
		{
			get
			{
				return DFJBJJAJCDH;
			}
			protected set
			{
				if (DFJBJJAJCDH != value)
				{
					DFJBJJAJCDH = value;
					LoggerHelper.Info($"<color=cyan>[Tutorial] IsInTutorial: {DFJBJJAJCDH}   GroupId: {OOFIIEMNJEE}   Frame:{Time.frameCount}</color>");
					OHMIJCCOIBI();
				}
			}
		}

		public bool LCOMBHINNGE
		{
			get
			{
				if (!LGGNCKEMFDN && !EFEIOLMAKFN)
				{
					return HEACHGHPCDA;
				}
				return true;
			}
		}

		public IDLMFADLPEJ HCOFMDLCOBC
		{
			[CompilerGenerated]
			get
			{
				return MMEINKGPMDC__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				MMEINKGPMDC__BackingField = value;
			}
		}

		public uint OOFIIEMNJEE
		{
			[CompilerGenerated]
			get
			{
				return JFJBFPLLKBK__BackingField;
			}
			[CompilerGenerated]
			protected set
			{
				JFJBFPLLKBK__BackingField = value;
			}
		}

		public uint AIBPKPMGBCD
		{
			[CompilerGenerated]
			get
			{
				return MDMFKJALOFP__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				MDMFKJALOFP__BackingField = value;
			}
		}

		public ADMOHHHBPKL IADFPNDOMEK => INDEKEJGNPI;

		protected abstract ADMOHHHBPKL INDEKEJGNPI { get; }

		public void IJDMNONJGDJ()
		{
			if (!LMJOHLCNKHD)
			{
				LoggerHelper.Error($"[Tutorial - {INDEKEJGNPI}] 尝试在非引导状态下关闭引导!");
				return;
			}
			LMJOHLCNKHD = false;
			BMJDJBAKBBG();
			MGGFODJGNNK = OOFIIEMNJEE;
			OOFIIEMNJEE = 0u;
			AIBPKPMGBCD = 0u;
			FKBAOBMDJDI.Clear();
			HNLPNIFPNNG?.Invoke(obj: true);
			HNLPNIFPNNG = null;
			HCOFMDLCOBC = default;
			Singleton<MessageSystemEx>.Instance.SendMessage(300004u, INDEKEJGNPI);
			try
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(300005u, INDEKEJGNPI, MGGFODJGNNK);
			}
			catch (Exception arg)
			{
				LoggerHelper.Error($"[Tutorial - System] 报错：GuideEvent.TutorialEnded {arg}");
			}
			if (!ADGLFOOBIFD())
			{
				GHEIALLOOPL();
			}
		}

		[AsyncStateMachine(typeof(FLNFAHDHOCE))]
		protected virtual UniTask<bool> IJANODCBOOD(uint DONIJOKCEHD)
		{
			FLNFAHDHOCE stateMachine = default;
			stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			stateMachine._003C_003E1__state = -1;
			AsyncUniTaskMethodBuilder<bool> asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
			asyncUniTaskMethodBuilder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		protected virtual bool BMHFCOKDIBM(uint DONIJOKCEHD)
		{
			return true;
		}

		protected virtual bool MGKICJFHEEK()
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		[AsyncStateMachine(typeof(DBBONPJOAII))]
		public UniTask PLNEBECHPPC(string CKDEHPPKOEB, Exception ACBCOICCOFJ = null)
		{
			DBBONPJOAII stateMachine = default;
			stateMachine._003C_003E4__this = this;
			stateMachine.desc = CKDEHPPKOEB;
			stateMachine.exception = ACBCOICCOFJ;
			stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			stateMachine._003C_003E1__state = -1;
			AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
			asyncUniTaskMethodBuilder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		protected virtual void OEGDMIHDHKG()
		{
		}

		protected virtual void MEEHJJFKBKB()
		{
			if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF>(LODPNJFOIBN.UIComGuideDialogV2PPT, KOOODOBOGBA.OFPKOLFGBEM.Tutorial) != null)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIComGuideDialogV2PPT, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
			}
			if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF>(LODPNJFOIBN.UIGuidePPTDialog, KOOODOBOGBA.OFPKOLFGBEM.Tutorial) != null)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGuidePPTDialog, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
			}
		}

		protected virtual void OPFHMCCCAEC(uint DDDBJCFCICI)
		{
		}

		protected virtual void OIONLIMGJOB()
		{
		}

		protected virtual bool HKMICDNABKM(uint DONIJOKCEHD)
		{
			if (DONIJOKCEHD == 0)
			{
				return false;
			}
			if (Singleton<POIKMNKBCAF>.Instance.CHBHOPHEGHL(INDEKEJGNPI, DONIJOKCEHD))
			{
				return false;
			}
			return HKMICDNABKM();
		}

		[AsyncStateMachine(typeof(OCECINEJOIN))]
		protected virtual UniTask<bool> FLOHEBIJEHN()
		{
			OCECINEJOIN stateMachine = default;
			stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			stateMachine._003C_003E1__state = -1;
			AsyncUniTaskMethodBuilder<bool> asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
			asyncUniTaskMethodBuilder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(IDJECJHFOHG))]
		public UniTask LADMJKGGDBJ(string CKDEHPPKOEB, Exception ACBCOICCOFJ = null)
		{
			IDJECJHFOHG stateMachine = default;
			stateMachine._003C_003E4__this = this;
			stateMachine.desc = CKDEHPPKOEB;
			stateMachine.exception = ACBCOICCOFJ;
			stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			stateMachine._003C_003E1__state = -1;
			AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
			asyncUniTaskMethodBuilder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(PENCMOKJCJO))]
		public UniTask PLNEBECHPPC(uint DONIJOKCEHD, string CKDEHPPKOEB, Exception ACBCOICCOFJ = null)
		{
			PENCMOKJCJO stateMachine = default;
			stateMachine._003C_003E4__this = this;
			stateMachine.groupId = DONIJOKCEHD;
			stateMachine.desc = CKDEHPPKOEB;
			stateMachine.exception = ACBCOICCOFJ;
			stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			stateMachine._003C_003E1__state = -1;
			AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
			asyncUniTaskMethodBuilder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		protected virtual void GALKEBDBJLI()
		{
		}

		public async void KIGBFEGFPLL()
		{
			if (!LMJOHLCNKHD)
			{
				LoggerHelper.Error($"[Tutorial - {INDEKEJGNPI}] 尝试在非引导状态下跳过引导!");
			}
			else
			{
				if (HEACHGHPCDA)
				{
					return;
				}
				LoggerHelper.Info($"[Tutorial - {INDEKEJGNPI}] TutorialSkip!");
				HEACHGHPCDA = true;
				try
				{
					await FLOHEBIJEHN();
				}
				catch (OperationCanceledException)
				{
					LoggerHelper.Error($"[Tutorial - {INDEKEJGNPI}] 跳过取消！");
				}
				catch (Exception arg)
				{
					LoggerHelper.Error($"[Tutorial - {INDEKEJGNPI}] {arg}");
				}
				finally
				{
					HEACHGHPCDA = false;
					IJDMNONJGDJ();
				}
			}
		}

		public void HCCMKAJFPMO(uint DDDBJCFCICI)
		{
			AIBPKPMGBCD = DDDBJCFCICI;
			FKBAOBMDJDI.Add(DDDBJCFCICI);
			OPFHMCCCAEC(DDDBJCFCICI);
		}

		protected virtual void LOKBNOPNJOO()
		{
		}

		public virtual bool PEJPHLNAGGN(uint DONIJOKCEHD, Action<bool> HNLPNIFPNNG, IDLMFADLPEJ GAOOALCOPGM)
		{
			if (!HKMICDNABKM(DONIJOKCEHD))
			{
				HNLPNIFPNNG?.Invoke(obj: false);
				return false;
			}
			APEHIHPGCHC(DONIJOKCEHD, HNLPNIFPNNG, GAOOALCOPGM);
			return true;
		}

		public bool ADGLFOOBIFD()
		{
			if (LMJOHLCNKHD)
			{
				return false;
			}
			return MGKICJFHEEK();
		}

		protected void APEHIHPGCHC(uint DONIJOKCEHD, Action<bool> HNLPNIFPNNG, IDLMFADLPEJ GAOOALCOPGM = default(IDLMFADLPEJ))
		{
			OOFIIEMNJEE = DONIJOKCEHD;
			LMJOHLCNKHD = true;
			this.HNLPNIFPNNG = HNLPNIFPNNG;
			HCOFMDLCOBC = GAOOALCOPGM;
			Singleton<MessageSystemEx>.Instance.SendMessage(300001u, INDEKEJGNPI, DONIJOKCEHD);
			OEGDMIHDHKG();
		}

		protected virtual void BMJDJBAKBBG()
		{
		}

		protected virtual bool HKMICDNABKM()
		{
			if (LMJOHLCNKHD)
			{
				return false;
			}
			return true;
		}

		public void NIJCKENBIHJ()
		{
			EFEIOLMAKFN = false;
			LGGNCKEMFDN = false;
			HEACHGHPCDA = false;
			LMJOHLCNKHD = false;
			OOFIIEMNJEE = 0u;
			MGGFODJGNNK = 0u;
			HNLPNIFPNNG = null;
			OIONLIMGJOB();
		}

		public void GCHGHJONMIB()
		{
			GALKEBDBJLI();
		}

		private void OHMIJCCOIBI()
		{
			Singleton<KOOODOBOGBA>.Instance.HGPODHCFINM(KOOODOBOGBA.OFPKOLFGBEM.Tutorial, LMJOHLCNKHD);
		}

		public bool BGBOOHFALNG(uint DDDBJCFCICI)
		{
			return FKBAOBMDJDI.Contains(DDDBJCFCICI);
		}

		protected virtual void GHEIALLOOPL()
		{
		}

		public void OONPKLNIDAK()
		{
			LOKBNOPNJOO();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct PJDPIANMIPL : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

		public RepeatedField<string> pathInfoArray;

		public bool needThrow;

		public CancellationToken cts;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			GameObject result;
			try
			{
				UniTask<GameObject>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = LKICLAMJBMO.EACNKANKJHI(pathInfoArray, needThrow, KOOODOBOGBA.OFPKOLFGBEM.Default, cts).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = awaiter.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[CompilerGenerated]
	private static readonly OODHCMKPKKK JAMNOKPLEKK__BackingField = new OODHCMKPKKK();

	[CompilerGenerated]
	private bool LFKPMCHNGJH__BackingField;

	private static readonly GMFHKMDFNNL DPANBIIHELJ = new GMFHKMDFNNL();

	private static readonly KECEDMOGPBC IBJLNJGAJCN = new KECEDMOGPBC();

	private static readonly KCLEMFKJBNE JCGCEENLPID = new KCLEMFKJBNE();

	private static readonly List<IKLPOKMGCBC> AJDMMJGANDN = new List<IKLPOKMGCBC>();

	private readonly List<WeakTutorialEffect> EGCEGHEKMEB = new List<WeakTutorialEffect>();

	private readonly IDPBNHEIHFB FKGPDNOGLPO = new IDPBNHEIHFB();

	public static GMFHKMDFNNL BJFDOJOFELG => DPANBIIHELJ;

	public static KECEDMOGPBC HJCHLNLOBIE => IBJLNJGAJCN;

	public static KCLEMFKJBNE OIEFCHGGDOL => JCGCEENLPID;

	public static OODHCMKPKKK BCPIIMECPEP
	{
		[CompilerGenerated]
		get
		{
			return JAMNOKPLEKK__BackingField;
		}
	}

	public bool LMJOHLCNKHD
	{
		get
		{
			if (!POHHGJNEIFP && !CKOJMMDBGJK)
			{
				return FFOKMPPFDMF;
			}
			return true;
		}
	}

	public bool POHHGJNEIFP => DPANBIIHELJ.LMJOHLCNKHD;

	public bool CKOJMMDBGJK => IBJLNJGAJCN.LMJOHLCNKHD;

	public bool FFOKMPPFDMF => JCGCEENLPID.LMJOHLCNKHD;

	public bool HJPGMAACCHJ
	{
		get
		{
			if (!DPANBIIHELJ.NCPLKGODLOH())
			{
				return EGCEGHEKMEB.Count > 0;
			}
			return true;
		}
	}

	public bool OHNMBPMKECI
	{
		[CompilerGenerated]
		get
		{
			return LFKPMCHNGJH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LFKPMCHNGJH__BackingField = value;
		}
	}

	public bool BJDBHIDHPNO
	{
		get
		{
			return IBJLNJGAJCN.BJDBHIDHPNO;
		}
		set
		{
			IBJLNJGAJCN.BJDBHIDHPNO = value;
		}
	}

	public uint GBFIMNMDFEB
	{
		get
		{
			if (POHHGJNEIFP)
			{
				return DPANBIIHELJ.GBFIMNMDFEB;
			}
			if (CKOJMMDBGJK)
			{
				return IBJLNJGAJCN.GBFIMNMDFEB;
			}
			if (FFOKMPPFDMF)
			{
				return JCGCEENLPID.HBAJFIIFCIK.NBEHNODMOJC;
			}
			return 0u;
		}
	}

	public uint OOFIIEMNJEE => CKKDLAKCECD()?.OOFIIEMNJEE ?? 0;

	public uint AIBPKPMGBCD => CKKDLAKCECD()?.AIBPKPMGBCD ?? 0;

	public void PGAMNHBIHCO(uint DONIJOKCEHD, string CKDEHPPKOEB = null)
	{
		DPANBIIHELJ.PLNEBECHPPC(DONIJOKCEHD, CKDEHPPKOEB ?? "StopSystemTutorialGroup").Forget();
	}

	private IKLPOKMGCBC CKKDLAKCECD()
	{
		foreach (IKLPOKMGCBC item in AJDMMJGANDN)
		{
			if (item.LMJOHLCNKHD)
			{
				return item;
			}
		}
		return null;
	}

	private void CPGEKENIIGE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		bool flag = (int)DKMPBDOFJNA.PGLIFEADPLM == 1;
		KOOODOBOGBA.GMLPMNKCHCO gMLPMNKCHCO = (KOOODOBOGBA.GMLPMNKCHCO)DKMPBDOFJNA.NGKDJOAJPGD;
		if (flag)
		{
			DPANBIIHELJ.FNBAFEHNDMP((uint)gMLPMNKCHCO.NHKPCEKHMKG);
		}
	}

	private void MEPKLNLHPCC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint pAPNJOHELJJ = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		IBJLNJGAJCN.NAHGHDNBJKN(PAOIJNAMCPC.SlgSceneLoad, pAPNJOHELJJ, null);
	}

	private void LFOMLLGLPIF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ALJIKAHIJIO aLJIKAHIJIO = (ALJIKAHIJIO)DKMPBDOFJNA.PGLIFEADPLM;
		JCGCEENLPID.DCFDHMKJEAE(HBBJNLLIFLC.OnFirstEnterDarkzoneMap, aLJIKAHIJIO.HOBJOPKIAIN, 0u, null);
	}

	private void IDDDFKPGKLI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (LMJOHLCNKHD)
		{
			KOOODOBOGBA.GMLPMNKCHCO arg = (KOOODOBOGBA.GMLPMNKCHCO)DKMPBDOFJNA.NGKDJOAJPGD;
			string cKDEHPPKOEB = $"[Tutorial] 当前界面存在报错, 当前的引导会被关闭!  {arg}";
			GDIFHGLJFEJ(cKDEHPPKOEB);
		}
	}

	private void CKGCLPNADGN(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	private unsafe void MDPLDBDNOAB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		_ = *(long*)(nint)/*Error near IL_0001: Stack underflow*/;
		/*Error near IL_0001: Unknown opcode: 0xA7*/;
	}

	private void NBCAGOJAAAD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ALJIKAHIJIO aLJIKAHIJIO = (ALJIKAHIJIO)DKMPBDOFJNA.PGLIFEADPLM;
		BDMBBEEBBJP cDEPJCBIHMP = (BDMBBEEBBJP)aLJIKAHIJIO.PGLIFEADPLM;
		JCGCEENLPID.DCFDHMKJEAE(HBBJNLLIFLC.OnPlayerPositionAt, aLJIKAHIJIO.HOBJOPKIAIN, 0u, cDEPJCBIHMP);
	}

	public void IJDMNONJGDJ()
	{
		IKLPOKMGCBC iKLPOKMGCBC = CKKDLAKCECD();
		if (iKLPOKMGCBC == null)
		{
			LoggerHelper.Error("[Tutorial] 当前没有进行中的引导!");
		}
		else
		{
			iKLPOKMGCBC.IJDMNONJGDJ();
		}
	}

	private void IOKFBIGKAIN(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	private void GFBBMPNBBKN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		/*Error near IL_0001: Not a type handle*/;
	}

	private void GFLPAPDLKMH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		/*Error near IL_0001: Not a type handle*/;
	}

	public void PLNEBECHPPC(string IKKGPGPOMCL = null, Exception ACBCOICCOFJ = null)
	{
		if (EGCEGHEKMEB.Count > 0)
		{
			for (int num = EGCEGHEKMEB.Count - 1; num >= 0; num--)
			{
				WeakTutorialEffect weakTutorialEffect = EGCEGHEKMEB.get_Item(num);
				if ((bool)weakTutorialEffect)
				{
					UnityEngine.Object.Destroy(weakTutorialEffect.gameObject);
				}
			}
			EGCEGHEKMEB.Clear();
		}
		Singleton<KOOODOBOGBA>.Instance.JNCAIEFNEGJ(NMBFAHLNFFF: false);
		IKLPOKMGCBC iKLPOKMGCBC = CKKDLAKCECD();
		if (iKLPOKMGCBC == null)
		{
			LoggerHelper.Error($"[Tutorial] 当前不存在进行中的引导!   {ACBCOICCOFJ}");
		}
		else
		{
			iKLPOKMGCBC.PLNEBECHPPC(IKKGPGPOMCL, ACBCOICCOFJ);
		}
	}

	public override void CLOLOIGJNFF()
	{
		AJDMMJGANDN.Add(DPANBIIHELJ);
		AJDMMJGANDN.Add(IBJLNJGAJCN);
		AJDMMJGANDN.Add(JCGCEENLPID);
		foreach (IKLPOKMGCBC item in AJDMMJGANDN)
		{
			item.GCHGHJONMIB();
		}
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1424u, FLIKJMKILMG);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1425u, FNBOFOFHEDP);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1302u, JLJEHJLOGFI);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1426u, OGOHBLMDKKK);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1306u, CCDOAFJLNKC);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1304u, LDGIDMDLAGB);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1301u, HEDCINOBAIE);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1135u, PJDGDFDFIHA);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301009u, BFHIGGCBKFK);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(310010u, IOKFBIGKAIN);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301020u, PCFGHAKBKHO);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301023u, GPDBMECCGAP);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301025u, PCDBCFPBPPH);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301049u, CPGEKENIIGE);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301052u, GFLPAPDLKMH);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301059u, GFBBMPNBBKN);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1412u, IDDDFKPGKLI);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301084u, MDNLBHHLPLH);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1440u, PHMNBOADBCA);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301083u, LEGAIEPCIFE);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301088u, HKMIBCLBFHB);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301091u, OKBGKGEGLJG);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301096u, CIPPDKNDOJI);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301022u, HKHPMFKMLKP);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301035u, FNDIOBLECMC);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301032u, BOKMKGPMHHO);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301033u, MHKAECMGOAC);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301040u, PPKELPPMCGK);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301041u, NFMAKOJOCFO);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301042u, FFIOPICKIMF);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301043u, LPNKAEOFIKH);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301044u, NBCAGOJAAAD);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301045u, NIDJNHCDMJK);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301046u, CNFKFNPMCIG);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301053u, LDJEPIBPKBL);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301054u, IDPIFKEELOM);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301055u, LFOMLLGLPIF);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301089u, LOMEFAAMLAO);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301062u, PGLNECHBGPE);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301063u, NNLONPDOJPJ);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301064u, NFJPABMPGBH);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301030u, EAGHEOHAPOD);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301031u, OHEOFDHLFNJ);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301085u, CMHCFENBLCC);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301090u, DLMFLLNCPGB);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(110041u, EIJMAEHCKKF);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(110042u, MDPLDBDNOAB);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(110090u, MFNLDANFGFA);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301092u, LDJEFIHBHFG);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301093u, DHIHHBKIHHG);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301094u, AMLAFHCOCHB);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301095u, LNPCAPIELAP);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301039u, MJHICMENBLG);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301002u, NCBKNLCOHGP);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301003u, CKGCLPNADGN);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301004u, PEAGFPFEEJH);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301005u, FEHOJKAHPKC);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301006u, JEFGMLGLJIJ);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301007u, KMBMEBEHEAD);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301011u, LEOLBHEMIKG);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301037u, FGGIPCFECCN);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301038u, KCNCOMNBDEE);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301065u, KFMKJKDHNID);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301066u, GMIAHJBFDMM);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301086u, MEPKLNLHPCC);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301087u, ALIGOFLEHEG);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(101185u, KCLDBPPJOIK);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(101163u, GFPHKBICLPD);
		Application.logMessageReceived += MPNCBHDJKGI;
	}

	private void FGGIPCFECCN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DPANBIIHELJ.NAHGHDNBJKN(400u);
		IPJEBGDPLAL iPJEBGDPLAL = (IPJEBGDPLAL)DKMPBDOFJNA.PGLIFEADPLM;
		switch (iPJEBGDPLAL)
		{
		case IPJEBGDPLAL.NormalStage:
			DPANBIIHELJ.NAHGHDNBJKN(401u);
			break;
		case IPJEBGDPLAL.StoryStage:
			DPANBIIHELJ.NAHGHDNBJKN(402u);
			break;
		case IPJEBGDPLAL.CashStage:
			DPANBIIHELJ.NAHGHDNBJKN(403u);
			break;
		case IPJEBGDPLAL.ExpStage:
			DPANBIIHELJ.NAHGHDNBJKN(404u);
			break;
		case IPJEBGDPLAL.DailyStage:
			DPANBIIHELJ.NAHGHDNBJKN(405u);
			break;
		case IPJEBGDPLAL.WeeklyStage:
			DPANBIIHELJ.NAHGHDNBJKN(409u);
			break;
		case IPJEBGDPLAL.MythicStage:
			DPANBIIHELJ.NAHGHDNBJKN(412u);
			break;
		case IPJEBGDPLAL.TutorialStage:
			DPANBIIHELJ.NAHGHDNBJKN(407u);
			break;
		case IPJEBGDPLAL.NrtpvpStage:
			DPANBIIHELJ.NAHGHDNBJKN(411u);
			break;
		case IPJEBGDPLAL.WeaponExpStage:
			DPANBIIHELJ.NAHGHDNBJKN(406u);
			break;
		case IPJEBGDPLAL.DifficultStage:
			DPANBIIHELJ.NAHGHDNBJKN(408u);
			break;
		case IPJEBGDPLAL.WeeklyBStage:
			DPANBIIHELJ.NAHGHDNBJKN(410u);
			break;
		default:
			LoggerHelper.Info($"[Tutorial] 存在未处理的StageType:{iPJEBGDPLAL}");
			break;
		case IPJEBGDPLAL.BlankStage:
		case IPJEBGDPLAL.SequenceStage:
		case IPJEBGDPLAL.TowerStage:
		case IPJEBGDPLAL.DutyStage:
		case IPJEBGDPLAL.MythicChallengeStage:
		case IPJEBGDPLAL.DarkzoneStage:
			break;
		}
		OFJKGOLOJNA();
	}

	private void LPNKAEOFIKH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ALJIKAHIJIO aLJIKAHIJIO = (ALJIKAHIJIO)DKMPBDOFJNA.PGLIFEADPLM;
		aLJIKAHIJIO.HOBJOPKIAIN(DMABCFMOFHP: false);
		_ = (BDMBBEEBBJP)aLJIKAHIJIO.PGLIFEADPLM;
		_ = (BDMBBEEBBJP)aLJIKAHIJIO.NGKDJOAJPGD;
	}

	private unsafe void LDGIDMDLAGB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		_ = *(long*)(nint)/*Error near IL_0001: Stack underflow*/;
		/*Error near IL_0001: Unknown opcode: 0xA7*/;
	}

	private void FEHOJKAHPKC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint dONIJOKCEHD = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		Action<bool> hNLPNIFPNNG = (Action<bool>)DKMPBDOFJNA.NGKDJOAJPGD;
		IBJLNJGAJCN.PEJPHLNAGGN(dONIJOKCEHD, hNLPNIFPNNG, default);
	}

	public override void HIMGLOBHPPI()
	{
		FKGPDNOGLPO.Update();
	}

	private void OHEOFDHLFNJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (JCGCEENLPID.LMJOHLCNKHD)
		{
			JCGCEENLPID.PLNEBECHPPC("暗区受到战斗攻击");
		}
	}

	private void CMHCFENBLCC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JCGCEENLPID.DCFDHMKJEAE(HBBJNLLIFLC.OnGlobalEventTrigger, null, 0u, null);
	}

	private void LDJEPIBPKBL(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	private void MHKAECMGOAC(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	private void KFMKJKDHNID(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint pAPNJOHELJJ = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		IBJLNJGAJCN.NAHGHDNBJKN(PAOIJNAMCPC.SlgPrefightPvpP1, pAPNJOHELJJ, null);
	}

	private void FFIOPICKIMF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ALJIKAHIJIO aLJIKAHIJIO = (ALJIKAHIJIO)DKMPBDOFJNA.PGLIFEADPLM;
		MJDBCJAFDFE.CGPPNGDIHIG cDEPJCBIHMP = (MJDBCJAFDFE.CGPPNGDIHIG)aLJIKAHIJIO.PGLIFEADPLM;
		JCGCEENLPID.DCFDHMKJEAE(HBBJNLLIFLC.OnGunPropertyChangeToValue, aLJIKAHIJIO.HOBJOPKIAIN, 0u, cDEPJCBIHMP);
		JCGCEENLPID.DCFDHMKJEAE(HBBJNLLIFLC.OnGunPropertyChangeDelta, aLJIKAHIJIO.HOBJOPKIAIN, 0u, cDEPJCBIHMP);
	}

	private void LDJEFIHBHFG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)((ALJIKAHIJIO)DKMPBDOFJNA.PGLIFEADPLM).PGLIFEADPLM;
		JCGCEENLPID.DCFDHMKJEAE(HBBJNLLIFLC.OnLoaderPositionAt, null, 0u, null, num);
	}

	private void BOKMKGPMHHO(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	private void PEAGFPFEEJH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint pAPNJOHELJJ = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		Action<bool> hNLPNIFPNNG = (Action<bool>)DKMPBDOFJNA.NGKDJOAJPGD;
		IBJLNJGAJCN.NAHGHDNBJKN(PAOIJNAMCPC.SlgSpec, pAPNJOHELJJ, hNLPNIFPNNG);
	}

	private void LEGAIEPCIFE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (EGCEGHEKMEB.Count > 0)
		{
			for (int num = EGCEGHEKMEB.Count - 1; num >= 0; num--)
			{
				WeakTutorialEffect weakTutorialEffect = EGCEGHEKMEB.get_Item(num);
				if ((bool)weakTutorialEffect)
				{
					UnityEngine.Object.Destroy(weakTutorialEffect.gameObject);
				}
			}
			EGCEGHEKMEB.Clear();
		}
		DPANBIIHELJ.KGPLOILCJGM();
	}

	public override void AOLIBMFIGEL()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1424u, FLIKJMKILMG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1425u, FNBOFOFHEDP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1302u, JLJEHJLOGFI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1426u, OGOHBLMDKKK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1306u, CCDOAFJLNKC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1304u, LDGIDMDLAGB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1301u, HEDCINOBAIE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1135u, PJDGDFDFIHA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301009u, BFHIGGCBKFK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(310010u, IOKFBIGKAIN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301020u, PCFGHAKBKHO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301023u, GPDBMECCGAP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301025u, PCDBCFPBPPH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301049u, CPGEKENIIGE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301052u, GFLPAPDLKMH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301059u, GFBBMPNBBKN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1412u, IDDDFKPGKLI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301084u, MDNLBHHLPLH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1440u, PHMNBOADBCA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301083u, LEGAIEPCIFE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301088u, HKMIBCLBFHB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301091u, OKBGKGEGLJG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301096u, CIPPDKNDOJI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301022u, HKHPMFKMLKP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301035u, FNDIOBLECMC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301032u, BOKMKGPMHHO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301033u, MHKAECMGOAC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301040u, PPKELPPMCGK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301041u, NFMAKOJOCFO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301042u, FFIOPICKIMF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301043u, LPNKAEOFIKH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301044u, NBCAGOJAAAD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301045u, NIDJNHCDMJK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301046u, CNFKFNPMCIG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301053u, LDJEPIBPKBL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301054u, IDPIFKEELOM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301055u, LFOMLLGLPIF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301089u, LOMEFAAMLAO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301062u, PGLNECHBGPE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301063u, NNLONPDOJPJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301064u, NFJPABMPGBH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301030u, EAGHEOHAPOD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301031u, OHEOFDHLFNJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301085u, CMHCFENBLCC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301090u, DLMFLLNCPGB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110041u, EIJMAEHCKKF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110042u, MDPLDBDNOAB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110090u, MFNLDANFGFA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301092u, LDJEFIHBHFG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301093u, DHIHHBKIHHG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301094u, AMLAFHCOCHB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301095u, LNPCAPIELAP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301039u, MJHICMENBLG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301002u, NCBKNLCOHGP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301003u, CKGCLPNADGN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301004u, PEAGFPFEEJH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301005u, FEHOJKAHPKC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301006u, JEFGMLGLJIJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301007u, KMBMEBEHEAD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301011u, LEOLBHEMIKG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301037u, FGGIPCFECCN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301038u, KCNCOMNBDEE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301065u, KFMKJKDHNID);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301066u, GMIAHJBFDMM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301086u, MEPKLNLHPCC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301087u, ALIGOFLEHEG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101185u, KCLDBPPJOIK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101163u, GFPHKBICLPD);
		Application.logMessageReceived -= MPNCBHDJKGI;
		foreach (IKLPOKMGCBC item in AJDMMJGANDN)
		{
			item.OONPKLNIDAK();
		}
	}

	private void CNFKFNPMCIG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ALJIKAHIJIO aLJIKAHIJIO = (ALJIKAHIJIO)DKMPBDOFJNA.PGLIFEADPLM;
		BDMBBEEBBJP bDMBBEEBBJP = (BDMBBEEBBJP)aLJIKAHIJIO.PGLIFEADPLM;
		uint num = (uint)aLJIKAHIJIO.NGKDJOAJPGD;
		JCGCEENLPID.DCFDHMKJEAE(HBBJNLLIFLC.OnInteractStateChangeTo, aLJIKAHIJIO.HOBJOPKIAIN, 0u, null, bDMBBEEBBJP.EECLMFDFDOC.NMDDKOLKCLD.IHCHOJFOAAJ, num);
	}

	private void KMBMEBEHEAD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint pAPNJOHELJJ = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		Action<bool> hNLPNIFPNNG = (Action<bool>)DKMPBDOFJNA.NGKDJOAJPGD;
		IBJLNJGAJCN.NAHGHDNBJKN(PAOIJNAMCPC.SlgStageset, pAPNJOHELJJ, hNLPNIFPNNG);
	}

	private void PGLNECHBGPE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		switch ((NODFEJPDEFA)DKMPBDOFJNA.PGLIFEADPLM)
		{
		case NODFEJPDEFA.DzQuest:
			DPANBIIHELJ.NAHGHDNBJKN(415u);
			break;
		case NODFEJPDEFA.DzInfinity:
			DPANBIIHELJ.NAHGHDNBJKN(416u);
			break;
		case NODFEJPDEFA.DzExplore:
			DPANBIIHELJ.NAHGHDNBJKN(417u);
			break;
		case NODFEJPDEFA.DzDefault:
		case NODFEJPDEFA.DzCar:
			break;
		}
	}

	private async void OHECFMKOPBG(CNIHEGJDDHA DOIHOGIHGIF)
	{
		if (OHNMBPMKECI)
		{
			LoggerHelper.Error("<color=red>[Tutorial] 正在触发抽卡引导1-5特别容错中！！！！</color>");
		}
		else
		{
			if (DOIHOGIHGIF == null || Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(1240u) || DOIHOGIHGIF.IHCHOJFOAAJ != 107 || Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(1022u))
			{
				return;
			}
			DKOELFLDODN dataById = LKPKEOCIFAI.CNOEODGIBLL.GetDataById(2L);
			if (dataById == null)
			{
				LoggerHelper.Error("<color=red>[Tutorial] 触发抽卡引导1-5特别容错失败, 没有Main=2的表数据！！！</color>");
				return;
			}
			bool flag = Singleton<BPEPFPEMNPD>.Instance.KNBALCNJLCL(ADMOHHHBPKL.System, dataById.GIEDGHCPHFO);
			bool flag2 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(12u, 0L) > 0;
			if (flag && !flag2)
			{
				LoggerHelper.Error("<color=red>[Tutorial] 触发抽卡引导1-5特别容错失败, 抽卡道具不足1个！！！</color>");
			}
			else if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Gacha))
			{
				OHNMBPMKECI = true;
				Singleton<KOOODOBOGBA>.Instance.HGPODHCFINM(KOOODOBOGBA.OFPKOLFGBEM.Tutorial, NMBFAHLNFFF: true);
				await BJFDOJOFELG.PLNEBECHPPC(202u, "触发点击1-5关卡抽卡特殊容错！");
				Singleton<KOOODOBOGBA>.Instance.HGPODHCFINM(KOOODOBOGBA.OFPKOLFGBEM.Tutorial, NMBFAHLNFFF: false);
				OHNMBPMKECI = false;
			}
		}
	}

	private void DHIHHBKIHHG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)(int)((ALJIKAHIJIO)DKMPBDOFJNA.PGLIFEADPLM).PGLIFEADPLM;
		JCGCEENLPID.DCFDHMKJEAE(HBBJNLLIFLC.OnLoaderChangeToValue, null, 0u, null, num);
	}

	private void LEOLBHEMIKG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		_ = (int)DKMPBDOFJNA.PGLIFEADPLM;
		switch ((StageSide)DKMPBDOFJNA.NGKDJOAJPGD)
		{
		case StageSide.Player1:
		{
			int num2 = LKPKEOCIFAI.NFHGNKKDPII.JHMOOPDHPFH;
			if (num2 != 0)
			{
				IBJLNJGAJCN.PEJPHLNAGGN((uint)num2, null, default);
			}
			break;
		}
		case StageSide.Player2:
		{
			int num = LKPKEOCIFAI.NFHGNKKDPII.LGJLJPMEBCE;
			if (num != 0)
			{
				IBJLNJGAJCN.PEJPHLNAGGN((uint)num, null, default);
			}
			break;
		}
		}
	}

	private async void EAGHEOHAPOD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		await UniTask.DelayFrame(1);
		if (JCGCEENLPID.LMJOHLCNKHD)
		{
			JCGCEENLPID.PLNEBECHPPC("暗区主动战斗攻击");
		}
	}

	private void HKHPMFKMLKP(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	[AsyncStateMachine(typeof(PJDPIANMIPL))]
	public UniTask<GameObject> EACNKANKJHI(RepeatedField<string> CDHKHELIMIL, bool PJPIKNJBDFN, CancellationToken OILFKMOCMON = default(CancellationToken))
	{
		PJDPIANMIPL stateMachine = default;
		stateMachine.pathInfoArray = CDHKHELIMIL;
		stateMachine.needThrow = PJPIKNJBDFN;
		stateMachine.cts = OILFKMOCMON;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<GameObject>.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder<GameObject> asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void DLMFLLNCPGB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JCGCEENLPID.DCFDHMKJEAE(HBBJNLLIFLC.OnPlayerDiscardItem, null, 0u, null);
	}

	private unsafe void FLIKJMKILMG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ > (int)checked((short)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(uint*)(nint)/*Error near IL_000d: Stack underflow*/;
		/*Error near IL_000d: Not a type handle*/;
	}

	private void CCDOAFJLNKC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		bool flag = (bool)DKMPBDOFJNA.PGLIFEADPLM;
		KOOODOBOGBA.GMLPMNKCHCO gMLPMNKCHCO = (KOOODOBOGBA.GMLPMNKCHCO)DKMPBDOFJNA.NGKDJOAJPGD;
		if (flag)
		{
			DPANBIIHELJ.FNBAFEHNDMP((uint)gMLPMNKCHCO.NHKPCEKHMKG);
			JCGCEENLPID.DCFDHMKJEAE(HBBJNLLIFLC.OnUiShow, null, 0u, null, (uint)gMLPMNKCHCO.NHKPCEKHMKG);
		}
	}

	public bool CHBHOPHEGHL(ADMOHHHBPKL INDEKEJGNPI, uint DONIJOKCEHD)
	{
		return Singleton<BPEPFPEMNPD>.Instance.CHBHOPHEGHL(INDEKEJGNPI, DONIJOKCEHD);
	}

	private void HKMIBCLBFHB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DPANBIIHELJ.NAHGHDNBJKN(701u);
	}

	private void PPKELPPMCGK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ALJIKAHIJIO aLJIKAHIJIO = (ALJIKAHIJIO)DKMPBDOFJNA.PGLIFEADPLM;
		DGKGADOHDMJ cDEPJCBIHMP = (DGKGADOHDMJ)aLJIKAHIJIO.PGLIFEADPLM;
		JCGCEENLPID.DCFDHMKJEAE(HBBJNLLIFLC.OnEnterRoomCutsceneEnd, aLJIKAHIJIO.HOBJOPKIAIN, 0u, cDEPJCBIHMP);
	}

	private void OKBGKGEGLJG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DPANBIIHELJ.NAHGHDNBJKN(5006u);
	}

	private void NCBKNLCOHGP(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	private KADEMHEBALC JHHDDHKIOOB()
	{
		IKLPOKMGCBC iKLPOKMGCBC = CKKDLAKCECD();
		if (iKLPOKMGCBC == null)
		{
			return null;
		}
		return iKLPOKMGCBC.IADFPNDOMEK switch
		{
			ADMOHHHBPKL.System => (KADEMHEBALC)Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<ECKABBNBPNG>(LODPNJFOIBN.UISystemTutorialDialog, KOOODOBOGBA.OFPKOLFGBEM.Tutorial), 
			ADMOHHHBPKL.Battle => Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<GCIAFBBNHAA>(LODPNJFOIBN.UIBattleTutorialDialog, KOOODOBOGBA.OFPKOLFGBEM.Tutorial), 
			ADMOHHHBPKL.DarkZone => Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<DLKPJOLEHHC>(LODPNJFOIBN.UIDarkZoneTutorialDialog, KOOODOBOGBA.OFPKOLFGBEM.Tutorial), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	private void PHMNBOADBCA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		/*Error near IL_0001: Not a type handle*/;
	}

	private void NNLONPDOJPJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		switch ((NODFEJPDEFA)DKMPBDOFJNA.PGLIFEADPLM)
		{
		case NODFEJPDEFA.DzQuest:
			DPANBIIHELJ.NAHGHDNBJKN(516u);
			break;
		case NODFEJPDEFA.DzInfinity:
			DPANBIIHELJ.NAHGHDNBJKN(517u);
			break;
		case NODFEJPDEFA.DzExplore:
			DPANBIIHELJ.NAHGHDNBJKN(518u);
			break;
		case NODFEJPDEFA.DzDefault:
		case NODFEJPDEFA.DzCar:
			break;
		}
	}

	private void ALIGOFLEHEG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint pAPNJOHELJJ = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		IBJLNJGAJCN.NAHGHDNBJKN(PAOIJNAMCPC.SlgBattleStart, pAPNJOHELJJ, null);
	}

	private void PCDBCFPBPPH(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	private void PCFGHAKBKHO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CKKDLAKCECD()?.ADGLFOOBIFD();
	}

	public void KIGBFEGFPLL()
	{
		IKLPOKMGCBC iKLPOKMGCBC = CKKDLAKCECD();
		if (iKLPOKMGCBC == null)
		{
			LoggerHelper.Error("[Tutorial] 当前没有进行中的引导!");
			return;
		}
		switch (iKLPOKMGCBC.IADFPNDOMEK)
		{
		case ADMOHHHBPKL.System:
			if (DPANBIIHELJ.POHNFEPEGPG(DPANBIIHELJ.OOFIIEMNJEE))
			{
				LoggerHelper.Error($"[Tutorial] 尝试在不可跳过的引导组使用跳过!     GroupId:{DPANBIIHELJ.OOFIIEMNJEE}");
			}
			else
			{
				iKLPOKMGCBC.KIGBFEGFPLL();
			}
			break;
		case ADMOHHHBPKL.Battle:
		case ADMOHHHBPKL.DarkZone:
			iKLPOKMGCBC.KIGBFEGFPLL();
			break;
		}
	}

	private void KCLDBPPJOIK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LoggerHelper.Info($"[Tutorial - Battle] 引导收到触发过场动画结束事件! Timing: {PAOIJNAMCPC.SlgDialogueEnd}    Frame: {Time.frameCount}");
		uint bGHNGDJOPPC = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		uint pAPNJOHELJJ = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		IBJLNJGAJCN.NAHGHDNBJKN(PAOIJNAMCPC.SlgDialogueEnd, pAPNJOHELJJ, null, bGHNGDJOPPC);
	}

	public bool ODLINCHEKNG(uint DONIJOKCEHD, Action<bool> KMOBGOBFCLH = null)
	{
		bool flag = DPANBIIHELJ.PEJPHLNAGGN(DONIJOKCEHD, null, new IDLMFADLPEJ
		{
			PHEPEJHFIEA = true,
			MMIFIKPLGBF = true,
			BNJFFKPALHN = true
		});
		KMOBGOBFCLH?.Invoke(flag);
		return flag;
	}

	private void GDIFHGLJFEJ(string CKDEHPPKOEB)
	{
		IKLPOKMGCBC iKLPOKMGCBC = CKKDLAKCECD();
		if (iKLPOKMGCBC != null)
		{
			switch (iKLPOKMGCBC.IADFPNDOMEK)
			{
			case ADMOHHHBPKL.System:
				iKLPOKMGCBC.PLNEBECHPPC(CKDEHPPKOEB);
				break;
			case ADMOHHHBPKL.DarkZone:
				iKLPOKMGCBC.PLNEBECHPPC(CKDEHPPKOEB);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			case ADMOHHHBPKL.Battle:
				break;
			}
		}
	}

	private void EIJMAEHCKKF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (JCGCEENLPID.LMJOHLCNKHD)
		{
			JCGCEENLPID.PLNEBECHPPC("暗区进入Slg战斗");
		}
	}

	private void NFJPABMPGBH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (OIEFCHGGDOL.LMJOHLCNKHD)
		{
			PLNEBECHPPC($"触发容错机制, 引导中出现失败界面. 当前引导组直接算完成!   GroupId:{OOFIIEMNJEE}   PageId:{AIBPKPMGBCD}");
		}
		switch ((NODFEJPDEFA)DKMPBDOFJNA.PGLIFEADPLM)
		{
		case NODFEJPDEFA.DzQuest:
			DPANBIIHELJ.NAHGHDNBJKN(615u);
			break;
		case NODFEJPDEFA.DzInfinity:
			DPANBIIHELJ.NAHGHDNBJKN(616u);
			break;
		case NODFEJPDEFA.DzExplore:
			DPANBIIHELJ.NAHGHDNBJKN(617u);
			break;
		case NODFEJPDEFA.DzDefault:
		case NODFEJPDEFA.DzCar:
		case NODFEJPDEFA.DzRogue:
		case NODFEJPDEFA.DzWeekly:
			break;
		}
	}

	private void OFJKGOLOJNA()
	{
		IBJLNJGAJCN.BOJEGKAKNCB();
	}

	public bool IBOHPKLMKFC(ADMOHHHBPKL INDEKEJGNPI, uint DDDBJCFCICI)
	{
		return INDEKEJGNPI switch
		{
			ADMOHHHBPKL.System => DPANBIIHELJ.IBOHPKLMKFC(DDDBJCFCICI), 
			ADMOHHHBPKL.Battle => IBJLNJGAJCN.IBOHPKLMKFC(DDDBJCFCICI), 
			ADMOHHHBPKL.DarkZone => JCGCEENLPID.IBOHPKLMKFC(DDDBJCFCICI), 
			_ => throw new ArgumentOutOfRangeException("tutorialType", INDEKEJGNPI, null), 
		};
	}

	private void AMLAFHCOCHB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)((ALJIKAHIJIO)DKMPBDOFJNA.PGLIFEADPLM).PGLIFEADPLM;
		JCGCEENLPID.DCFDHMKJEAE(HBBJNLLIFLC.OnLoaderLoadValueAt, null, 0u, null, num);
	}

	private void MFNLDANFGFA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		JCGCEENLPID.DCFDHMKJEAE(HBBJNLLIFLC.OnShowBossAppear, null, 0u, null, num);
	}

	private void GPDBMECCGAP(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	private void JEFGMLGLJIJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Action<bool> hNLPNIFPNNG = (Action<bool>)DKMPBDOFJNA.PGLIFEADPLM;
		uint pAPNJOHELJJ = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		IBJLNJGAJCN.NAHGHDNBJKN(PAOIJNAMCPC.SlgPrefight, pAPNJOHELJJ, hNLPNIFPNNG);
	}

	private void MPNCBHDJKGI(string FJPEDDJOIPP, string NLBKCIEGBKG, LogType PAPJDGEPNMB)
	{
		if ((PAPJDGEPNMB == LogType.Exception || PAPJDGEPNMB == LogType.Assert) && BJFDOJOFELG.LMJOHLCNKHD && (OOFIIEMNJEE == 202 || OOFIIEMNJEE == 203))
		{
			BJFDOJOFELG.PLNEBECHPPC(202u, "抽卡引导中存在Exception或Assert级别的报错  " + FJPEDDJOIPP + "  " + NLBKCIEGBKG);
		}
	}

	public bool BHHFPHLABHD(PAOIJNAMCPC DHFKMBNCLCI, uint PAPNJOHELJJ)
	{
		if (!LMJOHLCNKHD)
		{
			return false;
		}
		uint num = IBJLNJGAJCN.DKPNBBJHLJC(DHFKMBNCLCI, PAPNJOHELJJ);
		if (num == 0)
		{
			return false;
		}
		if (LKPKEOCIFAI.CFLGKPAAOHC.GetDataById(num).AMIFGLEPMIP)
		{
			return true;
		}
		return false;
	}

	private void OGOHBLMDKKK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KOOODOBOGBA.GMLPMNKCHCO gMLPMNKCHCO = (KOOODOBOGBA.GMLPMNKCHCO)DKMPBDOFJNA.NGKDJOAJPGD;
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.JIIIBLICHJO();
		if (mCCHHLJGDBF == null || (mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG != 17 && mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG != 10019 && mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG != 646))
		{
			DPANBIIHELJ.FNBAFEHNDMP((uint)gMLPMNKCHCO.NHKPCEKHMKG);
			JCGCEENLPID.DCFDHMKJEAE(HBBJNLLIFLC.OnUiShow, null, 0u, null, (uint)gMLPMNKCHCO.NHKPCEKHMKG);
		}
	}

	public override void ClearSysData()
	{
		ECKABBNBPNG eCKABBNBPNG = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<ECKABBNBPNG>(LODPNJFOIBN.UISystemTutorialDialog, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
		if (eCKABBNBPNG != null)
		{
			eCKABBNBPNG.HMOFOGPNMMH();
			eCKABBNBPNG.FCHGPGONDMM(KGLHBNLBMMA: false);
		}
		GCIAFBBNHAA gCIAFBBNHAA = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<GCIAFBBNHAA>(LODPNJFOIBN.UIBattleTutorialDialog, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
		if (gCIAFBBNHAA != null)
		{
			gCIAFBBNHAA.HMOFOGPNMMH();
			gCIAFBBNHAA.FCHGPGONDMM(KGLHBNLBMMA: false);
		}
		DLKPJOLEHHC dLKPJOLEHHC = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<DLKPJOLEHHC>(LODPNJFOIBN.UIDarkZoneTutorialDialog, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
		if (dLKPJOLEHHC != null)
		{
			dLKPJOLEHHC.HMOFOGPNMMH();
			dLKPJOLEHHC.FCHGPGONDMM(KGLHBNLBMMA: false);
		}
		foreach (IKLPOKMGCBC item in AJDMMJGANDN)
		{
			item.NIJCKENBIHJ();
		}
		EGCEGHEKMEB.Clear();
		OHNMBPMKECI = false;
		Singleton<KOOODOBOGBA>.Instance.HGPODHCFINM(KOOODOBOGBA.OFPKOLFGBEM.Tutorial, NMBFAHLNFFF: false);
		Singleton<KOOODOBOGBA>.Instance.JNCAIEFNEGJ(NMBFAHLNFFF: false);
		FKGPDNOGLPO.HIEEPMPIBJD();
	}

	private void MDNLBHHLPLH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!LMJOHLCNKHD)
		{
			return;
		}
		IKLPOKMGCBC iKLPOKMGCBC = CKKDLAKCECD();
		if (iKLPOKMGCBC == null)
		{
			return;
		}
		uint num = 0u;
		object obj = DKMPBDOFJNA.PGLIFEADPLM;
		if (obj != null)
		{
			if (!(obj is long num2))
			{
				if (obj is uint num3)
				{
					num = num3;
				}
			}
			else
			{
				num = (uint)num2;
			}
		}
		GlobalTab globalTab = (GlobalTab)DKMPBDOFJNA.NGKDJOAJPGD;
		switch (iKLPOKMGCBC.IADFPNDOMEK)
		{
		case ADMOHHHBPKL.System:
			iKLPOKMGCBC.PLNEBECHPPC($"引导点击到未解锁的功能!    uiType:{num}    {ENGMGLPAKGK.LFABLBHJIIM((globalTab != null) ? globalTab.gameObject : null)}");
			break;
		case ADMOHHHBPKL.DarkZone:
			iKLPOKMGCBC.PLNEBECHPPC($"引导点击到未解锁的功能!    uiType:{num}    {ENGMGLPAKGK.LFABLBHJIIM((globalTab != null) ? globalTab.gameObject : null)}");
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case ADMOHHHBPKL.Battle:
			break;
		}
	}

	public void EKOHDOHBJMC(WeakTutorialEffect MIHCOLAAAKN)
	{
		EGCEGHEKMEB.Remove(MIHCOLAAAKN);
		DPANBIIHELJ.MPNMIMPOMDG();
	}

	private void LOMEFAAMLAO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (OIEFCHGGDOL.LMJOHLCNKHD)
		{
			OIEFCHGGDOL.PLNEBECHPPC("暗区引导中, 离开的暗区地图!!");
		}
		OIEFCHGGDOL.LIBEDECCIJM();
	}

	public void LADMJKGGDBJ(string IKKGPGPOMCL = null)
	{
		if (EGCEGHEKMEB.Count > 0)
		{
			for (int num = EGCEGHEKMEB.Count - 1; num >= 0; num--)
			{
				WeakTutorialEffect weakTutorialEffect = EGCEGHEKMEB.get_Item(num);
				if ((bool)weakTutorialEffect)
				{
					UnityEngine.Object.Destroy(weakTutorialEffect.gameObject);
				}
			}
			EGCEGHEKMEB.Clear();
		}
		Singleton<KOOODOBOGBA>.Instance.JNCAIEFNEGJ(NMBFAHLNFFF: false);
		IKLPOKMGCBC iKLPOKMGCBC = CKKDLAKCECD();
		if (iKLPOKMGCBC == null)
		{
			LoggerHelper.Error("[Tutorial] 当前不存在进行中的引导!");
		}
		else
		{
			iKLPOKMGCBC.LADMJKGGDBJ(IKKGPGPOMCL);
		}
	}

	private unsafe void FNBOFOFHEDP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ > (int)checked((short)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(uint*)(nint)/*Error near IL_000d: Stack underflow*/;
		/*Error near IL_000d: Not a type handle*/;
	}

	private void KCNCOMNBDEE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DPANBIIHELJ.NAHGHDNBJKN(500u);
		IPJEBGDPLAL iPJEBGDPLAL = (IPJEBGDPLAL)DKMPBDOFJNA.PGLIFEADPLM;
		switch (iPJEBGDPLAL)
		{
		case IPJEBGDPLAL.NormalStage:
			DPANBIIHELJ.NAHGHDNBJKN(501u);
			break;
		case IPJEBGDPLAL.StoryStage:
			DPANBIIHELJ.NAHGHDNBJKN(502u);
			break;
		case IPJEBGDPLAL.CashStage:
			DPANBIIHELJ.NAHGHDNBJKN(503u);
			break;
		case IPJEBGDPLAL.ExpStage:
			DPANBIIHELJ.NAHGHDNBJKN(504u);
			break;
		case IPJEBGDPLAL.DailyStage:
			DPANBIIHELJ.NAHGHDNBJKN(505u);
			break;
		case IPJEBGDPLAL.WeeklyStage:
			DPANBIIHELJ.NAHGHDNBJKN(509u);
			break;
		case IPJEBGDPLAL.MythicStage:
			DPANBIIHELJ.NAHGHDNBJKN(512u);
			break;
		case IPJEBGDPLAL.TutorialStage:
			DPANBIIHELJ.NAHGHDNBJKN(507u);
			break;
		case IPJEBGDPLAL.NrtpvpStage:
			DPANBIIHELJ.NAHGHDNBJKN(511u);
			break;
		case IPJEBGDPLAL.WeaponExpStage:
			DPANBIIHELJ.NAHGHDNBJKN(506u);
			break;
		case IPJEBGDPLAL.DifficultStage:
			DPANBIIHELJ.NAHGHDNBJKN(508u);
			break;
		case IPJEBGDPLAL.WeeklyBStage:
			DPANBIIHELJ.NAHGHDNBJKN(510u);
			break;
		default:
			LoggerHelper.Info($"[Tutorial] 存在未处理的StageType:{iPJEBGDPLAL}");
			break;
		case IPJEBGDPLAL.BlankStage:
		case IPJEBGDPLAL.SequenceStage:
		case IPJEBGDPLAL.TowerStage:
		case IPJEBGDPLAL.DutyStage:
		case IPJEBGDPLAL.MythicChallengeStage:
		case IPJEBGDPLAL.DarkzoneStage:
			break;
		}
		OFJKGOLOJNA();
	}

	private void IDPIFKEELOM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DPANBIIHELJ.NAHGHDNBJKN(614u);
	}

	public bool BGOFDKPNJOC(ADMOHHHBPKL INDEKEJGNPI, uint FJBHAJILKBM)
	{
		if (IBOHPKLMKFC(INDEKEJGNPI, FJBHAJILKBM))
		{
			return true;
		}
		return INDEKEJGNPI switch
		{
			ADMOHHHBPKL.System => DPANBIIHELJ.BGBOOHFALNG(FJBHAJILKBM), 
			ADMOHHHBPKL.Battle => IBJLNJGAJCN.CHAMDGAHPOG(FJBHAJILKBM), 
			ADMOHHHBPKL.DarkZone => JCGCEENLPID.BGBOOHFALNG(FJBHAJILKBM), 
			_ => throw new ArgumentOutOfRangeException("tutorialType", INDEKEJGNPI, null), 
		};
	}

	private void PJDGDFDFIHA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		/*Error near IL_0001: Not a type handle*/;
	}

	private void MJHICMENBLG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DPANBIIHELJ.NAHGHDNBJKN(600u);
		IPJEBGDPLAL iPJEBGDPLAL = (IPJEBGDPLAL)DKMPBDOFJNA.PGLIFEADPLM;
		switch (iPJEBGDPLAL)
		{
		case IPJEBGDPLAL.NormalStage:
			DPANBIIHELJ.NAHGHDNBJKN(601u);
			break;
		case IPJEBGDPLAL.StoryStage:
			DPANBIIHELJ.NAHGHDNBJKN(602u);
			break;
		case IPJEBGDPLAL.CashStage:
			DPANBIIHELJ.NAHGHDNBJKN(603u);
			break;
		case IPJEBGDPLAL.ExpStage:
			DPANBIIHELJ.NAHGHDNBJKN(604u);
			break;
		case IPJEBGDPLAL.DailyStage:
			DPANBIIHELJ.NAHGHDNBJKN(605u);
			break;
		case IPJEBGDPLAL.WeeklyStage:
			DPANBIIHELJ.NAHGHDNBJKN(609u);
			break;
		case IPJEBGDPLAL.MythicStage:
			DPANBIIHELJ.NAHGHDNBJKN(612u);
			break;
		case IPJEBGDPLAL.TutorialStage:
			DPANBIIHELJ.NAHGHDNBJKN(607u);
			break;
		case IPJEBGDPLAL.NrtpvpStage:
			DPANBIIHELJ.NAHGHDNBJKN(611u);
			break;
		case IPJEBGDPLAL.WeaponExpStage:
			DPANBIIHELJ.NAHGHDNBJKN(606u);
			break;
		case IPJEBGDPLAL.DifficultStage:
			DPANBIIHELJ.NAHGHDNBJKN(608u);
			break;
		case IPJEBGDPLAL.WeeklyBStage:
			DPANBIIHELJ.NAHGHDNBJKN(610u);
			break;
		default:
			LoggerHelper.Info($"[Tutorial] 存在未处理的StageType:{iPJEBGDPLAL}");
			break;
		case IPJEBGDPLAL.BlankStage:
		case IPJEBGDPLAL.SequenceStage:
		case IPJEBGDPLAL.TowerStage:
		case IPJEBGDPLAL.DutyStage:
		case IPJEBGDPLAL.MythicChallengeStage:
		case IPJEBGDPLAL.DarkzoneStage:
			break;
		}
		OFJKGOLOJNA();
	}

	private void BFHIGGCBKFK(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	private void GFPHKBICLPD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OFJKGOLOJNA();
	}

	public void HCCMKAJFPMO(uint DDDBJCFCICI)
	{
		CKKDLAKCECD()?.HCCMKAJFPMO(DDDBJCFCICI);
	}

	private void FNDIOBLECMC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ALJIKAHIJIO aLJIKAHIJIO = (ALJIKAHIJIO)DKMPBDOFJNA.PGLIFEADPLM;
		BDMBBEEBBJP bDMBBEEBBJP = (BDMBBEEBBJP)aLJIKAHIJIO.PGLIFEADPLM;
		switch (bDMBBEEBBJP.EOOGFICNNAN)
		{
		case CCPAMCMKACC.Monster:
			JCGCEENLPID.DCFDHMKJEAE(HBBJNLLIFLC.OnFirstMonsterTypeEnterScreen, aLJIKAHIJIO.HOBJOPKIAIN, 0u, bDMBBEEBBJP);
			if (bDMBBEEBBJP.BEFNDFPBKPC.EHOCJDMHENJ.PMIAPCHHLIP != 0)
			{
				JCGCEENLPID.DCFDHMKJEAE(HBBJNLLIFLC.OnFirstAiTypeEnterScreen, aLJIKAHIJIO.HOBJOPKIAIN, 0u, bDMBBEEBBJP);
			}
			break;
		case CCPAMCMKACC.InteractObj:
			JCGCEENLPID.DCFDHMKJEAE(HBBJNLLIFLC.OnFirstInteractableTypeEnterScreen, aLJIKAHIJIO.HOBJOPKIAIN, 0u, bDMBBEEBBJP);
			break;
		}
	}

	private void GMIAHJBFDMM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint pAPNJOHELJJ = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		IBJLNJGAJCN.NAHGHDNBJKN(PAOIJNAMCPC.SlgPrefightPvpP2, pAPNJOHELJJ, null);
	}

	private void LNPCAPIELAP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CNIHEGJDDHA dOIHOGIHGIF = (CNIHEGJDDHA)DKMPBDOFJNA.PGLIFEADPLM;
		OHECFMKOPBG(dOIHOGIHGIF);
	}

	public void PBENEFPBAGL(WeakTutorialEffect MIHCOLAAAKN)
	{
		EGCEGHEKMEB.Add(MIHCOLAAAKN);
	}

	private void NFMAKOJOCFO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ALJIKAHIJIO aLJIKAHIJIO = (ALJIKAHIJIO)DKMPBDOFJNA.PGLIFEADPLM;
		MJDBCJAFDFE.CGPPNGDIHIG cDEPJCBIHMP = (MJDBCJAFDFE.CGPPNGDIHIG)aLJIKAHIJIO.PGLIFEADPLM;
		JCGCEENLPID.DCFDHMKJEAE(HBBJNLLIFLC.OnPlayerPropertyChangeToValue, aLJIKAHIJIO.HOBJOPKIAIN, 0u, cDEPJCBIHMP);
		JCGCEENLPID.DCFDHMKJEAE(HBBJNLLIFLC.OnPlayerPropertyChangeDelta, aLJIKAHIJIO.HOBJOPKIAIN, 0u, cDEPJCBIHMP);
	}

	private void NIDJNHCDMJK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ALJIKAHIJIO aLJIKAHIJIO = (ALJIKAHIJIO)DKMPBDOFJNA.PGLIFEADPLM;
		CPOIJOJMMMB cDEPJCBIHMP = (CPOIJOJMMMB)aLJIKAHIJIO.PGLIFEADPLM;
		JCGCEENLPID.DCFDHMKJEAE(HBBJNLLIFLC.OnGlobalVigilantChangeTo, aLJIKAHIJIO.HOBJOPKIAIN, 0u, cDEPJCBIHMP);
	}

	private void JLJEHJLOGFI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		/*Error near IL_0001: Not a type handle*/;
	}

	private void HEDCINOBAIE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		/*Error near IL_0001: Not a type handle*/;
	}

	private void CIPPDKNDOJI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (LMJOHLCNKHD)
		{
			uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
			string cKDEHPPKOEB = $"[Tutorial] 消息事件存在报错, 当前的引导会被关闭!  MessageId: {num}";
			GDIFHGLJFEJ(cKDEHPPKOEB);
		}
	}

	public bool HGDDMEFBAHK()
	{
		if (!LMJOHLCNKHD)
		{
			return true;
		}
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF>(LODPNJFOIBN.UIComGuideDialogV2PPT, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF2 = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF>(LODPNJFOIBN.UIGuidePPTDialog, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
		if (mCCHHLJGDBF != null || mCCHHLJGDBF2 != null)
		{
			LoggerHelper.Info("[Tutorial] AllowTriggerEsc Tutorial层存在Ppt");
			return true;
		}
		KADEMHEBALC kADEMHEBALC = JHHDDHKIOOB();
		if (kADEMHEBALC == null)
		{
			LoggerHelper.Info("[Tutorial] AllowTriggerEsc tutorialBaseDialog is null!!");
			return false;
		}
		if (!kADEMHEBALC.HGDDMEFBAHK())
		{
			return false;
		}
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF3 = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI) ?? Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
		if (mCCHHLJGDBF3 == null)
		{
			return false;
		}
		Transform transform = MMJCJHGDHGJ.ELKJBCBJPNG(mCCHHLJGDBF3.MJNHLHOIFMD, "Btn_Close");
		if ((bool)transform)
		{
			Button component = transform.GetComponent<Button>();
			if ((bool)component)
			{
				if (!component.gameObject.activeInHierarchy)
				{
					return false;
				}
				return true;
			}
			UIContainer component2 = transform.GetComponent<UIContainer>();
			if ((bool)component2)
			{
				if (!component2.BAELAHFIHKD().gameObject.activeInHierarchy)
				{
					return false;
				}
				return true;
			}
		}
		return false;
	}
}

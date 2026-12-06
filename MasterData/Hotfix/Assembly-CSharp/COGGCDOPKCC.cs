using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class COGGCDOPKCC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class GFABKGKPFLM
	{
		public uint NAJIIMOICOE;

		public bool FKLGJMMHDNG;

		public List<KGJMLFKNLBC> OFMLKNCMDKN = new List<KGJMLFKNLBC>();

		public Action GABHIJJKEOE;
	}

	[CompilerGenerated]
	private sealed class OFFLFKIEJJB
	{
		public COGGCDOPKCC _003C_003E4__this;

		public int cur;

		public int total;

		public Action _003C_003E9__1;

		internal void FECLOMDCGOG()
		{
			_003C_003E4__this.HBHEBADCCDA.FillAmount = (float)cur / (float)total;
			_003C_003E4__this.JIOGBBNINNP.FillAmount = 0f;
			_003C_003E4__this.GDJJIJPFFGJ(_003C_003E4__this.JIOGBBNINNP, 0f, (float)cur / (float)total, 0.6f, () =>
			{
				_003C_003E4__this.FIGCOMPELAA();
			}).Forget();
		}

		public OFFLFKIEJJB()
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

		internal void CFDALOPONPB()
		{
			_003C_003E4__this.FIGCOMPELAA();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct DGCANPEDEKF : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float fromPercent;

		public float toPercent;

		public float durationSeconds;

		public COGGCDOPKCC _003C_003E4__this;

		public SmoothMask slider;

		public Action callBack;

		private float _003CstartTime_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			COGGCDOPKCC cOGGCDOPKCC = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003CstartTime_003E5__2 = Time.time;
					fromPercent = Mathf.Clamp01(fromPercent);
					toPercent = Mathf.Clamp01(toPercent);
					durationSeconds = Mathf.Max(0.0001f, durationSeconds);
					goto IL_0057;
				}
				UniTask.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00bd;
				IL_00bd:
				awaiter.GetResult();
				float num2 = Mathf.Clamp01((Time.time - _003CstartTime_003E5__2) / durationSeconds);
				float fillAmount = Mathf.Lerp(fromPercent, toPercent, num2);
				slider.FillAmount = fillAmount;
				if (!(num2 >= 1f))
				{
					goto IL_0057;
				}
				callBack?.Invoke();
				goto end_IL_000e;
				IL_0057:
				awaiter = UniTask.Yield(PlayerLoopTiming.Update, cOGGCDOPKCC.MLLNNPOCEDM.GetCancellationTokenOnDestroy()).GetAwaiter();
				if (!awaiter.IsCompleted)
				{
					num = (_003C_003E1__state = 0);
					_003C_003Eu__1 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				goto IL_00bd;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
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

	private List<KGJMLFKNLBC> CPKAEMIMMKK = new List<KGJMLFKNLBC>();

	private uint KJCIKGFCDEP;

	private List<KGJMLFKNLBC> BFMJGFMHFDM;

	private Action FLENMJFHPKK;

	private bool HDNMEONPGJK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private Text OILDEEEJKKC;

	private Component GDAFPBPJKPG;

	private Button ACIGMDEHIGH;

	private Button CHKKAGEBHIL;

	private RectTransform FAALMOIFKAC;

	private RectTransform AJDIGIIJICL;

	private ScrollListChild KAJIADBBMCL;

	private SmoothMask HBHEBADCCDA;

	private SmoothMask JIOGBBNINNP;

	private ScrollListChild EMDFAECEFCL;

	private RectTransform OEPILFIMIKF;

	private RectTransform HAOKHINDNBO;

	private Text IMKIHMAHPHJ;

	private RectTransform OPIAMCINHNL;

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void PCPANOLKFGF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(ACIGMDEHIGH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(CHKKAGEBHIL).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIKittyCafeMakePanel);
		};
	}

	public COGGCDOPKCC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is GFABKGKPFLM gFABKGKPFLM)
		{
			KJCIKGFCDEP = gFABKGKPFLM.NAJIIMOICOE;
			BFMJGFMHFDM = gFABKGKPFLM.OFMLKNCMDKN;
			foreach (uint item in LKPKEOCIFAI.KNDEPDNCHCB.GetDataById(KJCIKGFCDEP).AEBGIGLHENM)
			{
				KGJMLFKNLBC dataById = LKPKEOCIFAI.NHEPBCBBAKP.GetDataById(item);
				CPKAEMIMMKK.Add(dataById);
			}
			FLENMJFHPKK = gFABKGKPFLM.GABHIJJKEOE;
			HDNMEONPGJK = gFABKGKPFLM.FKLGJMMHDNG;
			CPKAEMIMMKK.Sort((KGJMLFKNLBC a, KGJMLFKNLBC b) =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0005: Stack underflow*/ >= checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (3730321462u != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0013: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0013: Invalid branch target*/;
			});
		}
		else
		{
			UnityEngine.Debug.LogError("传入关卡id错误！");
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<EEDEOLNDCFF>.Instance?.KJHPHEEFAOK();
		FLENMJFHPKK?.Invoke();
	}

	private void FIGCOMPELAA()
	{
		if (HDNMEONPGJK)
		{
			DLODMMBEMDK(NGADOECMJMP: true);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeProsperUpDialog);
		}
	}

	[AsyncStateMachine(typeof(DGCANPEDEKF))]
	public UniTask GDJJIJPFFGJ(SmoothMask LOIEODPGAPK, float DOPHJGKMLBI, float DMICGECFBOL, float AGPDDKMFNDF, Action LBMGENDDBAI = null)
	{
		DGCANPEDEKF stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.slider = LOIEODPGAPK;
		stateMachine.fromPercent = DOPHJGKMLBI;
		stateMachine.toPercent = DMICGECFBOL;
		stateMachine.durationSeconds = AGPDDKMFNDF;
		stateMachine.callBack = LBMGENDDBAI;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void BBFPDMEPCPB()
	{
		OEPILFIMIKF.KJKHOEOBEPE(JLDANEKNAAH: false);
		MCBADPAOMJF dataById = LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(KJCIKGFCDEP + 1, ignoreEmpty: true);
		if (dataById != null && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById.BJOBIOMLHOD)
		{
			OEPILFIMIKF.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		OILDEEEJKKC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Add");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Component>("mBtn_Close");
		ACIGMDEHIGH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Quit");
		CHKKAGEBHIL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GotoCollect");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mScrollListChild_Content");
		AJDIGIIJICL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mSuperGridScrollerController_GrpRewardList");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		HBHEBADCCDA = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpAddBar");
		JIOGBBNINNP = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		OEPILFIMIKF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Next");
		HAOKHINDNBO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Confirm");
		IMKIHMAHPHJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Empty");
		OPIAMCINHNL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Viewport");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void AFLNALJIAAE(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void HEIOIBOCHLK()
	{
		OFFLFKIEJJB CS_0024_003C_003E8__locals20 = new OFFLFKIEJJB();
		CS_0024_003C_003E8__locals20._003C_003E4__this = this;
		base.HEIOIBOCHLK();
		BBFPDMEPCPB();
		KAJIADBBMCL.PNIJEOPHBEE();
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(Singleton<LMAIIFAKIDH>.Instance.KIDKGMADPCF);
		GAPBBEOBNKF.text = oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE;
		foreach (KGJMLFKNLBC item in CPKAEMIMMKK)
		{
			new JECEFIFOKBE(KAJIADBBMCL.JBJILGPFMHJ()).PKBKGFGNFBL(item);
		}
		int num = 0;
		Singleton<LMAIIFAKIDH>.Instance.PGAANFJIANN();
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		foreach (KGJMLFKNLBC item2 in BFMJGFMHFDM)
		{
			for (int i = 0; i < item2.EKBBHDHGMPJ.OMLJOLDNBOE.Count; i++)
			{
				if (item2.EKBBHDHGMPJ.OMLJOLDNBOE[i] == Singleton<LMAIIFAKIDH>.Instance.KIDKGMADPCF)
				{
					num += (int)item2.EKBBHDHGMPJ.DNKINNAGKKE[i];
				}
				else if (dictionary.ContainsKey(item2.EKBBHDHGMPJ.OMLJOLDNBOE[i]))
				{
					dictionary.get_Item(item2.EKBBHDHGMPJ.OMLJOLDNBOE[i]) += (int)item2.EKBBHDHGMPJ.DNKINNAGKKE[i];
				}
				else
				{
					dictionary.Add(item2.EKBBHDHGMPJ.OMLJOLDNBOE[i], (int)item2.EKBBHDHGMPJ.DNKINNAGKKE[i]);
				}
			}
		}
		EMDFAECEFCL.PNIJEOPHBEE();
		if (dictionary.Count > 0)
		{
			OPIAMCINHNL.KJKHOEOBEPE(JLDANEKNAAH: true);
			IMKIHMAHPHJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			foreach (KeyValuePair<uint, int> item3 in dictionary)
			{
				uint key = item3.Key;
				int value = item3.Value;
				MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(EMDFAECEFCL.JBJILGPFMHJ());
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key);
				mJHJCPICCOD.AGBIEHDPONB(dataById, value, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
				mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
			}
		}
		else
		{
			OPIAMCINHNL.KJKHOEOBEPE(JLDANEKNAAH: false);
			IMKIHMAHPHJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			bool flag = true;
			foreach (uint item4 in LKPKEOCIFAI.KNDEPDNCHCB.GetDataById(KJCIKGFCDEP).AEBGIGLHENM)
			{
				if (Singleton<LMAIIFAKIDH>.Instance.AHAHNAIPLFC(item4))
				{
					flag = false;
					break;
				}
			}
			if (flag || num > 0)
			{
				IMKIHMAHPHJ.text = HOMJKCMHFCE.OEFJKLGKDEC(275165);
			}
			else
			{
				IMKIHMAHPHJ.text = HOMJKCMHFCE.OEFJKLGKDEC(275163);
			}
		}
		OILDEEEJKKC.text = $"+{num}";
		(CS_0024_003C_003E8__locals20.cur, CS_0024_003C_003E8__locals20.total) = Singleton<LMAIIFAKIDH>.Instance.JFNJLFJFAIK();
		if (num <= 0)
		{
			OILDEEEJKKC.text = "";
			HBHEBADCCDA.FillAmount = CS_0024_003C_003E8__locals20.cur / CS_0024_003C_003E8__locals20.total;
			JIOGBBNINNP.FillAmount = CS_0024_003C_003E8__locals20.cur / CS_0024_003C_003E8__locals20.total;
			return;
		}
		float num2 = (float)CS_0024_003C_003E8__locals20.cur / (float)CS_0024_003C_003E8__locals20.total;
		float num3 = (float)(CS_0024_003C_003E8__locals20.cur - num) / (float)CS_0024_003C_003E8__locals20.total;
		if (Singleton<LMAIIFAKIDH>.Instance.MHHFMANHECB > 1 && HDNMEONPGJK)
		{
			DLODMMBEMDK(NGADOECMJMP: false);
			num3 = 0.75f;
			num2 = 1f;
			HBHEBADCCDA.FillAmount = num2;
			JIOGBBNINNP.FillAmount = num3;
			GDJJIJPFFGJ(JIOGBBNINNP, 0.75f, 1f, 0.6f, () =>
			{
				CS_0024_003C_003E8__locals20._003C_003E4__this.HBHEBADCCDA.FillAmount = (float)CS_0024_003C_003E8__locals20.cur / (float)CS_0024_003C_003E8__locals20.total;
				CS_0024_003C_003E8__locals20._003C_003E4__this.JIOGBBNINNP.FillAmount = 0f;
				CS_0024_003C_003E8__locals20._003C_003E4__this.GDJJIJPFFGJ(CS_0024_003C_003E8__locals20._003C_003E4__this.JIOGBBNINNP, 0f, (float)CS_0024_003C_003E8__locals20.cur / (float)CS_0024_003C_003E8__locals20.total, 0.6f, () =>
				{
					CS_0024_003C_003E8__locals20._003C_003E4__this.FIGCOMPELAA();
				}).Forget();
			}).Forget();
		}
		else
		{
			HBHEBADCCDA.FillAmount = num2;
			JIOGBBNINNP.FillAmount = num3;
			GDJJIJPFFGJ(JIOGBBNINNP, num3, num2, 1f, FIGCOMPELAA).Forget();
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}

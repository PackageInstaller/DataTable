using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JELACDPAJMB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct OPDIBPENBFH : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public uint chatId;

		public JELACDPAJMB _003C_003E4__this;

		private List<LBAOEEPHAKB>.Enumerator _003C_003E7__wrap1;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			JELACDPAJMB jELACDPAJMB = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					ACHCOFNEFGG dataById = LKPKEOCIFAI.BIPFNCEGNLB.GetDataById(chatId);
					List<LBAOEEPHAKB> list = new List<LBAOEEPHAKB>();
					IEnumerator<uint> enumerator = dataById.BJHIGAPDGBP.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							uint current = enumerator.Current;
							LBAOEEPHAKB dataById2 = LKPKEOCIFAI.IKEEEGCJOLI.GetDataById(current);
							if (dataById2 != null)
							{
								list.Add(dataById2);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					list.Sort((LBAOEEPHAKB a, LBAOEEPHAKB b) => a.CJNEODFGAGP.CompareTo(b.CJNEODFGAGP));
					jELACDPAJMB.OAKCLOBBIKK.KJKHOEOBEPE(JLDANEKNAAH: false);
					jELACDPAJMB.CJHBPJIAHGA.KJKHOEOBEPE(JLDANEKNAAH: false);
					_003C_003E7__wrap1 = list.GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_0197;
					}
					UniTask.Awaiter awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0190;
					IL_0190:
					awaiter.GetResult();
					goto IL_0197;
					IL_0197:
					if (_003C_003E7__wrap1.MoveNext())
					{
						LBAOEEPHAKB current2 = _003C_003E7__wrap1.Current;
						if (Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Male)
						{
							jELACDPAJMB.KHGBLLABBEF(current2.HEDECECIIOM, JPKBLHJDOAI.MEKONCAOKFG(current2.LOKJKDJOHNB), current2.EBDKFFGHJOI);
						}
						else
						{
							jELACDPAJMB.KHGBLLABBEF(current2.HEDECECIIOM, JPKBLHJDOAI.MEKONCAOKFG(current2.BJJGAOECIMD), current2.EBDKFFGHJOI);
						}
						awaiter = UniTask.Delay(1000).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0190;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap1 = default;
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

	private Dictionary<uint, int> OJHODPDLBKN = new Dictionary<uint, int>();

	public MLOBFBNHHHG NMFNCAJDPAA;

	private int BJILKLLPAMA;

	private int DHNOLMFGFJI;

	private bool JEFCHGNBOGF = true;

	private uint JNLGKCFBADM;

	private GameObject FPNDEHLDEFL;

	private GameObject OMPEJBKDOBE;

	private ABMFPABCHEM BCDOOAHLDJC;

	private ABMFPABCHEM JDLNGCALDKK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Animator KNLOEPNJDIK;

	private RectTransform ENPNBPDLPHA;

	private ScrollListChild LGIJJHAFMBF;

	private RectTransform CJHBPJIAHGA;

	private RectTransform FIBGFDAICLG;

	private ScrollListChild BGEHGOPNEIN;

	private RectTransform OAKCLOBBIKK;

	private Button GFKJCDIECBK;

	private RectTransform FLPKHBEKEOA;

	private RectTransform GBGBAEENCFN;

	private RectTransform IGECKJOHAGA;

	private RectTransform EGGPGBIIPOI;

	private RectTransform IMABOBAMFKI;

	private RectTransform FCANACEJLEG;

	private Text OLLOLOJOOAD;

	private RectTransform NIPAHLCEIKC;

	private Image KGBPOFNHLGJ;

	private RectTransform GDGELNLCDIJ;

	private Text LKHNOOOHHAK;

	private RectTransform OAJFFHJOHAE;

	private Image BKBMALEOBGO;

	private void AEABJOJAJAD()
	{
		BCDOOAHLDJC.AEABJOJAJAD(DHNOLMFGFJI, null);
		JDLNGCALDKK.AEABJOJAJAD(BJILKLLPAMA, null);
	}

	private void HPABKFIJFIC(string FCMKJABEDAA, string HJANMMINPGN)
	{
		CJHBPJIAHGA.KJKHOEOBEPE(JLDANEKNAAH: true);
		FCANACEJLEG.KJKHOEOBEPE(JLDANEKNAAH: false);
		NIPAHLCEIKC.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (!string.IsNullOrEmpty(HJANMMINPGN))
		{
			NIPAHLCEIKC.KJKHOEOBEPE(JLDANEKNAAH: true);
			KGBPOFNHLGJ.sprite = APCFNMEIDEM.IIJIOGDLGDF(HJANMMINPGN);
		}
		else
		{
			FCANACEJLEG.KJKHOEOBEPE(JLDANEKNAAH: true);
			OLLOLOJOOAD.text = FCMKJABEDAA;
		}
	}

	[CompilerGenerated]
	private void GINEDMOIDNN(GameObject PJIBLJBPEAO)
	{
		if (JEFCHGNBOGF)
		{
			NMFNCAJDPAA.LBMGENDDBAI = () =>
			{
				Singleton<HNODGCDADKL>.Instance.BJPJHKFFAGP(NMFNCAJDPAA.CJFIHOFKGBI, (int errCode) =>
				{
					if (errCode == -1000001)
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnConfirmEvent, JBMCOJOIJKO.FNFAPNNDOMG.PMBOGKDFDJP.Loot, null);
					}
				});
			};
		}
		else
		{
			NMFNCAJDPAA.LBMGENDDBAI = () =>
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnConfirmEvent, JBMCOJOIJKO.FNFAPNNDOMG.PMBOGKDFDJP.Loot, null);
			};
		}
		OBBAHOMKLNP();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourPlunderDialog, NMFNCAJDPAA);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BPEABJHNNOE.JFHELBAHNIM(EANLGNOHIBE);
		CGDHPKGCMEG dataById = LKPKEOCIFAI.CJEBKEMLJOF.GetDataById(NMFNCAJDPAA.JHNIONLDMFA);
		JNLGKCFBADM = dataById.LLHOLOLDGHL;
		ICCPLPEBJMI dataById2 = LKPKEOCIFAI.MKFOCHEPLNM.GetDataById(JNLGKCFBADM);
		if (dataById2 != null)
		{
			OJHODPDLBKN.Clear();
			foreach (uint item in dataById2.BJHIGAPDGBP)
			{
				HDNNHGHIHAH dataById3 = LKPKEOCIFAI.MFCCGPLFDOJ.GetDataById(item);
				OJHODPDLBKN.Add(item, (int)dataById3.HKBKMKOIBMD);
			}
		}
		uint num = BPEABJHNNOE.OLHNGIBBFEO(OJHODPDLBKN);
		HDNNHGHIHAH dataById4 = LKPKEOCIFAI.MFCCGPLFDOJ.GetDataById(num);
		BJILKLLPAMA = (int)dataById4.LPLFNHGDJOK;
		DHNOLMFGFJI = (int)dataById4.GGJLKLIECAM;
		JEFCHGNBOGF = NMFNCAJDPAA.HEDCPPCEKLP == 0;
		BKLNOBHICGJ();
		BLNADMDHGNK();
	}

	private void BLNADMDHGNK()
	{
		MMLKGEJFGGL();
		KDOCEIDELPE();
		GDAFPBPJKPG.interactable = false;
		GFKJCDIECBK.KJKHOEOBEPE(JLDANEKNAAH: false);
		FLPKHBEKEOA.KJKHOEOBEPE(JLDANEKNAAH: false);
		IGECKJOHAGA.KJKHOEOBEPE(JLDANEKNAAH: false);
		IMABOBAMFKI.KJKHOEOBEPE(JLDANEKNAAH: false);
		EGGPGBIIPOI.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	[CompilerGenerated]
	private void BNNKMNKEOPM(object BPHHALPPCME)
	{
		GDAFPBPJKPG.onClick.Invoke();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (FPNDEHLDEFL != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(FPNDEHLDEFL);
			FPNDEHLDEFL = null;
		}
		if (OMPEJBKDOBE != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(OMPEJBKDOBE);
			OMPEJBKDOBE = null;
		}
		if (BCDOOAHLDJC != null)
		{
			BCDOOAHLDJC.MHEEICBDOEE();
			BCDOOAHLDJC = null;
		}
		if (JDLNGCALDKK != null)
		{
			JDLNGCALDKK.MHEEICBDOEE();
			JDLNGCALDKK = null;
		}
	}

	[CompilerGenerated]
	private void DAIIKJJIFEJ(object PDHMIFOADMN)
	{
		KNLOEPNJDIK.SetTrigger("FadeIn_Start");
		AEABJOJAJAD();
		JMNKAHAFJKC(1.5f, (object BPHHALPPCME) =>
		{
			LCKLPHAEICP dataById = LKPKEOCIFAI.LOLLALCNDDC.GetDataById(JEFCHGNBOGF ? NMFNCAJDPAA.CJFIHOFKGBI : NMFNCAJDPAA.HEDCPPCEKLP);
			switch (JNLGKCFBADM)
			{
			case 1u:
				JHOIAICHLNA(JEFCHGNBOGF ? dataById.KJAACJBPKAO : dataById.JDAFIFADJFO);
				EGGPGBIIPOI.KJKHOEOBEPE(JLDANEKNAAH: true);
				KNLOEPNJDIK.SetInteger("Switch", 2);
				break;
			case 2u:
				JHOIAICHLNA(dataById.JHKAALBNCJN);
				IMABOBAMFKI.KJKHOEOBEPE(JLDANEKNAAH: true);
				KNLOEPNJDIK.SetInteger("Switch", 0);
				break;
			case 3u:
				JHOIAICHLNA(JEFCHGNBOGF ? dataById.JDAFIFADJFO : dataById.KJAACJBPKAO);
				IGECKJOHAGA.KJKHOEOBEPE(JLDANEKNAAH: true);
				KNLOEPNJDIK.SetInteger("Switch", 1);
				break;
			}
			GDAFPBPJKPG.interactable = true;
			FLPKHBEKEOA.KJKHOEOBEPE(JLDANEKNAAH: true);
		});
	}

	private void KDOCEIDELPE()
	{
		if (BCDOOAHLDJC == null)
		{
			Transform iIHMKDNGOAA = BGEHGOPNEIN.GHHMGPGKEBD();
			BCDOOAHLDJC = new ABMFPABCHEM(iIHMKDNGOAA);
		}
		if (JDLNGCALDKK == null)
		{
			Transform iIHMKDNGOAA2 = LGIJJHAFMBF.GHHMGPGKEBD();
			JDLNGCALDKK = new ABMFPABCHEM(iIHMKDNGOAA2);
		}
	}

	[CompilerGenerated]
	private void GOGJMFFDLEE(object BPHHALPPCME)
	{
		LCKLPHAEICP dataById = LKPKEOCIFAI.LOLLALCNDDC.GetDataById(JEFCHGNBOGF ? NMFNCAJDPAA.CJFIHOFKGBI : NMFNCAJDPAA.HEDCPPCEKLP);
		switch (JNLGKCFBADM)
		{
		case 1u:
			JHOIAICHLNA(JEFCHGNBOGF ? dataById.KJAACJBPKAO : dataById.JDAFIFADJFO);
			EGGPGBIIPOI.KJKHOEOBEPE(JLDANEKNAAH: true);
			KNLOEPNJDIK.SetInteger("Switch", 2);
			break;
		case 2u:
			JHOIAICHLNA(dataById.JHKAALBNCJN);
			IMABOBAMFKI.KJKHOEOBEPE(JLDANEKNAAH: true);
			KNLOEPNJDIK.SetInteger("Switch", 0);
			break;
		case 3u:
			JHOIAICHLNA(JEFCHGNBOGF ? dataById.JDAFIFADJFO : dataById.KJAACJBPKAO);
			IGECKJOHAGA.KJKHOEOBEPE(JLDANEKNAAH: true);
			KNLOEPNJDIK.SetInteger("Switch", 1);
			break;
		}
		GDAFPBPJKPG.interactable = true;
		FLPKHBEKEOA.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		ENPNBPDLPHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSpine_0_Root");
		LGIJJHAFMBF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_0");
		CJHBPJIAHGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bubble_Right");
		FIBGFDAICLG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans__GrpSpine_1_Root");
		BGEHGOPNEIN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_1");
		OAKCLOBBIKK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bubble_Left");
		GFKJCDIECBK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnStart");
		FLPKHBEKEOA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextNext");
		GBGBAEENCFN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRound1");
		IGECKJOHAGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpWin");
		EGGPGBIIPOI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLose");
		IMABOBAMFKI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDraw");
		FCANACEJLEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChat_Right");
		OLLOLOJOOAD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Chat_Right");
		NIPAHLCEIKC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmoji_Right");
		KGBPOFNHLGJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Emoji_Right");
		GDGELNLCDIJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChat_Left");
		LKHNOOOHHAK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Chat_Left");
		OAJFFHJOHAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmoji_Left");
		BKBMALEOBGO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Emoji_Left");
	}

	public JELACDPAJMB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NMFNCAJDPAA = BLBAOLKJKLI.CEGOMBCLFEM as MLOBFBNHHHG;
	}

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

	private void KHGBLLABBEF(uint JHFANBOIACB, string FCMKJABEDAA, string HJANMMINPGN)
	{
		if (JHFANBOIACB == 1 && JEFCHGNBOGF)
		{
			HPABKFIJFIC(FCMKJABEDAA, HJANMMINPGN);
		}
		else if (JHFANBOIACB == 1 && !JEFCHGNBOGF)
		{
			IFNDNPOCBFE(FCMKJABEDAA, HJANMMINPGN);
		}
		else if (JHFANBOIACB == 2 && JEFCHGNBOGF)
		{
			IFNDNPOCBFE(FCMKJABEDAA, HJANMMINPGN);
		}
		else if (JHFANBOIACB == 2 && !JEFCHGNBOGF)
		{
			HPABKFIJFIC(FCMKJABEDAA, HJANMMINPGN);
		}
	}

	[CompilerGenerated]
	private void OFFBFAEPAOI()
	{
		Singleton<HNODGCDADKL>.Instance.BJPJHKFFAGP(NMFNCAJDPAA.CJFIHOFKGBI, (int errCode) =>
		{
			if (errCode == -1000001)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnConfirmEvent, JBMCOJOIJKO.FNFAPNNDOMG.PMBOGKDFDJP.Loot, null);
			}
		});
	}

	private void ECIGHLJOPKO(string LJOKKHADJFE, object BPHHALPPCME, object KFGMKBJHBGB)
	{
		OMPEJBKDOBE = (GameObject)BPHHALPPCME;
		if (!(OMPEJBKDOBE == null))
		{
			OMPEJBKDOBE.transform.SetParent(ENPNBPDLPHA, worldPositionStays: false);
			OMPEJBKDOBE.transform.localPosition = Vector3.zero;
			GFSpineUI component = OMPEJBKDOBE.GetComponent<GFSpineUI>();
			if (component != null)
			{
				component.PBEDHJLFBHF(Singleton<HAPJHGJPHMA>.Instance.PJOPLFMLOPC(NMFNCAJDPAA.CJFIHOFKGBI).LOFOELMBDBM);
				component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
			}
		}
	}

	private void MMLKGEJFGGL()
	{
		Singleton<JIHMNDGPNMF>.Instance.PFBMNIEDBFB(Singleton<HAPJHGJPHMA>.Instance.PJOPLFMLOPC(NMFNCAJDPAA.HEDCPPCEKLP).LOFOELMBDBM, FBKFDFPCMKP);
		Singleton<JIHMNDGPNMF>.Instance.PFBMNIEDBFB(Singleton<HAPJHGJPHMA>.Instance.PJOPLFMLOPC(NMFNCAJDPAA.CJFIHOFKGBI).LOFOELMBDBM, ECIGHLJOPKO);
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[AsyncStateMachine(typeof(OPDIBPENBFH))]
	private UniTask JHOIAICHLNA(uint NGNEOFNOIHG)
	{
		OPDIBPENBFH stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.chatId = NGNEOFNOIHG;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void BKLNOBHICGJ()
	{
		JMNKAHAFJKC(1.5f, (object PDHMIFOADMN) =>
		{
			KNLOEPNJDIK.SetTrigger("FadeIn_Start");
			AEABJOJAJAD();
			JMNKAHAFJKC(1.5f, (object BPHHALPPCME) =>
			{
				LCKLPHAEICP dataById = LKPKEOCIFAI.LOLLALCNDDC.GetDataById(JEFCHGNBOGF ? NMFNCAJDPAA.CJFIHOFKGBI : NMFNCAJDPAA.HEDCPPCEKLP);
				switch (JNLGKCFBADM)
				{
				case 1u:
					JHOIAICHLNA(JEFCHGNBOGF ? dataById.KJAACJBPKAO : dataById.JDAFIFADJFO);
					EGGPGBIIPOI.KJKHOEOBEPE(JLDANEKNAAH: true);
					KNLOEPNJDIK.SetInteger("Switch", 2);
					break;
				case 2u:
					JHOIAICHLNA(dataById.JHKAALBNCJN);
					IMABOBAMFKI.KJKHOEOBEPE(JLDANEKNAAH: true);
					KNLOEPNJDIK.SetInteger("Switch", 0);
					break;
				case 3u:
					JHOIAICHLNA(JEFCHGNBOGF ? dataById.JDAFIFADJFO : dataById.KJAACJBPKAO);
					IGECKJOHAGA.KJKHOEOBEPE(JLDANEKNAAH: true);
					KNLOEPNJDIK.SetInteger("Switch", 1);
					break;
				}
				GDAFPBPJKPG.interactable = true;
				FLPKHBEKEOA.KJKHOEOBEPE(JLDANEKNAAH: true);
			});
		});
		GDAFPBPJKPG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (JEFCHGNBOGF)
			{
				NMFNCAJDPAA.LBMGENDDBAI = () =>
				{
					Singleton<HNODGCDADKL>.Instance.BJPJHKFFAGP(NMFNCAJDPAA.CJFIHOFKGBI, (int errCode) =>
					{
						if (errCode == -1000001)
						{
							Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnConfirmEvent, JBMCOJOIJKO.FNFAPNNDOMG.PMBOGKDFDJP.Loot, null);
						}
					});
				};
			}
			else
			{
				NMFNCAJDPAA.LBMGENDDBAI = () =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnConfirmEvent, JBMCOJOIJKO.FNFAPNNDOMG.PMBOGKDFDJP.Loot, null);
				};
			}
			OBBAHOMKLNP();
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourPlunderDialog, NMFNCAJDPAA);
		});
		JMNKAHAFJKC(8f, (object BPHHALPPCME) =>
		{
			GDAFPBPJKPG.onClick.Invoke();
		});
	}

	private void IFNDNPOCBFE(string FCMKJABEDAA, string HJANMMINPGN)
	{
		OAKCLOBBIKK.KJKHOEOBEPE(JLDANEKNAAH: true);
		GDGELNLCDIJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		OAJFFHJOHAE.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (!string.IsNullOrEmpty(HJANMMINPGN))
		{
			OAJFFHJOHAE.KJKHOEOBEPE(JLDANEKNAAH: true);
			BKBMALEOBGO.sprite = APCFNMEIDEM.IIJIOGDLGDF(HJANMMINPGN);
		}
		else
		{
			GDGELNLCDIJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			LKHNOOOHHAK.text = FCMKJABEDAA;
		}
	}

	protected override void EHGDEJNJBGA()
	{
		base.EHGDEJNJBGA();
		GFKJCDIECBK.interactable = true;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void FBKFDFPCMKP(string LJOKKHADJFE, object BPHHALPPCME, object KFGMKBJHBGB)
	{
		FPNDEHLDEFL = (GameObject)BPHHALPPCME;
		if (!(FPNDEHLDEFL == null))
		{
			FPNDEHLDEFL.transform.SetParent(FIBGFDAICLG, worldPositionStays: false);
			FPNDEHLDEFL.transform.localPosition = Vector3.zero;
			GFSpineUI component = FPNDEHLDEFL.GetComponent<GFSpineUI>();
			if (component != null)
			{
				component.PBEDHJLFBHF(Singleton<HAPJHGJPHMA>.Instance.PJOPLFMLOPC(NMFNCAJDPAA.HEDCPPCEKLP).LOFOELMBDBM);
				component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
			}
		}
	}
}

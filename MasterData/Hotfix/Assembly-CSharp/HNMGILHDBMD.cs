using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using Lobby.World;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HNMGILHDBMD
{
	private class IFBBPJCGOAH
	{
		[CompilerGenerated]
		private sealed class KPJHPJOKMAA : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public IFBBPJCGOAH _003C_003E4__this;

			unsafe object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					//IL_0003: Invalid comparison between Unknown and I
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((nint)/*Error near IL_0004: Stack underflow*/ >= (nint)(*(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/))
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}

			unsafe object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					//IL_0003: Invalid comparison between Unknown and I
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((nint)/*Error near IL_0004: Stack underflow*/ >= (nint)(*(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/))
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}

			[DebuggerHidden]
			public KPJHPJOKMAA(int _003C_003E1__state)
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
				IFBBPJCGOAH iFBBPJCGOAH = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E2__current = new WaitForEndOfFrame();
					_003C_003E1__state = 1;
					return true;
				case 1:
					_003C_003E1__state = -1;
					iFBBPJCGOAH.HJNBDDDKODI();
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

		private Text GKDAMMHNMJI;

		private Button OJAAPIFPFOH;

		private Button BMJIEFINFDM;

		private RectTransform IIFDFADJCEF;

		private Button MBGMHOLKPKH;

		private ScrollListChild NCKNDCEIFHN;

		private UIBlockHepler AFIFKHLFEDM;

		private RectTransform JKOHDPMFACP;

		private ContentSizeFitter CAPECHKNGAL;

		private RectTransform KAOAOPJFJPK;

		private EJLEAEDAMNJ NJCPAAGCFIA;

		private EJLEAEDAMNJ.COMLNNHHBFH[] JGAIJEIFEPJ;

		private Action<int> LCFOKDFLPPJ;

		private int GBFDGLCHEBG;

		public void MLOGMAKDOEA(int JFDBEBMJNEE)
		{
			GBFDGLCHEBG = JFDBEBMJNEE;
			NJCPAAGCFIA.MLOGMAKDOEA(GBFDGLCHEBG);
			OOBMAFNFHCM();
		}

		private void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
		{
			NCKNDCEIFHN.gameObject.SetActive(value: true);
			NJCPAAGCFIA.DLJBHKHHFLG(IDJOLHPECMD: true);
			GameRoot.Instance.StartCoroutine(KFDFEMMBNAO());
		}

		public int CECDBGDAFON()
		{
			if (JGAIJEIFEPJ == null)
			{
				return 0;
			}
			if (GBFDGLCHEBG < 0 || GBFDGLCHEBG >= JGAIJEIFEPJ.Length)
			{
				return 0;
			}
			return JGAIJEIFEPJ[GBFDGLCHEBG].DNKINNAGKKE;
		}

		public void GHFBIPNAGJM(bool NGADOECMJMP)
		{
			BMJIEFINFDM.interactable = NGADOECMJMP;
			if (JKOHDPMFACP != null)
			{
				JKOHDPMFACP.gameObject.SetActive(NGADOECMJMP);
			}
		}

		public IFBBPJCGOAH(Transform IIHMKDNGOAA, Action<int> JJKNCOLEFOO = null, bool GMLPHOLCFJN = false)
		{
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			component.DEEGNNPPAOH<Text>("mText_SuitName", out GKDAMMHNMJI);
			component.DEEGNNPPAOH<Button>("mBtn_TypeScreen", out OJAAPIFPFOH);
			component.DEEGNNPPAOH<Button>("mBtn_Dropdown", out BMJIEFINFDM);
			component.DEEGNNPPAOH<Button>("mBtn_Screen", out MBGMHOLKPKH);
			component.DEEGNNPPAOH<ScrollListChild>("mScrollChildList_Screen", out NCKNDCEIFHN);
			component.DEEGNNPPAOH<UIBlockHepler>("mBlockHelper_Screen", out AFIFKHLFEDM);
			component.DEEGNNPPAOH<RectTransform>("mTrans_Arrow", out JKOHDPMFACP, GFNKLLBLKLK: false);
			IIFDFADJCEF = BMJIEFINFDM.GetComponent<RectTransform>();
			KAOAOPJFJPK = NCKNDCEIFHN.GetComponent<RectTransform>();
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			CAPECHKNGAL = NCKNDCEIFHN.GetComponent<ContentSizeFitter>();
			AFIFKHLFEDM.MGPCJJANMAI(NCKNDCEIFHN.GetComponent<RectTransform>(), mCCHHLJGDBF.MJNHLHOIFMD);
			OJAAPIFPFOH?.gameObject.SetActive(value: false);
			MBGMHOLKPKH?.gameObject.SetActive(value: false);
			MHCKECCEIAH.DCCGIKDBLPO(BMJIEFINFDM).onClick = LFOBCGNGCPB;
			NJCPAAGCFIA = new EJLEAEDAMNJ(NCKNDCEIFHN.JBJILGPFMHJ());
			NJCPAAGCFIA.MFJCKELOPNA = GMLPHOLCFJN;
			NJCPAAGCFIA.BDKNOKGCHKB = OnSelect;
			LCFOKDFLPPJ = JJKNCOLEFOO;
		}

		public void HJNBDDDKODI()
		{
			Vector2 anchoredPosition = BMJIEFINFDM.transform.localPosition;
			anchoredPosition += Vector2.down * (IIFDFADJCEF.rect.height / 2f + KAOAOPJFJPK.rect.height / 2f);
			KAOAOPJFJPK.anchoredPosition = anchoredPosition;
		}

		[IteratorStateMachine(typeof(KPJHPJOKMAA))]
		private IEnumerator KFDFEMMBNAO()
		{
			//yield-return decompiler failed: Could not find currentField
			return new KPJHPJOKMAA(0)
			{
				_003C_003E4__this = this
			};
		}

		private void OnSelect(int JFDBEBMJNEE, EJLEAEDAMNJ.COMLNNHHBFH DMLAAAJAFLL)
		{
			GBFDGLCHEBG = JFDBEBMJNEE;
			OOBMAFNFHCM();
			NCKNDCEIFHN.gameObject.SetActive(value: false);
			NJCPAAGCFIA.DLJBHKHHFLG(IDJOLHPECMD: false);
			LCFOKDFLPPJ?.Invoke(DMLAAAJAFLL.DNKINNAGKKE);
		}

		public void NLIODEOLIOF(EJLEAEDAMNJ.COMLNNHHBFH[] DMLAAAJAFLL)
		{
			JGAIJEIFEPJ = DMLAAAJAFLL;
			NJCPAAGCFIA.NLIODEOLIOF(DMLAAAJAFLL);
		}

		public bool CDFMHJFPICE(int IMBDBDFDNLH)
		{
			if (JGAIJEIFEPJ == null)
			{
				return false;
			}
			for (int i = 0; i < JGAIJEIFEPJ.Length; i++)
			{
				if (JGAIJEIFEPJ[i].DNKINNAGKKE == IMBDBDFDNLH)
				{
					return true;
				}
			}
			return false;
		}

		public void NLIODEOLIOF(List<EJLEAEDAMNJ.COMLNNHHBFH> DMLAAAJAFLL)
		{
			JGAIJEIFEPJ = DMLAAAJAFLL.ToArray();
			NJCPAAGCFIA.NLIODEOLIOF(DMLAAAJAFLL);
		}

		public void OOBMAFNFHCM()
		{
			GKDAMMHNMJI.text = NJCPAAGCFIA.PLAJKKHEAJN()?.MOLMKCBPIAH;
		}

		public bool CHJPLAMJNLK(int IMBDBDFDNLH)
		{
			for (int i = 0; i < JGAIJEIFEPJ.Length; i++)
			{
				if (JGAIJEIFEPJ[i].DNKINNAGKKE == IMBDBDFDNLH)
				{
					MLOGMAKDOEA(i);
					return true;
				}
			}
			MLOGMAKDOEA(0);
			return false;
		}

		public int MINCOOPPMND()
		{
			return GBFDGLCHEBG;
		}

		public void NLIODEOLIOF(List<int> MHJJIJFELHB, List<string> KBDNCBAAOBL)
		{
			if (MHJJIJFELHB.Count != KBDNCBAAOBL.Count)
			{
				LoggerHelper.Error("values与names长度不对等！");
				return;
			}
			EJLEAEDAMNJ.COMLNNHHBFH[] array = new EJLEAEDAMNJ.COMLNNHHBFH[MHJJIJFELHB.Count];
			for (int i = 0; i < MHJJIJFELHB.Count; i++)
			{
				array[i] = new EJLEAEDAMNJ.COMLNNHHBFH();
				array[i].DNKINNAGKKE = MHJJIJFELHB.get_Item(i);
				array[i].MOLMKCBPIAH = KBDNCBAAOBL.get_Item(i);
			}
			NJCPAAGCFIA.NLIODEOLIOF(array);
		}

		public void GCOIBHGFMOC()
		{
			NJCPAAGCFIA?.GCOIBHGFMOC();
			NCKNDCEIFHN.GCOIBHGFMOC();
		}

		public void NACJGPJCCJF(Action<int> JJKNCOLEFOO)
		{
			LCFOKDFLPPJ = JJKNCOLEFOO;
		}

		public void CMDMJLALOIG(int IMBDBDFDNLH)
		{
			for (int i = 0; i < JGAIJEIFEPJ.Length; i++)
			{
				if (JGAIJEIFEPJ[i].DNKINNAGKKE == IMBDBDFDNLH)
				{
					MLOGMAKDOEA(i);
					break;
				}
			}
		}

		public int HBHEGLCLGOB(int IMBDBDFDNLH)
		{
			if (JGAIJEIFEPJ == null)
			{
				return -1;
			}
			for (int i = 0; i < JGAIJEIFEPJ.Length; i++)
			{
				if (JGAIJEIFEPJ[i].DNKINNAGKKE == IMBDBDFDNLH)
				{
					return i;
				}
			}
			return -1;
		}
	}

	private IFBBPJCGOAH OIPDCCINAEA;

	private LKIICGIDLKP AMHEPCNNHLG;

	private List<ENNEGJOLIAJ> ONBHNLNHFDG;

	private Dictionary<int, ENNEGJOLIAJ.ELFLPHJNFIM> FEFEMNHBGJP = new Dictionary<int, ENNEGJOLIAJ.ELFLPHJNFIM>
	{
		{
			0,
			new ENNEGJOLIAJ.ELFLPHJNFIM(MEFPBKDAJMD.NNELMJONOFM.VoiceType1, 800617, MEFPBKDAJMD.BEGKKMIBJGC.Voice)
		},
		{
			1,
			new ENNEGJOLIAJ.ELFLPHJNFIM(MEFPBKDAJMD.NNELMJONOFM.VoiceType2, 800618, MEFPBKDAJMD.BEGKKMIBJGC.Action)
		},
		{
			2,
			new ENNEGJOLIAJ.ELFLPHJNFIM(MEFPBKDAJMD.NNELMJONOFM.VoiceType3, 800619, MEFPBKDAJMD.BEGKKMIBJGC.WhiteNoise)
		},
		{
			3,
			new ENNEGJOLIAJ.ELFLPHJNFIM(MEFPBKDAJMD.NNELMJONOFM.VoiceType4, 800629, MEFPBKDAJMD.BEGKKMIBJGC.BGM)
		}
	};

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private ScrollListChild KMOHHLGAEMC;

	private ScrollListChild IEBNPNGNELK;

	private void MEECCCBBFLC(int IMBDBDFDNLH)
	{
		if (OIPDCCINAEA.CECDBGDAFON() == 0)
		{
			RepeatedField<double> repeatedField = LKPKEOCIFAI.IHMIGPPBMCB.OFJFKAOMMJJ;
			ONBHNLNHFDG.get_Item(0).ONCFGFPMJKM((float)repeatedField[0]);
			ONBHNLNHFDG.get_Item(1).ONCFGFPMJKM((float)repeatedField[1]);
			ONBHNLNHFDG.get_Item(2).ONCFGFPMJKM((float)repeatedField[2]);
			ONBHNLNHFDG.get_Item(3).ONCFGFPMJKM((float)repeatedField[3]);
			MEFPBKDAJMD.NPECHLPJMEN(MEFPBKDAJMD.MPOAMJCDAAC.Accompany);
			OIPDCCINAEA.CMDMJLALOIG(0);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.PKJIFPDPCCD(1, 1, (float)repeatedField[0], (float)repeatedField[1], (float)repeatedField[2], (float)repeatedField[3]);
		}
		else if (OIPDCCINAEA.CECDBGDAFON() == 1)
		{
			RepeatedField<double> repeatedField2 = LKPKEOCIFAI.IHMIGPPBMCB.HAPENKAPOKL;
			ONBHNLNHFDG.get_Item(0).ONCFGFPMJKM((float)repeatedField2[0]);
			ONBHNLNHFDG.get_Item(1).ONCFGFPMJKM((float)repeatedField2[1]);
			ONBHNLNHFDG.get_Item(2).ONCFGFPMJKM((float)repeatedField2[2]);
			ONBHNLNHFDG.get_Item(3).ONCFGFPMJKM((float)repeatedField2[3]);
			MEFPBKDAJMD.NPECHLPJMEN(MEFPBKDAJMD.MPOAMJCDAAC.Sleep);
			OIPDCCINAEA.CMDMJLALOIG(1);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.PKJIFPDPCCD(2, 1, (float)repeatedField2[0], (float)repeatedField2[1], (float)repeatedField2[2], (float)repeatedField2[3]);
		}
		else if (OIPDCCINAEA.CECDBGDAFON() == 2)
		{
			float num = MEFPBKDAJMD.PMDPFLCCLKF(MEFPBKDAJMD.BEGKKMIBJGC.Voice);
			float num2 = MEFPBKDAJMD.PMDPFLCCLKF(MEFPBKDAJMD.BEGKKMIBJGC.Action);
			float num3 = MEFPBKDAJMD.PMDPFLCCLKF(MEFPBKDAJMD.BEGKKMIBJGC.WhiteNoise);
			float num4 = MEFPBKDAJMD.PMDPFLCCLKF(MEFPBKDAJMD.BEGKKMIBJGC.BGM);
			ONBHNLNHFDG.get_Item(0).ONCFGFPMJKM(num);
			ONBHNLNHFDG.get_Item(1).ONCFGFPMJKM(num2);
			ONBHNLNHFDG.get_Item(2).ONCFGFPMJKM(num3);
			ONBHNLNHFDG.get_Item(3).ONCFGFPMJKM(num4);
			MEFPBKDAJMD.NPECHLPJMEN(MEFPBKDAJMD.MPOAMJCDAAC.User);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.PKJIFPDPCCD(3, 1, num, num2, num3, num4);
			OIPDCCINAEA.CMDMJLALOIG(2);
		}
	}

	private void PAPIFGLHNBJ()
	{
		switch (MEFPBKDAJMD.KKOMPNAKGDB())
		{
		case MEFPBKDAJMD.MPOAMJCDAAC.Accompany:
			OIPDCCINAEA.CMDMJLALOIG(0);
			break;
		case MEFPBKDAJMD.MPOAMJCDAAC.Sleep:
			OIPDCCINAEA.CMDMJLALOIG(1);
			break;
		case MEFPBKDAJMD.MPOAMJCDAAC.User:
			OIPDCCINAEA.CMDMJLALOIG(2);
			break;
		}
	}

	public void MHEEICBDOEE()
	{
		OIPDCCINAEA.GCOIBHGFMOC();
	}

	public void FHCCHEGIDBC(MEFPBKDAJMD.MPOAMJCDAAC AJDOAFPENCO)
	{
		IEBNPNGNELK.KJKHOEOBEPE(JLDANEKNAAH: true);
		GLLNNHJBENF();
		KMOHHLGAEMC.PNIJEOPHBEE();
		DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(800628);
		OIPDCCINAEA = new IFBBPJCGOAH(KMOHHLGAEMC.JBJILGPFMHJ(), MEECCCBBFLC);
		OIPDCCINAEA.NLIODEOLIOF(KDHJDPHHFPE());
		PAPIFGLHNBJ();
	}

	private EJLEAEDAMNJ.COMLNNHHBFH[] BOPJMPDGOLN()
	{
		EJLEAEDAMNJ.COMLNNHHBFH[] array = new EJLEAEDAMNJ.COMLNNHHBFH[2]
		{
			new EJLEAEDAMNJ.COMLNNHHBFH(),
			null
		};
		array[0].DNKINNAGKKE = 0;
		array[0].MOLMKCBPIAH = AMHEPCNNHLG.DGBFHDJDNOG.EFBNCCHMFCE;
		array[1] = new EJLEAEDAMNJ.COMLNNHHBFH();
		array[1].DNKINNAGKKE = 1;
		array[1].MOLMKCBPIAH = AMHEPCNNHLG.ECOOGIAPKEP.EFBNCCHMFCE;
		return array;
	}

	private void NOAMGPHHLOI(int IMBDBDFDNLH)
	{
		if (OIPDCCINAEA.CECDBGDAFON() == 0)
		{
			MEFPBKDAJMD.BELCCNIGFLE(AMHEPCNNHLG.IHCHOJFOAAJ, AMHEPCNNHLG.DKDMGMGNEEB);
			MEFPBKDAJMD.MMHILNIKDAM(AMHEPCNNHLG.DKDMGMGNEEB);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.LBOMOAGMIFG++;
		}
		else if (OIPDCCINAEA.CECDBGDAFON() == 1)
		{
			MEFPBKDAJMD.BELCCNIGFLE(AMHEPCNNHLG.IHCHOJFOAAJ, AMHEPCNNHLG.GBONFMILDOA);
			MEFPBKDAJMD.MMHILNIKDAM(AMHEPCNNHLG.GBONFMILDOA);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.BJBKGDJFIDJ++;
		}
	}

	private void IOEOIMDEIAE(MEFPBKDAJMD.BEGKKMIBJGC PAPJDGEPNMB, float IMBDBDFDNLH)
	{
		OIPDCCINAEA.CMDMJLALOIG(2);
		MEFPBKDAJMD.KAALOGBKGHE(MEFPBKDAJMD.BEGKKMIBJGC.Voice, ONBHNLNHFDG.get_Item(0).BDCJABPHONE());
		MEFPBKDAJMD.KAALOGBKGHE(MEFPBKDAJMD.BEGKKMIBJGC.Action, ONBHNLNHFDG.get_Item(1).BDCJABPHONE());
		MEFPBKDAJMD.KAALOGBKGHE(MEFPBKDAJMD.BEGKKMIBJGC.WhiteNoise, ONBHNLNHFDG.get_Item(2).BDCJABPHONE());
		MEFPBKDAJMD.KAALOGBKGHE(MEFPBKDAJMD.BEGKKMIBJGC.BGM, ONBHNLNHFDG.get_Item(3).BDCJABPHONE());
		MEFPBKDAJMD.NPECHLPJMEN(MEFPBKDAJMD.MPOAMJCDAAC.User);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.PKJIFPDPCCD(ONBHNLNHFDG.get_Item(0).BDCJABPHONE(), ONBHNLNHFDG.get_Item(1).BDCJABPHONE(), ONBHNLNHFDG.get_Item(2).BDCJABPHONE(), ONBHNLNHFDG.get_Item(3).BDCJABPHONE());
	}

	private EJLEAEDAMNJ.COMLNNHHBFH[] KDHJDPHHFPE()
	{
		EJLEAEDAMNJ.COMLNNHHBFH[] array = new EJLEAEDAMNJ.COMLNNHHBFH[3]
		{
			new EJLEAEDAMNJ.COMLNNHHBFH(),
			null,
			null
		};
		array[0].DNKINNAGKKE = 0;
		array[0].MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(800625);
		array[1] = new EJLEAEDAMNJ.COMLNNHHBFH();
		array[1].DNKINNAGKKE = 1;
		array[1].MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(800626);
		array[2] = new EJLEAEDAMNJ.COMLNNHHBFH();
		array[2].DNKINNAGKKE = 2;
		array[2].MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(800627);
		return array;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void BKFGLFEKBCD(uint NDJODELPCEN)
	{
		IEBNPNGNELK.KJKHOEOBEPE(JLDANEKNAAH: false);
		KMOHHLGAEMC.PNIJEOPHBEE();
		AMHEPCNNHLG = LKPKEOCIFAI.CFADHGGIJPN.GetDataById(NDJODELPCEN);
		DCLHIBHKHKB.text = AMHEPCNNHLG.FMNLBFPHHOA.EFBNCCHMFCE;
		OIPDCCINAEA = new IFBBPJCGOAH(KMOHHLGAEMC.JBJILGPFMHJ(), NOAMGPHHLOI);
		OIPDCCINAEA.NLIODEOLIOF(BOPJMPDGOLN());
		EOACPMLFFDB();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		KMOHHLGAEMC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpBtnScreen");
		IEBNPNGNELK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Sound");
	}

	public HNMGILHDBMD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void GLLNNHJBENF()
	{
		IEBNPNGNELK.PNIJEOPHBEE();
		ONBHNLNHFDG = new List<ENNEGJOLIAJ>();
		for (int i = 0; i <= 3; i++)
		{
			ENNEGJOLIAJ eNNEGJOLIAJ = new ENNEGJOLIAJ(IEBNPNGNELK.JBJILGPFMHJ());
			eNNEGJOLIAJ.PKBKGFGNFBL(FEFEMNHBGJP.get_Item(i));
			eNNEGJOLIAJ.OGMABHKDMEC(IOEOIMDEIAE);
			ONBHNLNHFDG.Add(eNNEGJOLIAJ);
		}
	}

	private void EOACPMLFFDB()
	{
		uint num = MEFPBKDAJMD.MEEBMGBABJH(AMHEPCNNHLG.IHCHOJFOAAJ);
		if (num == 0)
		{
			OIPDCCINAEA.CMDMJLALOIG(0);
		}
		else if (num == AMHEPCNNHLG.DKDMGMGNEEB)
		{
			OIPDCCINAEA.CMDMJLALOIG(0);
		}
		else if (num == AMHEPCNNHLG.GBONFMILDOA)
		{
			OIPDCCINAEA.CMDMJLALOIG(1);
		}
		else
		{
			OIPDCCINAEA.CMDMJLALOIG(0);
		}
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Common.Debug;
using CommonFrameWork;
using GF2.Battle;
using GF2.BattleRecorder;
using GF2.Message;
using UnityEngine;

public class HPBJMNKEBKL : Singleton<HPBJMNKEBKL>, EDBPHBJNEAE, GBGKODMIKAO, KFINOEEEPJJ
{
	[DefaultMember("Item")]
	public class DJPMIONOAAL : MHNFOAMPANH
	{
		[CompilerGenerated]
		private sealed class KKHLCFKEGDH
		{
			public DJPMIONOAAL _003C_003E4__this;

			public Action callback;

			public LogLevel lastLevel;

			public Action OnRebuildDone;

			internal void FMBJCGGHMMD()
			{
				_003C_003E4__this.JENMMOPCOGP = false;
				callback?.Invoke();
				NKPCJIMOOLG.CKHGCCLDHFA("单次回退流程结束");
			}

			public KKHLCFKEGDH()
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

			internal void LLAEKDOBPAP(IABCJINPGJE s)
			{
				NKPCJIMOOLG.EGOFJPIGMAM = lastLevel;
				DateTime now = DateTime.Now;
				NKPCJIMOOLG.CKHGCCLDHFA($"DoPreview Done {(now - _003C_003E4__this.CIGKMOLNOGN).TotalMilliseconds}");
				NKPCJIMOOLG.CKHGCCLDHFA($"DoPreview Done real {(now - _003C_003E4__this.CDPJMMLGKMH).TotalMilliseconds}");
				_003C_003E4__this.BAEDLDDFDNE.JGAAPCKGMLF(-1L, OnRebuildDone);
				Singleton<MessageSystemEx>.Instance.SendMessage(699u, null);
			}
		}

		[CompilerGenerated]
		private int PILCJOGPMMD__BackingField = -1;

		private HPBJMNKEBKL BAEDLDDFDNE;

		private COFKOADEIAK IBPJOFEFHLC;

		private FPKJNKJODNN DAKKNFBELKJ;

		private Dictionary<long, int> CKAHNDPJLMD = new Dictionary<long, int>();

		private List<int> OBMCPIMOHID = new List<int>(0);

		private NBCRecorder DNCPMMKKCNL;

		private bool JENMMOPCOGP;

		private DateTime CIGKMOLNOGN;

		private DateTime CDPJMMLGKMH;

		public int MNCHPOIGCFG
		{
			get
			{
				/*Error: Stack underflow*/;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}
		}

		public int MINCOOPPMND
		{
			[CompilerGenerated]
			get
			{
				return PILCJOGPMMD__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				PILCJOGPMMD__BackingField = value;
			}
		}

		// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
		public CANIIGJHIBJ JOKJKBCBJAG(int JFDBEBMJNEE)
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		public void FLKHFKCODLD(Action JJKNCOLEFOO, bool HIDAPIPEACA = false)
		{
		}

		private void PNEBAINHIHO(NBCRecorder JEBLCNHOKLF)
		{
			CKAHNDPJLMD.Clear();
			OBMCPIMOHID.Clear();
			for (int i = 0; i < JEBLCNHOKLF.NBCOPs.Length; i++)
			{
				NBCOP nBCOP = JEBLCNHOKLF.NBCOPs[i];
				if (nBCOP.FieldCase == NBCOP.FieldOneofCase.AIRoleAction)
				{
					CKAHNDPJLMD.set_Item(nBCOP.AIRoleAction.PLICGIHDNMN.GGCNAAFDMME, i);
				}
			}
			OBMCPIMOHID.AddRange(CKAHNDPJLMD.Values);
		}

		public void PKNKELPGNKM(int JFDBEBMJNEE, Action JJKNCOLEFOO)
		{
			LJOCILKGBBO(JJKNCOLEFOO);
		}

		public DJPMIONOAAL(INNEPKDCCGK LBAGFFMFJLC, HPBJMNKEBKL AOOFHNOFACE, NBCRecorder JEBLCNHOKLF)
		{
		}

		public void GCOIBHGFMOC()
		{
			if (DAKKNFBELKJ != null)
			{
				DAKKNFBELKJ.GCOIBHGFMOC();
				DAKKNFBELKJ = null;
			}
		}

		private void LJOCILKGBBO(Action JJKNCOLEFOO)
		{
			KKHLCFKEGDH CS_0024_003C_003E8__locals11 = new KKHLCFKEGDH();
			CS_0024_003C_003E8__locals11._003C_003E4__this = this;
			CS_0024_003C_003E8__locals11.callback = JJKNCOLEFOO;
			if (JENMMOPCOGP)
			{
				throw new Exception("存在未完成的预览操作！！");
			}
			JENMMOPCOGP = true;
			CIGKMOLNOGN = DateTime.Now;
			CDPJMMLGKMH = DateTime.Now;
			CS_0024_003C_003E8__locals11.lastLevel = NKPCJIMOOLG.EGOFJPIGMAM;
			PNEBAINHIHO(DNCPMMKKCNL);
			CS_0024_003C_003E8__locals11.OnRebuildDone = () =>
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.JENMMOPCOGP = false;
				CS_0024_003C_003E8__locals11.callback?.Invoke();
				NKPCJIMOOLG.CKHGCCLDHFA("单次回退流程结束");
			};
			DAKKNFBELKJ.OIDGFPIENGH((IABCJINPGJE s) =>
			{
				NKPCJIMOOLG.EGOFJPIGMAM = CS_0024_003C_003E8__locals11.lastLevel;
				DateTime now = DateTime.Now;
				NKPCJIMOOLG.CKHGCCLDHFA($"DoPreview Done {(now - CS_0024_003C_003E8__locals11._003C_003E4__this.CIGKMOLNOGN).TotalMilliseconds}");
				NKPCJIMOOLG.CKHGCCLDHFA($"DoPreview Done real {(now - CS_0024_003C_003E8__locals11._003C_003E4__this.CDPJMMLGKMH).TotalMilliseconds}");
				CS_0024_003C_003E8__locals11._003C_003E4__this.BAEDLDDFDNE.JGAAPCKGMLF(-1L, CS_0024_003C_003E8__locals11.OnRebuildDone);
				Singleton<MessageSystemEx>.Instance.SendMessage(699u, null);
			});
		}

		public void KHHAIAPMDAF()
		{
		}
	}

	[DefaultMember("Item")]
	public class EJACIFEKJOP : MHNFOAMPANH
	{
		private struct KBPJAACJPKI : CANIIGJHIBJ
		{
			public int JFDBEBMJNEE;

			public long FDJILAAJAHE;

			public int HOLGLJJKALN;

			public long GGCNAAFDMME => FDJILAAJAHE;

			public int KKKCENBMFKI => HOLGLJJKALN;
		}

		[CompilerGenerated]
		private sealed class FIPEKHAEIJA
		{
			public EJACIFEKJOP _003C_003E4__this;

			public Action callback;

			public FIPEKHAEIJA()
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

			internal void LLAEKDOBPAP(IABCJINPGJE s)
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 13;
				_ = 2.2991344732136004E-158;
				/*Error: End of method reached without returning.*/;
			}

			internal void BCCDIIGOCBC()
			{
				_003C_003E4__this.JENMMOPCOGP = false;
				DateTime now = DateTime.Now;
				callback?.Invoke();
				NKPCJIMOOLG.CKHGCCLDHFA($"[Rewinder] 结束恢复存档点{_003C_003E4__this.MINCOOPPMND} 总耗时 {(now - _003C_003E4__this.CIGKMOLNOGN).TotalMilliseconds} ms");
			}

			internal void FMBJCGGHMMD(IABCJINPGJE s)
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 13;
				_ = 2.2991344732136004E-158;
				/*Error: End of method reached without returning.*/;
			}
		}

		[CompilerGenerated]
		private sealed class GMJBPHBFFOO
		{
			public long nextRoleId;

			public Action OnRebuildDone;

			public FIPEKHAEIJA CS_0024_003C_003E8__locals1;

			public GMJBPHBFFOO()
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

			internal void FIMNPICMJFP(IABCJINPGJE s)
			{
				NKPCJIMOOLG.EGOFJPIGMAM = LogLevel.Debug | LogLevel.Info | LogLevel.Warn | LogLevel.Error;
				DateTime now = DateTime.Now;
				NKPCJIMOOLG.CKHGCCLDHFA($"[Rewinder] 逻辑侧恢复 耗时 {(now - CS_0024_003C_003E8__locals1._003C_003E4__this.CIGKMOLNOGN).TotalMilliseconds} ms");
				CS_0024_003C_003E8__locals1._003C_003E4__this.BAEDLDDFDNE.JGAAPCKGMLF(nextRoleId, OnRebuildDone);
			}
		}

		[CompilerGenerated]
		private sealed class IEEGALMFING
		{
			public EJACIFEKJOP _003C_003E4__this;

			public bool isFinal;

			public Action callback;

			public IEEGALMFING()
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

			internal void IBEELGNOOGD()
			{
				_003C_003E4__this.LFEGBBFJDDB();
				StageSide stageSide = _003C_003E4__this.IBPJOFEFHLC.AKKOFPMMLNN.EDNEIHLCGEG().PFLIGICDMCP;
				KGKGCEPHPHG kGKGCEPHPHG = _003C_003E4__this.IBPJOFEFHLC.EMLACPILNKI().NKGFNBPBCGI<KGKGCEPHPHG>();
				if (!isFinal)
				{
					if (stageSide != Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB)
					{
						kGKGCEPHPHG.SendMessage(20u, stageSide, true);
					}
					else
					{
						kGKGCEPHPHG.SendMessage(54u, stageSide);
					}
				}
				callback?.Invoke();
			}
		}

		[CompilerGenerated]
		private int PILCJOGPMMD__BackingField = -1;

		[CompilerGenerated]
		private bool EBPFABHFKJC__BackingField;

		private HPBJMNKEBKL BAEDLDDFDNE;

		private COFKOADEIAK IBPJOFEFHLC;

		private FPKJNKJODNN DAKKNFBELKJ;

		private FPKJNKJODNN NJBNMJHOHLA;

		private List<KBPJAACJPKI> NEAMGJFOOKN;

		private FHEHGENJBOA IANNONBHGEA = new OMGPEICGDJG();

		private Dictionary<long, int> CKAHNDPJLMD = new Dictionary<long, int>();

		private List<int> OBMCPIMOHID = new List<int>(0);

		private int PHMKDFCENJK = -1;

		private bool HGGPOJACECC;

		private bool JENMMOPCOGP;

		private DateTime CIGKMOLNOGN;

		public int MNCHPOIGCFG => NEAMGJFOOKN.Count;

		public int MINCOOPPMND
		{
			[CompilerGenerated]
			get
			{
				return PILCJOGPMMD__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				PILCJOGPMMD__BackingField = value;
			}
		}

		// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
		public CANIIGJHIBJ JOKJKBCBJAG(int JFDBEBMJNEE)
		{
			if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < NEAMGJFOOKN.Count)
			{
				return NEAMGJFOOKN.get_Item(JFDBEBMJNEE);
			}
			throw new ArgumentOutOfRangeException();
		}

		public bool MBOFCGKCOBP
		{
			[CompilerGenerated]
			get
			{
				return EBPFABHFKJC__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				EBPFABHFKJC__BackingField = value;
			}
		}

		public bool PKDGPAJBEAC => JENMMOPCOGP;

		public int ECJEAINLEHO()
		{
			if (PHMKDFCENJK < 0)
			{
				return 0;
			}
			return PHMKDFCENJK;
		}

		private void LJOCILKGBBO(int JFDBEBMJNEE, Action JJKNCOLEFOO)
		{
			FIPEKHAEIJA fIPEKHAEIJA = new FIPEKHAEIJA();
			fIPEKHAEIJA._003C_003E4__this = this;
			fIPEKHAEIJA.callback = JJKNCOLEFOO;
			if (JENMMOPCOGP)
			{
				throw new Exception("[Rewinder] 存在未完成的预览操作！！");
			}
			if (JFDBEBMJNEE != MINCOOPPMND)
			{
				GMJBPHBFFOO CS_0024_003C_003E8__locals11 = new GMJBPHBFFOO();
				CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1 = fIPEKHAEIJA;
				JENMMOPCOGP = true;
				int jFDBEBMJNEE = NEAMGJFOOKN.get_Item(JFDBEBMJNEE).JFDBEBMJNEE;
				CS_0024_003C_003E8__locals11.nextRoleId = ((JFDBEBMJNEE == -1) ? (-1) : NEAMGJFOOKN.get_Item(JFDBEBMJNEE).FDJILAAJAHE);
				_ = NKPCJIMOOLG.EGOFJPIGMAM;
				NKPCJIMOOLG.CKHGCCLDHFA($"[Rewinder] 开始恢复存档点{JFDBEBMJNEE}");
				if (MINCOOPPMND < 0 || JFDBEBMJNEE < MINCOOPPMND)
				{
					OPNHLFGLMGO();
					NJBNMJHOHLA.OIDGFPIENGH((IABCJINPGJE s) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = 13;
						_ = 2.2991344732136004E-158;
						/*Error: End of method reached without returning.*/;
					});
					PNEBAINHIHO(0, jFDBEBMJNEE, DAKKNFBELKJ.HDLLEENHECA);
				}
				else
				{
					NJBNMJHOHLA.OIDGFPIENGH((IABCJINPGJE s) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = 13;
						_ = 2.2991344732136004E-158;
						/*Error: End of method reached without returning.*/;
					});
					PNEBAINHIHO(NEAMGJFOOKN.get_Item(MINCOOPPMND).JFDBEBMJNEE, jFDBEBMJNEE, DAKKNFBELKJ.HDLLEENHECA);
				}
				MINCOOPPMND = JFDBEBMJNEE;
				CS_0024_003C_003E8__locals11.OnRebuildDone = () =>
				{
					CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1._003C_003E4__this.JENMMOPCOGP = false;
					DateTime now = DateTime.Now;
					CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1.callback?.Invoke();
					NKPCJIMOOLG.CKHGCCLDHFA($"[Rewinder] 结束恢复存档点{CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1._003C_003E4__this.MINCOOPPMND} 总耗时 {(now - CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1._003C_003E4__this.CIGKMOLNOGN).TotalMilliseconds} ms");
				};
				NJBNMJHOHLA.OIDGFPIENGH((IABCJINPGJE s) =>
				{
					NKPCJIMOOLG.EGOFJPIGMAM = LogLevel.Debug | LogLevel.Info | LogLevel.Warn | LogLevel.Error;
					DateTime now = DateTime.Now;
					NKPCJIMOOLG.CKHGCCLDHFA($"[Rewinder] 逻辑侧恢复 耗时 {(now - CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1._003C_003E4__this.CIGKMOLNOGN).TotalMilliseconds} ms");
					CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1._003C_003E4__this.BAEDLDDFDNE.JGAAPCKGMLF(CS_0024_003C_003E8__locals11.nextRoleId, CS_0024_003C_003E8__locals11.OnRebuildDone);
				});
			}
			else
			{
				fIPEKHAEIJA.callback?.Invoke();
			}
		}

		public void FLKHFKCODLD(Action JJKNCOLEFOO, bool HIDAPIPEACA = false)
		{
			IEEGALMFING CS_0024_003C_003E8__locals8 = new IEEGALMFING();
			CS_0024_003C_003E8__locals8._003C_003E4__this = this;
			CS_0024_003C_003E8__locals8.isFinal = HIDAPIPEACA;
			CS_0024_003C_003E8__locals8.callback = JJKNCOLEFOO;
			LJOCILKGBBO(MNCHPOIGCFG - 1, () =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.LFEGBBFJDDB();
				StageSide stageSide = CS_0024_003C_003E8__locals8._003C_003E4__this.IBPJOFEFHLC.AKKOFPMMLNN.EDNEIHLCGEG().PFLIGICDMCP;
				KGKGCEPHPHG kGKGCEPHPHG = CS_0024_003C_003E8__locals8._003C_003E4__this.IBPJOFEFHLC.EMLACPILNKI().NKGFNBPBCGI<KGKGCEPHPHG>();
				if (!CS_0024_003C_003E8__locals8.isFinal)
				{
					if (stageSide != Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB)
					{
						kGKGCEPHPHG.SendMessage(20u, stageSide, true);
					}
					else
					{
						kGKGCEPHPHG.SendMessage(54u, stageSide);
					}
				}
				CS_0024_003C_003E8__locals8.callback?.Invoke();
			});
		}

		private void MEJDNAEMPHN(NBCRecorder JEBLCNHOKLF)
		{
		}

		public void KHHAIAPMDAF()
		{
		}

		public bool IEMBDDIGBEB()
		{
			return HGGPOJACECC;
		}

		public EJACIFEKJOP(HPBJMNKEBKL AOOFHNOFACE)
		{
		}

		private int COMPFGGMGEM(List<KBPJAACJPKI> MCPEMCJGNMN, bool DMCJLEGPCDH, int CBMGNBJGGFB)
		{
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		private void OPNHLFGLMGO()
		{
		}

		private KBPJAACJPKI PFLBLHPGKEC(NBCRecorder JEBLCNHOKLF, int EAACIELMJHF, int CBMGNBJGGFB)
		{
			int count = JEBLCNHOKLF.NBCOPs.Count;
			List<KBPJAACJPKI> list = new List<KBPJAACJPKI>();
			for (int i = EAACIELMJHF + 1; i < count; i++)
			{
				NBCOP nBCOP = JEBLCNHOKLF.NBCOPs[i];
				switch (nBCOP.FieldCase)
				{
				case NBCOP.FieldOneofCase.RoleAction:
					list.Add(new KBPJAACJPKI
					{
						JFDBEBMJNEE = i,
						FDJILAAJAHE = nBCOP.RoleAction.GGCNAAFDMME,
						HOLGLJJKALN = nBCOP.RoleAction.CNLDLBNDOJO
					});
					break;
				case NBCOP.FieldOneofCase.RoleAutoEndRound:
					list.Add(new KBPJAACJPKI
					{
						JFDBEBMJNEE = i,
						FDJILAAJAHE = nBCOP.RoleAutoEndRound.GGCNAAFDMME,
						HOLGLJJKALN = nBCOP.RoleAutoEndRound.CNLDLBNDOJO
					});
					break;
				case NBCOP.FieldOneofCase.AIRoleAction:
					list.Add(new KBPJAACJPKI
					{
						JFDBEBMJNEE = i,
						FDJILAAJAHE = nBCOP.AIRoleAction.PLICGIHDNMN.GGCNAAFDMME,
						HOLGLJJKALN = nBCOP.AIRoleAction.PLICGIHDNMN.CNLDLBNDOJO
					});
					break;
				}
			}
			if (list.Count > 0)
			{
				NKPCJIMOOLG.CKHGCCLDHFA($"[Rewinder] otherSideRoleAction.Count = {list.Count}");
				int num = COMPFGGMGEM(list, DMCJLEGPCDH: false, CBMGNBJGGFB);
				if (num > -1)
				{
					if (num <= 0)
					{
						return list.get_Item(num);
					}
					return list.get_Item(num - 1);
				}
				return new KBPJAACJPKI
				{
					JFDBEBMJNEE = JEBLCNHOKLF.NBCOPs.Count,
					FDJILAAJAHE = -1L,
					HOLGLJJKALN = CBMGNBJGGFB + 1
				};
			}
			return new KBPJAACJPKI
			{
				JFDBEBMJNEE = JEBLCNHOKLF.NBCOPs.Count,
				FDJILAAJAHE = -1L,
				HOLGLJJKALN = CBMGNBJGGFB
			};
		}

		public void GCOIBHGFMOC()
		{
			if (DAKKNFBELKJ != null)
			{
				DAKKNFBELKJ.GCOIBHGFMOC();
				DAKKNFBELKJ = null;
			}
		}

		private void PFPMPBNHCCI(int CCFNJIAIHMB, int CBMGNBJGGFB)
		{
			if (NEAMGJFOOKN.Count > 0)
			{
				int num = COMPFGGMGEM(NEAMGJFOOKN, DMCJLEGPCDH: true, CBMGNBJGGFB);
				if (num > -1 && num < NEAMGJFOOKN.Count)
				{
					NEAMGJFOOKN.RemoveRange(num, NEAMGJFOOKN.Count - num);
					if (NEAMGJFOOKN.Count > 0)
					{
						KBPJAACJPKI kBPJAACJPKI = NEAMGJFOOKN.get_Item(NEAMGJFOOKN.Count - 1);
						NEAMGJFOOKN.Add(new KBPJAACJPKI
						{
							JFDBEBMJNEE = kBPJAACJPKI.JFDBEBMJNEE + 1,
							FDJILAAJAHE = -1L,
							HOLGLJJKALN = kBPJAACJPKI.HOLGLJJKALN
						});
						return;
					}
				}
			}
			NEAMGJFOOKN.Add(new KBPJAACJPKI
			{
				JFDBEBMJNEE = CCFNJIAIHMB,
				FDJILAAJAHE = -1L,
				HOLGLJJKALN = CBMGNBJGGFB
			});
		}

		private void PNEBAINHIHO(int FEJNILNCPEL, int BHPNAHLMIHE, NBCRecorder JEBLCNHOKLF)
		{
		}

		public void PKNKELPGNKM(int JFDBEBMJNEE, Action JJKNCOLEFOO)
		{
			if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= MNCHPOIGCFG)
			{
				throw new IndexOutOfRangeException($"[Rewinder] 非法的存档点 {JFDBEBMJNEE}, 当前存档总数为 {MNCHPOIGCFG}");
			}
			LJOCILKGBBO(JFDBEBMJNEE, JJKNCOLEFOO);
		}

		private void LFEGBBFJDDB()
		{
		}
	}

	public static class DNKBFHFCBEJ
	{
		public static void AMKHGNBFLJD()
		{
			Singleton<HPBJMNKEBKL>.Instance.AMKHGNBFLJD();
		}

		public static void AJKGDOEHCON()
		{
			Singleton<HPBJMNKEBKL>.Instance.AJKGDOEHCON();
		}

		public static MHNFOAMPANH IEGKKLDIBID()
		{
			return Singleton<HPBJMNKEBKL>.Instance.AOPNDFIDGIO;
		}
	}

	[CompilerGenerated]
	private sealed class ICKBGIBONPM
	{
		public JMEHJHKKLHN callBack;

		public DJPMIONOAAL reconnect;

		internal void AGMOJBACLAG()
		{
			callBack?.Invoke(reconnect);
		}

		public ICKBGIBONPM()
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
	private sealed class FBEGNBABFDB
	{
		public JMEHJHKKLHN callBack;

		public EJACIFEKJOP rewinder;

		internal void NHBHBDBBMKO()
		{
			//IL_0008: Invalid comparison between Unknown and Obj
			//IL_000b: Invalid comparison between Unknown and I4
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((object)/*Error near IL_000a: Stack underflow*/ != null)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000d: Stack underflow*/ <= 2)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000f: Stack underflow*/ >= /*Error near IL_000f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ > /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0015: Stack underflow*/ <= (nint)(nuint)(/*Error near IL_0012: Stack underflow*/ - /*Error near IL_0012: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0017: Stack underflow*/ > /*Error near IL_0017: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		public FBEGNBABFDB()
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

		internal void GPOGHKPJMCJ()
		{
			//IL_0008: Invalid comparison between Unknown and Obj
			//IL_000b: Invalid comparison between Unknown and I4
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((object)/*Error near IL_000a: Stack underflow*/ != null)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000d: Stack underflow*/ <= 2)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000f: Stack underflow*/ >= /*Error near IL_000f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ > /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0015: Stack underflow*/ <= (nint)(nuint)(/*Error near IL_0012: Stack underflow*/ - /*Error near IL_0012: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0017: Stack underflow*/ > /*Error near IL_0017: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private LKKMKHGJNEO JKOFLILNEHF;

	private EJACIFEKJOP AOPNDFIDGIO;

	private DJPMIONOAAL LNCOCMEDOBC;

	private DDGJKDGNNNK NJONADEHMME;

	private MLGCBFDMNPA PEIMNEINELE;

	private DANHNIGMMNI DMHPIBNJJIL;

	private FHNJCOBOLJJ IOEHLIBOPNG;

	private Action GHNKPAGPLKE;

	private bool DFJDBIEAGND;

	public LKKMKHGJNEO HBEPIGPCJCJ => JKOFLILNEHF;

	public bool FLKEPOJDCPL(INNEPKDCCGK LBAGFFMFJLC, JMEHJHKKLHN LBMGENDDBAI, NBCRecorder JEBLCNHOKLF)
	{
		ICKBGIBONPM CS_0024_003C_003E8__locals6 = new ICKBGIBONPM();
		CS_0024_003C_003E8__locals6.callBack = LBMGENDDBAI;
		if (LNCOCMEDOBC != null)
		{
			throw new Exception("[Rewinder] 存在未完成的悔棋操作！！");
		}
		CS_0024_003C_003E8__locals6.reconnect = new DJPMIONOAAL(LBAGFFMFJLC, this, JEBLCNHOKLF);
		LBAGFFMFJLC.NKGFNBPBCGI<HGNAHHMJPDP>().GABIINNFGKN = true;
		CS_0024_003C_003E8__locals6.reconnect.PKNKELPGNKM(0, () =>
		{
			CS_0024_003C_003E8__locals6.callBack?.Invoke(CS_0024_003C_003E8__locals6.reconnect);
		});
		LNCOCMEDOBC = CS_0024_003C_003E8__locals6.reconnect;
		return true;
	}

	public bool CHOOOINEBMB()
	{
		if (AOPNDFIDGIO != null)
		{
			return false;
		}
		EJACIFEKJOP eJACIFEKJOP = new EJACIFEKJOP(this);
		if (eJACIFEKJOP.MNCHPOIGCFG > 0)
		{
			return eJACIFEKJOP.IEMBDDIGBEB();
		}
		NKPCJIMOOLG.GNFCOGGNDKE($"[Rewinder] 没有可以悔棋的存档点 {eJACIFEKJOP.MNCHPOIGCFG}");
		return false;
	}

	private void BHGPNFGLKCB()
	{
		LNCOCMEDOBC = null;
		AOPNDFIDGIO = null;
		PEIMNEINELE.NKGFNBPBCGI<HGNAHHMJPDP>().GABIINNFGKN = false;
		MLFAKFCMCMN();
		JKOFLILNEHF = LKKMKHGJNEO.ERewindFinish;
	}

	public void Release()
	{
		AOPNDFIDGIO?.GCOIBHGFMOC();
		AOPNDFIDGIO = null;
		LNCOCMEDOBC?.GCOIBHGFMOC();
		LNCOCMEDOBC = null;
		IOEHLIBOPNG?.GCOIBHGFMOC();
		IOEHLIBOPNG = null;
		DMHPIBNJJIL?.GCOIBHGFMOC();
	}

	private void AMKHGNBFLJD()
	{
	}

	public void Update()
	{
		if (DFJDBIEAGND)
		{
			lock (IOEHLIBOPNG)
			{
				DFJDBIEAGND = false;
				AMKHGNBFLJD();
				GHNKPAGPLKE?.Invoke();
				GHNKPAGPLKE = null;
			}
		}
	}

	[Conditional("DEBUG_MODEL")]
	[Conditional("UNITY_EDITOR")]
	public void GLOLKGBPDHL()
	{
		if (GameObject.Find("RewinderRoot") == null)
		{
			GameObject gameObject = new GameObject("RewinderRoot");
			gameObject.transform.MDCAEBBOIKK();
			gameObject.AddComponent<BattleRewinderTest>();
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}
	}

	public void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
		PEIMNEINELE = LBAGFFMFJLC as MLGCBFDMNPA;
		IOEHLIBOPNG = new FHNJCOBOLJJ(LBAGFFMFJLC);
		DMHPIBNJJIL = new DANHNIGMMNI(PEIMNEINELE);
		JKOFLILNEHF = LKKMKHGJNEO.ENone;
	}

	private void JGAAPCKGMLF(long CBJKCPCJILG, Action JJKNCOLEFOO)
	{
		lock (IOEHLIBOPNG)
		{
			AJKGDOEHCON();
			IOEHLIBOPNG.KNKCELILFHF = CBJKCPCJILG;
			GHNKPAGPLKE = JJKNCOLEFOO;
			DFJDBIEAGND = true;
		}
	}

	public bool CAHMCGHBHOM(JMEHJHKKLHN LBMGENDDBAI, bool PCEPFBJDADO = false)
	{
		FBEGNBABFDB CS_0024_003C_003E8__locals10 = new FBEGNBABFDB();
		CS_0024_003C_003E8__locals10.callBack = LBMGENDDBAI;
		if (AOPNDFIDGIO != null)
		{
			throw new Exception("[Rewinder] 存在未完成的悔棋操作！！");
		}
		CS_0024_003C_003E8__locals10.rewinder = new EJACIFEKJOP(this);
		PEIMNEINELE.NKGFNBPBCGI<HGNAHHMJPDP>().GABIINNFGKN = true;
		if (CS_0024_003C_003E8__locals10.rewinder.MNCHPOIGCFG > 0)
		{
			if (PCEPFBJDADO)
			{
				int jFDBEBMJNEE = CS_0024_003C_003E8__locals10.rewinder.ECJEAINLEHO();
				CS_0024_003C_003E8__locals10.rewinder.PKNKELPGNKM(jFDBEBMJNEE, () =>
				{
					//IL_0008: Invalid comparison between Unknown and Obj
					//IL_000b: Invalid comparison between Unknown and I4
					//IL_0011: Unknown result type (might be due to invalid IL or missing references)
					//IL_0013: Invalid comparison between Unknown and I
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0007: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					if ((object)/*Error near IL_000a: Stack underflow*/ != null)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_000d: Stack underflow*/ <= 2)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_000f: Stack underflow*/ >= /*Error near IL_000f: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0011: Stack underflow*/ > /*Error near IL_0011: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((nint)/*Error near IL_0015: Stack underflow*/ <= (nint)(nuint)(/*Error near IL_0012: Stack underflow*/ - /*Error near IL_0012: Stack underflow*/))
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0017: Stack underflow*/ > /*Error near IL_0017: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				});
				AOPNDFIDGIO = CS_0024_003C_003E8__locals10.rewinder;
				JKOFLILNEHF = LKKMKHGJNEO.ERewinding;
				return true;
			}
			CS_0024_003C_003E8__locals10.rewinder.PKNKELPGNKM(CS_0024_003C_003E8__locals10.rewinder.MNCHPOIGCFG - 1, () =>
			{
				//IL_0008: Invalid comparison between Unknown and Obj
				//IL_000b: Invalid comparison between Unknown and I4
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				//IL_0013: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0007: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((object)/*Error near IL_000a: Stack underflow*/ != null)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000d: Stack underflow*/ <= 2)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000f: Stack underflow*/ >= /*Error near IL_000f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0011: Stack underflow*/ > /*Error near IL_0011: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0015: Stack underflow*/ <= (nint)(nuint)(/*Error near IL_0012: Stack underflow*/ - /*Error near IL_0012: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0017: Stack underflow*/ > /*Error near IL_0017: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			});
			AOPNDFIDGIO = CS_0024_003C_003E8__locals10.rewinder;
			JKOFLILNEHF = LKKMKHGJNEO.ERewinding;
			return true;
		}
		NKPCJIMOOLG.GNFCOGGNDKE($"[Rewinder] 没有可以悔棋的存档点 {CS_0024_003C_003E8__locals10.rewinder.MNCHPOIGCFG}");
		return false;
	}

	public void MLFAKFCMCMN()
	{
		CNKOIKJPFCE iLAPCPLMOOD = PEIMNEINELE.NKGFNBPBCGI<FFLOGEICGNF>().JJJBJKFOBDH();
		if (iLAPCPLMOOD.ANCLLGMIGPE())
		{
			KIHBDALKFNK kIHBDALKFNK = Singleton<KIHBDALKFNK>.Instance;
			kIHBDALKFNK.GAHHGNJJIBJ(iLAPCPLMOOD);
			kIHBDALKFNK.BCAPDAOGDPO();
		}
	}

	public void CIHNNFLNKFJ(DDGJKDGNNNK FGFDEEDIBAO)
	{
		NJONADEHMME = FGFDEEDIBAO;
	}

	private void AJKGDOEHCON()
	{
		IOEHLIBOPNG.MOOFHFEBEMI();
	}
}

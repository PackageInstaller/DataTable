using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;

public static class CBLHNAADKHA
{
	[CompilerGenerated]
	private sealed class IMIIILAJJPG
	{
		public GGCJNLGIJMO phase;

		internal void BCDNMKCIEFK()
		{
			switch ((AFOCEKCODKG)phase.BJIPADJCAAE)
			{
			case AFOCEKCODKG.Preheating:
			case AFOCEKCODKG.Transfer:
				GIPBEBMHBOB();
				break;
			case AFOCEKCODKG.Exploration:
				if (!BAFLHAJAKEH())
				{
					MKJLPFNPLLF();
				}
				break;
			case AFOCEKCODKG.BossRush:
				if (!BAFLHAJAKEH())
				{
					MKJLPFNPLLF();
				}
				break;
			case AFOCEKCODKG.Settlement:
				if (!BAFLHAJAKEH())
				{
					MKJLPFNPLLF();
				}
				break;
			default:
				LoggerHelper.Info("未处理的枚举类型");
				break;
			}
		}

		public IMIIILAJJPG()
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
	private sealed class NGNDBCLCBEM
	{
		public List<uint> avgList;

		public bool hasFinaleType;

		public List<uint> avgStoryIdList;

		internal void IDABFMJGBHG()
		{
			if (avgList.Count <= 0)
			{
				return;
			}
			if (hasFinaleType)
			{
				EEEAPFJAEFL();
			}
			MJMJFMMCAGC(avgList, avgStoryIdList, () =>
			{
				//IL_0002: Invalid comparison between Unknown and I
				//IL_000a: Invalid comparison between Unknown and F4
				if ((nint)/*Error near IL_0004: Stack underflow*/ > (nint)4)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((float)/*Error near IL_000c: Stack underflow*/ <= ((float[])/*Error near IL_000a: Stack underflow*/)[/*Error near IL_000a: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = null;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			});
		}

		public NGNDBCLCBEM()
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
	private sealed class IJBBFABLAIF
	{
		public uint planId;

		public bool isPast;

		public Func<bool> onBeforeOpen;

		public FPMEMJGMAJF _003C_003E9__1;

		internal void KHPMAGBOIFB(int rtCode1)
		{
			LLKPJPLPPOM CS_0024_003C_003E8__locals5 = new LLKPJPLPPOM();
			CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1 = this;
			if (!rtCode1.PDGJBGCPCDD())
			{
				return;
			}
			CS_0024_003C_003E8__locals5.param = new ECAJEDEBNIP.EIIHCCHFAEC
			{
				PFINJNBFBFG = planId,
				HHDHJNNDNHM = isPast
			};
			if (Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH())
			{
				Singleton<DJPFBGFCPHG>.Instance.HHEDAPAEJHP(planId, (int cLPIBAHMDDP) =>
				{
					if (cLPIBAHMDDP.PDGJBGCPCDD())
					{
						Func<bool> func2 = CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1.onBeforeOpen;
						if (func2 == null || func2())
						{
							Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarChapterPanelV2, CS_0024_003C_003E8__locals5.param);
						}
						else
						{
							LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
						}
					}
				});
			}
			else
			{
				Func<bool> func = onBeforeOpen;
				if (func == null || func())
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarChapterPanelV2, CS_0024_003C_003E8__locals5.param);
				}
				else
				{
					LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
				}
			}
		}

		public IJBBFABLAIF()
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

		internal void NDLICGBDCJN(int rtCode0)
		{
			if (!rtCode0.PDGJBGCPCDD())
			{
				return;
			}
			Singleton<DJPFBGFCPHG>.Instance.DOIGABFFGON(planId, (int cLPIBAHMDDP) =>
			{
				LLKPJPLPPOM CS_0024_003C_003E8__locals5 = new LLKPJPLPPOM();
				CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1 = this;
				if (cLPIBAHMDDP.PDGJBGCPCDD())
				{
					CS_0024_003C_003E8__locals5.param = new ECAJEDEBNIP.EIIHCCHFAEC
					{
						PFINJNBFBFG = planId,
						HHDHJNNDNHM = isPast
					};
					if (Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH())
					{
						Singleton<DJPFBGFCPHG>.Instance.HHEDAPAEJHP(planId, (int cLPIBAHMDDP2) =>
						{
							if (cLPIBAHMDDP2.PDGJBGCPCDD())
							{
								Func<bool> func2 = CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1.onBeforeOpen;
								if (func2 == null || func2())
								{
									Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarChapterPanelV2, CS_0024_003C_003E8__locals5.param);
								}
								else
								{
									LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
								}
							}
						});
					}
					else
					{
						Func<bool> func = onBeforeOpen;
						if (func == null || func())
						{
							Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarChapterPanelV2, CS_0024_003C_003E8__locals5.param);
						}
						else
						{
							LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
						}
					}
				}
			});
		}
	}

	[CompilerGenerated]
	private sealed class LLKPJPLPPOM
	{
		public ECAJEDEBNIP.EIIHCCHFAEC param;

		public IJBBFABLAIF CS_0024_003C_003E8__locals1;

		internal void MMMHDNKMFIJ(int rtCode2)
		{
			if (rtCode2.PDGJBGCPCDD())
			{
				Func<bool> func = CS_0024_003C_003E8__locals1.onBeforeOpen;
				if (func == null || func())
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarChapterPanelV2, param);
				}
				else
				{
					LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
				}
			}
		}

		public LLKPJPLPPOM()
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
	private sealed class MHPDEFAJBIH
	{
		public int index;

		public List<uint> avgIdList;

		public Action onFinish;

		public List<uint> avgStoryIdList;

		internal void KLKBADIFGNJ()
		{
			if (index >= avgIdList.Count)
			{
				onFinish?.Invoke();
				return;
			}
			uint num = avgStoryIdList.get_Item(index);
			List<uint> list = new List<uint> { num };
			if (!Singleton<DJPFBGFCPHG>.Instance.BAKDPAAGHGI(num))
			{
				Singleton<DJPFBGFCPHG>.Instance.PMJLFALIJAJ(list);
			}
			Singleton<DJPFBGFCPHG>.Instance.GOCJPKHLCFO(list, PDAOGDGJANG: true);
			HIPILFOAMEH.ALCCDFFDAEF(Singleton<DJPFBGFCPHG>.Instance.NPNLLFBIADA(), Singleton<DJPFBGFCPHG>.Instance.EGEGKPAEANK()?.IHCHOJFOAAJ ?? 0, Singleton<DJPFBGFCPHG>.Instance.IOANCMCDCJG(), num);
			KECMOMBLHJL.CJCFMJDCPML(avgIdList.get_Item(index++), (Action _, bool isSkip) =>
			{
				KLKBADIFGNJ();
			});
		}

		public MHPDEFAJBIH()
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

		internal void PDKJFCHPFLD(Action _, bool isSkip)
		{
			KLKBADIFGNJ();
		}
	}

	[CompilerGenerated]
	private sealed class KFFAFFMEPFP
	{
		public Func<bool> onBeforeOpen;

		public FPMEMJGMAJF _003C_003E9__2;

		public FPMEMJGMAJF _003C_003E9__1;

		public KFFAFFMEPFP()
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

		internal void BGHPEPINJJG(int rtCode)
		{
			if (!rtCode.PDGJBGCPCDD())
			{
				return;
			}
			Singleton<DJPFBGFCPHG>.Instance.FECKGNGJMKA((int cLPIBAHMDDP) =>
			{
				if (cLPIBAHMDDP.PDGJBGCPCDD())
				{
					Singleton<DJPFBGFCPHG>.Instance.NFDKIPJMNHB((int cLPIBAHMDDP2) =>
					{
						if (cLPIBAHMDDP2.PDGJBGCPCDD())
						{
							Func<bool> func = onBeforeOpen;
							if (func == null || func())
							{
								Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarFactionEnterPanel);
							}
							else
							{
								LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
							}
						}
					});
				}
			});
		}

		internal void MEPKKEBDOAB(int rtCode2)
		{
			if (!rtCode2.PDGJBGCPCDD())
			{
				return;
			}
			Singleton<DJPFBGFCPHG>.Instance.NFDKIPJMNHB((int cLPIBAHMDDP) =>
			{
				if (cLPIBAHMDDP.PDGJBGCPCDD())
				{
					Func<bool> func = onBeforeOpen;
					if (func == null || func())
					{
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarFactionEnterPanel);
					}
					else
					{
						LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
					}
				}
			});
		}

		internal void HOKJFDBMILA(int rtCode3)
		{
			if (rtCode3.PDGJBGCPCDD())
			{
				Func<bool> func = onBeforeOpen;
				if (func == null || func())
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarFactionEnterPanel);
				}
				else
				{
					LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class PDDPJAJCOKA
	{
		public Func<bool> onBeforeOpen;

		public FPMEMJGMAJF _003C_003E9__6;

		public FPMEMJGMAJF _003C_003E9__5;

		public FPMEMJGMAJF _003C_003E9__4;

		public FPMEMJGMAJF _003C_003E9__3;

		public FPMEMJGMAJF _003C_003E9__2;

		public FPMEMJGMAJF _003C_003E9__1;

		internal void DFLACOHGBLF(int rtCode7)
		{
			if (rtCode7.PDGJBGCPCDD())
			{
				Func<bool> func = onBeforeOpen;
				if (func == null || func())
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarOutsideMainPanel);
				}
				else
				{
					LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
				}
			}
		}

		internal void NGAJJNEINLK(int rtCode2)
		{
			if (!rtCode2.PDGJBGCPCDD())
			{
				return;
			}
			Singleton<DJPFBGFCPHG>.Instance.HBEGHIGDLHN((int cLPIBAHMDDP) =>
			{
				if (cLPIBAHMDDP.PDGJBGCPCDD())
				{
					Singleton<DJPFBGFCPHG>.Instance.FECKGNGJMKA((int cLPIBAHMDDP2) =>
					{
						if (cLPIBAHMDDP2.PDGJBGCPCDD())
						{
							Singleton<DJPFBGFCPHG>.Instance.PKMHDPBJLPG((int cLPIBAHMDDP3) =>
							{
								if (cLPIBAHMDDP3.PDGJBGCPCDD())
								{
									if (Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH())
									{
										Singleton<DJPFBGFCPHG>.Instance.BPMNIONDNHL(GMDHDIBKINA.DFBAMJMDJBB, GMDHDIBKINA.GJDGDAFFBNL, (int cLPIBAHMDDP4) =>
										{
											if (cLPIBAHMDDP4.PDGJBGCPCDD())
											{
												Singleton<BGOLELMCJCK>.Instance.BJHBBDCNAGG((int cLPIBAHMDDP5) =>
												{
													if (cLPIBAHMDDP5.PDGJBGCPCDD())
													{
														Func<bool> func2 = onBeforeOpen;
														if (func2 == null || func2())
														{
															Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarOutsideMainPanel);
														}
														else
														{
															LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
														}
													}
												});
											}
										});
									}
									else
									{
										Func<bool> func = onBeforeOpen;
										if (func == null || func())
										{
											Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarOutsideMainPanel);
										}
										else
										{
											LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
										}
									}
								}
							});
						}
					});
				}
			});
		}

		internal void LOMJDFPPFAA(int rtCode4)
		{
			if (!rtCode4.PDGJBGCPCDD())
			{
				return;
			}
			Singleton<DJPFBGFCPHG>.Instance.PKMHDPBJLPG((int cLPIBAHMDDP) =>
			{
				if (cLPIBAHMDDP.PDGJBGCPCDD())
				{
					if (Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH())
					{
						Singleton<DJPFBGFCPHG>.Instance.BPMNIONDNHL(GMDHDIBKINA.DFBAMJMDJBB, GMDHDIBKINA.GJDGDAFFBNL, (int cLPIBAHMDDP2) =>
						{
							if (cLPIBAHMDDP2.PDGJBGCPCDD())
							{
								Singleton<BGOLELMCJCK>.Instance.BJHBBDCNAGG((int cLPIBAHMDDP3) =>
								{
									if (cLPIBAHMDDP3.PDGJBGCPCDD())
									{
										Func<bool> func2 = onBeforeOpen;
										if (func2 == null || func2())
										{
											Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarOutsideMainPanel);
										}
										else
										{
											LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
										}
									}
								});
							}
						});
					}
					else
					{
						Func<bool> func = onBeforeOpen;
						if (func == null || func())
						{
							Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarOutsideMainPanel);
						}
						else
						{
							LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
						}
					}
				}
			});
		}

		internal void DINOHHDDKJJ(int rtCode5)
		{
			if (!rtCode5.PDGJBGCPCDD())
			{
				return;
			}
			if (Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH())
			{
				Singleton<DJPFBGFCPHG>.Instance.BPMNIONDNHL(GMDHDIBKINA.DFBAMJMDJBB, GMDHDIBKINA.GJDGDAFFBNL, (int cLPIBAHMDDP) =>
				{
					if (cLPIBAHMDDP.PDGJBGCPCDD())
					{
						Singleton<BGOLELMCJCK>.Instance.BJHBBDCNAGG((int cLPIBAHMDDP2) =>
						{
							if (cLPIBAHMDDP2.PDGJBGCPCDD())
							{
								Func<bool> func2 = onBeforeOpen;
								if (func2 == null || func2())
								{
									Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarOutsideMainPanel);
								}
								else
								{
									LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
								}
							}
						});
					}
				});
			}
			else
			{
				Func<bool> func = onBeforeOpen;
				if (func == null || func())
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarOutsideMainPanel);
				}
				else
				{
					LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
				}
			}
		}

		internal void ILGIDJMNJMB(int rtCode3)
		{
			if (!rtCode3.PDGJBGCPCDD())
			{
				return;
			}
			Singleton<DJPFBGFCPHG>.Instance.FECKGNGJMKA((int cLPIBAHMDDP) =>
			{
				if (cLPIBAHMDDP.PDGJBGCPCDD())
				{
					Singleton<DJPFBGFCPHG>.Instance.PKMHDPBJLPG((int cLPIBAHMDDP2) =>
					{
						if (cLPIBAHMDDP2.PDGJBGCPCDD())
						{
							if (Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH())
							{
								Singleton<DJPFBGFCPHG>.Instance.BPMNIONDNHL(GMDHDIBKINA.DFBAMJMDJBB, GMDHDIBKINA.GJDGDAFFBNL, (int cLPIBAHMDDP3) =>
								{
									if (cLPIBAHMDDP3.PDGJBGCPCDD())
									{
										Singleton<BGOLELMCJCK>.Instance.BJHBBDCNAGG((int cLPIBAHMDDP4) =>
										{
											if (cLPIBAHMDDP4.PDGJBGCPCDD())
											{
												Func<bool> func2 = onBeforeOpen;
												if (func2 == null || func2())
												{
													Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarOutsideMainPanel);
												}
												else
												{
													LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
												}
											}
										});
									}
								});
							}
							else
							{
								Func<bool> func = onBeforeOpen;
								if (func == null || func())
								{
									Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarOutsideMainPanel);
								}
								else
								{
									LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
								}
							}
						}
					});
				}
			});
		}

		public PDDPJAJCOKA()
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

		internal void PEBOPIJLBGJ(int rtCode6)
		{
			if (!rtCode6.PDGJBGCPCDD())
			{
				return;
			}
			Singleton<BGOLELMCJCK>.Instance.BJHBBDCNAGG((int cLPIBAHMDDP) =>
			{
				if (cLPIBAHMDDP.PDGJBGCPCDD())
				{
					Func<bool> func = onBeforeOpen;
					if (func == null || func())
					{
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarOutsideMainPanel);
					}
					else
					{
						LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
					}
				}
			});
		}

		internal void FEECEBFHFNN(int rtCode)
		{
			if (!rtCode.PDGJBGCPCDD())
			{
				return;
			}
			Singleton<DJPFBGFCPHG>.Instance.NFDKIPJMNHB((int cLPIBAHMDDP) =>
			{
				if (cLPIBAHMDDP.PDGJBGCPCDD())
				{
					Singleton<DJPFBGFCPHG>.Instance.HBEGHIGDLHN((int cLPIBAHMDDP2) =>
					{
						if (cLPIBAHMDDP2.PDGJBGCPCDD())
						{
							Singleton<DJPFBGFCPHG>.Instance.FECKGNGJMKA((int cLPIBAHMDDP3) =>
							{
								if (cLPIBAHMDDP3.PDGJBGCPCDD())
								{
									Singleton<DJPFBGFCPHG>.Instance.PKMHDPBJLPG((int cLPIBAHMDDP4) =>
									{
										if (cLPIBAHMDDP4.PDGJBGCPCDD())
										{
											if (Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH())
											{
												Singleton<DJPFBGFCPHG>.Instance.BPMNIONDNHL(GMDHDIBKINA.DFBAMJMDJBB, GMDHDIBKINA.GJDGDAFFBNL, (int cLPIBAHMDDP5) =>
												{
													if (cLPIBAHMDDP5.PDGJBGCPCDD())
													{
														Singleton<BGOLELMCJCK>.Instance.BJHBBDCNAGG((int cLPIBAHMDDP6) =>
														{
															if (cLPIBAHMDDP6.PDGJBGCPCDD())
															{
																Func<bool> func2 = onBeforeOpen;
																if (func2 == null || func2())
																{
																	Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarOutsideMainPanel);
																}
																else
																{
																	LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
																}
															}
														});
													}
												});
											}
											else
											{
												Func<bool> func = onBeforeOpen;
												if (func == null || func())
												{
													Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarOutsideMainPanel);
												}
												else
												{
													LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
												}
											}
										}
									});
								}
							});
						}
					});
				}
			});
		}
	}

	[CompilerGenerated]
	private sealed class EFKENGKBGAA
	{
		public Action closePanelCallback;

		public Func<bool> onBeforeOpen;

		public EFKENGKBGAA()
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

		internal void FEILAHJHIBH(int rtCode)
		{
			if (rtCode.PDGJBGCPCDD())
			{
				closePanelCallback?.Invoke();
				Func<bool> func = onBeforeOpen;
				if (func == null || func())
				{
					LLLAEFENGBB.AFGMJNOPPJC lCHDHKPOFMB = new LLLAEFENGBB.AFGMJNOPPJC
					{
						LIDADPMIDBC = true,
						PDPEEFFBCGK = true
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarMainPanel, lCHDHKPOFMB);
				}
				else
				{
					LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class BNBLJMIPIAC
	{
		public Func<bool> onBeforeOpen;

		public bool showDailyQuest;

		internal void LHDCJFPKEHA(int rtCode)
		{
			if (rtCode.PDGJBGCPCDD())
			{
				Func<bool> func = onBeforeOpen;
				if (func == null || func())
				{
					IHNEHIMOPEC.CKPPMGAPAMG lCHDHKPOFMB = new IHNEHIMOPEC.CKPPMGAPAMG
					{
						JDHFDOCGBMJ = DJPFBGFCPHG.KGEOOMPPDFE.WorldQuest,
						LKOGFAPPGEP = showDailyQuest
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarWorldQuestPanelV2, lCHDHKPOFMB);
				}
				else
				{
					LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
				}
			}
		}

		public BNBLJMIPIAC()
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
	private sealed class BBLFEONLEKB
	{
		public Func<bool> onBeforeOpen;

		internal void IDLGOBBFBGD(int rtCode)
		{
			if (rtCode.PDGJBGCPCDD())
			{
				Func<bool> func = onBeforeOpen;
				if (func == null || func())
				{
					IHNEHIMOPEC.CKPPMGAPAMG lCHDHKPOFMB = new IHNEHIMOPEC.CKPPMGAPAMG
					{
						JDHFDOCGBMJ = DJPFBGFCPHG.KGEOOMPPDFE.DailyQuest,
						LKOGFAPPGEP = true
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarWorldQuestPanelV2, lCHDHKPOFMB);
				}
				else
				{
					LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
				}
			}
		}

		public BBLFEONLEKB()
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

	private static long FOHFPIOFOBB;

	private const long APLPDKBFEAI = 10L;

	public static void PDIDJLNPFBB(Func<bool> IOJCGOLHKMO = null)
	{
		BBLFEONLEKB CS_0024_003C_003E8__locals2 = new BBLFEONLEKB();
		CS_0024_003C_003E8__locals2.onBeforeOpen = IOJCGOLHKMO;
		Singleton<DJPFBGFCPHG>.Instance.NFDKIPJMNHB((int rtCode) =>
		{
			if (rtCode.PDGJBGCPCDD())
			{
				Func<bool> func = CS_0024_003C_003E8__locals2.onBeforeOpen;
				if (func == null || func())
				{
					IHNEHIMOPEC.CKPPMGAPAMG lCHDHKPOFMB = new IHNEHIMOPEC.CKPPMGAPAMG
					{
						JDHFDOCGBMJ = DJPFBGFCPHG.KGEOOMPPDFE.DailyQuest,
						LKOGFAPPGEP = true
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarWorldQuestPanelV2, lCHDHKPOFMB);
				}
				else
				{
					LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
				}
			}
		});
	}

	public static void ONABOELMJHO()
	{
		if (!Singleton<DJPFBGFCPHG>.Instance.IOLCMMJJNBC())
		{
			LoggerHelper.Error("[GuildWar] 非活动期间");
			return;
		}
		Singleton<DJPFBGFCPHG>.Instance.FEEOIALMCND((int rtCode) =>
		{
			IMIIILAJJPG CS_0024_003C_003E8__locals4 = new IMIIILAJJPG();
			if (rtCode.PDGJBGCPCDD())
			{
				CS_0024_003C_003E8__locals4.phase = Singleton<DJPFBGFCPHG>.Instance.EGEGKPAEANK();
				if (CS_0024_003C_003E8__locals4.phase == null)
				{
					LoggerHelper.Error("[GuildWar] 不存在活动数据");
				}
				else
				{
					EPBMPAMPOKD(CS_0024_003C_003E8__locals4.phase, () =>
					{
						switch ((AFOCEKCODKG)CS_0024_003C_003E8__locals4.phase.BJIPADJCAAE)
						{
						case AFOCEKCODKG.Preheating:
						case AFOCEKCODKG.Transfer:
							GIPBEBMHBOB();
							break;
						case AFOCEKCODKG.Exploration:
							if (!BAFLHAJAKEH())
							{
								MKJLPFNPLLF();
							}
							break;
						case AFOCEKCODKG.BossRush:
							if (!BAFLHAJAKEH())
							{
								MKJLPFNPLLF();
							}
							break;
						case AFOCEKCODKG.Settlement:
							if (!BAFLHAJAKEH())
							{
								MKJLPFNPLLF();
							}
							break;
						default:
							LoggerHelper.Info("未处理的枚举类型");
							break;
						}
					});
				}
			}
		});
	}

	public static void PMIEOFEPIJN(Action OEJGMACPIOE = null)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarComJoinConfirmDialog, new PGFPJEOAJCC.GPKKIAIGCFE
		{
			DNCCFPAPMGL = OEJGMACPIOE
		});
	}

	public static void DNJMOLHEMHG(Action ANHBDAFOFEP = null, Func<bool> IOJCGOLHKMO = null)
	{
		EFKENGKBGAA CS_0024_003C_003E8__locals4 = new EFKENGKBGAA();
		CS_0024_003C_003E8__locals4.closePanelCallback = ANHBDAFOFEP;
		CS_0024_003C_003E8__locals4.onBeforeOpen = IOJCGOLHKMO;
		GGCJNLGIJMO gGCJNLGIJMO = Singleton<DJPFBGFCPHG>.Instance.EGEGKPAEANK();
		if (gGCJNLGIJMO == null || gGCJNLGIJMO.BJIPADJCAAE != 2)
		{
			LoggerHelper.Error("非探索期间，无法打开探索面板");
			return;
		}
		if (!Singleton<DJPFBGFCPHG>.Instance.MOJAIEEDIFL())
		{
			LoggerHelper.Error("非探索中，请检查数据和调用逻辑");
			return;
		}
		uint pCBGAALPLEI = Singleton<DJPFBGFCPHG>.Instance.HFJPOOOHBLK();
		Singleton<EJNANJKMKOA>.Instance.BMJNFAIAJHK(pCBGAALPLEI, CNGDKBAHIJF: true, (int rtCode) =>
		{
			if (rtCode.PDGJBGCPCDD())
			{
				CS_0024_003C_003E8__locals4.closePanelCallback?.Invoke();
				Func<bool> func = CS_0024_003C_003E8__locals4.onBeforeOpen;
				if (func == null || func())
				{
					LLLAEFENGBB.AFGMJNOPPJC lCHDHKPOFMB = new LLLAEFENGBB.AFGMJNOPPJC
					{
						LIDADPMIDBC = true,
						PDPEEFFBCGK = true
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarMainPanel, lCHDHKPOFMB);
				}
				else
				{
					LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
				}
			}
		});
	}

	public static void NIJCKENBIHJ()
	{
		FOHFPIOFOBB = 0L;
	}

	public static void KCKLPBGIEBI(uint OAENJCJJELG, bool ECPOKAPOICN, Func<bool> IOJCGOLHKMO = null)
	{
		IJBBFABLAIF CS_0024_003C_003E8__locals12 = new IJBBFABLAIF();
		CS_0024_003C_003E8__locals12.planId = OAENJCJJELG;
		CS_0024_003C_003E8__locals12.isPast = ECPOKAPOICN;
		CS_0024_003C_003E8__locals12.onBeforeOpen = IOJCGOLHKMO;
		Singleton<DJPFBGFCPHG>.Instance.HBEGHIGDLHN((int rtCode0) =>
		{
			if (rtCode0.PDGJBGCPCDD())
			{
				Singleton<DJPFBGFCPHG>.Instance.DOIGABFFGON(CS_0024_003C_003E8__locals12.planId, (int cLPIBAHMDDP) =>
				{
					LLKPJPLPPOM CS_0024_003C_003E8__locals15 = new LLKPJPLPPOM();
					CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals12;
					if (cLPIBAHMDDP.PDGJBGCPCDD())
					{
						CS_0024_003C_003E8__locals15.param = new ECAJEDEBNIP.EIIHCCHFAEC
						{
							PFINJNBFBFG = CS_0024_003C_003E8__locals12.planId,
							HHDHJNNDNHM = CS_0024_003C_003E8__locals12.isPast
						};
						if (Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH())
						{
							Singleton<DJPFBGFCPHG>.Instance.HHEDAPAEJHP(CS_0024_003C_003E8__locals12.planId, (int cLPIBAHMDDP2) =>
							{
								if (cLPIBAHMDDP2.PDGJBGCPCDD())
								{
									Func<bool> func2 = CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.onBeforeOpen;
									if (func2 == null || func2())
									{
										Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarChapterPanelV2, CS_0024_003C_003E8__locals15.param);
									}
									else
									{
										LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
									}
								}
							});
						}
						else
						{
							Func<bool> func = CS_0024_003C_003E8__locals12.onBeforeOpen;
							if (func == null || func())
							{
								Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarChapterPanelV2, CS_0024_003C_003E8__locals15.param);
							}
							else
							{
								LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
							}
						}
					}
				});
			}
		});
	}

	public unsafe static void EPBMPAMPOKD(GGCJNLGIJMO GEGHENLENEF, Action LBAIOLLNDDK = null)
	{
		//IL_0006: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0005: Stack underflow*/ = /*Error near IL_0005: Stack underflow*/;
		if ((int)/*Error near IL_0008: Stack underflow*/ <= (int)checked((short)/*Error near IL_0006: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0009: Read out of bounds.*/;
	}

	private static string IKJLGIALEPA(uint AMBEGJFIDFJ)
	{
		return string.Format("{0}_{1}_{2}", "TestFlag_0_IsGuildWarAVGChecked", Singleton<DJPFBGFCPHG>.Instance.NPNLLFBIADA(), AMBEGJFIDFJ);
	}

	public static void PINLFGILIAN(uint AMBEGJFIDFJ)
	{
		PGCDLFJOLEL.JLMFMPLFJFL(IKJLGIALEPA(AMBEGJFIDFJ), 1);
	}

	public static void EJLEPFGKPCK(Action GABHIJJKEOE = null)
	{
		GGCJNLGIJMO gGCJNLGIJMO = Singleton<DJPFBGFCPHG>.Instance.EGEGKPAEANK();
		if (gGCJNLGIJMO == null)
		{
			LoggerHelper.Info("[GuildWar] 活动阶段提示弹出失败：阶段数据为空");
			GABHIJJKEOE?.Invoke();
			return;
		}
		if (Singleton<DJPFBGFCPHG>.Instance.JMMBGCMNGMC(gGCJNLGIJMO.IHCHOJFOAAJ))
		{
			LoggerHelper.Info($"[GuildWar] 活动阶段提示弹出失败：弹出过 phase id:{gGCJNLGIJMO.IHCHOJFOAAJ}");
			GABHIJJKEOE?.Invoke();
			return;
		}
		Singleton<DJPFBGFCPHG>.Instance.PPFJMCLKGNA(gGCJNLGIJMO.IHCHOJFOAAJ);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarStepDialog, new KDPEOCOMLKP.FGGFNPGJHFF
		{
			EGPCHEFIMAG = gGCJNLGIJMO,
			FLENMJFHPKK = GABHIJJKEOE
		});
	}

	public static void LIGDDAFGECH(bool NNDHACPDPBM = true, Func<bool> IOJCGOLHKMO = null)
	{
		BNBLJMIPIAC CS_0024_003C_003E8__locals4 = new BNBLJMIPIAC();
		CS_0024_003C_003E8__locals4.onBeforeOpen = IOJCGOLHKMO;
		CS_0024_003C_003E8__locals4.showDailyQuest = NNDHACPDPBM;
		if (Singleton<DJPFBGFCPHG>.Instance.EGEGKPAEANK() == null)
		{
			LoggerHelper.Info("[GuildWar] phase 活动阶段数据为空，活动已结束？");
			return;
		}
		Singleton<DJPFBGFCPHG>.Instance.NFDKIPJMNHB((int rtCode) =>
		{
			if (rtCode.PDGJBGCPCDD())
			{
				Func<bool> func = CS_0024_003C_003E8__locals4.onBeforeOpen;
				if (func == null || func())
				{
					IHNEHIMOPEC.CKPPMGAPAMG lCHDHKPOFMB = new IHNEHIMOPEC.CKPPMGAPAMG
					{
						JDHFDOCGBMJ = DJPFBGFCPHG.KGEOOMPPDFE.WorldQuest,
						LKOGFAPPGEP = CS_0024_003C_003E8__locals4.showDailyQuest
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarWorldQuestPanelV2, lCHDHKPOFMB);
				}
				else
				{
					LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
				}
			}
		});
	}

	public static void JPNOHNAHJDF(Func<bool> IOJCGOLHKMO = null)
	{
		KCKLPBGIEBI(Singleton<DJPFBGFCPHG>.Instance.NPNLLFBIADA(), ECPOKAPOICN: false, IOJCGOLHKMO);
	}

	public static bool BAFLHAJAKEH()
	{
		if (Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH())
		{
			return false;
		}
		if (Singleton<DJPFBGFCPHG>.Instance.IOANCMCDCJG() != 0)
		{
			return false;
		}
		if (Singleton<DJPFBGFCPHG>.Instance.EGEGKPAEANK() == null)
		{
			return false;
		}
		GIPBEBMHBOB();
		return true;
	}

	public static void CMOEFJILNKP()
	{
		NGNDBCLCBEM CS_0024_003C_003E8__locals11 = new NGNDBCLCBEM();
		Singleton<DJPFBGFCPHG>.Instance.OOAGMDKHAIN(out var PLDNADKNAIA);
		List<uint> list = new List<uint>();
		List<uint> list2 = new List<uint>();
		List<uint> list3 = new List<uint>();
		CS_0024_003C_003E8__locals11.avgList = new List<uint>();
		CS_0024_003C_003E8__locals11.avgStoryIdList = new List<uint>();
		CS_0024_003C_003E8__locals11.hasFinaleType = false;
		foreach (uint item in PLDNADKNAIA)
		{
			LJKBBEJFMPI dataById = LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(item);
			if (dataById == null)
			{
				continue;
			}
			if (dataById.PAPJDGEPNMB == 5 || dataById.PAPJDGEPNMB == 4)
			{
				LJKBBEJFMPI dataById2 = LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(item);
				if (dataById2 != null)
				{
					CS_0024_003C_003E8__locals11.avgList.Add(dataById2.NACIJHEKJAI);
					CS_0024_003C_003E8__locals11.avgStoryIdList.Add(item);
					CS_0024_003C_003E8__locals11.hasFinaleType |= dataById2.PAPJDGEPNMB == 4;
				}
			}
			else if (dataById.PAPJDGEPNMB == 6)
			{
				list2.Add(item);
			}
			else
			{
				list.Add(item);
			}
		}
		list3.AddRange(list2);
		list3.AddRange(list);
		StringBuilder stringBuilder = new StringBuilder();
		if (list3.Count > 0)
		{
			foreach (uint item2 in list3)
			{
				stringBuilder.Append($"{item2},");
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarEventDetailsDialog, new AFNHDHGBDFO.GEGHPENBINN
			{
				NLCEOGLCJCH = AFNHDHGBDFO.DJPFHICCKCH.NewTipWithStoryList,
				ADIKDFEAKNF = list3,
				FLENMJFHPKK = () =>
				{
					if (CS_0024_003C_003E8__locals11.avgList.Count > 0)
					{
						if (CS_0024_003C_003E8__locals11.hasFinaleType)
						{
							EEEAPFJAEFL();
						}
						MJMJFMMCAGC(CS_0024_003C_003E8__locals11.avgList, CS_0024_003C_003E8__locals11.avgStoryIdList, () =>
						{
							//IL_0002: Invalid comparison between Unknown and I
							//IL_000a: Invalid comparison between Unknown and F4
							if ((nint)/*Error near IL_0004: Stack underflow*/ > (nint)4)
							{
								/*Error: Invalid branch target*/;
							}
							if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							if ((float)/*Error near IL_000c: Stack underflow*/ <= ((float[])/*Error near IL_000a: Stack underflow*/)[/*Error near IL_000a: Stack underflow*/])
							{
								/*Error: Invalid branch target*/;
							}
							_ = null;
							_ = 8;
							/*Error: End of method reached without returning.*/;
						});
					}
				}
			});
			Singleton<DJPFBGFCPHG>.Instance.GOCJPKHLCFO(list3, PDAOGDGJANG: true);
		}
		else
		{
			CS_0024_003C_003E8__locals11.IDABFMJGBHG();
		}
		LoggerHelper.Info($"[GuildWar] show new stories: {stringBuilder}");
	}

	public static void JCDMFMODKOG(Action GABHIJJKEOE = null)
	{
		uint num = Singleton<DJPFBGFCPHG>.Instance.IOANCMCDCJG();
		if (num == 0)
		{
			LoggerHelper.Info("[GuildWar] 加入势力弹出失败：当前没有选择的势力");
			GABHIJJKEOE?.Invoke();
			return;
		}
		if (Singleton<DJPFBGFCPHG>.Instance.EBCAPKAFACO())
		{
			LoggerHelper.Info("[GuildWar] 加入势力弹出失败：弹出过");
			GABHIJJKEOE?.Invoke();
			return;
		}
		Singleton<DJPFBGFCPHG>.Instance.OCFOOFILLPJ();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarFactionJoinRemindDialog, new HBMLAOHOCFO.FIDKMHBJEGB
		{
			DHBPGBGMBFN = num,
			APOCDIBOIOH = GABHIJJKEOE
		});
	}

	public static void MKJLPFNPLLF(Func<bool> IOJCGOLHKMO = null)
	{
		PDDPJAJCOKA CS_0024_003C_003E8__locals3 = new PDDPJAJCOKA();
		CS_0024_003C_003E8__locals3.onBeforeOpen = IOJCGOLHKMO;
		Singleton<DJPFBGFCPHG>.Instance.GIGOEOHEBNK((int rtCode) =>
		{
			if (rtCode.PDGJBGCPCDD())
			{
				Singleton<DJPFBGFCPHG>.Instance.NFDKIPJMNHB((int cLPIBAHMDDP) =>
				{
					if (cLPIBAHMDDP.PDGJBGCPCDD())
					{
						Singleton<DJPFBGFCPHG>.Instance.HBEGHIGDLHN((int cLPIBAHMDDP2) =>
						{
							if (cLPIBAHMDDP2.PDGJBGCPCDD())
							{
								Singleton<DJPFBGFCPHG>.Instance.FECKGNGJMKA((int cLPIBAHMDDP3) =>
								{
									if (cLPIBAHMDDP3.PDGJBGCPCDD())
									{
										Singleton<DJPFBGFCPHG>.Instance.PKMHDPBJLPG((int cLPIBAHMDDP4) =>
										{
											if (cLPIBAHMDDP4.PDGJBGCPCDD())
											{
												if (Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH())
												{
													Singleton<DJPFBGFCPHG>.Instance.BPMNIONDNHL(GMDHDIBKINA.DFBAMJMDJBB, GMDHDIBKINA.GJDGDAFFBNL, (int cLPIBAHMDDP5) =>
													{
														if (cLPIBAHMDDP5.PDGJBGCPCDD())
														{
															Singleton<BGOLELMCJCK>.Instance.BJHBBDCNAGG((int cLPIBAHMDDP6) =>
															{
																if (cLPIBAHMDDP6.PDGJBGCPCDD())
																{
																	Func<bool> func2 = CS_0024_003C_003E8__locals3.onBeforeOpen;
																	if (func2 == null || func2())
																	{
																		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarOutsideMainPanel);
																	}
																	else
																	{
																		LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
																	}
																}
															});
														}
													});
												}
												else
												{
													Func<bool> func = CS_0024_003C_003E8__locals3.onBeforeOpen;
													if (func == null || func())
													{
														Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarOutsideMainPanel);
													}
													else
													{
														LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
													}
												}
											}
										});
									}
								});
							}
						});
					}
				});
			}
		});
	}

	public static void EEEAPFJAEFL()
	{
		if (Singleton<DJPFBGFCPHG>.Instance.IOLCMMJJNBC())
		{
			GGCJNLGIJMO gGCJNLGIJMO = Singleton<DJPFBGFCPHG>.Instance.EGEGKPAEANK();
			if (gGCJNLGIJMO != null && gGCJNLGIJMO.BJIPADJCAAE == 5 && !Singleton<DJPFBGFCPHG>.Instance.FNIEDNCOEKP())
			{
				Singleton<DJPFBGFCPHG>.Instance.LGDLOAJHIKB(4u, 0u, new RepeatedField<uint>());
			}
		}
	}

	public static void EFBHLHBPBPG(uint BBADBPKMNDA = 0u)
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < FOHFPIOFOBB + 10)
		{
			LoggerHelper.Info("[GuildWar] 请求频率过快");
			return;
		}
		FOHFPIOFOBB = num;
		LoggerHelper.Info("[GuildWar] >>>>>>> RequestEntryRedPointData");
		if (!Singleton<DJPFBGFCPHG>.Instance.IOLCMMJJNBC())
		{
			LoggerHelper.Info("[GuildWar] 非活动期间");
			return;
		}
		Singleton<DJPFBGFCPHG>.Instance.FEEOIALMCND((int rtCode) =>
		{
			if (rtCode.PDGJBGCPCDD())
			{
				if (Singleton<DJPFBGFCPHG>.Instance.EGEGKPAEANK() == null)
				{
					LoggerHelper.Info("[GuildWar] phase 活动阶段数据为空，活动已结束？");
				}
				else
				{
					Singleton<DJPFBGFCPHG>.Instance.NFDKIPJMNHB();
					Singleton<DJPFBGFCPHG>.Instance.CDBIDOCEJLI(NKGGHPAMPLD: true);
					Singleton<DJPFBGFCPHG>.Instance.HBEGHIGDLHN((int cLPIBAHMDDP) =>
					{
						if (cLPIBAHMDDP.PDGJBGCPCDD())
						{
							Singleton<DJPFBGFCPHG>.Instance.FECKGNGJMKA();
						}
					});
					if (Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH())
					{
						Singleton<DJPFBGFCPHG>.Instance.HNJNHIHNENH();
					}
					else
					{
						Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Activity_GuildWar_Information");
					}
					Singleton<DJPFBGFCPHG>.Instance.PKMHDPBJLPG();
					Singleton<DJPFBGFCPHG>.Instance.GIGOEOHEBNK();
				}
			}
		});
	}

	public static void GIPBEBMHBOB(Func<bool> IOJCGOLHKMO = null)
	{
		KFFAFFMEPFP CS_0024_003C_003E8__locals2 = new KFFAFFMEPFP();
		CS_0024_003C_003E8__locals2.onBeforeOpen = IOJCGOLHKMO;
		Singleton<DJPFBGFCPHG>.Instance.HBEGHIGDLHN((int rtCode) =>
		{
			if (rtCode.PDGJBGCPCDD())
			{
				Singleton<DJPFBGFCPHG>.Instance.FECKGNGJMKA((int cLPIBAHMDDP) =>
				{
					if (cLPIBAHMDDP.PDGJBGCPCDD())
					{
						Singleton<DJPFBGFCPHG>.Instance.NFDKIPJMNHB((int cLPIBAHMDDP2) =>
						{
							if (cLPIBAHMDDP2.PDGJBGCPCDD())
							{
								Func<bool> func = CS_0024_003C_003E8__locals2.onBeforeOpen;
								if (func == null || func())
								{
									Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarFactionEnterPanel);
								}
								else
								{
									LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
								}
							}
						});
					}
				});
			}
		});
	}

	public static void MJMJFMMCAGC(List<uint> FGFALMNHFDD, List<uint> KEFJADENEJF, Action LBAIOLLNDDK = null)
	{
		MHPDEFAJBIH mHPDEFAJBIH = new MHPDEFAJBIH();
		mHPDEFAJBIH.avgIdList = FGFALMNHFDD;
		mHPDEFAJBIH.onFinish = LBAIOLLNDDK;
		mHPDEFAJBIH.avgStoryIdList = KEFJADENEJF;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (uint item in mHPDEFAJBIH.avgIdList)
		{
			stringBuilder.Append(item);
			stringBuilder.Append(',');
		}
		LoggerHelper.Info($"[GuildWar] PlayAVGList: {stringBuilder}");
		mHPDEFAJBIH.index = 0;
		mHPDEFAJBIH.KLKBADIFGNJ();
	}

	public static bool CMAHHJABOGK(uint AMBEGJFIDFJ)
	{
		return PGCDLFJOLEL.OOCOIBFDPPE(IKJLGIALEPA(AMBEGJFIDFJ), 0) > 0;
	}
}

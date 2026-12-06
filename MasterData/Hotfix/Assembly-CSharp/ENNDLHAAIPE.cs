using System.Collections.Generic;
using System.Runtime.CompilerServices;

public static class ENNDLHAAIPE
{
	[CompilerGenerated]
	private sealed class JMMJDHGNDKO
	{
		public PHKAHFNPBKO captured;

		public JMMJDHGNDKO()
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

		internal void APHEIOGMAIP(bool v)
		{
			IAFIIOHONGP.FEFCMDCNIAL(captured, v);
		}

		internal bool ILFDDKLCJPI()
		{
			return IAFIIOHONGP.FMHDOCKNKHF(captured);
		}
	}

	private static List<PJDBODEGLEI> LNFMOBEALGD;

	public static IReadOnlyList<PJDBODEGLEI> KHHBDHEBPDJ
	{
		get
		{
			if (LNFMOBEALGD == null)
			{
				LNFMOBEALGD = LHOJFJGGHEH();
			}
			return LNFMOBEALGD;
		}
	}

	public static int EJNOIODOMGB()
	{
		int num = 0;
		foreach (PJDBODEGLEI item in KHHBDHEBPDJ)
		{
			if (item.DILFPGIMHLH.GMBACJEEACH())
			{
				num++;
			}
		}
		return num;
	}

	private static List<PJDBODEGLEI> LHOJFJGGHEH()
	{
		List<PJDBODEGLEI> list = new List<PJDBODEGLEI>();
		list.Add(new PJDBODEGLEI
		{
			MOLMKCBPIAH = "AI 行为树节点",
			CBKAMNBKFLA = "BT Action 节点运行日志,环形缓冲看「AI 节点日志」面板;开同步 Console 才进 Console([DarkovAiSys])",
			LMCHFDEGNJN = false,
			DILFPGIMHLH = new LJMDIDCKPMF("开启", () => HIIGJCANFIE.JEKKLONAJKK, (bool v) =>
			{
				HIIGJCANFIE.JEKKLONAJKK = v;
			}),
			ODFIHBGBHJP = 
			{
				new LJMDIDCKPMF("同步 Console", () => HIIGJCANFIE.FKJALPEMAHL, (bool v) =>
				{
					HIIGJCANFIE.FKJALPEMAHL = v;
				})
			}
		});
		list.Add(new PJDBODEGLEI
		{
			MOLMKCBPIAH = "AiSys 核心轨迹",
			CBKAMNBKFLA = "行为树/UtilitySelector 核心运行轨迹(节点/utility 切换),环形缓冲+Sink 外送",
			LMCHFDEGNJN = false,
			DILFPGIMHLH = new LJMDIDCKPMF("开启", () => PCLKIPPKHDH.JEKKLONAJKK, (bool v) =>
			{
				PCLKIPPKHDH.JEKKLONAJKK = v;
			}),
			ODFIHBGBHJP = 
			{
				new LJMDIDCKPMF("记录节点切换", () => PCLKIPPKHDH.LNMFCNBBOBK, (bool v) =>
				{
					PCLKIPPKHDH.LNMFCNBBOBK = v;
				})
			}
		});
		list.Add(new PJDBODEGLEI
		{
			MOLMKCBPIAH = "BT 调试接口采集",
			CBKAMNBKFLA = "行为树调试窗口的节点进出/Puppet 调用事件采集(无消费者时纯耗性能,勿常开)",
			LMCHFDEGNJN = false,
			DILFPGIMHLH = new LJMDIDCKPMF("开启", () => FPAHNOOMODG.JEKKLONAJKK, (bool v) =>
			{
				FPAHNOOMODG.JEKKLONAJKK = v;
			}),
			ACCEEHOHPCG = () => FPAHNOOMODG.HAMMDJFBIAC,
			HPBAHKMOOBJ = (uint v) =>
			{
				FPAHNOOMODG.HAMMDJFBIAC = v;
			}
		});
		list.Add(new PJDBODEGLEI
		{
			MOLMKCBPIAH = "Op 发送链路实时",
			CBKAMNBKFLA = "关键 Op 进/拒/发逐步 Console 输出([DarKovOp])",
			LMCHFDEGNJN = false,
			DILFPGIMHLH = new LJMDIDCKPMF("开启", () => LEPKEAGPBKO.JEKKLONAJKK, (bool v) =>
			{
				LEPKEAGPBKO.JEKKLONAJKK = v;
			})
		});
		list.Add(new PJDBODEGLEI
		{
			MOLMKCBPIAH = "对时 EMA/调拨",
			CBKAMNBKFLA = "对时的 EMA 更新与 offset 平滑调拨逐条记录([DarKovTimeSync]);缓冲看「时间同步状态」面板",
			LMCHFDEGNJN = false,
			DILFPGIMHLH = new LJMDIDCKPMF("开启", () => OPGEMJGJBOP.JEKKLONAJKK, (bool v) =>
			{
				OPGEMJGJBOP.JEKKLONAJKK = v;
			}),
			ODFIHBGBHJP = 
			{
				new LJMDIDCKPMF("记录平滑调拨", () => OPGEMJGJBOP.IBJCBIIMOOI, (bool v) =>
				{
					OPGEMJGJBOP.IBJCBIIMOOI = v;
				}),
				new LJMDIDCKPMF("同步 Console", () => OPGEMJGJBOP.FKJALPEMAHL, (bool v) =>
				{
					OPGEMJGJBOP.FKJALPEMAHL = v;
				})
			}
		});
		for (PHKAHFNPBKO pHKAHFNPBKO = PHKAHFNPBKO.TurnMoveProbe; pHKAHFNPBKO < PHKAHFNPBKO.Count; pHKAHFNPBKO++)
		{
			JMMJDHGNDKO CS_0024_003C_003E8__locals4 = new JMMJDHGNDKO();
			CS_0024_003C_003E8__locals4.captured = pHKAHFNPBKO;
			list.Add(new PJDBODEGLEI
			{
				MOLMKCBPIAH = IAFIIOHONGP.IKJMFLBIDPO(CS_0024_003C_003E8__locals4.captured),
				CBKAMNBKFLA = "取证/排查日志,量大,排查时再开",
				LMCHFDEGNJN = false,
				DILFPGIMHLH = new LJMDIDCKPMF("开启", () => IAFIIOHONGP.FMHDOCKNKHF(CS_0024_003C_003E8__locals4.captured), (bool v) =>
				{
					IAFIIOHONGP.FEFCMDCNIAL(CS_0024_003C_003E8__locals4.captured, v);
				}),
				PAFCKLDINFA = true
			});
		}
		return list;
	}

	public static void APIDCEICECN()
	{
		foreach (PJDBODEGLEI item in KHHBDHEBPDJ)
		{
			item.DILFPGIMHLH.FEFCMDCNIAL(obj: false);
		}
	}

	public static void JJCAICPEMFB()
	{
		foreach (PJDBODEGLEI item in KHHBDHEBPDJ)
		{
			item.DILFPGIMHLH.FEFCMDCNIAL(item.LMCHFDEGNJN);
		}
	}
}

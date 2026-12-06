using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BOKDKJNFIFL
{
	[DefaultMember("Item")]
	private class AILKIMFIPAK
	{
		[CompilerGenerated]
		private sealed class ALMNCKGHCFO
		{
			public GDFEHAAFFIP qusetData;

			internal bool CLIBGCDAKIA(GDFEHAAFFIP q)
			{
				return q.BJHIGAPDGBP == qusetData.BJHIGAPDGBP;
			}

			internal bool FILNCNGGJBF(GDFEHAAFFIP q)
			{
				return q.BJHIGAPDGBP == qusetData.BJHIGAPDGBP;
			}

			internal bool DPEMBACHHNN(GDFEHAAFFIP q)
			{
				return q.BJHIGAPDGBP == qusetData.BJHIGAPDGBP;
			}

			public ALMNCKGHCFO()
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
		private sealed class DCGINCCPINN
		{
			public GDFEHAAFFIP questData;

			public DCGINCCPINN()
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

			internal bool IFNFAKMAOLL(GDFEHAAFFIP q)
			{
				return q.BJHIGAPDGBP == questData.BJHIGAPDGBP;
			}
		}

		public List<GDFEHAAFFIP> KIDLFEFLOGC;

		public List<GDFEHAAFFIP> JNCKECLJBDA;

		public List<GDFEHAAFFIP> KKAOICFJOCA;

		public int PLOJGEPEHHL => KIDLFEFLOGC.Count + JNCKECLJBDA.Count + KKAOICFJOCA.Count;

		// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
		public GDFEHAAFFIP JOKJKBCBJAG(int JFDBEBMJNEE)
		{
			if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= PLOJGEPEHHL)
			{
				throw new ArgumentOutOfRangeException("index", $"索引越界：index = {JFDBEBMJNEE}");
			}
			if (JFDBEBMJNEE < KIDLFEFLOGC.Count)
			{
				return KIDLFEFLOGC.get_Item(JFDBEBMJNEE);
			}
			if (JFDBEBMJNEE < KIDLFEFLOGC.Count + JNCKECLJBDA.Count)
			{
				return JNCKECLJBDA.get_Item(JFDBEBMJNEE - KIDLFEFLOGC.Count);
			}
			return KKAOICFJOCA.get_Item(JFDBEBMJNEE - KIDLFEFLOGC.Count - JNCKECLJBDA.Count);
		}

		public void CMMKKAIBKBB(List<GDFEHAAFFIP> LAHPLLGHJJA)
		{
			using List<GDFEHAAFFIP>.Enumerator enumerator = LAHPLLGHJJA.GetEnumerator();
			while (enumerator.MoveNext())
			{
				DCGINCCPINN CS_0024_003C_003E8__locals4 = new DCGINCCPINN();
				CS_0024_003C_003E8__locals4.questData = enumerator.Current;
				List<GDFEHAAFFIP> list;
				switch (CS_0024_003C_003E8__locals4.questData.NLCEOGLCJCH)
				{
				case GDFEHAAFFIP.JLADLNFPNMA.MainQuest:
					list = KIDLFEFLOGC;
					break;
				case GDFEHAAFFIP.JLADLNFPNMA.SideQuest:
					list = JNCKECLJBDA;
					break;
				case GDFEHAAFFIP.JLADLNFPNMA.GunQuest:
					list = KKAOICFJOCA;
					break;
				default:
					continue;
				}
				int num = list.FindIndex((GDFEHAAFFIP q) => q.BJHIGAPDGBP == CS_0024_003C_003E8__locals4.questData.BJHIGAPDGBP);
				if (num >= 0)
				{
					list.set_Item(num, CS_0024_003C_003E8__locals4.questData);
				}
			}
		}

		public GDFEHAAFFIP.JLADLNFPNMA EIPEGPKBAAM(int JFDBEBMJNEE, out int BGFLOBCLIMP)
		{
			if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= PLOJGEPEHHL)
			{
				BGFLOBCLIMP = -1;
				return GDFEHAAFFIP.JLADLNFPNMA.Default;
			}
			if (JFDBEBMJNEE < KIDLFEFLOGC.Count)
			{
				BGFLOBCLIMP = JFDBEBMJNEE;
				return GDFEHAAFFIP.JLADLNFPNMA.MainQuest;
			}
			if (JFDBEBMJNEE < KIDLFEFLOGC.Count + JNCKECLJBDA.Count)
			{
				BGFLOBCLIMP = JFDBEBMJNEE - KIDLFEFLOGC.Count;
				return GDFEHAAFFIP.JLADLNFPNMA.SideQuest;
			}
			BGFLOBCLIMP = JFDBEBMJNEE - KIDLFEFLOGC.Count - JNCKECLJBDA.Count;
			return GDFEHAAFFIP.JLADLNFPNMA.GunQuest;
		}

		public unsafe AILKIMFIPAK(List<GDFEHAAFFIP> LAHPLLGHJJA)
		{
			KIDLFEFLOGC = (from q in LAHPLLGHJJA.Where((GDFEHAAFFIP q) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					Unsafe.Write((void*)(nint)/*Error near IL_0003: Stack underflow*/, /*Error near IL_0003: Stack underflow*/);
					if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				})
				orderby ANKLMOHAGBE(q.BFNMHCFDELN), q.BJHIGAPDGBP
				select q).ToList();
			JNCKECLJBDA = (from q in LAHPLLGHJJA.Where((GDFEHAAFFIP q) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					Unsafe.Write((void*)(nint)/*Error near IL_0003: Stack underflow*/, /*Error near IL_0003: Stack underflow*/);
					if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				})
				orderby ANKLMOHAGBE(q.BFNMHCFDELN), q.BJHIGAPDGBP
				select q).ToList();
			KKAOICFJOCA = (from q in LAHPLLGHJJA
				where q.NLCEOGLCJCH == GDFEHAAFFIP.JLADLNFPNMA.GunQuest
				orderby ANKLMOHAGBE(q.BFNMHCFDELN), q.BJHIGAPDGBP
				select q).ToList();
		}

		private static int ANKLMOHAGBE(GDFEHAAFFIP.OALJIMKFGNN DCNCKLOKFJM)
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (float)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Not a type handle*/;
		}

		public int DBDKBBEMDCH(GDFEHAAFFIP JKEBBKJMGHG)
		{
			ALMNCKGHCFO CS_0024_003C_003E8__locals7 = new ALMNCKGHCFO();
			CS_0024_003C_003E8__locals7.qusetData = JKEBBKJMGHG;
			int num = -1;
			if (CS_0024_003C_003E8__locals7.qusetData.NLCEOGLCJCH == GDFEHAAFFIP.JLADLNFPNMA.MainQuest)
			{
				num = KIDLFEFLOGC.FindIndex((GDFEHAAFFIP q) => q.BJHIGAPDGBP == CS_0024_003C_003E8__locals7.qusetData.BJHIGAPDGBP);
			}
			else if (CS_0024_003C_003E8__locals7.qusetData.NLCEOGLCJCH == GDFEHAAFFIP.JLADLNFPNMA.SideQuest)
			{
				num = JNCKECLJBDA.FindIndex((GDFEHAAFFIP q) => q.BJHIGAPDGBP == CS_0024_003C_003E8__locals7.qusetData.BJHIGAPDGBP);
				if (num >= 0)
				{
					num += KIDLFEFLOGC.Count;
				}
			}
			else if (CS_0024_003C_003E8__locals7.qusetData.NLCEOGLCJCH == GDFEHAAFFIP.JLADLNFPNMA.GunQuest)
			{
				num = KKAOICFJOCA.FindIndex((GDFEHAAFFIP q) => q.BJHIGAPDGBP == CS_0024_003C_003E8__locals7.qusetData.BJHIGAPDGBP);
				if (num >= 0)
				{
					num += KIDLFEFLOGC.Count + JNCKECLJBDA.Count;
				}
			}
			return num;
		}
	}

	[CompilerGenerated]
	private sealed class KPIBOAMBPKN
	{
		public GDFEHAAFFIP item;

		public BOKDKJNFIFL _003C_003E4__this;

		internal bool IBKLMLGLLMB(GDFEHAAFFIP q)
		{
			return q.BJHIGAPDGBP == item.BJHIGAPDGBP;
		}

		internal void LHFJPJDPKBP()
		{
			if (_003C_003E4__this.NFLFKMMHGFE)
			{
				return;
			}
			if (_003C_003E4__this.IJBNJHACFMO == null)
			{
				_003C_003E4__this.FFJKNEAKCEM.PNIJEOPHBEE();
				_003C_003E4__this.IJBNJHACFMO = new ODMHMOHOIGE(_003C_003E4__this.FFJKNEAKCEM.JBJILGPFMHJ());
				_003C_003E4__this.GOCCGKIDBLE.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			int num = (int)(Singleton<MHJIIPMGNOD>.Instance.MOMMBKHJCOP?.LDGIGHCJCIM ?? 0);
			uint num2 = Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP;
			uint num3 = LKPKEOCIFAI.MEFKEKFNBPH.GetDataById(num2, ignoreEmpty: true)?.GAAMDLMPNJA ?? 0;
			int num4 = 0;
			OMPPPPLGCLH dataById = LKPKEOCIFAI.HBDLHHPLNKP.GetDataById(num3, ignoreEmpty: true);
			if (dataById != null)
			{
				num4 = (int)dataById.GOLBJICPKEE;
			}
			if (num >= num4)
			{
				num = 0;
			}
			uint num5 = 0u;
			for (int i = 0; i < item.HNOBDDMAMNP.EBCBACLDIMF.OMLJOLDNBOE.Count; i++)
			{
				uint num6 = item.HNOBDDMAMNP.EBCBACLDIMF.OMLJOLDNBOE[i];
				uint num7 = item.HNOBDDMAMNP.EBCBACLDIMF.DNKINNAGKKE[i];
				if (num6 == 3141001)
				{
					num5 += num7;
				}
			}
			if (num > 0 && num5 != 0)
			{
				_003C_003E4__this.IJBNJHACFMO.PKBKGFGNFBL((uint)num, num5);
				_003C_003E4__this.GOCCGKIDBLE.KJKHOEOBEPE(JLDANEKNAAH: false);
				_003C_003E4__this.GOCCGKIDBLE.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}

		internal void GLKELHEFPJI()
		{
			PDOCNHDPILG.DDKFNNNCHPN(new MDLJFHGGMJE(JPKBLHJDOAI.MEKONCAOKFG(item.HNOBDDMAMNP.MOLMKCBPIAH), (KLHLNPFLBCH)item.HNOBDDMAMNP.NLCEOGLCJCH));
		}

		public KPIBOAMBPKN()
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
	private sealed class MLEPLGOMMPO
	{
		public GDFEHAAFFIP quest;

		public MLEPLGOMMPO()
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

		internal bool HHHLOBKOMBK(GDFEHAAFFIP q)
		{
			return q.BJHIGAPDGBP == quest.BJHIGAPDGBP;
		}
	}

	public List<GDFEHAAFFIP> HDJIJGPCHHM;

	private AILKIMFIPAK GHKNINJKIBC;

	private int CCELOIKFPBI;

	private MABFFMCBJKD MDFBEKLNHMG;

	private MABFFMCBJKD DMCAEFOIKNJ;

	private MABFFMCBJKD JHJANDEBEKE;

	private ABIDHCBEJGJ BCNPNOHMNID;

	private ODMHMOHOIGE IJBNJHACFMO;

	private bool NFLFKMMHGFE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text HCENMEJPKJA;

	private Button CKIIOHPFJBF;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild KPPMOEMFFAC;

	private ScrollListChild AABKHJJJHIK;

	private ScrollListChild FFJKNEAKCEM;

	private Text FJEAONFIMDO;

	private RectTransform GOCCGKIDBLE;

	private void JBDBPMBIBFC()
	{
		MDFBEKLNHMG?.MHEEICBDOEE();
		DMCAEFOIKNJ?.MHEEICBDOEE();
		JHJANDEBEKE?.MHEEICBDOEE();
		FAALMOIFKAC.PNIJEOPHBEE();
		MDFBEKLNHMG = null;
		DMCAEFOIKNJ = null;
		JHJANDEBEKE = null;
		if (GHKNINJKIBC.KIDLFEFLOGC.Count > 0)
		{
			MDFBEKLNHMG = new MABFFMCBJKD(FAALMOIFKAC.DADLGCOOECC());
			MDFBEKLNHMG.JBDBPMBIBFC(GDFEHAAFFIP.JLADLNFPNMA.MainQuest, GHKNINJKIBC.KIDLFEFLOGC, BBNFIADJJMN);
		}
		if (GHKNINJKIBC.JNCKECLJBDA.Count > 0)
		{
			DMCAEFOIKNJ = new MABFFMCBJKD(FAALMOIFKAC.DADLGCOOECC());
			DMCAEFOIKNJ.JBDBPMBIBFC(GDFEHAAFFIP.JLADLNFPNMA.SideQuest, GHKNINJKIBC.JNCKECLJBDA, BBNFIADJJMN);
		}
		if (GHKNINJKIBC.KKAOICFJOCA.Count > 0)
		{
			JHJANDEBEKE = new MABFFMCBJKD(FAALMOIFKAC.DADLGCOOECC());
			JHJANDEBEKE.JBDBPMBIBFC(GDFEHAAFFIP.JLADLNFPNMA.GunQuest, GHKNINJKIBC.KKAOICFJOCA, BBNFIADJJMN);
		}
	}

	private void BBNFIADJJMN(LFPPNEDHHMI OIAPNLFMIFI)
	{
		MDFBEKLNHMG?.IFDOLALENLD();
		DMCAEFOIKNJ?.IFDOLALENLD();
		JHJANDEBEKE?.IFDOLALENLD();
		CCELOIKFPBI = GHKNINJKIBC.DBDKBBEMDCH(OIAPNLFMIFI.HHJBEPNMICG);
		BCNPNOHMNID.IOAHPGBIFOF();
		BCNPNOHMNID.BIKFKNAMNIA(OIAPNLFMIFI.HHJBEPNMICG);
	}

	private void CDDDGILDONE(GameObject PJIBLJBPEAO)
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void NECEJMGNJNL()
	{
		CCELOIKFPBI = 0;
	}

	private void HIJJIMEACLD()
	{
		if (CCELOIKFPBI >= 0 && GHKNINJKIBC != null && GHKNINJKIBC.PLOJGEPEHHL > 0)
		{
			int BGFLOBCLIMP;
			switch (GHKNINJKIBC.EIPEGPKBAAM(CCELOIKFPBI, out BGFLOBCLIMP))
			{
			case GDFEHAAFFIP.JLADLNFPNMA.MainQuest:
				MDFBEKLNHMG.LHGFPOCOEIL(BGFLOBCLIMP);
				FFLLEMEBFNJ(MDFBEKLNHMG, BGFLOBCLIMP);
				break;
			case GDFEHAAFFIP.JLADLNFPNMA.SideQuest:
				DMCAEFOIKNJ.LHGFPOCOEIL(BGFLOBCLIMP);
				FFLLEMEBFNJ(DMCAEFOIKNJ, BGFLOBCLIMP);
				break;
			case GDFEHAAFFIP.JLADLNFPNMA.GunQuest:
				JHJANDEBEKE.LHGFPOCOEIL(BGFLOBCLIMP);
				FFLLEMEBFNJ(JHJANDEBEKE, BGFLOBCLIMP);
				break;
			}
		}
	}

	private void EOKDPGHAONG(GDFEHAAFFIP OIAPNLFMIFI)
	{
		KPIBOAMBPKN CS_0024_003C_003E8__locals21 = new KPIBOAMBPKN();
		CS_0024_003C_003E8__locals21.item = OIAPNLFMIFI;
		CS_0024_003C_003E8__locals21._003C_003E4__this = this;
		GDFEHAAFFIP gDFEHAAFFIP = Singleton<FOPPEEBGHKL>.Instance.DNEILMGMDOH.Find((GDFEHAAFFIP q) => q.BJHIGAPDGBP == CS_0024_003C_003E8__locals21.item.BJHIGAPDGBP);
		FOPPEEBGHKL.FJEBPJMGMCK($"界面刷新RightPanelUpdate回调，id = {CS_0024_003C_003E8__locals21.item.BJHIGAPDGBP},显示任务id = {gDFEHAAFFIP.BJHIGAPDGBP}，State = {gDFEHAAFFIP.BFNMHCFDELN}");
		if (gDFEHAAFFIP.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.Completed)
		{
			MJIBFOINDBM();
			PFGCJHNDBEJ();
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
			{
				if (!CS_0024_003C_003E8__locals21._003C_003E4__this.NFLFKMMHGFE)
				{
					if (CS_0024_003C_003E8__locals21._003C_003E4__this.IJBNJHACFMO == null)
					{
						CS_0024_003C_003E8__locals21._003C_003E4__this.FFJKNEAKCEM.PNIJEOPHBEE();
						CS_0024_003C_003E8__locals21._003C_003E4__this.IJBNJHACFMO = new ODMHMOHOIGE(CS_0024_003C_003E8__locals21._003C_003E4__this.FFJKNEAKCEM.JBJILGPFMHJ());
						CS_0024_003C_003E8__locals21._003C_003E4__this.GOCCGKIDBLE.KJKHOEOBEPE(JLDANEKNAAH: false);
					}
					int num2 = (int)(Singleton<MHJIIPMGNOD>.Instance.MOMMBKHJCOP?.LDGIGHCJCIM ?? 0);
					uint num3 = Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP;
					uint num4 = LKPKEOCIFAI.MEFKEKFNBPH.GetDataById(num3, ignoreEmpty: true)?.GAAMDLMPNJA ?? 0;
					int num5 = 0;
					OMPPPPLGCLH dataById = LKPKEOCIFAI.HBDLHHPLNKP.GetDataById(num4, ignoreEmpty: true);
					if (dataById != null)
					{
						num5 = (int)dataById.GOLBJICPKEE;
					}
					if (num2 >= num5)
					{
						num2 = 0;
					}
					uint num6 = 0u;
					for (int i = 0; i < CS_0024_003C_003E8__locals21.item.HNOBDDMAMNP.EBCBACLDIMF.OMLJOLDNBOE.Count; i++)
					{
						uint num7 = CS_0024_003C_003E8__locals21.item.HNOBDDMAMNP.EBCBACLDIMF.OMLJOLDNBOE[i];
						uint num8 = CS_0024_003C_003E8__locals21.item.HNOBDDMAMNP.EBCBACLDIMF.DNKINNAGKKE[i];
						if (num7 == 3141001)
						{
							num6 += num8;
						}
					}
					if (num2 > 0 && num6 != 0)
					{
						CS_0024_003C_003E8__locals21._003C_003E4__this.IJBNJHACFMO.PKBKGFGNFBL((uint)num2, num6);
						CS_0024_003C_003E8__locals21._003C_003E4__this.GOCCGKIDBLE.KJKHOEOBEPE(JLDANEKNAAH: false);
						CS_0024_003C_003E8__locals21._003C_003E4__this.GOCCGKIDBLE.KJKHOEOBEPE(JLDANEKNAAH: true);
					}
				}
			}, null, EGNEOBEKBEO: false, KGLOKKNMGBF: false, null, null, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF.DBINMACLOFB.Dialog, () =>
			{
				PDOCNHDPILG.DDKFNNNCHPN(new MDLJFHGGMJE(JPKBLHJDOAI.MEKONCAOKFG(CS_0024_003C_003E8__locals21.item.HNOBDDMAMNP.MOLMKCBPIAH), (KLHLNPFLBCH)CS_0024_003C_003E8__locals21.item.HNOBDDMAMNP.NLCEOGLCJCH));
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
		else
		{
			using (List<GDFEHAAFFIP>.Enumerator enumerator = Singleton<FOPPEEBGHKL>.Instance.DNEILMGMDOH.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					MLEPLGOMMPO CS_0024_003C_003E8__locals22 = new MLEPLGOMMPO();
					CS_0024_003C_003E8__locals22.quest = enumerator.Current;
					int num = HDJIJGPCHHM.FindIndex((GDFEHAAFFIP q) => q.BJHIGAPDGBP == CS_0024_003C_003E8__locals22.quest.BJHIGAPDGBP);
					if (num >= 0)
					{
						HDJIJGPCHHM.set_Item(num, CS_0024_003C_003E8__locals22.quest);
					}
				}
			}
			GHKNINJKIBC.CMMKKAIBKBB(HDJIJGPCHHM);
		}
		JBDBPMBIBFC();
		FOPPEEBGHKL.FJEBPJMGMCK("UpdatePlayerQuestPanel");
		EDGGFDHLKLI();
	}

	private void MJIBFOINDBM()
	{
		HDJIJGPCHHM = new List<GDFEHAAFFIP>();
		foreach (GDFEHAAFFIP item in Singleton<FOPPEEBGHKL>.Instance.DNEILMGMDOH)
		{
			if (item.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.InProgress || item.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.ReadyToSubmit || item.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.Acceptable)
			{
				HDJIJGPCHHM.Add(item);
			}
		}
		if (HDJIJGPCHHM.Count == 0)
		{
			CCELOIKFPBI = -1;
		}
		else
		{
			NECEJMGNJNL();
		}
	}

	private unsafe void IBLBBAHODOB(RectTransform OMFGIGNKLFL, RectTransform PELLKEJMBKO)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		*(int*)(nint)/*Error near IL_0002: Stack underflow*/ = 6;
		if ((int)/*Error near IL_0005: Stack underflow*/ <= 5)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
	}

	private void FFLLEMEBFNJ(MABFFMCBJKD CNGLIDNNJBP, int BGFLOBCLIMP)
	{
		if (CNGLIDNNJBP != null)
		{
			FLEJFJGKAGE(FAALMOIFKAC, CNGLIDNNJBP.MODANPOJFOJ(BGFLOBCLIMP));
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HCENMEJPKJA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BtnMembers");
		CKIIOHPFJBF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnMembers");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		KPPMOEMFFAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpRight");
		AABKHJJJHIK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpWeaponProps");
		FFJKNEAKCEM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ExploreLv");
		FJEAONFIMDO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_None");
		GOCCGKIDBLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTips");
	}

	public BOKDKJNFIFL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DLOFEACKEEJ();
		BCNPNOHMNID = new ABIDHCBEJGJ(KPPMOEMFFAC.JBJILGPFMHJ(), IIOABMACGMK);
		CKIIOHPFJBF.KJKHOEOBEPE(Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.DarkovAtlas));
		NFLFKMMHGFE = false;
	}

	public void FALCDMCOLAO()
	{
		NFLFKMMHGFE = true;
	}

	private void EDGGFDHLKLI()
	{
		BCNPNOHMNID.IOAHPGBIFOF();
		KPPMOEMFFAC.KJKHOEOBEPE(JLDANEKNAAH: true);
		FJEAONFIMDO.KJKHOEOBEPE(JLDANEKNAAH: false);
		HIJJIMEACLD();
		if (CCELOIKFPBI < 0 || GHKNINJKIBC.PLOJGEPEHHL <= 0)
		{
			FJEAONFIMDO.KJKHOEOBEPE(JLDANEKNAAH: true);
			KPPMOEMFFAC.KJKHOEOBEPE(JLDANEKNAAH: false);
			FOPPEEBGHKL.FJEBPJMGMCK($"初始化右侧面板失败，selectQuestIndex < 0 = {CCELOIKFPBI < 0}，filterQuestDataList.Count <= 0 = {GHKNINJKIBC.PLOJGEPEHHL <= 0}");
		}
		else
		{
			GDFEHAAFFIP dPLPAIDKJJN = GHKNINJKIBC.JOKJKBCBJAG(CCELOIKFPBI);
			BCNPNOHMNID.BIKFKNAMNIA(dPLPAIDKJJN);
		}
	}

	public void ALOHINJCNFG(object GADOOBILDBI)
	{
		MJIBFOINDBM();
		PFGCJHNDBEJ();
		if (GADOOBILDBI != null)
		{
			uint num = (uint)GADOOBILDBI;
			GDFEHAAFFIP gDFEHAAFFIP = null;
			foreach (GDFEHAAFFIP item in HDJIJGPCHHM)
			{
				if (item.BJHIGAPDGBP == num)
				{
					gDFEHAAFFIP = item;
				}
			}
			if (gDFEHAAFFIP != null)
			{
				CCELOIKFPBI = GHKNINJKIBC.DBDKBBEMDCH(gDFEHAAFFIP);
			}
		}
		JBDBPMBIBFC();
		EDGGFDHLKLI();
		BCNPNOHMNID.EPGAGJDEGAD(EOKDPGHAONG);
	}

	private void FLEJFJGKAGE(ScrollListChild FCMKJABEDAA, Transform IEELGIJIDAL)
	{
		if (!(FCMKJABEDAA == null) && !(IEELGIJIDAL == null))
		{
			ScrollRect componentInParent = FCMKJABEDAA.GetComponentInParent<ScrollRect>();
			RectTransform rectTransform = FCMKJABEDAA.transform as RectTransform;
			RectTransform rectTransform2 = IEELGIJIDAL as RectTransform;
			if (!(componentInParent == null) && !(rectTransform == null) && !(rectTransform2 == null))
			{
				IBLBBAHODOB(rectTransform, rectTransform2);
				MHCKECCEIAH.KDGELADDEMN(rectTransform2, componentInParent, rectTransform);
			}
		}
	}

	private void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(CKIIOHPFJBF).onClick = CDDDGILDONE;
	}

	public void GPCKJLMLJMF(RectTransform ODKMBEEDKME)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Stack underflow*/;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	private void PFGCJHNDBEJ()
	{
		GHKNINJKIBC = new AILKIMFIPAK(HDJIJGPCHHM);
		if (GHKNINJKIBC.PLOJGEPEHHL > 0)
		{
			CCELOIKFPBI = 0;
		}
		else
		{
			CCELOIKFPBI = -1;
		}
	}
}

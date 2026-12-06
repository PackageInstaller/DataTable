using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using LogEngine;
using MiniGames.Motorcycle;
using MiniGames.TpsShoot;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace GF2.GM;

public class ExcelGmPanel : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class IMMNBHKICND
	{
		public Action action;

		internal void EEEJDLDNLHL()
		{
			action?.Invoke();
			AGGIKDFMEOO.KLGIHLOCBBM();
		}

		public IMMNBHKICND()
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
	private sealed class OLGDKPPLLHG
	{
		public uint stageId;

		public OLGDKPPLLHG()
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

		internal void NHIOMDNFIGN()
		{
			Singleton<CCIBFPNNJGO>.Instance.LNIKIOFCIKN(stageId);
			Singleton<CCIBFPNNJGO>.Instance.HKDNOKPPHLM();
			Singleton<CCIBFPNNJGO>.Instance.JMLOLCBJJBI(null);
		}
	}

	[CompilerGenerated]
	private sealed class DPKCAHEAADJ
	{
		public string[] strs;

		public DPKCAHEAADJ()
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

		internal void LOJKPCMOIGE()
		{
			if (strs.Length > 3)
			{
				float x = ((strs.Length > 1 && float.TryParse(strs[1], out var result)) ? result : 0f);
				float y = ((strs.Length > 2 && float.TryParse(strs[2], out var result2)) ? result2 : 0f);
				float z = ((strs.Length > 3 && float.TryParse(strs[3], out var result3)) ? result3 : 0f);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LFDIPBEFEPP.transform.position = new Vector3(x, y, z);
				if (strs.Length > 4)
				{
					float dHGMFPJDFNG = ((strs.Length > 4 && float.TryParse(strs[4], out var result4)) ? result4 : 0f);
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LFDIPBEFEPP.APILFGLMLBN(dHGMFPJDFNG, JJCDNPHLBPL: true);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class IBNBNEHBHKI
	{
		public bool checkPlaying;

		public ExcelGmPanel _003C_003E4__this;

		public Action action;

		internal void EJEDPPNLEOF()
		{
			if (!checkPlaying || _003C_003E4__this.LEKDMINDGEH())
			{
				action();
				_003C_003E4__this.HOOKBNIDOGB();
			}
		}

		public IBNBNEHBHKI()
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
	private sealed class NBINDLLJPNJ
	{
		public ExcelGmPanel _003C_003E4__this;

		public Action action;

		public NBINDLLJPNJ()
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

		internal void AFJECBLGHGL()
		{
			if (_003C_003E4__this.DBOLMAEJOGK())
			{
				action();
				_003C_003E4__this.BEODAPMJOJK();
			}
		}
	}

	[SerializeField]
	private Button _btnBack;

	[SerializeField]
	private InputField _commandInputField;

	[SerializeField]
	private Button _btnCommandApply;

	[SerializeField]
	private GmMacroTypePanel _typePanel;

	[SerializeField]
	private GmMacroPanel _executorPanel;

	private Dictionary<string, List<ENACMPEEMNO>> HAOBABFAAEH = new Dictionary<string, List<ENACMPEEMNO>>();

	public static ExcelGmPanel Intance;

	private const string JFBAHMLEPAC = "角色Timeline测试";

	private const string IKHJJBMOFLJ = "自走棋";

	private const string PHIEDCIEFCH = "班组攻坚战";

	private const string LNCJKHNBAJO = "拓界征途";

	private string IGKMAADDPOO = "峰值推定新模式";

	private string IMJBMAGFNKF = "扩编激化关卡";

	private string CDPNNCGGAHJ = "世界BOSS";

	[CompilerGenerated]
	private void GBLJKNEFDAH()
	{
		string[] array = MHGAOLGEPHH(' ', ',');
		uint num = ((array.Length != 0 && uint.TryParse(array[0], out var result)) ? result : 0u);
		uint num2 = ((array.Length > 1 && uint.TryParse(array[1], out var result2)) ? result2 : 0u);
		uint cHGGIPKBIKF = ((array.Length > 2 && uint.TryParse(array[2], out var result3)) ? result3 : 0u);
		uint mKLADNKPGNO = ((array.Length > 3 && uint.TryParse(array[3], out var result4)) ? result4 : 0u);
		if (num == 0 || num2 == 0)
		{
			LoggerHelper.Info("输入的id有问题");
			return;
		}
		FHBNACNALEO.OINDNKHDNCM = num;
		Singleton<FHBNACNALEO>.Instance.CCKONLKPDJB(num, num2, cHGGIPKBIKF, mKLADNKPGNO, null, FJCGEGLFAMI: true);
	}

	[CompilerGenerated]
	private void GPLDGHFKLLL()
	{
		FCMHGONLOEE((TpsShootGameManager i) =>
		{
			i.isFirePowerFull = !i.isFirePowerFull;
		});
	}

	private ENACMPEEMNO EMJILPNPLBJ(string JNKJGPLPKNN, Action EKKHGACDHMG)
	{
		NBINDLLJPNJ CS_0024_003C_003E8__locals5 = new NBINDLLJPNJ();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.action = EKKHGACDHMG;
		return new ENACMPEEMNO(0u, "TpsShoot小游戏", JNKJGPLPKNN, "", () =>
		{
			if (CS_0024_003C_003E8__locals5._003C_003E4__this.DBOLMAEJOGK())
			{
				CS_0024_003C_003E8__locals5.action();
				CS_0024_003C_003E8__locals5._003C_003E4__this.BEODAPMJOJK();
			}
		});
	}

	[CompilerGenerated]
	private void IIBEKHGKPJG()
	{
		OLGDKPPLLHG CS_0024_003C_003E8__locals4 = new OLGDKPPLLHG();
		if (!uint.TryParse(_commandInputField.text, out CS_0024_003C_003E8__locals4.stageId))
		{
			return;
		}
		CAHNNGEOBAG dataById = LKPKEOCIFAI.ENKCNDCCBJF.GetDataById(CS_0024_003C_003E8__locals4.stageId);
		if (dataById == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL($"没有找到关卡数据: [{CS_0024_003C_003E8__locals4.stageId}]");
			return;
		}
		uint jBNLGMDCFFI = dataById.NLNIODAMACF;
		Singleton<CCIBFPNNJGO>.Instance.JMLOLCBJJBI(() =>
		{
			Singleton<CCIBFPNNJGO>.Instance.LNIKIOFCIKN(CS_0024_003C_003E8__locals4.stageId);
			Singleton<CCIBFPNNJGO>.Instance.HKDNOKPPHLM();
			Singleton<CCIBFPNNJGO>.Instance.JMLOLCBJJBI(null);
		});
		Singleton<FBMILMFLJFI>.Instance.JMKPLJPJOLJ(jBNLGMDCFFI);
	}

	private void EFINPCAAKHG(Action<TpsShootGameManager> EKKHGACDHMG)
	{
		if (DBOLMAEJOGK())
		{
			EKKHGACDHMG(MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB);
		}
	}

	[CompilerGenerated]
	private void CADMHDHAKLD()
	{
		LENFAGFKLGO((MotorcycleGameManager i) =>
		{
			i.FOEBANLEGGM();
		});
	}

	[CompilerGenerated]
	private void KHPHBNJHJJA()
	{
		JFACEDNCMMG((uint id) =>
		{
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.BAJAIPPOELF(id);
		});
	}

	[CompilerGenerated]
	private void IIBHGBPCPAO()
	{
		LENFAGFKLGO((MotorcycleGameManager i) =>
		{
			i.isPlayerMaxAtk = !i.isPlayerMaxAtk;
		});
	}

	private void LENFAGFKLGO(Action<MotorcycleGameManager> EKKHGACDHMG)
	{
		EKKHGACDHMG(MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB);
	}

	private List<float> LMCLOFIOEJE()
	{
		List<float> list = new List<float>();
		string[] array = _commandInputField.text.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			if (float.TryParse(array[i], out var result) && result > 0f)
			{
				list.Add(result);
			}
		}
		return list;
	}

	[CompilerGenerated]
	private void ACGOAJKLFBN()
	{
		DPKCAHEAADJ CS_0024_003C_003E8__locals13 = new DPKCAHEAADJ();
		CS_0024_003C_003E8__locals13.strs = MHGAOLGEPHH(' ', ',');
		uint num = ((CS_0024_003C_003E8__locals13.strs.Length != 0 && uint.TryParse(CS_0024_003C_003E8__locals13.strs[0], out var result)) ? result : 0u);
		if (num == 0)
		{
			return;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(num, () =>
		{
			if (CS_0024_003C_003E8__locals13.strs.Length > 3)
			{
				float x = ((CS_0024_003C_003E8__locals13.strs.Length > 1 && float.TryParse(CS_0024_003C_003E8__locals13.strs[1], out var result2)) ? result2 : 0f);
				float y = ((CS_0024_003C_003E8__locals13.strs.Length > 2 && float.TryParse(CS_0024_003C_003E8__locals13.strs[2], out var result3)) ? result3 : 0f);
				float z = ((CS_0024_003C_003E8__locals13.strs.Length > 3 && float.TryParse(CS_0024_003C_003E8__locals13.strs[3], out var result4)) ? result4 : 0f);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LFDIPBEFEPP.transform.position = new Vector3(x, y, z);
				if (CS_0024_003C_003E8__locals13.strs.Length > 4)
				{
					float dHGMFPJDFNG = ((CS_0024_003C_003E8__locals13.strs.Length > 4 && float.TryParse(CS_0024_003C_003E8__locals13.strs[4], out var result5)) ? result5 : 0f);
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LFDIPBEFEPP.APILFGLMLBN(dHGMFPJDFNG, JJCDNPHLBPL: true);
				}
			}
		});
	}

	private void JFACEDNCMMG(Action<uint> EKKHGACDHMG)
	{
		string[] array = _commandInputField.text.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		bool flag = false;
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (uint.TryParse(array2[i], out var result) && result != 0)
			{
				flag = true;
				EKKHGACDHMG(result);
			}
		}
		if (flag)
		{
			BEODAPMJOJK();
		}
	}

	private ENACMPEEMNO NLHJOONFKOM(string PAPJDGEPNMB, string JNKJGPLPKNN, Action EKKHGACDHMG)
	{
		IMMNBHKICND CS_0024_003C_003E8__locals2 = new IMMNBHKICND();
		CS_0024_003C_003E8__locals2.action = EKKHGACDHMG;
		return new ENACMPEEMNO(0u, PAPJDGEPNMB, JNKJGPLPKNN, "", () =>
		{
			CS_0024_003C_003E8__locals2.action?.Invoke();
			AGGIKDFMEOO.KLGIHLOCBBM();
		});
	}

	[CompilerGenerated]
	private void KEPEDLLGPOG()
	{
		List<uint> list = ADFPLFACBEO();
		Singleton<FHBNACNALEO>.Instance.KCOKLDLCFBM(list.get_Item(0));
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyChangeNodeId, null, list.get_Item(0));
	}

	[CompilerGenerated]
	private void KJCBJBGBPFN()
	{
		List<uint> list = ADFPLFACBEO();
		if (list.Count < 1)
		{
			return;
		}
		if (list.get_Item(0) == 1)
		{
			if (list.Count >= 2)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FitnessPunchGameManager.PDIIIKCIFBB(IHGPNMHCOND.PvE, list.get_Item(1));
			}
		}
		else if (list.get_Item(0) == 2 && list.Count >= 2)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FitnessPunchGameManager.PDIIIKCIFBB(IHGPNMHCOND.Spectate, list.get_Item(1));
		}
	}

	private void HOOKBNIDOGB()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_ = /*Error near IL_0002: Stack underflow*/>> 3;
		/*Error near IL_0002: Invalid branch target*/;
	}

	[CompilerGenerated]
	private void CAIEBCEGHMB()
	{
		List<int> list = NGHLCDMFNBB();
		if (list.Count > 0)
		{
			CLLCGINKJEH.NDFGOHBGBLE = list.get_Item(0);
		}
		CLLCGINKJEH.CBJIBDCPLKA = CLLCGINKJEH.BNFNKEIIKJC.PreloadByDoor;
	}

	private void GAMHBELBNHH()
	{
		FCHGPGONDMM(KGLHBNLBMMA: false);
	}

	private void PMPMMJFOCDM()
	{
		List<JKONGOLJKAG> list = LKPKEOCIFAI.NHGDHOPCPEA.GetList();
		list.Sort((JKONGOLJKAG l, JKONGOLJKAG r) => (int)(l.BJHIGAPDGBP - r.IHCHOJFOAAJ));
		foreach (JKONGOLJKAG item2 in list)
		{
			uint iHCHOJFOAAJ = item2.BJHIGAPDGBP;
			string text = item2.NLCEOGLCJCH;
			string lOFOELMBDBM = item2.MOLMKCBPIAH;
			string cHLOOJCBMLD = item2.MCIGDBDIPKC;
			ENACMPEEMNO item = new ENACMPEEMNO(iHCHOJFOAAJ, text, lOFOELMBDBM, cHLOOJCBMLD, null);
			if (!HAOBABFAAEH.ContainsKey(text))
			{
				HAOBABFAAEH.Add(text, new List<ENACMPEEMNO>());
			}
			HAOBABFAAEH.get_Item(text).Add(item);
		}
		foreach (KeyValuePair<string, List<ENACMPEEMNO>> item3 in HAOBABFAAEH)
		{
			item3.Value.Sort((ENACMPEEMNO l, ENACMPEEMNO r) => (int)(l.BJHIGAPDGBP - r.BJHIGAPDGBP));
		}
		GFEOCIDAEIN();
	}

	[CompilerGenerated]
	private void MCGAJHNMNEO()
	{
		List<uint> list = ADFPLFACBEO();
		if (list.Count < 1)
		{
			return;
		}
		if (list.get_Item(0) == 1)
		{
			if (list.Count >= 2)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FitnessTreadmillGameManager.PDIIIKCIFBB(IHGPNMHCOND.PvE, list.get_Item(1));
			}
		}
		else if (list.get_Item(0) == 2 && list.Count >= 2)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FitnessTreadmillGameManager.PDIIIKCIFBB(IHGPNMHCOND.Spectate, list.get_Item(1));
		}
	}

	public void IPAOIGGKCGA(string GADJMHOPJEM)
	{
		if (!(_commandInputField == null) && !(GADJMHOPJEM == ""))
		{
			_commandInputField.text = GADJMHOPJEM;
		}
	}

	private void GFEOCIDAEIN()
	{
		ILLGNFCCGDB();
		MHFPMBOFBGN();
		ENCDPNEDGKE();
		NDDNAOKFJHG();
		MGHNKFOOHBJ();
		DIHNJMGIOFC();
		DGAJOICJOKN();
		JHFLFPNAABH();
		BOCAMLCKGJH();
		OJLGAOFDPAB();
		MFIDPMGIFPD();
	}

	private List<int> NGHLCDMFNBB()
	{
		List<int> list = new List<int>();
		string[] array = _commandInputField.text.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result) && result > 0)
			{
				list.Add(result);
			}
		}
		return list;
	}

	private void COGIFCPCMAD(int IKNIIJBFJOC)
	{
		OGBKIJHEBNO(IKNIIJBFJOC);
	}

	private void JHFLFPNAABH()
	{
		HAOBABFAAEH.set_Item("拓界征途", new List<ENACMPEEMNO>
		{
			NLHJOONFKOM("拓界征途", "清除本地最新纪事弹出标识", () =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xAC*/;
			}),
			NLHJOONFKOM("拓界征途", "清理 弹出过世界判定本地标识", () =>
			{
				if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				switch ((int)/*Error near IL_0015: Stack underflow*/)
				{
				default:
					/*Error: End of method reached without returning.*/;
				case 0:
					/*Error: Invalid branch target*/;
				case 1:
					/*Error: Invalid branch target*/;
				}
			})
		});
	}

	[CompilerGenerated]
	private void FHACBEOIMON()
	{
		FCMHGONLOEE((TpsShootGameManager i) =>
		{
			i.isShowInfoPanel = !i.isShowInfoPanel;
		});
	}

	private void FCMHGONLOEE(Action<TpsShootGameManager> EKKHGACDHMG)
	{
		EFINPCAAKHG(EKKHGACDHMG);
	}

	[CompilerGenerated]
	private void OKMBDCBGLFP()
	{
		LENFAGFKLGO((MotorcycleGameManager i) =>
		{
			i.isFirePowerFull = !i.isFirePowerFull;
		});
	}

	[CompilerGenerated]
	private void OFPJPGNOAOH()
	{
		EFINPCAAKHG((TpsShootGameManager i) =>
		{
			i.LDPFKIMEGBI();
		});
	}

	private void ILLGNFCCGDB()
	{
		string key = "TpsShoot小游戏";
		HAOBABFAAEH.set_Item(key, new List<ENACMPEEMNO>
		{
			EMJILPNPLBJ("显示信息面板", () =>
			{
				FCMHGONLOEE((TpsShootGameManager i) =>
				{
					i.isShowInfoPanel = !i.isShowInfoPanel;
				});
			}),
			EMJILPNPLBJ("立即完成关卡", () =>
			{
				EFINPCAAKHG((TpsShootGameManager i) =>
				{
					i.LDPFKIMEGBI();
				});
			}),
			EMJILPNPLBJ("玩家高额攻击", () =>
			{
				EFINPCAAKHG((TpsShootGameManager i) =>
				{
					i.player.atk = 99999999;
				});
			}),
			EMJILPNPLBJ("获得成长属性（多个ID用空格分隔）", () =>
			{
				JFACEDNCMMG((uint id) =>
				{
					MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.BAJAIPPOELF(id);
				});
			}),
			EMJILPNPLBJ("获得Buff（多个ID用空格分隔）", () =>
			{
				JFACEDNCMMG((uint id) =>
				{
					MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.JIOJFHNMHLF(id);
				});
			}),
			EMJILPNPLBJ("移除Buff（多个ID用空格分隔）", () =>
			{
				JFACEDNCMMG((uint id) =>
				{
					MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.LLKMDLBHLIO(id);
				});
			}),
			EMJILPNPLBJ("永久满奥义技能火力值", () =>
			{
				FCMHGONLOEE((TpsShootGameManager i) =>
				{
					i.isFirePowerFull = !i.isFirePowerFull;
				});
			}),
			EMJILPNPLBJ("直接达到指定波次（需指定波次数）", () =>
			{
				CAIFMLPJGHP();
			}),
			EMJILPNPLBJ("生成指定ID的怪物（多个ID用空格分隔）", () =>
			{
				JFACEDNCMMG((uint id) =>
				{
					MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.enemySpawner.CONIHPBDBDB(id);
				});
			})
		});
	}

	private void CAIFMLPJGHP()
	{
		if (int.TryParse(_commandInputField.text, out var result) && result > 0)
		{
			if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gameModel == DJAKJIGMLPP.Normal)
			{
				int count = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.waveList.Count;
				result = Math.Min(result, count);
			}
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.JCPLLPCEBAL(result - 1);
			BEODAPMJOJK();
		}
	}

	private List<uint> ADFPLFACBEO()
	{
		List<uint> list = new List<uint>();
		string[] array = _commandInputField.text.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			if (uint.TryParse(array[i], out var result))
			{
				list.Add(result);
			}
		}
		return list;
	}

	[CompilerGenerated]
	private void JNJFBNAAGBC()
	{
		string[] array = MHGAOLGEPHH(' ', ',');
		if (array.Length != 2 || !uint.TryParse(array[0], out var result) || !int.TryParse(array[1], out var result2))
		{
			PDOCNHDPILG.DLPJCGHFIBL("请输入 wallId 和模式，例如：1,1。");
			return;
		}
		EFGLCGLPMEC eFGLCGLPMEC = Singleton<EFGLCGLPMEC>.Instance;
		if (!eFGLCGLPMEC.PGDIKJIICKD(result, result2, out var PGJKIKKCAPJ))
		{
			PDOCNHDPILG.DLPJCGHFIBL(PGJKIKKCAPJ);
			return;
		}
		string arg = (eFGLCGLPMEC.BHFPCLOIOHM(result) ? "自由编辑" : "网格编辑");
		PDOCNHDPILG.DBMKKEFBMDF($"墙面 {result} 已切换为{arg}，本次 LobbyScene 内生效。");
	}

	private void NCNPPIKEIKP()
	{
		if (string.IsNullOrWhiteSpace(_commandInputField.text))
		{
			return;
		}
		if (_commandInputField.text.StartsWith("errorcode"))
		{
			string[] array = _commandInputField.text.Split(FOLNGIKNDAM.IHMGJIJCMDE);
			if (array.Length == 2)
			{
				if (int.TryParse(array[1], out var result))
				{
					DebugCenter.Instance.GGKJCGLJEKO(EBCNKEFEGNE.TestErrorCode, result == 1);
					ECNFMICNNBG.OKOHFEDGMEM(_commandInputField.text);
				}
				return;
			}
		}
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is IIOGOAAHIJH)
		{
			ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<JGGDICDAECD>(new JGGDICDAECD
			{
				BJCJGFONDCH = _commandInputField.text
			}, COGIFCPCMAD));
			ECNFMICNNBG.OKOHFEDGMEM(_commandInputField.text);
		}
		else
		{
			ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<HGLGKEONNKK>(new HGLGKEONNKK
			{
				BJCJGFONDCH = _commandInputField.text
			}, COGIFCPCMAD));
			ECNFMICNNBG.OKOHFEDGMEM(_commandInputField.text);
		}
	}

	private void Awake()
	{
		Intance = this;
		_btnCommandApply.onClick.AddListener(NCNPPIKEIKP);
		_btnBack.onClick.AddListener(GAMHBELBNHH);
		_executorPanel.FCHGPGONDMM(KGLHBNLBMMA: false);
		PMPMMJFOCDM();
		HPFEGKNKAAD();
	}

	[CompilerGenerated]
	private void DMCOIBDGCBH()
	{
		if (uint.TryParse(_commandInputField.text, out var result))
		{
			Singleton<FBMILMFLJFI>.Instance.JMKPLJPJOLJ(result);
		}
	}

	private void OnDestroy()
	{
		_btnCommandApply.onClick.RemoveListener(NCNPPIKEIKP);
		HAOBABFAAEH.Clear();
	}

	private bool DBOLMAEJOGK()
	{
		if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB != null)
		{
			if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gameState != PDHODOACMJP.Playing)
			{
				return MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gameState == PDHODOACMJP.Pause;
			}
			return true;
		}
		return false;
	}

	private void MGHNKFOOHBJ()
	{
		string text = "大休息室";
		HAOBABFAAEH.set_Item(text, new List<ENACMPEEMNO>
		{
			NLHJOONFKOM(text, "墙面编辑模式\n（wallId, 模式：0网格 / 1自由 / 2恢复配置）", () =>
			{
				string[] array = MHGAOLGEPHH(' ', ',');
				if (array.Length != 2 || !uint.TryParse(array[0], out var result) || !int.TryParse(array[1], out var result2))
				{
					PDOCNHDPILG.DLPJCGHFIBL("请输入 wallId 和模式，例如：1,1。");
				}
				else
				{
					EFGLCGLPMEC eFGLCGLPMEC = Singleton<EFGLCGLPMEC>.Instance;
					if (!eFGLCGLPMEC.PGDIKJIICKD(result, result2, out var PGJKIKKCAPJ))
					{
						PDOCNHDPILG.DLPJCGHFIBL(PGJKIKKCAPJ);
					}
					else
					{
						string arg = (eFGLCGLPMEC.BHFPCLOIOHM(result) ? "自由编辑" : "网格编辑");
						PDOCNHDPILG.DBMKKEFBMDF($"墙面 {result} 已切换为{arg}，本次 LobbyScene 内生效。");
					}
				}
			}),
			NLHJOONFKOM(text, "打开水体", () =>
			{
				SceneEffectGameMaster.CIFKOEIFGFD(IJGFEIPLPLK: true);
			}),
			NLHJOONFKOM(text, "关闭水体", () =>
			{
				SceneEffectGameMaster.CIFKOEIFGFD(IJGFEIPLPLK: false);
			}),
			NLHJOONFKOM(text, "房间信息显示面板", () =>
			{
				LobbyHelper.isShowInfoPanel = !LobbyHelper.isShowInfoPanel;
			}),
			NLHJOONFKOM(text, "仅单个房间加卸载", () =>
			{
				CLLCGINKJEH.CBJIBDCPLKA = CLLCGINKJEH.BNFNKEIIKJC.Single;
			}),
			NLHJOONFKOM(text, "预加载相邻房间及静态家具", () =>
			{
				CLLCGINKJEH.CBJIBDCPLKA = CLLCGINKJEH.BNFNKEIIKJC.Adjoin;
			}),
			NLHJOONFKOM(text, "按门距离预加载部分资源\n（参数1：触发距离）", () =>
			{
				List<int> list = NGHLCDMFNBB();
				if (list.Count > 0)
				{
					CLLCGINKJEH.NDFGOHBGBLE = list.get_Item(0);
				}
				CLLCGINKJEH.CBJIBDCPLKA = CLLCGINKJEH.BNFNKEIIKJC.PreloadByDoor;
			}),
			NLHJOONFKOM(text, "设置常驻房间列表\n（参数...：RoomID）", () =>
			{
				CLLCGINKJEH.NDKGKPBLJDE = true;
				List<uint> list = ADFPLFACBEO();
				if (list.Count > 0)
				{
					CLLCGINKJEH.OMKOJPEJGDH = list;
				}
			}),
			NLHJOONFKOM(text, "关闭常驻房间列表", () =>
			{
				CLLCGINKJEH.NDKGKPBLJDE = false;
			}),
			NLHJOONFKOM(text, "人形和武器Lod根据相机距离切换\n（参数...：触发距离）", () =>
			{
				AFNAEDFAIAI.MMOKBKIKKDE = true;
				List<float> list = LMCLOFIOEJE();
				if (list.Count > 0)
				{
					AFNAEDFAIAI.PHJBGAHBAPM = list;
				}
			}),
			NLHJOONFKOM(text, "设置距离门多远的家具人形进门前全加载", () =>
			{
				List<float> list = LMCLOFIOEJE();
				if (list.Count > 0)
				{
					AFNAEDFAIAI.AJNMNFHPCLH = list.get_Item(0);
				}
			}),
			NLHJOONFKOM(text, "跳转到指定房间指定坐标\n（参数1：RoomID，参数2：坐标（x,y,z），参数3：旋转y）", () =>
			{
				DPKCAHEAADJ CS_0024_003C_003E8__locals13 = new DPKCAHEAADJ();
				CS_0024_003C_003E8__locals13.strs = MHGAOLGEPHH(' ', ',');
				uint num = ((CS_0024_003C_003E8__locals13.strs.Length != 0 && uint.TryParse(CS_0024_003C_003E8__locals13.strs[0], out var result)) ? result : 0u);
				if (num != 0)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(num, () =>
					{
						if (CS_0024_003C_003E8__locals13.strs.Length > 3)
						{
							float x = ((CS_0024_003C_003E8__locals13.strs.Length > 1 && float.TryParse(CS_0024_003C_003E8__locals13.strs[1], out var result2)) ? result2 : 0f);
							float y = ((CS_0024_003C_003E8__locals13.strs.Length > 2 && float.TryParse(CS_0024_003C_003E8__locals13.strs[2], out var result3)) ? result3 : 0f);
							float z = ((CS_0024_003C_003E8__locals13.strs.Length > 3 && float.TryParse(CS_0024_003C_003E8__locals13.strs[3], out var result4)) ? result4 : 0f);
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LFDIPBEFEPP.transform.position = new Vector3(x, y, z);
							if (CS_0024_003C_003E8__locals13.strs.Length > 4)
							{
								float dHGMFPJDFNG = ((CS_0024_003C_003E8__locals13.strs.Length > 4 && float.TryParse(CS_0024_003C_003E8__locals13.strs[4], out var result5)) ? result5 : 0f);
								MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LFDIPBEFEPP.APILFGLMLBN(dHGMFPJDFNG, JJCDNPHLBPL: true);
							}
						}
					});
				}
			}),
			NLHJOONFKOM(text, "打开常驻欢迎仪式", () =>
			{
				LobbyHelper.hasWelcomeTimeline = true;
			}),
			NLHJOONFKOM(text, "关闭常驻欢迎仪式", () =>
			{
				LobbyHelper.hasWelcomeTimeline = false;
			}),
			NLHJOONFKOM(text, "欢迎仪式固定Id", () =>
			{
				List<uint> list = ADFPLFACBEO();
				if (list.Count > 0)
				{
					LobbyHelper.welcomeTimelineDataId = list.get_Item(0);
				}
			}),
			NLHJOONFKOM(text, "管线测试(流年)", () =>
			{
				Camera main = Camera.main;
				if (main != null)
				{
					UniversalAdditionalCameraData component = main.GetComponent<UniversalAdditionalCameraData>();
					if (component != null && component.scriptableRenderer is ForwardRenderer forwardRenderer)
					{
						forwardRenderer.EnableDepthOnlyPass = !forwardRenderer.EnableDepthOnlyPass;
					}
				}
			}),
			NLHJOONFKOM(text, "打开人形动画", () =>
			{
				/*Error near IL_0001: Unknown opcode: 0xB2*/;
			}),
			NLHJOONFKOM(text, "关闭人形动画", () =>
			{
				GPDCPOHFKPD.PMLEGPCJOEM = false;
			}),
			NLHJOONFKOM(text, "打开复合动画", () =>
			{
				AOIIOEGJAAK.BOLADDIJCOF = true;
			}),
			NLHJOONFKOM(text, "关闭复合动画", () =>
			{
				AOIIOEGJAAK.BOLADDIJCOF = false;
			}),
			NLHJOONFKOM(text, "人形跳转锚点(gunId,spotId,skinId=0,partId=0)", () =>
			{
				string[] array = MHGAOLGEPHH(' ', ',');
				uint num = ((array.Length != 0 && uint.TryParse(array[0], out var result)) ? result : 0u);
				uint num2 = ((array.Length > 1 && uint.TryParse(array[1], out var result2)) ? result2 : 0u);
				uint cHGGIPKBIKF = ((array.Length > 2 && uint.TryParse(array[2], out var result3)) ? result3 : 0u);
				uint mKLADNKPGNO = ((array.Length > 3 && uint.TryParse(array[3], out var result4)) ? result4 : 0u);
				if (num == 0 || num2 == 0)
				{
					LoggerHelper.Info("输入的id有问题");
				}
				else
				{
					FHBNACNALEO.OINDNKHDNCM = num;
					Singleton<FHBNACNALEO>.Instance.CCKONLKPDJB(num, num2, cHGGIPKBIKF, mKLADNKPGNO, null, FJCGEGLFAMI: true);
				}
			}),
			NLHJOONFKOM(text, "人形跳转摄像机跟随开", () =>
			{
				FHBNACNALEO.NMDHECCPIPA = true;
			}),
			NLHJOONFKOM(text, "人形跳转摄像机跟随关", () =>
			{
				FHBNACNALEO.NMDHECCPIPA = false;
			}),
			NLHJOONFKOM(text, "设置优先触发的复合动作Id列表\n（参数...：CompositeActioId）", () =>
			{
				AOIIOEGJAAK.OGOMMMIFJEI = ADFPLFACBEO();
			}),
			NLHJOONFKOM(text, "打开手机端人形LOD清理", () =>
			{
				AFNAEDFAIAI.HFDEFGENIFG = true;
			}),
			NLHJOONFKOM(text, "关闭手机端人形LOD清理", () =>
			{
				AFNAEDFAIAI.HFDEFGENIFG = false;
			}),
			NLHJOONFKOM(text, "强制低端机", () =>
			{
				LobbyHelper.ForceToLow = true;
			}),
			NLHJOONFKOM(text, "发送新任务节点广播", () =>
			{
				List<uint> list = ADFPLFACBEO();
				Singleton<FHBNACNALEO>.Instance.KCOKLDLCFBM(list.get_Item(0));
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyChangeNodeId, null, list.get_Item(0));
			}),
			NLHJOONFKOM(text, "打开顶屁股小游戏\n对战(参数1：1，参数2：NpcId，参数3：LevelId，参数4：ParamId）\n观战(参数1：2，参数2：WitnessId）", () =>
			{
				List<uint> list = ADFPLFACBEO();
				if (list.Count >= 1)
				{
					if (list.get_Item(0) == 1)
					{
						if (list.Count >= 4)
						{
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.PDIIIKCIFBB(list.get_Item(1), list.get_Item(2), list.get_Item(3));
						}
					}
					else if (list.get_Item(0) == 2 && list.Count >= 2)
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.DENABLGGLCK(list.get_Item(1));
					}
				}
			}),
			NLHJOONFKOM(text, "顶屁股小游戏面板", () =>
			{
				DFMLKOMDEMF.HOIOFFNJMBP = !DFMLKOMDEMF.HOIOFFNJMBP;
			}),
			NLHJOONFKOM(text, "顶屁股小游戏敌人不攻击", () =>
			{
				DFMLKOMDEMF.EOOEEOINMNB = !DFMLKOMDEMF.EOOEEOINMNB;
			}),
			NLHJOONFKOM(text, "打开-屏蔽所有交互", () =>
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.NCNPLLKOMLN(COCGMCBLMKI: true);
			}),
			NLHJOONFKOM(text, "关闭-屏蔽所有交互", () =>
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.NCNPLLKOMLN(COCGMCBLMKI: false);
			}),
			NLHJOONFKOM(text, "设置指挥官到点位", () =>
			{
				List<uint> list = ADFPLFACBEO();
				Singleton<FHBNACNALEO>.Instance.IHFMKAOBLLA(list.get_Item(0));
			}),
			NLHJOONFKOM(text, "常驻生日关怀", () =>
			{
				ELCLECKEIGP.DENMOBKFDLD = true;
			}),
			NLHJOONFKOM(text, "关闭常驻生日关怀", () =>
			{
				ELCLECKEIGP.DENMOBKFDLD = false;
			}),
			NLHJOONFKOM(text, "切换显示自定义房间表面网格", () =>
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.CustomEditMgr.KBPPGLKLELA();
			}),
			NLHJOONFKOM(text, "获取所有自定义房间家具\n（参数1：数量）", () =>
			{
				uint num = 1u;
				List<uint> list = ADFPLFACBEO();
				if (list.Count > 0)
				{
					num = list.get_Item(0);
				}
				LKPKEOCIFAI.AKFPNKIJMND.ForcePreLoadAll();
				foreach (LEHLFIHMDPK item in LKPKEOCIFAI.AKFPNKIJMND.GetList())
				{
					if (item.ICHENGEAMGJ != 0)
					{
						string text2 = $"SendItem@{item.CICBJAGANKJ}@{num}";
						ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<HGLGKEONNKK>(new HGLGKEONNKK
						{
							BJCJGFONDCH = text2
						}, COGIFCPCMAD));
						ECNFMICNNBG.OKOHFEDGMEM(text2);
					}
				}
			}),
			NLHJOONFKOM(text, "重置人形", () =>
			{
				List<uint> list = ADFPLFACBEO();
				if (list.Count > 0)
				{
					uint gLMHFKJLMDP = list.get_Item(0);
					Singleton<FHBNACNALEO>.Instance.DIBBAKLCAIN(gLMHFKJLMDP);
				}
			}),
			NLHJOONFKOM(text, "健身房小游戏面板", () =>
			{
				JEGPBOODPDA.HOIOFFNJMBP = !JEGPBOODPDA.HOIOFFNJMBP;
			}),
			NLHJOONFKOM(text, "健身房小游戏，拳击\n对战(参数1：1，参数2：LevelId）\n观战(参数1：2，参数2：WitnessId）", () =>
			{
				List<uint> list = ADFPLFACBEO();
				if (list.Count >= 1)
				{
					if (list.get_Item(0) == 1)
					{
						if (list.Count >= 2)
						{
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FitnessPunchGameManager.PDIIIKCIFBB(IHGPNMHCOND.PvE, list.get_Item(1));
						}
					}
					else if (list.get_Item(0) == 2 && list.Count >= 2)
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FitnessPunchGameManager.PDIIIKCIFBB(IHGPNMHCOND.Spectate, list.get_Item(1));
					}
				}
			}),
			NLHJOONFKOM(text, "健身房小游戏，卧推\n对战(参数1：1，参数2：LevelId）\n观战(参数1：2，参数2：WitnessId）", () =>
			{
				List<uint> list = ADFPLFACBEO();
				if (list.Count >= 1)
				{
					if (list.get_Item(0) == 1)
					{
						if (list.Count >= 2)
						{
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FitnessBenchGameManager.PDIIIKCIFBB(IHGPNMHCOND.PvE, list.get_Item(1));
						}
					}
					else if (list.get_Item(0) == 2 && list.Count >= 2)
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FitnessBenchGameManager.PDIIIKCIFBB(IHGPNMHCOND.Spectate, list.get_Item(1));
					}
				}
			}),
			NLHJOONFKOM(text, "健身房小游戏，跑步机\n对战(参数1：1，参数2：LevelId）\n观战(参数1：2，参数2：WitnessId）", () =>
			{
				List<uint> list = ADFPLFACBEO();
				if (list.Count >= 1)
				{
					if (list.get_Item(0) == 1)
					{
						if (list.Count >= 2)
						{
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FitnessTreadmillGameManager.PDIIIKCIFBB(IHGPNMHCOND.PvE, list.get_Item(1));
						}
					}
					else if (list.get_Item(0) == 2 && list.Count >= 2)
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FitnessTreadmillGameManager.PDIIIKCIFBB(IHGPNMHCOND.Spectate, list.get_Item(1));
					}
				}
			})
		});
	}

	private void DGAJOICJOKN()
	{
		string cDPNNCGGAHJ = CDPNNCGGAHJ;
		HAOBABFAAEH.set_Item(cDPNNCGGAHJ, new List<ENACMPEEMNO>());
	}

	[CompilerGenerated]
	private void ENLNCDANBNL()
	{
		List<uint> list = ADFPLFACBEO();
		Singleton<FHBNACNALEO>.Instance.IHFMKAOBLLA(list.get_Item(0));
	}

	[CompilerGenerated]
	private void PIEIPBKGHIA()
	{
		List<uint> list = ADFPLFACBEO();
		if (list.Count < 1)
		{
			return;
		}
		if (list.get_Item(0) == 1)
		{
			if (list.Count >= 4)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.PDIIIKCIFBB(list.get_Item(1), list.get_Item(2), list.get_Item(3));
			}
		}
		else if (list.get_Item(0) == 2 && list.Count >= 2)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.DENABLGGLCK(list.get_Item(1));
		}
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		gameObject.SetActive(KGLHBNLBMMA);
	}

	[CompilerGenerated]
	private void KLGJHIIGIOD()
	{
		AFNAEDFAIAI.MMOKBKIKKDE = true;
		List<float> list = LMCLOFIOEJE();
		if (list.Count > 0)
		{
			AFNAEDFAIAI.PHJBGAHBAPM = list;
		}
	}

	private void ENCDPNEDGKE()
	{
		string iMJBMAGFNKF = IMJBMAGFNKF;
		HAOBABFAAEH.set_Item(iMJBMAGFNKF, new List<ENACMPEEMNO>());
	}

	private void MFEOODDJFFE(Action<uint> EKKHGACDHMG)
	{
		string[] array = _commandInputField.text.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		bool flag = false;
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (uint.TryParse(array2[i], out var result) && result != 0)
			{
				flag = true;
				EKKHGACDHMG(result);
			}
		}
		if (flag)
		{
			HOOKBNIDOGB();
		}
	}

	private bool LEKDMINDGEH()
	{
		if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB != null)
		{
			return MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameState != BFDJKEOOMLC.Finish;
		}
		return false;
	}

	[CompilerGenerated]
	private void LGDCIIOHEJH()
	{
		CAIFMLPJGHP();
	}

	[CompilerGenerated]
	private void KGOHEFJPNIG()
	{
		JFACEDNCMMG((uint id) =>
		{
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.enemySpawner.CONIHPBDBDB(id);
		});
	}

	private void HPFEGKNKAAD()
	{
		_typePanel.LPGHBBNLIFA(HAOBABFAAEH.Keys.ToList(), HLMDLCIKCFE);
	}

	[CompilerGenerated]
	private void LHBOGMNKFMF()
	{
		LENFAGFKLGO((MotorcycleGameManager i) =>
		{
			i.isShowInfoPanel = !i.isShowInfoPanel;
		});
	}

	private string[] MHGAOLGEPHH(params char[] FJOHFBDLKDH)
	{
		return _commandInputField.text.Split(FJOHFBDLKDH, StringSplitOptions.RemoveEmptyEntries);
	}

	[CompilerGenerated]
	private void LCIENMABKJB()
	{
		uint num = 1u;
		List<uint> list = ADFPLFACBEO();
		if (list.Count > 0)
		{
			num = list.get_Item(0);
		}
		LKPKEOCIFAI.AKFPNKIJMND.ForcePreLoadAll();
		foreach (LEHLFIHMDPK item in LKPKEOCIFAI.AKFPNKIJMND.GetList())
		{
			if (item.ICHENGEAMGJ != 0)
			{
				string text = $"SendItem@{item.CICBJAGANKJ}@{num}";
				ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<HGLGKEONNKK>(new HGLGKEONNKK
				{
					BJCJGFONDCH = text
				}, COGIFCPCMAD));
				ECNFMICNNBG.OKOHFEDGMEM(text);
			}
		}
	}

	private string FBKAGLMHCLJ()
	{
		return _commandInputField.text;
	}

	private void BOCAMLCKGJH()
	{
		HAOBABFAAEH.set_Item("班组攻坚战", new List<ENACMPEEMNO> { NLHJOONFKOM("班组攻坚战", "班组攻坚战", () =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildBattleGMDialog, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
		}) });
	}

	[CompilerGenerated]
	private void NJEFGMNDLPA()
	{
		CLLCGINKJEH.NDKGKPBLJDE = true;
		List<uint> list = ADFPLFACBEO();
		if (list.Count > 0)
		{
			CLLCGINKJEH.OMKOJPEJGDH = list;
		}
	}

	private void HLMDLCIKCFE(string PAPJDGEPNMB)
	{
		if (HAOBABFAAEH.TryGetValue(PAPJDGEPNMB, out var value))
		{
			if (PAPJDGEPNMB == IMJBMAGFNKF)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUniteGMDialog, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
				return;
			}
			if (PAPJDGEPNMB == IGKMAADDPOO)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIMythicGMDialog, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
				return;
			}
			if (PAPJDGEPNMB == CDPNNCGGAHJ)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossGMDialog, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
				return;
			}
			if (PAPJDGEPNMB == "班组攻坚战")
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildBattleGMDialog, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
				return;
			}
			_executorPanel.LPGHBBNLIFA(value);
			_executorPanel.FCHGPGONDMM(KGLHBNLBMMA: true);
		}
	}

	[CompilerGenerated]
	private void LBAGFBJNIHH()
	{
		AOIIOEGJAAK.OGOMMMIFJEI = ADFPLFACBEO();
	}

	private void OGBKIJHEBNO(int IKNIIJBFJOC)
	{
		if (IKNIIJBFJOC != -1000001)
		{
			Debug.LogError("<color=red>GM命令失败!!!</color>");
			PDOCNHDPILG.DLPJCGHFIBL("执行GM命令失败！");
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("执行" + _commandInputField.text + "命令！");
		}
	}

	[CompilerGenerated]
	private void IMDGAKLKFJK()
	{
		List<uint> list = ADFPLFACBEO();
		if (list.Count > 0)
		{
			LobbyHelper.welcomeTimelineDataId = list.get_Item(0);
		}
	}

	private void MFIDPMGIFPD()
	{
		string text = "空场景测试";
		HAOBABFAAEH.set_Item(text, new List<ENACMPEEMNO>
		{
			NLHJOONFKOM(text, "进入空场景", () =>
			{
				Singleton<FBMILMFLJFI>.Instance.OPDJJJAIAIL();
			}),
			NLHJOONFKOM(text, "退出空场景", () =>
			{
				Singleton<FBMILMFLJFI>.Instance.DCJOIPMFIJI();
			})
		});
	}

	[CompilerGenerated]
	private void GGLJPEHLGEM()
	{
		JFACEDNCMMG((uint id) =>
		{
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.JIOJFHNMHLF(id);
		});
	}

	[CompilerGenerated]
	private void NFIDPGFOBLF()
	{
		EFINPCAAKHG((TpsShootGameManager i) =>
		{
			i.player.atk = 99999999;
		});
	}

	private void BEODAPMJOJK()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_ = /*Error near IL_0002: Stack underflow*/>> 3;
		/*Error near IL_0002: Invalid branch target*/;
	}

	[CompilerGenerated]
	private void KJFKFBELMPJ()
	{
		List<uint> list = ADFPLFACBEO();
		if (list.Count > 0)
		{
			uint gLMHFKJLMDP = list.get_Item(0);
			Singleton<FHBNACNALEO>.Instance.DIBBAKLCAIN(gLMHFKJLMDP);
		}
	}

	private void MHFPMBOFBGN()
	{
		string key = "摩托小游戏";
		HAOBABFAAEH.set_Item(key, new List<ENACMPEEMNO>
		{
			GBMIGMOGEDM("显示信息面板", DBBGOJCHKHJ: false, () =>
			{
				LENFAGFKLGO((MotorcycleGameManager i) =>
				{
					i.isShowInfoPanel = !i.isShowInfoPanel;
				});
			}),
			GBMIGMOGEDM("立即完成关卡", DBBGOJCHKHJ: true, () =>
			{
				LENFAGFKLGO((MotorcycleGameManager i) =>
				{
					i.FOEBANLEGGM();
				});
			}),
			GBMIGMOGEDM("玩家高额攻击", DBBGOJCHKHJ: true, () =>
			{
				LENFAGFKLGO((MotorcycleGameManager i) =>
				{
					i.isPlayerMaxAtk = !i.isPlayerMaxAtk;
				});
			}),
			GBMIGMOGEDM("永久满奥义技能火力值", DBBGOJCHKHJ: true, () =>
			{
				LENFAGFKLGO((MotorcycleGameManager i) =>
				{
					i.isFirePowerFull = !i.isFirePowerFull;
				});
			})
		});
	}

	private ENACMPEEMNO GBMIGMOGEDM(string JNKJGPLPKNN, bool DBBGOJCHKHJ, Action EKKHGACDHMG)
	{
		IBNBNEHBHKI CS_0024_003C_003E8__locals7 = new IBNBNEHBHKI();
		CS_0024_003C_003E8__locals7.checkPlaying = DBBGOJCHKHJ;
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.action = EKKHGACDHMG;
		return new ENACMPEEMNO(0u, "摩托小游戏", JNKJGPLPKNN, "", () =>
		{
			if (!CS_0024_003C_003E8__locals7.checkPlaying || CS_0024_003C_003E8__locals7._003C_003E4__this.LEKDMINDGEH())
			{
				CS_0024_003C_003E8__locals7.action();
				CS_0024_003C_003E8__locals7._003C_003E4__this.HOOKBNIDOGB();
			}
		});
	}

	[CompilerGenerated]
	private void PGAAODPFEIF()
	{
		List<float> list = LMCLOFIOEJE();
		if (list.Count > 0)
		{
			AFNAEDFAIAI.AJNMNFHPCLH = list.get_Item(0);
		}
	}

	private void DIHNJMGIOFC()
	{
		HAOBABFAAEH.set_Item("自走棋", new List<ENACMPEEMNO>
		{
			NLHJOONFKOM("自走棋", "进入章节", () =>
			{
				if (uint.TryParse(_commandInputField.text, out var result))
				{
					Singleton<FBMILMFLJFI>.Instance.JMKPLJPJOLJ(result);
				}
			}),
			NLHJOONFKOM("自走棋", "直接进入关卡", () =>
			{
				OLGDKPPLLHG CS_0024_003C_003E8__locals4 = new OLGDKPPLLHG();
				if (uint.TryParse(_commandInputField.text, out CS_0024_003C_003E8__locals4.stageId))
				{
					CAHNNGEOBAG dataById = LKPKEOCIFAI.ENKCNDCCBJF.GetDataById(CS_0024_003C_003E8__locals4.stageId);
					if (dataById == null)
					{
						PDOCNHDPILG.DLPJCGHFIBL($"没有找到关卡数据: [{CS_0024_003C_003E8__locals4.stageId}]");
					}
					else
					{
						uint jBNLGMDCFFI = dataById.NLNIODAMACF;
						Singleton<CCIBFPNNJGO>.Instance.JMLOLCBJJBI(() =>
						{
							Singleton<CCIBFPNNJGO>.Instance.LNIKIOFCIKN(CS_0024_003C_003E8__locals4.stageId);
							Singleton<CCIBFPNNJGO>.Instance.HKDNOKPPHLM();
							Singleton<CCIBFPNNJGO>.Instance.JMLOLCBJJBI(null);
						});
						Singleton<FBMILMFLJFI>.Instance.JMKPLJPJOLJ(jBNLGMDCFFI);
					}
				}
			})
		});
	}

	[CompilerGenerated]
	private void NFNHKDGMAPO()
	{
		List<uint> list = ADFPLFACBEO();
		if (list.Count < 1)
		{
			return;
		}
		if (list.get_Item(0) == 1)
		{
			if (list.Count >= 2)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FitnessBenchGameManager.PDIIIKCIFBB(IHGPNMHCOND.PvE, list.get_Item(1));
			}
		}
		else if (list.get_Item(0) == 2 && list.Count >= 2)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FitnessBenchGameManager.PDIIIKCIFBB(IHGPNMHCOND.Spectate, list.get_Item(1));
		}
	}

	private void OJLGAOFDPAB()
	{
		HAOBABFAAEH.set_Item("角色Timeline测试", new List<ENACMPEEMNO> { NLHJOONFKOM("角色Timeline测试", "进入测试场景", () =>
		{
			Singleton<FBMILMFLJFI>.Instance.EJMBEIFCONF();
		}) });
	}

	[CompilerGenerated]
	private void EMLFFLCBGAI()
	{
		JFACEDNCMMG((uint id) =>
		{
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.LLKMDLBHLIO(id);
		});
	}

	private void NDDNAOKFJHG()
	{
		string iGKMAADDPOO = IGKMAADDPOO;
		HAOBABFAAEH.set_Item(iGKMAADDPOO, new List<ENACMPEEMNO>());
	}
}

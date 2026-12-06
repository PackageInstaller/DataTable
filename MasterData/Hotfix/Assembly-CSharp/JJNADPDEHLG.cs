using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using MiniGames.Chess;
using Sirenix.Utilities;

public class JJNADPDEHLG : KNENPGBDCJE, HPHNBPBDAKM
{
	[CompilerGenerated]
	private sealed class AODMIJKNEEK
	{
		public JJNADPDEHLG _003C_003E4__this;

		public string outstr;

		internal void OGKLIADDNFG(KeyValuePair<uint, uint> kvp)
		{
			outstr += $"\nKey: {kvp.Key}, Value: {kvp.Value}";
		}

		internal void GDOOLCEPIGL(FPBCEDOHOLD card, bool isSubCard)
		{
			MMHMPMJMHHN mMHMPMJMHHN = card.JKBFIAPPDKF;
			if ((mMHMPMJMHHN.MCEOMMDFAOD.Contains(7u) || mMHMPMJMHHN.MCEOMMDFAOD.Contains(3u)) && (mMHMPMJMHHN.BMFGKPOKFFP == 0 || (uint)card.DNKINNAGKKE == _003C_003E4__this.KFNJFGGPNCE.IMMJDDPMPDO) && (isSubCard || card.NLCEOGLCJCH != 3 || !((!(_003C_003E4__this.KFNJFGGPNCE?.INPCDELNIBI()?.NBGGHLPKICG?.Contains(card.BJHIGAPDGBP))) ?? true)) && card.AJIIKBKJPND())
			{
				card.PFECLLKDPBG();
				Singleton<IKLGPGLPCHM>.Instance.ILHAIILEEHF(card);
				List<uint> collection = (from e in mMHMPMJMHHN.LKGEBFIENKA.Split(',')
					select e.KBPCOLMMOPB()).ToList();
				_003C_003E4__this.GACCONJNLOH.AddRange(collection);
			}
		}

		public AODMIJKNEEK()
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

		internal unsafe void FBMOEMOIDOD(uint v)
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				_ = (byte)(*unchecked((double*)(nint)/*Error near IL_0003: Stack underflow*/));
				/*Error near IL_0004: Not a type handle*/;
			}
		}

		internal unsafe void PJINNPIMNMK(uint v)
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				_ = (byte)(*unchecked((double*)(nint)/*Error near IL_0003: Stack underflow*/));
				/*Error near IL_0004: Not a type handle*/;
			}
		}
	}

	public Dictionary<uint, uint> ABMEKHAHFNO = new Dictionary<uint, uint>();

	private HashSet<uint> IMHCKEJOOPM = new HashSet<uint>();

	private HashSet<uint> BKKCEFEKJDN = new HashSet<uint>();

	private List<uint> LALEBFNEBEM = new List<uint>();

	private List<uint> GACCONJNLOH = new List<uint>();

	public override void PPDFDNHBAIB()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(FAHAJLEKHAM.OnFunctionLevelUp, CCNADINKCBH);
	}

	public override void FAGHHFMMNLH()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(FAHAJLEKHAM.OnFunctionLevelUp, CCNADINKCBH);
	}

	public override void ALFEAOLLACP()
	{
		CCNADINKCBH();
	}

	public override void EPAEMFLAKDN()
	{
		ABMEKHAHFNO.Clear();
		IMHCKEJOOPM.Clear();
		BKKCEFEKJDN.Clear();
	}

	public void LGIBIAHONFE(uint CMIJCFHPPEM, List<uint> JNPKKNPHAOK, List<uint> EEKIPHJHNOP)
	{
		foreach (KeyValuePair<uint, uint> item in ABMEKHAHFNO)
		{
			AIDOIOPOLOD aIDOIOPOLOD = GOJFNEOAJLH(item.Key, item.Value);
			if (aIDOIOPOLOD != null && aIDOIOPOLOD.PAICNDDONKG == CMIJCFHPPEM)
			{
				if (aIDOIOPOLOD.JJDBINEHHEK != 0)
				{
					JNPKKNPHAOK.AddRange(aIDOIOPOLOD.PLDNADKNAIA);
				}
				EEKIPHJHNOP.AddRange(aIDOIOPOLOD.EEKIPHJHNOP);
			}
		}
	}

	private AIDOIOPOLOD GOJFNEOAJLH(uint NLNIODAMACF, uint JJDBINEHHEK)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.LIICHHLNFOP.GetDataById(NLNIODAMACF)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			foreach (uint item in repeatedField)
			{
				AIDOIOPOLOD dataById = LKPKEOCIFAI.FJHDBJPCAKL.GetDataById(item);
				if (dataById.JJDBINEHHEK == JJDBINEHHEK)
				{
					return dataById;
				}
			}
		}
		return null;
	}

	private unsafe void CCNADINKCBH(DNJBEJGCEKM DKMPBDOFJNA = null)
	{
		AODMIJKNEEK CS_0024_003C_003E8__locals10 = new AODMIJKNEEK();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		ABMEKHAHFNO.Clear();
		LHLOIAGEOLL lHLOIAGEOLL = Singleton<IKLGPGLPCHM>.Instance.MDNLDCOGPDD;
		if (lHLOIAGEOLL != null)
		{
			foreach (uint item in lHLOIAGEOLL.BJJKNIFBDJK)
			{
				KFFHFBDADEM dataById = LKPKEOCIFAI.GEJHFGBDAHK.GetDataById(item);
				if (dataById != null)
				{
					ABMEKHAHFNO.set_Item(dataById.LLKLNEIEIJE, 1u);
				}
			}
		}
		if (!string.IsNullOrEmpty(CCIBFPNNJGO.IAODALOHIHI.OLNCLMIIDAK))
		{
			string[] array = CCIBFPNNJGO.IAODALOHIHI.OLNCLMIIDAK.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(',');
				if (array2.Length >= 2 && uint.Parse(array2[1]) == 1)
				{
					ABMEKHAHFNO.set_Item(uint.Parse(array2[0]), 1u);
				}
			}
		}
		uint iMMJDDPMPDO = ((MIDCHPOCOAJ)AGFOOEIJDHF).IMMJDDPMPDO;
		foreach (uint item2 in ((MIDCHPOCOAJ)AGFOOEIJDHF).INPCDELNIBI().KNBHFLHNPHF)
		{
			LJBNAAILHEL dataById2 = LKPKEOCIFAI.ABOGJJCGCHP.GetDataById(item2);
			if (Singleton<IKLGPGLPCHM>.Instance.MPMCPDFJFCF(iMMJDDPMPDO, item2))
			{
				ABMEKHAHFNO.set_Item(dataById2.IKJKIJCIPIJ, 0u);
			}
		}
		ChessDebug ins = ChessDebug.ins;
		if ((object)ins != null && ins.DebugAliveIds.Contains(KFNJFGGPNCE.IMMJDDPMPDO))
		{
			foreach (uint debugFunctionId in ChessDebug.ins.DebugFunctionIds)
			{
				ABMEKHAHFNO.set_Item(debugFunctionId, 1u);
			}
		}
		foreach (KOHBNEOHIPJ.APDDHANMPEF value2 in HFDJAMHIMAA<KOHBNEOHIPJ>().GOAGGEKDGLB().Values)
		{
			foreach (uint item3 in value2.CMFKNPKNIGO().DHCGOHLGEHM)
			{
				ABMEKHAHFNO.set_Item(item3, Singleton<IKLGPGLPCHM>.Instance.MKKOCKCIPOO(iMMJDDPMPDO, item3));
			}
			ABMEKHAHFNO.set_Item(value2.CMFKNPKNIGO().IKJKIJCIPIJ, 0u);
		}
		BKKCEFEKJDN.Clear();
		foreach (KeyValuePair<uint, uint> item4 in ABMEKHAHFNO)
		{
			uint key = item4.Key;
			uint value = item4.Value;
			AIDOIOPOLOD aIDOIOPOLOD = GOJFNEOAJLH(key, value);
			if (aIDOIOPOLOD != null)
			{
				BKKCEFEKJDN.AddRange(aIDOIOPOLOD.EJPEBFLLLEB);
			}
			else if (value != 0)
			{
				LoggerHelper.Info($"缺少函数配置:{key}-{value}");
			}
		}
		GACCONJNLOH.Clear();
		List<FPBCEDOHOLD> list = Singleton<IKLGPGLPCHM>.Instance.CMCALDLFGIF(IFJEAGDBLID: true);
		list.Sort((FPBCEDOHOLD a, FPBCEDOHOLD b) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xE6*/;
		});
		foreach (FPBCEDOHOLD item5 in list)
		{
			CS_0024_003C_003E8__locals10.GDOOLCEPIGL(item5, isSubCard: false);
			foreach (FPBCEDOHOLD item6 in item5.FEBMOFCHEKK)
			{
				CS_0024_003C_003E8__locals10.GDOOLCEPIGL(item6, isSubCard: true);
			}
		}
		KOLKCGIIHIP kOLKCGIIHIP = HFDJAMHIMAA<KOLKCGIIHIP>();
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (uint item7 in IMHCKEJOOPM)
		{
			if (!BKKCEFEKJDN.Contains(item7))
			{
				kOLKCGIIHIP.PBGBGPNEIGL((int)item7);
				hashSet.Add(item7);
			}
		}
		foreach (uint item8 in hashSet)
		{
			IMHCKEJOOPM.Remove(item8);
		}
		foreach (uint item9 in BKKCEFEKJDN)
		{
			if (!IMHCKEJOOPM.Contains(item9))
			{
				kOLKCGIIHIP.MGENFCLAJHM((int)item9, (MIDCHPOCOAJ)AGFOOEIJDHF);
				IMHCKEJOOPM.Add(item9);
			}
		}
		CS_0024_003C_003E8__locals10.outstr = "";
		ABMEKHAHFNO.ToList().ForEach((KeyValuePair<uint, uint> kvp) =>
		{
			CS_0024_003C_003E8__locals10.outstr += $"\nKey: {kvp.Key}, Value: {kvp.Value}";
		});
		LoggerHelper.Info(IIHMKDNGOAA.name + "函数刷新:" + CS_0024_003C_003E8__locals10.outstr);
		CS_0024_003C_003E8__locals10.outstr = "";
		checked
		{
			IMHCKEJOOPM.ToList().ForEach((uint v) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (byte)(*unchecked((double*)(nint)/*Error near IL_0003: Stack underflow*/));
				/*Error near IL_0004: Not a type handle*/;
			});
			LoggerHelper.Info(IIHMKDNGOAA.name + "函数提供buff:" + CS_0024_003C_003E8__locals10.outstr);
		}
		foreach (uint item10 in LALEBFNEBEM)
		{
			kOLKCGIIHIP.PBGBGPNEIGL((int)item10);
		}
		LALEBFNEBEM.Clear();
		foreach (uint item11 in GACCONJNLOH)
		{
			kOLKCGIIHIP.MGENFCLAJHM((int)item11, (MIDCHPOCOAJ)AGFOOEIJDHF);
			LALEBFNEBEM.Add(item11);
		}
		CS_0024_003C_003E8__locals10.outstr = "";
		checked
		{
			LALEBFNEBEM.ToList().ForEach((uint v) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (byte)(*unchecked((double*)(nint)/*Error near IL_0003: Stack underflow*/));
				/*Error near IL_0004: Not a type handle*/;
			});
			LoggerHelper.Info(IIHMKDNGOAA.name + "卡牌提供buff:" + CS_0024_003C_003E8__locals10.outstr);
		}
	}
}

using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using MiniGames.Chess;
using Sirenix.Utilities;

public class OMLOAEKHLEJ : KNENPGBDCJE, HPHNBPBDAKM
{
	[CompilerGenerated]
	private sealed class ADNNMGPMBGN
	{
		public string outstr;

		public ADNNMGPMBGN()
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

		internal void DCCPKBCALNB(KeyValuePair<uint, uint> kvp)
		{
			outstr += $"\nKey: {kvp.Key}, Value: {kvp.Value}";
		}

		internal void JPHABJHEMFE(uint v)
		{
			outstr += $"\nKey: {v}";
		}
	}

	public Dictionary<uint, uint> ABMEKHAHFNO = new Dictionary<uint, uint>();

	private HashSet<uint> IMHCKEJOOPM = new HashSet<uint>();

	private HashSet<uint> BKKCEFEKJDN = new HashSet<uint>();

	public override void PPDFDNHBAIB()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(FAHAJLEKHAM.OnFunctionLevelUp, CCNADINKCBH);
	}

	private AIDOIOPOLOD GOJFNEOAJLH(uint NLNIODAMACF, uint JJDBINEHHEK)
	{
		foreach (uint item in LKPKEOCIFAI.LIICHHLNFOP.GetDataById(NLNIODAMACF).BJHIGAPDGBP)
		{
			AIDOIOPOLOD dataById = LKPKEOCIFAI.FJHDBJPCAKL.GetDataById(item);
			if (dataById.JJDBINEHHEK == JJDBINEHHEK)
			{
				return dataById;
			}
		}
		return null;
	}

	public override void EPAEMFLAKDN()
	{
		ABMEKHAHFNO.Clear();
		IMHCKEJOOPM.Clear();
		BKKCEFEKJDN.Clear();
	}

	public override void ALFEAOLLACP()
	{
		CCNADINKCBH();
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

	private void CCNADINKCBH(DNJBEJGCEKM DKMPBDOFJNA = null)
	{
		ADNNMGPMBGN CS_0024_003C_003E8__locals6 = new ADNNMGPMBGN();
		ABMEKHAHFNO.Clear();
		if (!string.IsNullOrEmpty(CCIBFPNNJGO.IAODALOHIHI.OLNCLMIIDAK))
		{
			string[] array = CCIBFPNNJGO.IAODALOHIHI.OLNCLMIIDAK.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(',');
				if (array2.Length >= 2 && uint.Parse(array2[1]) == 2)
				{
					ABMEKHAHFNO.set_Item(uint.Parse(array2[0]), 1u);
				}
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
		BKKCEFEKJDN.Clear();
		foreach (KeyValuePair<uint, uint> item in ABMEKHAHFNO)
		{
			uint key = item.Key;
			uint value = item.Value;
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
		KOLKCGIIHIP kOLKCGIIHIP = HFDJAMHIMAA<KOLKCGIIHIP>();
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (uint item2 in IMHCKEJOOPM)
		{
			if (!BKKCEFEKJDN.Contains(item2))
			{
				kOLKCGIIHIP.PBGBGPNEIGL((int)item2);
				hashSet.Add(item2);
			}
		}
		foreach (uint item3 in hashSet)
		{
			IMHCKEJOOPM.Remove(item3);
		}
		foreach (uint item4 in BKKCEFEKJDN)
		{
			if (!IMHCKEJOOPM.Contains(item4))
			{
				kOLKCGIIHIP.MGENFCLAJHM((int)item4, (MIDCHPOCOAJ)AGFOOEIJDHF);
				IMHCKEJOOPM.Add(item4);
			}
		}
		CS_0024_003C_003E8__locals6.outstr = "";
		ABMEKHAHFNO.ToList().ForEach((KeyValuePair<uint, uint> kvp) =>
		{
			CS_0024_003C_003E8__locals6.outstr += $"\nKey: {kvp.Key}, Value: {kvp.Value}";
		});
		LoggerHelper.Info(IIHMKDNGOAA.name + "函数刷新:" + CS_0024_003C_003E8__locals6.outstr);
		CS_0024_003C_003E8__locals6.outstr = "";
		IMHCKEJOOPM.ToList().ForEach((uint v) =>
		{
			CS_0024_003C_003E8__locals6.outstr += $"\nKey: {v}";
		});
		LoggerHelper.Info(IIHMKDNGOAA.name + "函数提供buff:" + CS_0024_003C_003E8__locals6.outstr);
	}

	public override void FAGHHFMMNLH()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(FAHAJLEKHAM.OnFunctionLevelUp, CCNADINKCBH);
	}
}

using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;

public class NLDFLJBAJGF : Singleton<NLDFLJBAJGF>
{
	private Dictionary<uint, int> AIFBMGNFOKP = new Dictionary<uint, int>();

	private Dictionary<uint, int> ICPIINMLLCE = new Dictionary<uint, int>();

	private int KIGLDEJKAEC;

	public bool MDGAMBBAKAG(List<uint> EGEPAPIPAOE, bool DOOFHBMLODO = true)
	{
		int num = (int)((!DOOFHBMLODO) ? 1 : LKPKEOCIFAI.FNDKCHDODEH.DAAFICOGIBK);
		bool result = true;
		KIGLDEJKAEC = 0;
		uint num2 = Singleton<AccountNetCmdHandler>.Instance.LDNANNBGLLI();
		AIFBMGNFOKP.Clear();
		ICPIINMLLCE.Clear();
		foreach (uint item in EGEPAPIPAOE)
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(item);
			if (eOICOPLMKAL == null)
			{
				continue;
			}
			FEJPFCACMMI dataById = LKPKEOCIFAI.BGHJFEJJFNB.GetDataById(eOICOPLMKAL.OKPIFHHGFAN);
			if (dataById == null || dataById.IDLBBPIBMEO)
			{
				continue;
			}
			if (AIFBMGNFOKP.TryGetValue(dataById.IHCHOJFOAAJ, out var value))
			{
				AIFBMGNFOKP.set_Item(dataById.IHCHOJFOAAJ, value + num);
			}
			else
			{
				AIFBMGNFOKP.set_Item(dataById.IHCHOJFOAAJ, num);
			}
			List<FEJPFCACMMI> list = LKPKEOCIFAI.BGHJFEJJFNB.GetList();
			if (num2 != 2 || Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(dataById.IHCHOJFOAAJ, MDNIILLFDAD: false, 0L) >= AIFBMGNFOKP.get_Item(dataById.IHCHOJFOAAJ))
			{
				continue;
			}
			foreach (FEJPFCACMMI item2 in list)
			{
				if (dataById.NLCEOGLCJCH == item2.PAPJDGEPNMB && item2.IDLBBPIBMEO)
				{
					KIGLDEJKAEC++;
					Singleton<DPOMKBCAHFP>.Instance.OJEFNGMKHEJ(item, item2.IHCHOJFOAAJ, MJMFAEOICGB);
				}
			}
			if (KIGLDEJKAEC > 0)
			{
				result = false;
			}
		}
		if (num2 == 2)
		{
			return result;
		}
		int num3 = 0;
		foreach (KeyValuePair<uint, int> item3 in AIFBMGNFOKP)
		{
			int num4 = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(item3.Key, MDNIILLFDAD: false, 0L);
			if (num4 < item3.Value)
			{
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item3.Key);
				KHLHEMECDPM dataById2 = LKPKEOCIFAI.GFPDNAOJING.GetDataById(oIJFLKHENML.CGAJBPEBJML);
				num3 += (int)(dataById2.IAFBGHFNOMM * 10) * (item3.Value - num4);
				ICPIINMLLCE.Add(item3.Key, item3.Value - num4);
			}
		}
		if (num2 == 0)
		{
			if (Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(2u, MDNIILLFDAD: false, 0L) < num3)
			{
				KOOODOBOGBA.OFPKOLFGBEM ePCAPMFKLCA = (DOOFHBMLODO ? KOOODOBOGBA.OFPKOLFGBEM.Default : KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				object[] lCHDHKPOFMB = new object[2] { EGEPAPIPAOE, DOOFHBMLODO };
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.SupplyDialogPanel, lCHDHKPOFMB, 0u, ePCAPMFKLCA);
				result = false;
			}
			else
			{
				foreach (KeyValuePair<uint, int> item4 in ICPIINMLLCE)
				{
					KIGLDEJKAEC++;
					OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(item4.Key);
					if (oIJFLKHENML2 != null)
					{
						Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(oIJFLKHENML2.CGAJBPEBJML, (ushort)(item4.Value * 10), KLOMACNFILM);
					}
				}
				if (KIGLDEJKAEC > 0)
				{
					result = false;
				}
			}
		}
		if (num2 == 1 && ICPIINMLLCE.Count > 0)
		{
			object[] lCHDHKPOFMB2 = new object[2] { EGEPAPIPAOE, DOOFHBMLODO };
			KOOODOBOGBA.OFPKOLFGBEM ePCAPMFKLCA2 = (DOOFHBMLODO ? KOOODOBOGBA.OFPKOLFGBEM.Default : KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.SupplyDialogPanel, lCHDHKPOFMB2, 0u, ePCAPMFKLCA2);
			result = false;
		}
		return result;
	}

	public void MJMFAEOICGB(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			KIGLDEJKAEC--;
			if (KIGLDEJKAEC == 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903226));
				Singleton<MessageSystemEx>.Instance.SendMessage(101130u, this);
			}
		}
	}

	public void KLOMACNFILM(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			KIGLDEJKAEC--;
			if (KIGLDEJKAEC == 0)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(101130u, this);
			}
		}
	}

	public bool FOHBNBEGNAG(RepeatedField<uint> EGEPAPIPAOE)
	{
		return MDGAMBBAKAG(EGEPAPIPAOE.ToList());
	}
}

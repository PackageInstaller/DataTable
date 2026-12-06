using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public static class DGCMMKNMKAJ
{
	private static readonly Dictionary<int, int> FDGGALLHGKM = new Dictionary<int, int>();

	private static readonly Dictionary<int, int> LFCFCPGANAJ = new Dictionary<int, int>();

	private static readonly Dictionary<int, int> NBLFJCJIEOJ = new Dictionary<int, int>();

	private static readonly Dictionary<int, int> OPGPBMMMBNF = new Dictionary<int, int>();

	private static readonly Dictionary<int, int> FLBGAHHFANN = new Dictionary<int, int>();

	private static readonly Dictionary<int, int> HGCBMLLIPID = new Dictionary<int, int>();

	private static readonly Dictionary<int, int> NDMHICOACKP = new Dictionary<int, int>();

	private static readonly Dictionary<int, int> CDOLOFKAHIM = new Dictionary<int, int>();

	public static void OLBIIIPNHLJ(Dictionary<int, int> HHINBKJGCDE, Dictionary<int, int> PHMFOMNFNOD, bool JHCNPDJBJLA = false, bool AJKFHCPKDPE = false)
	{
		PHMFOMNFNOD.Clear();
		foreach (KeyValuePair<int, int> item in HHINBKJGCDE)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item.Key);
			if (oIJFLKHENML != null && !HOLGPNNHKCD(oIJFLKHENML, JHCNPDJBJLA))
			{
				PHMFOMNFNOD.set_Item(item.Key, item.Value);
			}
		}
		FDGGALLHGKM.Clear();
		foreach (KeyValuePair<int, int> item2 in HHINBKJGCDE)
		{
			OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(item2.Key);
			if (oIJFLKHENML2 == null || !HOLGPNNHKCD(oIJFLKHENML2, JHCNPDJBJLA) || oIJFLKHENML2.FJOHFBDLKDH.Count <= 0)
			{
				continue;
			}
			ECLEKHEMIDB dataById = LKPKEOCIFAI.CBMCJNAHDEL.GetDataById(oIJFLKHENML2.FJOHFBDLKDH[0]);
			if (dataById == null)
			{
				continue;
			}
			LFCFCPGANAJ.Clear();
			for (int i = 0; i < dataById.FJOHFBDLKDH.Count; i++)
			{
				string[] array = dataById.FJOHFBDLKDH[i].Split(':');
				int num = int.Parse(array[0]);
				OIJFLKHENML oIJFLKHENML3 = HOMJKCMHFCE.OMFPOKKFHHO(num);
				if (oIJFLKHENML3 == null || oIJFLKHENML3.PAPJDGEPNMB == LGKMAACCKOO.DropPackage.GetHashCode())
				{
					continue;
				}
				DDEFKNEELJK dataById2 = LKPKEOCIFAI.LBNNIDEPGFK.GetDataById(item2.Key, ignoreEmpty: true);
				int key = oIJFLKHENML3.PAPJDGEPNMB;
				if (dataById2 == null && !LFCFCPGANAJ.ContainsKey(key))
				{
					LFCFCPGANAJ.set_Item(key, 1);
					int num2 = int.Parse(array[1]) * item2.Value;
					if (FDGGALLHGKM.ContainsKey(num))
					{
						FDGGALLHGKM.get_Item(num) += num2;
					}
					else
					{
						FDGGALLHGKM.set_Item(num, num2);
					}
				}
			}
		}
		foreach (KeyValuePair<int, int> item3 in FDGGALLHGKM)
		{
			if (PHMFOMNFNOD.ContainsKey(item3.Key))
			{
				if (AJKFHCPKDPE)
				{
					PHMFOMNFNOD.set_Item(item3.Key, Mathf.Max(PHMFOMNFNOD.get_Item(item3.Key), item3.Value));
				}
				else
				{
					PHMFOMNFNOD.get_Item(item3.Key) += item3.Value;
				}
			}
			else
			{
				PHMFOMNFNOD.set_Item(item3.Key, item3.Value);
			}
		}
	}

	private static bool HOLGPNNHKCD(OIJFLKHENML OEDJAIAEONJ, bool JHCNPDJBJLA)
	{
		if (OEDJAIAEONJ.PAPJDGEPNMB != LGKMAACCKOO.DropPackage.GetHashCode())
		{
			if (OEDJAIAEONJ.PAPJDGEPNMB == LGKMAACCKOO.Random.GetHashCode())
			{
				return !JHCNPDJBJLA;
			}
			return false;
		}
		return true;
	}

	public static bool HHKPMDHFNCA(Dictionary<int, int> PHMFOMNFNOD, Dictionary<int, int> KFEIIHIONBF = null, int NFMBIILEIPF = 0, bool AJKFHCPKDPE = false)
	{
		KFEIIHIONBF?.Clear();
		NBLFJCJIEOJ.Clear();
		bool result = false;
		foreach (KeyValuePair<int, int> item in PHMFOMNFNOD)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item.Key);
			if (oIJFLKHENML == null)
			{
				continue;
			}
			int num = oIJFLKHENML.PAPJDGEPNMB;
			int num2 = (int)PLNOKHGIEKN.DHHGAJOIBII((uint)item.Key);
			if (num2 <= 0)
			{
				continue;
			}
			GPJHOIEDJGH dataById = LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(num);
			int num3 = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB((uint)item.Key, MDNIILLFDAD: true, 0L);
			if (num == LGKMAACCKOO.GunWeapon.GetHashCode())
			{
				num3 = Singleton<KOBBPNOHLFJ>.Instance.EMGAKHHAMOA().Count;
			}
			else if (num == LGKMAACCKOO.WeaponPart.GetHashCode())
			{
				num3 = Singleton<IDIKFEAIMIJ>.Instance.MJFCICCOCEB().Count;
			}
			if (dataById.HIOLAOAHEHF == 0)
			{
				if (!NBLFJCJIEOJ.ContainsKey(num))
				{
					NBLFJCJIEOJ.set_Item(num, item.Value);
				}
				else if (AJKFHCPKDPE)
				{
					NBLFJCJIEOJ.set_Item(num, Mathf.Max(NBLFJCJIEOJ.get_Item(num), item.Value));
				}
				else
				{
					NBLFJCJIEOJ.get_Item(num) += item.Value;
				}
			}
			int num4 = ((dataById.HIOLAOAHEHF == 1) ? item.Value : NBLFJCJIEOJ.get_Item(num));
			if (num == LGKMAACCKOO.LobbyFurnitureDiy.GetHashCode())
			{
				GPJHOIEDJGH dataById2 = LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(num, ignoreEmpty: true);
				if (dataById2 != null)
				{
					num2 = (int)dataById2.GPOMDCDLLJJ;
				}
			}
			int num5 = num3 + num4 + NFMBIILEIPF - num2;
			if (num5 > 0)
			{
				if (KFEIIHIONBF == null)
				{
					return true;
				}
				KFEIIHIONBF.set_Item(item.Key, num5);
				result = true;
			}
		}
		return result;
	}

	public static int LJLAHEPIBAH(Dictionary<int, int> PEIOIDMFDOO, uint KOKKEMABOMA, int EEJLKGKJBAE, Dictionary<int, int> KFEIIHIONBF = null)
	{
		if (EEJLKGKJBAE <= 0)
		{
			return 0;
		}
		if (KFEIIHIONBF == null)
		{
			KFEIIHIONBF = HGCBMLLIPID;
		}
		OPGPBMMMBNF.Clear();
		if (PEIOIDMFDOO != null)
		{
			foreach (KeyValuePair<int, int> item in PEIOIDMFDOO)
			{
				OPGPBMMMBNF.set_Item(item.Key, item.Value);
			}
		}
		OPGPBMMMBNF.set_Item((int)KOKKEMABOMA, EEJLKGKJBAE);
		FLBGAHHFANN.Clear();
		OLBIIIPNHLJ(OPGPBMMMBNF, FLBGAHHFANN);
		KFEIIHIONBF.Clear();
		if (!HHKPMDHFNCA(FLBGAHHFANN, KFEIIHIONBF))
		{
			return EEJLKGKJBAE;
		}
		NDMHICOACKP.Clear();
		NDMHICOACKP.set_Item((int)KOKKEMABOMA, 1);
		CDOLOFKAHIM.Clear();
		OLBIIIPNHLJ(NDMHICOACKP, CDOLOFKAHIM);
		int num = 0;
		foreach (KeyValuePair<int, int> item2 in KFEIIHIONBF)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item2.Key);
			if (oIJFLKHENML == null)
			{
				continue;
			}
			int num2;
			if (LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(oIJFLKHENML.PAPJDGEPNMB).HIOLAOAHEHF == 1)
			{
				num2 = (CDOLOFKAHIM.TryGetValue(item2.Key, out var value) ? value : 0);
			}
			else
			{
				num2 = 0;
				foreach (KeyValuePair<int, int> item3 in CDOLOFKAHIM)
				{
					OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(item3.Key);
					if (oIJFLKHENML2 != null && oIJFLKHENML2.PAPJDGEPNMB == oIJFLKHENML.PAPJDGEPNMB)
					{
						num2 += item3.Value;
					}
				}
			}
			if (num2 <= 0)
			{
				return 0;
			}
			num = Mathf.Max(num, Mathf.CeilToInt((float)item2.Value / (float)num2));
		}
		return EEJLKGKJBAE - num;
	}

	public static void HJOBBOLOEPK(Dictionary<uint, uint> FJCKKPPFOEF, int BHDGIDIOFID)
	{
		if (FJCKKPPFOEF == null || FJCKKPPFOEF.Count == 0)
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (uint item in new List<uint>(FJCKKPPFOEF.Keys))
		{
			if (HOMJKCMHFCE.OMFPOKKFHHO(item) == null)
			{
				FJCKKPPFOEF.Remove(item);
				continue;
			}
			int num = LJLAHEPIBAH(dictionary, item, (int)FJCKKPPFOEF.get_Item(item));
			if (num <= 0)
			{
				FJCKKPPFOEF.Remove(item);
				continue;
			}
			FJCKKPPFOEF.set_Item(item, (uint)num);
			dictionary.set_Item((int)item, num);
		}
		long num2 = 0L;
		foreach (KeyValuePair<uint, uint> item2 in FJCKKPPFOEF)
		{
			num2 += item2.Value;
		}
		long num3 = num2 - BHDGIDIOFID;
		if (num3 <= 0)
		{
			return;
		}
		foreach (uint item3 in new List<uint>(FJCKKPPFOEF.Keys))
		{
			if (num3 <= 0)
			{
				break;
			}
			long num4 = Math.Min(FJCKKPPFOEF.get_Item(item3), num3);
			long num5 = FJCKKPPFOEF.get_Item(item3) - num4;
			num3 -= num4;
			if (num5 <= 0)
			{
				FJCKKPPFOEF.Remove(item3);
			}
			else
			{
				FJCKKPPFOEF.set_Item(item3, (uint)num5);
			}
		}
	}
}

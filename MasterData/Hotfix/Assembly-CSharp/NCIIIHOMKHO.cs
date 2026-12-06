using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class NCIIIHOMKHO
{
	private ONKDMFNPBJA ONKDMFNPBJA = new ONKDMFNPBJA();

	private Dictionary<long, List<IKAHHEBGKBG>> BEHJPEFHHBA = new Dictionary<long, List<IKAHHEBGKBG>>();

	private static Dictionary<GameObject, int> LNPNBIKEJJF = new Dictionary<GameObject, int>();

	private void NOPMLGAEGOI(IKAHHEBGKBG LFHPADGKHDE, bool HBBIHLOGEDB = false)
	{
		if (LFHPADGKHDE is DLPDBBAEHIC dLPDBBAEHIC)
		{
			foreach (GameObject item in dLPDBBAEHIC.PLJKOLLJAPP)
			{
				MOKJLIEFAHB(item);
			}
		}
		LFHPADGKHDE?.GCOIBHGFMOC(HBBIHLOGEDB);
	}

	public void NHOCDCDGGPI(int JDIOPLGDMBD, FEAOJHGABFL PLKKMOJMPPO)
	{
		if (!BEHJPEFHHBA.TryGetValue(PLKKMOJMPPO.GPNEDNDNELJ, out var value))
		{
			return;
		}
		for (int num = value.Count - 1; num >= 0; num--)
		{
			if (value.get_Item(num).FOJAPDMNOAP == JDIOPLGDMBD)
			{
				NOPMLGAEGOI(value.get_Item(num));
				value.RemoveAt(num);
			}
		}
	}

	public void LPGHBBNLIFA()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(708u, GIPFGMJFIOC);
	}

	public void GIPFGMJFIOC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		long key = (long)IHIJNGMLPPK.PGLIFEADPLM;
		if (!BEHJPEFHHBA.TryGetValue(key, out var value))
		{
			return;
		}
		foreach (IKAHHEBGKBG item in value)
		{
			if (item is DLPDBBAEHIC)
			{
				item.FHLHFDAOHPE();
			}
		}
	}

	public void GCOIBHGFMOC()
	{
		foreach (KeyValuePair<long, List<IKAHHEBGKBG>> item in BEHJPEFHHBA)
		{
			foreach (IKAHHEBGKBG item2 in item.Value)
			{
				NOPMLGAEGOI(item2, HBBIHLOGEDB: true);
			}
		}
		BEHJPEFHHBA.Clear();
		ONKDMFNPBJA.NIJCKENBIHJ();
		Singleton<MessageSystemEx>.Instance.RemoveListener(708u, GIPFGMJFIOC);
	}

	public void BGDKKBNMCFD(long MGCHOMNCHKJ, bool KGLHBNLBMMA)
	{
		if (!BEHJPEFHHBA.TryGetValue(MGCHOMNCHKJ, out var value))
		{
			return;
		}
		foreach (IKAHHEBGKBG item in value)
		{
			if (item.MBGAGEAOCBB == MHLDCAEMOMJ.Common)
			{
				item?.MMNMNCIDEPN(KGLHBNLBMMA);
			}
		}
	}

	public void MDMHEPHHKKG()
	{
		foreach (KeyValuePair<long, List<IKAHHEBGKBG>> item in BEHJPEFHHBA)
		{
			foreach (IKAHHEBGKBG item2 in item.Value)
			{
				NOPMLGAEGOI(item2);
			}
		}
		BEHJPEFHHBA.Clear();
	}

	public int BKKGOGKJHKD(GameObject BPNAMLNEDMJ)
	{
		if (!LNPNBIKEJJF.ContainsKey(BPNAMLNEDMJ))
		{
			return 0;
		}
		return LNPNBIKEJJF.get_Item(BPNAMLNEDMJ);
	}

	private void MOKJLIEFAHB(GameObject BPNAMLNEDMJ)
	{
		if (LNPNBIKEJJF.ContainsKey(BPNAMLNEDMJ))
		{
			LNPNBIKEJJF.get_Item(BPNAMLNEDMJ)--;
			if (LNPNBIKEJJF.get_Item(BPNAMLNEDMJ) <= 0)
			{
				LNPNBIKEJJF.Remove(BPNAMLNEDMJ);
			}
		}
	}

	public void MMJCKFPDIDC(string CNKOAEJPMDJ, GameObject DHFDLIIJLKP)
	{
		ONKDMFNPBJA.EDLJJHODPGI(CNKOAEJPMDJ, DHFDLIIJLKP);
	}

	private void OKBBPGEBPJF(GameObject BPNAMLNEDMJ)
	{
		if (LNPNBIKEJJF.ContainsKey(BPNAMLNEDMJ))
		{
			LNPNBIKEJJF.get_Item(BPNAMLNEDMJ)++;
		}
		else
		{
			LNPNBIKEJJF.Add(BPNAMLNEDMJ, 1);
		}
	}

	public void ADHIOFHCBHE(int JDIOPLGDMBD, FEAOJHGABFL PLKKMOJMPPO, string EMCLMENIIEK)
	{
		IKAHHEBGKBG iKAHHEBGKBG = null;
		string[] array = EMCLMENIIEK.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(FOLNGIKNDAM.BBGAPLBKDPF);
			if (int.TryParse(array2[0], out var result))
			{
				if (array2.Length < 2)
				{
					NKPCJIMOOLG.HCACLDKOOCC("ExtraResource 配置错误 {buffId}");
					continue;
				}
				string text = array2[1];
				switch (result)
				{
				case 1:
				{
					string[] array5 = text.Split(FOLNGIKNDAM.CKOIMEADDLI);
					GameObject gameObject2 = ONKDMFNPBJA.EEHDNOKMDPB(text);
					if (gameObject2 == null)
					{
						gameObject2 = Singleton<JIHMNDGPNMF>.Instance.HKDEHNOOPNI(array5[0], array5[1]);
					}
					Vector3 mKEMAJFGGCH = EKBFOPPDICH.KICGFNFLBHF(array2[2]);
					iKAHHEBGKBG = new HDCFIFFIELP(PLKKMOJMPPO, JDIOPLGDMBD, gameObject2, text, mKEMAJFGGCH);
					break;
				}
				case 2:
				case 3:
				{
					string[] array3 = text.Split(FOLNGIKNDAM.DLOCGCPIOLD);
					List<GameObject> list = new List<GameObject>();
					string[] array4 = array3;
					foreach (string aHEIGFLMOBP in array4)
					{
						GameObject gameObject = PLKKMOJMPPO.AEMIODFJKKJ.FJLJHJKBIBM(aHEIGFLMOBP)?.gameObject;
						if (gameObject != null)
						{
							OKBBPGEBPJF(gameObject);
							list.Add(gameObject);
						}
					}
					iKAHHEBGKBG = new DLPDBBAEHIC(PLKKMOJMPPO, JDIOPLGDMBD, list, (PLKKMOJMPPO.HPMLIOLJFFH == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB) ? KBEBLHEANKM.HFBHJCMDEBI : KBEBLHEANKM.EKCHDEJJGGA, result == 2);
					break;
				}
				}
			}
			if (iKAHHEBGKBG != null)
			{
				if (!BEHJPEFHHBA.ContainsKey(PLKKMOJMPPO.GPNEDNDNELJ))
				{
					BEHJPEFHHBA.set_Item(PLKKMOJMPPO.GPNEDNDNELJ, new List<IKAHHEBGKBG>());
				}
				BEHJPEFHHBA.get_Item(PLKKMOJMPPO.GPNEDNDNELJ).Add(iKAHHEBGKBG);
			}
		}
	}
}

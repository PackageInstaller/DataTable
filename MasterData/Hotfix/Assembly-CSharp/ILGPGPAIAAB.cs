using System.Collections.Generic;
using Spine;
using UnityEngine;

public class ILGPGPAIAAB : EMBKIAGLPHN
{
	private enum OOCEBNDGDPD
	{
		None,
		Idle_Down,
		Idle_Upper,
		Run_Down,
		Run_Upper,
		End
	}

	private OOCEBNDGDPD NLIOFANCMLP;

	private List<TrackEntry> NFEIAILHAPD = new List<TrackEntry>();

	private Dictionary<OOCEBNDGDPD, List<string>> AMCMHBBGNKO = new Dictionary<OOCEBNDGDPD, List<string>>();

	private bool AADOBNNOGAE(OOCEBNDGDPD JHJPKOLCGKN, OOCEBNDGDPD BHLKPLOMHKP)
	{
		switch (JHJPKOLCGKN)
		{
		case OOCEBNDGDPD.Idle_Down:
		case OOCEBNDGDPD.Idle_Upper:
			if (BHLKPLOMHKP != OOCEBNDGDPD.Idle_Down)
			{
				return BHLKPLOMHKP != OOCEBNDGDPD.Idle_Upper;
			}
			return false;
		case OOCEBNDGDPD.Run_Down:
		case OOCEBNDGDPD.Run_Upper:
			if (BHLKPLOMHKP != OOCEBNDGDPD.Run_Down)
			{
				return BHLKPLOMHKP != OOCEBNDGDPD.Run_Upper;
			}
			return false;
		default:
			return true;
		}
	}

	private void CBNGLNMIBLC(OOCEBNDGDPD JHJPKOLCGKN)
	{
		if (NLIOFANCMLP == JHJPKOLCGKN)
		{
			return;
		}
		OOCEBNDGDPD nLIOFANCMLP = NLIOFANCMLP;
		NLIOFANCMLP = JHJPKOLCGKN;
		if (!AMCMHBBGNKO.TryGetValue(JHJPKOLCGKN, out var value))
		{
			return;
		}
		NFEIAILHAPD.Clear();
		bool flag = AADOBNNOGAE(JHJPKOLCGKN, nLIOFANCMLP);
		for (int i = 0; i < ICJPJCKAPAE.Count; i++)
		{
			GFSpine gFSpine = ICJPJCKAPAE.get_Item(i);
			string lFGOCJJOAIB = value.get_Item(i << 1);
			string text = value.get_Item((i << 1) | 1);
			if (text.Length != 0)
			{
				gFSpine.KNGLGBNKODF.SetToSetupPose();
				gFSpine.PGDLEPENCMN.ClearTracks();
				gFSpine.PADJHECFOCO(lFGOCJJOAIB, EIJJJNEBLLN: true);
				TrackEntry item = gFSpine.PADJHECFOCO(1, text, EIJJJNEBLLN: true);
				NFEIAILHAPD.Add(item);
			}
			else if (flag)
			{
				gFSpine.KNGLGBNKODF.SetToSetupPose();
				gFSpine.PGDLEPENCMN.ClearTracks();
				gFSpine.PADJHECFOCO(lFGOCJJOAIB, EIJJJNEBLLN: true);
			}
		}
	}

	private void IHJGHFIPALP(OOCEBNDGDPD NLIOFANCMLP)
	{
		List<string> list = new List<string>();
		AMCMHBBGNKO.Add(NLIOFANCMLP, list);
		switch (NLIOFANCMLP)
		{
		case OOCEBNDGDPD.Idle_Down:
		{
			for (int l = 0; l < ICJPJCKAPAE.Count; l++)
			{
				list.Add($"Idle_Middle_L{l + 1}");
				string text4 = $"Idle_Down_L{l + 1}";
				if (ICJPJCKAPAE.get_Item(l).KNGLGBNKODF.Data.FindAnimation(text4) != null)
				{
					list.Add(text4);
				}
				else
				{
					list.Add("");
				}
			}
			break;
		}
		case OOCEBNDGDPD.Idle_Upper:
		{
			for (int j = 0; j < ICJPJCKAPAE.Count; j++)
			{
				list.Add($"Idle_Middle_L{j + 1}");
				string text2 = $"Idle_Upper_L{j + 1}";
				if (ICJPJCKAPAE.get_Item(j).KNGLGBNKODF.Data.FindAnimation(text2) != null)
				{
					list.Add(text2);
				}
				else
				{
					list.Add("");
				}
			}
			break;
		}
		case OOCEBNDGDPD.Run_Down:
		{
			for (int k = 0; k < ICJPJCKAPAE.Count; k++)
			{
				list.Add($"Run_Middle_L{k + 1}");
				string text3 = $"Run_Down_L{k + 1}";
				if (ICJPJCKAPAE.get_Item(k).KNGLGBNKODF.Data.FindAnimation(text3) != null)
				{
					list.Add(text3);
				}
				else
				{
					list.Add("");
				}
			}
			break;
		}
		case OOCEBNDGDPD.Run_Upper:
		{
			for (int i = 0; i < ICJPJCKAPAE.Count; i++)
			{
				list.Add($"Run_Middle_L{i + 1}");
				string text = $"Run_Upper_L{i + 1}";
				if (ICJPJCKAPAE.get_Item(i).KNGLGBNKODF.Data.FindAnimation(text) != null)
				{
					list.Add(text);
				}
				else
				{
					list.Add("");
				}
			}
			break;
		}
		}
	}

	public override void BBBIONCOGJJ(Vector2 EOGCNOJFPJA, Vector2 NFCIPBMPPDE, int KLBABPAJKHI)
	{
		MHLNINMCFNK(EOGCNOJFPJA, NFCIPBMPPDE);
		float hKBKMKOIBMD = FOELBFEJIBO(EOGCNOJFPJA, (EOGCNOJFPJA.y > 0f) ? Vector2.up : Vector2.down);
		OJCHLBKJEBE(hKBKMKOIBMD);
		LOBBNBLGNHI(EOGCNOJFPJA);
	}

	private void MHLNINMCFNK(Vector2 EOGCNOJFPJA, Vector2 NFCIPBMPPDE)
	{
		if (NFCIPBMPPDE.sqrMagnitude == 0f)
		{
			CBNGLNMIBLC((!(EOGCNOJFPJA.y > 0f)) ? OOCEBNDGDPD.Idle_Down : OOCEBNDGDPD.Idle_Upper);
		}
		else
		{
			CBNGLNMIBLC((EOGCNOJFPJA.y > 0f) ? OOCEBNDGDPD.Run_Upper : OOCEBNDGDPD.Run_Down);
		}
	}

	public ILGPGPAIAAB(OCGAJBLMNAC HLENOEFFOKD, List<GFSpine> BCDMOBAMDKK, Camera NBKOHMKKJII, Transform ODFJOMAILPE, Transform NOAOOAEGFGF)
		: base(HLENOEFFOKD, BCDMOBAMDKK, NBKOHMKKJII, ODFJOMAILPE, NOAOOAEGFGF)
	{
		if (ICJPJCKAPAE.Count >= 1)
		{
			int count = ICJPJCKAPAE.Count;
			for (int i = 0; i < count; i++)
			{
				ICJPJCKAPAE.get_Item(i).CJGPGBEDFBF += count - i - 1;
			}
			for (OOCEBNDGDPD oOCEBNDGDPD = OOCEBNDGDPD.Idle_Down; oOCEBNDGDPD < OOCEBNDGDPD.End; oOCEBNDGDPD++)
			{
				IHJGHFIPALP(oOCEBNDGDPD);
			}
		}
	}

	private void OJCHLBKJEBE(float HKBKMKOIBMD)
	{
		for (int i = 0; i < NFEIAILHAPD.Count; i++)
		{
			NFEIAILHAPD.get_Item(i).Alpha = HKBKMKOIBMD;
		}
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

internal sealed class DJFEEOLNEAG : LOMEODGEMOO
{
	private readonly List<NBEIALGIALD> EPFMJBKFBBO = new List<NBEIALGIALD>(8);

	private readonly HashSet<uint> CEOPDEHGJON = new HashSet<uint>();

	private readonly HashSet<uint> KKDKEIHKECJ = new HashSet<uint>();

	public static string EPEEGKCMEGE(uint GAKBJONOKKE)
	{
		long num = ((long)GAKBJONOKKE * (long)ACICDLHOIDK.IAHMBKEDGPN + 999) / 1000;
		long num2 = num / 3600;
		long num3 = num % 3600 / 60;
		long num4 = num % 60;
		if (num2 <= 0)
		{
			return $"{num3:00}:{num4:00}";
		}
		return $"{num2:00}:{num3:00}:{num4:00}";
	}

	internal static bool FPJFCICPHCL(MCAGIBFCIKN OHOBGIGFMNL)
	{
		if (OHOBGIGFMNL == null)
		{
			return false;
		}
		return OHOBGIGFMNL.IMEGMCKIAOD > 0;
	}

	public static string HFBKHEBNMOH(long LMKKMOCDHDL, long EABCADAOLGF)
	{
		if (LMKKMOCDHDL <= 0)
		{
			return string.Empty;
		}
		long num = Math.Max(0L, (LMKKMOCDHDL - EABCADAOLGF + 999) / 1000);
		long num2 = num / 3600;
		long num3 = num % 3600 / 60;
		long num4 = num % 60;
		if (num2 <= 0)
		{
			return $"{num3:00}:{num4:00}";
		}
		return $"{num2:00}:{num3:00}:{num4:00}";
	}

	internal static Color LDKIGABFPBD(MCAGIBFCIKN OHOBGIGFMNL)
	{
		return DAJPEDJKCPJ.MCJIKJFDIIN(OHOBGIGFMNL?.HOOKHCNAODJ, "event", OHOBGIGFMNL?.IHCHOJFOAAJ ?? 0);
	}

	internal static string BEHCKHPFGLF(MCAGIBFCIKN OHOBGIGFMNL)
	{
		string text = OHOBGIGFMNL?.MLIFPOFBLAD;
		if (string.IsNullOrWhiteSpace(text))
		{
			return OHOBGIGFMNL?.OBADHPIEFOO?.EFBNCCHMFCE;
		}
		if (!int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return text;
		}
		return HOMJKCMHFCE.OEFJKLGKDEC(result);
	}

	public void FDJBNFOCFGA(List<EKBHOIHCBHH> JNPKKNPHAOK)
	{
		BOHFIBKEJLH bOHFIBKEJLH = DMAIBPDOCDD.EEHCBCKHNHE;
		if (JNPKKNPHAOK == null || bOHFIBKEJLH == null)
		{
			return;
		}
		bOHFIBKEJLH.EJFKMJPPGEI(EPFMJBKFBBO);
		CEOPDEHGJON.Clear();
		ACICDLHOIDK.EOIDOHOJADJ(out var OKCEHEAJJHK);
		for (int i = 0; i < EPFMJBKFBBO.Count; i++)
		{
			NBEIALGIALD nBEIALGIALD = EPFMJBKFBBO.get_Item(i);
			MCAGIBFCIKN dataById = LKPKEOCIFAI.KJJPCHFDJJA.GetDataById(nBEIALGIALD.EGMMPPMFOHG);
			if (dataById == null)
			{
				continue;
			}
			if (string.IsNullOrWhiteSpace(dataById.GKGCJCCEELN))
			{
				if (KKDKEIHKECJ.Add(nBEIALGIALD.EGMMPPMFOHG))
				{
					string text = $"SP事件 {nBEIALGIALD.EGMMPPMFOHG} 未配置 map_icon，地图已过滤该事件";
					ICGIBJMKKJL.HCACLDKOOCC("[PlayerDetailsMap] " + text);
					bOHFIBKEJLH.LMECJLCOJCD(text);
				}
				continue;
			}
			IKGEDAEGMDH iKGEDAEGMDH = bOHFIBKEJLH.PBMACDFPICE(nBEIALGIALD, FPJFCICPHCL(dataById));
			if (iKGEDAEGMDH.CJMIODAMPAK)
			{
				uint num = OELPNCEHFFN.CGIENHDBKFE(nBEIALGIALD.LBOBLPEGFIJ);
				if (!CEOPDEHGJON.Add(num))
				{
					string text2 = $"地图事件 RuntimeId 低28位冲突: {nBEIALGIALD.LBOBLPEGFIJ}";
					ICGIBJMKKJL.HCACLDKOOCC("[PlayerDetailsMap] " + text2);
					bOHFIBKEJLH.LMECJLCOJCD(text2);
					continue;
				}
				string cBKAMNBKFLA = BEHCKHPFGLF(dataById);
				string text3 = dataById.OBDIMOACNBE?.EFBNCCHMFCE;
				string text4 = OAPJEDFGEFL.OKBKOOIDHFD(dataById.GKGCJCCEELN);
				JNPKKNPHAOK.Add(new EKBHOIHCBHH
				{
					BJHIGAPDGBP = num,
					ABDKPCKMDAI = BJGJCOHLBAE.FCEHIDILDDF(nBEIALGIALD.LBOBLPEGFIJ),
					LAFNMPJEFAO = nBEIALGIALD.LBOBLPEGFIJ,
					PKGABAEELAA = iKGEDAEGMDH.PKGABAEELAA,
					MHEOFPKFHEI = text4,
					DGFJDBCFLNN = GOICCGMDDHH.AEBOCFBHMHH(text4),
					MDNDIBPPOFD = GOICCGMDDHH.NOCFNKLGEPM(text4),
					MIAAHFLBBPC = LDKIGABFPBD(dataById),
					HEAKDELLBPK = text3,
					CBKAMNBKFLA = cBKAMNBKFLA,
					OPNILOIAOMD = (iKGEDAEGMDH.CMMIDOMAAOA ? EPEEGKCMEGE(ACICDLHOIDK.CBMMNJHIOLH(OKCEHEAJJHK, iKGEDAEGMDH.DCPEEOADFEK)) : string.Empty),
					PIIFBPFGCNE = nBEIALGIALD.JGAAMPAAIDD,
					KLOKLJFLHNM = iKGEDAEGMDH.DCPEEOADFEK,
					EDNGIPAJIEK = nBEIALGIALD.CMGEDHLBNLI,
					AFCKCGOPEPP = GMKOGKNBNCK.Event,
					IKCBLPCLLLK = HFOPHNKDKPL.IDLENAMNPIJ(nBEIALGIALD.LBOBLPEGFIJ, nBEIALGIALD.EGMMPPMFOHG, text3)
				});
			}
		}
	}
}

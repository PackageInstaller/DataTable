using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Cinemachine;
using UnityEngine;

internal sealed class AGCAGFEIJEG
{
	internal struct JNCBIPDILLN
	{
		public int PPOBNPLCMNF;

		public INAFPMBCJEN MOOIAKONNFG;

		public bool MHFNPGBPCKJ;

		public bool KGLHBNLBMMA;

		public Vector3 OPADFCOKLIM;

		public Vector3 KJHBGFCCFCE;
	}

	public float GEJODCEFLOM;

	public uint BBMEMCDLKCO;

	public DOLPLGFOGFK BFNMHCFDELN;

	public bool GCKEKIHDCJN;

	public float BEECOFBHHJL;

	public float ABAPIPHCEKF;

	public bool NJLAHBFPNLK;

	public FMKJNONMHDE PKGBJEPKINO;

	public bool GLAAFFFAAEF;

	public bool GMHLKHGHIKF;

	public bool CPFNPBKAOMP;

	public bool LHABDBDGPOE;

	public int CJOEPLAJMBF;

	public string CEDGMMGKKFF = "-";

	public string CPJKHJMKLBO = "-";

	public Vector3 NFKDCJBKGPI;

	public Vector3 COJJIPJNNPP;

	public readonly List<JNCBIPDILLN> PEFEKEGHKIN = new List<JNCBIPDILLN>(8);

	[CompilerGenerated]
	private bool BPAKECLBBPA__BackingField;

	public bool HMCAMIAPLCE
	{
		[CompilerGenerated]
		get
		{
			return BPAKECLBBPA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BPAKECLBBPA__BackingField = value;
		}
	}

	private static int JKJNPKNCBLI(StringBuilder MMPPIFAFIOM, string JGKAHBPHPFO, Vector3 GDNJPCENNJF, Vector3 JKLGCAIGMML)
	{
		float num = Vector3.Angle(GDNJPCENNJF, JKLGCAIGMML);
		if (num <= 2f)
		{
			return 0;
		}
		MMPPIFAFIOM.Append('[').Append(JGKAHBPHPFO).Append("] 基准=")
			.Append(GDNJPCENNJF.ToString("F2"));
		MMPPIFAFIOM.Append(" 当前=").Append(JKLGCAIGMML.ToString("F2"));
		MMPPIFAFIOM.Append(" 夹角=").Append(num.ToString("F1")).Append("度\n");
		return 1;
	}

	private static int KLGANAOKDKB(StringBuilder MMPPIFAFIOM, string JGKAHBPHPFO, int GDNJPCENNJF, int JKLGCAIGMML)
	{
		if (GDNJPCENNJF == JKLGCAIGMML)
		{
			return 0;
		}
		MMPPIFAFIOM.Append('[').Append(JGKAHBPHPFO).Append("] 基准=")
			.Append(GDNJPCENNJF)
			.Append(" 当前=")
			.Append(JKLGCAIGMML)
			.Append('\n');
		return 1;
	}

	private static void HLCPGCBMPDM(JKJNPNMHMAL.PJEHMHJHEEL AKOPIEPIMGE, ref JNCBIPDILLN DCNCKLOKFJM)
	{
		NOIBENINIII dKCCIKDMMLJ = AKOPIEPIMGE.DKCCIKDMMLJ;
		if (dKCCIKDMMLJ != null)
		{
			DCNCKLOKFJM.MHFNPGBPCKJ = true;
			DCNCKLOKFJM.OPADFCOKLIM = dKCCIKDMMLJ.FGFGFDDKLPC;
			DCNCKLOKFJM.KJHBGFCCFCE = dKCCIKDMMLJ.KEDKDBNFCJF;
			DCNCKLOKFJM.KGLHBNLBMMA = dKCCIKDMMLJ.MNBPAODDDJG != null && dKCCIKDMMLJ.MNBPAODDDJG.LHEFHKGNANO;
		}
	}

	private static void ODGIFDOGIHA(JKJNPNMHMAL.PJEHMHJHEEL AKOPIEPIMGE, ref JNCBIPDILLN DCNCKLOKFJM)
	{
		Transform iIHMKDNGOAA = AKOPIEPIMGE.IIHMKDNGOAA;
		if (!(iIHMKDNGOAA == null))
		{
			DCNCKLOKFJM.MHFNPGBPCKJ = iIHMKDNGOAA.gameObject.activeInHierarchy;
			DCNCKLOKFJM.KGLHBNLBMMA = iIHMKDNGOAA.gameObject.activeSelf;
			DCNCKLOKFJM.OPADFCOKLIM = iIHMKDNGOAA.position;
			DCNCKLOKFJM.KJHBGFCCFCE = iIHMKDNGOAA.forward;
		}
	}

	public int DKOHKGJGLEF(AGCAGFEIJEG DJIDKICAMNN, StringBuilder MMPPIFAFIOM)
	{
		if (MMPPIFAFIOM == null)
		{
			return -1;
		}
		if (DJIDKICAMNN == null || !DJIDKICAMNN.HMCAMIAPLCE)
		{
			MMPPIFAFIOM.Append("没有基准快照,先点\"录制终态快照\"");
			return -1;
		}
		if (!HMCAMIAPLCE)
		{
			MMPPIFAFIOM.Append("当前快照未抓取");
			return -1;
		}
		int num = 0;
		num += OBEHGFCHFGH(MMPPIFAFIOM, "播放中", DJIDKICAMNN.GCKEKIHDCJN, GCKEKIHDCJN);
		num += DMBGJEKOMNC(MMPPIFAFIOM, "执行器状态", DJIDKICAMNN.BFNMHCFDELN.ToString(), BFNMHCFDELN.ToString());
		num += DMBGJEKOMNC(MMPPIFAFIOM, "接管持有", DJIDKICAMNN.PKGBJEPKINO.ToString(), PKGBJEPKINO.ToString());
		num += OBEHGFCHFGH(MMPPIFAFIOM, "接管已生效", DJIDKICAMNN.GLAAFFFAAEF, GLAAFFFAAEF);
		num += OBEHGFCHFGH(MMPPIFAFIOM, "光标令牌持有", DJIDKICAMNN.GMHLKHGHIKF, GMHLKHGHIKF);
		num += OBEHGFCHFGH(MMPPIFAFIOM, "旁路令牌持有", DJIDKICAMNN.CPFNPBKAOMP, CPFNPBKAOMP);
		num += MFEFKPGBLII(MMPPIFAFIOM, "黑幕不透明度", DJIDKICAMNN.ABAPIPHCEKF, ABAPIPHCEKF);
		num += OBEHGFCHFGH(MMPPIFAFIOM, "黑幕过渡结束", DJIDKICAMNN.NJLAHBFPNLK, NJLAHBFPNLK);
		num += OBEHGFCHFGH(MMPPIFAFIOM, "相机接管中", DJIDKICAMNN.LHABDBDGPOE, LHABDBDGPOE);
		num += DMBGJEKOMNC(MMPPIFAFIOM, "相机跟随目标", DJIDKICAMNN.CEDGMMGKKFF, CEDGMMGKKFF);
		num += DMBGJEKOMNC(MMPPIFAFIOM, "相机注视目标", DJIDKICAMNN.CPJKHJMKLBO, CPJKHJMKLBO);
		if (DJIDKICAMNN.LHABDBDGPOE || LHABDBDGPOE)
		{
			num += KLGANAOKDKB(MMPPIFAFIOM, "相机优先级", DJIDKICAMNN.CJOEPLAJMBF, CJOEPLAJMBF);
			num += GIHMFBIPCBB(MMPPIFAFIOM, "相机位置", DJIDKICAMNN.NFKDCJBKGPI, NFKDCJBKGPI);
			num += JKJNPKNCBLI(MMPPIFAFIOM, "相机朝向", DJIDKICAMNN.COJJIPJNNPP, COJJIPJNNPP);
		}
		num += LAIBPCGKOIA(DJIDKICAMNN, MMPPIFAFIOM);
		if (num == 0)
		{
			MMPPIFAFIOM.Append("零差异:两次终态一致");
		}
		return num;
	}

	public bool HBMCALPKHKA(MADPHEKFNMM HLIPHBIPNJE, JKJNPNMHMAL GJNCMFEHEIC)
	{
		if (HLIPHBIPNJE == null)
		{
			return false;
		}
		GEJODCEFLOM = Time.realtimeSinceStartup;
		BBMEMCDLKCO = HLIPHBIPNJE.LMCOHIDCKJK;
		GCKEKIHDCJN = HLIPHBIPNJE.GCKEKIHDCJN;
		ABAPIPHCEKF = HLIPHBIPNJE.ABAPIPHCEKF;
		NJLAHBFPNLK = HLIPHBIPNJE.EMLBADKLGKB;
		OFKOAKFOKKD oFKOAKFOKKD = HLIPHBIPNJE.EPMGGJIIBHF;
		BFNMHCFDELN = oFKOAKFOKKD?.BFNMHCFDELN ?? DOLPLGFOGFK.Idle;
		BEECOFBHHJL = oFKOAKFOKKD?.BEECOFBHHJL ?? 0f;
		GOPOGOKHPNO gOPOGOKHPNO = HLIPHBIPNJE.DKLPJMNLBPA;
		PKGBJEPKINO = gOPOGOKHPNO?.IAHCIGPLCGI ?? FMKJNONMHDE.None;
		GLAAFFFAAEF = gOPOGOKHPNO?.HNGMLHILMMJ ?? false;
		GMHLKHGHIKF = gOPOGOKHPNO?.GMHLKHGHIKF ?? false;
		CPFNPBKAOMP = gOPOGOKHPNO?.CPFNPBKAOMP ?? false;
		IGICFBHBFBK(HLIPHBIPNJE);
		MAHDHOLCKED(GJNCMFEHEIC);
		HMCAMIAPLCE = true;
		return true;
	}

	private bool JBNKDLKLEBL(int PPOBNPLCMNF, out JNCBIPDILLN DCNCKLOKFJM)
	{
		for (int i = 0; i < PEFEKEGHKIN.Count; i++)
		{
			if (PEFEKEGHKIN.get_Item(i).PPOBNPLCMNF == PPOBNPLCMNF)
			{
				DCNCKLOKFJM = PEFEKEGHKIN.get_Item(i);
				return true;
			}
		}
		DCNCKLOKFJM = default;
		return false;
	}

	private void IGICFBHBFBK(MADPHEKFNMM HLIPHBIPNJE)
	{
		LHABDBDGPOE = false;
		CJOEPLAJMBF = 0;
		CEDGMMGKKFF = "-";
		CPJKHJMKLBO = "-";
		NFKDCJBKGPI = Vector3.zero;
		COJJIPJNNPP = Vector3.forward;
		FADFKMOAJAG fADFKMOAJAG = HLIPHBIPNJE.LFNEJHCPPCK;
		if (fADFKMOAJAG != null)
		{
			LHABDBDGPOE = fADFKMOAJAG.JMPMDLNJKKJ;
			CinemachineVirtualCamera cinemachineVirtualCamera = fADFKMOAJAG.BDBNOABOLEK;
			if (!(cinemachineVirtualCamera == null))
			{
				CJOEPLAJMBF = cinemachineVirtualCamera.Priority;
				CEDGMMGKKFF = ((cinemachineVirtualCamera.Follow != null) ? cinemachineVirtualCamera.Follow.name : "-");
				CPJKHJMKLBO = ((cinemachineVirtualCamera.LookAt != null) ? cinemachineVirtualCamera.LookAt.name : "-");
				Transform transform = cinemachineVirtualCamera.transform;
				NFKDCJBKGPI = transform.position;
				COJJIPJNNPP = transform.forward;
			}
		}
	}

	private static int GIHMFBIPCBB(StringBuilder MMPPIFAFIOM, string JGKAHBPHPFO, Vector3 GDNJPCENNJF, Vector3 JKLGCAIGMML)
	{
		float num = Vector3.Distance(GDNJPCENNJF, JKLGCAIGMML);
		if (num <= 0.05f)
		{
			return 0;
		}
		MMPPIFAFIOM.Append('[').Append(JGKAHBPHPFO).Append("] 基准=")
			.Append(GDNJPCENNJF.ToString("F2"));
		MMPPIFAFIOM.Append(" 当前=").Append(JKLGCAIGMML.ToString("F2"));
		MMPPIFAFIOM.Append(" 距离=").Append(num.ToString("F2")).Append('\n');
		return 1;
	}

	private static int OBEHGFCHFGH(StringBuilder MMPPIFAFIOM, string JGKAHBPHPFO, bool GDNJPCENNJF, bool JKLGCAIGMML)
	{
		if (GDNJPCENNJF == JKLGCAIGMML)
		{
			return 0;
		}
		MMPPIFAFIOM.Append('[').Append(JGKAHBPHPFO).Append("] 基准=")
			.Append(GDNJPCENNJF)
			.Append(" 当前=")
			.Append(JKLGCAIGMML)
			.Append('\n');
		return 1;
	}

	public void EFEFPEOJNDN(StringBuilder MMPPIFAFIOM)
	{
		if (MMPPIFAFIOM == null)
		{
			return;
		}
		if (!HMCAMIAPLCE)
		{
			MMPPIFAFIOM.Append("尚未录制快照");
			return;
		}
		MMPPIFAFIOM.Append("[抓取于] realtime=").Append(GEJODCEFLOM.ToString("F1"));
		MMPPIFAFIOM.Append(" id=").Append(BBMEMCDLKCO);
		MMPPIFAFIOM.Append(" 状态=").Append(BFNMHCFDELN.ToString());
		MMPPIFAFIOM.Append(" 播放中=").Append(GCKEKIHDCJN);
		MMPPIFAFIOM.Append(" 进度=").Append(BEECOFBHHJL.ToString("F2"));
		MMPPIFAFIOM.Append('\n');
		MMPPIFAFIOM.Append("[接管] 持有=").Append(PKGBJEPKINO.ToString());
		MMPPIFAFIOM.Append(" 已生效=").Append(GLAAFFFAAEF);
		MMPPIFAFIOM.Append(" 光标令牌=").Append(GMHLKHGHIKF);
		MMPPIFAFIOM.Append(" 旁路令牌=").Append(CPFNPBKAOMP);
		MMPPIFAFIOM.Append('\n');
		MMPPIFAFIOM.Append("[黑幕] alpha=").Append(ABAPIPHCEKF.ToString("F2"));
		MMPPIFAFIOM.Append(" 过渡结束=").Append(NJLAHBFPNLK);
		MMPPIFAFIOM.Append('\n');
		MMPPIFAFIOM.Append("[相机] 接管中=").Append(LHABDBDGPOE);
		MMPPIFAFIOM.Append(" 优先级=").Append(CJOEPLAJMBF);
		MMPPIFAFIOM.Append(" 跟随=").Append(CEDGMMGKKFF);
		MMPPIFAFIOM.Append(" 注视=").Append(CPJKHJMKLBO);
		MMPPIFAFIOM.Append(" 位置=").Append(NFKDCJBKGPI.ToString("F1"));
		MMPPIFAFIOM.Append('\n');
		MMPPIFAFIOM.Append("[演员] 共 ").Append(PEFEKEGHKIN.Count).Append(" 名\n");
		for (int i = 0; i < PEFEKEGHKIN.Count; i++)
		{
			JNCBIPDILLN jNCBIPDILLN = PEFEKEGHKIN.get_Item(i);
			MMPPIFAFIOM.Append("  编号").Append(jNCBIPDILLN.PPOBNPLCMNF);
			MMPPIFAFIOM.Append(" 层=").Append(jNCBIPDILLN.MOOIAKONNFG.ToString());
			MMPPIFAFIOM.Append(" 在场=").Append(jNCBIPDILLN.MHFNPGBPCKJ);
			MMPPIFAFIOM.Append(" 可见=").Append(jNCBIPDILLN.KGLHBNLBMMA);
			MMPPIFAFIOM.Append(" 位置=").Append(jNCBIPDILLN.OPADFCOKLIM.ToString("F2"));
			MMPPIFAFIOM.Append(" 朝向=").Append(jNCBIPDILLN.KJHBGFCCFCE.ToString("F2"));
			MMPPIFAFIOM.Append('\n');
		}
	}

	private static int DMBGJEKOMNC(StringBuilder MMPPIFAFIOM, string JGKAHBPHPFO, string GDNJPCENNJF, string JKLGCAIGMML)
	{
		if (string.Equals(GDNJPCENNJF, JKLGCAIGMML))
		{
			return 0;
		}
		MMPPIFAFIOM.Append('[').Append(JGKAHBPHPFO).Append("] 基准=")
			.Append(GDNJPCENNJF)
			.Append(" 当前=")
			.Append(JKLGCAIGMML)
			.Append('\n');
		return 1;
	}

	private static int MFEFKPGBLII(StringBuilder MMPPIFAFIOM, string JGKAHBPHPFO, float GDNJPCENNJF, float JKLGCAIGMML)
	{
		float num = Mathf.Abs(GDNJPCENNJF - JKLGCAIGMML);
		if (num <= 0.01f)
		{
			return 0;
		}
		MMPPIFAFIOM.Append('[').Append(JGKAHBPHPFO).Append("] 基准=")
			.Append(GDNJPCENNJF.ToString("F2"));
		MMPPIFAFIOM.Append(" 当前=").Append(JKLGCAIGMML.ToString("F2"));
		MMPPIFAFIOM.Append(" 差=").Append(num.ToString("F2")).Append('\n');
		return 1;
	}

	private static int HPFJOBMBJDM(StringBuilder MMPPIFAFIOM, JNCBIPDILLN GDNJPCENNJF, JNCBIPDILLN JKLGCAIGMML)
	{
		int num = 0;
		string text = "演员 " + GDNJPCENNJF.PPOBNPLCMNF;
		num += OBEHGFCHFGH(MMPPIFAFIOM, text + " 在场", GDNJPCENNJF.MHFNPGBPCKJ, JKLGCAIGMML.MHFNPGBPCKJ);
		num += OBEHGFCHFGH(MMPPIFAFIOM, text + " 可见", GDNJPCENNJF.KGLHBNLBMMA, JKLGCAIGMML.KGLHBNLBMMA);
		if (!GDNJPCENNJF.MHFNPGBPCKJ || !JKLGCAIGMML.MHFNPGBPCKJ)
		{
			return num;
		}
		num += GIHMFBIPCBB(MMPPIFAFIOM, text + " 位置", GDNJPCENNJF.OPADFCOKLIM, JKLGCAIGMML.OPADFCOKLIM);
		return num + JKJNPKNCBLI(MMPPIFAFIOM, text + " 朝向", GDNJPCENNJF.KJHBGFCCFCE, JKLGCAIGMML.KJHBGFCCFCE);
	}

	private int LAIBPCGKOIA(AGCAGFEIJEG DJIDKICAMNN, StringBuilder MMPPIFAFIOM)
	{
		int num = 0;
		for (int i = 0; i < DJIDKICAMNN.PEFEKEGHKIN.Count; i++)
		{
			JNCBIPDILLN gDNJPCENNJF = DJIDKICAMNN.PEFEKEGHKIN.get_Item(i);
			if (!JBNKDLKLEBL(gDNJPCENNJF.PPOBNPLCMNF, out var DCNCKLOKFJM))
			{
				MMPPIFAFIOM.Append("[演员 ").Append(gDNJPCENNJF.PPOBNPLCMNF).Append("] 当前快照里不存在\n");
				num++;
			}
			else
			{
				num += HPFJOBMBJDM(MMPPIFAFIOM, gDNJPCENNJF, DCNCKLOKFJM);
			}
		}
		for (int j = 0; j < PEFEKEGHKIN.Count; j++)
		{
			JNCBIPDILLN jNCBIPDILLN = PEFEKEGHKIN.get_Item(j);
			if (!DJIDKICAMNN.JBNKDLKLEBL(jNCBIPDILLN.PPOBNPLCMNF, out var _))
			{
				MMPPIFAFIOM.Append("[演员 ").Append(jNCBIPDILLN.PPOBNPLCMNF).Append("] 基准快照里不存在\n");
				num++;
			}
		}
		return num;
	}

	private void MAHDHOLCKED(JKJNPNMHMAL GJNCMFEHEIC)
	{
		PEFEKEGHKIN.Clear();
		if (GJNCMFEHEIC == null)
		{
			return;
		}
		JNCBIPDILLN DCNCKLOKFJM = default;
		for (int i = 0; i < GJNCMFEHEIC.PLOJGEPEHHL; i++)
		{
			JKJNPNMHMAL.PJEHMHJHEEL aKOPIEPIMGE = GJNCMFEHEIC.GMBACJEEACH(i);
			DCNCKLOKFJM.PPOBNPLCMNF = aKOPIEPIMGE.PPOBNPLCMNF;
			DCNCKLOKFJM.MOOIAKONNFG = aKOPIEPIMGE.MOOIAKONNFG;
			DCNCKLOKFJM.MHFNPGBPCKJ = false;
			DCNCKLOKFJM.KGLHBNLBMMA = false;
			DCNCKLOKFJM.OPADFCOKLIM = Vector3.zero;
			DCNCKLOKFJM.KJHBGFCCFCE = Vector3.forward;
			if (aKOPIEPIMGE.MOOIAKONNFG == INAFPMBCJEN.Scene)
			{
				HLCPGCBMPDM(aKOPIEPIMGE, ref DCNCKLOKFJM);
			}
			else
			{
				ODGIFDOGIHA(aKOPIEPIMGE, ref DCNCKLOKFJM);
			}
			PEFEKEGHKIN.Add(DCNCKLOKFJM);
		}
	}

	public void NIJCKENBIHJ()
	{
		HMCAMIAPLCE = false;
		PEFEKEGHKIN.Clear();
		CEDGMMGKKFF = "-";
		CPJKHJMKLBO = "-";
	}
}

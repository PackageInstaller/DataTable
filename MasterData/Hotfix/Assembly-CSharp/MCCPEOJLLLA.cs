using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF.DarKov;
using GF2.Message;
using UnityEngine;

public class MCCPEOJLLLA : NIDNNLOIEEE, KHGLMFEDMKD
{
	private sealed class CPFHKHPHGJH
	{
		public HDPNPLCJOLL NBIIGLDBKCP;

		public AJKNCHEJGEA DHIAAJDBJLA;

		public ParticleSystemRenderer LHMBOGHKDJF;

		public ParticleSystemRenderer BHNCJPPIBEJ;

		public string MHEOFPKFHEI;

		public Color BBNGAJEBFHD;

		public GameObject MEEDMDMIPFM
		{
			get
			{
				if (!NBIIGLDBKCP.GPLALFMHHMK)
				{
					return null;
				}
				return NBIIGLDBKCP.OJBADDCFKGM.EDPOGPNNNLI;
			}
		}

		public CPFHKHPHGJH()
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

	private sealed class FAEGDHNBNBM
	{
		public uint JNJADJHHPID;

		public float EGLDNOJICLA;

		public FAEGDHNBNBM()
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
	private sealed class NNNALKEGNPL
	{
		public (uint, uint) key;

		internal bool NNGPIPOGJNL(GHCJGELIJML q)
		{
			return q.NIGNAOPNOIE == key.Item1;
		}

		internal bool FHPOANMGIAG(BAFGDOHJGHK t)
		{
			return t.AEBGIGLHENM == key.Item2;
		}

		public NNNALKEGNPL()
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
	private sealed class PGNOIFHOKDB
	{
		public MCCPEOJLLLA _003C_003E4__this;

		public (uint questId, uint TargetId) key;

		public FAEGDHNBNBM request;

		internal void NJAAHPHBHGG(int errorCode)
		{
			if (errorCode != -1000001 && _003C_003E4__this.JDGJFNFJING.TryGetValue(key, out var value) && value == request)
			{
				_003C_003E4__this.JDGJFNFJING.Remove(key);
			}
		}

		public PGNOIFHOKDB()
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
	private sealed class OGFIBFGIINI
	{
		public CPFHKHPHGJH beacon;

		public MCCPEOJLLLA _003C_003E4__this;

		public (uint, uint) key;

		internal void NPLCIDPEOKG(object obj)
		{
			beacon.DHIAAJDBJLA = null;
			NEOOIEAIKDH(beacon);
			_003C_003E4__this.OMAACOFNFHF.Remove(key);
		}

		public OGFIBFGIINI()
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

	private const float JPLOIACEDCI = 5f;

	private const uint JIBPHNFPHNJ = 1126u;

	private const float BDLPIPMEKCD = 0.47f;

	private const string MBABJIABAFI = "FX/UI_1";

	private const string BGFFNBBPFKC = "FX/UI_2";

	private static readonly int DPKDMGMFOLL = Shader.PropertyToID("_MainTex");

	private static readonly int DFICIBBLIMH = Shader.PropertyToID("_Color");

	private List<GHCJGELIJML> HHJLGLJGEBC = new List<GHCJGELIJML>();

	private readonly Dictionary<(uint, uint), FAEGDHNBNBM> JDGJFNFJING = new Dictionary<(uint, uint), FAEGDHNBNBM>();

	private readonly Dictionary<(uint, uint), float> MDKPJGDCPKD = new Dictionary<(uint, uint), float>();

	private readonly Dictionary<(uint, uint), CPFHKHPHGJH> OMAACOFNFHF = new Dictionary<(uint, uint), CPFHKHPHGJH>();

	private readonly HashSet<(uint, uint)> BAHEIBJLBHI = new HashSet<(uint, uint)>();

	private readonly List<(uint, uint)> OBLOCAFHGHG = new List<(uint, uint)>();

	private void FDDJLACNKNG()
	{
		(uint, uint)[] array = JDGJFNFJING.Keys.Concat(MDKPJGDCPKD.Keys).Distinct().ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			NNNALKEGNPL CS_0024_003C_003E8__locals7 = new NNNALKEGNPL();
			CS_0024_003C_003E8__locals7.key = array[i];
			BAFGDOHJGHK bAFGDOHJGHK = HHJLGLJGEBC.FirstOrDefault((GHCJGELIJML q) => q.NIGNAOPNOIE == CS_0024_003C_003E8__locals7.key.Item1)?.EHOMLJOEPPB().FirstOrDefault((BAFGDOHJGHK t) => t.AEBGIGLHENM == CS_0024_003C_003E8__locals7.key.Item2);
			FAEGDHNBNBM value;
			if (bAFGDOHJGHK == null || bAFGDOHJGHK.CHBHOPHEGHL || bAFGDOHJGHK.CIAOEGLEABI)
			{
				JDGJFNFJING.Remove(CS_0024_003C_003E8__locals7.key);
				MDKPJGDCPKD.Remove(CS_0024_003C_003E8__locals7.key);
			}
			else if (JDGJFNFJING.TryGetValue(CS_0024_003C_003E8__locals7.key, out value) && bAFGDOHJGHK.JNJADJHHPID != value.JNJADJHHPID)
			{
				JDGJFNFJING.Remove(CS_0024_003C_003E8__locals7.key);
			}
		}
	}

	private void IBDCOHPBJEK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		JDGJFNFJING.Clear();
		MKMDPCLEGDN();
	}

	private static bool DEILAKCJLLN(BAFGDOHJGHK KLNKAJLCJLM, out Vector3 OPADFCOKLIM)
	{
		OPADFCOKLIM = Vector3.zero;
		POLFKFKIBFK pOLFKFKIBFK = KLNKAJLCJLM?.AMAINBNGKAK;
		if (pOLFKFKIBFK == null || pOLFKFKIBFK.NLCEOGLCJCH != MKHGICGKFKH.EsTargetPositionIn || KLNKAJLCJLM.CHBHOPHEGHL || KLNKAJLCJLM.CIAOEGLEABI || pOLFKFKIBFK.EIJHCFIFEOE == null || pOLFKFKIBFK.EIJHCFIFEOE.Count < 3 || pOLFKFKIBFK.MOMDNMIEKKE == null || pOLFKFKIBFK.MOMDNMIEKKE.Count == 0 || pOLFKFKIBFK.MOMDNMIEKKE.get_Item(0) == 0)
		{
			return false;
		}
		OPADFCOKLIM = new Vector3((float)pOLFKFKIBFK.EIJHCFIFEOE.get_Item(0) / 100f, (float)pOLFKFKIBFK.EIJHCFIFEOE.get_Item(1) / 100f, (float)pOLFKFKIBFK.EIJHCFIFEOE.get_Item(2) / 100f);
		return true;
	}

	private void MKMDPCLEGDN()
	{
		FHKFNMALHML();
		FDDJLACNKNG();
		EDIDGKNGPLO();
	}

	private void EDIDGKNGPLO()
	{
		BAHEIBJLBHI.Clear();
		for (int i = 0; i < HHJLGLJGEBC.Count; i++)
		{
			GHCJGELIJML gHCJGELIJML = HHJLGLJGEBC.get_Item(i);
			IReadOnlyList<BAFGDOHJGHK> readOnlyList = gHCJGELIJML.EHOMLJOEPPB();
			for (int j = 0; j < readOnlyList.Count; j++)
			{
				BAFGDOHJGHK bAFGDOHJGHK = readOnlyList.get_Item(j);
				if (!DEILAKCJLLN(bAFGDOHJGHK, out var OPADFCOKLIM))
				{
					continue;
				}
				(uint, uint) tuple = (gHCJGELIJML.NIGNAOPNOIE, bAFGDOHJGHK.AEBGIGLHENM);
				BAHEIBJLBHI.Add(tuple);
				if (!OMAACOFNFHF.TryGetValue(tuple, out var value) || value.MEEDMDMIPFM == null)
				{
					NEOOIEAIKDH(value);
					OMAACOFNFHF.Remove(tuple);
					value = KEBOOMCKNAE(gHCJGELIJML, bAFGDOHJGHK, OPADFCOKLIM);
					if (value != null)
					{
						OMAACOFNFHF.Add(tuple, value);
					}
					continue;
				}
				if (value.DHIAAJDBJLA != null)
				{
					value.DHIAAJDBJLA.CMDIPCEEPHO();
					value.DHIAAJDBJLA = null;
					Animator component = value.MEEDMDMIPFM.GetComponent<Animator>();
					if (component != null)
					{
						component.Play("Loop", 0);
					}
				}
				value.MEEDMDMIPFM.transform.position = OPADFCOKLIM;
				AGLLHHLIOOL(value, gHCJGELIJML.NLCEOGLCJCH);
			}
		}
		OBLOCAFHGHG.Clear();
		foreach (KeyValuePair<(uint, uint), CPFHKHPHGJH> item in OMAACOFNFHF)
		{
			if (!BAHEIBJLBHI.Contains(item.Key))
			{
				OBLOCAFHGHG.Add(item.Key);
			}
		}
		for (int k = 0; k < OBLOCAFHGHG.Count; k++)
		{
			GHEMPPPGAHG(OBLOCAFHGHG.get_Item(k));
		}
	}

	private void NJEPOECAEKM(uint JIIPEPEMJPO, BAFGDOHJGHK IEELGIJIDAL, float NPCCFMGCDCI)
	{
		PGNOIFHOKDB CS_0024_003C_003E8__locals11 = new PGNOIFHOKDB();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.key = (questId: JIIPEPEMJPO, TargetId: IEELGIJIDAL.AEBGIGLHENM);
		if (ADFDIEICKJC(CS_0024_003C_003E8__locals11.key, NPCCFMGCDCI))
		{
			return;
		}
		CS_0024_003C_003E8__locals11.request = new FAEGDHNBNBM
		{
			JNJADJHHPID = IEELGIJIDAL.JNJADJHHPID,
			EGLDNOJICLA = NPCCFMGCDCI
		};
		JDGJFNFJING.Add(CS_0024_003C_003E8__locals11.key, CS_0024_003C_003E8__locals11.request);
		FPMEMJGMAJF fPMEMJGMAJF = (int errorCode) =>
		{
			if (errorCode != -1000001 && CS_0024_003C_003E8__locals11._003C_003E4__this.JDGJFNFJING.TryGetValue(CS_0024_003C_003E8__locals11.key, out var value) && value == CS_0024_003C_003E8__locals11.request)
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.JDGJFNFJING.Remove(CS_0024_003C_003E8__locals11.key);
			}
		};
		if (!JEMFBGMHOLM(JIIPEPEMJPO, IEELGIJIDAL.AEBGIGLHENM, fPMEMJGMAJF))
		{
			fPMEMJGMAJF(-1000002);
		}
	}

	private static void NEOOIEAIKDH(CPFHKHPHGJH IOFHDOJCOPG)
	{
		if (IOFHDOJCOPG != null)
		{
			if (IOFHDOJCOPG.DHIAAJDBJLA != null)
			{
				IOFHDOJCOPG.DHIAAJDBJLA.CMDIPCEEPHO();
				IOFHDOJCOPG.DHIAAJDBJLA = null;
			}
			if (IOFHDOJCOPG.NBIIGLDBKCP.GPLALFMHHMK)
			{
				DMAIBPDOCDD.DFEEPCCOFGG?.OFCHJEBIIKP(IOFHDOJCOPG.NBIIGLDBKCP.BJHIGAPDGBP);
			}
			IOFHDOJCOPG.NBIIGLDBKCP = default;
			if (!string.IsNullOrEmpty(IOFHDOJCOPG.MHEOFPKFHEI))
			{
				PBBDCHLHEGL.DEAGFOOGAHP(IOFHDOJCOPG.MHEOFPKFHEI);
				IOFHDOJCOPG.MHEOFPKFHEI = string.Empty;
			}
			IOFHDOJCOPG.LHMBOGHKDJF = null;
			IOFHDOJCOPG.BHNCJPPIBEJ = null;
		}
	}

	private void KLMNHMNGJPC(GHCJGELIJML BBBCBJOMFIE, float NPCCFMGCDCI)
	{
		IReadOnlyList<BAFGDOHJGHK> readOnlyList = BBBCBJOMFIE.EHOMLJOEPPB();
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			BAFGDOHJGHK bAFGDOHJGHK = readOnlyList.get_Item(i);
			if (bAFGDOHJGHK.CHBHOPHEGHL || bAFGDOHJGHK.CIAOEGLEABI || ADFDIEICKJC((BBBCBJOMFIE.NIGNAOPNOIE, bAFGDOHJGHK.AEBGIGLHENM), NPCCFMGCDCI))
			{
				continue;
			}
			switch (bAFGDOHJGHK.AMAINBNGKAK.NLCEOGLCJCH)
			{
			case MKHGICGKFKH.EsTargetGuideTrigger:
				LIFKDNGIIHM(BBBCBJOMFIE.NIGNAOPNOIE, bAFGDOHJGHK, NPCCFMGCDCI);
				break;
			case MKHGICGKFKH.EsTargetPositionIn:
			{
				List<int> list = bAFGDOHJGHK.AMAINBNGKAK.EIJHCFIFEOE;
				if (list != null && list.Count >= 4)
				{
					float num = (float)list.get_Item(3) / 100f;
					if (Vector3.Distance(new Vector3((float)list.get_Item(0) / 100f, (float)list.get_Item(1) / 100f, (float)list.get_Item(2) / 100f), DNCPDCJEAIG.FGFGFDDKLPC) < num)
					{
						NJEPOECAEKM(BBBCBJOMFIE.NIGNAOPNOIE, bAFGDOHJGHK, NPCCFMGCDCI);
					}
				}
				break;
			}
			}
		}
	}

	private bool ADFDIEICKJC((uint, uint) JJHIEGJDPCP, float NPCCFMGCDCI)
	{
		if (!JDGJFNFJING.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return false;
		}
		if (NPCCFMGCDCI - value.EGLDNOJICLA < 5f)
		{
			return true;
		}
		JDGJFNFJING.Remove(JJHIEGJDPCP);
		ICGIBJMKKJL.JDBICMFCDPD($"[QuestComp] Quest target request timed out: questId={JJHIEGJDPCP.Item1} targetId={JJHIEGJDPCP.Item2} elapsed={NPCCFMGCDCI - value.EGLDNOJICLA:F2}s progress={value.JNJADJHHPID}");
		return false;
	}

	public override void LPGHBBNLIFA()
	{
		base.LPGHBBNLIFA();
		Singleton<MessageSystemEx>.Instance.AddListener(1010010u, MKMDPCLEGDN);
		Singleton<MessageSystemEx>.Instance.AddListener(NMGEPGLEION.DarKovDisconnectToNormal, IBDCOHPBJEK);
		FGBKLDGJDIJ.ADKHCFAPJPD.BKLNOBHICGJ(MKMDPCLEGDN);
		MKMDPCLEGDN();
	}

	private void FHKFNMALHML()
	{
		HHJLGLJGEBC.Clear();
		List<GHCJGELIJML> list = JCFBEKBMEJI.DALEECININJ?.CPFACOEBHLF?.CELHLAAMEDA();
		if (list != null)
		{
			HHJLGLJGEBC.AddRange(from q in list.Where(MKAOMDHLNED)
				orderby q.NIGNAOPNOIE
				select q);
		}
	}

	private CPFHKHPHGJH KEBOOMCKNAE(GHCJGELIJML BBBCBJOMFIE, BAFGDOHJGHK KLNKAJLCJLM, Vector3 OPADFCOKLIM)
	{
		if (DarKovGameRoot.Ins?.EffectRoot == null || DMAIBPDOCDD.DFEEPCCOFGG == null)
		{
			return null;
		}
		OCPKMAPNEAI eFKLPICPEEE = OCPKMAPNEAI.CPHAJOBJLKL(1126u);
		eFKLPICPEEE.IMJEPJKHLDA = OMJJHMKPEPB.Environment;
		eFKLPICPEEE.OPADFCOKLIM = OPADFCOKLIM;
		HDPNPLCJOLL nBIIGLDBKCP = DMAIBPDOCDD.DFEEPCCOFGG.PADJHECFOCO(eFKLPICPEEE);
		if (!nBIIGLDBKCP.GPLALFMHHMK)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[QuestComp] Failed to play position beacon effect: {1126u}");
			return null;
		}
		GameObject gameObject = nBIIGLDBKCP.OJBADDCFKGM.EDPOGPNNNLI;
		gameObject.name = $"QuestPositionBeacon_{BBBCBJOMFIE.NIGNAOPNOIE}_{KLNKAJLCJLM.AEBGIGLHENM}";
		Transform transform = gameObject.transform.Find("FX/UI_1");
		if (transform == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[QuestComp] Position beacon has no outer ring node: FX/UI_1");
			DMAIBPDOCDD.DFEEPCCOFGG.OFCHJEBIIKP(nBIIGLDBKCP.BJHIGAPDGBP);
			return null;
		}
		Transform transform2 = gameObject.transform.Find("FX/UI_2");
		if (transform2 == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[QuestComp] Position beacon has no icon node: FX/UI_2");
			DMAIBPDOCDD.DFEEPCCOFGG.OFCHJEBIIKP(nBIIGLDBKCP.BJHIGAPDGBP);
			return null;
		}
		ParticleSystemRenderer component = transform.GetComponent<ParticleSystemRenderer>();
		ParticleSystemRenderer component2 = transform2.GetComponent<ParticleSystemRenderer>();
		if (component == null || component2 == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[QuestComp] Position beacon UI nodes have no particle renderer");
			DMAIBPDOCDD.DFEEPCCOFGG.OFCHJEBIIKP(nBIIGLDBKCP.BJHIGAPDGBP);
			return null;
		}
		CPFHKHPHGJH cPFHKHPHGJH = new CPFHKHPHGJH
		{
			NBIIGLDBKCP = nBIIGLDBKCP,
			LHMBOGHKDJF = component,
			BHNCJPPIBEJ = component2
		};
		AGLLHHLIOOL(cPFHKHPHGJH, BBBCBJOMFIE.NLCEOGLCJCH);
		return cPFHKHPHGJH;
	}

	private void MKMDPCLEGDN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		MKMDPCLEGDN();
	}

	private void GHEMPPPGAHG((uint, uint) JJHIEGJDPCP)
	{
		OGFIBFGIINI CS_0024_003C_003E8__locals14 = new OGFIBFGIINI();
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.key = JJHIEGJDPCP;
		if (!OMAACOFNFHF.TryGetValue(CS_0024_003C_003E8__locals14.key, out CS_0024_003C_003E8__locals14.beacon) || CS_0024_003C_003E8__locals14.beacon.DHIAAJDBJLA != null)
		{
			return;
		}
		BAHEIBJLBHI.Remove(CS_0024_003C_003E8__locals14.key);
		GameObject gameObject = CS_0024_003C_003E8__locals14.beacon.MEEDMDMIPFM;
		if (gameObject == null)
		{
			NEOOIEAIKDH(CS_0024_003C_003E8__locals14.beacon);
			OMAACOFNFHF.Remove(CS_0024_003C_003E8__locals14.key);
			return;
		}
		CGBMGEDJEOK.GIHGGCIHBLK(9601168, gameObject, "tkv_scene_interact_mission_flashdisappear");
		Animator component = gameObject.GetComponent<Animator>();
		if (component != null)
		{
			component.Play("End", 0);
		}
		CS_0024_003C_003E8__locals14.beacon.DHIAAJDBJLA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.47f, (object obj) =>
		{
			CS_0024_003C_003E8__locals14.beacon.DHIAAJDBJLA = null;
			NEOOIEAIKDH(CS_0024_003C_003E8__locals14.beacon);
			CS_0024_003C_003E8__locals14._003C_003E4__this.OMAACOFNFHF.Remove(CS_0024_003C_003E8__locals14.key);
		});
	}

	public override void GCOIBHGFMOC()
	{
		JDGJFNFJING.Clear();
		MDKPJGDCPKD.Clear();
		base.GCOIBHGFMOC();
		AIHEKHBLCLK();
		HHJLGLJGEBC.Clear();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1010010u, MKMDPCLEGDN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(NMGEPGLEION.DarKovDisconnectToNormal, IBDCOHPBJEK);
		FGBKLDGJDIJ.ADKHCFAPJPD.MODICEEOPPK(MKMDPCLEGDN);
	}

	private bool MKAOMDHLNED(GHCJGELIJML JBMFNALODFH)
	{
		if (JBMFNALODFH != null)
		{
			return JBMFNALODFH.BFNMHCFDELN == PABGMDOBDPM.Doing;
		}
		return false;
	}

	protected virtual bool JEMFBGMHOLM(uint JIIPEPEMJPO, uint MDGKPNMCALN, FPMEMJGMAJF JJKNCOLEFOO)
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xFC*/;
	}

	private static void AGLLHHLIOOL(CPFHKHPHGJH IOFHDOJCOPG, KLHLNPFLBCH JDHFDOCGBMJ)
	{
		OOJNGADBFIK.DDKIEOPNEJF(JDHFDOCGBMJ, PABGMDOBDPM.CanFinish, out var ONKHCFCMHDE);
		string mDNDIBPPOFD = ONKHCFCMHDE.MDNDIBPPOFD;
		if (IOFHDOJCOPG.MHEOFPKFHEI == mDNDIBPPOFD && IOFHDOJCOPG.BBNGAJEBFHD == ONKHCFCMHDE.BBNGAJEBFHD)
		{
			return;
		}
		Material material = IOFHDOJCOPG.BHNCJPPIBEJ.material;
		if (IOFHDOJCOPG.MHEOFPKFHEI != mDNDIBPPOFD)
		{
			Sprite sprite = (string.IsNullOrEmpty(mDNDIBPPOFD) ? null : PBBDCHLHEGL.EOOJPPCBNLE<Sprite>(mDNDIBPPOFD));
			if (!string.IsNullOrEmpty(mDNDIBPPOFD) && sprite == null)
			{
				PBBDCHLHEGL.DEAGFOOGAHP(mDNDIBPPOFD);
				ICGIBJMKKJL.JDBICMFCDPD("[QuestComp] Failed to load position beacon icon: " + mDNDIBPPOFD);
			}
			if (!string.IsNullOrEmpty(IOFHDOJCOPG.MHEOFPKFHEI))
			{
				PBBDCHLHEGL.DEAGFOOGAHP(IOFHDOJCOPG.MHEOFPKFHEI);
			}
			IOFHDOJCOPG.MHEOFPKFHEI = ((sprite != null) ? mDNDIBPPOFD : string.Empty);
			material.SetTexture(DPKDMGMFOLL, (sprite != null) ? sprite.texture : null);
		}
		IOFHDOJCOPG.BBNGAJEBFHD = ONKHCFCMHDE.BBNGAJEBFHD;
		IOFHDOJCOPG.LHMBOGHKDJF.material.SetColor(DFICIBBLIMH, ONKHCFCMHDE.BBNGAJEBFHD);
		material.SetColor(DFICIBBLIMH, ONKHCFCMHDE.BBNGAJEBFHD);
	}

	private void AIHEKHBLCLK()
	{
		foreach (CPFHKHPHGJH value in OMAACOFNFHF.Values)
		{
			NEOOIEAIKDH(value);
		}
		OMAACOFNFHF.Clear();
		BAHEIBJLBHI.Clear();
		OBLOCAFHGHG.Clear();
	}

	public void FGEMEAAKNNJ(float PHLIBECGKMO)
	{
		HEJDGEOKFMC hEJDGEOKFMC = DMAIBPDOCDD.MHCICDPBNPD;
		if (hEJDGEOKFMC == null || !hEJDGEOKFMC.DPNKNGCHECH())
		{
			return;
		}
		CKCCGCCGMEH cKCCGCCGMEH = DMAIBPDOCDD.GLGAAMDOICB;
		if (cKCCGCCGMEH == null || !cKCCGCCGMEH.CJMIODAMPAK)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		foreach (GHCJGELIJML item in HHJLGLJGEBC)
		{
			KLMNHMNGJPC(item, realtimeSinceStartup);
		}
	}

	private void LIFKDNGIIHM(uint JIIPEPEMJPO, BAFGDOHJGHK IEELGIJIDAL, float NPCCFMGCDCI)
	{
		POLFKFKIBFK pOLFKFKIBFK = IEELGIJIDAL.AMAINBNGKAK;
		if (pOLFKFKIBFK.EIJHCFIFEOE == null || pOLFKFKIBFK.EIJHCFIFEOE.Count == 0 || pOLFKFKIBFK.EIJHCFIFEOE.get_Item(0) <= 0 || pOLFKFKIBFK.MOMDNMIEKKE == null || pOLFKFKIBFK.MOMDNMIEKKE.Count == 0 || pOLFKFKIBFK.MOMDNMIEKKE.get_Item(0) < 0)
		{
			return;
		}
		uint nBLKKEKGAGC = (uint)pOLFKFKIBFK.EIJHCFIFEOE.get_Item(0);
		INDCODIBHHM iNDCODIBHHM = INDCODIBHHM.CPBCCELOMJJ;
		(uint, uint) key = (JIIPEPEMJPO, IEELGIJIDAL.AEBGIGLHENM);
		if (!MDKPJGDCPKD.TryGetValue(key, out var value))
		{
			if (iNDCODIBHHM == null || iNDCODIBHHM.KNHEDNPGMGF(nBLKKEKGAGC) == 0)
			{
				return;
			}
			value = NPCCFMGCDCI + (float)pOLFKFKIBFK.MOMDNMIEKKE.get_Item(0) / 1000f;
			MDKPJGDCPKD.Add(key, value);
		}
		else if (iNDCODIBHHM != null && iNDCODIBHHM.GJKIIPMEHEF >= 0 && !iNDCODIBHHM.IFJABGMAMOB(nBLKKEKGAGC))
		{
			NJEPOECAEKM(JIIPEPEMJPO, IEELGIJIDAL, NPCCFMGCDCI);
			return;
		}
		if (NPCCFMGCDCI >= value)
		{
			NJEPOECAEKM(JIIPEPEMJPO, IEELGIJIDAL, NPCCFMGCDCI);
		}
	}
}

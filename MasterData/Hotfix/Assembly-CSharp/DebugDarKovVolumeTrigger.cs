using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class DebugDarKovVolumeTrigger : DarKovMonoDebugBase<DebugDarKovVolumeTrigger>
{
	private struct HMJHHKDAJEO
	{
		public float FJGEBJEBPJG;

		public uint NKADKGAMLLJ;

		public uint NIGNAOPNOIE;

		public HLLKLCIIBHM APDEAGJFCDI;
	}

	private delegate bool GJOAJGBOPBA(ref CNDHCHGCEMA GIANBBJADPH);

	private const int GBBPDPAOHNJ = 20;

	public bool showGizmos;

	public bool showLabels = true;

	public bool showAabb;

	public float drawDistance = 80f;

	public bool autoRefresh = true;

	public float refreshInterval = 0.5f;

	public bool logEvents = HLPNBCJEGLJ.CJENJAHAGFD;

	[Multiline(14)]
	public string statusText = string.Empty;

	public uint opTriggerId;

	public uint opGroupId;

	private GMFPCIJEOHH BKFLELFKJOC;

	private INDCODIBHHM LCECPIAMKOL;

	private readonly List<HMJHHKDAJEO> PGHOLMOKKCK = new List<HMJHHKDAJEO>(20);

	private readonly StringBuilder OLGPPDJJPGN = new StringBuilder(512);

	private float BPHIIJKBFCD;

	private static readonly GJOAJGBOPBA LBFMNNJBKPG = GBLEOLOKFKF;

	private static readonly GJOAJGBOPBA DJKMHDAFLGJ = DJDKCCKHDNA;

	private static readonly GJOAJGBOPBA ABFAIFLDLHJ = OCCHAEHJJKK;

	public void EHMDJBPDNHP()
	{
		INDCODIBHHM.CPBCCELOMJJ?.LJHKKCHDILE(opTriggerId);
	}

	public void OJHGAFLCGFF()
	{
		statusText = ICNDJMENIBD();
	}

	private static bool GBLEOLOKFKF(ref CNDHCHGCEMA GIANBBJADPH)
	{
		return GIANBBJADPH.BPBGGLJHHIO;
	}

	public void HLCBIOOILAG()
	{
		INDCODIBHHM.CPBCCELOMJJ?.DKACHJPFHAJ(opGroupId, DOPNDNCHIAB: false);
	}

	private static bool OCCHAEHJJKK(ref CNDHCHGCEMA GIANBBJADPH)
	{
		return !GIANBBJADPH.JEKKLONAJKK;
	}

	private string ICNDJMENIBD()
	{
		INDCODIBHHM iNDCODIBHHM = INDCODIBHHM.CPBCCELOMJJ;
		if (iNDCODIBHHM == null)
		{
			return "系统未创建(未进局)";
		}
		OABCCAIDJJH oABCCAIDJJH = iNDCODIBHHM.BFNMHCFDELN;
		CNDHCHGCEMA[] array = oABCCAIDJJH.KGCGOMHGGGG;
		int num = oABCCAIDJJH.PLOJGEPEHHL;
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			if (array[i].JEKKLONAJKK)
			{
				num2++;
			}
		}
		OLGPPDJJPGN.Length = 0;
		OLGPPDJJPGN.Append("难度=").Append(oABCCAIDJJH.GJKIIPMEHEF).Append(" 条数=")
			.Append(num)
			.Append(" 启用=")
			.Append(num2)
			.Append('\n');
		MHMNPGAHPMJ(array, num, "在内", LBFMNNJBKPG);
		MHMNPGAHPMJ(array, num, "Once已耗尽", DJKMHDAFLGJ);
		MHMNPGAHPMJ(array, num, "禁用", ABFAIFLDLHJ);
		OLGPPDJJPGN.Append("最近边沿(新→旧):");
		if (PGHOLMOKKCK.Count == 0)
		{
			OLGPPDJJPGN.Append(" 无");
		}
		for (int num3 = PGHOLMOKKCK.Count - 1; num3 >= 0; num3--)
		{
			HMJHHKDAJEO hMJHHKDAJEO = PGHOLMOKKCK.get_Item(num3);
			OLGPPDJJPGN.Append("\n  t=").Append(hMJHHKDAJEO.FJGEBJEBPJG.ToString("F1")).Append("s [")
				.Append(hMJHHKDAJEO.NKADKGAMLLJ)
				.Append("] 组")
				.Append(hMJHHKDAJEO.NIGNAOPNOIE)
				.Append((hMJHHKDAJEO.APDEAGJFCDI == HLLKLCIIBHM.Enter) ? " 进入" : " 离开");
		}
		return OLGPPDJJPGN.ToString();
	}

	public void CIACOIMEBJL()
	{
		INDCODIBHHM.CPBCCELOMJJ?.GIPBJLHJPOO(opTriggerId, DOPNDNCHIAB: false);
	}

	public void NHPHBMHLEBH()
	{
		INDCODIBHHM.CPBCCELOMJJ?.GIPBJLHJPOO(opTriggerId, DOPNDNCHIAB: true);
	}

	private void Update()
	{
		HLPNBCJEGLJ.CJENJAHAGFD = logEvents;
		if (BKFLELFKJOC == null)
		{
			BKFLELFKJOC = DGGKHAFLNLB;
		}
		INDCODIBHHM iNDCODIBHHM = INDCODIBHHM.CPBCCELOMJJ;
		if (iNDCODIBHHM != LCECPIAMKOL)
		{
			LCECPIAMKOL = iNDCODIBHHM;
			PGHOLMOKKCK.Clear();
			iNDCODIBHHM?.BKLNOBHICGJ(BKFLELFKJOC);
		}
		if (autoRefresh)
		{
			BPHIIJKBFCD += Time.unscaledDeltaTime;
			if (BPHIIJKBFCD >= Mathf.Max(0.1f, refreshInterval))
			{
				BPHIIJKBFCD = 0f;
				statusText = ICNDJMENIBD();
			}
		}
	}

	private void DGGKHAFLNLB(in CFAJBBPKGDM KIEJJIILIIG)
	{
		if (PGHOLMOKKCK.Count >= 20)
		{
			PGHOLMOKKCK.RemoveAt(0);
		}
		PGHOLMOKKCK.Add(new HMJHHKDAJEO
		{
			FJGEBJEBPJG = Time.time,
			NKADKGAMLLJ = KIEJJIILIIG.NKADKGAMLLJ,
			NIGNAOPNOIE = KIEJJIILIIG.NIGNAOPNOIE,
			APDEAGJFCDI = KIEJJIILIIG.APDEAGJFCDI
		});
	}

	private void OnDestroy()
	{
		LCECPIAMKOL?.MODICEEOPPK(BKFLELFKJOC);
		LCECPIAMKOL = null;
	}

	private void MHMNPGAHPMJ(CNDHCHGCEMA[] LKBKJBOPILJ, int CCFNJIAIHMB, string NKBLLIDEIHL, GJOAJGBOPBA LDGMPMNJILM)
	{
		OLGPPDJJPGN.Append(NKBLLIDEIHL).Append(": ");
		bool flag = false;
		for (int i = 0; i < CCFNJIAIHMB; i++)
		{
			if (LDGMPMNJILM(ref LKBKJBOPILJ[i]))
			{
				if (flag)
				{
					OLGPPDJJPGN.Append(", ");
				}
				OLGPPDJJPGN.Append(LKBKJBOPILJ[i].NKADKGAMLLJ);
				flag = true;
			}
		}
		if (!flag)
		{
			OLGPPDJJPGN.Append("无");
		}
		OLGPPDJJPGN.Append('\n');
	}

	internal static bool DJDKCCKHDNA(ref CNDHCHGCEMA GIANBBJADPH)
	{
		if (GIANBBJADPH.BFPDEPBEOAK != GHJBANOJLLM.Once)
		{
			return false;
		}
		bool num = !HLPNBCJEGLJ.DFAAKGNJLNJ(GIANBBJADPH.APDEAGJFCDI, HLLKLCIIBHM.Enter) || GIANBBJADPH.JFKJADCONEN;
		bool flag = !HLPNBCJEGLJ.DFAAKGNJLNJ(GIANBBJADPH.APDEAGJFCDI, HLLKLCIIBHM.Exit) || GIANBBJADPH.AOBHDCGBKKH;
		return num & flag;
	}

	public override string NFOHNMBCPAM()
	{
		return "体积触发器";
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Read out of bounds.*/;
	}

	public void DDFHKMKPGDC()
	{
		INDCODIBHHM.CPBCCELOMJJ?.DKACHJPFHAJ(opGroupId, DOPNDNCHIAB: true);
	}
}

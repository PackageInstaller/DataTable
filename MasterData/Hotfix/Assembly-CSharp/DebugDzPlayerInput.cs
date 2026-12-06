using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.FixedMath;
using LogEngine;
using UnityEngine;

public class DebugDzPlayerInput : DzMonoDebugBase<DebugDzPlayerInput>
{
	[Serializable]
	public struct Command
	{
		[JDIMOFDFJIA]
		public string CommandString;

		public void ELFBCOBLFHH()
		{
			DzMonoDebugBase<DebugDzPlayerInput>.IMEHFOJFKKB.OAFCDALCGPN(CommandString);
		}
	}

	[CompilerGenerated]
	private sealed class AOHHEPPKADE
	{
		public string command;

		public AOHHEPPKADE()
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

		internal bool BPMJGAIOHNH(Command c)
		{
			return c.CommandString == command;
		}
	}

	public HADOPNIGANA debugUnitRecord = new HADOPNIGANA();

	public ICDDKGJGNAI dzUnitInfoParse = new ICDDKGJGNAI();

	private bool IODDDJLDNLH;

	private bool EHICLHDFGKB;

	public int DebugHotRange = 7;

	private const string BOKILGINCHJ = "GM_COMMANDS_KEY";

	private const int FPDOINIOBIG = 5;

	public string m_GmStr = string.Empty;

	private List<Command> AOHIIDNNMMA = new List<Command>();

	private const string EAKEPDMGFKJ = "COORDINATES_KEY_X";

	private const string PKKLHMCPACB = "COORDINATES_KEY_Z";

	private const string MIFCGJCJAHB = "大格子传送";

	public int inputX;

	public int inputZ;

	public uint uniqueID;

	public float modifyRadioSpeed = 1f;

	public override string NFOHNMBCPAM()
	{
		return "暗区玩家工具";
	}

	private void FGBNDBILFIJ(string IPGDKGJKDNO)
	{
		AOHHEPPKADE CS_0024_003C_003E8__locals3 = new AOHHEPPKADE();
		CS_0024_003C_003E8__locals3.command = IPGDKGJKDNO;
		AOHIIDNNMMA.RemoveAll((Command c) => c.CommandString == CS_0024_003C_003E8__locals3.command);
		AOHIIDNNMMA.Insert(0, new Command
		{
			CommandString = CS_0024_003C_003E8__locals3.command
		});
		if (AOHIIDNNMMA.Count > 5)
		{
			AOHIIDNNMMA.RemoveAt(AOHIIDNNMMA.Count - 1);
		}
		BJDGDNHOJBM();
	}

	private void MIHOBEMCJIP()
	{
		PMJLBFEEIMM.IKNENDDKLGA = modifyRadioSpeed;
	}

	private void OLIGDAPLEDD()
	{
		BIFGLCEBMGM();
		NCNLJOAEJGK nCNLJOAEJGK = DKJAJHIHMBN.CHOCBICLEMN(inputX, inputZ);
		if (nCNLJOAEJGK == null)
		{
			LoggerHelper.Error($"无法找到指定地格 = {inputX}|{inputZ}");
		}
		PPAGKCHELEI(nCNLJOAEJGK.HMAFMFPMMAA, nCNLJOAEJGK.PDJKLHDPGMC, nCNLJOAEJGK.KLCPEBDGJAM);
		OMFKACMEDBN();
	}

	private void OnEnable()
	{
		BGCKCOHKLLP();
		if (AOHIIDNNMMA.Count > 0)
		{
			m_GmStr = AOHIIDNNMMA.get_Item(0).CommandString;
		}
		BFKBJNAHEMG();
	}

	public void CNIHACFOKKB()
	{
		JCFBEKBMEJI.OKBKDCDFEII?.ALJNGBEKILL();
	}

	private void OMFKACMEDBN()
	{
	}

	private void OKJNLEJLKNI()
	{
		BDMBBEEBBJP.MDNPKKMHJBN(DebugHotRange);
	}

	private void BFKBJNAHEMG()
	{
	}

	private void BIFGLCEBMGM()
	{
		DzMonoDebugBase<DebugDzGridTools>.IMEHFOJFKKB.BIFGLCEBMGM();
	}

	private void BJDGDNHOJBM()
	{
	}

	private void DKPPGDDFACH()
	{
		if (string.IsNullOrWhiteSpace(m_GmStr))
		{
			LoggerHelper.Error("GM为null");
		}
		else
		{
			OAFCDALCGPN(m_GmStr);
		}
	}

	public static void PPAGKCHELEI(ushort EOBIFIADEGL, ushort KGOLFEDJKOE, fix64 KLCPEBDGJAM)
	{
		ushort num = EOBIFIADEGL;
		ushort num2 = KGOLFEDJKOE;
		int num3 = fix64.EPKDOJLJKKD(KLCPEBDGJAM, fix64.MEKONCAOKFG(100)).MOKLNBFLMFP() / 100;
		Vector3 vector = LAPHFPGPNCG.ECODGCKNFCL(new Vector3((int)num, num3, (int)num2));
		string eFAOABPGIJN = $"1#ForceMove@{vector.x * 100f}@{num3 * 100}@{vector.z * 100f}@0@1";
		DzMonoDebugBase<DebugDzPlayerInput>.IMEHFOJFKKB.OAFCDALCGPN(eFAOABPGIJN);
	}

	private void BGCKCOHKLLP()
	{
	}

	protected override void IMKEABDMKBO(int IKNIIJBFJOC)
	{
		base.IMKEABDMKBO(IKNIIJBFJOC);
		if (IKNIIJBFJOC == -1000001)
		{
			FGBNDBILFIJ(m_GmStr);
		}
	}

	private void LateUpdate()
	{
		if (GJGPDDAFGEK.JKLDDACAEPH() && !(DzMonoDebugBase<DebugDzPlayerInput>.NEHNHKGKEHF != this) && Input.GetKey(KeyCode.LeftAlt))
		{
			if (Input.GetKeyDown(KeyCode.Alpha2))
			{
				BIFGLCEBMGM();
				EHICLHDFGKB = !EHICLHDFGKB;
				DebugCenter.Instance.GGKJCGLJEKO(EBCNKEFEGNE.DarkZoneGoldRun, EHICLHDFGKB);
			}
			else if (Input.GetKeyDown(KeyCode.Alpha3))
			{
				MKELCEEABEM();
				OLIGDAPLEDD();
			}
		}
	}

	public void HDBOPBOOLAF()
	{
		if (uniqueID == 0)
		{
			uniqueID = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.EJNJEKKMDMC;
		}
		if (!DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(uniqueID, out var PLJIMODMACH))
		{
			LoggerHelper.Error($"客户端无法找到 serverId = {uniqueID} 的单位 ");
			return;
		}
		dzUnitInfoParse.EIBHFOGAMMM();
		dzUnitInfoParse.BMHNFIHMHCD(PLJIMODMACH);
		string text = dzUnitInfoParse.CKJJKFLLPIE();
		LoggerHelper.Error("Debug 信息输出 = " + text);
	}

	private void MKELCEEABEM()
	{
	}
}

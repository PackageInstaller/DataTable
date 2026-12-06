using System;
using System.Xml;
using UnityEngine;

public class LTEChangeCoverWarning : LevelTriggerEventBase
{
	public DDILEODAMJI changeType;

	public int aimCoverGoupId;

	public int countDownTurnCount = 1;

	public int countDownSideOp = 1;

	private const string BOCINKLLOFM = "cover_group_guid";

	public int KLEGEEBGODI
	{
		get
		{
			return countDownSideOp switch
			{
				0 => 0, 
				1 => 1, 
				2 => 2, 
				3 => 4, 
				4 => 8, 
				_ => 1, 
			};
		}
		set
		{
			switch ((StageSide)value)
			{
			case StageSide.Player1:
				countDownSideOp = 1;
				break;
			case StageSide.Player2:
				countDownSideOp = 2;
				break;
			case StageSide.Player3:
				countDownSideOp = 3;
				break;
			case StageSide.Player4:
				countDownSideOp = 4;
				break;
			default:
				countDownSideOp = 0;
				break;
			}
		}
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 37.ToString());
		string value = $"{0}:{(int)changeType}:{aimCoverGoupId}:{countDownTurnCount}:{countDownSideOp}";
		JJFCCPGGFEN.SetAttribute("args", value);
		return true;
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eChangeCoverObjectWarning;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		if (int.Parse(JJFCCPGGFEN.GetAttribute("type")) == (int)GJPJBIGBCKM)
		{
			changeType = (DDILEODAMJI)Enum.Parse(typeof(DDILEODAMJI), JJFCCPGGFEN.GetAttribute("changeType"));
			aimCoverGoupId = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "coverGoupId");
			countDownTurnCount = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "countDownTurn");
			countDownSideOp = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "countDownsideOp");
			mEventData = new ABGBPOFKNJA();
			mEventData.GJPJBIGBCKM = FNPCDMBDLHL.eChangeCoverObjectWarning;
			PNHMAIMCHNL(JJFCCPGGFEN);
		}
	}

	public GameObject KMDDCDBCFIL(uint FODFCDFMHCG)
	{
		//Discarded unreachable code: IL_0018, IL_0026, IL_0046, IL_004c, IL_004e
		//IL_0054: Invalid comparison between Unknown and I8
		//IL_000d: Invalid comparison between I4 and Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I8
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error near IL_0006: starg 61 (out-of-bounds)*/;
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_0046*/;
		}
		if (5 <= (int)/*Error near IL_000b: ldloc 60 (out-of-bounds)*/)
		{
			/*Error: Could not find block for branch target IL_004c*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ >= /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ > /*Error near IL_0016: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_004e*/;
		}
		if ((long)/*Error near IL_0021: Stack underflow*/ >= 4480269327025068341L)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (uint)/*Error near IL_0022: Stack underflow*/;
			/*Error near IL_0022: Unknown opcode: 0xF1*/;
		}
	}

	public uint DMAFMJONKLL(GameObject FNFMIPPJCJN)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 45.ToString());
		PLDPOFHAAMB.SetAttribute("changeType", changeType.ToString());
		PLDPOFHAAMB.SetAttribute("coverGoupId", aimCoverGoupId.ToString());
		PLDPOFHAAMB.SetAttribute("countDownTurn", countDownTurnCount.ToString());
		PLDPOFHAAMB.SetAttribute("countDownsideOp", countDownSideOp.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}
}

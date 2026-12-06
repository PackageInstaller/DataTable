public class DebugDarKovSimulationTest : DarKovMonoDebugBase<DebugDarKovSimulationTest>
{
	private const string BKKHPDHIBKC = "据枪";

	public uint CurrentTac;

	public bool AutoTac;

	public uint TacEnterTime;

	public uint TacDurationTime;

	private const string ABCFPDFFEMN = "状态散布";

	public uint CurrentStateSpread;

	public uint WalkSpreadCor;

	public uint RunSpreadCor;

	public uint RollSpreadCor;

	public uint StateShrinkSpeed;

	private const string ECHAJCMCGHH = "开火迟滞";

	public uint CurrentSimulationTurn;

	public uint TurnTacAngleThreshold;

	public uint TurnTacAngleSpeed;

	public uint TurnTacAngleInertia;

	public uint TurnTacTimeLimit;

	public uint TurnAngleSpeedRecenter;

	public override string NFOHNMBCPAM()
	{
		return "枪械拟真";
	}

	private void BAPJBKJNIAA()
	{
		if (PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL == null || PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.GOOJKACKHMK.NBMIGHOOAMB == null)
		{
			return;
		}
		if (CurrentSimulationTurn == 0)
		{
			CurrentSimulationTurn = PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.GOOJKACKHMK.NBMIGHOOAMB.JJJGGHICLLA.BGCHLMPDLKK;
		}
		if (CurrentSimulationTurn != 0)
		{
			GBGPNHGAJNN dataById = LKPKEOCIFAI.KCJALEFLCPE.GetDataById(CurrentSimulationTurn);
			if (dataById != null)
			{
				TurnTacAngleThreshold = dataById.EPCLKKMLIGM;
				TurnTacAngleSpeed = dataById.KPHOFLLPCED;
				TurnTacAngleInertia = dataById.PAJKINGCJIK;
				TurnTacTimeLimit = dataById.IPGKHIJLAOO;
				TurnAngleSpeedRecenter = dataById.LHELAJGKGPD;
			}
		}
		else
		{
			TurnTacAngleThreshold = 0u;
			TurnTacAngleSpeed = 0u;
			RollSpreadCor = 0u;
			TurnTacTimeLimit = 0u;
			TurnAngleSpeedRecenter = 0u;
		}
	}

	private void KNDKFCGDINC()
	{
		if (CurrentTac != 0 && PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL != null && PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.GOOJKACKHMK.NBMIGHOOAMB != null)
		{
			if (CurrentTac != PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.GOOJKACKHMK.NBMIGHOOAMB.JJJGGHICLLA.ODGFKHNOECE)
			{
				PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.GOOJKACKHMK.NBMIGHOOAMB.JJJGGHICLLA.ODGFKHNOECE = CurrentTac;
			}
			NOKDALEEMFG dataById = LKPKEOCIFAI.DMPLGEKOIPL.GetDataById(CurrentTac);
			if (dataById != null)
			{
				dataById.DMFENIGJEMD = (AutoTac ? 1u : 0u);
				dataById.BCDOMBOHNFF = TacEnterTime;
				dataById.HPOAFCFHGPN = TacDurationTime;
			}
		}
	}

	private void ONLMLGBNJMC()
	{
		if (PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL == null || PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.GOOJKACKHMK.NBMIGHOOAMB == null)
		{
			return;
		}
		if (CurrentTac == 0)
		{
			CurrentTac = PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.GOOJKACKHMK.NBMIGHOOAMB.JJJGGHICLLA.PDOFPBJLGCG;
		}
		if (CurrentTac != 0)
		{
			NOKDALEEMFG dataById = LKPKEOCIFAI.DMPLGEKOIPL.GetDataById(CurrentTac);
			if (dataById != null)
			{
				AutoTac = dataById.DMFENIGJEMD == 1;
				TacEnterTime = dataById.BCDOMBOHNFF;
				TacDurationTime = dataById.HPOAFCFHGPN;
			}
		}
		else
		{
			AutoTac = false;
			TacEnterTime = 0u;
			TacDurationTime = 0u;
		}
	}

	private void DPEPKFNMEBD()
	{
		if (PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL == null || PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.GOOJKACKHMK.NBMIGHOOAMB == null)
		{
			return;
		}
		if (CurrentStateSpread == 0)
		{
			CurrentStateSpread = PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.GOOJKACKHMK.NBMIGHOOAMB.JJJGGHICLLA.KENMIMNJJFF;
		}
		if (CurrentStateSpread != 0)
		{
			BGPPBPIBLCI dataById = LKPKEOCIFAI.IMEDMNHJGKL.GetDataById(CurrentStateSpread);
			if (dataById != null)
			{
				WalkSpreadCor = dataById.PBMJPIBAMED;
				RunSpreadCor = dataById.DHHLCLHMEHC;
				RollSpreadCor = dataById.HAMIHNMFPNK;
				StateShrinkSpeed = dataById.OKBPBNPDNPC;
			}
		}
		else
		{
			WalkSpreadCor = 0u;
			RunSpreadCor = 0u;
			RollSpreadCor = 0u;
			StateShrinkSpeed = 0u;
		}
	}

	private void PFLAFHODFEJ()
	{
		if (CurrentSimulationTurn != 0 && PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL != null && PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.GOOJKACKHMK.NBMIGHOOAMB != null)
		{
			if (CurrentSimulationTurn != PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.GOOJKACKHMK.NBMIGHOOAMB.JJJGGHICLLA.BGCHLMPDLKK)
			{
				PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.GOOJKACKHMK.NBMIGHOOAMB.JJJGGHICLLA.BGCHLMPDLKK = CurrentSimulationTurn;
			}
			GBGPNHGAJNN dataById = LKPKEOCIFAI.KCJALEFLCPE.GetDataById(CurrentSimulationTurn);
			if (dataById != null)
			{
				dataById.EPCLKKMLIGM = TurnTacAngleThreshold;
				dataById.KPHOFLLPCED = TurnTacAngleSpeed;
				dataById.PAJKINGCJIK = TurnTacAngleInertia;
				dataById.IPGKHIJLAOO = TurnTacTimeLimit;
				dataById.LHELAJGKGPD = TurnAngleSpeedRecenter;
			}
		}
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void GGGFMJDAEBO()
	{
		if (CurrentStateSpread != 0 && PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL != null && PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.GOOJKACKHMK.NBMIGHOOAMB != null)
		{
			if (CurrentStateSpread != PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.GOOJKACKHMK.NBMIGHOOAMB.JJJGGHICLLA.MPGDCEHMLCB)
			{
				PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.GOOJKACKHMK.NBMIGHOOAMB.JJJGGHICLLA.MPGDCEHMLCB = CurrentStateSpread;
			}
			BGPPBPIBLCI dataById = LKPKEOCIFAI.IMEDMNHJGKL.GetDataById(CurrentStateSpread);
			if (dataById != null)
			{
				dataById.PBMJPIBAMED = WalkSpreadCor;
				dataById.DHHLCLHMEHC = RunSpreadCor;
				dataById.HAMIHNMFPNK = RollSpreadCor;
				dataById.OKBPBNPDNPC = StateShrinkSpeed;
			}
		}
	}
}

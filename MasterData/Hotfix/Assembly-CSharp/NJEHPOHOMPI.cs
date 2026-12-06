using System;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

public class NJEHPOHOMPI : KBBBPPJHKBI, FLLFKOEHIMD
{
	private BehaviorTree APPFPJFMHHA;

	private BehaviorSource GNBEFIILODL;

	private bool EDNDEEGOMMN;

	public string HEAKDELLBPK
	{
		get
		{
			return APPFPJFMHHA?.displayName ?? string.Empty;
		}
		set
		{
			if (APPFPJFMHHA != null)
			{
				APPFPJFMHHA.displayName = value;
			}
		}
	}

	public bool PKDGPAJBEAC => APPFPJFMHHA?.IsBehaviorEnabled() ?? false;

	public void COIOMOCBBIF()
	{
		if (APPFPJFMHHA != null && !EDNDEEGOMMN)
		{
			APPFPJFMHHA?.ClearSharedVar();
		}
	}

	public void IOPJNKHJBHE(bool DOPNDNCHIAB)
	{
	}

	public void ENFEBBKHNAK(string JJHIEGJDPCP, object IMBDBDFDNLH)
	{
		if (APPFPJFMHHA != null && !EDNDEEGOMMN)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"BehaviorTreeAdapter SetVariableValue{IMBDBDFDNLH}");
			APPFPJFMHHA.DarKovBtComp = IMBDBDFDNLH;
		}
	}

	public void DFJNKEOFMBJ()
	{
		if (APPFPJFMHHA != null && !EDNDEEGOMMN)
		{
			APPFPJFMHHA?.DisableBehavior(TaskStatus.Running);
		}
	}

	public NOBKLELMNGC EDMKADCEENG()
	{
		return new NOBKLELMNGC
		{
			KMLJHCBMOMO = "BehaviorTreeAdapter",
			HEAKDELLBPK = HEAKDELLBPK,
			PKCCANECNDN = ((GNBEFIILODL != null) ? GNBEFIILODL.behaviorName : string.Empty),
			NHGPMDCOOOF = MNKLOOAGPPK.BehaviorDesigner.ToString(),
			OKNPJEMAEGG = 0u,
			PKDGPAJBEAC = PKDGPAJBEAC,
			HAKOBIMMNMC = EDNDEEGOMMN,
			EJHIEFHFBMA = (APPFPJFMHHA != null),
			BKJIIAEEOIO = ((APPFPJFMHHA != null) ? APPFPJFMHHA.ExecutionStatus.ToString() : string.Empty)
		};
	}

	public void FKBEHNIDJED()
	{
		if (EDNDEEGOMMN)
		{
			return;
		}
		try
		{
			APPFPJFMHHA?.Clear();
			APPFPJFMHHA?.Dispose();
			APPFPJFMHHA = null;
			GNBEFIILODL = null;
			EDNDEEGOMMN = true;
		}
		catch (Exception ex)
		{
			Debug.LogError("BehaviorTreeAdapter Dispose failed: " + ex.Message);
		}
	}

	public void Update()
	{
		if (APPFPJFMHHA != null && !EDNDEEGOMMN)
		{
			APPFPJFMHHA?.Update();
		}
	}

	public SharedVariable PECMIOKOFMN(string LOFOELMBDBM)
	{
		if (APPFPJFMHHA == null || EDNDEEGOMMN)
		{
			return null;
		}
		return APPFPJFMHHA?.GetVariable(LOFOELMBDBM);
	}

	public void COIKJIIBBMK()
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((int[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
		/*Error near IL_0003: Unknown opcode: 0xA8*/;
	}

	public NJEHPOHOMPI(BehaviorSource FMGBCAOKFJB)
	{
		GNBEFIILODL = FMGBCAOKFJB;
		ICGIBJMKKJL.HCACLDKOOCC("BehaviorTreeAdapter Initialize");
	}

	public void OHEBMCOGPMD()
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((int[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
		/*Error near IL_0003: Unknown opcode: 0xA8*/;
	}

	public void NPDMGKJOMDO()
	{
		if (GNBEFIILODL != null && !EDNDEEGOMMN)
		{
			APPFPJFMHHA = BehaviorTree.Create(GNBEFIILODL);
			ICGIBJMKKJL.HCACLDKOOCC($"BehaviorTreeAdapter Initialize{APPFPJFMHHA != null}");
		}
	}
}

using System.Collections.Generic;
using System.Reflection;
using MiniGames.TpsShoot;
using UnityEngine;

[DefaultMember("Item")]
public class FPFJNNFJKFB : DIDHDFKLOEP, Enemy.PKMHHLPGCCE
{
	private Dictionary<uint, float> DNEOBDIHAFM = new Dictionary<uint, float>();

	private bool OAPOAJKDDHM;

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public float JOKJKBCBJAG(NANILKEGECB JJHIEGJDPCP)
	{
		return this.JOKJKBCBJAG((uint)JJHIEGJDPCP);
	}

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public float JOKJKBCBJAG(uint JJHIEGJDPCP)
	{
		if (!DNEOBDIHAFM.ContainsKey(JJHIEGJDPCP))
		{
			return 0f;
		}
		return DNEOBDIHAFM.get_Item(JJHIEGJDPCP);
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (!OAPOAJKDDHM)
		{
			return;
		}
		OAPOAJKDDHM = false;
		DNEOBDIHAFM.Clear();
		foreach (DCDLBALJGAL item in LKPKEOCIFAI.DFFBGBCDNDM.GetList())
		{
			DNEOBDIHAFM.set_Item(item.IHCHOJFOAAJ, 0f);
		}
		foreach (DIDHDFKLOEP item2 in AGFOOEIJDHF.JMEDLDNLIMN())
		{
			if (item2 is NIAAFHGOMDK nIAAFHGOMDK)
			{
				nIAAFHGOMDK.IMJDPLAPONH(DNEOBDIHAFM);
			}
		}
	}

	public override void PPDFDNHBAIB()
	{
	}

	public int EGGIKNAFNIG(Character NDAJIJLLPDN, int LOKMLJIFKIO, Collider BNJHBAFAOPD)
	{
		if (this.JOKJKBCBJAG(NANILKEGECB.Prohibit_Damage) > 0f)
		{
			return 0;
		}
		return LOKMLJIFKIO;
	}

	public override void FAGHHFMMNLH()
	{
		DNEOBDIHAFM.Clear();
		OAPOAJKDDHM = true;
	}

	public override void MGNDPPLEBDM(DEDEPKJMNDP ILCDDLDDHCM, object AAIHONDHEGA)
	{
		if (ILCDDLDDHCM == DEDEPKJMNDP.OnBuffChanged)
		{
			OAPOAJKDDHM = true;
		}
	}
}

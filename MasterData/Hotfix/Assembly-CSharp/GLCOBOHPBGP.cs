using RootMotion.FinalIK;
using UnityEngine;

public class GLCOBOHPBGP : JFJBHMNCMHP
{
	private BuffSelectorAimIK PAMFGPEEDAH;

	private IK AHECFIFPFIK;

	private IKSolverHeuristic KMHDDMMIADK;

	private BuffSelectorAimIK.BuffSelectorData GFGFFEOFBBC;

	private bool AAFMDLHMOGA;

	public override bool DOPNDNCHIAB
	{
		get
		{
			return AHECFIFPFIK?.enabled ?? false;
		}
		set
		{
			if (AHECFIFPFIK != null)
			{
				AHECFIFPFIK.enabled = value;
			}
		}
	}

	public override Transform KKGEHCPMFDC
	{
		get
		{
			if (KMHDDMMIADK != null)
			{
				return KMHDDMMIADK.target;
			}
			return null;
		}
		set
		{
			if (KMHDDMMIADK != null)
			{
				KMHDDMMIADK.target = value;
			}
		}
	}

	public override float KEGGDENOAGC
	{
		get
		{
			if (KMHDDMMIADK != null)
			{
				return KMHDDMMIADK.IKPositionWeight;
			}
			return 0f;
		}
		set
		{
			if (KMHDDMMIADK != null)
			{
				KMHDDMMIADK.IKPositionWeight = value;
			}
		}
	}

	public override bool AFFJPPPMDLD => AAFMDLHMOGA;

	public void OPGDMBHHOMF(int JDIOPLGDMBD, bool IHEKCGGONFF)
	{
		if (!AFFJPPPMDLD || !(IHEKCGGONFF ? (GFGFFEOFBBC.BuffId == JDIOPLGDMBD) : (GFGFFEOFBBC.BuffId != JDIOPLGDMBD)))
		{
			return;
		}
		int num = ((!IHEKCGGONFF) ? JDIOPLGDMBD : 0);
		BuffSelectorAimIK.BuffSelectorData[] iKSelector = PAMFGPEEDAH.IKSelector;
		foreach (BuffSelectorAimIK.BuffSelectorData buffSelectorData in iKSelector)
		{
			if (buffSelectorData.BuffId == num)
			{
				KEGGDENOAGC = 0f;
				DOPNDNCHIAB = false;
				AAFPLIOHCOE(buffSelectorData);
				break;
			}
		}
	}

	private void AAFPLIOHCOE(BuffSelectorAimIK.BuffSelectorData JCOPCJLFEOJ)
	{
		GFGFFEOFBBC = JCOPCJLFEOJ;
		AHECFIFPFIK = JCOPCJLFEOJ.IK;
		KMHDDMMIADK = AHECFIFPFIK?.DHGJKKAFHDN() as IKSolverHeuristic;
		AAFMDLHMOGA = KMHDDMMIADK != null;
		DOPNDNCHIAB = true;
		if (!AAFMDLHMOGA)
		{
			Debug.LogError("BuffSelector IK 设置错误");
		}
	}

	public override float AFPJDOKPJKH()
	{
		if (AHECFIFPFIK is GFAimIK gFAimIK)
		{
			return GLOHNDDICHG.OEOEOIIONHD(Vector3.forward, gFAimIK.initialDirection);
		}
		return base.AFPJDOKPJKH();
	}

	public override void AAOMNENONNM()
	{
		if (AFFJPPPMDLD && AHECFIFPFIK != null)
		{
			AHECFIFPFIK.AAOMNENONNM();
		}
	}

	public override void JMGMLGCOFKL(Vector3 OLFDNCCMMIL)
	{
		if (AHECFIFPFIK is GFAimIK gFAimIK)
		{
			gFAimIK.initialDirection = OLFDNCCMMIL;
		}
	}

	public GLCOBOHPBGP(BuffSelectorAimIK EFBFDJBIPKB)
	{
		PAMFGPEEDAH = EFBFDJBIPKB;
		AAFMDLHMOGA = false;
		for (int i = 0; i < EFBFDJBIPKB.IKSelector?.Length; i++)
		{
			if (EFBFDJBIPKB.IKSelector[i].BuffId == 0 && EFBFDJBIPKB.IKSelector[i].IK != null)
			{
				AAFPLIOHCOE(EFBFDJBIPKB.IKSelector[i]);
				break;
			}
		}
		if (!AAFMDLHMOGA)
		{
			NKPCJIMOOLG.HCACLDKOOCC("BuffSelector没有配置初始IK");
		}
	}
}

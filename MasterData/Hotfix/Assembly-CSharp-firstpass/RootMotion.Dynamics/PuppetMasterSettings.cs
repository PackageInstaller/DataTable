using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.Dynamics;

[AddComponentMenu("Scripts/RootMotion.Dynamics/PuppetMaster/PuppetMaster Settings")]
public class PuppetMasterSettings : Singleton<PuppetMasterSettings>
{
	[Serializable]
	public class PuppetUpdateLimit
	{
		[Range(1f, 100f)]
		public int puppetsPerFrame;

		private int index;

		public bool Update(List<PuppetMaster> PPGCJNDKELB, PuppetMaster IODHGLEDMGI)
		{
			if (puppetsPerFrame >= PPGCJNDKELB.Count)
			{
				return true;
			}
			if (index >= PPGCJNDKELB.Count)
			{
				return false;
			}
			for (int i = 0; i < puppetsPerFrame; i++)
			{
				int num = index + i;
				if (num >= PPGCJNDKELB.Count)
				{
					num -= PPGCJNDKELB.Count;
				}
				if (PPGCJNDKELB.get_Item(num) == IODHGLEDMGI)
				{
					return true;
				}
			}
			return false;
		}

		public PuppetUpdateLimit()
		{
			puppetsPerFrame = 100;
		}

		public void DNGKFEIIPPF(int KDLAGBMGEBB)
		{
			index += puppetsPerFrame;
			if (index >= KDLAGBMGEBB)
			{
				index -= KDLAGBMGEBB;
			}
		}
	}

	[Header("Optimizations")]
	public PuppetUpdateLimit kinematicCollidersUpdateLimit = new PuppetUpdateLimit();

	public PuppetUpdateLimit freeUpdateLimit = new PuppetUpdateLimit();

	public PuppetUpdateLimit fixedUpdateLimit = new PuppetUpdateLimit();

	public bool collisionStayMessages = true;

	public bool collisionExitMessages = true;

	public float activePuppetCollisionThresholdMlp;

	[CompilerGenerated]
	private int DKLOBJHHEDM__BackingField;

	[CompilerGenerated]
	private int BHLHOJNBPJN__BackingField;

	[CompilerGenerated]
	private int DAEKDKOPOBK__BackingField;

	private List<PuppetMaster> DGGAGPHKAMD = new List<PuppetMaster>();

	public int KIEECMFABCE
	{
		[CompilerGenerated]
		get
		{
			return DKLOBJHHEDM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DKLOBJHHEDM__BackingField = value;
		}
	}

	public int NKEDFGFBIGO
	{
		[CompilerGenerated]
		get
		{
			return BHLHOJNBPJN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BHLHOJNBPJN__BackingField = value;
		}
	}

	public int FKEJKAHHFMN
	{
		[CompilerGenerated]
		get
		{
			return DAEKDKOPOBK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DAEKDKOPOBK__BackingField = value;
		}
	}

	public List<PuppetMaster> PPGCJNDKELB => DGGAGPHKAMD;

	public bool EMAANINLHKE(PuppetMaster IODHGLEDMGI)
	{
		return kinematicCollidersUpdateLimit.Update(DGGAGPHKAMD, IODHGLEDMGI);
	}

	public bool NOBJFHEMPGG(PuppetMaster IODHGLEDMGI)
	{
		return freeUpdateLimit.Update(DGGAGPHKAMD, IODHGLEDMGI);
	}

	private void FixedUpdate()
	{
		fixedUpdateLimit.DNGKFEIIPPF(DGGAGPHKAMD.Count);
	}

	private void Update()
	{
		KIEECMFABCE = 0;
		NKEDFGFBIGO = 0;
		FKEJKAHHFMN = 0;
		foreach (PuppetMaster item in DGGAGPHKAMD)
		{
			if (item.JLDANEKNAAH && item.isActiveAndEnabled)
			{
				KIEECMFABCE++;
			}
			if (item.mode == PuppetMaster.Mode.Kinematic)
			{
				NKEDFGFBIGO++;
			}
			if ((item.mode == PuppetMaster.Mode.Disabled && !item.JLDANEKNAAH) || !item.isActiveAndEnabled)
			{
				FKEJKAHHFMN++;
			}
		}
		freeUpdateLimit.DNGKFEIIPPF(DGGAGPHKAMD.Count);
		kinematicCollidersUpdateLimit.DNGKFEIIPPF(DGGAGPHKAMD.Count);
	}

	public void GNCHLMIOCBK(PuppetMaster IODHGLEDMGI)
	{
		DGGAGPHKAMD.Remove(IODHGLEDMGI);
	}

	public bool HOOANDNMLNI(PuppetMaster IODHGLEDMGI)
	{
		return fixedUpdateLimit.Update(DGGAGPHKAMD, IODHGLEDMGI);
	}

	public void HBADCEFODGB(PuppetMaster IODHGLEDMGI)
	{
		if (!DGGAGPHKAMD.Contains(IODHGLEDMGI))
		{
			DGGAGPHKAMD.Add(IODHGLEDMGI);
		}
	}
}

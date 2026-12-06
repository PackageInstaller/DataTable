using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Serialization;

namespace AVG3DSystem;

public class AVG3DConfig : MonoBehaviour
{
	[SerializeField]
	private AVG3DEngine engine;

	[CompilerGenerated]
	private float GFHGKAKNHHN__BackingField = 0.5f;

	[SerializeField]
	private float sendCharWaitSecMax = 0.2f;

	[SerializeField]
	private bool useMessageSpeedRead;

	[SerializeField]
	[FormerlySerializedAs("skipSpped")]
	private float skipSpeed = 20f;

	[Range(0f, 1f)]
	[SerializeField]
	private float messageSpeed = 0.1f;

	[CompilerGenerated]
	private bool CBPDNOOGDAB__BackingField = true;

	private bool LCDCNNFFDHJ;

	private bool CDIKILDINMC = true;

	private bool KNGIMLCNKKM;

	public bool isAutoBrPagePaused;

	[SerializeField]
	private float lipsThresholdMulti = 1f;

	[Tooltip("是否优先读取 avg3d_content 表中的文本内容。否，则直接读取.json中的文本")]
	[SerializeField]
	private bool preferAvg3DContentText = true;

	[CompilerGenerated]
	private bool DAEIFLNPMJM__BackingField = true;

	[CompilerGenerated]
	private bool CAGMKIKNGAO__BackingField = true;

	[CompilerGenerated]
	private bool NPDIPKAJIDI__BackingField = true;

	[CompilerGenerated]
	private bool HAAKPFKOCJD__BackingField = true;

	public AVG3DEngine AFCNKFAELJK => engine;

	public float DMKDOEPOGCM
	{
		[CompilerGenerated]
		get
		{
			return GFHGKAKNHHN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GFHGKAKNHHN__BackingField = value;
		}
	}

	public float PCGELGBJLMB => skipSpeed;

	public float GAJAIDHHDLI
	{
		get
		{
			return messageSpeed;
		}
		set
		{
			messageSpeed = value;
		}
	}

	public bool NBKJEBIIDAL
	{
		[CompilerGenerated]
		get
		{
			return CBPDNOOGDAB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CBPDNOOGDAB__BackingField = value;
		}
	}

	public bool ILCJFAFDINH
	{
		get
		{
			return LCDCNNFFDHJ;
		}
		set
		{
			LCDCNNFFDHJ = value;
		}
	}

	public bool CDMFIAJFILN
	{
		get
		{
			if (ILCJFAFDINH)
			{
				return false;
			}
			return CDIKILDINMC;
		}
		set
		{
			CDIKILDINMC = value;
		}
	}

	public bool LOBBBCCNBKF
	{
		get
		{
			if (ILCJFAFDINH)
			{
				return true;
			}
			return KNGIMLCNKKM;
		}
		set
		{
			KNGIMLCNKKM = value;
			engine.BOMPOBOAJCD();
		}
	}

	public bool BLMIFFFMNDC => KNGIMLCNKKM;

	public float NOJAFMGEBMM => lipsThresholdMulti;

	public bool BPFJJNPBMHB => preferAvg3DContentText;

	public bool NPDAPFPACPI
	{
		[CompilerGenerated]
		get
		{
			return DAEIFLNPMJM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DAEIFLNPMJM__BackingField = value;
		}
	}

	public bool HDHJJDOJLOG
	{
		[CompilerGenerated]
		get
		{
			return CAGMKIKNGAO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CAGMKIKNGAO__BackingField = value;
		}
	}

	public bool LMAKKJFFLEA
	{
		[CompilerGenerated]
		get
		{
			return NPDIPKAJIDI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NPDIPKAJIDI__BackingField = value;
		}
	}

	public bool CAEEIDKOHMD
	{
		[CompilerGenerated]
		get
		{
			return HAAKPFKOCJD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HAAKPFKOCJD__BackingField = value;
		}
	}

	public void NIJCKENBIHJ()
	{
		NBKJEBIIDAL = true;
		KNGIMLCNKKM = false;
		CDIKILDINMC = true;
		LCDCNNFFDHJ = false;
		lipsThresholdMulti = 1f;
		NPDAPFPACPI = true;
		HDHJJDOJLOG = true;
		LMAKKJFFLEA = true;
		CAEEIDKOHMD = true;
	}

	internal void JNGEEGEOFCI()
	{
		KNGIMLCNKKM = isAutoBrPagePaused;
	}

	public float FGFJPNIGAIG()
	{
		_ = 3;
		/*Error near IL_0001: Invalid branch target*/;
	}

	public void FJAMFMFDBHL()
	{
		KNGIMLCNKKM = !KNGIMLCNKKM;
	}

	public void OKJPIALLPEA()
	{
	}

	public bool CFNIPCAJDJF()
	{
		return true;
	}

	internal void HEAHGBMBIPL()
	{
		isAutoBrPagePaused = KNGIMLCNKKM;
		KNGIMLCNKKM = false;
	}

	public bool MLICKOMEAPI()
	{
		if (AFCNKFAELJK == null || AFCNKFAELJK.IBLHFEPPAHI == null || AFCNKFAELJK.IBLHFEPPAHI.MetaData == null || AFCNKFAELJK.IBLHFEPPAHI.MetaData.AEMNNNLIDJP == null)
		{
			return true;
		}
		if (AFCNKFAELJK.IBLHFEPPAHI.MetaData.AEMNNNLIDJP.ACKJBOEOCOA != 7)
		{
			return AFCNKFAELJK.IBLHFEPPAHI.MetaData.AEMNNNLIDJP.ACKJBOEOCOA != 8;
		}
		return false;
	}
}

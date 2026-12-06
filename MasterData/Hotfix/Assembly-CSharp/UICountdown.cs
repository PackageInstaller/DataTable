using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class UICountdown : MonoBehaviour
{
	public enum PMBPDLGCNOF
	{
		DefaultShow,
		SecondShow,
		MinuteSecondShow
	}

	[CompilerGenerated]
	private bool FAGNHPIFHGB__BackingField;

	[CompilerGenerated]
	private bool APBJHDNBENA__BackingField;

	[CompilerGenerated]
	private bool HBFMIKLJELA__BackingField;

	[SerializeField]
	private long _targetTimestamp;

	private long PIMKDMMHAEB;

	private Text HKALECDKCIC;

	private string GKHIGCHJCKA = "{0}:{1}:{2}";

	private Action<bool> FHEENGKLGBM;

	public int hitID;

	private string AMBNCDJNBOE = "{0}";

	public PMBPDLGCNOF showType;

	private float MKLGCENPBKL;

	private float? JACGBCGLMAM;

	public bool FKHCDFCGPHF
	{
		[CompilerGenerated]
		get
		{
			return FAGNHPIFHGB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FAGNHPIFHGB__BackingField = value;
		}
	}

	public bool CHBHOPHEGHL
	{
		[CompilerGenerated]
		get
		{
			return APBJHDNBENA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			APBJHDNBENA__BackingField = value;
		}
	}

	public bool GABIINNFGKN
	{
		[CompilerGenerated]
		get
		{
			return HBFMIKLJELA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HBFMIKLJELA__BackingField = value;
		}
	}

	public void GJLDJFJBMNM(string BBKGLKJHKAJ)
	{
		AMBNCDJNBOE = BBKGLKJHKAJ;
	}

	public void MABAKADPOBA()
	{
		GABIINNFGKN = false;
		_targetTimestamp += (int)MKLGCENPBKL + 1;
		MKLGCENPBKL = 0f;
	}

	public void CPMCBPFCNGL(int GIANBBJADPH)
	{
		showType = (PMBPDLGCNOF)GIANBBJADPH;
	}

	private void OnDestroy()
	{
		OEFAIECECGB();
	}

	public void ABFOOFJFPPN(long JLKKOINJCJM)
	{
		_targetTimestamp = JLKKOINJCJM;
	}

	public void FANBMNGPLKC()
	{
		GABIINNFGKN = true;
	}

	public void LANABCFKEAD(Action<bool> JJKNCOLEFOO)
	{
		FHEENGKLGBM = JJKNCOLEFOO;
	}

	public void ONOAKCNHNOI(int IHCHOJFOAAJ)
	{
		hitID = IHCHOJFOAAJ;
		MNKHPIEANNE();
	}

	public void GMBABDPHHIL(long JLKKOINJCJM)
	{
		if (JLKKOINJCJM > 0)
		{
			if (HKALECDKCIC == null)
			{
				HKALECDKCIC = GetComponent<Text>();
			}
			_targetTimestamp = JLKKOINJCJM;
			PIMKDMMHAEB = (int)(JLKKOINJCJM - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
			if (PIMKDMMHAEB <= 0)
			{
				MHCAPAGLPFH();
				return;
			}
			FKHCDFCGPHF = true;
			CHBHOPHEGHL = false;
			GABIINNFGKN = false;
			LGDNHIGLBJC();
		}
	}

	public void MHCAPAGLPFH()
	{
		HKALECDKCIC.text = HOMJKCMHFCE.OEFJKLGKDEC(192046);
	}

	private void Awake()
	{
		MNKHPIEANNE();
		HKALECDKCIC = GetComponent<Text>();
	}

	private void EPMIJDLNJHB()
	{
		FHEENGKLGBM?.Invoke(obj: true);
	}

	private void LGDNHIGLBJC()
	{
		if (_targetTimestamp == 0L)
		{
			return;
		}
		string text = string.Empty;
		switch (showType)
		{
		case PMBPDLGCNOF.DefaultShow:
			text = NJLJGIPKOMP.DPNHHMCGAOC(_targetTimestamp);
			break;
		case PMBPDLGCNOF.SecondShow:
			text = (_targetTimestamp - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()).ToString();
			break;
		case PMBPDLGCNOF.MinuteSecondShow:
			text = NJLJGIPKOMP.APGLGPIHFEF(_targetTimestamp - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			if (hitID > 0)
			{
				text = string.Format(AMBNCDJNBOE, text);
			}
			HKALECDKCIC.text = text;
		}
	}

	private string NOKCFAPJBJB(int DJBGJECPPLA)
	{
		TimeSpan timeSpan = new TimeSpan(0, 0, DJBGJECPPLA);
		string arg = $"{timeSpan.Hours:00}";
		string arg2 = $"{timeSpan.Minutes:00}";
		string arg3 = $"{timeSpan.Seconds:00}";
		return string.Format(GKHIGCHJCKA, arg, arg2, arg3);
	}

	private void MNKHPIEANNE()
	{
		if (hitID > 0)
		{
			AMBNCDJNBOE = HOMJKCMHFCE.OEFJKLGKDEC(hitID);
		}
	}

	private void OnEnable()
	{
		if (CHBHOPHEGHL)
		{
			MHCAPAGLPFH();
		}
		else
		{
			LGDNHIGLBJC();
		}
	}

	public void OEFAIECECGB()
	{
		FHEENGKLGBM = null;
		_targetTimestamp = 0L;
	}

	private void Update()
	{
		if (CHBHOPHEGHL || _targetTimestamp == 0L)
		{
			return;
		}
		MKLGCENPBKL += Time.unscaledDeltaTime;
		if (!GABIINNFGKN && MKLGCENPBKL >= 1f)
		{
			JACGBCGLMAM = _targetTimestamp - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			MKLGCENPBKL = 0f;
			if (JACGBCGLMAM <= 0f)
			{
				CHBHOPHEGHL = true;
				MHCAPAGLPFH();
				FHEENGKLGBM?.Invoke(obj: true);
			}
			else
			{
				LGDNHIGLBJC();
			}
		}
	}
}

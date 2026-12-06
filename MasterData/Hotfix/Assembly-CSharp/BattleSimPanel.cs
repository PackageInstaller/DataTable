using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class BattleSimPanel : MonoBehaviour
{
	[Header("UI 引用（Editor生成时自动绑定）")]
	public Button backButton;

	public Toggle autoToggle;

	public Button envCmdButton;

	public InputField roundLimitInput;

	public TeamRowController player1Row;

	public TeamRowController player2Row;

	public Button randomTeamButton;

	public Button swapTeamButton;

	public Button startButton;

	public FireControlPopup firePopup;

	public EnvBuffPopup envPopup;

	public Toggle Lock1StButton;

	public bool MBCKLCCKGBD
	{
		get
		{
			return autoToggle.isOn;
		}
		set
		{
			autoToggle.isOn = value;
		}
	}

	public string CHKGEEHMLGD
	{
		get
		{
			return roundLimitInput.text;
		}
		set
		{
			roundLimitInput.text = value;
		}
	}

	public event Action<bool> KDFNIFMOLFL;

	public event Action FAONKLCMBEB;

	public event Action KDJGHNDLLHI;

	public event Action FDAKBHGGODI;

	public event Action BGAENFIBLCG;

	public event Action HLOPEIBOCFO;

	public event Action COGGEFPBJAI;

	public event Action<StageSide, int, IMKDEHOBAJP> FAIMFLDDOKJ;

	public event Action<StageSide, int> EGAOLPJHGPP;

	public event Action<StageSide, int> KCGMMONDBLL;

	public event Action<string> LBPGFJLBGBN;

	public event Action HFJAJFPKEMK;

	[CompilerGenerated]
	private void PKOCJMHOIBD(string IHIJNGMLPPK)
	{
		LBPGFJLBGBN?.Invoke(IHIJNGMLPPK);
	}

	[CompilerGenerated]
	private void BAJLBDEPOAP()
	{
		HFJAJFPKEMK?.Invoke();
	}

	[CompilerGenerated]
	private void LGLHMMGGHLN()
	{
		FDAKBHGGODI?.Invoke();
	}

	public void IOIKNHJGHOL(string FGEANDDHBBM, int ONJABLODIBF, int NBFLHGBNAPM, Action<int, int> JJKNCOLEFOO)
	{
		firePopup.FJCKNDEFDKB(FGEANDDHBBM, ONJABLODIBF, NBFLHGBNAPM, JJKNCOLEFOO);
	}

	[CompilerGenerated]
	private void JMKOGPCCHIA(StageSide ILNNHDBMNMF, int LMOJOLOLOCJ)
	{
		KCGMMONDBLL?.Invoke(ILNNHDBMNMF, LMOJOLOLOCJ);
	}

	private void BAFLCKANCLP(TeamRowController MBGNAOPMGKG, StageSide JHFANBOIACB)
	{
		MBGNAOPMGKG.side = JHFANBOIACB;
		MBGNAOPMGKG.FAIMFLDDOKJ += (StageSide ILNNHDBMNMF, int LMOJOLOLOCJ, IMKDEHOBAJP HJPLCHPCNGH) =>
		{
			FAIMFLDDOKJ?.Invoke(ILNNHDBMNMF, LMOJOLOLOCJ, HJPLCHPCNGH);
		};
		MBGNAOPMGKG.EGAOLPJHGPP += (StageSide ILNNHDBMNMF, int LMOJOLOLOCJ) =>
		{
			EGAOLPJHGPP?.Invoke(ILNNHDBMNMF, LMOJOLOLOCJ);
		};
		MBGNAOPMGKG.KCGMMONDBLL += (StageSide ILNNHDBMNMF, int LMOJOLOLOCJ) =>
		{
			KCGMMONDBLL?.Invoke(ILNNHDBMNMF, LMOJOLOLOCJ);
		};
		MBGNAOPMGKG.LBPGFJLBGBN += (string IHIJNGMLPPK) =>
		{
			LBPGFJLBGBN?.Invoke(IHIJNGMLPPK);
		};
		MBGNAOPMGKG.HFJAJFPKEMK += () =>
		{
			HFJAJFPKEMK?.Invoke();
		};
	}

	[CompilerGenerated]
	private void FPCAHHJMAOD(string NAPOICNDPCB)
	{
		COGGEFPBJAI?.Invoke();
	}

	public BattleSimPanel()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void CHMIDDPAOFE()
	{
		KDJGHNDLLHI?.Invoke();
	}

	[CompilerGenerated]
	private void AODFBFEALHF(StageSide ILNNHDBMNMF, int LMOJOLOLOCJ)
	{
		EGAOLPJHGPP?.Invoke(ILNNHDBMNMF, LMOJOLOLOCJ);
	}

	public void MGJPKJLHIHL(bool IMBDBDFDNLH)
	{
		startButton.interactable = IMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void BGODIKJOHNM()
	{
		HLOPEIBOCFO?.Invoke();
	}

	public void JMDPMBLKDGI(Func<IKJFANAPMMB, Sprite> APLIDBADNJG)
	{
		player1Row.IconResolver = APLIDBADNJG;
		player2Row.IconResolver = APLIDBADNJG;
	}

	[CompilerGenerated]
	private void OBFEDMJCFGL()
	{
		BGAENFIBLCG?.Invoke();
	}

	[CompilerGenerated]
	private void FEKJHLMOKAK(StageSide ILNNHDBMNMF, int LMOJOLOLOCJ, IMKDEHOBAJP HJPLCHPCNGH)
	{
		FAIMFLDDOKJ?.Invoke(ILNNHDBMNMF, LMOJOLOLOCJ, HJPLCHPCNGH);
	}

	public TeamRowController HNEDCOAMAEF(StageSide JHFANBOIACB)
	{
		if (JHFANBOIACB == StageSide.Player1)
		{
			return player1Row;
		}
		return player2Row;
	}

	[CompilerGenerated]
	private void DJAJJDDELDL()
	{
		FAONKLCMBEB?.Invoke();
	}

	[CompilerGenerated]
	private void AHMEDFPGIFA(bool NECKPKCEBJM)
	{
		KDFNIFMOLFL?.Invoke(NECKPKCEBJM);
	}

	private void Awake()
	{
		Lock1StButton.onValueChanged.AddListener((bool NECKPKCEBJM) =>
		{
			KDFNIFMOLFL?.Invoke(NECKPKCEBJM);
		});
		backButton.onClick.AddListener(() =>
		{
			FAONKLCMBEB?.Invoke();
		});
		startButton.onClick.AddListener(() =>
		{
			KDJGHNDLLHI?.Invoke();
		});
		randomTeamButton.onClick.AddListener(() =>
		{
			FDAKBHGGODI?.Invoke();
		});
		swapTeamButton.onClick.AddListener(() =>
		{
			BGAENFIBLCG?.Invoke();
		});
		envCmdButton.onClick.AddListener(() =>
		{
			HLOPEIBOCFO?.Invoke();
		});
		roundLimitInput.onValueChanged.AddListener((string NAPOICNDPCB) =>
		{
			COGGEFPBJAI?.Invoke();
		});
		BAFLCKANCLP(player1Row, StageSide.Player1);
		BAFLCKANCLP(player2Row, StageSide.Player2);
		firePopup.gameObject.SetActive(value: false);
		envPopup.gameObject.SetActive(value: false);
	}

	public void ICJHBDFJLPO(List<EnvBuffOption> EGDBNFCGDDA, EnvBuffSelection LFINFBDFFJP, Action<EnvBuffSelection> JJKNCOLEFOO)
	{
		envPopup.FJCKNDEFDKB(EGDBNFCGDDA, LFINFBDFFJP, JJKNCOLEFOO);
	}
}

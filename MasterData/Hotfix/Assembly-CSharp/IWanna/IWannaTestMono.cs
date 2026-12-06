using UnityEngine;

namespace IWanna;

public class IWannaTestMono : MonoBehaviour
{
	[SerializeField]
	public uint StageId;

	public bool IsGFRuntime;

	public bool IsAutoRun;

	private IWannaGameLauncher IPCCPFKFIJF;

	private void NPLKMDMMOAF()
	{
		if (IPCCPFKFIJF != null)
		{
			IPCCPFKFIJF.NPLKMDMMOAF();
		}
	}

	private void OnEnable()
	{
		if (IsAutoRun)
		{
			KBECHKOOGKI();
		}
	}

	public void KBECHKOOGKI()
	{
		if (Application.isPlaying)
		{
			string empty = string.Empty;
			PIFEFKIGMGN pIFEFKIGMGN = new PIFEFKIGMGN();
			pIFEFKIGMGN.PAPNJOHELJJ = StageId;
			pIFEFKIGMGN.AAGBDEECPHJ = empty;
			if (!IsGFRuntime)
			{
				IPCCPFKFIJF.HFAMEIABOFL(AJHAJPBFAOM.IMEHFOJFKKB.DOEAHBKNDEB<GIODFHCBMOE>(pIFEFKIGMGN));
			}
			else
			{
				IPCCPFKFIJF.HFAMEIABOFL(AJHAJPBFAOM.IMEHFOJFKKB.DOEAHBKNDEB<LPPHHODMGEH>(pIFEFKIGMGN));
			}
		}
	}

	public IWannaTestMono()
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

	private void Awake()
	{
		FNOAEGPOJKD.ECOMNJFBICL = !IsGFRuntime;
		IPCCPFKFIJF = new IWannaGameLauncher();
		IPCCPFKFIJF.KBECHKOOGKI(StageId);
		Object.DontDestroyOnLoad(this);
	}
}

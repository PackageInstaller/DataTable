using CommonFrameWork;

namespace GF2.Audio.Component;

public class CommonAudioComponent : AudioComponent
{
	private bool IDLPBHEBHED = true;

	protected override void OnDisable()
	{
		base.OnDisable();
		IBCCGEPLKNL();
	}

	public void DKHJHPCBNON(HCJBCKHMBFB JBPAOBCDJEO)
	{
		PlayOption[] options = Options;
		for (int i = 0; i < options.Length; i++)
		{
			PlayOption playOption = options[i];
			if (playOption.whenToPlay == JBPAOBCDJEO)
			{
				CGBMGEDJEOK.GIHGGCIHBLK(playOption.AudioId, gameObject);
			}
		}
	}

	public override CBHBABBBDFO OGDHKENHNEN()
	{
		return CBHBABBBDFO.Common;
	}

	public override void OFCHJEBIIKP()
	{
		PlayOption[] options = Options;
		for (int i = 0; i < options.Length; i++)
		{
			PlayOption playOption = options[i];
			if (playOption.StopOnDisable != FENPJDODHPM.Off)
			{
				CGBMGEDJEOK.BGDBJAEOCMN(playOption.AudioId, gameObject);
			}
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		IDLPBHEBHED = !IsPreload;
		POGLIBIBLFC();
	}

	private void IBCCGEPLKNL()
	{
		if (!IDLPBHEBHED)
		{
			return;
		}
		PlayOption[] options = Options;
		for (int i = 0; i < options.Length; i++)
		{
			PlayOption playOption = options[i];
			if (playOption.whenToPlay == HCJBCKHMBFB.Hide)
			{
				CGBMGEDJEOK.GIHGGCIHBLK(playOption.AudioId);
			}
		}
	}

	protected override void EHDBFLGLKEE()
	{
		if (Singleton<KOOODOBOGBA>.Instance.JLFPOIIBFIG())
		{
			PlayOption[] options = Options;
			for (int i = 0; i < options.Length; i++)
			{
				CGBMGEDJEOK.GIHGGCIHBLK(options[i].AudioId, gameObject);
			}
		}
	}
}

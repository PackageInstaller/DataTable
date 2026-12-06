using System;
using AVG3D.Common;
using AVG3DSystem;
using CommonFrameWork;
using Lobby.World;
using LogEngine;

public class MEDFFMBMCOJ : MHBKGGJEDMD
{
	public AVG3DCommand_ActivateScene PFCLJPOPDDL;

	public string IGCJFEMAFAG;

	public float LDFDKFBCNIF;

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		if (IGCJFEMAFAG == "")
		{
			LoggerHelper.Error("[AVG3D] AVG3DCommandActivateScene sceneName is empty.");
			return;
		}
		if (!Enum.IsDefined(typeof(OPAIOHOAACK), IGCJFEMAFAG))
		{
			LoggerHelper.Error("[AVG3D] AVG3DCommandActivateScene EnumSceneType Is Not Defined " + IGCJFEMAFAG);
			return;
		}
		OPAIOHOAACK oPAIOHOAACK = (OPAIOHOAACK)Enum.Parse(typeof(OPAIOHOAACK), IGCJFEMAFAG);
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.FGJBAACGMNF(oPAIOHOAACK == OPAIOHOAACK.Lobby);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.IIGEJMDBEAG(oPAIOHOAACK == OPAIOHOAACK.Lobby);
		}
		KABEFJGNOMD.BAECKMHJHKB.HAKKAGBEFBJ.OELOHEBHAMK(oPAIOHOAACK);
		Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(oPAIOHOAACK);
	}

	public override void FANBMNGPLKC(AVG3DEngine KABEFJGNOMD)
	{
		base.FANBMNGPLKC(KABEFJGNOMD);
	}

	public override void IOBOFNIBBHM(DCHOHJHIGOA JPOCADNPBHI)
	{
		if (!(LDFDKFBCNIF > 0f))
		{
			JPOCADNPBHI.FMMIMAIPHCF(this);
		}
	}

	public override void EKELMLFAEFL(AVG3DEngine KABEFJGNOMD)
	{
		base.EKELMLFAEFL(KABEFJGNOMD);
	}

	public MEDFFMBMCOJ(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			PFCLJPOPDDL = KILDIENPFIK as AVG3DCommand_ActivateScene;
			IGCJFEMAFAG = PFCLJPOPDDL.sceneName;
			LDFDKFBCNIF = PFCLJPOPDDL.delay;
		}
	}

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0004: Stack underflow*/^ 5;
		/*Error near IL_0004: Not a type handle*/;
	}
}

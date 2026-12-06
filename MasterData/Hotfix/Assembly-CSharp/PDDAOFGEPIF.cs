using AVG3D.Common;
using AVG3DSystem;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;

public class PDDAOFGEPIF : MHBKGGJEDMD
{
	private AVG3DCommand_ToggleDoor HMGFEGEHNPC;

	public int BADOOEGGGPL;

	public bool LNNJAJPDCIK;

	private bool OLIBJPJBJEG;

	private bool ACKFGEGABPE;

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		if (base.KOKDAPHLDLA(KABEFJGNOMD))
		{
			return true;
		}
		return !ACKFGEGABPE;
	}

	public override void OIABGGFHNCL()
	{
		base.OIABGGFHNCL();
		OLIBJPJBJEG = false;
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnLobbyForceOpenDoor, NMBPANKHOOA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnLobbyForceCloseDoor, NMBPANKHOOA);
	}

	private void NMBPANKHOOA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((uint)DKMPBDOFJNA.NGKDJOAJPGD == BADOOEGGGPL)
		{
			ACKFGEGABPE = true;
		}
	}

	public PDDAOFGEPIF(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			HMGFEGEHNPC = KILDIENPFIK as AVG3DCommand_ToggleDoor;
			BADOOEGGGPL = HMGFEGEHNPC.DoorId;
			LNNJAJPDCIK = HMGFEGEHNPC.IsOpen;
			ACKFGEGABPE = false;
			if (!OLIBJPJBJEG)
			{
				Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnLobbyForceOpenDoor, NMBPANKHOOA);
				Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnLobbyForceCloseDoor, NMBPANKHOOA);
				OLIBJPJBJEG = true;
			}
		}
	}

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		if (!(MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null))
		{
			ACKFGEGABPE = false;
			if (LNNJAJPDCIK)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.DEGPFNPAGPP((uint)BADOOEGGGPL);
			}
			else
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.PLANLOGKJEG((uint)BADOOEGGGPL);
			}
		}
	}
}

using System.Collections.Generic;
using AVG3D.Common;
using AVG3DSystem;
using CommonFrameWork;
using Lobby.World;
using LogEngine;

public class IJDIALNPNKO : MHBKGGJEDMD
{
	private AVG3DCommand_FurnituresVisible LLAJDPHOKED;

	public List<uint> BAEJGIJFPIC;

	public bool HAMJCPFIONN;

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		if (KABEFJGNOMD.IBLHFEPPAHI.MetaData == null)
		{
			LoggerHelper.Error("AVG3D AVG3DCommandFurnituresVisible engine.DataManager.MetaData == null.");
			return;
		}
		for (int i = 0; i < BAEJGIJFPIC.Count; i++)
		{
			uint fCPGFIFHLFO = BAEJGIJFPIC.get_Item(i);
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr == null)
			{
				JLJFLDJLIGF jLJFLDJLIGF = JGDBGPFACPL(KABEFJGNOMD);
				if (jLJFLDJLIGF != null)
				{
					for (int j = 0; j < BAEJGIJFPIC.Count; j++)
					{
						jLJFLDJLIGF.BIGHBEFEDDN(BAEJGIJFPIC.get_Item(j), HAMJCPFIONN);
					}
				}
				break;
			}
			if (HAMJCPFIONN)
			{
				KABEFJGNOMD.BAECKMHJHKB.PBCKKPKCLNN.FPKDCDEOLJJ(fCPGFIFHLFO);
			}
			else
			{
				KABEFJGNOMD.BAECKMHJHKB.PBCKKPKCLNN.PAOMINPLODL(fCPGFIFHLFO);
			}
			KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(fCPGFIFHLFO);
			if (kOALNCOOKKG != null && !(kOALNCOOKKG.GBNCDMBLKMC() == null))
			{
				kOALNCOOKKG.GBNCDMBLKMC().KJKHOEOBEPE(HAMJCPFIONN);
				LoggerHelper.Info($"[AVG3D] Set furniture [{kOALNCOOKKG.GBNCDMBLKMC().name}] visibility to [{HAMJCPFIONN}]");
			}
		}
	}

	private static JLJFLDJLIGF JGDBGPFACPL(AVG3DEngine KABEFJGNOMD)
	{
		return (Singleton<FBMILMFLJFI>.Instance?.FCEJBCNIDFE<BDJAJIFPHMF>())?.ECMGFKMDJDM;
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

	public IJDIALNPNKO(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			LLAJDPHOKED = KILDIENPFIK as AVG3DCommand_FurnituresVisible;
			BAEJGIJFPIC = LLAJDPHOKED.furnitureIds;
			if (BAEJGIJFPIC == null)
			{
				BAEJGIJFPIC = new List<uint>();
			}
			HAMJCPFIONN = LLAJDPHOKED.visible;
		}
	}

	public override void IOBOFNIBBHM(DCHOHJHIGOA JPOCADNPBHI)
	{
		JPOCADNPBHI.BODAFOLMLBF(this);
	}
}

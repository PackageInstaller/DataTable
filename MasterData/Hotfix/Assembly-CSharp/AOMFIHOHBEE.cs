using CommonFrameWork;
using Lobby.World;
using UnityEngine;

public class AOMFIHOHBEE
{
	private float KGEMLMAKGGG = 1f;

	private Vector3 EKNPNIDDKMI;

	private float MHMCBOIAMPA;

	private bool HAMJCPFIONN = true;

	public bool BFHPNFMMFLN;

	private float KKLLNAOJDIL = 10f;

	public void NIJCKENBIHJ()
	{
		HAMJCPFIONN = true;
		BFHPNFMMFLN = false;
	}

	public void LKOLLIOIEBI()
	{
		if (BFHPNFMMFLN)
		{
			return;
		}
		if (Vector2.Distance(GFInput.mousePosition, EKNPNIDDKMI) > KKLLNAOJDIL)
		{
			if (!HAMJCPFIONN)
			{
				AJDMBKIKIJL(HAMJCPFIONN: true);
				HAMJCPFIONN = true;
			}
			MHMCBOIAMPA = Time.time;
			EKNPNIDDKMI = GFInput.mousePosition;
		}
		else if (HAMJCPFIONN && Time.time - MHMCBOIAMPA > KGEMLMAKGGG)
		{
			AJDMBKIKIJL(HAMJCPFIONN: false);
			HAMJCPFIONN = false;
		}
	}

	private void AJDMBKIKIJL(bool HAMJCPFIONN)
	{
		if (!(MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null))
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(HAMJCPFIONN);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.HIJOCCOCBAH(CursorLockMode.None);
		}
	}

	public void HEAHGBMBIPL()
	{
		BFHPNFMMFLN = true;
		AJDMBKIKIJL(HAMJCPFIONN: true);
		HAMJCPFIONN = true;
	}

	public void ENJMFPACHID()
	{
		HAMJCPFIONN = false;
		EKNPNIDDKMI = GFInput.mousePosition;
		MHMCBOIAMPA = Time.time;
		BFHPNFMMFLN = false;
	}

	public void JNGEEGEOFCI()
	{
		BFHPNFMMFLN = false;
	}
}

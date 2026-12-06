using Lobby.World.Model;
using UnityEngine;

public class NBCIJIHBGPC
{
	private LobbyCharacterController LBMHMAJPAPD;

	private CharacterController MNPPDNIIBBI;

	private HMDOAMNDHGI PECAGEJJDGC;

	public float AKAPPCONNKL;

	private bool AABNCFKHGDI = true;

	public void LPGHBBNLIFA(LobbyCharacterController OINGEAGOEFI, CharacterController KFHGEEPMDJF, HMDOAMNDHGI IPBENELHGHG)
	{
		LBMHMAJPAPD = OINGEAGOEFI;
		MNPPDNIIBBI = KFHGEEPMDJF;
		PECAGEJJDGC = IPBENELHGHG;
	}

	public void Update()
	{
		if (AABNCFKHGDI)
		{
			if (PECAGEJJDGC.PKBIBPOKJEJ && AKAPPCONNKL < 0f)
			{
				AKAPPCONNKL = -8f;
			}
			if (AKAPPCONNKL > LBMHMAJPAPD.TerminalVelocity)
			{
				AKAPPCONNKL += LBMHMAJPAPD.Gravity * Time.deltaTime;
			}
		}
	}

	public void EFCPNBONHIF(bool DOPNDNCHIAB)
	{
		AABNCFKHGDI = DOPNDNCHIAB;
		if (!DOPNDNCHIAB)
		{
			AKAPPCONNKL = 0f;
		}
	}

	public bool GADOBGANPJF()
	{
		return AABNCFKHGDI;
	}
}

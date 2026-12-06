using Lobby.World.Model;
using UnityEngine;

public class HMDOAMNDHGI
{
	private LobbyCharacterController LBMHMAJPAPD;

	private CharacterController MNPPDNIIBBI;

	private NBCIJIHBGPC FCAPDBEJEPO;

	public bool PKBIBPOKJEJ;

	public bool NDKJDMOAPOD;

	public Vector3 MBPHKKKNDBA = Vector3.up;

	public void Update()
	{
		float num = MNPPDNIIBBI.radius * Mathf.Max(MNPPDNIIBBI.transform.localScale.x, MNPPDNIIBBI.transform.localScale.z);
		float num2 = Mathf.Abs(LBMHMAJPAPD.GroundedOffset);
		Vector3 position = new Vector3(MNPPDNIIBBI.transform.position.x, MNPPDNIIBBI.transform.position.y - LBMHMAJPAPD.GroundedOffset, MNPPDNIIBBI.transform.position.z);
		PKBIBPOKJEJ = Physics.CheckSphere(position, LBMHMAJPAPD.GroundedRadius, LBMHMAJPAPD.GroundLayers, QueryTriggerInteraction.Ignore);
		NDKJDMOAPOD = false;
		if (Physics.Raycast(MNPPDNIIBBI.transform.position + MNPPDNIIBBI.transform.up * (num + num2) + MNPPDNIIBBI.transform.up * num, -MNPPDNIIBBI.transform.up, out var _, 2f, 16777216, QueryTriggerInteraction.Ignore))
		{
			NDKJDMOAPOD = true;
		}
	}

	public void LPGHBBNLIFA(LobbyCharacterController OINGEAGOEFI, CharacterController KFHGEEPMDJF, NBCIJIHBGPC GKLIAEHJENM)
	{
		LBMHMAJPAPD = OINGEAGOEFI;
		MNPPDNIIBBI = KFHGEEPMDJF;
		FCAPDBEJEPO = GKLIAEHJENM;
	}
}

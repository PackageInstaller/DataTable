using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GroupInteraction : NPEMBIDAKGH
{
	[SerializeField]
	[SerializeReference]
	public List<NPEMBIDAKGH> interactions = new List<NPEMBIDAKGH>();

	public void JNMKIDDENPB(NPEMBIDAKGH NOIDFEFDALM)
	{
		interactions.Add(NOIDFEFDALM);
	}

	public void DJDHCBOKDCK(HIDInputActionBinding NFOHEPHCHGM, EACNPMBLDPG FEEDJFNIOJM)
	{
		if (interactions == null)
		{
			return;
		}
		foreach (NPEMBIDAKGH interaction in interactions)
		{
			interaction?.DJDHCBOKDCK(NFOHEPHCHGM, FEEDJFNIOJM);
		}
	}

	public void GGMBBFPLMHH()
	{
		if (interactions == null)
		{
			return;
		}
		foreach (NPEMBIDAKGH interaction in interactions)
		{
			interaction?.GGMBBFPLMHH();
		}
	}

	public void KIGPNBPDHOJ(NPEMBIDAKGH NOIDFEFDALM)
	{
		interactions.Remove(NOIDFEFDALM);
	}
}

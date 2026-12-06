using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[CreateAssetMenu(menuName = "DarkZone/ScriptableObject/DzGamePadConfig")]
public class DzGamePadConfig : ScriptableObject
{
	public List<DzBehaviourForState> DzBehaviourForStates = new List<DzBehaviourForState>();

	public List<DzStateChange> StateChangeLs = new List<DzStateChange>();

	public Dictionary<int, CKKFCMOLEHN> OEAHLOBLEEK(CKKFCMOLEHN HMEADPFGPBP)
	{
		Dictionary<int, CKKFCMOLEHN> dictionary = null;
		foreach (DzStateChange stateChangeL in StateChangeLs)
		{
			if (stateChangeL.CurState == HMEADPFGPBP)
			{
				if (dictionary == null)
				{
					dictionary = new Dictionary<int, CKKFCMOLEHN>();
				}
				dictionary.Add((int)stateChangeL.ToState, stateChangeL.ToState);
			}
		}
		return dictionary;
	}

	public void NIJCKENBIHJ()
	{
		DzBehaviourForStates.Clear();
	}

	public bool IGODFKHJHBK(CKKFCMOLEHN DCNCKLOKFJM, DzBehaviour PKLGAOKENDO, out DzBehaviourForState PLDNADKNAIA)
	{
		foreach (DzBehaviourForState dzBehaviourForState in DzBehaviourForStates)
		{
			if (dzBehaviourForState.State == DCNCKLOKFJM && dzBehaviourForState.Behaviour == PKLGAOKENDO)
			{
				PLDNADKNAIA = dzBehaviourForState;
				return true;
			}
		}
		PLDNADKNAIA = null;
		return false;
	}

	public bool IGODFKHJHBK(CKKFCMOLEHN ODLGJBEFNKN, CKKFCMOLEHN BHPNAHLMIHE, out DzStateChange IJNKPGJJBNM)
	{
		foreach (DzStateChange stateChangeL in StateChangeLs)
		{
			if (stateChangeL.CurState == ODLGJBEFNKN && stateChangeL.ToState == BHPNAHLMIHE)
			{
				IJNKPGJJBNM = stateChangeL;
				return true;
			}
		}
		IJNKPGJJBNM = null;
		return false;
	}

	public global::HDFDFFBGAEE<CKKFCMOLEHN, DzBehaviour, DzBehaviourPassType> HCILKKLGIKO()
	{
		global::HDFDFFBGAEE<CKKFCMOLEHN, DzBehaviour, DzBehaviourPassType> hDFDFFBGAEE = new global::HDFDFFBGAEE<CKKFCMOLEHN, DzBehaviour, DzBehaviourPassType>();
		foreach (DzBehaviourForState dzBehaviourForState in DzBehaviourForStates)
		{
			CKKFCMOLEHN state = dzBehaviourForState.State;
			DzBehaviour behaviour = dzBehaviourForState.Behaviour;
			DzBehaviourPassType type = dzBehaviourForState.Type;
			hDFDFFBGAEE.JOKJKBCBJAG(state).Add(behaviour, type);
		}
		return hDFDFFBGAEE;
	}
}

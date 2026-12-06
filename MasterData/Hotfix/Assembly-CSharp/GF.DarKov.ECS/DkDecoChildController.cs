using System.Collections.Generic;
using UnityEngine;

namespace GF.DarKov.ECS;

public class DkDecoChildController : MonoBehaviour
{
	public List<DecoChildCtrlParam> playList;

	private readonly List<Transform> FAMEFHBFEKB = new List<Transform>();

	private readonly List<bool> FJIGDFPHOJK = new List<bool>();

	private bool PCGIPDJBCDK;

	private void GJBBBNADJHB(List<Transform> ODFJMDIFLHB)
	{
		if (ODFJMDIFLHB == null)
		{
			return;
		}
		foreach (Transform item in ODFJMDIFLHB)
		{
			if (!(item == null) && !FAMEFHBFEKB.Contains(item))
			{
				FAMEFHBFEKB.Add(item);
				FJIGDFPHOJK.Add(item.gameObject.activeSelf);
			}
		}
	}

	public void FFLBFMHNFIJ(int DCNCKLOKFJM)
	{
		if (playList == null)
		{
			return;
		}
		CHNOFFOKMCE();
		GJKMNINPNMJ();
		foreach (DecoChildCtrlParam play in playList)
		{
			if (play.state != DCNCKLOKFJM)
			{
				continue;
			}
			foreach (Transform showChild in play.ShowChilds)
			{
				showChild?.gameObject.SetActive(value: true);
			}
			foreach (Transform hideChild in play.HideChilds)
			{
				hideChild?.gameObject.SetActive(value: false);
			}
		}
	}

	private void GJKMNINPNMJ()
	{
		for (int i = 0; i < FAMEFHBFEKB.Count; i++)
		{
			Transform transform = FAMEFHBFEKB.get_Item(i);
			if (!(transform == null) && transform.gameObject.activeSelf != FJIGDFPHOJK.get_Item(i))
			{
				transform.gameObject.SetActive(FJIGDFPHOJK.get_Item(i));
			}
		}
	}

	private void CHNOFFOKMCE()
	{
		if (PCGIPDJBCDK)
		{
			return;
		}
		PCGIPDJBCDK = true;
		if (playList == null)
		{
			return;
		}
		foreach (DecoChildCtrlParam play in playList)
		{
			GJBBBNADJHB(play.ShowChilds);
			GJBBBNADJHB(play.HideChilds);
		}
	}
}

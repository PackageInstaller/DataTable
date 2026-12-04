using System.Collections;
using UnityEngine;

namespace CSnap.Client;

public class FiringRangeWeaponToggle : AUISelectLoopCell
{
	public GameObject goAllNormal;

	public GameObject goAllOn;

	public GameObject goTextAllNormal;

	public GameObject goTextAllOn;

	public GameObject goGrpOn;

	public override void OnInitCell()
	{
		base.OnInitCell();
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		OnSelected(IsSelect);
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
	}
}

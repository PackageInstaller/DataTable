using System;
using Azur.Gameplay.Table;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellRogueCarpIllustratedOptions : UIOptions
{
	public TDRogueCarp cfg;

	public Action<TDRogueCarp, Vector3> m_action;

	public bool isShowName;

	public override void OnReset()
	{
		base.OnReset();
		cfg = default;
		m_action = null;
		isShowName = false;
	}
}
